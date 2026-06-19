using UnityEngine;
using System.Collections.Generic;
using Assets.Scripts._4.CORE.Extensions;

public partial class DataManager
{
	public static T Get<T>() where T : Object
    {
        var key = typeof(T).Name;
        if (cacheConfig.TryGetValue(key, out var value))
        {
            return value as T;
        }

        var nameField = typeof(T).Name.ReplaceLast("Collection", "");
        var field = typeof(CsvAssetDir).GetField(nameField);
        var path = field.GetValue(null);
        var config = Resources.Load<T>(path.ToString());
        cacheConfig.Add(key, config);
        return config;
    }

    public static void Clear()
    {
        cacheConfig = new();
    }

	private static Dictionary<string, Object> cacheConfig = new Dictionary<string, Object>();

	public static DefaultResourceCollection DefaultResource => Get<DefaultResourceCollection>();

	public static ResourceExchangeCollection ResourceExchange => Get<ResourceExchangeCollection>();

	public static UnlockFeatureCollection UnlockFeature => Get<UnlockFeatureCollection>();

	public static UnlockFeatureViewCollection UnlockFeatureView => Get<UnlockFeatureViewCollection>();

	public static GeneralConfigCollection GeneralConfig => Get<GeneralConfigCollection>();

	public static PsdToUnityConfigCollection PsdToUnityConfig => Get<PsdToUnityConfigCollection>();

	public static UIDontDestroyCollection UIDontDestroy => Get<UIDontDestroyCollection>();

	// === Color Lock Jam ===
	public static ColorLockJam.ColorConfigCollection ColorConfig => Get<ColorLockJam.ColorConfigCollection>();
	public static ColorLockJam.LevelConfigCollection LevelConfig => Get<ColorLockJam.LevelConfigCollection>();
	public static ColorLockJam.FeatureUnlockCollection FeatureUnlock => Get<ColorLockJam.FeatureUnlockCollection>();
	public static ColorLockJam.BoosterPriceCollection BoosterPrice => Get<ColorLockJam.BoosterPriceCollection>();
}
