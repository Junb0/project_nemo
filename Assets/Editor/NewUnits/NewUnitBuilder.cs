using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

/// <summary>
/// 신규 유닛(검투사 1047, 보석술사 1048(처음 이름 현자), 기획 docs/units/new_units_2026_10.md)의 프리팹·그림 설정·주소를 만든다.
/// 프리팹은 비슷한 기존 유닛(신성검사, 치유사)을 복사해 유닛 스크립트를 바꾼다. 이름이 같은 필드 값은 옮기고,
/// 프리팹 안에서 옛 스크립트를 가리키던 참조는 새 스크립트로 돌린다(애니메이션 이벤트는 같은 이름의 메서드를 부른다).
/// 이미 있는 프리팹은 다시 복사하지 않고(GUID 유지) 그림·필드·주소만 다시 적용한다.
/// </summary>
public static class NewUnitBuilder
{
    private static StringBuilder log;
    public static string LastLog => log != null ? log.ToString() : "";

    private class UnitSpec
    {
        public int id;
        public string srcPrefab;
        public string dstPrefab;
        public System.Type oldType;
        public System.Type newType;
        public string spriteDir;
        public string iconSprite;      // nemo_info.image 주소 = 백팀 몸통
        public string iconAddress;
        public string skillDir;
        public string skillPrefix;
        public string refBodySprite;   // 가져오기 설정을 베낄 기존 그림
        public string refHandSprite;
        public Dictionary<string, string> spriteFields; // 새 스크립트 필드 → 그림 파일명
    }

    private static readonly UnitSpec[] Units =
    {
        new UnitSpec
        {
            id = 1047,
            srcPrefab = "Assets/Prefab/Charater/Nemo/7_ShineSword/Namo_ShineSword.prefab",
            dstPrefab = "Assets/Prefab/Charater/Nemo/47_Gladiator/Namo_Gladiator.prefab",
            oldType = typeof(NamoShineSword),
            newType = typeof(NamoGladiator),
            spriteDir = "Assets/Sprite/namo/47_Gladiator/",
            iconSprite = "namo_white_Gladiator",
            iconAddress = "Nemo/Gladiator",
            skillDir = "Assets/Sprite/Skill/47.gladiator/",
            skillPrefix = "skill_gladiator_",
            refBodySprite = "Assets/Sprite/namo/7_ShineSwordMan/namo_white_ShineSwordNamo.png",
            refHandSprite = "Assets/Sprite/namo/7_ShineSwordMan/namo_hand_shinesword.png",
            spriteFields = new Dictionary<string, string>
            {
                { "whiteNamo", "namo_white_Gladiator" }, { "blackNamo", "namo_black_Gladiator" },
                { "whiteRightHand", "namo_hand_gladiator" }, { "blackRightHand", "namo_hand_gladiator_black" },
                { "whiteLeftHand", "namo_hand_gladiator_left" }, { "blackLeftHand", "namo_hand_gladiator_left_black" },
                { "whiteRightSwing", "namo_hand_gladiator_swing" }, { "blackRightSwing", "namo_hand_gladiator_swing" },
            },
        },
        new UnitSpec
        {
            id = 1048,
            srcPrefab = "Assets/Prefab/Charater/Nemo/6_Healer/Namo_Healer.prefab",
            dstPrefab = "Assets/Prefab/Charater/Nemo/48_WiseSage/Namo_WiseSage.prefab",
            oldType = typeof(NamoHealer),
            newType = typeof(NamoWiseSage),
            spriteDir = "Assets/Sprite/namo/48_WiseSage/",
            iconSprite = "namo_white_WiseSage",
            iconAddress = "Nemo/WiseSage",
            skillDir = "Assets/Sprite/Skill/48.wisesage/",
            skillPrefix = "skill_wisesage_",
            refBodySprite = "Assets/Sprite/namo/6_Healer/namo_white_Healer.png",
            refHandSprite = "Assets/Sprite/namo/6_Healer/namo_hand_healer.png",
            spriteFields = new Dictionary<string, string>
            {
                { "whiteNamo", "namo_white_WiseSage" }, { "blackNamo", "namo_black_WiseSage" },
                { "whiteRightHand", "namo_hand_wisesage" }, { "blackRightHand", "namo_hand_wisesage_black" },
                { "whiteLeftHand", "namo_hand_wisesage_left" }, { "blackLeftHand", "namo_hand_wisesage_left_black" },
            },
        },
    };

    [MenuItem("Tools/NewUnits/검투사·보석술사 프리팹 만들기")]
    public static void BuildAll()
    {
        log = new StringBuilder();
        foreach (var unit in Units)
        {
            ImportSprites(unit);
            BuildPrefab(unit);
            RegisterAddresses(unit);
        }
        BuildSageEffects();
        BuildGladiatorAttack();
        AssetDatabase.SaveAssets();
        Debug.Log("[NewUnits] 완료\n" + log);
    }

