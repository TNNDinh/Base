### [MEDIUM] Color config CSV (10 colors with hex)

**Tier:** S

**Description:**
Tạo CSV/SO cấu hình bảng màu key/lock dùng chung. 10 màu từ sheet: Đỏ FF2B18, Vàng FFFB12, Xanh nước biển 1B81FC, Xanh lá cây 9AF941, Hồng FF73CE, Tím 9C35FF, Cam FE9025, Xanh tía 01F9A2, Nâu BF6046, Xanh lá cây đậm 37893B. Key/Lock lấy màu theo id từ bảng này. Tham chiếu Figma trong sheet.

**Context & Constraints:**
- Theo skill `csv-config`: CSV (id, name, hex) + model + collection read-only qua `DataManager`, hoặc ScriptableObject palette nếu hợp lý hơn.
- Key/Lock và cột C-1..C-10 của level config map theo id màu này.

**Related files:**
- `Assets/_Game/Csv/Color/ColorConfig.csv`
- `Assets/_Game/2.BUS/Features/Gameplay/ColorConfigCollection.cs`

**Completion criteria:**
- [ ] CSV có 10 màu đúng hex từ sheet | Verify: mở CSV so sheet
- [ ] Key/Lock render đúng màu theo id | Verify: spawn key id từng màu
- [ ] Compiles in Unity | Verify: Console
- [ ] [CSV-CONFIG] màu từ config, không hardcode hex trong code | Verify: grep

**Guardrails skipped:** none
