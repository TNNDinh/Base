### [HIGH] Audit logic DailyLoginV2ShrineController + Chuyển _thresholdMarkers thành Button có Tooltip buff info

**Hoàn thành:** 2026-05-24

**Tóm tắt fix:**
Audit xác nhận `Refresh()` logic đúng. Fixed `OnDayClaimed()` và `OnMilestoneReached()` trong `DailyLoginV2CalendarController` thiếu gọi `RefreshShrineBuffBar()`. Chuyển `_thresholdMarkers` từ `Image[]` → `Button[]` với tooltip on-tap (config-driven buff percent values). Thêm `GameSystems.IsTooltipShowing` + `DismissTooltip()`. Prefab updated với 4 Button components. Fixed pre-existing compile errors (missing using + DataManager.MiniShopConversion) blocking assembly.

**Quality gates:**
- Code review: warn (rounds used: 2)
- Security review: skipped — no sensitive files
- QA verify: warn (rounds used: 2)

**Manual verify steps (USER PHẢI CHẠY trước khi merge agent/dev → Android/Release):**
1. Open the DailyLogin UI in play mode — confirm Shrine progress bar displays checkinCount / shrineThreshold3 (e.g., '0/25') and progress fill is correct.
2. Use Cheat_ClaimAndNextDay (Odin Inspector on CalendarController) to advance to day 5 — confirm milestone marker 1 turns yellow and glow activates (note `_glowEffects` is empty in prefab — confirm pre-existing, not a regression).
3. Continue to day 15 and day 25 — confirm markers 2 and 3 flip yellow. Confirm Shrine buff bar refreshes on each claim.
4. Tap each of the 4 milestone Button markers — confirm tooltip appears showing 'Ngày X: +Y% <label>' matching DailyLoginConfig.csv values.
5. Tap the same marker button again while tooltip is visible — confirm tooltip dismisses immediately (toggle).
6. Tap a marker, wait 5 seconds — confirm tooltip auto-dismisses. Tap outside — confirm no input blocked by tooltip.
7. Trigger cycle reset (Cheat_ResetAll) — confirm Shrine bar resets to '0/25' and all markers go gray.
8. Unity Console: confirm zero new CS#### compile errors or runtime errors related to ShrineController or CalendarController.
9. Config-driven check: change shrine_buff_1 in DailyLoginConfig.csv to 0.10, re-import, enter play mode, tap marker 0 — confirm tooltip shows '+10% Vàng'.

If any verify step fails, do NOT merge agent/dev into Android/Release.
