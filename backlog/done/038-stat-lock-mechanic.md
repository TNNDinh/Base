### [MEDIUM] TalentPackages: StatLockBundle stat-lock mechanic + biased roll

**Tier:** L

**Completed on:** 2026-06-06

**Fix Summary:** Added stat-lock state (`LockedStatValue`, `LockedRollRemaining`, `FreeStatLockRolls`) to `PlayerTalentData` with `SetupDefaultData` fallback. Implemented biased pool filter in `TalentManager.RollingTalentId` (talents filtered to `value[0]==LockedStatValue` when locked) with end-of-round TTL decrement via `ConsumeStatLockTick`. New `UI_StatLockPicker` (prefab cloned from `UI_AbilityPicker` via Unity MCP with script GUID swap) lets players pick the stat; `StatLockBundleController` opens it post-IAP with `lock_ttl=5` + `free_roll_count=5`, and `UltimateAbilityOfferController` chains it after `UI_AbilityPicker` (last-write-wins on the shared lock state). `TalentBuffBadgesController` gained a `StatLock` badge with rolls-remaining counter. Side fix: corrected a preflight script false positive (now skips `missing-using` rule on non-`.cs` files).

**Quality gates:**
- Preflight: pass (definite_critical_count=0, has_blocking_definite=false after preflight script fix)
- Code review: pass (1 round, 5 minor non-blocking findings)
- Security review: skipped (no sensitive files touched)
- QA verify: pass (1 round, all implementable criteria met; runtime criteria flagged as manual)
- Compile check: pass (Unity Editor MCP `unity_get_compilation_errors` returned 0 errors)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Buy stat_lock_bundle → picker hiện → chọn stat Damage → lock active + 5 FreeRoll grant.
2. Roll 5 lần liên tiếp → 3 lựa chọn mỗi lần đều có khả năng cao là Damage talent.
3. Sau 5 lần roll → lock auto clear; roll lần 6 → pool bình thường.
4. Restart app khi lock đang active → lock state vẫn còn.
5. Edge: lock TTL = 0 / stat invalid → không crash.
6. Build APK + test real device.
7. Wire the `StatLock` badge slot in the Talent prefab's `TalentBuffBadgesController` inspector list (the `BuffBadgeType` enum gained `StatLock = 3` — inspector still needs a matching `TalentBuffBadgeSlotView` reference added to the `_badges` list).
8. Author the `GDD/StatLock_Mechanic.md` design doc (completion criterion #1 is an external user-approval step, not in scope of the implementer).

**Notes for follow-up:**
- `UI_StatLockPickerItemController.cs` was placed under `Scripts/Data/` for parity with the existing `UI_AbilityPickerItemController.cs` (also under `Scripts/Data/`). Move both to `Scripts/Controller/` in a future cleanup if folder taxonomy matters.
- `UltimateAbilityOfferController` derives its lock TTL from `DataManager.StatLockBundle.GetPack(0).lockTtl` — implements the "share state" semantics in the spec. If future tuning needs a different TTL per pack, add a `lockTtl` field to `UltimateAbilityOfferModel`.
- Picker prefab is named `StatLockPicker.prefab` (not `UI_StatLockPicker.prefab` as the spec listed) because `Resources.Load<GameObject>(featureKey)` resolves by Unity asset name and `EnumBase.Features.StatLockPicker.ToString()` is `"StatLockPicker"`. A pre-existing identical bug appears in `UI_AbilityPicker.prefab` (`Resources.Load("AbilityPicker")` returns null at runtime — out of scope for this task).
