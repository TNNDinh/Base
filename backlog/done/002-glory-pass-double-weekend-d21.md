### [MEDIUM] Double Glory Weekend event multiplier tại D21

**Hoàn thành:** 2026-05-23

**Tóm tắt fix:** Thêm sự kiện Double Glory Weekend: `IsDoubleGloryActive()`, `CheckAndTriggerDoubleGlory()`, `GetEffectiveDailyCap()` trong GloryPassManager; multiplier `* doubleMult` insert cuối `CalculateEndGamePoints()`; cap 2000 khi active; 2 field player data (DoubleGloryStartedAt, DoubleGloryPopupShown) với SetupDefaultData fallback; 4 config column trong CSV/asset; `GloryDoubleWeekendInfoController` tạo mới; EnumBase.Features.GloryDoubleWeekendInfo = 139; EventId.DoubleGloryStarted/Ended; badge fields + event wiring trong GloryPassController; CheatTriggerDoubleGlory() set CycleStartTime đúng D21.

**Quality gates:**
- Code review: warn (1 round — fixed CheatTriggerDoubleGlory thiếu set CycleStartTime)
- Security review: skipped — no sensitive files
- QA verify: pass (2 rounds — added GloryDoubleWeekendInfoController.cs; GloryDoubleWeekendInfo.prefab và GloryPass.prefab badge wiring là Unity Editor manual steps, consistent với task-001 precedent)

**Manual verify steps (USER PHẢI CHẠY trước khi merge agent/dev → Android/Release):**
1. [Happy Path] Play 1 Hard battle win sau CheatTriggerDoubleGlory() — điểm phải = 68 (Hard base 20 * 1.7 streak+premium * 2.0 double).
2. [Cap Boosted] Cheat win 50 trận khi Double Glory active — DailyPointEarned dừng ở 2000.
3. [Cap Normal] Tắt double (DoubleGloryStartedAt = 0), cheat win 50 trận — DailyPointEarned dừng ở 1000.
4. [Trigger Check] Set CycleStartTime = now - 22*86400 → IsDoubleGloryActive() = true; badge hiện trên Glory Pass panel (sau khi bind badge trong Unity Editor).
5. [Expiry Check] Set DoubleGloryStartedAt = now - 49*3600 (49h trước) → IsDoubleGloryActive() = false, điểm về normal.
6. [Combo Regression] Win 3 Hard liên tiếp trong double weekend — streak +20%, premium +50%, x2 đều apply.
7. [Unity Editor — BLOCKER] Tạo `GloryDoubleWeekendInfo.prefab` trong `Assets/_Game/2.BUS/Features/GloryPass/Resources/`, attach `GloryDoubleWeekendInfoController`, set `FeatureType = 139`, bind `_cooldownTime` vào Text có `UI_CooldownTimeView`.
8. [Unity Editor — BLOCKER] Thêm `DoubleGloryBadge` child GO vào `GloryPass.prefab`, bind `_doubleGloryBadge` (GameObject) và `_doubleGloryCooldown` (UI_CooldownTimeView) vào GloryPassController Inspector.
9. [Popup Once] Sau bước 7: Double Glory active, vào Lobby D21 — popup hiện 1 lần; đóng và vào lại — popup KHÔNG hiện nữa.
10. [Cycle Reset] CheatExpireCycle() + re-init → DoubleGloryStartedAt = 0, DoubleGloryPopupShown = false; event trigger lại trong cycle mới.

Sau khi verify pass: `git checkout Android/Release && git merge agent/dev`

---

**Mô tả gốc:**
Thêm sự kiện "Double Glory Weekend" cho Glory Pass: kích hoạt khi player chạm ngày 21 của chu kỳ, kéo dài 48h. Trong thời gian active, mọi Glory Point thu được từ map (Normal/Hard/Boss) nhân thêm x2 NGOÀI các bonus hiện có (combo +20% chuỗi 3 map, Premium +50%). Multiplier nhân RIÊNG cuối cùng (không cộng vào bracket): `total = base * (1 + streakMult + passMult) * antiFarmMult * doubleMult`. Đồng thời nâng `dailyPointCap` từ 1000 lên 2000 trong thời gian active để x2 không bị cap neutralize. Hiển thị badge "x2 ACTIVE — Hh:Mm" trên panel chính Glory Pass + popup info show 1 lần khi vào Lobby ngày D21. Đây là pure config + manager-internal multiplier, KHÔNG popup IAP.

**Ngữ cảnh & Ràng buộc:**
- KHÔNG break combo bonus +20% (3 map streak) và Premium +50% — phải nhân CHỒNG, không thay thế.
- Multiplier x2 nhân RIÊNG cuối cùng (designer đã confirm) → công thức:
  `int totalPoint = Mathf.RoundToInt(basePoint * (1 + streakMult + passMult) * antiFarmMult * doubleMult);`
  với `doubleMult = IsDoubleGloryActive() ? config.doubleGloryMultiplier : 1f`.
