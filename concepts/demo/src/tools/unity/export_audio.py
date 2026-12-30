# Tinh lai dung am thanh ma demo tao bang WebAudio, ghi ra WAV
import numpy as np,wave,os,sys
G=sys.argv[1];R=44100;os.makedirs(G,exist_ok=True)
def osc(f,n,kind):
    ph=np.cumsum(np.broadcast_to(f,(n,)))/R
    if kind=='sine': return np.sin(2*np.pi*ph)
    x=np.zeros(n);top=9000/np.max(f)
    for k in range(1,int(max(2,min(40,top)))+1):
        if kind=='sawtooth': x+=(-1)**(k+1)*2/np.pi*np.sin(2*np.pi*k*ph)/k
        elif k%2: x+= (8/np.pi**2*(-1)**((k-1)//2)*np.sin(2*np.pi*k*ph)/k**2) if kind=='triangle' else 4/np.pi*np.sin(2*np.pi*k*ph)/k
    return x
def tone(buf,f,l=.2,v=.12,kind='triangle',d=0):
    n=int(l*R);a=int(d*R);t=np.arange(n)/R;y=osc(f,n,kind)*v*(.0008/v)**(t/l);y[:60]*=np.linspace(0,1,60);buf[a:a+n]+=y[:max(0,len(buf)-a)]
def save(n,b,g=3.2):
    b=np.clip(b*g,-.98,.98);w=wave.open(f'{G}/{n}.wav','wb');w.setnchannels(1);w.setsampwidth(2);w.setframerate(R);w.writeframes((b*32767).astype('<i2').tobytes());w.close()
def make(n,sec,*ts):
    b=np.zeros(int(sec*R));[tone(b,*t) for t in ts];save(n,b)
make('Found',.36,(523,.25),(784.5,.25,.08,'triangle',.08))
make('Tap',.07,(300,.05,.04));make('Miss',.27,(150,.25,.2,'square'));make('Collect',.1,(1050,.08,.05))
make('Combo',.6,*[(660*2**(k/12),.25,.1,'triangle',i*.07) for i,k in enumerate([0,4,7,12])])
make('Jingle',.8,*[(523*2**(k/12),.35,.12,'triangle',i*.1) for i,k in enumerate([0,4,7,12,16])])
make('Tick',.06,(700,.05,.05,'square'));make('Count',.22,(440,.2));make('Hint',.22,(660,.2))
make('Shutter',.16,(1900,.04,.09,'square'),(900,.06,.09,'square',.07));make('Lose',.8,(300,.3),(220,.5,.12,'triangle',.25));make('Hop',.08,(520,.07,.05))
# tieng keu: song rang cua qua bo loc bandpass co tan so chay
n=int(.46*R);t=np.arange(n)/R;f=np.interp(t,[0,.12,.42],[430,690,400]);x=osc(f,n,'sawtooth');fc=np.interp(t,[0,.15,.42],[700,1900,800]);y=np.zeros(n);x1=x2=y1=y2=0.
for i in range(n):
    w=2*np.pi*fc[i]/R;al=np.sin(w)/6;a0=1+al;o=(al*x[i]-al*x2+2*np.cos(w)*y1-(1-al)*y2)/a0;x2,x1=x1,x[i];y2,y1=y1,o;y[i]=o
save('Call',y*np.interp(t,[0,.05,.44],[0,.2,0]))
ch=[[0,4,7,11],[9,12,16,19],[5,9,12,16],[7,11,14,17]];L=int(32*.33*R);b=np.zeros(L+2*R)
for q in range(32):
    c=ch[(q>>3)%4];s=q%8
    if s==0: tone(b,131*2**(c[0]/12),1.6,.05,'sine',q*.33)
    if s in(0,2,3,5,6): tone(b,262*2**(c[(s*3+(q>>3))%4]/12),.7,.028,'sine',q*.33)
b[:2*R]+=b[L:L+2*R];save('Music',b[:L],5);print('xong am thanh')
