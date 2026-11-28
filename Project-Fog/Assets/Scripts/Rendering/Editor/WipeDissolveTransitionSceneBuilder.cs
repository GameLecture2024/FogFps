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
    public static class WipeDissolveTransitionSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/URP_Wipe_Dissolve_Transition_Test.unity";

        [MenuItem("StoryIsWrong/UI/FullScreen/Create Wipe Dissolve Render Feature Test Scene")]
        public static void CreateScene()
        {
            WipeDissolveRenderFeatureInstaller.InstallFeature();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "URP_Wipe_Dissolve_Transition_Test";

            Camera camera = CreateCamera();
            CreateEventSystem();
            CreateBackdrop();

            Canvas canvas = CreateCanvas(camera);
            RectTransform root = canvas.GetComponent<RectTransform>();
            WipeDissolveTransitionController controller = canvas.gameObject.AddComponent<WipeDissolveTransitionController>();

            Text title = CreateText("Title", root, "URP Render Feature - Wipe & Dissolve Transition", 30, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(980f, 48f));

            Text body = CreateText("Body", root, "The transition is applied as a full-screen URP Render Feature after post-processing. Buttons drive a runtime controller that updates global material parameters.", 20, TextAnchor.MiddleCenter);
            body.color = new Color(0.88f, 0.94f, 1f, 1f);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(body.rectTransform, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(760f, 110f));

            RectTransform buttonRow = CreatePanel("Button Row", root, new Color(0f, 0f, 0f, 0f));
            Anchor(buttonRow, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(880f, 56f));
            HorizontalLayoutGroup layout = buttonRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            Button wipeOut = CreateButton("Wipe Out Button", buttonRow, "Wipe Out");
            Button wipeIn = CreateButton("Wipe In Button", buttonRow, "Wipe In");
            Button dissolveOut = CreateButton("Dissolve Out Button", buttonRow, "Dissolve Out");
            Button dissolveIn = CreateButton("Dissolve In Button", buttonRow, "Dissolve In");
            Button combined = CreateButton("Combined Button", buttonRow, "Combined");

            UnityEventTools.AddPersistentListener(wipeOut.onClick, controller.WipeOut);
            UnityEventTools.AddPersistentListener(wipeIn.onClick, controller.WipeIn);
            UnityEventTools.AddPersistentListener(dissolveOut.onClick, controller.DissolveOut);
            UnityEventTools.AddPersistentListener(dissolveIn.onClick, controller.DissolveIn);
            UnityEventTools.AddPersistentListener(combined.onClick, controller.CombinedOut);

            Text debug = CreateText("Debug Text", root, "Install menu: StoryIsWrong > UI > FullScreen > Install Wipe Dissolve Render Feature", 18, TextAnchor.UpperLeft);
            debug.color = new Color(0.78f, 0.84f, 0.9f, 1f);
            debug.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(debug.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(900f, 46f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Created wipe dissolve transition test scene: {ScenePath}");
        }

        private static Camera CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.025f, 0.03f, 0.04f, 1f);
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            return camera;
        }

        private static void CreateBackdrop()
        {
            CreateQuad("Backdrop Base", new Vector3(0f, 0f, 3f), new Vector3(16f, 10f, 1f), new Color(0.08f, 0.1f, 0.14f, 1f));
            CreateQuad("Blue Field", new Vector3(-3.4f, 1.2f, 2.8f), new Vector3(4.6f, 2.4f, 1f), new Color(0.05f, 0.45f, 0.95f, 1f));
            CreateQuad("Red Field", new Vector3(2.9f, -1.1f, 2.7f), new Vector3(4.2f, 2.8f, 1f), new Color(0.88f, 0.15f, 0.25f, 1f));
            CreateQuad("Green Field", new Vector3(0.6f, 2.8f, 2.6f), new Vector3(5.2f, 1.3f, 1f), new Color(0.12f, 0.72f, 0.42f, 1f));
            CreateQuad("Violet Field", new Vector3(-0.8f, -2.7f, 2.5f), new Vector3(5.7f, 1.2f, 1f), new Color(0.55f, 0.3f, 0.92f, 1f));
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
            image.color = new Color(0.1f, 0.14f, 0.18f, 1f);

            Button button = target.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.1f, 0.14f, 0.18f, 1f);
            colors.highlightedColor = new Color(0.16f, 0.23f, 0.29f, 1f);
            colors.pressedColor = new Color(0.06f, 0.08f, 0.11f, 1f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;

            Text text = CreateText("Label", target.GetComponent<RectTransform>(), label, 17, TextAnchor.MiddleCenter);
            text.color = new Color(0.92f, 0.96f, 1f, 1f);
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
