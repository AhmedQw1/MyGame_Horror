import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [a,b,many] of pairs){ const n=t.split(a).length-1; if(many?n<1:n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.split(a).join(b); } if(crlf) t=t.replace(/\n/g,'\r\n'); fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('Scripts/AutoTest.cs',[
 ['        IEnumerator Calm()\n','        IEnumerator Calm(float fast = 0)\n'],
 ['Time.timeScale = float.Parse(Arg("-msfast") ?? "1", CultureInfo.InvariantCulture);','Time.timeScale = fast > 0 ? fast : float.Parse(Arg("-msfast") ?? "1", CultureInfo.InvariantCulture);'],
]);
sub('Scripts/AutoTest.Crew.cs',[
 ['                case "still": if (me != null)','                case "calm": StartCoroutine(Calm(Real(A(1), 1))); break;\n                case "still": if (me != null)'],
]);