    // ---------- 그림 ----------

    private static void CopyImporter(string path, string refPath)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        var refImp = AssetImporter.GetAtPath(refPath) as TextureImporter;
        if (imp == null || refImp == null) { log.AppendLine("가져오기 설정 실패 " + path); return; }
        var s = new TextureImporterSettings();
        refImp.ReadTextureSettings(s);
        imp.SetTextureSettings(s);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePivot = refImp.spritePivot;
        imp.SetPlatformTextureSettings(refImp.GetDefaultPlatformTextureSettings());
        foreach (var plat in new[] { "Android", "iPhone", "Standalone" })
        {
            var ps = refImp.GetPlatformTextureSettings(plat);
            if (ps.overridden) { ps.name = plat; imp.SetPlatformTextureSettings(ps); }
        }
        imp.SaveAndReimport();
    }

    private static void ImportSprites(UnitSpec unit)
    {
        AssetDatabase.Refresh();
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { unit.spriteDir.TrimEnd('/') }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            CopyImporter(p, p.Contains("hand") ? unit.refHandSprite : unit.refBodySprite);
        }
        string refSkill = unit.id == 1047 ? "Assets/Sprite/Skill/7.holyswordsman/skill_holysowrdsman_1.png" : "Assets/Sprite/Skill/6.healer/skill_healer_1.png";
        for (int i = 1; i <= 3; i++) CopyImporter(unit.skillDir + unit.skillPrefix + i + ".png", refSkill);
    }

    private static Sprite LoadSprite(string path)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s == null) log.AppendLine("그림 없음 " + path);
        return s;
    }

    // ---------- 프리팹 ----------

    private static void BuildPrefab(UnitSpec unit)
    {
        string dir = System.IO.Path.GetDirectoryName(unit.dstPrefab).Replace('\\', '/');
        if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder(System.IO.Path.GetDirectoryName(dir).Replace('\\', '/'), System.IO.Path.GetFileName(dir));
        if (AssetDatabase.LoadAssetAtPath<GameObject>(unit.dstPrefab) == null && !AssetDatabase.CopyAsset(unit.srcPrefab, unit.dstPrefab))
        {
            log.AppendLine("프리팹 복사 실패 " + unit.dstPrefab);
            return;
        }

        var root = PrefabUtility.LoadPrefabContents(unit.dstPrefab);
        try
        {
            root.name = System.IO.Path.GetFileNameWithoutExtension(unit.dstPrefab);
            var neu = root.GetComponent(unit.newType);
            var old = root.GetComponent(unit.oldType);
            if (neu == null)
            {
                neu = root.AddComponent(unit.newType);
                if (old != null)
                {
                    var src = new SerializedObject(old);
                    var dst = new SerializedObject(neu);
                    var it = src.GetIterator();
                    bool enter = true;
                    while (it.NextVisible(enter))
                    {
                        enter = false;
                        if (it.name == "m_Script") continue;
                        var p = dst.FindProperty(it.propertyPath);
                        if (p != null && p.propertyType == it.propertyType) dst.CopyFromSerializedProperty(it);
                    }
                    dst.ApplyModifiedPropertiesWithoutUndo();
                    RepointReferences(root, old, neu);
                    Object.DestroyImmediate(old);
                }
            }

            var so = new SerializedObject(neu);
            foreach (var kv in unit.spriteFields)
            {
                var prop = so.FindProperty(kv.Key);
                if (prop == null) { log.AppendLine(unit.newType.Name + ": 필드 없음 " + kv.Key); continue; }
                prop.objectReferenceValue = LoadSprite(unit.spriteDir + kv.Value + ".png");
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            var body = root.GetComponent<SpriteRenderer>();
            if (body != null) body.sprite = LoadSprite(unit.spriteDir + unit.iconSprite + ".png");

            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0) log.AppendLine(root.name + ": 누락 스크립트 " + t.name);
            PrefabUtility.SaveAsPrefabAsset(root, unit.dstPrefab);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void RepointReferences(GameObject root, Component old, Component neu)
    {
        foreach (var comp in root.GetComponentsInChildren<Component>(true))
        {
            if (comp == null || comp == old || comp == neu) continue;
            var so = new SerializedObject(comp);
            var it = so.GetIterator();
            bool changed = false;
            while (it.Next(true))
            {
                if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue == old)
                {
                    it.objectReferenceValue = neu;
                    changed = true;
                }
            }
            if (changed)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                log.AppendLine(root.name + ": 참조 교체 " + comp.GetType().Name + "(" + comp.name + ")");
            }
        }
    }

    // ---------- 보석술사(현자에서 이름 변경) 공격 이펙트: 초록 마름모 보석, 각진 움직임(2026-10-22 사용자) ----------
    // 치유사·다른 유닛이 같이 쓰는 원본(AttackObj, AttackObjExplode, Healer_AttackEffect)은 건드리지 않고 보석술사(48_WiseSage) 폴더에 복사본을 만든다.

    private const string SageDir = "Assets/Prefab/Charater/Nemo/48_WiseSage/";
    private const string SageFx = "Assets/Sprite/namo/48_WiseSage/effect/";

    private static GameObject CopyPrefab(string src, string dst)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(dst) == null && !AssetDatabase.CopyAsset(src, dst)) log.AppendLine("복사 실패 " + dst);
        return AssetDatabase.LoadAssetAtPath<GameObject>(dst);
    }

    private static void EditPrefab(string path, System.Action<GameObject> edit)
    {
        var root = PrefabUtility.LoadPrefabContents(path);
        try { edit(root); PrefabUtility.SaveAsPrefabAsset(root, path); }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    private static void SetJelly(GameObject root, JellyMotion.Mode mode, float amount, float frequency, float popScale = 7f)
    {
        var jelly = root.GetComponent<JellyMotion>();
        if (jelly == null) jelly = root.AddComponent<JellyMotion>();
        var so = new SerializedObject(jelly);
        so.FindProperty("mode").enumValueIndex = (int)mode;
        so.FindProperty("amount").floatValue = amount;
        so.FindProperty("frequency").floatValue = frequency;
        so.FindProperty("popScale").floatValue = popScale;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildSageEffects()
    {
        foreach (var name in new[] { "wisesage_attack", "wisesage_explode", "wisesage_hit", "wisesage_prism" })
            CopyImporter(SageFx + name + ".png", "Assets/Sprite/namo/6_Healer/heal_attack_effect.png");

        string throwPath = SageDir + "WiseSage_AttackObj.prefab";
        string explodePath = SageDir + "WiseSage_AttackObjExplode.prefab";
        string hitPath = SageDir + "WiseSage_HitEffect.prefab";
        CopyPrefab("Assets/Prefab/Charater/AttackObj.prefab", throwPath);
        CopyPrefab("Assets/Prefab/Charater/AttackObjExplode.prefab", explodePath);
        CopyPrefab("Assets/Prefab/Charater/Nemo/6_Healer/Healer_AttackEffect.prefab", hitPath);
        EditPrefab(throwPath, r => { r.name = "WiseSage_AttackObj"; SetJelly(r, JellyMotion.Mode.Twinkle, 0f, 0f); });
        // 결정 파열 크기 2.4: 그림이 64px에 꽉 차서, 옛 그림(가운데 24px)을 크기 6~8로 보던 것과 비슷한 크기.
        EditPrefab(explodePath, r => { r.name = "WiseSage_AttackObjExplode"; SetJelly(r, JellyMotion.Mode.Snap, 0f, 0f, 2.4f); });
        EditPrefab(hitPath, r =>
        {
            r.name = "WiseSage_HitEffect";
            foreach (var sr in r.GetComponentsInChildren<SpriteRenderer>(true)) sr.sprite = LoadSprite(SageFx + "wisesage_hit.png");
        });

        string sagePath = "Assets/Prefab/Charater/Nemo/48_WiseSage/Namo_WiseSage.prefab";
        EditPrefab(sagePath, r =>
        {
            var so = new SerializedObject(r.GetComponent<NamoWiseSage>());
            so.FindProperty("attackObj").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(throwPath);
            so.FindProperty("attackObjExp").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(explodePath);
            so.FindProperty("hitEffect").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(hitPath);
            so.FindProperty("attackObjSprite").objectReferenceValue = LoadSprite(SageFx + "wisesage_attack.png");
            so.FindProperty("explodeObjSprite").objectReferenceValue = LoadSprite(SageFx + "wisesage_explode.png");
            // 프리즘 난사용: 평타 보석을 밝은 회색으로 바꾼 그림(색을 곱해 무지개로 쓴다).
            so.FindProperty("prismSprite").objectReferenceValue = LoadSprite(SageFx + "wisesage_prism.png");
            so.ApplyModifiedPropertiesWithoutUndo();
        });
    }

    // ---------- 검투사 평타(평범한 한 번 베기, 2026-10-22 사용자) ----------
    // 신성검사 평타(1.65초에 3연타 + 빛나는 휘두르기 그림)를 빼고, 첫 번째 베기만 0.55초 클립으로 만든다.
    // 평타 주기 = 클립 길이 ÷ 공격속도라서 0.55초에 한 번 = 1.65초에 세 번과 초당 피해가 같다(확정 수치 유지).
    // 신성검사 애니메이터는 공용이라 검투사 전용 복사본을 만들어 평타 상태만 새 클립으로 바꾼다.

    private const string GladiatorAnimDir = "Assets/Animation/Unit/47_Gladiator/";
    public const string GladiatorAttackState = "Gladiator_Attack";

    private static void BuildGladiatorAttack()
    {
        CopyImporter("Assets/Sprite/namo/47_Gladiator/effect/gladiator_slash.png", "Assets/Sprite/namo/47_Gladiator/namo_hand_gladiator_swing.png");
        if (!AssetDatabase.IsValidFolder(GladiatorAnimDir.TrimEnd('/'))) AssetDatabase.CreateFolder("Assets/Animation/Unit", "47_Gladiator");
        var src = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animation/Unit/7_ShineSword/ShineSword_Attack.anim");
        string clipPath = GladiatorAnimDir + "Gladiator_Attack.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, clipPath); }
        clip.ClearCurves();
        clip.frameRate = src.frameRate;
        const float swingEnd = 0.4f, length = 0.55f;
        foreach (var binding in AnimationUtility.GetCurveBindings(src))
        {
            var curve = AnimationUtility.GetEditorCurve(src, binding);
            var keys = new List<Keyframe>();
            foreach (var k in curve.keys) if (k.time <= swingEnd) keys.Add(k);
            keys.Add(new Keyframe(length, curve.Evaluate(0f)));   // 베고 나서 처음 자세로 돌아온다
            AnimationUtility.SetEditorCurve(clip, binding, new AnimationCurve(keys.ToArray()));
        }
        foreach (var binding in AnimationUtility.GetObjectReferenceCurveBindings(src))
            log.AppendLine("검투사 평타: 그림 바꾸기 곡선은 옮기지 않음 " + binding.propertyName);
        var events = new List<AnimationEvent>();
        foreach (var e in AnimationUtility.GetAnimationEvents(src))
        {
            if (e.time > 0.02f) continue;   // 손 데미지·넉백 설정만
            events.Add(e);
        }
        events.Add(new AnimationEvent { time = 0.3f, functionName = "BaseHandAttack" });
        events.Add(new AnimationEvent { time = 0.3f, functionName = "PlaySoundEffect" });
        events.Add(new AnimationEvent { time = length, functionName = "SetAnimationIdle" });
        AnimationUtility.SetAnimationEvents(clip, events.ToArray());
        EditorUtility.SetDirty(clip);

        string ctrlPath = GladiatorAnimDir + "NamoGladiator.controller";
        if (AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(ctrlPath) == null)
            AssetDatabase.CopyAsset("Assets/Animation/Unit/7_ShineSword/NamoShineSword.controller", ctrlPath);
        var ctrl = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(ctrlPath);
        bool found = false;
        foreach (var st in ctrl.layers[0].stateMachine.states)
        {
            if (st.state.name == "ShineSword_Attack" || st.state.name == GladiatorAttackState)
            {
                st.state.name = GladiatorAttackState;
                st.state.motion = clip;
                found = true;
            }
        }
        if (!found) log.AppendLine("검투사 애니메이터: 평타 상태 없음");
        EditorUtility.SetDirty(ctrl);

        EditPrefab("Assets/Prefab/Charater/Nemo/47_Gladiator/Namo_Gladiator.prefab", r =>
        {
            r.GetComponent<Animator>().runtimeAnimatorController = ctrl;
            var so = new SerializedObject(r.GetComponent<NamoGladiator>());
            so.FindProperty("effect").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Charater/Nemo/1_Fighter/Punch_AttackEffect.prefab");
            so.FindProperty("attackObj").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Charater/AttackObj.prefab");
            so.FindProperty("slashSprite").objectReferenceValue = LoadSprite("Assets/Sprite/namo/47_Gladiator/effect/gladiator_slash.png");
            so.ApplyModifiedPropertiesWithoutUndo();
        });
        AssetDatabase.SaveAssets();
    }

    // ---------- 주소 ----------

    private static void RegisterAddresses(UnitSpec unit)
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        var group = settings.FindGroup("Default Local Group");
        Register(settings, group, unit.dstPrefab, "Nemo/" + unit.id);
        Register(settings, group, unit.spriteDir + unit.iconSprite + ".png", unit.iconAddress);
        for (int i = 0; i < 3; i++) Register(settings, group, unit.skillDir + unit.skillPrefix + (i + 1) + ".png", "Skill/" + unit.id + "/" + i);
        settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryModified, null, true, true);
    }

    private static void Register(AddressableAssetSettings settings, AddressableAssetGroup group, string path, string address)
    {
        string guid = AssetDatabase.AssetPathToGUID(path);
        if (string.IsNullOrEmpty(guid)) { log.AppendLine("주소 등록 실패(파일 없음) " + path); return; }
        foreach (var e in group.entries)
            if (e.address == address && e.guid != guid) log.AppendLine("주소 충돌 " + address);
        var entry = settings.CreateOrMoveEntry(guid, group, false, false);
        entry.address = address;
    }
}
