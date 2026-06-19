### [HIGH] Currency & Life system (coin + 5 hearts, regen, deduction rules)

**Tier:** M

**Description:**
Hệ thống tiền và mạng. Bắt đầu game: 5 life (max 5) và 1000 coin. Trừ 1 life khi: thua level, replay level, hoặc back về home từ gameplay. Nếu life < 5 → đếm ngược hồi (1 life = 15 phút) và hiển thị countdown ở khung Life. Nếu life = 5 → dừng đếm, hiển thị "MAX". Hoàn thành 1 level → +40 coin. Coin dùng cho Pay-to-continue (-900) và mua booster.

**Context & Constraints:**
- Pattern: `DataPlayer`/`PlayerDataManager.[Module]` cho lưu coin/life + thời điểm hồi; `SetupDefaultData()` đặt mặc định 5 life / 1000 coin. KHÔNG `Save()` trong Update.
- Thời gian hồi dùng `TimeManager`, KHÔNG `DateTime.Now`.
- Bắn `EventName` khi coin/life đổi để UI bar cập nhật.
- Số (5 life, 1000 coin, 15 phút, 40 coin, 900 coin) đưa vào CSV/constants, không rải magic number.

**Related files:**
- `Assets/_Game/2.BUS/Features/Currency/PlayerWallet.cs` — DataPlayer module (coin + life + lastRegenTime)
- `Assets/_Game/2.BUS/Features/Currency/CurrencyService.cs` — add/spend, regen logic
- `Assets/_Project/Features/Systems/PlayerDataManager.cs` — đăng ký module

**Completion criteria:**
- [ ] Mặc định 5 life + 1000 coin cho người chơi mới | Verify: clear save, vào game
- [ ] Thua/Replay/Back home → -1 life | Verify: thực hiện từng case
- [ ] life < 5 → countdown hồi 15p; đủ giờ → +1 life | Verify: chỉnh giờ test
- [ ] life = 5 → hiển thị MAX, không đếm | Verify: full life
- [ ] Win level → +40 coin, anim coin bay lên bar | Verify: clear level
- [ ] Compiles in Unity | Verify: Console
- [ ] [SAVE] Qua DataPlayer, có SetupDefaultData, không Save() trong Update | Verify: review
- [ ] [TIME] TimeManager, không DateTime.Now | Verify: grep
- [ ] [PERSIST-RESTART] Kill app → mở lại → coin/life/regen đúng | Verify: Play/Stop/Play

**Required verification steps after loop stops (manual):**
1. Tài khoản mới = 5 life/1000 coin.
2. Thua → -1 life, countdown hồi chạy; đợi/chỉnh giờ → +1 life.
3. Win → +40 coin.
