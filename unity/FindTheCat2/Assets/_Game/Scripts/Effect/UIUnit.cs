using UnityEngine;

// Hieu ung ve bang UI. Vi tri tinh theo don vi canvas, goc o giua man hinh
public class UIUnit : GameUnit
{
    private RectTransform rect;

    public RectTransform Rect
    {
        get
        {
            if (rect == null) rect = (RectTransform)transform;
            return rect;
        }
    }

    // dat lai vi tri, co va xoay truoc khi chay
    protected void Place(Vector2 pos, Vector2 size)
    {
        Rect.anchoredPosition = pos;
        Rect.sizeDelta = size;
        Rect.localScale = Vector3.one;
        Rect.localRotation = Quaternion.identity;
    }
}
