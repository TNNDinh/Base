### [HIGH] Altar — Reward & Buff Integration

**Completed on:** 2026-06-03 (commit `8be59b03c`)

**Fix Summary:** Implemented `AltarRewardResolver` (cumulative-weight random roll with `min_stage` filter and static reused list), `AltarBuffSystem` (static manager with Refresh/HighestValue/Replace stack rules, UniTask DeltaTime timers that pause with timeScale=0, lazy BattleEnd death-cleanse subscription), and `AltarBuffInstance` (runtime state including Shield Guid for clean removal). Extended `AltarBuffConfig` and `AltarEnums` with new fields/enums. Wired `AltarController.OnRewardGranted` to roll + apply buff. Added `OnAltarBuffGranted` event to `AltarEventNames`.

**Quality gates:**
- Code review: pass (rounds used: 2 — critical block fixed in round 1)
- Security review: skipped (no sensitive files)
- QA verify: warn (rounds used: 1 — Shield flat-value unverifiable statically; all other criteria met)

**Manual verify steps (USER MUST RUN before merging agent/dev → Android/Release):**
1. Mở Unity test scene → kích hoạt Altar → xác nhận Console log buff_id được roll, stats player thay đổi (damage/speed/shield)
2. Nhận DamageBoost → 3 giây sau kích hoạt Altar thứ 2 nhận cùng buff → xác nhận duration reset về 15s, damage không double
3. Chờ buff hết duration → xác nhận stats player trở về giá trị gốc chính xác
4. Nhận buff → pause game → chờ 10 giây thực tế → unpause → buff timer tiếp từ điểm dừng (không bị cắt)
5. Power-Up: kích hoạt Power-Up → xác nhận effect vẫn hoạt động bình thường, không bị can thiệp bởi AltarBuffSystem

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.

---
**Original task body (archived):**

**Tier:** M

**Description:**
Implement `AltarRewardResolver` để roll reward từ weighted pool và apply buff vào player. Reward pool được filter theo unlock_stage và duplicate rule. Buff apply thông qua một `AltarBuffSystem` đơn giản (hoặc tích hợp với Effects system hiện có nếu phù hợp) với 5 buff MVP: DamageBoost, Shield, MoveSpeed, Magnet, Regen. Mỗi buff có duration, stack_rule (Refresh/HighestValue/Replace), và tự expire sau thời gian. Task này **phụ thuộc vào Core Entity & State Machine**.

**Context & Constraints:**
- Pattern to follow: tham khảo `Effects/BaseEffect.cs` cho pattern buff apply. `AltarRewardResolver` là static utility hoặc singleton. Weighted random dùng phương pháp tổng weight, không Random.Range đơn thuần. Buff timer dùng UniTask, pause khi Time.timeScale=0. Config từ `AltarRewardPoolConfig` và `AltarBuffConfig`.
- Files that must not be changed: `PowerUpManager.cs`, `PlayerController.cs` (chỉ extend stats, không sửa core)
- Behavior that must be preserved: Power-Up effects và Skills vẫn hoạt động độc lập

