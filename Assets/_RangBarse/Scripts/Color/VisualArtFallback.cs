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

        /// <summary>
        /// Shows the graybox renderer when no active art child with valid URP materials is present.
        /// Disables broken art renderers if they are missing a material or shader.
        /// </summary>
        public void ApplyFallback()
        {
            if (fallbackRenderer == null)
            {
                return;
            }

            bool hasValidArt = HasValidArtChild(artChild);
            fallbackRenderer.enabled = !hasValidArt;
        }

        private static bool HasValidArtChild(Transform root)
        {
            if (root == null || !root.gameObject.activeInHierarchy)
            {
                return false;
            }

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(false);
            if (renderers == null || renderers.Length == 0)
            {
                return false;
            }

            int validCount = 0;
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer r = renderers[i];
                if (r == null || !r.enabled)
                {
                    continue;
                }

                Material[] mats = r.sharedMaterials;
                bool ok = mats != null && mats.Length > 0;
                if (ok)
                {
                    for (int m = 0; m < mats.Length; m++)
                    {
                        Material mat = mats[m];
                        if (mat == null || mat.shader == null || !mat.shader.isSupported ||
                            mat.shader.name == "Hidden/InternalErrorShader")
                        {
                            ok = false;
                            break;
                        }
                    }
                }

                if (ok)
                {
                    validCount++;
                }
                else
                {
                    r.enabled = false;
                }
            }

            return validCount > 0;
        }
    }
}
