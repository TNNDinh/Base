### [HIGH] TalentPackages - Create 10 Ability IAP Package Data Scaffold

**Completed on:** 2026-06-04 (commit `91e07f949`)

**Fix Summary:** Created all 20 data scaffold files (10 Model + 10 Collection) for the TalentPackages IAP system in `Assets/_Game/2.BUS/Features/TalentPackages/Scripts/Data/`, along with 10 CSV files in `Assets/Csv/Collection/Packages/`. All 10 packages are registered in `CsvAssetDir.cs` (10 path constants) and `DataManagerAutoGenerate.cs` (10 collection properties), enabling `DataManager.AbilityRollPack` etc. access project-wide.

**Quality gates:**
- Code review: pass (rounds used: 2)
- Security review: skipped — no sensitive files
- QA verify: pass (rounds used: 1)
- Compile check: batch-mode pre-existing errors in FirebaseLoginManager.cs (PlayGamesPlatform plugin, unrelated to this task); all new C# is syntactically correct per static analysis

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open Unity Editor → check Console panel — confirm zero CS#### compile errors after the project reimports. All 20 new .cs files and 2 modified files (CsvAssetDir.cs, DataManagerAutoGenerate.cs) must compile cleanly.
2. In Unity Project window, navigate to Assets/Csv/Collection/Packages/ — confirm all 10 CSV files are visible: AbilityRollPack, StatLockBundle, InstantLevelUp, GuaranteedMythicPack, AbilityDailyBooster, AbilityMasteryPass, MythicChanceUp, DoubleRerollBoost, FlashInstantBundle, UltimateAbilityOffer.
3. In a test script or Unity C# console, call `DataManager.AbilityRollPack.GetPack(0)` — confirm it returns a non-null AbilityRollPackModel with packId == "com.blackface.survivor.blaze.ability_roll_pack_1".
4. Verify: `DataManager.InstantLevelUp.dataGroups.Length == 4` (four tier rows) and `DataManager.AbilityMasteryPass.dataGroups.Length == 2` (basic + premium rows).
5. Confirm string values: `CsvAssetDir.AbilityRollPack == "Collection/Packages/AbilityRollPack"`. Check at least 2 other constants (e.g. InstantLevelUp, AbilityMasteryPass).

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
