# DATA SYSTEM
**Player:** Use `DataPlayer`. Access via `PlayerDataManager.[Module]`.
**Config:** Use `DataManager` for read-only.
**Save:** NEVER `Save()` in Update loops.
**Defaults:** Must have fallback in `SetupDefaultData()`.