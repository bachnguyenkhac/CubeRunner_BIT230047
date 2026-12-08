using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor.Events;
using UnityEngine.Events;
using System.IO;

/// <summary>
/// Script CHỈ DÙNG TRONG EDITOR: tự động tạo thư mục, sprite, prefab, 2 scene
/// và cấu hình Player Settings cho project Cube Runner.
/// Chạy bằng menu: Tools > Cube Runner > 1. Tạo toàn bộ nội dung
/// (hoặc Unity.exe -batchmode -executeMethod ProjectBootstrapper.SetupAll).
/// Sau khi chạy xong có thể xoá file này cũng được, nhưng giữ lại để tái tạo project.
/// </summary>
public static class ProjectBootstrapper
{
    private const string SpritesDir = "Assets/Sprites";
    private const string PrefabsDir = "Assets/Prefabs";
    private const string ScenesDir = "Assets/Scenes";

    private const string PackageName = "com.git.tuanbach";

    private static readonly Color BackgroundColor = new Color(0.05f, 0.07f, 0.13f);

    [MenuItem("Tools/Cube Runner/1. Tạo toàn bộ nội dung")]
    public static void SetupAll()
    {
        CreateFolders();
        CreateSprites();
        ConfigurePlayerSettings();
        CreateCoinPrefab();
        BuildMenuScene();
        BuildLevel1Scene();
        RegisterScenes();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[Bootstrap] Đã tạo xong toàn bộ nội dung Cube Runner.");
    }

