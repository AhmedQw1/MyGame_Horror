import fs from 'fs';
const f='st2/Assets/MonsterSuit/Editor/Furnish.Show.cs'; let t=fs.readFileSync(f,'utf8'); const a=t.indexOf('using (Track("seat"))'), b=t.indexOf('\n',a); let l=t.slice(a,b); const n=l.split('Beam("wood"').length-1; if(n<3) throw 'seat '+n; t=t.slice(0,a)+l.replaceAll('Beam("wood"','Beam("bench"')+t.slice(b); fs.writeFileSync(f,t); console.log(n+' parts of a seat');
