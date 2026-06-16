### [MEDIUM] Implement Boss 2002 Broodmother Xyra — 3 Enemy Skills

**Completed on:** 2026-05-27

**Fix Summary:** Implemented 3 skills for Boss 2002: Spawn Pods (6206) with inner radius to prevent spawning on player, Acid Rain (6207) with 4s puddle duration and biased drop position towards eggs, and Devour (6208) with Move Speed buff and fallback to charge player if no eggs exist. CSVs updated with correct stats, durations, and effects.

**Quality gates:**
- Code review: pass (1 round)
- Security review: skipped (no sensitive files)
- QA verify: pass (1 round)

**Manual verify steps (USER MUST RUN before merging agent/dev -> Android/Release):**
1. Vào Play Mode với Boss 2002 — combo 6206→6207→6208 chạy không crash
2. Kiểm tra Spawn Pods: trứng xuất hiện quanh player (không dưới chân), nở Elite Bug sau ~5s
3. Kiểm tra Acid Rain: vũng acid xuất hiện theo đường tiếp cận trứng, Slow áp dụng khi đứng trên
4. Phá hết trứng/quái con → kích Devour: boss lao thẳng vào player với telegraph dài hơn
5. Giữ nguyên trứng → kích Devour: boss ăn trứng, HP bar tăng lên
6. Regression: boss khác không bị ảnh hưởng

---

**Description:**
Tạo 3 enemy skill scripts và CSV config cho Boss 2002 (Broodmother Xyra / Mẫu Hậu Trùng Độc). Boss vai trò Summoner / Area Denial, buộc người chơi quyết định dồn sát thương boss hay phá trứng. Combo flow: `6206 Spawn Pods → 6207 Acid Rain → 6208 Devour`. Thiết kế theo tài liệu `GDD/Boss_Skill_Design_AI_Agent.md`.

**Context & Constraints:**
- Pattern: kế thừa `EnemySkillBaseController`, dùng `IEnumerator ExecuteSkillAction()`, đọc giá trị từ CSV qua `UpdateSkillData`
- Files không được thay đổi: `EnemySkillBaseController.cs`, `SkillAffectConfig.csv`, `SkillInfo.csv`
- Behavior phải giữ nguyên: các skill boss khác không bị ảnh hưởng

**Related files:**
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6206/Skill6206.cs` — Spawn Pods: đặt 3-5 trứng quanh player, nở Elite Bug sau 5s
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6207/Skill6207.cs` — Acid Rain: mưa gai độc tạo vũng acid tồn tại 4s
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6207/ProjectileSkill6207.cs` — Acid projectile rơi xuống
- `Assets/_Game/2.BUS/GamePlay/Battle/Skills/Skill6208/Skill6208.cs` — Devour: boss lao tới ăn trứng/quái con hồi máu; nếu không có mục tiêu thì lao vào player
- `Assets/Csv/Collection/Skills/Skill_6206.csv` — CSV config Spawn Pods
- `Assets/Csv/Collection/Skills/Skill_6207.csv` — CSV config Acid Rain
- `Assets/Csv/Collection/Skills/Skill_6208.csv` — CSV config Devour

**Skill Specs (from GDD):**

**Skill 6206 — Spawn Pods:**
- Telegraph: 3-5 vùng xanh trên đất 0.8s trước khi trứng rơi
- Mechanic: Boss khạc 3-5 trứng quanh player (không đặt ngay dưới chân); trứng có HP thấp-vừa; sau 5s nở Elite Bug; phá trứng rơi EXP nhỏ
- Scaling: Boss đầu 3 trứng; boss sau tối đa 5 trứng; HP < 30% giảm trứng nhưng Elite Bug mạnh hơn khi nở

**Skill 6207 — Acid Rain:**
- Telegraph: Vòng xanh nhỏ hiện liên tục quanh player và quanh trứng 0.7s
- Mechanic: Gai độc rơi nhiều điểm, tạo vũng acid tồn tại 4s; DoT nhẹ + Slow; ưu tiên rơi ở đường tiếp cận trứng
- Scaling: Boss cấp cao tăng số vũng acid, giảm thời gian tồn tại để tránh khóa map

**Skill 6208 — Devour:**
- Telegraph: Tether đỏ nối boss với mục tiêu 1s; boss gầm trước khi lao
- Mechanic: Boss lao tới trứng/quái con, ăn thành công → hồi 6-10% HP max + buff Move Speed 3s; nếu không có mục tiêu → húc thẳng player với damage thấp hơn và telegraph dài hơn
- Scaling: HP < 30% Devour hồi ít hơn nhưng dùng thường xuyên hơn

**Acceptance criteria:**
- [ ] Skill6206.cs, Skill6207.cs, Skill6208.cs tồn tại trong đúng thư mục Skill[ID]/ | Verify: kiểm tra file explorer
- [ ] Ba file kế thừa `EnemySkillBaseController`, có `[Serializable]` + `[InfoBox]` | Verify: đọc class declaration
- [ ] Spawn Pods không đặt trứng ngay dưới chân player | Verify: quan sát trong Play Mode
- [ ] Devour hồi máu boss khi ăn thành công trứng/quái con | Verify: theo dõi HP boss trong Play Mode
- [ ] Devour chuyển sang húc player khi không còn mục tiêu con | Verify: clear tất cả trứng/quái rồi đợi Devour
- [ ] CSV 6206, 6207, 6208 tồn tại với đủ fields | Verify: mở CSV
- [ ] Không có compile error | Verify: Unity Console
- [ ] [CONSOLE] Không có red error/warning mới | Verify: Play Mode

**Guardrails:**
- [ ] [PATTERN] Kế thừa `EnemySkillBaseController` | Verify: check class declaration
- [ ] [CSV-CONFIG] Số trứng, HP trứng, heal %, Move Speed buff, acid DoT trong CSV | Verify: grep magic numbers
- [ ] [MOBILE-PERF] Giới hạn tối đa 5 trứng + Elite Bugs đồng thời; dùng Pool cho Acid projectile | Verify: Profiler

**Guardrails skipped:** ui (không có UI screen), time (không dùng DateTime), save (không có save data), async (IEnumerator base pattern), localize (không có user-facing text), event (không có cross-system event), dotween (không có UI tween), double_submit (không có user button), loading_cooldown (base class xử lý), boundary (không có user input), persist_restart (không có save), backend_security (không có backend write), android_build (không có Editor-only code).

**Manual verify steps (required after the loop stops):**
1. Vào Play Mode với Boss 2002 — combo 6206→6207→6208 chạy không crash
2. Kiểm tra Spawn Pods: trứng xuất hiện quanh player (không dưới chân), nở Elite Bug sau ~5s
3. Kiểm tra Acid Rain: vũng acid xuất hiện theo đường tiếp cận trứng, Slow áp dụng khi đứng trên
4. Phá hết trứng/quái con → kích Devour: boss lao thẳng vào player với telegraph dài hơn
5. Giữ nguyên trứng → kích Devour: boss ăn trứng, HP bar tăng lên
6. Regression: boss khác không bị ảnh hưởng