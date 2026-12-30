# Thiết kế bản Unity

Project: `unity/FindTheCat2`, Unity 6000.3.28f1, project **2D dùng Built-in Render Pipeline** (không dùng URP). Demo đã chuyển xong, chơi được trong Editor.

File này ghi **quy ước và lý do**, không chép lại code. Muốn biết code chạy thế nào thì đọc code. Cách chơi và giao diện theo demo (`concepts/demo/src`), chỗ khác demo ghi ở mục 12.

---

## 1. Việc còn lại

| Việc | Ghi chú |
|---|---|
| Thử trên điện thoại | Cảm giác kéo và zoom, tai thỏ, âm thanh, tốc độ, bộ nhớ, màn tablet |
| Ảnh nền nét hơn | Đang 1254 px, zoom vào bị mờ còn vật thì nét nên dễ lộ. Cần ít nhất 2508 px trước khi phát hành. Thay ảnh không phải sửa code |
| Thêm tranh | Mới có 10, từ level 11 gặp lại tranh cũ |
| Đặt tay khoảng 50 level | Làm trước khi phát hành, vì đổi `loopMaps` sau đó là đổi tranh của người đang chơi |
| Chỗ để project | **Cần chốt.** Repo đang public nên ai cũng tải được tranh. Đề nghị chuyển sang private |
| Âm thanh | Đang là WAV tạo theo công thức của demo |
| Quảng cáo, mua hàng, thống kê | Chưa có SDK, đang là quảng cáo giả |

---

## 2. Kiến trúc

**Năm nguyên tắc**

1. **Một việc chỉ có một chỗ làm.** Tìm được vật, dù chạm tay hay đũa phép, đều qua `LevelManager.OnItemFound()`. Có được nhận chạm không thì chỉ hỏi `GameManager.IsPlaying`.
2. **Luật tách khỏi hình.** Luật sinh level, vùng chạm là C# thuần trong `Rule`, không dùng `UnityEngine`.
3. **Con số nằm trong ScriptableObject**, sửa trong Inspector.
4. **Lưu trước, diễn sau.** Cộng quà và lưu xong mới hiện popup.
5. **Ai tạo thì người đó dọn.** Mỗi `OnInit()` có `Despawn()` đi kèm.

```
                        GameManager
              |                |                |
        LevelManager       DataManager      UIController -- UIManager -- UICanvas
              |                |
   Level, Camera, Input    PlayerData, LevelSlot (Addressables)
     |
   Item
```

Trên gọi xuống dưới. Chỉ ba chỗ gọi ngược lên: `InputManager` gọi `LevelManager`, `LevelManager` gọi `GameManager.OnEndGame()`, canvas gọi manager khi bấm nút. `Level`, `Item`, `CameraController` không gọi manager nào.

| Lớp | Lo | Không lo |
|---|---|---|
| `GameManager` | `GameState`, vào level, về Home, thắng, thua, hồi sinh | Đếm vật, tính quà |
| `LevelManager` | Chạm trúng hay trượt, tim, đồng hồ, khôi phục ván dở | Vẽ, phát tiếng, mở popup |
| `Level` | Bật vật, đặt đồ phụ, tìm vật tại điểm chạm | Level số mấy, thường hay Daily |
| `DataManager` | Giữ `PlayerData`, tải và trả level, ghi save | Cộng bao nhiêu quà |
| `RewardManager` | Mọi thứ cộng vào save: hint, chìa khóa, quà, nhiệm vụ, album | Hiện popup |
| `HelpManager` | Kính lúp, đũa phép, vật tự kêu | Trừ hint (nhờ `RewardManager`) |
| `EffectManager` | Lấy hiệu ứng từ pool và cho chạy | Đổi dữ liệu |
| `UIController` | Khi nào hiện canvas nào, chuỗi popup ở Home | Tạo, hủy canvas |
| `UIManager` | Tạo, mở, đóng canvas | Canvas để làm gì |
| `InputManager` | Phân biệt chạm, kéo, zoom | Đã chạm trúng vật gì |

