import fs from 'fs'; let t=fs.readFileSync('try.sh','utf8'); t=t.replace('-look "$look" ','${look:+-look "$look"} '); fs.writeFileSync('try.sh',t); console.log(t.slice(100));
