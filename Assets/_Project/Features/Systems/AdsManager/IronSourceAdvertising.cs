// using AppsFlyerSDK;
using AppsFlyerSDK;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using Assets.Scripts._2.BUS.Systems;
using TigerForge;
using Unity.Services.LevelPlay;
using UnityEngine;

public class IronSourceAdvertising : IAdvertising, IRemoteConfigAdvertising
{
    public string AppKey => MediationConstant.IronSource.GetSdkKey();
    public string RewardedVideoAdUnitId => MediationConstant.IronSource.GetRewardedVideoAdUnitId();

    private bool isInited;
    private LevelPlayRewardedAd rewardedVideoAd;

    // Retry configuration
    private const int MAX_RETRY_ATTEMPTS = 10;

    private const float RETRY_RESET_DELAY_SECONDS = 10f;
    private int rewardedAdRetryAttempt = 0;
    private bool isWaitingForRetryReset = false;
    private CancellationTokenSource retryResetCts;

    public bool IsShowReward { get; set; }
    public bool CanShowInterstitial { get; set; }
    public int CountTimeShowInterstitialAds { get; set; }
    public int TimeDelayShowInterstitialAds { get; set; }
    public bool IsShowInterstitialAds { get; set; }
    
    public int ShowInterstitialAdsFromLevel { get; set; }
    public bool IsShowBannerAds { get; set; }
    public int ShowBannerAdsFromLevel { get; set; }

    public enum AdsType
    {
        interstitial = 0,
        reward_ads = 1,
        banner
    }

    private const string TEST_SUITE_PREF_KEY = "LevelPlay_TestSuite_Enabled";

    public void InitAds()
    {
        Debug.Log("[LevelPlaySample] LevelPlay.ValidateIntegration");
        LevelPlay.ValidateIntegration();

        Debug.Log($"[LevelPlaySample] Unity version {LevelPlay.UnityVersion}");

        // Chỉ enable Test Suite nếu đã được bật thủ công (qua PlayerPrefs)
        if (IsTestSuiteEnabled())
        {
            LevelPlay.SetMetaData("is_test_suite", "enable");
            Debug.Log("[LevelPlaySample] Test Suite ENABLED");
        }

        Debug.Log("[LevelPlaySample] Register initialization callbacks");
        LevelPlay.OnInitSuccess += SdkInitializationCompletedEvent;
        LevelPlay.OnInitFailed += SdkInitializationFailedEvent;

        // SDK init
        Debug.Log("[LevelPlaySample] LevelPlay SDK initialization");
        LevelPlay.Init(AppKey);
    }

    #region iron source ads event

    private Action fail;
    private Action callback;
    private Action close;
    private string source;
    private string adsType;

    private void SdkInitializationCompletedEvent(LevelPlayConfiguration config)
    {
        Debug.Log($"[LevelPlaySample] Received SdkInitializationCompletedEvent with Config: {config}");
        InitEvent();
    }

    private void SdkInitializationFailedEvent(LevelPlayInitError error)
    {
        Debug.Log($"[LevelPlaySample] Received SdkInitializationFailedEvent with Error: {error}");
    }

    public void InitEvent()
    {
        if (isInited)
        {
            return;
        }

        isInited = true;

        LevelPlay.OnImpressionDataReady += ImpressionDataReadyEvent;

        #region Reward Video

        rewardedVideoAd = new LevelPlayRewardedAd(RewardedVideoAdUnitId);

        // Attach callback

        rewardedVideoAd.OnAdLoaded += RewardedVideoOnLoadedEvent;
        rewardedVideoAd.OnAdLoadFailed += RewardedVideoOnAdLoadFailedEvent;
        rewardedVideoAd.OnAdDisplayed += RewardedVideoOnAdDisplayedEvent;
        rewardedVideoAd.OnAdDisplayFailed += RewardedVideoOnAdDisplayedFailedEvent;
        rewardedVideoAd.OnAdRewarded += RewardedVideoOnAdRewardedEvent;
        rewardedVideoAd.OnAdClicked += RewardedVideoOnAdClickedEvent;
        rewardedVideoAd.OnAdClosed += RewardedVideoOnAdClosedEvent;
        rewardedVideoAd.OnAdInfoChanged += RewardedVideoOnAdInfoChangedEvent;

        // Load the first reward_adsed ad
        LoadRewardAds();

        #endregion Reward Video
    }

