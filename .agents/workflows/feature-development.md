---
description: Master workflow for developing a complete feature from start to finish.
---
# Feature Development Workflow

This is the **master workflow** for creating a new feature. Follow these steps in order.

---

## Step 1: Create Folder Structure
**Reference**: `/ui-features-rule`

Create the feature folder in `Assets/_Project/Features/UI/` with this structure:
```
FeatureName/
├── Scripts/
│   ├── Controller/   # Service classes
│   └── Data/         # PlayerData, ScriptableObject configs
├── Visuals/          # Art assets
└── Resources/        # Prefabs, screens
```

---

## Step 2: Design CSV Data
**Reference**: `/csv-design`

1. Define CSV with `snake_case` headers.
2. Place CSV in `Assets/_Project/Csv/Collection/Features/[FeatureName]/`.
3. Create C# Model & Collection classes (`camelCase`).
4. Use arrays for multi-element fields, single fields otherwise.
5. Do NOT write custom load functions or use `[CreateAssetMenu]`.

---

## Step 3: Create User Data Class
**Reference**: `/user-data-rule`

1. Create PlayerData class in `Scripts/Data/`.
2. Inherit from `DataPlayerBaseGeneric<T>`.
3. Only implement **CRUD validation logic** — no business logic.
4. **Register** the new data class in `PlayerDataManager.cs`.

```csharp
public class YourPlayerData : DataPlayerBaseGeneric<YourDataModel>
{
    // CRUD validation only
}
```

---

## Step 4: Review Dependency Rules
**Reference**: `/follow-code-rule`

Before writing Service logic, remember:
```
Service → PlayerData ✅
Service → DataManager ✅
PlayerData → Service ❌ (NOT ALLOWED)
```

---

## Step 5: Design Patterns & De-coupling
**Reference**: `/design-pattern-rule`

Before implementing Service or UI logic, review performance and coupling:
1. **Pooling**: Use `_Project/Core/Adapter/PoolAdapter`.
2. **Factory**: Use `_Project/Core/DesignPattern/Factory`.
3. **Singleton**: Inherit from `_Project/Core/DesignPattern/Singleton`.
4. **Communication**: Use `EasyEventManager` instead of Singletons where possible to reduce coupling.

---

## Step 6: Create Service Class
**Reference**: `/service-rule`

1. Create Service class in `Scripts/Controller/`.
2. Service must be **static**.
3. Access data via `DataPlayer.GetModule<T>()` and `DataManager`.

```csharp
public static class YourFeatureService
{
    public static void DoSomething()
    {
        var playerData = DataPlayer.GetModule<YourPlayerData>();
        var configData = DataManager.GetConfig<YourConfig>();
    }
}
```

---

## Step 7: Use Utils & Constants
**Reference**: `/utils-constants-rule`

When implementing Service logic:
- Store resource paths in `PathResourceUtils`.
- Store game constants in `GameConstants`.

```csharp
var path = PathResourceUtils.PREFAB_PATH + "MyPrefab";
if (level >= GameConstants.MAX_LEVEL) { }
```

---

## Checklist Summary

| Step | Action | Reference |
|------|--------|-----------|
| 1 | Create folder structure | `/ui-features-rule` |
| 2 | Design CSV & C# models | `/csv-design` |
| 3 | Create PlayerData & Register | `/user-data-rule` |
| 4 | Review dependency rules | `/follow-code-rule` |
| 5 | Apply Design Patterns | `/design-pattern-rule` |
| 6 | Create Service class | `/service-rule` |
| 7 | Use Utils & Constants | `/utils-constants-rule` |
