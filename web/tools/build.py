# Dựng web tĩnh: python -X utf8 tools/build.py  ->  docs/
# Nội dung: gdd_core.py, gdd_more.py (tính năng), analysis_pages.py (phân tích), code_pages.py (luồng code),
#           level_notes.py + data/levels.json (từng level), site_text.py (con số quảng cáo và phụ lục)
import json, html, re, shutil, sys
from pathlib import Path
HERE = Path(__file__).resolve().parent; sys.path.insert(0, str(HERE))
OUT = HERE.parent/"docs"
import gdd_core, gdd_more, analysis_pages as AP, code_pages, site_text as TX
from level_notes import N, SEEN
L = AP.L; T, ul, ol, note, H, vn = AP.T, AP.ul, AP.ol, AP.note, AP.H, AP.vn
SITE = "Find The Cat 2 GDD Wiki"
CAT = {"core": ("🐱", "Lõi gameplay", "Nhìn, chạm, zoom, kính lúp và mọi thứ xảy ra trong một level."), "level": ("🏠", "Level và độ khó", "Tranh, cách giấu mèo, level khó, tim và đồng hồ."), "economy": ("💰", "Kinh tế và gói mua", "Kính lúp đến từ đâu, và game bán gì."), "ads": ("📺", "Quảng cáo", "Quảng cáo bắt buộc và video tự chọn."), "liveops": ("🎪", "Live-ops và sự kiện", "Việc hằng ngày và sự kiện có hạn."), "album": ("📖", "Bộ sưu tập", "Mèo nhận được sau mỗi nhóm level."), "home": ("🧭", "Home và điều hướng", "Màn chính, cài đặt, màn tải, popup."), "system": ("⚙️", "Hệ thống", "Tải level, cấu hình từ xa, lưu tiến độ.")}
ICON = dict(zip("tim-meo zoom kinh-lup radar phan-hoi huong-dan vong-doi giau-meo phong-cach-anh vat-dac-biet meo-doi level-kho tim-dong-ho thu-thach-ngay san-chia-khoa epic-journey nhiem-vu-ngay dao-kho-bau album-meo thanh-thuong vong-quay cat-club quang-cao-giua quang-cao-thuong man-home cai-dat khoi-dong danh-gia tai-level cau-hinh-tu-xa luu-tien-do thong-bao".split(), "🐱 🤏 🔎 🪄 ✨ 👆 🔁 🙈 🎨 🥣 👯 🟣 ❤️ 📅 🗝️ 🗺️ 📋 ⛏️ 📖 🎁 🎡 💳 📺 ▶️ 🏠 ⚙️ ⏳ ⭐ 📦 🎛️ 💾 🔔".split()))
NAME = {"G": ("File game", "Đọc từ bản Android 1.23.0. Giá trị mặc định, studio có thể đổi từ xa"), "P": ("Chơi thử", "Thấy khi chơi thật bản 1.23.0 ngày 28/12/2026"), "R": ("Review", "Người chơi viết trên App Store hoặc Google Play"), "S": ("Cửa hàng", "Số liệu Google Play hoặc App Store"), "I": ("Nhận định", "Suy luận của người viết, không phải số liệu đọc được")}
E = lambda k: f'<span class="ev ev-{k}" title="{NAME[k][1]}">{NAME[k][0]}</span>'
def ev(s):
    for k, v in TX.FILL.items(): s = s.replace(k, v)
    return re.sub(r"\[([GPRSI])\]", lambda m: E(m[1]), s)
plain = lambda s: re.sub(r"\s+", " ", html.unescape(re.sub(r"<[^>]+>|\[[GPRSI]\]", " ", ev(s) if "@" in s else s))).strip()
F = gdd_core.F; FT = {f["id"]: f for f in F}
SHOT = TX.SHOT  # khóa -> chú thích; ảnh ở assets/img/shot/<khóa>.jpg
def fig(k, r): return f'<figure><img src="{r}assets/img/shot/{k}.jpg" alt="{html.escape(SHOT[k])}" loading="lazy" class="zoomable"><figcaption>{SHOT[k]}</figcaption></figure>'
def kv(rows): return '<table class="kv">'+"".join(f"<tr><th>{a}</th><td>{b}</td></tr>" for a, b in rows if b)+"</table>"
P = []  # trang: dict(u, g, t, d, body)
def add(u, g, t, d, body, idx=None): P.append(dict(u=u, g=g, t=t, d=ev(d), body=body))

