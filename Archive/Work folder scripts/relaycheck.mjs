// Asks for one relay place and looks which of its doors answer from this network.
import fs from 'fs'; import dgram from 'dgram'; import tls from 'tls'; import {spawnSync} from 'child_process';
const id=fs.readFileSync('proj/ProjectSettings/ProjectSettings.asset','utf8').match(/cloudProjectId: (\S+)/)[1], H={'ProjectId':id,'Content-Type':'application/json'};
let r=await fetch('https://player-auth.services.api.unity.com/v1/authentication/anonymous',{method:'POST',headers:H,body:'{}'});const a=await r.json();const B={...H,Authorization:'Bearer '+a.idToken};
r=await fetch('https://relay-allocations.services.api.unity.com/v1/allocate',{method:'POST',headers:B,body:JSON.stringify({maxConnections:3})});const al=(await r.json()).data.allocation;
console.log(al.region); for(const e of al.serverEndpoints)console.log(' ',e.connectionType,e.network,e.secure,e.host,e.port);
const d=al.serverEndpoints.find(e=>e.connectionType==='dtls'); const o=spawnSync('openssl',['s_client','-dtls1_2','-connect',d.host+':'+d.port,'-brief'],{input:'',timeout:8000,encoding:'utf8'}); console.log('dtls:',o.status,o.error?.code||'',(o.stdout+o.stderr).replace(/\s+/g,' ').slice(0,300));
const s=al.serverEndpoints.find(e=>e.connectionType==='wss'); if(s)await new Promise(done=>{const t=Date.now(),c=tls.connect({host:s.host,port:s.port,servername:s.host,timeout:8000},()=>{console.log('wss: tls ok after',Date.now()-t,'ms, trusted',c.authorized);c.destroy();done()});c.on('error',e=>{console.log('wss:',e.message);done()});c.on('timeout',()=>{console.log('wss: no answer');c.destroy();done()})});
// a plain question over UDP to a public time server: does UDP leave this network at all?
await new Promise(done=>{const u=dgram.createSocket('udp4'),q=Buffer.alloc(48);q[0]=0x1b;const t=setTimeout(()=>{console.log('udp: no answer from a time server');u.close();done()},4000);u.on('message',()=>{clearTimeout(t);console.log('udp: a time server answers');u.close();done()});u.send(q,123,'time.windows.com')});
