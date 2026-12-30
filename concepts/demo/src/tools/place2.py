# same drawing in the scene (behind its cover) and in the pop. Coordinates are read on the 326 px panels of grid.py
import json,sys,numpy as np
from PIL import Image,ImageDraw,ImageFilter
from functools import lru_cache
@lru_cache(None)
def sheet(k):
    a=np.asarray(Image.open(f'sty/FQ{k}.png').convert('RGB').resize((1629,1629),3)).astype(float);r,g,b=a[...,0],a[...,1],a[...,2]
    A=1-np.clip((np.minimum(r,b)-g)/215,0,1)*(np.abs(r-b)<90);A=np.clip((A-.25)/.6,0,1);c=a.copy();e=(A<.97)&(A>0);c[e]=np.minimum(c,np.maximum(c[...,1:2]+25,40))[e]
    return Image.fromarray(np.dstack([c,A*255]).astype('uint8'),'RGBA')
def cell(n):
    j=int(n[1:]);x,y=j%3*543,j//3*543;im=sheet(n[0]).crop((x+4,y+4,x+539,y+539));A=np.asarray(im)[...,3]>90
    ys,xs=np.nonzero(A);return im.crop((xs.min()-1,ys.min()-1,xs.max()+2,ys.max()+2))
SPEC={}
exec(open('spec.py',encoding='utf8').read())
d=open('old_data2.js',encoding='utf8').read();O=json.loads(d[d.index('['):d.rindex(']')+1])
def run(s):
    bg=Image.open(f'D:/FindTheCat2/concepts/demo/assets/bg{s}.jpg').convert('RGB');res={};show=bg.copy()
    for (ss,i),q in SPEC.items():
        if ss!=s: continue
        R=80 if s==2 else 62;f=326/2/R;c=O[s]['cats'][i];ox,oy=c[0]-R,c[1]-R
        if q.get('src'): im=cell(q['src']);W=q['w'];H=W*im.height/im.width
        else:
            im=Image.open(f'old_e2/{s}-{i}.webp').convert('RGBA');W,H=c[9]*f,c[10]*f
            if 'w' in q: H*=q['w']/W;W=q['w']
        l=q['cx']-W/2 if 'cx' in q else (c[7]-ox)*f
        t=q['rim']-q['pf']*H if 'rim' in q else q['bot']-H if 'bot' in q else q['top'] if 'top' in q else (c[8]-oy)*f
        l0,t0,w,h=round(ox+l/f),round(oy+t/f),round(W/f),round(H/f)
        sm=im.resize((w,h),3);S=200;L=Image.new('RGBA',(S*2,S*2));gx,gy=c[0]-S,c[1]-S;L.paste(sm,(l0-gx,t0-gy));n=np.asarray(L).astype(float);al=n[...,3]/255;full=al.copy()
        Z=4;m=Image.new('L',(S*2*Z,S*2*Z),0);D=ImageDraw.Draw(m);T=lambda p:((p[0]/f+ox-gx)*Z,(p[1]/f+oy-gy)*Z)
        if 'win' in q: m.paste(255,(0,0,S*2*Z,S*2*Z));D.polygon([T(p) for p in q['win']],fill=0)
        if 'winc' in q: 
            x,y,r=q['winc'];m.paste(255,(0,0,S*2*Z,S*2*Z));D.ellipse([T((x-r,y-r)),T((x+r,y+r))],fill=0)
        for p in q.get('hide',[]): D.polygon([T(v) for v in p],fill=255)
        for x,y,r in q.get('circ',[]): D.ellipse([T((x-r,y-r)),T((x+r,y+r))],fill=255)
        for a,b,wd in q.get('line',[]): D.line([T(a),T(b)],fill=255,width=round(wd/f*Z))
        if 'rl' in q: r=q['rl'];D.polygon([T(v) for v in [(-150,r[0][1])]+r+[(476,r[-1][1]),(476,800),(-150,800)]],fill=255)
        F=np.asarray(m.resize((S*2,S*2),3))/255.
        if 'rim' in q and not q.get('nopaw'):
            yy,xx=np.mgrid[:S*2,:S*2];cx,cy=l0-gx+w*q.get('px',.5),t0-gy+q['pf']*h;rx,ry=w*q.get('rx',.3),h*q.get('ry',.062)
            F=F*np.clip((((xx-cx)/rx)**2+((yy-cy)/ry)**2-1)*4,0,1)
        al=al*(1-F);hid=((full>.5)&(al<.5))*255.
        near=np.asarray(Image.fromarray(hid.astype('uint8')).filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.GaussianBlur(.6)))/255.;k=(near*(al>.3)*.95)[...,None];n[...,:3]=n[...,:3]*(1-k)+np.array([52,26,16])*k
        n[...,3]=0;al[:max(0,-gy)]=0;al[max(0,1254-gy):]=0
        ys,xs=np.nonzero(al>.02);x0,y0,x1,y1=xs.min()-1,ys.min()-1,xs.max()+2,ys.max()+2
        y1=min(y1,1254-gy);out=Image.fromarray(np.dstack([n[...,:3],al*255]).clip(0,255).astype('uint8')[y0:y1,x0:x1],'RGBA')
        out.save(f'new2/c{s}-{i}.webp',lossless=True);im.save(f'new2/e{s}-{i}.webp',quality=93)
        vy,vx=np.nonzero(al>.35);res[f'{s}-{i}']=[int(vx.mean())+gx,int(vy.mean())+gy,max(24,int(((al>.35).sum()/3.14)**.5*1.05)),int(x0+gx),int(y0+gy),int(x1-x0),int(y1-y0),l0,t0,w,h]
        show.paste(out,(int(x0+gx),int(y0+gy)),out)
    json.dump(res,open(f'new2/r{s}.json','w'));show.save(f'play4/show{s}.png')
    ks=list(res);o=Image.new('RGB',(8*245,-(-len(ks)//8)*492),(227,233,229))
    for k,key in enumerate(ks):
        c=res[key];Q=int(max(c[9],c[10],62)*.56)+5;X,Y=c[7]+c[9]//2,c[8]+c[10]//2;v=242/2/Q;x,y=k%8*245,k//8*492
        o.paste(show.crop((X-Q,Y-Q,X+Q,Y+Q)).resize((242,242),3),(x,y));e=Image.open(f'new2/e{key}.webp').convert('RGBA');e=e.resize((round(c[9]*v),round(c[10]*v)),3);o.paste(e,(x+round((c[7]-X+Q)*v),y+246+round((c[8]-Y+Q)*v)),e);ImageDraw.Draw(o).text((x+4,y+3),key,fill='red')
    o.save(f'play4/n{s}.jpg',quality=90)
run(int(sys.argv[1]))
