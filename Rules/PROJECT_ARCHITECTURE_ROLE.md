# PROJECT ARCHITECTURE & ROLE GUIDELINES

This document defines the core technical rules and architecture patterns for this project.

## 1. Time Management
All time-related operations MUST use the `TimeManager` class.
- **Get Current Time**: Always use `TimeManager.GetNow()`.
- **Format Time**: Use `TimeManager.GetRemainingTimeToString(seconds)`.

## 2. Asynchronous Tasks and Threading
Use the `ProgressThread` system for all repetitive or timed logic (Interval-based updates).
- **Pattern**: `_thread = _thread.Interval(time).Subscribe(Callback).AddTo(this).Start();`
- **Cleanup**: Dispose in `OnDestroy`/`OnDisable` using `_thread?.Dispose()`.
- **Mode**: Use `ThreadType.IgnoreTimeScale` for UI.

## 3. UI Management
- **Showing Screens**: Use `UIManager.Instance.Show(EnumBase.Features.FeatureName).Forget();`
- **Closing Screens**: Use `this.CloseMe();` (from `FeatureBaseController`).

## 4. Economy and Rewards
- **Receiving Rewards**: Use `RewardsService.ReceiveReward(resource)` or `RewardsService.ReceiveRewards(resourceArray)`.
- **Spending/Purchasing**: Use `PurchaseManager.PurchaseOffline(...)` for deducting resources.

## 5. Data Architecture
- **Collections**: `XCollection` must contain an array of `XModel` named `dataGroups`.
- **Persistent Data (Three-layer architecture)**:
    1. **XData**: Serializable POCO class (e.g., `SpeedFeastRaceData`).
    2. **PlayerXData**: Inherits from `DataPlayerBaseGeneric<XData>` (e.g., `PlayerSpeedFeastRaceData`).
    3. **PlayerDataManager**: Expose the module via a static property (e.g., `PlayerSpeedFeastRaceData`).

## 6. Observer Pattern (Events)
- Use `EventManager.StartListening(eventKey, callback)` and `EventManager.EmitEvent(eventKey)`.
- Consistent with `Assets/Plugins/Infinity Code/Ultimate Editor Enhancer/Scripts/Editor/Managers/EventManager.cs`.

## 7. General Standards
- **Naming**: PascalCase for classes/methods, `_camelCase` for private fields.
- **Minimal Commenting**: Avoid redundant comments; keep them extremely concise and only when strictly necessary.
- **Localization**: Use `GameSystems.Localize("key")` for user-facing strings.
- **Unity Lifecycle**: Ensure proper cleanup of events and threads in `OnDisable` or `OnDestroy`.
