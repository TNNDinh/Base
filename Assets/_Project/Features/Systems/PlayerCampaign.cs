using System;
using Assets.Scripts._4.CORE.GameSystems;

[Serializable]
public class PlayerCampaignData
{
    public int Level = 1;
    public int HighestLevel = 1;
}

public class PlayerCampaign : DataPlayerBaseGeneric<PlayerCampaignData>
{
    public int Level => dataBase?.Level ?? 1;
    public int HighestLevel => dataBase?.HighestLevel ?? 1;
}
