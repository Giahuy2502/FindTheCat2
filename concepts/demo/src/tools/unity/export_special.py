# Xuat meo meme (MEME trong game.js) sang tung LevelX: hinh trong canh co vien nau, hinh lon co vien trang, anh nho cho album
import sys,json,subprocess,os,re
import numpy as np
from PIL import Image,ImageFilter
H=os.path.dirname(os.path.abspath(__file__));D=H+'/../../../';G=sys.argv[1]
s=open(D+'src/game.js',encoding='utf8').read();M=json.loads(subprocess.run(['node','-e',s[s.index('const MEME=['):s.index('}];',s.index('const MEME=['))+3]+'console.log(JSON.stringify(MEME))'],capture_output=True,text=True).stdout)
def disc(im,r):                                             # noi rong alpha them r px, vien min
    a=im.getchannel('A').point(lambda v:255*(v>110));k=2*int(r)+1;b=a.resize((a.width*2,a.height*2)).filter(ImageFilter.GaussianBlur(r*.9));return b.point(lambda v:min(255,int(v*9))).filter(ImageFilter.GaussianBlur(1)).resize(a.size,Image.LANCZOS)
def pad(im,p): c=Image.new('RGBA',(im.width+2*p,im.height+2*p));c.paste(im,(p,p));return c
def rs(im,z): return im.convert('RGBa').resize((round(im.width*z),round(im.height*z)),Image.LANCZOS).convert('RGBA')
def outline(im,r,col):
    o=Image.new('RGBA',im.size,col+(0,));o.putalpha(disc(im,r));o.alpha_composite(im);return o
out=[]
for n,m in enumerate(M,1):
    im=Image.open(f"{D}assets/meme/{m['f']}.webp").convert('RGBA');l,t,w,h=m['box'];L=f'{G}/Levels/Level{n}'
    outline(pad(rs(im,w*3/im.width),8),4,(60,31,17)).save(L+'/Textures/Special.png')
    b=outline(pad(rs(im,620/max(im.size)),26),9,(255,255,255));sh=Image.new('RGBA',b.size,(0,0,0,0));sh.putalpha(b.getchannel('A').filter(ImageFilter.GaussianBlur(7)).point(lambda v:int(v*.42)));c=Image.new('RGBA',b.size);c.alpha_composite(sh.transform(b.size,Image.AFFINE,(1,0,0,0,1,-9)));c.alpha_composite(b);c.save(L+'/Textures/Special_Pop.png')
    q=max(im.size);th=Image.new('RGBA',(q,q));th.paste(im,((q-im.width)//2,(q-im.height)//2));os.makedirs(G+'/Art/SpecialThumbs',exist_ok=True);rs(th,256/q).save(f'{G}/Art/SpecialThumbs/Special_{n:02}.png')
    j=json.load(open(L+'/level_import.json',encoding='utf8'));j['special']=dict(x=round((l+w/2-627)/100,4),y=round((627-t-h/2)/100,4),radius=round(max(w,h)/200,3));json.dump(j,open(L+'/level_import.json','w',encoding='utf8'),indent=1)
    out.append(dict(mapId=n,name=m['name'],topText=m['top'],bottomText=m['bot'],hideIds=m['rep']))
json.dump(dict(items=out),open(G+'/../../Temp/special.json','w'));print(len(out),[o['hideIds'] for o in out])
