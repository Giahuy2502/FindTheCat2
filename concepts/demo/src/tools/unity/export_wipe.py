# Tao hinh cho lop che doi man: moi diem anh la khoang cach toi vien hinh (0.5 = dung vien, sang hon = ben trong)
import sys
import numpy as np
from PIL import Image
G=sys.argv[1];N=256;R=20 # R/N la _Spread cua Game/UIWipe
def smooth(d,s=2.5):
    x=np.arange(-8,9);k=np.exp(-x*x/(2*s*s));k/=k.sum();d=np.pad(d,8,mode='edge')
    d=np.apply_along_axis(np.convolve,0,d,k,'valid');return np.apply_along_axis(np.convolve,1,d,k,'valid')
for src,name in [('Icons/Icon_Main','Main'),('Icons/Icon_SideA','SideA'),('Fx/Fx_Heart','Heart'),('Fx/Fx_Star','Star')]:
    a=Image.open(f'{G}/Art/{src}.png').convert('RGBA').getchannel('A');a=a.crop(a.point(lambda v:255*(v>128)).getbbox())
    k=(N-2*R-4)/max(a.size);a=a.resize((round(a.width*k),round(a.height*k)),Image.LANCZOS)
    def field(ox,oy):
        c=Image.new('L',(N,N));c.paste(a,(ox,oy));v=np.asarray(c,float)/255;m=v>.5
        e=[]                                            # diem vien nam giua 2 o canh nhau, noi theo do trong
        for dy,dx in((0,1),(1,0)):
            p,q=v[:N-dy,:N-dx],v[dy:,dx:];y,x=np.nonzero((p>.5)!=(q>.5));t=(.5-p[y,x])/(q[y,x]-p[y,x]);e.append(np.stack([y+dy*t,x+dx*t],1))
        e=np.concatenate(e);yy,xx=np.mgrid[:N,:N];P=np.stack([yy.ravel(),xx.ravel()],1);d=np.empty(N*N)
        for i in range(0,N*N,4096): d[i:i+4096]=np.sqrt(((P[i:i+4096,None]-e[None])**2).sum(2)).min(1)
        d=d.reshape(N,N);return np.where(m,d,-d)
    ox,oy=(N-a.width)//2,(N-a.height)//2;d=field(ox,oy);c=N//2
    y,x=np.unravel_index(d.argmax(),d.shape)            # dua cho rong nhat ve giua, trong gioi han le
    ox=int(np.clip(ox+c-x,R+1,N-R-1-a.width));oy=int(np.clip(oy+c-y,R+1,N-R-1-a.height));d=smooth(field(ox,oy))
    Image.fromarray((np.clip(.5+d/(2*R),0,1)*255).round().astype('uint8')).convert('RGB').save(f'{G}/Art/Fx/Wipe_{name}.png')
    print(name,'ban kinh trong tai giua',round(d[c,c]/N,3))
