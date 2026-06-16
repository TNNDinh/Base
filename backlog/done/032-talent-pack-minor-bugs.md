### [MEDIUM] TalentPackages: 4 minor bug fixes (Feature reward, Save FreeRoll, closedOffers, purpose)

**Tier:** S

**Completed on:** 2026-06-06 (commit filled at push)

**Fix Summary:** B1 — added an explicit `ResourceTypes.Feature` no-op case (with `Debug.Log`) to `RewardManager.ReceiveAReward` so a CSV pack using resType=6 is no longer silently dropped by the switch. B2 — added `PlayerDataManager.TalentData.Save()` immediately after the FreeRoll decrement in `TalentController.OnFreeRolling` so a crash after a free roll no longer refunds the spent FreeRoll. B3/B4 were resolved as out-of-scope per the task's open questions.

**Quality gates:**
- Code review: pass (rounds used: 1) — 1 minor non-blocking note (optional defensive guard, pre-existing pattern)
- Security review: skipped (S tier; no sensitive files; preflight sensitive=false)
- QA verify: skipped (S tier)
- Preflight: clean (0 findings, has_blocking_definite=false)
- Compile check: ran (Tier 3 Unity batch-mode 6000.3.16f1). Changed files compile clean. Only `error CS` lines are pre-existing and unrelated to this diff (`FirebaseModule/FirebaseLoginManager.cs` — `PlayGamesPlatform` missing, a Google Play Games SDK conditional-compile define not set in this checkout).

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Buy AbilityRollPack → FreeRoll +20 → roll free 5 times → force-kill the app → reopen → FreeRoll = 15 (the spent rolls must persist, not refund).
2. Code review RewardManager: case `Feature` is explicit and does not fall through silently.
3. (Out of scope but check manually after merge): grep `closedAbilityOffersToday` to confirm whether a separate B3/B4 task is needed.
4. [BOUNDARY] In Play Mode, roll free until FreeRoll = 0 → the free button hides correctly and FreeRoll does not decrement below 0.
5. [CONSOLE] Roll free 3 times in the talent flow → no new red errors/warnings in the Console.

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
