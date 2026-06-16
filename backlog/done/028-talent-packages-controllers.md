### [HIGH] TalentPackages - UI Slot Controllers (2-Slot Shop Bridge)

**Completed on:** 2026-06-04 (commit `29303cd`)

**Fix Summary:** Created `TalentPackShopController` and `TalentPackSlotController` as `GameFeatureBaseController` subclasses. The shop calls `TalentOfferResolver.GetVisibleOffers()` in `LoadData()`, delegates slot init to `TalentPackSlotController.InitSlot()`, tracks `firstOpenAbilityTab` and `closedAbilityOffersToday`, and emits `nameof(TalentPackShopController)` on close. The slot resolves pack data from DataManager by offerId, wires `PurchaseTemplateController`, and shows `UI_CooldownTimeView` for time-limited offers (MythicChanceUp, FlashInstantBundle, DoubleRerollBoost, UltimateAbilityOffer).

**Quality gates:**
- Code review: warn (rounds used: 1) — null-safety fix applied to IsTimeLimited(); region ordering corrected
- Security review: skipped (no sensitive files)
- QA verify: warn (rounds used: 1) — [EVENT] guardrail: TalentPackShopController.CloseMe() now emits nameof(TalentPackShopController) in base callback

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open Unity Editor — confirm zero CS#### compile errors in Console.
2. In Play Mode: set `abilityUnlocked=true` → open TalentPackShop → confirm Slot 1 displays AbilityRollPack with correct price button.
3. Set `firstOpenAbilityTab=false`, `neverPurchasedAbilityPack=true` → open shop → confirm `firstOpenAbilityTab` becomes true after first open and does NOT change on second open (idempotency).
4. Set `firstOpenAbilityTab=true`, `neverPurchasedAbilityPack=true` → open shop → confirm Slot 2 displays UltimateAbilityOffer with 30-min countdown HUD visible.
5. Close the shop 3 times → confirm `PlayerData.closedAbilityOffersToday == 3` (inspect via Odin or debug log).
6. After step 5, reopen → confirm Slot 2 shows AbilityDailyBooster (low-pressure fallback) or is hidden.
7. Set `playerLevel=50` → open shop → confirm Slot 1 = InstantLevelUp; set `consecutiveRerollWithoutEpicPlus=5` → Slot 2 = MythicChanceUp with countdown HUD visible and ticking.
8. For a time-limited offer slot: wait for the countdown to expire in Play Mode → confirm the shop closes automatically.
9. Tap the purchase button twice in rapid succession → confirm button is disabled after first tap and does not submit a second IAP request.
10. Open StarterPack and GemRefillPack shops → confirm they still display correctly (regression check).
11. Check Unity Console after all Play Mode tests — confirm no new red errors or yellow warnings.

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
