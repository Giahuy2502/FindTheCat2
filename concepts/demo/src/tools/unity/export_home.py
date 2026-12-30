# Xuat Home sang Unity: 4 nen ngay va dem, quang sang quanh hinh giua, canh hoa, dom dom, bong bong thoai
# python export_home.py <duong dan Assets/_Game>
import sys,os,json,shutil,math
from PIL import Image,ImageDraw,ImageFilter
H=os.path.dirname(os.path.abspath(__file__));A=H+'/../../../assets/';G=sys.argv[1];O=G+'/Art/Home';os.makedirs(O,exist_ok=True)
for i in range(4):
    for k,n in(('','Day'),('n','Night')): shutil.copyfile(f'{A}home-{i}{k}.jpg',f'{O}/Home_{i+1:02}_{n}.jpg')
# quang sang va bong do ve san, dat sau hinh. P la phan du moi phia, trung voi HALO_PADDING trong CanvasHome
P=24
for i in range(6):
    a=Image.open(f'{A}cat{i}.png').convert('RGBA').getchannel('A');s=Image.new('L',(a.width+2*P,a.height+2*P));s.paste(a,(P,P))
    glow=s.filter(ImageFilter.GaussianBlur(2.6)).point(lambda v:min(255,int(v*2.2)));sh=Image.new('L',s.size);sh.paste(s.filter(ImageFilter.GaussianBlur(3)).point(lambda v:int(v*.42)),(0,9))
    c=Image.new('RGBA',s.size,(74,36,15,0));c.putalpha(sh);g=Image.new('RGBA',s.size,(255,248,230,0));g.putalpha(glow);c.alpha_composite(g);c.save(f'{G}/Art/Album/Halo_{i+1}.png')
S=4
def leaf():
    w,h=48*S,36*S;m=Image.new('L',(w,h));d=ImageDraw.Draw(m);p=[]
    for t in range(41): x=t/40;p.append((x*w*.94+w*.03,h*.5-math.sin(math.pi*x)*h*.44*(1.25-x*.5)))
    for t in range(41): x=1-t/40;p.append((x*w*.94+w*.03,h*.5+math.sin(math.pi*x)*h*.4*(.75+x*.5)))
    d.polygon(p,fill=255);k=m.filter(ImageFilter.MinFilter(2*S*3//2*2+1))
    c=Image.new('RGBA',(w,h),(217,104,143,0));c.putalpha(m);f=Image.new('RGBA',(w,h),(255,159,196,0));f.putalpha(k);c.alpha_composite(f);return c.resize((48,36),Image.LANCZOS)
leaf().save(O+'/Air_Leaf.png')
c=Image.new('RGBA',(96,96))
for y in range(96):
    for x in range(96):
        r=math.hypot(x-47.5,y-47.5);g=max(0,1-r/47)**2*.75;t=min(1,max(0,(15-r)/2+.5));q=max(g,t);c.putpixel((x,y),(int(228+25*t),255,int(107+77*t),int(255*q)))
c.save(O+'/Air_Glow.png')
# khung noi: 1 px css = 3 px anh, vien 3 bo goc 16
def rr(w,h,r,fill): m=Image.new('RGBA',(w*S,h*S));ImageDraw.Draw(m).rounded_rectangle((0,0,w*S-1,h*S-1),r*S,fill=fill);return m
w,h=180,132;m=rr(w,h,48,(47,33,27,255));m.alpha_composite(rr(w-18,h-18,39,(255,255,255,255)),(9*S,9*S));m.resize((w,h),Image.LANCZOS).save(G+'/Art/UI/bubble.png')
t=Image.new('RGBA',(66*S,48*S));d=ImageDraw.Draw(t);d.polygon([(0,0),(66*S,0),(33*S,42*S)],fill=(47,33,27,255));d.polygon([(12*S,0),(54*S,0),(33*S,28*S)],fill=(255,255,255,255));t.resize((66,48),Image.LANCZOS).save(G+'/Art/UI/bubble_tail.png')
p=G+'/Art/UI/ui.json';j=json.load(open(p,encoding='utf8'));j['items']=[x for x in j['items'] if not x['name'].startswith('bubble')]
j['items']+=[dict(name='bubble',pad=0,w=60,h=44,border=[60,60,60,60]),dict(name='bubble_tail',pad=0,w=22,h=16,border=[0,0,0,0])]
json.dump(j,open(p,'w',encoding='utf8'),indent=1)
