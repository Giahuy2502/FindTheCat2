# Plan chuyển demo sang Unity

Mục tiêu: dựng bản Unity chơi giống demo web, với bộ khung đủ sạch để làm code base lâu dài. Đây là bản thiết kế, **chưa viết code nào trong `unity/`**.

- Cách chơi, con số, giao diện lấy từ demo (`concepts/demo/src`).
- Cách tổ chức code lấy từ repo Bridge-Race: manager gọi nhau trực tiếp, `OnInit()` / `Despawn()`, `SimplePool`, `UIManager` / `UICanvas`.
- Code trong file này đã biên dịch thử bằng thư viện Unity 6000.3.28f1, nhưng **chưa chạy trong Unity**. Riêng phần luật level và vùng chạm đã chạy thử và khớp demo (mục 14).

---

## 1. Đã chốt và cần chốt

**Bạn đã chọn**

- Vật cần tìm gọi chung là `Item`, không gọi là Cat, để sau này đổi sang con khác.
- Mỗi level một thư mục riêng, file chính là scene `LevelX.unity`, nạp bằng **Addressables**.
- Trước mỗi hàm có một dòng comment, tiếng Việt không dấu.
- Mọi sprite có pivot Center.
- Unity **6000.3.28f1**, bản bạn đã dùng để tạo `unity/FindTheCat2`.

**Cần bạn chốt**

| # | Câu hỏi | Mình đề nghị | Vì sao |
|---|---|---|---|
| 1 | Thư viện chuyển động | **DOTween** (bản miễn phí) | Mèo bật ra, bay cong, nảy, popup đều có nhiều chặng. Bạn cần tự tải từ Asset Store |
| 2 | Chỗ đặt project | Repo **riêng, private** | Repo hiện tại public, đưa project vào là ai cũng tải được tranh |
| 3 | Ảnh nền nét hơn | Làm game bằng ảnh 1254 px trước, thay sau | Thay ảnh không phải sửa code, nhưng phải thay trước khi phát hành |

**Level và tranh là hai số khác nhau.** `level` là số người chơi thấy, tăng mãi. `mapId` là số thư mục chứa tranh, hiện có 1 đến 10. Level 1 đến 10 dùng đúng thư mục cùng số. Từ level 11 quay vòng các thư mục đó, có lúc lật ngang và đổi chỗ đồ phụ. Vì vậy chỉ cần 10 scene, không phải mỗi level một scene.


---

## 2. Năm nguyên tắc của code base

1. **Một việc chỉ có một chỗ làm.** Tìm được vật, dù do chạm tay hay đũa phép, đều đi qua `LevelManager.OnItemFound()`. Được nhận chạm hay không chỉ hỏi `GameManager.IsPlaying`.
2. **Luật tách khỏi hình.** Luật sinh level, vùng chạm, quà là class C# thuần, không dùng `UnityEngine`, nên thử được mà không cần mở scene.
3. **Con số nằm trong ScriptableObject.** Muốn cân bằng lại game thì sửa trong Inspector, không sửa code.
4. **Lưu trước, diễn sau.** Cộng quà và lưu xong mới hiện popup. Tắt app giữa hiệu ứng không mất gì.
5. **Ai tạo thì người đó dọn.** Mỗi `OnInit()` có `Despawn()` đi kèm. Vật lấy từ pool phải trả về và nhả ảnh ra.

---

## 3. Bức tranh tổng thể

```
                        GameManager
             trạng thái game, đổi màn, thắng / thua
              |                |                |
        LevelManager       DataManager      UIController ---- UIManager ---- UICanvas
        luật trong màn     save, tải level  khi nào hiện gì   mở / đóng      18 màn và popup
              |                |
     +--------+-------+     PlayerData
     |        |       |     LevelSlot (Addressables)
   Level   Camera   InputManager
     |     Controller   chạm / kéo / zoom
   Item

  LevelManager gọi thêm:  HelpManager     kính lúp, đũa phép, mèo tự kêu
                          RewardManager   hộp quà, chìa khóa, nhiệm vụ, Daily, vòng quay
                          EffectManager   mèo bay, sao, chữ, pháo giấy
                          TutorialManager hướng dẫn level 1
  Ai cũng gọi được:       SoundManager, AdsManager
```

**Chiều gọi:** trên gọi xuống dưới. Phần dưới chỉ gọi ngược lên ở ba chỗ:

- `InputManager` gọi `LevelManager.OnTap()`.
- `LevelManager` gọi `GameManager.OnEndGame()`.
- Canvas gọi manager khi người chơi bấm nút.

`Level`, `Item`, `CameraController` không gọi manager nào, nên dùng lại được cho Daily, màn thử trong Editor hoặc game khác.

### Mỗi lớp lo gì và không lo gì

| Lớp | Lo | Không lo |
|---|---|---|
| `GameManager` | `GameState`, vào level, về Home, thắng, thua, hồi sinh | Đếm mèo, tính quà |
| `LevelManager` | Chạm trúng hay trượt, tim, đồng hồ, khôi phục ván dở | Vẽ, phát tiếng, mở popup |
| `Level` | Bật vật cần tìm, đặt đồ phụ, tìm vật tại điểm chạm, đếm còn lại | Level số mấy, thường hay Daily |
| `DataManager` | Giữ `PlayerData`, tải và trả level, ghi save | Quyết định cộng bao nhiêu quà |
| `RewardManager` | Mọi thứ cộng vào save: hint, chìa khóa, hộp quà, nhiệm vụ, album | Hiện popup |
| `HelpManager` | Kính lúp, đũa phép, mèo kêu khi bí | Trừ và lưu hint (nhờ `RewardManager`) |
| `EffectManager` | Lấy hiệu ứng từ pool và cho chạy | Đổi dữ liệu |
| `UIController` | Thứ tự hiện canvas, chuỗi popup ở Home | Tạo hay hủy canvas |
| `UIManager` | Tạo, mở, đóng canvas, biết có popup nào đang mở | Biết canvas đó để làm gì |
| `InputManager` | Phân biệt chạm, kéo, chụm hai ngón | Biết đã chạm trúng con gì |

---

## 4. Cây thư mục

```
Assets/_Game
├── Levels              Mỗi tranh một thư mục
│   ├── Level1
│   │   ├── Level1.unity         đánh dấu Addressable, địa chỉ "Level1"
│   │   ├── Textures             nền, hình các vật, SpriteAtlas
│   │   ├── Fx, Scripts, Spine   chỉ tạo khi level đó cần
│   │   └── level_import.json    tọa độ lấy từ demo
│   ├── Level2 ... Level10
├── Art                 Tranh dùng chung: UI, hạt sao, bát, cá, chìa khóa, ảnh nhỏ
├── Audio, Fonts, Materials, Shaders
├── Extensions
│   ├── Singleton.cs
│   ├── Pooling         GameUnit, PoolControl, SimplePool
│   └── UIManager       UICanvas, UIManager
├── Prefabs             bát, cá, chìa khóa, hiệu ứng
├── Resources/UI        CanvasGamePlay.prefab ...   (tên trùng tên class)
├── ScriptableObject    MapDataSO, HelpConfigSO, RewardConfigSO, DailyConfigSO,
│                       AlbumDataSO, AdsConfigSO, SoundDataSO
├── Scenes              Game.unity   (luôn mở: manager, camera, UI. Level mở chồng lên)
├── Scripts
│   ├── MyNamespace.cs  enum và hằng số
│   ├── PlayerData.cs
│   ├── CameraController.cs
│   ├── Rule            LevelRule, SeededPick, HitRule, FoundRule   (C# thuần)
│   ├── Manager         GameManager, LevelManager, DataManager, LevelSlot, UIController,
│   │                   InputManager, HelpManager, RewardManager, EffectManager,
│   │                   TutorialManager, SoundManager, AdsManager
│   ├── Map             Level, Item
│   ├── Effect          FoundFly, Sparkle, FloatText, Confetti, HintRing
│   └── UI              Canvas...
├── Editor              LevelImporter, LevelValidator, menu test
└── Tests               so luật với demo
```

- **Thư mục `LevelX` không được trỏ sang thư mục level khác.** Thứ gì hai level cùng dùng thì đưa ra `Art`. Vi phạm là tải một level kéo theo cả level kia.
- **Bốn asmdef:** `Game.Runtime` đặt ở gốc `_Game` nên bao luôn `Levels/LevelX/Scripts`. `Game.Rule` (tắt tham chiếu engine), `Game.Editor`, `Game.Tests` đặt trong thư mục của chúng.
- Enum dùng trong luật (`ItemType`, `LevelMode`, `DailyMode`) nằm ở asmdef Rule, vẫn chung namespace `MyNamespace`.

### Quy tắc ảnh

- **Mọi sprite có pivot Center**, kể cả UI, hiệu ứng, bát, cá, chìa khóa. `LevelImporter` tự đặt, và một `AssetPostprocessor` trong Editor đặt cho mọi ảnh mới kéo vào `_Game`, nên không phải chỉnh tay.
- Vật cần đứng trên mặt phẳng thì bù bằng `baseHeight` của `Item`, không đổi pivot.
- Vật cần xoay hay nảy quanh chân (mèo ngọ nguậy) thì đặt hình trong một object con rồi xoay object cha.

### Quy tắc viết code

