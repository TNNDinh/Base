#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class AssetExportWindow : OdinEditorWindow
{
    public Object[] assetList;

    [MenuItem("Tools/Asset Export Window")]
    public static void ShowWindow()
    {
        // Hiển thị cửa sổ
        GetWindow<AssetExportWindow>().Show();
    }

    // private void OnGUI()
    // {
    //     // // Hiển thị danh sách tài nguyên
    //     // GUILayout.Label("Asset List", EditorStyles.boldLabel);
    //     // assetList = EditorGUILayout.ObjectField("Select Assets", assetList, typeof(Object), true) as Object[];
    //
    //     // Nút Export
    //     if (GUILayout.Button("Export"))
    //     {
    //         // Xử lý logic xuất tài nguyên ở đây
    //         ExportAssets();
    //     }
    // }

    [Button]
    private void ExportAssets()
    {
        if (assetList != null && assetList.Length > 0)
        {
            // Tên file package
            string packageName = "ExportedAssets";

            // Đường dẫn tuyệt đối đến thư mục Assets
            string absolutePath = Application.dataPath;

            // Tạo danh sách đối tượng tài nguyên

            var assets = new List<string>();
            foreach (var asset in assetList)
            {
                assets.Add(AssetDatabase.GetAssetPath(asset));
            }

            AssetDatabase.ExportPackage(assets.ToArray(), packageName + ".unitypackage", ExportPackageOptions.Recurse);
            Debug.Log("Exported assets to: " + packageName + ".unitypackage");
        }
        else
        {
            Debug.LogWarning("No assets selected for export.");
        }
    }
}
#endif