namespace ColorLockJam
{
    /// <summary>DataPlayer module for booster inventory. Access via <c>PlayerDataManager.Booster</c>.</summary>
    public class PlayerBooster : DataPlayerBaseGeneric<PlayerBoosterData>
    {
        protected override void SetupDefaultData()
        {
            dataBase.counts = new System.Collections.Generic.Dictionary<int, int>();
        }

        public int GetCount(int boosterId)
        {
            if (dataBase?.counts == null) return 0;
            return dataBase.counts.TryGetValue(boosterId, out var c) ? c : 0;
        }
    }
}
