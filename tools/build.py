# Dựng web tĩnh từ nội dung trong file này: python tools/build.py  ->  docs/
import json, html, re, datetime as dt
from pathlib import Path
OUT = Path(__file__).resolve().parent.parent / "docs"
CDN = "https://play-lh.googleusercontent.com/"
IMG = {"home": CDN+"RvhJYz_4660VzykHhQn4liScuIF1620Mv3WHjazI24LQvtGWSPGeyqISoXKuV6QOB6-JbhzamjTiTmcumKN5=w540-h960",
 "bed": CDN+"Awk8MoYXWqKm_zKhWXlFfy2S7p7TsNzaYHi2_JKJFRawHjR9eBgH_e58ABVI-5Ud62Z7QNaFbNkeZijWn_5_2w=w540-h960",
 "space": CDN+"WT_3KCpdnu6vQB0S_rOJfJRyJLRTRdQcf1YGEw7U4fMnIhueQIDDfZWTB8kR3aOWcvnlgNOBK9OpZoL1gRFOTg=w540-h960",
 "cafe": CDN+"eJheTZ24y8Qa9laU8qOG9y6e9udga3bAYDSr6LMB6OfS5I0eIGaXrfohkZdTHXWVCOYc2TomxMG1reZ6N-3eiw=w540-h960",
 "autumn": CDN+"0ccDWBGYdN7LOF3xF4KBZNxD46V-y8yGFGUZnrCFW8fBJDwvCl8nVAhAOFbwhgPrfaMFajj4l3w6BoShuUqBVw=w540-h960",
 "market": CDN+"JnOvrjDTXv1cawG7x0qJLHDhqqLrU80mWY7lAnI0hE7DwQMdeNx9uY1TfXp23kpc5Ogw46jIJBQdrLvxySAfmw=w540-h960",
 "yard": CDN+"qaZmUzjIBMWfsYhulxYHS73hJqrrbnjoI8xGF-S37lsUxfwdhAH2BAyQvTu9pCG4NhE5NZQz-GJvnJSgBhRM1g=w540-h960",
 "feature": CDN+"h0z70zr7uWZXpHVo-JifgeH69rEJuPW9LILRzT0enqnWlhnN1fIJz3XYd_pQSURAv2aybr_9oAkFLcV3vS27ow=w1024"}
NAME = {"S":"Cửa hàng","R":"Review","A":"Ảnh store","I":"Nhận định"}
def E(k): return f'<span class="ev ev-{k}">{NAME[k]}</span>'
def ev(s): return re.sub(r"\[([SRAI])\]", lambda m: E(m[1]), s)
def ul(*a): return "<ul>"+"".join(f"<li>{x}</li>" for x in a)+"</ul>"
def flow(*a): return '<ol class="flow">'+"".join(f"<li>{x}</li>" for x in a)+"</ol>"
def P(*a): return "".join(f"<p>{x}</p>" for x in a)
def note(s): return f'<div class="note">{s}</div>'
def T(head, rows, num=(), hl=None):
    c=lambda i:' class="n"' if i in num else ''
    h="".join(f"<th{c(i)}>{x}</th>" for i,x in enumerate(head))
    b="".join(f'<tr{" class=hl" if hl==r[0] else ""}>'+"".join(f"<td{c(i)}>{x}</td>" for i,x in enumerate(r))+"</tr>" for r in rows)
    return f'<div class="tw"><table class="wt"><thead><tr>{h}</tr></thead><tbody>{b}</tbody></table></div>'
def bars(title, sub, rows, on=()):
    m=max(r[1] for r in rows)
    b="".join(f'<div>{n}</div><div class="tr" title="{html.escape(n)}: {l}"><div class="b{" on" if n in on else ""}" style="width:{v/m*72:.1f}%"></div><span class="v">{l}</span></div>' for n,v,l in rows)
    return f'<div class="chart"><h3>{title}</h3><div class="sub">{sub}</div><div class="hb">{b}</div></div>'
def shot(k,cap): return f'<figure><img src="{IMG[k]}" alt="{html.escape(cap)}" loading="lazy"><figcaption>{cap}</figcaption></figure>'

PAGES=[]  # (url, nhóm, tiêu đề, mô tả, infobox, [(id, h2, html)])
def page(u,g,t,d,secs,info=None,img=None):
    if g not in HIDDEN: PAGES.append(dict(u=u,g=g,t=t,d=d,secs=secs,info=info,img=img))
F="features/"; A="analysis/"; D="ideas/"
CORE,LV,MODE,MON,SYS,AN,ID,AP="Lõi gameplay","Level & nội dung","Chế độ phụ","Kinh tế & quảng cáo","Hệ thống","Phân tích","Ý tưởng game","Phụ lục"
HIDDEN={MON,SYS,ID,AP}  # nhóm đang ẩn khỏi web; xóa khỏi đây để hiện lại
IDEA,APPX=ID not in HIDDEN,AP not in HIDDEN  # điều khiển các chỗ dẫn tới hai nhóm này
def feat(u,g,t,d,info,img,mota,flow_,rules,think,apply_,check):
    secs=[("mo-ta","Mô tả",mota)]
    if flow_: secs.append(("luong","Luồng người chơi",flow_))
    secs+=[("so-lieu","Quy tắc và số liệu",T(["Mục","Giá trị","Nguồn"],rules)),("nhan-dinh","Đánh giá thiết kế",think),("van-dung","Vận dụng cho game của mình",apply_),("can-kiem","Cần chơi thử để xác nhận",ul(*check))]
    page(F+u+".html",g,t,d,secs,info,img)

feat("tim-meo",CORE,"Tìm và chạm mèo","Một bức tranh, một luật duy nhất: thấy mèo thì chạm.",
 {"Nhóm":CORE,"Thao tác":"Chạm, kéo, zoom","Áp lực":"Rất thấp ở level thường","Mở khóa":"Ngay từ đầu"},"yard",
 ul("[S] Người chơi nhìn kỹ một cảnh màu đầy chi tiết và tìm những con mèo đang trốn.","[A] Mỗi cảnh có nhiều mèo, không phải một con. Mèo tìm được có vòng tròn khoanh quanh.","[R] Người chơi gọi tên cảm giác chính là thư giãn: khoảng 67/450 review nhắc tới relax, calm hoặc giảm stress."),
 flow("Vào level, thấy toàn cảnh.","Quét mắt, kéo và zoom vào vùng nghi ngờ.","Chạm mèo. Vòng tròn hiện quanh mèo, kèm tiếng meo.","Còn một hai con cuối khó thấy thì dùng kính lúp.","Đủ mèo là xong cảnh. Từ khoảng level 10 đến 25 bắt đầu có quảng cáo ở đây."),
 [["Điều kiện thắng","Tìm đủ mèo trong cảnh",E("S")],["Số mèo mỗi cảnh","Chưa rõ con số. Ảnh cho thấy hơn 10 con ở nhiều cảnh",E("A")],["Vật tính là mèo","Cả đồ vật mang hình mèo: bình, tượng, tranh",E("A")+E("R")],["Mèo sau khi tìm","Có review nói mèo biến mất và muốn xem lại",E("R")]],
 P("[I] Luật hiểu được trong 3 giây và không cần chữ, nên quảng cáo và tutorial đều rẻ. Phần thưởng nằm ngay trong hành động: mỗi con mèo là một trò đùa nhỏ của họa sĩ.","[I] Điểm yếu là hai con cuối. Phần đầu level cho phần thưởng liên tục, phần cuối thì ngược lại, đúng lúc người chơi mỏi mắt. Review than phải đốt kính lúp cho con cuối cùng."),
 ul("Giữ một luật duy nhất trong ít nhất 20 level đầu.","Thiết kế riêng cho “con cuối cùng”: ví dụ sau 40 giây bí thì cho tín hiệu nhẹ (đuôi ngoe nguẩy, tiếng meo lệch trái hoặc phải) thay vì bắt trả hint."),
 ["Số mèo ở level 1, 10, 50, 100 và thời gian hoàn thành trung bình.","Chạm trúng một phần thân mèo có tính không, vùng chạm rộng cỡ nào."])

feat("giau-meo",CORE,"Cách giấu mèo","Độ khó đến từ tay nghề giấu, không đến từ luật mới.",
 {"Nhóm":CORE,"Số kiểu thấy được":"6 kiểu trên ảnh store","Liên quan":f'<a href="phong-cach-anh.html">Phong cách hình ảnh</a>'},"cafe",
 P("[A] Bảng dưới phân loại từ 7 ảnh giới thiệu trên Google Play. Đây là cách đọc của mình, không phải tên gọi của studio."),None,
 [["Lộ diện","Mèo nguyên hình ở chỗ hợp lý: mái nhà, sân, giường. Dùng để tạo đà",E("A")],["Đóng vai","Mèo mặc đồ hoặc làm việc: đưa thư, ninja, mèo đội nón",E("A")],["Giả đồ vật","Bình nước hình mèo, chậu cây có mặt mèo, chồng đá hình mèo",E("A")],["Tranh trong tranh","Mèo trên tranh treo, bảng menu, tờ ghi chú",E("A")],["Che một phần","Mèo sau cửa sổ, trong tán cây, thò đầu khỏi chậu",E("A")],["Trùng màu","Mèo trắng trên tường trắng, mèo xám trên đá, mèo đen trong bụi hoa",E("A")]],
 P("[I] Bản có màu mạnh hơn bản đen trắng ở điểm này: màu vừa là tín hiệu (mèo cam trên nền xanh thấy ngay) vừa là ngụy trang. Người làm level có thêm một núm chỉnh độ khó.","[I] Kiểu “giả đồ vật” đáng nhớ nhất vì có khoảnh khắc à ra thế. Nhưng nó cũng dễ gây cãi: vật có hình mèo có tính không? Cần dạy sớm bằng một ca rất rõ."),
 ul("Mỗi level nên trộn 3 tầng: khoảng 50% dễ, 35% vừa, 15% là trò đùa.","Đánh nhãn kiểu giấu cho từng con mèo trong dữ liệu level. Khi có log thời gian tìm, biết ngay kiểu nào quá khó."),
 ["Tỉ lệ từng kiểu giấu theo level.","Kiểu “trùng màu” có hỗ trợ người mù màu không."])