def feature(f):
    r = "../"; ch = [x for x in f["rel"] if x in FT]
    assert len(ch) == len(f["rel"]), (f["id"], f["rel"])
    S = [("mo-ta", "Mô tả", ul(*f["desc"]))]
    deep = f'<div class="deep"><div class="dtitle">{f["tag"]}</div><p class="dmeta">Cập nhật 28/12/2026 · bản Android 1.23.0. Rê chuột lên nhãn màu để xem nghĩa.</p><h3>Tóm tắt thiết kế</h3><div class="dtldr">'+"".join(f"<p>{x}</p>" for x in f["deep"])+'</div><h3>Luồng từng bước</h3><ol class="dflow">'+"".join(f'<li><div class="dstep-t">{a}<span class="dactor">{b}</span>[{c}]</div><div>{d}</div></li>' for a, b, c, d in f["flow"])+"</ol>"
    if f["table"]: deep += "<h3>Bảng chi tiết</h3>"+T(*f["table"])
    if f["shots"]: deep += '<h3>Ảnh chụp khi chơi</h3><div class="dthumbs">'+"".join(fig(k, r) for k in f["shots"])+"</div>"
    deep += "<h3>Vận dụng cho game khác</h3>"+ul(*f["apply"])+"</div>"
    S.append(("thiet-ke", "Thiết kế chi tiết", deep))
    S.append(("mo-khoa", "Mở khóa và điểm vào", kv([("Mở khóa", f["unlock"]), ("Điểm vào", f["entry"])])))
    S.append(("cach-hoat-dong", "Cách hoạt động", f'<p>{f["how"]}</p>'))
    S.append(("so-lieu", "Số liệu chính", T(["Chỉ số", "Giá trị", "Nguồn"], [[a, b, f"[{c}]"] for a, b, c in f["nums"]])))
    S.append(("use-case", f'Use case ({len(f["uc"])})', "".join(f'<details class="uc" open><summary><span class="ucid">UC-{i:02d}</span> {u[0]}</summary><b>Các bước</b>{ol(*u[1])}'+kv([("Ai làm", u[2]), ("Khi nào", u[3]), ("Điều kiện", u[4]), ("Kết quả", u[5])])+"</details>" for i, u in enumerate(f["uc"], 1))))
    if f["cfg"]: S.append(("cau-hinh", f'Cấu hình ({len(f["cfg"])})', "<p class=muted>Tên và giá trị mặc định trong file game. Giá trị thật của từng người chơi có thể khác.</p>"+T(["Tên", "Mặc định", "Ý nghĩa"], [[f"<code>{a}</code>", b, c] for a, b, c in f["cfg"]])))
    if f["ui"]: S.append(("ui", "Giao diện", T(["Thành phần", "Mô tả"], f["ui"])))
    if f["unk"]: S.append(("chua-ro", "Chưa rõ", ul(*f["unk"])))
    S.append(("lien-quan", "Tính năng liên quan", '<p class="chips">'+" ".join(f'<a class="chip" href="{x}.html">{FT[x]["t"]}</a>' for x in ch)+"</p>"))
    e, gn, _ = CAT[f["g"]]
    info = f'<aside class="infobox"><div class="ib-title">{f["t"]}</div><div class="ib-img">'+(f'<img src="../assets/img/shot/{f["shots"][0]}.jpg" alt="" class="zoomable">' if f["shots"] else f'<span class="ib-emoji">{ICON[f["id"]]}</span>')+"</div><table>"+"".join(f"<tr><th>{a}</th><td>{b}</td></tr>" for a, b in [("Nhóm", gn), ("Mở khóa", f["unlock"]), ("Điểm vào", f["entry"]), ("Liên quan", ", ".join(f'<a href="{x}.html">{FT[x]["t"]}</a>' for x in ch)), ("Use case, cấu hình", f'{len(f["uc"])}, {len(f["cfg"])}')])+"</table></aside>"
    toc = '<nav class="toc"><div class="toc-t">Mục lục</div><ol>'+"".join(f'<li><a href="#{i}">{h}</a></li>' for i, h, _ in S)+"</ol></nav>"
    return info+toc+"".join(f'<section id="{i}"><h2>{h}</h2>{c}</section>' for i, h, c in S)
