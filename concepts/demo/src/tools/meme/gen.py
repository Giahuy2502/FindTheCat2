import os,sys,io,json,base64,urllib.request
from PIL import Image
n=sys.argv[1];out=sys.argv[2]
P={
'couch':"a chubby orange and white cat slumped back on its bottom like a tired dad after work watching TV: sitting on its bottom facing the viewer three quarter, round soft belly showing, both hind legs stretched out in front to the viewer, one front paw resting on its belly, the other hanging loose at its side, half closed deadpan tired eyes, tiny flat mouth. No sofa, no chair, nothing under it.",
'oops':"a slim grey tabby cat with a white muzzle sitting sideways, body turned to the LEFT, head turned to the viewer with a totally innocent guilty-free stare, one front paw stretched out to the LEFT pushing a small white ceramic mug with a blue stripe; the mug is tilting at the far left and just about to fall, two small drops of coffee splashing. Tail curled up behind on the right. Cat, paw and mug all touch each other and form one single group. No table, nothing under it.",
'salad':"a white cat with a few light grey patches sitting upright behind a small round white plate full of green salad leaves and one cherry tomato, front paws on both sides of the plate, chin lifted, face full of disgust and offended confusion: one eyebrow raised, squinting eyes, mouth twisted to the side. The plate overlaps the front of the cat so both form one single group. No table, nothing under it.",
}
T="The attached picture shows cats from my hidden-object game. Draw ONE new cat in exactly this drawing style: same head shape and proportions, same even dark brown outline, same soft flat shading with a light paper grain. Subject: "+P[n]+" It must be funny at first sight and readable when small. Natural anatomy: one head, two ears, four legs at most, one tail. An original character, not a copy of any existing picture or meme. Background perfectly flat pure magenta #FF00FF, no shadow on the ground, no text, no other objects. Centred with wide magenta space around. Square picture."
im=Image.open('D:/FindTheCat2/concepts/demo/src/tools/canh-moi/ref.png').convert('RGB');b=io.BytesIO();im.save(b,'PNG')
d=dict(model='cx/gpt-image-2.6-sunburst',prompt=T,n=1,size='1024x1024',images=['data:image/png;base64,'+base64.b64encode(b.getvalue()).decode()])
r=urllib.request.Request(os.environ['IMGURL'],json.dumps(d).encode(),{'Content-Type':'application/json','Authorization':'Bearer '+os.environ['IMGK']})
try: x=urllib.request.urlopen(r,timeout=280).read()
except urllib.error.HTTPError as e: print(n,e.code,e.read()[:300]);sys.exit(1)
t=x.decode('utf8','ignore')
import re
m=re.findall(r'"b64_json"\s*:\s*"([^"]+)"',t)
if not m: print(n,'la',t[:300]);sys.exit(1)
i=Image.open(io.BytesIO(base64.b64decode(m[-1])));i.save(out);print(n,i.size)
