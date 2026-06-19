using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Mouse/touch drag input for a <see cref="Key"/> (placeholder/playable wiring). On release it looks for the
    /// nearest <see cref="Lock"/> within <see cref="_snapRadius"/> and attempts to insert; on failure it snaps back.
    /// Requires a Collider on the key for OnMouse events.
    /// </summary>
    [RequireComponent(typeof(Key))]
    public class KeyDragInput : MonoBehaviour
    {
        [SerializeField] private float _snapRadius = 0.9f;

        private Key _key;
        private Camera _cam;
        private Vector3 _startPos;
        private float _screenZ;
        private bool _dragging;

        private void Awake()
        {
            _key = GetComponent<Key>();
            _cam = Camera.main;
        }

        private void OnMouseDown()
        {
            if (_key == null || !_key.CanDrag) return;
            if (_cam == null) _cam = Camera.main;
            _startPos = transform.position;
            _screenZ = _cam.WorldToScreenPoint(transform.position).z;
            _dragging = true;
        }

        private void OnMouseDrag()
        {
            if (!_dragging || _cam == null) return;
            var sp = Input.mousePosition;
            sp.z = _screenZ;
            transform.position = _cam.ScreenToWorldPoint(sp);
        }

        private void OnMouseUp()
        {
            if (!_dragging) return;
            _dragging = false;

            var target = FindNearestLock();
            if (target != null && _key.IsMoveAllowed(_startPos, target.transform.position) && _key.TryInsert(target))
            {
                return; // consumed (key may be destroyed by the board)
            }

            transform.position = _startPos;
        }

        private Lock FindNearestLock()
        {
            Lock best = null;
            float bestDist = _snapRadius;
            foreach (var col in Physics.OverlapSphere(transform.position, _snapRadius))
            {
                var lockObj = col.GetComponentInParent<Lock>();
                if (lockObj == null || lockObj.IsOpen) continue;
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
