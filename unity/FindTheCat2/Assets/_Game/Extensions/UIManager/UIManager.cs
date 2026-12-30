using System;
using System.Collections.Generic;
using MyNamespace;
using UnityEngine;

// Chi tao, mo va dong canvas. Khi nao mo cai gi la viec cua UIController
public class UIManager : Singleton<UIManager>
{
    [SerializeField] private Transform[] layerParents;      // theo thu tu cua UILayer
    private readonly Dictionary<Type, UICanvas> canvases = new Dictionary<Type, UICanvas>();

    // mo canvas kieu T, chua co thi tao
    public T Open<T>() where T : UICanvas
    {
        T canvas = GetUI<T>();
        canvas.Setup();
        canvas.Open();
        return canvas;
    }

    // dong canvas kieu T neu dang mo
    public void CloseUI<T>(float time = 0f) where T : UICanvas
    {
        if (IsOpened<T>()) canvases[typeof(T)].Close(time);
    }

    // kiem tra canvas kieu T co dang mo khong
    public bool IsOpened<T>() where T : UICanvas
    {
        return canvases.TryGetValue(typeof(T), out UICanvas canvas) && canvas != null && canvas.IsOpened;
    }

    // ten prefab phai trung ten class: Resources/UI/CanvasGamePlay.prefab
    public T GetUI<T>() where T : UICanvas
    {
        if (!canvases.TryGetValue(typeof(T), out UICanvas canvas) || canvas == null)
        {
            T prefab = Resources.Load<T>(Variables.UI_PATH + typeof(T).Name);
            canvas = Instantiate(prefab, layerParents[(int)prefab.Layer]);
            canvas.gameObject.SetActive(false);
            canvases[typeof(T)] = canvas;
        }
        return canvas as T;
    }

    // kiem tra co popup nao dang mo khong, GameManager dung de tam dung
    public bool IsAnyPopupOpened()
    {
        foreach (UICanvas canvas in canvases.Values)
        {
            if (canvas != null && canvas.IsPopup && canvas.IsOpened) return true;
        }
        return false;
    }

    // chuyen nut Back cua Android cho popup dang nam tren cung
    public void OnBackButton()
    {
        UICanvas top = null;
        foreach (UICanvas canvas in canvases.Values)
        {
            if (canvas == null || !canvas.IsPopup || !canvas.IsOpened) continue;
            if (top == null || canvas.transform.GetSiblingIndex() > top.transform.GetSiblingIndex()) top = canvas;
        }
        if (top != null) top.OnBackButton();
    }

    // dong tat ca canvas dang mo
    public void CloseAll()
    {
        foreach (UICanvas canvas in canvases.Values)
        {
            if (canvas != null && canvas.IsOpened) canvas.CloseDirectly();
        }
    }
}
