# Project Architecture Overview — m1 (Merge Two Game)

This document provides a comprehensive overview of the project's architecture, core systems, and organization. It is designed to be used by NotebookLM to generate a mind map of the project.

---

## 1. Project Overview

- **Project Name:** m1 — Unity-based Merge Mobile Game
- **Genre:** Merge puzzle / idle game with order fulfillment
- **Core Paradigm:** Event-driven, modular architecture with strict separation between Data, Logic, and UI layers.
- **Main Technologies:**
    - **Unity:** Game Engine (with Addressables, Timeline, Cinemachine)
    - **UniTask:** Async/await programming (replacement for Coroutines)
    - **DOTween:** Animation and tweening engine
    - **TigerForge EasyEventManager:** Loose-coupled event bus
    - **Odin Inspector:** Enhanced Inspector and data validation
    - **Spine Runtime:** Skeletal 2D character animations
    - **Newtonsoft.Json:** JSON serialization
    - **Supabase:** Backend / cloud data integration

---

## 2. Core Architecture

### 2.1 UI Framework

- **UIManager** (`Singleton<UIManager>`): Central hub for all UI screens. Manages Show/Hide, transitions, and a **6-layer canvas stack**:
    1. `Main` — primary game screens
    2. `Modal` — popups and dialogs
    3. `CurrencyBar` — persistent HUD elements
    4. `Overlay` — full-screen overlays
    5. `Tutorial` — tutorial-specific UI
    6. `Toast` — temporary notifications
- **FeatureBaseController** (inherits `MonoBehaviour`): Base class for ALL UI screens. Provides lifecycle methods: `Initialize`, `OnShow`, `OnHide`, background dimming, close button handling, and animation hooks.
- **ScreenDontDestroyController**: Variant of `FeatureBaseController` for screens that persist across scene loads (e.g., GameplayController).
- **UITransition**: Handles screen entry/exit animations using DOTween.
- **BaseNotification**: Standardized base class for red-dot / badge notification indicators on UI elements.
- **Rule:** NEVER call `SetActive()` directly on screens — always use `UIManager.Instance.Show(...)`.
- **Usage Pattern:** `UIManager.Instance.Show(EnumBase.Features.MyFeature, data: someData).Forget();`

### 2.2 Data Management (Two-Tier System)

#### Tier 1 — Static Config Data (DataManager)
- **DataManager** (static class): Read-only access to all CSV-loaded game configuration. Generic `Get<T>()` with caching. Key collections:
    - `ItemMerge` (ItemMergeCollection)
    - `EventMergeTime`
    - `BubbleData`
    - `OrderData`, `CookingRecipe`
    - `GeneratorData`, `ToolData`, `BoosterData`
- **CSV Format:** All static config lives in `Assets/_Project/Csv/Collections/`. Subfolders:
    - `GamePlay/` — item definitions, orders, recipes, generators
    - `EventMerge/` — time-limited event configs
    - `Features/` — feature-specific configs
    - `General/` — global game settings

#### Tier 2 — Player State (PlayerDataManager)
- **PlayerDataManager** (static class): Lazy-loaded access to all player data modules. Uses **reflection-based auto-discovery** of all `DataPlayerBase` subclasses. Key modules:
    - `PlayerAccount` — account info (level, name, UID)
    - `PlayerCampaign` — campaign progress
    - `PlayerResource` — currencies (coins, gems, energy)
    - `PlayerGameplayData` — grid state, slot data, item saves
    - `PlayerShop` — purchase history
    - `PlayerSetting` — game settings
    - `PlayerInventory` — inventory state
- **DataPlayer** (inherits `CacheFactoryGenericString<DataPlayerBase>`): Root data structure. Auto-discovers all `DataPlayerBase` subclasses at runtime via reflection.
- **DataBase:** Base class for all saveable player data modules.

### 2.3 Item / Merge System (Core Gameplay)

