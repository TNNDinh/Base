#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditorInternal;

public class PowerRename : EditorWindow
{
    private string prefix = "";
    private string suffix = "";
    private int trimStart = 0;
    private int trimEnd = 0;
    private string find = "";
    private string replaceWith = "";

    [MenuItem("Tools/Power Rename")]
    public static void ShowWindow()
    {
        EditorWindow.GetWindow(typeof(PowerRename), false, "Power Rename");
    }

    void OnGUI()
    {
        GUILayout.Label("Power Rename", EditorStyles.boldLabel);

        // Prefix Field
        prefix = EditorGUILayout.TextField("Prefix", prefix);

        // Suffix Field
        suffix = EditorGUILayout.TextField("Suffix", suffix);

        // Trim Fields
        GUILayout.Label("Trim Characters", EditorStyles.boldLabel);
        trimStart = EditorGUILayout.IntField("Trim Start", trimStart);
        trimEnd = EditorGUILayout.IntField("Trim End", trimEnd);

        // Find and Replace Fields
        find = EditorGUILayout.TextField("Find", find);
        replaceWith = EditorGUILayout.TextField("Replace with", replaceWith);

        if (GUILayout.Button("Rename"))
        {
            foreach (Object obj in Selection.objects)
            {
                string newName = obj.name;

                // Find and Replace
                if (!string.IsNullOrEmpty(find))
                {
                    newName = newName.Replace(find, replaceWith);
                }

                // Trim Start
                if (trimStart > 0 && newName.Length > trimStart)
                {
                    newName = newName.Substring(trimStart);
                }

                // Trim End
                if (trimEnd > 0 && newName.Length > trimEnd)
                {
                    newName = newName.Substring(0, newName.Length - trimEnd);
                }

                // Add Prefix and Suffix
                newName = prefix + newName + suffix;

                // Rename GameObjects in the scene
                if (obj is GameObject)
                {
                    GameObject go = obj as GameObject;
                    Undo.RecordObject(go, "Power Rename");
                    go.name = newName;
                }
                // Rename Assets in the project folder
                else if (AssetDatabase.Contains(obj))
                {
                    string path = AssetDatabase.GetAssetPath(obj);
                    AssetDatabase.RenameAsset(path, newName);
                    AssetDatabase.SaveAssets();
                }
            }

            AssetDatabase.Refresh();
        }
    }
}
#endif