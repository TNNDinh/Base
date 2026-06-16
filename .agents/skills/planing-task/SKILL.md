---
description: Capture a new task into backlog/planing/ with full triage + spec (DO NOT touch BACKLOG.md). Used when the user says "planing task" / "plan task" / "create planing task" / "draft task" / "create task X". Multiple agents can run in parallel — the filename uses a timestamp, so it is unique. To PICK a planing task into BACKLOG.md, use /add-to-backlog. When intent is unclear between the two skills, confirm with the user first.
---

# Planing Task — Capture Agent

Turn a user request into a fully specified task file in `backlog/planing/`, allowing multiple Claude windows to capture tasks in parallel without overwriting each other. The task is NOT yet queued for `run-backlog` — that only happens when the user selects the task via `/add-to-backlog`.

The backlog uses a **split-file layout**:
- `backlog/planing/<timestamp>-<TIER>-<slug>.md` = drafted, not yet queued (this skill writes here)
- `BACKLOG.md` = index of queued tasks (only `/add-to-backlog` modifies this)
- `backlog/todo/NNN-<slug>.md` = queued task (created by `/add-to-backlog` when picking from planing)
- `backlog/in-progress/`, `backlog/done/` = managed by `run-backlog`

You create **one new file** in `backlog/planing/`. You **DO NOT** touch `BACKLOG.md` and **DO NOT** create files in `backlog/todo/`.

---

## Core principle: clarity-first, right-size the pipeline

**A planing task is an implementation contract, not a rough idea.** Prioritize understanding the correct intent over saving tokens. Do not run a full M/L pipeline for a CSV tweak, but also do not guess decisions that could lead `run-backlog` to implement in the wrong direction.

```
[0] TRIAGE       → (0a) workflow-backed? then classify XS / S / M / L (≤500 tokens)
[1] EXTRACT      → parse user intent + clarify until contract is clear
[2] DRAFT        → tier-specific (skip task-planner for XS/S AND for workflow-backed scaffolds)
[3] FILENAME     → timestamp + tier + slug (no NNN, no race check)
[4] WRITE        → fill tier-specific OR _TEMPLATE_WF template + conditional guardrails
[5] CHECK        → tier-aware quality check
[6] REPORT       → summarize for user, point to /add-to-backlog
```

---

## STEP 0a — Workflow-backed detection (run FIRST, before tier triage)

Some `/new-*` workflows in `.agents/workflows/` already specify a scaffold **deterministically** (which files, which registrations, which conventions). For those, the workflow IS the plan — spending a `task-planner` subagent (~15–25K tokens) to re-discover what the workflow states verbatim is pure waste. Detect these first and route around `task-planner`.

