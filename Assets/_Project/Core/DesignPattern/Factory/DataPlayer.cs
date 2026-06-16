using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using Newtonsoft.Json;
using UnityEngine;

// public enum DataPlayerType
// {
//     PlayerMoney = 1,
//     Settings = 2,
//     Battle = 3,
//     BattleAnalytics = 4,
//     Inventory = 5,
//     Money = 6,
//     Talent = 7,
//     Quest = 8,
//     Statis = 9,
//     UnlockFeature = 10,
//     Rating = 11,
// }

public abstract class DataPlayer : CacheFactoryGenericString<DataPlayerBase>
{
    private const string ALL_DATA = "ALL_DATA";

    public static bool IsNewPlayer;

    /// <summary>
    /// Allow to clear all data of user.
    /// </summary>
    ///
    ///
    public new static void Init()
    {
        // Unsubscribe previously registered instances so iOS soft-restart flows
        // (ResetIOS) don't leave zombie EventManager listeners that respond to
        // the new session's events and overwrite freshly synced data.
        if (registeredModules != null)
        {
            foreach (var existing in registeredModules.Values)
            {
                try { existing?.OnRemoveSaveLoadEvent(); }
                catch (Exception ex)
                {
                    Debug.LogWarning("[DataPlayer.Init] Dispose previous module failed: " + ex.Message);
                }
            }
        }

        var dataTypes = Assembly.GetAssembly(typeof(DataPlayerBase)).GetTypes()
            .Where(e => e.IsClass && !e.IsAbstract && e.IsSubclassOf(typeof(DataPlayerBase)));

        registeredModules = new Dictionary<string, DataPlayerBase>();
        typeDict = new Dictionary<Type, string>();
        foreach (var type in dataTypes)
        {
            try
            {
                var data = (DataPlayerBase)Activator.CreateInstance(type);
                if (data != null)
                {
                    data.OnInitSaveLoadEvent();
                    if (!registeredModules.ContainsKey(data.type))
                    { 
                        registeredModules.Add(data.type, data);
                        typeDict.Add(type, data.type);
                    }
                    else
                    {
                        registeredModules[data.type].OnRemoveSaveLoadEvent();
                        registeredModules.Remove(data.type);
                        registeredModules.Add(data.type, data);
                        Debug.LogError("The same key: " + data.type + "\nRight: " + registeredModules[data.type] +
                                       "\nWrong: " + type);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError(type + ": " + e.Message);
            }
        }
    }

    public static void ReInit()
    {
        foreach (var item in typeDict)
        {
            var data = (DataPlayerBase)Activator.CreateInstance(item.Key);
            if (data != null)
            {
                data.OnInitSaveLoadEvent();
                if (!registeredModules.ContainsKey(data.type))
                {
                    registeredModules.Add(data.type, data);
                    typeDict.Add(item.Key, data.type);
                }
                else
                {
                    registeredModules[data.type].OnRemoveSaveLoadEvent();
                    registeredModules.Remove(data.type);
                    registeredModules.Add(data.type, data);
                    Debug.LogError("The same key: " + data.type + "\nRight: " + registeredModules[data.type] +
                                   "\nWrong: " + item.Key);
                }
            }
        }
    }

    public static void CheatClearData()
    {
        foreach (var type in typeDict)
        {
            var data = (DataPlayerBase)Activator.CreateInstance(type.Key);
            if (data != null)
            {
                data.OnInitSaveLoadEvent();
                if (!registeredModules.ContainsKey(data.type))
                {
                    registeredModules.Add(data.type, data);
                }
                else
                {
                    registeredModules[data.type].OnRemoveSaveLoadEvent();
                    registeredModules.Remove(data.type);
                    registeredModules.Add(data.type, data);
                    Debug.LogError("The same key: " + data.type + "\nRight: " + registeredModules[data.type] +
                                   "\nWrong: " + type);
                }
            }
        }
    }

    public static void ClearData()
    {
        var dict = GetRegisteredModules();
        foreach (var playerData in dict)
        {
            playerData.Value.OnRemoveSaveLoadEvent();
        }

        dict.Clear();

        CheatClearData();
    }

    /// <summary>
    /// Removes EventManager subscriptions of all currently registered modules
    /// without clearing the lookup dictionary. Called before scene teardown so
    /// stale instances stop reacting to events; Init() will replace them with
    /// fresh instances afterwards.
    /// </summary>
    public static void DisposeAllModuleSubscriptions()
    {
        if (registeredModules == null) return;
        foreach (var module in registeredModules.Values)
        {
            try { module?.OnRemoveSaveLoadEvent(); }
            catch (Exception ex)
            {
                Debug.LogWarning("[DataPlayer.DisposeAllModuleSubscriptions] " + ex.Message);
            }
        }
    }

    public static void ClearAllData()
    {
        foreach (var sav in GetRegisteredModules())
        {
            var module = GetModule(sav.Key);
            if (module != null)
            {
                module = null;
            }
        }

        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }


    public static void ReloadAllData()
    {
        foreach (var sav in GetRegisteredModules())
        {
            var module = GetModule(sav.Key);
            if (module != null)
            {
                module.Load();
            }
        }

        PlayerPrefs.Save();
    }

    /// <summary>
    /// Update all data to prepare save data on server
    /// </summary>
    public static void UpdateAllDataToSave()
    {
        // Dictionary<DataPlayerType, string> data = new Dictionary<DataPlayerType, string>();
        // var resgisteredModules = GetRegisteredModules();
        // foreach (var _data in resgisteredModules)
        // {
        //     data.Add(_data.Key, _data.Value.GetDataJson());
        // }
        //
        // PlayerPrefs.SetString(ALL_DATA, JsonConvert.SerializeObject(data));
    }

    /// <summary>
    /// Get all data of user.
    /// </summary>
    /// <returns></returns>
    public static string GetAllData()
    {
        UpdateAllDataToSave();
        return PlayerPrefs.GetString(ALL_DATA);
    }

    /// <summary>
    /// Set all data of user.
    /// </summary>
    /// <param name="data"></param>
    public static void SetAllData(string data)
    {
        PlayerPrefs.SetString(ALL_DATA, data);
    }

    /// <summary>
    /// All data of user on server load to client.
    /// </summary>
    public static void LoadDataFromServer()
    {
        // var allDataDict =
        //     JsonConvert.DeserializeObject<Dictionary<DataPlayerType, string>>(PlayerPrefs.GetString(ALL_DATA));
        //
        // foreach (var _data in allDataDict)
        // {
        //     var jsonData = _data.Value;
        //
        //     DataPlayerType dataPlayer = (DataPlayerType)Enum.Parse(typeof(DataPlayerType),
        //         _data.Key.ToString());
        //
        //     if (jsonData == "") continue;
        //     var dataSynchronize = GetModule(dataPlayer);
        //     dataSynchronize.SynchronizeData(jsonData);
        // }
    }

    public static Dictionary<string, string> ConvertToDataDict(string dataJson)
    {
        return JsonConvert.DeserializeObject<Dictionary<string, string>>(dataJson, DataPlayerBase.JsonConvertSettings);
    }

    public static DataPlayerBase GetDataFromJson(Dictionary<string, string> allDataDict, string type)
    {
        foreach (var _data in allDataDict)
        {
            var jsonData = _data.Value;

            string dataPlayer =
                _data.Key.ToString();
            if (dataPlayer != type)
            {
                continue;
            }

            if (jsonData == "") continue;
            // var dataSynchronize = GetModule(dataPlayer);
            // dataSynchronize.SynchronizeData(jsonData);
            // return dataSynchronize;
        }

        return null;
    }

    public static string GetJson()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        var resgisteredModules = GetRegisteredModules();
        foreach (var _data in resgisteredModules)
        {
            //data.Add(_data.Key, _data.Value.GetDataJson());
        }

        var json = JsonConvert.SerializeObject(data, DataPlayerBase.JsonConvertSettings);
        PlayerPrefs.SetString(ALL_DATA, json);
        return json;
    }

    public static void SetJson(string json)
    {
        PlayerPrefs.SetString(ALL_DATA, json);
        LoadDataFromServer();
    }

    /// <summary>
    /// Save all player data
    /// </summary>
    public static void SaveAllData()
    {
        var allData = GetRegisteredModules();
        foreach (var data in allData)
        {
            data.Value?.Save();
        }
    }

    public static void LoadAllData()
    {
        var allData = GetRegisteredModules();
        foreach (var data in allData)
        {
            data.Value?.Load();
        }
    }

    /// <summary>
    /// Save signle data
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public static void SaveData(string type)
    {
        GetModule(type).Save();
    }
}

public abstract class DataBase
{
}

public abstract class DataPlayerBaseGeneric<T> : DataPlayerBase
{
    [JsonProperty("database")] public T dataBase;

