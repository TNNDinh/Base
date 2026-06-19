using UnityEngine;

namespace ColorLockJam
{
    public enum MoveAxis
    {
        Horizontal, // left-right only
        Vertical,   // up-down only
    }

    /// <summary>
    /// Key that may only move along one axis (per its arrow). Diagonal / off-axis drags do nothing.
    /// Unlocks at level 6. Matching against a lock is unchanged from <see cref="Key"/>.
    /// </summary>
    public class DirectionKey : Key
    {
        [SerializeField] private MoveAxis _axis = MoveAxis.Horizontal;

        private const float AXIS_EPSILON = 0.05f;

        public MoveAxis Axis => _axis;

        public void Init(int colorId, MoveAxis axis)
        {
            base.Init(colorId);
            _axis = axis;
        }

        public override bool IsMoveAllowed(Vector3 from, Vector3 to)
        {
            var delta = to - from;
            return _axis == MoveAxis.Horizontal
                ? Mathf.Abs(delta.y) <= AXIS_EPSILON
                : Mathf.Abs(delta.x) <= AXIS_EPSILON;
        }
    }
}
