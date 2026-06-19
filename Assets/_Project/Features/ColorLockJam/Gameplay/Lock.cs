using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// A colored lock with N key-slots (capacity 1/2/3). A correctly-colored key fills one slot;
    /// when all slots are filled the lock opens, despawns, and emits CljLockOpened.
    /// </summary>
    public class Lock : MonoBehaviour
    {
        [SerializeField] private int _colorId;
        [SerializeField] private int _capacity = 1;

        private int _filled;
        private bool _isOpen;

        public int ColorId => _colorId;
        public int Capacity => _capacity;
        public int FreeSlots => Mathf.Max(0, _capacity - _filled);
        public bool IsOpen => _isOpen;

        public BoardController Board { get; set; }

        public void Init(int colorId, int capacity)
        {
            _colorId = colorId;
            _capacity = Mathf.Max(1, capacity);
            _filled = 0;
            _isOpen = false;
        }

        /// <summary>True if a key of <paramref name="keyColorId"/> can currently be inserted.</summary>
        public bool CanAccept(int keyColorId) => !_isOpen && keyColorId == _colorId && FreeSlots > 0;

        /// <summary>
        /// Try to insert a key of the given color. Returns true if accepted (slot filled).
        /// Opens the lock when the last slot is filled.
        /// </summary>
        public bool TryAccept(int keyColorId)
        {
            if (!CanAccept(keyColorId)) return false;

            _filled++;
            if (_filled >= _capacity)
            {
                Open();
            }

            return true;
        }

        /// <summary>Open this lock regardless of keys (used by the Unlock booster).</summary>
        public void ForceOpen()
        {
            if (_isOpen) return;
            _filled = _capacity;
            Open();
        }

        private void Open()
        {
            _isOpen = true;
            EventManager.EmitEvent(EventName.CljLockOpened);
            Board?.OnLockOpened(this);
        }
    }
}
