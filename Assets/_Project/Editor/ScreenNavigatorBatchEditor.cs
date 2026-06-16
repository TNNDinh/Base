using System.IO;
using UnityEngine;
using UnityEditor;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityScreenNavigator.Runtime.Core.Shared;

namespace UnityScreenNavigator.Editor
{
    public class ScreenNavigatorBatchEditor : OdinEditorWindow
    {
        [MenuItem("Tools/Screen Navigator/Batch Editor")]
        private static void OpenWindow()
        {
            GetWindow<ScreenNavigatorBatchEditor>().Show();
        }

        [Title("Settings")]
        [SerializeField, Tooltip("Duration to sync across all assets")]
        private float _duration = 0.3f;

        [SerializeField, Tooltip("Delay to sync across all assets")]
        private float _delay = 0f;

        [SerializeField, Tooltip("Easing type for In animations")]
        private EaseType _easeTypeIn = EaseType.QuarticEaseOut;

        [SerializeField, Tooltip("Easing type for Out animations")]
        private EaseType _easeTypeOut = EaseType.QuarticEaseIn;

        [Header("Alpha Settings")]
        [SerializeField] private float _alphaIn = 1f;
        [SerializeField] private float _alphaOut = 0f;

        [Title("Scale Settings")]
        [BoxGroup("Popup Scale")]
        [SerializeField, LabelText("In")] private float _popupScaleIn = 1f;
        [BoxGroup("Popup Scale")]
        [SerializeField, LabelText("Out")] private float _popupScaleOut = 1f;

        [BoxGroup("Screen Scale")]
        [SerializeField, LabelText("In")] private float _screenScaleIn = 1f;
        [BoxGroup("Screen Scale")]
        [SerializeField, LabelText("Out")] private float _screenScaleOut = 1f;

        [Title("Source")]
        [FolderPath, SerializeField]
        private string _folderPath = "Assets/ThirdParties/ScreenNavigator/Assets/Data";

        [HorizontalGroup("Buttons")]
        [Button(ButtonSizes.Large), GUIColor(0, 1, 0)]
        public void BatchEdit()
        {
            if (!Directory.Exists(_folderPath))
            {
                Debug.LogError($"Folder not found: {_folderPath}");
                return;
            }

            string[] assetGuids = AssetDatabase.FindAssets("t:SimpleTransitionAnimationObject", new[] { _folderPath });
            int modifiedCount = 0;

            foreach (string guid in assetGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<SimpleTransitionAnimationObject>(path);

                if (asset == null) continue;

                string fileName = Path.GetFileNameWithoutExtension(path);
                ApplySettings(asset, fileName);
                modifiedCount++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Batch Edit complete. Modified {modifiedCount} assets.");
        }

        [HorizontalGroup("Buttons")]
        [Button(ButtonSizes.Large), GUIColor(0.2f, 0.8f, 1f)]
        public void Populate()
        {
            if (!Directory.Exists(_folderPath))
            {
                Directory.CreateDirectory(_folderPath);
                AssetDatabase.Refresh();
            }

            string[] prefixes = { "Popup", "Screen" };
            string[] states = { "In", "Out" };
            string[] alignments = { "Left", "Right", "Top", "Bottom", "Mid" };

            int createdCount = 0;

            foreach (var prefix in prefixes)
            {
                foreach (var state in states)
                {
                    foreach (var alignment in alignments)
                    {
                        string fileName = $"{prefix}_{state}_{alignment}";
                        string assetPath = Path.Combine(_folderPath, $"{fileName}.asset");

                        var asset = AssetDatabase.LoadAssetAtPath<SimpleTransitionAnimationObject>(assetPath);
                        if (asset == null)
                        {
                            asset = CreateInstance<SimpleTransitionAnimationObject>();
                            AssetDatabase.CreateAsset(asset, assetPath);
                            createdCount++;
                        }

                        ApplySettings(asset, fileName);
                    }
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Populate complete. Created {createdCount} new assets. All assets updated with current settings.");
        }

        private void ApplySettings(SimpleTransitionAnimationObject asset, string fileName)
        {
            string[] parts = fileName.Split('_');
            if (parts.Length < 3) return;

            string prefix = parts[0].ToLower();
            string state = parts[parts.Length - 2].ToLower(); // In or Out
            string alignmentStr = parts[parts.Length - 1].ToLower(); // Left, Right, Mid, etc.

            SheetAlignment targetAlignment = ParseAlignment(alignmentStr);
            SheetAlignment beforeAlign, afterAlign;
            float beforeAlpha, afterAlpha;
            float beforeScaleVal, afterScaleVal;
            EaseType easeType;

            float configScaleIn = prefix == "popup" ? _popupScaleIn : _screenScaleIn;
            float configScaleOut = prefix == "popup" ? _popupScaleOut : _screenScaleOut;

            if (state == "in")
            {
                beforeAlign = targetAlignment;
                afterAlign = SheetAlignment.Center;
                beforeAlpha = _alphaOut;
                afterAlpha = _alphaIn;
                beforeScaleVal = configScaleOut;
                afterScaleVal = configScaleIn;
                easeType = _easeTypeIn;
            }
            else if (state == "out")
            {
                beforeAlign = SheetAlignment.Center;
                afterAlign = targetAlignment;
                beforeAlpha = _alphaIn;
                afterAlpha = _alphaOut;
                beforeScaleVal = configScaleIn;
                afterScaleVal = configScaleOut;
                easeType = _easeTypeOut;
            }
            else
            {
                return;
            }

            Vector3 beforeScale = new Vector3(beforeScaleVal, beforeScaleVal, beforeScaleVal);
            Vector3 afterScale = new Vector3(afterScaleVal, afterScaleVal, afterScaleVal);

            SerializedObject so = new SerializedObject(asset);
            so.FindProperty("_duration").floatValue = _duration;
            so.FindProperty("_delay").floatValue = _delay;
            so.FindProperty("_easeType").enumValueIndex = (int)easeType;
            so.FindProperty("_beforeAlignment").enumValueIndex = (int)beforeAlign;
            so.FindProperty("_afterAlignment").enumValueIndex = (int)afterAlign;
            so.FindProperty("_beforeAlpha").floatValue = beforeAlpha;
            so.FindProperty("_afterAlpha").floatValue = afterAlpha;
            so.FindProperty("_beforeScale").vector3Value = beforeScale;
            so.FindProperty("_afterScale").vector3Value = afterScale;
            so.ApplyModifiedProperties();

            EditorUtility.SetDirty(asset);
        }

        private SheetAlignment ParseAlignment(string alignmentStr)
        {
            switch (alignmentStr)
            {
                case "left": return SheetAlignment.Left;
                case "right": return SheetAlignment.Right;
                case "top": return SheetAlignment.Top;
                case "bottom": return SheetAlignment.Bottom;
                case "mid":
                case "middle":
                case "center":
                    return SheetAlignment.Center;
                default:
                    Debug.LogWarning($"Unknown alignment: {alignmentStr}");
                    return SheetAlignment.Center;
            }
        }
    }
}
