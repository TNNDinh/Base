### [MEDIUM] Level Design Editor tool (in-Editor level builder)

**Tier:** L

**Description:**
Công cụ Editor cho GD xếp level. Chức năng: vẽ hình để generate board; đặt Key vào board (auto snap theo ô); đặt Lock vào board (auto snap vào viền ngoài board); đặt Linked Key (auto snap ô); đặt Frozen Key + nhập số lần phá băng (auto snap ô); đặt Direction Key / Multi Key tương tự; nút Save (xuất level đã design ra data); nút Delete (chọn object rồi xóa). Output level data tương thích Level config (task level-config-csv).

**Context & Constraints:**
- Unity Editor tool (EditorWindow / custom inspector), dùng Odin nếu phù hợp (đã có trong base).
- Output format khớp `LevelConfig`/board data để runtime load lại được.
- Auto-snap: key theo grid ô, lock theo viền ngoài.
- Tách logic data khỏi UI editor để tái dùng.

**Related files:**
- `Assets/_Game/2.BUS/Features/Level/Editor/LevelDesignerWindow.cs`
- `Assets/_Game/2.BUS/Features/Level/LevelData.cs` — serializable board (keys, locks, mechanics)

**Completion criteria:**
- [ ] Generate board từ hình vẽ | Verify: mở tool, vẽ board
- [ ] Đặt Key/Lock/Linked/Frozen/Direction/Multi auto-snap đúng | Verify: đặt từng loại
- [ ] Frozen Key nhập được số lần phá băng | Verify: đặt frozen, nhập số
- [ ] Save xuất level data; runtime load lại đúng | Verify: Save rồi Play load
- [ ] Delete object đã chọn | Verify: chọn + delete
- [ ] Compiles in Unity (Editor asm) | Verify: Console

**Required verification steps after loop stops (manual):**
1. Tạo 1 level bằng tool → Save → load runtime chơi được đúng layout.
