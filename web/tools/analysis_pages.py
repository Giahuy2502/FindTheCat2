# Các bài phân tích. Mỗi bài: (file, biểu tượng, tiêu đề, tóm tắt thẻ, html). Số liệu level lấy từ data/levels.json
import json, datetime as dt, statistics as st
from pathlib import Path
L = json.loads((Path(__file__).parent/"data"/"levels.json").read_text(encoding="utf8"))
vn = lambda x, n=0: f"{x:,.{n}f}".replace(",", "_").replace(".", ",").replace("_", ".")
med = lambda k, a: st.median([l[k] for l in L if l["n"] in a])
def T(head, rows, num=()):
    c = lambda i: ' class="n"' if i in num else ''
    return '<div class="tw"><table class="wt"><thead><tr>'+"".join(f"<th{c(i)}>{x}</th>" for i, x in enumerate(head))+"</tr></thead><tbody>"+"".join("<tr>"+"".join(f"<td{c(i)}>{x}</td>" for i, x in enumerate(r))+"</tr>" for r in rows)+"</tbody></table></div>"
def ul(*a): return "<ul>"+"".join(f"<li>{x}</li>" for x in a)+"</ul>"
def ol(*a): return "<ol>"+"".join(f"<li>{x}</li>" for x in a)+"</ol>"
def note(s): return f'<div class="note">{s}</div>'
def H(id, t): return f'<h2 id="{id}">{t}</h2>'
def bars(title, sub, rows, on=()):
    m = max(r[1] for r in rows)
    return f'<div class="chart"><h3>{title}</h3><div class="sub">{sub}</div><div class="hb">'+"".join(f'<div>{n}</div><div class="tr" title="{n}: {l}"><div class="b{" on" if n in on else ""}" style="width:{v/m*72:.1f}%"></div><span class="v">{l}</span></div>' for n, v, l in rows)+"</div></div>"

A = []
A.append(("01-vong-choi", "🐱", "Vòng chơi lõi", "Một luật, vài chục lần thưởng mỗi level, không màn thắng.",
 "<p class=lead>Một level là một bức tranh. Nhìn, chạm hết 20 đến 100 mèo, về Home, bấm tiếp. Phần thưởng nằm trong từng cú chạm chứ không nằm ở cuối.</p>"
 +H("ba-vong", "1. Ba vòng lồng nhau")+T(["Vòng", "Dài", "Người chơi làm gì", "Thưởng gì"], [["Mèo", "Vài giây", "Thấy và chạm", "Hiệu ứng, chữ khen, tiếng meo"], ["Level", "Khoảng 3,5 phút", "Tìm hết mèo trong một cảnh", "Một chấm tiến độ, một nấc thanh thưởng"], ["Nhóm 5 level", "15 đến 20 phút", "Bốn level thường, một level khó", "Một chú mèo vào album"]])
 +"<p>[P] Vòng thứ ba hiện to giữa Home nên luôn thấy mình đang tới đâu. Vòng thứ hai gần như vô hình: xong level là về Home ngay.</p>"
 +H("nhip", "2. Nhịp trong một level")+T(["Đoạn", "Chuyện gì xảy ra", "Rủi ro"], [["Mở cảnh", "Khung nhìn gần, thấy ngay vài con", "Không"], ["Nửa đầu", "Chạm liên tục, combo, thanh vàng", "Không"], ["Kéo sang phần khuất", "Thêm một đợt mèo mới", "Người mới có thể không biết còn phần khuất"], ["Vài con cuối", "Quét lại cả cảnh, dùng kính lúp hoặc đũa phép", "Mỏi mắt, bực"], ["Kết thúc", "Pháo giấy, về Home", "Quảng cáo, sau khoảng 25 phút đầu"]])
 +"<p>[I] Chỗ yếu nhất là vài con cuối. Game đã đặt nút đũa phép đúng chỗ này: xem video xong, 3 mèo tự được tìm.</p>"
 +H("khong-co", "3. Những thứ game cố ý bỏ")+ul("[P] Không menu ở lần mở đầu.", "[P] Không tim, không đồng hồ ở level thường.", "[P] Không phạt chạm sai.", "[P] Không màn kết quả, không sao, không điểm.")
 +"<p>[I] Bỏ bớt là lựa chọn thiết kế rõ nhất của Find The Cat 2. Mỗi thứ bị bỏ đều là thứ làm người chơi thư giãn thấy căng.</p>"
 +H("van-dung", "4. Vận dụng")+ol("Đếm số lần người chơi được thưởng trong phút đầu. Ở level 1 là khoảng 20 lần.", "Vòng 5 level là đơn vị thiết kế, không phải từng level.", "Xử lý riêng cho ba con cuối: gợi ý nhẹ miễn phí khi bí lâu.")))

