### [LOW] TalentPackages: Align Gem amounts trong CSV với GDD §3

**Tier:** XS

**Completed on:** 2026-06-06 (commit `<short-sha>` — fill after commit if needed)

**Fix Summary:** Aligned the `res_number` (Gem reward) column in 3 TalentPackages pack CSVs with GDD §3 — `GuaranteedMythicPack` 100→300, `FlashInstantBundle` 30→500, `MythicChanceUp` 60→100. Data-only edit; no C# touched. Implementation-dependent fields (`freeRollsPerDay`, `levelAmount`, `mythicRateBonus`) were intentionally left untouched per task scope.

**Quality gates:**
- Code review: skipped (XS tier)
- Security review: skipped (XS tier)
- QA verify: skipped (XS tier)
- Preflight: pass (0 findings, not sensitive)
- Compile check: Unity batch mode (6000.3.16f1) ran; surfaced only pre-existing `PlayGamesPlatform`/GPGS platform-conditional errors in `FirebaseLoginManager.cs` — unrelated to this change (staged diff is CSV-data only, zero C# files). No error attributable to this task.

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open each CSV and visually confirm `res_number`: `GuaranteedMythicPack.csv` = 300, `FlashInstantBundle.csv` = 500, `MythicChanceUp.csv` = 100.
2. Open Unity Editor with the Android build target active and confirm the Console shows no NEW compile errors/warnings caused by these CSV changes (the pre-existing GPGS `PlayGamesPlatform` errors only surface under a non-Android batch target and are out of scope here).
3. Play the Talent shop scene; open each of the 3 packs and confirm the displayed/granted Gem amount matches GDD §3 (300 / 500 / 100).
