using System.Collections.Generic;
using System.Linq;
using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Owns the active keys/locks and the board GRID. Keys occupy cells and move cell-to-cell, blocked by
    /// other keys and the grid bounds (no pushing). Also answers color/slot queries used by boosters.
    /// </summary>
    public class BoardController : MonoBehaviour
    {
        private readonly List<Key> _keys = new();
        private readonly List<Lock> _locks = new();

        public IReadOnlyList<Key> Keys => _keys;
        public IReadOnlyList<Lock> Locks => _locks;

        public bool IsCleared => _keys.Count == 0 && _locks.All(l => l == null || l.IsOpen);

        #region Grid

        private int _cols, _rows;
        private float _cell = 1f;
        private readonly Dictionary<Vector2Int, Key> _occupied = new();

        public int Cols => _cols;
        public int Rows => _rows;
        public float CellSize => _cell;

        public void ConfigureGrid(int cols, int rows, float cell)
        {
            _cols = cols;
            _rows = rows;
            _cell = cell;
            _occupied.Clear();
        }

        public Vector3 CellToWorld(Vector2Int c, float z) =>
            new Vector3((c.x - (_cols - 1) * 0.5f) * _cell, (c.y - (_rows - 1) * 0.5f) * _cell, z);

        public Vector2Int WorldToCell(Vector3 w) => new Vector2Int(
            Mathf.RoundToInt(w.x / _cell + (_cols - 1) * 0.5f),
            Mathf.RoundToInt(w.y / _cell + (_rows - 1) * 0.5f));

        public bool InBounds(Vector2Int c) => c.x >= 0 && c.x < _cols && c.y >= 0 && c.y < _rows;

        public bool CellFree(Vector2Int c, Key self) =>
            InBounds(c) && (!_occupied.TryGetValue(c, out var k) || k == self);

        public bool CanPlace(Key key, Vector2Int anchor) => key.FootprintAt(anchor).All(c => CellFree(c, key));

        public void Occupy(Key key)
        {
            foreach (var c in key.Footprint()) _occupied[c] = key;
        }

        public void Vacate(Key key)
        {
            var toRemove = _occupied.Where(kv => kv.Value == key).Select(kv => kv.Key).ToList();
            foreach (var c in toRemove) _occupied.Remove(c);
        }

        /// <summary>Half-extent of the board (interior) in world units.</summary>
        public float Half => _cols * _cell * 0.5f;

        /// <summary>
        /// True if a key with its centre at <paramref name="center"/> would overlap a wall (board bounds)
        /// or any cell occupied by another key. Used for continuous, no-tunnelling drag collision.
        /// </summary>
        public bool WouldOverlap(Key key, Vector3 center)
        {
            const float skin = 0.98f;
            float hx = (key.Orientation == KeyOrientation.Horizontal ? key.Length : 1) * _cell * 0.5f * skin;
            float hy = (key.Orientation == KeyOrientation.Horizontal ? 1 : key.Length) * _cell * 0.5f * skin;
            float half = Half;

            if (center.x - hx < -half || center.x + hx > half ||
                center.y - hy < -half || center.y + hy > half)
                return true; // hits a wall

            float cellHalf = _cell * 0.5f * skin;
            foreach (var kv in _occupied)
            {
                if (kv.Value == key) continue;
                var cc = CellToWorld(kv.Key, center.z);
                if (Mathf.Abs(center.x - cc.x) < hx + cellHalf && Mathf.Abs(center.y - cc.y) < hy + cellHalf)
                    return true; // overlaps another key
            }

            return false;
        }

        public Vector3 FootprintCenter(Key key, float z) => FootprintCenterAt(key, key.Anchor, z);

        public Vector3 FootprintCenterAt(Key key, Vector2Int anchor, float z)
        {
            Vector3 sum = Vector3.zero;
            int n = 0;
            foreach (var c in key.FootprintAt(anchor)) { sum += CellToWorld(c, z); n++; }
            sum /= Mathf.Max(1, n);
            sum.z = z;
            return sum;
        }

        #endregion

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
            Vacate(key);
            _keys.Remove(key);
            if (key != null) Destroy(key.gameObject);
            EventManager.EmitEvent(EventName.CljBoardChanged);
        }

        /// <summary>A key docked into a lock (still alive, attached). Free its cells + drop from the loose set.</summary>
        public void OnKeyAttached(Key key)
        {
            Vacate(key);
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

        public int CountLockSlotsOfColor(int colorId) =>
            _locks.Where(l => l != null && !l.IsOpen && l.ColorId == colorId).Sum(l => l.FreeSlots);

        public IEnumerable<Lock> LocksOpenableNow() =>
            _locks.Where(l => l != null && !l.IsOpen && CountKeysOfColor(l.ColorId) >= l.FreeSlots);

        public bool HasEnoughKeysForColor(int colorId) =>
            CountKeysOfColor(colorId) >= CountLockSlotsOfColor(colorId);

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

        public virtual void LoadLevel(LevelConfigModel level)
        {
            // Prefab spawning pending art assets + scene wiring.
        }

        public virtual Key SpawnKey(int colorId, Vector3 worldPosition) => null;
    }
}
