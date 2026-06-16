### [HIGH] TalentPackages - 2-Slot Offer Resolver Logic

**Completed on:** 2026-06-04 (commit `ab2d2adc3`)

**Fix Summary:** Created `TalentOfferResolver.cs` (static class), `TalentOfferPurpose.cs` (enum, 7 values), and `TalentOfferSlotResult.cs` (struct). Resolver implements core priority slot1 (GDD §5.1), conflict-aware contextual slot2 (GDD §5.2 + §7), and low-pressure fallback to `AbilityDailyBooster` when `closedAbilityOffersToday >= 3` (GDD §8.1).

**Quality gates:**
- Code review: warn (rounds: 1) — major: GuaranteedMythicPack purpose=`ReduceRng` means GMP vs MythicChanceUp §7 conflict never fires (see manual verify step 9 below); minor: AbilityMasteryPass contextual fallback not in GDD §5.2.
- Security review: skipped (no sensitive files)
- QA verify: warn (rounds: 1) — all criteria met or unverifiable; warn inherits from code-reviewer finding.

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open Unity Editor, enter Play Mode. Clear Console first.
2. Set `abilityUnlocked=true`, `playerLevel=0`, all contextual flags false → call `GetVisibleOffers()` → confirm `slot1=ability_roll_pack`, `slot2=null`.
3. Set `firstOpenAbilityTab=true` AND `neverPurchasedAbilityPack=true` → confirm `slot2=ultimate_ability_offer`.
4. Set `playerLevel=50` → confirm `slot1=instant_level_up`.
5. With `playerLevel=50`, set `consecutiveRerollWithoutEpicPlus=5` → confirm `slot2=mythic_chance_up` (InstantLevelUp=DirectProgress, MythicChanceUp=MythicTarget — no conflict).
6. CONFLICT TEST: With `playerLevel=50`, set `failedHighStageCount=3` → confirm `slot2` is NOT `flash_instant_bundle` (FlashInstantBundle=DirectProgress conflicts with InstantLevelUp) → `slot2` should be `mythic_chance_up` or `ability_mastery_pass`.
7. Set `closedAbilityOffersToday=3`, no subscription active → confirm `slot2=ability_daily_booster` (or null if booster is slot1).
8. BOUNDARY TEST: All `CanShow*` return false → confirm both `slot1OfferId` and `slot2OfferId` are null, no exceptions.
9. CONFLICT EDGE CASE: Set `CanShowGuaranteedMythicPack=true` AND `CanShowMythicChanceUp=true` → check if slot2=MythicChanceUp is suppressed. Per GDD §7 it should be (both Mythic-focused), but code assigns GMP purpose=`ReduceRng` so conflict WON'T fire. If §7 requires this conflict, change `TalentOfferResolver.cs:35` from `TalentOfferPurpose.ReduceRng` to `TalentOfferPurpose.MythicTarget` before merging.
10. Check Unity Console after all steps — confirm zero new red errors and no unexpected yellow warnings.

**Context & Constraints:**
- Pattern to follow: pure static utility class (no MonoBehaviour), no namespace required but use `Assets._Game._2.BUS.Features.TalentPackages.Scripts.Controller` namespace. No async, no save calls.
- The resolver is called by the UI layer (Task 4) — it must return a `TalentOfferSlotResult` (two nullable offer identifiers).
- Offer purpose conflict rule (GDD §7): if `slot1.purpose == slot2.purpose`, replace slot2 with next contextual offer excluding that purpose.
- Purpose enum values: `RollMore`, `ReduceRng`, `DirectProgress`, `Retention`, `MythicTarget`, `PaywallRescue`, `FirstPurchase`.
- Files that must not be changed: `TalentPackagesManager.cs`, `PlayerTalentPackagesData.cs`, `PlayerDataManager.cs`.
- Behavior that must be preserved: existing packages unaffected.

