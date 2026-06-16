### [HIGH] TalentPackages - Player State Data and Offer Manager

**Completed on:** 2026-06-04 (commit `bcbac3549`)

**Fix Summary:** Created `PlayerTalentPackagesData.cs` with all 25 GDD §9 state fields, `TalentPackagesManager.cs` with 10 `CanShow*` methods (6 core + 4 contextual) plus timing helpers and `ResetDailyCountersIfNeeded()`, and registered `PlayerDataManager.TalentPackages` via `DataPlayer.GetModule`. All time reads use `TimeManager.GetOnlineNow()`; dictionaries are null-guarded in `AfterLoad()`; design-constant thresholds are named `SCREAMING_CONST` fields.

**Quality gates:**
- Code review: warn (rounds used: 1) — two major notes: `DaysSinceInstall`/`DaysWithoutAbilityRoll` are unused private helpers (intended wiring point for downstream task 027); `CheckOfferTiming` has a save side-effect inside the CanShow read path (acceptable at this scope, to be decoupled in task 028 UI layer).
- Security review: skipped (no sensitive files)
- QA verify: pass (rounds used: 1)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open Unity Editor — confirm zero CS#### compile errors in the Console window.
2. Enter Play Mode. Set `PlayerDataManager.TalentPackages.dataBase.abilityUnlocked = true`, then call `TalentPackagesManager.CanShowAbilityRollPack()` and confirm it returns `true`.
3. Set `PlayerDataManager.TalentPackages.dataBase.subscriptionActive = true`, then call `TalentPackagesManager.CanShowAbilityDailyBooster()` and confirm it returns `false`.
4. Set `PlayerDataManager.TalentPackages.dataBase.firstAbilityPurchaseDone = true`, then call `TalentPackagesManager.CanShowUltimateAbilityOffer()` and confirm it returns `false`.
5. While still in Play Mode, modify several state fields (e.g. `abilityRollCount`, `playerLevel`, `closedAbilityOffersToday`). Stop Play Mode, re-enter Play Mode, and confirm the modified values were persisted (PERSIST-RESTART check).
6. Verify `AfterLoad()` null-guard runs on a save file that predates the Dictionary fields (simulate by temporarily removing the dictionary JSON keys from the save file and reloading).

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