- **Trước mỗi hàm có một dòng comment** nói hàm đó dùng làm gì, tiếng Việt không dấu.
- Comment nói *dùng để làm gì* hoặc *vì sao*, không đọc lại tên hàm.
- Tên class, biến, prefab dùng từ chung (`Item`, `Main`, `SideA`), không dùng tên con vật hay món đồ.

---

## 5. Lớp nền

### 5.1 Singleton

```csharp
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null) instance = FindAnyObjectByType<T>();
            if (instance == null) Debug.LogError(typeof(T).Name + " chua co trong scene");
            return instance;
        }
    }
}
```

Không tự tạo object khi thiếu. Object tự tạo sẽ trống hết các ô kéo thả trong Inspector, rồi báo lỗi ở một chỗ khác rất khó tìm. Mọi manager đặt sẵn trong `Game.unity`.

### 5.2 Pool

```csharp
public class GameUnit : MonoBehaviour
{
    [SerializeField] private PoolType poolType;
    private Transform tf;

    public PoolType PoolType => poolType;
    public bool IsSpawned { get; set; }   // chi Pool duoc ghi
    public Transform TF
    {
        get
        {
            if (tf == null) tf = transform;
            return tf;
        }
    }

    // Pool goi khi thu hoi: dung tween, coroutine, invoke cua chinh minh o day
    public virtual void OnDespawn()
    {
    }
}
```

```csharp
public static class SimplePool
{
    private static readonly Dictionary<PoolType, Pool> pools = new Dictionary<PoolType, Pool>();

    // xoa pool cu khi bam Play trong Editor ma tat Domain Reload
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => pools.Clear();

    // tao san mot so object cho pool, PoolControl goi luc mo game
    public static void PreLoad(GameUnit prefab, int amount, Transform parent)
    {
        pools[prefab.PoolType] = new Pool(prefab, amount, parent);
    }

    // lay 1 object tu pool ra dung
    public static T Spawn<T>(PoolType poolType, Vector3 pos, Quaternion rot) where T : GameUnit
    {
        if (pools.TryGetValue(poolType, out Pool pool)) return pool.Spawn(pos, rot) as T;
        Debug.LogError(poolType + " chua PreLoad");
        return null;
    }

    // tra 1 object ve pool
    public static void Despawn(GameUnit unit)
    {
        if (unit != null && pools.TryGetValue(unit.PoolType, out Pool pool)) pool.Despawn(unit);
    }

    // thu tat ca object dang dung ve pool, goi khi doi man
    public static void CollectAll()
    {
        foreach (Pool pool in pools.Values) pool.Collect();
    }
}

public class Pool
{
    private readonly GameUnit prefab;
    private readonly Transform parent;
    private readonly Stack<GameUnit> inActives = new Stack<GameUnit>();
    private readonly List<GameUnit> actives = new List<GameUnit>();

    // tao pool moi va tao san amount object
    public Pool(GameUnit prefab, int amount, Transform parent)
    {
        this.prefab = prefab;
        this.parent = parent;
        for (int i = 0; i < amount; i++) inActives.Push(Create());
    }

    // tao them 1 object moi, dang tat
    private GameUnit Create()
    {
        GameUnit unit = UnityEngine.Object.Instantiate(prefab, parent);
        unit.gameObject.SetActive(false);
        return unit;
    }

    // lay object dang ranh, het thi tao them
    public GameUnit Spawn(Vector3 pos, Quaternion rot)
    {
        GameUnit unit = inActives.Count > 0 ? inActives.Pop() : Create();
        unit.TF.SetPositionAndRotation(pos, rot);
        unit.IsSpawned = true;
        unit.gameObject.SetActive(true);
        actives.Add(unit);
        return unit;
    }

    // tat object va dua ve danh sach ranh
    public void Despawn(GameUnit unit)
    {
        if (!unit.IsSpawned) return;      // goi 2 lan cung khong sao
        unit.IsSpawned = false;
        unit.OnDespawn();
        unit.gameObject.SetActive(false);
        unit.TF.SetParent(parent, false);                // roi khoi level, neu khong se bi huy theo level
        actives.Remove(unit);
        inActives.Push(unit);
    }

    // thu het object dang dung cua pool nay
    public void Collect()
    {
        for (int i = actives.Count - 1; i >= 0; i--) Despawn(actives[i]);
    }
}
```

- Trả một vật hai lần không sao, nhờ `IsSpawned`.
- `OnDespawn()` là chỗ dừng tween và nhả ảnh. Quên dừng tween là lỗi hay gặp nhất: vật đã về pool mà vẫn tự di chuyển.
- `PoolControl` như Bridge-Race: gắn prefab và số lượng trong Inspector, gọi `PreLoad` trong `Awake`.

| PoolType | Chuẩn bị sẵn | Căn cứ |
|---|---|---|
| `SideA`, `SideB` | 10 mỗi loại | Level 5 có 10 bát, nhiều nhất hiện nay |
| `Key` | 3 | |
| `FoundFly` | 8 | Bấm nhanh liên tiếp |
| `Sparkle` | 120 | Mỗi lần trúng khoảng 45 hạt, vài lần chồng nhau |
| `FloatText` | 6 | |
| `Confetti` | 60 | Màn thắng |
| `HintRing` | 2 | |

### 5.3 UI

```csharp
public class UICanvas : MonoBehaviour
{
    [SerializeField] private RectTransform safeArea;     // khung chua nut bam, nen thi tran man hinh
    [SerializeField] private bool isPopup = false;       // popup dang mo thi level tam dung
    [SerializeField] private bool isDestroyOnClose = false;

    public bool IsPopup => isPopup;
    public bool IsOpened => gameObject.activeSelf;

    // goi truoc khi hien
    public virtual void Setup()
    {
        ApplySafeArea();
    }

    // hien canvas va dua len tren cung
    public virtual void Open()
    {
        CancelInvoke(nameof(CloseDirectly));             // dang hen dong ma mo lai thi bo hen cu
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }

    // dong canvas sau time giay, 0 la dong ngay
    public virtual void Close(float time)
    {
        if (time <= 0f) CloseDirectly();
        else Invoke(nameof(CloseDirectly), time);
    }

    // dong canvas ngay lap tuc
    public virtual void CloseDirectly()
    {
        CancelInvoke(nameof(CloseDirectly));
        if (isDestroyOnClose) Destroy(gameObject);
        else gameObject.SetActive(false);
    }

    // nut Back cua Android, canvas nao khong cho dong thi override
    public virtual void OnBackButton()
    {
        if (isPopup) Close(0f);
    }

    // chua tai tho va thanh dieu huong cua may
    private void ApplySafeArea()
    {
        if (safeArea == null) return;
        Rect area = Screen.safeArea;
        safeArea.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
        safeArea.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
        safeArea.offsetMin = Vector2.zero;
        safeArea.offsetMax = Vector2.zero;
    }
}
```

```csharp
public class UIManager : Singleton<UIManager>
{
    [SerializeField] private Transform parent;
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
            canvas = Instantiate(Resources.Load<T>(Variables.UI_PATH + typeof(T).Name), parent);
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

    // dong tat ca canvas dang mo
    public void CloseAll()
    {
        foreach (UICanvas canvas in canvases.Values)
        {
            if (canvas != null && canvas.IsOpened) canvas.CloseDirectly();
        }
    }
}
```

- Tên prefab trùng tên class, nên mỗi canvas chỉ nạp khi mở lần đầu, không nạp cả 18 canvas lúc mở game.
- `isPopup` đánh dấu trong Inspector. Có popup nào mở thì `GameManager.IsPlaying` là false: ngừng nhận chạm, ngừng đồng hồ Daily.

**Vì sao không dùng `GameState.Pause` như Bridge-Race:** game này có popup chồng popup (Settings, rồi hỏi chơi lại, rồi quảng cáo). Nếu mỗi popup tự ghi "tạm dừng" rồi tự trả lại trạng thái cũ, đóng sai thứ tự là game kẹt. Hỏi thẳng "có popup nào đang mở không" thì không kẹt được.

---

## 6. Dữ liệu

### 6.1 Ba loại, để riêng

| Loại | Ở đâu | Ví dụ | Ai sửa |
|---|---|---|---|
| Nội dung | Thư mục `Levels/LevelX`, `AlbumDataSO` | Vị trí từng vật, tên album | Tool import, rồi sửa tay trong scene |
| Cân bằng | `MapDataSO`, `RewardConfigSO`... | Level 5 có 10 bát, 9 chìa đổi 2 hint | Bạn, trong Inspector |
| Người chơi | `PlayerSaveData` | Đang ở level 7, còn 4 hint | Game |

### 6.2 Scene của một level

```
Level1.unity
└── Level                     component Level (hoặc class con riêng của level đó)
    └── Root                  lật ngang bằng scale x = -1
        ├── Background
        ├── MainItems         Item_00, Item_01 ...   mỗi con một component Item
        ├── Spots             Spot_00, Spot_01 ...   điểm trống trên mặt phẳng để đặt đồ phụ
        └── Fx                nếu có
```

Mở scene ra là thấy cả bức tranh, kéo con nào thì con đó đổi chỗ, chọn vào thấy vòng chạm màu xanh. Bát, cá, chìa khóa không nằm sẵn trong scene, vì mỗi lần chơi đặt một chỗ khác. Chúng lấy từ pool và đặt vào `Spots`.

