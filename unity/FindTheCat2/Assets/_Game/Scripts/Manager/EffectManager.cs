using System;
using DG.Tweening;
using MyNamespace;
using UnityEngine;
using Random = UnityEngine.Random;

// Lay hieu ung tu pool va cho chay, khong doi du lieu
public class EffectManager : Singleton<EffectManager>
{
    [Serializable] private struct SparkleSet { public Sprite[] sprites; }
    [Serializable] private struct Praise { public string text; public Sprite icon; public Material material; }

    private const string TWEEN_ID = "EffectManager";         // de huy het viec hen gio khi doi man
    private const int COMBO_STEP = 10;
    private const int TRAIL_COUNT = 11;
    private static readonly int[] NOTES = { 0, 2, 4, 7, 9 };

    [SerializeField] private CameraController cameraController;
    [SerializeField] private RectTransform canvasRect;       // canvas hieu ung
    [SerializeField] private SparkleSet[] sparkleSets;       // moi lan trung chon 1 bo
    [SerializeField] private Praise[] praises;
    [SerializeField] private Material[] comboMaterials;
    [SerializeField] private Material missMaterial;
    [SerializeField] private Material countMaterial;
    private int foundCount;                                  // so vat tim duoc tu luc vao man

    private SoundManager SoundManager => SoundManager.Instance;
    private UIController UIController => UIController.Instance;
    private Vector2 CanvasSize => canvasRect.rect.size;

    // dem lai chuoi khi vao man
    public void OnInit()
    {
        Despawn();
        foundCount = 0;
    }

    // huy cac viec hen gio con sot cua man cu
    public void Despawn() => DOTween.Kill(TWEEN_ID);

    // vat dac biet co man rieng, chi tinh vao chuoi
    public void CountFound() => foundCount++;

    // toan bo hieu ung khi tim duoc 1 vat. isQuiet: dua phep tim ho thi khong khen
    public void PlayFound(Item item, bool isLast, bool isQuiet)
    {
        foundCount++;
        bool isMain = item.Type == ItemType.Main;
        if (isMain) SoundManager.PlayFx(FxID.Call, Random.Range(0.9f, 1.3f));
        SoundManager.PlayFx(FxID.Found, Mathf.Pow(2f, NOTES[foundCount % NOTES.Length] / 12f));

        float unit = 1f / cameraController.WorldPerPixel() * CanvasSize.x / Screen.width;   // 1 don vi Unity rong bao nhieu don vi canvas
        Vector2 seen = (Vector2)item.PopSprite.bounds.size * unit;
        float box = Mathf.Max(seen.x, seen.y);
        float big = Mathf.Min(CanvasSize.x * 0.6f, Mathf.Max(isMain ? 270f : 171f, box * 1.35f));
        Vector2 pos = WorldToCanvas(item.PopCenter);
        Vector2 target = ScreenToCanvas(UIController.GetCountPosition(item.Type));
        Vector2 center = new Vector2(0f, CanvasSize.y * 0.02f);
        Sprite[] sprites = sparkleSets[Random.Range(0, sparkleSets.Length)].sprites;

        Spawn<Flash>(PoolType.Flash).Play(pos, big * 1.4f);
        PlayBurst(sprites, pos, new Vector2(big * 0.56f, big * 0.5f), isLast ? 22 : 15);
        bool isFlip = item.TF.lossyScale.x < 0f;
        ItemType type = item.Type;
        Spawn<FoundFly>(PoolType.FoundFly).Play(item.PopSprite, pos, seen * (big / box), box / big, isFlip, target, isLast ? center : (Vector2?)null, () =>
        {
            UIController.BumpCount(type);
            PlayBurst(sprites, target, new Vector2(54f, 50f), 7);
            SoundManager.PlayFx(FxID.Collect);
        });

        float flyAt = isLast ? FoundFly.LAST_POP_SECOND : FoundFly.POP_SECOND;
        Vector2 from = isLast ? center : pos;
        for (int i = 0; i < TRAIL_COUNT; i++)
        {
            float p = (float)i / TRAIL_COUNT;
            Delay(flyAt + FoundFly.FLY_SECOND * p, () => PlayTrail(sprites, FoundFly.GetArc(from, target, p)));
        }
        if (isLast)
        {
            Delay(0.9f, () => PlayBurst(sprites, center, new Vector2(202f, 180f), 18));
            return;
        }
        PlayWord(pos, big, isQuiet);
    }

    // cham truot: Daily bao mat tim, level thuong chi co tieng nho
    public void PlayMiss(Vector3 worldPos, bool isDaily)
    {
        SoundManager.PlayFx(isDaily ? FxID.Miss : FxID.Tap);
        if (isDaily) Say("Miss!", WorldToCanvas(worldPos) + Vector2.up * 45f, missMaterial, null, 0.7f);
    }

