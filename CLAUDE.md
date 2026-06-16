# CLAUDE.md — BlazeSurvivor

This file defines the rules, skills, and workflows available in this project.
Claude MUST read this file at the start of every session.

---

## Rules

All rules are always active. Read the relevant rule file before starting any task.

| Rule | File | Summary |
|------|------|---------|
| Core System | [.agents/rules/core-system.md](.agents/rules/core-system.md) | Use `Utils.cs`, `TimeManager`, `UIManager`. try-catch for external calls only. |
| Code Style | [.agents/rules/code-style.md](.agents/rules/code-style.md) | Naming, regions, UniTask, caching, XML docs. |
| Data Persistence | [.agents/rules/data-persistence.md](.agents/rules/data-persistence.md) | `DataPlayer`, `DataManager`, no Save() in Update, fallback in `SetupDefaultData()`. |
| Third-Party | [.agents/rules/third-party.md](.agents/rules/third-party.md) | DOTween, Odin Inspector, TigerForge events. |
| Output Format | [.agents/rules/output-format.md](.agents/rules/output-format.md) | After any task: output only a list of changed files as clickable links. No summaries, no diffs, no explanations. |

---

## Skills

Skills describe reusable system patterns. Before implementing any feature, scan `.agents/skills/` and read the relevant `SKILL.md` for every matching system.

| Skill | SKILL.md |
|-------|----------|
| Backend Communication | [.agents/skills/backend-communication/SKILL.md](.agents/skills/backend-communication/SKILL.md) |
| Core Extensions | [.agents/skills/core-extensions/SKILL.md](.agents/skills/core-extensions/SKILL.md) |
| CSV Config | [.agents/skills/csv-config/SKILL.md](.agents/skills/csv-config/SKILL.md) |
| Skill CSV Localize | [.agents/skills/skill-csv-localize/SKILL.md](.agents/skills/skill-csv-localize/SKILL.md) |
| Currency Preview Controller | [.agents/skills/currency-preview-controller/SKILL.md](.agents/skills/currency-preview-controller/SKILL.md) |
| Easy Event Manager | [.agents/skills/easy-event-manager/SKILL.md](.agents/skills/easy-event-manager/SKILL.md) |
| Game Systems | [.agents/skills/game-systems/SKILL.md](.agents/skills/game-systems/SKILL.md) |
| Item Preview Controller | [.agents/skills/item-preview-controller/SKILL.md](.agents/skills/item-preview-controller/SKILL.md) |
| Loop List View 2 Padding | [.agents/skills/loop-list-view-2-padding/SKILL.md](.agents/skills/loop-list-view-2-padding/SKILL.md) |
| Notification System | [.agents/skills/notification-system/SKILL.md](.agents/skills/notification-system/SKILL.md) |
| Purchase Manager | [.agents/skills/purchase-manager/SKILL.md](.agents/skills/purchase-manager/SKILL.md) |
| Reward Manager | [.agents/skills/reward-manager/SKILL.md](.agents/skills/reward-manager/SKILL.md) |
| Time Manager | [.agents/skills/time-manager/SKILL.md](.agents/skills/time-manager/SKILL.md) |
| UI Cooldown Time View | [.agents/skills/ui-cooldown-time-view/SKILL.md](.agents/skills/ui-cooldown-time-view/SKILL.md) |
| UI Manager | [.agents/skills/ui-manager/SKILL.md](.agents/skills/ui-manager/SKILL.md) |

---

## Workflows

Workflows are triggered by the user with `/workflow-name [args]`. Read the workflow file before executing.

### GDD Pipeline

| Command | Workflow File | Description |
|---------|--------------|-------------|
| `/gdd-production [file]` | [.agents/workflows/01-gdd-production.md](.agents/workflows/01-gdd-production.md) | Generate Production GDD from concept file. Output → `GDD/Production/`. |
| `/gdd-final [file]` | [.agents/workflows/02-gdd-final.md](.agents/workflows/02-gdd-final.md) | Validate and finalize GDD draft through adversarial audit. Output → `GDD/Final/`. |

### Feature Design Pipeline

| Command | Workflow File | Description |
|---------|--------------|-------------|
| `/01-feature-analysis [gdd_file]` | [.agents/workflows/01-feature-analysis.md](.agents/workflows/01-feature-analysis.md) | Step 1 — Decompose GDD into architecture. Output → `TechSpec/[Name]-Architecture.md`. |
| `/02-tech-spec [arch_file]` | [.agents/workflows/02-tech-spec.md](.agents/workflows/02-tech-spec.md) | Step 2 — Generate full Technical Specification with audit. Output → `TechSpec/[Name]-TechSpec.md`. |
| `/03-implementation-mapping [techspec_file]` | [.agents/workflows/03-implementation-mapping.md](.agents/workflows/03-implementation-mapping.md) | Step 3 — Generate Implementation Mapping and `/new-feature` execution commands. |