for g in CAT:
    for f in F:
        if f["g"] == g: add(f"features/{f['id']}.html", g, f["t"], f["tag"], feature(f))

def fcard(f, r=""):
    im = f'<img src="{r}assets/img/shot/{f["shots"][0]}.jpg" alt="">' if f["shots"] else f'<span class="emoji">{ICON[f["id"]]}</span>'
    return f'<a class="card" href="{r}features/{f["id"]}.html">{im}<div><div class="c-t">{f["t"]}</div><div class="c-d">{f["tag"]}</div><div class="c-m">🔓 {f["unlock"]}</div></div></a>'
CODE = "code"
code_pages.add(lambda u, g, t, d, secs, *a: add(u, g, t, d, "".join(f'<section id="{i}"><h2>{h}</h2>{c}</section>' for i, h, c in secs)), T, note, CODE)
for id, e, t, d, body in AP.A: add(f"analysis/{id}.html", "analysis", t, d, '<div class="md">'+body+"</div>")

# ---- Từng level
pr = lambda k: sorted(L, key=lambda l: l[k])
rank = lambda k, l, rev=False: [x["n"] for x in sorted(L, key=lambda x: -x[k] if rev else x[k])].index(l["n"])+1
for l in L: l["tot"] = l["cats"]+l["extra"]
lo = {k: (min(l[k] for l in L), max(l[k] for l in L)) for k in ("tot", "size", "con", "edge")}
nz = lambda k, l: (l[k]-lo[k][0])/(lo[k][1]-lo[k][0])
for l in L: l["est"] = round(100*(.4*nz("tot", l)+.2*(1-nz("size", l))+.25*(1-nz("con", l))+.15*nz("edge", l)))
hardn = lambda l: l["n"] >= 10 and l["n"] % 5 == 0
xt = lambda l: f"{l['extra']-l['third']} + {l['third']}" if l["third"] else l["extra"]
def seen(l):
    v = SEEN.get(l["n"], l["cats"] if l["n"] <= 21 else None)
    return "Chưa chơi, chỉ đọc file" if v is None else str(v)+(f" (thêm {v-l['cats']} từ nhóm mèo)" if v > l["cats"] else "")
