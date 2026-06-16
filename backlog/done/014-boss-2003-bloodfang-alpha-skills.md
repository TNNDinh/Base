### [MEDIUM] Implement Boss 2003 Bloodfang Alpha — 3 Enemy Skills

**Completed on:** 2026-05-27

**Fix Summary:** Implemented 3 skill scripts (Skill6209, Skill6210, Skill6211) extending `EnemySkillBaseController` and added their respective CSV configurations to define dash behaviors, AOE, and telegraphs. Fixed Skill6211 to properly show telegraph lines.

**Quality gates:**
- Code review: pass (1 round)
- Security review: skipped (no sensitive files)
- QA verify: pass (1 round)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Vào Play Mode với Boss 2003 — combo 6210→6211→6209 chạy không crash
2. Kiểm tra Alpha's Howl: quái nhỏ bị đẩy ra rìa, vòng duel tạo thành, boss tăng tốc nhẹ
3. Kiểm tra Rend and Tear: 3 đường đỏ xuất hiện trước mỗi cú lướt, lướt tạo pattern tam giác/Z
4. Kiểm tra Savage Pounce hụt: né sang ngang → boss đứng yên 0.8s (cửa phản công)
5. Kiểm tra Savage Pounce trúng: tiếp đất gây AOE damage
6. Regression: boss khác không bị ảnh hưởng