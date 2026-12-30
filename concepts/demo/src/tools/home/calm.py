# don bot chi tiet cua nen Home, giu style: IMGURL=... IMGK=... python calm.py <ten> <anh vao> <anh ra>
import os,sys,io,re,json,base64,urllib.request
from PIL import Image
n,src,out=sys.argv[1:4]
KEEP={
'square':"LEFT the flower stall with its striped awning and four big buckets of flowers; RIGHT the brick bakery front with blue door, striped awning and bread in the window, one small cafe table with one chair; MIDDLE the brick bridge, canal and gable houses. Remove the fountain, the bicycle, the lamp posts, the flowers growing on walls.",
'pier':"LEFT the carousel with horses; RIGHT the ice cream kiosk with striped awning and one bucket of flowers; MIDDLE the big ferris wheel and the sea with one sailing boat; the round wooden stage. Remove the beach houses, benches, lanterns, bunting, fences, barrels, baskets and most flowers.",
'pier_open':"LEFT the carousel with horses; MIDDLE the big ferris wheel, the sea with one sailing boat and the lighthouse on its green rock; RIGHT only a simple wooden railing and ONE flower bucket; the round wooden stage. Remove the ice cream kiosk completely and paint open sea, sky and brick ground there.",
'backyard':"LEFT the oak tree with the treehouse and the yellow slide; RIGHT the blue garden shed with one flower pot and one vegetable bed; MIDDLE the white fence, two apple trees and a green hill; the round patchwork blanket. Remove the hammock, tyre swing, wheelbarrow, tools, baskets and most flowers.",
'balloons':"LEFT the big landed balloon with its basket; RIGHT the farm stand with striped awning, two crates of apples and one bucket of sunflowers; MIDDLE four hot air balloons in the sky, the red barn, the lavender field; the round rug. Remove the striped tent, windmill, lanterns, ropes, barrels, hat, watering can and most flowers.",
}
T="Edit the attached picture into a CALMER version of itself for a game home screen. Same place, same layout, same artist, same crisp dark brown ink outline, same soft painted shading with real volume and gentle shadows, same rich natural colours, same daylight, same tall portrait format. Keep: "+KEEP[n]+" Make the kept objects a little bigger and keep them beautifully drawn with nice detail. The areas between them become restful: clean sky, simple soft foliage masses, plain ground. The middle ground directly behind the centre is lighter, softer and has thinner lines, because a big cat stands in front of it. In the two lower corners only one modest flower bush each. A few leaves in the two upper corners. The round floor in the centre stays exactly where it is and EMPTY. About half as many objects as before, but still warm, charming and inviting, not flat clip art, not empty. No animals, no people, no text, no logo, no glow."
b=io.BytesIO();Image.open(src).convert('RGB').save(b,'PNG')
d=dict(model='cx/gpt-image-2.6-sunburst',prompt=T,n=1,size='1024x1536',images=['data:image/png;base64,'+base64.b64encode(b.getvalue()).decode()])
r=urllib.request.Request(os.environ['IMGURL'],json.dumps(d).encode(),{'Content-Type':'application/json','Authorization':'Bearer '+os.environ['IMGK']})
m=re.findall(r'"b64_json"\s*:\s*"([^"]+)"',urllib.request.urlopen(r,timeout=280).read().decode('utf8','ignore'))
i=Image.open(io.BytesIO(base64.b64decode(m[-1])));i.convert('RGB').save(out,quality=94);print(out,i.size)
