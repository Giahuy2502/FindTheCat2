using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Lop che khi doi man: lo hinh thu nho lai toi khi kin, doi man xong thi phong to ra. Level tai lau thi hien them thanh nap
public class CanvasTransition : UICanvas
{
    private const float SHOW_BAR_AFTER = 0.4f;

    [SerializeField] private RawImage wipe;
    [SerializeField] private Texture[] shapes;
    [SerializeField] private Color[] colors;
    [SerializeField] private float second = 0.5f;            // thoi gian dong, mo cung bang vay
    [SerializeField] private float openScale = 2.4f;           // lo to gap may lan duong cheo man hinh thi khong con che gi
    [SerializeField] private GameObject bar;
    [SerializeField] private RectTransform fill;
    private Tween tween;
    private float open = 1f;                                 // 0 = kin, 1 = mo het
    private int shapeIndex = -1;
    private int colorIndex = -1;
    private float coverTime;

    // che kin man hinh, dang kin san thi xong ngay
    public IEnumerator CoCover()
    {
        bar.SetActive(false);
        if (open >= 1f) ChangeLook();
        yield return Run(0f, Ease.OutQuad).WaitForCompletion();
        coverTime = Time.unscaledTime;
    }

    // mo ra roi tu tat
    public IEnumerator CoUncover()
    {
        bar.SetActive(false);
        yield return Run(1f, Ease.InQuad).WaitForCompletion();
        CloseDirectly();
    }

    // ve thanh nap
    public void UpdateProgress(float progress)
    {
        if (Time.unscaledTime - coverTime < SHOW_BAR_AFTER) return;
        bar.SetActive(true);
        fill.anchorMax = new Vector2(Mathf.Clamp01(progress), 1f);
    }

    // chay tu muc hien tai toi target, dang do dang thi chi chay not phan con lai
    private Tween Run(float target, Ease ease)
    {
        tween?.Kill();
        tween = DOTween.To(() => open, SetOpen, target, second * Mathf.Abs(target - open)).SetEase(ease).SetUpdate(true).SetLink(gameObject);
        return tween;
    }

    // dat co lo: chinh khung uv de hinh luon nam giua man va khong bi keo dan
    private void SetOpen(float value)
    {
        open = value;
        Vector2 size = wipe.rectTransform.rect.size;
        float hole = size.magnitude * openScale * open;
        if (hole < 1f) wipe.uvRect = new Rect(0f, 0f, 0f, 0f);   // goc anh nam ngoai hinh nen kin het
        else wipe.uvRect = new Rect(0.5f - size.x / hole * 0.5f, 0.5f - size.y / hole * 0.5f, size.x / hole, size.y / hole);
    }

    // doi hinh va mau, khong trung lan truoc
    private void ChangeLook()
    {
        shapeIndex = PickNext(shapeIndex, shapes.Length);
        colorIndex = PickNext(colorIndex, colors.Length);
        wipe.texture = shapes[shapeIndex];
        wipe.color = colors[colorIndex];
        SetOpen(1f);
    }

    // chon ngau nhien 1 so khac so vua dung
    private static int PickNext(int last, int count)
    {
        if (last < 0 || count < 2) return Random.Range(0, count);
        return (last + Random.Range(1, count)) % count;
    }
}
