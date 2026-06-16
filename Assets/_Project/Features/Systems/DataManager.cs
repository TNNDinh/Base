using System;
using System.Collections.Generic;
using System.Reflection;
using MergeTwo;
using UnityEngine;

public partial class DataManager
{
    private static readonly Dictionary<string, object> _cacheData = new();
    public static Dictionary<string, int> EnemiesId;

    public static void LoadAllData()
    {
        LoadGeneralAssets();
        LoadUserAvatar();
    }

    private static void LoadData()
    {
        var fields = typeof(CsvAssetDir).GetFields(
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);

        foreach (var field in fields)
        {
            var typeCollection = $"{field.Name}Collection";
            var type = Type.GetType(typeCollection);

            var loadMethodInfo = typeof(ResLoader).GetMethod("LoadPath");
            if (loadMethodInfo == null) continue;
            var genericLoadMethodInfo = loadMethodInfo.MakeGenericMethod(type);

            var loadedObject = genericLoadMethodInfo.Invoke(null, new[] { field.GetValue(null) });

            _cacheData.Add(field.Name, loadedObject);
        }
    }

    public static Dictionary<int, Sprite> UserAvatars;
    public static Dictionary<int, Sprite> UserFrame;

    private static void LoadUserAvatar()
    {
        var assets = Resources.LoadAll(PathUtils.UserAvatar);
        var assets2 = Resources.LoadAll(PathUtils.UserFrame);
        UserAvatars ??= new();
        UserAvatars.Clear();
        UserFrame ??= new();
        UserFrame.Clear();

        var index = 0;
        foreach (var asset in assets)
        {
            if (asset is Texture2D texture)
            {
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );
                UserAvatars.Add(index, sprite);
                index++;
            }
        }

        index = 0;
        foreach (var asset in assets2)
        {
            if (asset is Texture2D texture)
            {
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );
                UserFrame.Add(index, sprite);
                index++;
            }
        }
    }

    #region General assets

    private static GeneralAssets _generalAssets;

    public static GeneralAssets GeneralAssets
    {
        get
        {
            if (_generalAssets == null) LoadGeneralAssets();
            return _generalAssets;
        }
        set => _generalAssets = value;
    }

    private static void LoadGeneralAssets()
    {
        GeneralAssets = Resources.Load<GeneralAssets>("GeneralAssets");
    }

    #endregion

    #region Game feel config

    private static GameFeelConfig _gameFeelConfig;

    public static GameFeelConfig GameFeelConfig
    {
        get
        {
            if (_gameFeelConfig == null) LoadGameFeelConfig();
            return _gameFeelConfig;
        }
        set => _gameFeelConfig = value;
    }

    private static void LoadGameFeelConfig()
    {
        GameFeelConfig = Resources.Load<GameFeelConfig>("GameFeelConfig");
        if (_gameFeelConfig == null) _gameFeelConfig = ScriptableObject.CreateInstance<GameFeelConfig>();
    }

    #endregion

    #region Sound config

    private static SoundConfig _soundConfig;

    public static SoundConfig SoundConfig
    {
        get
        {
            if (_soundConfig == null) LoadSoundConfig();
            return _soundConfig;
        }
        set => _soundConfig = value;
    }

    private static void LoadSoundConfig()
    {
        SoundConfig = Resources.Load<SoundConfig>("SoundConfig");
    }

    #endregion
}
