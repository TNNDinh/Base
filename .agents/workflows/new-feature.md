---
description: Complete workflow for creating a new Feature in Unity project
---

// turbo-all
# Create New Feature Workflow
As a Unity Senior Developer, follow these steps to create a new feature structure.
## 1. ARGUMENT PARSING
Parse `{{args}}` with format: `FeatureName: Description`
**Examples:**
- `TankTests: Feature for testing tank mechanics`
- `WinStreak: Reward system for consecutive wins`
**Rules:**
- If no colon found → treat entire `{{args}}` as FeatureName with empty Description
- FeatureName MUST be in **PascalCase**
- Description is optional
## 2. DESCRIPTION ANALYSIS
Determine the feature requirements by priority order:
| Priority | Source | Action |
|----------|--------|--------|
| 0th | TechSpec file (contains `# 10. Implementation Mapping`) | Parse sections 10.1-10.6 directly: Sub-Features, Player Save Data, Collections, UI Screens, Events, Dependency Graph. Use these as **structured input** instead of free-text analysis. |
| 1st | User attached file (image, .md, .txt, .pdf) | Read and analyze as complete requirements |
| 2nd | Text description from `{{args}}` | Use as feature specification |
| 3rd | No description provided | Create minimal empty structure only |

**TechSpec Detection:** If attached file contains heading `# 10. Implementation Mapping` → treat as TechSpec. Extract:
- 10.1 → FeatureName, Controller, Manager Type, Model/Collection
- 10.2 → Player Save Data fields
- 10.3 → CSV Columns for Collection
- 10.5 → Event Definitions (see Step 5.E)
- 10.7 → Registration Points

**For other attached files:**
- **Images**: Analyze UI mockup/design and implement UI elements accordingly
- **Markdown/Text files**: Use content as detailed requirements
- **Code files**: Use as reference/example for implementation style
## 3. REFERENCE STUDY
**Required reading before implementation:**
1. **Coding Style Template:**
   - Path: `Library/PackageCache/com.blackface.b-uimanager@*/Runtime/FeatureBaseController.cs` (UPM package — read-only reference)
   - Purpose: Understand coding style, naming conventions, base class structure
   - Note: The file is NOT in `Assets/_Game/4.CORE/Modules/UIModule/`. Use Glob `**/FeatureBaseController.cs` if the package hash changes.
2. **Feature Examples (choose relevant ones):**
   - `Assets/_Game/2.BUS/Features/EvolCondition/` - Data-driven feature example
   - `Assets/_Game/2.BUS/Features/LuckySpin/` - UI + Logic feature example
   - `Assets/_Game/2.BUS/Features/SevenDayLogin/` - Daily rewards feature example
   - `Assets/_Game/2.BUS/Features/WinStreak/` - Streak tracking feature example
3. **Skill Discovery (MANDATORY):**
   - List all directories in `.agents/skills/` to see available systems.
   - For EVERY technical requirement in the spec, check if a matching skill exists.
   - If a skill seems relevant, **MUST** read its `SKILL.md` before generating code.
## 4. DIRECTORY STRUCTURE
Create the following hierarchy inside `Assets/_Game/2.BUS/Features/`:

[FeatureName]/
├── Resources/
└── Scripts/
    ├── Controller/
    │   ├── [FeatureName]Controller.cs
    │   └── [FeatureName]Manager.cs
    └── Data/
        ├── [FeatureName]Model.cs      (if needed)
        └── [FeatureName]Collection.cs (if needed)

## 5. CODE GENERATION
### A. [FeatureName]Controller.cs
- **Location:** `[FeatureName]/Scripts/Controller/`
- **Inheritance:** Must inherit from `GameFeatureBaseController` (located at `Assets/_Game/4.CORE/Modules/UIModule/GameFeatureBaseController.cs`).
  - `GameFeatureBaseController` itself inherits `FeatureBaseController` and adds the `FeatureType` (`EnumBase.Features`) field so open/close events fire correctly.
  - Do NOT inherit `FeatureBaseController` directly — every controller in `Assets/_Game/2.BUS/Features/` uses `GameFeatureBaseController`. Inheriting the base directly bypasses event push and breaks the `FeatureKey` convention.
  - Set `FeatureType` in Inspector (TabGroup "Common") to the matching `EnumBase.Features` value, or `None` if the feature has no associated event.
