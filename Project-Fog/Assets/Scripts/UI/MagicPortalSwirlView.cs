using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.UI
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class MagicPortalSwirlView : MonoBehaviour
    {
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");
        private static readonly int RadiusId = Shader.PropertyToID("_Radius");
        private static readonly int SwirlStrengthId = Shader.PropertyToID("_SwirlStrength");
        private static readonly int DistortionStrengthId = Shader.PropertyToID("_DistortionStrength");
        private static readonly int EnergyIntensityId = Shader.PropertyToID("_EnergyIntensity");
        private static readonly int RuneIntensityId = Shader.PropertyToID("_RuneIntensity");

        [SerializeField] private Image targetImage;
        [SerializeField] private Material sourceMaterial;

        [Header("Portal")]
        [Range(0.1f, 1.5f)]
        [SerializeField] private float radius = 0.88f;
        [Range(-8f, 8f)]
        [SerializeField] private float swirlStrength = 2.8f;
        [Range(0f, 1f)]
        [SerializeField] private float distortionStrength = 0.18f;
        [Range(0f, 4f)]
        [SerializeField] private float energyIntensity = 1.6f;
        [Range(0f, 4f)]
        [SerializeField] private float runeIntensity = 1.5f;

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

        public void SetStyle(float newRadius, float newSwirlStrength, float newDistortionStrength, float newEnergyIntensity, float newRuneIntensity)
        {
            radius = Mathf.Clamp(newRadius, 0.1f, 1.5f);
            swirlStrength = Mathf.Clamp(newSwirlStrength, -8f, 8f);
            distortionStrength = Mathf.Clamp01(newDistortionStrength);
            energyIntensity = Mathf.Clamp(newEnergyIntensity, 0f, 4f);
            runeIntensity = Mathf.Clamp(newRuneIntensity, 0f, 4f);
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
            material.SetFloat(RadiusId, radius);
            material.SetFloat(SwirlStrengthId, swirlStrength);
            material.SetFloat(DistortionStrengthId, distortionStrength);
            material.SetFloat(EnergyIntensityId, energyIntensity);
            material.SetFloat(RuneIntensityId, runeIntensity);
        }

        private Vector2 GetRectSize()
        {
            RectTransform rectTransform = transform as RectTransform;
            return rectTransform != null ? rectTransform.rect.size : Vector2.one;
        }
    }
}
