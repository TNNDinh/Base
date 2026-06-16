---
trigger: always_on
---

# CORE SYSTEMS
## Utils & Time
- Check `Utils.cs` before creating helpers.
- Use `TimeManager` (not `DateTime.Now`).

## UIManager
- Interaction: Use `UIManager` (Show/Hide). No `SetActive()` directly.

## Error Handling
- External Ops: `try-catch`.
- Log: `Debug.Log` (Info), `Warning`, `Error`.
