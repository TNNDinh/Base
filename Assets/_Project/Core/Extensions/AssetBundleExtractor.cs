#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;

public class AssetBundleExtractor : EditorWindow
{
    private string inputFolderPath = "";
    private string outputFolderPath = "";

    [MenuItem("Tools/AssetBundle Extractor")]
    public static void ShowWindow()
    {
        GetWindow<AssetBundleExtractor>("AssetBundle Extractor");
    }

    void OnGUI()
    {
        GUILayout.Label("AssetBundle Extractor", EditorStyles.boldLabel);

        GUILayout.Space(10);
        GUILayout.Label("Chọn thư mục chứa AssetBundles:");
        if (GUILayout.Button(string.IsNullOrEmpty(inputFolderPath) ? "Chọn Input Folder" : inputFolderPath))
        {
            string path = EditorUtility.OpenFolderPanel("Chọn thư mục chứa AssetBundles", "", "");
            if (!string.IsNullOrEmpty(path)) inputFolderPath = path;
        }

        GUILayout.Space(10);
        GUILayout.Label("Chọn thư mục để lưu Asset:");
        if (GUILayout.Button(string.IsNullOrEmpty(outputFolderPath) ? "Chọn Output Folder" : outputFolderPath))
        {
            string path = EditorUtility.OpenFolderPanel("Chọn thư mục xuất Asset", "", "");
            if (!string.IsNullOrEmpty(path)) outputFolderPath = path;
        }

        GUILayout.Space(20);
        if (GUILayout.Button("Extract ALL AssetBundles", GUILayout.Height(40)))
        {
            if (string.IsNullOrEmpty(inputFolderPath) || string.IsNullOrEmpty(outputFolderPath))
            {
                EditorUtility.DisplayDialog("Lỗi", "Hãy chọn Input và Output Folder!", "OK");
                return;
            }

            ExtractAssetBundles(inputFolderPath, outputFolderPath);
        }
    }

    private void ExtractAssetBundles(string inputFolder, string outputFolder)
    {
        string[] bundleFiles = Directory.GetFiles(inputFolder, "*", SearchOption.TopDirectoryOnly)
                                        .Where(f => !f.EndsWith(".manifest")).ToArray();

        foreach (string bundlePath in bundleFiles)
        {
            string bundleName = Path.GetFileName(bundlePath);
            string saveDir = Path.Combine(outputFolder, bundleName);
            Directory.CreateDirectory(saveDir);

            var bundle = AssetBundle.LoadFromFile(bundlePath);
            if (bundle == null)
            {
                Debug.LogError($"Không load được AssetBundle: {bundleName}");
                continue;
            }

            string[] assetNames = bundle.GetAllAssetNames();
            Debug.Log($"Extracting {assetNames.Length} assets from {bundleName}");

            foreach (var assetName in assetNames)
            {
                Object asset = bundle.LoadAsset(assetName);
                if (asset != null)
                {
                    string assetFileName = Path.GetFileNameWithoutExtension(assetName);
                    string localPath = Path.Combine(saveDir, assetFileName + ".prefab");

                    if (asset is GameObject)
                        PrefabUtility.SaveAsPrefabAsset((GameObject)asset, localPath);
                    else
                        AssetDatabase.CreateAsset(Object.Instantiate(asset), localPath);
                }
            }

            bundle.Unload(false);
        }

        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Hoàn tất", "Đã extract xong tất cả AssetBundles!", "OK");
    }
}

#endif