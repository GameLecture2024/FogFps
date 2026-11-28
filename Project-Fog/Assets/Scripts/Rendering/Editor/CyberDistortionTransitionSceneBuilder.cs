using StoryIsWrong.Rendering;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace StoryIsWrong.RenderingEditor
{
    public static class CyberDistortionTransitionSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/URP_Cyber_Distortion_Transition_Test.unity";

        [MenuItem("StoryIsWrong/UI/FullScreen/Create Cyber Distortion Transition Test Scene")]
        public static void CreateScene()
        {
            CyberDistortionRenderFeatureInstaller.InstallFeature();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "URP_Cyber_Distortion_Transition_Test";

            Camera camera = CreateCamera();
            CreateEventSystem();
            CreateBackdrop();

            Canvas canvas = CreateCanvas(camera);
            RectTransform root = canvas.GetComponent<RectTransform>();
            CyberDistortionTransitionController controller = canvas.gameObject.AddComponent<CyberDistortionTransitionController>();

            Text title = CreateText("Title", root, "URP Full Screen Pass - Cyber Distortion Transition", 30, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(1080f, 48f));

            Text body = CreateText("Body", root, "Glitch, lens warp, and swirl modes distort the camera color buffer with sine waves, noise, scanlines, and chromatic offsets.", 20, TextAnchor.MiddleCenter);
            body.color = new Color(0.86f, 0.95f, 1f, 1f);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(body.rectTransform, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(860f, 110f));

            RectTransform buttonRow = CreatePanel("Button Row", root, new Color(0f, 0f, 0f, 0f));
            Anchor(buttonRow, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(820f, 56f));
            HorizontalLayoutGroup layout = buttonRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            Button glitchButton = CreateButton("Glitch Out Button", buttonRow, "Glitch Out");
            Button lensButton = CreateButton("Lens Warp Button", buttonRow, "Lens Warp");
            Button swirlButton = CreateButton("Swirl Out Button", buttonRow, "Swirl Out");
            Button revealButton = CreateButton("Reveal In Button", buttonRow, "Reveal In");

            UnityEventTools.AddPersistentListener(glitchButton.onClick, controller.GlitchOut);
            UnityEventTools.AddPersistentListener(lensButton.onClick, controller.LensWarpOut);
            UnityEventTools.AddPersistentListener(swirlButton.onClick, controller.SwirlOut);
            UnityEventTools.AddPersistentListener(revealButton.onClick, controller.RevealIn);

            Text debug = CreateText("Debug Text", root, "Install menu: StoryIsWrong > UI > FullScreen > Install Cyber Distortion Render Feature", 18, TextAnchor.UpperLeft);
            debug.color = new Color(0.76f, 0.9f, 0.95f, 1f);
            debug.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(debug.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(920f, 46f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Created cyber distortion transition test scene: {ScenePath}");
        }

        private static Camera CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.015f, 0.018f, 0.025f, 1f);
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            return camera;
        }

        private static void CreateBackdrop()
        {
            CreateQuad("Backdrop Base", new Vector3(0f, 0f, 3f), new Vector3(16f, 10f, 1f), new Color(0.025f, 0.03f, 0.04f, 1f));
            CreateQuad("Neon Cyan Block", new Vector3(-3.8f, 1.6f, 2.8f), new Vector3(4.4f, 2.0f, 1f), new Color(0.0f, 0.75f, 0.95f, 1f));
            CreateQuad("Neon Pink Block", new Vector3(3.2f, -1.3f, 2.7f), new Vector3(4.2f, 2.7f, 1f), new Color(0.95f, 0.08f, 0.48f, 1f));
            CreateQuad("Signal Green Strip", new Vector3(0.2f, 2.9f, 2.6f), new Vector3(6.0f, 1.1f, 1f), new Color(0.18f, 0.9f, 0.42f, 1f));
            CreateQuad("Warning Amber Strip", new Vector3(-0.4f, -2.8f, 2.5f), new Vector3(6.4f, 1.1f, 1f), new Color(0.96f, 0.56f, 0.08f, 1f));

            for (int i = 0; i < 9; i++)
            {
                float y = -3.6f + i * 0.9f;
                CreateQuad($"Scanline {i}", new Vector3(0f, y, 2.4f), new Vector3(15f, 0.035f, 1f), new Color(0f, 0.55f, 0.75f, 1f));
            }
        }

        private static void CreateQuad(string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.position = position;
            quad.transform.localScale = scale;

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }

            Material material = new Material(shader);
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }
            else if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }

            quad.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static void CreateEventSystem()
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            eventSystem.AddComponent<InputSystemUIInputModule>();
#else
            eventSystem.AddComponent<StandaloneInputModule>();
#endif
        }

        private static Canvas CreateCanvas(Camera camera)
        {
            GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        private static RectTransform CreatePanel(string name, RectTransform parent, Color color)
        {
            Image image = CreateImage(name, parent, color);
            return image.rectTransform;
        }

        private static Image CreateImage(string name, RectTransform parent, Color color)
        {
            GameObject target = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            target.transform.SetParent(parent, false);
            Image image = target.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private static Button CreateButton(string name, RectTransform parent, string label)
        {
            GameObject target = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            target.transform.SetParent(parent, false);

            Image image = target.GetComponent<Image>();
            image.color = new Color(0.06f, 0.12f, 0.16f, 1f);

            Button button = target.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.06f, 0.12f, 0.16f, 1f);
            colors.highlightedColor = new Color(0.0f, 0.24f, 0.32f, 1f);
            colors.pressedColor = new Color(0.02f, 0.06f, 0.08f, 1f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;

            Text text = CreateText("Label", target.GetComponent<RectTransform>(), label, 17, TextAnchor.MiddleCenter);
            text.color = new Color(0.88f, 0.98f, 1f, 1f);
            Stretch(text.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            return button;
        }

        private static Text CreateText(string name, RectTransform parent, string value, int size, TextAnchor alignment)
        {
            GameObject target = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            target.transform.SetParent(parent, false);

            Text text = target.GetComponent<Text>();
            text.text = value;
            text.font = GetBuiltinFont();
            text.fontSize = size;
            text.alignment = alignment;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static Font GetBuiltinFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font != null ? font : Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        private static void Anchor(RectTransform transform, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            transform.anchorMin = anchorMin;
            transform.anchorMax = anchorMax;
            transform.anchoredPosition = position;
            transform.sizeDelta = size;
        }

        private static void Stretch(RectTransform transform, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            transform.anchorMin = anchorMin;
            transform.anchorMax = anchorMax;
            transform.offsetMin = offsetMin;
            transform.offsetMax = offsetMax;
        }
    }
}