rows = []
for nm, a in (("1 đến 5", range(1, 6)), ("6 đến 10", range(6, 11)), ("11 đến 15", range(11, 16)), ("16 đến 20", range(16, 21)), ("21 đến 25", range(21, 26)), ("26 đến 30", range(26, 31)), ("31 đến 35", range(31, 36)), ("36 đến 40", range(36, 41)), ("41 đến 45", range(41, 46)), ("46 đến 50", range(46, 51))):
    S = [l for l in L if l["n"] in a]
    if S: rows.append([nm, ", ".join(str(l["cats"]) for l in S), ", ".join(str(l["extra"]) if l["extra"] else "–" for l in S), vn(med("size", a), 1)+"%", vn(med("con", a), 1), vn(med("edge", a), 1), vn(med("near", a), 1)+"%"])
hard = [l for l in L if l["n"] % 5 == 0 and l["n"] >= 10]; norm = [l for l in L if l["n"] >= 11 and l["n"] % 5]
m2 = lambda S, k: vn(st.median([l[k] for l in S]), 1)
bef = [l["n"] for l in L if l["n"]+1 in [h["n"] for h in hard]]
A.append(("02-duong-cong-level", "📈", f"Đường cong {len(L)} level đầu", "Khó lên bằng tranh, không bằng tim hay đồng hồ. Sau level 10 mèo chìm màu hơn rõ.",
 f"<p class=lead>Đo trực tiếp trên {len(L)} cảnh: vị trí, cỡ và màu của từng con mèo. Cách chơi không đổi: vẫn chạm vào thứ mình thấy. Thứ thay đổi là tranh, và số loại vật phải tìm.</p>"
 +note(f'Số từng level và ảnh cảnh nằm ở <a href="../appendix/levels-all.html">Danh sách level</a>. Cách đo ở cuối trang đó.')
 +H("hinh-dang", "1. Hình dạng đường cong")+T(["Đoạn", "Số mèo", "Vật đặc biệt", "Cỡ mèo", "Độ nổi màu", "Độ rối nền", "Khoảng cách mèo gần nhất"], rows, (3, 4, 5, 6))
 +"<p class=muted>Các cột sau là giá trị giữa của đoạn. Cỡ và khoảng cách tính theo bề ngang cảnh. Độ nổi màu càng thấp càng khó thấy.</p>"
 +ul("<b>Level 1 đến 5: học.</b> [G] 20 đến 30 mèo, to nhất trong cả đoạn đo.", "<b>Level 6 đến 10: thêm mèo, thu nhỏ.</b> [G] Từ 30 lên 50, cỡ giảm còn khoảng 5 đến 6%.", "<b>Level 11 trở đi: đổi núm.</b> [G] Số mèo ở level thường quay về 30 đến 50, còn level khó lên tới 100. Mèo chìm màu hơn, nền rối hơn, và có thêm một đến hai loại vật đặc biệt, tổng 5 đến 30 cái.")
 +H("nhip-5", "2. Nhịp 5 level")+"<p>[G] Level cuối mỗi nhóm là level khó, từ level 10. So với level thường từ 11 trở đi:</p>"
 +T(["Chỉ số (giá trị giữa)", "Level thường", "Level khó"], [["Số mèo", m2(norm, "cats"), m2(hard, "cats")], ["Cỡ mèo, % bề ngang", m2(norm, "size"), m2(hard, "size")], ["Độ nổi màu", m2(norm, "con"), m2(hard, "con")], ["Độ rối nền", m2(norm, "edge"), m2(hard, "edge")]], (1, 2))
 +"<p>[I] Level khó chủ yếu là <b>nhiều</b> và <b>dày</b> hơn. Mèo không chìm màu hơn level thường, thậm chí nổi hơn một chút. Đó là cách khó công bằng: mệt vì đông, không bực vì không thấy.</p>"
 +"<p>[G] Hai lần ngay trước level khó (level 14 và 19), game cho 30 mèo và không có vật phụ. [I] Đây là level nghỉ có chủ ý. Level 24 thì không theo nhịp này.</p>"
 +H("nhay-nhom", "3. Hai level khó ngoài dự kiến")+ul("[G] <b>Level 16</b>, nhà gỗ mùa đông: "+str(next(l["low"] for l in L if l["n"]==16))+"% mục tiêu chìm màu, dù không mang nhãn khó. Cả cảnh một tông nâu đỏ.", "[G] <b>Level 24</b>, góc phố xe đạp: "+str(next(l["tiny"] for l in L if l["n"]==24))+"% mục tiêu nhỏ hơn 4% bề ngang, gần một nửa.")
 +"<p>[I] Nhãn khó gắn theo thứ tự, không theo độ khó đo được. Người chơi có thể thấy level 16 khó hơn level 15.</p>"
 +H("van-dung", "4. Vận dụng")+ol("Bốn núm chỉnh độ khó, vặn từng núm một: số mèo, cỡ, độ nổi màu, độ rối nền.", "Đo bốn chỉ số này tự động cho mỗi cảnh trước khi xếp thứ tự.", "Trước level khó đặt một level nghỉ.", "Cảnh một tông màu phải tính là cảnh khó.")
 +H("gioi-han", "5. Giới hạn")+ul("Đo trên tranh, chưa đo người. Một con mèo nổi màu vẫn có thể khó vì đóng vai giỏi.", "Mình chơi bằng công cụ chạm tự động để đi nhanh, nên không dùng thời gian chơi của mình làm số liệu.")))

