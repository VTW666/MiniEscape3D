using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MiniEscapeGame : MonoBehaviour
{
    public static MiniEscapeGame Instance { get; private set; }

    [Header("Scene references")]
    public Transform player;
    public Camera playerCamera;
    public FirstPersonController firstPersonController;

    [Header("UI")]
    public Text objectiveText;
    public Text promptText;
    public Text messageText;
    public Text timerText;
    public Text keypadDisplayText;
    public Text winTimeText;
    public GameObject keypadPanel;
    public GameObject winPanel;

    private DoorController keypadDoor;
    private string keypadInput = "";
    private const string Code = "314";
    private bool hasKey;
    private bool knowsCode;
    private int orbs;
    private bool won;
    private bool loggedIn;
    private float startTime;
    private float elapsed;
    private Coroutine messageRoutine;

    public bool InputBlocked => !loggedIn || (keypadPanel != null && keypadPanel.activeSelf) || won;
    public bool HasKey => hasKey;
    public int OrbsCollected => orbs;

    private void Awake()
    {
        Instance = this;
        startTime = Time.time;
        // Ensure the UI font fix runs even though the scene was built before this script existed.
        if (GetComponent<FixUIFont>() == null) gameObject.AddComponent<FixUIFont>();
        // 登录界面同样动态挂载，无需修改已保存的场景文件。
        if (GetComponent<LoginUI>() == null) gameObject.AddComponent<LoginUI>();
        BindKeypadButtons();
        if (keypadPanel != null) keypadPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        SetObjective("找到黄铜钥匙，打开第一道门");
    }

    /// <summary>由 LoginUI 在登录成功后调用：解除输入锁、重置计时、显示欢迎语。</summary>
    public void OnLoginSuccess(string playerName)
    {
        if (loggedIn) return;
        loggedIn = true;
        startTime = Time.time;
        elapsed = 0f;
        if (firstPersonController != null) firstPersonController.LockCursor();
        ShowMessage("欢迎，" + playerName + "！WASD 移动 · E 交互 · Shift 疾跑");
    }

    private void Update()
    {
        // 登录界面显示期间不处理任何游戏输入与计时。
        if (!loggedIn) return;

        if (won)
        {
            if (Input.GetKeyDown(KeyCode.R)) RestartGame();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (keypadPanel != null && keypadPanel.activeSelf)
                CloseKeypad();
            else
                firstPersonController.UnlockCursor();
        }

        if (Input.GetMouseButtonDown(0) &&
            (keypadPanel == null || !keypadPanel.activeSelf) &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            firstPersonController.LockCursor();
        }

        if (keypadPanel != null && keypadPanel.activeSelf)
            return;

        UpdatePrompt();
        if (Input.GetKeyDown(KeyCode.E)) TryInteract();

        elapsed = Time.time - startTime;
        if (timerText != null)
            timerText.text = "用时 " + FormatTime(elapsed);
    }

    private void UpdatePrompt()
    {
        if (promptText == null || playerCamera == null) return;
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, 3.2f))
        {
            Interactable interactable = hit.collider.GetComponentInParent<Interactable>();
            string prompt = interactable != null ? interactable.GetPrompt(this) : "";
            promptText.text = prompt;
            promptText.gameObject.SetActive(!string.IsNullOrEmpty(prompt));
        }
        else
        {
            promptText.gameObject.SetActive(false);
        }
    }

    private void TryInteract()
    {
        if (playerCamera == null) return;
        RaycastHit hit;
        if (!Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, 3.2f))
            return;
        Interactable interactable = hit.collider.GetComponentInParent<Interactable>();
        if (interactable != null) interactable.Interact(this);
    }

    public void SetObjective(string text)
    {
        if (objectiveText != null) objectiveText.text = "目标：" + text;
    }

    public void ShowMessage(string text)
    {
        if (messageText == null) return;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(ShowMessageRoutine(text));
    }

    private IEnumerator ShowMessageRoutine(string text)
    {
        messageText.text = text;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2.8f);
        messageText.gameObject.SetActive(false);
        messageRoutine = null;
    }

    public void CollectKey(string id)
    {
        hasKey = true;
    }

    public void ConsumeKey()
    {
        hasKey = false;
    }

    public void LearnCode()
    {
        knowsCode = true;
    }

    public void CollectOrb()
    {
        orbs++;
        ShowMessage("获得能量球 " + orbs + " / 3");
        if (orbs >= 3)
            SetObjective("回到出口，开启大门");
    }

    public void OpenKeypad(DoorController door)
    {
        keypadDoor = door;
        keypadInput = "";
        if (keypadDisplayText != null) keypadDisplayText.text = "_ _ _";
        if (keypadPanel != null) keypadPanel.SetActive(true);
        firstPersonController.UnlockCursor();
    }

    private void BindKeypadButtons()
    {
        if (keypadPanel == null) return;
        Button[] buttons = keypadPanel.GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
        {
            string name = button.gameObject.name;
            if (name.StartsWith("Digit_"))
            {
                string digit = name.Substring("Digit_".Length);
                button.onClick.AddListener(() => AppendDigit(digit));
            }
            else if (name == "Btn_Clear")
                button.onClick.AddListener(ClearKeypad);
            else if (name == "Btn_Confirm")
                button.onClick.AddListener(ConfirmKeypad);
            else if (name == "Btn_Close")
                button.onClick.AddListener(CloseKeypad);
        }
        Button restart = winPanel != null ? winPanel.GetComponentInChildren<Button>(true) : null;
        if (restart != null) restart.onClick.AddListener(RestartGame);
    }

    private void AppendDigit(string digit)
    {
        if (keypadInput.Length >= 3) return;
        keypadInput += digit;
        if (keypadDisplayText != null) keypadDisplayText.text = FormatKeypadInput();
    }

    private string FormatKeypadInput()
    {
        string result = "";
        for (int i = 0; i < 3; i++)
        {
            if (i > 0) result += " ";
            result += i < keypadInput.Length ? keypadInput[i].ToString() : "_";
        }
        return result;
    }

    private void ClearKeypad()
    {
        keypadInput = "";
        if (keypadDisplayText != null) keypadDisplayText.text = "_ _ _";
    }

    private void ConfirmKeypad()
    {
        if (keypadInput == Code)
        {
            CloseKeypad();
            if (keypadDoor != null) keypadDoor.Unlock();
            SetObjective("进入第三间房，收集 3 颗能量球");
            ShowMessage("密码正确，门开了");
            knowsCode = true;
        }
        else
        {
            ShowMessage("密码错误，再想想");
            ClearKeypad();
        }
    }

    private void CloseKeypad()
    {
        if (keypadPanel != null) keypadPanel.SetActive(false);
        firstPersonController.LockCursor();
    }

    public void Win()
    {
        if (won) return;
        won = true;
        elapsed = Time.time - startTime;
        if (winTimeText != null) winTimeText.text = "你的用时：" + FormatTime(elapsed);
        if (winPanel != null) winPanel.SetActive(true);
        firstPersonController.UnlockCursor();
    }

    private void RestartGame()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.buildIndex >= 0)
            SceneManager.LoadScene(scene.buildIndex);
        else
            SceneManager.LoadScene(scene.name);
    }

    private static string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }
}
