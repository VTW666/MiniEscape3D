using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runtime fix: replaces blank UI text (caused by a lost dynamic-font asset)
/// with the real SimHei TTF bundled in Resources. Runs automatically in play mode.
/// </summary>
public class FixUIFont : MonoBehaviour
{
    private void Awake()
    {
        Font font = Resources.Load<Font>("SimHei");
        if (font == null)
        {
            Debug.LogWarning("[MiniEscape3D] SimHei font not found in Resources");
            return;
        }

        Text[] texts = FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Text text in texts)
        {
            text.font = font;
        }
        Debug.Log("[MiniEscape3D] Fixed font for " + texts.Length + " UI text elements");
    }
}
