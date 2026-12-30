using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using MyNamespace;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class K
{
    public const string G = "Assets/_Game/";
    public static TMP_FontAsset Font => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(G + "Fonts/Lilita SDF.asset");
    public static Sprite S(string p)
    {
        if (string.IsNullOrEmpty(p)) return null;
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(G + "Art/" + (p.Contains("/") ? p : "UI/" + p) + ".png");
        if (s == null) Debug.LogError("thieu " + p);
        return s;
    }
    public static Material M(string n) => AssetDatabase.LoadAssetAtPath<Material>(G + "Fonts/Materials/Lilita_" + n + ".mat");
    public static T SO<T>() where T : ScriptableObject => AssetDatabase.LoadAssetAtPath<T>(G + "ScriptableObject/" + typeof(T).Name + ".asset");
    public static Color C(string h) { ColorUtility.TryParseHtmlString(h, out Color c); return c; }

    public static RectTransform N(Transform p, string n)
    {
        GameObject g = new GameObject(n, typeof(RectTransform));
        g.layer = 5;
        RectTransform r = (RectTransform)g.transform;
        r.SetParent(p, false);
        return r;
    }
    // neo tai (ax,ay), x,y la khoang cach tu neo toi mep gan nhat, pivot giua
    public static T At<T>(this T c, float ax, float ay, float x, float y, float w, float h, float rot = 0) where T : Component
    {
        RectTransform r = (RectTransform)c.transform;
        r.anchorMin = r.anchorMax = new Vector2(ax, ay);
        r.pivot = Vector2.one * .5f;
        r.sizeDelta = new Vector2(w, h);
        r.anchoredPosition = new Vector2(x + (.5f - ax) * w, y + (.5f - ay) * h);
        r.localRotation = Quaternion.Euler(0, 0, rot);
        return c;
    }
    public static T Fill<T>(this T c, float l = 0, float t = 0, float r = 0, float b = 0) where T : Component
    {
        RectTransform q = (RectTransform)c.transform;
        q.anchorMin = Vector2.zero; q.anchorMax = Vector2.one; q.pivot = Vector2.one * .5f;
        q.offsetMin = new Vector2(l, b); q.offsetMax = new Vector2(-r, -t);
        return c;
    }
    public static Image I(Transform p, string n, string spr, string col = "#fff", bool ray = false, bool aspect = true)
    {
        Image i = N(p, n).gameObject.AddComponent<Image>();
        i.sprite = S(spr); i.color = C(col); i.raycastTarget = ray; i.preserveAspect = aspect && spr != null;
        return i;
    }
    // mieng UI: hinh co vien trong suot 8 nen phu rong ra 8
    public static Image Bg(Transform p, string spr, ThemeRole? role = null, string col = "#fff", bool ray = false, string n = "Bg")
    {
        Image i = I(p, n, spr, col, ray, false).Fill(-8, -8, -8, -8);
        if (i.sprite != null && i.sprite.border != Vector4.zero) i.type = spr.StartsWith("card") ? Image.Type.Tiled : Image.Type.Sliced;
        i.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        if (role != null) Theme(i, role.Value);
        return i;
    }
    public static ThemeItem Theme(Graphic g, ThemeRole role)
    {
        ThemeItem t = g.gameObject.AddComponent<ThemeItem>();
        Set(t, "graphic", g); Set(t, "role", role);
        ThemeSO.Role d = SO<ThemeSO>().GetRole(role);
        g.color = d.day;
        return t;
    }
    public static TextMeshProUGUI T(Transform p, string n, string s, float size, string style = "#2f211b", ThemeRole? role = null, TextAlignmentOptions al = TextAlignmentOptions.Center)
    {
        TextMeshProUGUI t = N(p, n).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = Font; t.text = s; t.fontSize = size; t.alignment = al; t.raycastTarget = false; t.richText = false;
        t.textWrappingMode = TextWrappingModes.NoWrap; t.extraPadding = true;
        if (style.StartsWith("#")) t.color = C(style);
        else { t.color = Color.white; t.fontSharedMaterial = M(style); if (M(style) == null) Debug.LogError("thieu mat " + style); }
        if (role != null) Theme(t, role.Value);
        return t;
    }
    public static T Wrap<T>(this T t) where T : TMP_Text { t.textWrappingMode = TextWrappingModes.Normal; return t; }
    public static T LE<T>(this T c, float h = -1, float w = -1) where T : Component
    {
        LayoutElement e = c.GetComponent<LayoutElement>(); if (e == null) e = c.gameObject.AddComponent<LayoutElement>();
        e.preferredHeight = h; e.preferredWidth = w; if (h >= 0) e.minHeight = h; if (w >= 0) e.minWidth = w;
        return c;
    }
    public static T Lay<T>(this T c, bool vertical, float space, int l = 0, int r = 0, int t = 0, int b = 0, bool fitW = false, bool fitH = false, TextAnchor al = TextAnchor.MiddleCenter, bool ctrl = true) where T : Component
    {
        HorizontalOrVerticalLayoutGroup g = vertical ? c.gameObject.AddComponent<VerticalLayoutGroup>() : (HorizontalOrVerticalLayoutGroup)c.gameObject.AddComponent<HorizontalLayoutGroup>();
        g.spacing = space; g.padding = new RectOffset(l, r, t, b); g.childAlignment = al;
        g.childControlHeight = g.childControlWidth = ctrl; g.childForceExpandHeight = g.childForceExpandWidth = false;
        if (fitW || fitH)
        {
            ContentSizeFitter f = c.gameObject.AddComponent<ContentSizeFitter>();
            if (fitW) f.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            if (fitH) f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
        return c;
    }
    public static Button Click(RectTransform r, Image target, string disabled = null)
    {
        Button b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = target;
        b.navigation = new Navigation { mode = Navigation.Mode.None };
        if (disabled != null) { b.transition = Selectable.Transition.SpriteSwap; b.spriteState = new SpriteState { disabledSprite = S(disabled) }; }
        else b.transition = Selectable.Transition.None;
        Set(r.gameObject.AddComponent<ButtonEffect>(), "button", b);
        return b;
    }
    // nut vien thuoc, tra ve Button, chu la con "Content/Label"
    public static Button B(Transform p, string n, string col, string label, float h = 58, float size = 25, string icon = null)
    {
        RectTransform r = N(p, n);
        Image bg = Bg(r, "btn_" + col, null, "#fff", true);
        Button b = Click(r, bg, "btn_grey");
        RectTransform c = N(r, "Content").Fill(); c.Lay(false, 9);
        if (icon != null) I(c, "Icon", icon).LE(28, 28);
        T(c, "Label", label, size, char.ToUpper(col[0]) + col.Substring(1));
        r.LE(h);
        return b;
    }
    public static TextMeshProUGUI Label(this Button b) => b.transform.Find("Content/Label").GetComponent<TextMeshProUGUI>();
    public static Button Round(Transform p, string n, string spr, string icon, float iconSize)
    {
        RectTransform r = N(p, n);
        Button b = Click(r, Bg(r, spr, null, "#fff", true));
        I(r, "Icon", icon).At(.5f, .5f, 0, 0, iconSize, iconSize);
        return b;
    }
    // dau tron nho o goc, rong theo chu
    public static RectTransform Badge(Transform p, string spr, string text, float ax, float ay, float x, float y, float h, float size)
    {
        RectTransform r = N(p, "Badge").At(ax, ay, x, y, h, h);
        r.pivot = new Vector2(ax, ay); r.anchoredPosition = new Vector2(x, y);
        r.Lay(false, 0, 8, 8, 0, 0, true);
        Bg(r, spr);
        T(r, "Text", text, size, "#fff").LE(h).GetComponent<LayoutElement>().minWidth = h - 16;
        return r;
    }
    // thanh tien do, tra ve phan fill keo bang anchorMax
    public static RectTransform Bar(Transform p, string n, float h, string color, out RectTransform root)
    {
        root = N(p, n); root.LE(h);
        Bg(root, "bar_frame");
        Image area = I(root, "Area", "bar_fill", "#fff", false, false).Fill(-5, -5, -5, -5);
        area.type = Image.Type.Sliced; area.gameObject.AddComponent<Mask>().showMaskGraphic = true;
        RectTransform inner = N(area.transform, "Inner").Fill(8, 8, 8, 8);
        RectTransform f = N(inner, "Fill").Fill(); f.anchorMax = new Vector2(0, 1);
        Image i = I(f, "Color", color == null ? "load_fill" : "white", color ?? "#fff", false, false).Fill();
        if (color == null) i.type = Image.Type.Tiled;
        return f;
    }

    // ---- ghi field ----
    public static void Set(UnityEngine.Object o, string f, object v)
    {
        SerializedObject s = new SerializedObject(o);
        SerializedProperty p = s.FindProperty(f);
        if (p == null) { Debug.LogError(o.GetType().Name + " khong co field " + f); return; }
        Put(p, v); s.ApplyModifiedPropertiesWithoutUndo();
    }
    public static void Sets(UnityEngine.Object o, object anon)
    {
        foreach (PropertyInfo q in anon.GetType().GetProperties()) Set(o, q.Name, q.GetValue(anon));
    }
    static void Put(SerializedProperty p, object v)
    {
        if (v is IList l && !(v is string))
        {
            p.arraySize = l.Count;
            for (int i = 0; i < l.Count; i++) Put(p.GetArrayElementAtIndex(i), l[i]);
            return;
        }
        switch (p.propertyType)
        {
            case SerializedPropertyType.ObjectReference: p.objectReferenceValue = (UnityEngine.Object)v; if (v != null && p.objectReferenceValue == null) Debug.LogError("sai kieu " + p.propertyPath + " " + v); break;
            case SerializedPropertyType.Integer: p.intValue = Convert.ToInt32(v); break;
            case SerializedPropertyType.LayerMask: p.intValue = Convert.ToInt32(v); break;
            case SerializedPropertyType.Enum: p.intValue = Convert.ToInt32(v); break;
            case SerializedPropertyType.Boolean: p.boolValue = (bool)v; break;
            case SerializedPropertyType.Float: p.floatValue = Convert.ToSingle(v); break;
            case SerializedPropertyType.String: p.stringValue = (string)v; break;
            case SerializedPropertyType.Color: p.colorValue = (Color)v; break;
            case SerializedPropertyType.Vector2: p.vector2Value = (Vector2)v; break;
            default:
                foreach (PropertyInfo q in v.GetType().GetProperties())
                {
                    SerializedProperty c = p.FindPropertyRelative(q.Name);
                    if (c == null) Debug.LogError("khong co " + p.propertyPath + "." + q.Name); else Put(c, q.GetValue(v));
                }
                break;
        }
    }
    public static void Mk(string dir) { if (!Directory.Exists(dir)) { Directory.CreateDirectory(dir); AssetDatabase.Refresh(); } }
    public static GameObject Save(Component c, string path)
    {
        Mk(Path.GetDirectoryName(G + path));
        GameObject a = PrefabUtility.SaveAsPrefabAsset(c.gameObject, G + path);
        UnityEngine.Object.DestroyImmediate(c.gameObject);
        return a;
    }
}
