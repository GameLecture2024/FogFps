using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace StoryIsWrong.UI
{
    public class FullScreenTransitionEffect : MonoBehaviour
    {
        [SerializeField] private CanvasGroup overlayCanvasGroup;

        [Header("Transition Settings")]
        [Range(0.5f, 3f)]
        [SerializeField] private float transitionDuration = 1.5f;

        private static FullScreenTransitionEffect instance;
        private bool isTransitioning = false;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeOverlay();
        }

        public static FullScreenTransitionEffect Instance => instance;

        private void InitializeOverlay()
        {
            if (overlayCanvasGroup == null)
            {
                CreateFullScreenOverlay();
            }

            if (overlayCanvasGroup != null)
            {
                overlayCanvasGroup.alpha = 1f;
            }
        }

        private void CreateFullScreenOverlay()
        {
            Canvas canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasGO = new GameObject("TransitionCanvas");
                canvas = canvasGO.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGO.AddComponent<CanvasScaler>();
                canvasGO.AddComponent<GraphicRaycaster>();
            }

            GameObject overlayGO = new GameObject("FullScreenOverlay");
            overlayGO.transform.SetParent(canvas.transform, false);

            Image image = overlayGO.AddComponent<Image>();
            image.color = Color.black;

            RectTransform rectTransform = overlayGO.GetComponent<RectTransform>();
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            overlayCanvasGroup = overlayGO.AddComponent<CanvasGroup>();
            overlayCanvasGroup.blocksRaycasts = false;
            overlayCanvasGroup.alpha = 1f;
        }

        public void PlayEntranceTransition()
        {
            if (isTransitioning)
                return;

            StopCoroutine(TransitionCoroutine());
            StartCoroutine(TransitionCoroutine());
        }

        private IEnumerator TransitionCoroutine()
        {
            isTransitioning = true;
            float elapsed = 0f;

            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsed / transitionDuration);
                SetAlpha(alpha);
                yield return null;
            }

            SetAlpha(0f);
            isTransitioning = false;
        }

        private void SetAlpha(float alpha)
        {
            if (overlayCanvasGroup != null)
            {
                overlayCanvasGroup.alpha = Mathf.Clamp01(alpha);
            }
        }

        public bool IsTransitioning => isTransitioning;

        public void SetTransitionDuration(float duration)
        {
            transitionDuration = Mathf.Max(0.5f, duration);
        }
    }
}
