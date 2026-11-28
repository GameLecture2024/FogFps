using UnityEngine;
using UnityEditor;

public class TwoStoryBuildingGenerator : EditorWindow
{
    [MenuItem("Tools/Generate 2-Story Building (30 Primitives)")]
    public static void GenerateBuilding()
    {
        GameObject existing = GameObject.Find("TwoStoryBuilding_30");
        if (existing != null) Undo.DestroyObjectImmediate(existing);

        GameObject root = new GameObject("TwoStoryBuilding_30");
        Undo.RegisterCreatedObjectUndo(root, "Create 2-Story Building");

        int shapeCount = 0;

        // URP/Lit 우선 탐색, 없으면 Standard 폴백
        Shader targetShader = Shader.Find("Universal Render Pipeline/Lit");
        bool isURP = targetShader != null;
        if (!isURP)
        {
            targetShader = Shader.Find("Standard");
        }

        GameObject CreatePart(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Color color, bool isGlass = false)
        {
            GameObject obj = GameObject.CreatePrimitive(type);
            obj.name = $"{++shapeCount:D2}_{name}";
            obj.transform.SetParent(root.transform);
            obj.transform.localPosition = pos;
            obj.transform.localScale = scale;

            Renderer rend = obj.GetComponent<Renderer>();
            if (rend != null && targetShader != null)
            {
                Material mat = new Material(targetShader);
                if (isURP)
                {
                    mat.SetColor("_BaseColor", color);
                    mat.SetFloat("_Smoothness", isGlass ? 0.85f : 0.25f);
                }
                else
                {
                    mat.color = color;
                    mat.SetFloat("_Glossiness", isGlass ? 0.85f : 0.25f);
                }
                rend.sharedMaterial = mat;
            }
            return obj;
        }

        // 색상 팔레트 정의
        Color wallColor = new Color(0.92f, 0.90f, 0.85f);   // 아이보리 외벽
        Color trimColor = new Color(0.35f, 0.32f, 0.30f);   // 짙은 회갈색 기둥/지붕/바닥
        Color glassColor = new Color(0.45f, 0.75f, 0.90f);  // 하늘색 유리창
        Color doorColor = new Color(0.55f, 0.30f, 0.15f);   // 원목 출입문
        Color railColor = new Color(0.20f, 0.20f, 0.22f);   // 검은색 철제 난간

        // 1. 기초 및 1층 구조 (7개)
        CreatePart("Floor_1F", PrimitiveType.Cube, new Vector3(0, 0.15f, 0), new Vector3(8.4f, 0.3f, 6.4f), trimColor);
        CreatePart("Wall_1F_Back", PrimitiveType.Cube, new Vector3(0, 1.8f, 2.85f), new Vector3(8.0f, 3.0f, 0.3f), wallColor);
        CreatePart("Wall_1F_Left", PrimitiveType.Cube, new Vector3(-3.85f, 1.8f, 0), new Vector3(0.3f, 3.0f, 5.4f), wallColor);
        CreatePart("Wall_1F_Right", PrimitiveType.Cube, new Vector3(3.85f, 1.8f, 0), new Vector3(0.3f, 3.0f, 5.4f), wallColor);
        CreatePart("Wall_1F_Front_L", PrimitiveType.Cube, new Vector3(-2.6f, 1.8f, -2.85f), new Vector3(2.2f, 3.0f, 0.3f), wallColor);
        CreatePart("Wall_1F_Front_M", PrimitiveType.Cube, new Vector3(0.3f, 1.8f, -2.85f), new Vector3(1.2f, 3.0f, 0.3f), wallColor);
        CreatePart("Wall_1F_Front_R", PrimitiveType.Cube, new Vector3(3.1f, 1.8f, -2.85f), new Vector3(1.2f, 3.0f, 0.3f), wallColor);

        // 2. 1층 출입문 및 창문 디테일 (4개) -> 누적 11개
        CreatePart("Door_1F", PrimitiveType.Cube, new Vector3(-0.9f, 1.4f, -2.85f), new Vector3(1.2f, 2.2f, 0.35f), doorColor);
        CreatePart("Wall_1F_AboveDoor", PrimitiveType.Cube, new Vector3(-0.9f, 2.9f, -2.85f), new Vector3(1.2f, 0.8f, 0.3f), wallColor);
        CreatePart("Window_1F_Front", PrimitiveType.Cube, new Vector3(1.7f, 1.8f, -2.85f), new Vector3(1.6f, 1.4f, 0.35f), glassColor, true);
        CreatePart("Window_1F_Side", PrimitiveType.Cube, new Vector3(3.85f, 1.8f, 0.0f), new Vector3(0.35f, 1.4f, 2.0f), glassColor, true);

        // 3. 2층 바닥 및 발코니 확장 슬래브 (1개) -> 누적 12개
        CreatePart("Floor_2F_And_Balcony", PrimitiveType.Cube, new Vector3(0, 3.45f, -0.8f), new Vector3(8.4f, 0.3f, 8.0f), trimColor);

        // 4. 2층 벽체 구조 (6개) -> 누적 18개
        CreatePart("Wall_2F_Back", PrimitiveType.Cube, new Vector3(0, 5.1f, 2.85f), new Vector3(8.0f, 3.0f, 0.3f), wallColor);
        CreatePart("Wall_2F_Left", PrimitiveType.Cube, new Vector3(-3.85f, 5.1f, 0), new Vector3(0.3f, 3.0f, 5.4f), wallColor);
        CreatePart("Wall_2F_Right", PrimitiveType.Cube, new Vector3(3.85f, 5.1f, 0), new Vector3(0.3f, 3.0f, 5.4f), wallColor);
        CreatePart("Wall_2F_Front_L", PrimitiveType.Cube, new Vector3(-2.7f, 5.1f, -2.85f), new Vector3(2.0f, 3.0f, 0.3f), wallColor);
        CreatePart("Wall_2F_Front_M", PrimitiveType.Cube, new Vector3(0.2f, 5.1f, -2.85f), new Vector3(1.4f, 3.0f, 0.3f), wallColor);
        CreatePart("Wall_2F_Front_R", PrimitiveType.Cube, new Vector3(2.9f, 5.1f, -2.85f), new Vector3(1.6f, 3.0f, 0.3f), wallColor);

        // 5. 2층 발코니 출입창 및 일반 창문 (3개) -> 누적 21개
        CreatePart("Window_2F_BalconyDoor", PrimitiveType.Cube, new Vector3(-1.1f, 4.9f, -2.85f), new Vector3(1.2f, 2.4f, 0.35f), glassColor, true);
        CreatePart("Window_2F_Front_R", PrimitiveType.Cube, new Vector3(1.5f, 5.1f, -2.85f), new Vector3(1.2f, 1.4f, 0.35f), glassColor, true);
        CreatePart("Window_2F_Side", PrimitiveType.Cube, new Vector3(3.85f, 5.1f, 0.0f), new Vector3(0.35f, 1.4f, 2.0f), glassColor, true);

        // 6. 2층 발코니 난간 및 1층 지지 기둥 (7개) -> 누적 28개
        CreatePart("Balcony_Rail_Front", PrimitiveType.Cube, new Vector3(0, 4.55f, -4.65f), new Vector3(8.2f, 0.12f, 0.12f), railColor);
        CreatePart("Balcony_Rail_Left", PrimitiveType.Cube, new Vector3(-4.05f, 4.55f, -3.75f), new Vector3(0.12f, 0.12f, 1.9f), railColor);
        CreatePart("Balcony_Rail_Right", PrimitiveType.Cube, new Vector3(4.05f, 4.55f, -3.75f), new Vector3(0.12f, 0.12f, 1.9f), railColor);
        CreatePart("Balcony_Glass_Front", PrimitiveType.Cube, new Vector3(0, 4.05f, -4.65f), new Vector3(8.0f, 0.9f, 0.05f), glassColor, true);
        CreatePart("Balcony_Pillar_L", PrimitiveType.Cylinder, new Vector3(-3.8f, 1.725f, -4.4f), new Vector3(0.35f, 1.725f, 0.35f), trimColor);
        CreatePart("Balcony_Pillar_R", PrimitiveType.Cylinder, new Vector3(3.8f, 1.725f, -4.4f), new Vector3(0.35f, 1.725f, 0.35f), trimColor);
        CreatePart("Entrance_Step", PrimitiveType.Cube, new Vector3(-0.9f, 0.15f, -3.5f), new Vector3(1.8f, 0.3f, 0.8f), trimColor);

        // 7. 지붕 구조 (2개) -> 총합 정확히 30개
        CreatePart("Roof_Base", PrimitiveType.Cube, new Vector3(0, 6.75f, -0.2f), new Vector3(8.8f, 0.3f, 7.2f), trimColor);
        CreatePart("Roof_Top", PrimitiveType.Cube, new Vector3(0, 7.25f, 0.0f), new Vector3(7.6f, 0.7f, 6.0f), trimColor);

        Selection.activeGameObject = root;
        if (SceneView.lastActiveSceneView != null)
        {
            SceneView.lastActiveSceneView.FrameSelected();
        }

        Debug.Log($"건물 생성 완료! (셰이더: {targetShader.name}, 도형 수: {shapeCount}개)");
    }
}
