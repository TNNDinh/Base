using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Grid drag for a <see cref="Key"/>. The key slides cell-by-cell toward the pointer, stopping when a
    /// cell is occupied or out of bounds (keys block but never push each other) and always snaps to the grid.
    /// On release it docks into the nearest same-color <see cref="Lock"/> within range. Needs a Collider on
    /// the key root to receive pointer events (set up by the spawner).
    /// </summary>
    [RequireComponent(typeof(Key))]
    public class KeyDragInput : MonoBehaviour
    {
        [SerializeField] private float _dockRadius = 1.4f;

        private Key _key;
        private Camera _cam;
        private bool _dragging;
        private float _screenZ;
        private Vector2Int _grabOffset;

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
            _grabOffset = PointerCell() - _key.Anchor;
            _dragging = true;
        }

        private void Update()
        {
            if (!_dragging) return;

            var desired = PointerCell() - _grabOffset;
            StepToward(desired);

            if (!Input.GetMouseButton(0)) Release();
        }

        private Vector2Int PointerCell()
        {
            var sp = Input.mousePosition;
            sp.z = _screenZ;
            var w = _cam.ScreenToWorldPoint(sp);
            return _key.Board.WorldToCell(new Vector3(w.x, w.y, 0f));
        }

        /// <summary>Slide one cell at a time toward the target along X then Y, stopping at the first blocked cell.</summary>
        private void StepToward(Vector2Int desired)
        {
            var board = _key.Board;
            int guard = 0;
            if (_key.CanMoveAxis(true))
            {
                while (_key.Anchor.x != desired.x && guard++ < 32)
                {
                    int sx = desired.x > _key.Anchor.x ? 1 : -1;
                    var next = new Vector2Int(_key.Anchor.x + sx, _key.Anchor.y);
                    if (!board.CanPlace(_key, next)) break;
                    _key.PlaceAt(next);
                }
            }
            if (_key.CanMoveAxis(false))
            {
                while (_key.Anchor.y != desired.y && guard++ < 64)
                {
                    int sy = desired.y > _key.Anchor.y ? 1 : -1;
                    var next = new Vector2Int(_key.Anchor.x, _key.Anchor.y + sy);
                    if (!board.CanPlace(_key, next)) break;
                    _key.PlaceAt(next);
                }
            }
        }

        private void Release()
        {
            _dragging = false;

            var target = FindNearestLock();
            if (target != null) _key.TryInsert(target);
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
