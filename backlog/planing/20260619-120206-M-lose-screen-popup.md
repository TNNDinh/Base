### [HIGH] Lose screen popup (Keep Playing / Pay to continue / Out of time)

**Tier:** M

**Backed by workflow:** `/new-ui`
**Workflow args:** `LoseScreen`

**Description:**
Khi thua (hết giờ): hiện popup "Keep Playing" gồm Currency bar, nút Exit, thông tin thời gian được cộng thêm, nút "Play On", và "Hold to see board". Bấm Play On → -900 coin, quay lại gameplay +20s. Bấm Exit → tắt popup, hiện popup "Out of time" (Play again / Home). Hold vào "Hold to see board" → ẩn popup để xem board phía sau; thả tay → hiện lại popup.

**Context & Constraints:**
- Pattern: `FeatureBaseController`, `UIManager.Show/Hide`.
- Phụ thuộc Currency system (-900 coin) và GameplayController (cộng 20s, replay).
- Nếu không đủ 900 coin → xử lý (mở shop / noti) — theo Purchase flow của base.
- "Hold to see board" dùng pointer down/up để toggle ẩn/hiện popup.

**Related files:**
- `Assets/_Game/2.BUS/Features/LoseScreen/LoseScreenController.cs`

**Completion criteria:**
- [ ] Thua → popup Keep Playing hiện đúng thành phần | Verify: để hết giờ
- [ ] Play On → -900 coin, về gameplay +20s | Verify: bấm khi đủ coin
- [ ] Exit → tắt Keep Playing, hiện Out of time (Play again / Home) | Verify: bấm Exit
- [ ] Hold to see board → ẩn popup khi giữ, hiện lại khi thả | Verify: giữ/thả
- [ ] Compiles in Unity | Verify: Console
- [ ] [UI] UIManager.Show/Hide | Verify: grep SetActive
- [ ] [BOUNDARY] Không đủ 900 coin → không trừ âm, xử lý an toàn | Verify: coin < 900

**Required verification steps after loop stops (manual):**
1. Thua → Keep Playing → Play On (đủ coin) về gameplay +20s.
2. Exit → Out of time → Play again / Home.
3. Hold to see board ẩn/hiện đúng.
