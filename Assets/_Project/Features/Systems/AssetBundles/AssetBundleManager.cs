using Assets.Scripts._4.CORE.Frameworks;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.U2D;
#if USE_PAD && UNITY_ANDROID && !UNITY_EDITOR
using Google.Play.AssetDelivery;
#endif

/// <summary>
/// Quản lý AssetBundle theo platform. Chuyển mode bằng Scripting Define Symbols:
///
///   USE_PAD    — Play Asset Delivery (Android device, production)
///   USE_BUNDLE — Local bundle files (Editor khi target Android/iOS, iOS device StreamingAssets, Android device không dùng PAD)
///   (không có) — Resources.Load (fallback nhanh cho mọi platform)
///
/// Để Android/Editor quay về Resources mode: xóa USE_BUNDLE khỏi Player Settings.
///
/// LƯU Ý khi bật bundle mode: đổi tên tất cả thư mục "Resources" thành "Resources_bundle"
/// trong Assets/_Project/Features/** để Unity không pack chúng vào build.
/// Dùng menu: Tools > AssetBundle > Toggle Resources Folders
/// </summary>
public class AssetBundleManager : Singleton<AssetBundleManager>
{
    #region Fields

    private readonly Dictionary<string, AssetBundle> loadedBundles = new();
    private readonly Dictionary<string, UnityEngine.Object> assetCache = new();
    private readonly Dictionary<string, SpriteAtlas> spriteAtlases = new();
    private readonly Dictionary<string, UniTask<bool>> pendingLoads = new();
    private CancellationTokenSource cts;

#if USE_BUNDLE && UNITY_EDITOR
    private static readonly string EditorBundlePath =
        System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "AssetBundles", "Android"));
#endif

    #endregion

    #region Lifecycle

    private void Awake() => cts = new CancellationTokenSource();

    private void OnDestroy()
    {
        cts?.Cancel();
        cts?.Dispose();
        foreach (var kvp in loadedBundles) kvp.Value.Unload(true);
        loadedBundles.Clear();
        assetCache.Clear();
        spriteAtlases.Clear();
    }

    public void CancelAllTasks()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = new CancellationTokenSource();
    }

    public void ResetData()
    {
        foreach (var kvp in loadedBundles) kvp.Value?.Unload(false);
        loadedBundles.Clear();
        assetCache.Clear();
        spriteAtlases.Clear();
        pendingLoads.Clear();
    }

    private CancellationToken ResolveToken(CancellationToken ct) =>
        ct == CancellationToken.None ? cts.Token : ct;

    #endregion

    #region Bundle Registration

    public void RegisterBundle(string bundleName, AssetBundle bundle)
    {
        if (bundle == null) return;
        if (loadedBundles.TryGetValue(bundleName, out var existing))
        {
            if (existing == bundle) return;
            existing.Unload(true);
        }
        loadedBundles[bundleName] = bundle;
        Debug.Log($"[AssetBundleManager] Registered: {bundleName}");
    }

    public AssetBundle GetBundle(string bundleName) =>
        loadedBundles.GetValueOrDefault(bundleName);

    public bool IsBundleLoaded(string bundleName) =>
        loadedBundles.ContainsKey(bundleName);

    // Backward-compat alias used by SplashSceneController
    public bool IsFeatureBundleLoaded(string bundleName) =>
        IsBundleLoaded(bundleName);

    public void UnloadBundle(string bundleName, bool unloadAllObjects = false)
    {
        if (!loadedBundles.TryGetValue(bundleName, out var bundle)) return;
        bundle.Unload(unloadAllObjects);
        loadedBundles.Remove(bundleName);
        spriteAtlases.Remove(bundleName);
        if (unloadAllObjects) assetCache.Clear();
        Debug.Log($"[AssetBundleManager] Unloaded: {bundleName}");
    }

    #endregion

    #region Bundle Loading (on-demand)

    /// <summary>
    /// Load bundle theo tên. Các caller đồng thời cùng bundle dùng chung một task.
    /// Mode được quyết định bởi define symbols — xem class summary.
    /// </summary>
    public async UniTask<bool> LoadBundleAsync(string bundleName, IProgress<float> onProgress = null,
        CancellationToken cancellationToken = default)
    {
        var token = ResolveToken(cancellationToken);
        if (loadedBundles.ContainsKey(bundleName)) return true;
        if (pendingLoads.TryGetValue(bundleName, out var pending)) return await pending;

        var tcs = new UniTaskCompletionSource<bool>();
        pendingLoads[bundleName] = tcs.Task;

        bool success = false;
        try
        {
#if USE_PAD && UNITY_ANDROID && !UNITY_EDITOR
            success = await LoadBundlePAD(bundleName, onProgress, token);
#elif USE_BUNDLE
            success = await LoadBundleFromFile(bundleName, onProgress, token);
#else
            // Resources fallback mode: không cần load bundle
            success = true;
#endif
            if (success) await LoadSpriteAtlas(bundleName, token);
        }
        finally
        {
            pendingLoads.Remove(bundleName);
            tcs.TrySetResult(success);
        }

        return success;
    }

