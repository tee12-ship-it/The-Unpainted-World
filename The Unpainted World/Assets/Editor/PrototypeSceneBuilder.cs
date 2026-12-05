using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrototypeSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/Prototype.unity";
    private const string SpriteFolder = "Assets/Sprites/Prototype";
    private const string MaterialPath = "Assets/Materials/PrototypeUnlit.mat";

    [MenuItem("The Unpainted World/Build First Playable Slice")]
    public static void Build()
    {
        EnsureFolder("Assets/Sprites", "Prototype");
        CreateBlockSprite("Painter.png", new Color32(244, 186, 91, 255));
        CreateBlockSprite("Ground.png", new Color32(65, 69, 75, 255));
        CreateBlockSprite("UnpaintedFlower.png", new Color32(119, 119, 119, 255));
        CreateBlockSprite("Backdrop.png", new Color32(43, 47, 56, 255));
        AssetDatabase.Refresh();
        Sprite painter = LoadSprite("Painter.png");
        Sprite ground = LoadSprite("Ground.png");
        Sprite flower = LoadSprite("UnpaintedFlower.png");
        Sprite backdrop = LoadSprite("Backdrop.png");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 1.1f, -10f);
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 4.05f;
        camera.backgroundColor = new Color32(28, 31, 39, 255);

        CreateVisual("Distant Canvas", backdrop, new Vector3(0f, 2.2f, 5f), new Vector3(18f, 5f, 1f), new Color(1f, 1f, 1f, 0.72f));
        CreatePlatform("Starting Ground", ground, new Vector2(-3.5f, -1.8f), new Vector2(9f, 0.8f));
        CreatePlatform("Far Ground", ground, new Vector2(4f, -1.8f), new Vector2(5f, 0.8f));

        GameObject playerObject = CreateVisual("Painter", painter, new Vector3(-5.7f, -0.85f, 0f), new Vector3(0.72f, 1.05f, 1f), Color.white);
        Rigidbody2D body = playerObject.AddComponent<Rigidbody2D>();
        body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        CapsuleCollider2D playerCollider = playerObject.AddComponent<CapsuleCollider2D>();
        playerCollider.size = new Vector2(0.72f, 1.05f);
        GameObject groundCheck = new GameObject("Ground Check");
        groundCheck.transform.SetParent(playerObject.transform);
        groundCheck.transform.localPosition = new Vector3(0f, -0.55f, 0f);
        PlayerController controller = playerObject.AddComponent<PlayerController>();
        SerializedObject controllerData = new SerializedObject(controller);
        controllerData.FindProperty("groundCheck").objectReferenceValue = groundCheck.transform;
        controllerData.ApplyModifiedPropertiesWithoutUndo();

        GameObject flowerObject = CreateVisual("Restoration: Lost Flower", flower, new Vector3(-0.15f, -0.92f, 0f), new Vector3(0.8f, 0.8f, 1f), Color.white);
        CircleCollider2D flowerCollider = flowerObject.AddComponent<CircleCollider2D>();
        flowerCollider.radius = 0.65f;
        PaintableObject paintable = flowerObject.AddComponent<PaintableObject>();
        paintable.name = "Paintable Object";

        GameObject costManagerObject = new GameObject("Cost Manager");
        CostManager costManager = costManagerObject.AddComponent<CostManager>();
        SerializedObject costData = new SerializedObject(costManager);
        costData.FindProperty("player").objectReferenceValue = controller;
        costData.ApplyModifiedPropertiesWithoutUndo();
        GameObject hud = new GameObject("Prototype HUD");
        PrototypeHUD hudComponent = hud.AddComponent<PrototypeHUD>();
        SerializedObject hudData = new SerializedObject(hudComponent);
        hudData.FindProperty("player").objectReferenceValue = controller;
        hudData.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        Debug.Log("Built Prototype scene. Open Assets/Scenes/Prototype.unity and press Play.");
    }

    private static void CreateBlockSprite(string fileName, Color32 color)
    {
        string path = SpriteFolder + "/" + fileName;
        if (!File.Exists(path))
        {
            Texture2D texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            Color32[] pixels = new Color32[256];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            texture.SetPixels32(pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
        }
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 16;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }

    private static Sprite LoadSprite(string fileName) => AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "/" + fileName);

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, child);
    }

    private static GameObject CreateVisual(string name, Sprite sprite, Vector3 position, Vector3 scale, Color tint)
    {
        GameObject gameObject = new GameObject(name);
        gameObject.transform.position = position;
        gameObject.transform.localScale = scale;
        SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = tint;
        renderer.sortingOrder = position.z > 0f ? -10 : 0;
        renderer.sharedMaterial = GetOrCreateUnlitMaterial();
        return gameObject;
    }

    private static Material GetOrCreateUnlitMaterial()
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material != null) return material;

        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        material = new Material(shader);
        AssetDatabase.CreateAsset(material, MaterialPath);
        return material;
    }

    private static void CreatePlatform(string name, Sprite sprite, Vector2 position, Vector2 size)
    {
        GameObject platform = CreateVisual(name, sprite, new Vector3(position.x, position.y, 0f), new Vector3(size.x, size.y, 1f), Color.white);
        BoxCollider2D collider = platform.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
    }
}
