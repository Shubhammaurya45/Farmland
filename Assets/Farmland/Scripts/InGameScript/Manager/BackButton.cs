using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class BackButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.Instance.PlayButtonClickSound();
        LoadingManager.LoadScene("MainMenu");
    }
}
