#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class PrePlaySceneReloader
{

    static PrePlaySceneReloader()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            var scene = SceneManager.GetActiveScene();

            EditorSceneManager.OpenScene(scene.path);
        }
    }

}
#endif