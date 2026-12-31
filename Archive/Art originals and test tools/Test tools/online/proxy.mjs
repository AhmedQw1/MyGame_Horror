// A bad line between a friend and the host: delay, jitter, lost packets, and complete cuts while a file with a given name exists.
import dgram from 'dgram'; import fs from 'fs';
export function proxy({listen,target=7777,delay=0,jitter=0,loss=0,cut=null}){
  const door=dgram.createSocket('udp4'), lines=new Map(), stat={passed:0,lost:0,cut:0,bytesUp:0,bytesDown:0};
  const isCut=()=>{const t=Date.now(); if(t-(isCut.at||0)>50){isCut.at=t;isCut.on=(cut||[]).some(([a,b])=>fs.existsSync(a)&&!fs.existsSync(b))} return isCut.on};
  const pass=(send)=>{ if(isCut()){stat.cut++;return} if(Math.random()*100<loss){stat.lost++;return} stat.passed++; const d=delay+Math.random()*jitter; d>0?setTimeout(send,d):send() };
  door.on('message',(m,r)=>{const k=r.address+':'+r.port; let o=lines.get(k); if(!o){o=dgram.createSocket('udp4'); lines.set(k,o); o.on('message',b=>pass(()=>{stat.bytesDown+=b.length;try{door.send(b,r.port,r.address)}catch{}})); o.on('error',()=>{})} pass(()=>{stat.bytesUp+=m.length;try{o.send(m,target,'127.0.0.1')}catch{}})});
  door.on('error',e=>console.log('proxy',e.message)); door.bind(listen,'127.0.0.1');
  return {stat,close(){door.close();for(const o of lines.values())o.close()}};
}
