namespace ColorLockJam
{
    /// <summary>DataPlayer module for level progress + unlocked features. Access via <c>PlayerDataManager.Progression</c>.</summary>
    public class PlayerProgression : DataPlayerBaseGeneric<PlayerProgressionData>
    {
        protected override void SetupDefaultData()
        {
            dataBase.currentLevel = 1;
            dataBase.unlockedFeatureIds = new System.Collections.Generic.List<int>();
        }

        public int CurrentLevel => dataBase?.currentLevel ?? 1;

        public bool IsFeatureUnlocked(int featureId) => dataBase != null && dataBase.unlockedFeatureIds.Contains(featureId);
    }
}
