### [HIGH] Progression / feature-unlock system (unlock by target level)

**Tier:** M

**Description:**
Hệ thống tiến trình mở khóa tính năng theo level. Mỗi khi hoàn thành 1 level, % tiến trình tới feature kế tăng. %each level = 100% / (target_level_2 - target_level_1). Khi đạt target → unlock feature và hiện popup. Bảng feature: 1 Direction Key (lv6), 2 Linked Key (lv16), 3 Frozen Key (lv26), 4 Multi Key (lv36), 5 Booster Freeze (lv50), 6 Booster Unlock (lv60).

**Context & Constraints:**
- Pattern: `DataPlayer` lưu trạng thái unlocked + level hiện tại; `DataManager` đọc CSV feature/target (read-only).
- Bảng feature/target để vào CSV config (ID, Feature, Target_level), KHÔNG hardcode.
- Bắn `EventName` khi unlock để Win screen hiển thị popup feature mới và HUD mở khóa booster tương ứng.
- Mechanic key (Direction/Linked/Frozen/Multi) chỉ spawn ở level đã unlock — BoardController cần check.

**Related files:**
- `Assets/_Game/2.BUS/Features/Progression/ProgressionService.cs`
- `Assets/_Game/2.BUS/Features/Progression/FeatureUnlockCollection.cs` — CSV (id, feature, target_level)
- `Assets/_Game/2.BUS/Features/Progression/PlayerProgression.cs` — DataPlayer module

**Completion criteria:**
- [ ] % tiến trình tăng đúng công thức mỗi level | Verify: clear vài level, kiểm % 
- [ ] Đạt target_level → unlock đúng feature + bắn event | Verify: clear tới lv6/16/...
- [ ] Feature/target đọc từ CSV | Verify: sửa CSV thấy đổi
- [ ] Mechanic chỉ xuất hiện sau khi unlock | Verify: level trước/sau mốc
- [ ] Compiles in Unity | Verify: Console
- [ ] [SAVE] Qua DataPlayer | Verify: review
- [ ] [CSV-CONFIG] target_level trong CSV | Verify: grep magic number
- [ ] [EVENT] Unlock qua TigerForge | Verify: grep

**Required verification steps after loop stops (manual):**
1. Clear level → % tăng đúng.
2. Tới lv6 → unlock Direction Key + popup; key xuất hiện ở level sau.
