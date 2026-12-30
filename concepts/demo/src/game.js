'use strict';
/* ---------- config: every balance number lives here ---------- */
const CFG={startHints:4,barFirst:3,barNext:5,barGift:2,comboStep:10,nudgeMs:16000,wandAt:5,wandFinds:3,wandFrom:8,unlock:{wheel:2,daily:3,keys:6,tasks:9},tasks:[['levels','Finish levels',3],['cats','Find cats',60],['daily','Win a Daily Challenge',1]],taskGift:3,
 daily:{Easy:{cats:18,sec:180},Normal:{cats:26,sec:120}},wheel:[6,1,3,1,4,2,2,1],spins:6,tiers:[[3,1],[6,1],[9,2],[15,3]],tierMore:[9,2]};
// every cat of a scene is on show from the start (n:99), only level 1 leaves out the hardest six
// new things, one per level: 2 wheel, 3 daily, 4 bowls, 5 hard level, 6 keys, 7 fish toys, 8 wand, 9 tasks, 10 bowls and toys together
// f mirrored | a bowls | b toys
// one meme cat per level. box = place in the scene, rep = cats that sat there before
const MEME=[{f:'01-couch',name:'Couch Boss',top:'Me after',bot:'one email',box:[1040,655,112,115],rep:[16]},
 {f:'02-oops',name:'Gravity Tester',top:'Gravity?',bot:'Still works',box:[735,838,118,99],rep:[24]},
 {f:'03-salad',name:'Salad Critic',top:'I ordered',bot:'the fish',box:[862,1018,76,113],rep:[]},
 {f:'04-loaf',name:'Rising Loaf',top:'Loading',bot:'1%',box:[970,605,106,67],rep:[21]},
 {f:'05-blanket',name:'Burrito Mode',top:'Today is',bot:'cancelled',box:[808,926,89,125],rep:[21]},
 {f:'06-box',name:'Box Inspector',top:'Perfect fit',bot:'No notes',box:[662,1130,108,110],rep:[]},
 {f:'07-bath',name:'Bath Alarm',top:'Who said',bot:'bath?',box:[552,1108,50,127],rep:[]},
 {f:'08-laptop',name:'Office Cat',top:'Per my',bot:'last email',box:[672,944,115,107],rep:[15]},
 {f:'09-what',name:'Confused Cat',top:'Excuse me',bot:'what',box:[1027,711,78,110],rep:[22]},
 {f:'10-zen',name:'Zen Master',top:'I am calm',bot:'I am calm',box:[78,459,83,120],rep:[5]}];
const LEVELS=[{s:0,m:0,ids:[13,12,14,15,16,18,19,9,6,10,22,0,1,2,4,7,17,20,21,25]},{s:2,n:99,m:1},{s:1,n:99,m:2},{s:3,n:99,a:6,m:3},{s:4,n:99,a:10,hard:1,m:4},
 {s:5,n:99,a:6,m:5},{s:6,n:99,b:8,m:6},{s:7,n:99,a:8,m:7},{s:8,n:99,b:8,m:8},{s:9,n:99,a:6,b:6,hard:1,m:9}];
const W=1254,PRIZE=[['Howdy Dealer','He overpriced that lamp.'],['Rope Loaf','Has never once untied a boat.'],['The Odd Sock','Lost in the wash since Tuesday.'],['Solo Master','Knows one chord. Plays it loud.'],['Sir Stare','He saw what you did.'],['Fresh Puff','Tumble dried on high.']];
const $=i=>document.getElementById(i),A=n=>`assets/${n}`,im=(n,c='')=>`<img src="${A(n)}" class="${c}" alt="">`;
const P={back:'<path d="M15 5l-7 7 7 7"/>',gear:'<circle cx="12" cy="12" r="3.4"/><path d="M12 3v3M12 18v3M3 12h3M18 12h3M5.6 5.6l2.1 2.1M16.3 16.3l2.1 2.1M18.4 5.6l-2.1 2.1M7.7 16.3l-2.1 2.1"/>',plus:'<path d="M5 12h14M12 5v14"/>',minus:'<path d="M5 12h14"/>',x:'<path d="M6 6l12 12M18 6L6 18"/>',ok:'<path d="M5 13l5 5 9-11"/>',book:'<path d="M12 6c-3-2-6-2-9-1v14c3-1 6-1 9 1 3-2 6-2 9-1V5c-3-1-6-1-9 1zM12 6v14"/>',cal:'<rect x="3" y="5" width="18" height="16" rx="3"/><path d="M3 10h18M8 3v4M16 3v4M9 15l2 2 4-4"/>',wheel:'<circle cx="12" cy="12" r="9"/><path d="M12 3v18M3 12h18M5.6 5.6l12.8 12.8M18.4 5.6L5.6 18.4"/>',heart:'<path stroke-width="2" d="M12 20C4 14 3 10 4 7c2-4 7-3 8 0 1-3 6-4 8 0 1 3 0 7-8 13z"/>',play:'<rect x="2.5" y="5" width="19" height="14" rx="3"/><path d="M10 9l5 3-5 3z" fill="currentColor"/>',
 face:'<path fill="#f7b45c" stroke-width="2" d="M4 10V3l4.500 3a10 10 0 0 1 7 0L20 3v7c1.500 6-1.500 11-8 11S2.500 16 4 10z"/><path stroke-width="2" d="M9 12v1M15 12v1M10.500 16q1.500 1.500 3 0"/>'};
P.gear='<path fill="currentColor" fill-rule="evenodd" stroke-width="1.200" d="M10.3 5.0L10.4 1.9L13.6 1.9L13.7 5.0L15.7 5.8L18.0 3.7L20.3 6.0L18.2 8.3L19.0 10.3L22.1 10.4L22.1 13.6L19.0 13.7L18.2 15.7L20.3 18.0L18.0 20.3L15.7 18.2L13.7 19.0L13.6 22.1L10.4 22.1L10.3 19.0L8.3 18.2L6.0 20.3L3.7 18.0L5.8 15.7L5.0 13.7L1.9 13.6L1.9 10.4L5.0 10.3L5.8 8.3L3.7 6.0L6.0 3.7L8.3 5.8zM12 8.600a3.400 3.400 0 1 0 .01 0z"/>';P.full='<path d="M4 9V4h5M15 4h5v5M20 15v5h-5M9 20H4v-5"/>';P.fit='<path d="M9 4v5H4M20 9h-5V4M15 20v-5h5M4 15h5v5"/>';P.snd='<path fill="currentColor" d="M4 9v6h3l5 4V5L7 9z"/><path d="M16 9q2 3 0 6M19 6q4 6 0 12"/>';P.mus='<path d="M9 18V6l10-2v12"/><circle cx="6.500" cy="18" r="2.500" fill="currentColor"/><circle cx="16.500" cy="16" r="2.500" fill="currentColor"/>';P.moon='<path fill="currentColor" d="M19 14A8 8 0 0 1 10 4a8 8 0 1 0 9 10z"/>';
const rib=(t,c='')=>`<div class="rib ${c}"><b>${t}</b></div>`;
const ic=n=>`<svg viewBox="0 0 24 24">${P[n]}</svg>`;
/* ---------- save ---------- */
const KEY='catfinder2',fresh=()=>({lvl:1,hints:CFG.startHints,bar:0,barN:0,cur:null,seen:{},cats:{},memes:{},days:{},spin:{},keys:0,tier:0,job:{},set:{sound:true,music:true,dark:false}});
let S=fresh();try{S=Object.assign(S,JSON.parse(localStorage.getItem(KEY)||'{}'))}catch(e){}
{const q=+new URLSearchParams(location.search).get('lvl');if(q>0){S.lvl=q;S.cur=null;S.seen.tut=1;history.replaceState(0,'',location.pathname)}}
const save=()=>{try{localStorage.setItem(KEY,JSON.stringify(S))}catch(e){}};
const job=(k,n=1)=>{if(S.job.d!==D())S.job={d:D(),levels:0,cats:0,daily:0};if(k)S.job[k]+=n;return S.job};
const D=(d=new Date())=>`${d.getFullYear()}-${d.getMonth()+1}-${d.getDate()}`;
const wait=ms=>new Promise(r=>setTimeout(r,ms));
/* ---------- sound (synthesised, no files) ---------- */
let ac,mt,beat=0;
function ctx(){try{ac=ac||new AudioContext();ac.resume()}catch(e){}return ac}
function tone(f,l=.2,v=.12,type='triangle',d=0){const c=ctx();if(!c)return;const o=c.createOscillator(),g=c.createGain(),t=c.currentTime+d;o.type=type;o.frequency.value=f;g.gain.setValueAtTime(v,t);g.gain.exponentialRampToValueAtTime(.0008,t+l);o.connect(g).connect(c.destination);o.start(t);o.stop(t+l)}
const sfx=(...a)=>S.set.sound&&tone(...a);
function meow(p=1){if(!S.set.sound||!ctx())return;const t=ac.currentTime,o=ac.createOscillator(),b=ac.createBiquadFilter(),g=ac.createGain();o.type='sawtooth';
 o.frequency.setValueAtTime(430*p,t);o.frequency.linearRampToValueAtTime(690*p,t+.12);o.frequency.linearRampToValueAtTime(400*p,t+.42);b.type='bandpass';b.Q.value=3;b.frequency.setValueAtTime(700,t);b.frequency.linearRampToValueAtTime(1900,t+.15);b.frequency.linearRampToValueAtTime(800,t+.42);
 g.gain.setValueAtTime(0,t);g.gain.linearRampToValueAtTime(.2,t+.05);g.gain.linearRampToValueAtTime(0,t+.44);o.connect(b).connect(g).connect(ac.destination);o.start(t);o.stop(t+.46)}
