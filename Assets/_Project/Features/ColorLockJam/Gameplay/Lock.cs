using System.Collections.Generic;
using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// A colored lock mounted on a wall with N key-slots. A correctly-colored key ATTACHES into a slot and
    /// stays there; only when ALL slots are filled does the lock open and remove itself together with every
    /// attached key. Mechanics that consume a key without leaving an object (Linked/Multi) use <see cref="FillSlot"/>.
    /// </summary>
    public class Lock : MonoBehaviour
    {
        [SerializeField] private int _colorId;
        [SerializeField] private int _capacity = 1;

        private int _filled;
        private bool _isOpen;
        private readonly List<Key> _attached = new();

        public int ColorId => _colorId;
        public int Capacity => _capacity;
        public int FreeSlots => Mathf.Max(0, _capacity - _filled);
        public bool IsOpen => _isOpen;

        public BoardController Board { get; set; }

        private WallSide _side = WallSide.Top;
        private int _slot;

        public WallSide Side => _side;
        public int Slot => _slot;

        public void Init(int colorId, int capacity)
        {
            _colorId = colorId;
            _capacity = Mathf.Max(1, capacity);
            _filled = 0;
            _isOpen = false;
        }

        /// <summary>Which wall the lock sits on and the slot index (cell) along that wall where it starts.</summary>
        public void SetWall(WallSide side, int slot)
        {
            _side = side;
            _slot = slot;
        }

        /// <summary>True if a key of <paramref name="keyColorId"/> can currently be inserted.</summary>
        public bool CanAccept(int keyColorId) => !_isOpen && keyColorId == _colorId && FreeSlots > 0;

        /// <summary>
        /// True if the key may dock now: color/slot ok, the key's HEAD points toward this wall, and the head
        /// cell sits on this wall's edge within the lock's span. Only the head enters the lock.
        /// </summary>
        public bool AcceptsHead(Key key, Vector2Int headCell)
        {
            if (key == null || Board == null || !CanAccept(key.MatchColorId)) return false;

            var required = _side switch
            {
                WallSide.Top => HeadDirection.Up,
                WallSide.Bottom => HeadDirection.Down,
                WallSide.Left => HeadDirection.Left,
                _ => HeadDirection.Right,
            };
            if (key.Head != required) return false;

            int cols = Board.Cols, rows = Board.Rows;
            switch (_side)
            {
                case WallSide.Top:
                    return headCell.y == rows - 1 && headCell.x >= _slot && headCell.x <= _slot + _capacity - 1;
                case WallSide.Bottom:
                    return headCell.y == 0 && headCell.x >= _slot && headCell.x <= _slot + _capacity - 1;
                case WallSide.Left:
                    return headCell.x == 0 && headCell.y >= _slot && headCell.y <= _slot + _capacity - 1;
                default: // Right
                    return headCell.x == cols - 1 && headCell.y >= _slot && headCell.y <= _slot + _capacity - 1;
            }
        }

        /// <summary>
        /// Attach a persistent key into a slot. The key stays docked on the lock until the lock fills and opens.
        /// Returns false if the color/capacity does not allow it.
        /// </summary>
        public bool AttachKey(Key key)
        {
            if (key == null || !CanAccept(key.MatchColorId)) return false;

            DockKey(key, _filled);
            _attached.Add(key);
            _filled++;
            if (_filled >= _capacity) Open();
            return true;
        }

        /// <summary>
        /// Fill one slot without docking a persistent key object (used by mechanics that destroy/transform
        /// the inserted key, e.g. Linked/Multi). Returns false if not acceptable.
        /// </summary>
        public bool FillSlot(int keyColorId)
        {
            if (!CanAccept(keyColorId)) return false;
            _filled++;
            if (_filled >= _capacity) Open();
            return true;
        }

        /// <summary>Open this lock regardless of fill (Unlock booster): also removes any docked keys.</summary>
        public void ForceOpen()
        {
            if (_isOpen) return;
            _filled = _capacity;
            Open();
        }

        private void DockKey(Key key, int slotIndex)
        {
            // Park the key against the lock (slight inward fan per slot) and freeze it.
            key.transform.SetParent(transform, true);
            float offset = (slotIndex - (_capacity - 1) * 0.5f) * 0.28f;
            key.transform.localPosition = new Vector3(offset, 0f, -0.1f);
            key.OnAttached();
        }

        private void Open()
        {
            _isOpen = true;
            EventManager.EmitEvent(EventName.CljLockOpened);

            foreach (var key in _attached)
            {
                if (key != null) Destroy(key.gameObject);
            }
            _attached.Clear();

            Board?.OnLockOpened(this);
        }
    }
}
