#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts._4.CORE.Extensions
{
    [CustomEditor(typeof(UI_ButtonCustom))]
    public class UI_ButtonCustomEditor : UnityEditor.UI.ButtonEditor
    {
        public override void OnInspectorGUI()
        {
            UI_ButtonCustom component = (UI_ButtonCustom)target;

            base.OnInspectorGUI();

            component.DisableObject =
                (GameObject)EditorGUILayout.ObjectField("Disable Object", component.DisableObject, typeof(GameObject),
                    true);
        }
    }
}
#endif