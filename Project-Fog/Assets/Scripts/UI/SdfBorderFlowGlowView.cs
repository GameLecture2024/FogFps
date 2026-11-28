using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.UI
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class SdfBorderFlowGlowView : MonoBehaviour
    {
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");
        private static readonly int PaddingId = Shader.PropertyToID("_Padding");
        private static readonly int CornerRadiusId = Shader.PropertyToID("_CornerRadius");
        private static readonly int BorderWidthId = Shader.PropertyToID("_BorderWidth");
        private static readonly int GlowIntensityId = Shader.PropertyToID("_GlowIntensity");
        private static readonly int FlowSpeedId = Shader.PropertyToID("_FlowSpeed");
        private static readonly int FlowBandSizeId = Shader.PropertyToID("_FlowBandSize");

        [SerializeField] private Image targetImage;
        [SerializeField] private Material sourceMaterial;

        [Header("Shape")]
        [Range(0f, 0.45f)]
        [SerializeField] private float padding = 0.06f;
        [Range(0f, 0.75f)]
        [SerializeField] private float cornerRadius = 0.18f;
        [Range(0.002f, 0.25f)]
        [SerializeField] private float borderWidth = 0.035f;

        [Header("Flow")]
        [Range(0f, 4f)]
        [SerializeField] private float glowIntensity = 1.75f;
        [Range(-4f, 4f)]
        [SerializeField] private float flowSpeed = 0.45f;
        [Range(0.02f, 0.6f)]
        [SerializeField] private float flowBandSize = 0.22f;

        private Material runtimeMaterial;
        private Vector2 lastSize;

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

        public void SetStyle(float newPadding, float newCornerRadius, float newBorderWidth, float newGlowIntensity, float newFlowSpeed, float newFlowBandSize)
        {
            padding = Mathf.Clamp(newPadding, 0f, 0.45f);
            cornerRadius = Mathf.Clamp(newCornerRadius, 0f, 0.75f);
            borderWidth = Mathf.Clamp(newBorderWidth, 0.002f, 0.25f);
            glowIntensity = Mathf.Clamp(newGlowIntensity, 0f, 4f);
            flowSpeed = Mathf.Clamp(newFlowSpeed, -4f, 4f);
            flowBandSize = Mathf.Clamp(newFlowBandSize, 0.02f, 0.6f);
            ApplyProperties();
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
            material.SetFloat(BorderWidthId, borderWidth);
            material.SetFloat(GlowIntensityId, glowIntensity);
            material.SetFloat(FlowSpeedId, flowSpeed);
            material.SetFloat(FlowBandSizeId, flowBandSize);
        }

        private Vector2 GetRectSize()
        {
            RectTransform rectTransform = transform as RectTransform;
            return rectTransform != null ? rectTransform.rect.size : Vector2.one;
        }
    }
}