feat("zoom",CORE,"Kéo và zoom cảnh","Cảnh rộng hơn màn hình, nên việc di chuyển khung nhìn cũng là một phần của tìm kiếm.",
 {"Nhóm":CORE,"Thao tác":"Kéo một ngón, chụm hai ngón","Màn ngang":"Có trên iPad"},"market",
 ul("[R] Cảnh có phần nằm ngoài khung ban đầu, phải cuộn hoặc zoom mới thấy.","[R] Có người xin màn hình lớn hơn để xem cảnh rõ hơn.","[R] Một người dùng iPad từng phản đối gay gắt vì tưởng chế độ ngang bị bỏ."),None,
 [["Cuộn và zoom","Có",E("R")],["Chế độ ngang","Có trên iPad",E("R")],["Banner","Nằm cạnh dưới trong lúc chơi, từ khoảng level 17",E("R")],["Zoom tối đa","Chưa rõ","—"]],
 P("[I] Với game tìm vật, mỗi pixel đều là gameplay. Banner không chỉ gây khó chịu mà còn lấy bớt vùng nhìn."),
 ul("Ưu tiên tablet và màn ngang từ bản đầu.","Tách rõ ngưỡng chạm và kéo, tránh tính nhầm lần kéo thành chạm sai."),
 ["Mức zoom tối đa và camera có tự lướt giới thiệu cảnh không.","Banner che hay đẩy cảnh lên."])

feat("tim-sai",CORE,"Tim và chạm sai","Phần 2 được cho là chỉ có 3 tim, ít hơn 5 tim ở phần 1.",
 {"Nhóm":CORE,"Số tim":"3 (theo một review)","Phần 1":"5 (cùng review)"},"home",
 ul("[R] Một review tháng 2 trên App Store nói phần 2 có 3 tim thay vì 5 như phần đầu.","[R] Một review khác nói chạm sai không hiện dấu X như trong quảng cáo."),None,
 [["Số tim","3 mỗi level, theo một nguồn duy nhất",E("R")],["Khi hết tim","Chưa rõ có xem quảng cáo để hồi không","—"],["Mục đích khả dĩ","Chặn chạm bừa khắp màn hình",E("I")]],
 P("[I] Tim cần thiết về mặt luật, vì không có tim thì chiến thuật tốt nhất là chạm loạn. Nhưng tim cũng là chỗ dễ đặt quảng cáo nhất, nên giảm từ 5 xuống 3 nhiều khả năng phục vụ cả độ khó lẫn doanh thu."),
 ul("Thay tim bằng khóa chạm 2 giây sau 3 lần chạm sai liên tiếp. Vẫn chặn chạm bừa mà không tạo màn thua trong một game thư giãn."),
 ["Hết tim thì thua hẳn, chơi lại từ đầu hay giữ mèo đã tìm.","Số tim có đổi theo level hoặc nhóm thử nghiệm không."])

feat("phan-hoi",CORE,"Âm thanh và phản hồi khi tìm thấy","Tiếng meo được yêu thích. Giọng đọc khen lớn thì phản tác dụng.",
 {"Nhóm":CORE,"Review nhắc tới":"≈15/450","Thay đổi gần đây":"Giữa tháng 12/2026"},"bed",
 ul("[R] Tiếng meo đa dạng được khen nhiều, kể cả khi dùng làm âm báo của thông báo đẩy.","[R] Hiệu ứng bóng bay, tim, gấu bông quanh mèo vừa tìm được đón nhận tốt.","[A] Ảnh store cho thấy chữ khen “Amazing!” hiện lên khi tìm thấy.","[R] Ngày 15/12/2026 một người chơi lâu năm chấm 2 sao vì bản mới thêm giọng nam hô to lời khen khi tìm được mèo khó."),None,
 [["Tiếng meo","Nhiều giọng khác nhau",E("R")],["Chữ khen","Có",E("A")],["Giọng đọc khen","Thêm quanh ngày 15/12/2026",E("R")],["Nhạc và hiệu ứng","Tắt được riêng nhạc",E("R")]],
 P("[I] Đây là bài học về đúng tông. Giọng hô là công thức quen của match-3, nơi mục tiêu là hưng phấn. Người chơi game này tìm sự yên tĩnh, nên cùng kỹ thuật lại phá trải nghiệm. Lưu ý đây mới là một review chi tiết, chưa phải xu hướng đo được."),
 ul("Tách ba nút: nhạc, hiệu ứng, giọng nói.","Ghi nhiều tiếng meo thật (20 trở lên). Chi phí thấp mà người chơi nhớ lâu."),
 ["Rung khi chạm đúng và chạm sai.","Có tắt riêng giọng đọc được không."])

def crop(k,x,y,w,cap):  # phóng to một ô vuông w px của ảnh gốc 1080x1920
    u=IMG[k].replace("=w540-h960","=w1080-h1920")
    return f'<figure><div class="crop" role="img" aria-label="{html.escape(cap)}" style="background-image:url({u});background-size:{108000/w:.1f}% auto;background-position:{x/(1080-w)*100:.2f}% {y/(1920-w)*100:.2f}%"></div><figcaption>{cap}</figcaption></figure>'
