public class KeyPickup : Interactable
{
    public string keyId = "brass";

    public override string GetPrompt(MiniEscapeGame game)
    {
        return "[E] 拾取 黄铜钥匙";
    }

    public override void Interact(MiniEscapeGame game)
    {
        game.CollectKey(keyId);
        game.ShowMessage("获得：黄铜钥匙");
        game.SetObjective("用黄铜钥匙打开前方的门");
        gameObject.SetActive(false);
    }
}
