using RangBarse.Core;
using UnityEngine;

namespace RangBarse.Color
{
    /// <summary>
    /// Pre-dusts one hanging cloth near spawn at match start (and after Rematch) with a soft
    /// pulsing world-space hint so a first-time player achieves a satisfying drip within 30 s.
    /// Clears automatically once the cloth is woken.
    /// </summary>
    public class GuidedFirstDrip : MonoBehaviour
    {
        [SerializeField] private PigmentLayer featuredCloth;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private RangColor initialColor = RangColor.Magenta;
        [SerializeField] private string initialOwnerId = "You";
        [SerializeField] private float initialDustAmount = 0.68f;
        [SerializeField] private float pulseSpeed = 2.6f;

        private Transform hintRing;
        private Renderer hintRenderer;
        private Material runtimeMat;
        private bool hintActive;

        public PigmentLayer FeaturedCloth => featuredCloth;
        public bool IsHintActive => hintActive;

        private void Awake()
        {
            CreateHintVisual();
            if (featuredCloth != null)
            {
                featuredCloth.OnWoken += HandleClothWoken;
            }
            if (gameManager != null)
            {
                gameManager.OnStateChanged += HandleGameStateChanged;
            }
        }

        private void Start()
        {
            PreDustCloth();
        }

        private void OnDestroy()
        {
            if (featuredCloth != null)
            {
                featuredCloth.OnWoken -= HandleClothWoken;
            }
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= HandleGameStateChanged;
            }
            if (runtimeMat != null)
            {
                Destroy(runtimeMat);
            }
        }

        /// <summary>Wires scene references in code.</summary>
        public void Configure(PigmentLayer cloth, GameManager gm)
        {
            if (featuredCloth != null) featuredCloth.OnWoken -= HandleClothWoken;
            if (gameManager != null) gameManager.OnStateChanged -= HandleGameStateChanged;

            featuredCloth = cloth;
            gameManager = gm;

            if (featuredCloth != null && isActiveAndEnabled) featuredCloth.OnWoken += HandleClothWoken;
            if (gameManager != null && isActiveAndEnabled) gameManager.OnStateChanged += HandleGameStateChanged;
        }

        /// <summary>Applies initial dust to the featured cloth and enables the soft pulsing guide.</summary>
        public void PreDustCloth()
        {
            if (featuredCloth == null)
            {
                return;
            }

            featuredCloth.AddDust(initialDustAmount, initialColor, initialOwnerId);
            hintActive = true;
            if (hintRing != null)
            {
                hintRing.gameObject.SetActive(true);
            }
        }

        private void HandleClothWoken(PigmentWakeEvent evt)
        {
            hintActive = false;
            if (hintRing != null)
            {
                hintRing.gameObject.SetActive(false);
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.Dust)
            {
                PreDustCloth();
            }
            else if (state == GameState.Photo || state == GameState.Results)
            {
                hintActive = false;
                if (hintRing != null)
                {
                    hintRing.gameObject.SetActive(false);
                }
            }
        }

        private void Update()
        {
            if (!hintActive || hintRing == null || featuredCloth == null)
            {
                return;
            }

            float p = (Mathf.Sin(Time.time * pulseSpeed) * 0.5f + 0.5f);
            float scale = Mathf.Lerp(0.85f, 1.18f, p);
            hintRing.localScale = new Vector3(scale * 3.1f, scale * 1.6f, 0.12f);
        }

        private void CreateHintVisual()
        {
            if (featuredCloth == null)
            {
                return;
            }

            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            quad.name = "FirstDripHintGlow";
            quad.transform.SetParent(featuredCloth.transform, false);
            quad.transform.localPosition = Vector3.zero;
            Collider col = quad.GetComponent<Collider>();
            if (col != null) Destroy(col);

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null) unlit = Shader.Find("Unlit/Transparent");
            runtimeMat = new Material(unlit);
            runtimeMat.SetColor("_BaseColor", new UnityEngine.Color(0.95f, 0.63f, 0.03f, 0.24f));
            runtimeMat.SetFloat("_Surface", 1f);
            runtimeMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            runtimeMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            runtimeMat.SetInt("_ZWrite", 0);
            runtimeMat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            runtimeMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

            hintRenderer = quad.GetComponent<Renderer>();
            hintRenderer.sharedMaterial = runtimeMat;
            hintRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            hintRenderer.receiveShadows = false;
            hintRing = quad.transform;
            hintRing.gameObject.SetActive(false);
        }
    }
}
