---
description: Workflow for creating a new IAP Package feature in Unity project
---

// turbo-all
# Create New IAP Package Workflow
As a Unity Senior Developer, follow these steps to create a new IAP Package feature.

## 1. ARGUMENT PARSING
Parse `{{args}}` with format: `PackageName: Description`

**Examples:**
- `WeeklyGem: Weekly gem bundle package with bonus rewards`
- `VIPPack: VIP exclusive package with premium items`

**Rules:**
- If no colon found → treat entire `{{args}}` as PackageName with empty Description
- PackageName MUST be in **PascalCase** and end with `Pack` suffix
- Description is optional

## 2. DESCRIPTION ANALYSIS
Determine the package requirements by priority order:

| Priority | Source | Action |
|----------|--------|--------|
| 1st | User attached file (image, .md, .txt, .pdf) | Read and analyze as complete requirements |
| 2nd | Text description from `{{args}}` | Use as package specification |
| 3rd | No description provided | Create minimal structure only |

## 3. REFERENCE STUDY
**Required reading before implementation:**

1. **Base Model Template:**
   - Path: `Assets/_Game/2.BUS/DataConfigs/Models/PackageTemplateModel.cs`
   - Purpose: Understand base model fields (name, profit, rewards, packId)

2. **Purchase Controller Template:**
   - Path: `Assets/_Game/2.BUS/Features/Package/Scripts/Controller/PurchaseTemplateController.cs`
   - Purpose: Understand how UI handles IAP purchases

3. **Package Manager:**
   - Path: `Assets/_Game/2.BUS/Features/Package/Scripts/Controller/PackageManager.cs`
   - Purpose: Understand purchase tracking (IsPurchase, PurchasePack, PurchaseDailyPack, PurchaseWeeklyPack)

4. **Package Examples (choose relevant ones):**
   - `Assets/_Game/2.BUS/Features/StarterPack/` - Time-limited package with duration/comebackAfter
   - `Assets/_Game/2.BUS/Features/GemRefillPack/` - Gem-based trigger package
   - `Assets/_Game/2.BUS/Features/JewelPack/` - Simple time-limited package

## 4. DIRECTORY STRUCTURE
Create the following hierarchy inside `Assets/_Game/2.BUS/Features/`:

```
[PackageName]/
├── Resources/
└── Scripts/
    ├── Controller/
    │   ├── [PackageName]Controller.cs
    │   └── [PackageName]Manager.cs
    └── Data/
        ├── [PackageName]Model.cs
        ├── [PackageName]Collection.cs
        └── Player[PackageName]Data.cs
```

## 5. CODE GENERATION

### A. [PackageName]Model.cs
- **Location:** `[PackageName]/Scripts/Data/`
- **Inheritance:** Must inherit from `PackageTemplateModel`
- **Rules:**
  - Do NOT use namespace
  - Add `[Serializable]` attribute
  - Add custom fields based on package type:
    - `duration` (int) - Time package is available (seconds)
    - `comebackAfter` (int) - Cool down before package reappears (seconds)
    - Custom trigger fields if needed

**Example:**
```csharp
using System;

[Serializable]
public class [PackageName]Model : PackageTemplateModel
{
    /// <summary>
    /// Thời gian tồn tại của gói (giây)
    /// </summary>
    public int duration;

    /// <summary>
    /// Thời gian quay trở lại sau khi gói hết hạn
    /// </summary>
    public int comebackAfter;
}
```

### B. [PackageName]Collection.cs
- **Location:** `[PackageName]/Scripts/Data/`
- **Rules:**
  - Inherit from `ScriptableObject`
  - Do NOT use namespace
  - **MANDATORY:** Main data array field MUST be named `dataGroups`
  - Add helper methods: `GetRewards(int index)`, `GetPack(int index)`

**Example:**
```csharp
using System;
using UnityEngine;

[Serializable]
public class [PackageName]Collection : ScriptableObject
{
    public [PackageName]Model[] dataGroups;

    public Resource[] GetRewards(int packIndex) => dataGroups[packIndex].rewards;

    public [PackageName]Model GetPack(int packIndex) => dataGroups[packIndex];
}
```

### C. Player[PackageName]Data.cs
- **Location:** `[PackageName]/Scripts/Data/`
- **Rules:**
  - Do NOT use namespace
  - Add `[Serializable]` attribute
  - Include time tracking dictionary for package state

**Example:**
```csharp
using System;
using System.Collections.Generic;

[Serializable]
public class Player[PackageName]Data
{
    public Dictionary<int, long> PackStartTime = new();
}
```

