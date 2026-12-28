// Bản thử cảm giác cho ý tưởng "Đèn Pin Tìm Mèo". Hình vẽ bằng canvas, không dùng tài nguyên của game gốc.
(()=>{const box=document.getElementById('demo'),c=box.querySelector('canvas'),g=c.getContext('2d'),W=c.width=960,H=c.height=600,
 left=document.getElementById('left'),rad=document.getElementById('rad');
const room=document.createElement('canvas');room.width=W;room.height=H;const dark=document.createElement('canvas');dark.width=W;dark.height=H;
const cats=[[118,196,.55,'#c98a4b'],[392,150,.5,'#6d6a75'],[618,392,.6,'#d9c7a8'],[846,236,.5,'#3f3b45'],[262,498,.62,'#b0683a'],[742,528,.55,'#8b8794']];
let found,px=480,py=300,glow;
const r=(x,col,a,b,w,h)=>{x.fillStyle=col;x.beginPath();x.roundRect(a,b,w,h,6);x.fill()};
function cat(x,[a,b,s,col]){x.save();x.translate(a,b);x.scale(s,s);x.fillStyle=col;x.beginPath();x.ellipse(0,26,27,30,0,0,7);x.fill();
 x.beginPath();x.moveTo(-23,-12);x.lineTo(-20,-41);x.lineTo(-3,-26);x.lineTo(4,-26);x.lineTo(20,-41);x.lineTo(23,-12);x.fill();x.beginPath();x.ellipse(0,-9,25,21,0,0,7);x.fill();
 x.strokeStyle=col;x.lineWidth=9;x.lineCap='round';x.beginPath();x.moveTo(22,44);x.quadraticCurveTo(52,38,42,8);x.stroke();
 x.fillStyle='#f4e36b';for(const e of[-10,10]){x.beginPath();x.ellipse(e,-10,5,6,0,0,7);x.fill()}x.fillStyle='#1a1a1a';for(const e of[-10,10]){x.beginPath();x.ellipse(e,-10,1.8,5,0,0,7);x.fill()}x.restore()}
function build(){const x=room.getContext('2d');r(x,'#d9b98c',0,0,W,430);for(let i=0;i<W;i+=48)r(x,i%96?'#d2b083':'#dcc096',i,0,48,430);r(x,'#8a5a3a',0,430,W,170);for(let i=0;i<W;i+=120)r(x,'#7d5033',i,430,3,170);
 r(x,'#5b3a28',50,220,230,16);const bk=['#b5493a','#2f6f66','#d99a37','#44527d','#7a4c70','#4f7a3f'];for(let i=0;i<9;i++)r(x,bk[i%6],150+i*14,170+(i%3)*7,12,50-(i%3)*7);
 r(x,'#6b442e',330,60,190,150);r(x,'#23364f',342,72,166,126);r(x,'#6b442e',421,72,8,126);
 r(x,'#3f6f68',500,330,300,110);r(x,'#4b8279',480,300,340,70);r(x,'#355f59',470,330,40,120);r(x,'#355f59',790,330,40,120);r(x,'#d9c7a8',580,340,70,50);r(x,'#e0874d',690,342,64,46);
 r(x,'#4a2f22',850,250,90,210);r(x,'#5b3a28',858,262,74,56);r(x,'#5b3a28',858,326,74,56);r(x,'#5b3a28',858,390,74,56);
 r(x,'#a8543a',180,470,190,90);x.fillStyle='#b98c5a';for(let i=0;i<10;i++){x.beginPath();x.arc(80+i*8,440-(i%4)*24,24,0,7);x.fillStyle=i%2?'#3f7a4a':'#56935b';x.fill()}r(x,'#b0683a',82,440,70,64);
 r(x,'#8b8794',660,540,60,34);r(x,'#6d6a75',420,176,60,32);r(x,'#d99a37',780,560,90,12);cats.forEach(k=>cat(x,k))}
function reset(){found=new Set();glow=cats.map(()=>0);left.textContent=cats.length;draw()}
function hole(d,x,y,R,a){const k=d.createRadialGradient(x,y,R*.25,x,y,R);k.addColorStop(0,`rgba(0,0,0,${a})`);k.addColorStop(1,'rgba(0,0,0,0)');d.fillStyle=k;d.fillRect(x-R,y-R,R*2,R*2)}
function draw(){const d=dark.getContext('2d');d.globalCompositeOperation='source-over';d.clearRect(0,0,W,H);d.fillStyle=found.size===cats.length?'rgba(12,16,28,0)':'rgba(10,14,26,.955)';d.fillRect(0,0,W,H);d.globalCompositeOperation='destination-out';
 cats.forEach((k,i)=>glow[i]&&hole(d,k[0],k[1],190*glow[i],.95));if(found.size<cats.length)hole(d,px,py,+rad.value,1);
 g.drawImage(room,0,0);g.drawImage(dark,0,0);cats.forEach((k,i)=>{if(found.has(i)){g.strokeStyle='#ffd35c';g.lineWidth=5;g.beginPath();g.arc(k[0],k[1],44,0,7);g.stroke()}});
 if(found.size===cats.length){g.fillStyle='#17594f';g.beginPath();g.roundRect(W/2-190,18,380,58,12);g.fill();g.fillStyle='#fff';g.font='700 26px sans-serif';g.textAlign='center';g.fillText('Sáng cả phòng, đủ 6 mèo!',W/2,56)}}
const pos=e=>{const b=c.getBoundingClientRect();px=(e.clientX-b.left)*W/b.width;py=(e.clientY-b.top)*H/b.height};
box.onpointermove=e=>{pos(e);draw()};
box.onpointerdown=e=>{pos(e);cats.forEach((k,i)=>{if(!found.has(i)&&Math.hypot(px-k[0],py-k[1])<44){found.add(i);left.textContent=cats.length-found.size;const t0=performance.now();(function f(t){glow[i]=Math.min(1,Math.max(.01,(t-t0)/450));draw();if(glow[i]<1)requestAnimationFrame(f)})(t0)}});draw()};
rad.oninput=draw;document.getElementById('again').onclick=reset;build();reset()})();
