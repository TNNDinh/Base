using System;
using System.Linq;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>Feature unlock table. Loaded via <c>DataManager.FeatureUnlock</c>.</summary>
    [Serializable]
    public class FeatureUnlockCollection : ScriptableObject
    {
        public FeatureUnlockModel[] dataGroups;

        public FeatureUnlockModel[] GetAll() => dataGroups;

        /// <summary>Ordered by targetLevel ascending.</summary>
        public FeatureUnlockModel[] GetAllSorted() =>
            dataGroups == null ? Array.Empty<FeatureUnlockModel>() : dataGroups.OrderBy(x => x.targetLevel).ToArray();

        public FeatureUnlockModel GetById(int id) => dataGroups?.FirstOrDefault(x => x.id == id);
    }
}
