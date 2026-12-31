import fs from 'fs'; const f='new60/pick.mjs'; let t=fs.readFileSync(f,'utf8')
t=t.replace("const html=`<body><script>","const html=`<body>${jobs.map((j,i)=>`<img id=i${i} src=\"file:///${j.f}\">`).join('')}<script>").replace("(async()=>{const out=[];for(const j of J){const i=new Image();i.src='file:///'+j.f;await i.decode();","onload=()=>{const out=[];for(const [z,j] of J.entries()){const i=document.getElementById('i'+z);").replace("+'\\\\nEND'})()</script>","+'\\\\nEND'}</script>")
fs.writeFileSync(f,t)
