using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Freeze Time booster: pauses the level timer for <see cref="CljConstants.FREEZE_DURATION_SECONDS"/>.
    /// Consumes one booster on use. Unlocks at level 50; price 300 (BoosterPrice CSV).
    /// </summary>
    public class BoosterFreezeTime : MonoBehaviour
    {
        [SerializeField] private GameplayController _gameplay;

        /// <summary>Returns false if no booster is owned (caller should open Buy Booster popup).</summary>
        public bool TryActivate()
        {
            if (_gameplay == null) return false;
            if (!BoosterService.TryConsume(BoosterType.Freeze)) return false;

            _gameplay.FreezeFor(CljConstants.FREEZE_DURATION_SECONDS).Forget();
            return true;
        }
    }
}