`Singleton` **không tự tạo object khi thiếu**, chỉ báo lỗi, vì object tự tạo sẽ trống hết ô trong Inspector. Mọi manager đặt sẵn trong `Game.unity`.

---

## 3. Thư mục và quy tắc đặt file

Cây thư mục xem ở `.claude/rules/kien-truc-unity.md`.

- **Thư mục `LevelX` không trỏ sang `LevelX` khác.** Thứ dùng chung đưa ra `Art`, nếu không tải một level sẽ kéo theo cả level kia.
- Bốn asmdef: `Game.Runtime` (gốc `_Game`, bao luôn `Levels/LevelX/Scripts`), `Game.Rule` (tắt tham chiếu engine), `Game.Editor`, `Game.Tests`.
- Enum dùng trong luật nằm ở `Rule/RuleEnums.cs`, vẫn chung namespace `MyNamespace`.
- Mọi sprite pivot Center. `ArtImporter` tự đặt cho ảnh mới kéo vào `_Game`.
- Vật cần xoay, nảy thì để hình trong object con rồi xoay object con.
- Comment nói *để làm gì* hoặc *vì sao*, không đọc lại tên hàm.

---

## 4. Level

**`level` và `mapId` là hai số khác nhau.** `level` là số người chơi thấy, tăng mãi. `mapId` là số thư mục chứa tranh. Level 1 đến 10 dùng thư mục cùng số, từ level 11 quay vòng theo `loopMaps`, có lúc lật ngang và đổi chỗ đồ phụ.

### 4.1 Scene `LevelX.unity`

```
Level            component Level (object gốc duy nhất)
└── Root         lật ngang bằng scale x = -1
    ├── Background
    ├── MainItems    Item_00, Item_01 ... các vật chính, kéo thả trực tiếp
    ├── Spots    chỗ đặt đồ phụ
    └── Special  vật đặc biệt (mèo meme), mỗi tranh một con
```

- Không để Camera, AudioListener, EventSystem, Canvas hay manager trong scene level.
- Build Settings chỉ có `Loading` rồi tới `Game`. Không thêm scene level, level đi qua Addressables.
- Bát, cá, chìa khóa không nằm sẵn trong scene, lấy từ pool rồi đặt vào `Spots`.
- Script trong scene level không kéo thả được object của `Game.unity`, để `LevelManager` truyền vào.
- Level tải xong tự ẩn trong `Awake`, chỉ hiện khi `OnInit` chạy. Chơi lại cùng tranh thì không tải lại scene, nên level có script riêng phải trả mọi thứ về ban đầu trong `OnInit()`.
- **Thứ tự trong `mainItems` và `spots` là id lưu trong save: chỉ thêm vào cuối, không đổi thứ tự, không xóa giữa chừng.**
- Đang mở `LevelX.unity` mà bấm Play thì game chạy từ `Loading.unity` và vào thẳng tranh đó.

### 4.2 Cấu hình và luật sinh level

- `LevelConfig` là kết quả đã tính xong: tranh nào, vật nào, đồ phụ ở đâu. `Level` chỉ đọc cái này.
- `MapDataSO` chỉ giữ con số. **Kéo hình hay vật của level vào đây thì Unity gói chúng vào bản chính**, Addressables thành vô nghĩa.
- `mapInfos` do `LevelValidator` điền, không sửa tay.
- `loopMaps` để riêng, nên thêm thư mục mới không làm đổi level của người đang chơi. **Số tranh trong đó không được chia hết cho 3**, nếu không có tranh không bao giờ xuất hiện.
- `SeededPick` là bộ sinh số giống demo. Không dùng `UnityEngine.Random`, vì cùng level thì mọi máy, mọi lần mở phải ra giống nhau.

### 4.3 Vật cần tìm

