import sys,json,numpy as np
from PIL import Image,ImageFilter
from tone import *
n=sys.argv[1];im=Image.open(f'sync/src/{n}.jpg').convert('RGB');m0=lum(np.asarray(im).astype(float)).mean()
if n=='bg2':
    u=im.resize((3762,3762),3);w=Image.fromarray((np.asarray(Image.fromarray((inkw(np.asarray(im).astype(float),11)*255).astype('uint8')).filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.GaussianBlur(.8)))))
    u=Image.composite(u.filter(ImageFilter.MaxFilter(3)),u,w.resize(u.size,2));im=u.resize((1254,1254),3)
a=ink(np.asarray(im).astype(float),11);g=solve(a,target(m0));b=ink(curve(a,g),11)
json.dump(g,open(f'sync/bg/{n}.json','w'));Image.fromarray(b.astype('uint8')).save(f'sync/bg/{n}.jpg',quality=95,subsampling=0);print(n,round(m0),'->',round(lum(b).mean()),round(g,2))
