using UnityEngine;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class ZoomShrinkTransitionController : MonoBehaviour
    {
        [Header("Transition")]
        [SerializeField] private ZoomShrinkTransitionMode mode;
        [Range(0f, 1f)]
        [SerializeField] private float progress;
        [SerializeField] private float duration = 0.75f;
        [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Zoom In")]
        [Range(0f, 4f)]
        [SerializeField] private float zoomStrength = 1.8f;
        [Range(-8f, 8f)]
        [SerializeField] private float twistStrength = 1.2f;

        [Header("Shrink")]
        [Range(0.001f, 1f)]
        [SerializeField] private float shrinkScale = 0.18f;
        [Range(0.001f, 0.3f)]
        [SerializeField] private float edgeSoftness = 0.06f;
        [SerializeField] private Color edgeColor = new Color(0.45f, 0.9f, 1f, 1f);
        [Range(0f, 4f)]
        [SerializeField] private float edgeIntensity = 1.4f;

        [Header("Cover")]
        [SerializeField] private Color overlayColor = new Color(0.015f, 0.01f, 0.025f, 1f);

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
            shrinkScale = Mathf.Clamp(shrinkScale, 0.001f, 1f);
            edgeSoftness = Mathf.Clamp(edgeSoftness, 0.001f, 0.3f);
            PushState();
        }

        public void ZoomAbsorb()
        {
            mode = ZoomShrinkTransitionMode.ZoomIn;
            PlayTo(1f);
        }

        public void ShrinkOut()
        {
            mode = ZoomShrinkTransitionMode.Shrink;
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
            ZoomShrinkTransitionState.Progress = progress;
            ZoomShrinkTransitionState.Mode = mode;
            ZoomShrinkTransitionState.ZoomStrength = zoomStrength;
            ZoomShrinkTransitionState.TwistStrength = twistStrength;
            ZoomShrinkTransitionState.ShrinkScale = shrinkScale;
            ZoomShrinkTransitionState.EdgeSoftness = edgeSoftness;
            ZoomShrinkTransitionState.OverlayColor = overlayColor;
            ZoomShrinkTransitionState.EdgeColor = edgeColor;
            ZoomShrinkTransitionState.EdgeIntensity = edgeIntensity;
            ZoomShrinkTransitionState.ApplyGlobals();
        }
    }
}
