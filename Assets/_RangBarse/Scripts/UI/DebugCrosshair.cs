using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// Temporary small crosshair dot drawn at the exact screen centre to aid aiming tests.
    /// </summary>
    public class DebugCrosshair : MonoBehaviour
    {
        [SerializeField] private float dotSize = 6f;
        [SerializeField] private float outlineThickness = 1.5f;
        [SerializeField] private UnityEngine.Color dotColor = new UnityEngine.Color(1f, 1f, 1f, 0.92f);
        [SerializeField] private UnityEngine.Color outlineColor = new UnityEngine.Color(0f, 0f, 0f, 0.65f);

        private Texture2D pixelTexture;

        private void Awake()
        {
            pixelTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            pixelTexture.SetPixel(0, 0, UnityEngine.Color.white);
            pixelTexture.Apply();
        }

        private void OnDestroy()
        {
            if (pixelTexture != null)
            {
                Destroy(pixelTexture);
            }
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || pixelTexture == null)
            {
                return;
            }

            float cx = Screen.width * 0.5f;
            float cy = Screen.height * 0.5f;
            float outerSize = dotSize + outlineThickness * 2f;

            UnityEngine.Color prevColor = GUI.color;

            GUI.color = outlineColor;
            GUI.DrawTexture(new Rect(cx - outerSize * 0.5f, cy - outerSize * 0.5f, outerSize, outerSize), pixelTexture);

            GUI.color = dotColor;
            GUI.DrawTexture(new Rect(cx - dotSize * 0.5f, cy - dotSize * 0.5f, dotSize, dotSize), pixelTexture);

            GUI.color = prevColor;
        }
    }
}
