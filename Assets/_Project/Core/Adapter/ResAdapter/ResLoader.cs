using Cysharp.Threading.Tasks;
using MergeTwo;
using UnityEngine;

public static class ResLoader
{
#if UNITY_EDITOR
    private static readonly System.Collections.Generic.Dictionary<string, string> _assetPathCache = new(256);
    private static readonly System.Collections.Generic.Dictionary<string, Object> _assetCache = new(256);

    /// <summary>
    /// Khi bật: bỏ qua bundle, luôn load từ Resources/AssetDatabase.
    /// Toggle trong AssetBundleConfig inspector hoặc menu Tools > AssetBundle > Force Resources Mode.
    /// </summary>
    public static bool ForceResourcesMode = false;
#endif

    // Trên device: USE_PAD (PAD) hoặc USE_BUNDLE (local file) đều dùng AssetBundleManager.

    #region Sync

    public static T Load<T>(AssetRef asset) where T : UnityEngine.Object
        => Load<T>(asset.Folder, asset.Name, asset.bundle);

    public static T Load<T>(string path, string name, string bundleName = null) where T : UnityEngine.Object
    {
#if UNITY_EDITOR && (USE_PAD || USE_BUNDLE)
        if (!ForceResourcesMode)
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundle<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromAnyBundle<T>(name);
            if (result != null) return result;
        }
#endif
#if UNITY_EDITOR
        var editorAsset = GetAssetFromBundleEditor<T>(path, name);
        if (editorAsset != null) return editorAsset;
#endif
#if (USE_PAD || USE_BUNDLE) && !UNITY_EDITOR
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundle<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromDownloadedBundle<T>(name);
            if (result != null) return result;
        }
#endif
        return Resources.Load<T>(path + name);
    }

    public static T Load<T>(string path, string bundleName = null) where T : UnityEngine.Object
    {
        string name = System.IO.Path.GetFileName(path);
#if UNITY_EDITOR && (USE_PAD || USE_BUNDLE)
        if (!ForceResourcesMode)
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundle<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromAnyBundle<T>(name);
            if (result != null) return result;
        }
#endif
#if UNITY_EDITOR
        return Resources.Load<T>(path);
#endif
#if (USE_PAD || USE_BUNDLE) && !UNITY_EDITOR
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundle<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromDownloadedBundle<T>(name);
            if (result != null) return result;
        }
#endif
        return Resources.Load<T>(path);
    }

    public static T LoadPath<T>(AssetRef asset) where T : UnityEngine.Object
        => LoadPath<T>(asset.Folder + asset.Name, asset.bundle);

    public static T LoadPath<T>(string path, string bundleName = null) where T : UnityEngine.Object
    {
        string name = path.ToLower();
#if UNITY_EDITOR && (USE_PAD || USE_BUNDLE)
        if (!ForceResourcesMode)
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundleByPath<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromAnyBundle<T>(name);
            if (result != null) return result;
        }
#endif
#if UNITY_EDITOR
        return Resources.Load<T>(path);
#endif
#if (USE_PAD || USE_BUNDLE) && !UNITY_EDITOR
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundleByPath<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromDownloadedBundle<T>(name);
            if (result != null) return result;
        }
#endif
        return Resources.Load<T>(path);
    }

    public static T[] LoadAll<T>(string path, string bundleName = null) where T : UnityEngine.Object
    {
#if UNITY_EDITOR && (USE_PAD || USE_BUNDLE)
        if (!ForceResourcesMode && !string.IsNullOrEmpty(bundleName))
        {
            var bundleAssets = AssetBundleManager.Instance.GetAllAssetsFromBundle<T>(bundleName);
            if (bundleAssets != null && bundleAssets.Length > 0) return bundleAssets;
        }
#endif
#if UNITY_EDITOR
        return Resources.LoadAll<T>(path);
#endif
#if (USE_PAD || USE_BUNDLE) && !UNITY_EDITOR
        if (!string.IsNullOrEmpty(bundleName))
        {
            var bundleAssets = AssetBundleManager.Instance.GetAllAssetsFromBundle<T>(bundleName);
            if (bundleAssets != null && bundleAssets.Length > 0) return bundleAssets;
        }
#endif
        return Resources.LoadAll<T>(path);
    }

    public static T[] LoadAll<T>(string path) where T : UnityEngine.Object =>
        Resources.LoadAll<T>(path);

    public static Object[] LoadAll(string path) =>
        Resources.LoadAll(path);

    public static GameObject[] LoadAllGameObject(string path, string bundleName = null)
    {
#if UNITY_EDITOR && (USE_PAD || USE_BUNDLE)
        if (!ForceResourcesMode && !string.IsNullOrEmpty(bundleName))
        {
            var result = AssetBundleManager.Instance.LoadAllPrefabsFromBundleByPath(bundleName, path);
            if (result.Length > 0) return result;
        }
#endif
#if UNITY_EDITOR
        return Resources.LoadAll<GameObject>(path);
#endif
#if (USE_PAD || USE_BUNDLE) && !UNITY_EDITOR
        return AssetBundleManager.Instance.LoadAllPrefabsFromBundleByPath(bundleName, path);
#endif
        return Resources.LoadAll<GameObject>(path);
    }

    #endregion

    #region Async

    public static UniTask<T> LoadAsync<T>(AssetRef asset) where T : UnityEngine.Object
        => LoadAsync<T>(asset.Folder, asset.Name, asset.bundle);

    public static async UniTask<T> LoadAsync<T>(string path, string bundleName = null) where T : UnityEngine.Object
    {
        string name = System.IO.Path.GetFileName(path);
#if UNITY_EDITOR && (USE_PAD || USE_BUNDLE)
        if (!ForceResourcesMode)
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundle<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromAnyBundle<T>(name);
            if (result != null) return result;
        }
