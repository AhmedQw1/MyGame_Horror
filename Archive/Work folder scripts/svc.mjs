import fs from 'fs';
const id=fs.readFileSync('proj/ProjectSettings/ProjectSettings.asset','utf8').match(/cloudProjectId: (\S+)/)[1];
const H={'ProjectId':id,'Content-Type':'application/json'};
const show=async(n,r)=>{const t=await r.text();console.log(n,r.status,t.replace(/"(idToken|sessionToken|key|connectionData|allocationIdBytes|hostConnectionData)":"[^"]*"/g,'"$1":"…"').slice(0,420));try{return JSON.parse(t)}catch{return {}}};
let r=await fetch('https://player-auth.services.api.unity.com/v1/authentication/anonymous',{method:'POST',headers:H,body:'{}'});const a=await show('sign in',r);if(!a.idToken)process.exit();
const B={...H,Authorization:'Bearer '+a.idToken};
r=await fetch('https://relay-allocations.services.api.unity.com/v1/regions',{headers:B});await show('regions',r);
r=await fetch('https://relay-allocations.services.api.unity.com/v1/allocate',{method:'POST',headers:B,body:JSON.stringify({maxConnections:3})});const al=await show('relay',r);
if(al.data){r=await fetch('https://relay-allocations.services.api.unity.com/v1/joincode',{method:'POST',headers:B,body:JSON.stringify({allocationId:al.data.allocation.allocationId})});await show('code',r);}
r=await fetch('https://lobby.services.api.unity.com/v1/query',{method:'POST',headers:B,body:JSON.stringify({count:5})});await show('room list',r);
