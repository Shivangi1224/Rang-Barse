using RangBarse.Color;
using RangBarse.Core;
using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Connects woken surfaces and <see cref="GameState.Festival"/> moments to explanatory
    /// <see cref="ScoreToastPool"/> chips (e.g. "Balcony drip ×3", "Cloth drip ×2", "Style ×2")
    /// so players immediately learn why a drip scored more.
    /// </summary>
    public class DripToastBridge : MonoBehaviour
    {
        [SerializeField] private ScoreToastPool toastPool;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private PigmentLayer[] surfaces;

        private void Awake()
        {
            Subscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        /// <summary>Wires scene references in code.</summary>
        public void Configure(ScoreToastPool pool, GameManager gm, PigmentLayer[] allSurfaces)
        {
            Unsubscribe();
            toastPool = pool;
            gameManager = gm;
            surfaces = allSurfaces;
            if (isActiveAndEnabled) Subscribe();
        }

        private void Subscribe()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged += HandleStateChanged;
            }

            if (surfaces != null)
            {
                for (int i = 0; i < surfaces.Length; i++)
                {
                    PigmentLayer layer = surfaces[i];
                    if (layer == null) continue;
                    layer.OnWoken += HandleSurfaceWoken;
                }
            }
        }

        private void Unsubscribe()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= HandleStateChanged;
            }

            if (surfaces != null)
            {
                for (int i = 0; i < surfaces.Length; i++)
                {
                    PigmentLayer layer = surfaces[i];
                    if (layer == null) continue;
                    layer.OnWoken -= HandleSurfaceWoken;
                }
            }
        }

        private void HandleSurfaceWoken(PigmentWakeEvent evt)
        {
            if (toastPool == null)
            {
                return;
            }

            bool isBalcony = evt.Surface != null && evt.Surface.SurfaceId.Contains("Balcony");
            string label = isBalcony ? "Balcony drip ×3" : "Cloth drip ×2";
            toastPool.ShowToast(label, RangColorPalette.ToUnityColor(evt.Color));
        }

        private void HandleStateChanged(GameState state)
        {
            if (state == GameState.Festival && toastPool != null)
            {
                toastPool.ShowToast("Style ×2", new UnityEngine.Color(0.95f, 0.63f, 0.03f, 1f));
            }
        }
    }
}
