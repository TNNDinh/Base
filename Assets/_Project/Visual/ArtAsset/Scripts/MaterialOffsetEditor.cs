#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class MaterialOffsetEditor : EditorWindow
{
    private string folderPath = "Assets/Materials"; // Đường dẫn mặc định tới folder chứa material
    private float xValue = 1.0f; // Giá trị X mặc định
    private bool selectAll = false; // Trạng thái của checkbox "Select All"
    private Dictionary<Material, bool> materialSelection = new Dictionary<Material, bool>(); // Lưu trạng thái chọn của từng material
    private Vector2 scrollPosition; // Vị trí cuộn cho danh sách material

    [MenuItem("Tools/Material Offset Editor")]
    public static void ShowWindow()
    {
        GetWindow<MaterialOffsetEditor>("Material Offset Editor");
    }

    private void OnGUI()
    {
        GUILayout.Label("Material Offset Editor", EditorStyles.boldLabel);

        // Field để nhập đường dẫn folder
        folderPath = EditorGUILayout.TextField("Folder Path", folderPath);
        if (GUILayout.Button("Load Materials"))
        {
            LoadMaterials();
        }

        // Checkbox "Select All"
        bool newSelectAll = EditorGUILayout.Toggle("Select All", selectAll);
        if (newSelectAll != selectAll)
        {
            selectAll = newSelectAll;
            // Sao chép khóa vào mảng tạm để tránh lỗi khi thay đổi collection
            Material[] keys = new Material[materialSelection.Keys.Count];
            materialSelection.Keys.CopyTo(keys, 0);
            foreach (var material in keys)
            {
                materialSelection[material] = selectAll;
            }
        }

        // Hiển thị số lượng material đang được chọn
        int selectedCount = materialSelection.Values.Count(v => v);
        GUILayout.Label($"Đã chọn: {selectedCount}/{materialSelection.Count} material");

        // Hiển thị danh sách material với checkbox
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        // Sao chép các khóa vào một mảng tạm thời
        Material[] toggleKeys = new Material[materialSelection.Keys.Count];
        materialSelection.Keys.CopyTo(toggleKeys, 0);

        // Tạo một dictionary tạm thời để lưu các thay đổi
        var changes = new Dictionary<Material, bool>();

        // Lặp qua mảng tạm thời
        foreach (var material in toggleKeys)
        {
            bool currentValue = materialSelection[material];
            bool newValue = EditorGUILayout.Toggle(material.name, currentValue);
            if (newValue != currentValue)
            {
                changes[material] = newValue;
            }
        }

        // Áp dụng các thay đổi sau khi lặp
        foreach (var change in changes)
        {
            materialSelection[change.Key] = change.Value;
        }

        EditorGUILayout.EndScrollView();

        // Field để nhập số X
        xValue = EditorGUILayout.FloatField("X Value", xValue);

        // Button Execute
        if (GUILayout.Button("Execute"))
        {
            ExecuteOffsetUpdate();
        }
    }

    private void LoadMaterials()
    {
        materialSelection.Clear();
        string[] guids = AssetDatabase.FindAssets("t:Material", new[] { folderPath });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                materialSelection.Add(material, false);
            }
        }
        if (materialSelection.Count == 0)
        {
            Debug.LogWarning("Không tìm thấy material nào trong folder hoặc không có material nào dùng shader Universal Render Pipeline/Unlit.");
        }
    }

    private void ExecuteOffsetUpdate()
    {
        if (xValue == 0)
        {
            Debug.LogError("Giá trị X không thể bằng 0.");
            return;
        }

        foreach (var kvp in materialSelection)
        {
            if (kvp.Value) // Nếu material được chọn
            {
                Material material = kvp.Key;
                string materialName = material.name;

                string numberPart = Regex.Match(materialName, @"\d+").Value;
                if (!string.IsNullOrEmpty(numberPart))
                {
                    int number = int.Parse(numberPart);
                    float newOffsetX = number / xValue;

                    Vector2 currentOffset = material.GetVector("_BaseMap_ST");
                    material.SetVector("_BaseMap_ST", new Vector4(currentOffset.x, currentOffset.y, newOffsetX, 0));
                    Debug.Log($"Đã cập nhật Offset X của {material.name} thành {newOffsetX}");
                }
                else
                {
                    Debug.LogWarning($"Không tìm thấy số trong tên material: {materialName}");
                }
            }
        }
        AssetDatabase.SaveAssets(); // Lưu thay đổi
    }
}
#endif