**Quy tắc cho scene level**

- Chỉ có đúng một object gốc là `Level`. **Không để Camera, AudioListener, EventSystem, Canvas hay manager** trong đó, vì `Game.unity` đã có, để hai cái là chạy sai.
- Không thêm scene level vào danh sách Build Settings. Chỉ `Game.unity` nằm ở đó, level đi qua Addressables.
- Script trong scene level không kéo thả được object của `Game.unity`. Cần gì thì để `LevelManager` truyền vào hoặc gọi manager.
- Level vừa tải xong tự ẩn trong `Awake`, chỉ hiện khi `OnInit` chạy.

**Bấm Play ngay khi đang mở scene level:** một script Editor đặt `EditorSceneManager.playModeStartScene` là `Game.unity` và nhớ số level đang mở, nên Unity chạy game thật và vào thẳng level đó. Không cần đặt camera tạm vào level để thử.

Thứ tự trong `mainItems` và `spots` là id lưu trong save, nên **chỉ thêm vào cuối, không đổi thứ tự, không xóa giữa chừng**.

### 6.3 Cấu hình level

`LevelConfig` là kết quả đã tính xong của một level: dùng tranh nào, bật vật nào, đồ phụ nằm đâu.

```csharp
// Du lieu 1 level da tinh xong. Level.OnInit chi doc cai nay, khong biet level thu may hay Daily
public class LevelConfig
{
    public MyNamespace.LevelMode mode;
    public int level;
    public int mapId;         // so cua thu muc LevelX chua tranh
    public bool isFlip;
    public bool isHard;
    public List<int> itemIds = new List<int>();
    public List<SpotItem> spotItems = new List<SpotItem>();
}

public struct SpotItem
{
    public MyNamespace.ItemType type;
    public int spotId;
    // tao 1 do phu dat tai cho spotId
    public SpotItem(MyNamespace.ItemType type, int spotId) { this.type = type; this.spotId = spotId; }
}

// 1 dong trong bang level dat tay (level 1 den 10)
[Serializable]
public class LevelEntry
{
    public int mapId;
    public int[] itemIds;      // de trong = lay het vat chinh trong level
    public int sideACount;
    public int sideBCount;
    public bool isHard;
    public bool isFlip;
}
```

```csharp
[CreateAssetMenu(fileName = "MapDataSO", menuName = "Game/MapDataSO")]
public class MapDataSO : ScriptableObject
{
    [Serializable] private struct MapInfo { public int mapId; public int itemCount; public int spotCount; }

    [SerializeField] private List<LevelEntry> levels;        // level dat tay, tu 1
    [SerializeField] private List<int> loopMaps;             // tranh dung lai khi het level dat tay
    [SerializeField] private List<MapInfo> mapInfos;         // tool dien, khong tro toi scene level
    [SerializeField] private int keyFromLevel = 6;
    [SerializeField] private int keyPerLevel = 3;

    // tao cau hinh cho level thuong
    public LevelConfig GetNormal(int level)
    {
        LevelEntry entry = LevelRule.GetEntry(level, levels, loopMaps);
        MapInfo info = GetInfo(entry.mapId);
        int keyCount = level >= keyFromLevel ? keyPerLevel : 0;
        return LevelRule.GetNormal(level, entry, info.itemCount, info.spotCount, keyCount);
    }

    // tao cau hinh cho Daily cua ngay date
    public LevelConfig GetDaily(DateTime date, int itemAmount)
    {
        int mapId = loopMaps[date.Day % loopMaps.Count];
        return LevelRule.GetDaily(date.Month, date.Day, mapId, itemAmount, GetInfo(mapId).itemCount);
    }

    // lay so vat va so cho dat do cua 1 tranh
    private MapInfo GetInfo(int mapId) => mapInfos.Find(info => info.mapId == mapId);
}
```

`MapDataSO` chỉ giữ con số, **không kéo hình hay vật của level vào đây**. Kéo vào thì Unity gói chúng vào bản chính, và Addressables thành vô nghĩa.

`loopMaps` là danh sách tranh dùng lại từ level 11, để riêng nên thêm thư mục mới không làm đổi level của người đang chơi. Để giống demo thì điền `1, 3, 2, 4, 5, 6, 7, 8, 9, 10`.

| `ItemType` | Hiện là |
|---|---|
| `Main` | Mèo |
| `SideA` | Bát |
| `SideB` | Cá đồ chơi |
| `Key` | Chìa khóa |

### 6.4 Luật sinh level

```csharp
// Bo sinh so giong het demo, cung seed thi moi may ra cung ket qua. Khong dung UnityEngine.Random
public static class SeededPick
{
    // tron 0..length-1 theo seed roi lay count so dau
    public static List<int> Pick(int count, int length, int seed)
    {
        long state = seed * 7919L + 13;
        // sinh so tiep theo trong khoang 0 den 1
        double Next() { state = state * 16807 % 2147483647; return state / 2147483647.0; }

        List<int> ids = new List<int>(length);
        for (int i = 0; i < length; i++) ids.Add(i);
        for (int i = 0; i < 40; i++) Next();
        for (int i = length - 1; i > 0; i--)
        {
            int j = (int)Math.Floor(Next() * (i + 1));
            (ids[i], ids[j]) = (ids[j], ids[i]);
        }
        return ids.GetRange(0, Math.Min(count, length));
    }
}
```

```csharp
public static class LevelRule
{
    public const int HARD_STEP = 5;

    // level trong bang thi doc bang, het bang thi quay vong cac tranh trong loopMaps
    public static LevelEntry GetEntry(int level, IReadOnlyList<LevelEntry> table, IReadOnlyList<int> loopMaps)
    {
        if (level <= table.Count) return table[level - 1];
        bool isHard = level % HARD_STEP == 0;
        bool isOdd = level % 2 == 1;
        return new LevelEntry
        {
            mapId = loopMaps[level * 3 % loopMaps.Count],
            isFlip = level / 3 % 2 == 1,
            isHard = isHard,
            sideACount = isHard || isOdd ? 6 : 0,
            sideBCount = isHard ? 6 : isOdd ? 0 : 8
        };
    }

    // tao cau hinh level thuong: vat nao, do phu nam cho nao
    public static LevelConfig GetNormal(int level, LevelEntry entry, int itemCount, int spotCount, int keyCount)
    {
        LevelConfig config = new LevelConfig
        {
            mode = MyNamespace.LevelMode.Normal, level = level,
            mapId = entry.mapId, isFlip = entry.isFlip, isHard = entry.isHard
        };
        bool isAllItems = entry.itemIds == null || entry.itemIds.Length == 0;
        config.itemIds.AddRange(isAllItems ? SeededPick.Pick(itemCount, itemCount, level) : entry.itemIds);

        int total = entry.sideACount + entry.sideBCount + keyCount;
        List<int> spots = SeededPick.Pick(total, spotCount, level + 50);
        for (int i = 0; i < spots.Count; i++)
        {
            MyNamespace.ItemType type = i < entry.sideACount ? MyNamespace.ItemType.SideA
                : i < entry.sideACount + entry.sideBCount ? MyNamespace.ItemType.SideB : MyNamespace.ItemType.Key;
            config.spotItems.Add(new SpotItem(type, spots[i]));
        }
        return config;
    }

    // month tinh tu 1 den 12
    public static LevelConfig GetDaily(int month, int day, int mapId, int itemAmount, int itemCount)
    {
        LevelConfig config = new LevelConfig
        {
            mode = MyNamespace.LevelMode.Daily, level = day,
            mapId = mapId, isFlip = day % 2 == 1
        };
        config.itemIds.AddRange(SeededPick.Pick(itemAmount, itemCount, (month - 1) * 40 + day + 99));
        return config;
    }
}
```

Dùng bộ sinh số riêng vì `UnityEngine.Random` không cho ra cùng kết quả với demo. Cùng level thì mọi máy, mọi lần mở đều giống nhau, nên save chỉ cần lưu số thứ tự vật.

### 6.5 Các file cấu hình còn lại

Con số lấy từ `CFG` trong `game.js`:

| SO | Giá trị ban đầu |
|---|---|
| `HelpConfigSO` | Mèo tự kêu sau 16 giây không tìm thêm được, khi còn từ 8 vật trở xuống. Đũa phép từ level 8, khi còn từ 5 vật trở xuống, tìm hộ 3, một lần mỗi level, level phải có ít nhất 15 vật |
| `RewardConfigSO` | Hint ban đầu 4. Hộp quà: 3 level đầu tiên, sau đó mỗi 5 level, tặng 2 hint (xem quảng cáo x3). Chìa khóa: 3→1, 6→1, 9→2, 15→3, sau đó mỗi mốc thêm 9 chìa, thưởng 2. Nhiệm vụ ngày: 3 level, 60 mèo, thắng 1 Daily, thưởng 3. Vòng quay: 6 lượt mỗi ngày, lượt đầu miễn phí, ô 6-1-3-1-4-2-2-1 |
| `DailyConfigSO` | Easy 18 mèo 180 giây, Normal 26 mèo 120 giây, 3 tim, hồi sinh +30 giây và +1 tim |
| `AdsConfigSO` | Quảng cáo giữa level: **tắt**, vì demo không có |
| Mốc mở tính năng | Vòng quay 2, Daily 3, chìa khóa 6, nhiệm vụ 9 |

---

## 7. Luồng game

