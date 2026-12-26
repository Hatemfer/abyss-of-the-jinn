using UnityEngine;
using UnityEngine.EventSystems;
using AbyssOfTheJinn.Player;

namespace AbyssOfTheJinn.UI
{
    public class TouchSwimButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public DiverController diver;
        public int direction;

        public void OnPointerDown(PointerEventData eventData) => diver?.SetTouchDirection(direction, true);
        public void OnPointerUp(PointerEventData eventData) => diver?.SetTouchDirection(direction, false);
        public void OnPointerExit(PointerEventData eventData) => diver?.SetTouchDirection(direction, false);
    }
}
