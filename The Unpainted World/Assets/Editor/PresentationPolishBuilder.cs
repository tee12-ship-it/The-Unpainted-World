using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;


public static class PresentationPolishBuilder
{
    private const float PlayerFootOffset = 0.55f;
    private const string ControllerPath = "Assets/Character/CharacterReference/Animations/Painter.controller";

    private sealed class CharacterSheet
    {
        public string path;
        public string prefix;
        public int frameCount;
        public float pixelsPerUnit;
        public float framesPerSecond;
    }

    private static readonly CharacterSheet[] CharacterSheets =
    {
        new CharacterSheet { path = "Assets/Character/CharacterReference/Idle/Girl_Idle_Spritesheet.png", prefix = "Girl_Idle_Spritesheet", frameCount = 6, pixelsPerUnit = 420f, framesPerSecond = 2f },
        new CharacterSheet { path = "Assets/Character/CharacterReference/Walk/Girl_Walk_Spritesheet.png", prefix = "Girl_Walk_Spritesheet", frameCount = 8, pixelsPerUnit = 280f, framesPerSecond = 8f },
        new CharacterSheet { path = "Assets/Character/CharacterReference/Run/Girl_Run_Spritesheet.png", prefix = "Girl_Run_Spritesheet", frameCount = 8, pixelsPerUnit = 270f, framesPerSecond = 12f },
        new CharacterSheet { path = "Assets/Character/CharacterReference/Jump/Girl_Jump_Spritesheet.png", prefix = "Girl_Jump_Spritesheet", frameCount = 5, pixelsPerUnit = 350f, framesPerSecond = 10f },
        new CharacterSheet { path = "Assets/Character/CharacterReference/Fall/Girl_Fall_Spritesheet.png", prefix = "Girl_Fall_Spritesheet", frameCount = 4, pixelsPerUnit = 420f, framesPerSecond = 8f },
        new CharacterSheet { path = "Assets/Character/CharacterReference/Painting/Girl_Paint_Spritesheet.png", prefix = "Girl_Paint_Spritesheet", frameCount = 6, pixelsPerUnit = 420f, framesPerSecond = 10f }
    };

