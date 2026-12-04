using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public abstract string GetPrompt(MiniEscapeGame game);
    public abstract void Interact(MiniEscapeGame game);
}
