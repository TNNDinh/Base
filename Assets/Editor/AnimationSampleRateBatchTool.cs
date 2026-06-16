using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class AnimationSampleRateBatchTool : EditorWindow
{
    private int newSampleRate = 60;

    [MenuItem("Tools/Batch Edit Animation Sample Rate")]
    static void OpenWindow()
    {
        GetWindow<AnimationSampleRateBatchTool>("Animation Sample Rate Tool");
    }

    void OnGUI()
    {
        GUILayout.Label("Batch Edit Animation Sample Rate", EditorStyles.boldLabel);
        newSampleRate = EditorGUILayout.IntField("New Sample Rate", newSampleRate);

        if (GUILayout.Button("Apply to Selected Animation Clips"))
        {
            ApplySampleRateToSelected();
        }
    }

    void ApplySampleRateToSelected()
    {
        var selected = Selection.GetFiltered<AnimationClip>(SelectionMode.DeepAssets);
        int count = 0;

        foreach (var clip in selected)
        {
            if (clip == null) continue;

            string path = AssetDatabase.GetAssetPath(clip);
            var so = new SerializedObject(clip);
            var sampleRateProp = so.FindProperty("m_SampleRate");

            if (sampleRateProp != null)
            {
                sampleRateProp.floatValue = newSampleRate;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(clip);
                count++;
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Updated sample rate of {count} AnimationClip(s) to {newSampleRate}.");
    }
}
