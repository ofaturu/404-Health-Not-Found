using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Selectable))]
public class UIButtonAudio : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public enum ClickAudioType { Click, Confirm, Back }
    [SerializeField] private ClickAudioType clickType = ClickAudioType.Click;

    public void SetClickType(ClickAudioType type)
    {
        clickType = type;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        var selectable = GetComponent<Selectable>();
        if (selectable != null && selectable.interactable)
        {
            AudioManager.Instance?.PlayHover();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        var selectable = GetComponent<Selectable>();
        if (selectable != null && !selectable.interactable) return;

        switch (clickType)
        {
            case ClickAudioType.Confirm:
                AudioManager.Instance?.PlayConfirm();
                break;
            case ClickAudioType.Back:
                AudioManager.Instance?.PlayBack();
                break;
            default:
                AudioManager.Instance?.PlayClick();
                break;
        }
    }
}
