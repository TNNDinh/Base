using Assets.Scripts._4.CORE.Modules.CsvReader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using MergeTwo.CsvTools;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR

public class BasePostProcessor : AssetPostprocessor
{
    /// <summary>
    /// Hậu tố class của scriptable object
    /// </summary>
    public const string COLLECTION_SUFFIX = "Collection";

    /// <summary>
    /// Hậu tố của class model
    /// </summary>
    public const string DATA_SUFFIX = "Model";

    public const string FILE_EXTENSION = ".csv";

    static Type FindTypeInAllAssemblies(string typeName)
    {
        Type type = Type.GetType(typeName);
        if (type != null) return type;
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            type = asm.GetType(typeName);
            if (type != null) return type;
        }
        return null;
    }

    /// <summary>
    /// Link csv
    /// </summary>
    public const string CSV_PATH = "_Project/Csv/Collection/";

    /// <summary>
    /// Link csv
    /// </summary>
    public const string CSV_FULL_PATH = "Assets/_Project/Csv/Collection/";

    /// <summary>
    /// Link assets
    /// </summary>
    public const string ASSET_PATH = "_Project/Resources/Collection/";

    /// <summary>
    /// Link assets
    /// </summary>
    public const string ASSET_FULL_PATH = "Assets/_Project/Resources/Collection/";

    /// <summary>
    /// Danh sách các ngoại lệ (dành cho các collection dùng chung 1 model class, phía sau là các dãy ký tự số)
    /// </summary>
    private static List<string> EXCEPTION_LIST = new() { "Skill_", "Passive_", "ItemScaleStage", "LevelReward_", "LevelOrder_", "UnlockFeature_" };

    public static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets,
        string[] movedFromAssetPaths)

    {
        var csvList = importedAssets.Where(x => x.Contains(FILE_EXTENSION) && !x.Contains(" ")).ToArray();

        if (csvList.Length > 0)
        {
            ImportData(csvList, false);
            AssetDatabase.SaveAssets();
            AssetPathGenerate.Generate(ASSET_PATH);
        }
    }

    static void ImportData(string[] importedAssets, bool saveAssets = true, string exceptions = null)
    {
        foreach (string str in importedAssets)
        {
            bool inException = false;
            string stringForRemove = "";

            TextAsset data = AssetDatabase.LoadAssetAtPath<TextAsset>(str);

            var fileNameExtension = Path.GetFileName(str);
            var fileName = Path.GetFileNameWithoutExtension(str);
            var fullPath = str.Replace(CSV_PATH, ASSET_PATH);
            var filePath = Path.GetDirectoryName(fullPath);

            if (fullPath.Contains("LocalizationData"))
            {
                fullPath = fullPath.Replace(".csv", ".asset")
                    .Replace($"/{GameConstant.FolderProject}/Core/Localize/LocalizationData",
                        $"/{GameConstant.FolderProject}/Core/Localize/Resources/LocalizationData");
            }

            foreach (var item in EXCEPTION_LIST)
            {
                if (fileName.StartsWith(item))
                {
                    stringForRemove = fileName.Substring(item.Length, fileName.Length - item.Length);
                    if (Int32.TryParse(stringForRemove, out var result))
                    {
                        inException = true;
                        stringForRemove = "_" + stringForRemove;
                    }
                }
            }

            if (!string.IsNullOrEmpty(filePath))
            {
                if (filePath.Substring(filePath.Length - 1) == @"/")
                {
                    filePath = filePath.Remove(filePath.Length - 1, 1);
                }
            }

            // gen asset
            var assetfile = fullPath.Replace(FILE_EXTENSION, ".asset");

            var collectionName = assetfile.Contains("LocalizationData")
                ? "MergeTwo._Project.Core.Localize.Localization.LanguageData"
                : (inException ? fileName.Replace(stringForRemove, "") : fileName) + COLLECTION_SUFFIX;
            Type classCollection = FindTypeInAllAssemblies(collectionName);

            var className = assetfile.Contains("LocalizationData")
                ? "MergeTwo._Project.Core.Localize.Dictionary.StringIntDictionary"
                : (inException ? fileName.Replace(stringForRemove, "") : fileName) + DATA_SUFFIX;
            var classData = FindTypeInAllAssemblies(className);

            if (classCollection == null)
            {
                Debug.LogWarning($"[CsvImport] Skip '{str}': Collection class '{collectionName}' not found.");
                continue;
            }
            if (classData == null)
            {
                Debug.LogWarning($"[CsvImport] Skip '{str}': Data class '{className}' not found.");
                continue;
            }

            CreateDirectory(filePath);
            GenAsset(assetfile, data, classCollection, classData, saveAssets);
        }
    }

    static void GenAsset(string assetfile, TextAsset data, Type classCollection, Type classData, bool saveAssets = true)
    {
        if (typeof(ICsvCustomData).IsAssignableFrom(classCollection))
        {
            GenCustomAsset(data.text, assetfile, classCollection, saveAssets);
            Debug.Log("Success import asset: " + assetfile);
            return;
        }

        var gm = AssetDatabase.LoadAssetAtPath(assetfile, classCollection);

        if (gm == null)
        {
            gm = ScriptableObject.CreateInstance(classCollection);
            AssetDatabase.CreateAsset(gm, assetfile);
        }

        Type type = classData;
        var fields = gm.GetType()
            .GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        Func<FieldInfo, bool> query = delegate (FieldInfo fieldInfo)
        {
            return fieldInfo.FieldType == classData
                   || fieldInfo.FieldType == classData.MakeArrayType();
        };
        var filledFields = fields.Where(query).ToList();

        var field = filledFields[0];

        if (field == null)
        {
            field = gm.GetType().GetField("dataGroups",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        }

        var value = CsvReader.Deserialize(data.text, type, assetfile);
        try
        {
            field.SetValue(gm, value);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Chỉ có một phần tử, cần sửa lại cấu trúc data của: " + type);
            return;
        }

        var method = gm.GetType().GetMethod("Convert");
        method?.Invoke(gm, null);

        if (field.IsPrivate) field.SetValue(gm, null);

        EditorUtility.SetDirty(gm);
        if (saveAssets) AssetDatabase.SaveAssets();

#if DEBUG_LOG || UNITY_EDITOR
        Debug.Log("Success import asset: " + assetfile);
#endif
    }

    private static void CreateDirectory(string filePath)
    {
        if (Directory.Exists(filePath)) return;
        Directory.CreateDirectory(filePath);
    }

    public static void GenCustomAsset(string data, string assetfile, Type classCollection, bool saveAssets = true)
    {
        var asset = CreateOrLoadAsset(assetfile, classCollection, saveAssets);
        ((ICsvCustomData)asset).ImportData(data);
        EditorUtility.SetDirty((UnityEngine.Object)asset);
        if (saveAssets) AssetDatabase.SaveAssets();
    }

    private static object CreateOrLoadAsset(string assetfile, Type classCollection, bool saveAssets = true)
    {
        var result = AssetDatabase.LoadAssetAtPath(assetfile, classCollection);

        if (result == null)
        {
            if (!File.Exists(Path.GetDirectoryName(assetfile)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(assetfile));
            }

            var instance = ScriptableObject.CreateInstance(classCollection);
            AssetDatabase.CreateAsset(instance, assetfile);
            if (saveAssets)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            return instance;
        }

        return result;
    }
}
#endif