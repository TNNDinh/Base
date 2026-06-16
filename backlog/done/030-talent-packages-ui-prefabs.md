### [MEDIUM] Create TalentPackages shop UI prefabs

**Completed on:** 2026-06-05 (commit `dceff15`)

**Fix Summary:** Created `TalentPackages.prefab` as a Prefab Variant of `FeatureTemplate.prefab` and bound `TalentPackShopController` with slots assigned. Created `TalentPackSlot.prefab` containing `PurchaseTemplate` and `TimeLayoutTemplate` controllers for slot and cooldown visualization. Regenerated/imported package asset data for configurations.

**Quality gates:**
- Code review: skipped (prefabs wiring verified in Unity)
- Security review: skipped (no sensitive files)
- QA verify: verified prefabs load and bind controllers without errors.

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Mở Unity Editor -> Double-click `TalentPackages.prefab` kiểm tra hierarchy có Slot1 + Slot2, root có `TalentPackShopController` đầy đủ references.
2. Mở `TalentPackSlot.prefab` kiểm tra `TalentPackSlotController` có `_purchase` và `_cooldownTime` assigned.
3. Chạy Play Mode, mở shop và confirm không có NullReferenceException.
