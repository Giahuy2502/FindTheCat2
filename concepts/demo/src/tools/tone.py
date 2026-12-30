# one look for every map and cat: same brown ink, same light level
import numpy as np
from PIL import Image,ImageFilter
INK=np.array([60,31,17.]);W=np.array([.299,.587,.114])
def lum(a): return a@W
def filt(x,f): return np.asarray(Image.fromarray(x.clip(0,255).astype('uint8')).filter(f)).astype(float)
def inkw(a,size):
    # thin and really dark in every channel: closing fills lines narrower than size
    v=a.max(2);c=filt(filt(v,ImageFilter.MaxFilter(size)),ImageFilter.MinFilter(size))
    return np.clip((118-v)/50,0,1)*np.clip((c-v-25)/40,0,1)
def ink(a,size,keep=.35):
    w=inkw(a,size)[...,None];v=a.max(2,keepdims=True);c=INK*(.85+keep*np.clip(v/90,0,1));return a*(1-w)+c*w
def curve(a,g):
    # mid tones go down, whites stay clean, colour stays rich
    l=np.maximum(lum(a),1)/255;b=a*np.minimum(l**(g-1),1.1)[...,None]*(1-.18*(g-1));L=lum(b)[...,None];return np.clip(L+(b-L)*1.05,0,255)
def solve(a,t):
    lo,hi=1,2.4
    for _ in range(14):
        g=(lo+hi)/2
        if lum(curve(a,g)).mean()>t: lo=g
        else: hi=g
    return g
def target(m): return 119+(m-131)*.4
