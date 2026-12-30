---
paths:
  - "concepts/demo/**"
---

## Luật chơi của demo

Con số nằm ở `CFG` và `LEVELS` đầu file `game.js`. Khi cần con số chính xác thì đọc ở đó, đừng chép từ đây.

- Level thường: không tim, không giờ, chạm trượt không sao. Tìm đủ mèo và đồ phụ thì xong.
- Vùng chạm rộng hơn hình; nhiều vật chồng vùng chạm thì lấy vật gần nhất.
- Nhịp 5 level: level chia hết cho 5 là level khó (thanh tím), xong thì nhận một mèo vào album. Mèo cao bồi có sẵn từ đầu. Con mới nhất đứng giữa Home, bóng ở ô cuối là con sắp nhận.
- Home có 4 nền (`PLACE`, ảnh `home-0..3.jpg`), cứ 5 level đổi một nền cùng lúc với mèo mới, hết thì quay lại nền đầu. Bấm vào mèo thì nó nhún, kêu và nói một câu (`TALK`).
- Level 1 đến 10 mỗi level giấu một mèo meme (`MEME` trong `game.js`), tính vào số mèo. Bấm trúng có màn riêng, lúc thắng thành sticker, album có tab Memes.
- Ba thứ cần tìm ngoài mèo: bát `a`, cá đồ chơi `b` (bắt buộc), chìa khóa `k` (không bắt buộc, đổi lấy kính lúp).
- Mỗi level chỉ mở một thứ mới: 2 vòng quay, 3 Daily, 4 bát, 5 level khó, 6 chìa khóa, 7 cá, 8 đũa phép, 9 nhiệm vụ ngày.
- Kính lúp khoanh một mèo. Đũa phép hiện khi còn ít mèo, đổi quảng cáo lấy 3 con.
- Bí lâu thì mèo tự kêu và ngọ nguậy.
- Daily có 3 tim và đồng hồ, hai mức Easy và Normal, tranh đen trắng.
- Lưu cả những con đã tìm trong level đang chơi dở.
- Sau level 10, cảnh quay vòng theo hàm `lv(n)`, có cảnh lật ngang.
- Night đổi màu giao diện và đổi Home sang ảnh đêm (`home-0n..3n.jpg`, có đom đóm). Không làm tối tranh level.
- Quảng cáo trong demo là màn giả.