A.append(("03-kinh-te", "🔎", "Kinh tế", "Chỉ có một thứ tiền: kính lúp. Nguồn miễn phí cạn dần từ level 21.",
 "<p class=lead>Không xu, không mạng, không cửa hàng. Mọi phần thưởng đều quy về kính lúp, và kính lúp chỉ có một công dụng.</p>"
 +H("nguon", "1. Kính lúp đến từ đâu")+T(["Nguồn", "Số lượng", "Khi nào", "Nhãn"], [["Có sẵn", "4", "Bắt đầu level 2", "[P]"], ["Thanh thưởng 1", "2", "Sau 4 level", "[P]"], ["Thanh thưởng 2", "2", "Sau 16 level nữa", "[P]"], ["Thanh thưởng sau đó", "1", "Mỗi 16 rồi 26 level", "[G]"], ["Vòng quay miễn phí", "1 đến 6", "Mỗi ngày, từ level 16", "[P]"], ["Vòng quay đổi video", "1 đến 6", "Thêm 5 lượt mỗi ngày", "[P]"], ["Key Hunt", "1 đến 2 mỗi bậc chẵn", "Sự kiện 2 ngày", "[P]"], ["Nhiệm vụ ngày", "1 ở mức đầu", "Từ level 25", "[P]"], ["Cat Club", "4 mỗi ngày", "Trả tiền theo tuần", "[P]"]])
 +H("can-dan", "2. Từ dư tới thiếu")+"<p>[P] Tới level 20 mình có 7 kính và chưa cần dùng cái nào ngoài lần hướng dẫn. [G] Thanh thưởng lại thưa dần: 0,5 kính mỗi level ở 4 level đầu, 0,125 ở 16 level kế, rồi khoảng 0,04 đến 0,06.</p><p>[I] Người chơi được cho quen với việc có kính, rồi nguồn miễn phí co lại đúng lúc cảnh khó lên. Phần bù là video và gói tuần.</p>"
 +H("danh-gia", "3. Đánh giá")+ul("<b>Hay:</b> [I] một thứ tiền nên ai cũng hiểu, không cần học cửa hàng.", "<b>Chưa hay:</b> [I] không có gì khác để tiêu hay sưu tầm. Người giỏi không cần kính thì mọi phần thưởng đều vô nghĩa với họ.", "<b>Chưa hay:</b> [G] game có gói 25 kính từ level 25, nhưng nhiều kính tới mức đó càng làm level hết thử thách.")
 +H("van-dung", "4. Vận dụng")+ol("Giữ một thứ tiền trong bản đầu.", "Thêm phần thưởng không phải trợ giúp: mèo, khung ảnh, cảnh nền Home.", "Giữ nguồn miễn phí đều, ít nhất 1 kính mỗi 5 level.")))