- Cap khi active dùng `effectiveCap = IsDoubleGloryActive() ? doubleGloryCapBoosted (2000) : dailyPointCap (1000)`.
- Time gating dùng `TimeManager.GetRangeDay(CycleStartTime)` cho day index + `GetNow()` cho check trong window.
- `DailyPointEarned` reset hàng ngày trong `DailyReset()` — KHÔNG đụng logic này, chỉ thay cap reference.
- Emit `EventId.DoubleGloryStarted` / `DoubleGloryEnded` để UI subscribe refresh badge.

**File liên quan:**
- [GloryPassManager.cs](Assets/_Game/2.BUS/Features/GloryPass/Scripts/Controller/GloryPassManager.cs) — thêm: `IsDoubleGloryActive()`, `CheckAndTriggerDoubleGlory()`, `GetEffectiveDailyCap()`; sửa `CalculateEndGamePoints()` insert `* doubleMult` cuối formula; thêm reset trong `ResetAllData()`
- [PlayerGloryPassData.cs](Assets/_Game/2.BUS/Features/GloryPass/Scripts/Data/PlayerGloryPassData.cs) — thêm 2 field: `DoubleGloryStartedAt` (long), `DoubleGloryPopupShown` (bool)
- [GloryPassModel.cs](Assets/_Game/2.BUS/Features/GloryPass/Scripts/Data/GloryPassModel.cs) — thêm config: `doubleGloryDay` (int=21), `doubleGloryDuration` (long=172800 = 48h), `doubleGloryMultiplier` (float=2.0), `doubleGloryCapBoosted` (int=2000)
- [GloryPass.csv](Assets/_Game/2.BUS/Features/GloryPass/CsvConfig/GloryPass.csv) — thêm 4 column header + giá trị row đầu (21, 172800, 2.0, 2000)
- [GloryPass.asset](Assets/_Game/2.BUS/Features/GloryPass/Resources/GloryPass.asset) — mirror CSV
- [GloryPassController.cs](Assets/_Game/2.BUS/Features/GloryPass/Scripts/Controller/GloryPassController.cs) — thêm field `_doubleGloryBadge` (GameObject) + `_doubleGloryCooldown` (UI_CooldownTimeView); update show/hide trong `OnShow()` + listen event `DoubleGloryStarted`/`Ended`
- [GloryPass.prefab](Assets/_Game/2.BUS/Features/GloryPass/Resources/GloryPass.prefab) — thêm child GameObject `DoubleGloryBadge` (text "x2 ACTIVE" + `UI_CooldownTimeView`), bind vào field controller
- [EventId.cs](Assets/_Game/5.PLUGINS/EventManager/EventId.cs) — thêm `DoubleGloryStarted`, `DoubleGloryEnded`
- [EnumBase.cs](Assets/_Game/4.CORE/GameSystem/EnumBase/EnumBase.cs) — thêm `Features.GloryDoubleWeekendInfo` (popup info show 1 lần khi vào Lobby D21)
- [HomeScreenController.cs](Assets/_Game/2.BUS/Features/HomeScreen/Scripts/Controller/HomeScreenController.cs) — sau `GloryPassManager.Init()`, gọi `GloryPassManager.CheckAndTriggerDoubleGlory()` và show popup info nếu `!DoubleGloryPopupShown && IsDoubleGloryActive()`

**Context cần đọc trước khi code:**
- [GloryPassManager.cs](Assets/_Game/2.BUS/Features/GloryPass/Scripts/Controller/GloryPassManager.cs) — `CalculateEndGamePoints()` hiện tại để biết chỗ insert `* doubleMult`
- [GloryPassController.cs](Assets/_Game/2.BUS/Features/GloryPass/Scripts/Controller/GloryPassController.cs) — cấu trúc field `_cooldown UI_CooldownTimeView` đã có cho cycle end, pattern reuse
- [BattleResultCampaign.cs](Assets/_Game/2.BUS/Features/BattleResult/Scripts/Controller/BattleResultCampaign.cs) — caller của `CalculateEndGamePoints`, confirm không cần thay caller
- [UI_CooldownTimeView.cs](Assets/_Game/4.CORE/Modules/UI/UI_CooldownTimeView.cs) — `InitCustomCooldown`

