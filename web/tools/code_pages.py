# Nội dung nhóm "Luồng game & code". build.py gọi add(page, T, note, G).
import html, re
def fmt(s): return re.sub(r"`([^`]+)`", r"<code>\1</code>", html.escape(s, quote=False))
def tree(txt):
    """Danh sách lồng nhau: thụt 2 dấu cách mỗi cấp."""
    out, d = [], -1
    for ln in txt.strip("\n").split("\n"):
        n = (len(ln)-len(ln.lstrip()))//2
        if n > d: out.append("<ul>"*(n-d))
        else: out.append("</li>"+"</ul></li>"*(d-n))
        out.append("<li>"+fmt(ln.strip())); d = n
    return '<div class="tree">'+"".join(out)+"</li></ul>"*(d+1)+"</div>"
def code(s): return "<pre><code>"+html.escape(s.strip("\n"), quote=False)+"</code></pre>"

BOX=lambda x,y,t,s,c="#fff",f="#23302e":f'<rect x="{x}" y="{y}" width="150" height="58" rx="9" fill="{c}" stroke="#23786b"/><text x="{x+75}" y="{y+26}" text-anchor="middle" font-weight="600" fill="{f}">{t}</text><text x="{x+75}" y="{y+45}" text-anchor="middle" font-size="12" fill="{f}">{s}</text>'
AR=lambda d,x,y,t,a="middle":f'<path d="{d}" fill="none" stroke="#5f6d6a" stroke-width="1.6" marker-end="url(#a)"/><text x="{x}" y="{y}" font-size="12.5" fill="#5f6d6a" text-anchor="{a}">{t}</text>'
DIAGRAM='<div class="chart tw"><svg viewBox="0 0 810 362" style="min-width:680px;width:100%;display:block" font-family="Be Vietnam Pro,Segoe UI,sans-serif" font-size="15" role="img" aria-label="Sơ đồ trạng thái: OnMain, Loading, Playing, Pause, EndGame, CanvasVictory, CanvasFail"><defs><marker id="a" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M0 0 10 5 0 10z" fill="#5f6d6a"/></marker></defs>'+\
 AR("M160 159H218",189,150,"Play")+AR("M370 159H428",399,150,"xong")+\
 AR("M485 130V72",477,106,"nút Setting","end")+AR("M525 68V126",533,106,"đóng","start")+\
 AR("M580 159H648",614,137,"đủ mèo")+f'<text x="614" y="179" font-size="12.5" fill="#5f6d6a" text-anchor="middle">hết tim</text>'+\
 AR("M750 188V258",758,227,"thắng","start")+AR("M690 188V222H535V256",612,215,"thua")+\
 AR("M465 260V192",457,240,"hồi tim","end")+\
 AR("M430 289H320V192",328,240,"chơi lại","start")+\
 AR("M725 318V346H270V192",497,340,"Next, có thể xem quảng cáo")+\
 BOX(10,130,"OnMain","CanvasMainMenu")+BOX(220,130,"OnMain","CanvasLoading")+BOX(430,130,"Playing","CanvasGamePlay","#17594f","#fff")+BOX(430,10,"Pause","CanvasSettings")+BOX(650,130,"EndGame","chờ hiệu ứng")+BOX(430,260,"EndGame","CanvasFail")+BOX(650,260,"EndGame","CanvasVictory")+'</svg></div>'