### D. [PackageName]Manager.cs
- **Location:** `[PackageName]/Scripts/Controller/`
- **Inheritance:** `DataPlayerBaseGeneric<Player[PackageName]Data>`
- **Rules:**
  - Use namespace: `Assets._Game._2.BUS.Features.[PackageName].Scripts.Controller`
  - Include `PlayerData` property
  - Implement key methods:
    - `GetEndTime(int packIndex)` - Calculate when package expires
    - `CanShowPack(int packIndex)` - Check if package should be displayed
    - `InitStartTime(int packIndex)` - Initialize package start time

**Required registration in PlayerDataManager.cs:**
```csharp
// Add using statement at top
using Assets._Game._2.BUS.Features.[PackageName].Scripts.Controller;

// Add field
private static [PackageName]Manager _[packageName];

// Add property
public static [PackageName]Manager [PackageName]
{
    get { return _[packageName] ??= DataPlayer.GetModule<[PackageName]Manager>(); }
    set => _[packageName] = value;
}
```

### E. [PackageName]Controller.cs
- **Location:** `[PackageName]/Scripts/Controller/`
- **Inheritance:** `GameFeatureBaseController` (which itself inherits `FeatureBaseController` — adds `FeatureType` for automatic open/close event push). Defined at `Assets/_Game/4.CORE/Modules/UIModule/GameFeatureBaseController.cs`.
- **Rules:**
  - Use namespace: `Assets._Game._2.BUS.Features.[PackageName].Scripts.Controller`
  - Include `PurchaseTemplateController` reference for IAP handling
  - Include `UI_CooldownTimeView` for time-limited packages
  - Override `LoadData()` to initialize package data
  - Override `CloseMe()` to emit close event
  - Set `FeatureType` in Inspector (TabGroup "Common") to the matching `EnumBase.Features` value so open/close events fire correctly

**Example:**
```csharp
using Assets._Game._2.BUS.Features.Package.Scripts.Controller;
using Assets._Project.Core.Extensions.UI;
using Assets.Scripts._2.BUS.DataConfigs;
using BlackFace.Libraries.Modules.UIModule;
using Sirenix.OdinInspector;
using TigerForge;
using UnityEngine;
using System;

namespace Assets._Game._2.BUS.Features.[PackageName].Scripts.Controller
{
    internal class [PackageName]Controller : GameFeatureBaseController
    {
        [SerializeField]
        [TabGroup("Cấu hình")]
        [Required]
        private PurchaseTemplateController _purchase;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Required]
        private int _packIndex;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Required]
        private UI_CooldownTimeView _cooldownTime;

        protected override void LoadData()
        {
            base.LoadData();

            _purchase.InitData(DataManager.[PackageName].GetPack(_packIndex));
            _cooldownTime.InitCustomCooldown([PackageName]Manager.GetEndTime(_packIndex), () => CloseMe());
        }

        public override void CloseMe(Action completeAction = null)
        {
            base.CloseMe(() =>
            {
                EventManager.EmitEvent(nameof([PackageName]Controller));
            });
        }
    }
}
```

## 6. DATA MANAGER REGISTRATION
Register Model/Collection in DataManager:

1. **Add to `CsvAssetDir.cs`:**
   - Path: `Assets/_Game/4.CORE/Modules/CsvReaders/CsvAssetDir.cs`
   - Format: `public const string [PackageName] = "[PackageName]";`
   - Note: Value is just the bare filename (without extension). `ResLoader` resolves the CSV inside the package's `CsvConfig/` folder.

2. **Add to `DataManagerAutoGenerate.cs`:**
   - Path: `Assets/_Game/2.BUS/DataConfigs/DataManagerAutoGenerate.cs`
   - Format: `public static [PackageName]Collection [PackageName] => Get<[PackageName]Collection>();`

3. **Register IAP product IDs in `GameSystems.cs`:**
   - Path: `Assets/_Game/2.BUS/Systems/GameSystems.cs`
   - Inside `InitAllPurchasePackage()`, add a line to the `consumablePack` list **before** the `Where` filter:
   ```csharp
   consumablePack.AddRange(DataManager.[PackageName].dataGroups.Select(x => x.packId));
   ```
   - Pattern: use `.Select(x => x.packId)` for collections where each entry is a separate pack (same as `StarterPack`, `JewelPack`, `GloryPassPack`).

## 7. CSV DATA FILE
**Create CSV file at:** `Assets/_Game/2.BUS/Features/[PackageName]/CsvConfig/[PackageName].csv`

> ❌ Do **NOT** place CSV at `Assets/Csv/Collection/Packages/...` — that legacy path is obsolete (see `.agents/skills/csv-config/SKILL.md`).

📖 **MUST READ:** `.agents/skills/csv-config/SKILL.md` for complete guide.

