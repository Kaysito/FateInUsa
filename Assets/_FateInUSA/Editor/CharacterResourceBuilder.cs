#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Generates reusable character clips, controllers and prefabs from the prepared
/// 4x4 frame sets. It never opens, edits or creates a scene.
/// </summary>
public static class CharacterResourceBuilder
{
    private const string ArtRoot = "Assets/_FateInUSA/Art/Prepared/Characters/";
    private const string GeneratedRoot = "Assets/_FateInUSA/Generated/Characters";
    private const float AnimationTransitionDuration = 0.05f;
    private const float WalkThreshold = 0.05f;

    [MenuItem("Fate in USA/Resources/Build character animations and prefabs")]
    public static void BuildCharacters()
    {
        EnsureFolder(GeneratedRoot);

        BuildCharacter("Carlos", "Carlos", true);
        BuildCharacter("JOSE", "Jose", true);
        BuildCharacter("Enemigo", "Enemigo", false);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Fate in USA: Carlos, Jose and Enemigo resources generated. No scene was modified.");
    }

    private static void BuildCharacter(string sourceFolder, string assetName, bool playable)
    {
        ValidateFrames(sourceFolder);
        string output = GeneratedRoot + "/" + assetName;
        EnsureFolder(output);

        AnimationClip idle = CreateClip(output + "/" + assetName + "_Idle.anim", sourceFolder, 1, 6f, true);
        AnimationClip walk = CreateClip(output + "/" + assetName + "_Walk.anim", sourceFolder, 2, 10f, true);
        AnimationClip jump = CreateAirClip(output + "/" + assetName + "_Jump.anim", sourceFolder, new[] { 2, 3 }, false);
        // Row 4 is an attack pose in the supplied sheets, not a fall.  Reuse
        // the non-combat air pose so jumping never plays a punch animation.
        AnimationClip fall = CreateAirClip(output + "/" + assetName + "_Fall.anim", sourceFolder, new[] { 3 }, true);

        RepairGeneratedAirClip(fall, sourceFolder);

        AnimatorController controller = CreateController(output + "/" + assetName + "_Animator.controller", idle, walk, jump, fall);
        if (assetName == "Carlos") EnsureCarlosAttack(controller, output, sourceFolder);
        CreatePrefab(sourceFolder, assetName, playable, controller);
    }

    [MenuItem("Fate in USA/Resources/Repair Carlos attack animation")]
    public static void RepairCarlosAttack()
    {
        const string path = GeneratedRoot + "/Carlos/Carlos_Animator.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null) throw new System.InvalidOperationException("Carlos Animator controller is missing: " + path);
        ValidateFrames("Carlos");
        EnsureCarlosAttack(controller, GeneratedRoot + "/Carlos", "Carlos");
        AssetDatabase.SaveAssets();
    }

