# EditorBaseStyle

This folder defines the shared visual language for custom Unity Editor windows.

It is the single shared style source extracted from `IngredientAndRecipeWindow` and `OrderDesigner`.

Use it when building or refactoring editor UI:

- Reuse the shared palette, spacing, card, chip, header, and muted-label styles.
- Prefer the helpers in `EditorBaseStyle` instead of recreating local copies.
- Keep feature-specific layout and behavior in the feature window, not in the style layer.
- If an editor already follows this visual language, read colors and `GUIStyle` objects from `EditorBaseStyle` instead of maintaining a second local copy.

Recommended prompt:

`Design the editor UI using the styles in EditorBaseStyle. Reuse the existing palette, spacing, card, chip, header, and muted label patterns. Do not introduce a new visual language unless the request explicitly asks for one.`

Main entry points:

- `EditorBaseStyle.Current`
- `EditorBaseStyle.DrawPanelBackground(...)`
- `EditorBaseStyle.DrawCardHeader(...)`
- `EditorBaseStyle.DrawChip(...)`
- `EditorBaseStyle.DrawSearchField(...)`
- `EditorBaseStyle.DrawRectBorder(...)`
