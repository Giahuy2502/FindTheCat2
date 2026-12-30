## Lệnh

```bash
# Demo: mở http://localhost:5179 (đừng mở bằng file:///, sẽ thiếu ảnh)
python concepts/demo/src/serve.py

# Sau khi sửa demo: gộp src thành index.html và doi-chieu.html
cd concepts/demo/src && node --check game.js && python build.py && python -X utf8 check.py

# Dựng lại wiki (sửa trong web/tools, không sửa tay web/docs)
cd web && python -X utf8 tools/build.py
```

Trong Unity:

- Bấm Play ở scene nào cũng chạy từ `Loading.unity`. Đang mở `LevelX.unity` thì vào thẳng tranh đó.
- Menu **Game/Level/Kiem tra moi level**: chạy sau khi thêm hay sửa level, để điền số vật vào `MapDataSO`.
- Menu **Game/Level/Dung cac level con thieu**: dựng scene từ `level_import.json`, không ghi đè scene đã có.
- Menu **Game/Level/Them vat dac biet con thieu**: thêm mèo meme vào scene chưa có.
- Test: Window > General > Test Runner > EditMode.

Ghi chú:

- `?lvl=N` mở demo tại level N. **Tham số này đổi level đã lưu và xóa ván đang chơi dở.**
- `http://localhost:5179/doi-chieu.html` so mèo trong cảnh với mèo lúc bấm.
- Khi tự thử demo, dùng `http://127.0.0.1:5179` để không đụng vào ván của user ở `localhost`.
- Push lên `master` có thay đổi trong `web/docs` thì GitHub Pages tự đăng lại.