page(F+"phong-cach-anh.html",LV,"Phong cách hình ảnh","Bộ quy tắc hình ảnh chung của game: cảnh nào cũng đổi địa điểm và màu, nhưng cách vẽ thì giữ nguyên.",[
 ("tom-tat","Công thức chung",ul("[A] Tranh minh họa 2D, viền đen, màu phẳng, dày chi tiết.","[A] Bối cảnh đời thường, ấm áp, có một câu chuyện nhỏ đang diễn ra.","[A] Mèo vẽ đơn giản và mềm hơn nền, nằm rải khắp cảnh.","[A] Mọi thứ đều rõ nét như nhau, không làm mờ hậu cảnh.")
  +note("Quy tắc trên trang này là những điểm lặp lại ở các ảnh giới thiệu trên Google Play, dù khác địa điểm và màu. Mình chưa xem được toàn bộ level, nên cần chơi thử để biết có ngoại lệ không.")),
 ("co-dinh","Cái gì cố định, cái gì thay đổi",T(["Thành phần","Giữ nguyên ở mọi cảnh","Thay đổi theo level"],[
   ["Nét","Viền đen, mép ngoài dày hơn nét trong","Không đổi"],
   ["Cách tô","Mảng phẳng, một đến hai lớp bóng, đốm sáng nhỏ","Không đổi"],
   ["Màu","Độ sáng trung bình, một tông chính, vài điểm nhấn","Tông chính là màu gì"],
   ["Bố cục","Có điểm nhìn chính, nhiều lớp trước sau, kín chi tiết","Địa điểm, câu chuyện, nhân vật"],
   ["Mèo","Mặt đơn giản, thân tròn, màu lông tự nhiên là chính","Tư thế, trang phục, chất liệu, chỗ trốn"]])
  +P("[I] Đây là cách làm được rất nhiều level mà vẫn ra một game: khóa chặt cách vẽ, chỉ thay nội dung. Người chơi thấy cảnh mới liên tục nhưng không phải học lại cách nhìn.")),
 ("net-ve","Nét vẽ và cách tô",'<div class="shots">'+crop("autumn",60,1120,320,"Nền và đồ vật: viền dày, màu phẳng")+crop("home",860,1340,220,"Mèo: viền mảnh hơn, lông tô mềm")+crop("space",560,880,130,"Đặt cạnh nhau sẽ thấy hai cách tô khác nhau")+"</div>"
  +ul("[A] Viền đen tách từng vật, nên cảnh rất dày mà vẫn đọc được trên màn hình nhỏ.","[A] Bóng là mảng màu đậm hơn, không chuyển mờ dần. Ánh sáng chủ yếu để tạo không khí.","[A] Bề mặt nào cũng có họa tiết: gạch, gỗ, lá, vải, đan mây. Họa tiết vừa đẹp vừa gây nhiễu.","[A] Mèo có chuyển màu mềm và vằn lông vẽ kiểu cọ, khác với nền.")
  +P("[I] Mèo khác cách tô với nền gợi ý rằng mèo được vẽ riêng rồi đặt lên. Cách này tiện để dùng lại cảnh với bộ mèo khác. Mặt trái là khi zoom to, vài con trông như dán lên.")),
 ("mau-sac","Quy tắc màu",T(["Quy tắc","Biểu hiện","Tác dụng cho gameplay"],[
   ["Một tông chính mỗi cảnh","Một nhóm màu chiếm phần lớn, các màu khác chỉ điểm vào","Cảnh dễ nhớ, mỗi level một không khí"],
   ["Ưu tiên màu ấm, màu đất","Cam, nâu, vàng, kem xuất hiện ở mọi cảnh, kể cả cảnh tông lạnh","Trùng màu lông mèo, nên mèo tự lẫn vào nền"],
   ["Độ sáng ở mức giữa","Không cảnh nào quá tối hoặc cháy sáng","Nhìn lâu đỡ mỏi, mèo đen và mèo trắng đều còn thấy"],
   ["Rất ít đen đặc","Đen chủ yếu nằm ở viền, vùng tối vẫn có màu","Không giấu mèo bằng cách để tối, người chơi thấy công bằng"],
   ["Điểm nhấn không đặt vào mèo","Màu rực nằm ở hoa, trái cây, quần áo","Kéo mắt đi chỗ khác"]])
  +P("[I] Màu là núm chỉnh độ khó rẻ nhất, dùng được cho mọi level: mèo khác tông với nền thì dễ, cùng tông thì khó. Không cần vẽ thêm vật hay thêm luật.")),
 ("bo-cuc","Quy tắc bố cục",ul("[A] Có một điểm nhìn chính ở giữa, thường là người đang làm việc gì đó. Đây là mồi nhử, mèo nằm xung quanh.","[A] Góc nhìn ngang hoặc hơi cao, để thấy cùng lúc nhiều tầng: sàn, bàn, tường, mái hoặc trần.","[A] Ba lớp: đồ vật sát tiền cảnh, câu chuyện ở giữa, nhà hoặc tường phía sau.","[A] Vật nhỏ cùng loại lặp thành cụm. Cụm càng đều thì một con mèo chen vào càng khó thấy.","[A] Gần như không có vùng trống. Mắt không có chỗ nghỉ nên phải quét từng khu.")
  +P("[I] Khuôn mặt người là thứ mắt tìm tới đầu tiên. Vì vậy mèo nằm ngay trên tóc hoặc vai người lại dễ bị bỏ qua.")),
 ("ve-meo","Quy tắc vẽ mèo",'<div class="shots">'+crop("market",680,1720,130,"Đổi chất liệu: mèo bằng đá cuội")+crop("cafe",0,1060,120,"Đổi chất liệu: mèo vẽ phấn")+crop("market",440,1060,200,"Trùng màu với vật bên cạnh")+crop("yard",140,1620,140,"Chìm vào vải áo")+"</div>"
  +ul("[A] Mặt chỉ gồm mắt chấm hoặc nét cong và miệng nhỏ. Đây là dấu hiệu nhận biết chung cho mọi con mèo.","[A] Đầu to, thân tròn, chân ngắn, trong khi người có tỉ lệ thật hơn.","[A] Chất liệu và màu đổi theo chỗ trốn, nhưng khuôn mặt hoặc dáng tai và đuôi vẫn giữ.","[A] Mèo rất nhỏ so với cảnh, và nhiều con chỉ lộ một phần.")
  +P("[I] Mặt mèo thống nhất là điều giữ cho game công bằng. Mèo có thể thành hòn đá hay hình vẽ, nhưng khi đã thấy thì người chơi chắc chắn đó là mèo.")),
 ("danh-gia","Điểm hay và chưa hay",'<div class="swot"><div class="card"><div class="ct">Hay</div>'+ul("Style dễ nhận ra dù đổi địa điểm nào.","Hình ảnh phục vụ gameplay: họa tiết, màu và bố cục đều góp phần giấu mèo.","Ấm và vui, hợp nhóm người chơi tìm sự thư giãn.","Công thức lặp lại được, nên ra level đều đặn.")+'</div><div class="card"><div class="ct">Chưa hay</div>'+ul("Cách vẽ người chưa thống nhất, lúc hoạt hình, lúc gần tả thực.","Mèo và nền khác cách tô, đôi khi trông như dán lên.","Độ khó dựa nhiều vào màu, người mù màu có thể gặp khó.","Cảnh nào cũng kín chi tiết, chơi lâu dễ mỏi mắt.")+"</div></div>"
  +f'<p>{E("R")}Một nhóm người chơi cho rằng tranh do AI vẽ. Xem <a href="../analysis/hinh-anh.html#ai">Vấn đề tranh AI</a>.</p>'),
 ("van-dung","Vận dụng cho game của mình",ul("Viết một bản quy định style trước khi vẽ level: độ dày viền, số lớp bóng, cách vẽ người, khuôn mặt mèo. Mọi level theo đúng bản này.","Tách phần cố định và phần thay đổi như bảng ở trên. Họa sĩ chỉ sáng tạo ở cột thay đổi.","Vẽ mèo thành lớp riêng, sau đó chỉnh màu và bóng theo cảnh.","Tăng độ khó bằng màu và độ che khuất trước, chưa cần thêm luật mới.","Thử mỗi cảnh ở chế độ đen trắng. Con mèo nào biến mất hẳn thì thêm viền hoặc đổi tư thế.","Xen vài level thoáng, ít chi tiết để mắt được nghỉ.")),
 ("can-kiem","Cần chơi thử để xác nhận",ul("Style ở level cao có giữ như ảnh giới thiệu không. Nên chụp mỗi 20 đến 50 level một cảnh để so.","Giao diện, nút và font trong lúc chơi.","Mèo có chuyển động hay chỉ là hình tĩnh."))],
 {"Nhóm":LV,"Kiểu vẽ":"Minh họa 2D viền đen","Màu":"Ấm, sáng vừa, một tông chính","Mèo":"Mặt đơn giản, thân tròn"},"autumn")

feat("vat-khac",LV,"Đồng hồ và vật không phải mèo","Hai cách tăng độ khó mà nhóm người chơi trung thành phản đối.",
 {"Nhóm":LV,"Thấy từ":"Tháng 10 đến 12/2026","Phản ứng":"Chủ yếu tiêu cực"},"autumn",
 ul("[R] Từ tháng 11 xuất hiện than phiền về việc phải tìm thêm đồ khác: đĩa, ví, huy chương, cây lăn bụi, vịt.","[R] Một số level có đồng hồ. Ít nhất 4 review nói đồng hồ làm họ căng thẳng hoặc bỏ game.","[R] Ngược lại, vài người khen đúng vì họ chưa gặp đồng hồ nào."),None,
 [["Tìm vật khác mèo","Có, xuất hiện sau khi chơi một thời gian",E("R")],["Đồng hồ","Có ở daily và một số level",E("R")],["Tỉ lệ level có đồng hồ","Chưa rõ","—"]],
 P("[I] Studio cần độ đa dạng để giữ người chơi lâu dài, và đây là hai cách rẻ nhất. Vấn đề là cả hai đều vi phạm lời hứa: tên game là tìm mèo, và store nói về một tâm trí thư giãn.","[I] Người than phiền tuy ít nhưng thường là người đã chơi vài tháng, tức nhóm giá trị nhất."),
 ul("Đa dạng trong chủ đề: mèo con, mèo mẹ và đàn con, tìm đúng con mèo trong ảnh lạc. Vẫn là tìm mèo.","Đồng hồ chỉ nên là chế độ tự chọn, và có thưởng riêng."),
 ["Level đầu tiên có vật khác mèo, level đầu tiên có đồng hồ.","Hết giờ thì mất gì."])

feat("daily",MODE,"Daily Puzzle","Thử thách mỗi ngày, có tính giờ.",
 {"Nhóm":MODE,"Nhắc trên store":"Có","Áp lực":"Đồng hồ"},"cafe",
 ul("[A] Ảnh store có tấm “Challenging Daily Puzzle”.","[R] Daily có tính giờ và có người thấy khó nhìn.","[R] Một người bị kẹt trong daily vì không tìm được nút quay lại."),None,
 [["Tần suất","Mỗi ngày",E("A")],["Đồng hồ","Có",E("R")],["Thoát giữa chừng","Khó tìm nút thoát, theo một review",E("R")],["Phần thưởng","Chưa rõ","—"]],
 P("[I] Daily là lý do quay lại hợp lý, nhưng gắn đồng hồ khiến nó dành cho nhóm thích thử thách, không phải nhóm thư giãn là đa số."),
 ul("Cho hai cách tính: hoàn thành là có thưởng chính, nhanh chỉ thêm huy hiệu.","Mọi người cùng một cảnh mỗi ngày, có ảnh kết quả để chia sẻ như Wordle."),
 ["Có chuỗi ngày, lịch tháng hoặc cúp không.","Mở khóa ở level nào."])

feat("epic-journey",MODE,"Epic Journey","Chế độ phụ tìm đồ theo danh sách.",
 {"Nhóm":MODE,"Nguồn":"Một review ngày 09/10/2026"},"market",
 ul("[R] Một người chơi mô tả đây là chế độ tìm theo danh sách vật, và không thích vì phải liên tục nhìn lại danh sách.","[S] Một review khác trên Google Play lại khen các minigame bên trong làm game bớt đơn điệu."),None,
 [["Luật","Tìm vật theo danh sách",E("R")],["Phần thưởng, lịch mở","Chưa rõ","—"]],
 P("[I] Nhiều khả năng studio thử kéo người chơi sang kiểu hidden object cổ điển, cùng hướng với game Find Em All! họ ra tháng 5/2026. Hai review trái chiều là quá ít để kết luận."),
 ul("Chế độ phụ nên đổi một thứ, không đổi tất cả. Người đến vì mèo cần thấy mèo trong mọi chế độ."),
 ["Epic Journey là sự kiện có hạn hay chế độ cố định.","Danh sách còn những minigame nào."])

feat("hint",MON,"Kính lúp và vòng quay","Tài nguyên duy nhất người chơi thật sự quan tâm.",
 {"Nhóm":MON,"Tài nguyên":"Kính lúp (hint)","Nguồn thu":"Vòng quay, quảng cáo, Cat Club"},"yard",
 ul("[R] Hint có hình kính lúp, dùng để chỉ ra mèo còn sót.","[R] Vòng quay tặng hint. Mỗi lượt quay phải xem một quảng cáo.","[R] Có người quay nhiều lần mà không bao giờ trúng ô 6 hint."),
 flow("Tìm gần hết, còn một hai con.","Dùng kính lúp.","Hết kính lúp thì xem quảng cáo hoặc quay vòng quay.","Nhận hint, tìm nốt, xong level, rồi có thể gặp thêm một quảng cáo nữa."),
 [["Ô lớn nhất trên vòng quay","6 hint",E("R")],["Giá một lượt quay","1 quảng cáo",E("R")],["Hint trong Cat Club","4, theo một review",E("R")],["Hint miễn phí theo thời gian","Chưa rõ","—"]],
 P("[I] Nhu cầu hint rất thật vì phần cuối level là đoạn khó nhất. Đây là chỗ đặt rewarded tốt. Nhưng đặt cạnh quảng cáo bắt buộc sau mỗi level thì người chơi cảm thấy bị thu phí hai lần cho cùng một cảnh."),
 ul("Người vừa xem rewarded trong level thì bỏ quảng cáo cuối level đó.","Công khai tỉ lệ vòng quay, hoặc đổi thành quà cố định."),
 ["Hint chỉ thẳng vị trí hay khoanh vùng.","Số hint ban đầu và cách hồi."])

