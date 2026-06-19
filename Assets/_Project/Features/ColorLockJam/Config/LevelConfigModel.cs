using System;

namespace ColorLockJam
{
    /// <summary>
    /// Per-level configuration. Source of truth = LevelConfig CSV (filled by GD / level editor).
    /// </summary>
    [Serializable]
    public class LevelConfigModel
    {
        public int level;
        public string difficulty;     // Normal / Hard / Very Hard
        public int timerSeconds;      // Level Timer (sec)
        public int boardSize;
        public int keyCount;
        public int lockCount;
        public int colorCount;

        public bool IsHard => string.Equals(difficulty, "Hard", StringComparison.OrdinalIgnoreCase)
                              || string.Equals(difficulty, "Very Hard", StringComparison.OrdinalIgnoreCase);
    }
}
