using StoryIsWrong.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StoryIsWrong.UIEditor
{
    public static class SdfDissolveHologramSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/SDF_Dissolve_Hologram_UI_Test.unity";
        private const string MaterialPath = "Assets/Art/Materials/UI/SdfDissolveHologram.mat";

        [MenuItem("StoryIsWrong/UI/SDF/Create Dissolve Hologram Test Scene")]
        public static void CreateScene()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                Debug.LogError($"Missing SDF dissolve hologram material at {MaterialPath}");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "SDF_Dissolve_Hologram_UI_Test";

            CreateCamera();
            CreateEventSystem();

            Canvas canvas = CreateCanvas();
            RectTransform root = canvas.GetComponent<RectTransform>();

            Image background = CreateImage("Background", root, new Color(0.018f, 0.023f, 0.03f, 1f));
            Stretch(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text title = CreateText("Title", root, "Dissolve & Hologram UI Transition", 30, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(860f, 48f));

            Image panel = CreateImage("Hologram Panel", root, Color.white);
            panel.material = material;
            panel.raycastTarget = false;
            Anchor(panel.rectTransform, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(700f, 330f));

            SdfDissolveHologramView view = panel.gameObject.AddComponent<SdfDissolveHologramView>();
            view.Configure(panel, material);

            Text panelTitle = CreateText("Panel Title", panel.rectTransform, "SYSTEM WINDOW", 28, TextAnchor.UpperCenter);
            panelTitle.color = new Color(0.75f, 0.95f, 1f, 1f);
            Anchor(panelTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -58f), new Vector2(0f, 50f));

            Text panelBody = CreateText("Panel Body", panel.rectTransform, "Noise dissolve, scanlines, glitch blocks, and cyan edge burn are driven by material parameters.", 19, TextAnchor.MiddleCenter);
            panelBody.color = new Color(0.86f, 0.96f, 1f, 1f);
            panelBody.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(panelBody.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(560f, 110f));

            RectTransform buttonRow = CreatePanel("Button Row", root, new Color(0f, 0f, 0f, 0f));
            Anchor(buttonRow, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(560f, 56f));
            HorizontalLayoutGroup layout = buttonRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            Button openButton = CreateButton("Open Button", buttonRow, "Open");
            Button closeButton = CreateButton("Close Button", buttonRow, "Close");
            Button toggleButton = CreateButton("Toggle Button", buttonRow, "Toggle");

            UnityEventTools.AddPersistentListener(openButton.onClick, view.Open);
            UnityEventTools.AddPersistentListener(closeButton.onClick, view.Close);
            UnityEventTools.AddPersistentListener(toggleButton.onClick, view.Toggle);

            Text debug = CreateText("Debug Text", root, "Play Mode: Open = reconstruct, Close = noisy dissolve, Toggle = switch state", 18, TextAnchor.UpperLeft);
            debug.color = new Color(0.75f, 0.84f, 0.9f, 1f);
            debug.horizontalOverflow = HorizontalWrapMode.Wrap;
            debug.verticalOverflow = VerticalWrapMode.Overflow;
            Anchor(debug.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(820f, 52f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Created SDF dissolve hologram test scene: {ScenePath}");
        }

        private static void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.018f, 0.023f, 0.03f, 1f);
            camera.orthographic = true;
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        }

        private static void CreateEventSystem()
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static Canvas CreateCanvas()
        {
            GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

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
            image.color = new Color(0.09f, 0.14f, 0.17f, 1f);

            Button button = target.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.09f, 0.14f, 0.17f, 1f);
            colors.highlightedColor = new Color(0.14f, 0.24f, 0.3f, 1f);
            colors.pressedColor = new Color(0.05f, 0.09f, 0.12f, 1f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;

            Text text = CreateText("Label", target.GetComponent<RectTransform>(), label, 18, TextAnchor.MiddleCenter);
            text.color = new Color(0.86f, 0.96f, 1f, 1f);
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
