using System;
using UnityEngine;
using UnityEditor;
using UnityEngine.Assertions;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.IMGUI.Controls;

namespace AssetBundleBrowser.AssetBundleDataSource
{
    internal class AssetDatabaseABDataSource : ABDataSource
    {
        public static List<ABDataSource> CreateDataSources()
        {
            var op = new AssetDatabaseABDataSource();
            var retList = new List<ABDataSource>();
            retList.Add(op);
            return retList;
        }

        public string Name {
            get {
                return "Default";
            }
        }

        public string ProviderName {
            get {
                return "Built-in";
            }
        }

        public string[] GetAssetPathsFromAssetBundle (string assetBundleName) {
            return AssetDatabase.GetAssetPathsFromAssetBundle(assetBundleName);
        }

        public string GetAssetBundleName(string assetPath) {
            var importer = AssetImporter.GetAtPath(assetPath);
            if (importer == null) {
                return string.Empty;
            }
            var bundleName = importer.assetBundleName;
            if (importer.assetBundleVariant.Length > 0) {
                bundleName = bundleName + "." + importer.assetBundleVariant;
            }
            return bundleName;
        }

        public string GetImplicitAssetBundleName(string assetPath) {
            return AssetDatabase.GetImplicitAssetBundleName (assetPath);
        }

        public string[] GetAllAssetBundleNames() {
            return AssetDatabase.GetAllAssetBundleNames ();
        }

        public bool IsReadOnly() {
            return false;
        }

        public void SetAssetBundleNameAndVariant (string assetPath, string bundleName, string variantName) {
            AssetImporter.GetAtPath(assetPath).SetAssetBundleNameAndVariant(bundleName, variantName);
        }

        public void RemoveUnusedAssetBundleNames() {
            AssetDatabase.RemoveUnusedAssetBundleNames ();
        }

        public bool CanSpecifyBuildTarget { 
            get { return true; } 
        }
        public bool CanSpecifyBuildOutputDirectory { 
            get { return true; } 
        }

        public bool CanSpecifyBuildOptions { 
            get { return true; } 
        }

        public bool BuildAssetBundles (ABBuildInfo info) {
            if(info == null)
            {
                Debug.Log("Error in build");
                return false;
            }

            // Log chi tiết các bundle trước khi build để dễ debug
            var allBundleNames = AssetDatabase.GetAllAssetBundleNames();
            var emptyBundles = new System.Collections.Generic.List<string>();
            foreach (var bundleName in allBundleNames)
            {
                var assets = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);
                if (assets.Length == 0)
                    emptyBundles.Add(bundleName);
            }
            if (emptyBundles.Count > 0)
            {
                Debug.LogWarning("[AssetBundleBrowser] Các bundle sau không có asset nào (sẽ gây lỗi build):\n" + string.Join("\n", emptyBundles));
                Debug.LogWarning("[AssetBundleBrowser] Đang tự động xóa " + emptyBundles.Count + " bundle rỗng...");
                foreach (var emptyBundle in emptyBundles)
                    AssetDatabase.RemoveAssetBundleName(emptyBundle, true);
                AssetDatabase.RemoveUnusedAssetBundleNames();
            }

            Debug.Log("[AssetBundleBrowser] Bắt đầu build " + (allBundleNames.Length - emptyBundles.Count) + " bundle vào: " + info.outputDirectory);

            var buildManifest = BuildPipeline.BuildAssetBundles(info.outputDirectory, info.options, info.buildTarget);
            if (buildManifest == null)
            {
                Debug.LogError("[AssetBundleBrowser] Build thất bại. Kiểm tra Console để biết chi tiết.");
                return false;
            }

            foreach(var assetBundleName in buildManifest.GetAllAssetBundles())
            {
                if (info.onBuild != null)
                {
                    info.onBuild(assetBundleName);
                }
            }
            return true;
        }
    }
}