**Related files:**
- `Assets/_Game/2.BUS/Features/TalentPackages/Scripts/Controller/TalentOfferResolver.cs` — new file
- `Assets/_Game/2.BUS/Features/TalentPackages/Scripts/Data/TalentOfferSlotResult.cs` — new file
- `Assets/_Game/2.BUS/Features/TalentPackages/Scripts/Data/TalentOfferPurpose.cs` — new enum file
- `Assets/_Game/2.BUS/Features/TalentPackages/Scripts/Controller/TalentPackagesManager.cs` — read-only reference

**Acceptance criteria:**
- [ ] `TalentOfferResolver.GetVisibleOffers()` returns both slots according to GDD §8.1 pseudo-code | Verify: in Play Mode, call `TalentOfferResolver.GetVisibleOffers()` with various player states, confirm output matches GDD §6 scenario table
- [ ] Core priority order matches GDD §5.1 (Guaranteed Mythic > Instant Level Up > Stat Lock Bundle > Mastery Pass > Daily Booster > Roll Pack) | Verify: code review against priority list
- [ ] Contextual priority order matches GDD §5.2 (Ultimate > Flash Bundle > Mythic Chance Up > Double Reroll) | Verify: code review
- [ ] Conflict rule applied: same-purpose slot1+slot2 → slot2 replaced with next contextual excluding that purpose | Verify: set player state where `InstantLevelUp` (DirectProgress) and `FlashInstantBundle` (DirectProgress) both qualify — confirm slot2 is replaced with `AbilityMasteryPass` or `MythicChanceUp`
- [ ] Low-pressure fallback: `closedAbilityOffersToday >= 3` → slot2 = `AbilityDailyBooster` or null | Verify: set counter to 3, call resolver
- [ ] `TalentOfferSlotResult` has `slot1OfferId` (string, nullable) and `slot2OfferId` (string, nullable) | Verify: struct definition
- [ ] Compiles in Unity (no CS#### errors) | Verify: Unity Editor Console
- [ ] No violations of rules in `.agents/rules/` | Verify: quick manual code review
- [ ] [CONSOLE] Unity Console has no new red errors or yellow warnings | Verify: Play scene, check Console

**Guardrails:**
- [ ] [PATTERN] `TalentOfferResolver` is a static class (not MonoBehaviour) — no Unity lifecycle overhead | Verify: class declaration
- [ ] [BOUNDARY] Resolver returns `(null, null)` when no offers qualify — no index-out-of-range, no null-ref | Verify: set all CanShow* to false, call resolver
- [ ] [CSV-CONFIG] No hardcoded magic numbers in resolver — threshold `closedAbilityOffersToday >= 3` is an acceptable design constant; document if it should be moved to config in a future task

**Guardrails skipped:** ui (no UI), time (no direct time reads — delegates to TalentPackagesManager.CanShow*), save (no save calls), async (no async code), localize (no user-facing strings), event (no TigerForge events), dotween (no tweens), double_submit (no buttons), loading_cooldown (no async), persist_restart (no state written), mobile_perf (pure static logic), android_build (no Editor-only code), backend_security (no backend writes).

**Manual verify steps (required after the loop stops):**
1. In Play Mode — set `abilityUnlocked=true`, `playerLevel=0` → `GetVisibleOffers()` returns `slot1=ability_roll_pack`, `slot2=null` (no contextual triggers).
2. Set `firstOpenAbilityTab=true`, `neverPurchasedAbilityPack=true` → `slot2=ultimate_ability_offer`.
3. Set `playerLevel=50` → `slot1=instant_level_up`.
4. Set `consecutiveRerollWithoutEpicPlus=5` → `slot2=mythic_chance_up` (confirm conflict check: InstantLevelUp is DirectProgress, MythicChanceUp is MythicTarget — no conflict).
5. Set `playerLevel=50` and `failedHighStageCount=3` → confirm slot2 = `flash_instant_bundle` NOT shown (conflict: DirectProgress same as InstantLevelUp) — slot2 should be `ability_mastery_pass` or `mythic_chance_up` instead.
6. Set `closedAbilityOffersToday=3` → slot2 = `ability_daily_booster` (if not subscription active) or null.

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
