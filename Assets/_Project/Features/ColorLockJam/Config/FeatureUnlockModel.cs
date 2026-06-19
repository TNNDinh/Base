using System;

namespace ColorLockJam
{
    /// <summary>A gameplay feature unlocked at a target level. Source = FeatureUnlock CSV.</summary>
    [Serializable]
    public class FeatureUnlockModel
    {
        public int id;
        public string feature;     // Direction Key, Linked Key, Frozen Key, Multi Key, Booster Freeze, Booster Unlock
        public int targetLevel;
    }
}
