### [MEDIUM] TalentPackages: DoubleRerollBoost — 10 FreeReroll + double Mythic stacking 24h

**Tier:** M

**Completed on:** 2026-06-06

**Fix Summary:** Added `FreeReroll` field to `PlayerTalentData` (default 0, consumed before Gem fallback in `TalentRollingController.OnRefresh`), added stacking 24h buff window timestamp `doubleRerollBuffEndTimestamp` on `PlayerTalentPackagesData` driven by `TalentPackagesManager.OnDoubleRerollBoostPurchased`, and wired `TalentManager.GetRarityBonus` through `GetRerollStackingMultiplier()` so the rarity bonus is x2 while the buff is active. CSV `free_rerolls` updated 5 -> 10, badge slot view extended with optional counter, and `TalentBuffBadgesController` now resolves the `DoubleReroll` badge state + counter.

**Quality gates:**
- Code review: pass (rounds used: 1) — 3 minor non-blocking findings (badge counter refresh cadence, Text vs TMP_Text, pre-existing reroll spam guard).
- Security review: skipped — no sensitive surface (preflight `sensitive.value=false`).
- QA verify: pass (rounds used: 1) — all 12 completion criteria met or noted as unverifiable static (compile + console).
- Preflight: 1 contextual finding (child component `SetActive` inside badge slot, acceptable per preflight suggestion); no definite blocking findings.
- Unity compile (MCP): 0 errors.

**Manual verify steps (USER MUST RUN before merging agent/dev -> Android/Release):**
1. Buy DoubleRerollBoost -> confirm FreeReroll counter shows 10 and buff badge appears with 24h countdown.
2. Reroll 10 times in the Talent selection screen -> confirm no Gem is charged and FreeReroll counter decrements down to 0.
3. Reroll an 11th time -> confirm Gem is charged as before and the reroll cost label switches back from `#free` to Gem cost.
4. While buff is active, log/inspect `TalentManager.RarityBonus` value vs a baseline run without the buff -> confirm the active value is exactly 2x baseline.
5. Cheat clock forward 25h -> confirm buff badge hides, `GetRarityBonus` stacking returns to baseline, and stale counter clears on next popup open.
6. With FreeReroll = 5, force-quit and relaunch the app -> confirm FreeReroll persists as 5 and buff end timestamp persists.
7. Tap reroll button very rapidly (double-submit check) -> confirm only one reroll resolves per tap (existing `UIManager.EnableTouch(false)` inside `StartAnim` should protect).
8. Build an Android APK and re-run steps 1-7 on a real device.

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.

**Follow-up suggestions (non-blocking, code reviewer findings):**
- Consider triggering `TalentBuffBadgesController.Refresh()` after consuming FreeReroll (via event or `OnEnable`) so the badge counter on the Talent main screen stays in sync between popups.
- The badge counter uses `UnityEngine.UI.Text`; rest of project trends toward `TMP_Text`. Convert if the prefab uses TMP elsewhere.
