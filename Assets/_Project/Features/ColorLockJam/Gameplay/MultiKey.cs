using System.Collections.Generic;
using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// A key joined from several colors in order. Only its HEAD color can enter a lock; doing so removes
    /// the head and reveals the next color. When no colors remain the key is consumed. Unlocks at level 36.
    /// </summary>
    public class MultiKey : Key
    {
        [SerializeField] private List<int> _colors = new();

        public IReadOnlyList<int> Colors => _colors;

        public void Init(IEnumerable<int> colors)
        {
            _colors = new List<int>(colors);
            base.Init(_colors.Count > 0 ? _colors[0] : 0);
        }

        public override int MatchColorId => _colors.Count > 0 ? _colors[0] : -1;

        public override bool TryInsert(Lock targetLock)
        {
            if (targetLock == null || _colors.Count == 0) return false;
            if (!targetLock.TryAccept(_colors[0])) return false;

            EventManager.EmitEvent(EventName.CljKeyMatched);
            _colors.RemoveAt(0);

            if (_colors.Count > 0)
            {
                _colorId = _colors[0];
                OnHeadChanged();
            }
            else
            {
                Board?.OnKeyConsumed(this);
            }

            return true;
        }

        /// <summary>Hook to refresh the head-color visual after a segment is consumed (prefab/juice pass).</summary>
        protected virtual void OnHeadChanged()
        {
        }
    }
}
