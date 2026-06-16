---
name: csv-config
description: Guide for configuring CSV files and mapping them to C# models
---

# CSV Configuration Guide

This skill provides detailed instructions on how to configure CSV files for game data and how the system reads and maps CSV data to C# models.

## Core Concepts

### CSV Naming Convention
- **Header row**: Use `snake_case` for column names (e.g., `group_id`, `res_type`)
- **CsvReader** auto-converts `snake_case` → `camelCase` to match C# field names
- Example: `group_id` → `groupId`, `res_type` → `resType`

### Primitive Types Supported
| Type | CSV Example | Notes |
|------|------------|-------|
| `int` | `100` | Integer values |
| `float` | `1.5` | Decimal values |
| `string` | `text` | Text values |
| `bool` | `TRUE` / `FALSE` | Case-insensitive |
| `enum` | `Money` | Must match enum value name exactly |
| `int[]` | `1,2,3` or `1\|2\|3` | Comma or pipe separated |

---

## Resource Configuration

### Resource Class Structure
File: [Resource.cs](Assets/_Project/Features/Systems/Resources/Resource.cs)

```csharp
public class Resource
{
    public EnumBase.ResourceTypes resType;  // Resource category
    public int resId;                        // Specific ID within the type
    public long resNumber;                   // Quantity
}
```

### ResourceTypes Enum
File: [EnumBase.cs](Assets/_Project/Core/GameSystem/EnumBase.cs#L230-L241)

| Value | ID | Description |
|-------|-----|-------------|
| `None` | 0 | No resource |
| `Money` | 1 | Currency (see MoneyTypes) |
| `Item` | 2 | Game items |
| `Hero` | 3 | Hero characters |
| `Skill` | 4 | Skills |
| `Book` | 5 | Skill books |
| `Feature` | 6 | Features |
| `Package` | 7 | Packages |
| `Pet` | 8 | Pets |

### MoneyTypes Enum (when `resType` = `Money`)
File: [EnumBase.cs](Assets/_Project/Core/GameSystem/EnumBase.cs#L243-L262)

| Value | ID | Description |
|-------|-----|-------------|
| `None` | 0 | No money type |
| `Coin` | 1 | Gold coins |
| `Gem` | 2 | Premium gems |
| `Energy` | 3 | Energy/stamina |
| `HeroOrb` | 4 | Hero orbs |
| `BoosterPurify` | 5 | Purify booster |
| `BoosterHammer` | 6 | Hammer booster |
| `BoosterShuffle` | 7 | Shuffle booster |
| `BoosterVipOrder` | 8 | VIP order booster |
| `LuckySpinCoin` | 9 | Lucky spin currency |
| `RandomBooster` | 10 | Random booster |
| `InfinityHeart` | 11 | Infinite lives |
| `CoinX2` | 12 | Double coin multiplier |
| `Ads` | 1000 | Watch ads |
| `Cash` | 1001 | Real money (IAP) |

### CSV Resource Columns
When configuring rewards/resources, use these columns:

```csv
res_type,res_id,res_number
Money,1,100
Money,2,50
Item,1,1
```

- `res_type`: Use `ResourceTypes` enum value name (e.g., `Money`, `Item`)
- `res_id`: For `Money` type, use `MoneyTypes` ID. For others, use specific item ID
- `res_number`: Quantity to give

---

## Nested Array Pattern

### How CsvReader Handles Nested Arrays
File: [CsvReader.cs](Assets/_Project/Core/Modules/CsvReader/CsvReader.cs)

The system identifies array grouping by checking the **first column of the parent object**:
- When the parent column is **empty**, the row belongs to the previous parent
- When the parent column has a **value**, it starts a new parent object

### Example: LuckySpin
**Model Structure:**
```csharp
public struct LuckySpinModel
{
    public int groupId;                    // Parent ID (first column)
    public LuckySpinDetailModel[] details; // Nested array
}

public class LuckySpinDetailModel : PackRewards
{
    public float rate;
    // Inherits: resType, resId, resNumber, bonus, stageBonus
}
```

**CSV Structure:**
```csv
group_id,rate,res_type,res_id,res_number,bonus,stage_bonus
0,300,Money,1,50,0,0
,150,Money,5,1,0,0
,250,Money,1,100,0,0
1,300,Money,1,50,0,0
,150,Money,5,1,0,0
```

**Key Points:**
- Row 2: `group_id=0` starts first group, contains first detail
- Rows 3-4: Empty `group_id` = these details belong to group 0
- Row 5: `group_id=1` starts a new group
- Rows 6+: Empty `group_id` = belong to group 1

---

## Multi-Level Nesting

For models with multiple nested arrays, the same pattern applies:

```csharp
public struct ParentModel
{
    public int id;                    // First column (Level 1)
    public ChildModel[] children;     // Nested array
}

public struct ChildModel
{
    public int childId;               // First column of child (Level 2)
    public GrandchildModel[] items;   // Deeper nesting
}
```

**CSV Pattern:**
```csv
id,child_id,item_id,item_value
1,100,1001,50
,,1002,75
,101,1003,25
2,200,2001,100
```

- `id=1` starts parent 1
- `child_id=100` starts first child of parent 1
- Empty `id` + empty `child_id` = items continue for child 100
- Empty `id` + `child_id=101` = new child under same parent 1
- `id=2` = new parent

---

## Best Practices

### 1. Column Order
- Place parent ID column **first**
- Place nested object columns after parent fields
- Order nested fields by their depth level

### 2. Empty Values
- Use empty string for missing values (not `NULL`)
- System auto-fills default values:
  - `int/float/double/long` → `0`
  - `string` → empty string
  - `bool` → `FALSE`
  - `enum` → first enum value

### 3. Comments
Lines starting with `/` or `//` are ignored by CsvReader.

### 4. Inheritance Pattern
When inheriting from `Resource` or `PackRewards`:

```csharp
public class MyRewardModel : PackRewards
{
    public int customField;
    // Inherits: resType, resId, resNumber, bonus, stageBonus
}
```

CSV must include all inherited columns:
```csv
custom_field,res_type,res_id,res_number,bonus,stage_bonus
10,Money,1,100,0,0
```

---

## Quick Reference

### Resource Reward CSV Template
```csv
res_type,res_id,res_number
Money,1,100
Money,2,50
Item,1,1
```

### PackRewards CSV Template (with bonus)
```csv
res_type,res_id,res_number,bonus,stage_bonus
Money,1,100,0.5,10
```

### Common Resource Examples
| Description | res_type | res_id | Example |
|-------------|----------|--------|---------|
| 100 Coins | `Money` | `1` | `Money,1,100` |
| 50 Gems | `Money` | `2` | `Money,2,50` |
| 1 Hammer Booster | `Money` | `6` | `Money,6,1` |
| Item ID 101 x3 | `Item` | `101` | `Item,101,3` |
| Hero ID 5 | `Hero` | `5` | `Hero,5,1` |
