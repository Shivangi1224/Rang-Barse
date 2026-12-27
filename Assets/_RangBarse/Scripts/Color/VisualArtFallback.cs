using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Ensures a graybox renderer remains available as a fallback when an optional
    /// third-party art visual child is missing or disabled.
    /// </summary>
    public class VisualArtFallback : MonoBehaviour
    {
        [SerializeField] private Renderer fallbackRenderer;
        [SerializeField] private Transform artChild;

        private void Awake()
        {
            ApplyFallback();
        }

        private void OnValidate()
        {
            ApplyFallback();
        }

        /// <summary>Assigns fallback renderer and optional art child visual transform.</summary>
        public void Configure(Renderer grayboxRenderer, Transform optionalArtChild)
        {
            fallbackRenderer = grayboxRenderer;
            artChild = optionalArtChild;
            ApplyFallback();
        }

        /// <summary>Shows the graybox renderer only when no active art child is present.</summary>
        public void ApplyFallback()
        {
            if (fallbackRenderer == null)
            {
                return;
            }

            bool hasArt = artChild != null && artChild.gameObject.activeInHierarchy;
            fallbackRenderer.enabled = !hasArt;
        }
    }
}
