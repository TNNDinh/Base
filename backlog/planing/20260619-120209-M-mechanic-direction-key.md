### [MEDIUM] Mechanic: Direction Key

**Tier:** M

**Description:**
Chìa khóa chỉ di chuyển theo hướng mũi tên (lên-xuống HOẶC trái-phải), không di chuyển chéo. Drag theo hướng mũi tên: hợp lệ. Drag chéo / sai hướng: không có gì xảy ra. Unlock ở level 6 (theo progression).

**Context & Constraints:**
- Extend `Key` base từ task core-gameplay. Chỉ override logic drag/move hợp lệ.
- Pattern: `UniTask`, DOTween cho snap. Color match logic vẫn như key thường khi tới được lock.
- Chỉ spawn khi feature Direction Key đã unlock (BoardController/level data quyết định).

**Related files:**
- `Assets/_Game/2.BUS/Features/Gameplay/DirectionKey.cs`
- `Assets/_Game/2.BUS/Features/Gameplay/BoardController.cs` — spawn theo level data

**Completion criteria:**
- [ ] Drag đúng hướng mũi tên → di chuyển | Verify: Play Mode
- [ ] Drag chéo/sai hướng → không gì xảy ra | Verify: thử drag chéo
- [ ] Cắm vào lock cùng màu → match như key thường | Verify: clear bằng direction key
- [ ] Compiles in Unity | Verify: Console
- [ ] [BOUNDARY] Drag biên/ngoài hướng không crash | Verify: drag mọi hướng

**Required verification steps after loop stops (manual):**
1. Level có Direction Key → chỉ di chuyển theo mũi tên, match đúng màu.