    [MenuItem("The Unpainted World/Fix Character and Finish Stage Art")]
    public static void Build()
    {
        try
        {
            foreach (CharacterSheet sheet in CharacterSheets) PrepareSheet(sheet);
            AssetDatabase.SaveAssets();
            ConfigureCharacterAnimations();

            PolishScene("Assets/Scenes/ForgottenGarden.unity", new Color32(157, 206, 214, 255), StageTheme.Garden);
            PolishScene("Assets/Scenes/ColourlessVillage.unity", new Color32(177, 192, 194, 255), StageTheme.Village);
            PolishScene("Assets/Scenes/LastCanvas.unity", new Color32(64, 57, 85, 255), StageTheme.LastCanvas);
            EditorSceneManager.OpenScene("Assets/Scenes/ForgottenGarden.unity", OpenSceneMode.Single);

            AssetDatabase.SaveAssets();
            Debug.Log("Presentation pass complete: grounded sprite pivots, movement animations, natural-proportion terrain, and stage backgrounds were saved for all three levels.");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    private static void PrepareSheet(CharacterSheet sheet)
    {
        TextureImporter importer = AssetImporter.GetAtPath(sheet.path) as TextureImporter;
        if (importer == null) throw new InvalidOperationException("Missing character sheet importer: " + sheet.path);

        string fullPath = System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath).FullName, sheet.path);
        byte[] pngHeader = System.IO.File.ReadAllBytes(fullPath);
        int sourceWidth = ReadBigEndianInt(pngHeader, 16);
        int sourceHeight = ReadBigEndianInt(pngHeader, 20);
        if (sourceWidth % sheet.frameCount != 0)
            throw new InvalidOperationException(sheet.path + " width is not divisible into " + sheet.frameCount + " frames.");

        int frameWidth = sourceWidth / sheet.frameCount;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.maxTextureSize = 4096;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.spritePixelsPerUnit = sheet.pixelsPerUnit;
        importer.isReadable = true;
        importer.SaveAndReimport();

        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(sheet.path);
        if (texture == null) throw new InvalidOperationException("Could not read character sheet pixels: " + sheet.path);
        Color32[] pixels = texture.GetPixels32();

        SpriteDataProviderFactories factories = new SpriteDataProviderFactories();
        factories.Init();
        importer = AssetImporter.GetAtPath(sheet.path) as TextureImporter;
        ISpriteEditorDataProvider dataProvider = factories.GetSpriteEditorDataProviderFromObject(importer);
        if (dataProvider == null) throw new InvalidOperationException("The Sprite Editor data provider is unavailable for " + sheet.path);
        dataProvider.InitSpriteEditorDataProvider();
        SpriteRect[] previousRects = dataProvider.GetSpriteRects();
        Dictionary<string, SpriteRect> previousByName = previousRects.ToDictionary(rect => rect.name, rect => rect);
        SpriteRect[] rects = new SpriteRect[sheet.frameCount];
        for (int frame = 0; frame < rects.Length; frame++)
        {
            int x0 = frame * frameWidth;
            int lowestOpaqueY = sourceHeight;
            for (int y = 0; y < sourceHeight && lowestOpaqueY == sourceHeight; y++)
            {
                int row = y * sourceWidth;
                for (int x = x0; x < x0 + frameWidth; x++)
                {
                    if (pixels[row + x].a > 16)
                    {
                        lowestOpaqueY = y;
                        break;
                    }
                }
            }
            if (lowestOpaqueY == sourceHeight)
                throw new InvalidOperationException("Empty frame " + frame + " in " + sheet.path);

            float pivotPixelY = lowestOpaqueY + PlayerFootOffset * sheet.pixelsPerUnit / 1.05f;
            string spriteName = sheet.prefix + "_" + frame;
            previousByName.TryGetValue(spriteName, out SpriteRect previousRect);
            rects[frame] = new SpriteRect
            {
                name = spriteName,
                spriteID = previousRect != null ? previousRect.spriteID : GUID.Generate(),
                rect = new Rect(x0, 0, frameWidth, sourceHeight),
                alignment = SpriteAlignment.Custom,
                pivot = new Vector2(0.5f, Mathf.Clamp01(pivotPixelY / sourceHeight)),
                border = previousRect != null ? previousRect.border : Vector4.zero
            };
        }

        dataProvider.SetSpriteRects(rects);
        ISpriteNameFileIdDataProvider nameIds = dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        if (nameIds != null)
            nameIds.SetNameFileIdPairs(rects.Select(rect => new SpriteNameFileIdPair(rect.name, rect.spriteID)));
        dataProvider.Apply();
        importer.SaveAndReimport();
        importer = AssetImporter.GetAtPath(sheet.path) as TextureImporter;
        importer.isReadable = false;
        importer.SaveAndReimport();
    }

    private static void ConfigureCharacterAnimations()
    {
        Sprite[] idle = LoadFrames(CharacterSheets[0]);
        Sprite[] walk = LoadFrames(CharacterSheets[1]);
        Sprite[] run = LoadFrames(CharacterSheets[2]);
        Sprite[] jump = LoadFrames(CharacterSheets[3]);
        Sprite[] fall = LoadFrames(CharacterSheets[4]);
        Sprite[] paint = LoadFrames(CharacterSheets[5]);

        AnimationClip idleClip = CreateClip("Assets/Character/CharacterReference/Animations/Player_Idle.anim", "Player_Idle", new[] { idle[0] }, 1f, true);
        AnimationClip walkClip = CreateClip("Assets/Character/CharacterReference/Animations/Player_Walk.anim", "Player_Walk", walk, 8f, true);
        AnimationClip runClip = CreateClip("Assets/Character/CharacterReference/Animations/Player_Run.anim", "Player_Run", run, 12f, true);
        AnimationClip jumpClip = CreateClip("Assets/Character/CharacterReference/Animations/Player_Jump.anim", "Player_Jump", jump, 10f, false);
        AnimationClip fallClip = CreateClip("Assets/Character/CharacterReference/Animations/Player_Fall.anim", "Player_Fall", fall, 8f, true);
        AnimationClip paintClip = CreateClip("Assets/Character/CharacterReference/Animations/Player_Paint.anim", "Player_Paint", paint, 10f, true);

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null) throw new InvalidOperationException("Missing Animator Controller: " + ControllerPath);
        controller.parameters = new[]
        {
            new AnimatorControllerParameter { name = "MoveSpeed", type = AnimatorControllerParameterType.Float, defaultFloat = 0f },
            new AnimatorControllerParameter { name = "VerticalSpeed", type = AnimatorControllerParameterType.Float, defaultFloat = 0f },
            new AnimatorControllerParameter { name = "Grounded", type = AnimatorControllerParameterType.Bool, defaultBool = true },
            new AnimatorControllerParameter { name = "Sprinting", type = AnimatorControllerParameterType.Bool, defaultBool = false },
            new AnimatorControllerParameter { name = "Painting", type = AnimatorControllerParameterType.Bool, defaultBool = false }
        };

