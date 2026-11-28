using StoryIsWrong.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StoryIsWrong.UIEditor
{
    public static class MagicPortalSwirlSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Magic_Portal_Swirl_UI_Test.unity";
        private const string MaterialPath = "Assets/Art/Materials/UI/MagicPortalSwirl.mat";

        [MenuItem("StoryIsWrong/UI/ShaderGraph/Create Magic Portal Swirl Test Scene")]
        public static void CreateScene()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                Debug.LogError($"Missing magic portal material at {MaterialPath}");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Magic_Portal_Swirl_UI_Test";

            CreateCamera();
            CreateEventSystem();

            Canvas canvas = CreateCanvas();
            RectTransform root = canvas.GetComponent<RectTransform>();

            Image background = CreateImage("Background", root, new Color(0.025f, 0.022f, 0.04f, 1f));
            Stretch(background.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            Text title = CreateText("Title", root, "Fantasy Character Window - Swirling Magic Background", 28, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -68f), new Vector2(980f, 48f));

            Image panel = CreateImage("Character Info Panel", root, new Color(0.045f, 0.035f, 0.07f, 0.92f));
            Anchor(panel.rectTransform, new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(780f, 520f));

            Image portal = CreateImage("Magic Portal Background", panel.rectTransform, Color.white);
            portal.material = material;
            portal.raycastTarget = false;
            Anchor(portal.rectTransform, new Vector2(0.5f, 0.56f), new Vector2(0.5f, 0.56f), new Vector2(-150f, -5f), new Vector2(430f, 430f));

            MagicPortalSwirlView portalView = portal.gameObject.AddComponent<MagicPortalSwirlView>();
            portalView.Configure(portal, material);
            portalView.SetStyle(0.9f, 3.2f, 0.22f, 1.75f, 1.6f);

            Image silhouette = CreateImage("Character Silhouette", panel.rectTransform, new Color(0.04f, 0.025f, 0.055f, 0.82f));
            Anchor(silhouette.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-150f, -20f), new Vector2(190f, 320f));

            Text name = CreateText("Character Name", panel.rectTransform, "Aria, Rift Magus", 30, TextAnchor.UpperLeft);
            name.color = new Color(0.92f, 0.95f, 1f, 1f);
            Anchor(name.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(190f, -76f), new Vector2(330f, 52f));

            Text stats = CreateText("Stats", panel.rectTransform, "Class   Archmage\nAffinity  Void / Frost\nMana    1840 / 2200\nFocus   92%\nStatus  Portal attuned", 20, TextAnchor.UpperLeft);
            stats.color = new Color(0.82f, 0.9f, 1f, 1f);
            stats.horizontalOverflow = HorizontalWrapMode.Wrap;
            stats.verticalOverflow = VerticalWrapMode.Overflow;
            Anchor(stats.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(188f, -15f), new Vector2(330f, 220f));

            Text debug = CreateText("Debug Text", root, "Two FBM noise layers rotate in opposite directions; distortion and rune rings are shader-time driven.", 18, TextAnchor.UpperLeft);
            debug.color = new Color(0.78f, 0.84f, 0.92f, 1f);
            debug.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(debug.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(900f, 52f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Created magic portal swirl test scene: {ScenePath}");
        }

        private static void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.022f, 0.04f, 1f);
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
