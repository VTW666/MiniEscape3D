#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class EscapeRoomSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/EscapeRoom.unity";
    private static Font uiFont;

    [MenuItem("Tools/Mini Escape 3D/Build Escape Room Scene")]
    public static void BuildScene()
    {
        EnsureFolders();
        uiFont = GetOrCreateFont();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "EscapeRoom";

        Material floorMat = MakeMaterial("Floor", new Color(0.20f, 0.22f, 0.26f));
        Material wallMat = MakeMaterial("Wall", new Color(0.64f, 0.65f, 0.68f));
        Material ceilingMat = MakeMaterial("Ceiling", new Color(0.38f, 0.40f, 0.44f));
        Material woodMat = MakeMaterial("Wood", new Color(0.45f, 0.30f, 0.18f));
        Material metalMat = MakeMaterial("Metal", new Color(0.32f, 0.35f, 0.40f));
        Material goldMat = MakeMaterial("Gold", new Color(0.95f, 0.72f, 0.18f));
        Material paperMat = MakeMaterial("Paper", new Color(0.95f, 0.93f, 0.82f));
        Material orbMat = MakeMaterial("Orb", new Color(0.25f, 0.85f, 1f));
        Material doorMat = MakeMaterial("Door", new Color(0.30f, 0.34f, 0.40f));
        Material exitMat = MakeMaterial("ExitDoor", new Color(0.25f, 0.55f, 0.35f));

        GameObject level = new GameObject("Level");
        BuildRoom(level.transform, 0f, floorMat, wallMat, ceilingMat, false, true);
        BuildRoom(level.transform, 10f, floorMat, wallMat, ceilingMat, true, true);
        BuildRoom(level.transform, 20f, floorMat, wallMat, ceilingMat, true, true);

        BuildWallWithDoor(level.transform, 5f, wallMat, doorMat);
        BuildWallWithDoor(level.transform, 15f, wallMat, doorMat);
        BuildExitWall(level.transform, 25f, wallMat, exitMat);

        AddDoor(level.transform, "Door_1", new Vector3(0f, 1.5f, 5f), DoorKind.KeyDoor, doorMat);
        AddDoor(level.transform, "Door_2", new Vector3(0f, 1.5f, 15f), DoorKind.KeypadDoor, doorMat);
        AddDoor(level.transform, "ExitDoor", new Vector3(0f, 1.5f, 25f), DoorKind.ExitDoor, exitMat);

        AddTable(level.transform, new Vector3(-2.6f, 0f, -1.2f), woodMat);
        AddKey(level.transform, new Vector3(-2.6f, 1.02f, -1.2f), goldMat);

        AddTable(level.transform, new Vector3(2.6f, 0f, 10.8f), woodMat);
        AddNote(level.transform, new Vector3(2.6f, 1.03f, 10.8f), paperMat);
        AddKeypad(level.transform, new Vector3(1.7f, 1.4f, 14.72f), metalMat);

        AddCrate(level.transform, new Vector3(-3.2f, 0.5f, 17.5f), woodMat);
        AddCrate(level.transform, new Vector3(3.1f, 0.5f, 21.5f), woodMat);
        AddOrb(level.transform, new Vector3(-3.2f, 1.35f, 18f), orbMat);
        AddOrb(level.transform, new Vector3(3.1f, 1.35f, 21.5f), orbMat);
        AddOrb(level.transform, new Vector3(0f, 1.35f, 23.5f), orbMat);

        GameObject exitTrigger = new GameObject("ExitTrigger");
        exitTrigger.transform.SetParent(level.transform);
        exitTrigger.transform.position = new Vector3(0f, 1.5f, 26f);
        BoxCollider triggerCollider = exitTrigger.AddComponent<BoxCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.size = new Vector3(3.2f, 3f, 1.2f);
        exitTrigger.AddComponent<ExitZone>();

        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 0.05f, -3.2f);
        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 1.8f;
        characterController.radius = 0.35f;
        characterController.center = new Vector3(0f, 0.9f, 0f);
        FirstPersonController fps = player.AddComponent<FirstPersonController>();

        GameObject cameraObject = new GameObject("PlayerCamera");
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0f, 1.62f, 0f);
        cameraObject.tag = "MainCamera";
        Camera gameCamera = cameraObject.AddComponent<Camera>();
        gameCamera.fieldOfView = 72f;
        gameCamera.nearClipPlane = 0.05f;
        gameCamera.backgroundColor = new Color(0.05f, 0.06f, 0.08f);
        gameCamera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();

        AddLighting(level.transform);
        GameObject gameRoot = new GameObject("Game");
        MiniEscapeGame game = gameRoot.AddComponent<MiniEscapeGame>();
        game.player = player.transform;
        game.playerCamera = gameCamera;
        game.firstPersonController = fps;
        BuildUI(gameRoot.transform, game);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Mini Escape 3D scene built: " + ScenePath);
    }

    private static void EnsureFolders()
    {
        string[] folders = { "Assets/Scenes", "Assets/Materials", "Assets/Fonts" };
        foreach (string folder in folders)
        {
            string full = Path.Combine(Directory.GetCurrentDirectory(), folder);
            if (!Directory.Exists(full)) Directory.CreateDirectory(full);
        }
    }

    private static Font GetOrCreateFont()
    {
        // Prefer a real imported TTF file. CreateDynamicFontFromOSFont saved as an
        // .asset loses its font data on scene serialization, leaving all UI text blank.
        const string ttfPath = "Assets/Fonts/SimHei.ttf";
        AssetDatabase.ImportAsset(ttfPath, ImportAssetOptions.ForceUpdate);
        Font ttfFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        if (ttfFont != null) return ttfFont;

        // Fallback: Unity built-in Arial (digits work, Chinese may not).
        Font builtin = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (builtin != null) return builtin;

        const string legacyPath = "Assets/Fonts/ChineseUI.asset";
        Font legacy = AssetDatabase.LoadAssetAtPath<Font>(legacyPath);
        if (legacy != null) return legacy;
        return Font.CreateDynamicFontFromOSFont("Arial", 16);
    }

    private static Material MakeMaterial(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static GameObject Primitive(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = position;
        go.transform.localScale = scale;
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null && material != null) renderer.sharedMaterial = material;
        return go;
    }

    private static void BuildRoom(Transform parent, float centerZ, Material floor, Material wall, Material ceiling, bool southDoor, bool northDoor)
    {
        Primitive(parent, "Floor_" + centerZ, PrimitiveType.Cube, new Vector3(0f, -0.15f, centerZ), new Vector3(10f, 0.3f, 10f), floor);
        Primitive(parent, "Ceiling_" + centerZ, PrimitiveType.Cube, new Vector3(0f, 4.15f, centerZ), new Vector3(10f, 0.3f, 10f), ceiling);
        Primitive(parent, "Wall_W_" + centerZ, PrimitiveType.Cube, new Vector3(-5.15f, 2f, centerZ), new Vector3(0.3f, 4f, 10f), wall);
        Primitive(parent, "Wall_E_" + centerZ, PrimitiveType.Cube, new Vector3(5.15f, 2f, centerZ), new Vector3(0.3f, 4f, 10f), wall);

        if (!southDoor)
            Primitive(parent, "Wall_S_" + centerZ, PrimitiveType.Cube, new Vector3(0f, 2f, centerZ - 5.15f), new Vector3(10f, 4f, 0.3f), wall);
        if (!northDoor)
            Primitive(parent, "Wall_N_" + centerZ, PrimitiveType.Cube, new Vector3(0f, 2f, centerZ + 5.15f), new Vector3(10f, 4f, 0.3f), wall);
    }

    private static void BuildWallWithDoor(Transform parent, float z, Material wall, Material doorFrame)
    {
        Primitive(parent, "Wall_" + z + "_L", PrimitiveType.Cube, new Vector3(-3.3f, 2f, z), new Vector3(4.4f, 4f, 0.3f), wall);
        Primitive(parent, "Wall_" + z + "_R", PrimitiveType.Cube, new Vector3(3.3f, 2f, z), new Vector3(4.4f, 4f, 0.3f), wall);
        Primitive(parent, "Wall_" + z + "_Top", PrimitiveType.Cube, new Vector3(0f, 3.5f, z), new Vector3(2.2f, 1f, 0.3f), wall);
        Primitive(parent, "Frame_" + z, PrimitiveType.Cube, new Vector3(0f, 3.02f, z), new Vector3(2.4f, 0.12f, 0.4f), doorFrame);
    }

    private static void BuildExitWall(Transform parent, float z, Material wall, Material exitMat)
    {
        BuildWallWithDoor(parent, z, wall, exitMat);
    }

    private static void AddDoor(Transform parent, string name, Vector3 position, DoorKind kind, Material material)
    {
        GameObject door = Primitive(parent, name, PrimitiveType.Cube, position, new Vector3(2.2f, 3f, 0.22f), material);
        DoorController controller = door.AddComponent<DoorController>();
        controller.kind = kind;
        controller.locked = true;
        controller.openOffset = new Vector3(0f, 3.25f, 0f);
        if (kind == DoorKind.KeyDoor)
        {
            Primitive(door.transform, "Handle", PrimitiveType.Sphere, position + new Vector3(0.75f, 0f, -0.18f), new Vector3(0.16f, 0.16f, 0.16f), MakeMaterial("Handle", new Color(0.9f, 0.75f, 0.3f)));
        }
    }

    private static void AddTable(Transform parent, Vector3 position, Material material)
    {
        Primitive(parent, "TableTop", PrimitiveType.Cube, position + new Vector3(0f, 0.9f, 0f), new Vector3(2f, 0.12f, 1.2f), material);
        Primitive(parent, "TableLeg_1", PrimitiveType.Cube, position + new Vector3(-0.85f, 0.45f, -0.45f), new Vector3(0.12f, 0.9f, 0.12f), material);
        Primitive(parent, "TableLeg_2", PrimitiveType.Cube, position + new Vector3(0.85f, 0.45f, -0.45f), new Vector3(0.12f, 0.9f, 0.12f), material);
        Primitive(parent, "TableLeg_3", PrimitiveType.Cube, position + new Vector3(-0.85f, 0.45f, 0.45f), new Vector3(0.12f, 0.9f, 0.12f), material);
        Primitive(parent, "TableLeg_4", PrimitiveType.Cube, position + new Vector3(0.85f, 0.45f, 0.45f), new Vector3(0.12f, 0.9f, 0.12f), material);
    }

    private static void AddKey(Transform parent, Vector3 position, Material material)
    {
        GameObject key = new GameObject("BrassKey");
        key.transform.SetParent(parent);
        key.transform.position = position;
        Primitive(key.transform, "Ring", PrimitiveType.Cylinder, position, new Vector3(0.28f, 0.05f, 0.28f), material);
        Primitive(key.transform, "Shaft", PrimitiveType.Cube, position + new Vector3(0.25f, 0f, 0f), new Vector3(0.35f, 0.06f, 0.1f), material);
        BoxCollider collider = key.AddComponent<BoxCollider>();
        collider.size = new Vector3(0.8f, 0.3f, 0.4f);
        key.AddComponent<KeyPickup>();
    }

    private static void AddNote(Transform parent, Vector3 position, Material material)
    {
        GameObject note = Primitive(parent, "Note", PrimitiveType.Cube, position, new Vector3(0.5f, 0.03f, 0.36f), material);
        note.AddComponent<NotePickup>();
    }

    private static void AddKeypad(Transform parent, Vector3 position, Material material)
    {
        GameObject keypad = Primitive(parent, "KeypadProp", PrimitiveType.Cube, position, new Vector3(0.35f, 0.45f, 0.08f), material);
        Primitive(keypad.transform, "Screen", PrimitiveType.Cube, position + new Vector3(0f, 0.12f, -0.05f), new Vector3(0.24f, 0.12f, 0.02f), MakeMaterial("Screen", new Color(0.1f, 0.35f, 0.25f)));
    }

    private static void AddCrate(Transform parent, Vector3 position, Material material)
    {
        Primitive(parent, "Crate", PrimitiveType.Cube, position, new Vector3(1.2f, 1f, 1.2f), material);
    }

    private static void AddOrb(Transform parent, Vector3 position, Material material)
    {
        GameObject orb = Primitive(parent, "EnergyOrb", PrimitiveType.Sphere, position, new Vector3(0.36f, 0.36f, 0.36f), material);
        SphereCollider collider = orb.GetComponent<SphereCollider>();
        if (collider != null) collider.radius = 1.8f;
        orb.AddComponent<OrbPickup>();
    }

    private static void AddLighting(Transform parent)
    {
        GameObject sun = new GameObject("DirectionalLight");
        sun.transform.SetParent(parent);
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 0.55f;
        light.color = new Color(0.9f, 0.93f, 1f);

        for (int i = 0; i < 3; i++)
        {
            GameObject lamp = new GameObject("RoomLight_" + i);
            lamp.transform.SetParent(parent);
            lamp.transform.position = new Vector3(0f, 3.6f, i * 10f);
            Light point = lamp.AddComponent<Light>();
            point.type = LightType.Point;
            point.range = 11f;
            point.intensity = 1.4f;
            point.color = new Color(1f, 0.87f, 0.68f);
        }
        RenderSettings.ambientLight = new Color(0.35f, 0.37f, 0.42f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.08f, 0.09f, 0.12f);
        RenderSettings.fogDensity = 0.012f;
    }

    private static void BuildUI(Transform parent, MiniEscapeGame game)
    {
        GameObject canvasObject = new GameObject("UI");
        canvasObject.transform.SetParent(parent);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.transform.SetParent(parent);
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();

        game.objectiveText = MakeText(canvasObject.transform, "Objective", new Vector2(0f, 1f), new Vector2(24f, -28f), new Vector2(520f, 40f), 20, TextAnchor.MiddleLeft, new Color(1f, 0.92f, 0.68f));
        game.timerText = MakeText(canvasObject.transform, "Timer", new Vector2(1f, 1f), new Vector2(-24f, -28f), new Vector2(220f, 40f), 20, TextAnchor.MiddleRight, new Color(0.85f, 0.92f, 1f));
        MakeText(canvasObject.transform, "Crosshair", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(40f, 40f), 26, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.8f)).text = "+";
        game.promptText = MakeText(canvasObject.transform, "Prompt", new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(620f, 44f), 22, TextAnchor.MiddleCenter, Color.white);
        game.messageText = MakeText(canvasObject.transform, "Message", new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(760f, 60f), 22, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.65f));

        game.keypadPanel = MakePanel(canvasObject.transform, "KeypadPanel", new Vector2(460f, 400f), new Color(0.08f, 0.10f, 0.14f, 0.96f));
        MakeText(game.keypadPanel.transform, "Title", new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(360f, 40f), 24, TextAnchor.MiddleCenter, new Color(0.8f, 0.9f, 1f)).text = "密码盘";
        game.keypadDisplayText = MakeText(game.keypadPanel.transform, "Display", new Vector2(0.5f, 1f), new Vector2(0f, -92f), new Vector2(260f, 50f), 30, TextAnchor.MiddleCenter, new Color(0.6f, 1f, 0.75f));
        game.keypadDisplayText.text = "_ _ _";
        for (int i = 0; i < 10; i++)
        {
            int col = i % 3;
            int row = i / 3;
            Vector2 pos = new Vector2(-110f + col * 110f, 40f - row * 68f);
            MakeButton(game.keypadPanel.transform, "Digit_" + i, pos, new Vector2(90f, 54f), i.ToString());
        }
        MakeButton(game.keypadPanel.transform, "Btn_Clear", new Vector2(-110f, -166f), new Vector2(90f, 48f), "清除");
        MakeButton(game.keypadPanel.transform, "Btn_Confirm", new Vector2(0f, -166f), new Vector2(90f, 48f), "确认");
        MakeButton(game.keypadPanel.transform, "Btn_Close", new Vector2(110f, -166f), new Vector2(90f, 48f), "关闭");

        game.winPanel = MakePanel(canvasObject.transform, "WinPanel", new Vector2(560f, 300f), new Color(0.05f, 0.12f, 0.10f, 0.97f));
        MakeText(game.winPanel.transform, "WinTitle", new Vector2(0.5f, 1f), new Vector2(0f, -62f), new Vector2(480f, 60f), 34, TextAnchor.MiddleCenter, new Color(0.7f, 1f, 0.8f)).text = "逃脱成功！";
        game.winTimeText = MakeText(game.winPanel.transform, "WinTime", new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(460f, 50f), 24, TextAnchor.MiddleCenter, Color.white);
        MakeButton(game.winPanel.transform, "Btn_Restart", new Vector2(0f, -88f), new Vector2(200f, 56f), "再玩一次 (R)");

        game.keypadPanel.SetActive(false);
        game.winPanel.SetActive(false);
        game.promptText.gameObject.SetActive(false);
        game.messageText.gameObject.SetActive(false);
    }

    private static GameObject MakePanel(Transform parent, string name, Vector2 size, Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        Image image = panel.AddComponent<Image>();
        image.color = color;
        return panel;
    }

    private static Text MakeText(Transform parent, string name, Vector2 anchor, Vector2 anchoredPosition, Vector2 size, int fontSize, TextAnchor alignment, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(anchor.x == 0f ? 0f : anchor.x == 1f ? 1f : 0.5f, anchor.y == 1f ? 1f : anchor.y == 0f ? 0f : 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        Text text = go.AddComponent<Text>();
        text.font = uiFont;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static Button MakeButton(Transform parent, string name, Vector2 anchoredPosition, Vector2 size, string label)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        Image image = go.AddComponent<Image>();
        image.color = new Color(0.18f, 0.22f, 0.30f, 1f);
        Button button = go.AddComponent<Button>();
        button.targetGraphic = image;
        Text text = MakeText(go.transform, "Label", new Vector2(0.5f, 0.5f), Vector2.zero, size, 20, TextAnchor.MiddleCenter, Color.white);
        text.text = label;
        return button;
    }
}
#endif
