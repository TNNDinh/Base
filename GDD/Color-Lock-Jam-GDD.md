# Color Lock Jam — Game Design Document

> **Thể loại:** Puzzle / Block-slide (unblock). **Nền tảng:** Mobile (Android/iOS), portrait.
> **Game tham chiếu:** *Mob Blocks* — `com.DNInc.MobBlocks`
> (https://play.google.com/store/apps/details?id=com.DNInc.MobBlocks) và bản *Lock Tangle* (iOS).
> **Trạng thái:** Prototype gameplay đã chạy được trong Unity (xem mục 11 — Implementation).

---

## 1. Tóm tắt (High Concept)

Trên một **bàn chơi (board) có tường bao quanh**, người chơi kéo các **chìa khóa (key)** màu trượt trên lưới
để cắm **đầu chìa** vào các **ổ khóa (lock)** **cùng màu** gắn trên tường, trước khi hết giờ. Chìa và ổ chỉ
biến mất khi ổ được **lấp đủ số lỗ**. Các chìa **chặn nhau** (như trò unblock/Rush Hour) nên người chơi phải
tìm thứ tự di chuyển hợp lý. Vượt màn để mở khóa cơ chế mới và booster.

**Core fantasy:** cảm giác "gỡ rối" — sắp xếp đường đi cho từng chìa thoát ra đúng ổ của nó.

---

## 2. Core Gameplay Loop

```
Vào màn → quan sát board → kéo chìa né chướng ngại → cắm đầu chìa vào ổ cùng màu
   → lấp đủ lỗ ổ → ổ + chìa biến mất → hết chìa/ổ trước khi hết giờ → THẮNG
   → +coin, +tiến trình unlock → màn kế
(Hết giờ còn chìa → THUA → Pay-to-continue hoặc -1 life → Replay/Home)
```

- **Thắng:** dọn sạch toàn bộ chìa & ổ trong thời gian quy định.
- **Thua:** hết giờ mà còn chìa/ổ.

---

## 3. Cấu trúc Board

- **Lưới (grid) N×N** ô (vd 5×5), mỗi ô 1 đơn vị. GD cấu hình kích thước theo màn.
- **Tường (wall)** bao kín 4 cạnh board. Chìa **không ra ngoài**, **không xuyên tường**.
- **Ổ khóa = một phần của tường:** ổ gắn trên tường, hướng vào trong; GD chỉnh được **cạnh tường nào** và
  **vị trí gần/xa** dọc theo tường.
- **Chìa khóa** nằm **trong lòng board**, chiếm **≥ 2 ô** nối liền (hình thuôn dài như chìa khóa thật).

### 3.1. Chìa khóa (Key)
- Có **màu**, **độ dài ≥ 2 ô**, **hướng đầu (head)**: Lên / Xuống / Trái / Phải.
- **Đầu chìa (head/tip)** là phần duy nhất cắm được vào ổ ⇒ **hướng đầu phải trùng hướng cổng (ổ)** mới cắm được.
  (Ổ ở tường phải → chìa nằm ngang đầu hướng phải; ổ ở tường trên → chìa dọc đầu hướng lên; …)
- **Di chuyển:** kéo trượt trên lưới. **Chặn nhau** (không đẩy/xô nhau), **không xuyên tường/chìa khác**.
- **Snap:** trong lúc kéo di chuyển mượt (không snap); **thả tay mới snap** vào ô lưới gần nhất hợp lệ.

### 3.2. Ổ khóa (Lock)
- Có **màu** và **số lỗ (capacity) = N** (1, 2, 3, …). Hiển thị N lỗ trên ổ.
- Chỉ nhận chìa **cùng màu**. Mỗi chìa cắm đúng lấp **1 lỗ**.
- **Khi đủ N chìa** cắm vào → **ổ + tất cả chìa đã cắm biến mất**. Chưa đủ thì chìa "dính" vào lỗ và chờ.
- **Bất biến thiết kế:** mỗi màu phải có **đủ số chìa = tổng số lỗ** của các ổ màu đó (đảm bảo giải được).

---

## 4. Cơ chế chìa khóa nâng cao (Mechanics — mở theo tiến trình)

| ID | Tên | Mô tả | Mở ở level |
|----|-----|------|-----------|
| 1 | **Direction Key** | Chìa chỉ trượt theo **1 trục** (ngang HOẶC dọc) theo mũi tên; kéo trục khác không di chuyển. | 6 |
| 2 | **Linked Key** | 2 chìa **khác màu** nối hình chữ L. Cắm mở được 1 màu bất kỳ → phá liên kết, **nổ ra chìa thường màu còn lại**. | 16 |
| 3 | **Frozen Key** | Chìa bị **đóng băng** + số đếm. Mỗi lần **mở 1 ổ bất kỳ** → số -1; về 0 → vỡ băng, kéo bình thường. | 26 |
| 4 | **Multi Key** | Chìa nối nhiều màu theo thứ tự; **chỉ cắm được màu ở đầu**. Cắm đúng → mất đầu, lộ màu kế. | 36 |

---

## 5. Booster

3 trạng thái nút: **Locked** (chưa mở theo tiến trình → bấm bắn noti) · **Usable** (đang có) · **Need-buy**
(đã mở nhưng số lượng = 0 → mở popup mua).

| ID | Booster | Tác dụng | Giá (coin) | Mở ở level |
|----|---------|---------|-----------|-----------|
| 5 | **Freeze Time** | Đóng băng đồng hồ **30s** (frame băng, timer dừng) rồi chạy lại. | 300 | 50 |
| 6 | **Unlock** | Tự **mở 1 ổ** người chơi chọn (ổ bay ra giữa, anim mở). Hint mũi tên xanh ở ổ đủ chìa để mở. | 300 | 60 |
| 7 | **Magnet** | Chọn 1 màu → nam châm **hút hết chìa + ổ cùng màu**. Nếu thiếu chìa: popup cảnh báo (Yes hút hết, ổ thiếu giữ nguyên / No huỷ). | 900 | — (luôn mở, phải mua) |

---

## 6. Hệ thống tiền tệ & mạng (Currency & Life)

- **Bắt đầu:** 5 life (max 5) + 1000 coin.
- **-1 life khi:** thua màn / replay / back về Home từ gameplay.
- **Hồi life:** 1 life / **15 phút** (đếm ngược ở khung Life). Đủ 5 → hiện "MAX", ngừng đếm.
- **+coin:** mỗi màn thắng **+40 coin** (anim coin bay lên currency bar).
- **Tiêu coin:** Pay-to-continue **-900** (+20s), mua booster (300/300/900).
- Lưu qua hệ thống save của dự án (`DataPlayer`/`PlayerDataManager`); thời gian dùng `TimeManager` (không `DateTime.Now`).

---

## 7. Tiến trình & Mở khóa tính năng (Progression)

- Mỗi màn thắng tăng **% tiến trình** tới feature kế. `% mỗi level = 100 / (target_2 − target_1)`.
- Đạt `target_level` → unlock feature + popup "Tính năng mới".
- Bảng mở khóa (CSV cho GD): 1 Direction(6), 2 Linked(16), 3 Frozen(26), 4 Multi(36), 5 Booster Freeze(50), 6 Booster Unlock(60).
- Cơ chế tương ứng **chỉ xuất hiện ở màn đã unlock**.

---

## 8. Màn hình / UI

| Màn | Thành phần chính |
|-----|------------------|
| **Home** | Currency bar (coin), Heart/Life bar (5 tim + countdown hồi), nút Setting, nút **Play**, Tab Bar (Shop / Home / Hard Challenge). |
| **Gameplay HUD** | Text "Level N", **đồng hồ đếm ngược**, nút **Replay**, 3 nút booster (Freeze/Unlock/Magnet) hiển thị đúng trạng thái. |
| **Win** | Popup "Level Complete", currency bar, **thanh tiến trình unlock**, nút Continue (+40 coin, sang màn kế); ==100% → popup feature mới. |
| **Lose** | Popup "Keep Playing": currency bar, Exit, **Play On** (-900 coin, +20s), **Hold to see board** (giữ để ẩn popup xem board); Exit → popup "Out of time" (Play again / Home). |
| **Settings** | On/Off **SFX / BGM / Haptic**; (trong gameplay) nút Home → warning -1 life. Text version "Color Lock Jam ver x.y.z". |
| **Buy Booster** | Popup mua: tên booster, ảnh demo, giá, nút mua (trừ coin, +1 booster). |

---

## 9. Cấu hình màn (Level Config)

- **CSV/asset cho mỗi màn:** Difficulty (Normal/Hard/Very Hard), **Timer (giây)**, Board Size, số Key, số Lock, số màu,
  danh sách màu dùng, và vị trí từng key/lock.
- Đã có **dữ liệu mẫu 50 màn** (timer 60–300s, độ khó tăng dần) trong GDD sheet gốc.
- **Bảng màu (10 màu, CSV id/hex):** Đỏ FF2B18, Vàng FFFB12, Xanh dương 1B81FC, Xanh lá 9AF941, Hồng FF73CE,
  Tím 9C35FF, Cam FE9025, Xanh tía 01F9A2, Nâu BF6046, Xanh lá đậm 37893B.
- **Level Editor (Unity):** menu *Color Lock Jam → Level Editor* — cấu hình grid, timer, danh sách key
  (màu / hướng đầu / độ dài / vị trí) và lock (màu / số lỗ / cạnh tường / vị trí), kèm **Validate** (kiểm biên,
  chồng ô, đủ chìa cho mỗi màu).

---

## 10. Juice / Audio (Phase 2)

- SFX + BGM theo kịch bản; **Vibration/Haptic** theo sự kiện (tôn trọng toggle Settings).
- VFX: match/mở khóa, vỡ băng, nam châm hút, coin bay.
- Animation: UI popup open/close, chìa snap mượt, đầu chìa "chui" vào ổ.

---

## 11. Hiện trạng Implementation (prototype đã chạy)

Code tại `Assets/_Project/Features/ColorLockJam/` (nhánh `color-lock-jam`), compile sạch, verify trong Play mode:

- **Gameplay core:** `Key`, `Lock` (multi-slot + dock theo **head direction**), `BoardController` (lưới + occupancy +
  va chạm `WouldOverlap`), `GameplayController` (timer UniTask, win/lose, freeze, add-time), `KeyDragInput`
  (kéo tự do + chặn không xuyên + snap khi thả + dock theo đầu chìa).
- **Mechanics:** `DirectionKey`, `LinkedKey`, `FrozenKey`, `MultiKey` (logic).
- **Boosters:** `BoosterFreezeTime`, `BoosterUnlock`, `BoosterMagnet` + `BoosterService` (3 trạng thái, mua).
- **Meta:** `CurrencyService` (coin + life hồi 15p), `ProgressionService` (unlock theo target level),
  DataPlayer modules `PlayerWallet`/`PlayerProgression`/`PlayerBooster`.
- **Config:** CSV/Collection Color, Level, FeatureUnlock, BoosterPrice + `LevelData` SO + **Level Editor window**.
- **Scene + HUD placeholder:** `ColorLockJamGameplay.unity` (board tường + ổ trên tường + chìa cube dài 2),
  HUD (level/timer/replay/booster). *(UI Home/Win/Lose/Settings/Buy popup chưa dựng — cần unityMCP + art.)*

### Đã verify trong Unity Play mode
- Board có tường, ổ khảm trên tường, chìa trong board, chìa dài ≥2 (cube ghép).
- Chìa snap-grid, **không đẩy nhau**, **không xuyên tường/chìa khác** khi kéo.
- Ổ N lỗ: chỉ biến mất khi **đủ N chìa**; khi đủ thì xóa cả ổ + chìa.
- **Chỉ đầu chìa vào ổ**, đầu phải **đúng hướng cổng** mới dock.
- Win → +40 coin, +1 level. Booster states đúng theo progression.

---

## 12. Hạng mục còn lại (Backlog)

UI popup (Home/HUD đầy đủ/Win/Lose/Settings/Buy Booster), art 3D (key/lock/ice nhiều hình), juice pass,
wiring level-data thật cho 50 màn, IAP/ads. Chi tiết task: `backlog/planing/` (21 task spec).
