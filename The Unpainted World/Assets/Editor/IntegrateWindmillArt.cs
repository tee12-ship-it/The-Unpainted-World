using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class IntegrateWindmillArt
{
    private const string UnpaintedPath = "Assets/Environment/Terrain/Windmills/Windmill_Unpainted.png";
    private const string RestoredPath = "Assets/Environment/Terrain/Windmills/Windmill_Restored.png";
    private const string ScenePath = "Assets/Scenes/ColourlessVillage.unity";

    [MenuItem("The Unpainted World/Integrate Village Windmill Art")]
    public static void Integrate()
    {
        ConfigureImporter(UnpaintedPath);
        ConfigureImporter(RestoredPath);
        AssetDatabase.Refresh();

        Sprite unpainted = AssetDatabase.LoadAssetAtPath<Sprite>(UnpaintedPath);
        Sprite restored = AssetDatabase.LoadAssetAtPath<Sprite>(RestoredPath);
        if (unpainted == null || restored == null)
        {
            Debug.LogError("Windmill sprites failed to import. Both PNGs must import as Sprite (2D and UI).");
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        GameObject windmill = FindInScene(scene, "Paintable Object - Fallen Windmill");
        if (windmill == null)
        {
            Debug.LogError("Could not find 'Paintable Object - Fallen Windmill' in ColourlessVillage.");
            return;
        }

        SpriteRenderer renderer = windmill.GetComponent<SpriteRenderer>();
        PaintableObject paintable = windmill.GetComponent<PaintableObject>();
        if (renderer == null || paintable == null)
        {
            Debug.LogError("Village windmill is missing its SpriteRenderer or PaintableObject component.");
            return;
        }

        Undo.RecordObject(renderer, "Assign windmill sprites");
        renderer.sprite = unpainted;
        renderer.color = Color.white;
        renderer.sortingOrder = 4;

        SerializedObject serializedPaintable = new SerializedObject(paintable);
        serializedPaintable.FindProperty("restoredSprite").objectReferenceValue = restored;
        serializedPaintable.ApplyModifiedProperties();

        EditorUtility.SetDirty(renderer);
        EditorUtility.SetDirty(paintable);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Village windmill now uses the paired unpainted and restored artwork. Existing transform, colliders, pigments, costs and progression references were preserved.");
    }

    private static void ConfigureImporter(string path)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 340f;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        importer.SaveAndReimport();
    }

    private static GameObject FindInScene(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Transform[] children = root.GetComponentsInChildren<Transform>(true);
            foreach (Transform child in children)
                if (child.name == objectName) return child.gameObject;
        }
        return null;
    }
}
