import sys
from PIL import Image,ImageDraw
S=sys.argv[1]+'/';A='D:/FindTheCat2/concepts/demo/assets/';J={n:Image.open(A+n+'-flat.webp') for n in('bowl','toy','key')};J={n:i.resize((i.width//4,i.height//4),3) for n,i in J.items()}
for l in open(S+'spots.txt'):
    s,*p=l.split()
    if len(sys.argv)>2 and s not in sys.argv[2:]: continue
    im=Image.open(S+f'full{s}.png').convert('RGB');P=[tuple(map(int,q.split(','))) for q in p]
    for k,(x,y) in enumerate(P): i=J[('bowl','toy','key')[k%3]];im.paste(i,(x-i.width//2,y-i.height+12),i)
    o=Image.new('RGB',(6*300,-(-len(P)//6)*300))
    for k,(x,y) in enumerate(P):
        X,Y=min(max(x,75),1179),min(max(y-15,75),1179);o.paste(im.crop((X-75,Y-75,X+75,Y+75)).resize((296,296),3),(k%6*300,k//6*300));ImageDraw.Draw(o).text((k%6*300+5,k//6*300+4),f'{k}: {x},{y}',fill='white',stroke_width=3,stroke_fill='black',font_size=20)
    o.save(S+f'v{s}.jpg',quality=88)
