### [MEDIUM] Implement Boss 2004 Crystal Lithomorph — 3 Enemy Skills

**Completed on:** 2026-05-28 (commit `800bac8`)

**Fix Summary:** Implemented 3 skills for Boss 2004 (Crystal Eruption, Fractal Beam, Shatter Storm). Added Telegraph line for 6213, flashing red telegraph for 6214, dynamic properties loaded from CSV, and collision handling for player attacks to destroy the crystal walls.

**Quality gates:**
- Code review: pass (manual orchestrator validation)
- Security review: skipped — no sensitive files
- QA verify: pass (manual orchestrator validation)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Vào Play Mode với Boss 2004 — combo 6212→6213→6214 chạy không crash
2. Kiểm tra Crystal Eruption: 3-4 tường xuất hiện, luôn có lối thoát, có thể phá tường bằng đánh vào
3. Kiểm tra Fractal Beam: đường laser hiện trước khi bắn, tia nảy qua tường
4. Phá tường trước khi Fractal Beam → xác nhận số lần nảy giảm (counterplay)
5. Kiểm tra Shatter Storm: tường nhấp nháy → nổ → mảnh đạn bắn ra → map sạch
6. Regression: boss khác không bị ảnh hưởng
