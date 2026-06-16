#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditorInternal;

namespace CustomTools
{
    public class AnimationClipAdderWindow : EditorWindow
    {
        private AnimatorOverrideController animatorOverrideController;
        [SerializeField]
        private List<AnimationClip> animationClips = new List<AnimationClip>();
        private ReorderableList reorderableList;

        // New variable to store the number of characters to skip
        private int charactersToSkip = 4; 

        [MenuItem("Tools/Animation Clip Adder")]
        public static void ShowWindow()
        {
            EditorWindow.GetWindow(typeof(AnimationClipAdderWindow), false, "Animation Clip Adder");
        }

        private void OnEnable()
        {
            // Initialize the reorderable list
            reorderableList = new ReorderableList(animationClips, typeof(AnimationClip), true, true, true, true);

            reorderableList.drawHeaderCallback = (Rect rect) =>
            {
                EditorGUI.LabelField(rect, "Animation Clips");
            };

            reorderableList.drawElementCallback = (Rect rect, int index, bool isActive, bool isFocused) =>
            {
                animationClips[index] = (AnimationClip)EditorGUI.ObjectField(
                    new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
                    animationClips[index],
                    typeof(AnimationClip),
                    false
                );
            };

            reorderableList.onAddCallback = (ReorderableList list) =>
            {
                animationClips.Add(null);
            };

            reorderableList.onRemoveCallback = (ReorderableList list) =>
            {
                animationClips.RemoveAt(list.index);
            };

            // Custom drag and drop handling for multi-clip support
            reorderableList.onCanAddCallback = (ReorderableList list) => false; // Disable built-in add button
        }

        void OnGUI()
        {
            GUILayout.Label("Add Animation Clips to Animator Override Controller", EditorStyles.boldLabel);

            // Draw the AnimatorOverrideController field
            animatorOverrideController = (AnimatorOverrideController)EditorGUILayout.ObjectField(
                "Animator Override Controller", animatorOverrideController, typeof(AnimatorOverrideController), false);

            // Draw the ReorderableList
            reorderableList.DoLayoutList();

            // Input field for specifying how many characters to skip
            charactersToSkip = EditorGUILayout.IntField("Characters to Skip", charactersToSkip);

            // Custom drag-and-drop for multi-animation clip support
            HandleDragAndDrop();

            // Button to trigger the AddAnimations function
            if (GUILayout.Button("Add Animations to AnimatorOverrideController"))
            {
                AddAnimations();
            }

            // Button to clear the animation clips list
            if (GUILayout.Button("Clear Animation Clips"))
            {
                ClearAnimationClips();
            }
        }

        private void HandleDragAndDrop()
        {
            Event evt = Event.current;
            Rect dropArea = GUILayoutUtility.GetRect(0f, 50f, GUILayout.ExpandWidth(true));
            GUI.Box(dropArea, "Drag & Drop Animation Clips Here", EditorStyles.helpBox);

            switch (evt.type)
            {
                case EventType.DragUpdated:
                case EventType.DragPerform:
                    if (!dropArea.Contains(evt.mousePosition))
                        return;

                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                    if (evt.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();

                        foreach (Object draggedObject in DragAndDrop.objectReferences)
                        {
                            if (draggedObject is AnimationClip clip)
                            {
                                animationClips.Add(clip);
                            }
                        }

                        // Mark the object as changed and repaint the window
                        GUI.changed = true;
                        Repaint();
                    }
                    break;
            }
        }

        // Method to add the animation clips to the AnimatorOverrideController with custom name matching
        private void AddAnimations()
        {
            if (animatorOverrideController == null)
            {
                Debug.LogError("AnimatorOverrideController is not assigned.");
                return;
            }

            if (animationClips.Count == 0)
            {
                Debug.LogWarning("No AnimationClips added.");
                return;
            }

            // Get all original clips from the AnimatorOverrideController
            List<KeyValuePair<AnimationClip, AnimationClip>> overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            animatorOverrideController.GetOverrides(overrides);

            // Create a dictionary for faster lookup by animation name
            Dictionary<string, AnimationClip> originalClips = new Dictionary<string, AnimationClip>();
            foreach (var pair in overrides)
            {
                originalClips[pair.Key.name] = pair.Key;
            }

            // Add the animation clips to the override list by matching their names to the original clip names
            foreach (AnimationClip clip in animationClips)
            {
                if (clip == null)
                {
                    Debug.LogWarning("Null AnimationClip found in the list.");
                    continue;
                }

                // Ignore the number of characters specified in charactersToSkip and normalize the string (lowercase and trim spaces)
                string modifiedClipName = clip.name.Substring(Mathf.Min(charactersToSkip, clip.name.Length)).Trim().ToLower();

                bool found = false;
                foreach (var pair in overrides)
                {
                    // Normalize the original clip name (lowercase and trim spaces)
                    string originalClipName = pair.Key.name.Trim().ToLower();

                    // Compare the modified clip name with the original clip name
                    if (modifiedClipName == originalClipName)
                    {
                        animatorOverrideController[pair.Key] = clip;
                        Debug.Log($"Added animation '{clip.name}' as an override for '{pair.Key.name}'.");
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Debug.LogWarning($"No matching original animation found for '{clip.name}' in AnimatorOverrideController.");
                }
            }

            // Apply the changes
            AssetDatabase.SaveAssets();
            Debug.Log("Animation clips added successfully!");
        }

        // Method to clear the animation clips list
        private void ClearAnimationClips()
        {
            animationClips.Clear();
            Debug.Log("Animation clips list cleared.");
        }
    }
}
#endif
