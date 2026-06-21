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
        [SerializeField] private float _dockRadius = 1.0f;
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

            // Free continuous follow — no grid snapping during the drag.
            var p = PointerWorld() + _grabOffset;
            transform.position = new Vector3(p.x, p.y, transform.position.z);

            // Pushing the head into a matching lock opening docks the key.
            var lockObj = FindNearestLock();
            if (lockObj != null)
            {
                _dragging = false;
                _key.TryInsert(lockObj);
                return;
            }

            if (!Input.GetMouseButton(0)) Release();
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

        private Lock FindNearestLock()
        {
            Lock best = null;
            float bestDist = _dockRadius;
            foreach (var lockObj in _key.Board.Locks)
            {
                if (lockObj == null || lockObj.IsOpen || !lockObj.CanAccept(_key.MatchColorId)) continue;
                float d = Vector3.Distance(transform.position, lockObj.transform.position);
                if (d <= bestDist)
                {
                    bestDist = d;
                    best = lockObj;
                }
            }

            return best;
        }
    }
}
