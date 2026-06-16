# Task Spec: Power-Up Unlock by Highest Normal Mode Stage

### [MEDIUM] Mở rộng tính năng Power-Up: Unlock theo màn chơi cao nhất (Normal)

---

**Hoàn thành:** 2026-05-24

**Tóm tắt fix:** Thêm cột `unlock_stage` vào `PowerUp.csv` và field `unlockStage` vào `PowerUpModel`. `PowerUpManager.InitData()` nay xây dựng `_unlockedPowerUps` bằng cách lọc pool theo `model.unlockStage <= PlayerDataManager.Battle.GetHighestLevel(Normal)` — chạy 1 lần khi bắt đầu trận, không ảnh hưởng Power-Up đang active.

**Quality gates:**
- Code review: pass (rounds used: 1)
- Security review: skipped — no sensitive files
- QA verify: pass (rounds used: 1)

**Manual verify steps (USER PHẢI CHẠY trước khi merge agent/dev → Android/Release):**

1. Happy path — new player: Clear all player data (or use a fresh account / cheat to reset HighestLevel to 0). Start a Normal mode battle. Verify that only 4 power-ups spawn on the map: Nam Cham (ID1), Bua Cuong No (ID6), Giot Nuoc Bang Gia (ID16), Binh Mau (ID18). Confirm no other power-up ID appears across 10+ spawns.
2. Stage 5 unlock: Set HighestLevel(Normal) to 5 via cheat or by completing stage 5. Start a new Normal battle. Verify that ID12 (Bom) and ID15 (Sung Xung Kich) can now spawn in the pool in addition to the stage-1, 2, 3, 4 power-ups.
3. Full unlock at stage 20: Set HighestLevel(Normal) to 20. Start a Normal battle. Verify all 24 power-up types can appear (use CheatSpawn or extended session to cycle through IDs). Confirm ID20 (Khien Bat Tu) now appears.
4. Mid-battle immunity: During an active battle where a power-up effect (e.g., Bua Cuong No cooldown timer) is running, use the cheat console to advance HighestLevel. Confirm the active cooldown timer is not interrupted and no crash occurs.
5. Regression — non-Normal modes: Start a battle in Endless or Challenge mode. Confirm the unlock filter still references Normal mode HighestLevel (not the current mode), so the pool is not accidentally narrowed for non-Normal modes.
6. Edge case — stage boundary: Set HighestLevel(Normal) to exactly 9. Confirm that ID19 (Khien Nang Luong, unlock_stage=8) and ID22 (Totem Hoi Phuc, unlock_stage=8) appear, but ID13 (Thien Thach Roi, unlock_stage=10) and ID14 (Luoi Hai Tu Than, unlock_stage=10) do NOT appear.
7. Build check: Build an Android APK (Development Build) and run on a physical device. Play through stage 1 → 5 and verify the pool expansion matches expectations without any NullReferenceException in logcat.
