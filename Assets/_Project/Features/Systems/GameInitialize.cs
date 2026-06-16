using Assets.Scripts._2.BUS.Systems;
using Assets.Scripts._4.CORE.GameSystems;
using DG.Tweening;
using MergeTwo;
using UnityEngine;

public static class GameInitialize
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void InitBeforeSceneLoad()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        DOTween.SetTweensCapacity(1500, 50);
        Application.runInBackground = true;
    }

    public static void ClearStatic()
    {
        DataManager.Clear();
        GameSystems.ResetRuntimeState();
        TimeManager.ResetRuntimeState();
        DataPlayer.DisposeAllModuleSubscriptions();
        PlayerDataManager.ClearCachedModules();
        PlayerResource.ResetRuntimeState();

        var assetBundleManager = Object.FindObjectOfType<AssetBundleManager>();
        if (assetBundleManager != null)
        {
            assetBundleManager.CancelAllTasks();
            assetBundleManager.ResetData();
        }
    }
}
