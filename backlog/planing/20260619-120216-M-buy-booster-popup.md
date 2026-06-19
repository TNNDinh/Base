### [MEDIUM] Buy Booster popup + booster general state & pricing

**Tier:** M

**Description:**
Hệ thống booster chung + popup mua. Booster có 3 trạng thái: (1) Locked theo tiến trình level — bấm bắn noti; (2) Unlocked & dùng được; (3) Unlocked nhưng current_booster = 0 → cần mua. Popup "Buy Booster": text Buy Booster, ảnh demo chức năng, giá ("-300 gold"/"-900 gold"), nút mua trừ coin. Bảng giá: Booster Freeze 300, Booster Unlock 300, Booster Magnet 900.

**Context & Constraints:**
- Pattern: `DataPlayer` lưu số lượng từng booster; `DataManager` đọc CSV giá (id, booster, price). `UIManager.Show/Hide`. Trừ coin qua Currency/PurchaseManager của base.
- Giá vào CSV, không hardcode.
- Bắn `EventName` khi số booster đổi để HUD cập nhật trạng thái nút.

**Related files:**
- `Assets/_Game/2.BUS/Features/Booster/BoosterService.cs` — inventory + state resolver
- `Assets/_Game/2.BUS/Features/Booster/BoosterPriceCollection.cs` — CSV (id, booster, price)
- `Assets/_Game/2.BUS/Features/Booster/BuyBoosterPopupController.cs`
- `Assets/_Game/2.BUS/Features/Booster/PlayerBooster.cs` — DataPlayer module

**Completion criteria:**
- [ ] Nút booster hiển thị đúng 3 trạng thái | Verify: test từng trạng thái
- [ ] Bấm locked → noti; need-buy → mở popup | Verify: bấm
- [ ] Mua → -coin đúng giá, +1 booster | Verify: mua, kiểm coin/inventory
- [ ] Giá từ CSV | Verify: sửa CSV
- [ ] Compiles in Unity | Verify: Console
- [ ] [SAVE] inventory qua DataPlayer | Verify: review
- [ ] [BOUNDARY] không đủ coin → không mua được | Verify: coin thấp

**Required verification steps after loop stops (manual):**
1. Booster = 0 → bấm → popup → mua → -coin, +1, dùng được.
