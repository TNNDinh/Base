---
description: Rules for organizing gameplay scripts.
---
# Gameplay Rule

## Location
- All gameplay scripts go in the `GamePlay` folder.
- Organize by functionality/feature within `GamePlay`.

## Folder Structure Example
```
Assets/
└── GamePlay/
    ├── Player/
    │   ├── PlayerController.cs
    │   └── PlayerMovement.cs
    ├── Enemy/
    │   ├── EnemyAI.cs
    │   └── EnemySpawner.cs
    └── Items/
        ├── ItemPickup.cs
        └── ItemEffect.cs
```
