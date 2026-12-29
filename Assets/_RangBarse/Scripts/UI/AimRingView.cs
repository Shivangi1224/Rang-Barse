using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Dynamic screen-centre aim reticle with aim-zoom tightening, target highlight tint,
    /// hit-marker flash, and automatic hiding during Menu, Pause, Photo, and Results.
    /// </summary>
    public class AimRingView : MonoBehaviour
    {
        [SerializeField] private UITheme theme;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private ThirdPersonMotor motor;
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private Image ringImage;
        [SerializeField] private Image dotImage;
        [SerializeField] private RangColor equippedColor = RangColor.Magenta;
        [SerializeField] private float targetCheckDistance = 24f;
        [SerializeField] private LayerMask targetMask = ~0;

        private RectTransform ringRect;
        private Vector3 baseRingScale = Vector3.one;
        private float currentScale = 1f;
        private float hitMarkerTimer;
        private bool isHoveringTarget;
        private float nextRayCheckTime;

        /// <summary>Sets the active reticle accent colour to match the player's current pigment.</summary>
        public void SetEquippedColor(RangColor color)
        {
            if (color != RangColor.None)
            {
                equippedColor = color;
            }
        }

        /// <summary>Flashes the reticle briefly to confirm a hit.</summary>
        public void TriggerHitMarker(float duration = 0.16f)
        {
            hitMarkerTimer = Mathf.Max(0.06f, duration);
        }

        public void Configure(UITheme uiTheme, GameManager gm, Image ring, Image dot)
        {
            theme = uiTheme;
            gameManager = gm;
            ringImage = ring;
            dotImage = dot;
            CacheRingTransform();
        }

        private void Awake()
        {
            CacheRingTransform();
            if (gameplayCamera == null)
            {
                gameplayCamera = Camera.main;
            }
        }

        private void CacheRingTransform()
        {
            if (ringImage != null)
            {
                ringRect = ringImage.rectTransform;
                baseRingScale = ringRect.localScale;
            }
        }

        private void Update()
        {
            bool visible = (gameManager == null ||
                            gameManager.CurrentState == GameState.Dust ||
                            gameManager.CurrentState == GameState.Water ||
                            gameManager.CurrentState == GameState.Festival) &&
                           Time.timeScale > 0f;

            if (visible && gameplayCamera != null && Time.unscaledTime >= nextRayCheckTime)
            {
                nextRayCheckTime = Time.unscaledTime + 0.08f;
                Ray ray = gameplayCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                isHoveringTarget = Physics.Raycast(ray, out RaycastHit hit, targetCheckDistance, targetMask, QueryTriggerInteraction.Ignore) &&
                                   (hit.collider.GetComponentInParent<ColorBody>() != null ||
                                    hit.collider.GetComponentInParent<PigmentLayer>() != null);
            }
            else if (!visible)
            {
                isHoveringTarget = false;
            }

            if (hitMarkerTimer > 0f)
            {
                hitMarkerTimer = Mathf.Max(0f, hitMarkerTimer - Time.unscaledDeltaTime);
            }

            float targetScale = 1f;
            if (hitMarkerTimer > 0f)
            {
                targetScale = 1.38f;
            }
            else if (motor != null && motor.IsAiming)
            {
                targetScale = 0.72f;
            }
            else if (motor != null && motor.IsSprinting)
            {
                targetScale = 1.24f;
            }
            else if (isHoveringTarget)
            {
                targetScale = 0.88f;
            }

            currentScale = Mathf.Lerp(currentScale, targetScale, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));

            if (ringImage != null)
            {
                ringImage.enabled = visible;
                if (visible)
                {
                    if (hitMarkerTimer > 0f)
                    {
                        ringImage.color = new UnityEngine.Color(0.949f, 0.627f, 0.027f, 1f);
                    }
                    else if (isHoveringTarget)
                    {
                        ringImage.color = RangColorPalette.ToUnityColor(equippedColor);
                    }
                    else if (theme != null)
                    {
                        ringImage.color = theme.Ink;
                    }

                    if (ringRect != null)
                    {
                        ringRect.localScale = baseRingScale * currentScale;
                    }
                }
            }

            if (dotImage != null)
            {
                dotImage.enabled = visible;
                if (visible)
                {
                    dotImage.color = hitMarkerTimer > 0f
                        ? UnityEngine.Color.white
                        : RangColorPalette.ToUnityColor(equippedColor);
                }
            }
        }
    }
}
