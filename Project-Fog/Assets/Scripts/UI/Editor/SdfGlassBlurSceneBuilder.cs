using StoryIsWrong.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StoryIsWrong.UIEditor
{
    public static class SdfGlassBlurSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/SDF_Glass_Blur_UI_Test.unity";
        private const string MaterialPath = "Assets/Art/Materials/UI/SdfGlassBlur.mat";

        [MenuItem("StoryIsWrong/UI/SDF/Create Glass Blur Test Scene")]
        public static void CreateScene()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                Debug.LogError($"Missing SDF glass blur material at {MaterialPath}");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "SDF_Glass_Blur_UI_Test";

            Camera camera = CreateCamera();
            CreateBackdrop();
            CreateEventSystem();

            Canvas canvas = CreateCanvas(camera);
            RectTransform root = canvas.GetComponent<RectTransform>();

            Text title = CreateText("Title", root, "UI Blur / Glassmorphism Sample", 30, TextAnchor.MiddleCenter);
            Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -74f), new Vector2(820f, 48f));

            Image popup = CreateImage("Glass Popup", root, Color.white);
            popup.material = material;
            popup.raycastTarget = false;
            Anchor(popup.rectTransform, new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(700f, 360f));

            SdfGlassBlurView view = popup.gameObject.AddComponent<SdfGlassBlurView>();
            view.Configure(popup, material);
            view.SetStyle(0.2f, 10f, 0.32f, 1.1f, 0.82f);

            Text popupTitle = CreateText("Popup Title", popup.rectTransform, "GLASS PANEL", 30, TextAnchor.UpperCenter);
            popupTitle.color = new Color(0.96f, 0.99f, 1f, 1f);
            Anchor(popupTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -70f), new Vector2(0f, 56f));

            Text body = CreateText("Popup Body", popup.rectTransform, "The background camera texture is sampled and blurred behind this UI panel. Enable Opaque Texture on the URP asset if the blur appears flat.", 20, TextAnchor.MiddleCenter);
            body.color = new Color(0.93f, 0.97f, 1f, 1f);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(body.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -8f), new Vector2(560f, 130f));

            Text debug = CreateText("Debug Text", root, "Requires URP Opaque Texture. Canvas uses Screen Space - Camera so the shader can sample _CameraOpaqueTexture.", 18, TextAnchor.UpperLeft);
            debug.color = new Color(0.9f, 0.96f, 1f, 1f);
            debug.horizontalOverflow = HorizontalWrapMode.Wrap;
            Anchor(debug.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(920f, 56f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Created SDF glass blur test scene: {ScenePath}");
        }

        private static Camera CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.03f, 0.035f, 0.045f, 1f);
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            return camera;
        }

        private static void CreateBackdrop()
        {
            CreateQuad("Backdrop Base", new Vector3(0f, 0f, 3f), new Vector3(16f, 10f, 1f), new Color(0.09f, 0.12f, 0.16f, 1f));
            CreateQuad("Backdrop Cyan", new Vector3(-3.2f, 1.4f, 2.5f), new Vector3(4.2f, 1.8f, 1f), new Color(0.05f, 0.62f, 0.9f, 1f));
            CreateQuad("Backdrop Red", new Vector3(2.7f, -0.9f, 2.4f), new Vector3(3.7f, 2.2f, 1f), new Color(0.86f, 0.18f, 0.28f, 1f));
            CreateQuad("Backdrop Green", new Vector3(0.7f, 2.7f, 2.3f), new Vector3(5.4f, 1.3f, 1f), new Color(0.12f, 0.72f, 0.42f, 1f));
            CreateQuad("Backdrop Violet", new Vector3(-0.6f, -2.5f, 2.2f), new Vector3(5.6f, 1.2f, 1f), new Color(0.52f, 0.34f, 0.92f, 1f));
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
            eventSystem.AddComponent<StandaloneInputModule>();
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
    }
}