def level_page(l):
    name, theme, col, look, learn = N[l["n"]]; n = l["n"]
    dots = "".join(f'<circle cx="{p["x"]*1000:.0f}" cy="{p["y"]*1000:.0f}" r="{max(16, p["s"]*5.6):.0f}" class="{"t2" if p["t"] else "low" if p["c"] < 18 else "hi"}"/>' for p in l["pts"])
    left = round(100*sum(p["x"] < .54 for p in l["pts"])/len(l["pts"])); q = [sum((p["x"] > .5) == a and (p["y"] > .5) == b for p in l["pts"]) for b in (0, 1) for a in (0, 1)]
    prev = next((x for x in L if x["n"] == n-1), None)
    cmp_ = (lambda k, u="", d=1: (f'{vn(l[k]-prev[k], d)}{u}' if l[k] < prev[k] else f'+{vn(l[k]-prev[k], d)}{u}') if prev else "–")
    avg = lambda k: vn(AP.st.median([x[k] for x in L]), 1)
    nav = '<p class="lvnav">'+(f'<a href="level-{n-1:02d}.html">◀ Level {n-1}</a>' if prev else "<span></span>")+'<a href="../appendix/levels-all.html">Danh sách level</a>'+(f'<a href="level-{n+1:02d}.html">Level {n+1} ▶</a>' if any(x["n"] == n+1 for x in L) else "<span></span>")+"</p>"
    return nav+f'''<div class="lvd"><div><div class="scene" id="scene"><img src="../assets/img/level/{n:02d}.jpg" alt="Cảnh {html.escape(name)}"><svg viewBox="0 0 1000 1000" aria-hidden="true">{dots}</svg></div>
<label class="tog"><input type="checkbox" id="mapOn"> Hiện vị trí mèo</label><p class="leg"><i class="hi"></i>Dễ nổi màu <i class="low"></i>Chìm màu{' <i class="t2"></i>Vật đặc biệt' if l["extra"] else ""}</p></div>
<div>{kv([("Chủ đề", theme), ("Tông màu", col), ("Loại", "Level khó" if hardn(l) else "Level thường"), ("Số mèo trong file", l["cats"]), ("Ô đếm khi chơi", seen(l)), ("Vật đặc biệt", xt(l) or "Không"), ("Khó ước lượng", f'{l["est"]}/100, hạng {rank("est", l, True)}/{len(L)}')])}
<h3>Đáng chú ý</h3><p>{look}</p><h3>Bài học</h3><p>{learn}</p></div></div>
<section id="so-do"><h2>Số đo</h2>{T(["Chỉ số", "Level này", "So với level trước", f"Giữa của {len(L)} level"], [["Tổng số thứ phải tìm", l["tot"], cmp_("tot", "", 0), avg("tot")], ["Cỡ mèo (giá trị giữa)", vn(l["size"], 1)+"%", cmp_("size", "%"), avg("size")+"%"], ["Con nhỏ nhất, lớn nhất", f'{vn(l["smin"], 1)}%, {vn(l["smax"], 1)}%', "", ""], ["Nhỏ hơn 4% bề ngang", f'{l["tiny"]}%', cmp_("tiny", "%", 0), avg("tiny")+"%"], ["Độ nổi màu", vn(l["con"], 1), cmp_("con"), avg("con")], ["Chìm màu", f'{l["low"]}%', cmp_("low", "%", 0), avg("low")+"%"], ["Độ rối nền", vn(l["edge"], 1), cmp_("edge"), avg("edge")], ["Khoảng cách tới mèo gần nhất", vn(l["near"], 1)+"%", cmp_("near", "%"), avg("near")+"%"]], (1, 2, 3))}</section>
<section id="phan-bo"><h2>Phân bố trong cảnh</h2>{T(["", "Nửa trái", "Nửa phải"], [["Nửa trên", q[0], q[1]], ["Nửa dưới", q[2], q[3]]], (1, 2))}<p>Khi thu nhỏ hết cỡ và nhìn nửa trái, người chơi thấy được khoảng {left}% số thứ phải tìm. Phần còn lại phải kéo sang phải.</p></section>'''+note("Ảnh cảnh dựng lại từ file level, thu nhỏ để phân tích. Ảnh thuộc Agave Games. Nghĩa của từng chỉ số ở trang <a href=\"../appendix/levels-all.html#cach-do\">Danh sách level</a>.")+nav
for l in L: add(f"levels/level-{l['n']:02d}.html", "levels", f"Level {l['n']}: {N[l['n']][0]}", N[l["n"]][3], level_page(l))
for l in L: l["name"], l["theme"] = N[l["n"]][:2]
C = lambda k: json.dumps([[l["n"], l[k]] for l in L])
grid = '<div class="lv-grid">'+"".join(f'<a href="../levels/level-{l["n"]:02d}.html"{" class=hard" if hardn(l) else ""}><img src="../assets/img/level/{l["n"]:02d}.jpg" alt="" loading="lazy"><b>{l["n"]}. {l["name"]}</b><small>{l["cats"]} mèo{" + "+str(l["extra"])+" vật" if l["extra"] else ""}</small></a>' for l in L)+"</div>"
top = sorted(L, key=lambda l: -l["est"])[:5]
add("appendix/levels-all.html", "appendix", "Danh sách level", f"{len(L)} level đầu: ảnh cảnh, số đo từng con mèo, biểu đồ và trang riêng cho mỗi level.",
 H("ket-luan", "Kết luận chính")+ol("<b>Khó lên theo hai đợt.</b> Level 1 đến 10 thêm mèo và thu nhỏ mèo. Từ level 11, mèo chìm vào nền và nền rối hơn.", "<b>Khó nhất theo ước lượng:</b> "+", ".join(f'<a href="../levels/level-{l["n"]:02d}.html">level {l["n"]}</a> ({l["est"]})' for l in top)+".", "<b>Level có vật đặc biệt:</b> "+", ".join(str(l["n"]) for l in L if l["extra"])+".", "<b>Không level nào có tim hay đồng hồ.</b> Chỉ có tranh và số loại vật thay đổi.")
 +H("bieu-do", "Biểu đồ theo level")+'<p class="muted">Cột đậm là level khó. Rê chuột để xem số, bấm để mở trang level.</p><div class="lb-charts">'+"".join(f'<figure><figcaption>{t}</figcaption><div class="sub">{s}</div><div class="ch" data-k="{k}" data-u="{u}"></div></figure>' for k, t, s, u in [("tot", "Số thứ phải tìm", "Mèo cộng vật đặc biệt", ""), ("size", "Cỡ mèo", "Cạnh dài, % bề ngang cảnh, giá trị giữa", "%"), ("con", "Độ nổi màu", "Thấp là khó thấy", ""), ("edge", "Độ rối nền", "% điểm ảnh nằm trên nét vẽ", ""), ("tiny", "Mèo rất nhỏ", "% nhỏ hơn 4% bề ngang cảnh", "%"), ("est", "Độ khó ước lượng", "0 đến 100, suy luận", "")])+"</div>"
 +H("luoi-anh", "Lưới ảnh level")+grid
 +H("bang-level", f"Bảng {len(L)} level")+'<div class="lb-tbl">'+T(["Level", "Cảnh", "Chủ đề", "Mèo", "Vật", "Cỡ", "Rất nhỏ", "Nổi màu", "Chìm màu", "Rối nền", "Gần nhất", "Khó"], [[f'<a href="../levels/level-{l["n"]:02d}.html">{l["n"]}{" 🟣" if hardn(l) else ""}</a>', l["name"], l["theme"], l["cats"], xt(l) or "–", vn(l["size"], 1)+"%", f'{l["tiny"]}%', vn(l["con"], 1), f'{l["low"]}%', vn(l["edge"], 1), vn(l["near"], 1)+"%", l["est"]] for l in L], range(3, 12))+"</div>"
 +H("cach-do", "Cách đo")+ul("<b>Nguồn:</b> cảnh trong file cài và cảnh game tải về khi chơi. Số mèo khớp với ô đếm ở level 1 đến 21. Từ level 22 ô đếm cao hơn vì có thêm nhóm mèo. Level 43 đến 50 mới đọc file, chưa chơi.", "<b>Cỡ mèo:</b> cạnh dài của khung ảnh mèo chia cho bề ngang cảnh. Khung có thể rộng hơn hình mèo một chút.", "<b>Độ nổi màu:</b> khoảng cách màu (không gian Lab) giữa màu trung bình của mèo và vùng nền quanh nó. Dưới 18 tính là chìm màu.", "<b>Độ rối nền:</b> tỉ lệ điểm ảnh có thay đổi sáng tối đột ngột, đo trên cảnh đã bỏ mèo.", "<b>Khó ước lượng:</b> 40% số thứ phải tìm, 25% chìm màu, 20% cỡ nhỏ, 15% rối nền. [I] Đây là công thức của mình để so các level với nhau, không phải tỉ lệ thắng.", "<b>Nhóm mèo:</b> từ level 22, game bật thêm 2 đến 9 mèo lúc chạy. Số đo và biểu đồ chỉ tính mèo có sẵn trong file, còn ô đếm thật ghi ở trang từng level.", "<b>Điều không đo được:</b> mèo đóng vai hoặc giả đồ vật. Con đó có thể rất nổi màu mà vẫn khó nhận ra."))
