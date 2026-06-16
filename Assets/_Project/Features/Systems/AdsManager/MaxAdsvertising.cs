using System;
using System.Collections;
using System.Collections.Generic;
using AppsFlyerSDK;
using MergeTwo;
using Cysharp.Threading.Tasks;
using TigerForge;
using UnityEngine;
using UnityEngine.Purchasing;

public class MaxAdsvertising : IAdvertising, IRemoteConfigAdvertising
{
    private Action finishVideo;
    private Action skipVideo;
    private Action closeVideo;
    private Action failVideo;

    private Action closeInter;
    private Action failInter;

    public string AppKey => MediationConstant.Max.SdkKey;

    public bool IsShowReward { get; set; }
    public bool CanShowInterstitial { get; set; }
    public int CountTimeShowInterstitialAds { get; set; }
    public int TimeDelayShowInterstitialAds { get; set; }
    public bool IsShowInterstitialAds { get; set; }

    public int ShowInterstitialAdsFromLevel { get; set; }

    public bool IsShowBannerAds { get; set; }

    public int ShowBannerAdsFromLevel { get; set; }

    private bool isInit;
    private bool isBannerReady;

    private Vector2 referenceResolution = new Vector2(1080, 2400);
    private float referenceBannerWidth = 1080f;

    public void InitEvent()
    {
#if MEDIATION_MAX

        isBannerReady = false;

        #region Reward Video

        if (isInit)
        {
            return;
        }

        isInit = true;
        // Attach callback
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdLoadFailedEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedAdClickedEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardedAdRevenuePaidEvent;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdHiddenEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnAdRevenuePaidEventReward;

        // Load the first rewarded ad
        LoadRewardAds();

        #endregion

        #region Interstitial

        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailedEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayedEvent;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClickedEvent;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHiddenEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialAdFailedToDisplayEvent;
        MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnAdRevenuePaidEventInterstitial;

        LoadInterstitial();

        #endregion

        #region Banner

        MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnBannerAdLoadedEvent;
        MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnBannerAdLoadFailedEvent;
        MaxSdkCallbacks.Banner.OnAdClickedEvent += OnBannerAdClickedEvent;
        MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnBannerAdRevenuePaidEvent;
        MaxSdkCallbacks.Banner.OnAdExpandedEvent += OnBannerAdExpandedEvent;
        MaxSdkCallbacks.Banner.OnAdCollapsedEvent += OnBannerAdCollapsedEvent;
        MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnAdRevenuePaidEventBanner;

        #endregion

#endif
    }

    public void InitAds()
    {
#if MEDIATION_MAX
        MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) => { InitEvent(); };

        MaxSdk.SetSdkKey(AppKey);
        //MaxSdk.SetUserId("USER_ID");
        MaxSdk.InitializeSdk();
        //MaxSdk.LoadMRec(MediationConstant.Max.MRecStringId);

        MaxSdk.CreateBanner(MediationConstant.Max.BannerStringId, MaxSdkBase.BannerPosition.BottomCenter);

        float currentWidth = Screen.width;
        float referenceWidth = referenceResolution.x;
        float scaleFactor = currentWidth / referenceWidth;

        float adjustedBannerWidth = referenceBannerWidth * scaleFactor;
        adjustedBannerWidth = Mathf.Max(adjustedBannerWidth, 320f);

        MaxSdk.SetBannerWidth(MediationConstant.Max.BannerStringId, adjustedBannerWidth);

        float adaptiveHeight = MaxSdkUtils.GetAdaptiveBannerHeight(adjustedBannerWidth);
        Debug.Log("Adaptive Banner Height: " + adaptiveHeight);
        MaxSdk.SetBannerExtraParameter(MediationConstant.Max.BannerStringId, "adaptive_banner", "false");

        MaxSdk.SetBannerBackgroundColor(MediationConstant.Max.BannerStringId, new Color(1f, 1f, 1f, 0f));

