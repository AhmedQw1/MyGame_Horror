import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [a,b,many] of pairs){ const n=t.split(a).length-1; if(many?n<1:n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.split(a).join(b); } if(crlf) t=t.replace(/\n/g,'\r\n'); fs.writeFileSync(root+file,t); console.log('ok '+file); }
// The walk test must not walk through a list that changes under it.
sub('Scripts/AutoTest.Roam.cs',[['foreach (var i in Item.All) i.gameObject.SetActive(false);','foreach (var i in Item.All.ToArray()) i.gameObject.SetActive(false);']]);
// The look "merry" and the big bear "Merry" wrote into one file, because Windows does not tell big from small letters.
sub('Editor/Art.cs',[
 ['{ "merry", T("curly_teddy_natural", 0.9f, "b07a26") }','{ "merry fur", T("curly_teddy_natural", 0.9f, "b07a26") }'],
 ['        public static Material Mat(string key)\n        {\n            int dot = key.IndexOf(\'.\'); if (dot > 0) key = key.Substring(0, dot);\n            if (mats.TryGetValue(key, out var m) && m != null) return m;\n',
  '        static readonly Dictionary<string, string> written = new Dictionary<string, string>();\n        public static Material Mat(string key)\n        {\n            int dot = key.IndexOf(\'.\'); if (dot > 0) key = key.Substring(0, dot);\n            if (mats.TryGetValue(key, out var m) && m != null) return m;\n            // Windows does not tell big from small letters: "merry" once wrote over the skin of "Merry".\n            string small = key.ToLowerInvariant(); if (written.TryGetValue(small, out var other) && other != key) unknown.Add(key + " shares a file with " + other); else written[small] = key;\n'],
 ['mats.Clear(); batches.Clear(); files.Clear();','mats.Clear(); batches.Clear(); files.Clear(); written.Clear();'],
]);
for(const f of fs.readdirSync(root+'Editor')) if(f.endsWith('.cs')&&f!=='Art.cs'){ const t=fs.readFileSync(root+'Editor/'+f,'utf8'); const n=t.split('"merry"').length-1; if(n){ fs.writeFileSync(root+'Editor/'+f,t.split('"merry"').join('"merry fur"')); console.log('renamed '+n+' in '+f); } }