const jingle=()=>[0,4,7,12,16].forEach((k,i)=>sfx(523*2**(k/12),.35,.12,'triangle',i*.1));
function music(){clearInterval(mt);if(!S.set.music)return;const ch=[[0,4,7,11],[9,12,16,19],[5,9,12,16],[7,11,14,17]];mt=setInterval(()=>{if(document.hidden||!ac||!S.set.music)return;const c=ch[(beat>>3)%4],b=beat++%8;if(!b)tone(131*2**(c[0]/12),1.6,.05,'sine');if([0,2,3,5,6].includes(b))tone(262*2**(c[(b*3+(beat>>3))%4]/12),.7,.028,'sine')},330)}
addEventListener('pointerdown',()=>{if(!ac){ctx();music()}},{capture:true});
/* ---------- modal ---------- */
let onX=null;
function modal(h,o={}){const m=h.match(/^<h2>(.*?)<\/h2>/),body=m?h.slice(m[0].length):h,same=m&&!$('modal').hidden&&$('modal').dataset.t===m[1],top=same?$('modal').querySelector('.paper').scrollTop:0;$('modal').dataset.t=m?m[1]:'';$('modal').classList.toggle('still',!!same);$('modal').innerHTML=`<div class="card">${rib(m?m[1]:'',o.c||'')}${o.x===false?'':`<button class="rd x" data-x aria-label="Close">${ic('x')}</button>`}<div class="paper">${body}</div></div>`;$('modal').hidden=false;if(top)$('modal').querySelector('.paper').scrollTop=top;onX=o.close||null;hold()}
function full(h,cb){$('modal').innerHTML=`<div class="full"><div class="glow"></div>${h}</div>`;$('modal').hidden=false;onX=null;hold();if(cb)document.querySelector('.full').onclick=()=>{closeM();cb()}}
function closeM(){$('modal').hidden=true;$('modal').innerHTML='';const f=onX;onX=null;hold();f&&f()}
$('modal').onclick=e=>{if(e.target.closest('[data-x]'))closeM()};
const on=(id,f)=>{$(id).onclick=f};
function ad(cb){const back=onX;modal(`<h2>Reward video</h2><p>Placeholder. No real ad plays in this demo.</p><div class="adb"><i id="adb"></i></div>`,{x:false,c:'bl'});onX=back;requestAnimationFrame(()=>requestAnimationFrame(()=>{if($('adb'))$('adb').style.width='100%'}));setTimeout(()=>{onX=null;closeM();cb()},3100)}
function gift(n,txt,cb,x3){full(`<h2 class="w">${txt.toUpperCase()}</h2>${im('hint.png','big')}${rib('+'+n+(n===1?' hint':' hints'),'bl')}<button class="btn wide" id="tk" style="margin-top:6cqh">Claim</button>${x3?`<button class="btn go2 wide" id="t3">${ic('play')}Claim ${n*3}</button>`:''}`);jingle();confetti(40);
 const end=k=>{S.hints+=k;save();closeM();cb&&cb()};on('tk',()=>end(n));if(x3)on('t3',()=>ad(()=>end(n*3)))}
