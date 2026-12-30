---
paths:
  - "unity/**"
  - "UNITY_PLAN.md"
---

## Kiến trúc Unity

Theo cách tổ chức của repo https://github.com/Giahuy2502/Bridge-Race (`Assets/_Game`). Đọc lại repo đó trước khi viết code. Không nhắc tên repo này trong wiki.

```
Assets/_Game
├── Levels            Level1/ (Level1.unity, Textures, Fx, Scripts...), Level2/ ...  nạp bằng Addressables
├── Art               Tranh dùng chung
├── Extensions        Singleton, Pooling (GameUnit, PoolControl, SimplePool), UIManager (UICanvas, UIManager)
├── Resources/UI      Prefab canvas, tên trùng tên class
├── ScriptableObject  MapDataSO, RewardConfigSO, DailyConfigSO...
├── Scenes            Loading.unity (chạy đầu tiên), Game.unity (luôn mở: manager, camera, canvas)
├── Prefabs           Item (đồ phụ), Effect, UI
├── Audio, Fonts, Materials, Shaders
├── Editor, Tests     Công cụ dựng và kiểm tra level, test
└── Scripts           Manager, Map (Level, Item), Rule, Data (class SO), Effect, UI, CameraController, MyNamespace, PlayerData
```

- Vật cần tìm gọi là `Item`, `ItemType` là `Main`, `SideA`, `SideB`, `Key`. **Không đặt tên class hay biến theo con mèo**, vì sau này có thể đổi con khác.
- **Trước mỗi hàm có một dòng comment** nói hàm dùng làm gì, tiếng Việt không dấu.
- **Mọi sprite có pivot Center.** Vật đứng trên mặt phẳng thì bù bằng `baseHeight`, không đổi pivot.
- `level` là số người chơi thấy, `mapId` là số thư mục `LevelX`. Hết level đặt tay thì quay vòng các `mapId`.
- Level là scene `LevelX.unity`, mở chồng lên `Game.unity`. Trong scene level chỉ có một object gốc `Level`, không có Camera, EventSystem, Canvas hay manager.
- Chỉ `LevelSlot` gọi `Addressables.LoadSceneAsync` và `UnloadSceneAsync`. Thư mục `LevelX` không trỏ sang `LevelX` khác.
- `GameManager` giữ `GameState` và điều phối. `LevelManager` lo vòng đời level, `DataManager` nạp level và giữ `PlayerData`.
- `UIController` quyết định khi nào hiện canvas nào, `UIManager` chỉ mở và đóng. Canvas nhận bấm nút rồi gọi manager, không tự xử lý luật chơi.
- Manager kế thừa `Singleton<T>`, gọi nhau trực tiếp qua property: `private LevelManager LevelManager => LevelManager.Instance;`. Không dùng event bus hay DI.
- Đối tượng có cặp `OnInit()` / `Despawn()`, không tự khởi tạo trong `Start()`.
- Enum và hằng số để trong `MyNamespace`.
- Field để `[SerializeField] private`, không để `public`.
- Hiệu ứng lặp lại lấy từ `SimplePool`. Không gọi `GetComponent` hay `Find` trong `Update`.
- `PlayerData` lưu JSON vào `PlayerPrefs`: lưu khi tìm được vật, dùng kính lúp, thắng, và trong `OnApplicationPause`.
- Con số cân bằng để trong ScriptableObject, không viết cứng trong code.
- Chỉ giữ level đang chơi và level tải trước trong bộ nhớ, không kéo hình hay vật của level vào ScriptableObject hay `Game.unity`.
- Project 2D, Built-in Render Pipeline. Không thêm URP.
- Mọi lần đổi màn đi qua `UIController.CoCover()` và `CoUncover()`.
- Màn chuẩn 1080 × 1920, dọc, chừa tai thỏ bằng `Screen.safeArea`.

### Chi tiết trong `UNITY_PLAN.md`

Trước khi viết phần nào thì đọc mục đó trong plan, không cần đọc cả file. Tìm vị trí các mục bằng `grep -nE "^##+ " UNITY_PLAN.md`. Plan và file này khác nhau thì hỏi user. Plan khác code thì xem code rồi sửa lại plan.

| Khi làm | Đọc mục |
|---|---|
| Xem việc còn lại, điều chờ chốt | 1 |
| Lớp nào lo việc gì, ai gọi ai | 2 |
| Đặt file, asmdef, quy tắc ảnh | 3 |
| Scene `LevelX.unity`, `MapDataSO`, luật sinh level, `Item`, mèo meme | 4 |
| Vùng chạm, `InputManager`, `CameraController` | 5 |
| Chuyển trạng thái, tải và gỡ level | 6 |
| Canvas, popup, Night, chữ | 7 |
| Hiệu ứng, pool | 8 |
| Quà, kính lúp, quảng cáo, chỉnh con số | 9 |
| `PlayerData`, lưu và đọc | 10 |
| Addressables, nhập tranh, công cụ Editor | 11 |
| Chỗ cố ý khác demo | 12 |
| Thêm level, vật, popup, hiệu ứng, chế độ chơi | 13 |
| Test | 14 |
