using StoryIsWrong.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class DetectiveGlowOverlay : MonoBehaviour
    {
        [SerializeField] private float screenPadding = 22f;
        [SerializeField] private float fadeDuration  = 0.3f;

        private Renderer      trackedRenderer;
        private Camera        worldCamera;
        private Canvas        overlayCanvas;
        private RectTransform rectTransform;
        private CanvasGroup   canvasGroup;
        private float         targetAlpha;

        // reused every frame — avoids per-frame allocation
        private static readonly Vector3[] WorldCornerBuffer = new Vector3[8];

        public void Initialize(Renderer renderer, Camera camera, Canvas canvas, Material glowMaterial)
        {
            trackedRenderer = renderer;
            worldCamera     = camera;
            overlayCanvas   = canvas;
            rectTransform   = GetComponent<RectTransform>();

            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot     = new Vector2(0.5f, 0.5f);

            canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.alpha          = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable   = false;

            Image img = gameObject.AddComponent<Image>();
            img.color         = Color.white;
            img.raycastTarget = false;
            img.material      = glowMaterial; // OnEnable이 sourceMaterial을 참조하기 전에 먼저 설정

            SdfBorderFlowGlowView view = gameObject.AddComponent<SdfBorderFlowGlowView>();
            view.Configure(img, glowMaterial);
            view.SetStyle(
                newPadding:        0.04f,
                newCornerRadius:   0.14f,
                newBorderWidth:    0.028f,
                newGlowIntensity:  2.4f,
                newFlowSpeed:      0.65f,
                newFlowBandSize:   0.19f
            );
        }

        public void Show()
        {
            gameObject.SetActive(true);
            targetAlpha = 1f;
        }

        public void Hide() => targetAlpha = 0f;

        private void Update()
        {
            if (trackedRenderer == null || worldCamera == null) return;

            UpdateScreenRect();

            canvasGroup.alpha = Mathf.MoveTowards(
                canvasGroup.alpha, targetAlpha, Time.deltaTime / fadeDuration);

            if (canvasGroup.alpha <= 0f && targetAlpha <= 0f)
                gameObject.SetActive(false);
        }

        private void UpdateScreenRect()
        {
            Bounds  b = trackedRenderer.bounds;
            Vector3 c = b.center;
            Vector3 e = b.extents;

            WorldCornerBuffer[0] = c + new Vector3( e.x,  e.y,  e.z);
            WorldCornerBuffer[1] = c + new Vector3(-e.x,  e.y,  e.z);
            WorldCornerBuffer[2] = c + new Vector3( e.x, -e.y,  e.z);
            WorldCornerBuffer[3] = c + new Vector3(-e.x, -e.y,  e.z);
            WorldCornerBuffer[4] = c + new Vector3( e.x,  e.y, -e.z);
            WorldCornerBuffer[5] = c + new Vector3(-e.x,  e.y, -e.z);
            WorldCornerBuffer[6] = c + new Vector3( e.x, -e.y, -e.z);
            WorldCornerBuffer[7] = c + new Vector3(-e.x, -e.y, -e.z);

            var screenMin = new Vector2( float.MaxValue,  float.MaxValue);
            var screenMax = new Vector2(-float.MaxValue, -float.MaxValue);
            bool anyVisible = false;

            foreach (Vector3 worldCorner in WorldCornerBuffer)
            {
                Vector3 sp = worldCamera.WorldToScreenPoint(worldCorner);
                if (sp.z < 0f) continue;
                anyVisible = true;
                screenMin = Vector2.Min(screenMin, new Vector2(sp.x, sp.y));
                screenMax = Vector2.Max(screenMax, new Vector2(sp.x, sp.y));
            }

            if (!anyVisible)
            {
                rectTransform.sizeDelta = Vector2.zero;
                return;
            }

            screenMin -= Vector2.one * screenPadding;
            screenMax += Vector2.one * screenPadding;

            Camera uiCam = overlayCanvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : overlayCanvas.worldCamera;
            RectTransform canvasRT = overlayCanvas.GetComponent<RectTransform>();

            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRT, screenMin, uiCam, out Vector2 localMin);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRT, screenMax, uiCam, out Vector2 localMax);

            rectTransform.anchoredPosition = (localMin + localMax) * 0.5f;
            rectTransform.sizeDelta        = localMax - localMin;
        }
    }
}
