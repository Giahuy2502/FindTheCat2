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
└── Scripts           Manager, Map (Level, Item), Rule, Effect, UI, CameraController, MyNamespace, PlayerData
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
- Màn dọc, chừa tai thỏ bằng `Screen.safeArea`.

### Chi tiết trong `UNITY_PLAN.md`

Trước khi viết phần nào thì đọc mục đó trong plan, không cần đọc cả file. Tìm vị trí các mục bằng `grep -nE "^##+ " UNITY_PLAN.md`. Plan và file này khác nhau thì hỏi user.

| Khi làm | Đọc mục |
|---|---|
| Xem điều gì đã chốt, điều gì còn chờ | 1 |
| Tạo thư mục, đặt file, asmdef | 4 |
| Singleton; pool; `UIManager`, `UICanvas` | 5.1; 5.2; 5.3 |
| Dựng scene `LevelX.unity` | 6.2 |
| `MapDataSO` và các ScriptableObject khác | 6.3, 6.5 |
| Luật sinh level | 6.4 |
| `PlayerData`, lưu và đọc | 12 |
| `GameManager`, chuyển trạng thái | 7 |
| Tải và gỡ level: `LevelSlot`, `DataManager`, Addressables | 7, 13 |
| `Level`, `Item` | 8.1 |
| Vùng chạm, `InputManager` | 8.2, 8.6 |
| `LevelManager`, khôi phục ván dở | 8.3, 8.4 |
| `CameraController` | 8.5 |
| Manager khác | 9 |
| Canvas, popup | 10 |
| Hiệu ứng khi tìm được vật | 11 |
| Nhập tranh, công cụ Editor, bộ nhớ | 13 |
| Viết test | 14 |
| Bắt đầu một bước mới | 15 |
| Lấy code từ Bridge-Race | 16 |
| Thêm level, loại vật, popup, hiệu ứng, chế độ chơi | 17 |
| Rủi ro, phần chưa kiểm | 18 |
