using DG.Tweening;
using MyNamespace;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float maxZoom = 3f;
    [SerializeField] private float startZoom = 1.3f;
    [SerializeField] private float focusZoom = 1.7f;         // muc zoom khi luot toi 1 vat
    private Tween moveTween;
    private float topPadding;        // pixel man hinh ma thanh tren che mat
    private float fitScale;          // so pixel man hinh tren 1 pixel canh khi thu nho het muc

    private const float FLING_SECOND = 0.22f;
    private const float FLING_DURATION = 0.45f;

    public bool IsFit => Scale < fitScale * 1.12f;
    public float Scale => Screen.height / (2f * cam.orthographicSize * Variables.PIXELS_PER_UNIT);

    // dat camera ve giua tranh khi vao level
    public void OnInit(float topPadding)
    {
        Stop();
        this.topPadding = topPadding;
        fitScale = Mathf.Max(Screen.height - topPadding, Screen.width) / Variables.SCENE_SIZE;
        SetScale(fitScale * startZoom);
        cam.transform.position = new Vector3(0f, topPadding * 0.5f * WorldPerPixel(), cam.transform.position.z);
        Clamp();
    }

    // 1 pixel man hinh bang bao nhieu don vi Unity
    public float WorldPerPixel() => 2f * cam.orthographicSize / Screen.height;

    // keo camera theo ngon tay
    public void Pan(Vector2 screenDelta)
    {
        Stop();
        cam.transform.position -= (Vector3)(screenDelta * WorldPerPixel());
        Clamp();
    }

    // giu nguyen diem canh nam duoi ngon tay
    public void Zoom(float ratio, Vector2 screenPoint)
    {
        Stop();
        ZoomAt(ratio, screenPoint);
    }

    // zoom quanh 1 diem man hinh, khong dung tween dang chay
    private void ZoomAt(float ratio, Vector2 screenPoint)
    {
        Vector3 before = cam.ScreenToWorldPoint(screenPoint);
        SetScale(Scale * ratio);
        cam.transform.position += before - cam.ScreenToWorldPoint(screenPoint);
        Clamp();
    }

    // tha tay khi dang keo nhanh thi troi tiep mot doan. velocity tinh theo pixel man hinh moi giay
    public void Fling(Vector2 velocity)
    {
        Vector3 from = cam.transform.position;
        Vector3 offset = -(Vector3)(velocity * FLING_SECOND * WorldPerPixel());
        Run(FLING_DURATION, p =>
        {
            cam.transform.position = from + offset * p;
            Clamp();
        });
    }

    // luot toi 1 diem trong canh, zoom vao neu dang o xa
    public void LookAt(Vector3 worldPos) => MoveTo(worldPos, Mathf.Max(Scale, fitScale * focusZoom));

    // luot ve nhin ca canh, man thang dung
    public void LookAll() => MoveTo(Vector3.zero, fitScale);

    // nut goc phai: dang nhin ca canh thi phong to, dang gan thi thu ve
    public void ToggleFit()
    {
        float from = Scale;
        float to = IsFit ? fitScale * focusZoom : fitScale;
        Vector2 center = new Vector2(Screen.width * 0.5f, (Screen.height - topPadding) * 0.5f);
        Run(0.26f, p => ZoomAt(Mathf.Lerp(from, to, p) / Scale, center));
    }

    // rung nhe khi cham truot trong Daily
    public void Shake()
    {
        Transform rig = cam.transform.parent;
        rig.DOKill(true);
        rig.DOPunchPosition(Vector3.right * 0.12f, 0.2f, 14).SetLink(gameObject);
    }

    // dung moi chuyen dong tu dong, goi khi nguoi choi cham vao man hinh
    public void Stop()
    {
        moveTween?.Kill();
        moveTween = null;
    }

    // doi 1 diem trong canh ra pixel man hinh
    public Vector2 WorldToScreen(Vector3 worldPos) => cam.WorldToScreenPoint(worldPos);

    // doi 1 diem man hinh ra toa do trong canh
    public Vector3 ScreenToWorld(Vector2 screenPos)
    {
        Vector3 pos = cam.ScreenToWorldPoint(screenPos);
        pos.z = 0f;
        return pos;
    }

    // 1 don vi Unity rong bao nhieu dp. Lay man hinh lam chuan 411 dp nen may nao vung cham cung nhu nhau
    public float DpPerUnit()
    {
        float width = Mathf.Min(Screen.width, Screen.height * 9f / 16f);
        return 1f / WorldPerPixel() * 411f / width;
    }

    // dua diem worldPos ve giua phan man hinh duoi thanh tren
    private void MoveTo(Vector3 worldPos, float toScale)
    {
        float fromScale = Scale;
        Vector3 from = cam.transform.position;
        Run(0.5f, p =>
        {
            SetScale(Mathf.Lerp(fromScale, toScale, p));
            Vector3 to = new Vector3(worldPos.x, worldPos.y + topPadding * 0.5f * WorldPerPixel(), from.z);
            cam.transform.position = Vector3.Lerp(from, to, p);
            Clamp();
        });
    }

    // chay 1 chuyen dong camera, cai moi thay cai cu
    private void Run(float duration, TweenCallback<float> onUpdate)
    {
        Stop();
        moveTween = DOVirtual.Float(0f, 1f, duration, onUpdate).SetEase(Ease.OutQuad).SetLink(gameObject);
    }

    // doi muc zoom, giu trong khoang cho phep
    private void SetScale(float scale)
    {
        scale = Mathf.Clamp(scale, fitScale, fitScale * maxZoom);
        cam.orthographicSize = Screen.height / (2f * scale * Variables.PIXELS_PER_UNIT);
    }

    // giu camera khong nhin ra ngoai tranh
    private void Clamp()
    {
        float half = Variables.SCENE_SIZE * 0.5f / Variables.PIXELS_PER_UNIT;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * Screen.width / Screen.height;
        float top = topPadding * WorldPerPixel();
        Vector3 pos = cam.transform.position;
        pos.x = Mathf.Clamp(pos.x, halfWidth - half, half - halfWidth);
        pos.y = Mathf.Clamp(pos.y, halfHeight - half, half + top - halfHeight);
        cam.transform.position = pos;
    }
}
