# xoa day anh may ve tu them: IMGURL=... IMGK=... python clean.py <anh vao> <anh ra>
import os,sys,io,re,json,base64,urllib.request
from PIL import Image
src,out=sys.argv[1:3];a=Image.open(src).convert('RGB');b=io.BytesIO();a.save(b,'PNG')
T="Edit the attached picture. Remove the rope across the top together with ALL the small photos, pegs and light bulbs hanging on it, and paint calm continuous sky there. Keep absolutely everything else identical: same composition, same objects at the same positions, same colours, same drawing style, same tall portrait format. Nothing new is added. No photos, no rope at the top, no text, no animals."
d=dict(model='cx/gpt-image-2.6-sunburst',prompt=T,n=1,size='1024x1536',images=['data:image/png;base64,'+base64.b64encode(b.getvalue()).decode()])
r=urllib.request.Request(os.environ['IMGURL'],json.dumps(d).encode(),{'Content-Type':'application/json','Authorization':'Bearer '+os.environ['IMGK']})
m=re.findall(r'"b64_json"\s*:\s*"([^"]+)"',urllib.request.urlopen(r,timeout=280).read().decode('utf8','ignore'))
i=Image.open(io.BytesIO(base64.b64decode(m[-1])));i.convert('RGB').save(out,quality=92);print(out,i.size)
