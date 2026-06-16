---
description: Rules for organizing utility classes and constants.
---
# Utils & Constants Rule

## PathResourceUtils
- Store all **resource paths** here.
- Example: `public static readonly string PREFAB_PATH = "Prefabs/UI/";`

## GameConstants
- Store all **game constants** here.
- Example: `public const int MAX_LEVEL = 100;`

## Usage
```csharp
// Paths
var path = PathResourceUtils.PREFAB_PATH + "MyPrefab";

// Constants
if (level >= GameConstants.MAX_LEVEL) { }
```
