using System.Collections;
using UnityEngine;

public class DoorController : Interactable
{
    public DoorKind kind = DoorKind.KeyDoor;
    public bool locked = true;
    public Vector3 openOffset = new Vector3(0f, 3.2f, 0f);
    public float openDuration = 1.1f;

    private bool animating;

    public override string GetPrompt(MiniEscapeGame game)
    {
        if (!locked) return "";
        if (kind == DoorKind.KeyDoor)
            return game.HasKey ? "[E] 使用黄铜钥匙" : "门被锁住了，需要钥匙";
        if (kind == DoorKind.KeypadDoor)
            return "[E] 使用密码盘";
        if (kind == DoorKind.ExitDoor)
            return game.OrbsCollected >= 3 ? "[E] 开启出口" : "出口需要 3 颗能量球";
        return "";
    }

    public override void Interact(MiniEscapeGame game)
    {
        if (!locked || animating) return;

        if (kind == DoorKind.KeyDoor)
        {
            if (game.HasKey)
            {
                game.ConsumeKey();
                Unlock();
                game.SetObjective("进入第二间房，寻找密码纸条");
                game.ShowMessage("门开了");
            }
            else
            {
                game.ShowMessage("需要黄铜钥匙");
            }
        }
        else if (kind == DoorKind.KeypadDoor)
        {
            game.OpenKeypad(this);
        }
        else if (kind == DoorKind.ExitDoor)
        {
            if (game.OrbsCollected >= 3)
            {
                Unlock();
                game.SetObjective("穿过出口，逃出密室");
                game.ShowMessage("出口开启了");
            }
            else
            {
                game.ShowMessage("还差 " + (3 - game.OrbsCollected) + " 颗能量球");
            }
        }
    }

    public void Unlock()
    {
        if (!locked) return;
        locked = false;
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;
        if (!animating) StartCoroutine(AnimateOpen());
    }

    private IEnumerator AnimateOpen()
    {
        animating = true;
        Vector3 from = transform.position;
        Vector3 to = from + openOffset;
        float t = 0f;
        while (t < openDuration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(from, to, Mathf.Clamp01(t / openDuration));
            yield return null;
        }
        animating = false;
    }
}

public enum DoorKind
{
    KeyDoor,
    KeypadDoor,
    ExitDoor
}
