### [HIGH] Level config CSV (50 levels: timer, board, key/lock/color counts)

**Tier:** S

**Description:**
Tạo CSV cấu hình level + model/collection để GD điền. Mỗi level: Difficulty (Normal/Hard/Very Hard), Level Timer (sec), Board Size, Key Count, Lock Count, Color Count, danh sách màu dùng (C-1..C-10 boolean), level blockers/mechanics. Dữ liệu mẫu 50 level đã có trong sheet (tab level data). Core gameplay & BoardController đọc từ đây.

**Context & Constraints:**
- Theo skill `csv-config` của project: CSV + C# model + Collection (read-only qua `DataManager`).
- Không hardcode số liệu level trong code — tất cả từ CSV.
- Map cột màu C-1..C-10 sang color config (task color-config-csv).

**Related files:**
- `Assets/_Game/Csv/Level/LevelConfig.csv`
- `Assets/_Game/2.BUS/Features/Level/LevelConfigModel.cs`
- `Assets/_Game/2.BUS/Features/Level/LevelConfigCollection.cs`

**Completion criteria:**
- [ ] CSV có đủ cột timer/board/key/lock/color + 50 dòng mẫu | Verify: mở CSV
- [ ] Model/Collection load đúng qua DataManager | Verify: log level 1 lúc runtime
- [ ] BoardController/GameplayController đọc timer & counts từ đây | Verify: đổi CSV thấy đổi
- [ ] Compiles in Unity | Verify: Console
- [ ] [CSV-CONFIG] không magic number level trong code | Verify: grep

**Guardrails skipped:** none
