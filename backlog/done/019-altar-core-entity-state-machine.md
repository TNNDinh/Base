### [HIGH] Altar System — Core Entity & State Machine

**Completed on:** 2026-06-03 (commit `e0ce151`)

**Fix Summary:** Created the full Altar system foundation: 4 data structs/enums (`AltarEnums`, `AltarConfig`, `AltarBuffConfig`, `AltarRewardPoolConfig`), `AltarController` MonoBehaviour with an 8-state machine guarded against re-entry, `AltarLifetimeComponent` using `UniTask.Delay(DelayType.DeltaTime)` for scaled-time countdown (pauses on `Time.timeScale=0`), `AltarEventNames` constants class for TigerForge events, and `AltarBasic.prefab` placeholder with both components attached. All config values are data-driven from `AltarConfig`; no magic numbers, no `Coroutine`, no `DateTime.Now`.

**Quality gates:**
- Code review: pass (1 round)
- Security review: skipped (no sensitive files)
- QA verify: pass (1 round)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open Unity Editor → create empty test scene → drag `AltarBasic.prefab` into scene → Play Mode → call Initialize with sample AltarConfig → confirm Console log: "Altar spawned", state transitions to Idle
2. Set lifetime=5s → Play Mode → confirm after 5 seconds Console log: "Altar expired", object despawns
3. Play Mode → pause game (Time.timeScale=0) → confirm lifetime countdown stops → unpause → countdown resumes
4. Power-Up system: enter BattleScene → confirm Power-Up still spawns/despawns normally

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.

---

<details>
<summary>Original task body (reference)</summary>

**Tier:** L

**Description:**
Xây dựng nền tảng hệ thống Altar: data structs, enums, và `AltarController` với state machine đầy đủ. Altar là object xuất hiện trong trận đấu, player phải đứng trong vùng kích hoạt để charge và nhận buff. Task này tạo ra skeleton entity với state transitions đúng luật (NotSpawned → Spawning → Idle → Charging → Activated → RewardGranted → Despawned / Expired → Despawned), lifetime countdown, và init từ config. Không implement detection radius hay charge logic chi tiết — chỉ cần state machine, lifetime, và config loading.

**Phases:**
1. Data Layer — AltarEnums, AltarConfig, AltarBuffConfig, AltarRewardPoolConfig
2. AltarController State Machine — MonoBehaviour with state machine, Initialize, EnterState, method stubs, TigerForge events
3. Lifetime Component — UniTask countdown (scaled time), calls ExpireAltar()
4. EventName constants — AltarEventNames class + AltarBasic.prefab placeholder

</details>
