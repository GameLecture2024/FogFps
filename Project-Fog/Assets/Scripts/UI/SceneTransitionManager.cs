using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;

namespace StoryIsWrong.UI
{
    public class SceneTransitionManager : MonoBehaviour
    {
        [SerializeField] private Material transitionMaterial;
        [SerializeField] private float transitionDuration = 1.2f;

        [Header("Transition Settings")]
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
        [SerializeField] private Color overlayColor = new(0.015f, 0.01f, 0.025f, 1f);
        [SerializeField] private Color edgeColor = new(0.45f, 0.95f, 1f, 1f);

        private static SceneTransitionManager instance;
        private float transitionProgress = 0f;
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
        }

        public static SceneTransitionManager Instance => instance;

        public void TransitionToScene(string sceneName, int direction = 2)
        {
            if (isTransitioning)
                return;

            StartCoroutine(DoTransition(sceneName, direction));
        }

        private IEnumerator DoTransition(string sceneName, int direction)
        {
            isTransitioning = true;
            transitionProgress = 0f;

            var sceneLoad = SceneManager.LoadSceneAsync(sceneName);
            if (sceneLoad != null)
            {
                sceneLoad.allowSceneActivation = false;

                while (transitionProgress < 1f)
                {
                    transitionProgress += Time.deltaTime / transitionDuration;
                    UpdateTransitionMaterial(transitionProgress, direction);
                    yield return null;
                }

                sceneLoad.allowSceneActivation = true;
            }

            isTransitioning = false;
        }

        private void UpdateTransitionMaterial(float progress, int direction)
        {
            if (transitionMaterial == null)
                return;

            transitionMaterial.SetFloat("_Progress", progress);
            transitionMaterial.SetFloat("_Mode", direction);
            transitionMaterial.SetFloat("_Softness", softness);
            transitionMaterial.SetFloat("_NoiseScale", noiseScale);
            transitionMaterial.SetFloat("_NoiseStrength", noiseStrength);
            transitionMaterial.SetFloat("_EdgeWidth", edgeWidth);
            transitionMaterial.SetFloat("_Distortion", distortion);
            transitionMaterial.SetFloat("_PixelNoise", pixelNoise);
            transitionMaterial.SetColor("_OverlayColor", overlayColor);
            transitionMaterial.SetColor("_EdgeColor", edgeColor);
        }

        public bool IsTransitioning => isTransitioning;
    }
}
