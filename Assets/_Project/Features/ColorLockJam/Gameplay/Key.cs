using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// A colored key. Dragging it onto a same-colored <see cref="Lock"/> with a free slot DOCKS it into the
    /// lock (it stays attached); the lock removes its docked keys only once every slot is filled. Subclasses
    /// (Direction/Linked/Frozen/Multi) override movement and match behavior.
    /// </summary>
    public class Key : MonoBehaviour
    {
        [SerializeField] protected int _colorId;

        private bool _attached;

        public int ColorId => _colorId;
        public BoardController Board { get; set; }

        public virtual void Init(int colorId)
        {
            _colorId = colorId;
        }

        /// <summary>Color id used when matching against a lock (Multi Key overrides to use its head color).</summary>
        public virtual int MatchColorId => _colorId;

        /// <summary>Whether the player may drag this key (false once docked, or while a Frozen Key is frozen).</summary>
        public virtual bool CanDrag => !_attached;

        public bool IsAttached => _attached;

        /// <summary>Whether a drag from start to a target is a legal move (Direction Key restricts this).</summary>
        public virtual bool IsMoveAllowed(Vector3 from, Vector3 to) => true;

        /// <summary>
        /// Attempt to dock this key into a lock. Returns true if accepted. The key stays attached; the lock
        /// destroys it when all slots are filled.
        /// </summary>
        public virtual bool TryInsert(Lock targetLock)
        {
            if (targetLock == null) return false;
            if (!targetLock.AttachKey(this)) return false;

            EventManager.EmitEvent(EventName.CljKeyMatched);
            Board?.OnKeyAttached(this);
            return true;
        }

        /// <summary>Called by the lock when this key is docked: lock movement/physics so it rests in the slot.</summary>
        public virtual void OnAttached()
        {
            _attached = true;

            var drag = GetComponent<KeyDragInput>();
            if (drag != null) drag.enabled = false;

            var rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.isKinematic = true;
            }

            var col = GetComponent<Collider>();
            if (col != null) col.enabled = false;
        }
    }
}
