using DG.Tweening;
using UnityEngine;

// 1 cham tren thanh hop qua
public class GiftDot : MonoBehaviour
{
    [SerializeField] private GameObject onObject;

    // bat cham, cham vua nhan thi nay len
    public void OnInit(bool isOn, bool isNew)
    {
        onObject.SetActive(isOn);
        onObject.transform.DOKill();
        onObject.transform.localScale = Vector3.one;
        if (isOn && isNew) onObject.transform.DOScale(1f, 0.6f).From(0f).SetDelay(0.7f).SetEase(Ease.OutBack).SetLink(gameObject);
    }
}
