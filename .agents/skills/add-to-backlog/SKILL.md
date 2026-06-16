---
description: Pick one or more tasks from backlog/planing/ into BACKLOG.md (assign NNN, move planing → todo, insert bullet). Used when the user says "add task to backlog" / "pick task to backlog" / "promote task". To CREATE a new task spec, use /planing-task. When intent is unclear between the two skills, confirm with the user first.
---

# Add to Backlog — Pick from Planing Agent

Move one or more tasks from `backlog/planing/` to the active queue. This is an **intentional commit step**: once picked, the task will be visible to `run-backlog` and will be implemented in the next run.

This skill is the counterpart to `/planing-task`:
- `/planing-task` = parallel-safe capture (writes to `backlog/planing/`, never touches `BACKLOG.md`)
- `/add-to-backlog` (this skill) = serial pick (reads `backlog/planing/`, moves to `backlog/todo/`, updates `BACKLOG.md`)

Since picking is a single-user serial operation, there is no race condition on `BACKLOG.md`.

The layout you operate on:
- `backlog/planing/<timestamp>-<TIER>-<slug>.md` = drafted, not yet queued (you read + move from here)
- `backlog/todo/NNN-<slug>.md` = queued task (you write here)
- `BACKLOG.md` = index (you append a bullet for each picked task)

---

## Pipeline

```
[0] CONFIRM_INTENT   → if ambiguous between pick vs create, ask
[1] LIST             → glob backlog/planing/*.md, parse tier/priority/title/timestamp
[2] DISPLAY          → show indexed list, newest first
[3] PICK             → user selects 1 / multiple / range / all
[4] OVERRIDE         → optional per-task priority override (tier CANNOT be changed)
[5] ASSIGN_NNN       → scan todo/ + in-progress/ + done/, assign consecutive NNNs
[6] MOVE             → git mv each picked file from planing/ → todo/<NNN>-<slug>.md
[7] UPDATE_BACKLOG   → single write to BACKLOG.md inserting all new bullets
[8] REPORT           → summarize what was picked and where
```

---

## STEP 0 — Confirm intent (if ambiguous)

Skip this step entirely if the user's message clearly says "pick", "add task to backlog", "promote", or names an existing planing task.

Confirm only when there is genuine ambiguity, for example:
- The user says "add task X" without "to backlog" → they might want to create a new planing task → ask.
- The user names a task that is not in `backlog/planing/` → they might have meant `/planing-task` → ask:
  > *"This task is not in planing. Would you like to (a) create a new planing task with `/planing-task`, or (b) did you mistype the name?"*

Maximum ONE confirmation question. If still unclear, default to listing planing tasks and letting the user pick.

---

## STEP 1 — List planing tasks

1. Glob `backlog/planing/*.md` (ignore `.gitkeep` and non-`.md` files).
2. For each file, parse:
   - **Filename**: `<timestamp>-<TIER>-<slug>.md`
     - `timestamp` = first 18 characters (`YYYYMMDDTHHmmssSSS`)
     - `TIER` = `XS` | `S` | `M` | `L` (between the first and second `-` after the timestamp)
     - `slug` = everything between the tier and `.md`
   - **Priority** from the file content: the first heading matching `### [PRIORITY] ...` where `PRIORITY` is `HIGH` / `MEDIUM` / `LOW`.
   - **Title** from the same heading: text after `[PRIORITY]`, trimmed.
   - **Display timestamp**: reformat to `YYYY-MM-DD HH:mm`.
3. Sort newest first (descending timestamp).

If the result is empty → notify the user:
> *"Planing is empty, no tasks to pick. Use `/planing-task` (or 'create planing task') to create a new task."*
Then exit.

---

## STEP 2 — Display

Render each planing task as an indexed line:

```
[1] [M]  [HIGH]   Glory Pass final sprint offer — 2026-05-23 14:23
[2] [S]  [MEDIUM] Fix notification badge stale   — 2026-05-23 14:25
[3] [L]  [MEDIUM] IAP purchase flow migration    — 2026-05-22 09:15
[4] [XS] [LOW]    Tweak CSV config constant      — 2026-05-22 08:01
```

- Pad the tier to 2 characters and the priority to 6 characters so the columns align.
- Newest on top.
- Show timestamp as `YYYY-MM-DD HH:mm` (omit ms for readability).

Then ask:
> *"Which task(s) to pick? (`1`, `1,3`, `1-3`, or `all`)"*

---

## STEP 3 — Pick

Accept the following input formats:
- Single index: `2`
- Comma-separated: `1,3,5`
- Space-separated: `1 3 5`
- Range: `1-3` (inclusive of both ends)
- Mixed: `1-2,4`
- `all` → all planing tasks

