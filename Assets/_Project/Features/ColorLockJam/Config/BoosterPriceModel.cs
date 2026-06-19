using System;

namespace ColorLockJam
{
    /// <summary>Booster price entry. id matches <see cref="BoosterType"/>. Source = BoosterPrice CSV.</summary>
    [Serializable]
    public class BoosterPriceModel
    {
        public int id;
        public string booster;
        public long price;
    }
}
