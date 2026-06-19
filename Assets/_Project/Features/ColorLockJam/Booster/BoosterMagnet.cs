using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Magnet booster: the player picks a color; the magnet sucks all keys + same-color locks off the board.
    /// If there aren't enough keys to fill every lock of that color, the caller should show a confirm popup
    /// and re-call with <c>force = true</c> (locks short of keys are left in place). Price 900.
    /// </summary>
    public class BoosterMagnet : MonoBehaviour
    {
        [SerializeField] private BoardController _board;

        /// <summary>True when the chosen color has enough keys to open all its locks (no popup needed).</summary>
        public bool HasEnoughKeys(int colorId) => _board != null && _board.HasEnoughKeysForColor(colorId);

        /// <summary>
        /// Activate for a color. When not enough keys and <paramref name="force"/> is false, does nothing and
        /// returns false WITHOUT consuming (caller shows the confirm popup). Returns false too if no booster owned.
        /// </summary>
        public bool TryActivate(int colorId, bool force)
        {
            if (_board == null) return false;
            if (!force && !_board.HasEnoughKeysForColor(colorId)) return false;
            if (!BoosterService.TryConsume(BoosterType.Magnet)) return false;

            _board.ApplyMagnet(colorId);
            return true;
        }
    }
}