```
OnMain ---Play---> Loading ---sẵn sàng---> Playing ---đủ vật---> EndGame ---> OnMain
  ^                                         |   ^                  |
  +------------------Home-------------------+   +----Revive--------+ (Daily thua)
```

```csharp
public class GameManager : Singleton<GameManager>
{
    private GameState gameState = GameState.OnMain;
    private Coroutine playRoutine;

    private LevelManager LevelManager => LevelManager.Instance;
    private DataManager DataManager => DataManager.Instance;
    private UIController UIController => UIController.Instance;
    private UIManager UIManager => UIManager.Instance;

    // cho duy nhat quyet dinh co nhan cham, chay dong ho va goi y hay khong
    public bool IsPlaying => gameState == GameState.Playing && !UIManager.IsAnyPopupOpened();
    // lay trang thai game hien tai
    public GameState GetGameState() => gameState;

    // cai dat chung va doc save truoc khi moi thu chay
    private void Awake()
    {
        Application.targetFrameRate = 60;
        DataManager.PlayerData.LoadData();
    }

    // quyet dinh vao Home hay vao thang level 1
    private void Start()
    {
        if (DataManager.PlayerData.Save.isTutorialDone) GoHome();
        else PlayGame();                                      // lan dau vao thang level 1
    }

    // choi level hien tai cua nguoi choi, nut Play goi vao day
    public void PlayGame() => Play(DataManager.MapDataSO.GetNormal(DataManager.PlayerData.Save.level));

    // vao 1 man theo cau hinh, dung chung cho level thuong va Daily
    public void Play(LevelConfig config)
    {
        if (playRoutine != null) StopCoroutine(playRoutine);
        playRoutine = StartCoroutine(CoPlay(config));
    }

    // bo man dang choi va ve Home
    public void GoHome()
    {
        if (playRoutine != null) StopCoroutine(playRoutine);
        gameState = GameState.OnMain;
        LevelManager.Despawn();
        UIController.ShowHome();
    }

    // LevelManager goi khi du vat, het tim hoac het gio
    public void OnEndGame(bool isWin)
    {
        if (gameState != GameState.Playing) return;
        gameState = GameState.EndGame;
        if (isWin) UIController.ShowWin(LevelManager.Config);
        else UIController.ShowFail(LevelManager.Config);
    }

    // xem xong quang cao o CanvasFail
    public void Revive()
    {
        LevelManager.AddRevive();
        gameState = GameState.Playing;
    }

    // trinh tu vao man: che, don level cu, tai level moi, mo ra
    private IEnumerator CoPlay(LevelConfig config)
    {
        gameState = GameState.Loading;
        yield return UIController.CoCover();                  // che man hinh
        LevelManager.Despawn();
        Level level = null;
        yield return DataManager.CoLoadLevel(config.mapId, UIController.UpdateLoading, result => level = result);
        if (level == null)
        {
            GoHome();
            UIController.ShowLoadFail();                      // cho nguoi choi thu lai, khong de ket man che
            yield break;
        }
        LevelManager.OnInit(config, level);
        UIController.ShowGamePlay(config);
        yield return UIController.CoUncover();
        if (config.mode == LevelMode.Daily) yield return UIController.CoCountDown();
        gameState = GameState.Playing;
        LevelManager.OnStart();
    }
}
```

**Chỗ dễ sai đã tính trước**

- Bấm Home khi level đang tải dở: coroutine bị dừng, phần tải vẫn chạy nốt và dùng lại khi bấm Play.
- Tải lỗi (mất mạng, thiếu file): về Home và báo thử lại, không kẹt ở màn che.
- Bấm Play hai lần: coroutine cũ bị dừng.
- Hết giờ đúng lúc tìm con cuối: `OnEndGame` chỉ nhận khi đang `Playing`, nên chỉ kết quả đến trước được tính.
- Level cũ phải `Despawn()` trước khi gỡ scene, để trả đồ phụ về pool.

### Tải level

```csharp
// Giu 1 scene level da tai tu Addressables. Quy tac: moi Load phai co dung 1 Unload, nen gom ca hai vao day
public class LevelSlot
{
    private int mapId;                                 // 0 = dang trong
    private AsyncOperationHandle<SceneInstance> handle;

    public bool IsDone => handle.IsDone;
    public float Progress => handle.PercentComplete;

    // kiem tra o nay co dang giu tranh id khong
    public bool IsMap(int id) => mapId == id && mapId != 0;

    // bat dau tai scene level chong len Game.unity, dang giu level khac thi tu tra level cu
    public void Load(int id)
    {
        if (IsMap(id)) return;
        Unload();
        mapId = id;
        handle = Addressables.LoadSceneAsync(Variables.LEVEL_ADDRESS + id, LoadSceneMode.Additive);
    }

    // go scene va giai phong bo nho. Dang tai do thi doi tai xong moi go
    public void Unload()
    {
        if (mapId == 0) return;
        AsyncOperationHandle<SceneInstance> old = handle;
        mapId = 0;
        handle = default;
        if (old.IsDone) UnloadScene(old);
        else old.Completed += UnloadScene;
    }

    // nhan level da tai san tu o khac, o kia thanh trong
    public void TakeFrom(LevelSlot other)
    {
        Unload();
        mapId = other.mapId;
        handle = other.handle;
        other.mapId = 0;
        other.handle = default;
    }

    // tim component Level o goc scene, tra ve null neu tai loi
    public Level GetLevel()
    {
        if (handle.Status != AsyncOperationStatus.Succeeded) return null;
        foreach (GameObject root in handle.Result.Scene.GetRootGameObjects())
        {
            if (root.TryGetComponent(out Level level)) return level;
        }
        return null;
    }

    // tai thanh cong thi go scene, tai loi thi chi can tra handle
    private static void UnloadScene(AsyncOperationHandle<SceneInstance> old)
    {
        if (old.Status == AsyncOperationStatus.Succeeded) Addressables.UnloadSceneAsync(old);
        else Addressables.Release(old);
    }
}
```

```csharp
public class DataManager : Singleton<DataManager>
{
    [SerializeField] private MapDataSO mapDataSO;
    private readonly PlayerData playerData = new PlayerData();
    private readonly LevelSlot currentSlot = new LevelSlot();
    private readonly LevelSlot nextSlot = new LevelSlot();
    private Level currentLevel;

    public PlayerData PlayerData => playerData;
    public MapDataSO MapDataSO => mapDataSO;
    public Level CurrentLevel => currentLevel;

    // goi trong luc hien man thang: tai truoc tranh ke tiep, scene do tu an cho toi khi duoc choi
    public void PreloadLevel(int mapId)
    {
        if (currentSlot.IsMap(mapId)) return;
        nextSlot.Load(mapId);
    }

    // onProgress de ve thanh nap. onDone nhan null neu loi, vi du mat mang khi level nam tren server
    public IEnumerator CoLoadLevel(int mapId, Action<float> onProgress, Action<Level> onDone)
    {
        DespawnCurrentLevel();
        if (!currentSlot.IsMap(mapId))
        {
            if (nextSlot.IsMap(mapId)) currentSlot.TakeFrom(nextSlot);
            else currentSlot.Load(mapId);
        }
        while (!currentSlot.IsDone)
        {
            onProgress?.Invoke(currentSlot.Progress);
            yield return null;
        }
        currentLevel = currentSlot.GetLevel();
        if (currentLevel == null) currentSlot.Unload();   // lan sau thu tai lai tu dau
        onDone(currentLevel);
    }

    // don va an level dang choi, chua go scene de choi lai cho nhanh
    public void DespawnCurrentLevel()
    {
        if (currentLevel == null) return;
        currentLevel.Despawn();
        currentLevel = null;
    }

    // cuoi moi frame, co thay doi thi luu 1 lan
    private void LateUpdate() => playerData.SaveIfDirty();

    // luu khi nguoi choi thoat ra ngoai app
    private void OnApplicationPause(bool isPause)
    {
        if (isPause) playerData.SaveIfDirty();
    }
}
```

Hai ô: ô đang chơi và ô tải trước. Lúc hiện màn thắng (khoảng 4,6 giây) gọi `PreloadLevel` cho tranh kế tiếp, nên bấm Play là vào gần như ngay.

- **Vì sao không dùng `activateOnLoad: false` để tải trước:** Unity sẽ giữ cả hàng đợi tải, mọi thứ tải sau đó đứng chờ tới khi scene kia được bật. Ở đây cứ để scene bật hẳn, còn `Level` tự ẩn đi.
- **Chơi lại cùng một tranh thì không tải lại scene**, chỉ chạy lại `Despawn()` rồi `OnInit()`. Vì vậy level có script riêng phải trả mọi thứ về ban đầu trong `OnInit()`.
- `Game.unity` luôn là scene chính, nên object tạo lúc chơi nằm ở đó và không mất khi gỡ level.

---

## 8. Trong một level

### 8.1 Level và vật cần tìm

