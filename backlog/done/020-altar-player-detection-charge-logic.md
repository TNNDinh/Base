### [HIGH] Altar — Player Detection & Charge Logic

**Completed on:** 2026-06-03 (commit `48a0ab5`)

**Fix Summary:** Created `AltarRadiusDetector` (trigger-based CircleCollider2D with player layer+tag filter) and `AltarChargeComponent` (Update-loop charge/decay logic reading from `AltarConfig`). Added `ActivateAltar()` and `CurrentState` to `AltarController`, wired initialization from `AltarController.Initialize()`, and registered three new TigerForge event constants in `AltarEventNames`.

**Quality gates:**
- Code review: warn (rounds used: 1) — minor region-order and Debug.Log issues fixed after review
- Security review: skipped (no sensitive files)
- QA verify: warn (rounds used: 1) — all functional criteria met; chargeTime=0 edge case noted (bypasses Charging state, acceptable)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open Unity test scene containing an AltarBasic prefab → enter Play Mode → move the player into the activation radius (configured as 3.5 units in AltarConfig) → confirm the charge progress increases in the Inspector and OnAltarChargeChanged events fire in the Console.
2. Stand still inside the radius for exactly charge_time seconds (e.g., 4s) → confirm the Console logs "[AltarController] State: Activated" and "[AltarController] Altar despawned" in sequence.
3. Charge to ~60% → move player outside the radius → wait 0.3s (chargeDecayDelay) → confirm progress begins decreasing → move player back inside before it reaches 0 → confirm charge continues from approximately the same value (not reset to 0).
4. Charge to 100% (altar activates) → move player in and out of the activation radius multiple times → confirm no additional OnAltarPlayerEnter / OnAltarPlayerExit / OnAltarChargeChanged events appear in the Console.
5. Set activationRadius=0 in config → enter Play Mode → confirm a LogWarning appears and the detector collider is disabled, no NullReferenceException thrown.
6. Set chargeTime=0 in config → enter Play Mode → move player into radius → confirm altar activates immediately on the first Update frame without errors.
7. Confirm player can still move and attack freely while standing inside the altar radius (altar should not block player movement or actions).
8. Check Unity Console for any red errors or yellow warnings after running steps 1–7 end-to-end.

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
