---
description: Step 3 - Implement feature logic (Service, Utils, Constants)
---

# Step 3: Implement Feature Logic

This step combines Service, Follow Code, and Utils & Constants rules.

---

## Part A: Service Class

### Rules
- Service classes must be **static**
- Access player data via `DataPlayer.GetModule<T>()`
- Access config data via `DataManager`

### Example
```csharp
public static class YourFeatureService
{
    public static void DoSomething()
    {
        var playerData = DataPlayer.GetModule<YourFeaturePlayerData>();
        var configData = DataManager.GetConfig<YourFeatureCollection>();
        // Logic here
    }
}
```

### Location
Place in `Scripts/Controller/` folder.

---

## Part B: Dependency Rules

### Allowed Dependencies
```
Service → PlayerData ✅
Service → DataManager ✅
PlayerData → Service ❌ (NOT ALLOWED)
```

### Summary
| Layer | Can Call | Cannot Call |
|-------|----------|-------------|
| Service | PlayerData, DataManager | - |
| PlayerData | - | Service |

**Rationale**: PlayerData stays as pure data layer without business logic dependencies.

---

## Part C: Utils & Constants

### PathResourceUtils
Store all **resource paths**:
```csharp
public static readonly string FEATURE_PREFAB_PATH = "Prefabs/UI/FeatureName/";
```

### GameConstants
Store all **game constants**:
```csharp
public const int FEATURE_MAX_VALUE = 100;
```

### Usage
```csharp
var path = PathResourceUtils.FEATURE_PREFAB_PATH + "MyPrefab";

if (value >= GameConstants.FEATURE_MAX_VALUE) { }
```

---

## Checklist
- [ ] Create static Service class
- [ ] Implement core feature methods
- [ ] Verify dependency direction (Service → Data, not Data → Service)
- [ ] Add paths to PathResourceUtils (if needed)
- [ ] Add constants to GameConstants (if needed)
- [ ] Connect Service to Screen Controller
