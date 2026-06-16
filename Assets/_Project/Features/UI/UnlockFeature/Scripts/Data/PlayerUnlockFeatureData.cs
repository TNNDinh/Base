using System.Collections.Generic;
using Assets.Scripts._4.CORE.GameSystems;

public class PlayerUnlockFeatureData : DataBase
{
    public Dictionary<EnumBase.Features, bool> FeatureDict = new();

    public List<EnumBase.Features> ListFeatureQueue = new();

    public List<int> LevelUnlocked = new();
}