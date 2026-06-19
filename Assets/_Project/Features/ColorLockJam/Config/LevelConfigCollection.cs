using System;
using System.Linq;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// All level definitions. Generated from LevelConfig CSV into a Resources .asset,
    /// loaded via <c>DataManager.LevelConfig</c>.
    /// </summary>
    [Serializable]
    public class LevelConfigCollection : ScriptableObject
    {
        public LevelConfigModel[] dataGroups;

        public LevelConfigModel[] GetAll() => dataGroups;

        public LevelConfigModel GetByLevel(int level) => dataGroups?.FirstOrDefault(x => x.level == level);

        public int MaxLevel => dataGroups == null || dataGroups.Length == 0 ? 0 : dataGroups.Max(x => x.level);
    }
}
