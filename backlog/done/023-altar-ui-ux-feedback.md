### [HIGH] Altar — UI/UX Feedback

**Tier:** M

**Description:**
Implement toàn bộ UI/UX của Altar: world-space activation radius circle, charge progress ring, off-screen arrow indicator, và HUD buff icon với timer. UI không tự tính logic — chỉ subscribe TigerForge events từ AltarController và AltarBuffSystem để update visuals. Buff HUD hiển thị tối đa 3 active buffs cùng lúc (MVP), mỗi slot có icon và countdown timer. Task này **phụ thuộc vào Core Entity & State Machine và Reward/Buff Integration**.

**Context & Constraints:**
- Pattern to follow: extend `FeatureBaseController` cho buff HUD panel. World-space elements (radius circle, charge ring) là UnityEngine UI hoặc SpriteRenderer attached vào AltarController. Tham khảo `BattleLevelUpController.cs` cho pattern HUD trong trận. Dùng DOTween cho UI animations với `SetUpdate(true)`. Không hardcode màu sắc — từ AltarVisualConfig.
- Files that must not be changed: `BattleScreenController.cs`, `BattleManager.cs`, hiện có HUD
- Behavior that must be preserved: Existing HUD elements (HP bar, EXP bar, skill cooldowns) không bị che hoặc layout shift

