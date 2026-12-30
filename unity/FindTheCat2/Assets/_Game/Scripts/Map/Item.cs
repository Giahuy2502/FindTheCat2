using DG.Tweening;
using MyNamespace;
using UnityEngine;

// Moi vat cham duoc: vat chinh, do phu, chia khoa. Muon doi meo sang con khac chi doi hinh, khong doi code
public class Item : GameUnit
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite popSprite;               // hinh bat ra khi bam, de trong = dung hinh trong canh
    [SerializeField] private Vector2 popOffset;              // tam hinh bat ra lech so voi giua hinh trong canh
    [SerializeField] private Vector2 touchOffset;            // tam cham lech so voi giua hinh, don vi Unity
    [SerializeField] private float touchRadius = 0.3f;
    [SerializeField] private float baseHeight;               // do phu: tu giua hinh xuong toi mat phang no dung

    private Sequence wiggle;

    public int Id { get; private set; }
    public ItemType Type => FoundRule.ToType(Id);
    public bool IsFound { get; private set; }
    public bool IsSpecial => Id == FoundRule.SPECIAL_ID;
    public Sprite PopSprite => popSprite != null ? popSprite : spriteRenderer.sprite;

    // cho hinh bat ra xuat hien, theo toa do the gioi
    public Vector3 PopCenter => TF.parent.TransformPoint(TF.localPosition + (Vector3)popOffset);
    // tam vung cham theo toa do the gioi, vong khoanh va camera dung diem nay
    public Vector3 TouchCenter => TF.parent.TransformPoint(TF.localPosition + (Vector3)touchOffset);
    public float TouchRadius => touchRadius;

    // dua vat ve trang thai chua tim, goi moi lan vao level
    public void OnInit(int id)
    {
        Id = id;
        IsFound = false;
        spriteRenderer.enabled = true;
        StopWiggle();
    }

    // isKeepVisible: Daily giu vat lai va to mau, level thuong thi an di
    public void OnFound(bool isKeepVisible)
    {
        IsFound = true;
        StopWiggle();
        spriteRenderer.enabled = isKeepVisible;
    }

    // vat ngo nguay de goi y khi nguoi choi bi lau
    public void Wiggle()
    {
        StopWiggle();
        Transform visual = spriteRenderer.transform;
        wiggle = DOTween.Sequence().SetLoops(2).SetLink(gameObject);
        wiggle.Append(visual.DOLocalRotate(new Vector3(0f, 0f, 5f), 0.18f)).Join(visual.DOScale(1.06f, 0.18f));
        wiggle.Append(visual.DOLocalRotate(new Vector3(0f, 0f, -5f), 0.22f));
        wiggle.Append(visual.DOLocalRotate(new Vector3(0f, 0f, 3f), 0.23f)).Join(visual.DOScale(1f, 0.23f));
        wiggle.Append(visual.DOLocalRotate(Vector3.zero, 0.27f));
    }

    // dung ngo nguay va dua hinh ve thang
    private void StopWiggle()
    {
        wiggle?.Kill();
        wiggle = null;
        spriteRenderer.transform.localRotation = Quaternion.identity;
        spriteRenderer.transform.localScale = Vector3.one;
    }

    // tra ve pool thi dung ngo nguay
    public override void OnDespawn() => StopWiggle();

    // dat do phu dung tren diem point cua mat phang. Pivot o giua nen phai nang len baseHeight
    public void PlaceOn(Vector3 point) => TF.localPosition = point + Vector3.up * baseHeight;

    // dat thu tu ve, so lon nam tren
    public void SetOrder(int order) => spriteRenderer.sortingOrder = order;
    // doi material, Daily dung de ve den trang
    public void SetMaterial(Material material) => spriteRenderer.sharedMaterial = material;

    // vung cham theo toa do cua Root trong Level
    public HitArea GetArea()
    {
        Vector2 center = TF.localPosition;                    // moi sprite deu co pivot Center
        Vector2 size = Vector2.Scale(spriteRenderer.sprite.bounds.size, TF.localScale);
        return new HitArea
        {
            x = center.x + touchOffset.x, y = center.y + touchOffset.y, radius = touchRadius,
            left = center.x - size.x / 2f, top = center.y - size.y / 2f, width = size.x, height = size.y
        };
    }

#if UNITY_EDITOR
    // nhin thay vung cham ngay trong Scene view khi keo vat
    private void OnDrawGizmosSelected()
    {
        Gizmos.matrix = TF.parent != null ? TF.parent.localToWorldMatrix : Matrix4x4.identity;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(TF.localPosition + (Vector3)touchOffset, touchRadius);
    }
#endif
}
