using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manual editor utility: replaces broken dynamic-font references in the saved
/// scene with the real SimHei TTF. Only runs when invoked from the menu, so it
/// never overwrites the scene unexpectedly on script reload.
/// </summary>
public static class FixSceneFontEditor
{
    private const string ScenePath = "Assets/Scenes/EscapeRoom.unity";
    private const string FontPath = "Assets/Fonts/SimHei.ttf";

    [MenuItem("Tools/Mini Escape 3D/Fix UI Font (permanent)")]
    private static void TryFix()
    {
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null)
        {
            Debug.LogWarning("[MiniEscape3D] SimHei.ttf not imported yet, will retry next reload");
            return;
        }

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        int fixedCount = 0;
        foreach (Text text in Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (text.font != font)
            {
                Undo.RecordObject(text, "Fix UI font");
                text.font = font;
                EditorUtility.SetDirty(text);
                fixedCount++;
            }
        }

        if (fixedCount > 0)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[MiniEscape3D] Permanently fixed font on " + fixedCount + " UI text elements");
        }
        else
        {
            Debug.Log("[MiniEscape3D] All UI text already uses the correct font");
        }
    }
}