- **ItemMergeModel** (struct): Static definition of a single item. Fields: `id` (string), `nameItem`, `canMerge`, `sellPrice`, `sumMerge`. ID format: `"{MergeItemTypes}_{numericId}"` (e.g., `"Drink_1"`).
- **ItemMergeCollection** (ScriptableObject): Config container with query methods:
    - `GetById(id)` — fetch item by string ID
    - `GetAllByType(type)` — fetch all items of a merge type
    - `GetMergeTargetId(id)` — resolve what an item merges into
    - `IsMax(id)` — check if item is at max merge level
    - `ParseNumericId(id)` — extract numeric part of item ID
- **MergeEnum:** Enum of **148+ item types** (Drink, Food, Tool, Currency, etc.). Also contains `ItemKey` struct for type/ID parsing.
- **ItemSave** (struct): Runtime identity of a saved item. Fields: `itemSaveType` (enum) + `idItem` (int). Converts to/from string ID.
- **SlotBoardData** (struct): One grid cell's data. Fields: `ItemSave ItemSave`, `ItemPos Position`.

### 2.4 Item Role System (Behavior Polymorphism)

- **ItemRoleBase** (abstract): Base class for all item behaviors. Key abstract/virtual methods: `OnTap()`, `OnSelect()`, `OnPointerDown/Up()`, `OnDropOnTarget()`, `CanMerge()`, `CanMove()`, `RemoveRole()`, `GetInfo()`.
- **ItemRoleManager:** Attached to each `ItemMerge`. Manages the active role. `SetRole()` activates a role, `ClearRole()` on disable.
- **ItemRoleContext:** Context object passed to roles. Contains: `ItemRoleManager Role`, `SlotBoardData Data`, `bool IsNew`, source/destination item references.
- **ItemRoleFactory** (`FactoryGeneric<ItemRoleType, ItemRoleBase>`): Creates role instances by type.
- **ItemRoleType** enum — all possible item behaviors:
    - Generator, Tool, Currency, Expand, Booster, Bubble, Disposable, Plus
    - DuplicateCamera, SpeedBoost, Sandglass, Scissors, UnlimitedEnergy
    - ChoiceChest, FlushGift, BoxGenerator, DailyGift, EnergyChest
    - AssistantsChest, ChefsChest, EquipmentChest, Gift, EquipmentBox
    - TraineeBox, CoinBox, LuckyBox, LuckyHandbag, GeneratorDisposable
    - TouristBaggage, WildCard

### 2.5 Grid System

- **GridService** (static): Central registry for all grids. Key methods: `GetGrid(GridType)`, `RegisterGrid()`, `Initialize<T>()`, `AddItem()`, `RemoveItem()`, `SwapItem()`.
- **GridContext** (abstract): Base class holding grid state. Fields: `GridData` (Dictionary<Vector2Int, ItemMerge>), `CellPos` (Dictionary<Vector2Int, GridCellController>), grid dimensions, cell size. Methods: `SetupGrid()`, `InitCellSize()`, `AddItem()`, `RemoveItem()`.
- **GridType** enum: `Gameplay`, `Inventory` — two independent grid contexts.
- **GridCellController:** MonoBehaviour on each cell — holds reference to its `ItemMerge`.
- **ItemMerge:** MonoBehaviour on grid items. Implements `IDragHandler`, `IPointerDownHandler`, `IPointerUpHandler`. Holds `SlotBoardData itemData`, `ItemRoleManager role`, `ItemMergeVisual visual`, `StatusItemManager status`.
- **ItemMergeService** (static): Utility for `SwapItems()` with snap animation, position sync, and grid updates.
- **ItemPolicy:** Merge compatibility checking logic.
- **ItemQueryService:** Cached queries on active grid items.
- **SuggestMergeService:** Suggests mergeable item pairs to the player.
- **DataItemCacheManager:** Caches role-specific data keyed by `MergeEnum.ItemKey.ToKeyString()`. Sub-caches: `ItemGeneratorCache`, `ItemToolCache`, `ItemBoosterCache`, etc.