def add(page, T, note, G):
    N=note("[I] Đây là cách tổ chức code đề xuất cho một game chơi giống Find The Cat 2, dựng từ luật chơi và cấu trúc level đọc được trong file game. Tên class là của mình, không phải của studio.")
    c=lambda x:fmt(x)
    R=lambda rows:[[c(x) for x in r] for r in rows]
    steps=lambda *a:'<ol class="flow">'+"".join(f"<li>{c(x)}</li>" for x in a)+"</ol>"
    p=lambda u,t,d,s:page("code/"+u+".html",G,t,d,s)

    p("kien-truc","Kiến trúc tổng thể","Game gồm những lớp nào, mỗi lớp lo việc gì và gọi nhau ra sao.",[
     ("lop","Các lớp gọi nhau thế nào",N+tree("""
`GameManager`: điều phối toàn game, giữ `GameState`, các nút bấm quan trọng đều gọi vào đây
  `LevelManager`: vòng đời level (chơi, chơi lại, level tiếp theo)
    `DataManager`: nạp prefab `Level`, giữ `currentLevel` và `PlayerData`
      `Level`: `OnInit()` và `Despawn()` cho mọi thứ trong màn
        `FindableItem`, `Cat`
  `UIController`: quyết định lúc nào hiện canvas nào
    `UIManager`: tạo, mở, đóng canvas
      `UICanvas`: lớp cha của mọi canvas
  `InputManager`: đọc thao tác chạm, kéo, zoom
  `SoundManager`: `PlayFx(FxID)`, `ChangeSound(SoundID, time)`
  `AdsManager`: quảng cáo giữa level và quảng cáo có thưởng"""))
     ,("thu-muc","Cây thư mục",code("""
Assets/_Game
├── Extensions
│   ├── Singleton.cs
│   ├── Pooling      GameUnit, PoolControl, SimplePool
│   └── UIManager    UICanvas, UIManager
├── Resources
│   ├── Level        Level1.prefab, Level2.prefab ...
│   └── UI           Canvas-MainMenu.prefab ...
├── ScriptableObject MapDataSO, CatDataSO, AdsConfigSO
└── Scripts
    ├── Manager      GameManager, LevelManager, DataManager, UIController,
    │                InputManager, SoundManager, AdsManager
    ├── Map          Level, FindableItem, Cat, OtherItem, LevelTimer
    ├── Effect       FoundCircle, MissMark, FoundEffect
    ├── UI           CanvasMainMenu, CanvasGamePlay, CanvasVictory ...
    ├── CameraController.cs
    ├── MyNamespace.cs
    └── PlayerData.cs
""")),
     ("quy-uoc","Quy ước chung",tree("""
Manager gọi nhau qua property: `private LevelManager LevelManager => LevelManager.Instance;`
Đối tượng có cặp `OnInit()` và `Despawn()`, không tự khởi tạo trong `Start()`
Enum và hằng số để chung trong `MyNamespace`
Canvas chỉ nhận bấm nút rồi gọi `GameManager`, không tự xử lý logic level
`UIController` lo thứ tự hiện canvas, `UIManager` chỉ lo mở và đóng"""))])

    p("luong-game","Luồng game","Từ lúc mở app tới khi qua level, hàm nào gọi hàm nào.",[
     ("yeu-cau","Yêu cầu game",N+tree("""
Thể loại 2D, tìm vật ẩn, một người chơi
Màn hình dọc (1080x1920, 720x1600, 3:4), hỗ trợ màn ngang trên tablet
Điều khiển: chạm để chọn, kéo một ngón để di chuyển cảnh, chụm hai ngón để zoom
Win khi tìm đủ mèo. Lose khi hết tim, chỉ ở chế độ thử thách (level thường không có tim)
Hint: kính lúp, chỉ ra một con mèo còn sót
Quảng cáo: interstitial giữa level, rewarded để lấy hint hoặc hồi tim""")),
     ("trang-thai","Sơ đồ trạng thái",DIAGRAM+tree("""
`enum GameState { OnMain = 0, Playing = 1, EndGame = 2, Pause = 3 }`
Trong hình, dòng trên là `GameState`, dòng dưới là canvas đang mở
Khi loading, state vẫn là `OnMain`, nên chưa nhận chạm
`InputManager` chỉ chạy khi `GetGameState() == GameState.Playing`""")),
     ("mo-app","Mở app",steps("`GameManager.Awake()`: đặt 60 FPS, gọi `PlayerData.LoadData()`.","`GameManager.OnInit()`: state là `OnMain`, gọi `UIController.ShowMenu()`.","`CanvasMainMenu.Setup()`: hiện level hiện tại.")),
     ("choi","Bấm Play",steps("`CanvasMainMenu.PlayButton()` gọi `GameManager.PlayGame()`.","`LevelManager.OnPlayGame()`: `Despawn()` level cũ, rồi `DataManager.LoadLevel(index)`.","`UIController.ShowGamePlay()` và `ShowLoading()`.","Prefab nạp xong: `Level.OnInit()`, `CameraController.OnInit(level)`, `InputManager.OnInit(level)`.","`CanvasLoading` chạy hết và level đã sẵn sàng: `GameManager.LoadingComplete()`.","Đổi nhạc sang `BG_GamePlay`, state thành `Playing`.")),
     ("cham","Chạm vào cảnh",steps("`InputManager` xác nhận đây là chạm, gọi `Level.OnTap(worldPos)`.","Trúng mèo: `OnItemFound(item)`, mèo biến khỏi cảnh và bay về ô đếm, phát tiếng meo, `CanvasGamePlay` cập nhật số còn lại.","Trượt: `OnMiss(worldPos)`, hiện dấu X, trừ một tim.","Đủ mèo hoặc hết tim: `GameManager.OnEndGame(isWin)`.")
       +T(["Tình huống","Xử lý"],[["Ngón tay di chuyển quá ngưỡng","Tính là kéo cảnh, không phải chạm"],["Có ngón thứ hai","Chuyển sang zoom, hủy lần chạm"],["Chạm lên nút UI","Bỏ qua"],["Trúng mèo đã tìm","Bỏ qua, không trừ tim"],["Không trúng gì","Bỏ qua ở level thường, trừ tim ở chế độ thử thách"]])),
     ("ket-thuc","Kết thúc level",code("""
// GameManager.cs
// ham duoc goi khi du meo hoac het tim
public void OnEndGame(bool isWin)
{
    if (gameState == GameState.EndGame) return;
    ChangeState(GameState.EndGame);

    if (isWin) DataManager.OnWinLevel();   // tang level va luu ngay
    StartCoroutine(UIController.ShowEndGameMenu(isWin));
}

// nut Next tren CanvasVictory
public void NextLevel()
{
    AdsManager.TryShowInterstitial(PlayGame);
}

// xem quang cao xong tren CanvasFail
public void Revive()
{
    DataManager.GetCurrentLevel().AddHeart(1);
    ChangeState(GameState.Playing);
}
""")+tree("""
Hai điểm cần giữ:
  Level được tăng và lưu ngay khi thắng. Bấm Next hay về menu đều chỉ cần nạp level hiện tại, và tắt app lúc xem quảng cáo cũng không mất tiến độ
  Không `Despawn()` level khi vừa thua, vì người chơi có thể hồi tim để chơi tiếp. Level chỉ bị hủy khi chơi lại, qua level hoặc về menu"""))])

    p("doi-tuong","Đối tượng trong level","Level, FindableItem, Cat, input và camera.",[
     ("level","Level",N+tree("""
`Level : MonoBehaviour`, mỗi level là một prefab
  `SpriteRenderer background`
  `List<FindableItem> items`: kéo sẵn trong prefab
  `int maxHeart = 3`
  `int heart`
  `int remaining`
  `OnInit()`: khởi tạo từng item, đặt `heart` và `remaining`, đọc lại tiến độ nếu đang chơi dở
  `Despawn()`: trả hiệu ứng về pool, xóa cache collider
  `OnTap(Vector2 worldPos)`
  `OnItemFound(FindableItem item)`
  `OnMiss(Vector2 worldPos)`
  `AddHeart(int amount)`
  `GetHintItem()`: trả về một vật chưa tìm""")+code("""
// Level.cs
// ham duoc goi tu InputManager khi nguoi choi cham vao canh
public void OnTap(Vector2 worldPos)
{
    float radius = touchRadiusPx * CameraController.GetWorldPerPixel();
    int count = Physics2D.OverlapCircle(worldPos, radius, itemFilter, hits);

    FindableItem nearest = null;
    float minDistance = float.MaxValue;
    for (int i = 0; i < count; i++)
    {
        FindableItem item = MyCache.GetItem(hits[i]);
        if (item == null || item.IsFound()) continue;

        float distance = ((Vector2)item.TF.position - worldPos).sqrMagnitude;
        if (distance < minDistance)
        {
            minDistance = distance;
            nearest = item;
        }
    }

    if (nearest != null) OnItemFound(nearest);
    else if (count == 0) OnMiss(worldPos);   // chi trung meo da tim thi bo qua
}

private void OnItemFound(FindableItem item)
{
    item.OnFound();
    remaining--;
    DataManager.SaveFoundItem(item.GetID());
    UIController.UpdateRemaining(remaining);
    if (remaining <= 0) GameManager.OnEndGame(true);
}

private void OnMiss(Vector2 worldPos)
{
    heart--;
    SimplePool.Spawn<MissMark>(PoolType.MissMark, worldPos, Quaternion.identity).OnInit();
    UIController.UpdateHeart(heart);
    if (heart <= 0) GameManager.OnEndGame(false);
}
""")),
     ("item","FindableItem và Cat",tree("""
`FindableItem : MonoBehaviour`, lớp cha của mọi vật cần tìm
  `int id`: cố định trong level, dùng để lưu
  `bool isFound`
  `Collider2D col`: `PolygonCollider2D` hoặc `CircleCollider2D`
  `virtual OnInit()`: đặt `isFound = false`
  `virtual OnFound()`: đánh dấu, gọi `FoundCircle` từ pool. Giữ collider để chạm lại không bị tính là sai
`Cat : FindableItem`
  `CatType type`: chọn tiếng meo, sau này ghi vào album
  `HideType hideType`: kiểu giấu, để thống kê độ khó
  `override OnFound()`: gọi `base.OnFound()` rồi phát tiếng meo
`OtherItem : FindableItem`: cho level tìm vật khác, không phải sửa `Level`
Mèo nằm sẵn trong prefab level nên không cần pool. Pool dành cho `FoundCircle`, `MissMark`, `FoundEffect`""")),
     ("input","InputManager",tree("""
`OnInit(Level level)`: nhận level đang chơi. `Despawn()`: ngừng nhận chạm
Trong `Update()`: return ngay nếu state khác `Playing`
  Nhấn xuống: lưu vị trí, `isDragging = false`, bỏ qua nếu đang nằm trên UI
  Di chuyển quá `tapSlop`: `isDragging = true`, gọi `CameraController.Pan()`
  Có 2 ngón: gọi `CameraController.Zoom()`, hủy lần chạm
  Nhả tay mà chưa kéo: gọi `Level.OnTap()`
`tapSlop` tính theo dpi để máy nào cũng như nhau""")),
     ("camera","CameraController",tree("""
Dùng camera orthographic
  `float minSize, maxSize`
  `Bounds sceneBounds`: lấy từ `Level.background`
  `OnInit(Level level)`: đặt khung vừa cảnh
  `Pan(Vector2 delta)`, `Zoom(float ratio, Vector2 center)`
  `Clamp()`: không cho nhìn ra ngoài ảnh nền
  `FocusTo(Vector2 pos)`: lướt tới mèo khi dùng hint
  `GetWorldPerPixel()`: `orthographicSize * 2 / Screen.height`""")),
     ("hint","Hint",steps("`CanvasGamePlay.HintButton()` gọi `LevelManager.UseHint()`.","Hết hint: mở `CanvasHint` để xem quảng cáo.","Còn hint: lấy `Level.GetHintItem()`, camera lướt tới, khoanh vùng quanh mèo.","Trừ hint, lưu. Khóa nút tới khi hiệu ứng xong để tránh mất hai hint.")),
     ("che-do","Level đặc biệt",tree("""
Level có đồng hồ: gắn thêm component `LevelTimer` vào prefab. Hết giờ thì gọi `GameManager.OnEndGame(false)`
Level tìm vật khác: thêm `OtherItem` vào `items`
Nhờ vậy `Level` không cần if theo từng chế độ"""))])

    p("quan-ly","Các lớp quản lý","Mỗi manager lo một việc, và những canvas trong game.",[
     ("manager","Manager",N+tree("""
Mọi manager kế thừa `Singleton<T>`
`GameManager`: quản lý trạng thái game
  `GameState gameState`
  `OnInit()`, `PlayGame()`, `NextLevel()`, `OnMainMenu()`, `LoadingComplete()`
  `OnEndGame(bool isWin)`, `Revive()`
  `ChangeState(GameState newState)`, `GetGameState()`
`LevelManager`: quản lý vòng đời level
  `OnPlayGame()`, `OnPause()`, `OnContinue(GameState newState)`, `Despawn()`
  `UseHint()`
`DataManager`: nạp level và giữ dữ liệu người chơi
  `LoadLevel(int index)`, `DespawnCurrentLevel()`, `GetCurrentLevel()`, `GetPlayerData()`
  `OnWinLevel()`, `SaveFoundItem(int id)`, `AddHint(int amount)`
`UIController`: thứ tự hiện các canvas
  `ShowMenu()`, `ShowGamePlay()`, `ShowLoading()`, `ShowEndGameMenu(bool isWin)`
  `UpdateRemaining(int)`, `UpdateHeart(int)`, `UpdateHint(int)`
`UIManager`: tạo, mở và đóng canvas
  `Open<T>()`, `CloseUI<T>(float time)`, `CloseAll()`
  `UICanvas`: có `Setup()`, `Open()`, `Close()`. Chừa tai thỏ bằng `Screen.safeArea`
`SoundManager`: nhạc và hiệu ứng, chỉ bật tắt
  `PlaySound(SoundID)`, `PlayFx(FxID)`, `ChangeSound(SoundID, float time)`
  `PlayMeow(CatType type)`
`AdsManager`
  `TryShowInterstitial(Action onDone)`
  `ShowRewarded(Action onReward)`
`SimplePool`: tái sử dụng hiệu ứng, mỗi loại là một `GameUnit` có `PoolType`
  `Spawn<T>()`, `Despawn()`, `CollectAll()`""")),
     ("enum","MyNamespace",code("""
public enum SoundID  { BG_MainMenu = 0, BG_GamePlay = 1 }
public enum FxID     { SFX_ButtonClick = 0, SFX_Found = 1, SFX_Miss = 2,
                       SFX_Hint = 3, SFX_Win = 4, SFX_Lose = 5 }
public enum GameState{ OnMain = 0, Playing = 1, EndGame = 2, Pause = 3 }
public enum PoolType { FoundCircle = 0, MissMark = 1, FoundEffect = 2 }
public enum CatType  { None = 0, Orange = 1, Black = 2, White = 3, Gray = 4, Siamese = 5 }
public enum HideType { Visible = 0, Costume = 1, Object = 2, Picture = 3,
                       Covered = 4, SameColor = 5 }
""")),
     ("ui","Các canvas",T(["Canvas","Nội dung","Nút gọi tới"],R([["`CanvasMainMenu`","Level hiện tại","`GameManager.PlayGame()`"],["`CanvasLoading`","Thanh chạy","Xong thì `GameManager.LoadingComplete()`"],["`CanvasGamePlay`","Số mèo còn lại, tim, hint","`LevelManager.UseHint()`, mở `CanvasSettings`"],["`CanvasSettings`","Nhạc, hiệu ứng, về menu, chơi lại","`OnPause()` khi mở, `OnContinue()` khi đóng"],["`CanvasVictory`","Hoàn thành level","`GameManager.NextLevel()`"],["`CanvasFail`","Hồi tim, chơi lại","`AdsManager.ShowRewarded(GameManager.Revive)`, `GameManager.PlayGame()`"],["`CanvasHint`","Xem quảng cáo lấy hint","`AdsManager.ShowRewarded()`"],["`CanvasShop`","No Ads, gói hint","Mua hàng"]]))+"<p><code>CanvasSettings</code> dùng chung cho menu và gameplay: <code>SetState(UICanvas canvas)</code> xem nó được mở từ đâu để hiện đúng nút.</p>"),
     ("quang-cao","AdsManager",code("""
// ham duoc goi khi chuyen level, onDone luon duoc goi du co quang cao hay khong
public void TryShowInterstitial(Action onDone)
{
    PlayerData playerData = DataManager.GetPlayerData();
    bool canShow = !playerData.GetIsNoAds()
        && playerData.GetCurrentLevel() > adsConfig.minLevel
        && Time.realtimeSinceStartup - lastShowTime >= adsConfig.minInterval
        && IsInterstitialReady();

    if (!canShow)
    {
        onDone?.Invoke();
        return;
    }

    ShowInterstitial(() =>
    {
        lastShowTime = Time.realtimeSinceStartup;
        onDone?.Invoke();
    });
}
"""))])

    p("du-lieu","Dữ liệu và tối ưu","Data tĩnh, data động, cách lưu và những điểm cần tối ưu.",[
     ("data-tinh","Data tĩnh",N+tree("""
`MapDataSO`
  `int levelCount` và đường dẫn level: `Resources.LoadAsync<Level>("Level/Level" + id)`
  Không giữ thẳng `List<Level>`, vì như vậy mọi ảnh nền lớn bị nạp vào bộ nhớ cùng lúc
  Khi cần tải level từ server thì chuyển sang Addressables, chỉ sửa trong `DataManager.LoadLevel()`
  `GetLoopLevel(int level)`: hết level thì quay lại từ một mốc, ví dụ level 50
`CatDataSO`
  `AudioClip GetMeow(CatType type)`
  `string GetName(CatType type)`
`AdsConfigSO`
  `int minLevel`, `float minInterval`""")),
     ("data-dong","Data động",code("""
[Serializable]
public class PlayerSaveData
{
    public bool isSoundOn;
    public bool isSFXOn;
    public int currentLevel;
    public int hint;
    public bool isNoAds;
    public int playingLevel;       // level dang choi do
    public int heart;
    public List<int> foundItems;   // id cac meo da tim trong level do
}
""")+tree("""
`PlayerData` lưu bằng `JsonUtility.ToJson` rồi `PlayerPrefs.SetString(Variables.SAVE_KEY, json)`
Level đi thẳng nên chỉ cần lưu số level hiện tại, không cần danh sách level đã mở
Lưu khi thắng, tìm được mèo, trừ tim, dùng hint. Lưu thêm trong `OnApplicationPause`""")),
     ("tool","Tool tạo level",tree("""
Dùng `[ContextMenu]` gắn vào `Level`:
  `Setup Items`: gom mọi `FindableItem` con vào `items`, tự gán `id`
  `Validate`: báo lỗi nếu trùng id, thiếu collider, mèo nằm ngoài ảnh nền""")),
     ("toi-uu","Tối ưu",tree("""
Chỉ giữ level đang chơi, `Resources.UnloadUnusedAssets()` sau khi đổi level
Xóa `MyCache` trong `Level.Despawn()`, tránh giữ collider của level cũ
Ảnh nền nén ASTC, mèo gom vào Sprite Atlas
Cache `Transform` qua `TF` như `GameUnit`, không gọi `GetComponent` trong `Update`
UI chạy được 1080x1920, 720x1600, 3:4""")),
     ("thu-tu","Thứ tự nên code",'<ol>'+"".join(f"<li>{c(x)}</li>" for x in ["Khung chung: `Singleton`, `SimplePool`, `UIManager`, các manager và `GameState`.","Một `Level` prefab: chạm mèo, đếm, thắng.","`CameraController` và `InputManager`: kéo, zoom, phân biệt với chạm.","Tim, `CanvasFail`, chơi lại.","`PlayerData`, nạp level theo đường dẫn, tool `Setup Items`.","Hint, âm thanh, hiệu ứng từ pool.","`AdsManager`, hồi tim, No Ads."])+"</ol>")])
