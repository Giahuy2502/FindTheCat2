import sys,json,numpy as np
from PIL import Image,ImageFilter
from tone import *
from PIL import ImageDraw
HP={16:[[(95,794),(108,800),(121,806),(133,808),(133,860),(80,860)],[(157,808),(175,804),(175,860),(157,860)]],20:[[(340,765),(359,771),(379,777),(399,780),(419,780),(439,776),(459,768),(475,755),(475,860),(340,860)]],22:[[(869.5,700),(884,700),(881.5,870),(868,870)]]}
s=int(sys.argv[1]);K=6;T=1.95
d=open('sync/data.js',encoding='utf8').read();C=json.loads(d[d.index('['):d.rindex(']')+1])[s]['cats'];g=json.load(open(f'sync/bg/bg{s}.json'));out={};rep=[]
def disk(x,r,mode):   # fractional radius grow (max) or shrink (min) of a mask 0..1
    n=int(r);f=ImageFilter.MaxFilter if mode else ImageFilter.MinFilter;y=filt(x*255,f(2*n+1)) if n else x*255.;z=filt(x*255,f(2*n+3))
    y=y*(1-(r-n))+z*(r-n);return filt(y,ImageFilter.GaussianBlur(1.2))/255
def outer(rgb,al):    # thickness of the outside line in scene px
    A=al>.5;h=A.shape[0];v=rgb.max(2);ds=[]
    for a,vv in((A,v),(A[::-1],v[::-1]),(A.T,v.T),(A.T[::-1],v.T[::-1])):
        for x in range(0,a.shape[1],5):
            col=np.nonzero(a[:,x])[0]
            if len(col)<30: continue
            q=vv[col[0]:col[0]+45,x];k=np.nonzero(q>125)[0];k=k[k>1]
            if len(k) and k[0]<40: ds.append(k[0])
    return np.median(ds)/K if ds else 2
for i,c in enumerate(C):
    x0,y0,w0,h0,l,t,w,h=c[3:11];P=4;im=Image.open(f'sync/e/{s}-{i}.webp').convert('RGBA').resize((w*K,h*K),3)
    b=Image.new('RGBA',((w+2*P)*K,(h+2*P)*K));b.paste(im,(P*K,P*K));q=np.asarray(b).astype(float);al=q[...,3]/255;rgb=q[...,:3]
    # bleed colours outside the shape
    pre=[filt(rgb[...,j]*al,ImageFilter.GaussianBlur(4)) for j in range(3)];den=filt(al*255,ImageFilter.GaussianBlur(4))/255
    bl=np.dstack([p/np.maximum(den,.02) for p in pre]);rgb=np.where(al[...,None]>.6,rgb,bl.clip(0,255))
    t0=float(outer(rgb,al));m=inkw(rgb*al[...,None]+255*(1-al[...,None]),int(3.6*K)|1)
    if t0>T:                                  # too heavy: shave the outside and thin the inner lines
        a2=disk(al,(t0-T)*K,False);r=(t0-T)*K*.35;big=np.dstack([filt(rgb[...,j],ImageFilter.MaxFilter(2*int(round(r))+1)) for j in range(3)]);ed=np.clip((1-disk(al,(t0+1)*K,False))*1.5,0,1)
        u=(np.clip(m*1.3,0,1)*(1-ed))[...,None];rgb=rgb*(1-u)+big*u
    else: a2=al
    # outside line redrawn to one exact width
    core=disk(a2,T*K,False);ring=np.clip(a2-core,0,1)
    if t0<T*.92: m=np.maximum(m,.0)+0;gm=disk(m,min((T-t0)*K*.22,2.2),True);m=np.maximum(m,gm*.9)
    v=rgb.max(2,keepdims=True);cc=INK*(.85+.35*np.clip(v/90,0,1)*0);col=curve(rgb,g)
    a_=np.maximum(ring,m*(a2>.05))[...,None];col=col*(1-a_)+INK*a_
    e=Image.fromarray(np.dstack([col,a2*255]).clip(0,255).astype('uint8'),'RGBA')
    nw,nh=w+2*P,h+2*P;e.save(f'sync/e2/{s}-{i}.webp',quality=94)
    # the scene copy is this same drawing behind its old cover
    old=Image.new('L',(nw,nh));cp=Image.open(f'sync/c/{s}-{i}.webp').convert('RGBA').resize((w0,h0));old.paste(cp.split()[3],(x0-l+P,y0-t+P));ea=b.resize((nw,nh),3).split()[3]
    o,ee=np.asarray(old).astype(float)/255,np.asarray(ea).astype(float)/255;hid=((ee>.5)&(o<ee*.5)).astype(float)
    vis=np.clip(o/np.maximum(ee,.05),0,1);nb=filt(np.minimum(o,ee)*255,ImageFilter.GaussianBlur(1.3))/np.maximum(filt(ee*255,ImageFilter.GaussianBlur(1.3)),3);V=np.where(ee>.6,vis,np.clip(nb*1.6-.3,0,1))
    if s==2 and i not in(12,17,21):
        M=Image.new('L',(nw*8,nh*8),0)
        for p in HP.get(i,[]): ImageDraw.Draw(M).polygon([((a-l+P)*8,(b_-t+P)*8) for a,b_ in p],fill=255)
        V=1-np.asarray(M.resize((nw,nh),3)).astype(float)/255;hid=(1-V)*(ee>.5)
    sm=np.asarray(e.resize((nw,nh),3)).astype(float).copy();near=np.clip(filt(filt(hid*255,ImageFilter.GaussianBlur(1)),ImageFilter.MaxFilter(3))/255*1.5-.25,0,1)*(ee>.4)
    sm[...,:3]=sm[...,:3]*(1-near[...,None]*.85)+INK*near[...,None]*.85;sm[...,3]*=V
    # mismatch of the old patch against the drawing (only scene 2 patches were painted apart)
    r0=np.asarray(b.resize((nw,nh),3)).astype(float)[...,:3];cc0=np.zeros((nh,nw,3));tmp=Image.new('RGB',(nw,nh));tmp.paste(cp.convert('RGB'),(x0-l+P,y0-t+P));dd=np.abs(np.asarray(tmp).astype(float)-r0).mean(2)[(o>.9)&(ee>.9)]
    x,y=l-P,t-P;X0,Y0=max(0,-x),max(0,-y);X1,Y1=min(nw,1254-x),min(nh,1254-y);Image.fromarray(sm[Y0:Y1,X0:X1].clip(0,255).astype('uint8'),'RGBA').save(f'sync/c2/{s}-{i}.webp',lossless=True)
    extra=((o>.5)&(ee<.2)).sum()/max(1,(o>.5).sum())
    out[i]=c[:3]+[x+X0,y+Y0,X1-X0,Y1-Y0,x,y,nw,nh];rep.append((i,round(t0,2),round(float(outer(col,a2)),2),round(float(dd.mean())) if len(dd) else -1,round(float(extra),2)))
json.dump(out,open(f'sync/r{s}.json','w'));print(s,rep)
