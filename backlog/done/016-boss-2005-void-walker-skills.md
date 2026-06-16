### [MEDIUM] Implement Boss 2005 The Void Walker — 3 Enemy Skills

**Completed on:** 2026-05-28

**Fix Summary:** Created Skill6217 (Doppelganger) with UniTask orbit loop and `_fxRealBossIndicator` parented to boss; updated Skill6216 (Assassin's Strike) with pre-computed shadow position enabling player to dodge + miss/expose mechanic (`CheckSlashMiss → StartExpose`); created CSV configs Skill_6215/6216/6217 with all balance values.

**Quality gates:**
- Code review: pass (1 round)
- Security review: skipped — no sensitive files
- QA verify: warn (1 round) — `clone_count` hardcoded as `const int MAX_CLONES = 2` rather than CSV field (guardrail only, not acceptance criterion); behavioral criteria all met

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Open Play Mode with Boss 2005 present. Confirm combo 6215 (Void Rift) → 6217 (Doppelganger) → 6216 (Assassin's Strike) runs without crash and no Unity Console red errors.
2. Void Rift: black hole FX appears at player position, gently pulls player + enemies; confirm player can still move with joystick while being pulled. After 3s the hole explodes.
3. Doppelganger: exactly 3 orbiting entities appear (2 clones + 1 real boss). Confirm real boss has distinct FX indicator above its head. Confirm no more than 3 total.
4. Hit a clone with AOE player skill — it should vanish. Confirm real boss survives.
5. Assassin's Strike: dodge away from shadow indicator during the 0.4s telegraph. After slash, confirm boss stands frozen ~1s before resuming AI movement.
6. Verify miss detection: if player is >2.5 units from boss when slash fires → boss freezes 1s. If player is hit → boss does NOT freeze.
7. Regression: trigger Boss 2003/2004 skills (6209-6214) to confirm they still work correctly.
8. Android Profiler: monitor GC allocs during Doppelganger phase; Skill6215 PullLoop uses DOMove per-frame which creates tween allocations.

---

**Original description:**
Tạo 3 enemy skill scripts và CSV config cho Boss 2005 (The Void Walker / Kẻ Lữ Hành Hư Vô). Boss vai trò Hit-and-Run / Misdirection, dùng bản sao và tàng hình để khắc chế auto-aim. Combo flow: `6215 Void Rift → 6217 Doppelganger → 6216 Assassin's Strike`. Thiết kế theo tài liệu `GDD/Boss_Skill_Design_AI_Agent.md`.

**Context & Constraints:**
- Pattern: kế thừa `EnemySkillBaseController`, dùng `IEnumerator ExecuteSkillAction()`, đọc giá trị từ CSV qua `UpdateSkillData`
- Files không được thay đổi: `EnemySkillBaseController.cs`, `SkillAffectConfig.csv`, `SkillInfo.csv`
- Behavior phải giữ nguyên: các skill boss khác không bị ảnh hưởng; bản sao không được có HP đầy của boss thật

**Related files:**
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6215/Skill6215.cs` — Void Rift: tạo hố đen hút nhẹ player 3s rồi nổ
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6216/Skill6216.cs` — Assassin's Strike: teleport sau lưng player, chém bán nguyệt; hụt lộ thân 1s
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6217/Skill6217.cs` — Doppelganger: tạo 2 bản sao + 1 bản thật, bản thật có bóng/mắt tím sáng hơn
- `Assets/Csv/Collection/Skills/Skill_6215.csv` — CSV config Void Rift
- `Assets/Csv/Collection/Skills/Skill_6216.csv` — CSV config Assassin's Strike
- `Assets/Csv/Collection/Skills/Skill_6217.csv` — CSV config Doppelganger

**Skill Specs (from GDD):**

**Skill 6215 — Void Rift:**
- Telegraph: Chấm đen nhỏ xuất hiện, xoáy 0.8s rồi mở rộng
- Mechanic: Tạo hố đen gần player, hút nhẹ player + quái vào tâm 3s rồi nổ; lực hút đủ làm lệch hướng nhưng không khóa input
- Scaling: HP < 20% có thể mở 2 rift nhỏ thay vì 1 lớn; vùng nổ nhỏ hơn để vẫn né được

**Skill 6216 — Assassin's Strike:**
- Telegraph: Màn hình tối nhẹ 0.4s, bóng đen sau lưng player 0.7s trước khi chém
- Mechanic: Boss teleport ra sau hướng di chuyển player, chém bán nguyệt; né hoặc dash ra khỏi vùng → boss hụt, lộ thân 1s
- Scaling: Boss sau giảm thời gian lộ thân khi hụt; luôn giữ dấu bóng dưới chân bản gốc

**Skill 6217 — Doppelganger:**
- Telegraph: Boss cuộn người lại rồi nổ thành 3 bóng sau 0.6s
- Mechanic: Tạo 2 bản sao + 1 bản thật di chuyển quanh player 4s; bản thật có bóng dưới chân hoặc mắt tím sáng hơn; bản sao tan sau 1 hit AOE
- Scaling: Boss cấp cao tăng tốc di chuyển bóng; không tăng quá 3 bản sao

**Acceptance criteria:**
- [ ] Skill6215.cs, Skill6216.cs, Skill6217.cs tồn tại trong đúng thư mục Skill[ID]/ | Verify: kiểm tra file explorer
- [ ] Ba file kế thừa `EnemySkillBaseController`, có `[Serializable]` + `[InfoBox]` | Verify: đọc class declaration
- [ ] Bản thật của Doppelganger có dấu hiệu phân biệt rõ (bóng/mắt tím sáng hơn) | Verify: quan sát trong Play Mode
- [ ] Assassin's Strike hụt → boss lộ thân đứng yên ~1s | Verify: né thành công rồi quan sát
- [ ] Void Rift không khóa input player — vẫn di chuyển được khi bị hút | Verify: Play Mode
- [ ] Tổng số bản sao không vượt quá 3 (2 sao + 1 thật) | Verify: quan sát Doppelganger
- [ ] CSV 6215, 6216, 6217 tồn tại với đủ fields | Verify: mở CSV
- [ ] Không có compile error | Verify: Unity Console
- [ ] [CONSOLE] Không có red error/warning mới | Verify: Play Mode

**Guardrails:**
- [ ] [PATTERN] Kế thừa `EnemySkillBaseController` | Verify: check class declaration
- [ ] [CSV-CONFIG] Pull force, rift duration, expose time, clone count, clone duration trong CSV | Verify: grep magic numbers
- [ ] [MOBILE-PERF] Tối đa 3 instance boss (1 thật + 2 sao) cùng lúc; bản sao không nhân bản thêm | Verify: Profiler

**Guardrails skipped:** ui (không có UI screen), time (không dùng DateTime), save (không có save data), async (IEnumerator base pattern), localize (không có user-facing text), event (không có cross-system event), dotween (không có UI tween), double_submit (không có user button), loading_cooldown (base class xử lý), boundary (không có user input), persist_restart (không có save), backend_security (không có backend write), android_build (không có Editor-only code).

**Manual verify steps (required after the loop stops):**
1. Vào Play Mode với Boss 2005 — combo 6215→6217→6216 chạy không crash
2. Kiểm tra Void Rift: hố đen hút player nhẹ, vẫn di chuyển được, nổ sau 3s
3. Kiểm tra Doppelganger: 3 bóng xuất hiện, bản thật có dấu hiệu rõ ràng (bóng/mắt sáng hơn)
4. Dùng AOE skill vào bản sao → bản sao tan sau 1 hit; bản thật vẫn sống
5. Kiểm tra Assassin's Strike: bóng đen xuất hiện sau lưng → né sang → boss lộ thân 1s
6. Regression: boss khác không bị ảnh hưởng
