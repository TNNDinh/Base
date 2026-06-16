using UnityEngine;

namespace BlackFace.Libraries.Modules.Colors
{
    public struct ColorModel
    {
        public ColorEnum Name { get; set; }
        public string ClrHex { get; set; }
        public Color32 Color => ColorSystem.HexToColor(ClrHex);
        //public float r { get; set; }
        //public float g { get; set; }
        //public float b { get; set; }
        //public float a { get; set; }

        //public ColorModel(EnumBase.Colors _clr, string _clrHex, float _r, float _g, float _b, float _a)
        //{
        //    Clr = _clr;
        //    ClrHex = _clrHex;
        //    r = _r;
        //    g = _g;
        //    b = _b;
        //    a = _a;
        //}
    }
}