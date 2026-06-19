### [MEDIUM] Mechanic: Frozen Key

**Tier:** M

**Description:**
Chìa khóa bị đóng băng: có texture băng phủ lên và số lượt đếm để phá băng. Drag vào frozen key → không có gì xảy ra. Mỗi khi người chơi mở 1 ổ khóa bất kỳ → số trên băng -1. Khi số = 0 → băng vỡ, key tương tác bình thường. Unlock ở level 26.

**Context & Constraints:**
- Extend `Key` base; thêm trạng thái frozen + counter. Lắng nghe event "lock opened" (từ core gameplay) để giảm counter.
- Pattern: `TigerForge` nghe sự kiện mở khóa; DOTween/VFX cho hiệu ứng vỡ băng.
- Số lượt khởi tạo lấy từ level data.

**Related files:**
- `Assets/_Game/2.BUS/Features/Gameplay/FrozenKey.cs`
- `Assets/_Game/2.BUS/Features/Gameplay/BoardController.cs`

**Completion criteria:**
- [ ] Frozen key không drag được khi còn băng | Verify: thử drag
- [ ] Mỗi lần mở 1 lock bất kỳ → counter -1 | Verify: mở khóa, xem số
- [ ] Counter = 0 → băng vỡ, key dùng bình thường | Verify: mở đủ số lần
- [ ] Số lượt lấy từ level data | Verify: so CSV
- [ ] Compiles in Unity | Verify: Console
- [ ] [EVENT] nghe sự kiện mở khóa qua TigerForge | Verify: grep

**Required verification steps after loop stops (manual):**
1. Level có Frozen Key → mở đủ số lock → băng vỡ → clear key.