- **Rules:**
  - Adhere strictly to coding style from `FeatureBaseController` (the root template — see Step 3 path).
  - Do NOT override base methods unless specifically needed
  - Include XML documentation for all public members
  - **MANDATORY**: Match functional requirements to available skills in `.agents/skills/`.
  - If skill exists: **MUST** implement logic using skill patterns immediately.
  - **Proactive Implementation**: Read `SKILL.md` to get exact method names/patterns.
  - Avoid using `TODO` for logic that is already covered by an existing skill.
  - Only use `TODO` for custom logic that has no corresponding skill or is extremely complex.
- **Implementation:**
  - If description exists → implement logic according to requirements
  - If no description → create basic structure only
### B. [FeatureName]Manager.cs
- **Location:** `[FeatureName]/Scripts/Controller/`
- **Namespace (MANDATORY):** `Assets._Game._2.BUS.Features.[FeatureName].Scripts.Controller`
  - Matches existing convention used by `StarterPackManager`, `LuckySpinManager`, `JewelPackManager`, etc.
  - `PlayerDataManager.cs` adds its `using` statement based on this exact path — wrong namespace means broken registration.
- **Inheritance:** 
  - **Static class** (default) - If NO Player data needs to be saved
  - **DataPlayerBaseGeneric<Player[FeatureName]Data>** - If Player data needs to be saved (determined from technical spec or description)
- **Rules:**
  - Follow same coding style as Controller
  - Include XML documentation
- **If inheriting from DataPlayerBaseGeneric:**
  1. Create `Player[FeatureName]Data` class in `Data/` folder with `[Serializable]` attribute
  2. Add `PlayerData` property in Manager: `public static Player[FeatureName]Data PlayerData => PlayerDataManager.[FeatureName].dataBase;`
  3. **Add to `PlayerDataManager.cs`** (reference LuckySpin pattern):
     ```csharp
     // Field
     private static [FeatureName]Manager _[featureName];
     // Property
     public static [FeatureName]Manager [FeatureName]
     {
         get { return _[featureName] ??= DataPlayer.GetModule<[FeatureName]Manager>(); }
         set => _[featureName] = value;
     }
     ```
  - **Reference:** `Assets/_Game/2.BUS/Features/LuckySpin/Scripts/Controller/LuckySpinManager.cs` and `Assets/_Game/2.BUS/PlayerData/Systems/PlayerDataManager.cs`
- **Implementation:**
  - If description specifies data management → add appropriate methods
  - If no data needs → create empty manager class
### C. [FeatureName]Model.cs (Optional)
- **Location:** `[FeatureName]/Scripts/Data/`
- **Create ONLY if** description specifies data structure requirements
- **Rules:**
  - Do NOT use namespace
  - Add `[Serializable]` attribute
  - Follow data model patterns from reference features
### D. [FeatureName]Collection.cs (Optional)
- **Location:** `[FeatureName]/Scripts/Data/`
- **Create ONLY if** Model.cs is created
- **Rules:**
  - Inherit from appropriate base collection if available (usually `ScriptableObject`)
  - Do NOT use namespace
  - **MANDATORY:** Main data array field MUST be named `dataGroups`
    - Example: `public [FeatureName]Model[] dataGroups;`
  - Follow collection patterns from reference features

### E. Event Registration (If TechSpec section 10.5 exists)
- **Condition:** Only if TechSpec is attached AND section 10.5 (Event Definitions) is present.
- **For each event in 10.5:**
  - Read `.agents/skills/easy-event-manager/SKILL.md` for exact pattern.
  - Create event class/struct following EasyEventManager conventions.
  - Register Publisher → Subscriber as defined in 10.5 table.
- **If no TechSpec or no 10.5 → skip this step.**

