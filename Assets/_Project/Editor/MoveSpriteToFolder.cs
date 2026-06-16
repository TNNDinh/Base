using UnityEngine;
using UnityEditor;
using System.IO;

public class MoveAssetToRacFolder : Editor
{
    private const string targetFolder = "Assets/_Project/Visual/ArtAsset/UI/Common/Rac";

    // Right-click menu – HOẠT ĐỘNG VỚI MỌI FILE (.psd, .png, .jpg...)
    [MenuItem("Assets/Di chuyển đến Folder Rac", priority = 25)]
    private static void MoveToRacFolder()
    {
        MoveAssetsStatic();
    }

    [MenuItem("Assets/Di chuyển đến Folder Rac", true)]
    private static bool ValidateMoveToRacFolder()
    {
        if (Selection.objects.Length == 0) return false;
        foreach (var obj in Selection.objects)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            if (!string.IsNullOrEmpty(path) && !AssetDatabase.IsValidFolder(path))
            {
                string ext = Path.GetExtension(path).ToLower();
                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".tga" || ext == ".psd" || ext == ".psb" || ext == ".mat")
                    return true;
            }
        }
        return false;
    }

    private static void MoveAssetsStatic()
    {
        if (!AssetDatabase.IsValidFolder(targetFolder))
        {
            EditorUtility.DisplayDialog("Lỗi", $"Folder không tồn tại:\n{targetFolder}\nTạo folder trước đi bro!", "OK");
            return;
        }

        int success = 0, skip = 0, fail = 0;

        foreach (var obj in Selection.objects)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            if (string.IsNullOrEmpty(path) || AssetDatabase.IsValidFolder(path)) continue;

            string fileName = Path.GetFileName(path);
            string newPath = targetFolder + "/" + fileName;

            if (path == newPath)
            {
                skip++;
                continue;
            }

            if (AssetDatabase.AssetPathExists(newPath))
            {
                bool overwrite = EditorUtility.DisplayDialog("Trùng tên", 
                    $"File {fileName} đã tồn tại ở folder Rac. Ghi đè không?", "Có", "Không");
                if (!overwrite) continue;

                AssetDatabase.DeleteAsset(newPath);
            }

            string error = AssetDatabase.MoveAsset(path, newPath);
            if (string.IsNullOrEmpty(error))
                success++;
            else
            {
                Debug.LogError($"Lỗi di chuyển {fileName}: {error}");
                fail++;
            }
        }

        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Xong!", 
            $"Thành công: {success}\nĐã ở đúng chỗ: {skip}\nLỗi: {fail}", "OK");
    }
}