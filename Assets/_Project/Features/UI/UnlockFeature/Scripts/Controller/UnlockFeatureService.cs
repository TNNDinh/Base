using Assets._Project.Core.Modules.FirebaseModule;
using Assets.Scripts._4.CORE.GameSystems;
using BlackFace.Libraries.Modules.UIModule;
using MergeTwo;
using Cysharp.Threading.Tasks;
using System.Linq;
using TigerForge;
using UnityEngine;

public static class UnlockFeatureService
{
    public static void Init()
    {
        EventManager.StartListening(nameof(EventName.UnlockFeature), () => ShowUnlockFeature());

        //QueueUnlockFeature();
    }

    //public static void QueueUnlockFeature()
    //{
    //    try
    //    {
    //        foreach (var feature in DataManager.UnlockFeature.dataGroups.Where(x => x.showWhenOpen))
    //            if (IsUnlockFeature(feature.feature))
    //                PlayerDataManager.UnlockFeature.AddQueueFeature(feature.feature);
    //    }
    //    catch
    //    {
    //        // ignored
    //    }
    //}

    public static bool ShowUnlockFeature()
    {
        if (PlayerDataManager.UnlockFeature.dataBase.LevelUnlocked.Contains(PlayerDataManager.Campaign.Level))
        {
            return false;
        }

        var featureInThisLevel = DataManager.UnlockFeature.dataGroups.FirstOrDefault(x => x.unlockValue == PlayerDataManager.Campaign.Level);
        if (featureInThisLevel == null)
        {
            return false;
        }

        PlayerDataManager.UnlockFeature.dataBase.LevelUnlocked.Add(PlayerDataManager.Campaign.Level);
        PlayerDataManager.UnlockFeature.Save();

        //UIManager.Instance.Show(EnumBase.Features.UnlockFeature).Forget();

        return true;
    }

    //private static void ShowUnlockFeature()
    //{
    //    var features = PlayerDataManager.UnlockFeature.GetQueueFeature();
    //    //AnhNT disable -> cho phép đè lên UI khác
    //    //var modalChildCount = UIManager.Instance.GetChildCountGroup(UIManager.UIGroupName.Modal_Container);
    //    if (features.Count > 0)// && modalChildCount == 0)
    //    {
    //        UIManager.Instance.Show(EnumBase.Features.UnlockFeature,
    //            data: features.Select(x => new UnlockFeatureProperty(x)).ToList()).Forget();
    //        PlayerDataManager.UnlockFeature.ClearAllShowed();
    //        features.Clear();
    //        PlayerDataManager.UnlockFeature.Save();
    //    }
    //}

    public static bool IsUnlockFeature(EnumBase.Features feature)
    {
        var featureData = DataManager.UnlockFeature.dataGroups.FirstOrDefault(x => x.feature == feature);
        if (featureData == null)
        {
            return false;
        }

        var unlockValue = featureData?.unlockValue;
        var unlockType = DataManager.UnlockFeature.dataGroups.FirstOrDefault(x => x.feature == feature)?.unlockType;
        switch (unlockType)
        {
            case UnlockFeatureType.LevelAccount:
                return PlayerDataManager.Campaign.Level >= unlockValue;
            case UnlockFeatureType.Level:
                var stageId = PlayerDataManager.Campaign.Level;
                return stageId >= unlockValue;
            default:
                return false;
        }
    }

    public static bool IsUnlocked(EnumBase.Features feature)
    {
        var featureData = DataManager.UnlockFeature.dataGroups.FirstOrDefault(x => x.feature == feature);
        if (featureData == null)
        {
            return false;
        }

        return PlayerDataManager.Campaign.Level >= featureData.unlockValue;
    }

    public static int GetUnlockValue(EnumBase.Features feature)
    {
        return DataManager.UnlockFeature.dataGroups.FirstOrDefault(x => x.feature == feature).unlockValue;
    }

    public static Sprite GetIconFeature(EnumBase.Features feature)
    {
        var key = $"icon_feature_{(int)feature}";
        return ResLoader.Load<Sprite>(PathUtils.PathPrefabIconFeature + key);
    }

    //public static Sprite GetIconFeature(this EnumBase.Features feature)
    //{
    //    return DataManager.UnlockFeatureView.GetConfigByType(feature).icon;
    //}
}