using System;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// One key/lock color entry. Source of truth = ColorConfig CSV (id, name, hex).
    /// </summary>
    [Serializable]
    public class ColorConfigModel
    {
        public int id;
        public string colorName;
        public string hex;

        /// <summary>Parsed Color from <see cref="hex"/> (RRGGBB or RRGGBBAA). Falls back to white.</summary>
        public Color GetColor()
        {
            var raw = string.IsNullOrEmpty(hex) ? "" : hex.TrimStart('#');
            if (ColorUtility.TryParseHtmlString("#" + raw, out var color))
            {
                return color;
            }

            return Color.white;
        }
    }
}
