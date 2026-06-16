using System;
using System.Collections;
using Assets.Scripts._4.CORE.Frameworks;
using UnityEngine;

public class AdsManager : Singleton<AdsManager>
{
    public static AdsManager Instance;
    public IAdvertising advertising;
    public IRemoteConfigAdvertising advertisingRemoteConfig;
    public Vector2 size;
    private bool canLoadBanner = false;
    public float intervalTime;
    public bool canShowInter;

    private bool isTestAds = false;

    private void Awake()
    {
        if (Instance == null)
        {
            canShowInter = true;

            Instance = this;
            DontDestroyOnLoad(this);
            Init();
        }
        else
        {
            Destroy(this);
        }
    }

    public int count;

    private IEnumerator Cooldown()
    {
        while (true)
        {
            count++;
            yield return new WaitForSeconds(1);
            if (count >= intervalTime)
            {
                canShowInter = true;
                count = 0;
            }
        }
    }

    protected void Init()
    {
        // advertising = new MaxAdsvertising();
        advertising = new IronSourceAdvertising();
        advertisingRemoteConfig = advertising as IRemoteConfigAdvertising;
        advertising.InitAds();
        /*advertising.InitEvent();*/
        //AdsPolicyManager.Setup();
    }

    public void SetTestAds(bool isTest)
    {
        isTestAds = isTest;
    }
    
    // public bool CanShowInter()
    // {
    //     return advertising.Can
    // }
    // private async Task ShowInterWheneverReady()
    // {
    //     while (!advertising.IsInterstitialReady())
    //     {
    //         await UniTaskService.DelayFrame(1);
    //     }
    //
    //     ShowInterstitial();
    // }

    #region Reward Ads

    private void IntervalTime()
    {
        advertisingRemoteConfig.CountTimeShowInterstitialAds++;
        if (advertisingRemoteConfig.CountTimeShowInterstitialAds >=
            advertisingRemoteConfig.TimeDelayShowInterstitialAds)
        {
            advertisingRemoteConfig.CanShowInterstitial = true;
        }
    }

    public bool IsVideoRewardReady()
    {
        return advertising.IsReadyVideoAds();
    }

    public void ShowRewardedVideo(string sourceId, Action onFinish = null)
    {
        FirebaseEvent.ad_click.Send(new FirebaseEventConfig()
        {
            sourceId = sourceId
        });
        advertising.ShowRewardVideo(onFinish, source: sourceId);
    }

    public void ShowRewardedVideo(string sourceId, Action onFinish = null, Action onClose = null, Action onFail = null)
    {
        advertising.ShowRewardVideo(onFinish, onClose, onFail, source: sourceId);
    }

    #endregion Reward Ads

    public bool CanShowInter()
    {
        return advertising.CanShowInter() && canShowInter;
    }

    #region Interstitial Ads

    public bool IsInterstitialReady()
    {
        return advertising.IsInterstitialReady();
    }

    public void LoadInterstitial()
    {
        if (!IsInterstitialReady())
        {
            advertising.LoadInterstitial();
        }
    }

    public void ShowInterstitial(Action onFinish = null, Action onClose = null, Action onFail = null,
        string source = null)
    {
#if UNITY_EDITOR
        //GoogleAdMobController.Instance.OnAdInterClosedEvent?.Invoke();
        Debug.Log("Show Inter");
        count = 0;
        canShowInter = false;
        onFinish?.Invoke();
        return;
#endif
        advertising.ShowInterstitial(onFinish, onClose, onFail, source);
    }

    #endregion Interstitial Ads

    #region Banner Ads

    public void LoadBanner()
    {
    }

    public void HideBanner()
    {
        advertising.HideBannerAds();
    }

    #endregion Banner Ads

    #region Mrec

    public void CreateMRec(Vector2 pos)
    {
        advertising.CreateMRec(pos);
    }

    public void ShowMrec()
    {
        advertising.ShowMRec();
    }

    public void HideMrec()
    {
        advertising.HideMRec();
    }

    #endregion Mrec

    private void OnApplicationPause(bool isPaused)
    {
        if (advertising != null)
        {
            advertising.OnApplicationPause(isPaused);
        }
    }
}