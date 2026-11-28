using StoryIsWrong.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StoryIsWrong.UIEditor
{
    public static class SdfBorderFlowGlowSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/SDF_Border_Flow_Glow_UI_Test.unity";
        private const string MaterialPath = "Assets/Art/Materials/UI/SdfBorderFlowGlow.mat";

        [MenuItem("StoryIsWrong/UI/SDF/Create Border Flow Glow Test Scene")]
        public static void CreateScene()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                Debug.LogError($"Missing SDF border material at {MaterialPath}");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "SDF_Border_Flow_Glow_UI_Test";

            CreateCamera();
            CreateEventSystem();

            Canvas canvas = CreateCanvas();
            RectTransform root = canvas.GetComponent<RectTransform>();

            Image background = CreateImage("Background", root, new Color(0.025f, 0.03f, 0.035f, 1f));
            Stretch(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text title = CreateText("Title", root, "SDF Border Flow Glow UI Sample", 30, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(820f, 48f));

            Image widePanel = CreateGlowImage("Wide Panel", root, material, new Vector2(680f, 180f), new Vector2(0f, 130f));
            widePanel.GetComponent<SdfBorderFlowGlowView>().SetStyle(0.06f, 0.16f, 0.035f, 1.9f, 0.45f, 0.22f);
            Text panelText = CreateText("Panel Text", widePanel.rectTransform, "Status Panel", 28, TextAnchor.MiddleCenter);
            panelText.color = new Color(0.92f, 0.96f, 1f, 1f);
            Stretch(panelText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Image compactButton = CreateGlowImage("Compact Button", root, material, new Vector2(260f, 88f), new Vector2(-225f, -105f));
            compactButton.GetComponent<SdfBorderFlowGlowView>().SetStyle(0.08f, 0.22f, 0.045f, 2.2f, 0.7f, 0.2f);
            Text buttonText = CreateText("Button Text", compactButton.rectTransform, "Confirm", 22, TextAnchor.MiddleCenter);
            buttonText.color = new Color(0.95f, 0.98f, 1f, 1f);
            Stretch(buttonText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Image squareSlot = CreateGlowImage("Square Slot", root, material, new Vector2(140f, 140f), new Vector2(225f, -105f));
            squareSlot.GetComponent<SdfBorderFlowGlowView>().SetStyle(0.08f, 0.24f, 0.055f, 2.4f, -0.55f, 0.26f);
            Text slotText = CreateText("Slot Text", squareSlot.rectTransform, "SDF", 22, TextAnchor.MiddleCenter);
            slotText.color = new Color(0.92f, 0.97f, 1f, 1f);
            Stretch(slotText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text debug = CreateText("Debug Text", root, "_Aspect is updated from RectTransform size\nGlow is shader-time driven; no animation script is required", 18, TextAnchor.UpperLeft);
            debug.color = new Color(0.78f, 0.84f, 0.9f, 1f);
            debug.horizontalOverflow = HorizontalWrapMode.Wrap;
            debug.verticalOverflow = VerticalWrapMode.Overflow;
            Anchor(debug.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(760f, 64f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Created SDF border flow glow test scene: {ScenePath}");
        }

        private static Image CreateGlowImage(string name, RectTransform parent, Material material, Vector2 size, Vector2 position)
        {
            Image image = CreateImage(name, parent, Color.white);
            image.material = material;
            image.raycastTarget = false;
            Anchor(image.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, size);

            SdfBorderFlowGlowView view = image.gameObject.AddComponent<SdfBorderFlowGlowView>();
            view.Configure(image, material);
            return image;
        }

        private static void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.03f, 0.035f, 1f);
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

        private static Image CreateImage(string name, RectTransform parent, Color color)
        {
            GameObject target = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            target.transform.SetParent(parent, false);
            Image image = target.GetComponent<Image>();
            image.color = color;
            return image;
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
