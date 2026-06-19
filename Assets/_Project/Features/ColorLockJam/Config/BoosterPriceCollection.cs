using System;
using System.Linq;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>Booster prices. Loaded via <c>DataManager.BoosterPrice</c>.</summary>
    [Serializable]
    public class BoosterPriceCollection : ScriptableObject
    {
        public BoosterPriceModel[] dataGroups;

        public BoosterPriceModel[] GetAll() => dataGroups;

        public long GetPrice(int id)
        {
            var model = dataGroups?.FirstOrDefault(x => x.id == id);
            return model?.price ?? 0;
        }
    }
}