    // ------------------------------------------------------------------
    // 1. Thư mục
    // ------------------------------------------------------------------
    private static void CreateFolders()
    {
        EnsureFolder("Assets", "Scenes");
        EnsureFolder("Assets", "Scripts");
        EnsureFolder("Assets", "Sprites");
        EnsureFolder("Assets", "Prefabs");
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, child);
        }
    }

    // ------------------------------------------------------------------
    // 2. Sprite tự vẽ (PNG sinh bằng code, không dùng asset tải ngoài)
    // ------------------------------------------------------------------
    private static void CreateSprites()
    {
        // Nền: 300x180 px, 10 px = 1 unit -> 30 x 18 unit (rộng hơn khung hình để camera đi theo Player)
        CreateSprite("Background", 300, 180, 10f, BackgroundPixel);

        // Player: 64x64 px, 64 px = 1 unit -> 1 x 1 unit
        CreateSprite("Player", 64, 64, 64f, PlayerPixel);

        // Coin: 64x64 px, 64 px = 1 unit -> 1 x 1 unit (scale 0.55 khi đặt vào scene)
        CreateSprite("Coin", 64, 64, 64f, CoinPixel);

        // Tường: 64x64 px, 64 px = 1 unit
        CreateSprite("Wall", 64, 64, 64f, WallPixel);

        AssetDatabase.Refresh();
    }

    private static void CreateSprite(string name, int width, int height, float pixelsPerUnit,
                                     System.Func<int, int, int, int, Color> pixelFunc)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                tex.SetPixel(x, y, pixelFunc(x, y, width, height));
            }
        }
        tex.Apply();

        string path = $"{SpritesDir}/{name}.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }

    private static Color BackgroundPixel(int x, int y, int w, int h)
    {
        Color baseColor = new Color32(16, 22, 41, 255);
        Color gridColor = new Color32(23, 32, 58, 255);

        // Lưới mờ 30px một ô cho dễ nhìn khi di chuyển
        if (x % 30 == 0 || y % 30 == 0) return gridColor;

        // Vài đốm sáng nhỏ trang trí
        if ((x * 7 + y * 13) % 197 == 0) return new Color32(40, 55, 90, 255);

        return baseColor;
    }

    private static Color PlayerPixel(int x, int y, int w, int h)
    {
        float cx = (w - 1) * 0.5f;
        float cy = (h - 1) * 0.5f;

        // Hình vuông bo góc (rounded box) bán kính 12
        float half = 26f;
        float radius = 12f;
        float dx = Mathf.Abs(x - cx) - (half - radius);
        float dy = Mathf.Abs(y - cy) - (half - radius);
        float dist = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f))
                     + Mathf.Min(Mathf.Max(dx, dy), 0f) - radius;

        if (dist > 0f) return Color.clear;                       // ngoài khối -> trong suốt
        if (dist > -4f) return new Color32(225, 255, 252, 255);  // viền sáng

        // Mắt
        float eyeY = cy + 5f;
        float leftEyeX = cx - 8f;
        float rightEyeX = cx + 8f;
        if (Distance(x, y, leftEyeX, eyeY) < 6f || Distance(x, y, rightEyeX, eyeY) < 6f)
        {
            // Con ngươi
            if (Distance(x, y, leftEyeX + 1.5f, eyeY) < 2.6f ||
                Distance(x, y, rightEyeX + 1.5f, eyeY) < 2.6f)
                return new Color32(15, 25, 45, 255);
            return Color.white;
        }

        // Miệng cười
        float mx = x - cx;
        float my = y - (cy - 9f);
        if (Mathf.Abs(mx) < 8f && my > -1f && Mathf.Abs(my - (mx * mx) * 0.05f) < 1.8f)
            return new Color32(15, 25, 45, 255);

        // Thân màu xanh ngọc
        return new Color32(52, 225, 210, 255);
    }

    private static Color CoinPixel(int x, int y, int w, int h)
    {
        float cx = (w - 1) * 0.5f;
        float cy = (h - 1) * 0.5f;
        float d = Distance(x, y, cx, cy);

        if (d > 29f) return Color.clear;                          // ngoài vòng tròn
        if (d > 25f) return new Color32(255, 240, 170, 255);      // vành sáng
        if (d > 21f) return new Color32(255, 199, 51, 255);       // vành vàng

        // Lỗ hình thoi ở giữa -> nhìn rõ Coin đang xoay quanh trục Z
        float diamond = Mathf.Abs(x - cx) + Mathf.Abs(y - cy);
        if (diamond < 9f) return new Color32(180, 120, 20, 255);

        return new Color32(255, 215, 80, 255);
    }

    private static Color WallPixel(int x, int y, int w, int h)
    {
        Color wall = new Color32(58, 72, 100, 255);
        Color mortar = new Color32(42, 53, 76, 255);

        // Gạch: đường ngang mỗi 16px, đường dọc so le
        if (y % 16 == 0 || y % 16 == 15) return mortar;
        bool oddRow = ((y / 16) % 2) == 1;
        int offset = oddRow ? 16 : 0;
        if ((x + offset) % 32 == 0 || (x + offset) % 32 == 31) return mortar;

        return wall;
    }

    private static float Distance(int x, int y, float cx, float cy)
    {
        float dx = x - cx;
        float dy = y - cy;
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    private static Sprite LoadSprite(string name)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{name}.png");
        if (sprite == null) Debug.LogError($"[Bootstrap] Không load được sprite {name}");
        return sprite;
    }

    // ------------------------------------------------------------------
    // 3. Prefab Coin
    // ------------------------------------------------------------------
    private static void CreateCoinPrefab()
    {
        GameObject coin = new GameObject("Coin");
        SpriteRenderer sr = coin.AddComponent<SpriteRenderer>();
        sr.sprite = LoadSprite("Coin");
        sr.sortingOrder = 5;

        Rotator rotator = coin.AddComponent<Rotator>();
        rotator.enabled = true;

        CircleCollider2D trigger = coin.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;    // Coin là Trigger để Player đi xuyên qua và nhặt
        trigger.radius = 0.5f;

        coin.AddComponent<CoinPickup>();
        coin.transform.localScale = Vector3.one * 0.55f;

        string path = $"{PrefabsDir}/Coin.prefab";
        PrefabUtility.SaveAsPrefabAsset(coin, path);
        Object.DestroyImmediate(coin);

        Debug.Log("[Bootstrap] Đã tạo Prefab Coin.");
    }

    // ------------------------------------------------------------------
    // 4. Cấu hình Player Settings (A8)
    // ------------------------------------------------------------------
    private static void ConfigurePlayerSettings()
    {
        PlayerSettings.companyName = "Nguyen Khac Tuan Bach";
        PlayerSettings.productName = "Cube Runner";
        PlayerSettings.bundleVersion = "1.0.0";

        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, PackageName);
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageName);

        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.defaultIsNativeResolution = false;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;

        PlayerSettings.Android.bundleVersionCode = 1;
        try
        {
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        }
        catch (System.Exception e)
        {
            // Nếu máy chưa cài Android Build Support thì bỏ qua phần cấu hình Android
            Debug.LogWarning("[Bootstrap] Không cấu hình được Android (thiếu module?): " + e.Message);
        }

        EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;

        Debug.Log($"[Bootstrap] Player Settings: {PlayerSettings.companyName} / {PlayerSettings.productName} / {PackageName}");
    }

    // ------------------------------------------------------------------
    // 5. Scene Menu
    // ------------------------------------------------------------------
    private static void BuildMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateCamera(new Vector3(0f, 0f, -10f), 5f);

        Sprite bg = LoadSprite("Background");
        GameObject background = CreateSpriteObject("Background", bg, Vector3.zero, Vector3.one, -20);
        background.transform.localScale = new Vector3(1.1f, 1.1f, 1f);

        Canvas canvas = CreateCanvas();

        CreateText(canvas.transform, "Title", "CUBE RUNNER",
            130, new Color32(120, 255, 240, 255), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(1400f, 180f));

        CreateText(canvas.transform, "Subtitle", "Game 2D góc nhìn từ trên xuống",
            44, new Color32(200, 215, 235, 255), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -300f), new Vector2(1200f, 70f));

        CreateText(canvas.transform, "StudentInfo", "Nguyễn Khắc Tuấn Bách  •  BIT230047",
            36, new Color32(255, 220, 120, 255), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -370f), new Vector2(1200f, 60f));

        CreateText(canvas.transform, "HowToPlay",
            "Di chuyển bằng W A S D hoặc phím mũi tên\nTrên Android: dùng nút cảm ứng ở góc dưới bên trái\nNhặt hết Coin để giành chiến thắng!",
            30, new Color32(170, 190, 215, 255), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(1400f, 130f));

        // Nút Play
        Button playButton = CreateButton(canvas.transform, "PlayButton", "PLAY",
            new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(440f, 120f),
            new Color32(46, 204, 160, 255));

        // Nút Thoát
        Button quitButton = CreateButton(canvas.transform, "QuitButton", "THOÁT",
            new Vector2(0.5f, 0.5f), new Vector2(0f, -180f), new Vector2(300f, 86f),
            new Color32(90, 100, 120, 255));

        CreateEventSystem();

        // Gắn MenuController và nối sự kiện OnClick (persistent listener -> lưu vào scene)
        GameObject menuManager = new GameObject("MenuManager");
        MenuController menuController = menuManager.AddComponent<MenuController>();

        UnityEventTools.AddPersistentListener(playButton.onClick, new UnityAction(menuController.PlayGame));
        UnityEventTools.AddPersistentListener(quitButton.onClick, new UnityAction(menuController.QuitGame));

        string path = $"{ScenesDir}/Menu.unity";
        EditorSceneManager.SaveScene(scene, path);
        Debug.Log("[Bootstrap] Đã tạo scene Menu.");
    }

    // ------------------------------------------------------------------
    // 6. Scene Level1
    // ------------------------------------------------------------------
    private static void BuildLevel1Scene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = CreateCamera(Vector3.zero, 6f);
        camera.transform.position = new Vector3(0f, 0f, -10f);

        // Nền
        Sprite bg = LoadSprite("Background");
        CreateSpriteObject("Background", bg, Vector3.zero, Vector3.one, -20);

        // 4 bức tường bao + BoxCollider2D
        Sprite wall = LoadSprite("Wall");
        GameObject wallTop = CreateSpriteObject("Wall_Top", wall, new Vector3(0f, 9f, 0f), new Vector3(30.6f, 0.4f, 1f), 0);
        GameObject wallBottom = CreateSpriteObject("Wall_Bottom", wall, new Vector3(0f, -9f, 0f), new Vector3(30.6f, 0.4f, 1f), 0);
        GameObject wallLeft = CreateSpriteObject("Wall_Left", wall, new Vector3(-15f, 0f, 0f), new Vector3(0.4f, 18.4f, 1f), 0);
        GameObject wallRight = CreateSpriteObject("Wall_Right", wall, new Vector3(15f, 0f, 0f), new Vector3(0.4f, 18.4f, 1f), 0);

        AddWallCollider(wallTop);
        AddWallCollider(wallBottom);
        AddWallCollider(wallLeft);
        AddWallCollider(wallRight);

        // Player
        Sprite playerSprite = LoadSprite("Player");
        GameObject player = CreateSpriteObject("Player", playerSprite, new Vector3(0f, -2f, 0f), Vector3.one, 10);
        player.tag = "Player";

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;                                  // A5: Gravity Scale = 0
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        BoxCollider2D playerCollider = player.AddComponent<BoxCollider2D>();
        playerCollider.size = new Vector2(0.8f, 0.8f);

        player.AddComponent<PlayerMovement>();

        CameraFollow follow = camera.gameObject.AddComponent<CameraFollow>();
        SetPrivateField(follow, "target", player.transform);

        // Coin: đặt 7 cái từ Prefab
        GameObject coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsDir}/Coin.prefab");
        GameObject coinRoot = new GameObject("Coins");
        Vector3[] coinPositions =
        {
            new Vector3(-12f, 6f, 0f),
            new Vector3(-8f, -6f, 0f),
            new Vector3(-2f, 7f, 0f),
            new Vector3(4f, -7f, 0f),
            new Vector3(10f, 5f, 0f),
            new Vector3(12f, -2f, 0f),
            new Vector3(0f, 0f, 0f)
        };

        foreach (Vector3 pos in coinPositions)
        {
            GameObject coin = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab);
            coin.transform.SetParent(coinRoot.transform);
            coin.transform.position = pos;
        }

        // UI: điểm số + D-pad cảm ứng + màn thắng
        Canvas canvas = CreateCanvas();

        Text scoreText = CreateText(canvas.transform, "ScoreText", "ĐIỂM: 0 / 7",
            48, Color.white, TextAnchor.MiddleLeft,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -30f), new Vector2(800f, 80f));
        scoreText.fontStyle = FontStyle.Bold;

        GameObject mobileControls = CreateMobileControls(canvas.transform);

        GameObject winPanel = CreateWinPanel(canvas.transform, out Text winText);

        CreateEventSystem();

        // GameManager
        GameObject managerObject = new GameObject("GameManager");
        GameManager gameManager = managerObject.AddComponent<GameManager>();
        SetPrivateField(gameManager, "scoreText", scoreText);
        SetPrivateField(gameManager, "winPanel", winPanel);
        SetPrivateField(gameManager, "winText", winText);

        // Gắn nút "Về Menu" trong màn thắng
        Transform backButtonTransform = winPanel.transform.Find("BackButton");
        if (backButtonTransform != null)
        {
            Button backButton = backButtonTransform.GetComponent<Button>();
            UnityEventTools.AddPersistentListener(backButton.onClick, new UnityAction(gameManager.BackToMenu));
        }

        mobileControls.SetActive(true);

        string path = $"{ScenesDir}/Level1.unity";
        EditorSceneManager.SaveScene(scene, path);
        Debug.Log("[Bootstrap] Đã tạo scene Level1.");
    }

    private static void AddWallCollider(GameObject wall)
    {
        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one; // nhân với localScale của tường
    }

    private static GameObject CreateMobileControls(Transform parent)
    {
        GameObject root = new GameObject("MobileControls", typeof(RectTransform));
        root.transform.SetParent(parent, false);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        CreateTouchButton(root.transform, "BtnUp", "W", TouchButton.Direction.Up, new Vector2(230f, 330f));
        CreateTouchButton(root.transform, "BtnLeft", "A", TouchButton.Direction.Left, new Vector2(110f, 210f));
        CreateTouchButton(root.transform, "BtnRight", "D", TouchButton.Direction.Right, new Vector2(350f, 210f));
        CreateTouchButton(root.transform, "BtnDown", "S", TouchButton.Direction.Down, new Vector2(230f, 90f));

        return root;
    }

    private static void CreateTouchButton(Transform parent, string name, string label,
                                          TouchButton.Direction direction, Vector2 anchoredPos)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(TouchButton));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = new Vector2(130f, 130f);

        Image image = go.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.22f);

        Text text = CreateText(go.transform, "Label", label, 52, new Color(1f, 1f, 1f, 0.9f),
            TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
            new Vector2(130f, 130f));

        TouchButton button = go.GetComponent<TouchButton>();
        SetPrivateField(button, "direction", direction);
    }

    private static GameObject CreateWinPanel(Transform parent, out Text winText)
    {
        GameObject panel = new GameObject("WinPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = panel.GetComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.82f);

        winText = CreateText(panel.transform, "WinText", "BẠN ĐÃ THẮNG!\nĐiểm: 0/0",
            90, new Color32(120, 255, 240, 255), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(1400f, 300f));
        winText.fontStyle = FontStyle.Bold;

        Button backButton = CreateButton(panel.transform, "BackButton", "VỀ MENU",
            new Vector2(0.5f, 0.5f), new Vector2(0f, -140f), new Vector2(420f, 110f),
            new Color32(46, 204, 160, 255));

        panel.SetActive(false);
        return panel;
    }

    // ------------------------------------------------------------------
    // 7. Hàm dựng UI / GameObject dùng chung
    // ------------------------------------------------------------------
    private static Camera CreateCamera(Vector3 position, float orthographicSize)
    {
        GameObject go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.position = position;

        Camera camera = go.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = orthographicSize;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = BackgroundColor;
        camera.farClipPlane = 100f;

        go.AddComponent<AudioListener>();
        return camera;
    }

    private static Canvas CreateCanvas()
    {
        GameObject go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        return canvas;
    }

    private static Text CreateText(Transform parent, string name, string content, int fontSize,
                                   Color color, TextAnchor alignment, Vector2 anchor, Vector2 pivot,
                                   Vector2 anchoredPosition, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Text text = go.GetComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return text;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchor,
                                       Vector2 anchoredPosition, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Image image = go.GetComponent<Image>();
        image.color = color;

        Button button = go.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.85f, 1f, 0.95f, 1f);
        colors.pressedColor = new Color(0.75f, 0.9f, 0.85f, 1f);
        colors.selectedColor = Color.white;
        button.colors = colors;

        CreateText(go.transform, "Label", label, 58, Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);

        return button;
    }

    private static GameObject CreateSpriteObject(string name, Sprite sprite, Vector3 position,
                                                 Vector3 scale, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        go.transform.position = position;
        go.transform.localScale = scale;

        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = sortingOrder;

        return go;
    }

    private static void CreateEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;

        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        go.name = "EventSystem";
    }

    // ------------------------------------------------------------------
    // 8. Scenes In Build
    // ------------------------------------------------------------------
    private static void RegisterScenes()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene($"{ScenesDir}/Menu.unity", true),
            new EditorBuildSettingsScene($"{ScenesDir}/Level1.unity", true)
        };
        Debug.Log("[Bootstrap] Đã thêm Menu + Level1 vào Scenes In Build.");
    }

    // ------------------------------------------------------------------
    // 9. Gán field private/[SerializeField] bằng SerializedObject
    // ------------------------------------------------------------------
    private static void SetPrivateField(Object target, string fieldName, object value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(fieldName);
        if (property == null)
        {
            Debug.LogError($"[Bootstrap] Không tìm thấy field '{fieldName}' trên {target.name}");
            return;
        }

        switch (value)
        {
            case Object obj: property.objectReferenceValue = obj; break;
            case int intValue: property.intValue = intValue; break;
            case float floatValue: property.floatValue = floatValue; break;
            case bool boolValue: property.boolValue = boolValue; break;
            case string stringValue: property.stringValue = stringValue; break;
            case System.Enum enumValue: property.enumValueIndex = System.Convert.ToInt32(enumValue); break;
            default:
                Debug.LogError($"[Bootstrap] Kiểu dữ liệu chưa hỗ trợ: {value?.GetType()}");
                break;
        }

        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }
}
