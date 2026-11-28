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
    public static class RadialDualGaugeSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/ShaderGraph_UGUI_RadialGauge_Test.unity";
        private const string MaterialPath = "Assets/Art/Materials/UI/RadialDualGauge.mat";

        [MenuItem("StoryIsWrong/UI/ShaderGraph/Create Radial Dual Gauge Test Scene")]
        public static void CreateScene()
        {
            Material gaugeMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (gaugeMaterial == null)
            {
                Debug.LogError($"Missing gauge material at {MaterialPath}");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "ShaderGraph_UGUI_RadialGauge_Test";

            CreateCamera();
            CreateEventSystem();

            Canvas canvas = CreateCanvas();
            RectTransform root = canvas.GetComponent<RectTransform>();

            Image background = CreateImage("Background", root, new Color(0.035f, 0.04f, 0.05f, 1f));
            Stretch(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text title = CreateText("Title", root, "Shader Graph + uGUI Radial Dual Gauge", 30, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(780f, 48f));

            Image gaugeImage = CreateImage("Radial Dual Gauge", root, Color.white);
            gaugeImage.material = gaugeMaterial;
            gaugeImage.raycastTarget = false;
            Anchor(gaugeImage.rectTransform, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(320f, 320f));

            RadialDualGaugeView gaugeView = gaugeImage.gameObject.AddComponent<RadialDualGaugeView>();
            gaugeView.Configure(gaugeImage, gaugeMaterial);
            gaugeView.SetStyle(0.08f, 0.035f, 0.15f, 90f);

            RectTransform buttonRow = CreatePanel("Button Row", root, new Color(0f, 0f, 0f, 0f));
            Anchor(buttonRow, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(720f, 56f));
            HorizontalLayoutGroup layout = buttonRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            Button hpDamage = CreateButton("HP Damage Button", buttonRow, "HP Damage");
            Button hpHeal = CreateButton("HP Heal Button", buttonRow, "HP Heal");
            Button mpUse = CreateButton("MP Use Button", buttonRow, "MP Use");
            Button mpRecover = CreateButton("MP Recover Button", buttonRow, "MP Recover");

            Text debugText = CreateText("Debug Panel", root, string.Empty, 18, TextAnchor.UpperLeft);
            debugText.color = new Color(0.88f, 0.92f, 0.96f, 1f);
            debugText.horizontalOverflow = HorizontalWrapMode.Wrap;
            debugText.verticalOverflow = VerticalWrapMode.Overflow;
            Anchor(debugText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 62f), new Vector2(760f, 96f));

            RadialDualGaugeTester tester = canvas.gameObject.AddComponent<RadialDualGaugeTester>();
            tester.Configure(gaugeView, debugText);

            UnityEventTools.AddPersistentListener(hpDamage.onClick, tester.DamageHp);
            UnityEventTools.AddPersistentListener(hpHeal.onClick, tester.HealHp);
            UnityEventTools.AddPersistentListener(mpUse.onClick, tester.UseMp);
            UnityEventTools.AddPersistentListener(mpRecover.onClick, tester.RecoverMp);

            EditorUtility.SetDirty(canvas.gameObject);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Created radial dual gauge test scene: {ScenePath}");
        }

        private static void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.035f, 0.04f, 0.05f, 1f);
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
            image.color = new Color(0.12f, 0.15f, 0.18f, 1f);

            Button button = target.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.12f, 0.15f, 0.18f, 1f);
            colors.highlightedColor = new Color(0.18f, 0.23f, 0.28f, 1f);
            colors.pressedColor = new Color(0.08f, 0.1f, 0.13f, 1f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;

            Text text = CreateText("Label", target.GetComponent<RectTransform>(), label, 18, TextAnchor.MiddleCenter);
            text.color = new Color(0.94f, 0.96f, 0.98f, 1f);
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
            if (font != null)
            {
                return font;
            }

            return Resources.GetBuiltinResource<Font>("Arial.ttf");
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