#endif
#if UNITY_EDITOR
        // Force yield để async behavior trong Editor giống Player
        await UniTask.Yield();
        var resourceRequest = Resources.LoadAsync<T>(path);
        await resourceRequest;
        if (resourceRequest.asset != null) return resourceRequest.asset as T;
        var editorAsset = GetAssetFromBundleEditor<T>(path, name);
        if (editorAsset != null) return editorAsset;
#endif
#if (USE_PAD || USE_BUNDLE) && !UNITY_EDITOR
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundle<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromDownloadedBundle<T>(name);
            if (result != null) return result;
        }
#endif
        return await Resources.LoadAsync<T>(path) as T;
    }

    public static async UniTask<T> LoadAsync<T>(string path, string name, string bundleName = null)
        where T : UnityEngine.Object
    {
#if UNITY_EDITOR && (USE_PAD || USE_BUNDLE)
        if (!ForceResourcesMode)
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundle<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromAnyBundle<T>(name);
            if (result != null) return result;
        }
#endif
#if UNITY_EDITOR
        await UniTask.Yield();
        var resourceRequest = Resources.LoadAsync<T>(path + name);
        await resourceRequest;
        if (resourceRequest.asset != null) return resourceRequest.asset as T;
        var editorAsset = GetAssetFromBundleEditor<T>(path, name);
        if (editorAsset != null) return editorAsset;
#endif
#if (USE_PAD || USE_BUNDLE) && !UNITY_EDITOR
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundle<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromDownloadedBundle<T>(name);
            if (result != null) return result;
        }
#endif
        return await Resources.LoadAsync<T>(path + name) as T;
    }

    public static UniTask<T> LoadPathAsync<T>(AssetRef asset) where T : UnityEngine.Object
        => LoadPathAsync<T>(asset.Folder + asset.Name, asset.bundle);

    public static async UniTask<T> LoadPathAsync<T>(string path, string bundleName = null) where T : UnityEngine.Object
    {
        string name = path.ToLower();
#if UNITY_EDITOR && (USE_PAD || USE_BUNDLE)
        if (!ForceResourcesMode)
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundleByPath<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromAnyBundle<T>(name);
            if (result != null) return result;
        }
#endif
#if UNITY_EDITOR
        await UniTask.Yield();
        return await Resources.LoadAsync<T>(path) as T;
#endif
#if (USE_PAD || USE_BUNDLE) && !UNITY_EDITOR
        {
            var result = !string.IsNullOrEmpty(bundleName)
                ? AssetBundleManager.Instance.GetAssetFromBundleByPath<T>(bundleName, name)
                : AssetBundleManager.Instance.GetAssetFromDownloadedBundle<T>(name);
            if (result != null) return result;
        }
#endif
        return await Resources.LoadAsync<T>(path) as T;
    }

    #endregion

#if UNITY_EDITOR
    #region Editor Cache

    public static T GetAssetFromBundleEditor<T>(string path, string name) where T : UnityEngine.Object
    {
        string cacheKey = BuildCacheKey(path, name, typeof(T).Name);
        if (TryGetCachedAsset<T>(cacheKey, out T cachedAsset)) return cachedAsset;
        if (TryGetCachedPath(cacheKey, out string cachedPath)) return LoadAndCacheAsset<T>(cacheKey, cachedPath);
        string assetPath = FindAssetPath(path, name, typeof(T).Name);
        if (string.IsNullOrEmpty(assetPath)) return null;
        CacheAssetPath(cacheKey, assetPath);
        return LoadAndCacheAsset<T>(cacheKey, assetPath);
    }

    public static void ClearCache()
    {
        _assetPathCache.Clear();
        _assetCache.Clear();
    }

    public static void RemoveFromCache(string path, string name, string typeName)
    {
        string cacheKey = BuildCacheKey(path, name, typeName);
        _assetPathCache.Remove(cacheKey);
        _assetCache.Remove(cacheKey);
    }

    private static string BuildCacheKey(string path, string name, string typeName) =>
        $"{path}|{name}|{typeName}";

    private static bool TryGetCachedAsset<T>(string cacheKey, out T asset) where T : UnityEngine.Object
    {
        if (_assetCache.TryGetValue(cacheKey, out Object cachedObj) && cachedObj != null)
        {
            asset = cachedObj as T;
            return asset != null;
        }
        asset = null;
        return false;
    }

    private static bool TryGetCachedPath(string cacheKey, out string path) =>
        _assetPathCache.TryGetValue(cacheKey, out path) && !string.IsNullOrEmpty(path);

    private static void CacheAssetPath(string cacheKey, string assetPath) =>
        _assetPathCache[cacheKey] = assetPath;

    private static T LoadAndCacheAsset<T>(string cacheKey, string assetPath) where T : UnityEngine.Object
    {
        T asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(assetPath);
        if (asset != null) _assetCache[cacheKey] = asset;
        return asset;
    }

    private static string FindAssetPath(string path, string name, string typeName)
    {
        string filter = $"{name} t:{typeName}";
        string[] guids = UnityEditor.AssetDatabase.FindAssets(filter);
        string normalizedPath = string.IsNullOrEmpty(path) ? null : path.Replace("\\", "/");
        foreach (string guid in guids)
        {
            string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            if (normalizedPath != null && !assetPath.Replace("\\", "/").Contains(normalizedPath)) continue;
            return assetPath;
        }
        return null;
    }

    #endregion
#endif
}
