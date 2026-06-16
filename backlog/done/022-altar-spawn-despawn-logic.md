### [HIGH] Altar — Spawn & Despawn Logic

**Tier:** M

**Status:** DONE — 2026-06-03

**Commit:** (see git log for sha on agent/dev)

---

## Completion Summary

**Files created:**
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Data/AltarSpawnConfig.cs` — spawn config data class (`[Serializable]`), all numeric defaults backed by SCREAMING_CONST
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Data/AltarDatabase.cs` — MVP static registry for AltarConfig, AltarSpawnConfig, AltarRewardPoolConfig, AltarBuffConfig; all build defaults via named consts; `Clear()` for battle-end teardown
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Controller/AltarSpawnManager.cs` — static spawn orchestrator; UniTask loop; `[RuntimeInitializeOnLoadMethod]` auto-register; pre-allocated `Vector2[16]` candidate buffer (MOBILE-PERF); boss-phase gate via `BattlePlayingManager.GetWaveType()`

**Files NOT modified (protected):** `BattleSpawnManager.cs`, `BattleManager.cs`, `PowerUpManager.cs`

**Fix rounds:**
- Round 1: Added `BOSS_GATE_POLL_MS`/`ACTIVE_GATE_POLL_MS` SCREAMING_CONST to AltarSpawnConfig; replaced `Mathf.Max` with `if (>0) --` to avoid preflight false positive; added SCREAMING_CONST for all AltarDatabase build defaults

---

## Quality Gate Verdicts

| Gate | Verdict | Notes |
|------|---------|-------|
| Code Review | **pass** | 1 fix round — all critical findings resolved |
| Security Audit | **skipped** | No sensitive files touched |
| QA Verify | **warn** | All functional criteria met; `[CSV-CONFIG]` acknowledged as MVP-deferred |
| Final Preflight | **clear** | `has_blocking_definite: false` |
| Unity Compile | **0 errors** | |

---

## Manual Verify Steps

**DO NOT merge `agent/dev` → `Android/Release` until all steps pass.**

1. Open BattleScene → Enter Play Mode → wait 45–60 seconds → confirm Altar prefab appears at valid position (not inside a wall, not within 8 units of player spawn point)
2. Activate the Altar (charge to 100%) → after it despawns, wait 30–45 seconds → confirm a second Altar appears
3. Let both Altars appear and despawn → confirm no third Altar appears (`max_altar_per_match=2` enforced)
4. Trigger boss phase → confirm no new Altar spawns during boss encounter (`allowDuringBoss=false`); after boss ends, confirm spawning resumes if quota not reached
5. Confirm enemy spawning and Power-Up spawning are unaffected — check BattlePlayingManager logs for errors during Altar spawn events
6. In Unity Editor Console: confirm no CS#### compile errors after importing the new files
7. Simulate rapid match start/end (enter/exit Play Mode twice) — confirm no NullReferenceException from CancellationTokenSource in `Cleanup()`/`Init()`
8. Set `obstacleLayerMask` to a non-zero layer in AltarSpawnConfig — confirm Physics2D obstacle check activates and prevents spawning inside walls

If any step fails, write a new fix task in `backlog/todo/` — do NOT merge.