#if USE_BUNDLE
    private async UniTask<bool> LoadBundleFromFile(string bundleName, IProgress<float> onProgress,
        CancellationToken ct)
    {
#if UNITY_EDITOR
        string path = System.IO.Path.Combine(EditorBundlePath, bundleName.ToLower());
#else
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, bundleName.ToLower());
#endif
        if (!System.IO.File.Exists(path))
        {
            Debug.LogWarning($"[AssetBundleManager] Bundle not found: {path}");
            return false;
        }

        var req = AssetBundle.LoadFromFileAsync(path);
        while (!req.isDone)
        {
            ct.ThrowIfCancellationRequested();
            onProgress?.Report(req.progress);
            await UniTask.Yield(ct);
        }

        if (req.assetBundle != null)
        {
            RegisterBundle(bundleName, req.assetBundle);
            return true;
        }

        Debug.LogWarning($"[AssetBundleManager] Failed to load bundle: {bundleName}");
        return false;
    }
#endif

#if USE_PAD && UNITY_ANDROID && !UNITY_EDITOR
    private async UniTask<bool> LoadBundlePAD(string bundleName, IProgress<float> onProgress, CancellationToken ct)
    {
        var req = PlayAssetDelivery.RetrieveAssetBundleAsync(bundleName.ToLower());
        while (!req.IsDone)
        {
            ct.ThrowIfCancellationRequested();

            if (req.Status == AssetDeliveryStatus.WaitingForWifi)
            {
                var confirm = PlayAssetDelivery.ShowCellularDataConfirmation();
                while (!confirm.IsDone) await UniTask.Yield(ct);
                while (req.Status == AssetDeliveryStatus.WaitingForWifi) await UniTask.Yield(ct);
                continue;
            }

            if (req.Status == AssetDeliveryStatus.Failed)
            {
                Debug.LogWarning($"[AssetBundleManager] PAD failed '{bundleName}': {req.Error}");
                return false;
            }

            if (req.Status == AssetDeliveryStatus.Retrieving)
                onProgress?.Report(req.DownloadProgress);

            await UniTask.Yield(ct);
        }

        if (req.Status == AssetDeliveryStatus.Available)
        {
            RegisterBundle(bundleName, req.AssetBundle);
            return true;
        }

        Debug.LogWarning($"[AssetBundleManager] PAD failed '{bundleName}': {req.Error}");
        return false;
    }
