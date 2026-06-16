using Firebase.Extensions;
using Firebase.RemoteConfig;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Scripts._2.BUS.Systems;
using TigerForge;
using UnityEngine;

namespace Assets._Project.Core.Modules.FirebaseModule
{
    public static class FirebaseRemoteManager
    {
        public static string appVersionRemote;
        public static readonly string appVersionRemoteKeyAndroid = "android_free_version";
        public static readonly string appVersionRemoteKeyIOS = "ios_free_version";

        public static bool giftCodeEnable;
        public static readonly string giftCodeEnableKeyAndroid = "android_free_giftcode_enable";
        public static readonly string giftCodeEnableKeyIOS = "ios_free_giftcode_enable";
        public static bool enableCheatDefault;
        public static readonly string enableCheatDefaultKey = "enable_cheat_default";
        public static string enableCheatDefaultDevice;
        public static readonly string enableCheatDefaultDeviceKey = "enable_cheat_default_device";
        public static bool isRemoteConfigInitialized;

        public static int levelType = 3;
        public static int numerLevelNoBackHome = 15;
        public static bool ísBuyBoosterAds = true;
        public static bool isReviveAds = true;
        public static string loseStreakConfig;
        public static readonly string levelTypeKey = "level_type";

        public static void InitRemoteConfig()
        {
            isRemoteConfigInitialized = false;
            var configSettings = new ConfigSettings
            {
                MinimumFetchIntervalInMilliseconds = 0
            };
            FirebaseRemoteConfig.DefaultInstance.SetConfigSettingsAsync(configSettings).ContinueWithOnMainThread(
                task1 =>
                {
                    Debug.Log("start Init RemoteConfig");
                    Dictionary<string, object> defaults =
                        new Dictionary<string, object>();
                    //            defaults.Add("TIME_NO_INTERSTITIAL_AFTER_SHOW_REWARDED", 30);
                    //            defaults.Add("MIN_LEVEL_SHOW_INTERSTITIAL", 2);
                    //            defaults.Add("NUMBER_LEVEL_PER_SHOW_INTERSTITIAL", 2);

                    FirebaseRemoteConfig.DefaultInstance.SetDefaultsAsync(defaults)
                        .ContinueWithOnMainThread(task => { FetchDataAsync(); });
                });
        }

        private static void FetchDataAsync()
        {
            Debug.Log("Set Default finish");
            System.Threading.Tasks.Task fetchTask =
                Firebase.RemoteConfig.FirebaseRemoteConfig.DefaultInstance.FetchAsync(
                    TimeSpan.Zero).ContinueWithOnMainThread(FetchComplete);
            FirebaseRemoteConfig.DefaultInstance.FetchAndActivateAsync().ContinueWithOnMainThread(task => { });
        }


