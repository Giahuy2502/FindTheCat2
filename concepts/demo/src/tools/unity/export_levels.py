# Doi tranh va toa do cua demo sang thu muc Unity. Goc toa do o giua canh, truc y di len, 100 px = 1 don vi
import json,os,sys
from PIL import Image,ImageChops
H=os.path.dirname(os.path.abspath(__file__));D=os.path.join(H,'..','..','..');G=sys.argv[1];A=D+'/assets/'
t=open(D+'/src/data.js',encoding='utf8').read();SC=json.loads(t[t.index('['):t.rindex(']')+1])
M=lambda k:{1:3,2:2}.get(k,k+1) # canh cua demo -> so thu muc: level n dung thu muc n
def rs(im,size):
    im=im.convert('RGBa').resize(size,Image.LANCZOS);return im.convert('RGBA')
def hidden(e,c):
    # con bi che bang mat na: khung van bang nguyen con nhung hinh trong canh thieu mot phan
    d=ImageChops.subtract(e.convert('RGBA').getchannel('A').resize(c.size,Image.LANCZOS),c.getchannel('A'))
    return sum(d.histogram()[129:])/(c.width*c.height)>.01
u=lambda v:round((v-627)/100,4);v_=lambda v:round((627-v)/100,4)
for k,s in enumerate(SC):
    L=f'{G}/Levels/Level{M(k)}';T=L+'/Textures';os.makedirs(T,exist_ok=True);os.makedirs(G+'/Art/Thumbs',exist_ok=True)
    bg=Image.open(f'{A}bg{k}.jpg').convert('RGB');bg.save(T+'/Background.png');bg.resize((256,256),Image.LANCZOS).save(f'{G}/Art/Thumbs/Map_{M(k):02}.png');items=[]
    for i,c in enumerate(s['cats']):
        e=Image.open(f'{A}e/{k}-{i}.webp');n=f'Item_{i:02}';m=Image.open(f'{A}c/{k}-{i}.webp').convert('RGBA');box=c[3:7]!=c[7:11];cut=box or hidden(e,m)
        rs(e,(c[9]*3,c[10]*3)).save(f'{T}/{n}{"_Pop" if cut else ""}.png')
        if cut:
            # hinh trong canh: lay nguyen con net roi che theo mat na. Khung khac nhau thi dung thang hinh da cat
            size=(c[5]*3,c[6]*3)
            if box: r=rs(m,size)
            else: r=rs(e.convert('RGBA'),size);r.putalpha(ImageChops.darker(r.getchannel('A'),rs(m,size).getchannel('A')))
            r.save(f'{T}/{n}.png')
        q=max(e.size);th=Image.new('RGBA',(q,q));th.paste(e,((q-e.width)//2,(q-e.height)//2));os.makedirs(f'{G}/Art/ItemThumbs/Map_{M(k):02}',exist_ok=True)
        rs(th,(112,112)).save(f'{G}/Art/ItemThumbs/Map_{M(k):02}/Item_{M(k):02}_{i:02}.png')
        bx=c[3:7] if cut else c[7:11];x,y=bx[0]+bx[2]/2,bx[1]+bx[3]/2;ex,ey=c[7]+c[9]/2,c[8]+c[10]/2
        items.append(dict(x=u(x),y=v_(y),touchX=round((c[0]-x)/100,4),touchY=round((y-c[1])/100,4),radius=c[2]/100,isCut=cut,popX=round((ex-x)/100,4),popY=round((y-ey)/100,4)))
    json.dump(dict(mapId=M(k),mapName=s['name'],items=items,spots=[dict(x=u(a),y=v_(b)) for a,b in s['spots']]),open(L+'/level_import.json','w',encoding='utf8'),indent=1)
X=G+'/Art/Items';os.makedirs(X,exist_ok=True)
for a,b in [('bowl','SideA'),('toy','SideB'),('key','Key')]:
    Image.open(f'{A}{a}-flat.webp').convert('RGBA').save(f'{X}/{b}.png');Image.open(f'{A}{a}-pop.webp').convert('RGBA').save(f'{X}/{b}_Pop.png')
I=G+'/Art/Icons';os.makedirs(I,exist_ok=True)
for a,b in dict(gift='Gift',hint='Hint',wand='Wand',bowl='SideA',toy='SideB',key='Key').items(): Image.open(f'{A}{a}.png').convert('RGBA').save(f'{I}/Icon_{b}.png')
for a in ['ic-cup','ic-daily','ic-wheel','p-clip']: Image.open(f'{A}{a}.png').convert('RGBA').save(f'{I}/Icon_{a.split("-")[1].title()}.png')
Image.open(A+'p-face.png').convert('RGBA').save(I+'/Icon_Main.png')
F=G+'/Art/Fx';os.makedirs(F,exist_ok=True)
for a in 'balloon bubble butterfly crown face fish heart star thumb'.split(): Image.open(f'{A}p-{a}.png').convert('RGBA').save(f'{F}/Fx_{a.title()}.png')
import colorsys,math
def hue(src,deg,name):
    # dung ma tran hue-rotate cua CSS de dung mau demo
    a=math.radians(deg);c,s=math.cos(a),math.sin(a);M=[.213+c*.787-s*.213,.715-c*.715-s*.715,.072-c*.072+s*.928,0,.213-c*.213+s*.143,.715+c*.285+s*.140,.072-c*.072-s*.283,0,.213-c*.213-s*.787,.715-c*.715+s*.715,.072+c*.928+s*.072,0]
    im=Image.open(f'{A}p-{src}.png').convert('RGBA');r=im.convert('RGB').convert('RGB',M);r.putalpha(im.getchannel('A'));r.save(f'{F}/Fx_{name}.png')
for s,d in [('balloon',150),('balloon',300),('butterfly',60),('butterfly',-90),('bubble',70),('bubble',160),('star',150),('star',280)]: hue(s,d,f'{s.title()}_{d%360}')
B=G+'/Art/Album';os.makedirs(B,exist_ok=True)
for i in range(6): Image.open(f'{A}cat{i}.png').convert('RGBA').save(f'{B}/Album_{i+1}.png')
Image.open(A+'home.jpg').convert('RGB').save(G+'/Art/HomeBackground.png')
os.makedirs(G+'/Fonts',exist_ok=True);open(G+'/Fonts/LilitaOne-Regular.ttf','wb').write(open(A+'LilitaOne-Regular.ttf','rb').read())
print('xong',sum(len(s['cats']) for s in SC),'vat')
