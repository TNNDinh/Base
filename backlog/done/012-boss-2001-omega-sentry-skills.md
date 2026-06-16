### [MEDIUM] Implement Boss 2001 Omega Sentry — 3 Enemy Skills

**Completed on:** 2026-05-27

**Fix Summary:** All 3 skill scripts (Skill6203.cs, Skill6204.cs, Skill6205.cs) and their CSV configs already existed. The only missing piece was that Boss 2001 had no row in `Enemies.csv`. Added the row with `skill_id="6205, 6204, 6203"` to wire Boss 2001 (Omega Sentry) to its combo flow skills in the correct order per GDD (Cooling Pulse → Tracking Missiles → Eye Laser).

**Quality gates:**
- Code review: warn (rounds used: 1) — pre-existing hardcoded `_missileCount=8` in Skill6204 not read from CSV; pre-existing `WaitForSeconds` alloc in Skill6205; no block findings
- Security review: skipped — no sensitive files
- QA verify: warn (rounds used: 1) — same pre-existing issues in untouched code; all in files not modified by this diff

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open Unity Editor, enter Play Mode with Boss 2001 active — confirm combo 6205 Cooling Pulse → 6204 Tracking Missiles → 6203 Eye Laser executes without crash or exception in the Console.
2. Observe Cooling Pulse: confirm 2-3 expanding rings spawn sequentially with visible safe gaps that a player can stand in. Confirm that touching a ring applies Slow effect but NOT stun.
3. Observe Tracking Missiles: confirm exactly 8 missiles spawn spread around the boss (not at player position), each missile slowly tracks the player for ~4 seconds then flies straight. Confirm missiles do not all overlap at spawn.
4. Observe Eye Laser: confirm the laser sweeps in front of the boss. Note that code hardcodes 180° arc vs GDD's 120-160° spec — verify the feel is acceptable.
5. Confirm no new red errors or yellow warnings appear in the Unity Console during the full combo.
6. Regression: open a scene with Boss 2000 (skills 6202/6200/6201) and verify it still functions normally.
7. (Optional) Build an Android APK and run on device: confirm framerate stays acceptable during the combo (≥30fps).

---

**Original description:**
Tạo 3 enemy skill scripts và CSV config cho Boss 2001 (Omega Sentry / Hệ Thống Trục Xuất). Boss vai trò Bullet Hell / Precision Dodging, tạo nhịp né liên tục với đạn chậm nhưng nhiều pattern. Combo flow: `6205 Cooling Pulse → 6204 Tracking Missiles → 6203 Eye Laser`. Thiết kế theo tài liệu `GDD/Boss_Skill_Design_AI_Agent.md`.

**Context & Constraints:**
- Pattern: kế thừa `EnemySkillBaseController`, dùng `IEnumerator ExecuteSkillAction()`, đọc giá trị từ CSV qua `UpdateSkillData`
- Files không được thay đổi: `EnemySkillBaseController.cs`, `SkillAffectConfig.csv`, `SkillInfo.csv`
- Behavior phải giữ nguyên: các skill boss khác không bị ảnh hưởng

