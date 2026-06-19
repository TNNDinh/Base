using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Two different-colored keys linked in an L shape. Inserting it into a lock that matches EITHER
    /// color consumes that half and spawns a plain key of the remaining color. Unlocks at level 16.
    /// </summary>
    public class LinkedKey : Key
    {
        [SerializeField] private int _colorB;

        public int ColorA => _colorId;
        public int ColorB => _colorB;

        public void Init(int colorA, int colorB)
        {
            base.Init(colorA);
            _colorB = colorB;
        }

        public override bool TryInsert(Lock targetLock)
        {
            if (targetLock == null) return false;

            if (targetLock.TryAccept(_colorId))
            {
                Resolve(_colorB);
                return true;
            }

            if (targetLock.TryAccept(_colorB))
            {
                Resolve(_colorId);
                return true;
            }

            return false;
        }

        private void Resolve(int remainingColor)
        {
            EventManager.EmitEvent(EventName.CljKeyMatched);
            Board?.SpawnKey(remainingColor, transform.position);
            Board?.OnKeyConsumed(this);
        }
    }
}
