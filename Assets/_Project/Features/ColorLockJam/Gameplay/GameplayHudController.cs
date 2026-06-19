using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ColorLockJam
{
    /// <summary>
    /// In-gameplay HUD: shows current level + countdown timer, a Replay button, and three booster buttons
    /// (Freeze / Unlock / Magnet) whose interactable state reflects <see cref="BoosterService"/>.
    /// Placeholder wiring — booster target-selection (pick lock / pick color) is a follow-up.
    /// </summary>
    public class GameplayHudController : MonoBehaviour
    {
        [SerializeField] private GameplayController _gameplay;
        [SerializeField] private Text _levelText;
        [SerializeField] private Text _timerText;
        [SerializeField] private Button _replayButton;
        [SerializeField] private Button _freezeButton;
        [SerializeField] private Button _unlockButton;
        [SerializeField] private Button _magnetButton;

        private int _lastShownSeconds = -1;
        private int _lastShownLevel = -1;
        private bool _dynamicInit;

        private void Start()
        {
            // Only attach listeners here — service/data reads happen in Update so they run after every
            // object's Start (DataPlayer modules are loaded by the scene bootstrap, order-independent).
            if (_replayButton != null) _replayButton.onClick.AddListener(Replay);
            if (_freezeButton != null) _freezeButton.onClick.AddListener(OnFreeze);
        }

        private void Update()
        {
            if (!_dynamicInit)
            {
                _dynamicInit = true;
                RefreshBoosterButtons();
            }

            int level = ProgressionService.GetCurrentLevel();
            if (level != _lastShownLevel && _levelText != null)
            {
                _lastShownLevel = level;
                _levelText.text = $"Level {level}";
            }

            if (_gameplay == null || _timerText == null) return;
            int s = Mathf.Max(0, _gameplay.RemainingSeconds);
            if (s == _lastShownSeconds) return;
            _lastShownSeconds = s;
            _timerText.text = $"{s / 60:0}:{s % 60:00}";
        }

        private void OnFreeze()
        {
            // Freeze needs no target: consume + pause the timer for the configured duration.
            if (_gameplay == null) return;
            if (!BoosterService.TryConsume(BoosterType.Freeze)) return;
            _gameplay.FreezeFor(CljConstants.FREEZE_DURATION_SECONDS).Forget();
            RefreshBoosterButtons();
        }

        private void RefreshBoosterButtons()
        {
            SetBoosterButton(_freezeButton, BoosterType.Freeze);
            SetBoosterButton(_unlockButton, BoosterType.Unlock);
            SetBoosterButton(_magnetButton, BoosterType.Magnet);
        }

        private static void SetBoosterButton(Button button, BoosterType type)
        {
            if (button == null) return;
            // Locked boosters are non-interactable; usable/need-buy are tappable.
            button.interactable = BoosterService.GetState(type) != BoosterState.Locked;
        }

        private void Replay()
        {
            // Lose a life on replay (per GDD), then reload the level scene.
            CurrencyService.TrySpendLife();
            var scene = SceneManager.GetActiveScene();
            if (scene.buildIndex >= 0) SceneManager.LoadScene(scene.buildIndex);
        }
    }
}
