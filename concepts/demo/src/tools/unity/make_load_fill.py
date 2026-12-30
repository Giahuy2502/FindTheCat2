# Ve soc cua thanh nap. Be rong = dung 3 lan lap theo chieu ngang nen ghep canh nhau khong bi gay
import sys,math
import numpy as np
from PIL import Image
W,H,Q=308,72,6                                     # px anh (gap 3 lan co that), Q = ve to roi thu nho cho min
y,x=np.mgrid[:H*Q,:W*Q]/Q
p=(x*3/W+y*3/W/math.tan(math.radians(55)))%1          # 1 = 1 lan lap ngang, soc nghieng 55 do
m=(p<.5)[...,None];im=np.where(m,[238,115,96],[255,217,207]).astype(float)
Image.fromarray(im.reshape(H,Q,W,Q,3).mean((1,3)).round().astype('uint8')).save(sys.argv[1])