### Code Generation

| Command | Workflow File | Description |
|---------|--------------|-------------|
| `/new-feature [FeatureName: Description]` | [.agents/workflows/new-feature.md](.agents/workflows/new-feature.md) | Create complete feature scaffold in `Assets/_Game/2.BUS/Features/`. |
| `/new-package [PackageName: Description]` | [.agents/workflows/new-package.md](.agents/workflows/new-package.md) | Create IAP Package feature. PackageName must end with `Pack`. |
| `/new-skill [SkillId: Description]` | [.agents/workflows/new-skill.md](.agents/workflows/new-skill.md) | Create player skill (ID 1–6999). Output → `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill[Id]/`. |
| `/new-enemy-skill [SkillId: Description]` | [.agents/workflows/new-enemy-skill.md](.agents/workflows/new-enemy-skill.md) | Create enemy/boss skill (ID 6000–6999). |
| `/new-ui [FeatureName]` | [.agents/workflows/new-ui.md](.agents/workflows/new-ui.md) | Create UI prefab from `FeatureTempate.prefab` using unityMCP. |
| `/new-class` | [.agents/workflows/new-class.md](.agents/workflows/new-class.md) | Create new class following `FeatureBaseController` conventions. |

### Code Quality

| Command | Workflow File | Description |
|---------|--------------|-------------|
| `/format-code [ClassName or path]` | [.agents/workflows/format-code.md](.agents/workflows/format-code.md) | Format code, sort regions/methods, add XML summaries. |
| `/review-code [feature_name]` | [.agents/workflows/code-review.md](.agents/workflows/code-review.md) | Technical code review of a completed feature. Output in Vietnamese. |
| `/tester [feature_name]` | [.agents/workflows/tester.md](.agents/workflows/tester.md) | Generate and run test cases from GDD Final + TechSpec. Output → `TechSpec/[Name]-TestReport.md`. |
| `/qa-review` | [.agents/workflows/qa-review.md](.agents/workflows/qa-review.md) | Full QA audit: Traceability, Test Coverage, Design Invariants. Output → `QA/[Name]-QAReport.md`. |

### Git

| Command | Workflow File | Description |
|---------|--------------|-------------|
| `/push [prefix]` | [.agents/workflows/push.md](.agents/workflows/push.md) | Stage, commit with AI-generated message, and push. |
| `/build [prefix]` | [.agents/workflows/build.md](.agents/workflows/build.md) | Commit and push with build flags `-fb -fu -fs`. Pushes empty commit if no changes. |

---

## Autonomous Backlog System

Cơ chế thực thi task tự động dựa trên backlog split-file (token usage phẳng dù backlog lớn cỡ nào). Index `BACKLOG.md` ở repo root; chi tiết từng task nằm trong `backlog/{planing,todo,in-progress,done}/`. Format task: dùng tier-specific template (`backlog/_TEMPLATE_XS/S/M/L.md`) hoặc `backlog/_TEMPLATE_WF.md` cho task workflow-backed — xem index tại `backlog/_TEMPLATE.md`.

**Task lifecycle:** `planing → todo → in-progress → done`

**Workflow-backed routing (hybrid):** khi intent là scaffold thuần khớp một `/new-*` workflow (`/new-feature`, `/new-package`, `/new-skill`, `/new-enemy-skill`, `/new-ui`, `/new-class`), `/planing-task` BỎ QUA task-planner subagent (tiết kiệm ~15–25K token) và ghi thin-spec `_TEMPLATE_WF.md` với field `**Backed by workflow:**` + `**Workflow args:**`. Khi thực thi, `/run-backlog` nạp đúng workflow đó (STEP 5.0) thay vì implement free-form. Task lai (scaffold + logic custom) dùng template M/L bình thường nhưng task-planner chỉ plan phần delta, vẫn kèm `**Backed by workflow:**`. WF KHÔNG phải tier — tier thật vẫn nằm trong filename để review-gating của run-backlog không đổi.