| `ItemType` | Hiện là |
|---|---|
| `Main` | Mèo |
| `SideA` | Bát |
| `SideB` | Cá đồ chơi |
| `Key` | Chìa khóa |

- Vật bị che một phần (ngồi trong ủng, giỏ) có thêm hình nguyên con `Item_XX_Pop`, gắn vào `popSprite`. Con không bị che thì để trống ô đó.
- Đồ phụ đứng trên mặt phẳng nhờ `baseHeight`, đặt trong prefab.
- Đồ phụ phải trả về pool **trước khi** gỡ scene level, nếu không pool giữ object đã hủy.

### 4.4 Vật đặc biệt (mèo meme)

- Mỗi tranh có một con `Special` đặt sẵn trong scene. `LevelEntry.isSpecial` quyết định level nào bật nó, hiện là level 1 đến 10. `hideIds` là các vật chính nhường chỗ cho nó.
- Nó là vật chính mang id 900 (`FoundRule.SPECIAL_ID`), nên đếm, kính lúp, lưu ván dở chạy như vật thường. Album của nó lưu riêng ở `PlayerSaveData.specials` theo `mapId`.
- Bấm trúng thì mở `CanvasSpecial`, là popup nên game tự tạm dừng. Đũa phép tìm hộ thì bay như vật thường.
- Hai hình trong `LevelX/Textures`: `Special.png` có viền nâu để đặt trong cảnh, `Special_Pop.png` có viền trắng để phóng to và làm sticker. Ảnh nhỏ cho album ở `Art/SpecialThumbs`.
- Tên và câu chữ ở `SpecialDataSO`. Tự vẽ và tự nghĩ câu, **không dùng ảnh hay nhân vật meme có chủ**.
- Nhập từ demo: `export_special.py`, rồi menu **Game/Level/Them vat dac biet con thieu**.

---

## 5. Chạm và camera

- **Không dùng Collider2D.** Luật là "trong vòng tròn hoặc trong khung, lấy vật gần tâm nhất, thu nhỏ cảnh thì vùng chạm tự nới". Collider phải chỉnh lại cỡ mỗi lần zoom. Xem `HitRule`.
- `dp` tính theo bề ngang màn hình lấy chuẩn 411 dp, không dùng `Screen.dpi` vì nhiều máy báo sai.
- Quá 8 dp mới tính là kéo. Đã có ngón thứ hai thì nhấc tay không tính là chạm. Ngón đặt xuống trên nút UI thì bỏ qua tới khi nhấc.
- Mức nhỏ nhất là cảnh phủ kín phần dưới thanh trên. Các mức zoom khác chỉnh ở `CameraController` trong `Game.unity`.
- Chạm tay vào màn hình thì dừng chuyển động camera ngay.
- Camera tắt HDR và MSAA, không có đèn, không đổ bóng.
- Rung màn là rung object cha `CameraRig`, không phá vị trí đang kéo.

---

## 6. Luồng game và tải level

**Mở game:** `Loading.unity` chạy đầu tiên, thật nhẹ. `LoadingManager` mở `Game.unity` chồng lên, thanh nạp chạy theo tiến độ thật của `Game.unity` và level sắp chơi, xong thì gọi `GameManager.EnterGame()`. Màn hình che kín rồi mới gỡ scene Loading. Khởi tạo SDK, đăng nhập sau này để ở đây.

**Đổi màn:** mọi lần đổi màn đi qua `UIController.CoCover()` và `CoUncover()`. `CanvasTransition` khoét một lỗ hình mặt, bát, tim hoặc sao: thu nhỏ tới khi kín, đổi màn, rồi phóng to ra, mỗi chiều 0,5 giây. Tải quá 0,4 giây thì hiện thanh nạp. Thêm hình: xuất bằng `export_wipe.py`, kéo vào ô `shapes`. Hình phải đủ mập ở giữa, dẹt như con cá thì phải phóng rất to mới mở hết.

