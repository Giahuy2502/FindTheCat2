# Do khoang cach tu giua toi vien cua cac hinh Wipe_*.png, in ra mang so cho WIPE.shapes trong game.js
import sys,math,json
import numpy as np
from PIL import Image
o=[]
for n in ['Main','SideA','Heart','Star']:
    v=np.asarray(Image.open(f'{sys.argv[1]}/Wipe_{n}.png').convert('L'),float)/255
    def at(x,y):
        if not(0<=x<255 and 0<=y<255): return 0
        i,j=int(x),int(y);a,b=x-i,y-j;return (v[j,i]*(1-a)+v[j,i+1]*a)*(1-b)+(v[j+1,i]*(1-a)+v[j+1,i+1]*a)*b
    L=[]
    for k in range(96):
        t=k*math.tau/96;r=1
        while at(127.5+r*math.sin(t),127.5-r*math.cos(t))>=.5: r+=.25
        L.append(round(r/256*1000))
    o.append(L)
print(json.dumps(o,separators=(',',':')))