/* ---------- fx ---------- */
const SETS=[['p-star'],['p-heart'],['p-balloon',0,150,300],['p-butterfly',0,60,-90],['p-bubble',0,70,160],['p-fish'],['p-star',0,150,280]];
function part(k,x,y,z){const s=SETS[k],e=document.createElement('img');e.src=A(s[0]+'.png');e.alt='';const h=s.length>1?s[1+Math.floor(Math.random()*(s.length-1))]:0;e.style.cssText=`left:${x-z/2}px;top:${y-z/2}px;width:${z}px;height:${z}px;object-fit:contain;${h?`filter:hue-rotate(${h}deg)`:''}`;$('fx').append(e);return e}
const go=(e,k,o)=>{const a=e.animate(k,o);a.onfinish=()=>e.remove();setTimeout(()=>e.remove(),(o.duration||o)+(o.delay||0)+200);return a};
// particles sit on the outline of the cat, pop in, drift out, fade
function around(k,x,y,rx,ry,n=15){for(let i=0;i<n;i++){const a=Math.PI*2*(i+Math.random()*.6)/n,z=15+Math.random()*17,q=1+Math.random()*.22,px=x+Math.cos(a)*rx*q,py=y+Math.sin(a)*ry*q,dx=Math.cos(a)*(16+Math.random()*22),dy=Math.sin(a)*(14+Math.random()*18),w=Math.random()*50-25;go(part(k,px,py,z),[{transform:`translate(${-dx}px,${-dy}px) scale(0)`},{transform:`rotate(${w}deg) scale(1.15)`,offset:.22},{transform:`translate(${dx*.5}px,${dy*.5}px) rotate(${w}deg) scale(1)`,opacity:1,offset:.65},{transform:`translate(${dx}px,${dy+10}px) rotate(${w*2}deg) scale(.3)`,opacity:0}],{duration:720+Math.random()*260,easing:'ease-out',fill:'backwards'})}}
function confetti(n=60){const w=$('game').clientWidth,h=$('game').clientHeight;for(let i=0;i<n;i++)go(part(i%7,Math.random()*w,-24,14+Math.random()*12),[{transform:'none'},{transform:`translate(${Math.random()*120-60}px,${h+60}px) rotate(${Math.random()*900}deg)`}],{duration:1800+Math.random()*1600,delay:Math.random()*700,fill:'backwards'})}
function say(t,x,y,o={}){const e=document.createElement('div');e.className='say';e.innerHTML=(o.img?im(o.img):'')+`<b style="--k:${o.k||'#2f211b'}">${t}</b>`;$('fx').append(e);const w=$('game').clientWidth;e.style.left=Math.max(12,Math.min(w-e.offsetWidth-12,x-e.offsetWidth/2))+'px';e.style.top=Math.max(84,Math.min($('game').clientHeight-150,y))+'px';go(e,[{transform:'scale(.2) rotate(-8deg)',opacity:0},{transform:'scale(1.22) rotate(3deg)',opacity:1,offset:.13},{transform:'scale(1)',offset:.22},{transform:'scale(1)',opacity:1,offset:.78},{transform:'translateY(-26px)',opacity:0}],o.ms||1050)}
/* ---------- home ---------- */
const group=()=>Math.floor((S.lvl-1)/5),barGoal=()=>S.barN?CFG.barNext:CFG.barFirst,unlocked=k=>S.lvl>=CFG.unlock[k];
const lv=n=>LEVELS[n-1]||{s:(n*3)%SC.length,f:Math.floor(n/3)%2,n:99,a:n%5?n%2?6:0:6,b:n%5?n%2?0:8:6,hard:n%5===0};
const tierAt=i=>CFG.tiers[i]||[CFG.tiers.at(-1)[0]+(i-CFG.tiers.length+1)*CFG.tierMore[0],CFG.tierMore[1]];
function spinDay(){if(S.spin.d!==D())S.spin={d:D(),left:CFG.spins,v:[...CFG.wheel]};return S.spin}
// you own the first cat from the start, then earn one more every 5 levels. The big cat is the newest one, the last photo hides the next
const owned=()=>Math.min(group()+1,PRIZE.length);
// home scene changes every 5 levels, together with the new cat. d = what drifts in the air, n = how many
const PLACE=[{d:'fly',n:3},{d:'leaf',n:6},{d:'rise',n:3},{d:'fly',n:3}],place=()=>group()%PLACE.length,placeImg=(i,k=S.set.dark)=>`home-${i%PLACE.length}${k?'n':''}.jpg`;
const TALK=[['Howdy, partner!','That lamp? Fifty bucks.'],['Do not ask.','I meant to do this.'],['Seen my other half?','I was warm once.'],['One more song!','This is my only chord.'],['I saw that.','Go on. I am watching.'],['Too fluffy to move.','No touching the hair.']];
const air=()=>{const p=S.set.dark?{d:'glim',n:9}:PLACE[place()];return `<div class="sky" aria-hidden="true">${Array.from({length:p.n},(_,i)=>{const s=`style="left:${(i*37+11)%88}%;--y:${26+i*17%30}%;--z:${[1,.65,.8,.55][i%4]};--h:${[0,150,300,60][i%4]}deg;animation-delay:${-(i*3.1)%14}s"`;return p.d==='leaf'||p.d==='glim'?`<i class="${p.d}" ${s}></i>`:`<img class="${p.d}" src="${A(p.d==='fly'?'p-butterfly.png':'p-balloon.png')}" alt="" ${s}>`}).join('')}</div>`};
// picture and air of the home, called again when Night is switched
function scene(){$('home').style.backgroundImage=`url(${A(placeImg(place()))})`;const s=$('home').querySelector('.sky');if(s)s.outerHTML=air()}
let talkT=0,talkN=0;
function talk(){const c=$('cat'),k=TALK[owned()-1];meow(.9+Math.random()*.3);c.classList.remove('hop');void c.offsetWidth;c.classList.add('hop');c.querySelector('.bub')?.remove();const b=document.createElement('div');b.className='bub';b.textContent=k[talkN++%k.length];b.style.bottom=c.querySelector('img').offsetHeight+14+'px';c.append(b);clearTimeout(talkT);talkT=setTimeout(()=>b.remove(),1900)}
function home(o={}){stop();$('game').classList.toggle('dark',!!S.set.dark);G=null;$('play').hidden=true;$('party').hidden=true;$('home').hidden=false;const g=group(),done=(S.lvl-1)%5,all=owned()>=PRIZE.length,L=lv(S.lvl),goal=barGoal(),sp=spinDay();
 const pin=i=>{const n=S.lvl-done-1+i,sc=lv(n).s,ok=i<=done;return `<div class="snap ${ok?'':i===done+1?'cur':'no'} ${o.up&&i===done?'new':''}" style="--r:${[-5,3,-2,5,-3][i-1]}deg;--y:${[0,9,13,9,0][i-1]}px"><div>${ok?im(`bg${sc}.jpg`,lv(n).f?'pg f':'pg'):i===5&&!all?im(`cat${owned()}.png`):n}</div></div>`},
 dock=(id,k,img,t,b)=>{const ok=unlocked(k);return `<button id="${id}" class="${ok?'':'lock'}">${im(img)}<small>${ok?t:'Level '+CFG.unlock[k]}</small>${ok&&b?`<em>${b}</em>`:''}</button>`};
 for(const p of[placeImg(place()+1),placeImg(place(),!S.set.dark)])new Image().src=A(p);
 scene();$('home').innerHTML=`${air()}<div class="top"><button class="rd" id="ha" aria-label="Album">${ic('book')}${S.newCat?'<em>!</em>':''}</button><div class="gft" title="Finish levels to open the gift">${im('gift.png')}${Array.from({length:goal},(_,i)=>`<i class="${i<S.bar?'on':''} ${o.up&&i===S.bar-1?'new':''}"></i>`).join('')}</div><button class="rd" id="hs" aria-label="Settings">${ic('gear')}</button></div>
 <div class="line"><svg viewBox="0 0 400 60" preserveAspectRatio="none"><path d="M0 4Q200 46 400 4"/></svg>${[1,2,3,4,5].map(pin).join('')}</div>
 <div id="cat" role="button" tabindex="0" aria-label="Pet the cat">${im(`cat${owned()-1}.png`)}</div><div class="tag">${PRIZE[owned()-1][0]}</div>
 <button id="start" class="btn ${L.hard?'pu':''}">${L.hard?'Hard Level':'Level'} ${S.lvl}</button>
 <div class="dock">${dock('hw','wheel','ic-wheel.png','Wheel',sp.left===CFG.spins?'1':'')}${dock('hd','daily','ic-daily.png','Daily',S.days[D()]?'':'!')}${dock('hk','keys','key.png','Keys','')}${dock('ht','tasks','p-clip.png','Tasks',jobsDone()&&!S.job.got?'!':'')}</div>`;
 ahead(S.lvl);on('start',()=>swap(()=>play(S.lvl)));on('hs',settings);on('cat',talk);$('cat').onkeydown=e=>{if(e.key==='Enter'||e.key===' '){e.preventDefault();talk()}};on('ha',()=>album(0));
 const lk=(id,k,f)=>on(id,()=>unlocked(k)?f():say('Reach level '+CFG.unlock[k],$('game').clientWidth/2,360));lk('hd','daily',()=>daily());lk('hw','wheel',wheel);lk('hk','keys',keyhunt);lk('ht','tasks',tasks);
 setTimeout(()=>{if($('home').hidden||!$('modal').hidden)return;if(S.bar>=goal){S.bar=0;S.barN++;save();return gift(CFG.barGift,'Gift unlocked!',()=>home(),true)}
  const t=tierAt(S.tier);if(S.keys>=t[0]){S.tier++;save();return gift(t[1],'Key Hunt reward',()=>home())}
  for(const [k,id,txt] of [['daily','hd','Daily Challenge is open: race the clock.'],['wheel','hw','The wheel is open: one free spin a day.'],['tasks','ht','Daily tasks are open: three small goals each day.'],['keys','hk','Key Hunt is open: 3 keys hide in every level.']])if(S.lvl>=CFG.unlock[k]&&!S.seen[k]){S.seen[k]=1;save();return modal(`<h2>New!</h2><p>${txt}</p><button class="btn wide" data-x>Nice</button>`,{x:false,c:'pu'})}},(o.up?1300:300)+(wiping?WIPE.ms:0))}
/* ---------- side features ---------- */
function settings(){const r=(k,i,t)=>`<div><button class="rd ${S.set[k]?'':'off'}" data-s="${k}" aria-pressed="${!!S.set[k]}" aria-label="${t}">${ic(i)}</button>${t}</div>`;
 modal(`<h2>Settings</h2><div class="tog">${r('sound','snd','Sound')}${r('music','mus','Music')}${r('dark','moon','Night')}</div>${G&&!G.over?'<button class="btn wide" id="ra">Restart level</button>':''}${G?`<button class="btn co wide" id="gh">Home</button>`:''}<h3>For testing the demo</h3><button class="btn go2 wide" id="sk" style="font-size:20px;min-height:48px">Skip to level ${S.lvl+1}</button><button class="btn go2 wide" id="rs" style="font-size:20px;min-height:48px">Start over</button>`,{close:()=>G||home()});
 if(G&&!G.over)on('ra',()=>{if(!G.found.length)return restart();modal(`<h2>Restart?</h2><p>The ${G.found.length} you found will hide again.</p><button class="btn wide" id="ry">Restart level</button><button class="btn co wide" id="rn">Keep playing</button>`);on('ry',restart);on('rn',()=>{onX=null;closeM()})});
 if(G)on('gh',()=>{onX=null;closeM();swap(home)});
 document.querySelectorAll('[data-s]').forEach(b=>b.onclick=()=>{S.set[b.dataset.s]=!S.set[b.dataset.s];save();$('game').classList.toggle('dark',S.set.dark);if(!G)scene();music();b.classList.toggle('off',!S.set[b.dataset.s]);b.setAttribute('aria-pressed',!!S.set[b.dataset.s])});
 on('sk',()=>{onX=null;closeM();swap(()=>{S.cur=null;if(S.lvl%5===0&&S.lvl/5<PRIZE.length)S.newCat=1;S.lvl++;S.seen.tut=1;save();home()})});on('rs',()=>{const t=S.set;S=fresh();S.set=t;save();onX=null;closeM();swap(()=>play(1))})}
