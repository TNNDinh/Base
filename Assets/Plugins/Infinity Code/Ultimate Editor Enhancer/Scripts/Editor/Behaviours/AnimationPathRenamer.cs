using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class AnimationPathRenamer : EditorWindow
{
    public List<AnimationClip> animationClips = new List<AnimationClip>();
    public string oldPath;
    public string newPath;
    private Vector2 scrollPos;

    [MenuItem("Tools/Batch Rename Animation Paths")]
    public static void ShowWindow()
    {
        GetWindow<AnimationPathRenamer>("Batch Rename Animation Paths");
    }

    private void OnGUI()
    {
        GUILayout.Label("Rename Animation Paths", EditorStyles.boldLabel);

        if (GUILayout.Button("Add Animation Clip"))
        {
            animationClips.Add(null); // Add a null entry to the list for the user to populate
        }

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        for (int i = 0; i < animationClips.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            animationClips[i] = (AnimationClip)EditorGUILayout.ObjectField(animationClips[i], typeof(AnimationClip), false);

            if (GUILayout.Button("Remove", GUILayout.Width(60)))
            {
                animationClips.RemoveAt(i); // Remove clip from the list
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();

        oldPath = EditorGUILayout.TextField("Old Path", oldPath);
        newPath = EditorGUILayout.TextField("New Path", newPath);

        if (GUILayout.Button("Rename Paths"))
        {
            RenameAnimationPaths();
        }
    }

    private void RenameAnimationPaths()
    {
        if (animationClips.Count == 0 || string.IsNullOrEmpty(oldPath) || string.IsNullOrEmpty(newPath))
        {
            Debug.LogWarning("Please provide all fields and add at least one animation clip.");
            return;
        }

        foreach (var animationClip in animationClips)
        {
            if (animationClip == null) continue;

            var serializedClip = new SerializedObject(animationClip);
            var bindings = AnimationUtility.GetCurveBindings(animationClip);

            foreach (var binding in bindings)
            {
                if (binding.path.Contains(oldPath))
                {
                    var curve = AnimationUtility.GetEditorCurve(animationClip, binding);
                    var newBinding = binding;
                    newBinding.path = binding.path.Replace(oldPath, newPath);

                    AnimationUtility.SetEditorCurve(animationClip, binding, null); // Remove old curve
                    AnimationUtility.SetEditorCurve(animationClip, newBinding, curve); // Add new curve
                }
            }

            serializedClip.ApplyModifiedProperties();
            Debug.Log($"Animation paths renamed in {animationClip.name}.");
        }
    }
}
