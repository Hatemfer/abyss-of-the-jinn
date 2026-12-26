using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using AbyssOfTheJinn.Core;

namespace AbyssOfTheJinn.UI
{
    [RequireComponent(typeof(Image))]
    public class UIButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private Vector3 _baseScale;
        private Vector3 _targetScale;

        private void Awake()
        {
            _baseScale = transform.localScale;
            _targetScale = _baseScale;

            var img = GetComponent<Image>();
            if (img != null)
            {
                img.sprite = UISkinFactory.GetButtonSprite();
                img.type = Image.Type.Sliced;
            }
        }

        private void OnEnable()
        {
            _targetScale = _baseScale;
            transform.localScale = _baseScale;
        }

        private void Update()
        {
            transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, Time.unscaledDeltaTime * 16f);
        }

        public void OnPointerEnter(PointerEventData eventData) => _targetScale = _baseScale * 1.045f;
        public void OnPointerExit(PointerEventData eventData) => _targetScale = _baseScale;
        public void OnPointerDown(PointerEventData eventData) => _targetScale = _baseScale * 0.96f;
        public void OnPointerUp(PointerEventData eventData) => _targetScale = _baseScale * 1.03f;
    }
}