### 2.6 Event System

- **Bus:** TigerForge EasyEventManager (loose-coupled, no direct references between modules).
- **Event Constants:** Centralized in partial classes split across multiple files:
    - `SystemEventName.cs` — `CameraOrthographicSizeChanged`, `NextDayEvent`, `ForceSyncData`, etc.
    - `GamePlayEvent.cs` — `AddOrDeductItem`, `OnMergeItem`, `OnUpLevel`, `NewItem`, `ItemCooking`, `SelectItem`, `SpawnItem`, `ActionWhenSwapItem`, etc.
    - `LocalizeEventName.cs` — `SettingLanguageChanged`
    - Feature-specific files: `LoginEventName`, `BattlePassEventName`, `BuyCurrencyEventName`, etc.
- **Emit Patterns:**
    - `EventManager.EmitEvent(EventName.SomeName);`
    - `EventManager.EmitEventData(EventName.SomeName, data: myData);`

---

## 3. Global Systems

### 3.1 Time & Server
- **TimeManager:** Game time, server time synchronization, time-based events (next-day triggers, offline progress).

### 3.2 Ad Mediation
- **AdsManager:** Integrates IronSource and Max (LevelPlay SDK). Interfaces: `IAdvertising`, `IRemoteConfigAdvertising`. Supports rewarded ads and interstitials.

### 3.3 In-App Purchase
- **InAppPurchase / InAppManager:** Unity Purchasing integration. Interface: `IPurchasing`. Handles product lookup, purchasing flow, and receipt validation.

### 3.4 Notifications
- **MobileNotificationManager:** Cross-platform (Android/iOS) push notifications using `MobileNotificationService` (Unity Mobile Notifications package).

### 3.5 Sound
- **Sound System** (`Features/Systems/Sound/`): Music and SFX management.

### 3.6 Haptics
- **Vibration System** (`Features/Systems/Vibration/`): Platform-specific haptic feedback using TapticFeedback.

### 3.7 Tracking & Analytics
- **Tracking System** (`Features/Systems/Tracking/`): Analytics event tracking (Firebase, etc.).

### 3.8 Time-Limited Events
- **EventMergeService:** Factory pattern for time-limited event management. `EventMergeFactory` creates `EventMergeBase` instances. Integrates with `OrderEventMergeFactory` for the order system.

### 3.9 Backend
- **SupabaseManager:** Backend/cloud integration for data sync and server-authoritative operations.

### 3.10 General Config
- **GeneralConfigCollection** (ScriptableObject): Global game configuration (non-CSV).
- **GameConstant** (static): App-level constants — package names, URLs, store links.
- **GameInitialize:** Startup initialization sequence.
- **GameSystems** (static): Utility hub — UI triggers, event shortcuts, internet checks, localization helpers, time management.

---

## 4. Design Patterns

### 4.1 Singleton
- `Singleton<T>` — Thread-safe MonoBehaviour singleton with domain-reload handling.
- Used by: `UIManager`, `TimeManager`, `PlayerGameplay`, etc.

### 4.2 Factory
- `FactoryGeneric<TKey, TValue>` — Maps enum keys to type instances.
- Used by: `ItemRoleFactory` (ItemRoleType → ItemRoleBase subclass).

### 4.3 Cache Factory
- `CacheFactoryGeneric<T>`, `CacheFactoryGenericString<T>` — Pooled/cached instance creation.
- Used by: `DataPlayer` for auto-discovering `DataPlayerBase` modules.

### 4.4 Adapter
- `ResAdapter`, `PoolAdapter` in `Core/Adapter/` — UI framework abstraction layer.

### 4.5 Event Bus
- Decouples all modules. No direct references between Features — communication is through named events only.