| Command | Skill File | Description |
|---------|-----------|-------------|
| `/planing-task [intent]` | [.agents/skills/planing-task/SKILL.md](.agents/skills/planing-task/SKILL.md) | Triage workflow-backed / XS/S/M/L → spawn task-planner subagent (M/L non-scaffold; hybrid plan delta) → ghi `backlog/planing/<timestamp>-<TIER>-slug.md`. Parallel-safe, KHÔNG touch BACKLOG.md. |
| `/add-to-backlog` | [.agents/skills/add-to-backlog/SKILL.md](.agents/skills/add-to-backlog/SKILL.md) | List planing tasks → user pick 1/nhiều/all → git mv planing→todo, assign NNN, update BACKLOG.md. Serial operation, không race condition. |
| `/run-backlog` | [.agents/skills/run-backlog/SKILL.md](.agents/skills/run-backlog/SKILL.md) | Pick task TODO đầu → branch `agent/dev` (từ `Android/Release`) → implement → deterministic preflight → 3 quality gates (review + security khi sensitive, song song; verify) với auto-fix max 2 rounds mỗi gate, fix rounds dùng delta diff khi đủ context → mark DONE → commit + push (KHÔNG tạo PR). Khi TODO rỗng → ghi `PAUSED` vào `.agents/state` + commit. |

**Subagents dùng cho `/run-backlog`:**

| Agent | File | Role | Model | Spawn khi |
|-------|------|------|-------|-----------|
| `code-reviewer` | [.agents/agents/code-reviewer.md](.agents/agents/code-reviewer.md) | Review diff theo conventions BlazeSurvivor (FeatureBaseController, UIManager, UniTask, TigerForge, DOTween, localize, magic number). JSON verdict pass/warn/block. | opus | Mọi task |
| `security-auditor` | [.agents/agents/security-auditor.md](.agents/agents/security-auditor.md) | Audit threat model game-specific: credential leak, backend write bypass (Cloudflare Worker), IAP integrity, save tampering, cross-user data, anti-cheat, localize injection. JSON verdict. | opus | Khi diff touches `Backend*`, `Supabase*`, `Cloudflare*`, `Purchase*`, `IAP*`, `DataPlayer*`, `SaveData*`, `Auth*`, `Leaderboard*`, `AntiCheat*`, hoặc file có credential pattern |
| `qa-verifier` | [.agents/agents/qa-verifier.md](.agents/agents/qa-verifier.md) | Cross-check từng item trong "Tiêu chí hoàn thành" của task spec với diff — đảm bảo không criterion nào bị silently skip. Output `manual_verify_steps` cho user. | sonnet | Mọi task (sau khi review pass) |

**Loop chạy thủ công khi muốn:**
```powershell
powershell -ExecutionPolicy Bypass -File .agents/scripts/run-backlog-loop.ps1
```
Loop chạy `/run-backlog` lặp đi lặp lại trong process Claude headless (mỗi iter là fresh context), dừng khi backlog rỗng (`.agents/state` = `PAUSED`) / REVIEW_BLOCKED / VERIFY_BLOCKED / max iterations.

**Deterministic preflight cho `/run-backlog`:**
```powershell
powershell -ExecutionPolicy Bypass -File .agents/scripts/backlog-preflight.ps1 -Pretty
```
Preflight đọc `git diff --staged`, xuất JSON findings có `severity` + `confidence`, và bắt các rule cứng trước khi spawn LLM reviewers (ví dụ `DateTime.Now`, coroutine mới, `PlayerPrefs`, direct Supabase write, credential pattern).

**`.claude/` dùng directory junction đến `.agents/`** — không cần sync sau khi sửa file. Chỉ cần chạy một lần sau khi clone repo (junction không được lưu trong git):
```powershell
powershell -ExecutionPolicy Bypass -File .agents/scripts/sync-to-claude.ps1
```

**Branch model:**
- `agent/dev` luôn branch từ `Android/Release` (không phải `main`).
- `/run-backlog` chỉ push lên `agent/dev`, **không** tạo PR.
- User merge tay `agent/dev → Android/Release` sau khi chạy manual verify steps trong DONE summary.

**Known limitations:**
- `qa-verifier` chỉ làm static analysis (Unity không có CLI runtime exerciser). Manual verify steps trong task spec + DONE summary là cứu cánh — user PHẢI chạy trước khi merge.
- Không có CLI compile check (Unity compile chỉ qua Editor). Rely on 3 quality gates + manual verify để bắt lỗi.

---

## Full Feature Ship Pipeline

```
/gdd-production ──► /gdd-final
                         │
                         ▼
              /01-feature-analysis
                         │
                         ▼
                  /02-tech-spec
                         │
                         ▼
            /03-implementation-mapping
                         │
                         ▼
              /new-feature [from mapping]
                         │
                         ▼
                     /tester ──► FAIL ──► fix ──► /tester
                         │
                       PASS
                         │
                         ▼
                   /qa-review ──► REJECTED ──► fix ──► /qa-review
                         │
                      APPROVED
                         │
                         ▼
                      /build
```
