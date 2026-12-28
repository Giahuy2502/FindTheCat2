const $=i=>document.getElementById(i),q=$('q'),R=$('results'),root=document.body.dataset.root;
$('menuBtn').onclick=()=>$('sidebar').classList.toggle('open');
const N=s=>s.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g,'').replace(/đ/g,'d');
q.oninput=()=>{const w=N(q.value.trim()).split(/\s+/).filter(Boolean);R.textContent='';R.hidden=!w.length;if(!w.length)return;
 const has=(s,x)=>N(s).includes(x),hit=INDEX.map(p=>({p,s:w.every(x=>has(p.t,x))?2:w.every(x=>has(p.t+' '+p.d+' '+p.x,x))?1:0})).filter(h=>h.s).sort((a,b)=>b.s-a.s).slice(0,10);
 if(!hit.length){const d=document.createElement('a');d.textContent='Không có trang nào khớp. Thử từ khác, ví dụ "kính lúp".';R.append(d)}
 hit.forEach(({p})=>{const a=document.createElement('a'),s=document.createElement('small');a.href=root+p.u;a.textContent=p.t;s.textContent=p.d;a.append(s);R.append(a)})};
document.addEventListener('keydown',e=>{if(e.key==='/'&&document.activeElement!==q){e.preventDefault();q.focus()}if(e.key==='Escape'){R.hidden=true;document.querySelector('.lbox')?.remove()}});
document.addEventListener('click',e=>{if(!e.target.closest('.search'))R.hidden=true;
 const z=e.target.closest('img.zoomable');if(z&&!z.closest('a')){const b=document.createElement('div'),i=new Image(),c=document.createElement('p');b.className='lbox';i.src=z.src;c.textContent=z.alt;b.append(i,c);b.onclick=()=>b.remove();document.body.append(b)}});
const m=$('mapOn');if(m)m.onchange=()=>$('scene').classList.toggle('on',m.checked);
document.querySelector('.sidebar li.cur')?.scrollIntoView({block:'nearest'});
// biểu đồ cột theo level
const fmt=v=>v.toLocaleString('vi-VN'),tip=document.createElement('div');tip.className='tip';tip.hidden=true;document.body.append(tip);
document.querySelectorAll('.ch').forEach(el=>{const k=el.dataset.k,u=el.dataset.u,W=460,H=150,x0=32,b=H-18,mx=Math.max(...LEVELS.map(l=>l[k])),st=[1,2,5,10,20,25,50].find(s=>mx/s<=4.5)||50,top=Math.ceil(mx/st)*st,cw=(W-x0)/LEVELS.length,y=v=>b-v/top*(b-8);
 let s='';for(let v=0;v<=top;v+=st)s+=`<line x1="${x0}" x2="${W}" y1="${y(v)}" y2="${y(v)}" stroke="#e6e9e3"/><text x="${x0-5}" y="${y(v)+3.5}" text-anchor="end" font-size="10" fill="#5f6d6a">${v}</text>`;
 LEVELS.forEach((l,i)=>{const h=l.n>=10&&l.n%5==0,x=x0+i*cw,t=`Level ${l.n}, ${l.name}: ${fmt(l[k])}${u}`;s+=`<a href="../levels/level-${String(l.n).padStart(2,'0')}.html" data-t="${t}" aria-label="${t}"><rect x="${x}" y="0" width="${cw}" height="${b}" fill="transparent"/><rect class="v" x="${x+1}" y="${y(l[k])}" width="${cw-2}" height="${b-y(l[k])}" rx="2" fill="${h?'#6b45b5':'#7fb0a4'}"/></a>`;if(l.n==1||l.n%5==0)s+=`<text x="${x+cw/2}" y="${H-4}" text-anchor="middle" font-size="10" fill="#5f6d6a">${l.n}</text>`});
 el.innerHTML=`<svg viewBox="0 0 ${W} ${H}">${s}</svg>`;
 el.onmousemove=e=>{const a=e.target.closest('a');tip.hidden=!a;if(a){tip.textContent=a.dataset.t;tip.style.left=Math.min(e.clientX+12,innerWidth-tip.offsetWidth-8)+'px';tip.style.top=e.clientY-34+'px'}};el.onmouseleave=()=>tip.hidden=true});
