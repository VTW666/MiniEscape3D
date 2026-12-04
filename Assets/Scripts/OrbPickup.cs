public class OrbPickup : Interactable
{
    public override string GetPrompt(MiniEscapeGame game)
    {
        return "[E] 拾取 能量球";
    }

    public override void Interact(MiniEscapeGame game)
    {
        game.CollectOrb();
        gameObject.SetActive(false);
    }
}
