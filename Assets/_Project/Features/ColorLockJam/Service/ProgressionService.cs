using System.Linq;
using TigerForge;

namespace ColorLockJam
{
    /// <summary>
    /// Level progression + feature unlocking. Each completed level advances currentLevel; features unlock
    /// when currentLevel reaches their targetLevel (table in FeatureUnlock CSV).
    /// Progress to the next feature = (currentLevel - prevTarget) / (nextTarget - prevTarget).
    /// </summary>
    public static class ProgressionService
    {
        private static PlayerProgression Progress => DataPlayer.GetModule<PlayerProgression>();
        private static FeatureUnlockCollection Table => DataManager.FeatureUnlock;

        public static int GetCurrentLevel() => Progress.dataBase.currentLevel;

        public static bool IsFeatureUnlocked(int featureId) => Progress.IsFeatureUnlocked(featureId);

        public static bool IsFeatureUnlocked(string feature)
        {
            var model = Table?.GetAll()?.FirstOrDefault(x => x.feature == feature);
            return model != null && Progress.IsFeatureUnlocked(model.id);
        }

        /// <summary>Advance to the next level (call after a win). Unlocks any newly-reached features and emits events.</summary>
        public static void AdvanceLevel()
        {
            Progress.dataBase.currentLevel++;
            CheckUnlocks();
            Progress.Save();
        }

        /// <summary>0..1 progress toward the next not-yet-unlocked feature; returns 1 when all unlocked.</summary>
        public static float GetProgressToNextFeature()
        {
            var sorted = Table?.GetAllSorted();
            if (sorted == null || sorted.Length == 0) return 1f;

            int level = Progress.dataBase.currentLevel;
            int prevTarget = 1;
            foreach (var f in sorted)
            {
                if (Progress.IsFeatureUnlocked(f.id))
                {
                    prevTarget = f.targetLevel;
                    continue;
                }

                int span = f.targetLevel - prevTarget;
                if (span <= 0) return 1f;
                float p = (float)(level - prevTarget) / span;
                return p < 0f ? 0f : (p > 1f ? 1f : p);
            }

            return 1f; // everything unlocked
        }

        /// <summary>The next feature about to unlock, or null if all unlocked.</summary>
        public static FeatureUnlockModel GetNextFeature()
        {
            var sorted = Table?.GetAllSorted();
            if (sorted == null) return null;
            return sorted.FirstOrDefault(f => !Progress.IsFeatureUnlocked(f.id));
        }

        private static void CheckUnlocks()
        {
            var sorted = Table?.GetAllSorted();
            if (sorted == null) return;

            int level = Progress.dataBase.currentLevel;
            foreach (var f in sorted)
            {
                if (Progress.IsFeatureUnlocked(f.id)) continue;
                if (level >= f.targetLevel)
                {
                    Progress.dataBase.unlockedFeatureIds.Add(f.id);
                    EventManager.EmitEvent(EventName.CljFeatureUnlocked);
                }
            }
        }
    }
}
