---
trigger: always_on
---

# CODE STYLE
## Inheritance
- UI: Inherit `FeatureBaseController` ([Assets/_Project/Core/Modules/UIModule/FeatureBaseController.cs]).
- Notifications: Inherit `BaseNotification`.

## Naming & Constants
- Private: `_camelCase`
- Public/Protected/Methods: `PascalCase`
- Constants: `SCREAMING_SNAKE_CASE` (No magic numbers)

## Region Order
1. Fields
2. Initialize (Awake->OnEnable->Start->OnDisable)
3. Public Methods
4. Private Methods
5. Event Handlers

## Async (UniTask)
- Use `UniTask` (not Task/Coroutine).
- `await UniTask.Delay(ms)`.
- Avoid `async void` (except handlers); use `async UniTask/Void`.

## Performance
- Cache `Object.Find` (Awake/Start).
- Loops: Use `StringBuilder`.

## Docs
- API: XML `///`.
- TODO: `// TODO: [Name] - Desc`.