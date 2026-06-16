### [HIGH] Tính năng MiniShop — Popup bán/chuyển đổi tài nguyên nhanh

**Hoàn thành:** 2026-05-24

**Tóm tắt fix:** Thêm MiniShop popup với 2 chế độ: Currency Mode (reuse ShopItemController + ShopRaw data) và Conversion Mode (MiniShopConversionItemController + MiniShopConversion.csv). PurchaseManager.PurchaseOffline(MoneyTypes, price) giờ tự động mở MiniShop khi thiếu tài nguyên nếu có config, fallback về message cũ nếu không có.

**Quality gates:**
- Code review: warn (rounds used: 1) — region order + null guard fixed
- Security review: warn (rounds used: 1) — recursive popup stacking fixed (isShowMes:false in OnBuy)
- QA verify: warn (rounds used: 2) — [LOADING] added; ShopItemController double-submit gap là pre-existing/out-of-scope

**Manual verify steps (USER PHẢI CHẠY trước khi merge agent/dev → Android/Release):**

0. PREREQUISITE — In Unity Editor: right-click MiniShopConversion.csv → Reimport để generate MiniShopConversion.asset. Tạo MiniShop.prefab từ FeatureTemplate.prefab, attach MiniShopController, wire tất cả SerializeField (_currencyModeRoot, _currencyItemParent, _shopItemPrefab, _conversionModeRoot, _conversionItem với _loadingPanel), và register prefab trong UIManager cho Features.MiniShop = 141.
1. CURRENCY MODE: Trigger thiếu Gold khi dùng PurchaseManager → MiniShop popup hiện với đúng 3 gói Gold từ ShopRaw group 2.
2. CONVERSION MODE: Trigger thiếu EnlightenedStones (MoneyTypes=15) → MiniShop popup hiện UI Gem=100 → EnlightenedStones=10.
3. PURCHASE FLOW — Gold: Mua 1 gói Gold với đủ Gem. Confirm Gem trừ đúng, Gold cộng đúng, data persisted.
4. PURCHASE FLOW — Conversion: Mua convert với đủ Gem. Confirm loading panel hiện, Gem trừ 100, EnlightenedStones cộng 10, save đúng.
5. FALLBACK: Trigger thiếu currency không có trong cả ShopRaw lẫn MiniShopConversion (ví dụ Energy) → show message cũ, không mở MiniShop.
6. DOUBLE-SUBMIT (Conversion): Tap convert button nhanh nhiều lần → chỉ 1 transaction (_isBuying guard).
7. INSPECTOR: Mở MiniShopConversion.asset → confirm 4 rows [15/100/10, 16/50/5, 17/200/20, 18/150/15].
8. REGRESSION: Mở Shop thường → Gem/Gold/HeroExp/ScrollRandom packs vẫn hoạt động đúng.
9. DEVICE BUILD: Build APK Android, test end-to-end trên device thật.

If any verify step fails, do NOT merge agent/dev into Android/Release.