A.append(("04-kiem-tien", "📺", "Kiếm tiền và quảng cáo", "25 phút đầu sạch hoàn toàn. Sau đó có 13 quảng cáo trong 21 level, cộng banner.",
 "<p class=lead>Find The Cat 2 kiếm tiền gần như hoàn toàn bằng quảng cáo. Thứ duy nhất để mua là gói tuần Cat Club, và nó bán đúng một điều: bỏ quảng cáo.</p>"
 +H("hai-giai-doan", "1. Hai giai đoạn")+T(["", "Trước phút 25", "Sau đó"], [["Quảng cáo toàn màn hình", "Không có, suốt level 1 đến 19", "13 lần trong 21 level, từ level 20 tới 40"], ["Banner", "Không có", "Có ở đáy màn trong level, từ level 21"], ["Vùng nhìn cảnh", "Cả màn hình", "Mất khoảng 7% chiều cao cho banner"], ["Video tự chọn", "Có", "Có"]])
 +"<p>[P] Quảng cáo đầu tiên hiện khoảng 29 phút sau lần mở đầu tiên, ngay khi xong level khó 20. [G] Khớp với cấu hình miễn 1.500 giây (25 phút) cho người mới. [I] Người chơi thật chậm hơn sẽ gặp ở level thấp hơn. Vì vậy review kể đủ mốc 10, 12, 17, 25.</p>"
 +H("nhat-ky", "2. Nhật ký quảng cáo khi chơi")+"@ADLOG@"
 +H("cu-gay", "3. Vì sao cú chuyển này gây giận")+ul("[P] Không có câu nào báo trước. Đang sạch thì có cả quảng cáo toàn màn hình và banner trong vòng hai level.", "[P] Quảng cáo đầu tiên là loại chơi thử, không có nút đóng rõ ràng trong hơn 50 giây.", "[R] 53/83 review điểm thấp nhắc quảng cáo, 30/83 nói đã được hứa không có quảng cáo.", "[I] Nếu ngay từ đầu nói “25 phút đầu không quảng cáo”, người chơi ít thấy bị lừa hơn.")
 +H("banner", "4. Banner trong game tìm đồ vật")+"<p>[P] Banner có nút X nhỏ ở góc trên phải. Nút kính lúp và đũa phép được đẩy lên, không bị che. [I] Màu banner sặc sỡ nằm cạnh cảnh phải nhìn kỹ, nên phá sự tập trung nhiều hơn ở thể loại khác.</p>"
 +H("goi-tuan", "5. Gói tuần")+"<p>[P] 105.000 đồng mỗi tuần, kèm 4 kính lúp mỗi ngày. Popup tự hiện trước level 7, khi chưa có quảng cáo nào để bỏ. Không thấy lựa chọn mua một lần.</p>"
 +H("van-dung", "6. Vận dụng")+ol("Giữ giai đoạn sạch theo phút, và nói rõ nó dài bao lâu.", "Khi hết giai đoạn sạch, thêm từng loại: quảng cáo giữa level trước, banner sau, hoặc bỏ hẳn banner.", "Chỉ nhận quảng cáo có nút đóng sau 5 giây. Tránh loại tự mở cửa hàng.", "Khoảng cách tối thiểu 3 phút.", "Bán gói bỏ quảng cáo một lần, mời đúng sau quảng cáo thứ ba.")))

A.append(("05-live-ops", "🎪", "Live-ops và lộ trình mở khóa", "Hơn mười thứ mở dần tới level 41. Mỗi thứ dùng lại chính các level có sẵn.",
 "<p class=lead>Game mở một thứ mới sau mỗi vài level. Phần lớn sự kiện chỉ thả thêm vật vào cảnh có sẵn, nên gần như không tốn nội dung.</p>"
 +H("mo-khoa", "1. Mở khóa theo level")+T(["Level", "Mở ra", "Nhãn"], [["1", "Chạm, zoom, kính lúp", "[P]"], ["2", "Xin đánh giá (sau level 2)", "[P]"], ["5", "Mèo đầu tiên vào album", "[P]"], ["7", "Popup Cat Club", "[P]"], ["10", "Daily Challenge, level khó, đũa phép", "[P]"], ["11", "Vật đặc biệt", "[P]"], ["15", "Combo", "[G]"], ["16", "Key Hunt, vòng quay", "[P]"], ["22", "Nhóm mèo x2 Cats", "[P]"], ["24", "Loại vật thứ ba", "[P]"], ["25", "Nhiệm vụ ngày", "[P]"], ["25", "Gói 25 kính (chưa thấy khi chơi)", "[G]"], ["26", "Epic Journey", "[P]"], ["41", "Đào kho báu", "[P]"], ["41", "Level đập ô (chưa thấy khi chơi)", "[G]"]])
 +H("lop", "2. Sự kiện là lớp phủ lên level")+ul("[G] Mỗi cảnh có sẵn chỗ cho 6 vật sự kiện: 3 vật thường, 3 vật thưởng thêm. Khi không có sự kiện thì tắt.", "[P] Key Hunt bật 3 chìa trong mỗi level. Không nhặt vẫn qua level được.", "[I] Làm một lần khi dựng cảnh, dùng cho mọi sự kiện sau này. Đây là ý kỹ thuật đáng học nhất của game.")
 +H("lich", "3. Lịch lặp")+T(["Nhịp", "Hoạt động"], [["Mỗi ngày", "Daily Challenge, vòng quay, nhiệm vụ ngày"], ["2 đến 3 ngày", "Key Hunt, vòng Epic Journey"], ["Mỗi tuần", "Đào kho báu, thứ Hai đến thứ Sáu"], ["Mỗi tháng", "Cúp Daily Challenge"]])
 +H("dang-thu", "4. Có trong file nhưng đang tắt")+ul("[G] Phòng nuôi mèo, chuỗi ngày chơi, thành tích, la bàn chỉ hướng, sự kiện cuối tuần, đăng nhập.")+"<p>[I] Danh sách này cho thấy studio đang thử hướng nuôi mèo và giữ chân lâu dài. Có thể một số đã bật cho nhóm khác.</p>"
 +H("danh-gia", "5. Đánh giá")+ul("<b>Hay:</b> [I] sự kiện không chen vào luật chính.", "<b>Chưa hay:</b> [P] level 16 mở cùng lúc Key Hunt và vòng quay, thêm một vòng vật đặc biệt: ba thứ mới trong một level.", "<b>Chưa hay:</b> [I] sau level 26 mỗi ngày có tới năm việc phụ, dễ thành bài tập.")
 +H("van-dung", "6. Vận dụng")+ol("Chừa chỗ cho vật sự kiện ngay khi dựng cảnh đầu tiên.", "Mỗi lần mở khóa chỉ một thứ.", "Chạy một sự kiện tại một thời điểm.")))

