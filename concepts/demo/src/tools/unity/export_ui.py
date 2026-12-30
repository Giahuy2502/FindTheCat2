# Chup cac manh giao dien trong style.css thanh PNG nen trong, co 3 lan, kem ui.json (kich thuoc va vien 9 o)
import json,os,re,subprocess,sys,tempfile,math
from PIL import Image
H=os.path.dirname(os.path.abspath(__file__));SRC=os.path.join(H,'..','..');OUT=sys.argv[1];K=3;P=8
css=open(f'{SRC}/style.css',encoding='utf8').read().replace('url(FONT)','url()')
js=open(f'{SRC}/game.js',encoding='utf8').read()
icons=dict(re.findall(r"(\w+):'((?:<path|<circle|<rect).*?)'",js));icons.update(dict(re.findall(r"P\.(\w+)='(.*?)';",js)))
C=[]
def c(n,w,h,html,b=None,s='',night=False): C.append((n,w,h,html,b,s,night))
def box(n,w,h,st,b=None,night=False): c(n,w,h,f'<div style="width:100%;height:100%;{st}"></div>',b,'',night)
ink='border:3px solid #2f211b;'
for k,cl in dict(green='',coral='co',gold='go2',purple='pu',blue='bl').items(): c('btn_'+k,120,58,f'<button class="btn {cl}" style="width:120px;height:58px"></button>',(46,0,32,0))
c('btn_grey',120,58,'<button class="btn" disabled style="width:120px;height:58px"></button>',(46,0,32,0))
c('round_teal',50,50,'<button class="rd"></button>');c('round_big',62,62,'<button class="rd" style="width:62px;height:62px"></button>');c('round_off',62,62,'<button class="rd off" style="width:62px;height:62px"></button>');c('round_teal_sq',42,42,'<button class="rd sq"></button>')
c('round_x',46,46,'<button class="rd" style="width:46px;height:46px;background:#ee7360;box-shadow:inset 0 0 0 3px #ffd6cc,0 3px 0 #0003"></button>')
c('disc_coral',80,80,'<button class="disc" style="position:static"></button>');c('disc_purple',80,80,'<button class="disc" id="wand" style="position:static;animation:none"></button>')
for n,col,sz in [('badge_red','#e2332c',25),('badge_teal','#2f9c95',29),('badge_green','#35b93a',29)]: c(n,sz+4,sz,f'<em style="position:static;display:block;width:{sz+4}px;height:{sz}px;border-radius:{sz}px;background:{col}"></em>',(14,0,14,0))
for k,cl in dict(coral='',purple='pu',blue='bl',gold='go2').items(): c('rib_'+k,346,58,f'<div class="rib {cl}" style="width:346px;transform:none"></div>')
for nt in (False,True):
    x='_night' if nt else ''
    c('card'+x,132,132,'<div class="card" style="width:132px;height:132px;padding:0;animation:none;background-position:0 0"></div>',(22,22,22,22),'',nt)
    c('panel'+x,90,62,'<div class="panel" style="position:static;width:90px;height:62px;padding:0"></div>',(31,0,31,0),'',nt)
    c('slot'+x,60,36,'<div class="ob" style="min-width:0;width:60px;padding:0"></div>',(18,0,18,0),'',nt)
    c('cell'+x,60,60,'<div class="grid"><div style="width:60px;height:60px"></div></div>',(16,16,16,16),'display:block',nt)
    c('cell_no'+x,60,60,'<div class="grid"><div class="no" style="width:60px;height:60px"></div></div>',(16,16,16,16),'display:block',nt)
    c('dot_off'+x,20,20,'<div class="gft" style="all:unset"><i style="display:block"></i></div>',None,'',nt)
    box('pill_cream'+x,60,42,f'border-radius:21px;{ink}background:'+('#34345a' if nt else '#fff3d9'),(21,0,21,0))
    box('tag'+x,60,44,f'border-radius:10px;{ink}background:'+('#34345a' if nt else '#fffdf7'),(14,14,14,14))
    box('tab_off'+x,60,44,f'border-radius:14px;{ink}background:'+('#45457a' if nt else '#e6d0a2'),(17,17,17,17))
