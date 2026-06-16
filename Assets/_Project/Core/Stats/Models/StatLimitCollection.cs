using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class StatLimitCollection : ScriptableObject
{
    public StatLimitModel[] dataGroups;

    public IEnumerable<StatLimitModel> GetAll()
    {
        return dataGroups;
    }

    public float GetMinValue(RPGStatType type)
    {
        return dataGroups.FirstOrDefault(x => x.type == type).minValue;
    }

    public float GetMaxValue(RPGStatType type)
    {
        return dataGroups.FirstOrDefault(x => x.type == type).maxValue;
    }
}