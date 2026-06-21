using System.Collections.Generic;
using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    public enum KeyOrientation { Horizontal, Vertical }

    /// <summary>Which end of the key is the head (the tip that enters a lock). Implies the orientation.</summary>
    public enum HeadDirection { Up, Down, Left, Right }

    /// <summary>
    /// A colored key occupying a line of grid cells (length >= 2). It moves by snapping cell-to-cell on the
    /// board grid and is blocked by other keys/walls (no pushing). Dragging it onto a same-colored
    /// <see cref="Lock"/> docks it into a slot; the lock removes its docked keys only when every slot is full.
    /// </summary>
    public class Key : MonoBehaviour
    {
        [SerializeField] protected int _colorId;

        private bool _attached;

        public int ColorId => _colorId;
        public BoardController Board { get; set; }

        public KeyOrientation Orientation { get; private set; } = KeyOrientation.Horizontal;
        public HeadDirection Head { get; private set; } = HeadDirection.Right;
        public int Length { get; private set; } = 2;
        public Vector2Int Anchor { get; private set; }

        public virtual void Init(int colorId) => _colorId = colorId;

        /// <summary>Set the grid placement from a head direction (which derives the orientation), length and anchor.</summary>
        public void InitGrid(HeadDirection head, int length, Vector2Int anchor)
        {
            Head = head;
            Orientation = head is HeadDirection.Left or HeadDirection.Right
                ? KeyOrientation.Horizontal
                : KeyOrientation.Vertical;
            Length = Mathf.Max(2, length);
            Anchor = anchor;
        }

        /// <summary>The head (tip) cell when anchored at <paramref name="a"/> — the end that enters a lock.</summary>
        public Vector2Int HeadCellAt(Vector2Int a)
        {
            return Head switch
            {
                HeadDirection.Up => new Vector2Int(a.x, a.y + Length - 1),
                HeadDirection.Right => new Vector2Int(a.x + Length - 1, a.y),
                _ => a, // Down / Left -> anchor is the head end
            };
        }

        public Vector2Int HeadCell() => HeadCellAt(Anchor);

        /// <summary>Unit world offset pointing from the key centre toward its head.</summary>
        public Vector2 HeadDir => Head switch
        {
            HeadDirection.Up => Vector2.up,
            HeadDirection.Down => Vector2.down,
            HeadDirection.Left => Vector2.left,
            _ => Vector2.right,
        };

        public virtual int MatchColorId => _colorId;
        public virtual bool CanDrag => !_attached;
        public bool IsAttached => _attached;

        /// <summary>Whether this key may step along the given grid axis (Direction Key restricts to one).</summary>
        public virtual bool CanMoveAxis(bool horizontal) => true;

        /// <summary>Cells this key would occupy if anchored at <paramref name="a"/>.</summary>
        public IEnumerable<Vector2Int> FootprintAt(Vector2Int a)
        {
            for (int i = 0; i < Length; i++)
                yield return Orientation == KeyOrientation.Horizontal
                    ? new Vector2Int(a.x + i, a.y)
                    : new Vector2Int(a.x, a.y + i);
        }

        public IEnumerable<Vector2Int> Footprint() => FootprintAt(Anchor);

        /// <summary>Move the key to a grid anchor: update occupancy and snap the transform to the footprint centre.</summary>
        public void PlaceAt(Vector2Int anchor)
        {
            Board?.Vacate(this);
            Anchor = anchor;
            if (Board != null)
            {
                Board.Occupy(this);
                transform.position = Board.FootprintCenter(this, transform.position.z);
            }
        }

        /// <summary>Dock into a lock (color must match + free slot). The key stays attached until the lock fills.</summary>
        public virtual bool TryInsert(Lock targetLock)
        {
            if (targetLock == null) return false;
            if (!targetLock.AttachKey(this)) return false;

            EventManager.EmitEvent(EventName.CljKeyMatched);
            Board?.OnKeyAttached(this);
            return true;
        }

        /// <summary>Called by the lock when docked: stop input so the key rests in the slot.</summary>
        public virtual void OnAttached()
        {
            _attached = true;
            var drag = GetComponent<KeyDragInput>();
            if (drag != null) drag.enabled = false;
        }
    }
}