feat("quang-cao",MON,"Quảng cáo giữa level và banner","Nguyên nhân số một của điểm thấp.",
 {"Nhóm":MON,"Review điểm thấp nhắc tới":"≈53/83","Bắt đầu":"Khoảng level 10 đến 25","Nhịp":"Sau mỗi level"},"home",
 ul("[S] Google Play ghi có quảng cáo và mua trong ứng dụng.","[R] Khoảng 10 đến 25 level đầu không có quảng cáo, sau đó gần như mỗi level một lần.","[R] Có banner cạnh dưới trong lúc chơi. Vài người nói quảng cáo xuất hiện cả giữa level."),None,
 [["Level bắt đầu có quảng cáo","10, 12, 17 đến 18, 19, 20 đến 25 tùy người",E("R")],["Interstitial","Sau mỗi level thắng",E("R")],["Banner","Cạnh dưới, có nút X mở ra lời mời mua gói",E("R")],["Giữa level","Có báo cáo, chưa rõ là lỗi hay chủ ý",E("R")]],
 P("[I] Mốc bắt đầu chênh nhau nhiều giữa người chơi. Đây là dấu hiệu studio chia nhóm thử nghiệm, theo nguồn cài hoặc quốc gia.","[I] Nhịp tính theo level có vấn đề khi level ngắn. Với level dưới một phút, người chơi gặp hơn một quảng cáo mỗi phút."),
 ul("Dùng khoảng cách theo thời gian (ví dụ ít nhất 150 giây) cộng số level tối thiểu, không chỉ đếm level.","Không đặt banner trong game tìm vật. Nếu buộc phải có, đặt ở màn kết quả."),
 ["Khoảng cách tính bằng giây giữa hai quảng cáo, trong 30 phút chơi.","Thua hoặc thoát có quảng cáo không."])

feat("cat-club",MON,"No Ads và Cat Club","Gói tuần 3,99 USD làm hỏng ý định mua của người sẵn sàng trả tiền.",
 {"Nhóm":MON,"Cat Club":"3,99 USD (iOS)","No Ads":"8,99 USD (iOS)","Google Play":"2,99 đến 8,99 USD"},"bed",
 ul("[S] App Store liệt kê Cat Club 3,99 USD, bản dùng thử Cat Club, và No Ads 8,99 USD.","[R] Người chơi mô tả gói 3,99 USD thu theo tuần, bỏ quảng cáo và tặng thêm hint.","[R] Nhiều người nói không thấy lựa chọn mua một lần, dù App Store có mục No Ads."),None,
 [["Cat Club","3,99 USD mỗi tuần",E("S")+E("R")],["Quy đổi một năm","207,48 USD (3,99 × 52)",E("I")],["No Ads","8,99 USD, kiểu mua chưa xác nhận",E("S")],["Review điểm thấp nhắc giá","≈26/83",E("R")]],
 P("[I] Mâu thuẫn đáng chú ý nhất: store có gói No Ads 8,99 USD mà người chơi không thấy. Có thể gói đó chỉ hiện với một nhóm, hoặc hiện muộn. Với người chơi, kết quả giống nhau: họ rời đi trong lúc đang muốn trả tiền.","[I] Trong các review này có người nói sẵn sàng trả 19 USD một lần để bỏ quảng cáo."),
 ul("Luôn hiện No Ads mua một lần cạnh gói thuê bao. Dùng thuê bao như phần nâng cấp, không phải lối thoát duy nhất.","Ghi rõ chu kỳ thu tiền ngay trên nút."),
 ["Gói No Ads 8,99 USD hiện ở đâu, từ level nào, có phải mua một lần.","Cat Club gồm những gì ngoài bỏ quảng cáo."])

feat("loi-hua",MON,"Lời hứa “no ads” trong quảng cáo","Quảng cáo kéo người bằng một lời hứa mà sản phẩm không giữ.",
 {"Nhóm":MON,"Review điểm thấp nhắc tới":"≈30/83","Kênh":"Quảng cáo trong game khác"},"space",
 ul("[R] Rất nhiều người kể cùng một chuyện: thấy quảng cáo ghi không có quảng cáo, tải về, rồi gặp quảng cáo sau 10 đến 25 level.","[S] Review có lượt đồng tình cao trên Google Play tháng 12 cũng nêu đúng ý này."),None,
 [["Điểm trung bình khi nhắc “no ads” hoặc “quảng cáo gian dối”","2,75 sao trên 44 review",E("R")],["Điểm trung bình toàn mẫu","4,36 sao trên 450 review",E("R")]],
 P("[I] Lời hứa này gần như chắc chắn làm giá cài rẻ hơn. Cái giá trả lại là review 1 sao, và một số người viết thẳng là sẽ báo cáo game vi phạm luật quảng cáo.","[I] Người đến vì “không quảng cáo” là nhóm ghét quảng cáo nhất, nên càng giữ được nhiều người từ mẫu này thì phản ứng về sau càng mạnh."),
 ul("Hứa điều làm được: “20 level đầu không quảng cáo”, “không đồng hồ”, “bỏ quảng cáo vĩnh viễn, mua một lần”.","Đo retention D7 và điểm đánh giá theo từng mẫu quảng cáo, không chỉ đo giá cài."),
 ["Mẫu quảng cáo đang chạy (xem Meta Ad Library, Google Ads Transparency)."])

feat("he-thong",SYS,"Lưu tiến độ, offline và dữ liệu","Phần nền có vài lỗ hổng làm mất người chơi lâu năm.",
 {"Nhóm":SYS,"Offline":"Có nhãn trên Play","Cloud save":"Người chơi đang xin","iOS":"15.0 trở lên"},"autumn",
 ul("[R] Có người xin đăng nhập email và lưu đám mây vì sợ mất tiến độ khi đổi máy.","[R] Một người mất tiến độ từ level 300 về 41.","[S] Google Play gắn nhãn Offline. [R] Nhưng có review nói offline chỉ chạy được khoảng 10 level.","[S] Mục an toàn dữ liệu trên Google Play ghi dữ liệu không được mã hóa, và có chia sẻ vị trí, thông tin cá nhân với bên thứ ba."),None,
 [["Bản iOS hiện tại","1.23.0, ngày 22/12/2026",E("S")],["Kích thước iOS","418,6 MB",E("S")],["Nền tảng","Android, iOS, Windows qua Google Play Games",E("S")],["Ngôn ngữ trên App Store","Chỉ tiếng Anh",E("S")],["Mã hóa dữ liệu","Khai báo là không",E("S")]],
 P("[I] Người chơi tới level vài trăm coi số level là tài sản. Mất nó thường đồng nghĩa mất người chơi.","[I] Game gần như không cần chữ nên bản địa hóa rẻ. Chỉ có tiếng Anh là khoảng trống cho đối thủ."),
 ul("Cloud save qua Google Play Games và Game Center từ bản đầu, không cần tự làm đăng nhập.","Ghi rõ “cần mạng để tải cảnh mới” thay vì hứa offline."),
 ["Bật chế độ máy bay ở level 5, 15 và 50.","Gỡ cài lại xem tiến độ còn không."])

# ---------- Luồng game & code (nội dung ở code_pages.py)
import code_pages
CODE="Luồng game & code"
code_pages.add(page,T,note,CODE)

# ---------- Phân tích
page(A+"vong-choi.html",AN,"Vòng chơi lõi","Game mạnh ở 80% đầu của mỗi level và yếu ở 20% cuối.",[
 ("mot-cau","Một level trong một câu",P("Nhìn một bức tranh màu, chạm hết mèo, xem quảng cáo, sang tranh mới.")+note("[I] Toàn bộ trang này là nhận định dựa trên review, ảnh store và mô tả. Mình chưa đo trực tiếp trong game.")),
 ("nhip","Nhịp cảm xúc trong một level",T(["Giai đoạn","Người chơi làm gì","Cảm xúc","Rủi ro"],[["Mở cảnh","Ngắm toàn cảnh","Tò mò","Cảnh lặp hoặc lỗi tranh AI phá ngay ấn tượng"],["Tìm nhanh","Chạm mèo lộ diện","Thưởng dồn dập","Gần như không có"],["Tìm kỹ","Zoom, quét từng vùng","Tập trung, thư giãn","Banner che vùng nhìn"],["Con cuối cùng","Bí, dùng kính lúp","Bực hoặc à ra thế","Hết hint"],["Kết thúc","Xong cảnh","Hài lòng","Quảng cáo cắt ngay lúc vui nhất"]])),
 ("giu-chan","Điều gì khiến người ta quay lại",ul("[R] Mèo dễ thương và hài: khoảng 55/450 review.","[R] Thư giãn trước khi ngủ, giảm stress: khoảng 67/450 review, điểm trung bình 4,75.","[R] Chơi cùng con, cháu, em nhỏ.","[I] Thiếu tiến trình dài hạn. Không thấy ai nhắc bộ sưu tập, trang trí hay cốt truyện. Có người xin được xem lại mèo đã tìm.")),
 ("ket-luan","Kết luận",P("[I] Lõi đã đúng, không cần thêm luật. Khoảng trống nằm ở hai chỗ: làm đoạn “con cuối cùng” vui hơn, và cho mèo đã tìm một nơi để về."))])

