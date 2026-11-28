using System.Collections.Generic;
using UnityEngine;

namespace StoryIsWrong.Rendering
{
    [DisallowMultipleComponent]
    public sealed class DetectableObject : MonoBehaviour
    {
        public static readonly HashSet<Renderer> ActiveSet = new HashSet<Renderer>();

        [SerializeField] private Renderer targetRenderer;

        private void Awake()
        {
            if (targetRenderer == null)
                targetRenderer = GetComponent<Renderer>();
        }

        public Renderer TargetRenderer => targetRenderer;

        private void OnDisable() => ActiveSet.Remove(targetRenderer);

        public void Highlight()
        {
            if (targetRenderer != null)
                ActiveSet.Add(targetRenderer);
        }

        public void Unhighlight()
        {
            if (targetRenderer != null)
                ActiveSet.Remove(targetRenderer);
        }
    }
}
