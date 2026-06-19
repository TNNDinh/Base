### [MEDIUM] Mechanic: Linked Key

**Tier:** M

**Description:**
2 chìa khóa khác màu liên kết với nhau (hình chữ L). Nếu 1 trong 2 key mở được ổ khóa bất kỳ (cùng màu) → phá hủy linked key đó và spawn ra 1 normal key với màu còn lại. Nếu cắm vào ổ nhưng không mở khóa (khác màu) → không có gì xảy ra. Unlock ở level 16.

**Context & Constraints:**
- Extend `Key` base. Linked key giữ 2 màu; khi 1 nửa match lock → despawn linked, spawn normal key màu còn lại tại vị trí.
- Pattern: `UniTask`, DOTween, `TigerForge` event khi spawn key mới.
- Chỉ spawn khi unlock + có trong level data.

**Related files:**
- `Assets/_Game/2.BUS/Features/Gameplay/LinkedKey.cs`
- `Assets/_Game/2.BUS/Features/Gameplay/BoardController.cs`

**Completion criteria:**
- [ ] 1 nửa linked key match lock cùng màu → despawn, spawn normal key màu còn lại | Verify: Play Mode
- [ ] Cắm vào ổ khác màu → không gì xảy ra | Verify: thử
- [ ] Key spawn ra chơi tiếp như key thường | Verify: tiếp tục clear
- [ ] Compiles in Unity | Verify: Console
- [ ] [EVENT] spawn key qua TigerForge | Verify: grep

**Required verification steps after loop stops (manual):**
1. Level có Linked Key → mở 1 màu → ra key màu còn lại → clear tiếp.