```csharp
// Moi vat cham duoc: vat chinh, do phu, chia khoa. Muon doi meo sang con khac chi doi hinh, khong doi code
public class Item : GameUnit
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite popSprite;               // hinh bat ra khi bam, de trong = dung hinh trong canh
    [SerializeField] private Vector2 touchOffset;            // tam cham lech so voi giua hinh, don vi Unity
    [SerializeField] private float touchRadius = 0.3f;
    [SerializeField] private float baseHeight;               // do phu: tu giua hinh xuong toi mat phang no dung

    public int Id { get; private set; }
    public ItemType Type => FoundRule.ToType(Id);
    public bool IsFound { get; private set; }
    public Sprite PopSprite => popSprite != null ? popSprite : spriteRenderer.sprite;

    // dua vat ve trang thai chua tim, goi moi lan vao level
    public void OnInit(int id)
    {
        Id = id;
        IsFound = false;
        spriteRenderer.enabled = true;
    }

    // isKeepVisible: Daily giu vat lai va to mau, level thuong thi an di
    public void OnFound(bool isKeepVisible)
    {
        IsFound = true;
        spriteRenderer.enabled = isKeepVisible;
    }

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
```

```csharp
// Gan o goc scene LevelX. Khong biet dang la level may, tim, dong ho hay phan thuong.
// Tranh nao can hieu ung rieng thi viet class ke thua Level, dat trong LevelX/Scripts
public class Level : MonoBehaviour
{
    [SerializeField] private Transform root;                 // lat ngang bang scale x = -1
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private List<Item> mainItems;           // thu tu la id trong save: chi them vao cuoi
    [SerializeField] private List<Transform> spots;          // diem tren mat phang de dat do phu, chi them vao cuoi
    private readonly List<Item> items = new List<Item>();
    private readonly List<HitArea> areas = new List<HitArea>();
    private readonly List<bool> founds = new List<bool>();

    public IReadOnlyList<Item> Items => items;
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
```

- **Lật ngang** chỉ là `scale x = -1` ở `root`. `InverseTransformPoint` tự đổi điểm chạm về tọa độ gốc, nên luật chạm không cần biết cảnh có lật hay không.
- Đồ phụ phải trả về pool **trước khi** scene level bị gỡ, nếu không sẽ bị hủy theo và pool giữ object chết.
- Đồ phụ có pivot Center như mọi hình khác, `PlaceOn()` nâng lên để đáy chạm đúng điểm trong `Spots`. Số lấy từ demo: `baseHeight` của bát 0,14, cá 0,13, chìa khóa 0,085. Cả ba: `touchOffset` (0; 0,03), `touchRadius` 0,28.
- `sortingOrder` theo thứ tự trong danh sách, giống demo.

### 8.2 Vùng chạm

```csharp
// Vung cham cua 1 vat theo toa do Root cua Level. (left, top) la goc co x, y NHO nhat
public struct HitArea
{
    public float x, y, radius, left, top, width, height;
}

public static class HitRule
{
    private const float MAX_RADIUS = 0.46f;
    private const float RADIUS_SCALE = 1.1f;
    private const float MIN_TOUCH_DP = 24f;
    private const float BOX_PADDING_DP = 6f;

    // dpPerUnit: 1 don vi Unity dang rong bao nhieu dp tren man hinh. Tra ve -1 neu khong trung gi
    public static int FindNearest(IReadOnlyList<HitArea> areas, IReadOnlyList<bool> isFound, float px, float py, float dpPerUnit)
    {
        int nearest = -1;
        double minDistance = double.MaxValue;
        float padding = BOX_PADDING_DP / dpPerUnit;
        float minRadius = MIN_TOUCH_DP / dpPerUnit;
        for (int i = 0; i < areas.Count; i++)
        {
            if (isFound[i]) continue;
            HitArea a = areas[i];
            double dx = a.x - px, dy = a.y - py;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            bool inCircle = distance <= Math.Max(Math.Min(a.radius, MAX_RADIUS) * RADIUS_SCALE, minRadius);
            bool inBox = px > a.left - padding && px < a.left + a.width + padding
                      && py > a.top - padding && py < a.top + a.height + padding;
            if (!inCircle && !inBox) continue;
            if (distance >= minDistance) continue;
            minDistance = distance;
            nearest = i;
        }
        return nearest;
    }
}
```

**Không dùng Collider2D.** Luật của demo là "trong vòng tròn hoặc trong khung, lấy con gần tâm nhất, thu nhỏ cảnh thì vùng chạm tự nới". Làm bằng collider phải chỉnh lại kích thước mỗi lần zoom. Duyệt 65 vật một lần mỗi cú chạm là không đáng kể.

`dpPerUnit = CameraController.Scale * 100 / (Screen.dpi / 160)`. Máy nào báo `Screen.dpi` bằng 0 thì dùng `Screen.width / 411`.

### 8.3 LevelManager

```csharp
public class LevelManager : Singleton<LevelManager>
{
    [SerializeField] private CameraController cameraController;
    [SerializeField] private DailyConfigSO dailyConfigSO;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material grayMaterial;          // Daily ve den trang
    private Level level;
    private int heart;
    private float timeLeft;
    private bool isUsedHint;

    private GameManager GameManager => GameManager.Instance;
    private DataManager DataManager => DataManager.Instance;
    private UIController UIController => UIController.Instance;
    private RewardManager RewardManager => RewardManager.Instance;
    private HelpManager HelpManager => HelpManager.Instance;
    private EffectManager EffectManager => EffectManager.Instance;
    private TutorialManager TutorialManager => TutorialManager.Instance;
    private PlayingSave Playing => DataManager.PlayerData.Save.playing;

    public Level Level => level;
    public LevelConfig Config => level.Config;
    private bool IsDaily => Config.mode == LevelMode.Daily;

    // chuan bi level vua tai xong: camera, tim, dong ho, van do
    public void OnInit(LevelConfig config, Level newLevel)
    {
        level = newLevel;
        level.OnInit(config);
        level.SetMaterial(IsDaily ? grayMaterial : normalMaterial);   // scene dung lai nen phai dat lai moi lan
        cameraController.OnInit(UIController.GetTopBarHeight());
        isUsedHint = false;
        if (IsDaily)
        {
            heart = dailyConfigSO.Heart;
            timeLeft = dailyConfigSO.GetSecond(config);
        }
        else RestoreFound();
    }

    // goi khi nguoi choi bat dau duoc cham
    public void OnStart()
    {
        HelpManager.OnInit(level);
        TutorialManager.OnInit(level);
        if (level.CountLeft() == 0) OnWin();                  // ban cap nhat bot vat, save cu da tim du
    }

    // don level khi doi man hoac ve Home
    public void Despawn()
    {
        if (level == null) return;
        HelpManager.Despawn();
        TutorialManager.Despawn();
        level = null;
        DataManager.DespawnCurrentLevel();
        SimplePool.CollectAll();
    }

    // dem gio, chi chay trong Daily
    private void Update()
    {
        if (!GameManager.IsPlaying || !IsDaily) return;
        timeLeft = Mathf.Max(0f, timeLeft - Mathf.Min(Time.unscaledDeltaTime, 1f));
        UIController.UpdateTime(timeLeft);
        if (timeLeft <= 0f) GameManager.OnEndGame(false);
    }

    // InputManager goi khi xac nhan la cham, khong phai keo
    public void OnTap(Vector3 worldPos, float dpPerUnit)
    {
        Item item = level.FindAt(worldPos, dpPerUnit);
        if (item != null) OnItemFound(item);
        else OnMiss(worldPos);
    }

    // Duong duy nhat khi tim duoc vat: cham tay, dua phep deu di qua day.
    // Thu tu co y nghia: luu truoc, hien hieu ung sau, xet thang cuoi cung
    public void OnItemFound(Item item)
    {
        if (item.IsFound) return;
        level.SetFound(item, IsDaily);
        if (IsDaily) item.SetMaterial(normalMaterial);        // tim duoc thi len mau
        else Playing.foundIds.Add(item.Id);
        RewardManager.OnItemFound(item, Config);
        DataManager.PlayerData.SetDirty();

        int left = level.CountLeft();
        EffectManager.PlayFound(item, left == 0);
        UIController.UpdateCount(item.Type, level.CountLeft(item.Type));
        HelpManager.OnItemFound(left);
        TutorialManager.OnAction(TutorialAction.Found);
        if (left == 0) OnWin();
    }

    // ghi nho da dung kinh lup, de xet dau No hints
    public void OnHintUsed() => isUsedHint = true;

    // cong tim va gio khi xem xong quang cao
    public void AddRevive()
    {
        heart = Mathf.Max(1, heart + 1);
        timeLeft += dailyConfigSO.ReviveSecond;
        UIController.UpdateHeart(heart);
    }

    // xu ly khi cham khong trung gi
    private void OnMiss(Vector3 worldPos)
    {
        EffectManager.PlayMiss(worldPos, IsDaily);
        if (!IsDaily) return;                                 // level thuong cham truot khong sao
        heart--;
        UIController.UpdateHeart(heart);
        if (heart <= 0) GameManager.OnEndGame(false);
    }

    // tang level va luu ngay luc thang: tat app giua man thang cung khong mat
    private void OnWin()
    {
        RewardManager.OnWin(Config, isUsedHint);
        DataManager.PlayerData.SetDirty();
        DataManager.PlayerData.SaveBackup();
        GameManager.OnEndGame(true);
    }

    // an lai cac vat da tim cua level dang choi do
    private void RestoreFound()
    {
        if (Playing.level != Config.level)
        {
            Playing.level = Config.level;
            Playing.isWandUsed = false;
            Playing.foundIds.Clear();
        }
        List<int> levelIds = new List<int>();
        foreach (Item item in level.Items) levelIds.Add(item.Id);
        Playing.foundIds = FoundRule.Restore(Playing.foundIds, levelIds);
        foreach (Item item in level.Items)
        {
            if (Playing.foundIds.Contains(item.Id)) level.SetFound(item, false);
        }
        DataManager.PlayerData.SetDirty();
    }
}
```

