---
name: base-notification
description: Guide for creating notification indicators using BaseNotification module with event-driven updates.
---

# BaseNotification Module Reference

## When to Use This Skill
- **Notification Icons**: Display red dots or badges on UI buttons when action is needed.
- **Event-Driven Updates**: Auto-update notification state when data changes.
- **Feature Indicators**: Show availability of rewards, unlocked content, or required actions.

## Overview
The BaseNotification module provides an event-driven system for managing UI notification indicators (red dots, badges). It uses TigerForge EventManager to listen for state changes and automatically update visibility.

**Location**: `Assets\_Project\Core\Modules\BaseNotification\`

## Architecture

```mermaid
flowchart LR
    A[Manager/Controller] -->|EmitEvent| B[EventManager]
    B -->|Triggers| C[BaseNotification.Execute]
    C -->|Updates| D[IsActive Property]
    D -->|Toggles| E[Notification GameObject]
```

## Core Components

### NotifId Enum
Define notification types in `NotifId.cs`:
```csharp
public enum NotifId
{
    None,
    QuestNotif,
    BattlePassNotif,
    DailyRewardNotif,
    // Add new types here...
}
```

### BaseNotification Class
- **_notifId**: Select notification type in Inspector.
- **_notifObject**: GameObject to show/hide (the red dot).
- **IsActive**: Controls visibility of `_notifObject`.
- **Execute()**: Override to define notification logic.

## How to Implement

### Step 1: Add NotifId
Add new enum value in `NotifId.cs`:
```csharp
public enum NotifId
{
    // existing...
    MyFeatureNotif,
}
```

### Step 2: Create Notification Class
Create `[Feature]Notif.cs` in feature's Controller folder:
```csharp
using Assets.Scripts._4.CORE.Modules.BaseNotification;

internal class MyFeatureNotif : BaseNotification
{
    public override void Execute()
    {
        base.Execute();
        IsActive = MyFeatureManager.HasNotification();
    }
}
```

### Step 3: Setup in Unity
1. Create/select the notification indicator GameObject (red dot).
2. Add `MyFeatureNotif` component to parent button.
3. In Inspector:
   - Set **Notif Id** to `MyFeatureNotif`.
   - Drag red dot to **Notif Object** field.

### Step 4: Emit Events from Manager
Trigger notification update when state changes:
```csharp
using Assets.Scripts._4.CORE.Modules.BaseNotification;
using TigerForge;

public class MyFeatureManager
{
    public static bool HasNotification() => /* your logic */;

    public static void OnDataChanged()
    {
        // ... update data ...
        
        // Trigger notification refresh
        EventManager.EmitEvent(nameof(NotifId.MyFeatureNotif));
    }
}
```

## Real Examples

### Simple Notification (PiggyBank)
```csharp
internal class PiggyBankNotif : BaseNotification
{
    public override void Execute()
    {
        base.Execute();
        IsActive = PiggyBankManager.HaveNotif();
    }
}
```

### Conditional Notification (LuckySpin)
```csharp
internal class LuckySpinNotif : BaseNotification
{
    public bool IsTotal;
    public bool IsLuckySpin;
    public long ValueCheck;

    public override void Execute()
    {
        base.Execute();
        IsActive = IsTotal 
            ? PlayerResource.IsEnough(EnumBase.MoneyTypes.LuckySpinCoin, ValueCheck) ||
              LuckySpinManager.HaveAnyNotif
            : IsLuckySpin 
                ? PlayerResource.IsEnough(EnumBase.MoneyTypes.LuckySpinCoin, ValueCheck)
                : LuckySpinManager.HaveAnyNotif;
    }
}
```

## Best Practices

1. **Naming Convention**: Use `[Feature]Notif` for class names.
2. **Static Check Method**: Create `HaveNotif()` or `HasNotification()` in Manager.
3. **Emit on State Change**: Call `EventManager.EmitEvent()` whenever relevant data changes.
4. **Multiple Triggers**: One feature can emit notification event from multiple places.

## Lifecycle

| Event | Behavior |
|-------|----------|
| `Awake()` | Subscribes to EventManager with `_notifId` |
| `OnEnable()` | Calls `Execute()` to refresh state |
| `Start()` | Updates `_notifObject` visibility |
| Event Received | Calls `Execute()` → updates `IsActive` → toggles `_notifObject` |
| `OnDestroy()` | Unsubscribes from EventManager |
