using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.UI
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class SdfGlassBlurView : MonoBehaviour
    {
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");
        private static readonly int PaddingId = Shader.PropertyToID("_Padding");
        private static readonly int CornerRadiusId = Shader.PropertyToID("_CornerRadius");
        private static readonly int BlurRadiusId = Shader.PropertyToID("_BlurRadius");
        private static readonly int FrostAmountId = Shader.PropertyToID("_FrostAmount");
        private static readonly int BrightnessId = Shader.PropertyToID("_Brightness");
        private static readonly int SaturationId = Shader.PropertyToID("_Saturation");

        [SerializeField] private Image targetImage;
        [SerializeField] private Material sourceMaterial;

        [Header("Shape")]
        [Range(0f, 0.45f)]
        [SerializeField] private float padding = 0.05f;
        [Range(0f, 0.75f)]
        [SerializeField] private float cornerRadius = 0.18f;

        [Header("Glass")]
        [Range(0f, 24f)]
        [SerializeField] private float blurRadius = 8f;
        [Range(0f, 1f)]
        [SerializeField] private float frostAmount = 0.28f;
        [Range(0f, 2f)]
        [SerializeField] private float brightness = 1.08f;
        [Range(0f, 2f)]
        [SerializeField] private float saturation = 0.85f;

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

        public void SetStyle(float newCornerRadius, float newBlurRadius, float newFrostAmount, float newBrightness, float newSaturation)
        {
            cornerRadius = Mathf.Clamp(newCornerRadius, 0f, 0.75f);
            blurRadius = Mathf.Clamp(newBlurRadius, 0f, 24f);
            frostAmount = Mathf.Clamp01(newFrostAmount);
            brightness = Mathf.Clamp(newBrightness, 0f, 2f);
            saturation = Mathf.Clamp(newSaturation, 0f, 2f);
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
            material.SetFloat(BlurRadiusId, blurRadius);
            material.SetFloat(FrostAmountId, frostAmount);
            material.SetFloat(BrightnessId, brightness);
            material.SetFloat(SaturationId, saturation);
        }

        private Vector2 GetRectSize()
        {
            RectTransform rectTransform = transform as RectTransform;
            return rectTransform != null ? rectTransform.rect.size : Vector2.one;
        }
    }
}
