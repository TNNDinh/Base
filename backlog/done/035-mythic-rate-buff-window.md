### [MEDIUM] TalentPackages: MythicChanceUp rate-bonus buff window 24h

**Tier:** M

**Completed on:** 2026-06-06

**Fix Summary:** Added `mythicChanceBuffEndTimestamp` to `PlayerTalentPackagesData` with `SetupDefaultData` fallback, plus stacking helper `OnMythicChanceUpPurchased` and read helpers (`IsMythicChanceUpActive`, `GetActiveMythicRateBonus`, `GetMythicChanceUpEndTime`) on `TalentPackagesManager`. `MythicChanceUpController` calls the stack helper on purchase. `TalentManager.RollingTalentId` invokes a new `ApplyMythicChanceUpBonus` that shifts weight from Common into Mythical proportional to total weight (so CSV `0.02` = +2 percentage points), clamped against `common.rate`. `TalentBuffBadgesController` gets the `MythicChanceUp` badge type and self-listens to `TalentPackPopupClosed` to refresh. CSV + ScriptableObject `mythicRateBonus` corrected from `0.05` to `0.02`.

**Quality gates:**
- Code review: pass (rounds used: 2 — round 1 blocked on a weight-scale mismatch; the fix scales bonus by total weight)
- Security review: skipped (no sensitive files in diff; preflight `sensitive.value=false`)
- QA verify: pass (rounds used: 1)
- Preflight: clean (0 findings)
- Unity compile: 0 errors (Unity MCP port 7891)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Buy mythic_chance_up → buff active 24h, badge hiện countdown.
2. Roll 100 lần khi buff active → đếm Mythical rate cao hơn baseline đúng 2%.
3. Lùi clock 25h → buff expired, badge hide, rate trở về baseline.
4. Buy 2 lần liên tiếp → buff end time = now + 48h.
5. Restart app khi buff active → buff persist.
6. Build APK + test real device.

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
