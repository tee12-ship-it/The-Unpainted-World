using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ForgottenGardenRouteBuilder
{
    private const string ScenePath = "Assets/Scenes/ForgottenGarden.unity";
    private const string SpriteFolder = "Assets/Sprites/Prototype";
    private const string MaterialPath = "Assets/Materials/PrototypeUnlit.mat";

    [MenuItem("The Unpainted World/Build Forgotten Garden Route")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            Debug.LogError("Open Assets/Scenes/ForgottenGarden.unity before building the route. No scene was changed.");
            return;
        }

        if (GameObject.Find("Restored Garden Stepping Stones") != null)
        {
            Debug.Log("Forgotten Garden route is already present; no duplicate objects were created.");
            return;
        }

        Sprite ground = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "/Ground.png");
        Sprite portal = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "/Painter.png");
        Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        PaintableObject flower = Object.FindFirstObjectByType<PaintableObject>();
        PrototypeHUD hud = Object.FindFirstObjectByType<PrototypeHUD>();
        Camera mainCamera = Camera.main;

        if (ground == null || portal == null || material == null || player == null || flower == null || hud == null || mainCamera == null)
        {
            Debug.LogError("Forgotten Garden needs the existing prototype sprites, player, flower, HUD, camera, and unlit material. No scene objects were added.");
            return;
        }

        GameObject stonesRoot = new GameObject("Restored Garden Stepping Stones");
        Vector2[] positions =
        {
            new Vector2(8.15f, -1.05f),
            new Vector2(10.35f, -0.75f),
            new Vector2(12.55f, -1.05f),
            new Vector2(14.75f, -0.75f)
        };
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject stone = new GameObject("Stepping Stone " + (i + 1));
            stone.transform.SetParent(stonesRoot.transform);
            stone.transform.position = new Vector3(positions[i].x, positions[i].y, 0f);
            stone.transform.localScale = new Vector3(1.6f, 0.4f, 1f);
            SpriteRenderer renderer = stone.AddComponent<SpriteRenderer>();
            renderer.sprite = ground;
            renderer.sharedMaterial = material;
            renderer.color = new Color(0.46f, 0.8f, 0.52f, 1f);
            renderer.sortingOrder = 1;
            stone.AddComponent<BoxCollider2D>();
        }
        stonesRoot.SetActive(false);

        GameObject bridgeControllerObject = new GameObject("Garden Restoration Bridge");
        RestorationBridge bridge = bridgeControllerObject.AddComponent<RestorationBridge>();
        bridge.Configure(flower, stonesRoot, hud);

        GameObject farShore = new GameObject("Garden Exit Shore");
        farShore.transform.position = new Vector3(19.3f, -1.8f, 0f);
        farShore.transform.localScale = new Vector3(7f, 0.8f, 1f);
        SpriteRenderer shoreRenderer = farShore.AddComponent<SpriteRenderer>();
        shoreRenderer.sprite = ground;
        shoreRenderer.sharedMaterial = material;
        shoreRenderer.color = new Color(0.72f, 0.75f, 0.62f, 1f);
        shoreRenderer.sortingOrder = 0;
        farShore.AddComponent<BoxCollider2D>();

        GameObject exit = new GameObject("Garden Waystone");
        exit.transform.position = new Vector3(21.5f, -0.9f, 0f);
        exit.transform.localScale = new Vector3(0.9f, 1.7f, 1f);
        SpriteRenderer exitRenderer = exit.AddComponent<SpriteRenderer>();
        exitRenderer.sprite = portal;
        exitRenderer.sharedMaterial = material;
        exitRenderer.color = new Color(0.35f, 0.75f, 0.82f, 1f);
        exitRenderer.sortingOrder = 2;
        BoxCollider2D exitCollider = exit.AddComponent<BoxCollider2D>();
        exitCollider.isTrigger = true;
        GardenExitMarker exitMarker = exit.AddComponent<GardenExitMarker>();
        exitMarker.Configure(flower, hud);

        PlayerCameraFollow follow = mainCamera.GetComponent<PlayerCameraFollow>();
        if (follow == null) follow = mainCamera.gameObject.AddComponent<PlayerCameraFollow>();
        follow.SetTarget(player.transform);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Forgotten Garden route added: restore the flower to reveal the stepping stones, then reach the waystone.");
    }
}
