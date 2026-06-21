using System.Collections.Generic;
using System.Linq;
using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Owns the active keys and locks of the current level. Tracks clear state and answers
    /// color/slot queries used by boosters. Prefab spawning from level data is wired in the scene
    /// (see <see cref="LoadLevel"/> — prefab map pending art assets).
    /// </summary>
    public class BoardController : MonoBehaviour
    {
        private readonly List<Key> _keys = new();
        private readonly List<Lock> _locks = new();

        public IReadOnlyList<Key> Keys => _keys;
        public IReadOnlyList<Lock> Locks => _locks;

        /// <summary>Board is cleared when no keys and no unopened locks remain.</summary>
        public bool IsCleared => _keys.Count == 0 && _locks.All(l => l == null || l.IsOpen);

        public void RegisterKey(Key key)
        {
            if (key == null || _keys.Contains(key)) return;
            key.Board = this;
            _keys.Add(key);
        }

        public void RegisterLock(Lock lockObj)
        {
            if (lockObj == null || _locks.Contains(lockObj)) return;
            lockObj.Board = this;
            _locks.Add(lockObj);
        }

        public void OnKeyConsumed(Key key)
        {
            _keys.Remove(key);
            if (key != null) Destroy(key.gameObject);
            EventManager.EmitEvent(EventName.CljBoardChanged);
        }

        /// <summary>
        /// A key was docked into a lock (still alive, attached to it). Remove it from the loose/draggable set;
        /// the lock destroys it when it opens. The board is only cleared once all locks are open.
        /// </summary>
        public void OnKeyAttached(Key key)
        {
            _keys.Remove(key);
            EventManager.EmitEvent(EventName.CljBoardChanged);
        }

        public void OnLockOpened(Lock lockObj)
        {
            _locks.Remove(lockObj);
            if (lockObj != null) Destroy(lockObj.gameObject);
            EventManager.EmitEvent(EventName.CljBoardChanged);
        }

        #region Queries (used by boosters)

        public int CountKeysOfColor(int colorId) => _keys.Count(k => k != null && k.MatchColorId == colorId);

        /// <summary>Total free slots across unopened locks of a color (keys still needed to open them all).</summary>
        public int CountLockSlotsOfColor(int colorId) =>
            _locks.Where(l => l != null && !l.IsOpen && l.ColorId == colorId).Sum(l => l.FreeSlots);

        /// <summary>Locks that currently have enough matching keys on the board to be fully opened.</summary>
        public IEnumerable<Lock> LocksOpenableNow() =>
            _locks.Where(l => l != null && !l.IsOpen && CountKeysOfColor(l.ColorId) >= l.FreeSlots);

        /// <summary>True if there are enough keys of a color to fully open every lock of that color.</summary>
        public bool HasEnoughKeysForColor(int colorId) =>
            CountKeysOfColor(colorId) >= CountLockSlotsOfColor(colorId);

        /// <summary>
        /// Magnet effect: suck away all keys of a color; open as many locks of that color as the available
        /// keys allow (smallest first). Locks that still lack keys are left untouched.
        /// </summary>
        public void ApplyMagnet(int colorId)
        {
            int available = CountKeysOfColor(colorId);

            var colorLocks = _locks
                .Where(l => l != null && !l.IsOpen && l.ColorId == colorId)
                .OrderBy(l => l.FreeSlots)
                .ToList();

            foreach (var lockObj in colorLocks)
            {
                if (available < lockObj.FreeSlots) continue;
                available -= lockObj.FreeSlots;
                lockObj.ForceOpen();
            }

            foreach (var key in _keys.Where(k => k != null && k.MatchColorId == colorId).ToList())
            {
                OnKeyConsumed(key);
            }
        }

        #endregion

        /// <summary>
        /// Spawn the board for a level. Actual prefab instantiation depends on art prefabs + a prefab map,
        /// wired in the scene; this base records intent and is overridden/extended there.
        /// </summary>
        public virtual void LoadLevel(LevelConfigModel level)
        {
            // Prefab spawning pending art assets (task: import-wire-3d-assets) and scene wiring.
        }

        /// <summary>
        /// Spawn a plain key of the given color at a world position and register it (used by Linked Key).
        /// Returns null until a key prefab map is wired in the scene (override there).
        /// </summary>
        public virtual Key SpawnKey(int colorId, Vector3 worldPosition)
        {
            // Prefab instantiation pending art assets + scene wiring.
            return null;
        }
    }
}
