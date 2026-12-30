using System.Collections.Generic;
using MyNamespace;
using UnityEngine;

// Gan o goc scene LevelX. Khong biet dang la level may, tim, dong ho hay phan thuong.
// Tranh nao can hieu ung rieng thi viet class ke thua Level, dat trong LevelX/Scripts
public class Level : MonoBehaviour
{
    [SerializeField] private Transform root;                 // lat ngang bang scale x = -1
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private List<Item> mainItems;           // thu tu la id trong save: chi them vao cuoi
    [SerializeField] private List<Transform> spots;          // diem tren mat phang de dat do phu, chi them vao cuoi
    [SerializeField] private Item specialItem;               // de trong neu tranh chua co
    [SerializeField] private Sprite specialPicture;          // hinh lon cua vat dac biet, da co vien trang
    private readonly List<Item> items = new List<Item>();
    private readonly List<HitArea> areas = new List<HitArea>();
    private readonly List<bool> founds = new List<bool>();

    public IReadOnlyList<Item> Items => items;
    public Sprite Background => background.sprite;
    public Sprite SpecialPicture => specialPicture;
    public LevelConfig Config { get; private set; }

    // scene vua tai xong thi tu an, nho vay tai truoc level ke tiep ma khong lo ra
    protected virtual void Awake() => gameObject.SetActive(false);

    // bat cac vat can tim va dat do phu theo cau hinh
    public virtual void OnInit(LevelConfig config)
    {
        Config = config;
        gameObject.SetActive(true);
        root.localScale = new Vector3(config.isFlip ? -1f : 1f, 1f, 1f);
        foreach (Item item in mainItems) item.gameObject.SetActive(false);
        foreach (int id in config.itemIds)
        {
            mainItems[id].gameObject.SetActive(true);
            Add(mainItems[id], FoundRule.ToId(ItemType.Main, id));
        }
        bool isSpecial = config.isSpecial && specialItem != null;
        if (specialItem != null) specialItem.gameObject.SetActive(isSpecial);
        if (isSpecial) Add(specialItem, FoundRule.SPECIAL_ID);
        foreach (SpotItem spot in config.spotItems)
        {
            Item item = SimplePool.Spawn<Item>(ToPoolType(spot.type), Vector3.zero, Quaternion.identity);
            item.TF.SetParent(root, false);
            item.PlaceOn(spots[spot.spotId].localPosition);
            Add(item, FoundRule.ToId(spot.type, spot.spotId));
        }
    }

    // do phu muon tu pool phai tra truoc khi scene level bi go
    public virtual void Despawn()
    {
        foreach (Item item in items)
        {
            if (item.Type != ItemType.Main) SimplePool.Despawn(item);
        }
        items.Clear();
        areas.Clear();
        founds.Clear();
        gameObject.SetActive(false);
    }

    // doi material cho nen va cac vat chua tim, Daily dung de ve den trang
    public void SetMaterial(Material material)
    {
        background.sharedMaterial = material;
        foreach (Item item in items)
        {
            if (!item.IsFound) item.SetMaterial(material);
        }
    }

    // tra ve vat trung cham, null neu truot. dpPerUnit: 1 don vi Unity dang rong bao nhieu dp tren man hinh
    public Item FindAt(Vector3 worldPos, float dpPerUnit)
    {
        Vector3 local = root.InverseTransformPoint(worldPos);
        int index = HitRule.FindNearest(areas, founds, local.x, local.y, dpPerUnit);
        return index < 0 ? null : items[index];
    }

    // danh dau vat da tim, vat nay khong nhan cham nua
    public void SetFound(Item item, bool isKeepVisible)
    {
        founds[items.IndexOf(item)] = true;
        item.OnFound(isKeepVisible);
    }

    // type = null: dem moi vat bat buoc (khong tinh chia khoa)
    public int CountLeft(ItemType? type = null)
    {
        int count = 0;
        foreach (Item item in items)
        {
            if (!item.IsFound && (type == null ? item.Type != ItemType.Key : item.Type == type)) count++;
        }
        return count;
    }

    // dua 1 vat vao danh sach can tim cua level
    private void Add(Item item, int id)
    {
        item.OnInit(id);
        item.SetOrder(items.Count + 1);
        items.Add(item);
        areas.Add(item.GetArea());
        founds.Add(false);
    }

    // doi loai do phu sang loai pool tuong ung
    private static PoolType ToPoolType(ItemType type)
    {
        return type == ItemType.SideA ? PoolType.SideA : type == ItemType.SideB ? PoolType.SideB : PoolType.Key;
    }
}
