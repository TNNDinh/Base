### [HIGH] Tích hợp Quest + Energy vào GloryPass, fix Coroutine và config fallbacks

**Hoàn thành:** 2026-05-24

**Tóm tắt fix:** Integration của OnQuestClaimed và OnEnergySpent vào QuestManager/PlayerResource, UniTask migration trong GloryPassController, và GloryPassModel fields đã được thực hiện trong commit trước. Commit này bổ sung `doubleGloryCapBoosted = 300` vào fallback struct của GetConfig() để fallback hoàn chỉnh và rõ ràng khi DataManager.GloryPass là null.

**Quality gates:**
- Code review: pass (rounds used: 1)
- Security review: skipped — no sensitive files
- QA verify: pass (rounds used: 1)

**Manual verify steps (USER PHẢI CHẠY trước khi merge agent/dev → Android/Release):**
1. Quest→Glory (happy path): Open HomeScene → Quest UI → complete 1 daily quest → claim point → open GloryPass → confirm current point increased by ≥10 (or ≥15 if premium is active).
2. Energy→Glory (happy path): Ensure player has ≥5 energy → start 1 map (spending 5+ energy) → after battle completes → open GloryPass → confirm current point increased from both energy spent (≥5) and map win source.
3. Premium bonus on quest: purchase premium pass → claim 1 daily quest → confirm point increase equals ≥15 (10 base × 1.5x premium). Log PlayerData.CurrentPoint before and after.
4. Double Glory bonus: use cheat CheatTriggerDoubleGlory (Inspector button on GloryPassController, or via cheat menu) → claim 1 daily quest → confirm point increase equals ≥20 (10 base × 2.0x double). If premium also active, expected ≥30 (10 × 1.5 × 2.0).
5. Daily cap enforcement: use cheats to set DailyPointEarned to 145 → claim 1 daily quest → confirm CurrentPoint only increases by 5 (remaining cap), not 10. Confirm DailyPointEarned does not exceed 150.
6. Daily cap with Double Glory: trigger Double Glory → set DailyPointEarned to 295 → claim quest → confirm CurrentPoint only increases by 5 (remaining cap of 300), not 20.
7. Coroutine check: open GloryPassController.cs in IDE → grep 'StartCoroutine' → must return zero results.
8. [CONSOLE] Unity Editor: enter Play mode, go through full flow (login → HomeScene → claim quest → play map → open GloryPass) → confirm Unity Console shows zero new CS#### compile errors and zero new runtime errors/exceptions from GloryPass code paths.
9. Regression — map win still awards points: play and win a Normal map without cheats → confirm GloryPass current point increases by the expected normal-map base amount (CSV: point_normal_map=10) subject to anti-farming and streak rules.
10. Regression — daily reset: advance system clock past midnight (or use TimeManager cheat) → confirm DailyPointEarned resets to 0 and new-day earning begins from 0 against the 150 cap.

If any verify step fails, do NOT merge agent/dev into Android/Release.
