using System.Collections.Generic;
using Assets.Scripts._4.CORE.GameSystems;

public class PlayerUnlockFeature : DataPlayerBaseGeneric<PlayerUnlockFeatureData>
{
    public bool IsShowedUnlockFeature(EnumBase.Features feature)
    {
        if (dataBase.FeatureDict.ContainsKey(feature)) return dataBase.FeatureDict[feature];

        return false;
    }

    public void AddFeatureShowed(EnumBase.Features feature)
    {
        if (dataBase.FeatureDict.ContainsKey(feature))
        {
            if (dataBase.ListFeatureQueue.Contains(feature))
            {
                dataBase.ListFeatureQueue.Remove(feature);
                Save();
            }

            return;
        }

        dataBase.FeatureDict.Add(feature, true);
        if (dataBase.ListFeatureQueue.Contains(feature)) dataBase.ListFeatureQueue.Remove(feature);

        Save();
    }

    public void ClearAllShowed()
    {
        dataBase.ListFeatureQueue.ForEach(x => dataBase.FeatureDict.TryAdd(x, true));
        dataBase.ListFeatureQueue.Clear();
    }

    public void AddQueueFeature(EnumBase.Features feature, bool isForce = false)
    {
        if (IsShowedUnlockFeature(feature)) return;
        if (dataBase.ListFeatureQueue.Contains(feature) && !isForce) return;
        dataBase.ListFeatureQueue.Add(feature);

        Save();
    }

    public List<EnumBase.Features> GetQueueFeature()
    {
        return dataBase.ListFeatureQueue;
    }
}