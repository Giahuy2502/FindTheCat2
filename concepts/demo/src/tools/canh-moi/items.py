# scene versions of the three things to find: lying on a surface, with a contact shadow
import sys
from PIL import Image,ImageDraw,ImageFilter,ImageChops
A='D:/FindTheCat2/concepts/demo/assets/';INK=(60,31,17,255)
def trim(im): return im.crop(im.getchannel('A').point(lambda v:255*(v>40)).getbbox())
bowl=trim(Image.open(A+'bowl.png').convert('RGBA'));toy=trim(Image.open(sys.argv[1]+'/toy0.png').convert('RGBA'));key=trim(Image.open(A+'key.png').convert('RGBA'))
# fish: cut the rope that pulled it up, let a slack rope lie behind it
K=4;fish=toy.crop((0,86,192,220)).resize((192*K,134*K),3)
c=Image.new('RGBA',(250*K,165*K));d=ImageDraw.Draw(c)
P=[(84,14),(112,-14),(165,-6),(194,30),(206,82),(200,116),(232,124)]
def bez(p,t):
    while len(p)>1: p=[((1-t)*a[0]+t*b[0],(1-t)*a[1]+t*b[1]) for a,b in zip(p,p[1:])]
    return p[0]
pts=[bez(P,i/160) for i in range(161)]
for r,col in((8.5,INK),(5.6,(250,232,200,255))):
    for x,y in pts: d.ellipse([(x-r)*K,(y+4-r)*K,(x+r)*K,(y+4+r)*K],fill=col)
for i in range(6,160,9):
    x,y=pts[i];d.line([((x-4)*K,(y+1)*K),((x+4)*K,(y+7)*K)],fill=(214,178,128,255),width=2*K)
x,y=pts[-1]
for r,col in((13,INK),(10,(255,196,40,255))): d.ellipse([(x-r)*K,(y+2-r)*K,(x+r)*K,(y+2+r)*K],fill=col)
c.alpha_composite(fish,(0,5*K));fish=trim(c)
# key: laid down and slightly foreshortened
k=key.resize((key.width*4,key.height*4),3).rotate(68,3,True);k=trim(k.resize((k.width,int(k.height*.82)),3))
def scene(im,w,name,sh):
    Z=4;h=round(im.height*w/im.width);p=6;W,H=w+2*p,h+p+12;o=Image.new('RGBA',(W*Z,H*Z));s=Image.new('L',o.size,0);y=p+h
    ImageDraw.Draw(s).ellipse([(p+w*sh[0])*Z,(y-sh[2])*Z,(p+w*sh[1])*Z,(y+4)*Z],fill=125)
    if name=='key': # shadow follows the shape
        s=Image.new('L',o.size,0);s.paste(im.resize((w*Z,h*Z),3).getchannel('A').point(lambda v:v*130//255),(p*Z,(p+3)*Z))
    s=s.filter(ImageFilter.GaussianBlur(1.6*Z));o.paste(Image.new('RGBA',o.size,(38,20,24,255)),(0,0),s);o.putalpha(s);o.alpha_composite(im.resize((w*Z,h*Z),3),(p*Z,p*Z))
    o.save(A+name+'-flat.webp',quality=94);print(name,W,H,'item',w,h)
for n,i in(('bowl',bowl),('toy',fish),('key',k)): j=i.copy();j.thumbnail((220,220));j.save(A+n+'-pop.webp',quality=94)
j=fish.copy();j.thumbnail((200,200));j.save(A+'toy.png')
scene(bowl,48,'bowl',(.02,1.04,9));scene(fish,56,'toy',(.02,1.0,9));scene(k,44,'key',(0,1,6))
w=Image.new('RGB',(900,260),(150,180,120));x=10
for n in('bowl','toy','key'): i=Image.open(A+n+'-flat.webp');i=i.resize((i.width,i.height));w.paste(i,(x,10),i);x+=290
w.save(sys.argv[1]+'/items2.png')
