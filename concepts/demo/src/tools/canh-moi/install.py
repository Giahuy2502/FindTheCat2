import json,shutil,math,re,os
N=['bakery','camp','xmas','beach','books','farm','green'];T=['Village Bakery','Lake Camp','Winter Market','Seaside Boardwalk','Old Bookshop','Pumpkin Farm','Greenhouse'];D='D:/FindTheCat2/concepts/demo/'
f=D+'src/data.js';d=open(f,encoding='utf8').read();a,b=d.index('['),d.rindex(']')+1;SC=json.loads(d[a:b])[:3]
sp={N[int(l.split()[0])-3]:[list(map(int,p.split(','))) for p in l.split()[1:]] for l in open('nl/spots.txt') if int(l.split()[0])>2};nm=dict(l.strip().split('=') for l in open('nl/names.txt',encoding='utf8') if '=' in l)
for k,n in enumerate(N):
    s=k+3;r=json.load(open(f'nl/r{s}.json'));c=[r[str(i)] for i in range(len(r))];ok=[]
    ok=sp[n]
    print(n,len(c),'cats',len(ok),'spots');assert len(nm[n].split('|'))==len(c)
    SC.append(dict(name=T[k],cats=c,spots=ok[:20]));shutil.copy(f'sync/bg/{n}.jpg',D+f'assets/bg{s}.jpg')
    for i in range(len(c)):
        for z in 'ce': shutil.copy(f'nl/{z}/{s}-{i}.webp',D+f'assets/{z}/{s}-{i}.webp')
open(f,'w',encoding='utf8').write(d[:a]+json.dumps(SC,separators=(',',':'))+d[b:])
f=D+'src/check.py';t=open(f,encoding='utf8').read()
if 'Village' not in t: t=t.replace("P={k:v.split('|') for","P.update({%s}) # Village Bakery ... Greenhouse\nP={k:v.split('|') for"%',\n'.join(f'{k+3}:{json.dumps(nm[n],ensure_ascii=False)}' for k,n in enumerate(N)),1);open(f,'w',encoding='utf8').write(t)
