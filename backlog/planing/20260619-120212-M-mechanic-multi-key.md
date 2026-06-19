### [MEDIUM] Mechanic: Multi Key

**Tier:** M

**Description:**
Chìa khóa nối liền nhiều màu (2, 3, hoặc nhiều). Khác Linked Key: chỉ có thể cắm vào ổ khóa cùng màu với **phần đầu** của Multi Key. Case 1: cắm vào ổ trùng màu đầu khóa → đầu khóa biến mất, nổ ra phần chìa khóa còn lại (đầu kế tiếp thành đầu mới). Case 2: cắm vào ổ khác màu đầu khóa → không cắm được. Unlock ở level 36.

**Context & Constraints:**
- Extend `Key` base; lưu danh sách màu theo thứ tự (queue). Chỉ màu đầu hợp lệ để match.
- Pattern: `UniTask`, DOTween cho anim tách đầu; `TigerForge`.
- Số màu lấy từ level data.

**Related files:**
- `Assets/_Game/2.BUS/Features/Gameplay/MultiKey.cs`
- `Assets/_Game/2.BUS/Features/Gameplay/BoardController.cs`

**Completion criteria:**
- [ ] Cắm ổ trùng màu đầu → đầu biến mất, lộ màu kế | Verify: Play Mode
- [ ] Cắm ổ khác màu đầu → không cắm được | Verify: thử
- [ ] Hết các đầu màu → key biến mất hoàn toàn | Verify: clear hết
- [ ] Số màu lấy từ level data | Verify: so CSV
- [ ] Compiles in Unity | Verify: Console

**Required verification steps after loop stops (manual):**
1. Level có Multi Key → cắm lần lượt từng màu đầu → clear.