    public override string GetDataJson()
    {
        return JsonConvert.SerializeObject(dataBase, JsonConvertSettings);
    }

    public override void SynchronizeData(string data)
    {
        PlayerPrefs.SetString(type.ToString(), data);
        try
        {
            this.dataBase = JsonConvert.DeserializeObject<T>(data, JsonConvertSettings);
        }
        catch (Exception e)
        {
            Debug.LogError($"[DataPlayer] SynchronizeData FAILED for module '{type}': {e.Message}\nData length: {data?.Length}");
        }

        AfterSynchroData();
    }

    protected virtual void AfterSynchroData()
    {
    }

    protected virtual void InitData()
    {
        dataBase = Activator.CreateInstance<T>();
        SetupDefaultData();
        Save();
    }

    protected virtual void SetupDefaultData()
    {
    }

    public override void Load()
    {
        try
        {
        dataBase = JsonConvert.DeserializeObject<T>(PlayerPrefs.GetString(type.ToString()), JsonConvertSettings);

        }
        catch (Exception e)
        {
          
        }

        if (dataBase == null)
        {
            InitData();
        }

        AfterLoad();
    }

    protected virtual void AfterLoad()
    {
    }

    public override void Save()
    {
        PlayerPrefs.SetString(type.ToString(), JsonConvert.SerializeObject(dataBase, JsonConvertSettings));
        PlayerPrefs.Save();
    }

