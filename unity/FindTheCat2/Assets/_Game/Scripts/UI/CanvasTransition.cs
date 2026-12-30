using System.Collections;
using DG.Tweening;
using UnityEngine;

// Lop che khi doi man. Level tai lau thi hien them thanh nap
public class CanvasTransition : UICanvas
{
    private const float SHOW_BAR_AFTER = 0.4f;

    [SerializeField] private CanvasGroup group;
    [SerializeField] private GameObject bar;
    [SerializeField] private RectTransform fill;
    private float coverTime;

    // che kin man hinh
    public IEnumerator CoCover()
    {
        bar.SetActive(false);
        group.DOKill();
        yield return group.DOFade(1f, 0.16f).SetLink(gameObject).WaitForCompletion();
        coverTime = Time.unscaledTime;
    }

    // mo ra roi tu tat
    public IEnumerator CoUncover()
    {
        bar.SetActive(false);
        group.DOKill();
        yield return group.DOFade(0f, 0.26f).SetLink(gameObject).WaitForCompletion();
        CloseDirectly();
    }

    // ve thanh nap
    public void UpdateProgress(float progress)
    {
        if (Time.unscaledTime - coverTime < SHOW_BAR_AFTER) return;
        bar.SetActive(true);
        fill.anchorMax = new Vector2(Mathf.Clamp01(progress), 1f);
    }
}
