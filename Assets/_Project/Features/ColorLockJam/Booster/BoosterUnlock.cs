using System.Collections.Generic;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Unlock booster: the player picks one lock and it opens automatically. Locks that currently have
    /// enough matching keys on the board are hinted (green arrow). Unlocks at level 60; price 300.
    /// </summary>
    public class BoosterUnlock : MonoBehaviour
    {
        [SerializeField] private BoardController _board;

        /// <summary>Locks that can be opened by available keys right now (for arrow hints).</summary>
        public IEnumerable<Lock> GetHintLocks()
        {
            return _board != null ? _board.LocksOpenableNow() : new List<Lock>();
        }

        /// <summary>
        /// Activate on the chosen lock. Consumes one booster only if a valid lock is provided.
        /// Returns false if no booster is owned (caller should open Buy Booster popup).
        /// </summary>
        public bool TryActivate(Lock chosen)
        {
            if (chosen == null || chosen.IsOpen) return false;
            if (!BoosterService.TryConsume(BoosterType.Unlock)) return false;

            chosen.ForceOpen();
            return true;
        }
    }
}
