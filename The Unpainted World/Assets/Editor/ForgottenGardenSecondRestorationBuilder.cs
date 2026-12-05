using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ForgottenGardenSecondRestorationBuilder
{
    private const string ScenePath = "Assets/Scenes/ForgottenGarden.unity";
    private const string SpriteFolder = "Assets/Sprites/Prototype";
    private const string MaterialPath = "Assets/Materials/PrototypeUnlit.mat";

    [MenuItem("The Unpainted World/Add Second Restoration (Azure Cost)")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            Debug.LogError("Open Assets/Scenes/ForgottenGarden.unity before adding the second restoration. No scene was changed.");
            return;
        }

        if (GameObject.Find("Paintable Object - Azure Lantern") != null)
        {
            Debug.Log("The Azure Lantern is already in Forgotten Garden; no duplicate objects were created.");
            return;
        }

        Sprite ground = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "/Ground.png");
        Sprite unpainted = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "/UnpaintedFlower.png");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        PaintableObject flower = Object.FindFirstObjectByType<PaintableObject>();
        PrototypeHUD hud = Object.FindFirstObjectByType<PrototypeHUD>();
        CostManager costs = Object.FindFirstObjectByType<CostManager>();
        GardenExitMarker exitMarker = Object.FindFirstObjectByType<GardenExitMarker>();
        GameObject exitObject = GameObject.Find("Garden Waystone");

        if (ground == null || unpainted == null || material == null || player == null || flower == null || hud == null || costs == null || exitMarker == null || exitObject == null)
        {
            Debug.LogError("Forgotten Garden needs its existing prototype route, sprites, material, player, flower, HUD, cost manager, and waystone. No scene objects were added.");
            return;
        }

        PigmentPalette palette = Object.FindFirstObjectByType<PigmentPalette>();
        if (palette == null) new GameObject("Pigment Palette").AddComponent<PigmentPalette>();

        flower.Configure(Pigment.Crimson, RestorationCostType.LoseDoubleJump, new Color(0.24f, 0.78f, 0.42f, 1f));
        costs.Configure(player);

        GameObject lantern = new GameObject("Paintable Object - Azure Lantern");
        lantern.transform.position = new Vector3(17.25f, -0.92f, 0f);
        lantern.transform.localScale = new Vector3(0.82f, 0.82f, 1f);
        SpriteRenderer lanternRenderer = lantern.AddComponent<SpriteRenderer>();
        lanternRenderer.sprite = unpainted;
        lanternRenderer.sharedMaterial = material;
        lanternRenderer.sortingOrder = 1;
        CircleCollider2D lanternCollider = lantern.AddComponent<CircleCollider2D>();
        lanternCollider.radius = 0.65f;
        PaintableObject lanternObjective = lantern.AddComponent<PaintableObject>();
        lanternObjective.Configure(Pigment.Azure, RestorationCostType.LosePigment, new Color(0.2f, 0.68f, 0.96f, 1f));

        GameObject vineLift = new GameObject("Restored Azure Vine Lift");
        GameObject platform = new GameObject("Vine Lift Platform");
        platform.transform.SetParent(vineLift.transform);
        platform.transform.position = new Vector3(20.1f, 0.05f, 0f);
        platform.transform.localScale = new Vector3(2.7f, 0.42f, 1f);
        SpriteRenderer platformRenderer = platform.AddComponent<SpriteRenderer>();
        platformRenderer.sprite = ground;
        platformRenderer.sharedMaterial = material;
        platformRenderer.color = new Color(0.25f, 0.68f, 0.55f, 1f);
        platformRenderer.sortingOrder = 1;
        platform.AddComponent<BoxCollider2D>();

        GameObject vine = new GameObject("Vine Stalk");
        vine.transform.SetParent(vineLift.transform);
        vine.transform.position = new Vector3(19.2f, -0.72f, 0f);
        vine.transform.localScale = new Vector3(0.32f, 1.8f, 1f);
        SpriteRenderer vineRenderer = vine.AddComponent<SpriteRenderer>();
        vineRenderer.sprite = ground;
        vineRenderer.sharedMaterial = material;
        vineRenderer.color = new Color(0.22f, 0.58f, 0.37f, 1f);
        vineRenderer.sortingOrder = 0;
        vineLift.SetActive(false);

        GameObject vineControllerObject = new GameObject("Azure Restoration Vine Lift");
        RestorationBridge vineController = vineControllerObject.AddComponent<RestorationBridge>();
        vineController.Configure(lanternObjective, vineLift, hud, "AZURE LANTERN RESTORED  |  Vine lift raised. Azure pigment is gone.");

        exitMarker.Configure(flower, lanternObjective, hud);
        Transform exitTransform = exitObject.transform;
        exitTransform.position = new Vector3(21.5f, 1.05f, 0f);
        exitTransform.localScale = new Vector3(0.9f, 1.7f, 1f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Azure Lantern added. Select Azure with 2; its restoration costs Azure and raises the vine lift.");
    }
}
