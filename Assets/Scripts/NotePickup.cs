using UnityEngine;

public class NotePickup : Interactable
{
    [TextArea] public string noteText = "纸条：门上的密码是 314";

    public override string GetPrompt(MiniEscapeGame game)
    {
        return "[E] 阅读 纸条";
    }

    public override void Interact(MiniEscapeGame game)
    {
        game.LearnCode();
        game.ShowMessage(noteText);
        game.SetObjective("在门边密码盘输入 314");
        gameObject.SetActive(false);
    }
}
