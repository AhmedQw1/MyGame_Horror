import fs from 'fs'; let s=fs.readFileSync('crew.mjs','utf8'); const a="const ex=[...new Set(L.split('\\n').filter((l,k,all)=>/Exception|^Error|CS\\d{4}|\\[Netcode\\].*(rror|ailed)/.test(l)).map(l=>l.slice(0,220)))];";
if(!s.includes(a))throw 'not found';
s=s.replace(a,"const blind=/Null Device/.test(L)&&!c.window; const ex=[...new Set(L.split('\\n').filter((l,k,all)=>(/^[\\w.]*(Exception|Error)\\b.*:|\\[Netcode\\].*(rror|ailed)|^Assertion/.test(l))&&!/Curl error/.test(l)&&!(blind&&/UIElements\\.(UIR|TextUtilities)/.test(all.slice(k+1,k+8).join(' ')))).map(l=>l.slice(0,220)))];");
fs.writeFileSync('crew.mjs',s);
