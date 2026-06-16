using System;
using System.Collections.Generic;

[Serializable]
public struct LocalizationModel
{
    public LanguageTypes Language;
    public List<LocalizationContentModel> Contents;
}

[Serializable]
public struct LocalizationContentModel
{
    public string Key;
    public string Content;
}

public enum LanguageTypes
{
    Vietnamese,
    English,
    Chinese,
    Korean,
    Japanese,
    Portuguese,
    German,
    Thailand,
    Italian,
    Spanish,
    Indonesian,
    Russian,
    French,
    Dutch,
    Turkish,
    Polish,
}