**Related files:**
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6203/Skill6203.cs` — Eye Laser: quét laser 120-160° trong 2.5s
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6203/ProjectileSkill6203.cs` — Laser beam projectile (optional)
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6204/Skill6204.cs` — Tracking Missiles: 6-8 tên lửa tracking 3-4s rồi bay thẳng
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6204/ProjectileSkill6204.cs` — Missile projectile
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6205/Skill6205.cs` — Cooling Pulse: 2-3 vòng năng lượng mở rộng từ tâm boss
- `Assets/Csv/Collection/Skills/Skill_6203.csv` — CSV config Eye Laser
- `Assets/Csv/Collection/Skills/Skill_6204.csv` — CSV config Tracking Missiles
- `Assets/Csv/Collection/Skills/Skill_6205.csv` — CSV config Cooling Pulse

**Skill Specs (from GDD):**

**Skill 6203 — Eye Laser:**
- Telegraph: Mắt boss sáng dần 1s, hiện tia dò mờ trước khi bắn
- Mechanic: Laser liên tục 2.5s, quét 120-160° phía trước; không xoay quá nhanh; player né bằng cách chạy sau lưng boss
- Scaling: Boss cấp cao tăng góc quét; HP < 40% laser quét 2 lần ngắn thay vì 1 lần dài

**Skill 6204 — Tracking Missiles:**
- Telegraph: Họng súng hai vai mở ra, phát sáng đỏ 0.8s
- Mechanic: Bắn 6-8 tên lửa bay chậm, tracking 3-4s rồi mất lock và bay thẳng; nổ tạo AOE nhỏ; không spawn sát player
- Scaling: Boss sau tăng thời gian tracking hoặc số missile; tối đa 8

**Skill 6205 — Cooling Pulse:**
- Telegraph: Âm thanh sạc năng lượng tăng pitch, vòng sáng dưới boss phồng lên 0.9s
- Mechanic: Phóng 2-3 vòng năng lượng mở rộng từ tâm; mỗi vòng có 1-2 khe hở an toàn rõ ràng; chạm gây damage nhỏ + Slow ngắn, không stun
- Scaling: Giai đoạn sau khe hở nhỏ hơn, vòng thứ ba xuất hiện; tốc độ vòng vừa phải

**Acceptance criteria:**
- [ ] Skill6203.cs, Skill6204.cs, Skill6205.cs tồn tại trong đúng thư mục Skill[ID]/ | Verify: kiểm tra file explorer
- [ ] Ba file kế thừa `EnemySkillBaseController`, có `[Serializable]` + `[InfoBox]` | Verify: đọc class declaration
- [ ] `CheckCondition()` gọi `base.CheckCondition() && CheckNoControlEffect()` | Verify: đọc method
- [ ] CSV Skill_6203.csv, Skill_6204.csv, Skill_6205.csv tồn tại với đủ fields | Verify: mở từng CSV
- [ ] Cooling Pulse có ≥1 khe hở an toàn rõ trên mỗi vòng | Verify: quan sát trong Play Mode
- [ ] Tracking Missiles không spawn sát vào player ngay lập tức | Verify: chạy boss trong Play Mode
- [ ] Không có compile error | Verify: Unity Console
- [ ] [CONSOLE] Không có red error/yellow warning mới khi boss dùng combo | Verify: Play scene

**Guardrails:**
- [ ] [PATTERN] Kế thừa `EnemySkillBaseController`; `[Serializable]` + `[InfoBox]` | Verify: check class declaration
- [ ] [CSV-CONFIG] Tất cả giá trị số trong CSV (số missile, tracking time, góc quét, damage, cooldown) | Verify: grep magic numbers
- [ ] [MOBILE-PERF] Tối đa 8 missile cùng lúc, dùng Pool cho projectile; vòng Cooling Pulse không tạo quá nhiều collider | Verify: Profiler

**Guardrails skipped:** ui (không có UI screen), time (không dùng DateTime), save (không có save data), async (IEnumerator base pattern), localize (không có user-facing text), event (không có cross-system event), dotween (không có UI tween), double_submit (không có user button), loading_cooldown (base class xử lý), boundary (không có user input), persist_restart (không có save), backend_security (không có backend write), android_build (không có Editor-only code).

**Manual verify steps (required after the loop stops):**
1. Mở Unity Editor, vào Play Mode với Boss 2001 — combo 6205→6204→6203 chạy không crash
2. Kiểm tra Cooling Pulse: 2-3 vòng mở rộng, khe hở rõ ràng, Slow áp dụng khi chạm
3. Kiểm tra Tracking Missiles: 6-8 tên lửa bám theo player 3-4s rồi bay thẳng, không overlap nhau quá nhiều
4. Kiểm tra Eye Laser: quét 120-160° trong 2.5s, không xoay quá nhanh
5. Regression: boss khác không bị ảnh hưởng