### 4.6 Reflection-Based Auto-Discovery
- `DataPlayer` scans for all `DataPlayerBase` subclasses at startup — no manual registration required when adding new player data modules.

---

## 5. Project Folder Structure

### 5.1 `Assets/_Project/Core/`
- `Adapter/` — ResAdapter, PoolAdapter
- `Build/` — Build configuration
- `DesignPattern/` — Singleton, Factory, CacheFactory
- `Extensions/` — UI helpers, general utilities
- `GameSystem/` — EnumBase, TimeManager, OpenFeatureController
- `Languages/` — Localization config (16 languages supported)
- `Localize/` — Multilingual text assets
- `Modules/`
    - `BaseNotification/` — Red-dot notification base
    - `BugLogger/` — Debug/error logging
    - `CsvReader/` — CSV parsing utilities
    - `DataConfig/` — DataManager and collection base classes
    - `Firebase/` — Firebase SDK integration
    - `InstanceFactory/` — Object instantiation helpers
    - `Stats/` — RPG stat system (entities, modifiers, stat types)
    - `Threads/` — Thread management utilities
    - `Tracking/` — Base tracking module
    - `Tutorial/` — TutorialBaseView and tutorial orchestration
    - `UIModule/` — UIManager, FeatureBaseController, UITransition, ScreenDontDestroyController
    - `UpdateManager/` — Centralized Update/tick management

### 5.2 `Assets/_Project/Features/`
- `Systems/` — Global logic systems:
    - `AdsManager/` — Ad mediation (IronSource, Max)
    - `Event/` — EventMergeService, EventMergeFactory, EventMergeBase
    - `GeneralConfig/` — GeneralConfigCollection ScriptableObject
    - `InAppPurchase/` — IAP integration
    - `MobileNotifications/` — Push notifications
    - `Resources/` — Resource/currency management
    - `Sound/` — Audio manager
    - `Tracking/` — Analytics integration
    - `Vibration/` — Haptics
- `UI/` — Feature screens (50+ screens), each with `Scripts/`, `Data/`, `Prefabs/`:
    - `GamePlay/` — Main merge board, order UI, grid management
    - `HomeScene/` — Home/lobby screen
    - `Shop/` — In-game store
    - `Inventory/` — Item inventory
    - `DailyReward/` — Daily login rewards
    - `BattlePass/` — Battle pass / season system
    - `Settings/` — Settings panel
    - `Account/` — User account management
    - And many more feature screens…

### 5.3 `Assets/_Project/Csv/`
- `Collections/EventMerge/` — Time-limited event definitions
- `Collections/GamePlay/` — ItemMergeCollection, orders, recipes, generators, tools, boosters
- `Collections/Features/` — Feature-specific data
- `Collections/General/` — Global configs

### 5.4 `Assets/_Project/Visual/`
- `ArtAsset/` — Textures and sprites
- `Resources/` — Addressable resources
- `Spines/` — Spine skeletal animation assets
- Prefabs, Models, Animations

### 5.5 `Assets/_Project/3rdParty/`
- Animation-Sequencer, Coffee UI Effects, Epic Toon FX, Radial Layout, SuperScrollView, TapticFeedback, TextMesh Pro, TigerForge, UIParticleSystem, Unmask, etc.

### 5.6 `Assets/_Project/Editor/`
- `ExportForBalancingWindow` — Export game data for balancing
- `IngredientAndRecipeWindow` — Recipe designer tool
- `OrderDesigner` — Order system designer
- `MergeItemsBrowserWindow` — Browse all merge items

### 5.7 Other Root Folders
- `Assets/_Project/Audio/` — Music and SFX
- `Assets/_Project/Scenes/` — Scene files
- `Assets/_Project/Game/` — AssetBundles and game data

---

## 6. Key Package Dependencies

