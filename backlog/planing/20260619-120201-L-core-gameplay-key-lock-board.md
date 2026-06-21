### [HIGH] Core gameplay: key→lock board, drag-match, win/lose timer

**Tier:** L

**Backed by workflow:** `/new-feature`
**Workflow args:** `Gameplay: Color Lock Jam core board — drag colored keys into matching colored locks before the timer runs out`

**Description:**
Màn gameplay cốt lõi của Color Lock Jam. Trên một board cho sẵn có N chìa khóa (key) màu và N ổ khóa (lock) màu. Người chơi drag một key vào một lock: nếu **cùng màu** thì cả key và lock biến mất; nếu khác màu thì không có gì xảy ra. Hết tất cả key/lock trong thời gian quy định → thắng; hết giờ mà còn key/lock → thua. Đây là nền cho tất cả mechanic và booster, nên cần kiến trúc mở rộng (key type, lock type, board loader từ level data).

**Cấu trúc board (bổ sung từ ref game — GDD gốc thiếu):**
- Board có **tường bao quanh** (wall border) tạo thành khung kín.
- **Key chỉ nằm TRONG lòng board** (các ô lưới bên trong), không ra ngoài.
- **Lock gắn TRÊN tường** (mounted trên viền tường, hướng vào trong); key được kéo ra phía lock trên tường để mở.
- Key/Lock có nhiều hình dạng khác nhau (art) — placeholder mô tả bằng cube là chấp nhận được.

**Context & Constraints:**
- Pattern: `FeatureBaseController` cho UI scene, `UIManager.Show/Hide`, `UniTask` cho async, `TigerForge`+`EventName` cho event (KeyMatched, KeyMoved, LevelWin, LevelLose), DOTween cho anim drag/snap.
- Board/level data nạp từ level config (xem task `level-config-csv`). Mỗi lock có thuộc tính số key chứa được (1/2/3).
- Tách rõ: `Key` (base, có color), `Lock` (base, có color + capacity), `BoardController`, `GameplayController` (timer, win/lose). Mechanic/booster sẽ extend các base này.
- Time per level lấy từ level data, KHÔNG hardcode.

**Related files:**
- `Assets/_Game/2.BUS/Features/Gameplay/` — scaffold scene + controller mới
- `Assets/_Game/2.BUS/Features/Gameplay/Key.cs` — base key (color, drag)
- `Assets/_Game/2.BUS/Features/Gameplay/Lock.cs` — base lock (color, capacity)
- `Assets/_Game/2.BUS/Features/Gameplay/BoardController.cs` — spawn/layout từ level data
- `Assets/_Game/2.BUS/Features/Gameplay/GameplayController.cs` — timer, win/lose, events

**Completion criteria:**
- [ ] Board spawn đúng số key/lock theo level data | Verify: load level 1, đếm object
- [ ] Drag key cùng màu vào lock → cả 2 biến mất; khác màu → không gì xảy ra | Verify: thao tác trong Play Mode
- [ ] Hết key/lock trước khi hết giờ → bắn event LevelWin | Verify: clear level 1
- [ ] Hết giờ còn key/lock → bắn event LevelLose | Verify: để timer chạy hết
- [ ] Timer đếm ngược đúng thời gian từ level data | Verify: so với CSV level
- [ ] Compiles in Unity (no CS#### errors) | Verify: Unity Console
- [ ] [EVENT] Win/Lose/Match qua TigerForge EventName | Verify: grep direct calls
- [ ] [ASYNC] Dùng UniTask, không Coroutine/async void | Verify: grep
- [ ] [CSV-CONFIG] Thời gian/số lượng lấy từ level data, không magic number | Verify: grep

**Required verification steps after loop stops (manual):**
1. Load level 1 → drag hết key đúng màu → thấy màn Win.
2. Để hết giờ → thấy màn Lose.
3. Drag key khác màu vào lock → không có gì xảy ra.
