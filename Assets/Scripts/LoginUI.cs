using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 本地账号系统的登录 / 注册界面。
/// 账号保存在 PlayerPrefs，密码用 MD5 摘要存储（演示用途，不用于真实生产环境）。
/// 界面完全由代码动态创建，挂载后即可运行，无需在场景里手动拖拽 UI。
/// </summary>
public class LoginUI : MonoBehaviour
{
    private const string UserListKey = "EscapeRoomUserList";
    private const string UserPrefix = "EscapeRoomUser_";

    private MiniEscapeGame game;
    private Font font;
    private GameObject loginCanvas;
    private GameObject loginPanel;
    private GameObject registerPanel;
    private InputField loginName;
    private InputField loginPassword;
    private InputField regName;
    private InputField regPassword;
    private InputField regPassword2;
    private Text loginHint;
    private Text regHint;

    private void Awake()
    {
        game = GetComponent<MiniEscapeGame>();
        font = Resources.Load<Font>("SimHei");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            Debug.LogWarning("[MiniEscape3D] LoginUI: SimHei 不可用，回退到 Arial");
        }
        Debug.Log("[MiniEscape3D] LoginUI.Awake font=" + (font != null ? font.name : "NULL"));
        BuildInterface();
        ShowLogin();
    }

    private void Start()
    {
        // 所有 Awake 都执行完后再释放鼠标，避免被第一人称控制器重新锁定。
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ---------------------------------------------------------------- UI 构建

    private void BuildInterface()
    {
        loginCanvas = new GameObject("LoginCanvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        loginCanvas.transform.SetParent(transform, false);
        Canvas canvas = loginCanvas.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100; // 高于游戏 UI 的 10，保证盖在最上层

        CanvasScaler scaler = loginCanvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);

        EventSystem existingEs = FindObjectOfType<EventSystem>();
        if (existingEs == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            es.transform.SetParent(transform, false);
            Debug.Log("[MiniEscape3D] LoginUI: 新建 EventSystem");
        }
        else if (existingEs.GetComponent<StandaloneInputModule>() == null)
        {
            existingEs.gameObject.AddComponent<StandaloneInputModule>();
            Debug.Log("[MiniEscape3D] LoginUI: 补齐 StandaloneInputModule");
        }

        // 全屏半透明遮罩：挡住游戏画面，点击不会穿透到场景
        GameObject mask = MakeImage(loginCanvas.transform, "Mask", Vector2.zero,
            new Vector2(3000f, 2000f), new Color(0.02f, 0.03f, 0.05f, 0.92f));

        loginPanel = MakeCard(mask.transform, "LoginCard", new Vector2(560f, 500f));
        MakeText(loginPanel.transform, "Title", new Vector2(0f, 205f), new Vector2(460f, 50f),
            "密室逃脱 · 登录", 30, TextAnchor.MiddleCenter, new Color(0.85f, 0.93f, 1f));
        MakeText(loginPanel.transform, "Sub", new Vector2(0f, 168f), new Vector2(460f, 30f),
            "登录账号开始游戏，或使用游客身份直接进入", 16, TextAnchor.MiddleCenter,
            new Color(0.75f, 0.78f, 0.85f));
        loginName = MakeInput(loginPanel.transform, "InputName", new Vector2(0f, 110f), "用户名");
        loginPassword = MakeInput(loginPanel.transform, "InputPassword", new Vector2(0f, 42f), "密码", true);
        loginHint = MakeText(loginPanel.transform, "Hint", new Vector2(0f, -18f), new Vector2(480f, 34f),
            "", 16, TextAnchor.MiddleCenter, new Color(1f, 0.72f, 0.45f));
        MakeButton(loginPanel.transform, "BtnLogin", new Vector2(-95f, -82f), new Vector2(190f, 56f),
            "登 录", new Color(0.18f, 0.48f, 0.42f), Login);
        MakeButton(loginPanel.transform, "BtnRegister", new Vector2(105f, -82f), new Vector2(190f, 56f),
            "注 册", new Color(0.20f, 0.28f, 0.42f), ShowRegister);
        MakeButton(loginPanel.transform, "BtnGuest", new Vector2(0f, -158f), new Vector2(300f, 50f),
            "以游客身份进入", new Color(0.30f, 0.30f, 0.34f), GuestLogin);

        registerPanel = MakeCard(mask.transform, "RegisterCard", new Vector2(560f, 540f));
        MakeText(registerPanel.transform, "Title", new Vector2(0f, 222f), new Vector2(460f, 50f),
            "创建新账号", 30, TextAnchor.MiddleCenter, new Color(0.85f, 0.93f, 1f));
        MakeText(registerPanel.transform, "Rule", new Vector2(0f, 184f), new Vector2(480f, 30f),
            "用户名 3-16 字符 · 密码至少 4 位", 16, TextAnchor.MiddleCenter,
            new Color(0.75f, 0.78f, 0.85f));
        regName = MakeInput(registerPanel.transform, "InputName", new Vector2(0f, 130f), "用户名");
        regPassword = MakeInput(registerPanel.transform, "InputPassword", new Vector2(0f, 62f), "密码", true);
        regPassword2 = MakeInput(registerPanel.transform, "InputPassword2", new Vector2(0f, -6f), "确认密码", true);
        regHint = MakeText(registerPanel.transform, "Hint", new Vector2(0f, -70f), new Vector2(480f, 34f),
            "", 16, TextAnchor.MiddleCenter, new Color(1f, 0.72f, 0.45f));
        MakeButton(registerPanel.transform, "BtnDoRegister", new Vector2(0f, -132f), new Vector2(300f, 56f),
            "注 册 并 登 录", new Color(0.18f, 0.48f, 0.42f), DoRegister);
        MakeButton(registerPanel.transform, "BtnBack", new Vector2(0f, -208f), new Vector2(300f, 50f),
            "返回登录", new Color(0.30f, 0.30f, 0.34f), ShowLogin);
    }

    private void ShowLogin()
    {
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
        loginHint.text = "";
    }

    private void ShowRegister()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(true);
        regHint.text = "";
    }

    // ---------------------------------------------------------------- 账号逻辑

    private void Login()
    {
        string name = loginName.text.Trim();
        string pwd = loginPassword.text;
        if (name.Length == 0 || pwd.Length == 0)
        {
            loginHint.text = "请输入用户名和密码";
            return;
        }
        if (!UserExists(name))
        {
            loginHint.text = "账号不存在，请先注册";
            return;
        }
        string stored = PlayerPrefs.GetString(UserPrefix + name, "");
        if (stored != Hash(pwd))
        {
            loginHint.text = "密码错误，请重试";
            return;
        }
        EnterGame(name);
    }

    private void DoRegister()
    {
        string name = regName.text.Trim();
        string pwd = regPassword.text;
        string pwd2 = regPassword2.text;
        Debug.Log("[MiniEscape3D] LoginUI.DoRegister name='" + name + "' pwdLen=" + pwd.Length + " confirmLen=" + pwd2.Length);
        if (name.Length < 3 || name.Length > 16)
        {
            regHint.text = "用户名长度需为 3-16 字符";
            return;
        }
        if (name.Contains(","))
        {
            regHint.text = "用户名不能包含逗号";
            return;
        }
        if (pwd.Length < 4)
        {
            regHint.text = "密码至少需要 4 位";
            return;
        }
        if (pwd != pwd2)
        {
            regHint.text = "两次输入的密码不一致";
            return;
        }
        if (UserExists(name))
        {
            regHint.text = "该用户名已被注册";
            return;
        }

        string list = PlayerPrefs.GetString(UserListKey, "");
        PlayerPrefs.SetString(UserListKey, string.IsNullOrEmpty(list) ? name : list + "," + name);
        PlayerPrefs.SetString(UserPrefix + name, Hash(pwd));
        PlayerPrefs.Save();
        EnterGame(name);
    }

    private void GuestLogin()
    {
        EnterGame("游客");
    }

    private void EnterGame(string playerName)
    {
        Debug.Log("[MiniEscape3D] LoginUI.EnterGame player=" + playerName + " gameRef=" + (game != null));
        loginCanvas.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (game != null) game.OnLoginSuccess(playerName);
    }

    private static bool UserExists(string name)
    {
        string list = PlayerPrefs.GetString(UserListKey, "");
        if (string.IsNullOrEmpty(list)) return false;
        string[] parts = list.Split(',');
        for (int i = 0; i < parts.Length; i++)
            if (parts[i] == name) return true;
        return false;
    }

    private static string Hash(string input)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(input);
        byte[] hash;
        using (MD5 md5 = MD5.Create())
            hash = md5.ComputeHash(bytes);
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2"));
        return sb.ToString();
    }

    // ---------------------------------------------------------------- UI 工具

    private GameObject MakeImage(Transform parent, string name, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        go.GetComponent<Image>().color = color;
        return go;
    }

    private GameObject MakeCard(Transform parent, string name, Vector2 size)
    {
        GameObject card = MakeImage(parent, name, Vector2.zero, size, new Color(0.07f, 0.09f, 0.13f, 0.98f));
        Outline outline = card.AddComponent<Outline>();
        outline.effectColor = new Color(0.35f, 0.55f, 0.62f, 0.7f);
        outline.effectDistance = new Vector2(2f, -2f);
        return card;
    }

    private Text MakeText(Transform parent, string name, Vector2 pos, Vector2 size,
        string content, int fontSize, TextAnchor align, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Text text = go.GetComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.alignment = align;
        text.color = color;
        text.text = content;
        text.raycastTarget = false;
        return text;
    }

    private InputField MakeInput(Transform parent, string name, Vector2 pos, string placeholder, bool password = false)
    {
        GameObject go = MakeImage(parent, name, pos, new Vector2(440f, 54f), new Color(0.12f, 0.14f, 0.19f, 1f));
        Image bg = go.GetComponent<Image>();

        Text placeholderText = MakeText(go.transform, "Placeholder", Vector2.zero, new Vector2(410f, 44f),
            placeholder, 18, TextAnchor.MiddleLeft, new Color(1f, 1f, 1f, 0.35f));
        Text valueText = MakeText(go.transform, "Text", Vector2.zero, new Vector2(410f, 44f),
            "", 18, TextAnchor.MiddleLeft, Color.white);

        // 用锚点拉伸方式布局，避免 offsetMin/Max 与 sizeDelta 冲突导致尺寸为负。
        Stretch(placeholderText.rectTransform, 15f, 5f, -15f, -5f);
        Stretch(valueText.rectTransform, 15f, 5f, -15f, -5f);

        InputField field = go.AddComponent<InputField>();
        field.targetGraphic = bg;
        field.placeholder = placeholderText;
        field.textComponent = valueText;
        field.characterLimit = 32;
        field.interactable = true;
        if (password) field.contentType = InputField.ContentType.Password;
        return field;
    }

    private static void Stretch(RectTransform rt, float left, float bottom, float right, float top)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(right, top);
    }

    private void MakeButton(Transform parent, string name, Vector2 pos, Vector2 size,
        string label, Color color, UnityEngine.Events.UnityAction action)
    {
        GameObject go = MakeImage(parent, name, pos, size, color);
        Button button = go.AddComponent<Button>();
        button.targetGraphic = go.GetComponent<Image>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
        colors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        button.colors = colors;
        button.onClick.AddListener(() =>
        {
            Debug.Log("[MiniEscape3D] LoginUI: 按钮 " + name + " 被点击");
            action();
        });
        MakeText(go.transform, "Label", Vector2.zero, size, label, 22, TextAnchor.MiddleCenter, Color.white);
    }
}