// same level from zero: keys picked up in this try go back, used hints stay used
function restart(){const g=G;onX=null;closeM();swap(()=>{if(g.day)return playDaily(g.d,g.mode);S.keys=Math.max(0,S.keys-g.T.filter(t=>t.k==='k'&&g.found.includes(t.id)).length);S.cur=null;play(g.n)})}
function album(t){S.newCat=0;save();const n=owned();let h=`<div class="grid ph"${t?' inert':''}>${PRIZE.map((p,i)=>`<div class="${i<n?'':'no'}"><div>${im(`cat${i}.png`)}</div>${i<n?p[0]:`Level ${i*5}`}</div>`).join('')}</div>`;
 // the photo grid always sets the size, so both tabs share one popup size
 if(t===2)h+=`<div class="lst"><div class="grid ph me">${MEME.map((m,i)=>{const ok=S.memes[i];return `<div class="${ok?'':'no'}"><div>${im(`meme/${m.f}.webp`)}</div>${ok?`${m.name}<small>${m.top} ${m.bot}</small>`:`Level ${i+1}`}</div>`}).join('')}</div></div>`;
 if(t===1)h+=`<div class="lst">${SC.map((s,k)=>`<h3>${s.name} <span>${s.cats.filter((_,i)=>S.cats[k+'-'+i]).length} / ${s.cats.length}</span></h3><div class="grid small">${s.cats.map((c,i)=>`<div class="${S.cats[k+'-'+i]?'':'no'}">${(S.cats[k+'-'+i]?im(`e/${k}-${i}.webp`):'?')}</div>`).join('')}</div>`).join('')}</div>`;
 modal(`<h2>Album</h2><div class="tabs">${['Stars','Memes','All cats'].map((n,i)=>`<button class="${[0,2,1][i]===t?'on':''}" id="a${[0,2,1][i]}">${n}</button>`).join('')}</div><div class="alb">${h}</div>`,{close:()=>home(),c:'pu'});on('a0',()=>album(0));on('a1',()=>album(1));on('a2',()=>album(2))}
function daily(sel=new Date().getDate(),mode='Easy'){const n=new Date(),y=n.getFullYear(),m=n.getMonth(),last=new Date(y,m+1,0).getDate(),off=new Date(y,m,1).getDay(),key=d=>`${y}-${m+1}-${d}`,won=Array.from({length:last},(_,i)=>S.days[key(i+1)]).filter(Boolean).length;
 modal(`<h2>Daily Challenge</h2><p>${n.toLocaleString('en',{month:'long'})} · ${won} / ${last} won</p><div class="cal">${[...'SMTWTFS'].map(c=>`<span>${c}</span>`).join('')}${'<i></i>'.repeat(off)}${Array.from({length:last},(_,i)=>`<button data-d="${i+1}" ${i+1>n.getDate()?'disabled':''} class="${S.days[key(i+1)]?'won':''} ${i+1===sel?'sel':''}">${i+1}</button>`).join('')}</div>
 <div class="tabs">${Object.keys(CFG.daily).map(k=>`<button data-m="${k}" class="${k===mode?'on':''}">${k}</button>`).join('')}</div><p>${CFG.daily[mode].cats} cats, ${CFG.daily[mode].sec/60} minutes, 3 hearts</p><button class="btn wide" id="ds">Start</button>`,{close:()=>home(),c:'bl'});
 document.querySelectorAll('[data-d]').forEach(b=>b.onclick=()=>daily(+b.dataset.d,mode));document.querySelectorAll('[data-m]').forEach(b=>b.onclick=()=>daily(sel,b.dataset.m));on('ds',()=>{onX=null;closeM();swap(()=>playDaily(sel,mode))})}
function wheel(){const s=spinDay(),c=['#ffc93b','#f0705f','#5cc45f','#4fa8ec'];modal(`<h2>Lucky Wheel</h2><p>Every slice has the same chance. ${s.left} spins left today.</p><div class="wheel"><div class="ptr"><svg viewBox="0 0 24 24"><path d="M3 4h18L12 22z"/></svg></div><div class="dsk" id="dc" style="background:conic-gradient(from -22.5deg,${s.v.map((_,i)=>`${c[i%4]} ${i*45}deg ${i*45+45}deg`)})">${s.v.map((v,i)=>`<b style="transform:rotate(${i*45}deg) translateY(calc(min(280px,66cqw)*-.35))">${im('hint.png')}${v}</b>`).join('')}</div><div class="hub">${im('p-face.png')}</div></div><button class="btn wide" id="sp" ${s.left?'':'disabled'}>${!s.left?'Come back tomorrow':s.left===CFG.spins?'Free spin':ic('play')+' Spin again'}</button>`,{close:()=>home(),c:'bl'});
 const go=()=>{const i=Math.floor(Math.random()*8);s.left--;const w=s.v[i];s.v[i]++;S.hints+=w;save();$('sp').disabled=true;document.querySelector('[data-x]').hidden=true;onX=null;$('dc').style.transform=`rotate(${1800-i*45}deg)`;for(let k=0;k<16;k++)setTimeout(()=>sfx(700,.05,.05,'square'),k*k*14);setTimeout(()=>{S.hints-=w;onX=null;gift(w,'You won!',wheel)},4300)};
 if(s.left)on('sp',()=>{if(s.left===CFG.spins)go();else ad(()=>{wheel();setTimeout(go,50)})})}
const jobsDone=()=>CFG.tasks.every(([k,,n])=>job()[k]>=n);
function tasks(){const j=job(),ok=jobsDone();modal(`<h2>Daily Tasks</h2>${CFG.tasks.map(([k,l,n])=>`<div class="tier ${j[k]>=n?'ok':''}"><span>${l}</span><span><div class="pb"><i style="width:${Math.min(1,j[k]/n)*100}%"></i></div><span class="n">${Math.min(n,j[k])}/${n}</span></span></div>`).join('')}<p>Finish all three for ${CFG.taskGift} hints. New tasks at midnight.</p><button class="btn wide" id="jb" ${ok&&!j.got?'':'disabled'}>${j.got?'Claimed today':'Claim '+CFG.taskGift+' hints'}</button>`,{c:'go2',close:()=>home()});on('jb',()=>{j.got=1;save();onX=null;gift(CFG.taskGift,'Tasks complete!',()=>home())})}
function keyhunt(){modal(`<h2>Key Hunt</h2><p>Three keys hide in every level. They are optional, and the rewards never run out.</p><div class="tier"><span>You have</span><span>${im('key.png')}${S.keys}</span></div>${[0,1,2,3].map(i=>i+Math.max(0,S.tier-1)).map(i=>[...tierAt(i),i]).map(t=>`<div class="tier ${t[2]<S.tier?'ok':''}"><span>${im('key.png')}${t[0]} keys</span><span>${im('hint.png')}+${t[1]}</span></div>`).join('')}<button class="btn wide" data-x>Got it</button>`,{c:'go2'})}
/* ---------- level ---------- */
let G=null,s=1,x=0,y=0,raf=0;const view=$('view'),world=$('world'),TOP=52;
const rng=n=>()=>(n=(n*16807)%2147483647)/2147483647;
function pick(n,len,seed){const r=rng(seed*7919+13),a=Array.from({length:len},(_,i)=>i);for(let i=0;i<40;i++)r();for(let i=len-1;i;i--){const j=Math.floor(r()*(i+1));[a[i],a[j]]=[a[j],a[i]]}return a.slice(0,n)}
const IT={a:['bowl',60,52,48,34],b:['toy',68,50,56,32],k:['key',56,41,44,23]};
function build(sc,flip,ids,spots,m){const T=[],c=SC[sc],px=v=>flip?W-v:v;ids.forEach(i=>{const [cx,cy,r,l,t,w,h,...e]=c.cats[i];T.push({id:'c'+i,k:'c',i,e,x:px(cx),y:cy,r,l,t,w,h,src:A(`c/${sc}-${i}.webp`),fly:A(`e/${sc}-${i}.webp`)})});
 if(m!=null){const b=MEME[m].box,f=A(`meme/${MEME[m].f}.webp`);T.push({id:'m',k:'c',m,e:b,x:px(b[0]+b[2]/2),y:b[1]+b[3]/2,r:Math.max(b[2],b[3])/2,l:b[0],t:b[1],w:b[2],h:b[3],src:f,fly:f})}
 // a spot is the point of a flat surface the thing stands on; IT = file, size with shadow, size of the thing itself
 spots.forEach(([k,i])=>{const [cx,by]=c.spots[i],[f,w,h,iw,ih]=IT[k],l=cx-w/2,t=by-ih-6;T.push({id:k+i,k,x:px(cx),y:by-ih/2,r:28,l,t,w,h,e:[l+6,t+6,iw,ih],src:A(f+'-flat.webp'),fly:A(f+'-pop.webp')})});return T}
