using StoryIsWrong.Rendering;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace StoryIsWrong.RenderingEditor
{
    public static class StealthDetectiveTestSceneBuilder
    {
        private const string ScenePath    = "Assets/Scenes/StealthDetective_Vision_Test.unity";
        private const string GlowMatPath = "Assets/Art/Materials/UI/SdfBorderFlowGlow.mat";

        [MenuItem("StoryIsWrong/Rendering/Volume/Create Stealth Detective Vision Test Scene")]
        public static void CreateScene()
        {
            StealthDetectiveRenderFeatureInstaller.InstallFeature();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "StealthDetective_Vision_Test";

            Camera camera = CreateCamera();
            CreateEventSystem();

            // ── Backdrop ───────────────────────────────────────────────────
            CreateBackdrop();

            // ── Interactable objects (Cube = outline 정상 동작) ─────────────
            GameObject keyObj  = CreateCube("Key Item",      new Vector3(-3f,  0f,  1f), new Vector3(0.5f, 0.5f, 0.5f), new Color(0.9f, 0.75f, 0.1f, 1f));
            GameObject docObj  = CreateCube("Document Item", new Vector3( 0f,  0.2f, 1f),new Vector3(0.7f, 0.9f, 0.05f),new Color(0.9f, 0.9f,  0.8f, 1f));
            GameObject btnObj  = CreateCube("Switch Item",   new Vector3( 3f,  0f,  1f), new Vector3(0.4f, 0.4f, 0.4f), new Color(0.3f, 0.7f,  0.3f, 1f));

            DetectableObject keyDet = keyObj.AddComponent<DetectableObject>();
            DetectableObject docDet = docObj.AddComponent<DetectableObject>();
            DetectableObject btnDet = btnObj.AddComponent<DetectableObject>();

            SetDetectableRenderer(keyDet, keyObj.GetComponent<Renderer>());
            SetDetectableRenderer(docDet, docObj.GetComponent<Renderer>());
            SetDetectableRenderer(btnDet, btnObj.GetComponent<Renderer>());

            // ── Controller ─────────────────────────────────────────────────
            Material glowMat = AssetDatabase.LoadAssetAtPath<Material>(GlowMatPath);

            GameObject controllerGo = new GameObject("StealthDetectiveController");
            StealthDetectiveController controller = controllerGo.AddComponent<StealthDetectiveController>();
            SetDetectableList(controller, keyDet, docDet, btnDet);

            SerializedObject soCtrl = new SerializedObject(controller);
            soCtrl.FindProperty("worldCamera").objectReferenceValue     = camera;
            soCtrl.FindProperty("sdfGlowMaterial").objectReferenceValue = glowMat;
            soCtrl.ApplyModifiedPropertiesWithoutUndo();

            // ── Canvas ─────────────────────────────────────────────────────
            Canvas canvas = CreateCanvas(camera);
            RectTransform root = canvas.GetComponent<RectTransform>();

            Text title = CreateText("Title", root, "URP Volume — Stealth / Detective Vision", 28, TextAnchor.MiddleCenter);
            title.color = new Color(0.7f, 0.9f, 1f, 1f);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(900f, 44f));

            Text desc = CreateText("Desc", root,
                "채도를 제거하고 차가운 푸른 톤을 입힙니다. 상호작용 오브젝트에만 청록색 아웃라인이 표시됩니다.",
                18, TextAnchor.MiddleCenter);
            desc.color = new Color(0.75f, 0.88f, 0.95f, 1f);
            desc.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(desc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -118f), new Vector2(820f, 50f));

            // Label the interactable items
            CreateWorldLabel("Key",      new Vector3(-3f, -0.55f, 0.9f));
            CreateWorldLabel("Document", new Vector3( 0f, -0.72f, 0.9f));
            CreateWorldLabel("Switch",   new Vector3( 3f, -0.55f, 0.9f));

            // Toggle button
            RectTransform buttonRow = CreatePanel("Button Row", root, new Color(0f, 0f, 0f, 0f));
            Anchor(buttonRow, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(280f, 56f));
            Button toggleBtn = CreateButton("Toggle Button", buttonRow, "탐정 모드 ON / OFF", new Color(0.08f, 0.3f, 0.5f, 1f));
            UnityEventTools.AddPersistentListener(toggleBtn.onClick, controller.Toggle);

            Text hint = CreateText("Hint", root,
                "설치 메뉴: StoryIsWrong › Rendering › Volume › Install Detective Outline Render Feature",
                15, TextAnchor.MiddleCenter);
            hint.color = new Color(0.5f, 0.6f, 0.65f, 1f);
            Anchor(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(900f, 36f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[StealthDetectiveTestSceneBuilder] Created: {ScenePath}");
        }

        // ── Helpers ─────────────────────────────────────────────────────────

        private static void SetDetectableRenderer(DetectableObject det, Renderer renderer)
        {
            SerializedObject so = new SerializedObject(det);
            so.FindProperty("targetRenderer").objectReferenceValue = renderer;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetDetectableList(StealthDetectiveController controller,
            DetectableObject a, DetectableObject b, DetectableObject c)
        {
            SerializedObject so = new SerializedObject(controller);
            SerializedProperty list = so.FindProperty("detectableObjects");
            list.arraySize = 3;
            list.GetArrayElementAtIndex(0).objectReferenceValue = a;
            list.GetArrayElementAtIndex(1).objectReferenceValue = b;
            list.GetArrayElementAtIndex(2).objectReferenceValue = c;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Camera CreateCamera()
        {
            GameObject go = new GameObject("Main Camera");
            Camera cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.05f, 0.06f, 1f);
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            go.tag = "MainCamera";
            go.transform.position = new Vector3(0f, 0f, -10f);

            var urpData = go.AddComponent<UniversalAdditionalCameraData>();
            urpData.renderPostProcessing = true;

            return cam;
        }

        private static void CreateEventSystem()
        {
            GameObject go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            go.AddComponent<InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        private static void CreateBackdrop()
        {
            // Room environment — normal (not interactable)
            CreateQuad("Floor",       new Vector3(0f,   -3.5f, 2f),  new Vector3(20f, 1.5f, 1f), new Color(0.18f, 0.16f, 0.14f, 1f));
            CreateQuad("Back Wall",   new Vector3(0f,    1.5f, 3f),  new Vector3(20f, 8f,   1f), new Color(0.12f, 0.12f, 0.14f, 1f));
            CreateQuad("Left Wall",   new Vector3(-8f,   0f,   2.5f),new Vector3(1f,  10f,  1f), new Color(0.10f, 0.10f, 0.12f, 1f));
            CreateQuad("Right Wall",  new Vector3( 8f,   0f,   2.5f),new Vector3(1f,  10f,  1f), new Color(0.10f, 0.10f, 0.12f, 1f));
            // Furniture
            CreateQuad("Desk Left",   new Vector3(-5f,  -1.8f, 1.8f),new Vector3(2.5f, 1.2f,1f), new Color(0.22f, 0.17f, 0.12f, 1f));
            CreateQuad("Desk Right",  new Vector3( 5f,  -1.8f, 1.8f),new Vector3(2.5f, 1.2f,1f), new Color(0.22f, 0.17f, 0.12f, 1f));
            CreateQuad("Bookshelf",   new Vector3(-6.5f, 1f,   1.6f),new Vector3(1.5f, 4f,  1f), new Color(0.20f, 0.14f, 0.10f, 1f));
        }

        private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.position = position;
            cube.transform.localScale = scale;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Unlit");
            Material mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            cube.GetComponent<Renderer>().sharedMaterial = mat;
            return cube;
        }

        private static void CreateQuad(string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.position = position;
            quad.transform.localScale = scale;

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            Material mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            else if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            quad.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void CreateWorldLabel(string text, Vector3 position)
        {
            // Simple world-space label using TextMesh
            GameObject go = new GameObject($"Label_{text}");
            go.transform.position = position;

            TextMesh tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 60;
            tm.characterSize = 0.05f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = new Color(0.7f, 0.7f, 0.7f, 1f);
        }

        private static Canvas CreateCanvas(Camera camera)
        {
            GameObject go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;

            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        private static RectTransform CreatePanel(string name, RectTransform parent, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<RectTransform>();
        }

        private static Button CreateButton(string name, RectTransform parent, string label, Color bgColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);

            Image img = go.GetComponent<Image>();
            img.color = bgColor;

            Button btn = go.GetComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor     = bgColor;
            cb.highlightedColor = Color.Lerp(bgColor, Color.white, 0.2f);
            cb.pressedColor    = Color.Lerp(bgColor, Color.black, 0.3f);
            cb.selectedColor   = cb.highlightedColor;
            btn.colors = cb;

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Text text = CreateText("Label", rt, label, 17, TextAnchor.MiddleCenter);
            text.color = new Color(0.9f, 0.95f, 1f, 1f);
            Stretch(text.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            return btn;
        }

        private static Text CreateText(string name, RectTransform parent, string value, int size, TextAnchor alignment)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);

            Text t = go.GetComponent<Text>();
            t.text = value;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")
                  ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = size;
            t.alignment = alignment;
            t.color = Color.white;
            t.raycastTarget = false;
            return t;
        }

        private static void Anchor(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
        }

        private static void Stretch(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }
    }
}