        CanShowInterstitial = true;
#endif
    }

    public bool IsReadyVideoAds()
    {
        if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork ||
            Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
        {
#if MEDIATION_MAX
            return MaxSdk.IsRewardedAdReady(MediationConstant.Max.RewardedStringId);
#endif
        }

        return false;
    }

    public void LoadRewardAds()
    {
#if MEDIATION_MAX
        MaxSdk.LoadRewardedAd(MediationConstant.Max.RewardedStringId);
#endif
    }

    public void ShowRewardVideo(Action onFinish = null, Action onFail = null, string source = null)
    {
        throw new NotImplementedException();
    }

    public void ShowRewardVideo(Action onFinish = null, Action onClose = null, Action onFail = null,
        string source = null)
    {
        //TrackingManager.LogEventWithName(AppsflyerEventName.AF_REWARDED_CALL_SHOW);
        //TrackingManager.Instance.LogEvent(FireBaseEventName.FIREBASE_REWARDED_CALL_SHOW);
#if UNITY_EDITOR
        onFinish?.Invoke();
#else
        finishVideo = onFinish;
        closeVideo = onClose;
        failVideo = onFail;
        IsShowReward = true;
        
#if MEDIATION_MAX
            if (IsReadyVideoAds())
            {
                //TrackingManager.LogEventWithName(AppsflyerEventName.AF_REWARDED_AVAILABLE);
                //TrackingManager.Instance.LogEvent(FireBaseEventName.FIREBASE_REWARDED_AVAILABLE);
                MaxSdk.ShowRewardedAd(MediationConstant.Max.RewardedStringId, source);
            }
            else
            {
                Debug.Log("unity-script: MAX isRewardedVideoAvailable - False");
            }
#endif
#endif
    }

    public bool IsInterstitialReady()
    {
        if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork ||
            Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
        {
#if MEDIATION_MAX
            return MaxSdk.IsInterstitialReady(MediationConstant.Max.InterstitialStringId);
#endif
        }

        return false;
    }

    public void LoadInterstitial()
    {
#if MEDIATION_MAX
        MaxSdk.LoadInterstitial(MediationConstant.Max.InterstitialStringId);
#endif
    }

    public void CreateMRec(Vector2 pos)
    {
        throw new NotImplementedException();
    }

    public void LoadMrec()
    {
        throw new NotImplementedException();
    }

    public void ShowInterstitial(Action onClose = null, Action onFail = null)
    {
#if UNITY_EDITOR
        closeInter?.Invoke();
#else
        closeInter = onClose;
        failInter = onFail;
#endif

        if (PlayerDataManager.Campaign.HighestLevel < ShowInterstitialAdsFromLevel) return;
        if (!IsShowInterstitialAds) return;
        //TrackingManager.LogEventWithName(AppsflyerEventName.AF_INTERS_CALL_SHOW);
        //TrackingManager.Instance.LogEvent(FireBaseEventName.FIREBASE_INTERS_CALL_SHOW);
        if (!CanShowInterstitial) return;
        //TrackingManager.LogEventWithName(AppsflyerEventName.AF_INTERS_PASSED_CAPPING_TIME);
        //TrackingManager.Instance.LogEvent(FireBaseEventName.FIREBASE_INTERS_PASSED_CAPPING_TIME);
        if (IsInterstitialReady())
        {
            //TrackingManager.LogEventWithName(AppsflyerEventName.AF_INTERS_AVAILABLE);
#if MEDIATION_MAX
            MaxSdk.ShowInterstitial(MediationConstant.Max.InterstitialStringId);
#endif
        }
        else
        {
            //Debug.Log("unity-script: IronSource.Agent.isInterstitialReady - False");
            LoadInterstitial();
        }
    }

    public void ShowInterstitial(Action onFinish = null, Action onClose = null, Action onFail = null, string source = null)
    {
        throw new NotImplementedException();
    }

    public void ShowBannerAds()
    {
        Debug.Log("Request Show Banner Ads");
        if (!IsShowBannerAds) return;
        if (PlayerDataManager.Campaign.HighestLevel < ShowBannerAdsFromLevel) return;

#if MEDIATION_MAX
        Debug.Log("Show Banner Ads");
        MaxSdk.ShowBanner(MediationConstant.Max.BannerStringId);
#endif
    }

    public void HideBannerAds()
    {
#if MEDIATION_MAX
        MaxSdk.HideBanner(MediationConstant.Max.BannerStringId);
#endif
    }

    public bool IsBannerReady() => isBannerReady;


    public void ShowMRec()
    {
#if MEDIATION_MAX
        //Debug.Log("Show MRec");
        //MaxSdk.ShowMRec(MediationConstant.Max.MRecStringId);
        //MaxSdk.StartMRecAutoRefresh(MediationConstant.Max.MRecStringId);
#endif
    }

    public void HideMRec()
    {
#if MEDIATION_MAX
        //MaxSdk.HideMRec(MediationConstant.Max.MRecStringId);
#endif
    }

    public void LoadMRec()
    {
#if MEDIATION_MAX
        //MaxSdk.StopMRecAutoRefresh(MediationConstant.Max.MRecStringId);
        //MaxSdk.LoadMRec(MediationConstant.Max.MRecStringId);
#endif
    }

    public void OnApplicationPause(bool isPause)
    {
    }

    public void InitializeMRecAds()
    {
        throw new NotImplementedException();
    }

    public void ToggleMRecVisibility()
    {
        throw new NotImplementedException();
    }

    public bool CanShowInter()
    {
        throw new NotImplementedException();
    }


    private void OnAdRevenuePaidEventReward(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        TrackingAppsflyer(adUnitId, adInfo, "RewardAds");
    }
    private void OnAdRevenuePaidEventInterstitial(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        TrackingAppsflyer(adUnitId, adInfo, "Interstitial");
    }
    private void OnAdRevenuePaidEventBanner(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        TrackingAppsflyer(adUnitId, adInfo, "Banner");
    }

    private void TrackingAppsflyer(string adUnitId, MaxSdk.AdInfo adInfo, string adType)
    {
        double revenue = adInfo.Revenue;

        // Miscellaneous data
        string countryCode = MaxSdk.GetSdkConfiguration().CountryCode; // "US" for the United States, etc - Note: Do not confuse this with currency code which is "USD"
        string networkName = adInfo.NetworkName; // Display name of the network that showed the ad
        string adUnitIdentifier = adInfo.AdUnitIdentifier; // The MAX Ad Unit ID
        string placement = adInfo.Placement; // The placement this ad's postbacks are tied to
        string networkPlacement = adInfo.NetworkPlacement; // The placement ID from the network that showed the ad

        Dictionary<string, string> additionalParams = new Dictionary<string, string>();
        additionalParams.Add(AdRevenueScheme.COUNTRY, countryCode);
        additionalParams.Add(AdRevenueScheme.AD_UNIT, adUnitIdentifier);
        additionalParams.Add(AdRevenueScheme.AD_TYPE, adType);
        additionalParams.Add(AdRevenueScheme.PLACEMENT, placement);
        var logRevenue = new AFAdRevenueData("monetizationNetworkEx", MediationNetwork.ApplovinMax, "USD", revenue);
        AppsFlyer.logAdRevenue(logRevenue, additionalParams);
    }

    #region Listener Event

