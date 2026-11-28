using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using System.IO;

public class WeaponGeneratorEditor : EditorWindow
{
    private Vector3 spawnPosition = Vector3.zero;
    private float globalScale = 1.0f;
    private bool applyMaterials = true;
    private bool saveMaterialsAsAssets = true;
    private const string MaterialFolderPath = "Assets/GeneratedWeaponMaterials";

    [MenuItem("Tools/3D Weapon Generator (URP)")]
    public static void ShowWindow()
    {
        GetWindow<WeaponGeneratorEditor>("3D 무기 생성기 (URP)");
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("URP 전용 기본 3D 도형 기반 무기 생성기", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("각 무기는 25개 이상의 기본 3D Primitive로 조립되며, Universal Render Pipeline/Lit 셰이더 및 메탈릭/스무스니스 속성이 완벽하게 적용됩니다.", MessageType.Info);

        GUILayout.Space(10);
        GUILayout.Label("생성 설정 (Spawn Settings)", EditorStyles.boldLabel);
        spawnPosition = EditorGUILayout.Vector3Field("생성 위치 (Position)", spawnPosition);
        globalScale = EditorGUILayout.Slider("전체 크기 배율 (Scale)", globalScale, 0.2f, 5.0f);
        applyMaterials = EditorGUILayout.Toggle("URP 재질 적용", applyMaterials);
        
        using (new EditorGUI.DisabledScope(!applyMaterials))
        {
            saveMaterialsAsAssets = EditorGUILayout.Toggle("재질을 프로젝트 에셋으로 저장", saveMaterialsAsAssets);
        }

        GUILayout.Space(15);
        GUILayout.Label("무기 선택 및 생성", EditorStyles.boldLabel);

        // 바주카 생성 버튼
        GUI.backgroundColor = new Color(0.6f, 0.8f, 0.6f);
        if (GUILayout.Button("1. 바주카포 생성 (Bazooka - 31 Parts)", GUILayout.Height(40)))
        {
            CreateBazooka();
        }

        GUILayout.Space(5);

        // 권총 생성 버튼
        GUI.backgroundColor = new Color(0.6f, 0.7f, 0.9f);
        if (GUILayout.Button("2. 권총 생성 (Pistol - 28 Parts)", GUILayout.Height(40)))
        {
            CreatePistol();
        }

        GUILayout.Space(5);

        // 돌격소총 생성 버튼
        GUI.backgroundColor = new Color(0.9f, 0.7f, 0.6f);
        if (GUILayout.Button("3. 돌격소총 생성 (Assault Rifle - 36 Parts)", GUILayout.Height(40)))
        {
            CreateAssaultRifle();
        }

        GUILayout.Space(15);
        GUI.backgroundColor = Color.white;
        if (GUILayout.Button("3종 무기 나란히 모두 생성", GUILayout.Height(30)))
        {
            Vector3 originalPos = spawnPosition;
            CreatePistol();
            spawnPosition += new Vector3(0, 0, 1.5f * globalScale);
            CreateAssaultRifle();
            spawnPosition += new Vector3(0, 0, 1.5f * globalScale);
            CreateBazooka();
            spawnPosition = originalPos;
        }
    }

    #region 1. 바주카포 (Bazooka) - 31 Parts
    private void CreateBazooka()
    {
        GameObject root = CreateRoot("Bazooka_URP");
        Material olive = GetURPMaterial("Bazooka_Olive", new Color(0.28f, 0.34f, 0.22f), 0.35f, 0.45f);
        Material darkMetal = GetURPMaterial("Dark_Metal", new Color(0.18f, 0.18f, 0.2f), 0.85f, 0.6f);
        Material wood = GetURPMaterial("Wood_Brown", new Color(0.45f, 0.28f, 0.15f), 0.0f, 0.35f);
        Material rocketRed = GetURPMaterial("Rocket_Red", new Color(0.75f, 0.2f, 0.2f), 0.2f, 0.55f);

        // 1-2. 메인 발사관 (외부/내부)
        AddPart(root, PrimitiveType.Cylinder, "MainTube_Outer", new Vector3(0, 0, 0), new Vector3(0, 0, 90), new Vector3(0.22f, 1.4f, 0.22f), olive);
        AddPart(root, PrimitiveType.Cylinder, "MainTube_Inner", new Vector3(0, 0, 0), new Vector3(0, 0, 90), new Vector3(0.17f, 1.41f, 0.17f), darkMetal);

        // 3-6. 총구 및 후미 보강 링
        AddPart(root, PrimitiveType.Cylinder, "Muzzle_Ring1", new Vector3(1.35f, 0, 0), new Vector3(0, 0, 90), new Vector3(0.26f, 0.06f, 0.26f), darkMetal);
        AddPart(root, PrimitiveType.Cylinder, "Muzzle_Ring2", new Vector3(1.22f, 0, 0), new Vector3(0, 0, 90), new Vector3(0.24f, 0.03f, 0.24f), olive);
        AddPart(root, PrimitiveType.Cylinder, "Rear_Vent_Flare", new Vector3(-1.38f, 0, 0), new Vector3(0, 0, 90), new Vector3(0.28f, 0.08f, 0.28f), darkMetal);
        AddPart(root, PrimitiveType.Cylinder, "Rear_Ring", new Vector3(-1.25f, 0, 0), new Vector3(0, 0, 90), new Vector3(0.24f, 0.04f, 0.24f), olive);

        // 7-10. 중앙 보강 밴드 (4개)
        for (int i = 0; i < 4; i++)
        {
            float xPos = -0.75f + (i * 0.5f);
            AddPart(root, PrimitiveType.Cylinder, $"BodyBand_{i}", new Vector3(xPos, 0, 0), new Vector3(0, 0, 90), new Vector3(0.235f, 0.025f, 0.235f), darkMetal);
        }

        // 11-15. 앞 손잡이 및 방아쇠 손잡이
        AddPart(root, PrimitiveType.Cube, "FrontGrip_Mount", new Vector3(0.55f, -0.12f, 0), Vector3.zero, new Vector3(0.12f, 0.06f, 0.08f), darkMetal);
        AddPart(root, PrimitiveType.Cube, "FrontGrip", new Vector3(0.55f, -0.25f, 0), new Vector3(0, 0, 12), new Vector3(0.07f, 0.24f, 0.06f), wood);
        AddPart(root, PrimitiveType.Cube, "TriggerGrip_Mount", new Vector3(0.05f, -0.12f, 0), Vector3.zero, new Vector3(0.14f, 0.06f, 0.08f), darkMetal);
        AddPart(root, PrimitiveType.Cube, "TriggerGrip", new Vector3(0.02f, -0.25f, 0), new Vector3(0, 0, -15), new Vector3(0.08f, 0.24f, 0.06f), wood);
        AddPart(root, PrimitiveType.Cube, "TriggerGuard", new Vector3(0.1f, -0.18f, 0), Vector3.zero, new Vector3(0.12f, 0.08f, 0.03f), darkMetal);

        // 16-18. 방아쇠 및 배선 박스
        AddPart(root, PrimitiveType.Cube, "Trigger", new Vector3(0.09f, -0.17f, 0), new Vector3(0, 0, 20), new Vector3(0.02f, 0.05f, 0.02f), darkMetal);
        AddPart(root, PrimitiveType.Cube, "BatteryBox", new Vector3(-0.15f, -0.14f, 0.08f), Vector3.zero, new Vector3(0.22f, 0.1f, 0.1f), darkMetal);
        AddPart(root, PrimitiveType.Cylinder, "WireConduit", new Vector3(0.1f, -0.12f, 0.09f), new Vector3(0, 0, 90), new Vector3(0.02f, 0.25f, 0.02f), darkMetal);

        // 19-22. 어깨 견착대 (Shoulder Rest)
        AddPart(root, PrimitiveType.Cube, "Shoulder_Strut1", new Vector3(-0.45f, -0.15f, 0), new Vector3(0, 0, 35), new Vector3(0.04f, 0.22f, 0.08f), darkMetal);
        AddPart(root, PrimitiveType.Cube, "Shoulder_Strut2", new Vector3(-0.75f, -0.15f, 0), new Vector3(0, 0, -35), new Vector3(0.04f, 0.22f, 0.08f), darkMetal);
        AddPart(root, PrimitiveType.Cube, "Shoulder_Pad_Base", new Vector3(-0.6f, -0.22f, 0), Vector3.zero, new Vector3(0.32f, 0.05f, 0.12f), wood);
        AddPart(root, PrimitiveType.Capsule, "Shoulder_Cushion", new Vector3(-0.6f, -0.24f, 0), new Vector3(0, 0, 90), new Vector3(0.06f, 0.16f, 0.13f), darkMetal);

        // 23-27. 측면 광학 조준경 (Side Optical Sight)
        AddPart(root, PrimitiveType.Cube, "Sight_Bracket", new Vector3(0.15f, 0.05f, -0.13f), Vector3.zero, new Vector3(0.15f, 0.08f, 0.08f), darkMetal);
        AddPart(root, PrimitiveType.Cylinder, "Scope_Body", new Vector3(0.15f, 0.12f, -0.18f), new Vector3(0, 0, 90), new Vector3(0.06f, 0.22f, 0.06f), darkMetal);
        AddPart(root, PrimitiveType.Cylinder, "Scope_FrontLens", new Vector3(0.36f, 0.12f, -0.18f), new Vector3(0, 0, 90), new Vector3(0.08f, 0.04f, 0.08f), darkMetal);
        AddPart(root, PrimitiveType.Cylinder, "Scope_Eyepiece", new Vector3(-0.06f, 0.12f, -0.18f), new Vector3(0, 0, 90), new Vector3(0.07f, 0.03f, 0.07f), darkMetal);
        AddPart(root, PrimitiveType.Sphere, "Scope_LensGlass", new Vector3(0.38f, 0.12f, -0.18f), Vector3.zero, new Vector3(0.03f, 0.06f, 0.06f), rocketRed);

        // 28-31. 장전된 로켓 탄두
        AddPart(root, PrimitiveType.Cylinder, "Rocket_Body", new Vector3(1.45f, 0, 0), new Vector3(0, 0, 90), new Vector3(0.14f, 0.15f, 0.14f), olive);
        AddPart(root, PrimitiveType.Sphere, "Rocket_Warhead", new Vector3(1.62f, 0, 0), Vector3.zero, new Vector3(0.24f, 0.15f, 0.15f), rocketRed);
        AddPart(root, PrimitiveType.Cylinder, "Rocket_Fuse", new Vector3(1.74f, 0, 0), new Vector3(0, 0, 90), new Vector3(0.04f, 0.03f, 0.04f), darkMetal);
        AddPart(root, PrimitiveType.Cube, "Front_IronSight", new Vector3(1.1f, 0.15f, 0), Vector3.zero, new Vector3(0.03f, 0.09f, 0.02f), darkMetal);

        FinalizeRoot(root);
    }
    #endregion

    #region 2. 권총 (Pistol) - 28 Parts
    private void CreatePistol()
    {
        GameObject root = CreateRoot("Pistol_URP");
        Material slideMetal = GetURPMaterial("Pistol_Slide", new Color(0.22f, 0.24f, 0.27f), 0.8f, 0.65f);
        Material frameBlack = GetURPMaterial("Pistol_Frame", new Color(0.12f, 0.12f, 0.13f), 0.15f, 0.4f);
        Material gripBrown = GetURPMaterial("Pistol_Grip", new Color(0.35f, 0.22f, 0.14f), 0.0f, 0.35f);
        Material chrome = GetURPMaterial("Pistol_Chrome", new Color(0.75f, 0.78f, 0.8f), 0.95f, 0.85f);

        // 1-4. 상부 슬라이드 (Slide)
        AddPart(root, PrimitiveType.Cube, "Slide_Main", new Vector3(0.05f, 0.12f, 0), Vector3.zero, new Vector3(0.55f, 0.09f, 0.09f), slideMetal);
        AddPart(root, PrimitiveType.Cylinder, "Slide_TopRound", new Vector3(0.05f, 0.16f, 0), new Vector3(0, 0, 90), new Vector3(0.088f, 0.275f, 0.04f), slideMetal);
        AddPart(root, PrimitiveType.Cube, "Ejection_Port", new Vector3(0.04f, 0.15f, -0.025f), Vector3.zero, new Vector3(0.14f, 0.04f, 0.05f), chrome);
        AddPart(root, PrimitiveType.Cube, "Slide_FrontBevel", new Vector3(0.32f, 0.11f, 0), new Vector3(0, 0, -15), new Vector3(0.04f, 0.08f, 0.085f), slideMetal);

        // 5-10. 슬라이드 후방 톱니 (Serrations - 6개)
        for (int i = 0; i < 6; i++)
        {
            float xOffset = -0.18f + (i * 0.02f);
            AddPart(root, PrimitiveType.Cube, $"Slide_Serration_{i}", new Vector3(xOffset, 0.12f, 0), Vector3.zero, new Vector3(0.008f, 0.07f, 0.096f), frameBlack);
        }

        // 11-13. 총열 및 리코일 스프링 가이드
        AddPart(root, PrimitiveType.Cylinder, "Barrel_Outer", new Vector3(0.33f, 0.13f, 0), new Vector3(0, 0, 90), new Vector3(0.045f, 0.04f, 0.045f), chrome);
        AddPart(root, PrimitiveType.Cylinder, "Barrel_Hole", new Vector3(0.355f, 0.13f, 0), new Vector3(0, 0, 90), new Vector3(0.03f, 0.02f, 0.03f), frameBlack);
        AddPart(root, PrimitiveType.Cylinder, "Recoil_Rod", new Vector3(0.325f, 0.085f, 0), new Vector3(0, 0, 90), new Vector3(0.025f, 0.03f, 0.025f), chrome);

        // 14-16. 가늠쇠 및 가늠자 (Iron Sights)
        AddPart(root, PrimitiveType.Cube, "Front_Sight", new Vector3(0.28f, 0.185f, 0), Vector3.zero, new Vector3(0.03f, 0.03f, 0.015f), frameBlack);
        AddPart(root, PrimitiveType.Cube, "Rear_Sight_L", new Vector3(-0.19f, 0.185f, 0.025f), Vector3.zero, new Vector3(0.03f, 0.03f, 0.02f), frameBlack);
        AddPart(root, PrimitiveType.Cube, "Rear_Sight_R", new Vector3(-0.19f, 0.185f, -0.025f), Vector3.zero, new Vector3(0.03f, 0.03f, 0.02f), frameBlack);

        // 17-20. 하부 프레임 및 언더레일
        AddPart(root, PrimitiveType.Cube, "Lower_Frame", new Vector3(0.04f, 0.06f, 0), Vector3.zero, new Vector3(0.52f, 0.05f, 0.08f), frameBlack);
        AddPart(root, PrimitiveType.Cube, "Under_Rail", new Vector3(0.21f, 0.035f, 0), Vector3.zero, new Vector3(0.16f, 0.02f, 0.06f), frameBlack);
        AddPart(root, PrimitiveType.Cube, "Beavertail", new Vector3(-0.24f, 0.075f, 0), new Vector3(0, 0, 15), new Vector3(0.08f, 0.03f, 0.07f), frameBlack);
        AddPart(root, PrimitiveType.Cylinder, "Hammer", new Vector3(-0.23f, 0.11f, 0), new Vector3(90, 0, 0), new Vector3(0.05f, 0.015f, 0.05f), chrome);

        // 21-24. 방아쇠 울 및 방아쇠
        AddPart(root, PrimitiveType.Cube, "TriggerGuard_Bottom", new Vector3(0.05f, -0.02f, 0), Vector3.zero, new Vector3(0.14f, 0.018f, 0.035f), frameBlack);
        AddPart(root, PrimitiveType.Cube, "TriggerGuard_Front", new Vector3(0.11f, 0.015f, 0), new Vector3(0, 0, -20), new Vector3(0.018f, 0.07f, 0.035f), frameBlack);
        AddPart(root, PrimitiveType.Cube, "Trigger", new Vector3(0.03f, 0.02f, 0), new Vector3(0, 0, 25), new Vector3(0.015f, 0.045f, 0.015f), chrome);
        AddPart(root, PrimitiveType.Cylinder, "Slide_Stop", new Vector3(-0.04f, 0.075f, -0.045f), new Vector3(0, 0, 90), new Vector3(0.02f, 0.04f, 0.015f), chrome);

        // 25-28. 권총 손잡이 및 탄창 바닥판
        AddPart(root, PrimitiveType.Cube, "Grip_Core", new Vector3(-0.13f, -0.09f, 0), new Vector3(0, 0, -16), new Vector3(0.14f, 0.28f, 0.075f), frameBlack);
        AddPart(root, PrimitiveType.Cube, "Grip_Panel_L", new Vector3(-0.13f, -0.09f, 0.04f), new Vector3(0, 0, -16), new Vector3(0.11f, 0.24f, 0.015f), gripBrown);
        AddPart(root, PrimitiveType.Cube, "Grip_Panel_R", new Vector3(-0.13f, -0.09f, -0.04f), new Vector3(0, 0, -16), new Vector3(0.11f, 0.24f, 0.015f), gripBrown);
        AddPart(root, PrimitiveType.Cube, "Magazine_Baseplate", new Vector3(-0.17f, -0.23f, 0), new Vector3(0, 0, -16), new Vector3(0.155f, 0.03f, 0.085f), frameBlack);

        FinalizeRoot(root);
    }
    #endregion

    #region 3. 돌격소총 (Assault Rifle) - 36 Parts
    private void CreateAssaultRifle()
    {
        GameObject root = CreateRoot("AssaultRifle_URP");
        Material gunmetal = GetURPMaterial("AR_Gunmetal", new Color(0.18f, 0.19f, 0.21f), 0.8f, 0.6f);
        Material polymerTan = GetURPMaterial("AR_Tan", new Color(0.55f, 0.48f, 0.36f), 0.05f, 0.35f);
        Material darkBlack = GetURPMaterial("AR_Black", new Color(0.09f, 0.09f, 0.1f), 0.4f, 0.5f);
        Material lensBlue = GetURPMaterial("AR_Lens", new Color(0.2f, 0.5f, 0.8f), 0.1f, 0.9f, true);

        // 1-4. 상부 및 하부 리시버
        AddPart(root, PrimitiveType.Cube, "Upper_Receiver", new Vector3(0.0f, 0.08f, 0), Vector3.zero, new Vector3(0.48f, 0.08f, 0.085f), gunmetal);
        AddPart(root, PrimitiveType.Cube, "Lower_Receiver", new Vector3(-0.02f, 0.01f, 0), Vector3.zero, new Vector3(0.42f, 0.07f, 0.08f), gunmetal);
        AddPart(root, PrimitiveType.Cube, "Mag_Well", new Vector3(0.11f, -0.04f, 0), Vector3.zero, new Vector3(0.14f, 0.08f, 0.082f), gunmetal);
        AddPart(root, PrimitiveType.Cylinder, "Shell_Deflector", new Vector3(-0.06f, 0.08f, -0.05f), new Vector3(90, 0, 0), new Vector3(0.04f, 0.02f, 0.04f), darkBlack);

        // 5-10. 상단 피카티니 레일
        AddPart(root, PrimitiveType.Cube, "Top_Rail_Base", new Vector3(0.22f, 0.125f, 0), Vector3.zero, new Vector3(0.92f, 0.015f, 0.05f), darkBlack);
        for (int i = 0; i < 5; i++)
        {
            float xPos = -0.18f + (i * 0.18f);
            AddPart(root, PrimitiveType.Cube, $"Rail_Notch_{i}", new Vector3(xPos, 0.135f, 0), Vector3.zero, new Vector3(0.06f, 0.01f, 0.055f), darkBlack);
        }

        // 11-15. 총열 덮개 (Handguard) 및 방열구
        AddPart(root, PrimitiveType.Cube, "Handguard_Main", new Vector3(0.46f, 0.075f, 0), Vector3.zero, new Vector3(0.44f, 0.085f, 0.085f), polymerTan);
        AddPart(root, PrimitiveType.Cylinder, "Handguard_Side_L", new Vector3(0.46f, 0.075f, 0.04f), new Vector3(0, 0, 90), new Vector3(0.075f, 0.22f, 0.03f), polymerTan);
        AddPart(root, PrimitiveType.Cylinder, "Handguard_Side_R", new Vector3(0.46f, 0.075f, -0.04f), new Vector3(0, 0, 90), new Vector3(0.075f, 0.22f, 0.03f), polymerTan);
        AddPart(root, PrimitiveType.Cube, "Bottom_Rail", new Vector3(0.46f, 0.025f, 0), Vector3.zero, new Vector3(0.38f, 0.015f, 0.045f), darkBlack);
        AddPart(root, PrimitiveType.Cube, "Vertical_Foregrip", new Vector3(0.48f, -0.06f, 0), Vector3.zero, new Vector3(0.055f, 0.16f, 0.055f), darkBlack);

        // 16-19. 총열 및 소염기
        AddPart(root, PrimitiveType.Cylinder, "Barrel", new Vector3(0.82f, 0.08f, 0), new Vector3(0, 0, 90), new Vector3(0.035f, 0.22f, 0.035f), darkBlack);
        AddPart(root, PrimitiveType.Cube, "Gas_Block", new Vector3(0.74f, 0.095f, 0), Vector3.zero, new Vector3(0.05f, 0.06f, 0.045f), gunmetal);
        AddPart(root, PrimitiveType.Cylinder, "Muzzle_Brake", new Vector3(1.06f, 0.08f, 0), new Vector3(0, 0, 90), new Vector3(0.048f, 0.05f, 0.048f), darkBlack);
        AddPart(root, PrimitiveType.Cylinder, "Muzzle_Tip", new Vector3(1.11f, 0.08f, 0), new Vector3(0, 0, 90), new Vector3(0.032f, 0.015f, 0.032f), gunmetal);

        // 20-23. 권총 손잡이 및 방아쇠
        AddPart(root, PrimitiveType.Cube, "Pistol_Grip", new Vector3(-0.14f, -0.11f, 0), new Vector3(0, 0, -18), new Vector3(0.085f, 0.22f, 0.065f), polymerTan);
        AddPart(root, PrimitiveType.Cube, "Trigger_Guard", new Vector3(-0.02f, -0.05f, 0), Vector3.zero, new Vector3(0.12f, 0.015f, 0.03f), darkBlack);
        AddPart(root, PrimitiveType.Cube, "Trigger", new Vector3(-0.04f, -0.025f, 0), new Vector3(0, 0, 20), new Vector3(0.015f, 0.04f, 0.015f), darkBlack);
        AddPart(root, PrimitiveType.Cylinder, "Fire_Selector", new Vector3(-0.12f, 0.02f, -0.045f), new Vector3(90, 0, 0), new Vector3(0.03f, 0.01f, 0.03f), darkBlack);

        // 24-27. 곡선형 탄창
        AddPart(root, PrimitiveType.Cube, "Mag_Upper", new Vector3(0.11f, -0.12f, 0), new Vector3(0, 0, 8), new Vector3(0.11f, 0.14f, 0.065f), darkBlack);
        AddPart(root, PrimitiveType.Cube, "Mag_Lower", new Vector3(0.14f, -0.25f, 0), new Vector3(0, 0, 22), new Vector3(0.11f, 0.16f, 0.065f), darkBlack);
        AddPart(root, PrimitiveType.Cube, "Mag_Base", new Vector3(0.17f, -0.33f, 0), new Vector3(0, 0, 22), new Vector3(0.12f, 0.025f, 0.072f), polymerTan);
        AddPart(root, PrimitiveType.Cube, "Mag_Rib", new Vector3(0.125f, -0.19f, 0), new Vector3(0, 0, 15), new Vector3(0.115f, 0.02f, 0.07f), gunmetal);

        // 28-32. 개머리판
        AddPart(root, PrimitiveType.Cylinder, "Buffer_Tube", new Vector3(-0.42f, 0.08f, 0), new Vector3(0, 0, 90), new Vector3(0.055f, 0.22f, 0.055f), gunmetal);
        AddPart(root, PrimitiveType.Cube, "Stock_Main", new Vector3(-0.54f, 0.03f, 0), Vector3.zero, new Vector3(0.28f, 0.14f, 0.065f), polymerTan);
        AddPart(root, PrimitiveType.Cube, "Stock_CheekRest", new Vector3(-0.52f, 0.095f, 0), Vector3.zero, new Vector3(0.24f, 0.04f, 0.08f), polymerTan);
        AddPart(root, PrimitiveType.Cube, "Stock_Strut", new Vector3(-0.48f, -0.04f, 0), new Vector3(0, 0, 25), new Vector3(0.22f, 0.03f, 0.05f), darkBlack);
        AddPart(root, PrimitiveType.Cube, "Stock_Buttpad", new Vector3(-0.69f, 0.01f, 0), Vector3.zero, new Vector3(0.03f, 0.21f, 0.075f), darkBlack);

        // 33-36. 홀로그램 도트 사이트
        AddPart(root, PrimitiveType.Cube, "Optic_Base", new Vector3(0.02f, 0.15f, 0), Vector3.zero, new Vector3(0.16f, 0.025f, 0.065f), darkBlack);
        AddPart(root, PrimitiveType.Cube, "Optic_Hood", new Vector3(0.02f, 0.195f, 0), Vector3.zero, new Vector3(0.14f, 0.07f, 0.07f), darkBlack);
        AddPart(root, PrimitiveType.Cube, "Optic_Glass", new Vector3(0.02f, 0.195f, 0), Vector3.zero, new Vector3(0.01f, 0.055f, 0.055f), lensBlue);
        AddPart(root, PrimitiveType.Cube, "Front_FlipSight", new Vector3(0.64f, 0.155f, 0), Vector3.zero, new Vector3(0.03f, 0.045f, 0.03f), darkBlack);

        FinalizeRoot(root);
    }
    #endregion

    #region Helper Methods
    private GameObject CreateRoot(string name)
    {
        GameObject root = new GameObject(name);
        root.transform.position = spawnPosition;
        Undo.RegisterCreatedObjectUndo(root, "Create " + name);
        return root;
    }

    private void AddPart(GameObject parent, PrimitiveType type, string partName, Vector3 localPos, Vector3 localRot, Vector3 localScale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.SetParent(parent.transform, false);
        part.transform.localPosition = localPos;
        part.transform.localEulerAngles = localRot;
        part.transform.localScale = localScale;

        Collider col = part.GetComponent<Collider>();
        if (col != null) DestroyImmediate(col);

        if (applyMaterials && mat != null)
        {
            Renderer rend = part.GetComponent<Renderer>();
            if (rend != null) rend.sharedMaterial = mat;
        }
    }

    private void FinalizeRoot(GameObject root)
    {
        root.transform.localScale = Vector3.one * globalScale;
        if (saveMaterialsAsAssets && applyMaterials)
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        Selection.activeGameObject = root;
        SceneView.lastActiveSceneView?.FrameSelected();
    }

    private Material GetURPMaterial(string matName, Color color, float metallic, float smoothness, bool isTransparent = false)
    {
        if (!applyMaterials) return null;

        string assetPath = $"{MaterialFolderPath}/{matName}.mat";
        if (saveMaterialsAsAssets)
        {
            if (!AssetDatabase.IsValidFolder(MaterialFolderPath))
            {
                Directory.CreateDirectory(MaterialFolderPath);
                AssetDatabase.Refresh();
            }

            Material existingMat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (existingMat != null)
            {
                return existingMat;
            }
        }

        Shader urpShader = Shader.Find("Universal Render Pipeline/Lit");
        if (urpShader == null)
        {
            Debug.LogWarning("Universal Render Pipeline/Lit 셰이더를 찾을 수 없습니다. 현재 그래픽스 설정의 기본 렌더 파이프라인 셰이더를 사용합니다.");
            urpShader = GraphicsSettings.currentRenderPipeline != null
                ? GraphicsSettings.currentRenderPipeline.defaultShader
                : Shader.Find("Standard");
        }

        Material mat = new Material(urpShader);
        mat.name = matName;

        // URP Lit 전용 셰이더 프로퍼티 설정
        if (mat.HasProperty("_BaseColor"))
        {
            if (isTransparent) color.a = 0.45f;
            mat.SetColor("_BaseColor", color);
        }
        else
        {
            mat.color = color;
        }

        if (mat.HasProperty("_Metallic"))
        {
            mat.SetFloat("_Metallic", metallic);
        }

        if (mat.HasProperty("_Smoothness"))
        {
            mat.SetFloat("_Smoothness", smoothness);
        }

        // 반투명 유리(도트 사이트 렌즈 등) URP 설정
        if (isTransparent && mat.HasProperty("_Surface"))
        {
            mat.SetFloat("_Surface", 1.0f); // 0 = Opaque, 1 = Transparent
            mat.SetFloat("_Blend", 0.0f);   // Alpha blend
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = (int)RenderQueue.Transparent;
        }

        if (saveMaterialsAsAssets)
        {
            AssetDatabase.CreateAsset(mat, assetPath);
        }

        return mat;
    }
    #endregion
}
