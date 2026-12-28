const q=document.getElementById('q'),R=document.getElementById('results'),root=document.body.dataset.root;
document.getElementById('menuBtn').onclick=()=>document.getElementById('sidebar').classList.toggle('open');
const N=s=>s.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g,'').replace(/đ/g,'d');
q.oninput=()=>{const w=N(q.value.trim()).split(/\s+/).filter(Boolean);R.textContent='';R.hidden=!w.length;if(!w.length)return;
 const hit=INDEX.map(p=>({p,s:w.every(x=>N(p.t).includes(x))?2:w.every(x=>N(p.t+' '+p.d+' '+p.x).includes(x))?1:0})).filter(h=>h.s).sort((a,b)=>b.s-a.s).slice(0,9);
 if(!hit.length){const d=document.createElement('a');d.textContent='Không có trang nào khớp. Thử từ khác, ví dụ "quảng cáo".';R.append(d)}
 hit.forEach(({p})=>{const a=document.createElement('a');a.href=root+p.u;a.textContent=p.t;const s=document.createElement('small');s.textContent=p.d;a.append(s);R.append(a)})};
document.addEventListener('keydown',e=>{if(e.key==='/'&&document.activeElement!==q){e.preventDefault();q.focus()}if(e.key==='Escape'){R.hidden=true}});
document.addEventListener('click',e=>{if(!e.target.closest('.search'))R.hidden=true});