box('dot_on',20,20,'border-radius:50%;background:#ffc23d;border:2.5px solid #2f211b')
box('tab_on',60,44,f'border-radius:14px;{ink}background:linear-gradient(#ffd766,#f2a62a);box-shadow:inset 0 0 0 2px #fff9',(17,0,17,0))
box('rect10',40,40,'border-radius:10px;background:#fff',(12,12,12,12));box('rect14',44,44,'border-radius:14px;background:#fff',(16,16,16,16));box('rect4',20,20,'border-radius:4px;background:#fff',(6,6,6,6))
box('cal_sel',40,40,'border-radius:10px;background:#4b74e0;box-shadow:0 0 0 2.5px #2f211b',(12,12,12,12))
box('circle',64,64,'border-radius:50%;background:#fff')
c('coach',90,62,'<div id="coach" style="position:static;transform:none;animation:none;width:90px;height:62px;padding:0;max-width:none"></div>',(28,28,28,28))
c('pola',60,60,'<div class="pola" style="transform:none;width:60px;height:60px;padding:0;box-shadow:inset 0 0 0 2px #e6d9c2"></div>',(12,12,12,12))
box('photo',60,60,'background:#fffdf7;border-radius:4px;box-shadow:0 0 0 2px #d9c6a4,0 4px 6px #5a2c1033',(10,10,10,14))
box('photo_cur',60,60,'background:#fffdf7;border-radius:4px;box-shadow:0 0 0 3.5px #ffc23d,0 5px 6px #5a2c1040',(10,10,10,14))
box('clip',9,20,'border-radius:3px;background:#e9a04f;border:2px solid #2f211b')
box('photo_bg',96,96,'background:radial-gradient(#ffe9b5,#f0b777)')
box('clock',60,40,'background:#2b3a86;border:3px solid #2f211b;box-shadow:inset 0 0 0 2px #9fb1ff;border-radius:18px',(20,0,20,0))
box('film',48,8,'background:repeating-linear-gradient(90deg,#fff6e2d0 0 11px,#0000 11px 24px)')
box('bar_frame',60,28,f'{ink}border-radius:14px;background:#fff',(15,0,15,0))
box('bar_fill',40,22,'border-radius:11px;background:#fff',(11,0,11,0))
box('load_fill',112,24,'background:repeating-linear-gradient(-55deg,#ee7360 0 14px,#ffd9cf 14px 28px)')
box('ring',160,160,'border-radius:50%;border:8px solid #6fdc3a;box-shadow:0 0 0 2.5px #1d5c12,inset 0 0 0 2.5px #1d5c12')
box('flash',128,128,'border-radius:50%;background:radial-gradient(circle,#fff,#fff9 40%,#fff0 70%)')
box('glow',256,256,'background:radial-gradient(#ffcf7a70,#0000 62%)')
box('stamp',82,82,'border-radius:50%;border:4px double #d0453a')
box('wheel_rim',306,306,f'border-radius:50%;background:linear-gradient(#ffd766,#e79a22);{ink}box-shadow:inset 0 0 0 3px #fff8')
cs=['#ffc93b','#f0705f','#5cc45f','#4fa8ec']
box('wheel_disc',280,280,f'border-radius:50%;{ink}background:conic-gradient(from -22.5deg,'+','.join(f'{cs[i%4]} {i*45}deg {i*45+45}deg' for i in range(8))+')')
box('wheel_hub',67,67,f'border-radius:50%;background:#fff6e0;{ink}')
c('wheel_ptr',36,40,'<div class="ptr" style="position:static;margin:0"><svg viewBox="0 0 24 24"><path d="M3 4h18L12 22z"/></svg></div>')
c('rope',480,52,'<svg viewBox="0 0 400 60" preserveAspectRatio="none" style="width:480px;height:52px;color:#7a4a26"><path d="M0 4Q200 46 400 4"/></svg>')
box('slash',6,51,'border-radius:3px;background:#fff;box-shadow:0 0 0 2px #2f211b')
for n,p in icons.items():
    if n in('gear','full','fit','snd','mus','moon','plus','minus','x','ok','book','cal','wheel','heart','play'): c('ic_'+n,32,32,f'<svg viewBox="0 0 24 24" style="width:32px;height:32px;color:#fff">{p}</svg>')
W=1000;x=y=rh=0;pos=[]
for n,w,h,*_ in C:
    a,b=w+2*P,h+2*P
    if x+a>W: x=0;y+=rh;rh=0
    pos.append((x,y));x+=a;rh=max(rh,b)
HT=y+rh
body=''.join(f'<div class="{"dark" if q[6] else ""}" style="position:absolute;left:{X+P}px;top:{Y+P}px;width:{q[1]}px;height:{q[2]}px;{q[5]}">{q[3]}</div>' for q,(X,Y) in zip(C,pos))
over='html,body{background:none!important;overflow:visible;height:auto}*{animation:none!important;transition:none!important}.gft i{box-sizing:border-box}'
tmp=tempfile.mkdtemp();open(tmp+'/s.html','w',encoding='utf8').write(f'<!doctype html><meta charset=utf-8><style>{css}{over}</style>{body}')
ch=next(p for p in ['C:/Program Files/Google/Chrome/Application/chrome.exe','C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe'] if os.path.exists(p))
subprocess.run([ch,'--headless=new','--disable-gpu','--hide-scrollbars',f'--user-data-dir={tmp}/u','--default-background-color=00000000',f'--force-device-scale-factor={K}',f'--window-size={W},{HT}',f'--screenshot={tmp}/s.png','file:///'+tmp.replace('\\','/')+'/s.html'],check=True,capture_output=True,timeout=60)
im=Image.open(tmp+'/s.png').convert('RGBA');print('anh',im.size,'can',W*K,HT*K);os.makedirs(OUT,exist_ok=True);meta=[]
for (n,w,h,_,b,*r),(X,Y) in zip(C,pos):
    q=im.crop((X*K,Y*K,(X+w+2*P)*K,(Y+h+2*P)*K))
    if n in('film','load_fill','photo_bg'): q=q.crop((P*K,P*K,(w+P)*K,(h+P)*K));p=0
    else: p=P
    assert q.getbbox(),n
    q.save(f'{OUT}/{n}.png');meta.append(dict(name=n,pad=p,w=w,h=h,border=[(v+p)*K if v else 0 for v in (b or (0,0,0,0))]))
json.dump(dict(items=meta),open(f'{OUT}/ui.json','w'),indent=1);im.save(H+'/xem-ui.png');print(len(meta),'manh')
