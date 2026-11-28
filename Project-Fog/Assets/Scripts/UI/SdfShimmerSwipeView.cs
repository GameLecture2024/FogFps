using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.UI
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class SdfShimmerSwipeView : MonoBehaviour
    {
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");
        private static readonly int PaddingId = Shader.PropertyToID("_Padding");
        private static readonly int CornerRadiusId = Shader.PropertyToID("_CornerRadius");
        private static readonly int BorderWidthId = Shader.PropertyToID("_BorderWidth");
        private static readonly int SwipeWidthId = Shader.PropertyToID("_SwipeWidth");
        private static readonly int SwipeSoftnessId = Shader.PropertyToID("_SwipeSoftness");
        private static readonly int SwipeAngleId = Shader.PropertyToID("_SwipeAngle");
        private static readonly int SwipeSpeedId = Shader.PropertyToID("_SwipeSpeed");
        private static readonly int ShimmerIntensityId = Shader.PropertyToID("_ShimmerIntensity");
        private static readonly int GlowIntensityId = Shader.PropertyToID("_GlowIntensity");

        [SerializeField] private Image targetImage;
        [SerializeField] private Material sourceMaterial;

        [Header("Shape")]
        [Range(0f, 0.45f)]
        [SerializeField] private float padding = 0.07f;
        [Range(0f, 0.75f)]
        [SerializeField] private float cornerRadius = 0.18f;
        [Range(0.002f, 0.2f)]
        [SerializeField] private float borderWidth = 0.025f;

        [Header("Swipe")]
        [Range(0.02f, 0.6f)]
        [SerializeField] private float swipeWidth = 0.16f;
        [Range(0.001f, 0.4f)]
        [SerializeField] private float swipeSoftness = 0.11f;
        [Range(-180f, 180f)]
        [SerializeField] private float swipeAngle = 28f;
        [Range(-4f, 4f)]
        [SerializeField] private float swipeSpeed = 0.75f;
        [Range(0f, 4f)]
        [SerializeField] private float shimmerIntensity = 2.2f;
        [Range(0f, 4f)]
        [SerializeField] private float glowIntensity = 0.9f;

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

        public void SetStyle(float newCornerRadius, float newSwipeWidth, float newSwipeAngle, float newSwipeSpeed, float newShimmerIntensity)
        {
            cornerRadius = Mathf.Clamp(newCornerRadius, 0f, 0.75f);
            swipeWidth = Mathf.Clamp(newSwipeWidth, 0.02f, 0.6f);
            swipeAngle = Mathf.Clamp(newSwipeAngle, -180f, 180f);
            swipeSpeed = Mathf.Clamp(newSwipeSpeed, -4f, 4f);
            shimmerIntensity = Mathf.Clamp(newShimmerIntensity, 0f, 4f);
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
            material.SetFloat(SwipeWidthId, swipeWidth);
            material.SetFloat(SwipeSoftnessId, swipeSoftness);
            material.SetFloat(SwipeAngleId, swipeAngle);
            material.SetFloat(SwipeSpeedId, swipeSpeed);
            material.SetFloat(ShimmerIntensityId, shimmerIntensity);
            material.SetFloat(GlowIntensityId, glowIntensity);
        }

        private Vector2 GetRectSize()
        {
            RectTransform rectTransform = transform as RectTransform;
            return rectTransform != null ? rectTransform.rect.size : Vector2.one;
        }
    }
}
