using System.Collections;
using UnityEngine;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class CameraShakeEffect : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Camera targetCamera;

        [Header("Shake")]
        [SerializeField] private float magnitude = 0.25f;
        [SerializeField] private float frequency = 22f;
        [SerializeField] private float duration = 0.35f;
        [SerializeField] private AnimationCurve falloffCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

        private Coroutine activeRoutine;

        public void Shake() => Shake(1f);

        public void Shake(float strengthMultiplier)
        {
            if (targetCamera == null) return;
            if (activeRoutine != null)
                StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(ShakeCoroutine(Mathf.Clamp01(strengthMultiplier)));
        }

        private IEnumerator ShakeCoroutine(float strength)
        {
            Vector3 originalPosition = targetCamera.transform.localPosition;
            float elapsed = 0f;
            float seed = Random.value * 100f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float falloff = falloffCurve != null
                    ? falloffCurve.Evaluate(1f - Mathf.Clamp01(elapsed / duration))
                    : 1f - Mathf.Clamp01(elapsed / duration);
                float currentMag = magnitude * strength * falloff;

                float x = (Mathf.PerlinNoise(seed + elapsed * frequency, 0f) - 0.5f) * 2f * currentMag;
                float y = (Mathf.PerlinNoise(0f, seed + elapsed * frequency) - 0.5f) * 2f * currentMag;

                targetCamera.transform.localPosition = originalPosition + new Vector3(x, y, 0f);
                yield return null;
            }

            targetCamera.transform.localPosition = originalPosition;
            activeRoutine = null;
        }
    }
}
