
using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : Singleton<Joystick>, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] RectTransform background;
    [SerializeField] RectTransform handle;

    public Vector2 inputVector;

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(transform as RectTransform,
                                                                eventData.position,
                                                                eventData.pressEventCamera,
                                                                out position);
        float radius = background.sizeDelta.x / 2;
        inputVector = position / radius;
        inputVector = Vector2.ClampMagnitude(inputVector, 1.0f);
        handle.anchoredPosition = inputVector * radius;

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        handle.anchoredPosition = Vector2.zero;
        inputVector = Vector2.zero;
    }
}