page(A+"hinh-anh.html",AN,"Hình ảnh và sản xuất nội dung","Màu là nâng cấp lớn nhất so với phần 1, và cũng mở ra phàn nàn lớn mới: tranh AI.",[
 ("anh","Ảnh giới thiệu trên Google Play",'<div class="shots">'+shot("home","Nhà phố: mèo đưa thư, mèo trên mái")+shot("space","Trạm vũ trụ: người và cây chiếm trung tâm, mèo ở rìa")+shot("market","Chợ Đông Nam Á: nhiều lớp, tông vàng")+shot("autumn","Mùa thu: một tông cam, mèo dễ lẫn")+"</div><p><small>Ảnh của Agave Games, tải trực tiếp từ Google Play.</small></p>"),
 ("cong-thuc","Phong cách vẽ",'<p>Nét vẽ, màu, bố cục và cách vẽ mèo được phân tích riêng ở trang <a href="../features/phong-cach-anh.html">Phong cách hình ảnh</a>.</p>'),
 ("ai","Vấn đề tranh AI",P("[R] Khoảng 15/450 review nhắc tới AI, điểm trung bình 1,87. Phần lớn nằm trong tháng 12.","[R] Lý do cụ thể: chi tiết vô nghĩa hoặc méo. Trong game tìm vật, người chơi soi từng chi tiết, nên lỗi mà game khác giấu được thì ở đây lộ hết.")+note("[I] Mình không xác minh được studio có dùng AI hay không. Điều chắc chắn là một nhóm người chơi tin như vậy và chấm điểm theo niềm tin đó.")),
 ("van-dung","Vận dụng",ul("Nếu dùng AI để dựng nháp, cần họa sĩ sửa toàn cảnh, vì người chơi sẽ zoom vào mọi góc.","Vẽ mèo bằng tay, tách lớp riêng khỏi nền. Vừa kiểm soát chất lượng ở phần quan trọng nhất, vừa đổi được vị trí mèo để dùng lại cảnh.","Kể câu chuyện làm tranh ngay trong game: tên họa sĩ, bản phác. Đây là khác biệt mà đối thủ dùng AI không nói được."))])

page(A+"kiem-tien.html",AN,"Kiếm tiền","Mô hình quảng cáo nặng cộng gói tuần. Người chơi không phản đối trả tiền, họ phản đối cách bán.",[
 ("nguon","Nguồn thu nhìn thấy được",T(["Nguồn","Cách chạy","Phản ứng"],[["Interstitial","Sau mỗi level, từ khoảng level 10 đến 25","Rất tiêu cực"],["Banner","Trong lúc chơi","Tiêu cực"],["Rewarded","Lấy hint, vòng quay","Lẫn lộn"],["Cat Club","3,99 USD mỗi tuần","Rất tiêu cực về giá"],["No Ads","8,99 USD trên App Store","Nhiều người không thấy gói này"]])),
 ("khung-gia","Một năm không quảng cáo tốn bao nhiêu",bars("Chi phí 12 tháng để chơi không quảng cáo","USD, tính từ giá trên App Store. Cat Club tính 52 tuần. No Ads giả định là mua một lần.",[("Cat Club, trả theo tuần",207.48,"207,48 USD"),("No Ads",8.99,"8,99 USD")],("Cat Club, trả theo tuần",))),
 ("danh-gia","Đánh giá",P("[I] Gói tuần hợp lý trên bảng tính vì vài người quên hủy trả rất nhiều. Nhưng nó neo toàn bộ cảm nhận về giá ở mức vô lý, khiến cả gói 8,99 USD cũng khó bán.","[I] Trên Google Play tỉ lệ 1 sao vẫn chỉ 0,44%, nên xét ngắn hạn studio chưa chịu thiệt. Dấu hiệu cần theo dõi là đà tăng review điểm thấp trong tháng 12.")),
 ("de-xuat","Mô hình đề xuất cho game của mình",T(["Thành phần","Thiết lập ban đầu","Lý do"],[["Không quảng cáo","20 level đầu, và nói rõ điều này","Biến điểm bị chê thành lời hứa giữ được"],["Interstitial","Cách nhau ≥150 giây, bỏ qua nếu vừa xem rewarded","Level ngắn không bị phạt"],["Banner","Không có trong level","Giữ vùng nhìn"],["No Ads","6,99 đến 9,99 USD, mua một lần, luôn hiện","Review cho thấy nhu cầu rõ"],["Gói album","Bộ mèo theo chủ đề, 1,99 đến 2,99 USD","Bán thứ người ta yêu, không bán sự dễ chịu"]])+P("[I] Các con số trên là điểm xuất phát để thử nghiệm, chưa có dữ liệu chứng minh."))])

lowrows=[("Quảng cáo",53),("Hứa “no ads” sai sự thật",30),("Giá, thuê bao tuần",26),("Tranh AI",13)]
page(A+"nguoi-choi.html",AN,"Người chơi nói gì","450 review chữ trên App Store Mỹ, từ 05/09 đến 26/12/2026.",[
 ("tong-quan","Tổng quan",'<div class="stats"><div><b>4,36</b>điểm trung bình mẫu</div><div><b>348</b>review 5 sao</div><div><b>83</b>review 1 đến 3 sao</div><div><b>42</b>review 1 sao</div></div>'+note("Người chịu khó viết chữ thường khắt khe hơn người chỉ bấm sao. Điểm chung trên App Store là 4,91 với 85.133 lượt đánh giá, nên mẫu này dùng để hiểu <b>lý do</b>, không dùng để đo mức hài lòng chung.")),
 ("vi-sao","Vì sao chấm thấp",bars("Chủ đề trong 83 review từ 1 đến 3 sao","Số review có nhắc tới. Một review có thể thuộc nhiều chủ đề.",[(n,v,f"{v} ({v/83*100:.0f}%)") for n,v in lowrows],("Quảng cáo",))+P("[I] Ba chủ đề đầu thật ra là một chuỗi: quảng cáo hứa không có quảng cáo, vào chơi thấy quảng cáo, muốn tắt thì gặp giá theo tuần.")),
 ("thang-12","Tháng 12 xấu đi rõ",bars("Tỉ lệ review 1 đến 3 sao theo tháng","Phần trăm trên tổng review chữ của tháng. Tháng 9 tính từ ngày 5, tháng 12 tính tới ngày 26.",[("Tháng 9",12.5,"12,5% (9/72)"),("Tháng 10",7.7,"7,7% (6/78)"),("Tháng 11",12.3,"12,3% (16/130)"),("Tháng 12",30.6,"30,6% (52/170)")],("Tháng 12",))+P("[R] Trong 52 review điểm thấp của tháng 12, có 37 nhắc quảng cáo và 11 nhắc tranh AI.","[I] Lượng review cũng tăng, nên khả năng cao studio đang đẩy mạnh quảng cáo dịp lễ. Người mới đến từ mẫu “no ads” va vào quảng cáo thật. Đây là giả thuyết, chưa phải kết luận.")),
 ("khen","Người chơi khen gì",T(["Chủ đề","Số review","Điểm trung bình"],[["Thư giãn, giảm stress","67","4,75"],["Dễ thương","55","4,71"],["Tiếng meo, âm thanh","15","4,53"]],(1,2))),
 ("yeu-cau","Người chơi xin gì",ul("Mua một lần để bỏ quảng cáo.","Đăng nhập và lưu tiến độ.","Xem lại những con mèo đã tìm.","Chế độ không đồng hồ, không vật lạ.","Khó hơn ở level cao.","Bản tìm chó.")),
 ("cach-dem","Cách đếm",P("Đếm bằng từ khóa tiếng Anh trong tiêu đề và nội dung, nên con số là xấp xỉ. Nội dung review được tóm lại bằng tiếng Việt, không trích nguyên văn và không nêu tên người viết."))])

today=dt.date(2026,12,28)
G=[("Find The Cat 2","Agave Games",dt.date(2026,1,30),9797688,4.918,220149,971),("Find The Cat (phần 1)","Agave Games",dt.date(2024,8,29),37031764,4.914,722648,5805),("Find Em All!","Agave Games",dt.date(2026,5,8),3358366,4.952,44514,305),("Find Hidden Objects","Yolo Game Studios",dt.date(2024,1,19),42257155,4.886,472598,3036),("Hidden Object Games: Seek It","NimbleMind",dt.date(2025,7,15),15840819,4.913,399442,1372),("Find It Out","Guru Puzzle Game",dt.date(2022,9,2),47838169,4.892,452423,4859),("Hidden Objects: The Journey","SayGames",dt.date(2023,3,5),26525036,4.539,223303,6269)]
vn=lambda x,n:f"{x:,.{n}f}".replace(",","_").replace(".",",").replace("_",".")
mon=lambda g:(today-g[2]).days/30.44
gs=sorted(G,key=lambda g:-g[3]/mon(g))
page(A+"so-sanh.html",AN,"So sánh thị trường","Phần 2 tăng nhanh, nhưng nhịp cài đặt trung bình vẫn thấp hơn phần 1.",[
 ("toc-do","Tốc độ cài đặt trên Google Play",bars("Lượt cài trung bình mỗi tháng từ khi ra mắt","Triệu lượt, tính tới 28/12/2026.",[(g[0],g[3]/mon(g)/1e6,vn(g[3]/mon(g)/1e6,2)+" triệu") for g in gs],("Find The Cat 2",))+P("[I] Trung bình từ ngày ra mắt che mất đỉnh và đáy. Game cũ có thể đã qua đỉnh từ lâu, nên chỉ dùng để so bậc độ lớn.")),
 ("bang","Bảng số liệu",T(["Game","Studio","Ra mắt","Lượt cài","Điểm","Số đánh giá","Tỉ lệ 1 sao"],[[g[0],g[1],g[2].strftime("%d/%m/%Y"),vn(g[3]/1e6,1)+" triệu",vn(g[4],2),vn(g[5],0),vn(g[6]/g[5]*100,2)+"%"] for g in gs],(3,4,5,6),"Find The Cat 2")),
 ("phan-1","Phần 2 khác phần 1 thế nào",T(["Mục","Phần 1","Phần 2"],[["Hình ảnh","Đen trắng","Màu đầy đủ"],["Ra mắt trên Google Play","29/08/2024","30/01/2026"],["Lượt cài Google Play","37,0 triệu","9,8 triệu"],["Đánh giá App Store Mỹ","265.866","85.133"],["Số tim","5, theo một review","3, theo một review"],["Bỏ quảng cáo","Từng có mua một lần, theo một review","Gói tuần là thứ người chơi thấy"],["Dung lượng iOS","483 MB","418,6 MB"]])),
 ("studio","Về Agave Games",P("Studio ở Istanbul. Tháng 12/2024 gọi được 18 triệu USD vòng Series A, do Felix Capital và Balderton Capital dẫn dắt, nhờ phần 1. Studio nói phần 1 đạt hơn 10 triệu lượt tải trong quý đầu.","[I] Năm 2026 họ ra liên tiếp Find The Cat 2, Soda Match, Find Em All! và Word Tiles. Word Tiles đạt 4,9 triệu lượt cài sau khoảng 5 tháng. Cách làm là dùng cùng máy marketing cho nhiều game puzzle nhẹ.")),
 ("doc-bang","Đọc bảng này thế nào",P("[I] Thể loại này đông và điểm sao không phân biệt được ai: hầu hết đều trên 4,85. Lợi thế của Find The Cat là chủ đề hẹp và rõ, trong khi đối thủ gọi tên chung chung là hidden object."))])