    public override void Clear()
    {
        PlayerPrefs.DeleteKey(type);
        InitData();
    }
}

public abstract class DataPlayerBase : DataWithOptionString
{
    private static JsonSerializerSettings _jsonConvertSettings;

    public static JsonSerializerSettings JsonConvertSettings
    {
        get
        {
            if (_jsonConvertSettings == null)
            {
                JsonConvertSettings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.All,
                    MissingMemberHandling = MissingMemberHandling.Ignore,
                    Error = (sender, args) =>
                    {
                        Debug.LogWarning($"[DataPlayer] JSON error at '{args.ErrorContext.Path}': {args.ErrorContext.Error.Message}");
                        args.ErrorContext.Handled = true;
                    }
                };
            }

            return _jsonConvertSettings;
        }
        set => _jsonConvertSettings = value;
    }

    public DataPlayerBase()
    {
        type = this.GetType().ToString();
    }

    /// <summary>
    /// Allow synchronize data from server
    /// </summary>
    /// <param name="data"></param>
    public abstract void SynchronizeData(string data);

    /// <summary>
    /// Get module data of player
    /// </summary>
    /// <returns></returns>
    public abstract string GetDataJson();

    /// <summary>
    /// Save Data
    /// </summary>
    /// <param name="data"></param>
    public abstract void Save();

    /// <summary>
    /// Load Data
    /// </summary>
    /// <returns></returns>
    public abstract void Load();

    public abstract void Clear();

    protected virtual void StartListening()
    {
    }

    protected virtual void StopListening()
    {
    }

    private void InitEvent()
    {
        //EventManager.StartListening(EventName.ApplicationStatus.Pause, Save);
        //EventManager.StartListening(EventName.ApplicationStatus.Quit, Save);
        //EventManager.StartListening(EventName.ApplicationStatus.Destroy, Save);
        StartListening();
    }

    private void RemoveEvent()
    {
        //EventManager.StopListening(EventName.ApplicationStatus.Pause, Save);
        //EventManager.StopListening(EventName.ApplicationStatus.Quit, Save);
        //EventManager.StopListening(EventName.ApplicationStatus.Destroy, Save);
        StopListening();
    }

    public void OnInitSaveLoadEvent()
    {
        RemoveEvent();
        Load();
        InitEvent();
    }

    public void OnRemoveSaveLoadEvent()
    {
        RemoveEvent();
    }
}