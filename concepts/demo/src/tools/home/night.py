# ve ban dem cua nen Home, giu nguyen bo cuc: IMGURL=... IMGK=... python night.py <so nen 0..3> <anh ra>
import os,sys,io,re,json,base64,urllib.request
from PIL import Image
n,out=int(sys.argv[1]),sys.argv[2];H=os.path.dirname(os.path.abspath(__file__))
X=["The treehouse windows, its open door and its lantern shine warm yellow, the shed lantern is lit and its inside is warm, a string of small bulbs is wound along the treehouse railing.",
"All windows of the gable houses and the bakery shine warm yellow, the flower stall has a lit lantern under its awning, a candle burns on the cafe table, the canal mirrors the moon and the windows.",
"The ferris wheel is lit: small bulbs along its rim and spokes and bright cabins; the carousel bulbs all shine and light the horses; the lighthouse lamp is on; moonlight path on the sea.",
"The hot air balloons in the sky glow from inside like lanterns; the farm stand has a lit lantern under its awning; the barn windows shine warm yellow; the lavender field is deep violet."]
T="Repaint the attached picture as the SAME PLACE AT NIGHT. Identical composition: every object keeps exactly its position, size and shape, same framing, same tall portrait format, same crisp dark brown ink outline and same flat painted technique. Only time of day changes. Sky: deep clear navy blue with many small stars and one big friendly cream moon in the upper right quarter, two dim blue clouds. Everything is in cool blue-teal moonlight with real night colours, but still clearly readable, not black. Warm light sources are switched on and cast soft warm pools of light on what is next to them: "+X[n]+" The round floor in the centre is gently lit warm, as if by a lamp from the front, and stays EMPTY. Strong, beautiful contrast between cool night and warm lamps. No purple fog, no animals, no people, no text, no new big objects."
b=io.BytesIO();Image.open(f'{H}/../../../assets/home-{n}.jpg').convert('RGB').save(b,'PNG')
d=dict(model='cx/gpt-image-2.6-sunburst',prompt=T,n=1,size='1024x1536',images=['data:image/png;base64,'+base64.b64encode(b.getvalue()).decode()])
r=urllib.request.Request(os.environ['IMGURL'],json.dumps(d).encode(),{'Content-Type':'application/json','Authorization':'Bearer '+os.environ['IMGK']})
m=re.findall(r'"b64_json"\s*:\s*"([^"]+)"',urllib.request.urlopen(r,timeout=280).read().decode('utf8','ignore'))
i=Image.open(io.BytesIO(base64.b64decode(m[-1])));i.convert('RGB').save(out,quality=88,optimize=True);print(out,i.size)
