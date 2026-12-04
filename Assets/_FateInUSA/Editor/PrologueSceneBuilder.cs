#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrologueSceneBuilder
{
    // Generates the playable Carlos prologue from project assets.
    private const string ScenePath = "Assets/_FateInUSA/Scenes/Prologue_Carlos.unity";
    private const string StationPath = "Assets/_FateInUSA/Art/Prologue/Prologue_Station.png";
    private const string RestaurantPath = "Assets/_FateInUSA/Art/Prologue/Prologue_Restaurant.png";
    private const string CarlosPrefabPath = "Assets/_FateInUSA/Prefabs/Characters/Carlos_NPC.prefab";
    private const string OverlayTexturePath = "Assets/_FateInUSA/Art/Prologue/FadePixel.png";

    [MenuItem("Fate in USA/Build Prologue - Carlos")]
    public static void Build() => BuildScene();

    public static void BuildFromCommandLine()
    {
        BuildScene();
        Debug.Log("Fate in USA prologue generated successfully.");
    }

    private static void BuildScene()
    {
        ConfigureSprite(StationPath, 100f);
        ConfigureSprite(RestaurantPath, 100f);
        EnsureOverlayTexture();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateBackground("Station Background", StationPath, 0f, 30f);
        CreateBackground("Restaurant Background", RestaurantPath, 30f, 24f);
        CreateGround();

        GameObject carlos = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(CarlosPrefabPath));
        carlos.name = "Carlos - Prologue Player";
        carlos.tag = "Player";
        carlos.transform.position = new Vector3(-12f, -1.75f, 0f);
        carlos.transform.localScale = Vector3.one * 0.5f;
        Rigidbody2D body = carlos.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;
        BoxCollider2D collider = carlos.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(2.2f, 4.5f);
        PrologueCharacterController controller = carlos.AddComponent<PrologueCharacterController>();

        Camera camera = CreateCamera(carlos.transform);
        TMP_Text caption = CreateCaption(camera.transform);
        SpriteRenderer overlay = CreateFadeOverlay(camera.transform);
        PrologueDirector director = new GameObject("Prologue Director").AddComponent<PrologueDirector>();
        director.Bind(controller, caption, overlay);

        GameObject exit = new GameObject("End of Prologue Trigger", typeof(BoxCollider2D), typeof(PrologueExitTrigger));
        exit.transform.position = new Vector3(42f, -0.5f, 0f);
        BoxCollider2D exitCollider = exit.GetComponent<BoxCollider2D>();
        exitCollider.size = new Vector2(2f, 7f);
        exitCollider.isTrigger = true;
        exit.GetComponent<PrologueExitTrigger>().Bind(director);

        EditorSceneManager.SaveScene(scene, ScenePath);
        UpdateBuildSettings();
        AssetDatabase.SaveAssets();
    }

    private static void ConfigureSprite(string path, float ppu)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = ppu;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = 8192;
        importer.SaveAndReimport();
    }

    private static void EnsureOverlayTexture()
    {
        if (!File.Exists(OverlayTexturePath))
        {
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            texture.SetPixels(new[] { Color.black, Color.black, Color.black, Color.black });
            texture.Apply();
            File.WriteAllBytes(OverlayTexturePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
        }
        ConfigureSprite(OverlayTexturePath, 1f);
    }

    private static void CreateBackground(string name, string spritePath, float centerX, float targetWidth)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        GameObject background = new GameObject(name, typeof(SpriteRenderer));
        SpriteRenderer renderer = background.GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = -20;
        float scale = targetWidth / sprite.bounds.size.x;
        background.transform.position = new Vector3(centerX, 1.25f, 4f);
        background.transform.localScale = Vector3.one * scale;
    }

    private static void CreateGround()
    {
        GameObject ground = new GameObject("Prologue Ground", typeof(BoxCollider2D));
        ground.layer = LayerMask.NameToLayer("Ground");
        ground.transform.position = new Vector3(15f, -3.25f, 0f);
        ground.GetComponent<BoxCollider2D>().size = new Vector2(60f, 0.5f);

        CreateWall("Left Boundary", new Vector2(-15.5f, 0f));
        CreateWall("Right Boundary", new Vector2(44.5f, 0f));
    }

    private static void CreateWall(string name, Vector2 position)
    {
        GameObject wall = new GameObject(name, typeof(BoxCollider2D));
        wall.layer = LayerMask.NameToLayer("Ground");
        wall.transform.position = position;
        wall.GetComponent<BoxCollider2D>().size = new Vector2(0.5f, 12f);
    }

    private static Camera CreateCamera(Transform target)
    {
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(SideCameraFollow));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(-10f, 1f, -10f);
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.5f;
        camera.backgroundColor = Color.black;

        SideCameraFollow follow = cameraObject.GetComponent<SideCameraFollow>();
        SerializedObject serializedFollow = new SerializedObject(follow);
        serializedFollow.FindProperty("target").objectReferenceValue = target;
        serializedFollow.FindProperty("min").vector2Value = new Vector2(-10f, 1f);
        serializedFollow.FindProperty("max").vector2Value = new Vector2(39f, 1f);
        serializedFollow.ApplyModifiedPropertiesWithoutUndo();
        return camera;
    }

    private static TMP_Text CreateCaption(Transform camera)
    {
        GameObject label = new GameObject("Narrative Caption", typeof(TextMeshPro));
        label.transform.SetParent(camera, false);
        label.transform.localPosition = new Vector3(0f, 4.25f, 10f);
        TMP_Text text = label.GetComponent<TMP_Text>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 0.55f;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.rectTransform.sizeDelta = new Vector2(16f, 1.8f);
        text.GetComponent<MeshRenderer>().sortingOrder = 100;
        return text;
    }

    private static SpriteRenderer CreateFadeOverlay(Transform camera)
    {
        GameObject overlay = new GameObject("Cutscene Fade", typeof(SpriteRenderer));
        overlay.transform.SetParent(camera, false);
        overlay.transform.localPosition = new Vector3(0f, 0f, 9f);
        overlay.transform.localScale = new Vector3(20f, 12f, 1f);
        SpriteRenderer renderer = overlay.GetComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(OverlayTexturePath);
        renderer.sortingOrder = 90;
        renderer.color = new Color(0f, 0f, 0f, 0f);
        return renderer;
    }

    private static void UpdateBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true),
            new EditorBuildSettingsScene("Assets/_FateInUSA/Scenes/Level01_BarrioLogan.unity", true)
        };
    }
}
#endif
