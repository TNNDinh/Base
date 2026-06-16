### [HIGH] TalentPackages: AbilityDailyBooster subscription mechanic

**Tier:** L

**Completed on:** 2026-06-06

**Fix Summary:** Wired the 7-day AbilityDailyBooster subscription end-to-end — added 3 timestamp fields to `PlayerTalentPackagesData`, moved purchase-side activation out of `TalentPackagesStateTracker` into a new `TalentPackagesManager.OnAbilityDailyBoosterPurchased` (stacks on re-buy, grants 5 free rolls + 1h free-Gold window on first buy), and added an idempotent `ProcessDailyBoosterTick` invoked from `AfterLoad` that pays out missed days clamped to the remaining subscription window and flips `subscriptionActive` when expired. `TalentManager.GetCostValue` now waives Gold cost while the free-Gold window is open, and `TalentBuffBadgesController` exposes a new `AbilityDailyBooster` badge driven by a new `EventName.DailyBoosterPayout` constant. CSV updated to `freeRollsPerDay=5`, `freeRollWindowSeconds=3600`.

**Quality gates:**
- Code review: pass (1 round) — 3 minor findings, none blocking
- Security review: skipped (no sensitive files)
- QA verify: pass (1 round) — all functional criteria met or unverifiable-by-design

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Buy DailyBooster → check sub active + 5 FreeRoll immediate + 1h free-Gold window (inspect `PlayerTalentPackagesData` fields in Editor Debug or cheat panel).
2. Roll Talent within the 1h window → confirm Gold is NOT deducted. Advance clock 1.5h past payout timestamp → roll again → confirm Gold IS deducted normally.
3. Advance clock by 1 day (set `lastDailyBoosterPayoutTimestamp` back by 86400) → reopen app (trigger AfterLoad) → confirm +5 new FreeRoll granted + `freeGoldRollWindowStartTimestamp` reset to the new payout time.
4. Advance clock by 8 days past purchase → reopen app → confirm `subscriptionActive=false`, no further FreeRoll payout, DailyBooster badge disappears.
5. Buy DailyBooster on day 0, advance clock 3 days, then buy again — confirm `dailyBoosterEndTimestamp = original_end + 604800` (expires on day 10 from purchase 1, not reset to day 7 from purchase 2). Matches the stacking semantics in the Risks/Open-questions section.
6. Regression: buy `AbilityRollPack` → confirm `FreeRoll` still granted normally (unaffected by DailyBooster changes).
7. Open Talent shop with active DailyBooster subscription → confirm badge visible with correct countdown. Inside free-Gold window confirm countdown shows window end time; outside window confirm countdown shows next payout time. (Requires wiring the new `AbilityDailyBooster` enum to a slot in the `TalentBuffBadgesController._badges` inspector list and editing `Talent.prefab` accordingly.)
8. Kill app while in the free-Gold window → reopen → confirm window status correctly restored (badge still shows if time remains, gone if window expired during offline).
9. Build Android APK and test on real device: full purchase flow, payout, badge display, and Gold-free roll in window.

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.

**Open questions resolved:**
- Free-Gold window 1h/day starts when daily payout fires (auto-start with payout).
- Re-buy while sub active: stack duration (sub end += 7 new days).
