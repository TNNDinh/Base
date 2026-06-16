### [MEDIUM] Altar — VFX/SFX & Combat Pressure (Risk MVP)

**Completed on:** 2026-06-03 (commit `076c105b7`)

**Fix Summary:** Created three new MonoBehaviour controllers: `AltarVisualController` (ParticleSystem VFX state machine — spawn/idle/charge/near-complete/activation/expired via TigerForge events with Stop-then-Reuse), `AltarAudioController` (SFX triggers via SoundManager + looping AudioSource with 0.5 s debounce on charge-loop stop), and `AltarRiskExecutor` (PassiveCombatPressure — redirects nearby enemy TargetFocus to the player on charge start, restored on despawn without modifying EnemyBaseController).

**Quality gates:**
- Code review: pass (rounds used: 1) — 3 minor nits, no blocking findings
- Security review: skipped (no sensitive files)
- QA verify: warn (rounds used: 1) — "buff icon fly to player direction" sub-animation on activation not in diff; activation burst VFX is present; see manual verify step 3
- Compile check: skipped (Unity Editor not open)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Mở BattleScene → Enter Play Mode → chờ Altar spawn → xác nhận: _spawnVfx và _idleVfx phát (cột sáng / glow pulse), âm thanh spawn nghe được
2. Di chuyển player vào vùng Altar → xác nhận charge VFX emission tăng dần (dim → bright) và SFX charge loop bắt đầu. Charge đến 80%+ → xác nhận _nearCompleteVfx glow mạnh hơn + shake nhẹ xuất hiện
3. Cho Altar activate (charge 100%) → xác nhận: _activationVfx burst phát, _activationSfx nghe được. NOTE: buff icon fly-to-player KHÔNG được implement trong diff này — nếu đây là requirement cứng, cần bổ sung trước khi merge
4. Ra vào vùng Altar nhanh 5 lần liên tiếp (< 0.5s mỗi lần) → xác nhận SFX charge loop KHÔNG bị click/restart liên tục (debounce 0.5s hoạt động)
5. Để Altar expire → xác nhận _expiredVfx (fade rune) phát, _expiredSfx nghe được, object despawn sạch (không còn VFX hay charge loop)
6. Enemy attraction: spawn đông enemy, kích hoạt charge → quan sát enemy trong radius 15 units tăng aggression về phía player → Altar despawn → xác nhận enemy trở về AI bình thường (TargetFocus reset về EnemyDefaultTarget)
7. VFX layering: với đông enemy + projectile trên màn hình, kích hoạt Altar → xác nhận VFX không che khuất projectile / enemy sprite quan trọng, không drop FPS đáng kể
8. Kiểm tra Unity Console: không có red error hoặc yellow warning mới liên quan đến AltarVisualController, AltarAudioController, AltarRiskExecutor
9. [PERF NOTE] GetAllEnemiesCached() gọi .Values.ToArray() — allocation xảy ra một lần khi charge bắt đầu (không phải mỗi frame). Quan sát Profiler GC alloc trong combat stress test với đông enemy

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