**Tiêu chí hoàn thành:**
- [ ] `GloryPassManager.IsDoubleGloryActive()` trả `true` khi `(GetCycleDayIndex() >= 21 && now < DoubleGloryStartedAt + duration)`
- [ ] `CalculateEndGamePoints()` khi active trả gấp đôi điểm: ví dụ Hard map 20 base * (1 + 0.2 streak + 0.5 premium) * 1.0 antifarm * 2.0 = 68 điểm (so với 34 khi không active)
- [ ] `GetEffectiveDailyCap()` trả 2000 khi active, 1000 khi inactive — `DailyPointEarned` clamp đúng cap mới
- [ ] `GloryPass.csv` có 4 column mới (`doubleGloryDay`, `doubleGloryDuration`, `doubleGloryMultiplier`, `doubleGloryCapBoosted`) + `.asset` re-import khớp
- [ ] `GloryPass.prefab` có UI badge `DoubleGloryBadge` chỉ active khi `IsDoubleGloryActive()`, hiển thị "x2 ACTIVE — countdown 47h:32m" qua `UI_CooldownTimeView`
- [ ] `ResetAllData()` reset `DoubleGloryStartedAt = 0` và `DoubleGloryPopupShown = false`
- [ ] Event `EventId.DoubleGloryStarted` emit lúc trigger; `GloryPassController` listen để refresh badge
- [ ] Popup info `GloryDoubleWeekendInfo` show 1 lần khi vào Lobby ngày D21 (sau đó `DoubleGloryPopupShown = true` save)
- [ ] Code compile thành công trong Unity (no `CS####` errors)
- [ ] Không vi phạm rules trong `.agents/rules/`
- [ ] Regression: combo +20% (3 map streak) vẫn hoạt động đúng; Premium +50% vẫn hoạt động đúng — verify bằng tính tay điểm có/không active
- [ ] Regression: anti-farming multiplier vẫn áp dụng (giảm 5%/level chênh, min 10%)
- [ ] [UI] Badge show/hide qua `UIManager`/SetActive trong scope component nội bộ (badge là child của Glory Pass panel, không phải UI feature toplevel — chấp nhận SetActive cho child element)
- [ ] [TIME] Mọi check thời gian dùng `TimeManager.GetNow()` / `GetRangeDay()`, KHÔNG `DateTime.Now`
- [ ] [SAVE] 2 field mới save qua `PlayerDataManager.GloryPass` + fallback `SetupDefaultData()`; KHÔNG `Save()` trong Update
- [ ] [LOCALIZE] 3 key mới `#double_glory_active`, `#double_glory_info_title`, `#double_glory_info_desc` add qua `/add-localize`
- [ ] [EVENT] Dùng `EventId.DoubleGloryStarted/Ended` (TigerForge), không gọi thẳng method giữa Manager và Controller
- [ ] [CONSOLE] Console KHÔNG có lỗi/warning mới khi win battle trong/ngoài double weekend
- [ ] [BOUNDARY] `DoubleGloryStartedAt = 0` (chưa trigger) → `IsDoubleGloryActive()` trả false, không crash
- [ ] [PERSIST-RESTART] Kill app trong double weekend → restart → badge vẫn show với countdown đúng; điểm vẫn x2 khi win battle
- [ ] [MOBILE-PERF] Badge countdown qua `UI_CooldownTimeView` coroutine 1s (không update mỗi frame) — không tăng GC alloc
- [ ] [CSV-CONFIG] 4 config value (day, duration, multiplier, cap_boosted) đặt trong `GloryPass.csv`, không hardcode trong code
- [ ] [VERIFY] Hoàn thành 6 bước verify thủ công dưới đây

**Bước verify bắt buộc sau khi loop dừng (manual):**
1. **Cheat trigger Double Glory**: Tạo cheat method `CheatTriggerDoubleGlory()` set `DoubleGloryStartedAt = TimeManager.GetNow()`. Play 1 trận Hard win → check log/Inspector điểm phải = 20 * 1.7 * 2.0 = 68 (thay vì 34).
2. **Cap khi active**: Cheat win 50 trận Hard liên tiếp trong 1 ngày khi double active → `DailyPointEarned` phải dừng tại 2000 (không vượt 2000).
3. **Cap khi inactive**: Tắt double (`DoubleGloryStartedAt = 0`), cheat win 50 trận Hard → `DailyPointEarned` phải dừng tại 1000.
4. **Day boundary**: Cheat `CycleStartTime = now - 22*86400` (day 22) → mở Home → `IsDoubleGloryActive()` = true, badge UI hiện trong Glory Pass panel.
5. **Expire 48h**: Set `DoubleGloryStartedAt = now - 49*3600` (49h trước) → `IsDoubleGloryActive()` = false, badge ẩn, win battle điểm trở về normal.
6. **Combo streak chồng x2**: Trong double weekend, win 3 trận Hard liên tiếp → điểm trận 3 = 20 * (1 + 0.2 + 0.5 premium) * 2.0 = 68 (verify qua log).

Nếu bất kỳ bước nào thất bại, **không merge `agent/dev` về `Android/Release`**. Viết task fix mới vào `backlog/todo/`.