`OnMain` → `Loading` → `Playing` → `EndGame` → `OnMain`

- **Không có trạng thái Pause.** Có popup chồng popup, mỗi popup tự tạm dừng rồi tự trả lại thì đóng sai thứ tự là kẹt. `IsPlaying` hỏi thẳng "có popup nào đang mở không".
- `OnEndGame` chỉ nhận khi đang `Playing`, nên hết giờ đúng lúc tìm vật cuối thì chỉ tính kết quả đến trước.
- Tải lỗi thì về Home và báo thử lại, không kẹt ở màn che. Bấm Home khi đang tải thì phần tải chạy nốt và dùng lại sau.
- `DataManager` có hai ô `LevelSlot`: đang chơi và tải trước.
- **Không dùng `activateOnLoad: false` để tải trước**, vì Unity giữ cả hàng đợi, mọi thứ tải sau đứng chờ.

---

## 7. UI

- Mỗi màn, mỗi popup là một class kế thừa `UICanvas`, prefab **trùng tên class** trong `Resources/UI`, chỉ nạp khi mở lần đầu.
- `UICanvas` có ô `layer`, `isPopup`, `card` (tấm bảng nảy khi mở), `safeArea` (phần tránh tai thỏ).
- Hàng nút dưới Home xếp theo thứ tự mở khóa: Wheel, Daily, Keys, Tasks. Đổi level mở khóa thì xếp lại nút.
- Năm lớp trong `Game.unity`: CanvasScreen 0, CanvasEffect 10, CanvasPopup 20, CanvasEffectTop 25, CanvasCover 30.
- **Màn chuẩn 1080 × 1920.** `CanvasScaler` đặt cỡ này, chế độ Expand, nên số trong Inspector là pixel trên màn chuẩn. Lấy số từ `style.css` của demo thì nhân **2,25** (khung demo rộng 480).
- Hình trong `Art/UI` xuất từ demo: 4 px ảnh bằng 3 đơn vị, `ArtImporter` tự đặt.
- Chuỗi popup ở Home do `UIController.CoHomePopups()` chạy từng cái: hộp quà, mốc chìa khóa, tính năng mới. Popup không tự gọi popup sau.
- **Hình album:** có sẵn hình đầu, xong mỗi 5 level nhận thêm một. Giữa Home là hình mới nhận nhất, bóng ở ô cuối trên dây là hình sắp nhận. Hỏi số hình đã có ở `RewardManager.CardCount`.
- **Màn thắng** là ảnh trọn cảnh, không có vật nào, thêm sticker vật đặc biệt nếu level có. Level lật thì ảnh cũng lật.
- **Nền Home:** `HomeSceneSO` giữ danh sách nền, mỗi nền có tranh ngày, tranh đêm và thứ bay. Cứ `AlbumStep` level đổi một nền, hết thì quay lại nền đầu. `HomeScenery` chọn tranh, `HomeAir` là một con bướm, cánh hoa, bóng bay hay đom đóm.
- **Bấm vào hình giữa Home** thì hình nhún, kêu và nói một câu (`TalkBubble`). Câu nói và quầng sáng quanh hình để trong `AlbumDataSO`.
- **Night:** `ThemeSO` có hai bộ màu, `ThemeItem` gắn vào từng Image và Text để chọn vai trò màu. Home đổi hẳn sang tranh đêm. Không đụng tranh level.
- **Không gian màu là Gamma**, để màu và độ trong giống trình duyệt.
- **Chữ có viền** dùng shader `Mobile/Distance Field - 2 Pass`, vẽ hết viền rồi mới vẽ mặt chữ. Giữ `Face Dilate` bằng 0. Shader này chỉ hiện đủ trong canvas Overlay.
- **Khoảng cách chữ** chỉnh một chỗ trong `Fonts/Lilita SDF`: `normalSpacingOffset` là 2, dấu cách rộng 27 (font gốc 17). Tạo lại font thì phải đặt lại hai số này.

