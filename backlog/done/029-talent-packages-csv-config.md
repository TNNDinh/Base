# [MEDIUM] TalentPackages: chuyển 5 threshold constants sang CSV config

**Completed on:** 2026-06-05 (commit `fd7f25a`)

**Fix Summary:** Created `TalentPackagesConfigModel` and `TalentPackagesConfigCollection`, registered them in `CsvAssetDir` and `DataManagerAutoGenerate`, created the CSV with 5 balance thresholds, and replaced all 5 hardcoded `const int MIN_*` values in `TalentPackagesManager.cs` with `DataManager.TalentPackagesConfig.GetConfig().<field>`. SECONDS_PER_DAY const retained as a universal constant.

**Quality gates:**
- Code review: warn (rounds used: 1) — minor: removed incorrect `[Serializable]` from ScriptableObject collection class (fixed inline before commit)
- Security review: skipped (no sensitive files)
- QA verify: warn (rounds used: 1) — same [Serializable] pattern finding; fixed inline

**Preflight note:** Preflight reported 4 "definite" findings, all false positives in `.md` markdown files (preflight regex matched Vietnamese task text). Unity MCP confirmed 0 compile errors.

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Happy path — mở Unity Play mode, vào màn hình TalentPackShop. Set playerLevel >= 50 (via debug tool hoặc DataPlayer override), xác nhận CanShowInstantLevelUp() trả về true và offer hiện đúng.
2. Edge case — mở Assets/Csv/Collection/Packages/TalentPackagesConfig.csv, đổi min_player_level_for_instant_level_up thành 99, lưu, vào Play mode, xác nhận offer InstantLevelUp KHÔNG hiển thị khi playerLevel < 99. Sau đó reset lại thành 50.
3. Regression — mở Unity Console sau Play, xác nhận không có NullReferenceException hoặc IndexOutOfRangeException từ DataManager.TalentPackagesConfig.GetConfig().
4. File structure — mở Unity Project window, tìm Assets/Csv/Collection/Packages/TalentPackagesConfig, xác nhận ScriptableObject asset được import đúng (type = TalentPackagesConfigCollection, Inspector hiện dataGroups[0] với 5 fields và giá trị đúng từ CSV).