for u, t, d, b in TX.APPENDIX: add(f"appendix/{u}.html", "appendix", t, d, b)
cfg = [(f, c) for f in F for c in f["cfg"]]
add("appendix/default-configs.html", "appendix", "Cấu hình mặc định", f"{len(cfg)} mục cấu hình đã dùng làm bằng chứng, gom theo tính năng.", note("Giá trị mặc định trong file cài 1.23.0. Studio có thể đổi từ xa. Mình không đăng địa chỉ máy chủ, mã quảng cáo hay thông tin nội bộ của studio.")+T(["Tính năng", "Tên", "Mặc định", "Ý nghĩa"], [[f'<a href="../features/{f["id"]}.html">{f["t"]}</a>', f"<code>{a}</code>", b, c] for f, (a, b, c) in cfg]))
order = {"levels-all": 0, "default-configs": 1}
# ---- Trang nhóm
SIDE = [(k, v[0], v[1]) for k, v in CAT.items()]+[("analysis", "📊", "Phân tích và đánh giá"), ("levels", "🖼️", "Từng level"), (CODE, "🧩", "Luồng game và code"), ("appendix", "📎", "Phụ lục")]
ap = [p for p in P if p["g"] == "appendix"]; P = [p for p in P if p["g"] != "appendix"]+sorted(ap, key=lambda p: order.get(Path(p["u"]).stem, 9))
G = {k: f"{e} {t}" for k, e, t in SIDE}
def crumbs(p):
    g = p["g"]; t = {k: x for k, _, x in SIDE}[g]
    href = {"analysis": "../analysis/index.html", "appendix": "../appendix/levels-all.html", "levels": "../appendix/levels-all.html", CODE: "../code/kien-truc.html"}.get(g, f"../categories/{g}.html")
    return f'<div class="crumbs"><a href="../index.html">Trang chủ</a> › <a href="{href}">{t}</a> › {p["t"]}</div>'