---

## 8. Hiệu ứng và pool

- Hiệu ứng là Image trong canvas (`UIUnit`), nên cỡ không đổi theo mức zoom. Riêng `HintRing` nằm trong cảnh để bám theo vật.
- Nhịp tìm được vật: hình nguyên con bật ra tại chỗ, 0,48 giây sau bay về ô đếm, 0,91 giây thì tới. Vật cuối bay ra giữa màn trước.
- **Dữ liệu đổi ngay lúc chạm**, hiệu ứng chạy sau, nên bấm nhanh nhiều vật không phải chờ.
- Cảnh lật thì hình bật ra cũng lật.
- Daily đen trắng dùng shader `Game/SpriteGray`. Shader mới viết theo Built-in (`UnityCG.cginc`), không dùng thư viện của URP. Tìm được thì đổi về material thường để vật lên màu.
- `OnDespawn()` là chỗ dừng tween. Quên là vật đã về pool mà vẫn tự di chuyển.
- Số lượng chuẩn bị sẵn đặt ở `PoolControl` trong `Game.unity`.

---

## 9. Quà, trợ giúp, quảng cáo

- Mọi thứ có lợi cho người chơi đi qua `RewardManager`, sau này gắn thống kê ở một chỗ.
- `TryClaim...()` **cộng và lưu ngay**, trả về số lượng để popup hiện. Xem quảng cáo x3 thì cộng thêm phần chênh.
- Chơi lại thì trả lại chìa khóa nhặt trong lần đó, hint đã dùng không trả.
- Đang có vòng khoanh mà bấm kính lúp tiếp thì chỉ lướt lại, không trừ hint.
- Ngày mới tính theo giờ máy, nên chỉnh giờ là gian lận được. Chấp nhận vì chưa có server.
- `AdsManager`: gắn SDK thật chỉ sửa trong lớp này. `onDone` của `TryShowInterstitial` **luôn phải được gọi**, nếu không người chơi kẹt.

| Muốn chỉnh | Mở file |
|---|---|
| Vật tự kêu, đũa phép | `HelpConfigSO` |
| Hộp quà, chìa khóa, nhiệm vụ, vòng quay, mốc mở tính năng | `RewardConfigSO` |
| Daily: số vật, giờ, tim | `DailyConfigSO` |
| Quảng cáo giữa level (đang tắt) | `AdsConfigSO` |
| Level đặt tay, tranh quay vòng, chìa khóa mỗi level | `MapDataSO` |

---

## 10. Lưu dữ liệu

- `PlayerSaveData` ghi JSON vào `PlayerPrefs`. `JsonUtility` không lưu được Dictionary nên dùng List.
- **Chỉ thêm field, không đổi tên field đã phát hành.** `version` để sau này chuyển cấu trúc.
- Mỗi lần thắng ghi một bản dự phòng. Save chính hỏng thì mất nhiều nhất một level.
- `mapId` nằm trong save, nên không đổi số thư mục level đã phát hành.
- Id vật là loại × 1000 + số thứ tự. Bản cập nhật đổi chỗ đồ phụ thì `FoundRule.Restore` giữ nguyên **số lượng** đã tìm.

---

## 11. Addressables và tranh

**Ba quy tắc**

1. Mỗi lần `LoadSceneAsync` có đúng một lần `UnloadSceneAsync`. Thiếu thì bộ nhớ tăng mãi, thừa thì báo lỗi. Chỉ `LevelSlot` được gọi.
2. Scene tải bằng Addressables phải gỡ bằng Addressables, không dùng `SceneManager`.
3. Một thứ không vừa nằm trong bundle, vừa nằm trong `Resources` hoặc `Game.unity`, nếu không bản build chứa hai bản.

