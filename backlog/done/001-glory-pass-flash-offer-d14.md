### [MEDIUM] Glory Pass Flash Offer popup tại D14

**Hoàn thành:** 2026-05-23

**Tóm tắt fix:** Thêm IAP Flash Offer pack (index=5) vào GloryPassPack với rewards 20 Ticket + 500 Gems + 1 Epic Equipment; 3 player data fields (FlashOfferTriggeredAt/DismissedAt/Claimed) với SetupDefaultData fallback; logic trigger/active/reset trong GloryPassManager; GloryFlashOfferController mới (kế thừa GameFeatureBaseController, dùng PurchaseTemplateController + UI_CooldownTimeView); CheckAndShowFlashOffer() từ HomeScreen sau Init(). PurchaseTemplateController fixed để disable button trong khi IAP pending và re-enable khi fail/cancel.

**Quality gates:**
- Code review: pass (1 round)
- Security review: skipped — no sensitive files
- QA verify: warn (2 rounds — SetupDefaultData fallback, EventId constant, DOUBLE-SUBMIT button guard fixed; LOCALIZE keys và GloryFlashOffer.prefab là manual steps)

**Manual verify steps (USER PHẢI CHẠY trước khi merge agent/dev → Android/Release):**
1. [Cheat trigger D14] Trong Unity Editor, mở Home scene. Gọi GloryPassManager.CheatTriggerFlashOffer() qua Inspector button. Restart Home scene (Play mode stop/start). Xác nhận popup GloryFlashOffer hiện với countdown khoảng 48h.
2. [Mua pack fake-buy] Với IAP fake mode bật, bấm nút mua trong popup GloryFlashOffer. Xác nhận: (a) PlayerDataManager.GloryPass.dataBase.FlashOfferClaimed = true qua Inspector, (b) popup tự đóng, (c) reward popup hiển thị 20 Ticket + 500 Gems + 1 Epic Equipment.
3. [Dismiss không mua] Đóng popup bằng nút X. Không reload scene. Mở lại Home scene trong cùng Play session. Xác nhận popup GloryFlashOffer KHÔNG hiện lại (vì _flashOfferShownThisSession = true).
4. [Cycle reset] Gọi GloryPassManager.CheatExpireCycle() qua Inspector (set CycleStartTime 31 ngày trước). Reload Home scene. Xác nhận ResetAllData() chạy → 3 field flash offer về 0/false trong Inspector. Sau đó CheatTriggerFlashOffer() → popup phải có thể trigger lại.
5. [Clock cheat +5h] Sau khi trigger flash offer (TriggeredAt đã save), đổi giờ hệ thống +5h. Reload Home scene. Xác nhận countdown giảm ~5h so với bước 1 (TimeManager dùng TriggeredAt đã lưu, không recalculate).
6. [Glory Pass chưa unlock] Cheat day=14 qua CheatTriggerFlashOffer() nhưng đảm bảo FeatureUnlockManager.IsUnlock(GloryPass) = false (set stage < required). Reload Home scene. Xác nhận popup GloryFlashOffer KHÔNG hiện.
7. [Prefab verify] Tạo GloryFlashOffer.prefab trong Unity Editor (clone GloryPassPremium.prefab, attach GloryFlashOfferController, set FeatureType=GloryFlashOffer=138, assign _purchase và _cooldownTime). Đăng ký prefab vào UIManager setup. BLOCKER nếu thiếu.
8. [Localization] Thêm 3 key vào Google Sheet: #glory_flash_offer, #glory_flash_offer_title, #glory_flash_offer_desc. Re-import Localization.asset. Nếu thiếu → UI sẽ hiển thị raw key string.
9. [Regression] Mở Glory Pass main panel → rewards vẫn hiển thị. Mua Glory Pass Premium pack → vẫn hoạt động. Không có lỗi đỏ trong Console.

Sau khi verify pass: `git checkout Android/Release && git merge agent/dev`
