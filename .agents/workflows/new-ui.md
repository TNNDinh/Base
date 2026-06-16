---
description: Workflow for creating UI prefab from project templates
---

When the user requests a new UI prefab:

0. **Template selection + layout mode**

   **Branch by name suffix:**
   - If `[FeatureName]` ends with `Pack` (e.g. `WeeklyGemPack`, `StarterPack`) → treat as IAP Package and follow the **Package branch** in steps 1–4 below.
   - Otherwise → follow the **Feature branch** (existing flow) in steps 1–4 below.

   **Layout mode (which root child to activate):**
   - Both templates have the same 3 root children:
     - `BackgroundButton` (sib=0) — tap-outside-to-close layer.
     - `Popup` (sib=1) — pop-up layer. Default: **active**.
     - `FullScreen` (sib=2) — full-screen layer. Default: **inactive**.
   - **Package branch → always Popup.** `PurchaseTemplate` is pre-wired inside `Popup/content/`, so packages MUST use the Popup layer. Leave `FullScreen` disabled. Never enable both.
   - **Feature branch → choose one:**
     - **Pop-up feature** → keep `Popup` active, `FullScreen` inactive (default state — no toggle needed).
     - **Full-screen feature** → enable `FullScreen` AND disable `Popup`. Exactly one of the two MUST be active; never both.

   **Other rules:**
   - Always use Unity MCP (`unity_select_instance` first if multiple instances, then `unity_prefab_info` / `unity_execute_code`) to inspect the base template before assembling the variant — never guess hierarchy.

