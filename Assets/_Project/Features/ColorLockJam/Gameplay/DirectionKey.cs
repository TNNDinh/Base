using UnityEngine;

namespace ColorLockJam
{
    public enum MoveAxis
    {
        Horizontal, // left-right only
        Vertical,   // up-down only
    }

    /// <summary>
    /// Key that may only slide along one grid axis (per its arrow). Unlocks at level 6.
    /// Matching against a lock is unchanged from <see cref="Key"/>.
    /// </summary>
    public class DirectionKey : Key
    {
        [SerializeField] private MoveAxis _axis = MoveAxis.Horizontal;

        public MoveAxis Axis => _axis;

        public void Init(int colorId, MoveAxis axis)
        {
            base.Init(colorId);
            _axis = axis;
        }

        public override bool CanMoveAxis(bool horizontal) =>
            horizontal ? _axis == MoveAxis.Horizontal : _axis == MoveAxis.Vertical;
    }
}