    private void ImpressionDataReadyEvent(LevelPlayImpressionData impressionData)
    {
        Debug.Log($"[LevelPlaySample] Received ImpressionDataReadyEvent ToString(): {impressionData}");
        Debug.Log($"[LevelPlaySample] Received ImpressionDataReadyEvent allData: {impressionData.AllData}");

        double revenue = impressionData.Revenue ?? 0;

        AppFlyerEvent.af_ad_impression.Send(new AppflyerEventConfig()
        {
            player_id = SystemInfo.deviceUniqueIdentifier,
            ads_type = AdsType.reward_ads.ToString(),
            ads_network = impressionData.AdNetwork,
            ad_location = source,
            revenue = revenue.ToString("F20"),
            currency = "USD",
        });

        // Dictionary<string, string> additionalParams = new Dictionary<string, string>();
        // additionalParams.Add(AFAdRevenueEvent.COUNTRY, "US");
        // additionalParams.Add(AFAdRevenueEvent.AD_UNIT, impressionData.MediationAdUnitName);
        // additionalParams.Add(AFAdRevenueEvent.AD_TYPE, AdsType.reward_ads.ToString());
        // additionalParams.Add(AFAdRevenueEvent.PLACEMENT, impressionData.Placement);
        // AppsFlyerAdRevenue.logAdRevenue(impressionData.AdNetwork,
        //     AppsFlyerAdRevenueMediationNetworkType.AppsFlyerAdRevenueMediationNetworkTypeIronSource,
        //     revenue,
        //     "USD",
        //     additionalParams);

        FirebaseEvent.ad_impression.Send(new FirebaseEventConfig()
        {
            ad_platform = "IronSource",
            ad_source = impressionData.AdNetwork,
            ad_unit_name = impressionData.MediationAdUnitName,
            ad_format = impressionData.AdFormat,
            placement = impressionData.Placement,
            value = revenue,
            currency = "USD",
        });
    }

