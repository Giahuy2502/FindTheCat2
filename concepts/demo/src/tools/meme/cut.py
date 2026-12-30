import numpy as np
from PIL import Image,ImageFilter
D='D:/FindTheCat2/concepts/demo/assets/meme/'
import os;os.makedirs(D,exist_ok=True)
for n in('couch','oops','salad'):
    a=np.asarray(Image.open(f'{n}.png').convert('RGB')).astype(float)
    # do hong tim: min(R,B)-G lon la nen
    m=np.minimum(a[...,0],a[...,2])-a[...,1];al=1-np.clip((m-40)/(190-40),0,1)
    ink=np.array([60,31,17.]);k=al[...,None];c=np.where(k>.02,(a-(1-k)*np.array([255,0,255.]))/np.maximum(k,.02),ink);c=np.clip(c,0,255)
    e=al<.97;sp=np.minimum(c[...,0],c[...,2])-c[...,1];bad=e|(sp>45)&(al<.999);c[bad]=c[bad]*0+ink   # vien ngoai la muc nau
    im=Image.fromarray(np.dstack([c,al*255]).round().astype('uint8'),'RGBA');im=im.crop(im.getchannel('A').point(lambda v:255*(v>30)).getbbox())
    z=640/max(im.size);im=im.convert('RGBa').resize((round(im.width*z),round(im.height*z)),Image.LANCZOS).convert('RGBA');im.save(D+n+'.webp',quality=94);print(n,im.size)
