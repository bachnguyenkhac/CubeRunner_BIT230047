using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Một nút mũi tên trên D-pad cảm ứng.
/// Giữ nút -> MobileInput nhận hướng tương ứng; nhả tay -> dừng.
/// </summary>
public class TouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum Direction { Up, Down, Left, Right }

    [SerializeField] private Direction direction;

    public void OnPointerDown(PointerEventData eventData)
    {
        MobileInput.Press(direction);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        MobileInput.Release(direction);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        MobileInput.Release(direction);
    }
}
