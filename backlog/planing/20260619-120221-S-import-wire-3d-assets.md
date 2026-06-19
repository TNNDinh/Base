### [MEDIUM] Import & wire 3D assets (keys, locks, ice)

**Tier:** S

**Description:**
Import và wire các asset 3D theo 2 bảng order asset trong sheet: key (key_0..key_4, tách đầu/thân/đuôi), lock (lock_0 chứa 1 key, lock_1 chứa 2, lock_3 chứa 3), ice (cục băng), và asset mechanic (Direction Key có mũi tên, Linked Key chữ L, Frozen Key, Multi Key nhiều màu). Style cartoon toy theo ref. Gắn prefab vào hệ thống spawn của BoardController + áp màu từ Color config.

**Context & Constraints:**
- Asset do art cung cấp; task này lo import settings + tạo prefab + wire vào spawn, KHÔNG tự tạo model.
- Màu áp runtime theo Color config (task color-config-csv), không bake màu cứng vào nhiều prefab.
- Lock prefab phân biệt capacity 1/2/3.

**Related files:**
- `Assets/_Game/Art/Prefabs/Keys/` — prefab key + mechanic variants
- `Assets/_Game/Art/Prefabs/Locks/` — prefab lock capacity 1/2/3
- `Assets/_Game/2.BUS/Features/Gameplay/BoardController.cs` — map type→prefab

**Completion criteria:**
- [ ] Prefab key/lock/ice + mechanic variants tạo xong | Verify: kiểm prefab
- [ ] BoardController spawn đúng prefab theo type | Verify: load level đủ loại
- [ ] Màu áp runtime từ Color config | Verify: cùng prefab khác màu
- [ ] Lock capacity 1/2/3 đúng prefab | Verify: level có lock 2/3 key
- [ ] Compiles in Unity | Verify: Console

**Guardrails skipped:** none
