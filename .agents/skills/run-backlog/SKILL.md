---
description: Autonomous backlog agent for BlazeSurvivor — pick the first task in TODO, implement it, run quality gates (code-reviewer + security-auditor in parallel when sensitive + qa-verifier) with auto-fix max 2 rounds per gate, mark it DONE, and commit + push to agent/dev. DO NOT create PRs.
---

# Run Backlog — Autonomous Task Agent

You are an autonomous development agent and the **orchestrator** of a multi-agent pipeline for the BlazeSurvivor project (Unity, C#, mobile Survivor game). Task: pick the first task from the backlog, implement it, pass quality gates by delegating to subagents, mark it DONE, and commit + push to the `agent/dev` branch.

Follow these steps **precisely**.

The backlog uses a **split-file layout** to keep token usage flat:
- `BACKLOG.md` = short index (the only file you read for the "directory")
- `backlog/planing/` = drafted-but-not-queued tasks; **ignore** (managed by `/planing-task` + `/add-to-backlog`)
- `backlog/todo/NNN-slug.md` = one file per queued task (full details)
- `backlog/in-progress/NNN-slug.md` = task currently in progress
- `backlog/done/NNN-slug.md` = completed tasks (summary)

You read the index + **exactly one** task file — never scan all tasks.

Pipeline orchestration:
```
[1] PICK     → read index, pick task, move todo → in-progress
[2] BRANCH   → switch to agent/dev (branch from Android/Release if it doesn't exist yet)
[3] CONTEXT  → read CLAUDE.md + .agents/rules/* + task file + relevant code
[4] IMPLEMENT→ write code, git add (DO NOT commit yet)
[5] REVIEW   → run deterministic preflight, then spawn code-reviewer + (security-auditor IF sensitive files) in parallel
             → auto-fix max 2 rounds if blocked; fix rounds use preflight + delta diff when enough context is provided
[6] VERIFY   → spawn qa-verifier; auto-fix max 2 rounds if failed; final preflight before DONE
[7] DONE     → move in-progress → done, write summary with all 3 gate verdicts
[8] SHIP     → commit + push to agent/dev (DO NOT create a PR)
[9] REPORT   → summarize for user, including manual verification steps
```

---

## STEP 1 — Read index and pick task

Read `BACKLOG.md` only. Then:

- If there is a task under `## IN PROGRESS` → **resume** that task. Read the corresponding file in `backlog/in-progress/`.
- Else if there is at least one entry under `## TODO` → pick the **first entry** (topmost). Note the file path (e.g., `backlog/todo/001-foo-bar.md`).
- Else (no IN PROGRESS, no TODO) → backlog is empty. Run the **self-pause flow**:
  1. Write the string `PAUSED` into `.agents/state`
  2. Commit and push this file to `agent/dev`:
     ```bash
     git add .agents/state
     git commit -m "chore: pause agent — TODO is empty"
     git push origin agent/dev
     ```
  3. Stop and output: `TODO is empty — agent paused. Add tasks via /planing-task then /add-to-backlog, then re-run.`

Then read **exactly one** identified task file. DO NOT read other task files.

Extract from the task file:
- Task title and priority
- **Task tier** — store as `$TASK_TIER` (one of `XS` / `S` / `M` / `L`), used for tier-gated reviewer spawning in STEP 6. Resolve it in this order:
  1. The `**Tier:** X` line in the task body (source of truth — read it from the in-progress file). Use this if present.
  2. Else the **second** bracket of the BACKLOG.md bullet `- [PRIORITY] [Tier] [Title](...)` — the first bracket is the **priority** (`HIGH`/`MEDIUM`/`LOW`), NOT the tier; the tier is the bracket whose value is `XS`/`S`/`M`/`L`.
  3. Else (neither found — legacy task) default to `M` and note `tier: defaulted to M (not declared)` in the DONE summary. Never infer the tier from the priority.
- **Backed by workflow** — if the task body has a `**Backed by workflow:** /new-xxx` line, store `$WF_CMD = /new-xxx` and `$WF_ARGS` from the `**Workflow args:**` line, plus `**Custom delta:**`. This routes implementation through STEP 5.0 (workflow-backed shortcut). If absent, `$WF_CMD = none` (normal free-form implement).
- **Description** (what to do and why)
- **Context & Constraints**
- **Related files** (files to read first)
- **Completion criteria** (exit conditions)
- **Required verification steps after loop stops (manual)** — will be copied verbatim into the DONE summary for the user.

---

## STEP 2 — Switch to agent/dev branch

Before touching code, get on `agent/dev` with the latest changes:

```bash
git fetch origin
```

Check if `agent/dev` exists on the remote:
```bash
git branch -r | grep origin/agent/dev
```

- If it **exists**:
  ```bash
  git checkout agent/dev
  git pull origin agent/dev
  ```

- If it **does not exist yet**:
  ```bash
  git checkout Android/Release
  git pull origin Android/Release
  git checkout -b agent/dev
  ```

> BlazeSurvivor branch model: agent/dev is always branched from `Android/Release` (not `main`). The user manually merges `agent/dev -> Android/Release` after running manual verification steps.

---

## STEP 3 — Mark IN PROGRESS

Make **two** updates (will go into the same commit in STEP 8):

1. **Move task file**: `git mv backlog/todo/<NNN-slug>.md backlog/in-progress/<NNN-slug>.md`
   (preserve git history; do not copy-and-delete)

2. **Edit `BACKLOG.md`**:
   - Remove the picked entry from `## TODO`. Renumber the remaining entries if needed.
   - Under `## IN PROGRESS`, replace `- (none)` with: `- [PRIORITY] [Title](backlog/in-progress/<NNN-slug>.md)`

Do this **before** writing any code.

---

## STEP 4 — Understand context

Before writing code:
1. Read `CLAUDE.md` — understand project rules, skills, and workflows.
2. Read the files in `.agents/rules/` — `code-style.md`, `core-system.md`, `data-persistence.md`, `third-party.md`. (`output-format.md` is only for text responses, do not apply it in this autonomous loop.)
3. Read `SKILL.md` files in `.agents/skills/` that correspond to the system being touched (see mapping in `.agents/agents/code-reviewer.md` under "Skill-specific conventions").
4. Read the files listed in the **Related files** of the task.
5. Read other necessary files to understand the surrounding context.

### CodeGraph — use BEFORE Grep/Read for code exploration

This project has a CodeGraph MCP index (`mcp__codegraph__*` tools) pre-indexing 1900+ files. Use it **instead of** Grep or Read loops whenever you need structural information:

| What you need | Tool |
|---|---|
| Find where a class/method is defined | `codegraph_search` |
| Understand what a class does + who calls it | `codegraph_context` |
| Read several related files' source at once | `codegraph_explore` |
| Check what a method calls (detect missing dependency, wrong call) | `codegraph_callees` |
| Trace a flow from trigger → output (e.g. button → save) | `codegraph_trace` |
| List files under a directory | `codegraph_files` |

**Rules:**
- NEVER Grep for a class/method name — `codegraph_search` is faster and returns kind + location + signature.
- NEVER chain multiple Read calls across different files when `codegraph_explore` returns them grouped.
- Only use Grep for **literal string content**: hardcoded text, localize key strings, CSV values, log messages.

DO NOT skip this step. BlazeSurvivor conventions are very strict — violations will be blocked by the code-reviewer in STEP 5.

---

## STEP 5 — Implement task

### 5.0 — Workflow-backed shortcut (run FIRST if `$WF_CMD != none`)

If STEP 1 found a `**Backed by workflow:**` line, the scaffold is specified deterministically by a `/new-*` workflow — do NOT re-derive it free-form.

1. **Read the workflow file inline**: `.agents/workflows/<name>.md` (e.g. `new-skill.md`). Follow its steps **inline as instructions** — do NOT invoke it as a slash command (you are already mid-orchestration; the Skill tool would fork the flow). Read any reference files / docs the workflow points to (e.g. `FeatureBaseController.cs`, `skill-functions-*.md`, the example features it names).
2. **Execute the workflow** using `$WF_ARGS` as its `{{args}}` / argument input. Generate exactly the files, registrations, and conventions the workflow prescribes (controller/manager, `PlayerDataManager`/`CsvAssetDir`/`DataManagerAutoGenerate` registrations, the right CSVs, naming rules, ID ranges, etc.). Honor every "DO NOT" the workflow states (e.g. enemy skills do NOT touch `SkillAffectConfig.csv`/`SkillInfo.csv`).
3. **Apply the `**Custom delta:**`** from the task body (the logic/wiring/balance beyond the scaffold). For a pure scaffold the delta is `none`.
4. Then continue with the normal rules below (conventions, no extra features) and proceed to staging (5a) + compile check (5b).

The workflow's own CHECKLIST is part of the acceptance criteria — make sure every item is satisfied before staging. Quality gates (STEP 6/7) still run in full per `$TASK_TIER`.

If `$WF_CMD = none`, skip this section and implement free-form below.

---

Write code to fulfill the task. Rules:
- Follow exactly the conventions in `.agents/rules/`:
  - Inherit `FeatureBaseController` for UI features, `BaseNotification` for notifications.
  - Use `UIManager.Show/Hide` instead of `SetActive`.
  - Use `TimeManager` instead of `DateTime.Now`.
  - Use `UniTask` instead of `Coroutine`/`Task`. NO `async void`.
  - Save data using `DataPlayer` via `PlayerDataManager.[Module]`; include a `SetupDefaultData()` fallback when adding fields.
  - Use `TigerForge` + `EventName` constants for cross-system events.
  - DOTween: `OnComplete`/`Kill`; UI tweens must use `SetUpdate(true)`.
  - Localize all user-facing text.
  - Magic numbers → CSV config or `SCREAMING_CONST`.
- No new abstractions, no extra features beyond the task spec.
- No comments unless the WHY is non-obvious.
- Do not hardcode API keys, secrets, or tokens.
- Backend writes must go through Cloudflare Workers; reads can directly access Supabase with the anon key.

**There is no `npm run lint` in a Unity project.** Compilation is only checked when the user opens the Editor. Rely on the quality gates below to catch errors.

When implementation is done, **stage** all changes:
```bash
git add -A
```

**Do not commit yet.** Quality gates run on the staged diff. Commit only after all gates pass.

### 5b — Unity compile check (3-tier, mandatory)

After staging, attempt compile verification in order. Stop at the first tier that **runs successfully** (regardless of whether it finds errors or not). Only skip if **all 3 tiers cannot run**.

For any tier that runs and finds errors, enter the fix loop before trying the next tier.

**Fix loop (shared across all tiers, max 2 rounds):**
1. Read the error output and fix the code.
2. `git add -A` to re-stage.
3. Re-run the same tier's compile check.
4. If errors remain after 2 rounds → output exactly:
   `COMPILE_BLOCKED — Unity compilation errors remain after 2 fix rounds. Manual intervention required.`
   DO NOT proceed. Stop.

---

**Tier 1 — Unity Editor MCP (instant)**

```
mcp__unity__unity_get_compilation_errors
```

- **No errors** → proceed to STEP 6.
- **Errors returned** → enter fix loop. If COMPILE_BLOCKED → stop.
- **Tool unavailable (Editor not open)** → proceed to Tier 2.

---

**Tier 2 — dotnet build (~10–40 s)**

```powershell
dotnet build BlazeSurvivor.sln --nologo -v q 2>&1
```

Parse stdout/stderr for lines containing `error CS`.

- **No `error CS` lines** → proceed to STEP 6.
- **`error CS` lines found** → enter fix loop. If COMPILE_BLOCKED → stop.
- **`dotnet` not found / non-compile exit (e.g., .sln stale, SDK mismatch)** → proceed to Tier 3.

---

**Tier 3 — Unity batch mode (~60–180 s)**

Get Unity install path:
```
mcp__unity__unity_hub_list_editors  →  pick version matching this project
```

Run:
```powershell
$unityExe = "<path from hub>/Editor/Unity.exe"
$logFile  = ".agents/tmp/backlog/unity-compile.log"
New-Item -ItemType Directory -Path .agents/tmp/backlog -Force | Out-Null
& $unityExe -batchmode -nographics -projectPath (Resolve-Path .) -logFile $logFile -quit
Get-Content $logFile | Select-String "error CS"
```

- **No `error CS` lines in log** → proceed to STEP 6.
- **`error CS` lines found** → enter fix loop. If COMPILE_BLOCKED → stop.
- **Unity.exe not found / process fails for non-compile reason** → SKIP.

---

**SKIP** (only when all 3 tiers cannot run):
Note `compile-check: skipped (all 3 methods unavailable)` in the DONE summary Quality gates section. Proceed to STEP 6.

> **Rule:** Skip only when the compile check *cannot run*. `COMPILE_BLOCKED` only when the check *runs and finds errors* that survive 2 fix rounds.

---

## STEP 6 — Quality Gate: Code Review + Security Review (parallel when sensitive)

**Purpose:** Before committing, have an independent reviewer check the diff against the task spec + audit security if the task touches a sensitive surface.

### 6a. Capture staged diff

```bash
git diff --staged --name-only        # list changed files
git diff --staged                    # full diff
```

If the diff is empty (no changed files):
- Output: `NO_CHANGES — implementation produced no diff. Task may already be complete or implementation skipped.`
- Stop. DO NOT commit. The user needs to manually review if the task setup was incorrect.

### 6b. Run deterministic preflight before LLM reviewers

Before spawning any LLM reviewers, run a deterministic preflight on the staged diff:

```powershell
powershell -ExecutionPolicy Bypass -File .agents/scripts/backlog-preflight.ps1 -Pretty
```

The preflight output is a JSON containing:
- `summary.has_blocking_definite`: whether there is a critical finding based on hard rules.
- `summary.definite_critical_count`: the number of critical findings that can be fixed before LLM review.
- `findings[]`: each finding contains `rule`, `severity`, `confidence`, `file`, `line`, `evidence`, `suggestion`.
- `sensitive.value` + `sensitive.reasons[]`: used as input for the security-auditor decision.

Decision:
- If `summary.has_blocking_definite = true` and `summary.definite_critical_count <= 5`:
  1. Fix findings with `severity=critical` + `confidence=definite` using orchestrator reasoning. DO NOT blind grep-replace.
  2. `git add -A`
  3. Re-run preflight.
  4. Repeat for a maximum of 2 preflight-fix rounds before spawning reviewers.
- If `summary.definite_critical_count > 5` or after 2 preflight-fix rounds `has_blocking_definite` remains `true`:
  - Print a clear report containing all remaining definite critical findings.
  - Output exactly: `PREFLIGHT_BLOCKED — deterministic critical findings require manual intervention before LLM review.`
  - DO NOT commit. DO NOT proceed. Stop.
- Findings with `confidence=contextual` DO NOT automatically block reviewers. Paste the raw preflight JSON into the reviewer prompt to let the reviewer/qa-verifier decide based on context.

After the preflight-fix loop, capture again:

```bash
git diff --staged --name-only
git diff --staged
```

### 6c. Detect sensitive files

Check if any file in the diff matches the patterns below (case-insensitive):

- `Assets/_Game/**/Backend*`, `*Supabase*`, `*Cloudflare*`, `*Worker*`
- `Assets/_Game/**/Purchase*`, `*IAP*`, `*Receipt*`
- `Assets/_Game/**/DataPlayer*`, `*SaveData*`, `*PlayerPrefs*`, `*Persistence*`
- `Assets/_Game/**/Auth*`, `*Login*`, `*Token*`, `*Session*`
- `Assets/_Game/**/Leaderboard*`, `*Ranking*`, `*Social*`
- `Assets/_Game/**/AntiCheat*`, `*Validation*`, `*Integrity*`
- New files containing strings that look like credentials (regex `[A-Z0-9_]{3,}_(KEY|SECRET|TOKEN|PASSWORD)`)
- `*.env*`, `*.config`, `*Secrets*`, `*Credential*`

Set `$SENSITIVE = true` if any pattern matches OR if the preflight JSON has `sensitive.value = true`, else `false`.

### 6d. Spawn reviewer subagent(s) — tier-gated

Read `$TASK_TIER` extracted in STEP 1 from the BACKLOG.md bullet.

---

**Tier XS — skip all LLM reviewers**

Preflight + compile-check (STEP 5b) are sufficient for zero-logic tasks (CSV tweaks, constant updates, dead code removal). No code-reviewer, no security-auditor, no qa-verifier.

Generate `manual_verify_steps` directly from the task spec's **Required verification steps** section. Proceed directly to STEP 8 (Mark DONE).

Quality gates entry for DONE summary:
```
- Code review: skipped (XS tier)
- Security review: skipped (XS tier)
- QA verify: skipped (XS tier)
```

---

**Tier S — lightweight review, no qa-verifier**

Spawn **`code-reviewer`** with `model: "sonnet"`. Do NOT spawn security-auditor or qa-verifier.

```
Agent({
  description: "Code review backlog task (S tier)",
  subagent_type: "code-reviewer",
  model: "sonnet",
  prompt: <<see prompt body below>>
})
```

→ `pass` / `warn` → proceed to STEP 8. Generate `manual_verify_steps` from the task spec's **Required verification steps** section directly.
→ `block` → auto-fix loop (max 2 rounds, re-spawn with `model: "sonnet"`), then STEP 8.

---

**Tier M / L — full pipeline**

Always spawn the **`code-reviewer`** subagent (model: opus, default). If `$SENSITIVE = true`, spawn the **`security-auditor`** in the **same message** (parallel tool-use block) to run them in parallel.

**Code Reviewer:**
```
Agent({
  description: "Code review backlog task",
  subagent_type: "code-reviewer",
  prompt: <<see below>>
})
```

**Security Auditor** (only when `$SENSITIVE = true`):
```
Agent({
  description: "Security audit backlog task",
  subagent_type: "security-auditor",
  prompt: <<see below>>
})
```

Prompt body (applies to S / M / L tiers):
> TASK SPEC (the contract the implementer must fulfill):
> ```
> <paste full content of backlog/in-progress/<NNN-slug>.md>
> ```
>
> PREFLIGHT JSON (`.agents/scripts/backlog-preflight.ps1 -Pretty` after all preflight-fix rounds):
> ```json
> <paste full preflight JSON>
> ```
>
> STAGED DIFF (`git diff --staged`):
> ```
> <paste full diff>
> ```
>
> Review according to the instructions in the agent definition and return a JSON verdict.

**NOTE (M/L only):** Spawn both subagents in **one tool-use block** (multiple Agent calls in the same response) to run them in parallel. DO NOT run them sequentially.

### 6e. Read verdicts and decide

Once all reviewers return, parse the JSON.

- **All are `pass` or `warn`** → proceed to STEP 7 (Verify).
- **Any is `block`** (code-reviewer) OR **any is `block`** (security-auditor) → enter the **auto-fix loop**:

**Auto-fix loop (max 2 rounds):**

- **Round 1**:
  1. Read all `block` and `critical` findings from EVERY reviewer that returned a block.
  2. Capture the current staged diff snapshot before fixing:
     ```powershell
     New-Item -ItemType Directory -Path .agents/tmp/backlog -Force | Out-Null
     git diff --staged > .agents/tmp/backlog/review-before.diff
     ```
  3. Fix the code yourself (orchestrator = implementer).
  4. `git add -A` to re-stage.
  5. Re-run preflight:
     ```powershell
     powershell -ExecutionPolicy Bypass -File .agents/scripts/backlog-preflight.ps1 -Pretty
     ```
     If `has_blocking_definite = true` remains, fix definite critical findings before re-spawning reviewers (max 2 preflight-fix rounds as in STEP 6b).
  6. Capture the current diff and delta prompt input:
     ```powershell
     git diff --staged > .agents/tmp/backlog/review-after.diff
     git diff --no-index -- .agents/tmp/backlog/review-before.diff .agents/tmp/backlog/review-after.diff
     ```
     `git diff --no-index` may return exit code `1` when there is a diff; this is expected, not a failure.
  7. Re-spawn the same reviewers (in parallel if both were spawned initially) with:
     - Previous blocking findings JSON.
     - Updated preflight JSON.
     - Delta diff between `review-before.diff` and `review-after.diff`.
     - Full staged diff only if the delta lacks enough context or the reviewer needs to verify side effects.

- **Round 2**: same as Round 1 if reviewers still return `block`.

- **After Round 2** if still `block`:
  - Print a clear report for the user containing:
    - Each remaining `block`/`critical` finding from each reviewer (file, line, issue, suggestion)
    - What was fixed in Rounds 1 and 2
    - Current `git status` and staged diff size
  - Output exactly: `REVIEW_BLOCKED — manual intervention required. Run /run-backlog again after fixing, or move task back to backlog/todo/ to abandon.`
  - DO NOT commit. DO NOT proceed. Stop.

---

## STEP 7 — Quality Gate: Verify

**Purpose:** Confirm that the code has resolved EVERY item in the "Completion criteria", not just passed convention checks.

### 7a. Spawn qa-verifier subagent

```
Agent({
  description: "Verify backlog implementation",
  subagent_type: "qa-verifier",
  prompt: <<see below>>
})
```

Prompt body:
> TASK SPEC (focus especially on "Completion criteria" with tags [PATTERN], [UI], [TIME], [SAVE], [ASYNC], [LOCALIZE], [EVENT], [DOTWEEN], [DOUBLE-SUBMIT], [LOADING/COOLDOWN], [BOUNDARY], [PERSIST-RESTART], [MOBILE-PERF], [BACKEND-SECURITY], [CSV-CONFIG], [VERIFY]; and the section "Required verification steps after loop stops (manual)"):
> ```
> <paste full content of backlog/in-progress/<NNN-slug>.md>
> ```
>
> PREFLIGHT JSON (`.agents/scripts/backlog-preflight.ps1 -Pretty` after all review-fix rounds):
> ```json
> <paste latest preflight JSON>
> ```
>
> STAGED DIFF (`git diff --staged`):
> ```
> <paste full diff>
> ```
>
> Run verification according to the instructions in the agent definition and return a JSON verdict + criteria_check + manual_verify_steps.

### 7b. Read verdict and decide

- **`pass`** → proceed to STEP 8 (Mark DONE).
- **`warn`** → proceed to STEP 8 but note `warn` findings in the DONE summary.
- **`fail`** → enter the **auto-fix loop** (same shape as STEP 6d, max 2 rounds):
  - Read `missed_criteria`.
  - Capture `git diff --staged > .agents/tmp/backlog/verify-before.diff`.
  - Fix the code, `git add -A`.
  - Re-run preflight. If there are definite critical findings, fix them before re-spawning qa-verifier.
  - Capture `git diff --staged > .agents/tmp/backlog/verify-after.diff`.
  - Re-spawn qa-verifier with previous `missed_criteria`, latest preflight JSON, delta diff between before/after, and full staged diff only when final context is needed.
  - After Round 2 if still `fail`: print a clear report and exit with:
    `VERIFY_BLOCKED — manual intervention required. Run /run-backlog again after fixing.`
  - DO NOT commit.

### 7c. Capture manual verify steps

The QA-verifier output has a `manual_verify_steps` field — a list of steps the user must run manually. Capture this list exactly to paste into the DONE summary in STEP 8 and the REPORT in STEP 9. DO NOT modify or shorten it.

### 7d. Final deterministic preflight before DONE

Before moving the task to DONE, run preflight one last time on the full staged diff:

```powershell
powershell -ExecutionPolicy Bypass -File .agents/scripts/backlog-preflight.ps1 -Pretty
```

- If `summary.has_blocking_definite = false` → proceed to STEP 8.
- If `summary.has_blocking_definite = true` → fix definite critical findings, `git add -A`, and re-run qa-verifier if the fix might affect completion criteria. If it cannot be resolved cleanly after 2 rounds, stop with:
  `PREFLIGHT_BLOCKED — deterministic critical findings require manual intervention before DONE.`

---

## STEP 8 — Mark DONE

Make **two** updates (will go into the same commit in STEP 9):

1. **Move task file**: `git mv backlog/in-progress/<NNN-slug>.md backlog/done/<NNN-slug>.md`

2. **Edit the moved file**: replace the long task body with a short completion summary. Keep the heading `### [PRIORITY] Title`. Add:
   ```
   **Completed on:** YYYY-MM-DD (commit `<short-sha>` — fill after commit if needed)

   **Fix Summary:** 1–3 sentences summarizing what changed and why.

   **Quality gates:**
   - Code review: <pass|warn> (rounds used: 1|2)
   - Security review: <pass|warn|skipped — no sensitive files> (rounds used if spawned)
   - QA verify: <pass|warn> (rounds used: 1|2)

   **Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
   <copy exact `manual_verify_steps` from qa-verifier output>
   ```
   You can keep the full original body below the summary if history is needed, but the summary is what future readers will scan.

3. **Edit `BACKLOG.md`**:
   - Remove the entry from `## IN PROGRESS`; if empty, put back `- (none)`.
   - DO NOT list completed tasks in `## DONE` of BACKLOG.md — the `backlog/done/` folder is the source of truth.

---

## STEP 9 — Commit and push to agent/dev

Stage and commit all changed files (including `git mv` moves):
```bash
git add -A
git commit -m "<concise commit message max 50 chars>"
```

Format the commit message concisely according to the task. For example:
- `feat: ice boom cooldown ui` (for feature task)
- `fix: notification badge stale on logout` (for bug task)
- `refactor: extract skill csv parser` (for refactor task)

Push to `agent/dev`:
```bash
git push -u origin agent/dev
```

**DO NOT create a PR.** The user manually merges `agent/dev -> Android/Release` after running manual verification steps. This is a BlazeSurvivor convention.

---

## STEP 10 — Report to user

Notify the user:
- Task completed (link to the file in `backlog/done/`)
- Files changed
- Commit message used
- Branch + remote pushed (`agent/dev`)
- **Pipeline summary**: all 3 gate verdicts + rounds used in auto-fix
- **MANUAL VERIFY REMINDER**: specific verification steps from the qa-verifier output, numbered clearly

Example report format:
```
[OK] Completed: backlog/done/001-ice-boom-cooldown.md
Files: 3 changed (Assets/_Game/2.BUS/.../IceBoomController.cs, ...)
Commit: feat: ice boom cooldown ui (a1b2c3d)
Branch: agent/dev (pushed to origin)

Pipeline:
  - Code review: pass (1 round)
  - Security review: skipped (no sensitive files)
  - QA verify: pass (1 round)

[WARN] MANUAL VERIFY REQUIRED before merging agent/dev -> Android/Release:
  1. Open Battle scene, cast IceBoom, confirm cooldown UI displays correctly
  2. Cast twice in rapid succession — the second must be blocked
  3. Regression: other skills (FireBall, ThunderStrike) cooldown UI still works
  4. Build Android APK to test on real device

After verification passes: `git checkout Android/Release && git merge agent/dev`
```

---

## Notes for orchestrator

- **You are both orchestrator and implementer.** Subagents only review/audit/verify. You write the code, you fix bugs from findings, and you make commits.
- **Subagents are stateless across invocations.** Each spawn receives a fresh prompt with the diff and task spec. Do not assume they remember previous rounds.
- **Preflight is a deterministic guard, not a replacement for reviewers.** Only auto-fix findings with `confidence=definite`; findings with `confidence=contextual` must go into the reviewer/qa prompt.
- **Delta diff is only used for fix rounds.** The initial review and final QA/preflight must still have the full staged context to avoid missing side effects.
- **Spawn reviewers in parallel** when both code-reviewer + security-auditor are needed — one tool-use block, multiple Agent calls. DO NOT run sequentially (waste of time).
- **Hard stop conditions** (never bypass):
  - `BACKLOG EMPTY` — no tasks available.
  - `NO_CHANGES` — implementer did not produce a diff.
  - `PREFLIGHT_BLOCKED` — deterministic definite critical findings remain after the preflight-fix limit.
  - `REVIEW_BLOCKED` after Round 2 in STEP 6.
  - `VERIFY_BLOCKED` after Round 2 in STEP 7.
- **No `--ship-anyway` mode.** If the user wants to force-ship a blocked task, they manually resolve the block and re-run the skill.
- **No PR creation.** Unlike admin-ezg, BlazeSurvivor only pushes to agent/dev; the user merges manually after manual verification.
- **No deploy step.** Mobile game builds are done via Unity Editor, no CLI deploy exists.
- **No `npm run lint` equivalent.** Unity projects lack a CLI compilation check. Rely on the 3 quality gates + manual verification.
- **Verifier limitation (Phase 3):** qa-verifier is primarily a static check. It does not exercise the game runtime. The manual verification steps in the task spec + DONE summary are the ultimate safety net — the user MUST run them.
