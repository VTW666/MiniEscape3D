using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Automatically opens the game scene when the editor starts or scripts reload,
/// so opening the project lands directly in the playable escape room.
/// </summary>
[InitializeOnLoad]
public static class OpenGameSceneOnLoad
{
    private const string ScenePath = "Assets/Scenes/EscapeRoom.unity";
    private const string PrefKey = "MiniEscape3D.AutoOpenedScene";

    static OpenGameSceneOnLoad()
    {
        EditorApplication.delayCall += TryOpenScene;
    }

    private static void TryOpenScene()
    {
        // Only once per editor session.
        if (SessionState.GetBool(PrefKey, false)) return;

        var active = EditorSceneManager.GetActiveScene();
        if (!string.IsNullOrEmpty(active.path) && active.path == ScenePath)
        {
            SessionState.SetBool(PrefKey, true);
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
        {
            Debug.LogWarning("[MiniEscape3D] Scene not found: " + ScenePath);
            return;
        }

        bool proceed = EditorUtility.DisplayDialog(
            "Mini Escape 3D",
            "Open the game scene (EscapeRoom.unity)?\n\nThis is the playable escape room. The current scene is just an empty default scene.",
            "Open Game Scene", "Stay Here");

        if (proceed)
        {
            if (active.isDirty)
                EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[MiniEscape3D] Opened game scene: " + ScenePath);
        }

        SessionState.SetBool(PrefKey, true);
    }
}
