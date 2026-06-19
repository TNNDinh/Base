### [HIGH] Win screen popup (Level Complete + progression + claim coin)

**Tier:** M

**Backed by workflow:** `/new-ui`
**Workflow args:** `WinScreen`

**Description:**
Popup "Level Complete" khi thắng. Gồm: Currency bar, title "Level Complete", thanh tiến trình unlock feature, nút Continue (sang level kế + nhận 40 coin). Khi bấm Continue: tăng % tiến trình, coin bay lên bar. Nếu progression < 100% → hiển thị thanh tiến trình; nếu = 100% → hiển thị popup "Unlock feature mới".

**Context & Constraints:**
- Pattern: `FeatureBaseController`, `UIManager.Show/Hide`, DOTween (SetUpdate(true)) cho anim coin/progress.
- Phụ thuộc: Currency system (+40 coin) và Progression system (% unlock).
- Continue → load level tiếp theo trong gameplay.

**Related files:**
- `Assets/_Game/2.BUS/Features/WinScreen/WinScreenController.cs`

**Completion criteria:**
- [ ] Win → popup Level Complete hiện đúng | Verify: clear level
- [ ] Continue → +40 coin (anim) + sang level kế | Verify: bấm Continue
- [ ] progression < 100% → thanh tiến trình tăng | Verify: clear vài level
- [ ] progression = 100% → popup unlock feature mới | Verify: clear tới mốc unlock
- [ ] Compiles in Unity | Verify: Console
- [ ] [UI] UIManager.Show/Hide | Verify: grep SetActive
- [ ] [DOTWEEN] tween có Kill/OnComplete, UI SetUpdate(true) | Verify: review

**Required verification steps after loop stops (manual):**
1. Clear level → popup Win → Continue sang level kế, coin +40.
2. Clear tới mốc unlock → popup feature mới.
