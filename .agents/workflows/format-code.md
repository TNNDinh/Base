---
description: Format code and add XML summaries to class methods
---

# Format Code Workflow

When the user runs `/format-code ClassName1 [ClassName2 ...]`:

> [!NOTE]
> If no class name is provided (just `/format-code`), use the **currently open/active file** in the editor as the target class.

> [!NOTE]
> If the target is a **directory path**, process **ALL `.cs` files** in that directory **and its subdirectories** recursively. Execute the formatting workflow on each file sequentially.

1. **Find the class files** - Search for the specified class files in the project
   - If target is a directory: use `find_by_name` with `Extensions: ["cs"]` to get all C# files recursively

2. **Check file size and chunk if needed**:
   - If file has **more than 300 lines**, split into chunks of ~100-150 lines (by region or logical sections)
   - Process each chunk separately with individual `replace_file_content` calls
   - Wait for each chunk to complete before starting the next
   - **DO NOT** try to edit the entire file in one tool call

3. **Format code according to project rules**:
   - Apply region order: `Fields` → `Initialize` → `Public Methods` → `Private Methods` → `Event Handlers`
   - **Internal Grouping & Sorting**:
     - Within each region, group methods by **business logic / functional similarity** (e.g., all "Movement" logic together).
     - Arrange methods in a **top-down logical flow** (higher-level methods should be placed above their related sub-methods or dependencies within the same region).
   - Apply naming conventions:
     - Private fields: `_camelCase`
     - Public/Protected/Methods: `PascalCase`
     - Constants: `SCREAMING_SNAKE_CASE`
   - Ensure proper spacing and indentation

4. **Add XML documentation summaries**:
   - Add `/// <summary>` to ALL methods that don't have one
   - Write summaries in **English**
   - Include `<param>` tags for parameters if applicable
   - Include `<returns>` tag for non-void methods if applicable

5. **Important constraints**:
   - **DO NOT** change any logic
   - **DO NOT** rename fields, methods, or classes
   - **DO NOT** add or rename namespaces (leave as is if none exists)
   - **DO NOT** modify method implementations
   - **CRITICAL**: Ensure all braces `{` and `}` are perfectly balanced. Do NOT lose closing `}` at the end of classes/namespaces.
   - Only format structure and add documentation

6. **Output format**:
   - List files changed with one-line description each