### [MEDIUM] Booster: Freeze Time

**Tier:** M

**Description:**
Booster đóng băng thời gian trong 30s. Khi dùng: màn hình hiển thị frame băng, khung thời gian đóng băng, timer dừng đếm. Hết 30s: tắt frame băng, timer count lại bình thường. Unlock ở level 50; giá 300 coin (khi current_booster = 0 thì cần mua).

**Context & Constraints:**
- Phụ thuộc GameplayController (pause/resume timer) và Booster general (3 trạng thái, inventory, giá CSV).
- Pattern: `UniTask` cho đếm 30s (TimeManager nếu cần realtime), DOTween cho frame băng.
- Giá 300 và thời lượng 30s lấy từ CSV booster, không hardcode.

**Related files:**
- `Assets/_Game/2.BUS/Features/Booster/BoosterFreezeTime.cs`
- `Assets/_Game/2.BUS/Features/Gameplay/GameplayController.cs` — pause/resume timer

**Completion criteria:**
- [ ] Dùng booster → timer dừng 30s + frame băng | Verify: dùng trong gameplay
- [ ] Hết 30s → timer chạy lại, frame tắt | Verify: chờ 30s
- [ ] Trừ inventory booster / cần mua khi = 0 | Verify: dùng hết
- [ ] Thời lượng & giá từ CSV | Verify: so CSV
- [ ] Compiles in Unity | Verify: Console
- [ ] [DOUBLE-SUBMIT] Bấm nhanh 2 lần → chỉ freeze 1 lần | Verify: tap nhanh

**Required verification steps after loop stops (manual):**
1. Dùng Freeze Time → timer đứng 30s rồi chạy lại.
