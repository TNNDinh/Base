### [HIGH] Refactor GloryPassPack để khớp GDD: xóa Ticket packs, thêm Plus/BuyLevel/Booster, fix Final Sprint

**Hoàn thành:** 2026-05-24

**Tóm tắt fix:** Xóa 3 Ticket packs khỏi CSV và thêm Glory Pass Plus (index 1, grant premium + 10 levels), Buy Level (index 2, unlimited gem purchase), Glory Booster Pack (index 3, x2 points 3 ngày + 500 Gems). Fix Final Sprint để tính `maxLevel - currentLevel` thay vì grant cố định 5. Thêm `BoostStartedAt` field với đầy đủ SetupDefaultData/ResetAllData. IsPremium và IsPremiumPurchased cập nhật check cả pack 0 OR pack 1. `GloryPassPack.asset` được regenerate qua Unity MCP.

**Quality gates:**
- Code review: warn (1 round — minor nits về magic numbers và pack indices, đã fix trong cùng round)
- Security review: skipped — no sensitive files
- QA verify: pass sau auto-fix round 1 (thêm using directive + trigger reimport .asset qua Unity MCP)

**Manual verify steps (USER PHẢI CHẠY trước khi merge agent/dev → Android/Release):**
1. **Happy path Premium**: Mở HomeScene → GloryPass UI → Shop → Mua "Glory Pass Plus" → xác nhận IsPremium=true, current level +10, reward track premium unlock hiển thị
2. **Happy path Buy Level**: Mua Buy Level 3 lần liên tiếp → xác nhận level +3 mỗi lần, Gems trừ 150 mỗi lần, không crash, không bị blocked sau lần đầu
3. **Happy path Booster**: Mua Glory Booster Pack → vào 1 trận thắng → so sánh điểm nhận với và không có booster (phải x2). Confirm IsBoostActive()=true trong GloryPassManager
4. **Final Sprint**: CheatResetCycle → cheat player về level 22 (CurrentPoint = 22 * pointPerLevel) → set ngày về D26 → mua Final Sprint → xác nhận level = 30 (không phải 27)
5. **Cycle Reset**: CheatResetCycle → xác nhận BoostStartedAt = 0, IsBoostActive = false, tất cả packs mua lại được (SeasonPurchaseCount cleared)
6. **Regression**: Mua glory_pass_premium (index 0) → IsPremium = true → reward premium track claim được; mua lần 2 bị block; Flash Offer hiện đúng ở D14
7. **Regression Double Glory + Booster stack**: CheatTriggerDoubleGlory + active Booster → chơi 1 trận thắng → điểm = base * doubleMult(2) * boostMult(2) = x4 base. Confirm không crash
8. **Persist-restart Booster**: Mua Booster → force-quit app → reopen → confirm IsBoostActive() = true, BoostStartedAt != 0
9. **Console check**: Xác nhận không có CS#### compile errors và không có new red error logs
