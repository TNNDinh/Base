### [HIGH] Talent: TalentBuffBadgesController scaffold (popup con trong Talent prefab)

**Completed on:** 2026-06-06

**Fix Summary:**
Added `TalentBuffBadgesController` (MonoBehaviour child popup) and `TalentBuffBadgeSlotView` under `Assets/_Game/2.BUS/Features/Talent/Scripts/Controller/`. Controller exposes an empty `BuffBadgeType` enum, inspector-wired `BadgeEntry` list → `Dictionary<BuffBadgeType, TalentBuffBadgeSlotView>` map, and a `Refresh()` API that toggles each slot via a `ResolveBadgeState` switch (currently returns false for every value — tasks 035–038 will add cases). `TalentController` gets one new `[SerializeField] _buffBadges` field plus a null-checked `_buffBadges.Refresh()` call at the tail of `LoadData()` — no buff logic leaks into the parent.

**Quality gates:**
- Preflight: pass (4 contextual `ui-manager` findings — explicitly authorized by spec; `has_blocking_definite=false`)
- Compile check (Unity MCP `unity_get_compilation_errors`): pass (0 errors)
- Code review: pass (1 round, Tier S — sonnet)
- Security review: skipped (S tier)
- QA verify: skipped (S tier)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open `Assets/_Game/2.BUS/Features/Talent/Resources/Talent.prefab` in the Editor:
   - Add a child GameObject `BuffBadges` with a `HorizontalLayoutGroup`.
   - Attach `TalentBuffBadgesController` to it; assign the `_badgesContainer` reference.
   - Add 1 child slot template GameObject (icon `Image` + countdown `Text` with `UI_CooldownTimeView`); attach `TalentBuffBadgeSlotView`; wire `_root`, `_icon`, `_cooldown` fields.
   - On the prefab root, drag the `TalentBuffBadgesController` reference into `TalentController._buffBadges`.
   - Save the prefab.
2. Play Talent shop scene with no talent packages purchased → confirm the `BuffBadges` container is hidden (no badge active).
3. Regression: roll a talent, use a free roll, level up — confirm rolling/free-roll/level UI inside `TalentController` still works unchanged.
4. Leave `TalentController._buffBadges` unwired (null) → enter Play, open Talent shop → no NullReferenceException in the Console (BOUNDARY guardrail).
5. Console check: opening Talent shop should produce no new red errors.
6. Build Android APK and open Talent shop on a real device — verify no crashes from the new scaffold.

**Notes for follow-up tasks 035–038:**
Each future task only needs to (a) add 1 value to the `BuffBadgeType` enum, (b) add 1 branch to `ResolveBadgeState(type, out endTime)` querying the matching `TalentPackagesManager.IsXxxActive()` helper + `GetEndTime(packId)`, and (c) drop a new badge slot into the inspector-wired `_badges` list — no further edits to `TalentController` required.
