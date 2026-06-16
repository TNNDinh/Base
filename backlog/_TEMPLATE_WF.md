# WF Task Template — Workflow-Backed

Use for: a task whose implementation is **already specified deterministically by a `/new-*` workflow** in `.agents/workflows/` (scaffold a new feature / package / skill / enemy-skill / UI / class). The workflow IS the plan — so `/planing-task` does NOT spawn the `task-planner` subagent for these. It only captures the workflow reference, the args, and any custom delta the workflow does not cover.

**Important — tier is orthogonal to WF:**
The filename still carries the real execution tier (`<timestamp>-<TIER>-<slug>.md`, usually `M`, or `L` if cross-cutting). That tier governs **review rigor** in `run-backlog` (which quality gates run). The WF marker only governs that `run-backlog` **loads the workflow first** instead of implementing free-form. A hybrid task (scaffold + extra custom logic) is "tier M, backed by workflow" — see `_TEMPLATE_M.md` / `_TEMPLATE_L.md`, which also accept the `**Backed by workflow:**` field.

Filename: `backlog/todo/NNN-short-slug.md`

---

### [PRIORITY] Short output-focused title (≤10 words)

**Tier:** M
<!-- The EXEC tier (usually M, or L if cross-cutting) — drives run-backlog review-gating. Source of truth; the BACKLOG.md bullet `[Tier]` mirrors it. WF-ness lives in the `**Backed by workflow:**` line below, NOT here. -->

**Backed by workflow:** `/new-skill`
<!-- one of: /new-feature | /new-package | /new-skill | /new-enemy-skill | /new-ui | /new-class -->

**Workflow args:** `15: Skill fires 3 homing bullets`
<!-- the EXACT args string run-backlog will feed the workflow's {{args}} / arg parser -->

**Description:**
1–2 sentences: what is being scaffolded and why. State the gameplay/business rule the scaffold must satisfy.

**Custom delta (beyond the workflow):**
- <or "none — pure scaffold, the workflow output is the complete deliverable">
- <anything the workflow does NOT generate that this task still needs, e.g. "wire the new skill into evolution pool X", "balance value Y in CSV", "extra event Z">

**Completion criteria** (lift the workflow's own checklist, then append delta criteria):
- [ ] Workflow checklist fully satisfied | Verify: run through the workflow's "CHECKLIST" / "FINAL CHECKLIST" section item by item
- [ ] <delta criterion 1, if any> | Verify: ...
- [ ] Compiles in Unity (no CS#### errors) | Verify: open Unity Editor, check Console
- [ ] [CONSOLE] Unity Console has no new red errors or yellow warnings | Verify: Play the relevant scene end-to-end

**Required verification steps after loop stops (manual):**
1. <Step 1 — happy path: open scene X, exercise the scaffolded thing, confirm it works>
2. <Step 2 — the custom delta behaves correctly>
3. <Step 3 — regression: the system the scaffold plugs into (skill pool / IAP list / feature registry) still works>
4. (if needed) Build Android APK, test on a real device

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