### 8.4 Khôi phục ván dở

```csharp
// id luu trong save = loai * 1000 + so thu tu, vi du vat chinh 12 la 12, SideA 3 la 1003
public static class FoundRule
{
    private const int TYPE_STEP = 1000;

    // ghep loai va so thu tu thanh 1 id de luu
    public static int ToId(ItemType type, int index) => (int)type * TYPE_STEP + index;
    // lay loai vat tu id
    public static ItemType ToType(int id) => (ItemType)(id / TYPE_STEP);

    // Ban cap nhat game co the doi cho dat do phu va chia khoa.
    // Vat chinh giu theo id. Do phu doi cho thi giu nguyen SO LUONG da tim, de khong mat cong nguoi choi
    public static List<int> Restore(List<int> savedIds, List<int> levelIds)
    {
        List<int> result = savedIds.Intersect(levelIds).ToList();
        foreach (ItemType type in new[] { ItemType.SideA, ItemType.SideB, ItemType.Key })
        {
            int lost = savedIds.Count(id => ToType(id) == type) - result.Count(id => ToType(id) == type);
            result.AddRange(levelIds.Where(id => ToType(id) == type && !result.Contains(id)).Take(lost).ToList());
        }
        return result;
    }
}
```

### 8.5 Camera

```csharp
public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float maxZoom = 3f;
    [SerializeField] private float startZoom = 1.3f;
    private float topPadding;        // pixel man hinh ma thanh tren che mat
    private float fitScale;          // so pixel man hinh tren 1 pixel canh khi thu nho het muc

    public float Scale => Screen.height / (2f * cam.orthographicSize * Variables.PIXELS_PER_UNIT);

    // dat camera ve giua tranh khi vao level
    public void OnInit(float topPadding)
    {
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
        cam.transform.position -= (Vector3)(screenDelta * WorldPerPixel());
        Clamp();
    }

    // giu nguyen diem canh nam duoi ngon tay
    public void Zoom(float ratio, Vector2 screenPoint)
    {
        Vector3 before = cam.ScreenToWorldPoint(screenPoint);
        SetScale(Scale * ratio);
        cam.transform.position += before - cam.ScreenToWorldPoint(screenPoint);
        Clamp();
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
```

| Thao tác | Số của demo |
|---|---|
| Nhỏ nhất | Cảnh phủ kín phần dưới thanh trên |
| Lớn nhất | 3 lần mức nhỏ nhất |
| Lúc vào level | 1,3 lần, giữa cảnh |
| Nút thu / phóng | Đổi giữa 1 lần và 1,7 lần, 0,26 giây |
| Kính lúp lướt tới mèo | Ít nhất 1,7 lần, 0,5 giây |
| Thả tay khi đang kéo nhanh | Trôi tiếp 0,45 giây rồi dừng |

`CameraController` có thêm `LookAt(Vector3 worldPos)` và `ToggleFit()`, viết bằng DOTween. Chạm tay vào màn hình thì dừng tween camera ngay.

### 8.6 InputManager

Dùng Input System mới (`EnhancedTouch`), trong Editor giả lập chạm bằng chuột và zoom bằng con lăn.

1. `GameManager.IsPlaying` là false: bỏ qua và xóa trạng thái ngón tay.
2. Ngón đặt xuống trên nút UI: bỏ qua ngón đó tới khi nhấc.
3. Tổng quãng đường quá 8 dp: thành kéo, gọi `Pan()`.
4. Có ngón thứ hai: thành zoom, gọi `Zoom()` tại điểm giữa hai ngón. Nhấc bớt một ngón cũng không tính là chạm.
5. Nhấc tay mà chưa kéo, chưa zoom: gọi `LevelManager.OnTap()`.

---

## 9. Các manager còn lại

**HelpManager**: `OnInit(level)`, `Despawn()`, `UseHint()`, `UseWand()`, `OnItemFound(left)`.
- Kính lúp ưu tiên mèo, hết mèo mới chỉ đồ phụ. Đang có vòng khoanh mà bấm tiếp thì chỉ lướt lại, không trừ thêm hint.
- Hết hint thì mở `CanvasNoHint`, xem quảng cáo nhận 2.
- Đũa phép tìm từng con, camera lướt tới từng con, rồi gọi `LevelManager.OnItemFound()` như chạm tay.
- Ẩn trong Daily.

**RewardManager**: mọi thay đổi có lợi cho người chơi đi qua đây, để sau này gắn thống kê vào một chỗ.
- `OnItemFound`: ghi vật vào album, đếm nhiệm vụ, cộng chìa khóa.
- `OnWin`: level thường tăng level, cộng hộp quà, xóa ván dở, level chia hết cho 5 thì mở mèo album. Daily thì ghi ngày thắng, thưởng 1 hint nếu là lần đầu.
- `OnRestart`: trả lại số chìa khóa nhặt trong lần chơi đó, hint đã dùng không trả.
- `TryClaimGift()`, `TryClaimKeyTier()`: **cộng và lưu ngay**, trả về số lượng để popup hiện. Xem quảng cáo x3 thì cộng thêm phần chênh.
  Demo đang làm ngược: đánh dấu đã nhận trước, bấm Claim mới cộng, nên tắt trang đúng lúc đó là mất quà. Bản Unity sửa chỗ này.
- Ngày mới tính theo giờ máy, định dạng `yyyy-MM-dd`. Người chơi chỉnh giờ máy thì gian lận được. Chấp nhận ở bản đầu vì chưa có server.

**TutorialManager**: năm bước như demo: tìm con đầu, kéo cảnh, zoom, dùng kính lúp miễn phí, tự chơi. Nhận `OnAction(TutorialAction)`. Bước giới thiệu bát, cá, chìa khóa cũng ở đây, đánh dấu bằng `seenFeatures`.

**AdsManager**: `ShowRewarded(Action onReward, Action onFail)` và `TryShowInterstitial(Action onDone)`. Bản đầu là quảng cáo giả như demo. Khi gắn SDK thật chỉ sửa bên trong lớp này. `onDone` luôn được gọi dù có quảng cáo hay không, nếu không người chơi sẽ kẹt.

**SoundManager**: như Bridge-Race, `PlayFx(FxID, pitch)` và `ChangeSound(SoundID, time)`. Thêm `pitch` vì demo đổi cao độ theo chuỗi tìm liên tiếp và mỗi tiếng meo hơi khác nhau. Dùng 8 `AudioSource` xoay vòng.

---

## 10. Các canvas

| Canvas | Popup | Nội dung | Gọi tới |
|---|---|---|---|
| `CanvasSplash` | | Logo, thanh nạp lúc mở game | |
| `CanvasTransition` | | Lớp che khi đổi màn | |
| `CanvasHome` | | Dây 5 ảnh, mèo, nút Level, dock 4 nút | `GameManager.PlayGame` |
| `CanvasGamePlay` | | Ô đếm, chìa khóa, tim, đồng hồ, kính lúp, đũa phép, lời dẫn | `HelpManager`, `CameraController` |
| `CanvasVictory` | | Ảnh chụp chung cả đàn, dấu "No hints!" | `UIController` |
| `CanvasNewAlbum` | | Mèo mới vào album | |
| `CanvasSettings` | Có | Âm thanh, nhạc, Night, chơi lại, về Home | `GameManager` |
| `CanvasConfirm` | Có | Hỏi trước khi chơi lại | |
| `CanvasGift` | Có | Nhận quà, x3 bằng quảng cáo | `RewardManager`, `AdsManager` |
| `CanvasNoHint` | Có | Xem quảng cáo lấy 2 hint | `AdsManager` |
| `CanvasNewFeature` | Có | Báo mở tính năng mới | |
| `CanvasDaily` | Có | Lịch, Easy / Normal | `GameManager.Play` |
| `CanvasFail` | Có | Hết tim hoặc hết giờ, chơi tiếp bằng quảng cáo | `GameManager.Revive` |
| `CanvasWheel` | Có | Vòng quay | `RewardManager` |
| `CanvasTasks` | Có | 3 nhiệm vụ ngày | `RewardManager` |
| `CanvasKeyHunt` | Có | Mốc chìa khóa | |
| `CanvasAlbum` | Có | 2 tab, cùng một cỡ khung | |
| `CanvasFakeAd` | Có | Chỉ có trong bản thử | |

**Chuỗi popup khi về Home** do `UIController.CoHomePopups()` chạy lần lượt, mỗi lần một cái: hộp quà, mốc chìa khóa, tính năng mới. Không để từng popup tự gọi popup sau.

**Kích thước:** `CanvasScaler` để cỡ chuẩn **540 × 960**, đúng bằng khung demo, nên số `px` trong `style.css` chép thẳng sang. Màn cao hơn 9:16 thì theo chiều ngang, tablet thì theo chiều dọc và giữ nội dung ở giữa.

**Night:** `ThemeSO` có hai bộ màu. Component `ThemeColor` gắn vào từng Image / Text, chọn vai trò màu (giấy, chữ, nút, viền). Bấm Night chỉ đổi màu giao diện, không đụng tranh.