page(A+"bai-hoc.html",AN,"Điểm mạnh, điểm yếu và bài học","Phần chơi rất hay. Phần chưa hay chủ yếu nằm ở quảng cáo, cách bán và thiếu mục tiêu dài hạn.",[
 ("swot","Tổng hợp",'<div class="swot">'+"".join(f'<div class="card"><div class="ct">{t}</div>{ul(*x)}</div>' for t,x in [
  ("Điểm mạnh",["Luật hiểu ngay, hợp mọi tuổi","Mèo: chủ đề hẹp nhưng fan rất đông","Màu tạo thêm cách giấu và thêm cảm xúc","Tiếng meo dễ nhớ"]),
  ("Điểm yếu",["Quảng cáo sau mỗi level","Gói tuần 3,99 USD","Không có nơi cất mèo đã tìm","Người chơi không tin tiến độ được lưu"]),
  ("Cơ hội cho mình",["No Ads mua một lần, nói rõ từ đầu","Độ khó không cần đồng hồ","Album mèo và lý do quay lại","Bản địa hóa, bối cảnh Việt Nam và Đông Nam Á"]),
  ("Rủi ro",["Thể loại đông, giá cài cao","Chi phí vẽ cảnh lớn","Cơ chế dễ sao chép","Phản ứng với tranh AI"])])+"</div>"),
 ("hay","Những điều game làm hay",'<div class="pts">'+"".join(f'<article><h3>{t}</h3><p>{b}</p><p>{w}</p><p class="do"><b>Nên học:</b> {d}</p></article>' for t,b,w,d in [
  ("Hiểu luật ngay, không cần dạy","[S] Cả game gói trong một câu: tìm mèo đang trốn trong tranh.","[I] Người chưa từng chơi game vẫn chơi được. Quảng cáo cũng dễ làm, vì xem 3 giây là muốn tìm thử.","giữ một hành động chính, và thử xem người lạ có hiểu mà không cần đọc chữ không."),
  ("Mèo là phần thưởng, không chỉ là mục tiêu","[R] Khoảng 55/450 review khen dễ thương, điểm trung bình 4,71. Người chơi kể về tính cách và dáng vẻ từng con.","[I] Mỗi lần tìm thấy là một trò đùa nhỏ, nên niềm vui đến liên tục trong level, không phải đợi tới màn thắng.","chọn vật cần tìm mà người ta muốn ngắm. Tìm chìa khóa hay cái ly không tạo được cảm giác này."),
  ("Thư giãn thật sự","[R] Khoảng 67/450 review nhắc tới thư giãn hoặc giảm stress, điểm trung bình 4,75, cao nhất trong các chủ đề đã đếm.","[I] Level thường không có đồng hồ, không đối thủ, không phạt nặng. Có người chuyển sang đây vì game khác thi đấu quá căng.","xem sự yên tĩnh là tính năng. Mỗi thứ thêm vào phải trả lời được: nó có làm người chơi căng hơn không?"),
  ("Cách giấu mèo đa dạng","[A] Ảnh store cho thấy ít nhất 6 kiểu: lộ diện, đóng vai, giả đồ vật, tranh trong tranh, che một phần, trùng màu.","[I] Độ khó tăng mà luật không đổi. Người chơi thấy mình tinh mắt hơn, không thấy game làm khó mình.","lập sẵn danh sách kiểu giấu và trộn dễ, vừa, khó trong cùng một cảnh."),
  ("Tranh màu, bối cảnh phong phú","[A] Có nhà phố, trạm vũ trụ, chợ Đông Nam Á, phố Ý, làng Nhật. [R] Nhiều người chơi phần 1 thích bản màu hơn.","[I] Mỗi level như một chuyến đi nhỏ, tò mò về cảnh kế tiếp là lý do chơi tiếp. Màu vừa giúp mèo nổi bật, vừa giúp mèo ẩn đi.","mỗi cảnh một chủ đề và một bảng màu rõ ràng, để nhìn ảnh nhỏ vẫn phân biệt được."),
  ("Âm thanh có duyên","[R] Tiếng meo nhiều giọng được khen, có người thích cả khi nó làm âm báo thông báo.","[I] Tiếng meo xác nhận tìm đúng, gây cười, và khiến game dễ nhớ. Chi phí làm lại rất thấp.","đầu tư âm thanh cho hành động lặp lại nhiều nhất trong game."),
  ("Hợp nhiều lứa tuổi, chơi chung được","[R] Có người chơi cùng con, cháu, em nhỏ. [S] Google Play xếp hạng cho mọi người.","[I] Hai người nhìn chung một màn hình vẫn chơi được, điều hiếm có ở game puzzle.","hỗ trợ tốt máy tính bảng và màn ngang, vì đó là lúc cả nhà cùng tìm.")])+"</div>"),
 ("chua-hay","Những điều game chưa hay",'<div class="pts">'+"".join(f'<article><h3>{t}</h3><p>{b}</p><p>{w}</p><p class="do"><b>Cách sửa:</b> {d}</p></article>' for t,b,w,d in [
  ("Quảng cáo quá dày","[R] Khoảng 53/83 review điểm thấp nhắc tới. Sau khoảng 10 đến 25 level đầu, gần như mỗi level một quảng cáo, thêm banner khi đang chơi.","[I] Level có thể dưới một phút, nên thời gian xem quảng cáo gần bằng thời gian chơi. Banner còn chiếm chỗ của bức tranh.","tính theo thời gian, cách nhau ít nhất 150 giây, và bỏ banner trong level."),
  ("Hứa “no ads” rồi có quảng cáo","[R] Khoảng 30/83 review điểm thấp kể chuyện này.","[I] Người chơi giận vì bị lừa nhiều hơn vì phải xem quảng cáo. Ấn tượng xấu có ngay trước khi họ kịp yêu game.","hứa điều đúng, ví dụ “20 level đầu không quảng cáo”."),
  ("Bỏ quảng cáo tốn 3,99 USD mỗi tuần","[R] Khoảng 26/83 review điểm thấp nhắc tới giá. Có người nói sẵn sàng trả 19 USD một lần.","[I] Đây là người muốn trả tiền mà không tìm được cách mua hợp lý. App Store có gói No Ads 8,99 USD, nhưng nhiều người không thấy.","luôn hiện gói mua một lần cạnh gói thuê bao."),
  ("Con mèo cuối cùng gây bực","[R] Có người tìm gần hết rồi phải đốt kính lúp cho con cuối, và kính lúp cạn dần.","[I] Đầu level vui dồn dập, cuối level bí và mỏi mắt. Level kết thúc ở đúng điểm cảm xúc thấp nhất.","khi bí lâu, cho tín hiệu nhẹ miễn phí như đuôi ngoe nguẩy hoặc tiếng meo."),
  ("Thêm đồng hồ và đồ vật khác mèo","[R] Ít nhất 4 review phản đối đồng hồ, 3 review phản đối việc tìm cây lăn bụi, đĩa, ví.","[I] Hai thứ này đi ngược lời hứa thư giãn và tên game. Người phàn nàn có cả người đã chơi vài tháng.","làm đa dạng bằng chính mèo: tìm mèo con, tìm đúng mèo trong ảnh. Đồng hồ để thành chế độ tự chọn."),
  ("Tranh bị chê là AI","[R] Khoảng 13/83 review điểm thấp nhắc tới, phần lớn trong tháng 12.","[I] Game bắt người chơi soi từng góc, nên chi tiết méo hoặc vô nghĩa rất dễ lộ. Mình không xác minh được studio có dùng AI hay không.","họa sĩ kiểm từng cảnh ở mức zoom tối đa trước khi phát hành."),
  ("Tìm xong là hết","[R] Có người muốn xem lại những con mèo đã tìm mà không được.","[I] Mèo là thứ người chơi yêu nhất, nhưng game không cho giữ lại. Thiếu mục tiêu dài hạn ngoài con số level.","làm album mèo có tên và ảnh, hoàn thành theo bộ."),
  ("Dễ mất tiến độ","[R] Một người tụt từ level 300 về 41 rồi xóa game. Người khác xin lưu đám mây để đổi máy.","[I] Mới là vài trường hợp, nhưng rơi đúng vào người chơi lâu, nhóm khó thay thế nhất.","lưu qua Google Play Games và Game Center ngay từ bản đầu."),
  ("Giọng khen lạc tông","[R] Một người chơi thường xuyên chấm 2 sao sau khi bản giữa tháng 12 thêm giọng hô to lời khen.","[I] Kiểu hô này hợp game match-3 sôi động, không hợp game yên tĩnh. Đây mới là một ý kiến, cần theo dõi thêm.","giữ tiếng meo, và cho tắt riêng giọng đọc.")])+"</div>"),
 ("uu-tien","Nếu được sửa, sửa gì trước",T(["Thứ tự","Việc","Ảnh hưởng tới người chơi","Công sức"],[["1","Hiện gói bỏ quảng cáo mua một lần","Lớn","Thấp"],["2","Ngừng hứa “no ads” trong quảng cáo","Lớn","Thấp"],["3","Giãn quảng cáo theo thời gian, bỏ banner trong level","Lớn","Thấp, nhưng giảm doanh thu ngắn hạn"],["4","Tín hiệu miễn phí cho con mèo cuối","Vừa","Vừa"],["5","Lưu đám mây","Vừa","Vừa"],["6","Album mèo","Vừa, tăng dần theo thời gian","Cao"]])+P("[I] Thứ tự này là đánh giá của mình. Ba việc đầu đều là cách vận hành, không đụng tới gameplay: phần game đã hay, phần quanh nó mới là chỗ yếu.")),
 ("hoc","Bảy bài học",'<ol>'+"".join(f"<li>{x}</li>" for x in ["Một luật, một chủ đề, nói được trong ba từ.","Phần thưởng nằm trong hành động tìm, không nằm ở màn kết quả.","Thêm độ khó bằng cách giấu, đừng thêm đồng hồ.","Âm thanh phải cùng tông với lý do người ta mở game.","Đừng hứa điều sản phẩm không làm.","Người ghét quảng cáo chính là người muốn mua No Ads. Để họ mua dễ.","Trong game tìm vật, người chơi là người kiểm lỗi hình ảnh khắt khe nhất."])+"</ol>"),
 *([] if not IDEA else [("tiep","Từ bài học tới ý tưởng",P(f'Các ý tưởng ở <a href="../{D}index.html">mục Ý tưởng game</a> đều xuất phát từ một khoảng trống nêu trên.'))])])

