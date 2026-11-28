using StoryIsWrong.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StoryIsWrong.UIEditor
{
    public static class SdfShimmerSwipeSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/SDF_Shimmer_Swipe_UI_Test.unity";
        private const string MaterialPath = "Assets/Art/Materials/UI/SdfShimmerSwipe.mat";

        [MenuItem("StoryIsWrong/UI/SDF/Create Shimmer Swipe Test Scene")]
        public static void CreateScene()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                Debug.LogError($"Missing SDF shimmer swipe material at {MaterialPath}");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "SDF_Shimmer_Swipe_UI_Test";

            CreateCamera();
            CreateEventSystem();

            Canvas canvas = CreateCanvas();
            RectTransform root = canvas.GetComponent<RectTransform>();

            Image background = CreateImage("Background", root, new Color(0.025f, 0.028f, 0.034f, 1f));
            Stretch(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text title = CreateText("Title", root, "UI Shimmer Swipe Sample", 30, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(780f, 48f));

            Image card = CreateShimmerImage("Reward Card", root, material, new Vector2(640f, 210f), new Vector2(0f, 125f));
            card.GetComponent<SdfShimmerSwipeView>().SetStyle(0.18f, 0.17f, 28f, 0.75f, 2.2f);
            Text cardText = CreateText("Card Text", card.rectTransform, "Reward Available", 28, TextAnchor.MiddleCenter);
            cardText.color = new Color(0.95f, 0.98f, 1f, 1f);
            Stretch(cardText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Image button = CreateShimmerImage("Primary Button", root, material, new Vector2(300f, 92f), new Vector2(-190f, -110f));
            button.GetComponent<SdfShimmerSwipeView>().SetStyle(0.24f, 0.13f, 18f, 1.05f, 2.6f);
            Text buttonText = CreateText("Button Text", button.rectTransform, "Claim", 24, TextAnchor.MiddleCenter);
            buttonText.color = new Color(0.98f, 1f, 1f, 1f);
            Stretch(buttonText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Image slot = CreateShimmerImage("Square Slot", root, material, new Vector2(150f, 150f), new Vector2(205f, -110f));
            slot.GetComponent<SdfShimmerSwipeView>().SetStyle(0.26f, 0.2f, -32f, 0.65f, 2.0f);
            Text slotText = CreateText("Slot Text", slot.rectTransform, "NEW", 22, TextAnchor.MiddleCenter);
            slotText.color = new Color(0.95f, 0.99f, 1f, 1f);
            Stretch(slotText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text debug = CreateText("Debug Text", root, "Diagonal shimmer band is clipped by the SDF body\nUse Swipe Angle, Width, Speed, and Intensity on SdfShimmerSwipeView", 18, TextAnchor.UpperLeft);
            debug.color = new Color(0.78f, 0.84f, 0.9f, 1f);
            debug.horizontalOverflow = HorizontalWrapMode.Wrap;
            debug.verticalOverflow = VerticalWrapMode.Overflow;
            Anchor(debug.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(820f, 64f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Created SDF shimmer swipe test scene: {ScenePath}");
        }

        private static Image CreateShimmerImage(string name, RectTransform parent, Material material, Vector2 size, Vector2 position)
        {
            Image image = CreateImage(name, parent, Color.white);
            image.material = material;
            image.raycastTarget = false;
            Anchor(image.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, size);

            SdfShimmerSwipeView view = image.gameObject.AddComponent<SdfShimmerSwipeView>();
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