today = dt.date(2026, 12, 28)
G = [("Find The Cat 2", "Agave Games", dt.date(2026,1,30), 9797688, 4.918, 220149, 971), ("Find The Cat (phần 1)", "Agave Games", dt.date(2024,8,29), 37031764, 4.914, 722648, 5805), ("Find Em All!", "Agave Games", dt.date(2026,5,8), 3358366, 4.952, 44514, 305), ("Find Hidden Objects", "Yolo Game Studios", dt.date(2024,1,19), 42257155, 4.886, 472598, 3036), ("Hidden Object Games: Seek It", "NimbleMind", dt.date(2025,7,15), 15840819, 4.913, 399442, 1372), ("Find It Out", "Guru Puzzle Game", dt.date(2022,9,2), 47838169, 4.892, 452423, 4859), ("Hidden Objects: The Journey", "SayGames", dt.date(2023,3,5), 26525036, 4.539, 223303, 6269)]
mon = lambda g: (today-g[2]).days/30.44
gs = sorted(G, key=lambda g: -g[3]/mon(g))
A.append(("06-so-sanh", "⚖️", "So sánh game cùng nhóm", "9,8 triệu lượt cài sau 11 tháng. Nhịp trung bình vẫn thấp hơn phần 1.",
 "<p class=lead>Find The Cat 2 đứng giữa nhóm về tốc độ cài. Điểm sao không phân biệt được ai, vì gần như game nào cũng trên 4,85.</p>"
 +H("toc-do", "1. Tốc độ cài đặt")+bars("Lượt cài trung bình mỗi tháng từ khi ra mắt", "Triệu lượt trên Google Play, tính tới 28/12/2026", [(g[0], g[3]/mon(g)/1e6, vn(g[3]/mon(g)/1e6, 2)+" triệu") for g in gs], ("Find The Cat 2",))
 +"<p>[I] Trung bình từ ngày ra mắt che mất đỉnh và đáy, nên chỉ dùng để so bậc độ lớn.</p>"
 +H("bang", "2. Bảng số liệu")+T(["Game", "Studio", "Ra mắt", "Lượt cài", "Điểm", "Số đánh giá", "Tỉ lệ 1 sao"], [[g[0], g[1], g[2].strftime("%d/%m/%Y"), vn(g[3]/1e6, 1)+" triệu", vn(g[4], 2), vn(g[5]), vn(g[6]/g[5]*100, 2)+"%"] for g in gs], (3, 4, 5, 6))
 +H("phan-1", "3. Khác phần 1 thế nào")+T(["Mục", "Phần 1", "Phần 2"], [["Hình ảnh", "Đen trắng", "Màu. Kiểu đen trắng còn ở Daily Challenge"], ["Ra mắt Google Play", "29/08/2024", "30/01/2026"], ["Lượt cài Google Play", "37,0 triệu", "9,8 triệu"], ["Đánh giá App Store Mỹ", "265.866", "85.133"], ["Mèo tìm được", "Tô màu, ở lại cảnh", "Biến mất, trừ Daily Challenge"]])
 +H("studio", "4. Về Agave Games")+"<p>[S] Studio ở Istanbul. Tháng 12/2024 gọi được 18 triệu USD vòng Series A nhờ phần 1. Năm 2026 ra liên tiếp Find The Cat 2, Soda Match, Find Em All! và Word Tiles.</p>"
 +H("van-dung", "5. Vận dụng")+ol("Chủ đề hẹp và rõ (mèo) dễ nhớ hơn tên chung chung (hidden object).", "Không dùng điểm sao để đánh giá đối thủ. Đọc review chữ.")))