# ---------- Ý tưởng
ideas=[("Đèn Pin Tìm Mèo","Phòng tối, chỉ thấy vùng đèn pin chiếu. Mỗi con mèo tìm được bật sáng một góc.","Đồng hồ gây stress; con cuối cùng khó chịu",5,4,4,4),
 ("Mèo Về Nhà","Mèo tìm được dọn về quán cà phê mèo của bạn, có tên, tính cách và ảnh trong album.","Mèo tìm xong là mất",3,4,3,5),
 ("Mèo Trốn, Sen Tìm","Bạn giấu mèo vào cảnh có sẵn rồi gửi link thách bạn bè tìm.","Cảnh lặp; thiếu nội dung mới",5,2,4,3),
 ("Phố Mèo 3D","Mô hình phố nhỏ xoay được 360 độ, mèo nấp sau vật thể.","Tranh phẳng bị soi lỗi AI",4,3,2,4),
 ("Bấm Máy Bắt Mèo","Cảnh có chuyển động, mèo ló ra vài giây, chụp đúng khoảnh khắc.","Cảnh tĩnh, ít bất ngờ",4,3,2,3)]
page(D+"index.html",ID,"Năm ý tưởng và cách chọn","Mỗi ý tưởng giải một phàn nàn có thật của người chơi Find The Cat 2.",[
 ("bang","Chấm điểm",T(["Ý tưởng","Mới lạ","Dễ làm","Rẻ nội dung","Hợp tệp","Tổng"],[[i[0],*i[3:],sum(i[3:])] for i in ideas],(1,2,3,4,5),"Đèn Pin Tìm Mèo")+P("[I] Thang 1 đến 5, cao là tốt. Đây là điểm chủ quan để bắt đầu thảo luận; nhóm nên tự chấm lại.")),
 ("chi-tiet","Từng ý tưởng",'<div class="cards">'+"".join(f'<div class="card"><div class="ct">{i[0]}</div><div class="cd">{i[1]}</div><div class="cd"><b>Giải quyết:</b> {i[2]}.</div></div>' for i in ideas)+"</div>"),
 ("chon","Mình chọn Đèn Pin Tìm Mèo",P("Ý tưởng này đổi cảm giác chơi mà không đổi luật. Bán kính đèn là núm chỉnh độ khó thay cho đồng hồ, một cảnh dùng lại được nhiều lần, và khoảnh khắc căn phòng sáng dần rất hợp làm video quảng cáo. Có thể ghép album của Mèo Về Nhà làm phần tiến trình.",f'<a href="den-pin.html">Xem thiết kế và chơi thử bản cảm giác</a>'))])
page(D+"den-pin.html",ID,"Đèn Pin Tìm Mèo","Nhà mất điện, lũ mèo trốn hết. Tìm được con nào, góc đó sáng lên.",[
 ("thu","Chơi thử cảm giác",'<div class="dbar"><span>Còn <b id="left">6</b> mèo</span><label>Bán kính đèn <input id="rad" type="range" min="60" max="220" value="125"></label><button id="again">Chơi lại</button></div><div id="demo"><canvas role="img" aria-label="Căn phòng tối, di chuột hoặc ngón tay để chiếu đèn pin và chạm vào mèo"></canvas></div><p>Di chuột hoặc kéo ngón tay để chiếu đèn, chạm vào mèo khi thấy. Kéo thanh bán kính để cảm nhận độ khó thay đổi.</p>'),
 ("vong","Vòng chơi",flow("Phòng tối. Đèn pin đi theo ngón tay.","Mắt mèo phản sáng khi đèn lướt gần, đủ để gây nghi ngờ.","Chạm trúng: mèo kêu, một bóng đèn sáng, góc đó thấy rõ mãi mãi.","Càng tìm được nhiều, phòng càng sáng, con cuối cùng dễ hơn con đầu.","Đủ mèo: cả phòng bừng sáng, ngắm toàn cảnh, mèo vào album.")+note("Đường cong ngược lại với Find The Cat 2: ở đó con cuối cùng khó và bực nhất, ở đây con cuối cùng được cả căn phòng giúp.")),
 ("kho","Núm chỉnh độ khó",T(["Núm","Dễ","Khó"],[["Bán kính đèn","Rộng","Hẹp"],["Mắt phản sáng","Luôn có","Mèo nhắm mắt ngủ"],["Vùng sáng mỗi mèo","Lớn","Nhỏ"],["Vật gây nhiễu","Ít","Gấu bông, tượng có mắt sáng"],["Cảnh","Một phòng","Nhà nhiều phòng, có công tắc phải tìm"]])),
 ("tien-trinh","Tiến trình và kiếm tiền",ul("Mỗi căn nhà gồm 10 phòng. Xong nhà thì cả nhà sáng đèn trên bản đồ khu phố.","Album mèo có tên và một câu về tính cách.","Hint là ném pháo sáng: chiếu cả phòng trong 2 giây.","Rewarded để lấy pháo sáng. No Ads mua một lần, luôn hiện. Không banner trong level.")),
 ("mvp","Bản thử đầu tiên",T(["Hạng mục","Phạm vi"],[["Nội dung","3 nhà, 30 phòng từ 10 cảnh gốc, mèo vẽ tách lớp"],["Tính năng","Đèn pin, vùng sáng, hint, album đơn giản, lưu tiến độ"],["Chưa làm","Sự kiện, bảng xếp hạng, thuê bao"],["Đo gì","Tỉ lệ xong level 10, thời gian tìm từng con, D1, và giá cài của video “phòng sáng dần”"],["Dừng khi","Người thử thấy tối gây mỏi mắt hoặc bực, kể cả khi đã nới đèn"]])),
 ("rui-ro","Rủi ro",ul("Màn tối có thể mỏi mắt. Dùng tối xanh dịu thay vì đen, cho chỉnh độ tối trong cài đặt.","Ngón tay che vùng đèn. Đặt tâm đèn lệch lên trên ngón tay, và cần thử trên máy thật.","Người chơi có thể thấy bí khi không có toàn cảnh. Cho xem lướt cảnh sáng một giây lúc vào level."))])

# ---------- Phụ lục
vers=[("1.23.0","22/12"),("1.22.0","14/12"),("1.21.1","23/11"),("1.20.0","01/11"),("1.18.0","07/10"),("1.17.0","21/09"),("1.16.0","07/09"),("1.15.1","31/08"),("1.14.1","19/08"),("1.13.1","02/08"),("1.13.0","30/07"),("1.12.1","16/07"),("1.12.0","14/07"),("1.11.0","03/07"),("1.10.0","29/06"),("1.8.0","17/06"),("1.7.0","11/05"),("1.6.0","26/04"),("1.5.0","15/04"),("1.4.0","30/03"),("1.3.0","20/03"),("1.2.0","13/03"),("1.1.0","18/02"),("1.0.3","15/02"),("1.0.2","10/02")]
page("appendix/phien-ban.html",AP,"Lịch sử phiên bản iOS","25 bản cập nhật trong năm 2026, trung bình khoảng 2 tuần một bản.",[
 ("bang","Các bản trên App Store",T(["Phiên bản","Ngày (2026)"],vers)+P("Ghi chú phát hành của mọi bản đều là một câu chung về tối ưu hiệu năng, nên không biết bản nào thêm gì. Các ngày cũ quy đổi từ App Store, có thể lệch một ngày."))])
