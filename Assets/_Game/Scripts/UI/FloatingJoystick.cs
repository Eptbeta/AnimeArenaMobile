using UnityEngine;
using UnityEngine.EventSystems;

namespace AnimeArena.UI
{
    /// <summary>
    /// Mobil ekranda parmağın dokunduğu yerde açılan dinamik başparmak joystick'i.
    /// Hem Android/iOS dokunmatik hem masaüstü fare sürüklemesiyle çalışır.
    /// </summary>
    public class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform BaseRect;
        public RectTransform KnobRect;
        public float MaxRadius = 85f;

        public bool IsActive { get; private set; }
        public Vector2 Direction { get; private set; }

        private RectTransform _areaRect;
        private Vector2 _startPos;

        private void Awake()
        {
            _areaRect = GetComponent<RectTransform>();
            if (BaseRect != null) BaseRect.gameObject.SetActive(false);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_areaRect, eventData.position, eventData.pressEventCamera, out _startPos))
            {
                IsActive = true;
                Direction = Vector2.zero;
                if (BaseRect != null)
                {
                    BaseRect.gameObject.SetActive(true);
                    BaseRect.anchoredPosition = _startPos;
                }
                if (KnobRect != null) KnobRect.anchoredPosition = Vector2.zero;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!IsActive) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_areaRect, eventData.position, eventData.pressEventCamera, out Vector2 current))
            {
                Vector2 delta = current - _startPos;
                Vector2 clamped = Vector2.ClampMagnitude(delta, MaxRadius);
                if (KnobRect != null) KnobRect.anchoredPosition = clamped;
                Direction = clamped.magnitude > 8f ? clamped / MaxRadius : Vector2.zero;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            IsActive = false;
            Direction = Vector2.zero;
            if (BaseRect != null) BaseRect.gameObject.SetActive(false);
        }
    }
}
