#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>Creates only the V2 Carlos vertical-slice scene; existing scenes and Build Settings are untouched.</summary>
public static class PrologueCarlosV2SceneBuilder
{
    private const string ScenePath = "Assets/_FateInUSA/Scenes/Prologue_Carlos_V2.unity";
    private const string Generated = "Assets/_FateInUSA/Generated";
    private const float GroundTopY = 0f;
    private const int BackgroundOrder = -20;
    private const int MidgroundOrder = -5;
    private const int GameplayOrder = 10;
    private const int ForegroundOrder = 20;
    private const float LevelStartX = -8f;
    private const int StreetModuleCount = 24;
    // Carlos is the scale reference: 1.7 world units = an adult human.
    private const float CharacterScale = 0.70f;
    private const float BuildingScale = 1.35f;
    private const float StreetLampScale = 1.80f;

    [MenuItem("Fate in USA/Build/Build Prologue Carlos V2")]
    public static void BuildPrologueCarlosV2()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject cameraObject = CreateCamera();
        GameSessionState session = new GameObject("GameSessionState").AddComponent<GameSessionState>();
        ObjectiveTracker tracker = new GameObject("ObjectiveTracker").AddComponent<ObjectiveTracker>();
        tracker.ConfigureRequiredEvidenceIdsIfEmpty("carlos_phone_evidence");

        // Road and sidewalk are placed edge-to-edge from their real collider
        // widths. This is a continuous physical route, not a row of spaced sprites.
        CreateGroundStrip("Environment/Ground", "Ground_road_module_", LevelStartX, GroundTopY - 1.15f, StreetModuleCount);
        CreateGroundStrip("Environment/Sidewalk", "Sidewalk_sidewalk_module_", LevelStartX, GroundTopY, StreetModuleCount);
        CreatePlayablePlatform("Platform/Platform_Logan_sidewalk_concrete.prefab", 7.1f, GroundTopY + 1.05f, 3);