Validate:
- All indices must exist in the displayed list.
- If any index is invalid → report which one and re-ask (max 2 re-asks, then abort).

Preserve the user's pick order for NNN assignment in STEP 5.

---

## STEP 4 — Override priority (optional)

Ask once for the batch:
> *"Keep current priorities for all picked tasks, or would you like to override any?"*

Accept:
- `keep` / `giữ` / empty → do not override, use current priorities
- Per-task override format: `2:HIGH, 4:LOW` (index from STEP 2 + new priority)

**Tier CANNOT be changed.** If the user requests a tier change → reply:
> *"The tier is a property of the task (determined during capture). If you want to change the tier, edit the `backlog/planing/<filename>.md` file directly and pick again."*

Then proceed without changing the tier.

---

## STEP 5 — Assign NNN

1. List filenames in `backlog/todo/`, `backlog/in-progress/`, and `backlog/done/`.
2. Extract the leading `NNN` from each filename (regex: `^(\d+)-`). Find the maximum.
3. For a batch of K picked tasks, assign `max+1`, `max+2`, …, `max+K` in the pick order.
4. Zero-pad to 3 digits (`021`, not `21`).

Example: if the current max NNN is `020` and the user picks 3 tasks → assign `021`, `022`, `023`.

---

## STEP 6 — Move files

For each picked task, in the pick order:

```
git mv backlog/planing/<original-filename>.md backlog/todo/<NNN>-<slug>.md
```

- `<slug>` is parsed from the original planing filename (omitting the timestamp + tier prefix).
- Use `git mv` (not `mv`) to preserve git history.
- If `git mv` fails for any file:
  - Skip that file
  - Report the error to the user in STEP 8
  - Continue with the remaining picks
  - DO NOT abort the whole batch

**Slug collision in `todo/`** (rare): if `backlog/todo/<NNN>-<slug>.md` already exists with a different NNN, append `-2` to the slug.

---

## STEP 7 — Update BACKLOG.md (single atomic write)

1. Read `BACKLOG.md` once.
2. Find the `## TODO` section.
3. For each successfully moved task, build a bullet using the **final** priority (post-override) and the **original** tier:
   ```
   - [PRIORITY] [Tier] [Title](backlog/todo/<NNN>-<slug>.md)
   ```
   Example: `- [HIGH] [M] [Glory Pass final sprint offer](backlog/todo/021-glory-pass-sprint-offer.md)`
   - The first bracket is **priority** (`HIGH`/`MEDIUM`/`LOW`), the second is **tier** (`XS`/`S`/`M`/`L`) — keep that order; `run-backlog` reads the tier from the second bracket as a fallback to the body `**Tier:**` line.
   - **Tier source:** read the `**Tier:** X` line in the task body and use that. It must equal the `<TIER>` in the planing filename — if they disagree, trust the body line and flag the mismatch to the user in STEP 8 (the body is the source of truth).
4. Insert bullets into the correct priority bucket in `## TODO`:
   - **HIGH** → after existing HIGH bullets, before any MEDIUM/LOW
   - **MEDIUM** → after all HIGH, before all LOW
   - **LOW** → end of TODO
5. Preserve all existing bullets and the ordering of non-picked items.
6. If there is a `- (none)` line in `## TODO`, delete it when inserting.
7. Write `BACKLOG.md` ONCE (single atomic Write call).

If the picked batch contains mixed priorities (e.g. 1 HIGH + 2 MEDIUM), insert each into its respective bucket — do not group them.

---

## STEP 8 — Report

Notify the user, in order:
1. **Number of tasks picked**: e.g., *"Picked 3 tasks from planing."*
2. **List each moved task**:
   ```
   [021] [HIGH]   Glory Pass final sprint offer → backlog/todo/021-glory-pass-sprint-offer.md
   [022] [MEDIUM] Fix notification badge stale   → backlog/todo/022-notification-badge-stale.md
   [023] [MEDIUM] IAP purchase flow migration    → backlog/todo/023-iap-purchase-migration.md
   ```
3. **Priority overrides applied** (if any): *"Task [022] changed MEDIUM → HIGH."*
4. **Position in queue**: e.g., *"Task #021 is at the top of the HIGH group (after 0 existing HIGH tasks)."*
5. **Remaining planing tasks**: e.g., *"5 planing tasks remaining."*
6. **Skipped tasks** (if any move failed): name + reason, suggesting a manual fix.

DO NOT commit. The user may want to review before `run-backlog` picks it up.
