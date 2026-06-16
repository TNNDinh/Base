---
description: Rules for using core design patterns like Pooling, Factory, Singleton, and EventManager.
---
# Design Pattern Rule

Follow these patterns to ensure performance and maintainability.

## 1. Object Pooling
- **Goal**: Optimize performance by reusing objects.
- **Rule**: Use the base Pooling system located in `_Project/Core/Adapter/PoolAdapter`.
- **Action**: Do NOT implement custom pooling logic.

## 2. Factory Pattern
- **Goal**: Standardize object creation.
- **Rule**: Use the base factory classes located in `_Project/Core/DesignPattern/Factory`.
- **Action**: Do NOT code factories from scratch; inherit from the base implementation.

## 3. Singleton Pattern
- **Goal**: Access global managers.
- **Rule**: Inherit from the base Singleton classes located in `_Project/Core/DesignPattern/Singleton`.
- **Action**: Only use when absolutely necessary.

## 4. De-coupling with Event Manager
- **Goal**: Reduce code coupling.
- **Rule**: Use `EasyEventManager` as the primary communication method between features.
- **Action**: Favor `EasyEventManager` over Singletons whenever possible to keep features independent.
