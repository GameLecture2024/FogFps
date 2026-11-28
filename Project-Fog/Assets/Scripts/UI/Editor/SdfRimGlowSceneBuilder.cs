using StoryIsWrong.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StoryIsWrong.UIEditor
{
    public static class SdfRimGlowSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/SDF_Rim_Glow_UI_Test.unity";
        private const string MaterialPath = "Assets/Art/Materials/UI/SdfRimGlow.mat";

        [MenuItem("StoryIsWrong/UI/SDF/Create Rim Glow Test Scene")]
        public static void CreateScene()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                Debug.LogError($"Missing SDF rim glow material at {MaterialPath}");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "SDF_Rim_Glow_UI_Test";

            CreateCamera();
            CreateEventSystem();

            Canvas canvas = CreateCanvas();
            RectTransform root = canvas.GetComponent<RectTransform>();

            Image background = CreateImage("Background", root, new Color(0.025f, 0.028f, 0.034f, 1f));
            Stretch(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text title = CreateText("Title", root, "UI Rim Lighting + Glow Sample", 30, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(820f, 48f));

            Image card = CreateRimImage("Rim Card", root, material, new Vector2(620f, 210f), new Vector2(0f, 125f));
            card.GetComponent<SdfRimGlowView>().SetStyle(0.18f, 0.13f, 2.0f, 0.22f, 1.45f, 45f);
            Text cardText = CreateText("Card Text", card.rectTransform, "Rim Highlight Panel", 28, TextAnchor.MiddleCenter);
            cardText.color = new Color(0.94f, 0.97f, 1f, 1f);
            Stretch(cardText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Image strongButton = CreateRimImage("Strong Rim Button", root, material, new Vector2(285f, 92f), new Vector2(-190f, -110f));
            strongButton.GetComponent<SdfRimGlowView>().SetStyle(0.24f, 0.16f, 1.55f, 0.18f, 1.9f, 25f);
            Text buttonText = CreateText("Button Text", strongButton.rectTransform, "Focused", 22, TextAnchor.MiddleCenter);
            buttonText.color = new Color(0.96f, 0.99f, 1f, 1f);
            Stretch(buttonText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Image iconSlot = CreateRimImage("Icon Slot", root, material, new Vector2(150f, 150f), new Vector2(200f, -110f));
            iconSlot.GetComponent<SdfRimGlowView>().SetStyle(0.26f, 0.18f, 1.8f, 0.24f, 1.65f, 135f);
            Text iconText = CreateText("Icon Text", iconSlot.rectTransform, "RIM", 22, TextAnchor.MiddleCenter);
            iconText.color = new Color(0.92f, 0.97f, 1f, 1f);
            Stretch(iconText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text debug = CreateText("Debug Text", root, "Rim is generated from SDF distance inside the shape\nGlow is generated outside the SDF boundary and pulses by shader time", 18, TextAnchor.UpperLeft);
            debug.color = new Color(0.78f, 0.84f, 0.9f, 1f);
            debug.horizontalOverflow = HorizontalWrapMode.Wrap;
            debug.verticalOverflow = VerticalWrapMode.Overflow;
            Anchor(debug.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(800f, 64f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Created SDF rim glow test scene: {ScenePath}");
        }

        private static Image CreateRimImage(string name, RectTransform parent, Material material, Vector2 size, Vector2 position)
        {
            Image image = CreateImage(name, parent, Color.white);
            image.material = material;
            image.raycastTarget = false;
            Anchor(image.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, size);

            SdfRimGlowView view = image.gameObject.AddComponent<SdfRimGlowView>();
            view.Configure(image, material);
            return image;
        }

        private static void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.028f, 0.034f, 1f);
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