function start(o){stop();$('game').classList.toggle('dark',!!S.set.dark);G=o;$('home').hidden=true;$('play').hidden=false;$('party').hidden=true;$('dim').style.opacity=0;$('wand').hidden=true;$('coach').hidden=true;$('fx').innerHTML='';
 $('play').className=(o.hard?'hard ':'')+(o.day?'day bw':'');$('flip').className=o.flip?'f':'';$('over').innerHTML='';
 $('flip').innerHTML=`<img class="bg" src="${A(`bg${o.sc}.jpg`)}" alt="">`;
 o.T.forEach(t=>{if(t.fly){t.pre=new Image();t.pre.src=t.fly}const e=document.createElement('img');e.className=t.m==null?'t':'t mt';e.alt='';e.src=t.src;e.style.cssText=`left:${t.l}px;top:${t.t}px;width:${t.w}px;height:${t.h}px`;t.el=e;if(o.found.includes(t.id)){if(o.day)e.classList.add('got');else e.hidden=true}$('flip').append(e)});
 const bg=$('flip').firstChild,show=()=>{if(G===o)$('flip').style.opacity=1};if(!bg.complete){$('flip').style.opacity=0;bg.onload=bg.onerror=show}else show();
 s=min()*1.3;x=(view.clientWidth-W*s)/2;y=(view.clientHeight+TOP-W*s)/2;draw();hud();o.last=Date.now();o.run=0;o.miss=0;o.tick=setInterval(tick,200);if(!o.day)wandUp()}
/* ---------- screen change: a hole in the shape of a face, bowl, heart or star shrinks shut, then grows open ---------- */
const WIPE={ms:500,open:2.4,colors:['#ef7361','#f4a832','#2f9c95','#9a62db','#4f9fc9'],
 // distance from the middle to the edge, 96 directions, 1000 = full picture width (tools/unity/wipe_shapes.py)
 shapes:[[312,312,312,314,317,342,386,428,462,479,478,468,454,438,424,409,395,380,366,362,366,370,374,378,382,383,400,387,384,386,410,377,373,368,364,359,354,350,344,339,334,331,327,323,320,318,315,313,313,313,315,316,318,320,323,326,330,333,337,342,347,352,356,360,364,368,405,375,373,376,390,371,368,364,360,355,352,347,348,358,371,386,401,417,432,447,461,471,464,439,405,371,337,312,311,311],[290,286,286,283,285,296,301,301,294,288,294,303,312,321,330,338,344,347,348,349,350,354,358,364,372,383,396,411,424,427,423,415,404,392,379,366,354,342,331,322,314,307,301,296,292,288,286,285,285,285,286,289,292,297,302,309,315,323,333,344,355,368,382,396,409,421,430,435,432,420,404,392,381,373,366,360,357,355,354,353,349,342,333,323,314,307,308,310,306,296,283,286,302,310,311,304],[317,308,328,355,381,403,423,439,453,463,471,476,479,479,476,471,464,456,447,438,427,415,404,393,383,372,362,353,344,336,329,323,317,313,311,308,306,307,307,309,312,316,321,327,335,344,354,366,368,358,347,337,328,321,314,311,308,306,305,304,305,308,313,315,319,326,336,343,351,361,371,381,392,401,411,420,429,437,442,448,452,455,457,457,456,454,450,445,438,430,420,408,394,378,359,339],[417,412,396,371,346,323,304,286,273,262,257,262,273,288,306,325,349,377,401,416,420,414,398,377,356,337,319,305,295,283,286,303,322,346,372,401,428,451,464,463,449,424,395,367,344,323,306,291,281,282,294,311,331,354,381,412,442,465,473,469,449,419,389,359,333,312,294,295,308,321,337,355,375,395,412,424,424,415,396,371,345,321,302,285,271,260,257,263,274,288,304,321,344,368,392,409]]};
let wiping=false,wShape=-1,wColor=-1;
const other=(last,n)=>last<0?Math.floor(Math.random()*n):(last+1+Math.floor(Math.random()*(n-1)))%n;
function hole(open){const W0=$('game').clientWidth,H0=$('game').clientHeight,k=Math.hypot(W0,H0)*WIPE.open*open/1000,R=WIPE.shapes[wShape],n=R.length;
 const p=R.map((r,i)=>[W0/2+r*k*Math.sin(i*2*Math.PI/n),H0/2-r*k*Math.cos(i*2*Math.PI/n)]),mid=(a,b)=>`${((a[0]+b[0])/2).toFixed(1)} ${((a[1]+b[1])/2).toFixed(1)}`;
 const d=open<.0005?'':`M${mid(p[n-1],p[0])}`+p.map((a,i)=>`Q${a[0].toFixed(1)} ${a[1].toFixed(1)} ${mid(a,p[(i+1)%n])}`).join('')+'Z';
 $('wp').setAttribute('d',`M0 0H${W0}V${H0}H0Z`+d);$('wl').setAttribute('d',d);$('wl').setAttribute('stroke-width',H0*.007)}
const wipe=(from,to)=>new Promise(done=>{const t0=performance.now();(function step(now){const p=Math.min(1,Math.max(0,(now-t0)/WIPE.ms));hole(from>to?(1-p)*(1-p):p*p);p<1?requestAnimationFrame(step):done()})(t0)});
async function swap(f){if(wiping)return f();wiping=true;const i=$('iris');wShape=other(wShape,WIPE.shapes.length);wColor=other(wColor,WIPE.colors.length);
 i.innerHTML=`<svg width="100%" height="100%"><path id="wp" fill="${WIPE.colors[wColor]}" fill-rule="evenodd"/><path id="wl" fill="none" stroke="#2f211b" stroke-linejoin="round"/></svg>`;i.hidden=false;
 await wipe(1,0);f();const bg=G&&$('flip').querySelector('.bg');if(bg&&!bg.complete)await Promise.race([bg.decode().catch(()=>0),wait(6000)]);
 await wipe(0,1);i.hidden=true;i.innerHTML='';wiping=false}
function stop(){if(G)clearInterval(G.tick);cancelAnimationFrame(raf)}
// fetch the pictures of a level before it is opened
const AH=new Map();function ahead(n){const k=lv(n).s;if(AH.has(k))return;AH.set(k,[`bg${k}.jpg`,...SC[k].cats.map((_,i)=>`c/${k}-${i}.webp`)].map(p=>{const i=new Image();i.src=A(p);return i}))}
function play(n){setTimeout(()=>ahead(n+1),2500);const c=lv(n),sc=SC[c.s],ids=(c.ids||pick(Math.min(c.n,sc.cats.length),sc.cats.length,n)).filter(i=>c.m==null||!MEME[c.m].rep.includes(i));
 const nk=n>=CFG.unlock.keys?3:0,sp=pick((c.a||0)+(c.b||0)+nk,sc.spots.length,n+50),spots=sp.map((i,j)=>[j<(c.a||0)?'a':j<(c.a||0)+(c.b||0)?'b':'k',i]);
 if(!S.cur||S.cur.n!==n)S.cur={n,found:[],wand:0};
 // things already picked up in a saved try keep counting if their places changed
 for(const k of 'abk'){const now=spots.filter(p=>p[0]===k).map(p=>k+p[1]),had=S.cur.found.filter(f=>f[0]===k),keep=had.filter(f=>now.includes(f));S.cur.found=S.cur.found.filter(f=>f[0]!==k).concat(keep,now.filter(f=>!keep.includes(f)).slice(0,had.length-keep.length))}
 save();start({n,sc:c.s,flip:c.f,hard:c.hard,m:c.m,T:build(c.s,c.f,ids,spots,c.m),found:S.cur.found});
 if(n===1&&!S.seen.tut&&!S.cur.found.length)tutorial();else if((c.a&&!S.seen.a)||(c.b&&!S.seen.b)){const k=c.a&&!S.seen.a?'a':'b';S.seen[k]=1;save();coach(`New challenge!<br>Find the ${k==='a'?'cat bowls':'fish toys'} too.`,4500)}else if(nk&&!S.seen.kt){S.seen.kt=1;save();const t=G.T.find(t=>t.k==='k'&&!G.found.includes(t.id));if(t){look(t);ring(t,true);coach('Find the hidden keys<br>to win extra hints.',6000);setTimeout(()=>document.querySelector('.ring.dim')?.remove(),6000)}}else if(c.hard)coach('Hard level: more to find than usual!',3000)}
