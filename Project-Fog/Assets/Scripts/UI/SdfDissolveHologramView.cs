using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.UI
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class SdfDissolveHologramView : MonoBehaviour
    {
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");
        private static readonly int DissolveId = Shader.PropertyToID("_Dissolve");
        private static readonly int GlitchIntensityId = Shader.PropertyToID("_GlitchIntensity");
        private static readonly int PaddingId = Shader.PropertyToID("_Padding");
        private static readonly int CornerRadiusId = Shader.PropertyToID("_CornerRadius");

        [SerializeField] private Image targetImage;
        [SerializeField] private Material sourceMaterial;

        [Header("Shape")]
        [Range(0f, 0.45f)]
        [SerializeField] private float padding = 0.06f;
        [Range(0f, 0.75f)]
        [SerializeField] private float cornerRadius = 0.16f;

        [Header("Transition")]
        [Range(0f, 1f)]
        [SerializeField] private float dissolve;
        [Range(0f, 1f)]
        [SerializeField] private float glitchIntensity;
        [SerializeField] private float openDuration = 0.7f;
        [SerializeField] private float closeDuration = 0.55f;
        [SerializeField] private AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Material runtimeMaterial;
        private Vector2 lastSize;
        private float transitionStart;
        private float transitionTarget;
        private float transitionTime;
        private float transitionDuration;
        private bool isTransitioning;

        private void Reset()
        {
            targetImage = GetComponent<Image>();
        }

        private void OnEnable()
        {
            EnsureRuntimeMaterial();
            ApplyProperties();
        }

        private void Update()
        {
            Vector2 size = GetRectSize();
            if (size != lastSize)
            {
                lastSize = size;
                ApplyProperties();
            }

            if (!Application.isPlaying || !isTransitioning)
            {
                return;
            }

            transitionTime += Time.deltaTime;
            float t = transitionDuration > 0f ? Mathf.Clamp01(transitionTime / transitionDuration) : 1f;
            float eased = transitionCurve != null ? transitionCurve.Evaluate(t) : t;
            dissolve = Mathf.Lerp(transitionStart, transitionTarget, eased);

            float pulse = Mathf.Sin(t * Mathf.PI);
            glitchIntensity = Mathf.Clamp01(pulse * 0.9f + dissolve * 0.15f);

            if (t >= 1f)
            {
                dissolve = transitionTarget;
                glitchIntensity = 0f;
                isTransitioning = false;
            }

            ApplyProperties();
        }

        private void OnValidate()
        {
            if (isActiveAndEnabled)
            {
                EnsureRuntimeMaterial();
                ApplyProperties();
            }
        }

        private void OnDestroy()
        {
            if (runtimeMaterial == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(runtimeMaterial);
            }
            else
            {
                DestroyImmediate(runtimeMaterial);
            }
        }

        public void Configure(Image image, Material material)
        {
            targetImage = image;
            sourceMaterial = material;
            EnsureRuntimeMaterial();
            ApplyProperties();
        }

        public void Open()
        {
            BeginTransition(0f, openDuration);
        }

        public void Close()
        {
            BeginTransition(1f, closeDuration);
        }

        public void Toggle()
        {
            BeginTransition(dissolve > 0.5f ? 0f : 1f, dissolve > 0.5f ? openDuration : closeDuration);
        }

        public void SetDissolve(float value)
        {
            dissolve = Mathf.Clamp01(value);
            glitchIntensity = 0f;
            isTransitioning = false;
            ApplyProperties();
        }

        private void BeginTransition(float target, float duration)
        {
            transitionStart = dissolve;
            transitionTarget = Mathf.Clamp01(target);
            transitionDuration = Mathf.Max(0.01f, duration);
            transitionTime = 0f;
            isTransitioning = true;
        }

        private void EnsureRuntimeMaterial()
        {
            if (targetImage == null)
            {
                targetImage = GetComponent<Image>();
            }

            if (targetImage == null || runtimeMaterial != null)
            {
                return;
            }

            Material baseMaterial = sourceMaterial != null ? sourceMaterial : targetImage.material;
            if (baseMaterial == null)
            {
                return;
            }

            runtimeMaterial = new Material(baseMaterial)
            {
                name = $"{baseMaterial.name} (Runtime)"
            };
            targetImage.material = runtimeMaterial;
        }

        private void ApplyProperties()
        {
            Material material = runtimeMaterial != null ? runtimeMaterial : sourceMaterial;
            if (material == null)
            {
                return;
            }

            Vector2 size = GetRectSize();
            float aspect = size.y > 0f ? size.x / size.y : 1f;
            material.SetFloat(AspectId, Mathf.Max(aspect, 0.001f));
            material.SetFloat(PaddingId, padding);
            material.SetFloat(CornerRadiusId, cornerRadius);
            material.SetFloat(DissolveId, dissolve);
            material.SetFloat(GlitchIntensityId, glitchIntensity);
        }

        private Vector2 GetRectSize()
        {
            RectTransform rectTransform = transform as RectTransform;
            return rectTransform != null ? rectTransform.rect.size : Vector2.one;
        }
    }
}
