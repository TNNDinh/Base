using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Drives a single level: countdown timer, win (board cleared) / lose (time out),
    /// pause/resume (Freeze booster) and add-time (Pay to continue). Scene wires the board + HUD.
    /// </summary>
    public class GameplayController : MonoBehaviour
    {
        [SerializeField] private BoardController _board;

        private int _remainingSeconds;
        private bool _paused;
        private bool _ended;
        private CancellationTokenSource _cts;

        public int RemainingSeconds => _remainingSeconds;
        public bool IsRunning => !_ended;

        private void OnEnable()
        {
            // CljBoardChanged fires AFTER a key/lock is removed from the board, so the clear-check sees the
            // final state (KeyMatched/LockOpened fire before removal and would miss the last match).
            EventManager.StartListening(EventName.CljBoardChanged, CheckClear);
        }

        private void OnDisable()
        {
            EventManager.StopListening(EventName.CljBoardChanged, CheckClear);
            CancelTimer();
        }

        /// <summary>Start the current level: load board + run the countdown.</summary>
        public void StartLevel()
        {
            int level = ProgressionService.GetCurrentLevel();
            var config = DataManager.LevelConfig != null ? DataManager.LevelConfig.GetByLevel(level) : null;
            int timer = config != null && config.timerSeconds > 0 ? config.timerSeconds : 60;

            _ended = false;
            _paused = false;
            _remainingSeconds = timer;

            if (_board != null && config != null) _board.LoadLevel(config);

            RunTimer().Forget();
        }

        /// <summary>Start with an explicit timer (used by the LevelData-driven placeholder scene).</summary>
        public void StartLevel(int timerSeconds)
        {
            _ended = false;
            _paused = false;
            _remainingSeconds = timerSeconds > 0 ? timerSeconds : 60;
            RunTimer().Forget();
        }

        public void Pause() => _paused = true;
        public void Resume() => _paused = false;

        /// <summary>Pause for a fixed duration then auto-resume (Freeze Time booster).</summary>
        public async UniTask FreezeFor(int seconds)
        {
            if (_ended) return;
            _paused = true;
            await UniTask.Delay(seconds * 1000, DelayType.UnscaledDeltaTime);
            if (!_ended) _paused = false;
        }

        /// <summary>Add time and resume the level (Pay to continue).</summary>
        public void AddTimeAndContinue(int seconds)
        {
            if (seconds > 0) _remainingSeconds += seconds;
            _ended = false;
            _paused = false;
            RunTimer().Forget();
        }

        private async UniTask RunTimer()
        {
            CancelTimer();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            try
            {
                while (_remainingSeconds > 0 && !_ended)
                {
                    await UniTask.Delay(1000, DelayType.UnscaledDeltaTime, cancellationToken: token);
                    if (_paused) continue;
                    _remainingSeconds--;
                }

                if (!_ended && _remainingSeconds <= 0)
                {
                    Lose();
                }
            }
            catch (OperationCanceledException)
            {
                // timer cancelled (level ended / disabled) — expected.
            }
        }

        private void CheckClear()
        {
            if (_ended || _board == null) return;
            if (_board.IsCleared) Win();
        }

        private void Win()
        {
            _ended = true;
            CancelTimer();
            CurrencyService.RewardLevelClear();
            ProgressionService.AdvanceLevel();
            EventManager.EmitEvent(EventName.CljLevelWin);
        }

        private void Lose()
        {
            _ended = true;
            CancelTimer();
            EventManager.EmitEvent(EventName.CljLevelLose);
        }

        private void CancelTimer()
        {
            if (_cts == null) return;
            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }
    }
}
