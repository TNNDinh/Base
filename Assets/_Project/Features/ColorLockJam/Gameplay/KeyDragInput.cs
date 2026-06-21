using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Physics drag for a <see cref="Key"/>. The key is moved by setting its Rigidbody velocity toward the
    /// pointer, so keys collide and SLIDE past each other (sphere colliders) and stay inside the walls.
    /// On release it docks into the nearest same-color <see cref="Lock"/> within range; otherwise it rests.
    /// Requires a Rigidbody + Collider (set up by the spawner).
    /// </summary>
    [RequireComponent(typeof(Key))]
    [RequireComponent(typeof(Rigidbody))]
    public class KeyDragInput : MonoBehaviour
    {
        [SerializeField] private float _snapRadius = 0.9f;
        [SerializeField] private float _followGain = 14f;
        [SerializeField] private float _maxSpeed = 22f;

        private Key _key;
        private Rigidbody _rb;
        private Camera _cam;
        private bool _dragging;
        private float _screenZ;
        private Vector3 _target;

        private void Awake()
        {
            _key = GetComponent<Key>();
            _rb = GetComponent<Rigidbody>();
            _cam = Camera.main;

            _rb.useGravity = false;
            _rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        private void OnMouseDown()
        {
            if (_key == null || !_key.CanDrag) return;
            if (_cam == null) _cam = Camera.main;
            _screenZ = _cam.WorldToScreenPoint(transform.position).z;
            _target = transform.position;
            _dragging = true;
        }

        private void Update()
        {
            if (!_dragging) return;

            var sp = Input.mousePosition;
            sp.z = _screenZ;
            var world = _cam.ScreenToWorldPoint(sp);
            _target = new Vector3(world.x, world.y, transform.position.z);

            if (!Input.GetMouseButton(0)) Release();
        }

        private void FixedUpdate()
        {
            if (!_dragging) return;
            var delta = _target - _rb.position;
            delta.z = 0f;
            var vel = Vector3.ClampMagnitude(delta * _followGain, _maxSpeed);
            _rb.linearVelocity = vel;
        }

        private void Release()
        {
            _dragging = false;
            if (_rb != null) _rb.linearVelocity = Vector3.zero;

            var target = FindNearestLock();
            if (target != null && _key.IsMoveAllowed(transform.position, target.transform.position))
            {
                _key.TryInsert(target);
            }
        }

        private Lock FindNearestLock()
        {
            Lock best = null;
            float bestDist = _snapRadius;
            foreach (var col in Physics.OverlapSphere(transform.position, _snapRadius))
            {
                var lockObj = col.GetComponentInParent<Lock>();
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
