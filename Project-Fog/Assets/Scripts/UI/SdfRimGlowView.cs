using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.UI
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class SdfRimGlowView : MonoBehaviour
    {
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");
        private static readonly int PaddingId = Shader.PropertyToID("_Padding");
        private static readonly int CornerRadiusId = Shader.PropertyToID("_CornerRadius");
        private static readonly int RimWidthId = Shader.PropertyToID("_RimWidth");
        private static readonly int RimPowerId = Shader.PropertyToID("_RimPower");
        private static readonly int GlowWidthId = Shader.PropertyToID("_GlowWidth");
        private static readonly int GlowIntensityId = Shader.PropertyToID("_GlowIntensity");
        private static readonly int LightAngleId = Shader.PropertyToID("_LightAngle");
        private static readonly int SpecularSizeId = Shader.PropertyToID("_SpecularSize");
        private static readonly int PulseSpeedId = Shader.PropertyToID("_PulseSpeed");
        private static readonly int PulseAmountId = Shader.PropertyToID("_PulseAmount");

        [SerializeField] private Image targetImage;
        [SerializeField] private Material sourceMaterial;

        [Header("Shape")]
        [Range(0f, 0.45f)]
        [SerializeField] private float padding = 0.07f;
        [Range(0f, 0.75f)]
        [SerializeField] private float cornerRadius = 0.18f;

        [Header("Rim")]
        [Range(0.005f, 0.35f)]
        [SerializeField] private float rimWidth = 0.12f;
        [Range(0.25f, 8f)]
        [SerializeField] private float rimPower = 2.2f;
        [Range(-180f, 180f)]
        [SerializeField] private float lightAngle = 45f;
        [Range(0.02f, 0.8f)]
        [SerializeField] private float specularSize = 0.18f;

        [Header("Glow")]
        [Range(0.01f, 0.65f)]
        [SerializeField] private float glowWidth = 0.2f;
        [Range(0f, 4f)]
        [SerializeField] private float glowIntensity = 1.4f;
        [Range(0f, 4f)]
        [SerializeField] private float pulseSpeed = 0.8f;
        [Range(0f, 1f)]
        [SerializeField] private float pulseAmount = 0.25f;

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

        public void SetStyle(float newCornerRadius, float newRimWidth, float newRimPower, float newGlowWidth, float newGlowIntensity, float newLightAngle)
        {
            cornerRadius = Mathf.Clamp(newCornerRadius, 0f, 0.75f);
            rimWidth = Mathf.Clamp(newRimWidth, 0.005f, 0.35f);
            rimPower = Mathf.Clamp(newRimPower, 0.25f, 8f);
            glowWidth = Mathf.Clamp(newGlowWidth, 0.01f, 0.65f);
            glowIntensity = Mathf.Clamp(newGlowIntensity, 0f, 4f);
            lightAngle = Mathf.Clamp(newLightAngle, -180f, 180f);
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
            material.SetFloat(RimWidthId, rimWidth);
            material.SetFloat(RimPowerId, rimPower);
            material.SetFloat(GlowWidthId, glowWidth);
            material.SetFloat(GlowIntensityId, glowIntensity);
            material.SetFloat(LightAngleId, lightAngle);
            material.SetFloat(SpecularSizeId, specularSize);
            material.SetFloat(PulseSpeedId, pulseSpeed);
            material.SetFloat(PulseAmountId, pulseAmount);
        }

        private Vector2 GetRectSize()
        {
            RectTransform rectTransform = transform as RectTransform;
            return rectTransform != null ? rectTransform.rect.size : Vector2.one;
        }
    }
}