#if MEDIATION_MAX
    // ------------------------------------------- REWARD ADS ----------------------------------------------------
    private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is ready for you to show. MaxSdk.IsRewardedAdReady(adUnitId) now returns 'true'.

        // Reset retry attempt
    }

    private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Rewarded ad failed to load 
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds).
    }

    private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // TrackingService.Instance.LogEvent(FireBaseEventName.FIREBASE_REWARDED_AD_DISPLAYED);
        //  TrackingManager.LogEventWithName(AppsflyerEventName.AF_REWARDED_AD_DISPLAYED);
        //FirebaseEvent.FIREBASE_REWARDED_AD_DISPLAYED.Send();
        //AppFlyerEvent.AF_REWARDED_AD_DISPLAYED.Send();
    }

    private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo,
        MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad failed to display. AppLovin recommends that you load the next ad.
        failVideo?.Invoke();
        IsShowReward = false;

        LoadRewardAds();
    }

    private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        //FirebaseManager.Instance.LogClickAdsReward();
    }

    private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Rewarded ad is hidden. Pre-load the next ad
        CountTimeShowInterstitialAds = 0;
        CanShowInterstitial = false;
        LoadRewardAds();
    }

    private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo)
    {
        // The rewarded ad displayed and the user should receive the reward.
        // print("Rewarded user: " + reward.Amount + " " + reward.Label);
        finishVideo?.Invoke();
        finishVideo = null;

        //FirebaseEvent.FIREBASE_REWARDED_AD_COMPLETED.Send();
        //AppFlyerEvent.AF_REWARDED_AD_COMPLETED.Send();
        CountTimeShowInterstitialAds = 0;
        CanShowInterstitial = false;
        IsShowReward = false;
    }

    private void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo impressionData)
    {
        // Ad revenue paid. Use this callback to track user revenue.
        //TrackingManager.Instance.LogRevenueMax(adUnitId, adInfo);

        double revenue = impressionData.Revenue;

        AppFlyerEvent.af_ad_complete.Send(new AppflyerEventConfig()
        {
            player_id = SystemInfo.deviceUniqueIdentifier,
            ads_type = "reward_ads",
            ads_network = impressionData.NetworkName,
            ad_location = AdsManager.AdsLocation,
            revenue = revenue.ToString("F20"),
            currency = "USD",
        });
        FirebaseEvent.ad_impression.Send(new FirebaseEventConfig()
        {
            ad_platform = "AppLovin",
            ad_source = impressionData.NetworkName,
            ad_unit_name = impressionData.AdUnitIdentifier,
            ad_format = impressionData.AdFormat,
            //placement = impressionData.Placement,
            placement = AdsManager.AdsLocation,
            value = revenue,
            currency = "USD",
        }).Forget();
    }

    // ------------------------------------------- Interstitial ADS ----------------------------------------------------
    private void OnInterstitialLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is ready for you to show. MaxSdk.IsInterstitialReady(adUnitId) now returns 'true'
        //AppsFlyer.sendEvent(AFInAppEvents.INTER_ADS_API_CALLED, null);
        //FirebaseManager.Instance.LogLoadInterSuccess();
        // Reset retry attempt
        //_interstitialsRetryTime = 0;
    }

    private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        // Interstitial ad failed to load 
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds)

        //_interstitialsRetryTime++;
        // FirebaseManager.Instance.LogLoadInterFail(_interstitialsRetryTime);
        //
        //double retryDelay = Math.Pow(2, Math.Min(6, _interstitialsRetryTime));
        //Invoke(nameof(LoadInterstitial), (float)retryDelay);
    }

    private void OnInterstitialDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        CountTimeShowInterstitialAds = 0;
        CanShowInterstitial = false;
        //TrackingManager.LogEventWithName(AppsflyerEventName.AF_INTERS_DISPLAYED);
        //TrackingManager.Instance.LogEvent(FireBaseEventName.FIREBASE_INTERS_DISPLAYED);
    }

    private void OnInterstitialAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo,
        MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad failed to display. AppLovin recommends that you load the next ad.
        //FirebaseManager.Instance.LogShowInterFail(errorInfo.Message);
        LoadInterstitial();
        failInter?.Invoke();
    }

    private void OnInterstitialClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        //FirebaseManager.Instance.LogClickInter();
    }

    private void OnInterstitialHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is hidden. Pre-load the next ad.
        CountTimeShowInterstitialAds = 0;
        CanShowInterstitial = false;

        LoadInterstitial();
        closeInter?.Invoke();
    }

    // ------------------------------------------- Banner ADS ----------------------------------------------------
    private void OnBannerAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("Loaded Banner");
        EventManager.EmitEvent(nameof(EventName.LoadedBanner));
        isBannerReady = true;
    }

    private void OnBannerAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        Debug.Log("Load Banner Fail: " + errorInfo.Message);
        EventManager.EmitEvent(nameof(EventName.HideBanner));
        isBannerReady = false;
    }

    private void OnBannerAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        EventManager.EmitEvent(nameof(EventName.LoadedBanner));
        isBannerReady = true;
    }

    private void OnBannerAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        EventManager.EmitEvent(nameof(EventName.LoadedBanner));
        isBannerReady = true;
    }

    private void OnBannerAdExpandedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("Load Expended Banner");
        EventManager.EmitEvent(nameof(EventName.LoadedBanner));
        isBannerReady = true;
    }

    private void OnBannerAdCollapsedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("Load Collapsed Banner");
    }

    // ------------------------------------------- MRec ADS ----------------------------------------------------
    public void OnMRecAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("-------------Loaded MRec");
    }

    public void OnMRecAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo error)
    {
        Debug.Log("-------------Loaded Fail MRec");
    }

    public void OnMRecAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
    }

    public void OnMRecAdRevenuePaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
    }

    public void OnMRecAdExpandedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("------------Expand MRec");
    }

    public void OnMRecAdCollapsedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("-------------Collapsed MRec");
    }

#endif

    #endregion
}