function playDaily(d,mode){const m=CFG.daily[mode],now=new Date(),sc=d%SC.length,seed=now.getMonth()*40+d;start({day:`${now.getFullYear()}-${now.getMonth()+1}-${d}`,d,mode,sc,flip:d%2,T:build(sc,d%2,pick(m.cats,SC[sc].cats.length,seed+99),[]),found:[],hearts:3,ms:m.sec*1000,lock:true});
 (async()=>{const me=G;while(wiping)await wait(50);for(const t of ['3','2','1','Go!']){if(G!==me)return;say(t,$('game').clientWidth/2,300);sfx(t==='Go!'?880:440,.2);await wait(700)}me.lock=false;me.last=Date.now()})()}
const left=(k)=>G.T.filter(t=>(k?t.k===k:t.k!=='k')&&!G.found.includes(t.id));
function hud(){if(G.ui)return hudUp();G.ui=1;const p=(k,a)=>G.T.some(t=>t.k===k)?`<div class="ob" data-c="${k}">${im(a)}<span class="n"></span></div>`:'',clock=()=>{const q=Math.ceil(G.ms/1000);return `${Math.floor(q/60)}:${String(q%60).padStart(2,'0')}`};G.clock=clock;$('hud').className='';
 $('hud').innerHTML=`<div class="film"></div>${G.day?`<div class="life"><div class="hp">${im('p-heart.png')}<b id="hp"></b></div><div class="ck" id="clk">${clock()}</div></div>`:''}<div class="panel ${new Set(G.T.filter(t=>t.k!=='k').map(t=>t.k)).size>2?'p3':''}">${p('c','p-face.png')}${p('a','bowl.png')}${p('b','toy.png')}</div><div class="rs"><button class="rd sq" id="hf" aria-label="See more of the scene"></button><button class="rd" id="hg" aria-label="Settings">${ic('gear')}</button></div>${G.T.some(t=>t.k==='k')?`<div class="kc" data-c="k" aria-label="Keys found">${im('key.png')}<span class="n"></span></div>`:''}`;
 $('hf').innerHTML=ic('fit');on('hf',()=>{if(G.tut)G.tut('zoom');const far=s<min()*1.12,b=far?min()*1.7:min(),a=s;$('hf').innerHTML=ic(far?'fit':'full');glide(p=>zoom((a+(b-a)*p)/s,view.clientWidth/2,(view.clientHeight+TOP)/2),260)});on('hg',settings);
 $('hint').innerHTML=im('hint.png')+'<em></em>';$('hint').hidden=!!G.day;hudUp()}
function hudUp(){document.querySelectorAll('#hud [data-c]').forEach(e=>{const k=e.dataset.c,n=left(k).length,q=e.querySelector('.n');if(k==='k')q.textContent=`${3-n}/3`;else if(n)q.textContent=n;else if(!q.firstElementChild)q.innerHTML=ic('ok')});if($('hp'))$('hp').textContent=G.hearts;$('hint').querySelector('em').textContent=G.free?'Free':S.hints||'+'}
function wandUp(){const n=left().length;if(G.day||G.n<CFG.wandFrom||!n||n>CFG.wandAt||S.cur.wand||G.T.length<15)return;if($('wand').hidden){$('wand').hidden=false;$('wand').innerHTML=im('wand.png')+`<em>${ic('play')}</em>`}}
let paused=false;function hold(){const p=!$('modal').hidden;if(G&&paused&&!p)G.last=Date.now();paused=p}
function tick(){if(!G||G.over)return;const now=Date.now();
 if(G.day&&!paused&&!G.lock&&!document.hidden){G.ms=Math.max(0,G.ms-Math.min(1000,now-(G.t||now)));if($('clk'))$('clk').textContent=G.clock();if(!G.ms)lose('Time is up')}G.t=now;
 if(!paused&&!G.day&&!G.tut&&now-G.last>CFG.nudgeMs){G.last=now;const c=left();if(c.length&&c.length<=8){const cx=(view.clientWidth/2-x)/s,cy=(view.clientHeight/2-y)/s,t=c.sort((a,b)=>Math.hypot(a.x-cx,a.y-cy)-Math.hypot(b.x-cx,b.y-cy))[0];t.el.classList.remove('wig');void t.el.offsetWidth;t.el.classList.add('wig');meow(1.15);const sx=x+t.x*s;if(sx<0||sx>view.clientWidth)say(sx<0?'‹ meow':'meow ›',sx<0?0:9999,view.clientHeight/2)}}}
/* camera */
const min=()=>Math.max(view.clientHeight-TOP,view.clientWidth)/W,max=()=>min()*3;
function draw(){s=Math.min(max(),Math.max(min(),s));x=Math.min(0,Math.max(view.clientWidth-W*s,x));y=Math.min(TOP,Math.max(view.clientHeight-W*s,y));world.style.transform=`translate(${x}px,${y}px) scale(${s})`}
function zoom(k,px,py){const o=s;s=Math.min(max(),Math.max(min(),s*k));x=px-(px-x)*s/o;y=py-(py-y)*s/o;draw()}
function glide(fn,ms){cancelAnimationFrame(raf);const a=performance.now();(function f(t){const p=Math.min(1,Math.max(0,(t-a)/ms));fn(p*(2-p));if(p<1)raf=requestAnimationFrame(f)})(a)}
function look(t,z){const a=[s,x,y],bs=z||Math.max(s,min()*1.7),bx=view.clientWidth/2-t.x*bs,by=(view.clientHeight+TOP)/2-t.y*bs;glide(p=>{s=a[0]+(bs-a[0])*p;x=a[1]+(bx-a[1])*p;y=a[2]+(by-a[2])*p;draw()},500)}
const at=e=>{const r=view.getBoundingClientRect();return[e.clientX-r.left,e.clientY-r.top]};
view.addEventListener('wheel',e=>{e.preventDefault();if(G&&G.tut)G.tut('zoom');cancelAnimationFrame(raf);zoom(Math.exp(-e.deltaY*.0015),...at(e))},{passive:false});
const Q=new Map();let mv=0,multi=false,vx=0,vy=0,lt=0;
view.addEventListener('pointerdown',e=>{if(e.button)return;cancelAnimationFrame(raf);try{view.setPointerCapture(e.pointerId)}catch(_){}if(!Q.size){mv=0;multi=false;vx=vy=0}Q.set(e.pointerId,{x:e.clientX,y:e.clientY});if(Q.size>1)multi=true;lt=e.timeStamp});
view.addEventListener('pointermove',e=>{const p=Q.get(e.pointerId);if(!p)return;const dx=e.clientX-p.x,dy=e.clientY-p.y;
 if(Q.size===2){const q=[...Q].find(a=>a[0]!==e.pointerId)[1],d0=Math.hypot(p.x-q.x,p.y-q.y),d1=Math.hypot(e.clientX-q.x,e.clientY-q.y),[ax,ay]=at({clientX:(e.clientX+q.x)/2,clientY:(e.clientY+q.y)/2});x+=dx/2;y+=dy/2;zoom(d1/Math.max(1,d0),ax,ay)}
 else{mv+=Math.hypot(dx,dy);if(mv>8){view.classList.add('drag');x+=dx;y+=dy;draw();const dt=Math.max(1,e.timeStamp-lt);vx=.6*vx+.4*dx/dt;vy=.6*vy+.4*dy/dt}}lt=e.timeStamp;p.x=e.clientX;p.y=e.clientY});