        public static void FetchComplete(Task fetchTask)
        {
            if (fetchTask.IsCanceled)
            {
                Debug.Log("Fetch canceled.");
            }
            else if (fetchTask.IsFaulted)
            {
                Debug.Log("Fetch encountered an error.");
            }
            else if (fetchTask.IsCompleted)
            {
                Debug.Log("Fetch completed successfully!");
            }

            var info = FirebaseRemoteConfig.DefaultInstance.Info;
            switch (info.LastFetchStatus)
            {
                case LastFetchStatus.Success:
                    FirebaseRemoteConfig.DefaultInstance.ActivateAsync().ContinueWithOnMainThread(
                        task =>
                        {
                            Debug.Log($"Remote data loaded and ready (last fetch time {info.FetchTime}).");
                            var values = FirebaseRemoteConfig.DefaultInstance.AllValues;

                            bool TryGetValue<T>(string key, out T result, T defaultValue = default)
                            {
                                try
                                {
                                    if (values.ContainsKey(key))
                                    {
                                        if (typeof(T) == typeof(int))
                                            result = (T)(object)(int)values[key].DoubleValue;
                                        else if (typeof(T) == typeof(bool))
                                            result = (T)(object)values[key].BooleanValue;
                                        else if (typeof(T) == typeof(string))
                                            result = (T)(object)values[key].StringValue;
                                        else
                                        {
                                            result = defaultValue;
                                            return false;
                                        }
                                        return true;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Debug.LogWarning($"Error retrieving key '{key}': {ex.Message}");
                                }
                                result = defaultValue;
                                return false;
                            }

                            //if (TryGetValue(levelTypeKey, out int levelTypeValue))
                            //    levelType = levelTypeValue;
#if UNITY_IOS
                            if (TryGetValue(appVersionRemoteKeyIOS, out string appVersionIOS))
                                appVersionRemote = appVersionIOS;
                            if (TryGetValue(giftCodeEnableKeyIOS, out bool giftCodeIOS))
                                giftCodeEnable = giftCodeIOS;
#else
                            if (TryGetValue(appVersionRemoteKeyAndroid, out string appVersionAndroid))
                                appVersionRemote = appVersionAndroid;
                            //giftCodeEnable = values[giftCodeEnableKeyAndroid].BooleanValue;
#endif
                            //GameManager.COIN_BONUS = (int)values["COIN_BONUS"].LongValue;
                            // AdsManager.Instance.showInterstitialsAdsOnButtonClick = (bool) values["button_click_interstitial"].BooleanValue;
                            // GameManager.Instance.appVersionRemoteConfig = values["app_version"].StringValue;
                            // GameManager.Instance.aiLevelConfig = (AILevelConfig) values["ai_level_config"].LongValue;

                            if (TryGetValue("time_delay_show_interstitial", out int timeDelay))
                                AdsManager.Instance.advertisingRemoteConfig.TimeDelayShowInterstitialAds = timeDelay;

                            if (TryGetValue("android_inter_ads", out bool showInterAds))
                                AdsManager.Instance.advertisingRemoteConfig.IsShowInterstitialAds = showInterAds;

                            if (TryGetValue("android_banner_ads", out bool showBannerAds))
                                AdsManager.Instance.advertisingRemoteConfig.IsShowBannerAds = showBannerAds;

                            if (TryGetValue("show_inter_from_level", out int interFromLevel))
                                AdsManager.Instance.advertisingRemoteConfig.ShowInterstitialAdsFromLevel = interFromLevel;
                            
                            if (TryGetValue("show_banner_from_level", out int bannerFromLevel))
                                AdsManager.Instance.advertisingRemoteConfig.ShowBannerAdsFromLevel = bannerFromLevel;

                            if (TryGetValue("number_level_no_back_home", out int numberLevel))
                                numerLevelNoBackHome = numberLevel;
                            
                            if (TryGetValue("android_buy_booster_ads", out bool buyBoosterAds))
                                ísBuyBoosterAds = buyBoosterAds;
                            
                            if (TryGetValue("android_revive_ads", out bool reviveAds))
                               isReviveAds = reviveAds;
                            
                            if (TryGetValue("lose_streak_config", out string loseStreak))
                                loseStreakConfig = loseStreak;

                            enableCheatDefault = false;
                            if (TryGetValue(enableCheatDefaultKey, out bool enableCheat))
                                enableCheatDefault = enableCheat;

                            enableCheatDefaultDevice = string.Empty;
                            if (TryGetValue(enableCheatDefaultDeviceKey, out string cheatDevices))
                                enableCheatDefaultDevice = cheatDevices;

                            GameSystems.SyncCheatStateFromRemoteConfig();

                            // if (_loadConfigSuccess != null)
                            // {
                            //     _loadConfigSuccess();
                            // }
                            isRemoteConfigInitialized = true;
                            Debug.Log("Fetch remote config success!");
                            EventManager.EmitEvent(nameof(EventName.InitRemoteConfigSuccess));
                        });

                    break;
                case Firebase.RemoteConfig.LastFetchStatus.Failure:
                    switch (info.LastFetchFailureReason)
                    {
                        case Firebase.RemoteConfig.FetchFailureReason.Error:
                            Debug.Log("Fetch failed for unknown reason");
                            break;
                        case Firebase.RemoteConfig.FetchFailureReason.Throttled:
                            Debug.Log("Fetch throttled until " + info.ThrottledEndTime);
                            break;
                    }

                    break;
                case Firebase.RemoteConfig.LastFetchStatus.Pending:
                    Debug.Log("Latest Fetch call still pending.");
                    break;
            }
        }
    }
}