**Workflow registry** (match the user's intent against these):

| Intent signal | Workflow | Exec tier (for review-gating) | Sensitive? |
|---|---|---|---|
| Create a new **feature module** (controller + manager, optional save/CSV) | `/new-feature` | M (L if it adds a save field + cross-system events) | yes if it adds a `DataPlayer` field |
| Create a new **IAP package** (PascalCase, ends with `Pack`) | `/new-package` | M | **yes** (IAP/purchase) |
| Create a new **player skill** (ID 1–5999) | `/new-skill` | M | no |
| Create a new **enemy/boss skill** (ID 6000–6999) | `/new-enemy-skill` | M | no |
| Create a new **UI prefab** from `FeatureTempate.prefab` | `/new-ui` | S–M | no |
| Create a new **class** following `FeatureBaseController` conventions | `/new-class` | S | no |

> `/add-localize` is **not** a standalone WF task: it writes to a Google Sheet and produces **no local git diff**, so `run-backlog` would stop with `NO_CHANGES`. Treat localize as a sub-step folded into the parent feature task (the workflow / custom delta references it), never as its own backlog task.

**Decision:**

1. **No registry match** → not workflow-backed. Go to STEP 0 (normal tier triage).
2. **Match + PURE scaffold** (the deliverable is exactly what the workflow generates, no extra logic, no cross-system wiring beyond what the workflow documents):
   - **Skip `task-planner`.** Assign the **exec tier** from the registry column (this only drives review-gating in `run-backlog`; it is NOT discovered by an agent).
   - Read **only the one matched workflow file** (~1–3K tokens) to lift its checklist into acceptance criteria. **Do NOT grep the codebase, do NOT spawn any subagent.**
   - Draft with `_TEMPLATE_WF.md` (STEP 2 → "Workflow-backed path"). `**Custom delta:**` = `none`.
3. **Match + HYBRID** (scaffold **plus** custom logic the workflow does not cover — e.g. "new skill AND wire it into evolution pool X and rebalance CSV Y"):
   - Run normal tier triage (STEP 0) → almost always M or L.
   - Spawn `task-planner` (STEP 2 M/L) but **scope it to the delta only**: tell it the scaffold is handled by `/new-xxx` and it must NOT re-plan the workflow's files — only plan the extra wiring/logic/balance.
   - The resulting M/L draft MUST carry a `**Backed by workflow:** /new-xxx` + `**Workflow args:** ...` line so `run-backlog` still loads the workflow first.

In both WF cases, record the matched workflow + args so STEP 4 can write them into the task file.

---

## STEP 0 — Triage (always perform first)

Classify the task into one of the four tiers using **concrete signals**, not gut feeling. When in doubt, choose a smaller tier — `run-backlog` can escalate later if scope creep occurs during implementation.

| Tier | Signals (any single match) | Pipeline cost |
|---|---|---|
| **XS** | CSV tweak / constant adjust / dead-code removal / rename variable in 1 file. No new logic. | ~1K tokens, no subagent |
| **S** | Single-file logic tweak. No new UI screen / new save field / new event. ≤2 files. | ~3K tokens, no subagent |
| **M** | Multi-file feature. New UI screen/popup, new controller, new save field, new TigerForge event. 3–8 files. | ~15K tokens, task-planner subagent |
| **L** | Cross-cutting: new IAP/purchase flow, new backend surface, save data migration, skill system integration, or 9+ files. | ~25K tokens, task-planner subagent + risk pass |

**Auto-bump rules** (override to a higher tier if any signal matches):
- Touches `Purchase*`, `IAP*`, `Receipt*`, `Payment*` → at least M.
- Adds new `DataPlayer` field or save module → at least M.
- Adds new TigerForge event cross-system → at least M.
- Adds new Cloudflare Worker endpoint or Supabase table → at least M.
- Touches `Backend*`, `Auth*`, `Token*`, `Session*` → at least M.
- Touches >2 feature modules or >8 files → L.

**Scope-control gate** (prevent uncontrolled sprawling edits):
- If the task is small (`XS/S`) but the draft needs to touch modules outside the scope provided by the user, you must ask the user or split the task. Do not expand it on your own for refactoring/cleanup/pattern rewrite.
- Do not add abstractions, change patterns, change dependencies, change schema/save formats, or modify related registration/feature flows unless the user requests it or there is a compelling reason documented in the task.
- If broad changes are necessary, the task must explicitly document: why broad changes are needed, the affected areas, migration plan (if there is data/schema/config/save), test/regression plan, checkpoints, and rollback/fallback paths.
- If you cannot adequately explain the above points, do not create a broad planing task. Ask the user to narrow the scope or split it into multiple small tasks.
- Plans must prioritize the smallest change that correctly resolves the acceptance criteria. Do not pass the current task by breaking the contract of a future task or existing behavior.

Record your tier choice in your reasoning and explain it to the user in STEP 6. Do not skip this step.

---

## STEP 1 — Extract intent (compact)

Parse the user's message for: **What**, **Why** (if any), **Scope**, **Priority** (default `MEDIUM`), and **Constraints**.

If the intent is ambiguous regarding **what**, **scope**, **priority**, **constraints**, or any decision affecting **acceptance criteria / verify steps / product behavior**, you must ask for clarification before writing the file. Ask in small batches, maximum **3 questions per turn**, and continue clarifying until the task is clear enough to implement as a contract.

Do not guess decisions belonging to the following groups:
- Core product behavior or UX flow.
- Reward/economy/balance values.
- Save data, migration, and persist/restart behavior.
- Backend, auth, security, leaderboard, social, IAP, purchase, and receipt.
- Acceptance criteria or manual verification steps.

You may only assume low-risk details that do not change the outcome (e.g., slug name, title phrasing, expected file paths after grep/read). All other assumptions must be documented clearly in the task, but **assumptions must not be used to replace questions** when ambiguity affects behavior or completion criteria.

For **XS/S**, you can stop clarifying once the small change is clear and the rest is implementation detail. For **M/L**, do not create a planing task if there are remaining `open_questions` affecting the contract; continue asking the user or state clearly that the task is blocked due to missing decisions.

Do not ask questions that can be answered by grepping/reading the codebase.

---

## STEP 2 — Draft (tier-specific)

### Workflow-backed path (PURE scaffold from STEP 0a) — no subagent, no codebase grep

This is the token-saving path. Do **NOT** spawn `task-planner`. Do **NOT** grep/read feature code.

1. Read **only** the matched workflow file in `.agents/workflows/` (e.g. `new-skill.md`).
2. Build the `**Workflow args:**` string in the exact format that workflow's arg parser expects (e.g. `/new-skill` wants `SkillId: Description`; `/new-package` wants `PackageName: Description`, PascalCase ending in `Pack`).
3. Lift the workflow's `CHECKLIST` / `FINAL CHECKLIST` into acceptance criteria.
4. Draft with `_TEMPLATE_WF.md` (STEP 4). `**Custom delta:**` = `none — pure scaffold`.
5. Still resolve any contract-affecting `open_questions` with the user first (e.g. the exact skill ID, the IAP product-id suffix, the gameplay rule the scaffold must satisfy) — a deterministic workflow still needs correct inputs.

Then go straight to STEP 3. Skip the M/L subagent flow below.

### Tier XS — no exploration needed

Write the task directly from the user's message + your knowledge of the repo. No task-planner subagent, no Grep. The task is so small that scoping it is faster than analyzing it.

### Tier S — light exploration in the main context

Use Grep + Read on 1–3 files to confirm file paths and patterns. **DO NOT** spawn a task-planner subagent. Then draft directly.

### Tier M / L — task-planner subagent

> **HYBRID (scaffold + custom logic, from STEP 0a case 3):** if the task is partly a `/new-*` scaffold, scope the subagent to the **delta only**. Add to the prompt body: *"The scaffold (files, registrations, conventions) is handled by `/new-xxx` — do NOT plan or list those files; plan ONLY the custom logic/wiring/balance beyond the workflow."* Then add a `**Backed by workflow:** /new-xxx` + `**Workflow args:** ...` line into the final M/L draft so `run-backlog` loads the workflow before applying the delta. Pure scaffolds never reach here — they use the Workflow-backed path above.

Spawn the **`task-planner`** subagent. Its full brief — steps, the JSON schema it must return, and project conventions — lives in [.agents/agents/task-planner.md](../../agents/task-planner.md) so it can be edited independently of this skill. You pass **only the dynamic context** in the prompt:

```
Agent({
  description: "Draft backlog task spec (M/L tier)",
  subagent_type: "task-planner",
  prompt: <<dynamic context below>>
})
```

Prompt body (dynamic context only — the agent already knows the steps and the output schema):

> TIER: <M or L>
> USER INTENT:
> ```
> What: <what>
> Why: <why>
> Scope: <scope>
> Priority: <priority>
> Constraints: <constraints>
> ```
>
> Read the codebase sufficiently and return the single JSON spec object defined in your instructions. DO NOT implement, DO NOT modify files.

The agent returns ONE JSON object (schema defined in [.agents/agents/task-planner.md](../../agents/task-planner.md)). If it returns `open_questions` affecting behavior, acceptance criteria, verification steps, or save/backend/IAP/security/economy/UX flow, the task is **not yet permitted** to be written into `backlog/planing/` — resolve them with the user first (see 2b).

**Re-spawn cap: max 1**. If the user rejects the first and second drafts, commit the second draft with the user's last refinements applied + assumption notes.

### 2b — Present draft to user (M/L only)

Show a **condensed** view, not raw JSON:
- One-line summary
- File list (paths + one-line why)
- Scope-control summary (broad change? why, affected areas, rollback/fallback if any)
- Top 3–5 completion criteria
- Top 3 verify steps
- Any `open_questions`

If there are `open_questions` affecting the contract, ask those questions first (max 3 questions per turn) and **do not** proceed to STEP 3/4 until resolved. Once resolved, update the draft in place.

If there are no major open questions, ask once: *"Looks good, or do we need to tweak files / criteria / verify?"*

### 2c — Refinements

Accept user edits on file lists / criteria / verify steps. Update the draft in place. **DO NOT re-spawn the task-planner subagent** unless the user explicitly rejects the entire approach — and even then, only once.

---

## STEP 3 — Filename (timestamp + tier + slug)

1. Generate a UTC timestamp with millisecond precision: `YYYYMMDDTHHmmssSSS`.
   Example: `20260523T142301456`
2. Tier from STEP 0: `XS` | `S` | `M` | `L`.
3. Slug: 2–5 kebab-case words from the task title.
4. Final filename:
   ```
   <timestamp>-<TIER>-<slug>.md
   ```
   Example: `20260523T142301456-M-glory-pass-sprint-offer.md`

**No NNN. No folder scanning. No race check.** Timestamp + millisecond is unique per agent instance.

**Edge case** (clock skew or agent retry in the same ms): if the filename already exists, append `-r1`, `-r2`, etc.

The file goes into `backlog/planing/`, **never** `backlog/todo/`.

---

## STEP 4 — Write task file

Pick template based on tier — **unless the task is a PURE workflow-backed scaffold** (STEP 0a case 2), in which case use `_TEMPLATE_WF.md` regardless of tier:

| Case | Template file |
|---|---|
| PURE workflow-backed scaffold | `backlog/_TEMPLATE_WF.md` |
| XS | `backlog/_TEMPLATE_XS.md` |
| S  | `backlog/_TEMPLATE_S.md` |
| M (incl. HYBRID workflow-backed) | `backlog/_TEMPLATE_M.md` |
| L (incl. HYBRID workflow-backed) | `backlog/_TEMPLATE_L.md` |

**Filename tier:** the `<TIER>` in the filename is always the **exec tier** (`XS`/`S`/`M`/`L`) — for WF tasks use the exec tier from the STEP 0a registry. Never put `WF` in the filename; WF-ness lives in the `**Backed by workflow:**` body field so `run-backlog` review-gating stays tier-driven.

**Body tier (source of truth):** every template has a `**Tier:** X` line right under the title. Fill it with the exec tier you chose (must match the `<TIER>` in the filename). This is what `run-backlog` reads first to gate its quality gates — the BACKLOG.md bullet `[Tier]` added later by `/add-to-backlog` is only a mirror. Do not omit this line.

For workflow-backed tasks (pure or hybrid), fill `**Backed by workflow:**` and `**Workflow args:**` with the values resolved in STEP 0a/2.

**Conditional guardrail rule** (applied to M/L using `applicable_guardrails` from task-planner subagent):
- Include guardrail blocks ONLY WHEN the guardrail appears in `applicable_guardrails`.
- For each excluded guardrail, the task-planner subagent must provide a `not_applicable` reason of ≥10 chars. Append these reasons as a line at the end of the task file:
  ```
  **Guardrails skipped:** backend_security (no backend write), android_build (no Editor code touched).
  ```
- If `applicable_guardrails` is missing or the reason is "n/a" / empty / <10 chars → include that guardrail by default. Safer to over-include.

Write the file to `backlog/planing/<filename-from-STEP-3>.md`.

---

## STEP 5 — Quality check (tier-aware)

Run only the checks for the current tier:

### WF — workflow-backed (pure scaffold)
- [ ] `**Backed by workflow:**` names a real file in `.agents/workflows/`.
- [ ] `**Workflow args:**` is in the exact format that workflow's arg parser expects (e.g. `Id: Description`, PascalCase + `Pack` for packages, ID in the correct range for skills).
- [ ] Acceptance criteria include "workflow checklist fully satisfied" + any delta criteria.
- [ ] No contract-affecting `open_questions` remain (skill ID, IAP product-id, gameplay rule the scaffold must satisfy).
- [ ] `**Custom delta:**` is `none` — if it is NOT, this should have been a HYBRID M/L task, not a pure WF task. Re-route.
- (HYBRID tasks run the M/L checks below **plus** the first two checks here.)

### XS — minimal
- [ ] Title describes the specific change (not "improve X").
- [ ] Description is 1 sentence and not ambiguous.
- [ ] No guardrails section (XS cannot trigger any guard by definition).

### S — moderate
- [ ] All XS checks pass.
- [ ] File paths are real (verified via Grep or Glob).
- [ ] At least 1 regression criterion names the related feature.
- [ ] No remaining ambiguity affecting behavior, completion criteria, or verification steps.
- [ ] Does not expand beyond the scope provided by the user; if expansion is needed, the task must be bumped to M/L or ask the user.
- [ ] If there is user input, include the [BOUNDARY] guardrail.
- [ ] If there is a user-facing mutation, include [DOUBLE-SUBMIT] + [LOADING/COOLDOWN].

### M — full
- [ ] All S checks pass.
- [ ] `open_questions` is empty or only contains low-risk implementation details that do not change the outcome.
- [ ] `scope_control` has all fields: broad/not broad, affected areas, out_of_scope, test/regression plan, checkpoints, rollback/fallback.
- [ ] If `scope_control.is_broad_change = true`, there must be a compelling reason, a migration plan if touching data/schema/config/save, and a specific rollback/fallback.
- [ ] `applicable_guardrails` list exists in the draft and matches the included blocks.
- [ ] Each excluded guardrail has a `not_applicable` reason of ≥10 chars listed at the end.
- [ ] Mobile impact — GC alloc / APK size / draw call / save data / localize / backend write / CSV: each axis is evaluated, included, or justified.
- [ ] Verify steps cover (1) happy path, (2) edge case, (3) regression check on the related feature.
- [ ] At least 3 manual verification steps in the `**Required verification steps**` section.

### L — full + phases
- [ ] All M checks pass.
- [ ] Task has a `**Phases:**` section dividing work into ≤4 sequential sub-steps with explicit checkpoints.
- [ ] Risk section details cross-cutting impacts and what could break.
- [ ] Controlled broad changes: each affected area has a checkpoint/regression check; rollback/fallback is clear enough for the user to decide whether to queue the task.

If any check fails, fix the draft before STEP 6.

---

## STEP 6 — Report

Report to the user, in order:
1. **Selected tier** + reason (which signal triggered it). If workflow-backed, also state **Backed by workflow** (`/new-xxx`) + the resolved **Workflow args**, and whether it is **pure** (task-planner skipped — note the token saving) or **hybrid** (task-planner planned the delta only).
2. Task title, priority, and created file path (in `backlog/planing/`).
3. **Pointer**: *"This task is in planing. When you want to queue it for `run-backlog` to run, use `/add-to-backlog` (or say 'add task to backlog')."*
4. **Guardrails skipped** (if any) + reason.
5. **Assumptions made** (if any) so the user can correct them now.
6. **Scope-control summary**: broad/not broad, affected areas, out_of_scope, rollback/fallback if any.
7. Top 3 acceptance criteria so the user can sanity-check the scope.

DO NOT commit. DO NOT modify `BACKLOG.md`. DO NOT create anything in `backlog/todo/`.