        AnimatorControllerLayer layer = controller.layers[0];
        AnimatorStateMachine machine = layer.stateMachine;
        RemoveStateTransitions(machine);
        AnimatorState idleState = GetOrCreateState(machine, "Player_Idle", idleClip, new Vector3(250, 100));
        AnimatorState walkState = GetOrCreateState(machine, "Player_Walk", walkClip, new Vector3(450, 100));
        AnimatorState runState = GetOrCreateState(machine, "Player_Run", runClip, new Vector3(650, 100));
        AnimatorState jumpState = GetOrCreateState(machine, "Player_Jump", jumpClip, new Vector3(450, 250));
        AnimatorState fallState = GetOrCreateState(machine, "Player_Fall", fallClip, new Vector3(650, 250));
        AnimatorState paintState = GetOrCreateState(machine, "Player_Paint", paintClip, new Vector3(250, 250));
        machine.defaultState = idleState;

        AddAnyTransition(machine, paintState, (AnimatorConditionMode.If, "Painting", 0f));
        AddAnyTransition(machine, jumpState, (AnimatorConditionMode.IfNot, "Grounded", 0f), (AnimatorConditionMode.Greater, "VerticalSpeed", 0.05f));
        AddAnyTransition(machine, fallState, (AnimatorConditionMode.IfNot, "Grounded", 0f), (AnimatorConditionMode.Less, "VerticalSpeed", 0.05f));
        AddAnyTransition(machine, runState, (AnimatorConditionMode.If, "Grounded", 0f), (AnimatorConditionMode.Greater, "MoveSpeed", 0.01f), (AnimatorConditionMode.If, "Sprinting", 0f));
        AddAnyTransition(machine, walkState, (AnimatorConditionMode.If, "Grounded", 0f), (AnimatorConditionMode.Greater, "MoveSpeed", 0.01f), (AnimatorConditionMode.IfNot, "Sprinting", 0f));
        AddAnyTransition(machine, idleState, (AnimatorConditionMode.If, "Grounded", 0f), (AnimatorConditionMode.Less, "MoveSpeed", 0.01f), (AnimatorConditionMode.IfNot, "Painting", 0f));

