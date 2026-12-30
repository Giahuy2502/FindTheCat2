import sys,json,numpy as np,os
sys.path[:0]=['nl','.']
from PIL import Image,ImageFilter,ImageDraw
from tone import *
from gen import plan
from collections import deque
N=['bakery','camp','xmas','beach','books','farm','green'];K=6;T=1.95;P=4
G=ImageFilter.GaussianBlur
def sheet(f):
    a=np.asarray(Image.open(f'sty/{f}.png').convert('RGB').resize((1629,1629),3)).astype(float);r,g,b=a[...,0],a[...,1],a[...,2]
    A=1-np.clip((np.minimum(r,b)-g)/215,0,1)*(np.abs(r-b)<90);A=np.clip((A-.25)/.6,0,1);c=a.copy();e=(A<.97)&(A>0);c[e]=np.minimum(c,np.maximum(c[...,1:2]+25,40))[e]
    S=3;m=(A[::S,::S]>.5);lab=np.zeros(m.shape,int);best={};H,W=m.shape;k=0
    for y0,x0 in zip(*np.nonzero(m)):
        if lab[y0,x0]: continue
        k+=1;q=deque([(y0,x0)]);lab[y0,x0]=k;pts=[]
        while q:
            y,x=q.popleft();pts.append((y,x))
            for yy,xx in((y+1,x),(y-1,x),(y,x+1),(y,x-1)):
                if 0<=yy<H and 0<=xx<W and m[yy,xx] and not lab[yy,xx]: lab[yy,xx]=k;q.append((yy,xx))
        p=np.array(pts);cy,cx=(p.min(0)+p.max(0))/2;j=min(2,int(cy*S//543))*3+min(2,int(cx*S//543))
        if len(p)>best.get(j,(0,))[0]: best[j]=(len(p),k,p.min(0),p.max(0))
    out=[]
    for j in range(9):
        n,k,lo,hi=best[j];M=Image.fromarray(((lab==k)*255).astype('uint8')).filter(ImageFilter.MaxFilter(5)).resize((W*S,H*S),0);al=A*255*(np.asarray(M)[:A.shape[0],:A.shape[1]]>0)
        im=Image.fromarray(np.dstack([c,al]).astype('uint8'),'RGBA');out.append(im.crop((lo[1]*S-3,lo[0]*S-3,hi[1]*S+6,hi[0]*S+6)))
    return out
def disk(x,r,mode):
    n=int(r);f=ImageFilter.MaxFilter if mode else ImageFilter.MinFilter;y=filt(x*255,f(2*n+1)) if n else x*255.;z=filt(x*255,f(2*n+3));return filt(y*(1-(r-n))+z*(r-n),G(1.2))/255
def outer(rgb,al):
    A=al>.5;v=rgb.max(2);ds=[]
    for a,vv in((A,v),(A[::-1],v[::-1]),(A.T,v.T),(A.T[::-1],v.T[::-1])):
        for x in range(0,a.shape[1],5):
            col=np.nonzero(a[:,x])[0]
            if len(col)<30: continue
            q=vv[col[0]:col[0]+45,x];k=np.nonzero(q>125)[0];k=k[k>1]
            if len(k) and k[0]<40: ds.append(k[0])
    return np.median(ds)/K if ds else 2
def norm(im,w,h):
    b=Image.new('RGBA',((w+2*P)*K,(h+2*P)*K));b.paste(im.resize((w*K,h*K),3),(P*K,P*K));q=np.asarray(b).astype(float);al=q[...,3]/255;rgb=q[...,:3]
    den=filt(al*255,G(4))/255;bl=np.dstack([filt(rgb[...,j]*al,G(4))/np.maximum(den,.02) for j in range(3)]);rgb=np.where(al[...,None]>.6,rgb,bl.clip(0,255))
    t0=float(outer(rgb,al));m=inkw(rgb*al[...,None]+255*(1-al[...,None]),int(3.6*K)|1)
    if t0>T:
        a2=disk(al,(t0-T)*K,False);r=(t0-T)*K*.35;big=np.dstack([filt(rgb[...,j],ImageFilter.MaxFilter(2*int(round(r))+1)) for j in range(3)]);ed=np.clip((1-disk(al,(t0+1)*K,False))*1.5,0,1);u=(np.clip(m*1.3,0,1)*(1-ed))[...,None];rgb=rgb*(1-u)+big*u
    else: a2=al
    core=disk(a2,T*K,False);ring=np.clip(a2-core,0,1)
    if t0<T*.92: m=np.maximum(m,disk(m,min((T-t0)*K*.22,2.2),True)*.9)
    a_=np.maximum(ring,m*(a2>.05))[...,None];col=rgb*(1-a_)+INK*a_
    return Image.fromarray(np.dstack([col,a2*255]).clip(0,255).astype('uint8'),'RGBA'),t0
import hashlib
def cut(f):
    if not os.path.exists(f'nl/k/{f}_8.png'): [q.save(f'nl/k/{f}_{j}.png') for j,q in enumerate(sheet(f))]
    return [Image.open(f'nl/k/{f}_{j}.png').convert('RGBA') for j in range(9)]
def cached(im,w,h):
    p='nl/k/'+hashlib.md5(im.tobytes()+f'{w},{h}'.encode()).hexdigest()+'.png'
    if not os.path.exists(p): norm(im,w,h)[0].save(p,compress_level=1)
    return Image.open(p).convert('RGBA')
def run(n):
    s=N.index(n)+3;PL=plan();X=PL.get(n+'x',[]);L=PL[n]+X;FX=json.load(open('nl/fix.json')).get(n,{}) if os.path.exists('nl/fix.json') else {};bg=Image.open(f'sync/bg/{n}.jpg').convert('RGB');show=bg.copy();out={};cells=sum([cut(f'NL_{n}{j}') for j in range(3)],[])
    for j in range(-(-len(X)//9)): cells+=cut(f'NL_{n}x{j}')
    keep=[]
    for o_,c in enumerate(L):
        c={**c,**FX.get(str(o_),{})}
        if c.get('skip'): continue
        i=len(keep);keep.append(o_);im=Image.open(c['png']).convert('RGBA') if c.get('png') else cells[o_]
        if c.get('flip'): im=im.transpose(0)
        po=c['pose'];w=round(c['w']);h=round(w*im.height/im.width);rim=po in('peek','crouch') and c['rl'];pf=c.get('pf',.36 if po=="peek" else .9)
        y=c['y'];t=round(y-pf*h if rim else y if po=='hang' else y-h*.5 if po.startswith('drape') else y-h);l=round(c['cx']-w/2)
        e=cached(im,w,h);e.save(f'nl/e/{s}-{i}.webp',quality=94);nw,nh=w+2*P,h+2*P;x0,y0=l-P,t-P
        Z=4;M=Image.new('L',(nw*Z,nh*Z),0);D=ImageDraw.Draw(M);Tz=lambda p:((p[0]-x0)*Z,(p[1]-y0)*Z)
        if c['rl']: r=c['rl'];D.polygon([Tz(p) for p in [(-300,r[0][1])]+list(r)+[(1500,r[-1][1]),(1500,1600),(-300,1600)]],fill=255)
        for p in c.get('hide',[]): D.polygon([Tz(v) for v in p],fill=255)
        F=np.asarray(M.resize((nw,nh),3)).astype(float)/255
        if rim and not c.get('nopaw'):
            yy,xx=np.mgrid[:nh,:nw];cx,cy=P+w*c.get('px',.5),P+pf*h;rx,ry=w*c.get('rx',.27),c.get('ry',5);F=F*np.clip((((xx-cx)/rx)**2+((yy-cy)/ry)**2-1)*4,0,1)
        for p in c.get('front',[]):
            M2=Image.new('L',(nw*Z,nh*Z),0);ImageDraw.Draw(M2).polygon([Tz(v) for v in p],fill=255);F=F*(1-np.asarray(M2.resize((nw,nh),3))/255.)
        sm=np.asarray(e.resize((nw,nh),3)).astype(float).copy();ee=sm[...,3]/255;hid=F*(ee>.5);near=np.clip(filt(filt(hid*255,G(1)),ImageFilter.MaxFilter(3))/255*1.5-.25,0,1)*(ee>.4)
        sm[...,:3]=sm[...,:3]*(1-near[...,None]*.85)+INK*near[...,None]*.85;sm[...,3]*=1-F
        X0,Y0=max(0,-x0),max(0,-y0);X1,Y1=min(nw,1254-x0),min(nh,1254-y0);o=Image.fromarray(sm[Y0:Y1,X0:X1].clip(0,255).astype('uint8'),'RGBA');o.save(f'nl/c/{s}-{i}.webp',lossless=True)
        a=np.asarray(o)[...,3]>90;vy,vx=np.nonzero(a);cat=[int(vx.mean())+x0+X0,int(vy.mean())+y0+Y0,max(24,int((a.sum()/3.14)**.5*1.05)),x0+X0,y0+Y0,X1-X0,Y1-Y0,x0,y0,nw,nh];out[i]=cat;show.paste(o,(cat[3],cat[4]),o)
    json.dump(out,open(f'nl/r{s}.json','w'));json.dump(keep,open(f'nl/keep{s}.json','w'));show.save(f'nl/full{s}.png')
    ov=[(a,b) for a in out for b in out if a<b and np.hypot(out[a][0]-out[b][0],out[a][1]-out[b][1])<(out[a][2]+out[b][2])]
    print(n,'overlap',ov,'thin',[i for i in out if out[i][2]<=24])
    q=ImageDraw;o=Image.new('RGB',(5*376,-(-len(out)//5)*190),(227,233,229))
    for k,(i,c) in enumerate(out.items()):
        X,Y=c[7]+c[9]//2,c[8]+c[10]//2;Q=max(56,int(max(c[9],c[10])*.62));v=186/2/Q;x,y=k%5*376,k//5*190
        o.paste(show.crop((X-Q,Y-Q,X+Q,Y+Q)).resize((186,186),3),(x,y));e=Image.open(f'nl/e/{s}-{i}.webp').convert('RGBA').resize((round(c[9]*v),round(c[10]*v)),3);o.paste(e,(x+188+round((c[7]-X+Q)*v),y+round((c[8]-Y+Q)*v)),e);ImageDraw.Draw(o).text((x+3,y+2),str(i),fill='red',stroke_width=2,stroke_fill='white')
    o.save(f'nl/cs{s}.jpg',quality=90)
if __name__=='__main__':
    for n in sys.argv[1:]: run(n)
