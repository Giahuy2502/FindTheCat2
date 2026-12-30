import sys,io,base64,os
sys.path.insert(0,'.')
import gene as gen
from PIL import Image
POSE={'sleep':'curled up asleep in a round ball, whole face clearly visible, tail wrapped around','loafL':'lying like a loaf, head at the LEFT end facing the viewer, body stretching to the right, tail along the body','loafR':'lying like a loaf, head at the RIGHT end facing the viewer, body stretching to the left, tail along the body','sit':'sitting upright, slim, front paws together, tail wrapped neatly around the paws','sitback':'sitting seen from behind, looking back over its shoulder at the viewer, tail curled at one side','hang':'hanging by both front paws stretched straight up beside the head, long body hanging vertically, hind legs and tail straight down','peek':'both front paws hooked side by side just under the chin, long slim body straight down below, hind legs together, tail straight down, nothing sticking out at the sides','crouch':'compact crouch seen from the front, both front paws hooked side by side just under the chin in front, short round body directly behind the head, tail wrapped close, nearly as wide as tall','drapeL':'draped flat on its belly along an invisible branch, head at the LEFT end resting, all four legs and tail dangling straight down','drapeR':'draped flat on its belly along an invisible branch, head at the RIGHT end resting, all four legs and tail dangling straight down','belly':'lying on its back with the belly up, paws in the air, laughing, head at the left','stretchL':'stretching in a play bow, front paws reaching far to the LEFT, bottom up, tail up','walkL':'walking to the LEFT with the tail up, face turned to the viewer','walkR':'walking to the RIGHT with the tail up, face turned to the viewer'}
FACE=['smug half closed eyes','big round surprised eyes','happy closed eyes','grumpy flat look','open mouth laughing','one eye winking','dreamy smile','side glance with a mischievous grin','sleepy with a tiny tongue out']
def plan():
    P={};k=None
    for l in open('nl/plan.txt'):
        l=l.strip()
        if l.startswith('#'): k=l[2:];P[k]=[]
        elif l:
            f=l.split('|');P[k].append(dict(coat=f[0],pose=f[1],cx=float(f[2]),y=float(f[3]),w=float(f[4]),rl=[tuple(map(float,q.split(','))) for q in f[5].split()] if len(f)>5 else None))
    return P
if __name__=='__main__':
    n,j=sys.argv[1],int(sys.argv[2]);L=plan()[n][j*9:j*9+9];out=f'NL_{n}{j}'
    if os.path.exists(f'sty/{out}.png'): sys.exit()
    N=['Top left','Top middle','Top right','Middle left','Centre','Middle right','Bottom left','Bottom middle','Bottom right']
    gen.SC="The attached picture shows cats from my hidden-object game. Draw a NEW 3 by 3 sheet of nine different cats in exactly this drawing style: same head shape and proportions, same simple small face, same even dark brown outline, same soft flat shading. Background perfectly flat pure magenta #FF00FF.\n"+'\n'.join(f"{N[i]}: a {c['coat']} cat, {POSE[c['pose']]}; expression: {'peaceful closed eyes' if c['pose']=='sleep' else FACE[(i*2+j*3+len(n))%9]}." for i,c in enumerate(L))+"\nEach cat is ONE COMPLETE whole cat with natural anatomy: one head, two ears, four legs at most, one tail. Centred in its own equal cell with wide magenta space around, no part crossing into another cell. No objects, no baskets, no branches, no ropes, no plants, no shadows on the ground, no text, no grid lines."
    gen.ST={'x':' Square picture.'};b=io.BytesIO();Image.open('nl/ref.png').save(b,'PNG');u='data:image/png;base64,'+base64.b64encode(b.getvalue()).decode()
    o=gen.json.dumps;gen.json.dumps=lambda d:o({**d,'images':[u]});gen.go('x','cx/gpt-image-2.6-sunburst',out)
