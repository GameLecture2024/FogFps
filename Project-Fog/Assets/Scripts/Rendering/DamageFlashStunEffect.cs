using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class DamageFlashStunEffect : MonoBehaviour
    {
        [Header("Flash (Color Adjustments)")]
        [SerializeField] private float flashExposure = 3.5f;
        [SerializeField] private float flashDuration = 0.1f;

        [Header("Stun (Motion Blur)")]
        [Range(0f, 1f)]
        [SerializeField] private float stunBlurIntensity = 0.85f;
        [SerializeField] private float stunDuration = 0.9f;
        [SerializeField] private AnimationCurve recoveryCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        [Header("Camera Shake")]
        [SerializeField] private CameraShakeEffect cameraShake;

        private Volume volume;
        private ColorAdjustments colorAdjustments;
        private MotionBlur motionBlur;
        private Coroutine activeRoutine;

        private void Awake() => CreateVolume();

        private void OnDestroy()
        {
            if (volume != null)
                Destroy(volume.gameObject);
        }

        public void Trigger() => Trigger(1f);

        public void Trigger(float strengthMultiplier)
        {
            float strength = Mathf.Clamp01(strengthMultiplier);
            if (activeRoutine != null)
                StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(PlayEffect(strength));
            cameraShake?.Shake(strength);
        }

        private IEnumerator PlayEffect(float strength)
        {
            float targetExposure = flashExposure * strength;
            float targetBlur     = stunBlurIntensity * strength;
            float totalDuration  = Mathf.Max(flashDuration, stunDuration);

            colorAdjustments.postExposure.Override(targetExposure);
            motionBlur.intensity.Override(targetBlur);

            float elapsed = 0f;
            while (elapsed < totalDuration)
            {
                elapsed += Time.deltaTime;

                // Flash: linear fade over flashDuration
                float flashT = 1f - Mathf.Clamp01(elapsed / flashDuration);
                colorAdjustments.postExposure.Override(flashT * targetExposure);

                // Stun: curve-based fade over stunDuration
                float stunT = recoveryCurve != null
                    ? recoveryCurve.Evaluate(Mathf.Clamp01(elapsed / stunDuration))
                    : 1f - Mathf.Clamp01(elapsed / stunDuration);
                motionBlur.intensity.Override(stunT * targetBlur);

                yield return null;
            }

            colorAdjustments.postExposure.Override(0f);
            motionBlur.intensity.Override(0f);
            activeRoutine = null;
        }

        private void CreateVolume()
        {
            var go = new GameObject("[DamageFlashStunVolume]") { hideFlags = HideFlags.DontSave };
            DontDestroyOnLoad(go);

            volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20f;
            volume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();

            colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.postExposure.Override(0f);

            motionBlur = profile.Add<MotionBlur>(true);
            motionBlur.mode.Override(MotionBlurMode.CameraAndObjects);
            motionBlur.quality.Override(MotionBlurQuality.High);
            motionBlur.intensity.Override(0f);

            volume.profile = profile;
        }
    }
}
