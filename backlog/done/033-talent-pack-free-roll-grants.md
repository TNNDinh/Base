### [HIGH] TalentPackages: Cấp FreeRoll + Gem + random Mythic cho 2 bundle pack

**Tier:** M

**Completed on:** 2026-06-06 (commit filled at push)

**Fix Summary:** Added a `free_roll_count` (→ `freeRollCount`) field to `GuaranteedMythicPackModel` and `MythicChanceUpModel` plus the matching CSV column (=10) for both packs. Both pack controllers now grant `FreeRoll += pack.freeRollCount` (config-driven, mirroring the proven `AbilityRollPackController` pattern: clear rolling cache + `Save()`); `guaranteed_mythic_pack` additionally grants a random Mythical talent via the new `TalentManager.GrantRandomMythicTalent()` (unlock to level 1 if unowned, else +1 clamped to `maxLevel`, emits `TalentUpgradeSuccess` so the Talent UI refreshes). Gem amounts (300/100) were already correct from a prior commit. Also added an explicit `FreeRoll = 0` fallback in `PlayerTalent.SetupDefaultData()` to satisfy the data-persistence rule.

**Quality gates:**
- Code review: pass (1 round) — only minor non-blocking notes (one-shot LINQ allocation; defensive null-guard optional)
- Security review: skipped (no sensitive files — no backend/IAP-receipt/credential surface touched; reuses existing PurchaseTemplateController; preflight `sensitive.value=false`)
- QA verify: warn → resolved (1 round) — single flagged gap was missing explicit `FreeRoll` default in `SetupDefaultData()`; fixed by adding `dataBase.FreeRoll = 0;`. All 9 functional criteria met.
- Compile check: Unity batch mode (6000.3.16f1) ran. Zero `error CS` in any changed file. The only compile errors are pre-existing `PlayGamesPlatform` references in `FirebaseLoginManager.cs` (NOT in this diff) — an Android Google Play Games scripting-define artifact under headless Standalone batch mode, unrelated to this task.

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open UI Talent, tap the guaranteed_mythic_pack icon, complete the IAP flow. Confirm FreeRoll counter on the Roll Free button increases by exactly 10 and Gem resource increases by 300.
2. Repeat with mythic_chance_up pack: confirm FreeRoll +10 and Gem +100.
3. After purchasing guaranteed_mythic_pack, confirm that exactly 1 Mythic talent is unlocked (or levelled up if already owned) in the Talent grid and that the TalentUpgradeSuccess feedback plays.
4. Purchase guaranteed_mythic_pack when a Mythic talent is already at max level. Confirm it is clamped and no crash or LogError appears in the Unity Console.
5. Kill/force-close the app immediately after a purchase. Reopen and navigate to UI Talent. Confirm FreeRoll value still reflects the granted amount (persist-restart check).
6. Purchase ability_roll_pack (first purchase). Confirm it still grants 20 FreeRoll (firstPurchaseFreeRollCount), not the normal rollCount — regression check on prior fix.
7. Spam-tap the guaranteed_mythic_pack buy button rapidly. Confirm only one purchase and one FreeRoll grant occurs (double-submit guard via PurchaseTemplateController).
8. Open Unity Console during steps 1–6. Confirm zero new red errors or warnings appear from TalentManager, GuaranteedMythicPackController, or MythicChanceUpController.