**Related files:**
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Controller/AltarController.cs` — gọi RewardResolver khi Activated
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Data/AltarRewardPoolConfig.cs` — pool config
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Data/AltarBuffConfig.cs` — buff config
- `Assets/_Game/2.BUS/GamePlay/Battle/Effects/BaseEffect.cs` — tham chiếu pattern
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Controller/AltarRewardResolver.cs` — TẠO MỚI: weighted random roll
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Controller/AltarBuffSystem.cs` — TẠO MỚI: apply/track/expire buffs
- `Assets/_Game/2.BUS/GamePlay/Battle/Altar/Scripts/Controller/AltarBuffInstance.cs` — TẠO MỚI: runtime buff state

**Acceptance criteria:**
- [ ] Altar activate → player nhận đúng 1 buff được roll từ reward pool | Verify: activate nhiều lần, xác nhận mỗi lần 1 buff
- [ ] Weighted random hoạt động đúng — buff weight cao xuất hiện nhiều hơn sau 100 rolls | Verify: test loop 100 rolls, kiểm tra distribution
- [ ] Buff chưa unlock (min_stage > current stage) không bị roll | Verify: set stage thấp hơn min_stage của buff, xác nhận không xuất hiện
- [ ] Buff DamageBoost apply: player damage tăng đúng value_1% trong duration giây | Verify: hit enemy trước/sau buff, so sánh damage numbers
- [ ] Buff Shield apply: player nhận shield đúng giá trị flat | Verify: nhận Shield buff, xem shield bar hiện hoặc log
- [ ] Buff MoveSpeed apply: player di chuyển nhanh hơn 20% | Verify: so sánh tốc độ di chuyển trước/sau
- [ ] Buff hết hạn → effect bị remove, stats trở về bình thường | Verify: chờ hết duration, xác nhận stats reset
- [ ] Stack rule Refresh: nhận lại cùng buff → duration reset, không stack double value | Verify: nhận DamageBoost → 3s sau nhận lại → duration reset về 15s
- [ ] Stack rule HighestValue: nhận Shield khi đang có Shield → giữ giá trị cao hơn | Verify: so sánh shield values
- [ ] Buff bị xóa khi player chết (`is_cleansed_on_death=true`) | Verify: nhận buff → player die → buff biến mất
- [ ] TigerForge event `OnAltarBuffGranted` phát với buff_id | Verify: subscribe event, confirm payload
- [ ] Compiles in Unity (no CS#### errors) | Verify: open Unity Editor, check Console
- [ ] No violations of rules in `.agents/rules/` | Verify: quick manual code review
- [ ] [CONSOLE] Unity Console has no new red errors or yellow warnings | Verify: Play scene end-to-end, check Console

**Guardrails:**
- [ ] [ASYNC] Buff timer dùng UniTask với CancellationToken, không Coroutine | Verify: grep `IEnumerator` in new files
- [ ] [TIME] Buff timer pause khi Time.timeScale=0 | Verify: nhận buff → pause game → timer dừng → unpause → timer tiếp
- [ ] [BOUNDARY] Pool rỗng hoặc không có eligible buff → log warning, không crash | Verify: empty pool test
- [ ] [CSV-CONFIG] Buff values (value_1, duration, weight) từ AltarBuffConfig, không hardcode | Verify: grep magic numbers
- [ ] [MOBILE-PERF] Không allocate list mới mỗi roll — reuse hoặc dùng pool pattern | Verify: Profiler GC alloc
- [ ] [EVENT] Buff granted event qua TigerForge + EventName | Verify: check event constant

**Guardrails skipped:**
- [PATTERN] FeatureBaseController — không áp dụng cho gameplay system
- [UI] UIManager — UI buff HUD là task riêng (Task 5)
- [SAVE] DataPlayer — runtime buff state không persist
- [LOCALIZE] — buff names hiển thị qua Task 5 UI
- [BACKEND-SECURITY] — không có backend call

**Manual verify steps:**
1. Mở Unity test scene → kích hoạt Altar → xác nhận Console log buff_id được roll, stats player thay đổi (damage/speed/shield)
2. Nhận DamageBoost → 3 giây sau kích hoạt Altar thứ 2 nhận cùng buff → xác nhận duration reset về 15s, damage không double
3. Chờ buff hết duration → xác nhận stats player trở về giá trị gốc chính xác
4. Nhận buff → pause game → chờ 10 giây thực tế → unpause → buff timer tiếp từ điểm dừng (không bị cắt)
5. Power-Up: kích hoạt Power-Up → xác nhận effect vẫn hoạt động bình thường, không bị can thiệp bởi AltarBuffSystem

If any verify step fails, do NOT merge `agent/dev` into `Android/Release`. Write a new fix task in `backlog/todo/`.
