### [MEDIUM] Implement Boss 2007 Aegis Paladin - 3 Enemy Skills

**Completed on:** 2026-05-28 (commit pending)

**Fix Summary:** Reworked the three Boss 2007 enemy skills and their CSV configs to match the Aegis Paladin design more closely. Shield Reflection now uses a timed absorb window with color feedback and a gated fan-wave counter, Javelin Thrust now exposes a yellow line telegraph plus a punishable recovery, and Holy Retribution now guarantees escape gaps while keeping spawned swords static.

**Quality gates:**
- Code review: pass (rounds used: 1)
- Security review: skipped - no sensitive files
- QA verify: pass (rounds used: 1)

**Manual verify steps (USER MUST RUN before merging agent/dev -> Android/Release):**
1. Enter Play Mode with Boss 2007 and confirm the `6223 -> 6222 -> 6221` combo runs without a crash.
2. Check Holy Retribution: the sword ring should stay around the player for 6 seconds and always leave at least one escape gap.
3. Check Javelin Thrust: a yellow aim line appears first, the javelin flies straight, and the boss stays punishable for about 0.5 seconds after the throw.
4. Check Shield Reflection while continuously attacking the shield: the color should shift green -> yellow -> red and the reflected wave should fire.
5. Check Shield Reflection when you stop attacking early: the reflected wave should not fire.
6. Regression check: other bosses are unaffected.
