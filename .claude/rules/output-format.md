---
trigger: always_on
---

# OUTPUT FORMAT RULES

After completing any task:
- **DO NOT** explain what was done
- **DO NOT** provide testing instructions  
- **DO NOT** summarize changes
- **DO NOT** show code diffs or diff blocks
- **ALWAYS** respond in the same language as the USER's request

**Output ONLY:**
- List of files changed with one-line description each

Example:
- `GameplayManager.cs` - Added ShowProdInfor() call in FillProductToShelf