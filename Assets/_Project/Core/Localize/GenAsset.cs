using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts._4.CORE.Extensions;
using MergeTwo.CsvTools;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

#if UNITY_EDITOR
public static class GenAsset
{
    public static object GenConfig(string nameCsv, string path, Type classCollection, Type classData)
    {
        try
        {
            var assetPath = path.Replace("Csv", "Resources");
            var assetFile = assetPath + nameCsv.Replace(".csv", ".asset");
            Utils.CreateDirectory(assetPath);

            var content = AssetDatabase.LoadAssetAtPath<TextAsset>(path + nameCsv).text;

            if (classCollection == null || classData == null)
            {
                Debug.LogError("Chưa tạo class hoặc tên sai format");
            }

            return GenAsset.Gen(assetFile, content, classCollection, classData);
        }
        catch (Exception e)
        {
            Debug.LogError($"{path + nameCsv}");
            throw;
        }
    }

    public static Object Gen(string path, string data, Type classCollection, Type classData)
    {
        var gm = AssetDatabase.LoadAssetAtPath(path, classCollection);

        if (gm == null)
        {
            gm = ScriptableObject.CreateInstance(classCollection);
            AssetDatabase.CreateAsset(gm, path);
        }

        var type = classData;
        var field = gm.GetType().GetField("dataGroups",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var method = gm.GetType().GetMethod("Convert");

        if (field != null)
        {
            field.SetValue(gm, CsvReader.Deserialize(data, type, path));

            method?.Invoke(gm, null);

            if (field.IsPrivate) field.SetValue(gm, null);
        }

        EditorUtility.SetDirty(gm);
        AssetDatabase.SaveAssets();

        return gm;
    }

    private static bool IsValidKeyFormat(string key)
    {
        return key.Equals(key.ToLower());
    }
}
#endif