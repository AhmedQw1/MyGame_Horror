// Every component gets a file with its own name. Unity can not load the others from a built game.
import fs from 'fs'; const D='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/Scripts/';
const src=process.argv.slice(2).map(a=>a.split(':'));
for(const [file,which] of src){ const move=which.split(',');
  const text=fs.readFileSync(D+file,'utf8').replace(/\r\n/g,'\n'), i=text.indexOf('\nnamespace MonsterSuit\n{\n'), head=text.slice(0,i), body=text.slice(i+'\nnamespace MonsterSuit\n{\n'.length, text.lastIndexOf('\n}'));
  const lines=body.split('\n'), chunks=[]; let cur=[], depth=0, name=null;
  for(const l of lines){ const at=depth===0&&/^\s{4}(public|internal|static|sealed|abstract|partial|class|struct|enum)/.exec(l); if(at&&!name){const m=/(class|struct|enum)\s+(\w+)/.exec(l); if(m)name=m[2];} cur.push(l); const s=l.replace(/"(?:[^"\\]|\\.)*"/g,'""').replace(/'(?:[^'\\]|\\.)'/g,"''").replace(/\/\/.*$/,''); for(const c of s){if(c==='{')depth++; if(c==='}')depth--;} if(name&&depth===0&&/[}]/.test(s)){chunks.push({name,text:cur.join('\n').replace(/^\n+/,'')});cur=[];name=null;} }
  if(cur.join('').trim()) console.log('rest in',file,cur.join('|').slice(0,200));
  const own=file; let left=head+'\nnamespace MonsterSuit\n{\n'; const stay=chunks.filter(c=>!move.includes(c.name)); fs.writeFileSync(D+file,left+stay.map(c=>c.text).join('\n\n')+'\n}\n'); console.log(file,'keeps',stay.map(c=>c.name).join(' '));
  for(const c of chunks.filter(c=>move.includes(c.name))){const to=D+c.name+'.cs'; if(c.name!==own&&fs.existsSync(to)){console.log('EXISTS',c.name);continue} fs.writeFileSync(to,head+'\nnamespace MonsterSuit\n{\n'+c.text+'\n}\n'); console.log(file,'->',c.name,c.text.split('\n').length)}

}
