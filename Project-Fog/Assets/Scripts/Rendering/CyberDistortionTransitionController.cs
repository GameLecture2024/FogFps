using UnityEngine;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class CyberDistortionTransitionController : MonoBehaviour
    {
        [Header("Transition")]
        [SerializeField] private CyberDistortionTransitionMode mode;
        [Range(0f, 1f)]
        [SerializeField] private float progress;
        [SerializeField] private float duration = 0.7f;
        [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Distortion")]
        [Range(0f, 0.25f)]
        [SerializeField] private float distortionStrength = 0.08f;
        [Range(0f, 0.25f)]
        [SerializeField] private float glitchStrength = 0.08f;
        [Range(-12f, 12f)]
        [SerializeField] private float swirlStrength = 5f;
        [Range(-1f, 1f)]
        [SerializeField] private float lensStrength = 0.25f;
        [Range(0f, 0.03f)]
        [SerializeField] private float chromaticOffset = 0.008f;
        [Range(1f, 120f)]
        [SerializeField] private float noiseScale = 48f;

        [Header("Color")]
        [SerializeField] private Color overlayColor = new Color(0.015f, 0.01f, 0.03f, 1f);
        [SerializeField] private Color accentColor = new Color(0f, 0.9f, 1f, 1f);
        [Range(0f, 1f)]
        [SerializeField] private float overlayStrength = 0.45f;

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

        public void GlitchOut()
        {
            mode = CyberDistortionTransitionMode.Glitch;
            PlayTo(1f);
        }

        public void LensWarpOut()
        {
            mode = CyberDistortionTransitionMode.Lens;
            PlayTo(1f);
        }

        public void SwirlOut()
        {
            mode = CyberDistortionTransitionMode.Swirl;
            PlayTo(1f);
        }

        public void RevealIn()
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
            CyberDistortionTransitionState.Progress = progress;
            CyberDistortionTransitionState.Mode = mode;
            CyberDistortionTransitionState.DistortionStrength = distortionStrength;
            CyberDistortionTransitionState.GlitchStrength = glitchStrength;
            CyberDistortionTransitionState.SwirlStrength = swirlStrength;
            CyberDistortionTransitionState.LensStrength = lensStrength;
            CyberDistortionTransitionState.ChromaticOffset = chromaticOffset;
            CyberDistortionTransitionState.NoiseScale = noiseScale;
            CyberDistortionTransitionState.OverlayColor = overlayColor;
            CyberDistortionTransitionState.AccentColor = accentColor;
            CyberDistortionTransitionState.OverlayStrength = overlayStrength;
            CyberDistortionTransitionState.ApplyGlobals();
        }
    }
}
