using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts._4.CORE.GameSystems;
using UnityEngine;

[Serializable]
public class ResourceExchangeCollection : ScriptableObject
{
    public ResourceExchangeModel[] dataGroups;

    public ResourceExchangeModel[] GetAll()
    {
        return dataGroups;
    }

    public ResourceExchangeModel GetResourceExchange(int sourceId, EnumBase.ResourceTypes type)
    {
        return dataGroups.FirstOrDefault(x => x.sourceId == sourceId && x.sourceType == type);
    }

    public List<ResourceExchangeDetailModel> GetRewards(int sourceId, EnumBase.ResourceTypes type)
    {
        return dataGroups.FirstOrDefault(x => x.sourceId == sourceId && x.sourceType == type).rewards.ToList();
    }
}