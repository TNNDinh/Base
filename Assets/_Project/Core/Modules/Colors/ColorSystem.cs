using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BlackFace.Libraries.Modules.Colors
{
    public static class ColorSystem
    {
        public static List<ColorModel> _colorsDefault;
        public static List<ColorModel> ColorsDefault
        {
            get { return _colorsDefault ?? (_colorsDefault = CreateColorsDefault()); }
        }

        /// <summary>
        /// Khởi tạo danh sách màu
        /// </summary>
        public static List<ColorModel> CreateColorsDefault()
        {
            return new List<ColorModel>(148)
        {
            { new ColorModel{ Name=ColorEnum.AliceBlue,ClrHex="F0F8FF"} },
            { new ColorModel{ Name=ColorEnum.AntiqueWhite,ClrHex="FAEBD7"} },
            { new ColorModel{ Name=ColorEnum.Aqua,ClrHex="00FFFF"} },
            { new ColorModel{ Name=ColorEnum.Aquamarine,ClrHex="7FFFD4"} },
            { new ColorModel{ Name=ColorEnum.Azure,ClrHex="F0FFFF"} },
            { new ColorModel{ Name=ColorEnum.Beige,ClrHex="F5F5DC"} },
            { new ColorModel{ Name=ColorEnum.Bisque,ClrHex="FFE4C4"} },
            { new ColorModel{ Name=ColorEnum.Black,ClrHex="000000"} },
            { new ColorModel{ Name=ColorEnum.BlanchedAlmond,ClrHex="FFEBCD"} },
            { new ColorModel{ Name=ColorEnum.Blue,ClrHex="0000FF"} },
            { new ColorModel{ Name=ColorEnum.BlueViolet,ClrHex="8A2BE2"} },
            { new ColorModel{ Name=ColorEnum.Brown,ClrHex="A52A2A"} },
            { new ColorModel{ Name=ColorEnum.BurlyWood,ClrHex="DEB887"} },
            { new ColorModel{ Name=ColorEnum.CadetBlue,ClrHex="5F9EA0"} },
            { new ColorModel{ Name=ColorEnum.Chartreuse,ClrHex="7FFF00"} },
            { new ColorModel{ Name=ColorEnum.Chocolate,ClrHex="D2691E"} },
            { new ColorModel{ Name=ColorEnum.Coral,ClrHex="FF7F50"} },
            { new ColorModel{ Name=ColorEnum.CornflowerBlue,ClrHex="6495ED"} },
            { new ColorModel{ Name=ColorEnum.Cornsilk,ClrHex="FFF8DC"} },
            { new ColorModel{ Name=ColorEnum.Crimson,ClrHex="DC143C"} },
            { new ColorModel{ Name=ColorEnum.Cyan,ClrHex="00FFFF"} },
            { new ColorModel{ Name=ColorEnum.DarkBlue,ClrHex="00008B"} },
            { new ColorModel{ Name=ColorEnum.DarkCyan,ClrHex="008B8B"} },
            { new ColorModel{ Name=ColorEnum.DarkGoldenRod,ClrHex="B8860B"} },
            { new ColorModel{ Name=ColorEnum.DarkGray,ClrHex="A9A9A9"} },
            { new ColorModel{ Name=ColorEnum.DarkGrey,ClrHex="A9A9A9"} },
            { new ColorModel{ Name=ColorEnum.DarkGreen,ClrHex="006400"} },
            { new ColorModel{ Name=ColorEnum.DarkKhaki,ClrHex="BDB76B"} },
            { new ColorModel{ Name=ColorEnum.DarkMagenta,ClrHex="8B008B"} },
            { new ColorModel{ Name=ColorEnum.DarkOliveGreen,ClrHex="556B2F"} },
            { new ColorModel{ Name=ColorEnum.DarkOrange,ClrHex="FF8C00"} },
            { new ColorModel{ Name=ColorEnum.DarkOrchid,ClrHex="9932CC"} },
            { new ColorModel{ Name=ColorEnum.DarkRed,ClrHex="8B0000"} },
            { new ColorModel{ Name=ColorEnum.DarkSalmon,ClrHex="E9967A"} },
            { new ColorModel{ Name=ColorEnum.DarkSeaGreen,ClrHex="8FBC8F"} },
            { new ColorModel{ Name=ColorEnum.DarkSlateBlue,ClrHex="483D8B"} },
            { new ColorModel{ Name=ColorEnum.DarkSlateGray,ClrHex="2F4F4F"} },
            { new ColorModel{ Name=ColorEnum.DarkSlateGrey,ClrHex="2F4F4F"} },
            { new ColorModel{ Name=ColorEnum.DarkTurquoise,ClrHex="00CED1"} },
            { new ColorModel{ Name=ColorEnum.DarkViolet,ClrHex="9400D3"} },
            { new ColorModel{ Name=ColorEnum.DeepPink,ClrHex="FF1493"} },
            { new ColorModel{ Name=ColorEnum.DeepSkyBlue,ClrHex="00BFFF"} },
            { new ColorModel{ Name=ColorEnum.DimGray,ClrHex="696969"} },
            { new ColorModel{ Name=ColorEnum.DimGrey,ClrHex="696969"} },
            { new ColorModel{ Name=ColorEnum.DodgerBlue,ClrHex="1E90FF"} },
            { new ColorModel{ Name=ColorEnum.FireBrick,ClrHex="B22222"} },
            { new ColorModel{ Name=ColorEnum.FloralWhite,ClrHex="FFFAF0"} },
            { new ColorModel{ Name=ColorEnum.ForestGreen,ClrHex="228B22"} },
            { new ColorModel{ Name=ColorEnum.Fuchsia,ClrHex="FF00FF"} },
            { new ColorModel{ Name=ColorEnum.Gainsboro,ClrHex="DCDCDC"} },
            { new ColorModel{ Name=ColorEnum.GhostWhite,ClrHex="F8F8FF"} },
            { new ColorModel{ Name=ColorEnum.Gold,ClrHex="FFD700"} },
            { new ColorModel{ Name=ColorEnum.GoldenRod,ClrHex="DAA520"} },
            { new ColorModel{ Name=ColorEnum.Gray,ClrHex="808080"} },
            { new ColorModel{ Name=ColorEnum.Grey,ClrHex="808080"} },
            { new ColorModel{ Name=ColorEnum.Green,ClrHex="008000"} },
            { new ColorModel{ Name=ColorEnum.GreenYellow,ClrHex="ADFF2F"} },
            { new ColorModel{ Name=ColorEnum.HoneyDew,ClrHex="F0FFF0"} },
            { new ColorModel{ Name=ColorEnum.HotPink,ClrHex="FF69B4"} },
            { new ColorModel{ Name=ColorEnum.IndianRed,ClrHex="CD5C5C"} },
            { new ColorModel{ Name=ColorEnum.Indigo,ClrHex="4B0082"} },
            { new ColorModel{ Name=ColorEnum.Ivory,ClrHex="FFFFF0"} },
            { new ColorModel{ Name=ColorEnum.Khaki,ClrHex="F0E68C"} },
            { new ColorModel{ Name=ColorEnum.Lavender,ClrHex="E6E6FA"} },
            { new ColorModel{ Name=ColorEnum.LavenderBlush,ClrHex="FFF0F5"} },
            { new ColorModel{ Name=ColorEnum.LawnGreen,ClrHex="7CFC00"} },
            { new ColorModel{ Name=ColorEnum.LemonChiffon,ClrHex="FFFACD"} },
            { new ColorModel{ Name=ColorEnum.LightBlue,ClrHex="ADD8E6"} },
            { new ColorModel{ Name=ColorEnum.LightCoral,ClrHex="F08080"} },
            { new ColorModel{ Name=ColorEnum.LightCyan,ClrHex="E0FFFF"} },
            { new ColorModel{ Name=ColorEnum.LightGoldenRodYellow,ClrHex="FAFAD2"} },
            { new ColorModel{ Name=ColorEnum.LightGray,ClrHex="D3D3D3"} },
            { new ColorModel{ Name=ColorEnum.LightGrey,ClrHex="D3D3D3"} },
            { new ColorModel{ Name=ColorEnum.LightGreen,ClrHex="90EE90"} },
            { new ColorModel{ Name=ColorEnum.LightPink,ClrHex="FFB6C1"} },
            { new ColorModel{ Name=ColorEnum.LightSalmon,ClrHex="FFA07A"} },
            { new ColorModel{ Name=ColorEnum.LightSeaGreen,ClrHex="20B2AA"} },
            { new ColorModel{ Name=ColorEnum.LightSkyBlue,ClrHex="87CEFA"} },
            { new ColorModel{ Name=ColorEnum.LightSlateGray,ClrHex="778899"} },
            { new ColorModel{ Name=ColorEnum.LightSlateGrey,ClrHex="778899"} },
            { new ColorModel{ Name=ColorEnum.LightSteelBlue,ClrHex="B0C4DE"} },
            { new ColorModel{ Name=ColorEnum.LightYellow,ClrHex="FFFFE0"} },
            { new ColorModel{ Name=ColorEnum.Lime,ClrHex="00FF00"} },
            { new ColorModel{ Name=ColorEnum.LimeGreen,ClrHex="32CD32"} },
            { new ColorModel{ Name=ColorEnum.Linen,ClrHex="FAF0E6"} },
            { new ColorModel{ Name=ColorEnum.Magenta,ClrHex="FF00FF"} },
            { new ColorModel{ Name=ColorEnum.Maroon,ClrHex="800000"} },
            { new ColorModel{ Name=ColorEnum.MediumAquaMarine,ClrHex="66CDAA"} },
            { new ColorModel{ Name=ColorEnum.MediumBlue,ClrHex="0000CD"} },
            { new ColorModel{ Name=ColorEnum.MediumOrchid,ClrHex="BA55D3"} },
            { new ColorModel{ Name=ColorEnum.MediumPurple,ClrHex="9370DB"} },
            { new ColorModel{ Name=ColorEnum.MediumSeaGreen,ClrHex="3CB371"} },
            { new ColorModel{ Name=ColorEnum.MediumSlateBlue,ClrHex="7B68EE"} },
            { new ColorModel{ Name=ColorEnum.MediumSpringGreen,ClrHex="00FA9A"} },
            { new ColorModel{ Name=ColorEnum.MediumTurquoise,ClrHex="48D1CC"} },
            { new ColorModel{ Name=ColorEnum.MediumVioletRed,ClrHex="C71585"} },
            { new ColorModel{ Name=ColorEnum.MidnightBlue,ClrHex="191970"} },
            { new ColorModel{ Name=ColorEnum.MintCream,ClrHex="F5FFFA"} },
            { new ColorModel{ Name=ColorEnum.MistyRose,ClrHex="FFE4E1"} },
            { new ColorModel{ Name=ColorEnum.Moccasin,ClrHex="FFE4B5"} },
            { new ColorModel{ Name=ColorEnum.NavajoWhite,ClrHex="FFDEAD"} },
            { new ColorModel{ Name=ColorEnum.Navy,ClrHex="000080"} },
            { new ColorModel{ Name=ColorEnum.OldLace,ClrHex="FDF5E6"} },
            { new ColorModel{ Name=ColorEnum.Olive,ClrHex="808000"} },
            { new ColorModel{ Name=ColorEnum.OliveDrab,ClrHex="6B8E23"} },
            { new ColorModel{ Name=ColorEnum.Orange,ClrHex="FFA500"} },
            { new ColorModel{ Name=ColorEnum.OrangeRed,ClrHex="FF4500"} },
            { new ColorModel{ Name=ColorEnum.Orchid,ClrHex="DA70D6"} },
            { new ColorModel{ Name=ColorEnum.PaleGoldenRod,ClrHex="EEE8AA"} },
            { new ColorModel{ Name=ColorEnum.PaleGreen,ClrHex="98FB98"} },
            { new ColorModel{ Name=ColorEnum.PaleTurquoise,ClrHex="AFEEEE"} },
            { new ColorModel{ Name=ColorEnum.PaleVioletRed,ClrHex="DB7093"} },
            { new ColorModel{ Name=ColorEnum.PapayaWhip,ClrHex="FFEFD5"} },
            { new ColorModel{ Name=ColorEnum.PeachPuff,ClrHex="FFDAB9"} },
            { new ColorModel{ Name=ColorEnum.Peru,ClrHex="CD853F"} },
            { new ColorModel{ Name=ColorEnum.Pink,ClrHex="FFC0CB"} },
            { new ColorModel{ Name=ColorEnum.Plum,ClrHex="DDA0DD"} },
            { new ColorModel{ Name=ColorEnum.PowderBlue,ClrHex="B0E0E6"} },
            { new ColorModel{ Name=ColorEnum.Purple,ClrHex="800080"} },
            { new ColorModel{ Name=ColorEnum.RebeccaPurple,ClrHex="663399"} },
            { new ColorModel{ Name=ColorEnum.Red,ClrHex="FF0000"} },
            { new ColorModel{ Name=ColorEnum.RosyBrown,ClrHex="BC8F8F"} },
            { new ColorModel{ Name=ColorEnum.RoyalBlue,ClrHex="4169E1"} },
            { new ColorModel{ Name=ColorEnum.SaddleBrown,ClrHex="8B4513"} },
            { new ColorModel{ Name=ColorEnum.Salmon,ClrHex="FA8072"} },
            { new ColorModel{ Name=ColorEnum.SandyBrown,ClrHex="F4A460"} },
            { new ColorModel{ Name=ColorEnum.SeaGreen,ClrHex="2E8B57"} },
            { new ColorModel{ Name=ColorEnum.SeaShell,ClrHex="FFF5EE"} },
            { new ColorModel{ Name=ColorEnum.Sienna,ClrHex="A0522D"} },
            { new ColorModel{ Name=ColorEnum.Silver,ClrHex="C0C0C0"} },
            { new ColorModel{ Name=ColorEnum.SkyBlue,ClrHex="87CEEB"} },
            { new ColorModel{ Name=ColorEnum.SlateBlue,ClrHex="6A5ACD"} },
            { new ColorModel{ Name=ColorEnum.SlateGray,ClrHex="708090"} },
            { new ColorModel{ Name=ColorEnum.SlateGrey,ClrHex="708090"} },
            { new ColorModel{ Name=ColorEnum.Snow,ClrHex="FFFAFA"} },
            { new ColorModel{ Name=ColorEnum.SpringGreen,ClrHex="00FF7F"} },
            { new ColorModel{ Name=ColorEnum.SteelBlue,ClrHex="4682B4"} },
            { new ColorModel{ Name=ColorEnum.Tan,ClrHex="D2B48C"} },
            { new ColorModel{ Name=ColorEnum.Teal,ClrHex="008080"} },
            { new ColorModel{ Name=ColorEnum.Thistle,ClrHex="D8BFD8"} },
            { new ColorModel{ Name=ColorEnum.Tomato,ClrHex="FF6347"} },
            { new ColorModel{ Name=ColorEnum.Turquoise,ClrHex="40E0D0"} },
            { new ColorModel{ Name=ColorEnum.Violet,ClrHex="EE82EE"} },
            { new ColorModel{ Name=ColorEnum.Wheat,ClrHex="F5DEB3"} },
            { new ColorModel{ Name=ColorEnum.White,ClrHex="FFFFFF"} },
            { new ColorModel{ Name=ColorEnum.WhiteSmoke,ClrHex="F5F5F5"} },
            { new ColorModel{ Name=ColorEnum.Yellow,ClrHex="FFFF00"} },
            { new ColorModel{ Name=ColorEnum.YellowGreen,ClrHex="9ACD32" } },
        };
        } 

        #region Functions
        /// <summary>
        /// Chuyển đổi màu sang hex
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static string ColorToHex(this Color32 color)
        {
            string hex = color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
            return hex;
        }

        /// <summary>
        /// Chuyển đổi hex sang màu
        /// </summary>
        /// <param name="hex"></param>
        /// <returns></returns>
        public static Color HexToColor(this string hex)
        {
            hex = hex.Replace("0x", "");//in case the string is formatted 0xFFFFFF
            hex = hex.Replace("#", "");//in case the string is formatted #FFFFFF
            byte a = 255;//assume fully visible unless specified in hex
            byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
            //Only use alpha if the string has enough characters
            if (hex.Length == 8)
            {
                a = byte.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber);
            }
            return new Color32(r, g, b, a);
        }

        public static Color32 GetColor(this ColorEnum color)
        {
            return ColorsDefault.FirstOrDefault(x => x.Name == color).Color;
        }

        public static Color32 GetColor(this string hex)
        {
            return HexToColor(hex);
        }

        /// <summary>
        /// Áp dụng color vào text
        /// </summary>
        /// <param name="str"></param>
        /// <param name="hex"></param>
        /// <returns></returns>
        public static string SetColor(this string str, string hex)
        {
            hex = hex.Replace("#", "");
            return $"<color=#{hex}>{str}</color>";
        }

        public static string SetColorStr(this string str, string colorStr)
        {
            return $"<color={colorStr}>{str}</color>";
        }

        public static string SetColor(this string str, Color clr)
        {
            return $"<color=#{ColorToHex(clr)}>{str}</color>";
        }

        public static string SetColor(this string str, ColorEnum clr)
        {
            return $"<color=#{ColorsDefault.Find(x => x.Name == clr).ClrHex}>{str}</color>";
        }

        #endregion
    }
}