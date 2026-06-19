using System.Collections.Generic;

namespace ColorLockJam
{
    /// <summary>Persisted booster inventory: booster id -> owned count.</summary>
    public class PlayerBoosterData : DataBase
    {
        public Dictionary<int, int> counts = new();
    }
}
