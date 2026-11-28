using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class StealthDetectiveController : MonoBehaviour
    {
        [Header("Detectable Objects")]
        [SerializeField] private List<DetectableObject> detectableObjects = new List<DetectableObject>();

        [Header("Color Adjustments")]
        [SerializeField] private float targetSaturation = -95f;
        [SerializeField] private float targetContrast   = 18f;

        [Header("Split Toning")]
        [SerializeField] private Color shadowTint    = new Color(0.05f, 0.10f, 0.38f, 1f);
        [SerializeField] private Color highlightTint = new Color(0.22f, 0.28f, 0.42f, 1f);
        [Range(-100f, 100f)]
        [SerializeField] private float splitBalance  = -25f;

        [Header("Transition")]
        [SerializeField] private float transitionDuration = 0.45f;

        [Header("Glow Overlay")]
        [SerializeField] private Material sdfGlowMaterial;
        [SerializeField] private Camera   worldCamera;

        private static readonly Color NeutralGrey = new Color(0.5f, 0.5f, 0.5f, 1f);

        private Volume volume;
        private ColorAdjustments colorAdjustments;
        private SplitToning splitToning;
        private Coroutine transitionRoutine;

        private Canvas overlayCanvas;
        private readonly List<DetectiveGlowOverlay> glowOverlays = new List<DetectiveGlowOverlay>();

        private float currentBlend;
        public bool IsActive { get; private set; }

        private void Awake()
        {
            CreateVolume();
            CreateOverlays();
        }

        private void OnDestroy()
        {
            foreach (var obj in detectableObjects) obj?.Unhighlight();
            if (overlayCanvas != null) Destroy(overlayCanvas.gameObject);
            if (volume != null) Destroy(volume.gameObject);
        }

        public void Toggle()
        {
            if (IsActive) Deactivate();
            else          Activate();
        }

        public void Activate()
        {
            if (IsActive) return;
            IsActive = true;
            foreach (var obj in detectableObjects) obj?.Highlight();
            foreach (var overlay in glowOverlays)  overlay?.Show();
            BeginTransition(1f);
        }

        public void Deactivate()
        {
            if (!IsActive) return;
            IsActive = false;
            foreach (var obj in detectableObjects) obj?.Unhighlight();
            foreach (var overlay in glowOverlays)  overlay?.Hide();
            BeginTransition(0f);
        }

        private void BeginTransition(float target)
        {
            if (transitionRoutine != null) StopCoroutine(transitionRoutine);
            transitionRoutine = StartCoroutine(TransitionRoutine(target));
        }

        private IEnumerator TransitionRoutine(float target)
        {
            float start   = currentBlend;
            float elapsed = 0f;

            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / transitionDuration));
                currentBlend = Mathf.Lerp(start, target, t);
                ApplyBlend(currentBlend);
                yield return null;
            }

            currentBlend = target;
            ApplyBlend(currentBlend);
            transitionRoutine = null;
        }

        private void ApplyBlend(float blend)
        {
            colorAdjustments.saturation.Override(targetSaturation * blend);
            colorAdjustments.contrast.Override(targetContrast * blend);
            splitToning.shadows.Override(Color.Lerp(NeutralGrey, shadowTint, blend));
            splitToning.highlights.Override(Color.Lerp(NeutralGrey, highlightTint, blend));
            splitToning.balance.Override(splitBalance * blend);
        }

        private void CreateVolume()
        {
            var go = new GameObject("[StealthDetectiveVolume]") { hideFlags = HideFlags.DontSave };
            DontDestroyOnLoad(go);

            volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 15f;
            volume.weight   = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();

            colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.saturation.Override(0f);
            colorAdjustments.contrast.Override(0f);

            splitToning = profile.Add<SplitToning>(true);
            splitToning.shadows.Override(NeutralGrey);
            splitToning.highlights.Override(NeutralGrey);
            splitToning.balance.Override(0f);

            volume.profile = profile;
        }

        private void CreateOverlays()
        {
            if (sdfGlowMaterial == null) return;

            Camera cam = worldCamera != null ? worldCamera : Camera.main;

            var canvasGo = new GameObject("[DetectiveGlowCanvas]") { hideFlags = HideFlags.DontSave };
            DontDestroyOnLoad(canvasGo);

            overlayCanvas = canvasGo.AddComponent<Canvas>();
            overlayCanvas.renderMode   = RenderMode.ScreenSpaceOverlay;
            overlayCanvas.sortingOrder = 100;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode        = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode    = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            foreach (DetectableObject detectable in detectableObjects)
            {
                if (detectable == null) continue;

                Renderer rend = detectable.TargetRenderer;
                if (rend == null) rend = detectable.GetComponent<Renderer>();
                if (rend == null) continue;

                var overlayGo = new GameObject($"[GlowOverlay_{detectable.name}]",
                    typeof(RectTransform));
                overlayGo.transform.SetParent(canvasGo.transform, false);

                DetectiveGlowOverlay overlay = overlayGo.AddComponent<DetectiveGlowOverlay>();
                overlay.Initialize(rend, cam, overlayCanvas, sdfGlowMaterial);

                glowOverlays.Add(overlay);
                overlayGo.SetActive(false);
            }
        }
    }
}
