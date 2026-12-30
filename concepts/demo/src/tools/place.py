# one drawing per cat: the same sprite is put into the scene (behind its cover) and pops out on tap
import json,numpy as np
from PIL import Image,ImageDraw,ImageFilter
D='D:/FindTheCat2/concepts/demo/';bg=Image.open(D+'assets/bg0.jpg').convert('RGB');B=np.asarray(bg).astype(float)
a=np.asarray(Image.open('sty/FPb.png').convert('RGB').resize((1630,1630),Image.LANCZOS)).astype(float);r,g,b=a[...,0],a[...,1],a[...,2]
A=1-np.clip((np.minimum(r,b)-g)/215,0,1)*(np.abs(r-b)<90);A=np.clip((A-.25)/.6,0,1)
def cut(x0,y0,x1,y1):
    s=np.s_[2*y0:2*y1,2*x0:2*x1];al=A[s];c=a[s].copy();e=(al<.97)&(al>0);cap=np.maximum(c[...,1:2]+25,40);c[e]=np.minimum(c,cap)[e]
    return Image.fromarray(np.dstack([c,al*255]).astype('uint8'),'RGBA')
def poly(p,down=True):
    m=Image.new('L',(1254*4,1254*4),0);q=p+([(p[-1][0],1253),(p[0][0],1253)] if down else []);ImageDraw.Draw(m).polygon([(x*4,y*4) for x,y in q],fill=255);return np.asarray(m.resize((1254,1254),Image.LANCZOS))/255.
def circ(l):
    m=Image.new('L',(1254*4,1254*4),0);d=ImageDraw.Draw(m);[d.ellipse([(x-q)*4,(y-q)*4,(x+q)*4,(y+q)*4],fill=255) for x,y,q in l];return np.asarray(m.resize((1254,1254),Image.LANCZOS))/255.
def soft(m,d=3,bl=.7): return np.asarray(Image.fromarray((m*255).astype('uint8')).filter(ImageFilter.MaxFilter(d)).filter(ImageFilter.GaussianBlur(bl)))/255.
yy,xx=np.mgrid[:1254,:1254];R,G,Bl=B[...,0],B[...,1],B[...,2]
leaf=soft((G>118)&(G>R*1.15)&(yy>504)&(yy<530)&(xx>105)&(xx<185),3);leaf=np.maximum(leaf*0,circ([(121,524,11),(136,526,12),(152,525,11),(168,523,12)]));leaf=np.maximum(leaf,(yy>522)*1.)
pink=soft((R>190)&(R>G*1.25)&((xx-139)**2+(yy-1064)**2<27**2),5)
# id: sheet box (815 units), scale, centre x, top y, cover, paws (sheet)
S={2:((80,25,205,205),.44,146,461,leaf,(135,124,30,19)),
6:((350,15,465,285),.46,832,270,None,None),
7:((620,30,740,290),.455,934,301,poly([(903,334),(912,342),(922,346),(935,348),(948,346),(958,342),(968,334)]),(677,133,33,22)),
10:((78,295,200,490),.47,480,542,np.maximum(circ([(456,590,17),(490,598,19),(466,604,17)]),poly([(420,603),(465,607),(520,600)])),(138,395,30,21)),
13:((345,295,468,500),.315,745,546,None,None),
14:((618,295,740,490),.48,790,616,poly([(720,656),(822,672),(850,658)]),(676,394,30,20)),
17:((78,535,190,800),.44,1080,790,poly([(1048,808),(1055,824),(1066,832),(1080,835),(1094,832),(1103,823),(1109,808)]),(135,628,32,22)),
21:((286,592,508,745),.43,121,999,pink,None),19:((556,610,775,730),.42,777,943,None,None),9:None,12:None}
d=open('old_data2.js',encoding='utf8').read();p,q=d.index('['),d.rindex(']')+1;SC=json.loads(d[p:q]);C=SC[0]['cats'];show=bg.copy()
for i,s in S.items():
    if s:
        im=cut(*s[0]);bx=im.getbbox();im=im.crop(bx);z=s[1]/2;w,h=im.width*z,im.height*z;l,t=s[2]-w/2,s[3];ox,oy=l-(2*s[0][0]+bx[0])*z,t-(2*s[0][1]+bx[1])*z;front,pw=s[4],s[5]
    else:
        im=Image.open(f'old_e2/0-{i}.webp').convert('RGBA');l,t,w,h=C[i][7:11];front=pw=None
        if i==12:
            k=np.asarray(im).astype(float);k[...,:3]*=np.array([.80,.80,.84]);im=Image.fromarray(k.clip(0,255).astype('uint8'),'RGBA')
    l,t,w,h=round(l),round(t),round(w),round(h);sm=im.resize((w,h),Image.LANCZOS);L=Image.new('RGBA',bg.size,(0,0,0,0));L.paste(sm,(l,t));n=np.asarray(L).astype(float);al=n[...,3]/255
    if front is not None:
        f=front.copy()
        if pw: 
            cx,cy=ox+pw[0]*2*z,oy+pw[1]*2*z;f*=np.clip((((xx-cx)/(pw[2]*2*z))**2+((yy-cy)/(pw[3]*2*z))**2-1)*4,0,1)
        full=al.copy();al=al*(1-f);hid=((full>.5)&(al<.5))*1.
        near=np.asarray(Image.fromarray((hid*255).astype('uint8')).filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.GaussianBlur(.6)))/255.
        k=(near*(al>.3)*.95)[...,None];n[...,:3]=n[...,:3]*(1-k)+np.array([52,26,16])*k
    vis=al>.35;ys,xs=np.nonzero(al>.02);x0,y0,x1,y1=xs.min()-1,ys.min()-1,xs.max()+2,ys.max()+2
    out=Image.fromarray(np.dstack([n[...,:3],al*255]).astype('uint8')[y0:y1,x0:x1],'RGBA');out.save(f'new/c0-{i}.webp',lossless=True);im.save(f'new/e0-{i}.webp',quality=93)
    vy,vx=np.nonzero(vis);cx,cy=int(vx.mean()),int(vy.mean());rr=max(24,int((vis.sum()/3.14)**.5*1.05))
    C[i]=[cx,cy,rr,int(x0),int(y0),int(x1-x0),int(y1-y0),l,t,w,h];show.paste(out,(int(x0),int(y0)),out)
open('new/data.js','w',encoding='utf8').write(d[:p]+json.dumps(SC,separators=(',',':'))+d[q:])
o=Image.new('RGB',(6*250,4*252),(227,233,229))
for k,i in enumerate(S):
    c=C[i];Q=int(max(c[9],c[10],70)*.6)+6;X,Y=c[7]+c[9]//2,c[8]+c[10]//2;v=248/(2*Q);x,y=k%6*250,k//6*504
    o.paste(show.crop((X-Q,Y-Q,X+Q,Y+Q)).resize((248,248),3),(x,y));e=Image.open(f'new/e0-{i}.webp');e=e.resize((round(c[9]*v),round(c[10]*v)),Image.LANCZOS);o.paste(e,(x+round((c[7]-X+Q)*v),y+252+round((c[8]-Y+Q)*v)),e);ImageDraw.Draw(o).text((x+4,y+3),str(i),fill='red')
o.save('play4/new.jpg',quality=92);show.save('play4/show.png')
