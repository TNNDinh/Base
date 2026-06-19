using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// A colored key. Dragging it onto a same-colored <see cref="Lock"/> with a free slot consumes the key
    /// and fills the slot. Subclasses (Direction/Linked/Frozen/Multi) override movement and match behavior.
    /// </summary>
    public class Key : MonoBehaviour
    {
        [SerializeField] protected int _colorId;

        public int ColorId => _colorId;
        public BoardController Board { get; set; }

        public virtual void Init(int colorId)
        {
            _colorId = colorId;
        }

        /// <summary>Color id used when matching against a lock (Multi Key overrides to use its head color).</summary>
        public virtual int MatchColorId => _colorId;

        /// <summary>Whether the player is currently allowed to drag this key (Frozen Key overrides to block).</summary>
        public virtual bool CanDrag => true;

        /// <summary>Whether a drag from start to a target world position is a legal move (Direction Key restricts this).</summary>
        public virtual bool IsMoveAllowed(Vector3 from, Vector3 to) => true;

        /// <summary>
        /// Attempt to insert this key into a lock. Returns true if the lock accepted it.
        /// On success the key is consumed via <see cref="OnConsumedByLock"/>.
        /// </summary>
        public virtual bool TryInsert(Lock targetLock)
        {
            if (targetLock == null) return false;
            if (!targetLock.TryAccept(MatchColorId)) return false;

            EventManager.EmitEvent(EventName.CljKeyMatched);
            OnConsumedByLock(targetLock);
            return true;
        }

        /// <summary>Default: the key is removed from the board. Linked/Multi keys override to spawn remainders.</summary>
        protected virtual void OnConsumedByLock(Lock targetLock)
        {
            Board?.OnKeyConsumed(this);
        }
    }
}
