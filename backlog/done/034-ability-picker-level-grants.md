### [HIGH] TalentPackages: UI Ability Picker + apply level cho 3 pack

**Tier:** L

**Completed on:** 2026-06-06

**Fix Summary:** Added `UI_AbilityPicker` shared popup (controller + item row + prefab) so player picks 1 owned Ability to receive `+N level` (clamped to maxLevel) after purchasing `instant_level_up`, `flash_instant_bundle`, or `ultimate_ability_offer`. Hooked the 3 pack controllers to invoke the picker on IAP success, then grant the per-pack bonus: InstantLevelUp grants `bonusGem` via `RewardManager.AddResource`; FlashInstantBundle and UltimateAbilityOffer grant `freeRollCount` on `PlayerDataManager.TalentData.FreeRoll`. Models, CSVs (and regenerated .assets), `EnumBase.AbilityPicker = 154`, and 3 localize keys (`#ability_picker_title/_empty/_level`) updated. Apply mutates `Talents[id]`, calls `Save()`, and emits `EventName.TalentUpgradeSuccess` via TigerForge for `TalentController` refresh.

**Quality gates:**
- Preflight: 1 critical+definite finding remaining — false positive (`missing-using` regex matched `m_EditorClassIdentifier: UnityEngine.UI::UnityEngine.UI.Button` inside the auto-generated `UI_AbilityPicker.prefab` YAML; prefabs cannot host C# `using` directives, and the `.cs` file that references `Button` already imports `UnityEngine.UI`). Confirmed by both reviewers.
- Unity compile check (Tier 1 — `mcp__unity__unity_get_compilation_errors`): pass (0 errors after fix loop).
- Code review (L tier, opus): pass — 3 minor findings (region naming, optional null-guard, double BuildList in empty path); none blocking. Rounds used: 1.
- Security review: skipped (sensitive=false — no Backend/Purchase/Auth/Persistence-credential files modified beyond standard `PlayerDataManager.TalentData` writes which match existing patterns).
- QA verify (sonnet): pass — 17 criteria met, 4 unverifiable statically (persist-restart / console errors / Unity Editor full compile / Android APK require manual). Rounds used: 1.

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Mở Ability Shop → mua `instant_level_up` tier 2 → picker hiện → chọn 1 ability → +5 level + bonus Gem (250 Gem theo CSV).
2. Mua `flash_instant_bundle` → picker hiện → chọn → +30 level + 500 Gem + 5 FreeRoll.
3. Mua `ultimate_ability_offer` → picker hiện → chọn → +5 level + 5 FreeRoll.
4. Edge case: clear Talents qua cheat → mua bất kỳ pack trên → picker empty state có message, không crash.
5. Restart app sau apply → Talents persist đúng level.
6. Build Android APK, test trên real device flow trên.
7. Regression: sau khi picker apply, mở Talent UI và kiểm tra item ability vừa chọn refresh đúng level mới (TalentUpgradeSuccess listener).

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
