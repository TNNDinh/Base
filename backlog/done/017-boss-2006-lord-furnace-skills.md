### [MEDIUM] Implement Boss 2006 Lord of the Furnace — 3 Enemy Skills

**Completed on:** 2026-05-28 (commit `d7d8cf14c`)

**Fix Summary:** Added hammer lifetime timer (UniTask/CancellationToken, 5s from CSV custom_values_4) and static `ActiveHammer` reference to Skill6218/ProjectileSkill6218 so Furnace Sweep (6219) can spawn its fire ring at the hammer's position instead of the boss. Created three CSV config files (Skill_6218, 6219, 6220) with all required balance values.

**Quality gates:**
- Code review: warn (rounds: 1) — minor notes on try-catch style, magic 0.05f; no blocks
- Security review: skipped — no sensitive files
- QA verify: pass (rounds: 1)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Vào Play Mode với Boss 2006 — combo 6218→6220→6219 chạy không crash, Unity Console không có red error mới.
2. Kiểm tra Anvil Strike: vòng đỏ cảnh báo → búa ném và cắm xuống → tồn tại đúng 5 giây → tự biến mất.
3. Kiểm tra Bellows Breath: nón lửa 90° xuất hiện và xoay chậm trong 2.5s; đứng ngoài nón — an toàn; đứng trong nón — nhận DOT, không bị one-shot.
4. Kích Furnace Sweep khi búa còn trên sân (trong 5s đầu sau Anvil Strike): xác nhận vòng lửa phát ra từ vị trí búa, không từ boss.
5. Kích Furnace Sweep khi không có búa: xác nhận vòng lửa phát ra từ boss.
6. Mở prefab ProjectileSkill6220 trong Inspector: xác nhận collider nón đúng 90°, không có nhiều collider chồng nhau.
7. Regression: test boss khác (e.g., Boss 2005) — skill của boss đó vẫn hoạt động bình thường.
8. Profiler: xác nhận SweepFlame và ProjectileSkill6219 không gây GC spike.

---

**Original description:**
Tạo 3 enemy skill scripts và CSV config cho Boss 2006 (Lord of the Furnace / Lãnh Chúa Lò Rèn). Boss vai trò Heavy Burst / Rhythm Boss, nhịp đánh nặng và người chơi học né theo rhythm: búa → lửa → vòng. Combo flow: `6218 Anvil Strike → 6220 Bellows Breath → 6219 Furnace Sweep`. Thiết kế theo tài liệu `GDD/Boss_Skill_Design_AI_Agent.md`.

**Context & Constraints:**
- Pattern: kế thừa `EnemySkillBaseController`, dùng `IEnumerator ExecuteSkillAction()`, đọc giá trị từ CSV qua `UpdateSkillData`
- Files không được thay đổi: `EnemySkillBaseController.cs`, `SkillAffectConfig.csv`, `SkillInfo.csv`
- Behavior phải giữ nguyên: các skill boss khác không bị ảnh hưởng

**Related files:**
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6218/Skill6218.cs` — Anvil Strike: boss nhảy lùi, ném búa cắm xuống đất 5s như vật cản
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6219/Skill6219.cs` — Furnace Sweep: sóng lửa hình khuyên mở rộng từ boss hoặc từ búa
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6220/Skill6220.cs` — Bellows Breath: phun lửa nón 90° quay chậm theo player 2.5s
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6220/ProjectileSkill6220.cs` — Flame cone VFX/hitbox (optional)
- `Assets/Csv/Collection/Skills/Skill_6218.csv` — CSV config Anvil Strike
- `Assets/Csv/Collection/Skills/Skill_6219.csv` — CSV config Furnace Sweep
- `Assets/Csv/Collection/Skills/Skill_6220.csv` — CSV config Bellows Breath

**Skill Specs (from GDD):**