| Package | Purpose |
|---------|---------|
| `com.cysharp.unitask` | Async/await (UniTask) |
| `DG.Tweening` (DOTween) | Animation engine |
| `Odin Inspector` | Enhanced editor inspector |
| `Spine Runtime` | Skeletal 2D animation |
| `TigerForge EasyEventManager` | Event bus |
| `com.unity.purchasing` | In-App Purchase |
| `com.unity.mobile.notifications` | Push notifications |
| `com.unity.services.levelplay` | Ad mediation (IronSource/Max) |
| `com.unity.addressables` | Asset management |
| `com.unity.cinemachine` | Camera system |
| `com.unity.timeline` | Timeline animations |
| `com.olegknyazev.softmask` | Soft masking for UI |
| `com.coffee.ui-effect` | UI particle effects |
| `Newtonsoft.Json` | JSON serialization |
| `Supabase` | Backend/cloud integration |

---

## 7. Coding Standards & Best Practices

### 7.1 Naming Conventions
- Private fields: `_camelCase`
- Public properties / Methods: `PascalCase`
- Constants: `SCREAMING_SNAKE_CASE`

### 7.2 Inheritance Rules
- All UI screens MUST inherit `FeatureBaseController` (or `ScreenDontDestroyController`)
- All notification indicators MUST inherit `BaseNotification`
- All player data modules MUST inherit `DataPlayerBase` (auto-discovered via reflection)
- All item behaviors MUST inherit `ItemRoleBase`

### 7.3 Async Rules
- Always use `UniTask` / `await` — never raw Coroutines
- Avoid `async void` except for event handlers
- Use `.Forget()` for fire-and-forget tasks

### 7.4 UI Rules
- NEVER call `SetActive()` directly on screens — always go through `UIManager`
- All UI animations MUST use DOTween with `.SetUpdate(true)` for pause-safety

### 7.5 Performance
- Cache `Object.Find` / `GetComponent` calls in `Awake` or `Start`
- Use `StringBuilder` for string manipulation inside loops
- Use `ItemQueryService` with caching for grid queries

### 7.6 Event Constants
- All event names MUST be declared in the `EventName` / `SystemEventName` partial class constants — never use raw strings

---

## 8. Key Feature Modules

| Feature | Description |
|---------|-------------|
| **GamePlay** | Main merge board, drag-and-drop mechanics, grid management, order system integration |
| **Order System** | Customer orders, cooking recipes, reward delivery |
| **Inventory** | Item storage, management, inventory grid |
| **Shop** | In-game store, currency purchases, IAP products |
| **Daily Reward** | Daily login reward calendars |
| **Battle Pass** | Season pass, XP progression, tier rewards |
| **Tutorial System** | Player onboarding using `TutorialBaseView`; soft tutorials embedded in features |
| **Event Merge** | Time-limited special merge events with unique rules |
| **Account** | User profile, save data, cloud sync via Supabase |
| **Settings** | Audio, notifications, language, graphics settings |

---

## 9. Key Code Lookup Patterns

```csharp
// Item config lookup
ItemMergeModel item = DataManager.ItemMerge.GetById($"{type}_{id}");
bool canMerge     = !DataManager.ItemMerge.IsMax($"{type}_{id}");
string nextItemId =  DataManager.ItemMerge.GetMergeTargetId($"{type}_{id}");
ItemMergeModel[] allOfType = DataManager.ItemMerge.GetAllByType(MergeEnum.MergeItemTypes.Drink);

// Show a UI screen
UIManager.Instance.Show(EnumBase.Features.Shop, data: someData).Forget();

// Fire an event
EventManager.EmitEvent(EventName.SomeName);
EventManager.EmitEventData(EventName.SomeName, data: myData);

// Grid operations
GridService.GetGrid(GridType.Gameplay).AddItem(item, position);
GridService.GetGrid(GridType.Inventory).RemoveItem(position);

// Async operation
async UniTask DoSomethingAsync(CancellationToken ct) { ... }
```
