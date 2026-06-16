using UnityEditor;
using UnityEngine;

//[CustomEditor(typeof(TextSpawner))]
public class TextSpawnerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        //TextSpawner spawner = (TextSpawner)target;

        GUILayout.Space(10);
        EditorGUILayout.HelpBox("Preview and test TextSpawner directly in Edit Mode.", MessageType.Info);

        if (GUILayout.Button("Preview Text"))
        {
            //spawner.PreviewInEditor();
        }

        if (GUILayout.Button("Clear Preview"))
        {
            // for (int i = spawner.transform.childCount - 1; i >= 0; i--)
            //     DestroyImmediate(spawner.transform.GetChild(i).gameObject);
        }
    }
}