low = [("Quảng cáo", 53), ("Hứa “no ads” sai sự thật", 30), ("Giá, thuê bao tuần", 26), ("Tranh AI", 13)]
A.append(("07-nguoi-choi", "💬", "Người chơi nói gì", "450 review App Store Mỹ. Khen thư giãn và mèo, chê quảng cáo.",
 "<p class=lead>Người chơi yêu phần chơi và giận phần bán. Trong 83 review điểm thấp, 53 nhắc tới quảng cáo.</p>"
 +'<div class="stats"><div><b>4,36</b>điểm trung bình mẫu</div><div><b>348</b>review 5 sao</div><div><b>83</b>review 1 đến 3 sao</div><div><b>42</b>review 1 sao</div></div>'
 +note("Người viết chữ thường khắt khe hơn người chỉ bấm sao. Điểm chung trên App Store là 4,91 với 85.133 lượt. Mẫu này dùng để hiểu <b>lý do</b>, không để đo mức hài lòng.")
 +H("vi-sao", "1. Vì sao chấm thấp")+bars("Chủ đề trong 83 review từ 1 đến 3 sao", "Một review có thể thuộc nhiều chủ đề", [(n, v, f"{v} ({v/83*100:.0f}%)") for n, v in low], ("Quảng cáo",))
 +"<p>[I] Ba chủ đề đầu là một chuỗi: quảng cáo hứa không có quảng cáo, chơi hơn 25 phút thì gặp quảng cáo, muốn tắt thì gặp giá theo tuần.</p>"
 +H("thang-12", "2. Tháng 12 xấu đi")+bars("Tỉ lệ review 1 đến 3 sao theo tháng", "Phần trăm trên tổng review chữ của tháng. Tháng 9 từ ngày 5, tháng 12 tới ngày 26", [("Tháng 9", 12.5, "12,5% (9/72)"), ("Tháng 10", 7.7, "7,7% (6/78)"), ("Tháng 11", 12.3, "12,3% (16/130)"), ("Tháng 12", 30.6, "30,6% (52/170)")], ("Tháng 12",))
 +"<p>[R] 37 trong 52 review điểm thấp của tháng 12 nhắc quảng cáo. [I] Lượng review cũng tăng, có thể vì studio đẩy quảng cáo dịp lễ. Đây là giả thuyết.</p>"
 +H("khen", "3. Khen gì")+T(["Chủ đề", "Số review", "Điểm trung bình"], [["Thư giãn, giảm stress", "67", "4,75"], ["Dễ thương", "55", "4,71"], ["Tiếng meo, âm thanh", "15", "4,53"]], (1, 2))
 +H("xin", "4. Xin gì")+ul("Mua một lần để bỏ quảng cáo.", "Đăng nhập và lưu tiến độ.", "Xem lại những con mèo đã tìm.", "Không đồng hồ, không vật lạ.", "Khó hơn ở level cao.")
 +H("cach-dem", "5. Cách đếm")+"<p>Đếm bằng từ khóa tiếng Anh, nên con số là xấp xỉ. Nội dung được tóm lại bằng tiếng Việt, không nêu tên người viết. Mẫu lấy từ 05/09 đến 26/12/2026.</p>"))