    private void RewardedVideoOnLoadedEvent(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"[LevelPlaySample] Received RewardedVideoOnLoadedEvent With AdInfo: {adInfo}");
        ResetRetryCount();
    }

    private void RewardedVideoOnAdLoadFailedEvent(LevelPlayAdError error)
    {
        Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdLoadFailedEvent With Error: {error}");

        // Nếu đang chờ delay thì không làm gì
        if (isWaitingForRetryReset)
        {
            Debug.Log("[LevelPlaySample] Already waiting for retry reset, ignoring load failure");
            return;
        }

        if (rewardedAdRetryAttempt < MAX_RETRY_ATTEMPTS)
        {
            rewardedAdRetryAttempt++;
            Debug.Log($"[LevelPlaySample] Retrying to load rewarded ad (attempt {rewardedAdRetryAttempt}/{MAX_RETRY_ATTEMPTS})");
            LoadRewardAds();
        }
        else
        {
            Debug.LogWarning($"[LevelPlaySample] Max retry attempts ({MAX_RETRY_ATTEMPTS}) reached. Will auto-reset after {RETRY_RESET_DELAY_SECONDS}s");
            ScheduleRetryReset();
        }
    }

    /// <summary>
    /// Reset retry count and cancel any pending reset
    /// </summary>
    private void ResetRetryCount()
    {
        rewardedAdRetryAttempt = 0;
        isWaitingForRetryReset = false;
        CancelRetryReset();
    }

    /// <summary>
    /// Cancel pending retry reset
    /// </summary>
    private void CancelRetryReset()
    {
        if (retryResetCts != null)
        {
            retryResetCts.Cancel();
            retryResetCts.Dispose();
            retryResetCts = null;
        }
    }

    /// <summary>
    /// Schedule auto-reset retry count after delay
    /// </summary>
    private void ScheduleRetryReset()
    {
        // Nếu đã đang chờ rồi thì không lên lịch lại
        if (isWaitingForRetryReset)
        {
            Debug.Log("[LevelPlaySample] Already waiting for retry reset, skip scheduling");
            return;
        }

        isWaitingForRetryReset = true;
        CancelRetryReset();
        retryResetCts = new CancellationTokenSource();
        DelayedRetryResetAsync(retryResetCts.Token).Forget();
    }

    private async UniTaskVoid DelayedRetryResetAsync(CancellationToken cancellationToken)
    {
        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(RETRY_RESET_DELAY_SECONDS), cancellationToken: cancellationToken);

            Debug.Log($"[LevelPlaySample] Auto-resetting retry count after {RETRY_RESET_DELAY_SECONDS}s delay");
            ResetRetryCount();
            LoadRewardAds();
        }
        catch (OperationCanceledException)
        {
            Debug.Log("[LevelPlaySample] Retry reset was cancelled (user action or load success)");
            // isWaitingForRetryReset sẽ được set = false trong ResetRetryCount()
        }
    }

    private void RewardedVideoOnAdDisplayedEvent(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdDisplayedEvent With AdInfo: {adInfo}");
        AppsFlyerEventAdsDisplayed();
    }

    private void RewardedVideoOnAdDisplayedFailedEvent(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdDisplayedFailedEvent With AdInfo: {adInfo} and Error: {error}");
        LoadRewardAds();
    }

    private void RewardedVideoOnAdRewardedEvent(LevelPlayAdInfo adInfo, LevelPlayReward reward)
    {
        Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdRewardedEvent With AdInfo: {adInfo} and Reward: {reward}");

        FirebaseEvent.ad_reward.Send();
        callback?.Invoke();

        CountTimeShowInterstitialAds = 0;
        CanShowInterstitial = false;
        IsShowReward = false;

        
        FirebaseEvent.ads_reward.Send(new FirebaseEventConfig()
        {
            sourceId = source
        });
        
        double revenue = adInfo.Revenue ?? 0;
        FirebaseEvent.ad_loaded.Send(new FirebaseEventConfig()
        {
            ad_platform = "IronSource",
            ad_source = adInfo.AdNetwork,
            ad_unit_name = adInfo.AdUnitName,
            ad_format = adInfo.AdFormat,
            placement = adInfo.PlacementName,
            value = revenue,
            currency = "USD",
        });

        AppFlyerEvent.af_ad_complete.Send(new AppflyerEventConfig()
        {
            player_id = SystemInfo.deviceUniqueIdentifier,
            ads_type = AdsType.reward_ads.ToString(),
            ads_network = adInfo.AdNetwork,
            ad_location = source,
            revenue = revenue.ToString("F20"),
            currency = "USD",
        });
    }

    private void RewardedVideoOnAdClickedEvent(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdClickedEvent With AdInfo: {adInfo}");

        // Log event lên Facebook SDK nếu quảng cáo từ Facebook Audience Network
    }

    private void RewardedVideoOnAdClosedEvent(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdClosedEvent With AdInfo: {adInfo}");
        close?.Invoke();
        IsShowReward = false;
        LoadRewardAds();
    }

    private void RewardedVideoOnAdInfoChangedEvent(LevelPlayAdInfo adInfo)
    {
        Debug.Log($"[LevelPlaySample] Received RewardedVideoOnAdInfoChangedEvent With AdInfo {adInfo}");
    }

    #endregion iron source ads event

    #region AppsFlyer Events

    private void AppsFlyerEventAdsEligible()
    {
        try
        {
        }
        catch (Exception e)
        {
        }
    }

    private void AppsFlyerEventAdsCalled()
    {
        try
        {
        }
        catch (Exception e)
        {
        }
    }

    private void AppsFlyerEventAdsDisplayed()
    {
        try
        {
        }
        catch (Exception e)
        {
        }
    }

    #endregion AppsFlyer Events

    public bool IsReadyVideoAds()
    {
        if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork ||
            Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
        {
            return rewardedVideoAd != null && rewardedVideoAd.IsAdReady();
        }

        return false;
    }

    public void LoadRewardAds()
    {
        rewardedVideoAd?.LoadAd();
    }

    public void ShowRewardVideo(Action onFinish = null, Action onClose = null, Action onFail = null, string source = null)
    {
        FirebaseEvent.ad_click.Send();
        adsType = AdsType.reward_ads.ToString();
        this.source = source;

        // Reset retry count when user wants to watch ads
        ResetRetryCount();

        this.fail = onFail;
        callback = onFinish;
        close = onClose;
        AppsFlyerEventAdsEligible();
        if (IsReadyVideoAds())
        {
            AppsFlyerEventAdsCalled();
            rewardedVideoAd.ShowAd(source);
        }
        else
        {
            GameSystems.ShowSimpleMessage(GameSystems.Localize("ads_not_ready"));
            LoadRewardAds();
            fail?.Invoke();
        }
    }

    public bool IsInterstitialReady()
    {
        // IronSource interstitial not implemented in this version
        return false;
    }

    public void LoadInterstitial()
    {
        // IronSource interstitial not implemented in this version
    }

    public void CreateMRec(Vector2 pos)
    {
        // IronSource MRec not implemented in this version
    }

    public void LoadMrec()
    {
        // IronSource MRec not implemented in this version
    }

    public void ShowMRec()
    {
        // IronSource MRec not implemented in this version
    }

    public void HideMRec()
    {
        // IronSource MRec not implemented in this version
    }

    public void ShowInterstitial(Action onFinish = null, Action onClose = null, Action onFail = null, string source = null)
    {
        // IronSource interstitial not implemented in this version
    }

    public void ShowBannerAds()
    {
        // IronSource banner not implemented in this version
    }

    public void HideBannerAds()
    {
        // IronSource banner not implemented in this version
    }

    public void OnApplicationPause(bool isPause)
    {
        // IronSource handles pause internally
    }

    public void InitializeMRecAds()
    {
        // IronSource MRec not implemented in this version
    }

    public void ToggleMRecVisibility()
    {
        // IronSource MRec not implemented in this version
    }

    public bool CanShowInter()
    {
        return true;
    }

    public void ShowMediationDebugger()
    {
        LaunchTestSuite();
        LevelPlay.ValidateIntegration();
    }

    #region debugger

    /// <summary>
    /// Bật Test Suite và mở ngay (nếu đã enable trước đó)
    /// Nếu chưa enable, sẽ enable và yêu cầu restart app
    /// </summary>
    public void LaunchTestSuite()
    {
        if (PlayerPrefs.GetInt(TEST_SUITE_PREF_KEY, 0) == 1)
        {
            // Đã enable từ trước, launch trực tiếp
            if (isInited)
            {
                Debug.Log("[LevelPlaySample] Launching Test Suite...");
                LevelPlay.LaunchTestSuite();
            }
            else
            {
                Debug.LogWarning("[LevelPlaySample] Cannot launch Test Suite - SDK not initialized yet!");
            }
        }
        else
        {
            // Chưa enable, enable và yêu cầu restart
            EnableTestSuite();
            Debug.Log("[LevelPlaySample] Test Suite ENABLED! Please RESTART the app to use Test Suite.");
        }
    }

    /// <summary>
    /// Enable Test Suite - cần restart app để có hiệu lực
    /// </summary>
    public void EnableTestSuite()
    {
        PlayerPrefs.SetInt(TEST_SUITE_PREF_KEY, 1);
        PlayerPrefs.Save();
        Debug.Log("[LevelPlaySample] Test Suite ENABLED! Restart app to take effect.");
    }

    /// <summary>
    /// Disable Test Suite - cần restart app để có hiệu lực
    /// </summary>
    public void DisableTestSuite()
    {
        PlayerPrefs.SetInt(TEST_SUITE_PREF_KEY, 0);
        PlayerPrefs.Save();
        Debug.Log("[LevelPlaySample] Test Suite DISABLED! Restart app to take effect.");
    }

    /// <summary>
    /// Kiểm tra Test Suite đã được enable chưa
    /// </summary>
    public bool IsTestSuiteEnabled()
    {
        return PlayerPrefs.GetInt(TEST_SUITE_PREF_KEY, 0) == 1;
    }

    #endregion debugger
}