1. **Open the base template**

   **Feature branch:**
   - For the main UI prefab whose root class inherits from `FeatureBaseController`, inspect `Assets/Resources/Prefabs/Templates/FeatureTempate.prefab` in Unity Editor.
   - Read its hierarchy, root objects, and serialized references directly in the Inspector.
   - Use this template as the structural baseline only for that root feature prefab.
   - For other child UI prefabs or reusable elements, create them as new prefabs directly instead of copying `FeatureTempate.prefab`.

   **Package branch:**
   - Base template: `Assets/Resources/Prefabs/Templates/PackageTemplate.prefab` (do NOT use `FeatureTempate.prefab` for packages).
   - The template already includes a fully-wired `PurchaseTemplate` at `Popup/content/PurchaseTemplate` with `PurchaseTemplateController` attached — DO NOT duplicate or replace it; the variant just inherits and reuses it.
   - Key hierarchy nodes that scripts will reference (verify with `unity_execute_code` before binding):
     - `BackgroundButton` — closes popup when tapping outside.
     - `Popup/content/PurchaseTemplate` — the `PurchaseTemplateController` instance to wire into `[PackageName]Controller._purchase`.
     - `Popup/Top/Title` — package title (LocalizesUI).
     - `Popup/ButtonClose` — explicit close button.
     - `FullScreen` — full-screen layer inherited from template. For packages this MUST stay disabled (Package layout is always Popup, per Step 0). Leave it untouched.
   - The template does NOT include a cooldown view. If the package is time-limited (Controller has `_cooldownTime`), **instantiate `Assets/Resources/Prefabs/Templates/TimeLayoutTemplate.prefab`** as a child inside `Popup/content` (NOT directly under `Popup` — see Step 3c's content-containment rule) and wire it in step 4. Do NOT create a raw GameObject and attach `UI_CooldownTimeView` by hand — the template prefab is pre-wired with the required `Text` + styling + `UI_CooldownTimeView` component, and a raw GameObject without a `Text` renders nothing.

2. **Create the new prefab**

   **Feature branch:**
   - Create the feature folder if it does not exist: `Assets/_Game/2.BUS/Features/[FeatureName]/Resources/`
   - Create a **Prefab Variant** of `FeatureTempate.prefab` inside that folder (do NOT just duplicate the file) to maintain the link to the base template.
   - Rename the new prefab variant to `[FeatureName].prefab`.
   - Keep the prefab name aligned with the feature name used in scripts and folder structure.

   **Package branch:**
   - Create the package folder if it does not exist: `Assets/_Game/2.BUS/Features/[PackageName]/Resources/`
   - Create a **Prefab Variant** of `PackageTemplate.prefab` inside that folder (do NOT just duplicate the file) so the variant stays linked to the base template and future template updates propagate.
   - Rename the new prefab variant to `[PackageName].prefab`.
   - Keep the prefab name aligned with the PascalCase `[PackageName]` used in `[PackageName]Controller.cs`, `[PackageName]Manager.cs`, and the `Resources/` folder.

3. **Assemble the UI**

   **3a. Apply layout mode (per Step 0 decision):**
   - **Pop-up** (Package branch always; Feature branch when chosen): `Popup` stays active, `FullScreen` stays inactive. Default state — no toggle needed.
   - **Full-screen** (Feature branch only): enable `FullScreen` AND disable `Popup`. Exactly one of the two must be active.

   **3b. Bind Title localize (Pop-up layout only):**
   - Node path: `root/Popup/Top/Title` — has a `LocalizesUI` component.
   - Set the `LangKey` field on `LocalizesUI` to `#[featurename]_title` lowercased with `#` prefix (e.g. `#weeklygempack_title`, `#dailyloginv2_title`). Same rule for Feature and Package branches.
   - Register the new key in the localize sheet using the `/add-localize` workflow (see [.agents/workflows/add-localize.md](.agents/workflows/add-localize.md)) — supply Vietnamese + English text so the title resolves at runtime. Do NOT skip this; an unregistered key shows the raw key as fallback.
   - Full-screen layout has no built-in `Title` node — if a fullscreen feature needs a title, add it manually inside `FullScreen/Mid` and wire `LocalizesUI` the same way.

   **3c. Fill content under the active layer:**
   - **Content-containment rule (READ THIS FIRST):** every new UI element you add — including `UI_CooldownTimeView` / `TimeLayoutTemplate`, ItemPreviews, buttons, frames, text, anything reused from `Common templates` — MUST be nested inside the layer's content container, NEVER as a direct child of `Popup` / `FullScreen`. The only nodes that live directly under `Popup` are the ones the base template already ships with (`Top`, `content`, `ButtonClose`, etc.); the only ones directly under `FullScreen` are `Top`, `Mid`, `Bot`. Adding siblings next to those breaks the popup's centered-content layout (no scaling, no safe-area, no dark container background).
   - **Pop-up layout** → put EVERY new UI element inside `root/Popup/content` (it already has `Image + UIGradient` as the dark container). For Package branch, `content` already holds the pre-wired `PurchaseTemplate` — add any extra UI (including the `TimeLayoutTemplate` cooldown instance) as siblings alongside it; do NOT remove or replace `PurchaseTemplate`, and do NOT put anything as a direct child of `Popup`.
   - **Full-screen layout** → put EVERY new UI element inside `root/FullScreen/Mid`. Keep the existing `MenuBar` child at sib=0 of `Mid` untouched, and place all new feature content as siblings BELOW `MenuBar` (sib=1+). `FullScreen/Top` (ResourceViewTemplate: Gold/Gem) and `FullScreen/Bot` (TabBottomTemplate, ButtonBack) keep their default state — adjust manually per-feature only when needed. Do NOT add new children directly to `FullScreen`; route everything through `Mid`.

   **3d. Reuse template prefabs:**
   - Reuse existing template prefabs from `Assets/Resources/Prefabs/Templates/` when building the layout.
   - Common templates:
     - `ButtonNormal.prefab` for standard buttons
     - `ButtonActive.prefab` for active-state actions
     - `ButtonViewAds.prefab` for ad-based actions
     - `ButtonCurrency.prefab` for purchase buttons, including IAP flows
     - `ButtonClaim.prefab` for claim/reward actions
     - `ButtonCheat.prefab` for cheat on/off visibility
     - `ButtonIcon.prefab` for icon buttons
     - `FrameTemplate.prefab` for entry backgrounds or layout frames
     - `FrameTemplateInside.prefab` for inner content areas inside `FrameTemplate` or `LayoutTemplate`, used as a dark background to highlight UI elements above it
     - `GameNotification.prefab` for notification badges
     - `InputFieldTemplate.prefab` for text input
     - `CurrencyPreview.prefab` for displaying a currency value together with its icon
     - `ItemElement.prefab` for showing all resources in the game
     - `ItemPreview.prefab` for reward/item previews
     - `ProfitLabelTemplate.prefab` for package profit display
     - `PurchaseTemplate.prefab` for a complete IAP package block
     - `ScrollLoopTemplate.prefab` for looped scroll lists
     - `ScrollViewTemplate.prefab` for normal scroll lists
     - `SliderTemplate.prefab` for sliders
     - `TabBottomTemplate.prefab` for tab UI used by features with multiple tabs
     - `TabToggleIconTemplate.prefab` for icon-only tab buttons used by `TabBottomTemplate`
     - `TabToggleTextTemplate.prefab` for text-only tab buttons used by `TabBottomTemplate`
     - `TextTemplate.prefab` for text elements
     - `TimeLayoutTemplate.prefab` for cooldown/countdown UI
   - Match the feature layout to the existing UI conventions in the project.

4. **Bind scripts**

   **Feature branch:**
   - Assign `[FeatureName]Controller.cs` to the root prefab if the controller already exists.
   - If the controller is not ready yet, keep the prefab structure clean and leave the script binding note for implementation.

   **Package branch:**
   - Assign `[PackageName]Controller.cs` (generated by `/new-package`, inherits `GameFeatureBaseController`) to the **root** GameObject of the variant. The template root has no controller by default — this is where it goes.
   - Wire the `[Required]` serialized fields in the Inspector:
     - `_purchase` → drag `Popup/content/PurchaseTemplate` (the existing `PurchaseTemplateController` instance). Do NOT add a new one.
     - `_packIndex` → leave at default (`0`) on the prefab. It is a per-pack value that the user adjusts per-instance (or per-variant if multiple packs share one Controller asset). Document in the prefab comment that this must match the CSV row index.
     - `_cooldownTime` → only if the package is time-limited:
       - **Instantiate `Assets/Resources/Prefabs/Templates/TimeLayoutTemplate.prefab`** as a child inside `Popup/content` (use `unity_asset_instantiate_prefab` — do NOT create a raw GameObject + attach `UI_CooldownTimeView` manually; that path lacks the required `Text` child and renders nothing at runtime). It MUST sit under `content` next to `PurchaseTemplate` per Step 3c's content-containment rule — NOT directly under `Popup`.
       - The instantiated `TimeLayoutTemplate` exposes `UI_CooldownTimeView` on its `TimeText` child (where the `Text` component lives). Drag that `TimeText` child (or the root, Unity resolves the component either way) into `_cooldownTime`.
       - Verify the prefab variant link: the cooldown node MUST show `m_SourcePrefab.guid: 873bdc6cafdccad4d9c86b8eaedada4d` (TimeLayoutTemplate GUID) in YAML AND its hierarchy path must be `[PackageName]/Popup/content/CooldownTime`. If it only has `RectTransform` + `MonoBehaviour(UI_CooldownTimeView)` with no `m_SourcePrefab`, the template was not instantiated and the cooldown will not render. If its parent is `Popup` (not `Popup/content`), the node is outside the popup's content container and breaks layout — re-parent it.
       - If the package has NO duration (e.g. permanent / consumable IAP), remove the `_cooldownTime` field from the Controller script OR leave the slot empty AND guard the `InitCustomCooldown` call in `LoadData()` behind a null-check.
   - DO NOT pre-fill `PurchaseTemplate` fields (icon, price text, reward list) on the prefab — `PurchaseTemplateController.InitData(PackageTemplateModel)` is called at runtime from `[PackageName]Controller.LoadData()` and overwrites them from CSV data.
   - If the Controller is not yet generated, leave the root unassigned and add a binding note for the implementation step.

5. **Save and verify**
   - Save the prefab changes in Unity Editor.
   - Reopen the prefab to verify the hierarchy, references, and bindings are preserved.
   - Make sure the prefab can be instantiated without missing script or missing reference warnings.
   - **Layout mode check:** exactly ONE of `Popup` (sib=1) or `FullScreen` (sib=2) is active — never both, never neither. Package prefabs MUST have `Popup` active.
   - **Content-containment check:** no new node is a direct child of `Popup` or `FullScreen`. All custom UI sits inside `Popup/content` (pop-up layout) or `FullScreen/Mid` (full-screen layout). In particular, the cooldown node — if present — is at `Popup/content/CooldownTime`, NOT `Popup/CooldownTime`.
   - **Title localize check** (Pop-up layout): `root/Popup/Top/Title` → `LocalizesUI.LangKey` is set to `#[featurename]_title` (lowercase, `#` prefix required) AND the key exists in the localize sheet (registered via `/add-localize`).
   - **Package branch additional checks:**
     - Confirm the prefab still shows as a **Variant** of `PackageTemplate.prefab` in the Inspector (Variant Parent field populated).
     - Confirm `Popup/content/PurchaseTemplate/PurchaseTemplateController` is wired into the root Controller's `_purchase` field (not a stale or null reference).
     - Confirm the IAP product id used by `PurchaseTemplateController` at runtime will match `pack_id` in `Assets/Csv/Collection/Packages/[PackageName].csv` (this is enforced by `InitData(PackageTemplateModel)`, not by the prefab — verify the CSV row exists).
