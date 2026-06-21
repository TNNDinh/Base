using System.Collections.Generic;
using UnityEngine;

namespace ColorLockJam
{
    public enum WallSide { Top, Bottom, Left, Right }

    /// <summary>One key on the board: color, orientation, length (>=2) and its anchor cell.</summary>
    [System.Serializable]
    public class KeySpec
    {
        public int colorId = 1;
        public HeadDirection head = HeadDirection.Right; // tip direction (implies orientation); must face its lock's wall
        public int length = 2;
        public int anchorX;
        public int anchorY;
    }

    /// <summary>One lock mounted on a wall: color, slot count, which wall and the slot index along it.</summary>
    [System.Serializable]
    public class LockSpec
    {
        public int colorId = 1;
        public int capacity = 1;
        public WallSide side = WallSide.Top;
        public int slot;
    }

    /// <summary>
    /// Authored definition of a Color Lock Jam level. Edited via the Level Editor window and consumed by
    /// the gameplay scene bootstrap (and, later, the runtime board loader).
    /// </summary>
    [CreateAssetMenu(fileName = "CljLevel", menuName = "Color Lock Jam/Level")]
    public class LevelData : ScriptableObject
    {
        public int grid = 5;
        public int timerSeconds = 120;
        public List<KeySpec> keys = new();
        public List<LockSpec> locks = new();
    }
}