- Mỗi level một group, địa chỉ là `Level` + `mapId`, hiện để Local, mỗi gói khoảng 6 MB.
- Bình thường để *Use Asset Database*. **Trước mỗi lần build phải thử *Use Existing Build***, vì lỗi thiếu ảnh chỉ hiện ở chế độ đó.
- Sau này tải tranh từ server thì đổi group sang Remote. Level có script riêng vẫn phải cập nhật app, vì code không tải được từ server.

**Đưa tranh từ demo sang**

1. `concepts/demo/src/tools/unity/export_levels.py` đổi WebP sang PNG, chia vào từng `LevelX` kèm `level_import.json`.
2. Menu **Game/Level/Dung cac level con thieu** dựng scene, atlas và địa chỉ. Không ghi đè scene đã có. Từ lúc đó scene là bản chính, không phải file json.
3. Menu **Game/Level/Kiem tra moi level** báo lỗi và điền `MapDataSO`.

- Vật xuất nét gấp 3 lần cỡ trong cảnh. Hình trong cảnh và hình bật ra đều lấy từ một ảnh nguyên con.
- Muốn biết con nào bị che thì so phần trong suốt của `c/` và `e/`, không so khung, vì nhiều con bị che mà khung vẫn nguyên.
- Nền Home và quầng sáng xuất bằng `export_home.py`. Nền để `.jpg` cho nhẹ repo, vào game vẫn nén ASTC như ảnh khác.
- Tắt mipmap và Read/Write. Điện thoại dùng ASTC 6x6 cho nền, 4x4 cho hình còn lại.

---

## 12. Khác demo

| Chỗ | Demo | Unity |
|---|---|---|
| Nhận quà | Bấm Claim mới cộng, tắt trang là mất | Cộng và lưu trước khi hiện popup |
| Khoảng cách chữ | Sát | Thoáng hơn |

---

## 13. Thêm thứ mới

| Muốn thêm | Làm gì | Sửa code chơi? |
|---|---|---|
| Tranh mới | Tạo thư mục `LevelX`, dựng scene, chạy *Kiem tra moi level*, thêm dòng trong `MapDataSO`, thêm tên và ảnh nhỏ vào `AlbumDataSO`, `ItemThumbSO`, thêm vật đặc biệt vào `SpecialDataSO` | Không |
| Thêm vật vào level cũ | Thêm vào **cuối** `mainItems`, chạy *Kiem tra moi level*, thêm ảnh nhỏ vào `ItemThumbSO` | Không |
| Đổi mèo sang con khác | Thay hình trong level, `AlbumDataSO`, `ItemThumbSO`, tiếng kêu trong `SoundDataSO`, chữ trong canvas | Không |
| Nền Home mới | Kéo hai ảnh ngày và đêm (tỉ lệ 9:16) vào `Art/Home`, thêm dòng trong `HomeSceneSO` | Không |
| Level có trò riêng | Class kế thừa `Level` trong `LevelX/Scripts`, gắn vào object gốc | Không |
| Đồ phụ mới | Thêm `ItemType`, `PoolType`, prefab, cột số lượng trong `LevelEntry` | `LevelRule`, `FoundRule`, `Level.ToPoolType` |
| Popup mới | Class kế thừa `UICanvas`, prefab trùng tên trong `Resources/UI`, tick `isPopup` | Không |
| Hiệu ứng mới | Class kế thừa `UIUnit`, thêm `PoolType`, thêm vào `PoolControl` | Không |
| Chế độ chơi mới | Thêm `LevelMode`, hàm tạo `LevelConfig` | `LevelManager`. Từ ba chế độ trở lên thì tách luật ra lớp riêng |

---

## 14. Kiểm thử

- `RuleTest`: so luật level, Daily, vùng chạm với kết quả của demo (`DemoGolden.txt`), khôi phục ván dở, save. **Cố ý đổi luật hoặc bảng level thì phải sửa cả file mẫu.**
- `AssetTest`: `LevelValidator` không báo lỗi, đủ prefab canvas, pivot Center, không mất script.
- Chưa có PlayMode test tự chơi.
