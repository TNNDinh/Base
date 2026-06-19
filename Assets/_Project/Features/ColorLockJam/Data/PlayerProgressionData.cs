using System.Collections.Generic;

namespace ColorLockJam
{
    /// <summary>Persisted progression: current level (1-based) and unlocked feature ids.</summary>
    public class PlayerProgressionData : DataBase
    {
        public int currentLevel = 1;
        public List<int> unlockedFeatureIds = new();
    }
}
