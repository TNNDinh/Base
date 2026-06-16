### [MEDIUM] Codex — Mở rộng type PowerUp

**Hoàn thành:** 2026-05-24

**Tóm tắt fix:** Hoàn thiện pipeline Codex cho `CodexTypes.PowerUp`: thêm data group 24 entries (id 1–24, reward 10 Gem mỗi entry) vào `CodexCollection` ScriptableObject qua Unity MCP, inject `CodexManager.UnlockEntry(CodexTypes.PowerUp, model.id)` sau `PowerUpEffectHandler.Apply()` trong `PowerUpManager.ActivePowerUp()`, và thêm case `PowerUp` vào switch icon/display-name trong `CodexItemController`.

**Quality gates:**
- Code review: pass (rounds used: 1)
- Security review: skipped — no sensitive files
- QA verify: pass (rounds used: 1)

**Manual verify steps (USER PHẢI CHẠY trước khi merge agent/dev → Android/Release):**
1. Mở game, vào Codex → tab PowerUp: tất cả entries hiển thị icon đúng, trạng thái Locked
2. Vào trận, nhặt và kích hoạt power-up bất kỳ (ví dụ Nam Châm id=1) → kết thúc trận
3. Vào Codex → tab PowerUp → entry Nam Châm (id=1) chuyển Unlocked, nút claim hiện
4. Claim → nhận 10 Gem, nút claim ẩn đi
5. Kích hoạt cùng power-up lần nữa trong trận → entry không bị duplicate unlock, không lỗi
6. Activate một power-up khác (ví dụ id=18) → confirm entry tương ứng cũng chuyển Unlocked
7. Regression: các tab Hero, Skill, Avatar trong Codex vẫn hiển thị icon và unlock đúng
8. Kiểm tra Unity Console không có CS#### errors hoặc runtime red errors

If any verify step fails, do NOT merge agent/dev into Android/Release.

**Context & Constraints:**
- `CodexTypes.PowerUp` đã tồn tại trong `CodexEnum.cs` — **không** cần thêm vào enum
- `PowerUp.csv` có 24 entries (id 1–24) tại `Assets/_Game/2.BUS/GamePlay/Battle/PowerUp/CsvConfig/PowerUp.csv`
- `PowerUpManager.ActivePowerUp(PowerUpModel model)` là điểm duy nhất để inject unlock — tất cả power-up activated đều đi qua đây
- Cần đảm bảo `CodexManager.UnlockEntry` được gọi đúng ngay sau `PowerUpEffectHandler.Apply(model)` (không trước, tránh unlock khi apply fail)
- `CodexCollection` ScriptableObject cần được cấu hình trong Unity Editor để thêm data group `PowerUp`
- Reward config: `MoneyTypes.Gem`, amount = 10 — giống pattern các type Hero/Skill/Avatar
- Pattern: không dùng Coroutine hay async void

**Related files:**
- `Assets/_Game/2.BUS/Features/Codex/Scripts/Controller/CodexEnum.cs` — enum đã có `PowerUp`
- `Assets/_Game/2.BUS/Features/Codex/Scripts/Controller/CodexManager.cs` — `UnlockEntry()` method
- `Assets/_Game/2.BUS/Features/Codex/Scripts/Controller/CodexItemController.cs` — switch lấy icon theo type
- `Assets/_Game/2.BUS/Features/Codex/Scripts/Data/CodexCollection.cs` — ScriptableObject data
- `Assets/_Game/2.BUS/Features/Codex/Scripts/Data/CodexModel.cs` — Model structure
- `Assets/_Game/2.BUS/GamePlay/Battle/PowerUp/Scripts/Controller/PowerUpManager.cs` — inject `UnlockEntry` vào `ActivePowerUp()`
- `Assets/_Game/2.BUS/GamePlay/Battle/PowerUp/CsvConfig/PowerUp.csv` — source data (24 entries)

**Acceptance criteria:**
- [ ] `CodexItemController` switch lấy icon handle case `CodexTypes.PowerUp` không còn throw/return null | Verify: play test mở Codex tab PowerUp
- [ ] `PowerUpManager.ActivePowerUp()` gọi `CodexManager.UnlockEntry(CodexTypes.PowerUp, model.id)` sau apply | Verify: đọc code
- [ ] Kích hoạt power-up id=1 trong trận → Codex tab PowerUp entry id=1 chuyển sang trạng thái Unlocked | Verify: play test
- [ ] Entry Unlocked có reward 10 Gem, chưa claim → nút claim hiển thị | Verify: play test
- [ ] Claim reward → nhận đúng 10 Gem | Verify: PlayerResource
- [ ] CodexCollection ScriptableObject có data group `PowerUp` với 24 entries (id 1–24) | Verify: Inspector
- [ ] `GetTotalCount(CodexTypes.PowerUp)` trả về 24 | Verify: cheat log
- [ ] Compiles in Unity | Verify: Unity Console no CS#### errors
- [ ] [CONSOLE] Không có error/warning mới | Verify: Play scene end-to-end

**Guardrails:**
- [ ] [ASYNC] Không dùng Coroutine hay async void | Verify: grep
- [ ] [DOUBLE-SUBMIT] UnlockEntry idempotent (HashSet.Add trả false nếu đã unlock) — không cần thêm guard | Verify: đọc code
- [ ] [SAVE] `CodexManager.UnlockEntry` đã tự gọi `SaveData()` bên trong — không cần gọi thêm | Verify: đọc code

**Guardrails skipped:** TIME, LOCALIZE (tên power-up đã có trong CSV), BACKEND-SECURITY, ANDROID-BUILD, MOBILE-PERF, PERSIST-RESTART

**Manual verify steps:**
1. Mở game, vào Codex → tab PowerUp: tất cả entries hiển thị icon đúng, trạng thái Locked
2. Vào trận, nhặt và kích hoạt power-up bất kỳ (ví dụ Nam Châm id=1) → kết thúc trận
3. Vào Codex → tab PowerUp → entry Nam Châm (id=1) chuyển Unlocked, nút claim hiện
4. Claim → nhận 10 Gem, nút claim ẩn đi
5. Kích hoạt cùng power-up lần nữa trong trận → entry không bị duplicate unlock, không lỗi

If any verify step fails, do NOT merge agent/dev into Android/Release.