    private static void EnsureCarlosAttack(AnimatorController controller, string output, string sourceFolder)
    {
        bool found = false;
        foreach (var parameter in controller.parameters)
        {
            if (parameter.name != "Attack") continue;
            if (parameter.type != AnimatorControllerParameterType.Trigger)
                throw new System.InvalidOperationException("Animator parameter Attack exists but is not a Trigger.");
            found = true;
        }
        if (!found) controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        var machine = controller.layers[0].stateMachine;
        foreach (var item in machine.states)
            if (item.state.name == "Attack") return;
        AnimatorState idle = null;
        foreach (var item in machine.states) if (item.state.name == "Idle") idle = item.state;
        if (idle == null) throw new System.InvalidOperationException("Carlos Animator lacks an Idle state.");
        AnimationClip clip = CreateClip(output + "/Carlos_Attack.anim", sourceFolder, 4, 12f, false);
        var state = machine.AddState("Attack"); state.motion = clip;
        var enter = machine.AddAnyStateTransition(state);
        enter.hasExitTime = false; enter.hasFixedDuration = true; enter.duration = 0.03f;
        enter.canTransitionToSelf = false; enter.AddCondition(AnimatorConditionMode.If, 0f, "Attack");
        var exit = state.AddTransition(idle); exit.hasExitTime = true; exit.exitTime = 1f;
        exit.hasFixedDuration = true; exit.duration = 0.03f;
        EditorUtility.SetDirty(controller);
    }
    private static AnimatorController CreateController(string path, AnimationClip idle, AnimationClip walk, AnimationClip jump, AnimationClip fall)
    {
        AnimatorController existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (existing != null)
        {
            Debug.Log("Fate in USA: preserving existing generated controller: " + path);
            return existing;
        }

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idleState = machine.AddState("Idle"); idleState.motion = idle;
        AnimatorState walkState = machine.AddState("Walk"); walkState.motion = walk;
        AnimatorState jumpState = machine.AddState("Jump"); jumpState.motion = jump;
        AnimatorState fallState = machine.AddState("Fall"); fallState.motion = fall;
        machine.defaultState = idleState;

        AddTransition(idleState, walkState, new Condition("Grounded", AnimatorConditionMode.If), new Condition("Speed", AnimatorConditionMode.Greater, WalkThreshold));
        AddTransition(walkState, idleState, new Condition("Grounded", AnimatorConditionMode.If), new Condition("Speed", AnimatorConditionMode.Less, WalkThreshold));

        AddAirTransition(idleState, jumpState, AnimatorConditionMode.Greater, 0.01f);
        AddAirTransition(walkState, jumpState, AnimatorConditionMode.Greater, 0.01f);
        AddAirTransition(idleState, fallState, AnimatorConditionMode.Less, -0.01f);
        AddAirTransition(walkState, fallState, AnimatorConditionMode.Less, -0.01f);
        AddAirTransition(jumpState, fallState, AnimatorConditionMode.Less, -0.01f);

        AddTransition(jumpState, idleState, new Condition("Grounded", AnimatorConditionMode.If), new Condition("Speed", AnimatorConditionMode.Less, WalkThreshold));
        AddTransition(jumpState, walkState, new Condition("Grounded", AnimatorConditionMode.If), new Condition("Speed", AnimatorConditionMode.Greater, WalkThreshold));
        AddTransition(fallState, idleState, new Condition("Grounded", AnimatorConditionMode.If), new Condition("Speed", AnimatorConditionMode.Less, WalkThreshold));
        AddTransition(fallState, walkState, new Condition("Grounded", AnimatorConditionMode.If), new Condition("Speed", AnimatorConditionMode.Greater, WalkThreshold));
        return controller;
    }

    private static void CreatePrefab(string sourceFolder, string assetName, bool playable, RuntimeAnimatorController controller)
    {
        GameObject prefab = new GameObject(assetName + (playable ? "_Player" : "_Patrol"));
        try
        {
            SpriteRenderer renderer = prefab.AddComponent<SpriteRenderer>();
            renderer.sprite = Frame(sourceFolder, 1, 1);
            Animator animator = prefab.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            Rigidbody2D body = prefab.AddComponent<Rigidbody2D>();
            body.freezeRotation = true;
            body.gravityScale = 3f;
            BoxCollider2D hitbox = prefab.AddComponent<BoxCollider2D>();
            ConfigureBodyCollider(hitbox, renderer.sprite);
            prefab.AddComponent<Health>();

            if (playable)
            {
                prefab.AddComponent<PlayerActor2D>();
                prefab.AddComponent<CharacterMotor2D>();
                prefab.AddComponent<WeaponInventory2D>();
                prefab.AddComponent<PlayerAttack2D>();
                prefab.AddComponent<PlayerRespawn2D>();
                GameObject weaponVisual = new GameObject("WeaponVisual");
                weaponVisual.transform.SetParent(prefab.transform, false);
                SpriteRenderer weaponRenderer = weaponVisual.AddComponent<SpriteRenderer>();
                prefab.AddComponent<WeaponVisualPresenter2D>().SetWeaponRenderer(weaponRenderer);
            }
            else
            {
                prefab.AddComponent<PatrolEnemy2D>();
                CreateDamageTrigger(prefab);
            }

            string prefabPath = GeneratedRoot + "/" + prefab.name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
            {
                UpgradeGeneratedCharacterPrefab(prefabPath);
                Debug.Log("Fate in USA: safely upgraded existing generated character prefab: " + prefabPath);
                return;
            }
            PrefabUtility.SaveAsPrefabAsset(prefab, prefabPath);
        }
        finally
        {
            Object.DestroyImmediate(prefab);
        }
    }

