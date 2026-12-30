import numpy as np;from PIL import Image
M1=np.array([[.4122214708,.5363325363,.0514459929],[.2119034982,.6806995451,.1073969566],[.0883024619,.2817188376,.6299787005]])
M2=np.array([[.2104542553,.7936177850,-.0040720468],[1.9779984951,-2.4285922050,.4505937099],[.0259040371,.7827717662,-.8086757660]])
def fresh(im):
    a=np.asarray(im.convert('RGB'),float)/255;lin=np.where(a<=.04045,a/12.92,((a+.055)/1.055)**2.4)
    lab=np.cbrt(lin@M1.T)@M2.T;L=lab[...,0];C=np.hypot(lab[...,1],lab[...,2]);h=np.degrees(np.arctan2(lab[...,2],lab[...,1]))%360
    bump=lambda c,w:np.exp(-((h-c+180)%360-180)**2/(2*w*w))
    w=bump(125,18)                              # xanh non chuoi
    h2=h+5*w                                   # keo ve xanh la
    knee=.13;cap=.10*(1-.45*w)                # chi ham mau qua gat
    C2=np.where(C>knee,knee+cap*(1-np.exp(-(C-knee)/cap)),C)
    L2=L-.012*np.clip((L-.35)/.25,0,1);L2=np.where(L2>.62,.62+(L2-.62)*.80,L2)  # ha vung sang
    C2=C2*1.03
    r=np.radians(h2);o=np.stack([L2,C2*np.cos(r),C2*np.sin(r)],-1)
    lin=(o@np.linalg.inv(M2).T)**3@np.linalg.inv(M1).T;lin=lin.clip(0,1)
    return Image.fromarray((np.where(lin<=.0031308,lin*12.92,1.055*lin**(1/2.4)-.055)*255).round().astype('uint8'))