**Skill 6218 — Anvil Strike:**
- Telegraph: Vòng đỏ lớn tại vị trí búa rơi 1s
- Mechanic: Boss nhảy lùi, ném búa vào vị trí player; búa cắm đất 5s là vật cản nhỏ và tâm phụ cho Furnace Sweep
- Scaling: Boss sau búa để lại vùng sàn nóng nhỏ, mờ dần rõ ràng, không phủ nhiều map

**Skill 6220 — Bellows Breath:**
- Telegraph: Ngực boss phồng và sáng đỏ 0.9s, hướng mặt boss khóa trước khi phun
- Mechanic: Phun lửa hình nón 90° trong 2.5s, xoay chậm theo hướng player; damage theo thời gian, không one-shot; mép nón rõ ràng
- Scaling: Boss sau tăng nhẹ tốc độ xoay hoặc thời lượng; góc nón cố định 90°

**Skill 6219 — Furnace Sweep:**
- Telegraph: Boss đập tay vào búa/mặt đất, lửa tụ thành vòng 0.8s
- Mechanic: Sóng lửa hình khuyên mở rộng; player né bằng cách chạy qua khe mỏng lúc vòng chưa khép hoặc đứng ngoài tầm; nếu búa từ Anvil Strike còn trên sân, vòng phát ra từ búa tạo biến thể vị trí
- Scaling: HP < 50% có thể phát 2 vòng liên tiếp cách 0.7s; không dùng 3 vòng

**Acceptance criteria:**
- [ ] Skill6218.cs, Skill6219.cs, Skill6220.cs tồn tại trong đúng thư mục Skill[ID]/ | Verify: kiểm tra file explorer
- [ ] Ba file kế thừa `EnemySkillBaseController`, có `[Serializable]` + `[InfoBox]` | Verify: đọc class declaration
- [ ] Búa từ Anvil Strike tồn tại trên map 5s rồi biến mất | Verify: quan sát timer trong Play Mode
- [ ] Furnace Sweep phát ra từ búa (nếu búa đang trên sân) thay vì từ boss | Verify: kích Furnace Sweep khi búa còn trên map
- [ ] Bellows Breath xoay chậm, góc nón cố định 90°; không one-shot player | Verify: đứng vào rìa nón
- [ ] CSV 6218, 6219, 6220 tồn tại với đủ fields | Verify: mở CSV
- [ ] Không có compile error | Verify: Unity Console
- [ ] [CONSOLE] Không có red error/warning mới | Verify: Play Mode

**Guardrails:**
- [ ] [PATTERN] Kế thừa `EnemySkillBaseController` | Verify: check class declaration
- [ ] [CSV-CONFIG] Hammer duration, sweep ring speed, cone angle, breath duration, sweep radius trong CSV | Verify: grep magic numbers
- [ ] [MOBILE-PERF] Sweep ring không tạo quá nhiều collider; Bellows Breath dùng collider đơn giản, không ray-cast mỗi frame | Verify: Profiler

**Guardrails skipped:** ui (không có UI screen), time (không dùng DateTime), save (không có save data), async (IEnumerator base pattern), localize (không có user-facing text), event (không có cross-system event), dotween (không có UI tween), double_submit (không có user button), loading_cooldown (base class xử lý), boundary (không có user input), persist_restart (không có save), backend_security (không có backend write), android_build (không có Editor-only code).

**Manual verify steps (required after the loop stops):**
1. Vào Play Mode với Boss 2006 — combo 6218→6220→6219 chạy không crash
2. Kiểm tra Anvil Strike: vòng đỏ cảnh báo → búa cắm xuống → tồn tại 5s → biến mất
3. Kiểm tra Bellows Breath: nón lửa 90° xoay chậm theo player, đứng ngoài nón an toàn
4. Kích Furnace Sweep khi búa còn trên sân: vòng lửa phát ra từ búa chứ không từ boss
5. Kích Furnace Sweep khi không có búa: vòng lửa phát ra từ boss
6. Regression: boss khác không bị ảnh hưởng
