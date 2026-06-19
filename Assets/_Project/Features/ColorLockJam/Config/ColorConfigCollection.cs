using System;
using System.Linq;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// Color palette for keys/locks. Generated from ColorConfig CSV into a Resources .asset,
    /// loaded via <c>DataManager.ColorConfig</c>.
    /// </summary>
    [Serializable]
    public class ColorConfigCollection : ScriptableObject
    {
        public ColorConfigModel[] dataGroups;

        public ColorConfigModel[] GetAll() => dataGroups;

        public ColorConfigModel GetById(int id) => dataGroups?.FirstOrDefault(x => x.id == id);

        public Color GetColor(int id)
        {
            var model = GetById(id);
            return model != null ? model.GetColor() : Color.white;
        }
    }
}
