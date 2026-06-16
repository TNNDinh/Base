using System;
using Assets.Scripts._4.CORE.GameSystems;

[Serializable]
public struct ResourceExchangeModel
{
    public int sourceId;
    public EnumBase.ResourceTypes sourceType;
    public bool isGacha;
    public ResourceExchangeDetailModel[] rewards;
}

[Serializable]
public class ResourceExchangeDetailModel : Resource
{
    public float rate;
    public EnumBase.ItemRarities rarity;
    public bool isEquipment;
}