---
trigger: always_on
---

# DATA PLAYER
## Management
- Player Data: Via `DataPlayer`.
- Access: `PlayerDataManager.[Module]` (Fast). Avoid `DataPlayer.GetModule`.
- Read-only: Use `DataManager` (CSV/SO).

## Integrity
- Save: No `Save()` in Update.
- Defaults: Set in `SetupDefaultData`.
- Sync: `try-catch` Firebase ops + Local backup.
