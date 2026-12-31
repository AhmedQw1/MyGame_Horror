// how loud low, middle and high tones are at each place: steady part (middle of all quarter seconds) and strongest quarter second
import fs from 'fs'; const d=process.argv[2]; const db=x=>(10*Math.log10(x+1e-12)).toFixed(0).padStart(4)
for(const f of fs.readdirSync(d).filter(f=>f.endsWith('.wav'))){ const b=fs.readFileSync(d+'/'+f); let p=12,ch=2,rate=48000,bits=16,fmt=1,data; while(p+8<=b.length){const id=b.toString('latin1',p,p+4),n=b.readUInt32LE(p+4); if(id==='fmt '){fmt=b.readUInt16LE(p+8);ch=b.readUInt16LE(p+10);rate=b.readUInt32LE(p+12);bits=b.readUInt16LE(p+22)} if(id==='data'){data=b.subarray(p+8,p+8+n);break} p+=8+n+(n&1)}
 const N=Math.floor(data.length/(bits/8)/ch), at=i=>{let s=0;for(let c=0;c<ch;c++)s+=fmt===3?data.readFloatLE((i*ch+c)*4):data.readInt16LE((i*ch+c)*2)/32768;return s/ch}
 // three one-pole low passes split the sound into four bands
 const cut=[150,600,2500].map(q=>1-Math.exp(-2*Math.PI*q/rate)), st=[0,0,0,0,0,0]; const step=rate>>2, out=[[],[],[],[]]; let e=[0,0,0,0],n=0
 for(let i=0;i<N;i++){const v=at(i); const lp=[]; for(let k=0;k<3;k++){st[k*2]+=cut[k]*(v-st[k*2]);st[k*2+1]+=cut[k]*(st[k*2]-st[k*2+1]);lp.push(st[k*2+1])} const q=[lp[0],lp[1]-lp[0],lp[2]-lp[1],v-lp[2]]; for(let k=0;k<4;k++)e[k]+=q[k]*q[k]; if(++n===step){for(let k=0;k<4;k++)out[k].push(e[k]/step);e=[0,0,0,0];n=0}}
 console.log(f.replace('out_','').replace('.wav','').padEnd(12), ['<150','<600','<2500','high'].map((w,k)=>{const s=out[k].sort((a,b)=>a-b); return w+' '+db(s[s.length>>1])+' /'+db(s[s.length-1])}).join('  '))}
