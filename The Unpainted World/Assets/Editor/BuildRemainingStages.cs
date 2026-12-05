using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BuildRemainingStages
{
    private const string GardenPath = "Assets/Scenes/ForgottenGarden.unity";
    private const string VillagePath = "Assets/Scenes/ColourlessVillage.unity";
    private const string CanvasPath = "Assets/Scenes/LastCanvas.unity";
    private const string SpriteFolder = "Assets/Sprites/Prototype";
    private const string MaterialPath = "Assets/Materials/PrototypeUnlit.mat";

    [MenuItem("The Unpainted World/Build Village and Last Canvas")]
    public static void Build()
    {
        Scene garden = SceneManager.GetActiveScene();
        if (garden.path != GardenPath)
        {
            Debug.LogError("Open ForgottenGarden before building the remaining stages. No scene was changed.");
            return;
        }

        PaintableObject flower = GameObject.Find("Paintable Object")?.GetComponent<PaintableObject>();
        PaintableObject lantern = GameObject.Find("Paintable Object - Azure Lantern")?.GetComponent<PaintableObject>();
        PrototypeHUD gardenHud = Object.FindFirstObjectByType<PrototypeHUD>();
        GardenExitMarker gardenExit = GameObject.Find("Garden Waystone")?.GetComponent<GardenExitMarker>();
        if (flower == null || lantern == null || gardenHud == null || gardenExit == null)
        {
            Debug.LogError("ForgottenGarden must contain its flower, Azure lantern, HUD, and waystone. No scenes were changed.");
            return;
        }

        gardenExit.Configure(flower, lantern, gardenHud, "ColourlessVillage");
        EditorSceneManager.MarkSceneDirty(garden);
        EditorSceneManager.SaveScene(garden);

        Scene village = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildVillageScene(village);
        EditorSceneManager.SaveScene(village, VillagePath);

        Scene canvas = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildLastCanvasScene(canvas);
        EditorSceneManager.SaveScene(canvas, CanvasPath);

        AddBuildScene(VillagePath);
        AddBuildScene(CanvasPath);
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(GardenPath, OpenSceneMode.Single);
        Debug.Log("ColourlessVillage and LastCanvas created. Costs carry from the garden; each completed stage opens the next.");
    }

    private static void BuildVillageScene(Scene scene)
    {
        Sprite ground = LoadSprite("Ground.png");
        Sprite painter = LoadSprite("Painter.png");
        Sprite flower = LoadSprite("UnpaintedFlower.png");
        Sprite backdrop = LoadSprite("Backdrop.png");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (!ValidateAssets(ground, painter, flower, backdrop, material)) return;

        Camera camera = CreateCamera();
        CreateVisual("Colourless Village Backdrop", backdrop, new Vector3(0f, 2.2f, 5f), new Vector3(18f, 5f, 1f), material, new Color(0.72f, 0.72f, 0.76f, 1f), -10);
        CreatePlatform("Village Start Ground", ground, material, new Vector2(-3f, -1.8f), new Vector2(10f, 0.8f));
        GameObject shortcut = CreatePlatform("High Shortcut Platform", ground, material, new Vector2(6f, -0.15f), new Vector2(7.2f, 0.45f));
        GameObject lowRoute = new GameObject("Village Low Stepping Route");
        CreateRouteStone(lowRoute.transform, "Low Step 1", ground, material, new Vector2(3.6f, -1.05f));
        CreateRouteStone(lowRoute.transform, "Low Step 2", ground, material, new Vector2(5.75f, -0.82f));
        CreateRouteStone(lowRoute.transform, "Low Step 3", ground, material, new Vector2(7.9f, -1.05f));
        lowRoute.SetActive(false);
        CreatePlatform("Colourless Village Mid Ground", ground, material, new Vector2(12.7f, -1.8f), new Vector2(7.6f, 0.8f));
        GameObject restoredShore = new GameObject("Windmill Restored Shore");
        CreatePlatformChild(restoredShore.transform, "Restored Shore", ground, material, new Vector2(19.5f, -1.8f), new Vector2(7.8f, 0.8f), new Color(0.7f, 0.72f, 0.66f, 1f));
        restoredShore.SetActive(false);

        PlayerController player = CreatePlayer(painter, material, new Vector3(-5.7f, -0.85f, 0f));
        camera.GetComponent<PlayerCameraFollow>().SetTarget(player.transform);
        PrototypeHUD hud = CreateHud(player, "COLOURLESS VILLAGE");
        CreateCostManager(player);
        new GameObject("Pigment Palette").AddComponent<PigmentPalette>();

        GameObject windmill = CreatePaintable("Paintable Object - Fallen Windmill", flower, material, new Vector3(0.15f, -0.92f, 0f), Pigment.Gold, RestorationCostType.LosePlatform, new Color(0.62f, 0.72f, 0.78f, 1f), shortcut);
        PaintableObject windmillObjective = windmill.GetComponent<PaintableObject>();
        CreateRestorationBridge("Windmill Low Route", windmillObjective, lowRoute, hud, "WINDMILL RESTORED  |  The high shortcut is gone; the low route is open.");

        GameObject fountain = CreatePaintable("Paintable Object - Dry Fountain", flower, material, new Vector3(12.2f, -0.92f, 0f), Pigment.Gold, RestorationCostType.LosePigment, new Color(0.35f, 0.73f, 0.82f, 1f));
        PaintableObject fountainObjective = fountain.GetComponent<PaintableObject>();
        fountainObjective.Configure(Pigment.Gold, RestorationCostType.LosePigment, new Color(0.35f, 0.73f, 0.82f, 1f), null, windmillObjective);
        CreateRestorationBridge("Fountain Shore Bridge", fountainObjective, restoredShore, hud, "FOUNTAIN RESTORED  |  The village shore has returned. Crimson pigment is gone.");
        CreateWaystone("Village Waystone", painter, material, new Vector3(21.3f, -0.9f, 0f), fountainObjective, windmillObjective, hud, "LastCanvas");
        CreateInk(ground, material, player);
    }

    private static void BuildLastCanvasScene(Scene scene)
    {
        Sprite ground = LoadSprite("Ground.png");
        Sprite painter = LoadSprite("Painter.png");
        Sprite flower = LoadSprite("UnpaintedFlower.png");
        Sprite backdrop = LoadSprite("Backdrop.png");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (!ValidateAssets(ground, painter, flower, backdrop, material)) return;

        Camera camera = CreateCamera();
        CreateVisual("Last Canvas Backdrop", backdrop, new Vector3(0f, 2.2f, 5f), new Vector3(18f, 5f, 1f), material, new Color(0.54f, 0.58f, 0.66f, 1f), -10);
        CreatePlatform("Canvas Start Ground", ground, material, new Vector2(-3f, -1.8f), new Vector2(10f, 0.8f));
        GameObject shortcut = CreatePlatform("Canvas Shortcut Platform", ground, material, new Vector2(6f, -0.15f), new Vector2(7.2f, 0.45f));
        GameObject lowRoute = new GameObject("Canvas Low Stepping Route");
        CreateRouteStone(lowRoute.transform, "Canvas Step 1", ground, material, new Vector2(3.6f, -1.05f));
        CreateRouteStone(lowRoute.transform, "Canvas Step 2", ground, material, new Vector2(5.75f, -0.82f));
        CreateRouteStone(lowRoute.transform, "Canvas Step 3", ground, material, new Vector2(7.9f, -1.05f));
        lowRoute.SetActive(false);
        CreatePlatform("Final Canvas Ground", ground, material, new Vector2(12.7f, -1.8f), new Vector2(7.6f, 0.8f));
        CreatePlatform("Final Exit Ground", ground, material, new Vector2(20.3f, -1.8f), new Vector2(8.2f, 0.8f));

        PlayerController player = CreatePlayer(painter, material, new Vector3(-5.7f, -0.85f, 0f));
        camera.GetComponent<PlayerCameraFollow>().SetTarget(player.transform);
        PrototypeHUD hud = CreateHud(player, "LAST CANVAS");
        CreateCostManager(player);
        new GameObject("Pigment Palette").AddComponent<PigmentPalette>();

        GameObject tree = CreatePaintable("Paintable Object - Final Tree", flower, material, new Vector3(0.15f, -0.92f, 0f), Pigment.Gold, RestorationCostType.LosePlatform, new Color(0.34f, 0.7f, 0.45f, 1f), shortcut);
        PaintableObject treeObjective = tree.GetComponent<PaintableObject>();
        CreateRestorationBridge("Final Tree Low Route", treeObjective, lowRoute, hud, "FINAL TREE RESTORED  |  The high shortcut is gone; follow the low path.");

        GameObject escape = CreatePaintable("Final Escape Portal", painter, material, new Vector3(21.1f, -0.72f, 0f), Pigment.Gold, RestorationCostType.LosePigment, new Color(0.45f, 0.76f, 0.96f, 1f));
        PaintableObject escapeObjective = escape.GetComponent<PaintableObject>();
        escapeObjective.Configure(Pigment.Gold, RestorationCostType.LosePigment, new Color(0.45f, 0.76f, 0.96f, 1f), null, treeObjective, true);
        CreateInk(ground, material, player);
    }

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 1.1f, -10f);
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 4.05f;
        camera.backgroundColor = new Color32(28, 31, 39, 255);
        cameraObject.AddComponent<PlayerCameraFollow>();
        return camera;
    }

    private static PlayerController CreatePlayer(Sprite sprite, Material material, Vector3 position)
    {
        GameObject player = CreateVisual("Painter", sprite, position, new Vector3(0.72f, 1.05f, 1f), material, Color.white, 0);
        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        CapsuleCollider2D collider = player.AddComponent<CapsuleCollider2D>();
        collider.size = new Vector2(0.72f, 1.05f);
        GameObject check = new GameObject("Ground Check");
        check.transform.SetParent(player.transform);
        check.transform.localPosition = new Vector3(0f, -0.55f, 0f);
        PlayerController controller = player.AddComponent<PlayerController>();
        SerializedObject serialized = new SerializedObject(controller);
        serialized.FindProperty("groundCheck").objectReferenceValue = check.transform;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return controller;
    }

    private static PrototypeHUD CreateHud(PlayerController player, string title)
    {
        GameObject hudObject = new GameObject("Prototype HUD");
        PrototypeHUD hud = hudObject.AddComponent<PrototypeHUD>();
        SerializedObject serialized = new SerializedObject(hud);
        serialized.FindProperty("player").objectReferenceValue = player;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        hud.SetStageTitle(title);
        return hud;
    }

    private static void CreateCostManager(PlayerController player)
    {
        GameObject manager = new GameObject("Cost Manager");
        manager.AddComponent<CostManager>().Configure(player);
    }

    private static GameObject CreatePaintable(string name, Sprite sprite, Material material, Vector3 position, Pigment pigment, RestorationCostType cost, Color restoredColor, GameObject platformCostTarget = null)
    {
        GameObject item = CreateVisual(name, sprite, position, new Vector3(0.82f, 0.82f, 1f), material, new Color(0.48f, 0.48f, 0.5f, 1f), 1);
        CircleCollider2D collider = item.AddComponent<CircleCollider2D>();
        collider.radius = 0.65f;
        PaintableObject paintable = item.AddComponent<PaintableObject>();
        paintable.Configure(pigment, cost, restoredColor, platformCostTarget);
        return item;
    }

    private static void CreateRestorationBridge(string name, PaintableObject objective, GameObject root, PrototypeHUD hud, string message)
    {
        GameObject controllerObject = new GameObject(name);
        RestorationBridge controller = controllerObject.AddComponent<RestorationBridge>();
        controller.Configure(objective, root, hud, message);
    }

    private static void CreateWaystone(string name, Sprite sprite, Material material, Vector3 position, PaintableObject first, PaintableObject second, PrototypeHUD hud, string nextScene)
    {
        GameObject exit = CreateVisual(name, sprite, position, new Vector3(0.9f, 1.7f, 1f), material, new Color(0.35f, 0.75f, 0.82f, 1f), 2);
        BoxCollider2D collider = exit.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        exit.AddComponent<GardenExitMarker>().Configure(first, second, hud, nextScene);
    }

    private static void CreateInk(Sprite sprite, Material material, PlayerController player)
    {
        GameObject ink = CreateVisual("Advancing Ink", sprite, new Vector3(-14f, 1f, 0f), new Vector3(1.1f, 12f, 1f), material, new Color(0.035f, 0.035f, 0.055f, 0.96f), 5);
        ink.AddComponent<BoxCollider2D>().isTrigger = true;
        ink.AddComponent<CorruptionManager>().Configure(player, 75f, 0.5f, -14f);
    }

    private static GameObject CreatePlatform(string name, Sprite sprite, Material material, Vector2 position, Vector2 size)
    {
        GameObject platform = CreateVisual(name, sprite, new Vector3(position.x, position.y, 0f), new Vector3(size.x, size.y, 1f), material, Color.white, 0);
        platform.AddComponent<BoxCollider2D>();
        return platform;
    }

    private static void CreatePlatformChild(Transform parent, string name, Sprite sprite, Material material, Vector2 position, Vector2 size, Color tint)
    {
        GameObject platform = CreateVisual(name, sprite, new Vector3(position.x, position.y, 0f), new Vector3(size.x, size.y, 1f), material, tint, 0);
        platform.transform.SetParent(parent);
        platform.AddComponent<BoxCollider2D>();
    }

    private static void CreateRouteStone(Transform parent, string name, Sprite sprite, Material material, Vector2 position)
    {
        GameObject stone = CreateVisual(name, sprite, new Vector3(position.x, position.y, 0f), new Vector3(1.6f, 0.4f, 1f), material, new Color(0.5f, 0.7f, 0.72f, 1f), 1);
        stone.transform.SetParent(parent);
        stone.AddComponent<BoxCollider2D>();
    }

    private static GameObject CreateVisual(string name, Sprite sprite, Vector3 position, Vector3 scale, Material material, Color tint, int sortingOrder)
    {
        GameObject item = new GameObject(name);
        item.transform.position = position;
        item.transform.localScale = scale;
        SpriteRenderer renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sharedMaterial = material;
        renderer.color = tint;
        renderer.sortingOrder = sortingOrder;
        return item;
    }

    private static Sprite LoadSprite(string fileName) => AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "/" + fileName);

    private static bool ValidateAssets(Sprite ground, Sprite painter, Sprite flower, Sprite backdrop, Material material)
    {
        if (ground != null && painter != null && flower != null && backdrop != null && material != null) return true;
        Debug.LogError("The prototype placeholder sprites or material are missing. Generate Forgotten Garden assets before building stages.");
        return false;
    }

    private static void AddBuildScene(string path)
    {
        List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Any(scene => scene.path == path))
            scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