**Tách canvas:** phần thay đổi liên tục (đồng hồ, hiệu ứng) nằm ở canvas con riêng. Unity dựng lại cả canvas khi một phần tử đổi, để chung sẽ giật.

---

## 11. Hiệu ứng khi tìm được mèo

Hai camera URP: `MainCamera` vẽ cảnh và zoom, `UICamera` xếp chồng lên trên, vẽ UI và hiệu ứng với cỡ cố định. Nhờ vậy mèo bay từ cảnh lên ô đếm không đổi cỡ theo mức zoom.

| Mốc (giây) | Chuyện gì xảy ra |
|---|---|
| 0 | Mèo trong cảnh ẩn đi, `FoundFly` hiện đúng chỗ đó với hình nguyên con. Tiếng meo, chớp sáng 0,32 giây, 15 hạt quanh viền |
| 0,11 / 0,20 / 0,28 | Phóng 1,16, thu 0,95, về 1 |
| 0,48 đến 0,91 | Bay cong về ô đếm, nhỏ dần, để lại vệt hạt |
| 0,91 | Ô đếm nảy, thêm 7 hạt |
| Con cuối | Bay ra giữa màn trước, tổng 1,93 giây. Màn thắng hiện ở 2,15 giây |

- Cỡ lúc bật ra: 1,35 lần cỡ đang thấy, mèo ít nhất 120, đồ phụ ít nhất 76, không quá 60% bề ngang.
- Cảnh lật thì `FoundFly` cũng lật, nếu không mèo quay mặt lúc bấm.
- **Dữ liệu đổi ngay lúc chạm**, hiệu ứng chạy sau. Bấm nhanh nhiều con không phải chờ.
- Daily: shader `SceneGrayscale` cho cảnh và mèo chưa tìm (xám, tương phản 1,5, sáng 1,42). Tìm được thì đổi lại material thường để mèo lên màu tại chỗ.

---

## 12. Lưu dữ liệu

```csharp
[Serializable]
public class PlayerSaveData
{
    public int version = 1;
    public int level = 1;
    public int hint = 4;
    public int key;
    public int keyTier;
    public int giftBar;
    public int giftCount;
    public bool isSoundOn = true;
    public bool isMusicOn = true;
    public bool isNightOn;
    public bool isNoAds;
    public bool isTutorialDone;
    public List<int> seenFeatures = new List<int>();
    public PlayingSave playing = new PlayingSave();
    public List<MapItems> collection = new List<MapItems>();
    public List<DailyWin> dailyWins = new List<DailyWin>();
    public WheelSave wheel = new WheelSave();
    public TaskSave task = new TaskSave();
}

[Serializable] public class PlayingSave { public int level; public bool isWandUsed; public List<int> foundIds = new List<int>(); }
[Serializable] public class MapItems { public int mapId; public List<int> itemIds = new List<int>(); }
[Serializable] public class DailyWin { public string date; public int mode; }
[Serializable] public class WheelSave { public string date; public int spinLeft; public int[] values; }
[Serializable] public class TaskSave { public string date; public int level; public int item; public int daily; public bool isClaimed; }

public class PlayerData
{
    private PlayerSaveData save = new PlayerSaveData();
    private bool isDirty;

    public PlayerSaveData Save => save;
    // bao la du lieu vua doi, can luu
    public void SetDirty() => isDirty = true;

    // doc save, hong thi doc ban du phong, khong co thi tao moi
    public void LoadData()
    {
        save = Read(Variables.SAVE_KEY) ?? Read(Variables.SAVE_BACKUP_KEY) ?? new PlayerSaveData();
    }

    // DataManager goi trong LateUpdate va OnApplicationPause: nhieu thay doi trong 1 frame chi ghi 1 lan
    public void SaveIfDirty()
    {
        if (!isDirty) return;
        isDirty = false;
        PlayerPrefs.SetString(Variables.SAVE_KEY, JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }

    // goi khi thang level: ban luu tot gan nhat
    public void SaveBackup()
    {
        PlayerPrefs.SetString(Variables.SAVE_BACKUP_KEY, JsonUtility.ToJson(save));
    }

    // doc 1 ban save theo key, loi thi tra ve null
    private static PlayerSaveData Read(string key)
    {
        if (!PlayerPrefs.HasKey(key)) return null;
        try
        {
            return JsonUtility.FromJson<PlayerSaveData>(PlayerPrefs.GetString(key));
        }
        catch (Exception e)
        {
            Debug.LogError("Save hong: " + key + " " + e.Message);
            return null;
        }
    }
}
```

- `JsonUtility` không lưu được Dictionary, nên album và Daily dùng List.
- `version` để sau này đổi cấu trúc save thì biết đường chuyển. **Chỉ thêm field, không đổi tên field đã phát hành.**
- Bản dự phòng ghi mỗi lần thắng. Save chính hỏng thì mất nhiều nhất một level, không về level 1.
- `mapId` và số thứ tự vật nằm trong save, nên không đổi số thư mục level đã phát hành.

---

## 13. Addressables, tranh và bộ nhớ

### 13.1 Addressables là gì

Bình thường mọi thứ kéo vào scene đều được gói vào app và nạp cùng scene. Với Addressables, bạn đặt cho mỗi scene hoặc prefab một **địa chỉ** dạng chữ, ví dụ `"Level7"`. Lúc cần thì gọi địa chỉ đó để tải, dùng xong thì trả lại. File có thể nằm trong app hoặc trên server, **code gọi vẫn y như nhau**.

| Từ | Nghĩa |
|---|---|
| Address | Tên để gọi, ở đây là `Level` + `mapId` |
| Group | Nhóm tài nguyên gói cùng nhau. Mỗi level một group |
| Bundle | File thật được tạo ra từ group |
| Handle | Phiếu mượn. Tải thì nhận phiếu, trả phiếu thì bộ nhớ được giải phóng |

**Ba quy tắc phải nhớ**

1. Mỗi lần `LoadSceneAsync` phải có đúng một lần `UnloadSceneAsync` (với prefab hay ảnh thì là `LoadAssetAsync` và `Release`). Thiếu thì bộ nhớ tăng mãi, thừa thì báo lỗi. Trong project này chỉ `LevelSlot` được gọi các hàm đó.
2. Scene tải bằng Addressables phải gỡ bằng Addressables. Gỡ bằng `SceneManager.UnloadSceneAsync` dễ làm sót phần trả bộ nhớ.
3. Một thứ không vừa nằm trong bundle, vừa nằm trong `Resources` hoặc scene. Nếu có, bản build chứa hai bản giống nhau.

### 13.2 Dùng dần từng bước

| Chặng | Làm gì | Học được gì |
|---|---|---|
| A. Trong app | 10 level, mỗi level một group, để Local | Đặt địa chỉ, tải, trả, xem bộ nhớ trong Memory Profiler |
| B. Dọn trùng | Đưa `Art` dùng chung vào group `Shared`, đọc Build Report | Vì sao một ảnh bị gói nhiều lần |
| C. Từ server | Level 1 đến 10 để trong app, level mới để Remote | Tải có thanh chạy, mất mạng, cập nhật danh mục |

Chỉ làm chặng A khi dựng game. Chặng B làm lúc hoàn thiện. Chặng C chỉ cần khi có nhiều tranh hoặc muốn thêm tranh mà không cập nhật app.

- Bản cài: **Addressables 2.10.3**. Code trong plan đã biên dịch với bản này.
- Trong Editor chọn *Use Asset Database* để chạy nhanh. Trước mỗi lần build thử phải chạy *Use Existing Build* một lần, vì nhiều lỗi thiếu ảnh chỉ hiện ở chế độ đó.
- UI vẫn để trong `Resources` ở bản đầu cho đơn giản, đổi sau chỉ sửa `UIManager.GetUI`.
- **Code không tải được từ server.** Level mới có script riêng trong `LevelX/Scripts` thì vẫn phải cập nhật app. Level chỉ có tranh và dùng component sẵn có thì không cần.

### 13.3 Tool đưa demo sang Unity

