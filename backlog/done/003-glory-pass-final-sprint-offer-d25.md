### [MEDIUM] Glory Pass Final Sprint popup tại D25

**Hoàn thành:** 2026-05-23

**Tóm tắt fix:** Thêm `GloryFinalSprintOfferController` và các method `GrantLevelPoints`, `IsFinalSprintActive`, `CheckAndShowFinalSprint` vào `GloryPassManager`. Popup tự show ở Home từ ngày 25–30 của chu kỳ, mua pack `glory_sprint` cộng 5 levels. `GloryPassPackManager.RecordPurchase` được gọi đúng sau mua ở cả popup path lẫn shop path để enforce `purchaseLimit=1`. 4 localization keys mới (`#glory_sprint`, `#glory_sprint_max_level`, `#final_sprint_title`, `#final_sprint_desc`) thêm vào Localization.csv.

**Quality gates:**
- Code review: pass (rounds used: 2)
- Security review: skipped — no sensitive files
- QA verify: pass (rounds used: 3)

**Manual verify steps (USER PHẢI CHẠY trước khi merge agent/dev → Android/Release):**
1. **Happy path popup**: Set CycleStartTime = now - 25×86400, reset FinalSprintPopupShown=false + SeasonPurchaseCount.Clear(). Launch HomeScreen → GloryFinalSprintOffer popup phải hiện tự động với countdown ~5 ngày. Mua pack → SeasonPurchaseCount[4] == 1. Quay lại Home cùng session → popup KHÔNG hiện lại.
2. **Boundary max purchase**: Sau khi mua qua popup, mở Glory Pass shop → glory_sprint pack phải show disabled/sold-out (CanPurchase(4)=false). Mua thêm phải bị block.
3. **GrantLevelPoints correctness**: Note CurrentPoint trước mua. Sau mua → CurrentPoint tăng đúng 5×100=500. DailyPointEarned KHÔNG thay đổi. Nếu player ở max level → popup show message #glory_sprint_max_level và đóng, không grant points.
4. **Shop path**: Reset SeasonPurchaseCount.Clear(). Mở glory_sprint pack trong shop (GloryPassPackController _packIndex=4). Mua → SeasonPurchaseCount[4] == 1. CanPurchase(4) = false.
5. **Double-registration**: Close và reopen shop panel (LoadData gọi 2 lần). Mua → OnRecordPurchaseCallback chỉ fire 1 lần (SeasonPurchaseCount[4] == 1, không phải 2).
6. **Session flag**: Kill app → restart. Nếu FinalSprintPopupShown==true → popup KHÔNG hiện lại trên HomeScreen.
7. **Cycle reset**: Simulate 31-day expiry → Init() → SeasonPurchaseCount cleared, FinalSprintPopupShown=false → day 25+ → popup hiện lại.
8. **Localization**: Mở popup trong Editor với Vietnamese và English → title từ #final_sprint_title, desc từ #final_sprint_desc, max-level toast từ #glory_sprint_max_level hiện đúng text, không hiện raw key.
9. **Regression**: Verify GloryFlashOffer (D14) và GloryDoubleWeekend (D21) popup vẫn trigger đúng. Glory Pass Premium pack (index 0) vẫn mua/grant đúng. CalculateEndGamePoints() vẫn tăng DailyPointEarned bình thường.

Nếu bất kỳ bước nào thất bại, **không merge `agent/dev` về `Android/Release`**. Viết task fix mới vào `backlog/todo/`.
