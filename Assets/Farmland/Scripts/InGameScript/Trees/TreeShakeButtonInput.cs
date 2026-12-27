using UnityEngine;
using UnityEngine.EventSystems;

public class TreeShakeButtonInput
    : MonoBehaviour,
        IPointerDownHandler,
        IPointerUpHandler,
        IPointerExitHandler
{
    public bool IsPressed;

    public void OnPointerDown(PointerEventData eventData)
    {
        IsPressed = true;
        AudioManager.Instance.PlayTreeShakeSound();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        IsPressed = false;
        AudioManager.Instance.StopTreeShakeSound();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        IsPressed = false;
    }
}
