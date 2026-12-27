using UnityEngine;
using UnityEngine.EventSystems;

namespace RangBarse.UI
{
    /// <summary>
    /// Adds subtle tactile lift on hover and 0.97 squash on press to any uGUI Button
    /// (<c>UIDesign.md §3.4</c>).
    /// </summary>
    public class UIButtonSquash : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float hoverScale = 1.04f;
        [SerializeField] private float pressedScale = 0.97f;
        [SerializeField] private float sharpness = 18f;

        private Vector3 baseScale = Vector3.one;
        private float targetScale = 1f;

        private void Awake()
        {
            baseScale = transform.localScale;
        }

        private void Update()
        {
            float t = 1f - Mathf.Exp(-sharpness * Time.unscaledDeltaTime);
            transform.localScale = Vector3.Lerp(transform.localScale, baseScale * targetScale, t);
        }

        public void OnPointerEnter(PointerEventData eventData) => targetScale = hoverScale;
        public void OnPointerExit(PointerEventData eventData) => targetScale = 1f;
        public void OnPointerDown(PointerEventData eventData) => targetScale = pressedScale;
        public void OnPointerUp(PointerEventData eventData) => targetScale = hoverScale;
    }
}
