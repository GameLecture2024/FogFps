using UnityEngine;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class WipeDissolveTransitionController : MonoBehaviour
    {
        [Header("Transition")]
        [SerializeField] private WipeDissolveTransitionMode mode = WipeDissolveTransitionMode.WipeAndDissolve;
        [Range(0f, 1f)]
        [SerializeField] private float progress;
        [SerializeField] private Vector2 direction = Vector2.right;
        [SerializeField] private float duration = 0.85f;
        [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Look")]
        [Range(0.001f, 0.5f)]
        [SerializeField] private float softness = 0.08f;
        [Range(1f, 120f)]
        [SerializeField] private float noiseScale = 38f;
        [Range(0f, 1f)]
        [SerializeField] private float noiseStrength = 0.28f;
        [Range(0.001f, 0.35f)]
        [SerializeField] private float edgeWidth = 0.08f;
        [Range(0f, 0.08f)]
        [SerializeField] private float distortion = 0.018f;
        [Range(0f, 1f)]
        [SerializeField] private float pixelNoise = 0.18f;
        [SerializeField] private Color overlayColor = new Color(0.015f, 0.01f, 0.025f, 1f);
        [SerializeField] private Color edgeColor = new Color(0.45f, 0.95f, 1f, 1f);

        private float startProgress;
        private float targetProgress;
        private float elapsed;
        private bool isPlaying;

        private void OnEnable()
        {
            PushState(false);
        }

        private void OnDisable()
        {
            WipeDissolveTransitionState.Enabled = false;
            WipeDissolveTransitionState.Progress = 0f;
            WipeDissolveTransitionState.ApplyGlobals();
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

            PushState(isPlaying || progress > 0.0001f);
        }

        private void OnValidate()
        {
            progress = Mathf.Clamp01(progress);
            duration = Mathf.Max(0.01f, duration);
            PushState(Application.isPlaying && (isPlaying || progress > 0.0001f));
        }

        public void WipeOut()
        {
            mode = WipeDissolveTransitionMode.Wipe;
            PlayTo(1f);
        }

        public void WipeIn()
        {
            mode = WipeDissolveTransitionMode.Wipe;
            PlayTo(0f);
        }

        public void DissolveOut()
        {
            mode = WipeDissolveTransitionMode.Dissolve;
            PlayTo(1f);
        }

        public void DissolveIn()
        {
            mode = WipeDissolveTransitionMode.Dissolve;
            PlayTo(0f);
        }

        public void CombinedOut()
        {
            mode = WipeDissolveTransitionMode.WipeAndDissolve;
            PlayTo(1f);
        }

        public void CombinedIn()
        {
            mode = WipeDissolveTransitionMode.WipeAndDissolve;
            PlayTo(0f);
        }

        public void Clear()
        {
            progress = 0f;
            isPlaying = false;
            PushState(false);
        }

        public void Cover()
        {
            progress = 1f;
            isPlaying = false;
            PushState(true);
        }

        private void PlayTo(float target)
        {
            startProgress = progress;
            targetProgress = Mathf.Clamp01(target);
            elapsed = 0f;
            isPlaying = true;
            PushState(true);
        }

        private void PushState(bool enabled)
        {
            WipeDissolveTransitionState.Enabled = enabled;
            WipeDissolveTransitionState.Progress = Mathf.Clamp01(progress);
            WipeDissolveTransitionState.Mode = mode;
            WipeDissolveTransitionState.Direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            WipeDissolveTransitionState.Softness = softness;
            WipeDissolveTransitionState.NoiseScale = noiseScale;
            WipeDissolveTransitionState.NoiseStrength = noiseStrength;
            WipeDissolveTransitionState.EdgeWidth = edgeWidth;
            WipeDissolveTransitionState.Distortion = distortion;
            WipeDissolveTransitionState.PixelNoise = pixelNoise;
            WipeDissolveTransitionState.OverlayColor = overlayColor;
            WipeDissolveTransitionState.EdgeColor = edgeColor;
            WipeDissolveTransitionState.ApplyGlobals();
        }
    }
}