    // so dem nguoc giua man hinh truoc khi vao Daily
    public void PlayCount(string text) => Say(text, new Vector2(0f, CanvasSize.y * 0.15f), countMaterial, null, 0.7f);

    // chu nho goi y huong cua vat dang keu ngoai man hinh
    public void PlayCallText(bool isLeft)
    {
        Say(isLeft ? "< Meow" : "Meow >", new Vector2(isLeft ? -CanvasSize.x : CanvasSize.x, 0f), countMaterial, null, 1.05f);
    }

    // thong bao ngan giua man hinh, vi du tinh nang chua mo
    public void PlayNotice(string text) => Say(text, Vector2.zero, countMaterial, null, 1.3f);

    // hat roi khap man hinh
    public void PlayConfetti(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Sprite[] sprites = sparkleSets[i % sparkleSets.Length].sprites;
            Vector2 pos = new Vector2(Random.Range(-0.5f, 0.5f) * CanvasSize.x, CanvasSize.y * 0.5f + 54f);
            Spawn<Confetti>(PoolType.Confetti).Play(sprites[Random.Range(0, sprites.Length)], pos, CanvasSize.y, Random.Range(32f, 58f));
        }
    }

    // loi khen hoac chuoi lien tiep, dat tren vat, sat mep tren thi dat xuong duoi
    private void PlayWord(Vector2 pos, float big, bool isQuiet)
    {
        bool isTop = pos.y + big * 0.5f + 216f > CanvasSize.y * 0.5f - 202f;
        Vector2 wordPos = isQuiet ? new Vector2(0f, CanvasSize.y * 0.1f) : pos + (isTop ? Vector2.down : Vector2.up) * (big * 0.5f + 108f);
        if (foundCount % COMBO_STEP == 0)
        {
            int step = Mathf.Min(foundCount / COMBO_STEP, comboMaterials.Length);
            UIController.SetCombo(step);
            Say(foundCount + " in a row!", wordPos, comboMaterials[step - 1], null, 1.5f);
            SoundManager.PlayFx(FxID.Combo);
            return;
        }
        if (isQuiet || (foundCount % 4 != 2 && Random.value >= 0.16f)) return;
        Praise praise = praises[Random.Range(0, praises.Length)];
        Say(praise.text, wordPos, praise.material, praise.icon, 1.05f);
    }

    // hien 1 dong chu, giu trong man hinh
    private void Say(string content, Vector2 pos, Material material, Sprite icon, float duration)
    {
        FloatText unit = Spawn<FloatText>(PoolType.FloatText);
        unit.SetContent(content, material, icon);
        float limitX = Mathf.Max(0f, CanvasSize.x * 0.5f - unit.Width * 0.5f - 27f);
        pos.x = Mathf.Clamp(pos.x, -limitX, limitX);
        pos.y = Mathf.Clamp(pos.y, -CanvasSize.y * 0.5f + 338f, CanvasSize.y * 0.5f - 248f);
        unit.Play(pos, duration);
    }

    // vong hat nam tren vien hinh bau duc co ban kinh radius
    private void PlayBurst(Sprite[] sprites, Vector2 pos, Vector2 radius, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            float angle = Mathf.PI * 2f * (i + Random.value * 0.6f) / amount;
            Vector2 way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 drift = new Vector2(way.x * Random.Range(36f, 86f), way.y * Random.Range(32f, 72f));
            Vector2 at = pos + Vector2.Scale(way, radius) * Random.Range(1f, 1.22f);
            Spawn<Sparkle>(PoolType.Sparkle).PlayBurst(sprites[Random.Range(0, sprites.Length)], at, drift, Random.Range(34f, 72f));
        }
    }

    // hai hat roi lai tren duong bay
    private void PlayTrail(Sprite[] sprites, Vector2 pos)
    {
        for (int i = 0; i < 2; i++)
        {
            Vector2 at = pos + new Vector2(Random.Range(-29f, 29f), Random.Range(-29f, 29f));
            Spawn<Sparkle>(PoolType.Sparkle).PlayTrail(sprites[Random.Range(0, sprites.Length)], at, Random.Range(25f, 54f));
        }
    }

    // hen 1 viec, doi man thi tu huy
    private void Delay(float time, TweenCallback action) => DOVirtual.DelayedCall(time, action).SetId(TWEEN_ID);

    // lay 1 hieu ung tu pool
    private static T Spawn<T>(PoolType type) where T : GameUnit => SimplePool.Spawn<T>(type, Vector3.zero, Quaternion.identity);

    // doi diem trong canh sang toa do canvas hieu ung
    private Vector2 WorldToCanvas(Vector3 worldPos) => ScreenToCanvas(cameraController.WorldToScreen(worldPos));

    // doi diem man hinh sang toa do canvas hieu ung
    private Vector2 ScreenToCanvas(Vector2 screenPos)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, null, out Vector2 pos);
        return pos;
    }
}
