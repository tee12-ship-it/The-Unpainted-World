using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ForgottenGardenRunLoopBuilder
{
    private const string ScenePath = "Assets/Scenes/ForgottenGarden.unity";
    private const string SpritePath = "Assets/Sprites/Prototype/Ground.png";
    private const string MaterialPath = "Assets/Materials/PrototypeUnlit.mat";

    [MenuItem("The Unpainted World/Add Ink Pressure and Restart")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            Debug.LogError("Open Assets/Scenes/ForgottenGarden.unity before adding ink pressure. No scene was changed.");
            return;
        }

        if (GameObject.Find("Advancing Ink") != null)
        {
            Debug.Log("Ink pressure is already in Forgotten Garden; no duplicate was added.");
            return;
        }

        Sprite inkSprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        if (inkSprite == null || material == null || player == null)
        {
            Debug.LogError("Forgotten Garden needs the existing ground sprite, unlit material, and painter. No scene objects were added.");
            return;
        }

        GameObject ink = new GameObject("Advancing Ink");
        ink.transform.position = new Vector3(-14f, 1f, 0f);
        ink.transform.localScale = new Vector3(1.1f, 12f, 1f);
        SpriteRenderer renderer = ink.AddComponent<SpriteRenderer>();
        renderer.sprite = inkSprite;
        renderer.sharedMaterial = material;
        renderer.color = new Color(0.035f, 0.035f, 0.055f, 0.96f);
        renderer.sortingOrder = 2;
        BoxCollider2D trigger = ink.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        CorruptionManager manager = ink.AddComponent<CorruptionManager>();
        manager.Configure(player, 75f, 0.5f, -14f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Advancing ink added. The run ends after 75 seconds or when it catches the painter. Press R or use the restart button after losing.");
    }
}
