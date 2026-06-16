using AppsFlyerSDK;
using Assets.Scripts._4.CORE.GameSystems;
using Cysharp.Threading.Tasks;
using Firebase.Analytics;
using System;
using System.Collections.Generic;
using System.Reflection;
using Assets._Project.Core.Modules.FirebaseModule;
using MergeTwo;
using UnityEngine;

public static class TrackingService
{
    public static bool IsTracking = true;

    public static bool IsInitFirebase;

    public static async UniTask Send(this FirebaseEvent eventName, FirebaseEventConfig config = null)
    {
        //if (!IsTracking && eventName != FirebaseEvent.dev_battle_start)
        //{
        //    return;
        //}

        if (!IsInitFirebase)
        {
            return;
        }

        try
        {
            SetUserProperty();
            if (config == null)
            {
                FirebaseAnalytics.LogEvent(eventName.ToString());
                return;
            }

            var firebaseEventConfigProperties = config.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
            var parameters = new List<Parameter>();

            var param = "";

            foreach (var prop in firebaseEventConfigProperties)
            {
                var type = prop.FieldType;
                var value = prop.GetValue(config);
                if (value != null)
                {
                    if (type == typeof(string))
                    {
                        var lastValue = value as string;
                        if (!string.IsNullOrEmpty(lastValue))
                        {
                            parameters.Add(new Parameter(prop.Name, lastValue));
                        }
                    }
                    else if (type == typeof(float))
                    {
                        var lastValue = (float)value;
                        if (lastValue == GameConstant.NULL_NUMBER) continue;
                        parameters.Add(new Parameter(prop.Name, lastValue));
                    }
                    else if (type == typeof(double))
                    {
                        var lastValue = (double)value;
                        if (lastValue == GameConstant.NULL_NUMBER) continue;
                        parameters.Add(new Parameter(prop.Name, lastValue));
                    }
                    else if (type == typeof(long))
                    {
                        var lastValue = (long)value;
                        if (lastValue == GameConstant.NULL_NUMBER) continue;
                        parameters.Add(new Parameter(prop.Name, lastValue));
                    }
                    else if (type == typeof(int))
                    {
                        var lastValue = (int)value;
                        if (lastValue == GameConstant.NULL_NUMBER) continue;
                        parameters.Add(new Parameter(prop.Name, lastValue));
                    }
#if UNITY_EDITOR
                    param += prop.Name + ": " + value + "\n";
#endif
                }
            }
#if UNITY_EDITOR
            Debug.Log("-----------FIREBASE TRACKING-----------");
            Debug.Log(eventName);
            Debug.Log(param);
#endif
            if (parameters == null || parameters.Count == 0)
            {
                FirebaseAnalytics.LogEvent(eventName.ToString());
            }
            else
            {
                foreach (var item in parameters)
                {
                    Debug.Log(item.ToString());
                }

                FirebaseAnalytics.LogEvent(eventName.ToString(), parameters.ToArray());
            }
        }
        catch (Exception e)
        {
            Debug.Log("-------------------EXCEPTION--------------------");
            Debug.Log("EXCEPTION: " + e);
            Debug.Log("Event name: " + eventName);
            Debug.Log("--------------------------------------------------");
            Debug.LogError(e);
        }
    }

    public static void SetUserProperty(UserPropertyConfig config = null)
    {
        if (!IsInitFirebase)
        {
            return;
        }

        try
        {
            if (config == null)
            {
                config = new UserPropertyConfig
                {
                    player_id = SystemInfo.deviceUniqueIdentifier,
                    appsflyer_id = AppsFlyer.getAppsFlyerId(),
                    created_timestamp = PlayerDataManager.Settings.dataBase.CreatedTime,
                    online_time = PlayerDataManager.Settings.dataBase.OnlineTime,
                    max_level = PlayerDataManager.Campaign.HighestLevel,
                    //max_wave = BattleManager.GetMapSpawnData(BattleManager.GetStageSelected()).waves.Length + 1,
                    type_player = FirebaseRemoteManager.levelType,
                    remaining_coin = PlayerResource.GetCurrencyValue(EnumBase.MoneyTypes.Gold),
                };
            }

            var FirebaseEventConfigProperties = config.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in FirebaseEventConfigProperties)
            {
                var type = prop.FieldType;
                var value = prop.GetValue(config);
                var stringValue = "";
                if (value != null)
                {
                    if (type == typeof(string))
                    {
                        var lastValue = value as string;
                        if (!string.IsNullOrEmpty(lastValue))
                        {
                            stringValue = lastValue;
                        }
                    }
                    else if (type == typeof(float))
                    {
                        var lastValue = (float)value;
                        if (lastValue == GameConstant.NULL_NUMBER) continue;
                        stringValue = lastValue.ToString();
                    }
                    else if (type == typeof(double))
                    {
                        var lastValue = (double)value;
                        if (lastValue == GameConstant.NULL_NUMBER) continue;
                        stringValue = lastValue.ToString();
                    }
                    else if (type == typeof(long))
                    {
                        var lastValue = (long)value;
                        if (lastValue == GameConstant.NULL_NUMBER) continue;
                        stringValue = lastValue.ToString();
                    }
                    else if (type == typeof(int))
                    {
                        var lastValue = (int)value;
                        if (lastValue == GameConstant.NULL_NUMBER) continue;
                        stringValue = lastValue.ToString();
                    }
                    Debug.Log("SET PROPERTY: " + prop.Name + "|-----------|" + value);
                    FirebaseAnalytics.SetUserProperty(prop.Name, stringValue);
                }
            }
        }
        catch
        {
        }
    }

    public static void Send(this AppFlyerEvent eventName, AppflyerEventConfig config = null)
    {
        if (!IsInitFirebase)
        {
            return;
        }
        try
        {
            if (config == null)
            {
                AppsFlyer.sendEvent(eventName.ToString(), null);
                return;
            }

            var FirebaseEventConfigProperties = config.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
            var dict = new Dictionary<string, string>();

            foreach (var prop in FirebaseEventConfigProperties)
            {
                var value = prop.GetValue(config) as string;
                if (!string.IsNullOrEmpty(value))
                    dict.Add(prop.Name, value);
            }

            AppsFlyer.sendEvent(eventName.ToString(), dict);
        }
        catch
        {
        }
    }
}