pt = lambda t, b, d, k: f'<article><h3>{t}</h3><p>{b}</p><p class="do"><b>{k}:</b> {d}</p></article>'
A.append(("08-manh-yeu", "🧭", "Điểm mạnh, điểm yếu", "Phần chơi rất hay. Phần yếu nằm ở cách bán và vài con mèo cuối.",
 "<p class=lead>Mười điều làm tốt, chín điều chưa tốt, mỗi điều kèm việc nên làm cho game của mình.</p>"
 +H("hay", "1. Game làm hay")+'<div class="pts">'+"".join(pt(*x, "Nên học") for x in [
  ("Hiểu luật trong ba giây", "[P] Mở lần đầu là vào thẳng level 1, một câu hướng dẫn là chơi được.", "bỏ menu ở lần mở đầu."),
  ("Thưởng liên tục", "[P] Level 1 có 20 lần được khen trong vài phút. [G] Level 25 có 80 lần.", "đặt phần thưởng vào hành động, không để dành cho màn thắng."),
  ("Không phạt ở chế độ chính", "[P] Không tim, không giờ, chạm sai không sao. [R] Thư giãn là lời khen có điểm cao nhất: 4,75.", "để thua cho chế độ thử thách."),
  ("Khó bằng tranh, không bằng áp lực", "[P] Suốt 40 level không có tim, không có đồng hồ. Chỉ đổi số mèo, cỡ, màu, độ rối và số loại vật.", "liệt kê các núm khó trong tranh trước khi nghĩ thêm luật."),
  ("Nhịp 5 level", "[P] Level khó màu tím ở cuối nhóm, ngay sau đó là một chú mèo mới.", "căng nhất rồi thưởng lớn nhất."),
  ("Phần thưởng nằm giữa màn Home", "[P] Chú mèo của nhóm hiện to, có tên và quần áo riêng.", "cho người chơi nhìn thấy thứ mình sắp có."),
  ("Sự kiện phủ lên level có sẵn", "[P] Key Hunt chỉ thả 3 chìa vào cảnh, không bắt buộc.", "chừa chỗ cho vật sự kiện khi dựng cảnh."),
  ("Mời xem video đúng lúc", "[P] Đũa phép chỉ hiện khi còn vài con cuối.", "mời lúc người chơi cần, không phải lúc họ vui."),
  ("Dùng lại kho cảnh cũ", "[P] Daily Challenge dùng tranh đen trắng kiểu phần 1.", "nội dung cũ đổi luật là thành chế độ mới."),
  ("25 phút đầu sạch quảng cáo", "[P] Mình chơi tới hết level 20 mới gặp quảng cáo đầu tiên.", "tính theo phút, không theo level.")])+"</div>"
 +H("chua-hay", "2. Game làm chưa hay")+'<div class="pts">'+"".join(pt(*x, "Cách sửa") for x in [
  ("Quảng cáo đầu tiên quá nặng", "[P] Quảng cáo đầu tiên là loại chơi thử, hơn 50 giây vẫn chưa thấy nút đóng rõ ràng, và nó hiện ngay sau level khó 20, trước cả màn nhận mèo.", "quảng cáo đầu nên ngắn, có nút đóng sau 5 giây."),
  ("Bán gói tuần khi chưa có gì để bỏ", "[P] Popup “Remove Ads!” hiện trước level 7, khi mình chưa thấy quảng cáo nào. Không có lựa chọn mua một lần.", "mời mua sau quảng cáo thứ ba, kèm gói mua một lần."),
  ("Giá theo tuần quá cao", "[P] 105.000 đồng mỗi tuần, gần 5,5 triệu đồng mỗi năm. [R] Khoảng 26/83 review điểm thấp nhắc tới giá.", "gói mua một lần dưới 200.000 đồng."),
  ("Hứa “no ads” trong quảng cáo", "[R] Khoảng 30/83 review điểm thấp kể chuyện này.", "hứa đúng: “25 phút đầu không quảng cáo”."),
  ("Vài con cuối gây mỏi mắt", "[P] Cảnh rộng gấp đôi màn hình, còn một con là phải quét lại hết. [R] Có người than tốn kính cho con cuối.", "bí 40 giây thì cho mèo ngoe nguẩy đuôi."),
  ("Mất tiến độ trong level", "[P] Tắt hẳn game giữa level thì đếm lại từ đầu. Đau nhất ở level khó, có từ 50 đến 100 mèo.", "lưu danh sách mèo đã tìm."),
  ("Mở nhiều thứ cùng lúc", "[P] Level 16 mở Key Hunt, vòng quay, và có 15 vật đặc biệt.", "mỗi level một thứ mới."),
  ("Mèo tìm được biến mất", "[P] Cuối level là bức tranh trống, rồi về Home ngay.", "cho cả đàn hiện lại 3 giây trước khi về."),
  ("Tranh bị chê là AI", "[R] Khoảng 13/83 review điểm thấp nhắc tới. Mình không xác minh được.", "họa sĩ kiểm từng cảnh ở mức zoom lớn nhất.")])+"</div>"
 +H("uu-tien", "3. Nếu được sửa, sửa gì trước")+T(["Thứ tự", "Việc", "Ảnh hưởng", "Công sức"], [["1", "Thêm gói mua một lần vào popup", "Lớn", "Thấp"], ["2", "Chọn quảng cáo đóng được sớm", "Lớn", "Thấp"], ["3", "Bỏ câu “no ads” trong quảng cáo", "Lớn", "Thấp"], ["4", "Lưu tiến độ trong level", "Vừa", "Thấp"], ["5", "Gợi ý nhẹ cho con cuối", "Vừa", "Vừa"]])+"<p>[I] Thứ tự này là đánh giá của mình.</p>"))

O = json.loads((Path(__file__).parent/"data"/"order.json").read_text(encoding="utf8"))
_k = {"0": "Chỉ mèo", "1": "Mèo và 1 loại vật", "2": "Mèo và 2 loại vật", "k": "Level khó"}
EST = json.loads((Path(__file__).parent/"data"/"estimate.json").read_text(encoding="utf8"))
_real = {l["n"]: l["cats"]+l["extra"] for l in L}
def _tip(i):
    if i in _real: return f", {_real[i]} thứ phải tìm"
    return f", khoảng {EST[i-1]} thứ phải tìm" if EST[i-1] and O[i-1] != "k" else ""
_chk = [(EST[n-1], v) for n, v in _real.items() if n >= 10 and EST[n-1]]
_chk = [(EST[n-1], v) for n, v in _real.items() if n >= 10 and EST[n-1] and O[n-1] != 'k']
_hard = [(n, _real[n], EST[n-1]) for n in _real if O[n-1] == 'k']
_ok = sum(a == b for a, b in _chk); _max = max(abs(a-b) for a, b in _chk)
def _est(a, b):
    q = [_real.get(i) or EST[i-1] for i in range(a, b+1) if O[i-1] != "k" and (_real.get(i) or EST[i-1])]
    return [f"{a} đến {b}", f"{sum(q)/len(q):.0f}", str(min(q)), str(max(q))]