#endif

    private async UniTask LoadSpriteAtlas(string bundleName, CancellationToken ct)
    {
        var bundle = GetBundle(bundleName);
        if (bundle == null) return;

        string atlasName = $"{bundleName}_atlas";
        var req = bundle.LoadAssetAsync<SpriteAtlas>(atlasName);
        await req.ToUniTask(cancellationToken: ct);
        if (req.asset is SpriteAtlas atlas) { spriteAtlases[bundleName] = atlas; return; }

        string fallback = Array.Find(bundle.GetAllAssetNames(),
            n => n.IndexOf("atlas", StringComparison.OrdinalIgnoreCase) >= 0);
        if (fallback == null) return;

        var fr = bundle.LoadAssetAsync<SpriteAtlas>(fallback);
        await fr.ToUniTask(cancellationToken: ct);
        if (fr.asset is SpriteAtlas fa) spriteAtlases[bundleName] = fa;
    }

    #endregion

    #region Asset Retrieval

    /// <summary>Load asset từ bundle cụ thể theo tên asset.</summary>
    public T GetAssetFromBundle<T>(string bundleName, string assetName) where T : UnityEngine.Object
    {
        if (string.IsNullOrEmpty(bundleName)) return GetAssetFromAnyBundle<T>(assetName);

        string cacheKey = $"{bundleName}|{assetName}|{typeof(T).Name}";
        if (assetCache.TryGetValue(cacheKey, out var cached)) return cached as T;

        var bundle = GetBundle(bundleName);
        if (bundle == null) return null;

        T asset = null;
        if (typeof(Component).IsAssignableFrom(typeof(T)))
        {
            var go = bundle.LoadAsset<GameObject>(assetName);
            if (go != null) asset = go.GetComponent<T>();
        }

        if (asset == null) asset = bundle.LoadAsset<T>(assetName);
        if (asset == null && typeof(T) == typeof(Sprite))
            asset = FindSpriteInBundle(bundle, bundleName, assetName) as T;

        if (asset != null) { assetCache[cacheKey] = asset; return asset; }

        Debug.LogWarning($"[AssetBundleManager] {typeof(T).Name} '{assetName}' not found in '{bundleName}'");
        return null;
    }

    /// <summary>Load asset từ bundle cụ thể theo đường dẫn đầy đủ.</summary>
    public T GetAssetFromBundleByPath<T>(string bundleName, string assetPath) where T : UnityEngine.Object
    {
        if (string.IsNullOrEmpty(bundleName) || string.IsNullOrEmpty(assetPath)) return null;

        string cacheKey = $"{bundleName}_{assetPath}";
        if (assetCache.TryGetValue(cacheKey, out var cached)) return cached as T;

        var bundle = GetBundle(bundleName);
        if (bundle == null) return null;

        string path = assetPath.ToLowerInvariant();
        T asset = bundle.LoadAsset<T>(path);

        if (asset == null && typeof(T) == typeof(Sprite))
        {
            var subs = bundle.LoadAssetWithSubAssets<UnityEngine.Object>(path);
            if (subs != null)
                foreach (var o in subs)
                    if (o is Sprite sp) { asset = sp as T; break; }
        }

        if (asset != null) { assetCache[cacheKey] = asset; return asset; }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        Debug.LogWarning(
            $"[AssetBundleManager] \"{assetPath}\" not found in bundle '{bundleName}'\n" +
            $"Assets:\n{string.Join("\n", bundle.GetAllAssetNames())}");
#endif
        return null;
    }

    /// <summary>Tìm asset theo tên trong tất cả bundle đã load.</summary>
    public T GetAssetFromAnyBundle<T>(string assetName) where T : UnityEngine.Object
    {
        if (assetCache.TryGetValue(assetName, out var cached)) return cached as T;

        foreach (var kvp in loadedBundles)
        {
            T asset = kvp.Value.LoadAsset<T>(assetName);
            if (asset == null && typeof(T) == typeof(Sprite))
                asset = FindSpriteInBundle(kvp.Value, kvp.Key, assetName) as T;

            if (asset != null) { assetCache[assetName] = asset; return asset; }
        }

        return null;
    }

    // Alias dùng bởi ResLoader
    public T GetAssetFromDownloadedBundle<T>(string assetName) where T : UnityEngine.Object =>
        GetAssetFromAnyBundle<T>(assetName);

    private Sprite FindSpriteInBundle(AssetBundle bundle, string bundleName, string spriteName)
    {
        string nameNoExt = System.IO.Path.GetFileNameWithoutExtension(spriteName);

        var subs = bundle.LoadAssetWithSubAssets<Sprite>(nameNoExt);
        if (subs != null && subs.Length > 0)
            foreach (var s in subs)
                if (s != null && s.name == spriteName) return s;

        foreach (var sprite in bundle.LoadAllAssets<Sprite>())
            if (sprite != null && sprite.name == spriteName) return sprite;

        if (spriteAtlases.TryGetValue(bundleName, out var atlas))
            return atlas.GetSprite(nameNoExt);

        return null;
    }

    #endregion

    #region Batch Retrieval

    public T[] GetAllAssetsFromBundle<T>(string bundleName, string assetName = null) where T : UnityEngine.Object
    {
        var bundle = GetBundle(bundleName);
        if (bundle == null)
        {
            Debug.LogWarning($"[AssetBundleManager] Bundle not loaded: {bundleName}");
            return Array.Empty<T>();
        }
        return bundle.LoadAllAssets<T>();
    }

    public T[] GetAllAssetsByNamePrefix<T>(string namePrefix) where T : UnityEngine.Object
    {
        var results = new List<T>();
        string lower = namePrefix.ToLowerInvariant();
        foreach (var kvp in loadedBundles)
            foreach (var asset in kvp.Value.LoadAllAssets<T>())
                if (asset != null && asset.name.ToLowerInvariant().StartsWith(lower))
                    results.Add(asset);
        return results.ToArray();
    }

    public T[] GetAllAssetsByNamePrefix<T>(string bundleName, string namePrefix) where T : UnityEngine.Object
    {
        var bundle = GetBundle(bundleName);
        if (bundle == null)
        {
            Debug.LogWarning($"[AssetBundleManager] Bundle not loaded: {bundleName}");
            return Array.Empty<T>();
        }
        var results = new List<T>();
        string lower = namePrefix.ToLowerInvariant();
        foreach (var asset in bundle.LoadAllAssets<T>())
            if (asset != null && asset.name.ToLowerInvariant().StartsWith(lower))
                results.Add(asset);
        return results.ToArray();
    }

    public GameObject[] LoadAllPrefabsFromBundleByPath(string bundleName, string pathPrefixLowercase)
    {
        var bundle = GetBundle(bundleName);
        if (bundle == null)
        {
            Debug.LogWarning($"[AssetBundleManager] Bundle not loaded: {bundleName}");
            return Array.Empty<GameObject>();
        }
        var result = new List<GameObject>();
        foreach (var name in bundle.GetAllAssetNames())
        {
            if (!name.StartsWith(pathPrefixLowercase) || !name.EndsWith(".prefab")) continue;
            var prefab = bundle.LoadAsset<GameObject>(name);
            if (prefab != null) result.Add(prefab);
        }
        return result.ToArray();
    }

    #endregion

    #region Sprite Atlas

    public Sprite GetSprite(string bundleName, string spriteName)
    {
        if (!spriteAtlases.TryGetValue(bundleName, out var atlas)) return null;
        return atlas.GetSprite(spriteName);
    }

    #endregion

    #region Cache

    public void ClearAllCaches()
    {
        assetCache.Clear();
        spriteAtlases.Clear();
        Resources.UnloadUnusedAssets();
        GC.Collect();
    }

    #endregion

#if UNITY_EDITOR
    /// <summary>Load bundle từ StreamingAssets (Editor utility).</summary>
    public bool LoadBundleFromStreamingAssets(string bundleName)
    {
        if (loadedBundles.ContainsKey(bundleName)) return true;
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, bundleName);
        if (!System.IO.File.Exists(path)) return false;
        var bundle = AssetBundle.LoadFromFile(path);
        if (bundle != null) { RegisterBundle(bundleName, bundle); return true; }
        return false;
    }
#endif
}

#region Custom Bundle Conversions

public static class ThemeTypeExtensions
{
    /// <summary>Chuyển ThemeType enum sang tên bundle tương ứng (Scene_01 → "scene_1").</summary>
    public static string ToBundleName(this ThemeType theme)
    {
        var s = theme.ToString();
        int idx = s.IndexOf('_');
        if (idx < 0) return s.ToLower();
        string prefix = s.Substring(0, idx).ToLower();
        int num = int.Parse(s.Substring(idx + 1));
        return $"{prefix}_{num}";
    }
}

#endregion