LOGO = '<svg viewBox="0 0 32 32" aria-hidden="true"><path d="M5 13 6 3l6 4h7l6-4 1 10a10.5 10.5 0 0 1-21 0z" fill="#e8622c"/><circle cx="15.5" cy="14" r="6.5" fill="#d8ebe5"/><path d="m21 21 6 8" stroke="#fff" stroke-width="4" stroke-linecap="round"/></svg>'
ICO = html.escape(LOGO.replace("<svg ", "<svg xmlns='http://www.w3.org/2000/svg' ").replace("#", "%23").replace('"', "'"))
def shell(u, title, desc, body, g=None):
    r = "../"*u.count("/")
    lab = lambda p: p["t"].replace("Level ", "") if p["g"] == "levels" else p["t"]
    side = "".join(f'<details{" open" if g == k else ""}><summary>{e} {html.escape(t)} <span class="n">{sum(p["g"] == k for p in P)}</span></summary><ul>'+"".join(f'<li{" class=cur" if p["u"] == u else ""}><a href="{r}{p["u"]}">{lab(p)}</a></li>' for p in P if p["g"] == k)+"</ul></details>" for k, e, t in SIDE)
    return f'''<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>{html.escape(title)} – {SITE}</title><meta name="description" content="{html.escape(plain(desc))}"><link rel="icon" href="data:image/svg+xml,{ICO}"><link rel="stylesheet" href="{r}assets/style.css"></head>
<body data-root="{r}"><header class="topbar"><button class="menu-btn" id="menuBtn" aria-label="Mở danh mục">☰</button><a class="brand" href="{r}index.html">{LOGO}<span>{SITE}</span></a><div class="search"><input id="q" type="search" placeholder="Tìm tính năng, level, cấu hình… (/)" aria-label="Tìm trang" autocomplete="off"><div id="results" class="results" hidden></div></div><nav class="toplinks"><a href="{r}index.html">Trang chủ</a><a href="{r}categories/liveops.html">Live-ops</a><a href="{r}analysis/index.html">Phân tích</a><a href="{r}appendix/levels-all.html">Level</a><a href="{r}appendix/about.html">Phụ lục</a></nav></header>
<div class="layout"><aside class="sidebar" id="sidebar"><div class="side-title">Danh mục</div>{side}</aside><main class="content"><div class="inner">{ev(body)}<footer class="foot">Phân tích độc lập từ bản Android 1.23.0, chơi thử và dữ liệu công khai ngày 28/12/2026. Find The Cat 2 và hình ảnh game thuộc Agave Games. <a href="{r}appendix/about.html">Về tài liệu này</a></footer></div></main></div><script src="{r}assets/index.js"></script><script src="{r}assets/app.js"></script></body></html>'''
def put(u, s): f = OUT/u; f.parent.mkdir(parents=True, exist_ok=True); f.write_text(s, encoding="utf-8")
for d in ("features", "analysis", "code", "levels", "categories", "appendix"): shutil.rmtree(OUT/d, ignore_errors=True)  # toàn bộ là file do script này sinh ra
for p in P: put(p["u"], shell(p["u"], p["t"], p["d"], f'{crumbs(p)}<h1 class="title">{p["t"]}</h1><p class="tagline">{p["d"]}</p>{p["body"]}', p["g"]))
for k, (e, t, d) in CAT.items():
    fs = [f for f in F if f["g"] == k]
    put(f"categories/{k}.html", shell(f"categories/{k}.html", t, d, f'<div class="crumbs"><a href="../index.html">Trang chủ</a> › {t}</div><h1 class="title">{e} {t}</h1><p class="tagline">{d}</p><div class="cards">'+"".join(fcard(f, "../") for f in fs)+"</div>", k))