    private static void UpgradeGeneratedCharacterPrefab(string path)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            SpriteRenderer renderer = root.GetComponent<SpriteRenderer>();
            BoxCollider2D collider = root.GetComponent<BoxCollider2D>();
            if (renderer != null && renderer.sprite != null && collider != null)
                ConfigureBodyCollider(collider, renderer.sprite);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    // Sprite pivots are bottom-centre. Matching the collider's lower edge to y=0
    // makes physical grounding and visible feet share the same height.
    private static void ConfigureBodyCollider(BoxCollider2D collider, Sprite sprite)
    {
        Bounds bounds = sprite.bounds;
        collider.size = new Vector2(bounds.size.x * 0.72f, bounds.size.y * 0.92f);
        // The source sprites contain a thin transparent strip below the shoes.
        // Raise only the physical foot line so contact happens where the opaque
        // soles are visible, preventing the character from appearing to float.
        collider.offset = new Vector2(bounds.center.x, bounds.min.y + collider.size.y * 0.5f + 0.07f);
    }

    private static void CreateDamageTrigger(GameObject enemy)
    {
        GameObject trigger = new GameObject("DamageTrigger");
        trigger.transform.SetParent(enemy.transform, false);
        BoxCollider2D triggerCollider = trigger.AddComponent<BoxCollider2D>();
        triggerCollider.isTrigger = true;
        triggerCollider.size = new Vector2(1.25f, 1.7f);
        trigger.AddComponent<DamageOnTouch>();
    }

    private static AnimationClip CreateClip(string path, string sourceFolder, int row, float fps, bool loop)
    {
        AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (existing != null)
        {
            Debug.Log("Fate in USA: preserving existing generated clip: " + path);
            return existing;
        }
        AnimationClip clip = new AnimationClip { frameRate = fps };
        List<ObjectReferenceKeyframe> keys = new List<ObjectReferenceKeyframe>();
        for (int column = 1; column <= 4; column++)
            keys.Add(new ObjectReferenceKeyframe { time = (column - 1) / fps, value = Frame(sourceFolder, row, column) });

        EditorCurveBinding binding = new EditorCurveBinding { type = typeof(SpriteRenderer), path = "", propertyName = "m_Sprite" };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys.ToArray());
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    private static AnimationClip CreateAirClip(string path, string sourceFolder, int[] columns, bool loop)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip { frameRate = 8f };
            AssetDatabase.CreateAsset(clip, path);
        }
        SetAirFrames(clip, sourceFolder, columns, loop);
        return clip;
    }

    // Generated clips may already exist because normal builds preserve assets.
    // This targeted repair changes only the generated Fall clip's sprite keys.
    private static void RepairGeneratedAirClip(AnimationClip clip, string sourceFolder)
    {
        SetAirFrames(clip, sourceFolder, new[] { 3 }, true);
    }

    private static void SetAirFrames(AnimationClip clip, string sourceFolder, int[] columns, bool loop)
    {
        const float fps = 8f;
        List<ObjectReferenceKeyframe> keys = new List<ObjectReferenceKeyframe>();
        for (int i = 0; i < columns.Length; i++)
            keys.Add(new ObjectReferenceKeyframe { time = i / fps, value = Frame(sourceFolder, 3, columns[i]) });

        EditorCurveBinding binding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer), path = "", propertyName = "m_Sprite"
        };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys.ToArray());
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
    }

    private static Sprite Frame(string sourceFolder, int row, int column)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtRoot}{sourceFolder}/frame_r{row:00}_c{column:00}.png");
    }

    private static void ValidateFrames(string sourceFolder)
    {
        for (int row = 1; row <= 4; row++)
        for (int column = 1; column <= 4; column++)
            if (Frame(sourceFolder, row, column) == null)
                throw new System.InvalidOperationException($"Missing sprite: {ArtRoot}{sourceFolder}/frame_r{row:00}_c{column:00}.png");
    }

    private static void AddAirTransition(AnimatorState source, AnimatorState destination, AnimatorConditionMode verticalMode, float threshold)
    {
        AddTransition(source, destination,
            new Condition("Grounded", AnimatorConditionMode.IfNot),
            new Condition("VerticalSpeed", verticalMode, threshold));
    }

    private static void AddTransition(AnimatorState source, AnimatorState destination, params Condition[] conditions)
    {
        AnimatorStateTransition transition = source.AddTransition(destination);
        transition.hasExitTime = false;
        transition.duration = AnimationTransitionDuration;
        foreach (Condition condition in conditions)
            transition.AddCondition(condition.Mode, condition.Threshold, condition.Parameter);
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    private readonly struct Condition
    {
        public readonly string Parameter;
        public readonly AnimatorConditionMode Mode;
        public readonly float Threshold;

        public Condition(string parameter, AnimatorConditionMode mode, float threshold = 0f)
        {
            Parameter = parameter;
            Mode = mode;
            Threshold = threshold;
        }
    }
}
#endif