def strip():
    cells = "".join(f'<i class="o{c}{" b" if i % 100 == 0 else ""}" title="Level {i}: {_k[c]}{_tip(i)}"></i>' for i, c in enumerate(O, 1))
    return '<p class="leg oleg">'+"".join(f'<i class="o{c}"></i>{t} ' for c, t in _k.items())+f'</p><div class="ostrip">{cells}</div>'
def _row(a, b):
    s = O[a-1:b]; p = lambda c: f"{s.count(c)} ({s.count(c)/len(s)*100:.0f}%)"
    return [f"{a} đến {b}", p("0"), p("1"), p("2"), p("k")]
A.insert(2, ("09-ca-game", "🧬", f"Nhịp của cả {len(O)} level", "Level khó đều đặn từ đầu tới cuối. Từ khoảng level 190, nhóm dài từ 5 thành 6 level.",
 f"<p class=lead>File game có sẵn thứ tự {len(O)} level. Chỉ từ thứ tự này đã thấy được nhịp của cả game, không cần chơi hết.</p>"
 +note(f"<b>Cách suy ra:</b> level khó được ghi thẳng trong danh sách. Loại vật phải tìm thì suy từ mã cảnh. Mình đã mở {len(L)} cảnh đầu và quy tắc đúng cả {len(L)}. Từ level {len(L)+1} trở đi là suy luận, chưa mở cảnh ra xem.")
 +H("toan-canh", "1. Toàn cảnh")+"<p>Mỗi ô là một level, đọc từ trái sang phải. Rê chuột để xem số level.</p>"+strip()
 +H("ty-le", "2. Tỉ lệ từng loại")+T(["Level", "Chỉ mèo", "1 loại vật", "2 loại vật", "Level khó"], [_row(a, b) for a, b in ((1, 40), (41, 100), (101, 200), (201, 400), (401, 600), (601, len(O)))], (1, 2, 3, 4))
 +H("so-luong", "3. Số thứ phải tìm ở level thường (ước lượng)")
 +f"<p>[I] Một file trong game gắn nhãn cho vài con mèo ở mỗi level. Từ level 10, với level thường, số nhãn nhân 10 gần bằng tổng số thứ phải tìm. Thử lại trên {len(_chk)} level thường đã mở: đúng hệt {_ok}, còn lại lệch tối đa {_max}.</p>"
 +T(["Level", "Trung bình", "Ít nhất", "Nhiều nhất"], [_est(a, b) for a, b in ((10, 50), (51, 100), (101, 200), (201, 400), (401, 600), (601, len(O)))], (1, 2, 3))
 +ul("[I] Level thường gần như đứng yên quanh 50 thứ từ đầu tới cuối. Game không khó dần bằng số lượng ở level thường.", f"<b>Level khó thì không ước lượng được.</b> [G] Ở level 45 và 50, cách này ra 110 nhưng cảnh thật chỉ có 70 mèo. Trong {len(_hard)} level khó đã mở, số mèo từ {min(h[1] for h in _hard)} đến {max(h[1] for h in _hard)}.", f"{sum(e is None for e in EST)} level chưa có nhãn, đều từ level 662 trở đi, nên không tính.")
 +H("quy-luat", "4. Bốn quy luật")+ol(
  "<b>Level khó luôn đóng nhóm.</b> [G] Nhóm nào cũng kết thúc bằng một level khó, trừ nhóm đầu và vài nhóm quanh level 502 đến 526.",
  "<b>Nhóm dài ra.</b> [G] Tới level 190, cứ 5 level có một level khó. Sau đó là 6. [I] Người chơi lâu năm chờ lâu hơn để nhận một chú mèo mới.",
  "<b>Hai loại vật là gia vị, không phải món chính.</b> [I] Chỉ khoảng một level trong mỗi nhóm có hai loại vật, và gần như không bao giờ đứng cạnh nhau.",
  "<b>Level chỉ có mèo lùi đi rồi quay lại.</b> [I] Chiếm hơn một phần tư ở 40 level đầu, còn dưới 10% ở level 41 đến 200, rồi tăng dần về khoảng một phần tư ở cuối. Vật phụ được dùng dày nhất ở đoạn 41 đến 200.")
 +H("danh-gia", "5. Đánh giá")+ul("<b>Hay:</b> [I] nhịp rất dễ đoán. Người chơi biết khi nào khó, khi nào có quà.", "<b>Chưa hay:</b> [I] trong hơn 700 level, công thức gần như không đổi. Cái mới phải đến từ tranh và sự kiện, nên về lâu dài dễ thấy lặp.")
 +H("van-dung", "6. Vận dụng")+ol("Viết nhịp của một nhóm trước, rồi lặp lại: 1 level nhẹ, 2 level có vật phụ, 1 level hai loại vật, 1 level khó.", "Đặt tên mã cảnh theo loại ngay từ đầu, để xếp thứ tự và kiểm tra tự động.", "Cứ khoảng 100 level nên thêm một biến thể mới, đừng chỉ dựa vào tranh.")))