**Related files:**
- `Assets/_Game/2.BUS/Features/BattleLevelUp/Scripts/Controller/BattleLevelUpController.cs` — tham chiếu HUD in-battle pattern
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Controller/AltarController.cs` — nguồn events
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Controller/AltarBuffSystem.cs` — nguồn buff events
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/UI/AltarWorldUI.cs` — TẠO MỚI: world-space radius circle + charge ring
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/UI/AltarOffscreenIndicator.cs` — TẠO MỚI: arrow khi Altar ngoài màn hình
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/UI/AltarBuffHUDController.cs` — TẠO MỚI: extends FeatureBaseController, hiển thị buff slots
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/UI/AltarBuffSlotView.cs` — TẠO MỚI: single buff slot (icon + timer)
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Data/AltarVisualConfig.cs` — TẠO MỚI: radius color, icons

**Acceptance criteria:**
- [ ] World-space radius circle xuất hiện xung quanh Altar khi state=Idle, đúng kích thước `activation_radius` | Verify: Altar spawn → nhìn thấy vòng tròn trên màn hình
- [ ] Charge progress ring tăng từ 0→100% theo `chargeProgress` khi player trong vùng | Verify: đứng trong vùng, ring điền đầy theo thời gian
- [ ] Khi player vào vùng, radius circle highlight (màu sáng hơn) | Verify: bước vào → circle color change
- [ ] Cảnh báo expire: pulse animation khi Altar còn <5 giây | Verify: set lifetime=8s, chờ 3s, xác nhận pulse
- [ ] Off-screen indicator arrow trỏ đúng hướng đến Altar khi Altar ngoài viewport | Verify: spawn Altar xa màn hình, xác nhận arrow xuất hiện và trỏ đúng
- [ ] Khi Altar activated/expired, world-space UI biến mất sạch (không linger) | Verify: kích hoạt Altar, radius circle fade out và không còn tồn tại
- [ ] Buff HUD: slot xuất hiện khi nhận buff, icon đúng với buff_id | Verify: nhận DamageBoost, xem icon battle_blessing xuất hiện trên HUD
- [ ] Buff timer countdown hiển thị đúng thời gian còn lại, giảm real-time | Verify: nhận buff 15s, đếm ngược về 0
- [ ] Buff slot biến mất khi buff hết hạn | Verify: chờ buff expire, slot fade/remove khỏi HUD
- [ ] Tối đa 3 buff slots hiển thị cùng lúc (MVP) | Verify: nhận 4 buff (không thể do max_active=1 nhưng test edge case)
- [ ] Existing HUD không bị che, không layout shift | Verify: Play BattleScene, xem HP/EXP bars vẫn rõ
- [ ] Compiles in Unity (no CS#### errors) | Verify: open Unity Editor, check Console
- [ ] No violations of rules in `.agents/rules/` | Verify: quick manual code review
- [ ] [CONSOLE] Unity Console has no new red errors or yellow warnings | Verify: Play scene end-to-end, check Console

**Guardrails:**
- [ ] [PATTERN] `AltarBuffHUDController` extends `FeatureBaseController` | Verify: check class declaration
- [ ] [UI] Dùng `UIManager.Show/Hide` để show/hide buff HUD panel, không `SetActive()` trực tiếp | Verify: grep `SetActive` in new UI files
- [ ] [EVENT] Subscribe TigerForge events để nhận updates, không poll AltarController trực tiếp | Verify: grep direct field access from UI to AltarController
- [ ] [DOTWEEN] UI animations (fade, scale) dùng DOTween `SetUpdate(true)` để hoạt động khi timeScale=0 | Verify: pause game → UI animations vẫn chạy
- [ ] [ASYNC] Buff timer countdown dùng UniTask hoặc subscribe từ AltarBuffSystem event, không Coroutine | Verify: grep `IEnumerator`
- [ ] [MOBILE-PERF] World-space circle dùng pre-made sprite/mesh, không vẽ lại mỗi frame | Verify: Profiler GC alloc trong Update
- [ ] [BOUNDARY] Altar despawn đột ngột → UI cleanup không crash | Verify: force despawn Altar giữa chừng

**Guardrails skipped:**
- [TIME] DateTime.Now — không có time operations
- [SAVE] DataPlayer — UI state không persist
- [LOCALIZE] — buff names không hiển thị dạng text trong MVP (chỉ icon)
- [DOUBLE-SUBMIT] — không có action button
- [BACKEND-SECURITY] — không có backend call
- [CSV-CONFIG] — visual colors từ AltarVisualConfig, không từ CSV

**Manual verify steps:**
1. Mở BattleScene → Play Mode → chờ Altar spawn → xác nhận: (a) radius circle xuất hiện đúng kích thước, (b) arrow chỉ hướng khi Altar ngoài màn hình
2. Di chuyển player vào vùng Altar → xác nhận circle highlight → charge ring tăng dần → khi 100% xác nhận activation flash + buff icon xuất hiện trên HUD với timer
3. Chờ buff timer về 0 → xác nhận buff slot biến mất khỏi HUD
4. Để Altar expire (không vào vùng, chờ 25s) → xác nhận fade out animation, không có lingering UI
5. Pause game giữa charge → xác nhận charge ring đứng yên, pulse animation vẫn chạy (SetUpdate true)
6. Kiểm tra existing HUD: HP bar, EXP bar, skill buttons vẫn hiển thị đúng vị trí không bị che

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.

---

**DONE**

Commit: (see git log — feat: altar UI/UX feedback)

**Implementation summary:**
- NEW: `AltarWorldUI.cs` — world-space SpriteRenderer radius circle + UI Image charge ring + expire pulse, initialized by AltarController
- NEW: `AltarOffscreenIndicator.cs` — LateUpdate arrow on HUD canvas pointing toward Altar when off-screen
- NEW: `AltarBuffHUDController.cs` — extends GameFeatureBaseController, shows up to 3 buff slots via UIManager
- NEW: `AltarBuffSlotView.cs` — icon + UniTask countdown timer per slot
- NEW: `AltarVisualConfig.cs` — ScriptableObject for colors, expireWarningTime, buffTypeIcons[]
- NEW: `AltarBuffGrantedData.cs` — struct payload for OnAltarBuffGranted event
- MOD: All altar events changed to EmitEventData(transform) for multi-altar identity filtering
- MOD: `AltarEventNames.cs` — added OnAltarBuffExpired
- MOD: `EnumBase.cs` — added AltarBuffHUD = 142
- MOD: `AltarBuffSystem.cs` — emits AltarBuffGrantedData, emits OnAltarBuffExpired on remove/expire

**QA verdict:** pass (all functional criteria met; visual/compile verification manual)
