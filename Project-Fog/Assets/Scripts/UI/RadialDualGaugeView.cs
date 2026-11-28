using UnityEngine;
using UnityEngine.UI;

namespace StoryIsWrong.UI
{
    [DisallowMultipleComponent]
    public sealed class RadialDualGaugeView : MonoBehaviour
    {
        private static readonly int HpFillId = Shader.PropertyToID("_HpFill");
        private static readonly int HpTrailFillId = Shader.PropertyToID("_HpTrailFill");
        private static readonly int MpFillId = Shader.PropertyToID("_MpFill");
        private static readonly int MpTrailFillId = Shader.PropertyToID("_MpTrailFill");
        private static readonly int HpColorId = Shader.PropertyToID("_HpColor");
        private static readonly int HpTrailColorId = Shader.PropertyToID("_HpTrailColor");
        private static readonly int MpColorId = Shader.PropertyToID("_MpColor");
        private static readonly int MpTrailColorId = Shader.PropertyToID("_MpTrailColor");
        private static readonly int BackColorId = Shader.PropertyToID("_BackColor");
        private static readonly int RingThicknessId = Shader.PropertyToID("_RingThickness");
        private static readonly int RingGapId = Shader.PropertyToID("_RingGap");
        private static readonly int GlowIntensityId = Shader.PropertyToID("_GlowIntensity");
        private static readonly int StartAngleId = Shader.PropertyToID("_StartAngle");

        [Header("Target")]
        [SerializeField] private Image targetImage;
        [SerializeField] private Material sourceMaterial;

        [Header("Values")]
        [Range(0f, 1f)]
        [SerializeField] private float hpFill = 1f;
        [Range(0f, 1f)]
        [SerializeField] private float hpTrailFill = 1f;
        [Range(0f, 1f)]
        [SerializeField] private float mpFill = 1f;
        [Range(0f, 1f)]
        [SerializeField] private float mpTrailFill = 1f;

        [Header("Style")]
        [SerializeField] private Color hpColor = new Color(0.95f, 0.12f, 0.12f, 1f);
        [SerializeField] private Color hpTrailColor = new Color(1f, 0.78f, 0.18f, 0.72f);
        [SerializeField] private Color mpColor = new Color(0.2f, 0.55f, 1f, 1f);
        [SerializeField] private Color mpTrailColor = new Color(0.65f, 0.9f, 1f, 0.65f);
        [SerializeField] private Color backColor = new Color(0.05f, 0.06f, 0.08f, 0.72f);
        [Range(0.01f, 0.25f)]
        [SerializeField] private float ringThickness = 0.08f;
        [Range(0f, 0.25f)]
        [SerializeField] private float ringGap = 0.035f;
        [Range(0f, 2f)]
        [SerializeField] private float glowIntensity = 0.15f;
        [Range(-360f, 360f)]
        [SerializeField] private float startAngle = 90f;

        private Material runtimeMaterial;

        public float HpFill => hpFill;
        public float HpTrailFill => hpTrailFill;
        public float MpFill => mpFill;
        public float MpTrailFill => mpTrailFill;
        public Material RuntimeMaterial => runtimeMaterial != null ? runtimeMaterial : sourceMaterial;

        private void Reset()
        {
            targetImage = GetComponent<Image>();
        }

        private void Awake()
        {
            EnsureRuntimeMaterial();
            ApplyProperties();
        }

        private void OnEnable()
        {
            EnsureRuntimeMaterial();
            ApplyProperties();
        }

        private void OnValidate()
        {
            hpFill = Mathf.Clamp01(hpFill);
            hpTrailFill = Mathf.Clamp01(hpTrailFill);
            mpFill = Mathf.Clamp01(mpFill);
            mpTrailFill = Mathf.Clamp01(mpTrailFill);

            if (Application.isPlaying)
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

        public void SetValues(float hp, float hpTrail, float mp, float mpTrail)
        {
            hpFill = Mathf.Clamp01(hp);
            hpTrailFill = Mathf.Clamp01(hpTrail);
            mpFill = Mathf.Clamp01(mp);
            mpTrailFill = Mathf.Clamp01(mpTrail);
            EnsureRuntimeMaterial();
            ApplyProperties();
        }

        public void SetStyle(float thickness, float gap, float glow, float angle)
        {
            ringThickness = Mathf.Clamp(thickness, 0.01f, 0.25f);
            ringGap = Mathf.Clamp(gap, 0f, 0.25f);
            glowIntensity = Mathf.Clamp(glow, 0f, 2f);
            startAngle = angle;
            EnsureRuntimeMaterial();
            ApplyProperties();
        }

        public void Configure(Image image, Material material)
        {
            targetImage = image;
            sourceMaterial = material;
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
            Material material = RuntimeMaterial;
            if (material == null)
            {
                return;
            }

            material.SetFloat(HpFillId, hpFill);
            material.SetFloat(HpTrailFillId, hpTrailFill);
            material.SetFloat(MpFillId, mpFill);
            material.SetFloat(MpTrailFillId, mpTrailFill);
            material.SetColor(HpColorId, hpColor);
            material.SetColor(HpTrailColorId, hpTrailColor);
            material.SetColor(MpColorId, mpColor);
            material.SetColor(MpTrailColorId, mpTrailColor);
            material.SetColor(BackColorId, backColor);
            material.SetFloat(RingThicknessId, ringThickness);
            material.SetFloat(RingGapId, ringGap);
            material.SetFloat(GlowIntensityId, glowIntensity);
            material.SetFloat(StartAngleId, startAngle);
        }
    }
}
