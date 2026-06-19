### [LOW] Juice pass: SFX, BGM, Vibration, VFX, UI/object animations

**Tier:** M

**Description:**
Pass đánh bóng (Phase 2 — Improve Gameplay). Thêm SFX + BGM theo kịch bản, Vibration theo kịch bản, VFX theo kịch bản, animation cho UI (popup open/close, currency), animation cho các object gameplay (key drag/snap, lock mở, match, băng vỡ, nam châm). Tôn trọng toggle Settings (SFX/BGM/Haptic).

**Context & Constraints:**
- Pattern: `SoundManager` cho SFX/BGM, `VibrateManager` cho haptic (đều có sẵn), DOTween cho anim UI/object (UI tween SetUpdate(true), có Kill/OnComplete), pooling cho VFX nếu cần.
- Tất cả audio/haptic phải check toggle trong `PlayerDataManager.Settings`.
- Không chặn gameplay khi anim chạy (double-submit safe).

**Related files:**
- `Assets/_Game/2.BUS/Features/Gameplay/` — gắn anim/sfx vào key/lock/match
- `Assets/_Project/Features/Systems/Sound/SoundManager.cs`
- `Assets/_Project/Features/Systems/Vibration/VibrateManager.cs`

**Completion criteria:**
- [ ] SFX/BGM phát đúng sự kiện và theo toggle | Verify: chơi, bật/tắt setting
- [ ] Vibration theo sự kiện và theo toggle | Verify: thiết bị thật
- [ ] VFX + anim cho match/mở khóa/băng vỡ/nam châm | Verify: trigger từng cái
- [ ] Anim UI popup open/close mượt | Verify: mở/đóng popup
- [ ] Compiles in Unity | Verify: Console
- [ ] [DOTWEEN] tween có Kill/OnComplete, UI SetUpdate(true) | Verify: review
- [ ] [MOBILE-PERF] không tăng GC đáng kể trong loop | Verify: Profiler

**Required verification steps after loop stops (manual):**
1. Chơi 1 level đầy đủ → cảm nhận SFX/BGM/haptic/VFX/anim; tắt toggle thấy tắt.