function up(e){if(!Q.delete(e.pointerId)||Q.size)return;view.classList.remove('drag');if(G&&G.tut&&(multi||mv>8))G.tut(multi?'zoom':'drag');if(e.type==='pointercancel'||multi)return;
 if(mv<=8)tap(...at(e));else if(e.timeStamp-lt<60&&Math.hypot(vx,vy)>.15){const a=x,b=y;glide(p=>{x=a+vx*220*p;y=b+vy*220*p;draw()},450)}}
view.addEventListener('pointerup',up);view.addEventListener('pointercancel',up);
/* finding */
function tap(px,py){if(!G||G.lock||G.over)return;const wx=(px-x)/s,wy=(py-y)/s;let b=null,bd=1e9;for(const t of G.T){if(G.found.includes(t.id))continue;const q=Math.hypot(t.x-wx,t.y-wy),l=G.flip?W-t.l-t.w:t.l,p=6/s;if((q<=Math.max(Math.min(t.r,46)*1.1,24/s)||wx>l-p&&wx<l+t.w+p&&wy>t.t-p&&wy<t.t+t.h+p)&&q<bd){bd=q;b=t}}
 if(b)return hit(b);if(G.day){G.hearts--;sfx(150,.25,.2,'square');say('Miss!',px,py-20,{k:'#8d1f18',ms:700});$('view').animate([{transform:'none'},{transform:'translateX(-7px)'},{transform:'translateX(7px)'},{transform:'none'}],180);hud();if(G.hearts<=0)lose('Out of hearts')}else sfx(300,.05,.04)}
const PR=[['Gotcha!','p-thumb.png','#1f7a28'],['Boop!','p-star.png','#a35a08'],['Purrfect!','p-heart.png','#a02b22'],['Busted!','hint.png','#1f4f8f'],['Sharp eyes!','p-crown.png','#8a4c05'],['Meowsome!','p-face.png','#8a3f10']],CB=['#2f211b','#1f7a3c','#2747a6','#7a2aa6','#a85d06'];
function combo(X,Y){const n=G.run/CFG.comboStep;if(n%1)return false;const c=Math.min(4,n);$('hud').className='c'+c;say(G.run+' in a row!',X,Y,{k:CB[c],ms:1500});[0,4,7,12].forEach((k,i)=>sfx(660*2**(k/12),.25,.1,'triangle',.1+i*.07));return true}
const bumpCount=(k='c')=>{const q=document.querySelector(`[data-c="${k}"]`);if(q){q.classList.remove('bump');void q.offsetWidth;q.classList.add('bump')}};
// the meme cat gets its own moment: jumps to the middle, says its line, then goes to the counter. Tap to skip
function memeShow(t,X,Y,w,done){const g=G,M=MEME[t.m],W0=$('game').clientWidth,H0=$('game').clientHeight,big=Math.min(W0*.62,H0*.4)*Math.min(1,t.w/t.h),e=document.createElement('div');g.lock=true;e.className='mm';
 e.innerHTML=`<i class="glow"></i><b class="ln">${M.top}</b><img src="${t.fly}" alt="" style="width:${big}px"><b class="ln b2">${M.bot}</b><small>Meme cat found!</small>`;$('game').append(e);
 const p=e.querySelector('img'),r=p.getBoundingClientRect(),q=$('game').getBoundingClientRect(),dx=X-(r.left-q.left+r.width/2),dy=Y-(r.top-q.top+r.height/2),k=w/r.width;
 p.animate([{transform:`translate(${dx}px,${dy}px) scale(${k})`},{transform:`translate(${dx}px,${dy-20}px) scale(${k*1.5}) rotate(-6deg)`,offset:.3},{transform:'scale(1.14) rotate(4deg)',offset:.72},{transform:'none'}],{duration:620,easing:'ease-out'});
 sfx(196,.12,.14,'square');sfx(262,.12,.14,'square',.13);sfx(392,.3,.16,'triangle',.28);setTimeout(()=>{if(G===g){meow(.62);around(3,W0/2,H0*.42,big*.62,big*.6,20)}},560);
 let out=false;const end=()=>{if(out)return;out=true;const c=document.querySelector('[data-c="c"] img').getBoundingClientRect(),a=p.getBoundingClientRect();e.classList.add('go');
  p.animate([{transform:'none'},{transform:`translate(${c.left+c.width/2-a.left-a.width/2}px,${c.top+c.height/2-a.top-a.height/2}px) scale(.12) rotate(-12deg)`}],{duration:420,easing:'cubic-bezier(.5,0,.8,.6)',fill:'forwards'}).onfinish=()=>{e.remove();g.lock=false;g.last=Date.now();sfx(1050,.08,.05);done()}};
 setTimeout(end,3000);setTimeout(()=>e.onclick=end,700)}
function hit(t,quiet){if(G.found.includes(t.id))return;const g=G,me=t.el,cat=t.k==='c';G.found.push(t.id);G.last=Date.now();if(cat){if(t.m==null)S.cats[G.sc+'-'+t.i]=1;else S.memes[t.m]=1;job('cats')}if(t.k==='k')S.keys++;save();document.querySelector('.ring:not(.dim)')?.remove();if(!G.tut)document.querySelector('.ring.dim')?.remove();
 G.run++;if(cat)meow(.9+Math.random()*.4);const f=523*2**([0,2,4,7,9][G.run%5]/12);sfx(f,.25);sfx(f*1.5,.25,.08,'triangle',.08);
 const E=t.e,ex=E[0]+E[2]/2,X=x+(G.flip?W-ex:ex)*s,Y=y+(E[1]+E[3]/2)*s,kind=Math.floor(Math.random()*SETS.length),last=!left().length,W0=$('game').clientWidth,H0=$('game').clientHeight;
 if(G.day)me.classList.add('got');else me.hidden=true;
 if(t.m!=null&&!quiet)return memeShow(t,X,Y,E[2]*s,()=>{if(G!==g)return;hud();bumpCount();if(g.tut)g.tut('found');if(last)return win(700);wandUp()});
 // the cat itself pops out of the scene in its own shape
 const box=Math.max(E[2],E[3])*s,big=Math.min(W0*.6,Math.max(cat?120:76,box*1.35)),bw=E[2]*s*big/box,bh=E[3]*s*big/box,e=document.createElement('img');e.src=t.fly;e.alt='';e.style.cssText=`left:${X-bw/2}px;top:${Y-bh/2}px;width:${bw}px;height:${bh}px;z-index:2;filter:drop-shadow(0 3px 3px #0005)`;
 const fl=G.flip?' scaleX(-1)':'',k0=box/big,fh=document.createElement('div');fh.className='flash';fh.style.cssText=`left:${X-big*.7}px;top:${Y-big*.7}px;width:${big*1.4}px;height:${big*1.4}px`;$('fx').append(fh,e);go(fh,[{transform:'scale(.4)',opacity:.95},{transform:'scale(1.1)',opacity:0}],320);
 around(kind,X,Y,big*.56,big*.5,last?22:15);
 hud();const c=document.querySelector(`[data-c="${t.k}"] img`)||(t.k==='k'?$('hg'):$('hud')),cr=c.getBoundingClientRect(),gr=$('game').getBoundingClientRect(),tx=cr.left-gr.left+cr.width/2-X,ty=cr.top-gr.top+cr.height/2-Y,end=34/big,tr=(a,b,z,r=0)=>`translate(${a}px,${b}px) rotate(${r}deg) scale(${z})${fl}`;
 const mx=last?W0/2-X:0,my=last?H0*.48-Y:0,T0=last?1500:480,T1=430,D0=T0+T1,bend=Math.min(90,Math.abs(tx-mx)*.3+20),arc=p=>[mx+(tx-mx)*p+Math.sin(p*Math.PI)*(tx<mx?bend:-bend),my+(ty-my)*p*p*.55+(ty-my)*p*.45],K=[{transform:tr(0,0,k0),offset:0},{transform:tr(0,0,1.16,-4),offset:110/D0},{transform:tr(0,0,.95,3),offset:200/D0},{transform:tr(0,0,1),offset:280/D0}];
 if(last)K.push({transform:tr(0,0,1),offset:420/D0},{transform:tr(mx*.55,my*.55-70,1.1,-8),offset:640/D0},{transform:tr(mx,my,1.25),offset:860/D0},{transform:tr(mx,my+8,1.45,0),offset:1000/D0},{transform:tr(mx,my,1.3,5),offset:1200/D0});
 K.push({transform:tr(mx,my,last?1.4:1.04),offset:T0/D0});for(let i=1;i<=6;i++){const [a,b]=arc(i/6);K.push({transform:tr(a,b,1+(end-1)*(i/6)**1.3,-10*i/6),offset:Math.min(1,(T0+T1*i/6)/D0)})}
 e.animate(K,{duration:D0,easing:'linear',fill:'forwards'});
 for(let i=0;i<11;i++)setTimeout(()=>{if(G!==g)return;const [a,b]=arc(i/11);for(let q=0;q<2;q++)go(part(kind,X+a+Math.random()*26-13,Y+b+Math.random()*26-13,11+Math.random()*13),[{transform:'scale(.4)',opacity:1},{transform:'scale(1)',offset:.3},{transform:`translateY(18px) rotate(${Math.random()*80-40}deg) scale(.2)`,opacity:0}],620)},T0+T1*i/11);
 if(last)setTimeout(()=>G===g&&around(kind,W0/2,H0*.48,90,80,18),900);
 setTimeout(()=>{e.remove();if(G!==g)return;bumpCount(t.k);around(kind,X+tx,Y+ty,24,22,7);sfx(1050,.08,.05)},D0);
 if(!quiet&&!last){const up=Y-big*.5-96;if(!combo(X,up<90?Y+big*.55:up)&&(G.run%4===2||Math.random()<.16)){const p=PR[Math.floor(Math.random()*PR.length)];say(p[0],X,up<90?Y+big*.5:up,{img:p[1],k:p[2]})}}else if(!last)combo(W0/2,H0*.4);
 if(G.tut)G.tut('found');if(last)return win();wandUp()}
