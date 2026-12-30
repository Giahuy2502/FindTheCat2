# ha do sang nen Home ve bang tranh level (khoang 122): python tone.py <anh>...
import sys,math
from PIL import Image,ImageStat
L=lambda a:ImageStat.Stat(a.convert('L')).mean[0]
for f in sys.argv[1:]:
    a=Image.open(f).convert('RGB');lo,hi=1,2.5
    for _ in range(12):
        g=(lo+hi)/2;b=a.point([round(255*(i/255)**g) for i in range(256)]*3);lo,hi=(g,hi) if L(b)>122 else (lo,g)
    b.save(f,quality=93);print(f,round(L(a)),'->',round(L(b)),round(ImageStat.Stat(b.convert('HSV')).mean[1]))