        EditorUtility.SetDirty(controller);
    }

    private static Sprite[] LoadFrames(CharacterSheet sheet)
    {
        Dictionary<string, Sprite> sprites = AssetDatabase.LoadAllAssetsAtPath(sheet.path)
            .OfType<Sprite>().ToDictionary(sprite => sprite.name, sprite => sprite);
        Sprite[] frames = new Sprite[sheet.frameCount];
        for (int i = 0; i < frames.Length; i++)
        {
            if (!sprites.TryGetValue(sheet.prefix + "_" + i, out frames[i]))
                throw new InvalidOperationException("Missing sliced sprite " + sheet.prefix + "_" + i + " in " + sheet.path);
        }
        return frames;
    }

    private static AnimationClip CreateClip(string path, string name, Sprite[] frames, float fps, bool loop)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip { name = name };
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.ClearCurves();
        clip.frameRate = fps;
        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length];
        for (int i = 0; i < frames.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        settings.loopBlend = loop;
        settings.keepOriginalPositionY = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AnimatorState GetOrCreateState(AnimatorStateMachine machine, string name, Motion motion, Vector3 position)
    {
        AnimatorState state = machine.states.Select(item => item.state).FirstOrDefault(item => item.name == name);
        if (state == null) state = machine.AddState(name, position);
        state.motion = motion;
        state.speed = 1f;
        return state;
    }

    private static void RemoveStateTransitions(AnimatorStateMachine machine)
    {
        foreach (AnimatorStateTransition transition in machine.anyStateTransitions)
            machine.RemoveAnyStateTransition(transition);
        foreach (AnimatorState state in machine.states.Select(item => item.state))
            foreach (AnimatorStateTransition transition in state.transitions)
                state.RemoveTransition(transition);
    }

    private static void AddAnyTransition(AnimatorStateMachine machine, AnimatorState destination,
        params (AnimatorConditionMode mode, string parameter, float threshold)[] conditions)
    {
        AnimatorStateTransition transition = machine.AddAnyStateTransition(destination);
        transition.hasExitTime = false;
        transition.duration = 0.04f;
        transition.canTransitionToSelf = false;
        foreach (var condition in conditions)
            transition.AddCondition(condition.mode, condition.threshold, condition.parameter);
    }

    private static int ReadBigEndianInt(byte[] bytes, int offset)
    {
        if (bytes.Length < offset + 4) throw new InvalidOperationException("Invalid PNG header.");
        return (bytes[offset] << 24) | (bytes[offset + 1] << 16) | (bytes[offset + 2] << 8) | bytes[offset + 3];
    }

    private enum StageTheme { Garden, Village, LastCanvas }

    private static void PolishScene(string scenePath, Color32 skyColor, StageTheme theme)
    {
        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        Camera camera = Camera.main;
        if (camera == null) throw new InvalidOperationException("Missing Main Camera in " + scenePath);
        camera.backgroundColor = skyColor;
        // These are 2D sprite levels; baked 3D occlusion can incorrectly hide the player sprite.
        camera.useOcclusionCulling = false;
        GameObject advancingInk = GameObject.Find("Advancing Ink");
        if (advancingInk != null)
        {
            SpriteRenderer inkRenderer = advancingInk.GetComponent<SpriteRenderer>();
            if (inkRenderer != null) inkRenderer.sortingOrder = 2;
        }

        foreach (SpriteRenderer renderer in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            if (renderer.gameObject.name == "Distant Canvas" || renderer.gameObject.name.EndsWith(" Backdrop", StringComparison.Ordinal))
                renderer.enabled = false;
        }

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        Sprite idle = LoadFrames(CharacterSheets[0])[0];
        foreach (PlayerController player in UnityEngine.Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
        {
            Animator animator = player.GetComponent<Animator>();
            if (animator == null) animator = player.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            SpriteRenderer renderer = player.GetComponent<SpriteRenderer>();
            player.transform.localScale = new Vector3(1.2f, 1.05f, 1f);
            if (renderer != null)
            {
                renderer.sprite = idle;
                renderer.color = Color.white;
                // Keep the playable character clearly readable above foreground foliage.
                renderer.sortingOrder = 20;
            }
        }

        AddGroundAndPlatformArt(scene);
        AddStageBackground(scene, theme);
        PlaceExistingGardenDecor(scene, theme);
        AddStageDecor(scene, theme);
        ReplaceAvailablePaintableArtwork(scene, theme);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void AddGroundAndPlatformArt(Scene scene)
    {
        Sprite baseTile = LoadSprite("Assets/Environment/Tileset/Terrain_Pieces/Ground_Block_A.png");
        Sprite leftTile = LoadSprite("Assets/Environment/Tileset/Terrain_Pieces/Ground_Block_Vine_Left.png");
        Sprite rightTile = LoadSprite("Assets/Environment/Tileset/Terrain_Pieces/Ground_Block_Vine_Right.png");
        Sprite largeIsland = LoadSprite("Assets/Environment/Platforms/Floating_Grass_Large.png");
        Sprite mediumIsland = LoadSprite("Assets/Environment/Platforms/Floating_Grass_Medium.png");
        Sprite smallIsland = LoadSprite("Assets/Environment/Platforms/Floating_Grass_Small.png");
        Sprite stone = LoadSprite("Assets/Environment/Platforms/Stone_Platform_Short.png");
        if (baseTile == null || leftTile == null || rightTile == null || largeIsland == null || mediumIsland == null || smallIsland == null || stone == null)
            throw new InvalidOperationException("One or more existing terrain/platform sprites could not be loaded.");

        foreach (BoxCollider2D collider in UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (collider.gameObject.scene != scene || collider.isTrigger) continue;
            SpriteRenderer original = collider.GetComponent<SpriteRenderer>();
            if (original == null) continue;
            string objectName = collider.gameObject.name;
            if (objectName.IndexOf("Ground", StringComparison.OrdinalIgnoreCase) >= 0 || objectName.IndexOf("Shore", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (collider.bounds.size.x < 4f) continue;
                AddTiledGround(collider, original, baseTile, leftTile, rightTile);
            }
            else if (objectName.IndexOf("Step", StringComparison.OrdinalIgnoreCase) >= 0 || objectName.IndexOf("Stone", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                AddPlatformArt(collider, original, stone, 2);
            }
            else if (objectName.IndexOf("Platform", StringComparison.OrdinalIgnoreCase) >= 0 || objectName.IndexOf("Bridge", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Sprite art = collider.bounds.size.x > 6f ? largeIsland : collider.bounds.size.x > 3.4f ? mediumIsland : smallIsland;
                AddPlatformArt(collider, original, art, 3);
            }
        }
    }

    private static void AddTiledGround(BoxCollider2D collider, SpriteRenderer original, Sprite baseTile, Sprite leftTile, Sprite rightTile)
    {
        Transform oldGroup = collider.transform.Find("__GeneratedTerrainArt");
        if (oldGroup != null) UnityEngine.Object.DestroyImmediate(oldGroup.gameObject);
        original.enabled = false;
        Transform group = CreateWorldScaleGroup(collider.transform, "__GeneratedTerrainArt");

        float width = collider.bounds.size.x;
        float top = collider.bounds.max.y;
        float tileWidth = baseTile.bounds.size.x;
        int count = Mathf.Max(1, Mathf.RoundToInt(width / tileWidth));
        float scaleX = width / (count * tileWidth);
        float startX = collider.bounds.center.x - width * 0.5f + tileWidth * scaleX * 0.5f;
        for (int i = 0; i < count; i++)
        {
            Sprite tile = i == 0 ? leftTile : i == count - 1 ? rightTile : baseTile;
            Vector3 position = new Vector3(startX + i * tileWidth * scaleX, top - tile.bounds.max.y, 0f);
            CreateSpriteChild(group, "Terrain Tile " + (i + 1), tile, position, new Vector3(scaleX, 1f, 1f), 0, original.sharedMaterial, Color.white);
        }
    }

    private static void AddPlatformArt(BoxCollider2D collider, SpriteRenderer original, Sprite sprite, int sortingOrder)
    {
        Transform oldGroup = collider.transform.Find("__GeneratedTerrainArt");
        if (oldGroup != null) UnityEngine.Object.DestroyImmediate(oldGroup.gameObject);
        original.enabled = false;
        Transform group = CreateWorldScaleGroup(collider.transform, "__GeneratedTerrainArt");
        float uniformScale = Mathf.Min(1f, collider.bounds.size.x / sprite.bounds.size.x);
        float top = collider.bounds.max.y;
        Vector3 position = new Vector3(collider.bounds.center.x, top - sprite.bounds.max.y * uniformScale, 0f);
        CreateSpriteChild(group, "Platform Artwork", sprite, position, new Vector3(uniformScale, uniformScale, 1f), sortingOrder, original.sharedMaterial, Color.white);
    }

    private static Transform CreateWorldScaleGroup(Transform parent, string name)
    {
        GameObject group = new GameObject(name);
        group.transform.position = parent.position;
        group.transform.rotation = parent.rotation;
        group.transform.localScale = Vector3.one;
        group.transform.SetParent(parent, true);
        return group.transform;
    }

    private static void AddStageBackground(Scene scene, StageTheme theme)
    {
        GameObject old = scene.GetRootGameObjects().FirstOrDefault(item => item.name == "__GeneratedBackgroundArt");
        if (old != null) UnityEngine.Object.DestroyImmediate(old);
        GameObject root = new GameObject("__GeneratedBackgroundArt");
        Sprite[] trees;
        Color tint;
        switch (theme)
        {
            case StageTheme.Village:
                trees = new[] { LoadSprite("Assets/Environment/Decorations/Trees/Tree_Leafy_Small.png"), LoadSprite("Assets/Environment/Decorations/Trees/Tree_Pink_Blossom_Large.png") };
                tint = new Color(0.68f, 0.72f, 0.74f, 0.62f);
                break;
            case StageTheme.LastCanvas:
                trees = new[] { LoadSprite("Assets/Environment/Corruptions/Static_PNGs/Corrupted_Dead_Tree.png"), LoadSprite("Assets/Environment/Decorations/Trees/Tree_Leafy_Small.png") };
                tint = new Color(0.47f, 0.40f, 0.57f, 0.82f);
                break;
            default:
                trees = new[] { LoadSprite("Assets/Environment/Decorations/Trees/Tree_Leafy_Small.png"), LoadSprite("Assets/Environment/Decorations/Trees/Tree_Pink_Blossom_Large.png") };
                tint = new Color(0.78f, 0.88f, 0.73f, 0.74f);
                break;
        }
        if (trees.Any(tree => tree == null)) throw new InvalidOperationException("A stage background tree sprite could not be loaded.");

        for (int i = 0; i < 10; i++)
        {
            float x = -16f + i * 5.8f;
            Sprite tree = trees[(i + (int)theme) % trees.Length];
            float scale = 0.82f + (i % 3) * 0.12f;
            float baseY = -1.38f;
            float y = baseY - tree.bounds.min.y * scale;
            CreateSpriteChild(root.transform, "Horizon Tree " + i, tree, new Vector3(x, y, 0f), new Vector3(scale, scale, 1f), -20, null, tint);
        }
    }

    private static void PlaceExistingGardenDecor(Scene scene, StageTheme theme)
    {
        if (theme != StageTheme.Garden) return;
        BoxCollider2D[] grounds = UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(collider => collider.gameObject.scene == scene && !collider.isTrigger && collider.gameObject.name.Contains("Ground"))
            .ToArray();
        if (grounds.Length == 0) return;
        float groundTop = grounds.OrderBy(collider => Mathf.Abs(collider.bounds.center.x + 3.5f)).First().bounds.max.y;
        GameObject tree = GameObject.Find("Tree_Enchanted_Large_0");
        if (tree != null)
        {
            tree.transform.position = new Vector3(5.057f, groundTop, tree.transform.position.z);
            SpriteRenderer renderer = tree.GetComponent<SpriteRenderer>();
            if (renderer != null) renderer.sortingOrder = 4;
        }
        // Keep the original scene mushroom (separate from the generated foreground set)
        // clear of the Painter's spawn point at x = -5.7.
        GameObject originalMushroom = scene.GetRootGameObjects().FirstOrDefault(item => item.name == "Garden Mushroom");
        if (originalMushroom != null)
        {
            originalMushroom.transform.position = new Vector3(-13f, groundTop, originalMushroom.transform.position.z);
            SpriteRenderer renderer = originalMushroom.GetComponent<SpriteRenderer>();
            if (renderer != null) renderer.sortingOrder = 4;
        }
        foreach (string flowerName in new[] { "Flower_Cluster_Pink_0", "Flower_Cluster_Pink_0 (1)" })
        {
            GameObject flower = GameObject.Find(flowerName);
            if (flower == null) continue;
            flower.transform.position = new Vector3(flower.transform.position.x, groundTop, flower.transform.position.z);
            SpriteRenderer renderer = flower.GetComponent<SpriteRenderer>();
            if (renderer != null) renderer.sortingOrder = 4;
        }
    }

    private static void AddStageDecor(Scene scene, StageTheme theme)
    {
        GameObject old = scene.GetRootGameObjects().FirstOrDefault(item => item.name == "__GeneratedForegroundDecor");
        if (old != null) UnityEngine.Object.DestroyImmediate(old);
        GameObject root = new GameObject("__GeneratedForegroundDecor");
        switch (theme)
        {
            case StageTheme.Village:
                AddDecor(root.transform, "Ruined Doorway", "Assets/Environment/Terrain/Doors/Ancient_Doorway_Unpainted.png", 3.7f, -1.4f, 4);
                AddDecor(root.transform, "Village Blossom Tree", "Assets/Environment/Decorations/Trees/Tree_Pink_Blossom_Large.png", 16f, -1.4f, 3);
                AddDecor(root.transform, "Village Flower Bush", "Assets/Environment/Decorations/Bushes/Bush_Flowering_Pink.png", 10.8f, -1.4f, 4);
                AddDecor(root.transform, "Village Ruin Bush", "Assets/Environment/Decorations/Bushes/Bush_Rounded_Green.png", -9f, -1.4f, 4);
                AddDecor(root.transform, "Village Mushrooms", "Assets/Environment/Decorations/Mushrooms/Mushroom_Cluster_Red.png", 21.8f, -1.4f, 4);
                break;
            case StageTheme.LastCanvas:
                AddDecor(root.transform, "Corrupted Dead Tree", "Assets/Environment/Corruptions/Static_PNGs/Corrupted_Dead_Tree.png", 6.4f, -1.4f, 4);
                AddDecor(root.transform, "Corrupted Bush", "Assets/Environment/Corruptions/Static_PNGs/Corrupted_Bush.png", 14.6f, -1.4f, 4);
                AddDecor(root.transform, "Canvas Ink Pool A", "Assets/Environment/Corruptions/Static_PNGs/Ink_Puddle_Medium.png", 1.5f, -1.4f, 3);
                AddDecor(root.transform, "Canvas Ink Pool B", "Assets/Environment/Corruptions/Static_PNGs/Ink_Puddle_Small.png", 18f, -1.4f, 3);
                AddDecor(root.transform, "Canvas Smoke", "Assets/Environment/Corruptions/Static_PNGs/Purple_Black_Smoke_Wisps.png", 11.4f, -0.4f, -2, 0.68f);
                break;
            default:
                AddDecor(root.transform, "Garden White Flowers", "Assets/Environment/Decorations/Flowers/Flower_Cluster_White.png", 2.4f, -1.4f, 4);
                AddDecor(root.transform, "Garden Yellow Flowers", "Assets/Environment/Decorations/Flowers/Flower_Cluster_Yellow.png", 16.8f, -1.4f, 4);
                AddDecor(root.transform, "Garden Fern", "Assets/Environment/Decorations/Plants/Fern_Leafy.png", 7.1f, -1.4f, 4);
                AddDecor(root.transform, "Garden Mushroom", "Assets/Environment/Decorations/Mushrooms/Mushroom_Cluster_Red.png", -15f, -1.4f, 4);
                break;
        }
    }

    private static void ReplaceAvailablePaintableArtwork(Scene scene, StageTheme theme)
    {
        IEnumerable<PaintableObject> objects = UnityEngine.Object.FindObjectsByType<PaintableObject>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(item => item.gameObject.scene == scene);
        foreach (PaintableObject item in objects)
        {
            string name = item.gameObject.name;
            string spritePath = null;
            if (name == "Paintable Object") spritePath = "Assets/Environment/Terrain/Flowers/Flower_Cluster_Unpainted.png";
            else if (name.IndexOf("Azure Lantern", StringComparison.OrdinalIgnoreCase) >= 0) spritePath = "Assets/Environment/Terrain/Crystals/Crystal_Cluster_Unpainted.png";
            else if (name.IndexOf("Final Tree", StringComparison.OrdinalIgnoreCase) >= 0) spritePath = "Assets/Environment/Terrain/Trees/Magical_Tree_Unpainted.png";
            else if (name.IndexOf("Fountain", StringComparison.OrdinalIgnoreCase) >= 0) spritePath = "Assets/Environment/Terrain/Crystals/Crystal_Cluster_Unpainted.png";
            if (spritePath == null) continue;
            SpriteRenderer renderer = item.GetComponent<SpriteRenderer>();
            Sprite replacement = LoadSprite(spritePath);
            if (renderer == null || replacement == null) continue;
            renderer.sprite = replacement;
            renderer.color = Color.white;
            renderer.sortingOrder = 4;
            BoxCollider2D ground = UnityEngine.Object.FindObjectsByType<BoxCollider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(collider => collider.gameObject.scene == scene && !collider.isTrigger && collider.gameObject.name.Contains("Ground"))
                .OrderBy(collider => Mathf.Abs(collider.bounds.center.x - item.transform.position.x))
                .FirstOrDefault();
            if (ground != null)
            {
                float verticalCorrection = ground.bounds.max.y - renderer.bounds.min.y;
                item.transform.position += Vector3.up * verticalCorrection;
            }
        }
    }

    private static void AddDecor(Transform root, string name, string path, float x, float groundTop, int sortingOrder, float scale = 1f)
    {
        Sprite sprite = LoadSprite(path);
        if (sprite == null) throw new InvalidOperationException("Missing decoration sprite: " + path);
        float y = groundTop - sprite.bounds.min.y * scale;
        CreateSpriteChild(root, name, sprite, new Vector3(x, y, 0f), new Vector3(scale, scale, 1f), sortingOrder, null, Color.white);
    }

    private static GameObject CreateSpriteChild(Transform parent, string name, Sprite sprite, Vector3 worldPosition, Vector3 worldScale, int sortingOrder, Material material, Color tint)
    {
        GameObject gameObject = new GameObject(name);
        gameObject.transform.position = worldPosition;
        gameObject.transform.localScale = worldScale;
        gameObject.transform.SetParent(parent, true);
        SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = tint;
        renderer.sortingOrder = sortingOrder;
        if (material != null) renderer.sharedMaterial = material;
        return gameObject;
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null) return sprite;
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
    }
}
