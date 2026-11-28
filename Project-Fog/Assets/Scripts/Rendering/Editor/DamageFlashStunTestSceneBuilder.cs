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
    public static class DamageFlashStunTestSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/DamageFlash_Stun_Effect_Test.unity";

        [MenuItem("StoryIsWrong/Rendering/Volume/Create Damage Flash & Stun Test Scene")]
        public static void CreateScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "DamageFlash_Stun_Effect_Test";

            Camera camera = CreateCamera();
            CreateEventSystem();
            CreateBackdrop();

            // --- Controller ---
            GameObject controllerGo = new GameObject("DamageFlashStunController");
            DamageFlashStunEffect effect = controllerGo.AddComponent<DamageFlashStunEffect>();
            CameraShakeEffect cameraShake = controllerGo.AddComponent<CameraShakeEffect>();
            DamageFlashStunTestDriver driver = controllerGo.AddComponent<DamageFlashStunTestDriver>();

            SerializedObject soShake = new SerializedObject(cameraShake);
            soShake.FindProperty("targetCamera").objectReferenceValue = camera;
            soShake.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soEffect = new SerializedObject(effect);
            soEffect.FindProperty("cameraShake").objectReferenceValue = cameraShake;
            soEffect.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soDriver = new SerializedObject(driver);
            soDriver.FindProperty("effect").objectReferenceValue = effect;
            soDriver.ApplyModifiedPropertiesWithoutUndo();

            // --- Canvas ---
            Canvas canvas = CreateCanvas(camera);
            RectTransform root = canvas.GetComponent<RectTransform>();

            // Title
            Text title = CreateText("Title", root, "URP Volume — Damage Flash & Stun", 28, TextAnchor.MiddleCenter);
            title.color = new Color(1f, 0.92f, 0.78f, 1f);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(900f, 44f));

            // Description
            Text desc = CreateText("Desc", root,
                "피격 순간 화면이 번쩍이고(Color Adjustments PostExposure), 스턴 잔상이 남습니다(Motion Blur).",
                18, TextAnchor.MiddleCenter);
            desc.color = new Color(0.9f, 0.85f, 0.75f, 1f);
            desc.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(desc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -118f), new Vector2(800f, 50f));

            // Button row
            RectTransform buttonRow = CreatePanel("Button Row", root, new Color(0f, 0f, 0f, 0f));
            Anchor(buttonRow, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(640f, 56f));
            HorizontalLayoutGroup hLayout = buttonRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            hLayout.spacing = 12f;
            hLayout.childAlignment = TextAnchor.MiddleCenter;
            hLayout.childControlWidth = true;
            hLayout.childControlHeight = true;
            hLayout.childForceExpandWidth = true;
            hLayout.childForceExpandHeight = true;

            Button weakBtn  = CreateButton("Weak Button",      buttonRow, "약한 피격",  new Color(0.45f, 0.28f, 0.08f, 1f));
            Button strongBtn = CreateButton("Strong Button",   buttonRow, "강한 피격",  new Color(0.65f, 0.15f, 0.05f, 1f));
            Button exploBtn  = CreateButton("Explode Button",  buttonRow, "폭발",       new Color(0.75f, 0.05f, 0.02f, 1f));

            UnityEventTools.AddPersistentListener(weakBtn.onClick,   driver.TriggerWeak);
            UnityEventTools.AddPersistentListener(strongBtn.onClick, driver.TriggerStrong);
            UnityEventTools.AddPersistentListener(exploBtn.onClick,  driver.TriggerExplosion);

            // Hint
            Text hint = CreateText("Hint", root, "Play 모드에서 버튼을 눌러 효과를 확인하세요 | Camera → Post Processing ✓", 16, TextAnchor.MiddleCenter);
            hint.color = new Color(0.6f, 0.58f, 0.54f, 1f);
            Anchor(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(800f, 36f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[DamageFlashStunTestSceneBuilder] Created: {ScenePath}");
        }

        // ── Helpers ─────────────────────────────────────────────────────────

        private static Camera CreateCamera()
        {
            GameObject go = new GameObject("Main Camera");
            Camera cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.03f, 0.02f, 1f);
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
            CreateQuad("Backdrop",       new Vector3(0f,    0f,    3f),   new Vector3(20f, 12f, 1f), new Color(0.05f, 0.04f, 0.03f, 1f));
            CreateQuad("Stone Left",     new Vector3(-5.5f, 0f,    2.8f), new Vector3(5f,  10f, 1f), new Color(0.1f,  0.08f, 0.06f, 1f));
            CreateQuad("Stone Right",    new Vector3(5.5f,  0f,    2.8f), new Vector3(5f,  10f, 1f), new Color(0.1f,  0.08f, 0.06f, 1f));
            CreateQuad("Explosion Glow", new Vector3(3.2f,  0.5f,  2.5f), new Vector3(2.8f, 2.8f,1f),new Color(0.95f, 0.45f, 0.05f, 1f));
            CreateQuad("Ground",         new Vector3(0f,   -3.8f,  2.7f), new Vector3(20f,  2f,  1f), new Color(0.08f, 0.06f, 0.04f, 1f));
            CreateQuad("Player",         new Vector3(-1.5f,-1.2f,  2.4f), new Vector3(1f,   2f,  1f), new Color(0.5f,  0.5f,  0.6f,  1f));
            CreateQuad("Enemy",          new Vector3(2.8f, -1.0f,  2.4f), new Vector3(1.2f, 2.2f,1f), new Color(0.6f,  0.15f, 0.1f,  1f));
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
            return CreateImage(name, parent, color).rectTransform;
        }

        private static Image CreateImage(string name, RectTransform parent, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.color = color;
            return img;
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

            Text text = CreateText("Label", go.GetComponent<RectTransform>(), label, 17, TextAnchor.MiddleCenter);
            text.color = new Color(0.97f, 0.95f, 0.9f, 1f);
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
