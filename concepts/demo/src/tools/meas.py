import numpy as np,sys,json,glob
from PIL import Image,ImageDraw
def runs(m):
    # run length of every dark pixel along x
    h,w=m.shape;L=np.zeros((h,w),int);c=np.zeros(h,int)
    for x in range(w): c=np.where(m[:,x],c+1,0);L[:,x]=c
    for x in range(w-2,-1,-1): L[:,x]=np.where(m[:,x]&m[:,x+1],L[:,x+1],L[:,x])
    return L
def line(a,sel=None):
    l=a@[.299,.587,.114];m=l<95
    r=np.minimum(runs(m),runs(m.T).T);k=m&(r<=12)
    if sel is not None:k&=sel
    core=k&(l<65);q=a[core] if core.any() else a[k]
    # thickness = ink area / skeleton-like length : use mean of min-run weighted by 1/run
    rr=r[k];return round(float(len(rr)/np.sum(1/rr)),2) if len(rr) else 0,np.median(q,0).astype(int).tolist(),round(float(k.mean()),3)
if __name__=='__main__':
    N=['bg0','bg1','bg2','bakery','camp','xmas','beach','books','farm','green']
    o=Image.new('RGB',(5*390,2*390))
    for j,n in enumerate(N):
        im=Image.open(f'{sys.argv[1]}/{n}.jpg').convert('RGB');a=np.asarray(im).astype(float);l=a@[.299,.587,.114];mx,mn=a.max(2),a.min(2)
        print(n,'line',*line(a),'lum',round(l.mean()),'p90',round(np.percentile(l,90)),'sat',round(float(((mx-mn)/np.maximum(mx,1)).mean()),2))
        o.paste(im.crop((560,600,755,795)).resize((386,386),3),(j%5*390,j//5*390))
    o.save(sys.argv[2],quality=92)