acards = lambda r: '<div class="cards">'+"".join(f'<a class="card" href="{r}analysis/{i}.html"><span class="emoji">{e}</span><div><div class="c-t">{t}</div><div class="c-d">{d}</div></div></a>' for i, e, t, d, _ in AP.A)+"</div>"
put("analysis/index.html", shell("analysis/index.html", "Phân tích và đánh giá", "Các bài phân tích.", f'<div class="crumbs"><a href="../index.html">Trang chủ</a> › Phân tích và đánh giá</div><h1 class="title">Phân tích và đánh giá</h1><p class="tagline">Bài phân tích riêng, dựa trên số đo, chơi thử và review.</p>{acards("../")}', "analysis"))
ccards = '<div class="cards">'+"".join(f'<a class="card" href="{p["u"]}"><span class="emoji">🧩</span><div><div class="c-t">{p["t"]}</div><div class="c-d">{p["d"]}</div></div></a>' for p in P if p["g"] == CODE)+"</div>"
home = f'''<div class="hero"><img class="hero-img" src="assets/img/shot/hero.jpg" alt=""><div><h1>Find The Cat 2 – Game Design Document</h1><p>Phân tích thiết kế game tìm mèo của Agave Games: từng tính năng, từng level đầu, cách kiếm tiền và ý kiến người chơi. Mỗi ý có nhãn cho biết đọc từ file game, thấy khi chơi, hay chỉ là nhận định.</p>
<div class="stats"><div><b>{len(F)}</b>tính năng</div><div><b>{sum(len(f["uc"]) for f in F)}</b>use case</div><div><b>{len(cfg)}</b>mục cấu hình</div><div><b>{len(AP.A)}</b>bài phân tích</div><div><b>{len(L)}</b>level đo chi tiết</div><div><b>{len(AP.O)}</b>level xét nhịp</div><div><b>{sum(l["tot"] for l in L)}</b>mèo và vật đã đo</div></div></div></div>
<h2>Phân tích và đánh giá</h2><p class="muted">Bài phân tích riêng, dựa trên số đo, chơi thử và review.</p>{acards("")}
<h2>Danh mục</h2><div class="catgrid">'''+"".join(f'<a class="catcard" href="categories/{k}.html"><div class="cc-i">{e}</div><div class="cc-t">{t}</div><div class="cc-d">{d}</div><div class="cc-n">{sum(f["g"] == k for f in F)} tính năng</div></a>' for k, (e, t, d) in CAT.items())+f'''</div>
<h2>Từng level</h2><p class="muted">Bấm vào cảnh để xem vị trí mèo, số đo và bài học. <a href="appendix/levels-all.html">Biểu đồ và bảng đầy đủ</a></p>{grid.replace("../", "")}
<h2>Luồng game và code</h2><p class="muted">Cách tổ chức code đề xuất cho một game chơi giống Find The Cat 2.</p>{ccards}
<h2>Tất cả tính năng</h2>'''+"".join(f'<h3>{e} {t}</h3><div class="cards">'+"".join(fcard(f) for f in F if f["g"] == k)+"</div>" for k, (e, t, d) in CAT.items())
put("index.html", shell("index.html", "Trang chủ", "Phân tích thiết kế Find The Cat 2.", home))
put("assets/index.js", "const INDEX="+json.dumps([dict(u=p["u"], t=p["t"], d=plain(p["d"]), x=plain(p["body"])) for p in P], ensure_ascii=False)+";\nconst LEVELS="+json.dumps([{k: l[k] for k in ("n", "name", "tot", "size", "con", "edge", "tiny", "est")} for l in L], ensure_ascii=False)+";")
(OUT/".nojekyll").write_text("")
files = list(OUT.rglob("*.html")); txt = {f: f.read_text(encoding="utf-8") for f in files}
bad = sorted({(f.name, h) for f, s in txt.items() for h in re.findall(r'(?:href|src)="([^"#:]+?)(?:#[^"]*)?"', s) if not (f.parent/h).exists()})
anc = sorted({(f.name, h, a) for f, s in txt.items() for h, a in re.findall(r'href="([^"#:]*)#([^"]+)"', s) if f'id="{a}"' not in txt.get(((f.parent/h) if h else f).resolve(), "")})
print(len(files), "trang; link hỏng:", bad, "; neo hỏng:", anc, "; chỗ chưa điền:", sorted({m for s in txt.values() for m in re.findall(r"@[A-Z0-9_]+@", s)}))