$('wand').onclick=()=>ad(async()=>{if(!G||G.day)return;const g=G;S.cur.wand=1;save();$('wand').hidden=true;for(let i=0;i<CFG.wandFinds;i++){if(G!==g||g.over)return;const t=left()[0];if(!t)return;look(t);await wait(650);if(G===g)hit(t,true);await wait(500)}});
$('hint').onclick=()=>{if(!G||G.over)return;G.miss=1;let r=document.querySelector('.ring:not(.dim)'),t=r&&G.T.find(q=>q.id===r.dataset.id);if(!t){if(!S.hints&&!G.free)return modal(`<h2>No hints left</h2><p>Watch a video for 2 more, or keep looking. Cats meow when you are stuck.</p><button class="btn wide" id="mh">${ic('play')} Get 2 hints</button>`),on('mh',()=>ad(()=>{S.hints+=2;save();hud()}));
  const c=left();t=c.find(q=>q.k==='c')||c[0];if(!t)return;if(G.free)G.free=false;else S.hints--;save();hud();ring(t)}look(t);sfx(660,.2);if(G.tut)G.tut('hint')};
function ring(t,dim){const r=t.r*1.35,e=document.createElement('div');e.className='ring'+(dim?' dim':'');e.dataset.id=t.id;e.style.cssText=`left:${t.x-r}px;top:${t.y-r}px;width:${2*r}px;height:${2*r}px`;$('over').append(e)}
let ct;function coach(h,ms){clearTimeout(ct);$('coach').innerHTML=h;$('coach').hidden=!h;if(ms)ct=setTimeout(()=>$('coach').hidden=true,ms)}
function tutorial(){const t=G.T[0],g=G;look(t);ring(t,true);coach('Did you spot the cat?<br>Tap on it!');let st=0,zd=false;const hintStep=()=>{st=3;g.free=true;hud();coach('Tap the magnifier<br>to find a hidden cat.',6000)},done=()=>{G.tut=null;S.seen.tut=1;save()};
 G.tut=a=>{if(st===0&&a==='found'){st=1;$('over').innerHTML='';coach('More cats are hiding.<br>Drag to look around!',5000)}else if(a==='zoom'&&st<2)zd=true;else if(st===1&&a==='drag'){if(zd)return hintStep();st=2;coach(`Need a closer look?<br>${matchMedia('(pointer:coarse)').matches?'Pinch':'Scroll'} to zoom in.`,8000)}else if(st===2&&(a==='zoom'||a==='found'))hintStep();else if(st===3&&a==='found'){st=4;coach('');done()}else if(st===3&&a==='hint'){st=4;coach('Now find them all!',2500);done()}}}
/* ending */
async function win(delay=2150){const g=G;g.over=true;$('hint').hidden=$('wand').hidden=true;coach('');$('over').innerHTML='';if(!g.day){S.cur=null;S.lvl=Math.max(S.lvl,g.n+1);S.bar++;job('levels');if(g.n%5===0&&g.n/5<PRIZE.length)S.newCat=1}else{g.firstWin=!S.days[g.day];S.days[g.day]=g.mode;job('daily')}save();await wait(delay);if(G!==g)return;
 look({x:W/2,y:W/2},min());$('dim').style.opacity=.6;const n=g.T.filter(t=>t.k==='c').length;
 $('party').innerHTML=`<div class="pola"><div class="shot">${im(`bg${g.sc}.jpg`,g.flip?'pg f':'pg')}</div>${g.m!=null?`<img class="stk" src="${A(`meme/${MEME[g.m].f}.webp`)}" alt="">`:''}<b>${SC[g.sc].name}</b><small>All ${n} cats found</small>${g.miss?'':`<div class="stamp">No<br>hints!</div>`}</div><div class="snapf"></div>`;$('party').hidden=false;
 setTimeout(()=>{if(G!==g)return;sfx(1900,.04,.09,'square');sfx(900,.06,.09,'square',.07);jingle();confetti(46)},750);
 let done=false;const next=()=>{if(done||G!==g)return;done=true;if(g.day){return swap(()=>{home();setTimeout(()=>g.firstWin?gift(1,'Daily reward',()=>daily(g.d,g.mode)):daily(g.d,g.mode),450)})}if(g.n%5===0&&g.n/5<PRIZE.length){$('party').hidden=true;return newCat(g.n/5)}swap(()=>home({up:true}))};
 $('party').onclick=()=>next();setTimeout(next,3700)}
function newCat(i){full(`<h2 class="w">New album photo!</h2><div class="pola dev"><div class="shot">${im(`cat${i}.png`)}</div><b>${PRIZE[i][0]}</b><small>${PRIZE[i][1]}</small></div><button class="btn" style="margin-top:5cqh">Stick it in</button>`,()=>swap(()=>home({up:true})));sfx(1900,.04,.09,'square');setTimeout(()=>{jingle();confetti(60)},900);setTimeout(()=>meow(),1500)}
function lose(why){const g=G;if(g.over)return;g.over=true;const n=left('c').length;modal(`<h2>${why}</h2>${im('cat2.png','pic')}<p>Only ${n} ${n===1?'cat':'cats'} to go</p><button class="btn wide" id="kg">${ic('play')} Keep going: +30 s, +1 heart</button><button class="btn go2 wide" id="ta">Try again</button>`,{c:'bl',close:()=>{home();daily(g.d,g.mode)}});sfx(300,.3);sfx(220,.5,.12,'triangle',.25);
 on('kg',()=>{onX=null;ad(()=>{g.over=false;g.ms+=30000;g.hearts=Math.max(1,g.hearts+1);g.t=Date.now();hud()})});on('ta',()=>{onX=null;closeM();swap(()=>playDaily(g.d,g.mode))})}
new ResizeObserver(()=>{if(G)draw()}).observe(view);
/* ---------- boot: first run goes straight into level 1 ---------- */
(async()=>{$('game').classList.toggle('dark',S.set.dark);const L=[placeImg(place()),'gift.png','hint.png','bowl.png','toy.png','wand.png','ic-daily.png','ic-wheel.png','p-face.png','p-star.png','p-heart.png','p-balloon.png','p-butterfly.png','p-bubble.png','p-fish.png','p-thumb.png','p-crown.png','p-clip.png','ic-cup.png','cat1.png','cat2.png','cat3.png','cat4.png','cat5.png','bg0.jpg','bg1.jpg','bg2.jpg','cat0.png','key.png'];let k=0;await Promise.all([wait(900),...L.map(n=>new Promise(r=>{const i=new Image();i.onload=i.onerror=()=>{$('ld').style.width=++k/L.length*100+'%';r()};i.src=A(n)}))]);
 await wait(200);swap(()=>{$('splash').remove();if(S.lvl===1&&!S.seen.tut)play(1);else home()})})();