page("appendix/nguon.html",AP,"Nguồn và cách làm","Số liệu lấy ngày 28/12/2026.",[
 ("nhan","Nhãn bằng chứng",T(["Nhãn","Nghĩa"],[[E("S"),"Số liệu hoặc mô tả trên Google Play và App Store"],[E("R"),"Người chơi viết. Có thể sai hoặc chỉ đúng với nhóm của họ"],[E("A"),"Quan sát từ ảnh giới thiệu. Ảnh quảng cáo có thể khác game thật"],[E("I"),"Suy luận của người viết trang này"]])),
 ("gioi-han","Giới hạn",ul("Chưa chơi trực tiếp và chưa mở file APK, nên không có số liệu cấu hình bên trong như trang Tidy Room.","Lượt cài chính xác lấy từ dữ liệu nhúng trong trang Google Play. Phần hiển thị công khai chỉ ghi 5M+.","Review chữ chỉ lấy App Store Mỹ, 450 bài mới nhất.")),
 ("lien-ket","Liên kết",ul(*[f'<a href="{u}">{t}</a>' for t,u in [("Find The Cat 2 trên Google Play","https://play.google.com/store/apps/details?id=com.agavegames.findthecat2"),("Find The Cat 2 trên App Store","https://apps.apple.com/us/app/find-the-cat-2-spot-it/id6758662578"),("Find The Cat phần 1 trên Google Play","https://play.google.com/store/apps/details?id=com.ventogames.findthecat"),("Balderton: Agave Games gọi vốn Series A","https://www.balderton.com/news/agave-games-secures-18-million-series-a-to-expand-hit-game-find-the-cat-and-develop-new-titles/"),("Invest in Türkiye: tin gọi vốn","https://www.invest.gov.tr/en/News/News-from-Turkey/Pages/agave-games-secures-usd-18-million-series-a-funding.aspx"),("Tidy Room GDD Wiki, trang mẫu về cấu trúc","https://haodhh-r1abi.github.io/TidyRoomWiki/")]]))])
checks=[(p["t"],re.findall(r"<li>(.*?)</li>",s[2])) for p in PAGES for s in p["secs"] if s[0]=="can-kiem"]
page("appendix/can-kiem.html",AP,"Danh sách cần chơi để xác nhận","Mang danh sách này theo khi cài game. Khoảng 60 level là trả lời được phần lớn.",[("ds","Theo tính năng",T(["Tính năng","Cần xem"],[[t,ul(*c)] for t,c in checks]))])

# ---------- Render
GROUPS=[g for g in [CORE,LV,MODE,MON,SYS,CODE,AN,ID,AP] if g not in HIDDEN]
LOGO='<svg viewBox="0 0 32 32" aria-hidden="true"><path d="M5 13 6 3l6 4h7l6-4 1 10a10.5 10.5 0 0 1-21 0z" fill="#e8622c"/><circle cx="15.5" cy="14" r="6.5" fill="#d8ebe5"/><path d="m21 21 6 8" stroke="#fff" stroke-width="4" stroke-linecap="round"/></svg>'
def shell(u,title,desc,body,scripts=""):
    r="../"*u.count("/")
    side="".join(f'<details{" open" if any(p["u"]==u for p in PAGES if p["g"]==g) or (u=="index.html" and g in(CORE,CODE,AN,ID)) else ""}><summary>{html.escape(g)}</summary><ul>'+"".join(f'<li{" class=cur" if p["u"]==u else ""}><a href="{r}{p["u"]}">{p["t"]}</a></li>' for p in PAGES if p["g"]==g)+"</ul></details>" for g in GROUPS)
    return f'''<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>{html.escape(title)} – Phân tích Find The Cat 2</title><meta name="description" content="{html.escape(desc)}"><link rel="icon" href="data:image/svg+xml,{html.escape(LOGO.replace("<svg ","<svg xmlns='http://www.w3.org/2000/svg' ").replace("#","%23").replace('"',"'"))}"><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Baloo+2:wght@600;700&family=Be+Vietnam+Pro:wght@400;600&display=swap"><link rel="stylesheet" href="{r}assets/style.css"></head>
<body data-root="{r}"><header class="topbar"><button class="menu-btn" id="menuBtn" aria-label="Mở danh mục">☰</button><a class="brand" href="{r}index.html">{LOGO}<span>Phân tích Find The Cat 2</span></a><div class="search"><input id="q" type="search" placeholder="Tìm trang, ví dụ: quảng cáo" aria-label="Tìm trang" autocomplete="off"><div id="results" class="results" hidden></div></div><nav class="toplinks"><a href="{r}{A}nguoi-choi.html">Người chơi</a><a href="{r}{A}so-sanh.html">Thị trường</a><a href="{r}code/kien-truc.html">Code</a>{f'<a href="{r}{D}index.html">Ý tưởng</a>' if IDEA else ""}</nav></header>
<div class="layout"><aside class="sidebar" id="sidebar">{side}</aside><main class="content"><div class="inner">{ev(body)}<footer>Phân tích độc lập từ dữ liệu công khai ngày 28/12/2026. Find The Cat 2 và hình ảnh game thuộc Agave Games.{f' <a href="{r}appendix/nguon.html">Nguồn và cách làm</a>' if APPX else ""}</footer></div></main></div><script src="{r}assets/index.js"></script><script src="{r}assets/app.js"></script>{scripts}</body></html>'''
def put(u,s): f=OUT/u; f.parent.mkdir(parents=True,exist_ok=True); f.write_text(s,encoding="utf-8")
for p in PAGES:
    ib=""
    if p["info"]:
        ib='<aside class="infobox">'+f'<img src="{IMG[p["img"]]}" alt="Ảnh giới thiệu Find The Cat 2"><small>Ảnh: Agave Games, Google Play</small><table>'+"".join(f"<tr><th>{k}</th><td>{v}</td></tr>" for k,v in p["info"].items())+"</table></aside>"
    b=f'<div class="crumbs"><a href="../index.html">Trang chủ</a> › {html.escape(p["g"])}</div><h1>{p["t"]}</h1><p class="tagline">{p["d"]}</p>{ib}'+"".join(f'<section id="{i}"><h2>{h}</h2>{c}</section>' for i,h,c in p["secs"])
    put(p["u"],shell(p["u"],p["t"],p["d"],b,'<script src="../assets/demo.js"></script>' if p["u"].endswith("den-pin.html") else ""))
cards=lambda gs:'<div class="cards">'+"".join(f'<a class="card" href="{p["u"]}"><div class="ct">{p["t"]}</div><div class="cd">{p["d"]}</div></a>' for p in PAGES if p["g"] in gs)+"</div>"
home=f'''<div class="hero"><div><h1>Find The Cat 2 đang làm đúng gì, sai gì</h1><p class="tagline">Lõi tìm mèo rất tốt. Cách đặt quảng cáo và bán gói tuần đang làm mất thiện cảm. Trang này tách từng phần{", rồi đề xuất ý tưởng game mới từ các khoảng trống đó" if IDEA else " để rút ra bài học cho game của mình"}.</p>{f'<p><a href="{D}den-pin.html"><b>Chơi thử ý tưởng Đèn Pin Tìm Mèo</b></a></p>' if IDEA else ""}</div><img src="{IMG["feature"]}" alt="Cảnh làng Nhật nhiều mèo trong Find The Cat 2"></div>
<div class="stats"><div><b>9,8 triệu</b>lượt cài Google Play</div><div><b>4,92</b>điểm Google Play</div><div><b>220.149</b>lượt đánh giá</div><div><b>30/01/2026</b>ra mắt Android</div><div><b>#10</b>puzzle miễn phí (Mỹ)</div></div>
<h2>Ba điều cần biết trước</h2><ol><li><b>Người chơi đến vì thư giãn và mèo hài.</b> Hai chủ đề này có điểm trung bình trên 4,7. <a href="{A}vong-choi.html">Vòng chơi lõi</a></li><li><b>Quảng cáo là lý do chính của điểm thấp.</b> Có mặt trong khoảng 53 trên 83 review từ 1 đến 3 sao. <a href="{A}nguoi-choi.html">Người chơi nói gì</a></li><li><b>Tháng 12 xấu đi rõ.</b> Tỉ lệ review điểm thấp lên 30,6%, so với 7,7 đến 12,5% ba tháng trước. <a href="{A}nguoi-choi.html#thang-12">Xem theo tháng</a></li></ol>
{note('Trang này dựng từ dữ liệu công khai, chưa chơi trực tiếp game. Mỗi ý có nhãn nguồn: [S] [R] [A] [I].'+(' Phần còn thiếu nằm ở <a href="appendix/can-kiem.html">danh sách cần chơi để xác nhận</a>.' if APPX else ' Phần còn thiếu nằm ở cuối mỗi trang tính năng.'))}
<h2>Phân tích</h2>{cards([AN])}{"<h2>Ý tưởng game</h2>"+cards([ID]) if IDEA else ""}<h2>Luồng game và code</h2>{cards([CODE])}<h2>Từng tính năng</h2>{cards([CORE,LV,MODE,MON,SYS])}'''
put("index.html",shell("index.html","Trang chủ","Phân tích thiết kế, người chơi, kiếm tiền của Find The Cat 2.",home))
strip=lambda s:re.sub(r"\s+"," ",re.sub(r"<[^>]+>|\[[SRAI]\]"," ",s))
put("assets/index.js","const INDEX="+json.dumps([dict(u=p["u"],t=p["t"],d=p["d"],x=strip(" ".join(h+" "+c for _,h,c in p["secs"]))) for p in PAGES],ensure_ascii=False)+";")
(OUT/".nojekyll").write_text("")
bad=[(f.name,h) for f in OUT.rglob("*.html") for h in re.findall(r'(?:href|src)="([^"#:]+?)(?:#[^"]*)?"',f.read_text(encoding="utf-8")) if not (f.parent/h).exists()]
print(len(PAGES)+1,"trang; link hỏng:",bad)