### F. DataManager Registration (Required if Model/Collection exists)
**If feature has Model.cs and Collection.cs**, register them in `DataManager`:
1. **Add field to `CsvAssetDir.cs`:**
   - Path: `Assets/_Game/4.CORE/Modules/CsvReaders/CsvAssetDir.cs`
   - Format: `public const string [FeatureName] = "[FeatureName]";`
   - Note: Value is just the bare filename (without extension). `ResLoader` resolves the CSV inside the feature's `CsvConfig/` folder.
2. **Add property to `DataManagerAutoGenerate.cs`:**
   - Path: `Assets/_Game/2.BUS/DataConfigs/DataManagerAutoGenerate.cs`
   - Format: `public static [FeatureName]Collection [FeatureName] => Get<[FeatureName]Collection>();`
## 6. COMMON USING STATEMENTS
Typical imports needed for feature files:
```csharp
// Controller
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
// Data files
using System;
using UnityEngine;
```
> Unity's `Text` component (`UnityEngine.UI.Text`) is already covered by `using UnityEngine.UI;`. Do NOT add `using Text;` — that namespace does not exist in this project and will fail to compile.
## 7. CSV DATA FILE (Required if Model/Collection exists)
**If feature has Model.cs and Collection.cs**, create corresponding CSV file.

📖 **MUST READ:** `.agents/skills/csv-config/SKILL.md` for complete guide.

### Quick Reference:
| Item | Value |
|------|-------|
| **Path** | `Assets/_Game/2.BUS/Features/[FeatureName]/CsvConfig/[FeatureName].csv` |
| **Columns** | snake_case naming, match Model field order |
| **Nested arrays** | Empty parent column = belongs to same parent |
| **Resource fields** | `res_type,res_id,res_number,bonus,stage_bonus,custom_value` |

> ❌ Do **NOT** place CSV at `Assets/Csv/Collection/...` — that legacy path is obsolete (see `.agents/skills/csv-config/SKILL.md`).

### Data Population:
- **If spec has data tables** → Add all rows to CSV
- **If no specific data** → Header + 1 example row with placeholder values
## 8. UI PREFAB CREATION (If feature needs UI)
**Condition:** Trigger this step if the feature has a Controller that inherits `FeatureBaseController` (or `GameFeatureBaseController`) AND requires a UI screen — i.e. any feature except pure backend/data-only managers.

**Action:** Delegate to the `/new-ui` workflow at [.agents/workflows/new-ui.md](.agents/workflows/new-ui.md) with the same `[FeatureName]`.
- `/new-ui` will route to the **Feature branch** (since the name does NOT end with `Pack`).
- It creates a Prefab Variant of `Assets/Resources/Prefabs/Templates/FeatureTempate.prefab` at `Assets/_Game/2.BUS/Features/[FeatureName]/Resources/[FeatureName].prefab` and binds `[FeatureName]Controller.cs` to the root.
- **After binding the Controller**, set `ClickBackgroundToExit = true` on the `[FeatureName]Controller` component (serialized field inherited from `FeatureBaseController`).

**Skip if:** Feature has no UI (e.g. pure data manager, background service, analytics-only).

## 9. FINAL CHECKLIST
- [ ] All files follow naming convention
- [ ] Controller inherits `GameFeatureBaseController` (NOT `FeatureBaseController` directly)
- [ ] `FeatureType` assigned in Inspector (or explicitly set to `None`)
- [ ] No namespace used in Data files
- [ ] XML documentation added
- [ ] Code compiles without errors
- [ ] (If Model/Collection exists) CsvAssetDir.cs updated
- [ ] (If Model/Collection exists) DataManagerAutoGenerate.cs updated
- [ ] (If Model/Collection exists) CSV file created with correct columns
- [ ] (If TechSpec 10.5 exists) Events đã được implement theo EasyEventManager pattern
- [ ] (If feature has UI) `/new-ui [FeatureName]` invoked → prefab variant created at `Features/[FeatureName]/Resources/[FeatureName].prefab`
- [ ] **Search and list all TODO comments** in created files with file path and line numbers for user follow-up
- [ ] Summarize all created files and their locations
