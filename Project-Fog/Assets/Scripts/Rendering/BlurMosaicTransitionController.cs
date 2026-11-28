using UnityEngine;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class BlurMosaicTransitionController : MonoBehaviour
    {
        [Header("Transition")]
        [Range(0f, 1f)]
        [SerializeField] private float progress;
        [SerializeField] private float duration = 0.8f;
        [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Look")]
        [Range(0f, 24f)]
        [SerializeField] private float maxBlurRadius = 10f;
        [Range(1f, 96f)]
        [SerializeField] private float maxMosaicSize = 36f;
        [Range(0f, 1f)]
        [SerializeField] private float vignetteStrength = 0.35f;
        [SerializeField] private Color overlayColor = new Color(0.02f, 0.015f, 0.035f, 1f);
        [Range(0f, 1f)]
        [SerializeField] private float overlayStrength = 0.35f;

        private float startProgress;
        private float targetProgress;
        private float elapsed;
        private bool isPlaying;

        private void OnEnable()
        {
            PushState();
        }

        private void OnDisable()
        {
            progress = 0f;
            PushState();
        }

        private void Update()
        {
            if (isPlaying)
            {
                elapsed += Time.deltaTime;
                float t = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;
                float eased = curve != null ? curve.Evaluate(t) : t;
                progress = Mathf.Lerp(startProgress, targetProgress, eased);

                if (t >= 1f)
                {
                    progress = targetProgress;
                    isPlaying = false;
                }
            }

            PushState();
        }

        private void OnValidate()
        {
            progress = Mathf.Clamp01(progress);
            duration = Mathf.Max(0.01f, duration);
            PushState();
        }

        public void BlurOut()
        {
            PlayTo(1f);
        }

        public void BlurIn()
        {
            PlayTo(0f);
        }

        public void Toggle()
        {
            PlayTo(progress > 0.5f ? 0f : 1f);
        }

        public void Clear()
        {
            progress = 0f;
            isPlaying = false;
            PushState();
        }

        public void Cover()
        {
            progress = 1f;
            isPlaying = false;
            PushState();
        }

        private void PlayTo(float target)
        {
            startProgress = progress;
            targetProgress = Mathf.Clamp01(target);
            elapsed = 0f;
            isPlaying = true;
        }

        private void PushState()
        {
            BlurMosaicTransitionState.Progress = progress;
            BlurMosaicTransitionState.MaxBlurRadius = maxBlurRadius;
            BlurMosaicTransitionState.MaxMosaicSize = maxMosaicSize;
            BlurMosaicTransitionState.VignetteStrength = vignetteStrength;
            BlurMosaicTransitionState.OverlayColor = overlayColor;
            BlurMosaicTransitionState.OverlayStrength = overlayStrength;
            BlurMosaicTransitionState.ApplyGlobals();
        }
    }
}
