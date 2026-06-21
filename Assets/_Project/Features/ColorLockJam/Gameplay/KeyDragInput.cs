using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Drag for a <see cref="Key"/>. While held the key follows the pointer FREELY (no grid snapping) so its
    /// head can be pushed into a matching <see cref="Lock"/> opening on the wall (which docks it). On release
    /// it SNAPS to the nearest free grid anchor (keys never end up overlapping — no pushing).
    /// Needs a Collider on the key root to receive pointer events (set up by the spawner).
    /// </summary>
    [RequireComponent(typeof(Key))]
    public class KeyDragInput : MonoBehaviour
    {
        [SerializeField] private int _snapSearch = 4;

        private Key _key;
        private Camera _cam;
        private bool _dragging;
        private float _screenZ;
        private Vector3 _grabOffset;

        private void Awake()
        {
            _key = GetComponent<Key>();
            _cam = Camera.main;
        }

        private void OnMouseDown()
        {
            if (_key == null || _key.Board == null || !_key.CanDrag) return;
            if (_cam == null) _cam = Camera.main;
            _screenZ = _cam.WorldToScreenPoint(transform.position).z;
            _grabOffset = transform.position - PointerWorld();
            _key.Board.Vacate(_key); // free its cells while dragging so it never blocks itself
            _dragging = true;
        }

        private void Update()
        {
            if (!_dragging) return;

            // Continuous follow with collision: slide toward the pointer but never pass through walls or
            // other keys. No grid snapping during the drag (that happens on release).
            var desired = PointerWorld() + _grabOffset;
            MoveTowardBlocked(new Vector3(desired.x, desired.y, transform.position.z));

            // Pressing the key's HEAD against a matching lock opening on the wall docks the key.
            var lockObj = FindDockLock();
            if (lockObj != null)
            {
                _dragging = false;
                _key.TryInsert(lockObj);
                return;
            }

            if (!Input.GetMouseButton(0)) Release();
        }

        /// <summary>Move toward the target in small steps, resolving X and Y independently so the key slides
        /// along obstacles and never tunnels through a wall or another key.</summary>
        private void MoveTowardBlocked(Vector3 target)
        {
            var board = _key.Board;
            var pos = transform.position;
            float remaining = Vector3.Distance(pos, target);
            int steps = Mathf.Clamp(Mathf.CeilToInt(remaining / 0.1f), 1, 64);

            for (int i = 0; i < steps; i++)
            {
                var next = Vector3.MoveTowards(pos, target, 0.1f);
                var tryX = new Vector3(next.x, pos.y, pos.z);
                if (!board.WouldOverlap(_key, tryX)) pos = tryX;
                var tryY = new Vector3(pos.x, next.y, pos.z);
                if (!board.WouldOverlap(_key, tryY)) pos = tryY;
            }

            transform.position = pos;
        }

        private Vector3 PointerWorld()
        {
            var sp = Input.mousePosition;
            sp.z = _screenZ;
            return _cam.ScreenToWorldPoint(sp);
        }

        private void Release()
        {
            _dragging = false;
            SnapToNearestFreeAnchor();
        }

        /// <summary>Snap to the free grid anchor whose footprint centre is closest to where the key was dropped.</summary>
        private void SnapToNearestFreeAnchor()
        {
            var board = _key.Board;
            float z = transform.position.z;
            var baseCell = board.WorldToCell(transform.position);

            Vector2Int best = _key.Anchor;
            float bestDist = float.MaxValue;
            bool found = false;

            for (int dx = -_snapSearch; dx <= _snapSearch; dx++)
            for (int dy = -_snapSearch; dy <= _snapSearch; dy++)
            {
                var a = new Vector2Int(baseCell.x + dx, baseCell.y + dy);
                if (!board.CanPlace(_key, a)) continue;
                float d = Vector3.Distance(board.FootprintCenterAt(_key, a, z), transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = a;
                    found = true;
                }
            }

            _key.PlaceAt(found ? best : _key.Anchor);
        }

        /// <summary>The lock the key's head is currently pressed into (correct head direction + wall edge), or null.</summary>
        private Lock FindDockLock()
        {
            var board = _key.Board;
            float cell = board.CellSize;
            // World position of the head tip, then the grid cell it is over.
            var headWorld = transform.position + (Vector3)(_key.HeadDir * ((_key.Length - 1) * 0.5f * cell));
            var headCell = board.WorldToCell(headWorld);

            foreach (var lockObj in board.Locks)
            {
                if (lockObj != null && lockObj.AcceptsHead(_key, headCell)) return lockObj;
            }

            return null;
        }
    }
}