### Package CSV Structure:
| Column | Type | Description |
|--------|------|-------------|
| `pack_id` | string | IAP product ID (e.g., `com.blackface.survivor.blaze.[package_name]_1`) |
| `duration` | int | Package availability duration in seconds (86400 = 1 day) |
| `comeback_after` | int | Cool down duration in seconds before package reappears |
| `profit` | int | Value multiplier displayed to user (e.g., 1000 = x10) |
| `name` | string | Localization key for package name (e.g., `#[package_name]_1`) |
| `res_type` | int | Int value of `EnumBase.ResourceTypes` (e.g. Money=1, Hero=3) |
| `res_id` | int | Resource ID from corresponding enum |
| `res_number` | long | Amount of resource |
| `bonus` | int | Bonus percentage (optional) |
| `stage_bonus` | int | Stage-based bonus (optional) |
| `custom_value` | string | Custom data (optional) |

### CSV Example (Multiple rewards per pack):
```csv
pack_id,duration,comeback_after,profit,name,res_type,res_id,res_number,bonus,stage_bonus,custom_value
com.blackface.survivor.blaze.[package]_1,86400,86400,1000,#[package]_1,1,22,1,,,
,,,,,1,2,200,,,
,,,,,1,16,10,,,
com.blackface.survivor.blaze.[package]_2,86400,86400,1500,#[package]_2,3,2,1,,,
,,,,,1,2,500,,,
```

**Important:** Empty `pack_id` means the row belongs to the previous pack's rewards array.

## 8. COMMON USING STATEMENTS
```csharp
// Controller
using System;
using Assets._Game._2.BUS.Features.Package.Scripts.Controller;
using Assets._Project.Core.Extensions.UI;
using Assets.Scripts._2.BUS.DataConfigs;
using Assets.Scripts._4.CORE.GameSystems;
using BlackFace.Libraries.Modules.UIModule;
using Sirenix.OdinInspector;
using TigerForge;
using UnityEngine;

// Data files
using System;
using System.Collections.Generic;
using UnityEngine;
```

## 9. PURCHASE TYPE OPTIONS
Reference from `PackageManager.PurchaseTypes`:
| Type | Description |
|------|-------------|
| `Free` | No cost, direct claim |
| `Ads` | Watch ad to purchase |
| `Currency` | Use in-game currency |
| `Iap` | Real money IAP (default for packages) |

## 10. UI PREFAB CREATION (Required for every package)
Every IAP package has a popup UI. Delegate to the `/new-ui` workflow at [.agents/workflows/new-ui.md](.agents/workflows/new-ui.md) with the same `[PackageName]`.

- Because the name ends with `Pack`, `/new-ui` automatically routes to the **Package branch**:
  - Base template: `Assets/Resources/Prefabs/Templates/PackageTemplate.prefab` (NOT `FeatureTempate.prefab`).
  - Creates a **Prefab Variant** at `Assets/_Game/2.BUS/Features/[PackageName]/Resources/[PackageName].prefab`.
  - Binds `[PackageName]Controller.cs` (generated in Step 5.E) to the root GameObject.
  - **After binding the Controller**, set `ClickBackgroundToExit = true` on the `[PackageName]Controller` component (serialized field inherited from `FeatureBaseController`).
  - Wires `_purchase` → existing `Popup/content/PurchaseTemplate` (do NOT duplicate).
  - Adds and wires `_cooldownTime` only if the package is time-limited (`duration > 0`).
- Verify after creation that the prefab still shows as a **Variant** of `PackageTemplate.prefab` (Variant Parent populated in Inspector).

## 11. FINAL CHECKLIST
- [ ] All files follow naming convention (end with `Pack` suffix)
- [ ] `[PackageName]Model.cs` inherits `PackageTemplateModel`
- [ ] `[PackageName]Collection.cs` has `dataGroups` array
- [ ] `[PackageName]Manager.cs` registered in `PlayerDataManager.cs`
- [ ] `CsvAssetDir.cs` updated with path constant
- [ ] `DataManagerAutoGenerate.cs` updated with collection property
- [ ] `GameSystems.InitAllPurchasePackage()` updated with `DataManager.[PackageName].dataGroups.Select(x => x.packId)`
- [ ] CSV file created at `Assets/_Game/2.BUS/Features/[PackageName]/CsvConfig/[PackageName].csv`
- [ ] IAP product IDs configured correctly (format: `com.blackface.survivor.blaze.[package_name]_N`)
- [ ] Localization keys added for package names
- [ ] `/new-ui [PackageName]` invoked → prefab variant created at `Features/[PackageName]/Resources/[PackageName].prefab` (Package branch)
- [ ] Controller's `_purchase`, `_packIndex`, `_cooldownTime` (if time-limited) bound in Inspector