1. **Script Python** `export_unity.py`: đọc `data.js` và `assets`, đổi WebP sang PNG (code C# trong Editor không đọc được WebP), thu hình vật về cỡ 3 lần, tạo ảnh nhỏ cho Home và Album, rồi chia vào `Level1` ... `Level10` kèm `level_import.json`. Tọa độ trong file này đã đổi sang gốc giữa, trục y đi lên.
2. **`LevelImporter`** (menu trong Editor): đọc `level_import.json`, đặt cấu hình ảnh (pivot Center, nén, tắt mipmap), tạo `SpriteAtlas`, dựng `LevelX.unity`, đặt địa chỉ và group Addressables.

Tool **không ghi đè scene đã có**, vì có thể bạn đã chỉnh tay. Muốn dựng lại từ đầu phải chọn đúng level đó và xác nhận. Từ lúc đó scene là bản chính, không phải file json.

**`LevelValidator`** mở lần lượt mọi scene level, điền số vật và số chỗ đặt vào `MapDataSO`, và báo lỗi khi: thiếu ảnh, sprite không có pivot Center, vật ra ngoài tranh, hai vùng chạm chồng nhau, hai chỗ đặt gần hơn 0,54 đơn vị, level cần nhiều chỗ đặt hơn tranh có, scene trỏ sang thư mục level khác, có Camera hay EventSystem trong level, có nhiều hơn một object gốc, địa chỉ sai tên.

### Độ nét

- File `e/` hiện nét gấp **6 lần** cỡ mèo trong cảnh, file `c/` chỉ 1 lần. Ở Unity nên dùng ảnh từ `e/` thu về 3 lần cho **cả hai**: mèo trong cảnh nét hơn demo, và đúng nguyên tắc một mèo một hình.
- Chỉ 2 trong 319 mèo bị che một phần (một ở Garage Sale, một ở Seaside Boardwalk) nên cần điền thêm `popSprite`, hai hình phải cùng tỉ lệ. Các con còn lại để trống ô đó.
- Nền 1254 px trên máy 1080 × 2400 bị kéo khoảng 1,8 lần, zoom hết cỡ khoảng 5,4 lần. Mèo nét mà nền mờ thì mèo sẽ lộ, nên **nền nét hơn là việc bắt buộc trước khi phát hành**, ít nhất 2508 px.

### Bộ nhớ ước tính cho một level

| Thứ | Nén | Khoảng |
|---|---|---|
| Nền 1254 | ASTC 6x6 | 0,7 MB |
| Nền 2508 sau này | ASTC 6x6 | 2,8 MB |
| Mèo, atlas 2048 | ASTC 4x4 | 4 MB |

Đây là số tính từ cỡ ảnh, chưa đo trên máy. Tắt mipmap và Read/Write cho mọi ảnh.

---

## 14. Kiểm thử

**Đã làm khi viết plan này**, chạy ngoài Unity, so luật C# ở trên với đúng code của demo (đã đổi tọa độ sang đơn vị Unity):

| Phần | Số trường hợp | Sai |
|---|---|---|
| Sinh level 1 đến 1000 (cảnh, lật, thứ tự mèo, chỗ đặt đồ) | 1.000 | 0 |
| Daily cả năm, hai mức | 744 | 0 |
| Điểm chạm ngẫu nhiên, nhiều mức zoom, có cảnh lật | 42.000 | 0 |

**Trong project sẽ có**

- **EditMode test:** bộ so sánh trên; khôi phục ván dở; cộng quà; save hỏng thì đọc bản dự phòng.
- **PlayMode test:** tự chơi level 1 đến 20 và một Daily, kiểm tra không lỗi, không thiếu ảnh, đếm đúng.
- **Bằng tay trên máy thật:** cảm giác kéo và zoom, tai thỏ, âm thanh, máy yếu.
- **Menu test trong bản thử:** nhảy level, thêm hint, xóa save, đổi ngày.

---

## 15. Các bước làm

Xong bước nào chạy được bước đó. Hết bước 3 là đã chơi được trên điện thoại.

| Bước | Làm gì | Xong khi |
|---|---|---|
| 0. Chuẩn bị | Tạo project, URP 2D, Input System, TMP, DOTween, Addressables, asmdef, `.gitignore`, Git LFS cho ảnh | Build được app trống ra Android |
| 1. Khung | Singleton, Pool, UI, `MyNamespace`, `PlayerData`, `GameManager` | Mở game thấy Home tạm, bấm qua lại không lỗi |
| 2. Level | Luật thuần và test, `export_unity.py`, `LevelImporter`, `LevelValidator` | Test khớp demo, đủ 10 scene, đủ 319 vật, tải và trả qua Addressables được |
| 3. Chơi được | `Level`, chạm, camera, `InputManager`, đếm, thắng, lưu ván dở | Chơi hết level 1 đến 10 **trên điện thoại** |
| 4. Hiệu ứng | Mèo bật ra và bay, hạt, chữ, chuỗi liên tiếp, âm thanh | Đặt cạnh demo thấy cùng nhịp |
| 5. Màn chính | Home, màn thắng, album, Settings, Night, đổi màn | Đi trọn vòng 5 level, nhận mèo album |
| 6. Trợ giúp | Kính lúp, đũa phép, mèo kêu, hướng dẫn, quảng cáo giả | Người mới qua level 1 không cần giải thích |
| 7. Tính năng phụ | Hộp quà, chìa khóa, vòng quay, nhiệm vụ, Daily | Mở đúng level, qua ngày mới chạy đúng |
| 8. Hoàn thiện | Đo hiệu năng, bộ nhớ, tablet, nền nét hơn | 60 FPS trên máy tầm trung, không tăng bộ nhớ sau 20 level, không còn ảnh bị gói trùng |

SDK quảng cáo, mua hàng, thống kê, đưa lên store nằm ngoài plan này, vì cần tài khoản và quyết định kinh doanh.

---

## 16. Lấy gì từ Bridge-Race, sửa gì

Giữ nguyên cách tổ chức. Những chỗ sau nếu chép y nguyên sẽ gây lỗi ở game này:

| Chỗ | Vấn đề | Cách làm ở đây |
|---|---|---|
| Level là prefab | Bridge-Race tạo level bằng `Instantiate` | Tải scene chồng lên, vẫn giữ `OnInit()` / `Despawn()` |
| `Singleton` | Tự tạo object trống khi thiếu, đặt tên là "T" | Báo lỗi rõ tên lớp |
| `UICanvas` tai thỏ | So `rộng / cao > 2.1`, màn dọc không bao giờ đúng | Dùng `Screen.safeArea` |
| `UICanvas.Close(time)` | Hẹn đóng rồi mở lại ngay thì canvas mới mở bị đóng | `Open()` hủy hẹn cũ |
| `UIManager` | Nạp mọi canvas lúc mở game | Nạp khi cần |
| `SimplePool` | Danh sách tĩnh còn giữ object đã hủy nếu tắt Domain Reload | Xóa khi bắt đầu chạy |
| `DataManager` và `Level.Despawn` | Cùng hủy một object | Chỉ `DataManager` hủy, `Level.Despawn` chỉ dọn |
| `MapDataSO` | Trỏ thẳng mọi prefab level nên nạp hết vào bộ nhớ | Giữ con số, tải theo địa chỉ |
| `PlayerData` | Không lưu level đang chơi, `GameManager` và `PlayerData` gọi vòng nhau | `PlayerData` chỉ giữ dữ liệu, không gọi manager |
| `SoundManager.ChangeSound` | Đổi nhạc khi đang mờ dần thì âm lượng nhỏ đi mãi | Luôn đưa về âm lượng trong cấu hình |
| `CanvasLoading` | Thanh chạy theo thời gian giả, 2 giây | Chờ level tải thật |
| `CanvasSettings` | Bật nút theo số thứ tự `buttons[0]`, `buttons[4]` | Đặt tên từng nút |

---

## 17. Muốn thêm thứ mới thì làm ở đâu

| Muốn thêm | Làm gì | Có phải sửa code chơi không |
|---|---|---|
| Level mới | Tạo thư mục `LevelX`, dựng scene (chép từ scene mẫu), chạy `LevelValidator`, thêm một dòng trong `MapDataSO` | Không |
| Đổi mèo sang con khác | Thay hình trong scene level, `AlbumDataSO`, tiếng kêu trong `SoundDataSO`, chữ trong canvas | Không |
| Level có trò riêng | Viết class kế thừa `Level` trong `LevelX/Scripts`, gắn vào object gốc của scene | Không |
| Thêm vật vào level cũ | Thêm vào **cuối** `mainItems`, chạy `LevelValidator` | Không |
| Level đặt tay | Thêm dòng trong `MapDataSO` | Không |
| Món đồ phụ mới, ví dụ quả bóng | Thêm `ItemType`, `PoolType`, prefab, cột số lượng trong `LevelEntry` | Sửa `LevelRule`, `FoundRule`, `Level.ToPoolType` |
| Popup mới | Class kế thừa `UICanvas`, prefab trùng tên trong `Resources/UI`, tick `isPopup` | Không |
| Hiệu ứng mới | Class kế thừa `GameUnit`, thêm `PoolType`, thêm vào `PoolControl` | Không |
| Chế độ chơi mới | Thêm `LevelMode`, hàm tạo `LevelConfig` | Sửa `LevelManager` (tim, giờ, lưu). Nếu có từ ba chế độ trở lên thì tách luật từng chế độ ra lớp riêng |
| Tải level từ server | Đổi group sang Remote | Không, chỉ thêm màn báo dung lượng và mất mạng |

---

## 18. Rủi ro và phần chưa kiểm

- **`loopMaps` đổi sau khi phát hành** thì level từ 11 trở đi đổi tranh, ván đang chơi dở có thể sai chỗ. Nên đặt tay sẵn khoảng 50 level trong `MapDataSO` trước khi phát hành. Số tranh trong `loopMaps` cũng không được chia hết cho 3, nếu không sẽ có tranh không bao giờ xuất hiện.
- **Mới có 10 tranh.** Từ level 11 người chơi gặp lại tranh cũ. Đủ để thử, chưa đủ để phát hành.
- **Code trong plan chưa chạy trong Unity.** Đã biên dịch được, nhưng camera, pool, UI và Addressables chỉ xác nhận được ở bước 1 đến 3.
- **Âm thanh của demo do trình duyệt tạo ra**, không có file. Cần xuất thành WAV hoặc tìm bộ âm thanh có bản quyền rõ ràng.
- **Chưa đo trên máy thật**: bộ nhớ, tốc độ, thời gian nạp.
