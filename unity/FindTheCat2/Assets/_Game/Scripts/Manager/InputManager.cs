using System.Collections.Generic;
using MyNamespace;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

// Phan biet cham, keo, zoom. Khong biet da cham trung vat gi
public class InputManager : Singleton<InputManager>
{
    private const float DRAG_DP = 8f;
    private const float FLING_MIN_DP = 150f;                 // dp moi giay
    private const float FLING_MAX_IDLE = 0.06f;

    [SerializeField] private CameraController cameraController;
    private readonly List<Vector2> points = new List<Vector2>();
    private readonly List<RaycastResult> raycasts = new List<RaycastResult>();
    private PointerEventData pointerData;
    private bool isTracking;                                 // ngon tay bat dau trong canh, khong phai tren nut
    private bool isMulti;
    private bool isDrag;
    private int lastCount;
    private float moved;
    private float lastMoveTime;
    private Vector2 lastCenter;
    private float lastSpread;
    private Vector2 velocity;

    private GameManager GameManager => GameManager.Instance;
    private LevelManager LevelManager => LevelManager.Instance;
    private TutorialManager TutorialManager => TutorialManager.Instance;
    private float PixelPerDp => Mathf.Min(Screen.width, Screen.height * 9f / 16f) / 411f;

    // bat doc nhieu ngon tay
    private void OnEnable() => EnhancedTouchSupport.Enable();

    // tat khi khong dung nua
    private void OnDisable() => EnhancedTouchSupport.Disable();

    // doc ngon tay, chuot va nut Back moi frame
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) UIManager.Instance.OnBackButton();
        ReadPoints();
        if (!GameManager.IsPlaying)
        {
            isTracking = false;
            lastCount = points.Count;
            return;
        }
        ReadWheel();
        if (points.Count > 0 && lastCount == 0) Begin();
        else if (points.Count > 0 && isTracking) Move();
        else if (points.Count == 0 && lastCount > 0 && isTracking) End();
        lastCount = points.Count;
    }

    // gom vi tri cac ngon dang cham, trong Editor thi dung chuot
    private void ReadPoints()
    {
        points.Clear();
        foreach (Touch touch in Touch.activeTouches)
        {
            if (!touch.ended) points.Add(touch.screenPosition);
        }
        if (points.Count == 0 && Mouse.current != null && Mouse.current.leftButton.isPressed) points.Add(Mouse.current.position.ReadValue());
    }

    // lan chuot de zoom khi thu tren may tinh
    private void ReadWheel()
    {
        if (Mouse.current == null) return;
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) < 0.01f) return;
        cameraController.Zoom(Mathf.Exp(Mathf.Clamp(scroll, -3f, 3f) * 0.15f), Mouse.current.position.ReadValue());
        TutorialManager.OnAction(TutorialAction.Zoom);
    }

    // ngon dau tien dat xuong
    private void Begin()
    {
        isTracking = !IsOverUI(points[0]);
        if (!isTracking) return;
        cameraController.Stop();
        isMulti = points.Count > 1;
        isDrag = false;
        moved = 0f;
        velocity = Vector2.zero;
        SaveLast();
    }

    // keo hoac chum hai ngon
    private void Move()
    {
        if (points.Count != lastCount)                       // them hoac bot ngon thi lay lai moc, khong de canh nhay
        {
            if (points.Count > 1) isMulti = true;
            SaveLast();
            return;
        }
        Vector2 center = GetCenter();
        Vector2 delta = center - lastCenter;
        if (points.Count > 1)
        {
            cameraController.Pan(delta);
            float spread = Vector2.Distance(points[0], points[1]);
            if (lastSpread > 1f) cameraController.Zoom(spread / lastSpread, center);
        }
        else
        {
            moved += delta.magnitude;
            if (moved > DRAG_DP * PixelPerDp) isDrag = true;
            if (isDrag && delta != Vector2.zero)
            {
                cameraController.Pan(delta);
                velocity = Vector2.Lerp(velocity, delta / Mathf.Max(Time.unscaledDeltaTime, 0.001f), 0.4f);
                lastMoveTime = Time.unscaledTime;
            }
        }
        SaveLast();
    }

    // nhac het tay: la cham, la keo hay la zoom
    private void End()
    {
        isTracking = false;
        if (isMulti) TutorialManager.OnAction(TutorialAction.Zoom);
        else if (isDrag)
        {
            TutorialManager.OnAction(TutorialAction.Drag);
            bool isFast = velocity.magnitude > FLING_MIN_DP * PixelPerDp && Time.unscaledTime - lastMoveTime < FLING_MAX_IDLE;
            if (isFast) cameraController.Fling(velocity);
        }
        else LevelManager.OnTap(cameraController.ScreenToWorld(lastCenter), cameraController.DpPerUnit());
    }

    // ghi lai vi tri de frame sau tinh do doi
    private void SaveLast()
    {
        lastCenter = GetCenter();
        lastSpread = points.Count > 1 ? Vector2.Distance(points[0], points[1]) : 0f;
    }

    // diem giua cac ngon tay
    private Vector2 GetCenter() => points.Count > 1 ? (points[0] + points[1]) * 0.5f : points[0];

    // kiem tra diem nay co nam tren nut UI khong
    private bool IsOverUI(Vector2 screenPos)
    {
        pointerData ??= new PointerEventData(EventSystem.current);
        pointerData.position = screenPos;
        raycasts.Clear();
        EventSystem.current.RaycastAll(pointerData, raycasts);
        return raycasts.Count > 0;
    }
}