        // Full readable Logan block: alley -> evidence block -> elevated shortcut
        // -> patrol/shopfront -> exit. Decorations never carry physics.
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Walls/wall_alley_01.png", -6.5f, GroundTopY, BackgroundOrder, BuildingScale);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Walls/wall_graffiti_01.png", -3.2f, GroundTopY, BackgroundOrder, BuildingScale);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Buildings/facade_brick_01.png", 0.5f, GroundTopY, BackgroundOrder, BuildingScale);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Buildings/facade_brick_02.png", 3.4f, GroundTopY, BackgroundOrder, BuildingScale);
        // A floating fire escape has no reachable entrance or roof route in this
        // first block, so it is deliberately omitted instead of pretending it is gameplay.
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Shops/shopfront_01.png", 14.5f, GroundTopY, BackgroundOrder, BuildingScale);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Shops/shopfront_02.png", 19.5f, GroundTopY, BackgroundOrder, BuildingScale);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Shops/shopfront_03.png", 24.4f, GroundTopY, BackgroundOrder, BuildingScale);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/overhead_wires.png", -1.5f, GroundTopY + 4.1f, BackgroundOrder + 2);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/overhead_wires.png", 10.5f, GroundTopY + 4.1f, BackgroundOrder + 2);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/overhead_wires.png", 21.5f, GroundTopY + 4.1f, BackgroundOrder + 2);
        // Street furniture renders in front of the sidewalk, so its feet/base
        // remain visible rather than being swallowed by the terrain layer.
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/street_lamp.png", -7.2f, GroundTopY, ForegroundOrder + 1, StreetLampScale);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/street_lamp.png", 5.4f, GroundTopY, ForegroundOrder + 1, StreetLampScale);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/street_lamp.png", 24.8f, GroundTopY, ForegroundOrder + 1, StreetLampScale);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/park_bench.png", 5.2f, GroundTopY, ForegroundOrder + 1);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Buildings/door_front_01.png", 1.7f, GroundTopY, ForegroundOrder);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/notice_board.png", 7.2f, GroundTopY, ForegroundOrder);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/flower_pot.png", 6.4f, GroundTopY, ForegroundOrder);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/mailbox.png", 8.3f, GroundTopY, ForegroundOrder);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/dumpster_green.png", 9.8f, GroundTopY, ForegroundOrder + 1);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/wooden_crate.png", 11.4f, GroundTopY, ForegroundOrder + 1);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/trash_bags.png", 12.7f, GroundTopY, ForegroundOrder + 1);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Vehicles/car_sedan.png", 21.5f, GroundTopY, ForegroundOrder);
        CreateDecoration("Assets/_FateInUSA/Art/Prepared/Modules/Logan/Props/traffic_cone.png", 18f, GroundTopY, ForegroundOrder + 1);

        GameObject carlos = InstantiatePrefab<CharacterMotor2D>("Characters/Carlos_Player.prefab", Vector3.zero).gameObject;
        carlos.name = "Carlos_Player";
        carlos.transform.localScale = new Vector3(CharacterScale, CharacterScale, 1f);
        PlaceOnGround(carlos, -1f, GroundTopY);
        SetSortingOrder(carlos, GameplayOrder);
        // Exactly one tagged camera exists in this scene and it follows Carlos.
        SideCameraFollow follow = cameraObject.AddComponent<SideCameraFollow>();
        follow.target = carlos.transform;

        GameObject uiRoot = new GameObject("Presentation", typeof(RectTransform));
        Canvas sharedCanvas = uiRoot.AddComponent<Canvas>();
        // Render through the gameplay camera. This keeps the HUD in the same
        // output used by Play Mode and the Pipeline visual checks.
        sharedCanvas.renderMode = RenderMode.ScreenSpaceCamera;
        sharedCanvas.worldCamera = cameraObject.GetComponent<Camera>();
        sharedCanvas.planeDistance = 1f;
        sharedCanvas.overrideSorting = true;
        sharedCanvas.sortingOrder = 100;
        CanvasScaler scaler = uiRoot.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;
        uiRoot.AddComponent<GraphicRaycaster>();
        HealthHudPresenter healthHud = InstantiatePrefab<HealthHudPresenter>("UI/HealthHud.prefab", Vector3.zero, uiRoot.transform);
        ObjectiveHudPresenter objectiveHud = InstantiatePrefab<ObjectiveHudPresenter>("UI/ObjectiveHud.prefab", Vector3.zero, uiRoot.transform);
        InteractionPromptPresenter prompt = InstantiatePrefab<InteractionPromptPresenter>("UI/InteractionPrompt.prefab", Vector3.zero, uiRoot.transform);
        NarrativeMessageSystem narrative = InstantiatePrefab<NarrativeMessageSystem>("UI/NarrativeMessage.prefab", Vector3.zero, uiRoot.transform);
        healthHud.SetHealth(carlos.GetComponent<Health>());
        objectiveHud.SetObjectiveTracker(tracker);
        carlos.GetComponent<PlayerRespawn2D>().SetNarrativeMessageSystem(narrative);
        LayoutText(healthHud.gameObject, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -24f), TextAnchor.UpperLeft);
        LayoutText(objectiveHud.gameObject, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -24f), TextAnchor.UpperRight);
        LayoutText(prompt.gameObject, new Vector2(.5f, 0f), new Vector2(.5f, 0f), new Vector2(0f, 42f), TextAnchor.LowerCenter);
        LayoutText(narrative.gameObject, new Vector2(.5f, 0f), new Vector2(.5f, 0f), new Vector2(0f, 105f), TextAnchor.LowerCenter);

        EvidencePickup evidence = InstantiatePrefab<EvidencePickup>("Gameplay/Evidence_Interactable.prefab", Vector3.zero);
        evidence.name = "Carlos_Phone_Evidence";
        PlaceOnGround(evidence.gameObject, 5f, GroundTopY);
        evidence.Configure("carlos_phone_evidence", "Teléfono de Carlos", "Prueba grabada de lo ocurrido.", tracker);
        prompt.SetInteractable(evidence.GetComponent<Interactable2D>());

        Checkpoint2D checkpoint = InstantiatePrefab<Checkpoint2D>("Gameplay/Checkpoint.prefab", Vector3.zero);
        checkpoint.name = "Checkpoint_After_Phone";
        PlaceOnGround(checkpoint.gameObject, 8f, GroundTopY);
        CreateEnemy();
        CreateResolution(session, tracker, narrative);

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Fate in USA: created " + ScenePath + ". Existing scenes and Build Settings were not modified.");
    }

    private static GameObject CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera"; camera.orthographic = true; camera.orthographicSize = 3.8f;
        cameraObject.transform.position = new Vector3(0f, GroundTopY + 2.35f, -10f);
        return cameraObject;
    }

    private static void CreateGroundStrip(string subfolder, string prefabPrefix, float leftEdge, float topY, int count)
    {
        float cursor = leftEdge;
        for (int i = 0; i < count; i++)
        {
            // The supplied variants include crossings and curb turns. They are
            // useful later, but a first playable block needs one uninterrupted
            // sidewalk/calle surface; repeating module 01 gives clean joins.
            string path = Generated + "/" + subfolder + "/" + prefabPrefix + "01.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) throw new System.InvalidOperationException("Missing generated ground prefab: " + path);
            BoxCollider2D prefabCollider = prefab.GetComponent<BoxCollider2D>();
            float width = prefabCollider.size.x;
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.SetPositionAndRotation(new Vector3(cursor + width * .5f, 0f, 0f), Quaternion.identity);
            BoxCollider2D instanceCollider = instance.GetComponent<BoxCollider2D>();
            instance.transform.position = new Vector3(instance.transform.position.x,
                topY - (instanceCollider.offset.y + instanceCollider.size.y * 0.5f), 0f);
            AlignGroundVisualToCollider(instance, instanceCollider);
            SetSortingOrder(instance, GameplayOrder - 1);
            cursor += width;
        }
    }

    private static void CreatePlayablePlatform(string relativePath, float leftEdge, float topY, int count)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Generated + "/Environment/" + relativePath);
        if (prefab == null) throw new System.InvalidOperationException("Missing platform prefab: " + relativePath);
        float width = prefab.GetComponent<BoxCollider2D>().size.x;
        for (int i = 0; i < count; i++)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            BoxCollider2D collider = instance.GetComponent<BoxCollider2D>();
            instance.transform.position = new Vector3(leftEdge + width * (.5f + i), topY - (collider.offset.y + collider.size.y * .5f), 0f);
            AlignGroundVisualToCollider(instance, collider);
            SetSortingOrder(instance, GameplayOrder);
        }
    }

    private static void AlignGroundVisualToCollider(GameObject instance, BoxCollider2D collider)
    {
        SpriteRenderer visual = instance.GetComponentInChildren<SpriteRenderer>();
        if (visual == null || visual.sprite == null) return;
        visual.transform.position += Vector3.up * (collider.bounds.max.y - visual.bounds.max.y);
    }

    private static void CreateEnemy()
    {
        GameObject enemy = InstantiatePrefab<PatrolEnemy2D>("Characters/Enemigo_Patrol.prefab", Vector3.zero).gameObject;
        enemy.transform.localScale = new Vector3(CharacterScale, CharacterScale, 1f);
        PlaceOnGround(enemy, 16f, GroundTopY);
        SetSortingOrder(enemy, GameplayOrder);
        GameObject left = new GameObject("EnemyPatrolLeft"); left.transform.position = new Vector3(14f, GroundTopY, 0);
        GameObject right = new GameObject("EnemyPatrolRight"); right.transform.position = new Vector3(19f, GroundTopY, 0);
        SetObjectReference(enemy.GetComponent<PatrolEnemy2D>(), "leftLimit", left.transform);
        SetObjectReference(enemy.GetComponent<PatrolEnemy2D>(), "rightLimit", right.transform);
    }

    private static void CreateResolution(GameSessionState session, ObjectiveTracker tracker, NarrativeMessageSystem narrative)
    {
        PrologueResolution2D resolution = InstantiatePrefab<PrologueResolution2D>("Gameplay/PrologueResolutionTrigger.prefab", Vector3.zero);
        PlaceOnGround(resolution.gameObject, 24f, GroundTopY);
        resolution.SetObjectiveTracker(tracker); resolution.SetSessionState(session);
        NarrativeSequence2D sequence = resolution.GetComponent<NarrativeSequence2D>();
        sequence.SetNarrativeMessageSystem(narrative);
        sequence.ConfigureMessages("Carlos: El teléfono contiene la prueba.", "Encuentra una salida antes de que lleguen.", "Las sirenas se acercan.", "La grabación no puede desaparecer.", "José continuará la búsqueda.");
    }

    private static void CreateDecoration(string path, float x, float groundTopY, int sortingOrder, float scale = 1f)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) return;
        GameObject decoration = new GameObject(sprite.name);
        decoration.AddComponent<SpriteRenderer>().sprite = sprite;
        decoration.transform.localScale = new Vector3(scale, scale, 1f);
        foreach (Collider2D collider in decoration.GetComponents<Collider2D>())
            Object.DestroyImmediate(collider);
        PlaceOnGround(decoration, x, groundTopY);
        SetSortingOrder(decoration, sortingOrder);
    }

    /// <summary>Aligns the bottom-most visible sprite of an instance with the requested ground height.</summary>
    private static void PlaceOnGround(GameObject instance, float x, float groundTopY)
    {
        instance.transform.position = new Vector3(x, groundTopY, instance.transform.position.z);
        SpriteRenderer[] renderers = instance.GetComponentsInChildren<SpriteRenderer>(true);
        if (renderers.Length == 0) return;
        float lowest = float.PositiveInfinity;
        foreach (SpriteRenderer renderer in renderers)
            if (renderer.sprite != null) lowest = Mathf.Min(lowest, renderer.bounds.min.y);
        if (!float.IsPositiveInfinity(lowest))
            instance.transform.position += Vector3.up * (groundTopY - lowest);
    }

    private static void SetSortingOrder(GameObject instance, int sortingOrder)
    {
        foreach (SpriteRenderer renderer in instance.GetComponentsInChildren<SpriteRenderer>(true))
            renderer.sortingOrder = sortingOrder;
    }

    private static void LayoutText(GameObject presenter, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, TextAnchor alignment)
    {
        TMPro.TMP_Text text = presenter.GetComponentInChildren<TMPro.TMP_Text>(true);
        if (text == null) return;
        // The presenter is the text's RectTransform parent. Stretch it over
        // the shared Canvas first; otherwise the child anchors resolve inside
        // a zero-sized prefab root and land outside the visible UI.
        RectTransform presenterRect = presenter.GetComponent<RectTransform>();
        if (presenterRect != null)
        {
            presenterRect.anchorMin = Vector2.zero;
            presenterRect.anchorMax = Vector2.one;
            presenterRect.offsetMin = Vector2.zero;
            presenterRect.offsetMax = Vector2.zero;
            presenterRect.localScale = Vector3.one;
        }
        RectTransform rect = text.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(anchorMin.x == 1f ? 1f : anchorMin.x, anchorMin.y == 1f ? 1f : 0f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(420f, 64f);
        text.alignment = alignment == TextAnchor.UpperLeft ? TMPro.TextAlignmentOptions.TopLeft :
            alignment == TextAnchor.UpperRight ? TMPro.TextAlignmentOptions.TopRight :
            TMPro.TextAlignmentOptions.Bottom;
    }

    private static T InstantiatePrefab<T>(string relativePath, Vector3 position, Transform parent = null) where T : Component
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Generated + "/" + relativePath);
        if (prefab == null) throw new System.InvalidOperationException("Missing generated prefab: " + relativePath);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.transform.position = position; if (parent != null) instance.transform.SetParent(parent, false);
        T component = instance.GetComponent<T>(); if (component == null) throw new System.InvalidOperationException("Component missing: " + typeof(T).Name);
        return component;
    }

    private static void SetObjectReference(Object target, string property, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(property).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
#endif
