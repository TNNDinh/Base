using System;
using UnityEngine;

namespace MergeTwo._Project.Core.Localize.Dictionary
{
    // ---------------
//  String => Int
// ---------------
    [Serializable]
    public class StringIntDictionary : MergeTwo._Project.Core.Localize.Dictionary.SerializableDictionary<string, int> {}

// ---------------
//  String => String
// ---------------
    [Serializable]
    public class StringStringDictionary : MergeTwo._Project.Core.Localize.Dictionary.SerializableDictionary<string, string> {}

    [Serializable]
    public class StringSpriteDictionary : MergeTwo._Project.Core.Localize.Dictionary.SerializableDictionary<string, Sprite> {}
}



