using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Nut lun xuong khi bam. Gan canh Button
public class ButtonEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Button button;

    // bam xuong thi thu nho
    public void OnPointerDown(PointerEventData eventData)
    {
        if (button.interactable) Scale(0.94f);
    }

    // nhac len thi tro ve
    public void OnPointerUp(PointerEventData eventData) => Scale(1f);

    // popup dong khi dang bam thi lan sau mo van dung co
    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
    }

    // doi co trong thoi gian ngan
    private void Scale(float value)
    {
        transform.DOKill();
        transform.DOScale(value, 0.09f).SetLink(gameObject);
    }
}
