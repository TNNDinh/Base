---
description: Rules for designing static Service classes that handle feature logic.
---
# Service Design Rule

## Overview
A Service is a **static class** that handles shared logic for an entire feature.

## Implementation
- Service classes must be **static**.
- To access player data: `DataPlayer.GetModule<YourPlayerData>()`.
- To access config data from CSV: `DataManager`.

## Example Structure
```csharp
public static class YourFeatureService
{
    public static void DoSomething()
    {
        var playerData = DataPlayer.GetModule<YourPlayerData>();
        var configData = DataManager.GetConfig<YourConfig>();
        // Logic here
    }
}
```
