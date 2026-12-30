---
paths:
  - "concepts/demo/**"
---

## Dữ liệu cảnh (`data.js`, mảng `SC`)

Tọa độ theo pixel trên cảnh 1254 × 1254, gốc ở **góc trên trái, trục y đi xuống**. Sang Unity phải đảo y.

```
name    tên cảnh
cats[i] [cx, cy, r,  l, t, w, h,  el, et, ew, eh]
        tâm và bán kính chạm | khung phần nhìn thấy | khung cả con
spots[] [x, y] điểm chạm mặt phẳng của đồ phụ (đáy món đồ, không phải tâm)
```

| Ảnh trong `concepts/demo/assets` | Dùng cho |
|---|---|
| `bg{s}.jpg` | Nền sạch của cảnh `s`, không có mèo |
| `c/{s}-{i}.webp` | Mèo đặt trong cảnh, đã cắt phần bị che |
| `e/{s}-{i}.webp` | Nguyên con, bật ra khi bấm và dùng trong album |
| `bowl`, `toy`, `key` + `-flat.webp` | Đồ phụ nằm trong cảnh, có sẵn bóng |
| `bowl`, `toy`, `key` + `-pop.webp` | Đồ phụ lúc bấm, không bóng |

Số thứ tự cảnh khác số level: `LEVELS[n-1].s` là cảnh của level `n`. Số mèo `i` là id lưu trong ván đang chơi và trong album, nên **chỉ thêm mèo vào cuối danh sách, không đổi thứ tự**.

Cảnh đang ở 1254 px, phóng to trên điện thoại sẽ hơi mờ. Cần bản nét hơn trước khi phát hành.
