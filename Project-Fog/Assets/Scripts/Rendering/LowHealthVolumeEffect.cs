using StoryIsWrong.Player;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class LowHealthVolumeEffect : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerHealth playerHealth;

        [Header("Danger Threshold")]
        [Range(0.1f, 1f)]
        [SerializeField] private float dangerThreshold = 0.3f;

        [Header("Vignette")]
        [SerializeField] private Color vignetteColor = new Color(0.75f, 0f, 0f, 1f);
        [Range(0f, 1f)]
        [SerializeField] private float vignetteMaxIntensity = 0.55f;
        [Range(0f, 1f)]
        [SerializeField] private float vignettePulseAmplitude = 0.08f;
        [Range(0.5f, 4f)]
        [SerializeField] private float heartbeatFrequency = 1.2f;

        [Header("Chromatic Aberration")]
        [Range(0f, 1f)]
        [SerializeField] private float chromaticMaxIntensity = 0.6f;

        [Header("Smoothing")]
        [Range(0.5f, 10f)]
        [SerializeField] private float smoothSpeed = 4f;

        private Volume volume;
        private Vignette vignette;
        private ChromaticAberration chromaticAberration;

        private float smoothedRatio = 1f;
        private bool effectActive;

        private void Awake()
        {
            CreateVolume();

            if (playerHealth != null)
                playerHealth.OnHealthChanged += OnHealthChanged;
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
                playerHealth.OnHealthChanged -= OnHealthChanged;

            if (volume != null)
                Destroy(volume.gameObject);
        }

        private void Update()
        {
            if (!effectActive) return;

            float targetRatio = playerHealth != null ? playerHealth.HealthRatio : 1f;
            smoothedRatio = Mathf.Lerp(smoothedRatio, targetRatio, Time.deltaTime * smoothSpeed);

            float danger = Mathf.Clamp01(1f - smoothedRatio / dangerThreshold);

            float baseIntensity = danger * vignetteMaxIntensity;
            float pulse = Mathf.Sin(Time.time * heartbeatFrequency * Mathf.PI * 2f) * vignettePulseAmplitude * danger;
            vignette.intensity.Override(Mathf.Clamp01(baseIntensity + pulse));

            chromaticAberration.intensity.Override(danger * chromaticMaxIntensity);
        }

        private void OnHealthChanged(float ratio)
        {
            effectActive = ratio < dangerThreshold;

            if (!effectActive)
            {
                smoothedRatio = ratio;
                vignette.intensity.Override(0f);
                chromaticAberration.intensity.Override(0f);
            }
        }

        private void CreateVolume()
        {
            var go = new GameObject("[LowHealthVolume]") { hideFlags = HideFlags.DontSave };
            DontDestroyOnLoad(go);

            volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            volume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();

            vignette = profile.Add<Vignette>(true);
            vignette.color.Override(vignetteColor);
            vignette.intensity.Override(0f);
            vignette.smoothness.Override(0.4f);

            chromaticAberration = profile.Add<ChromaticAberration>(true);
            chromaticAberration.intensity.Override(0f);

            volume.profile = profile;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (vignette != null)
                vignette.color.Override(vignetteColor);
        }
#endif
    }
}
