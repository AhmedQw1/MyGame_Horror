import fs from 'fs';const E='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b)=>{let t=fs.readFileSync(E+f,'utf8');if(t.split(a).length!=2)throw f+': '+t.split(a).length+' '+a.slice(0,60);fs.writeFileSync(E+f,t.replace(a,()=>b));};
rep('Outside.cs','posts.Clear(); Ground(); Street(); Poles(); Edges(); Town(); Front(); Signs();','posts.Clear(); Ground(); Things();');
rep('Outside.cs','        // ---------- the ground ----------\n'.replace('\n',fs.readFileSync(E+'Outside.cs','utf8').includes('\r\n')?'\r\n':'\n'),`        static void Things() { Street(); Poles(); Edges(); Town(); Front(); Signs(); }
        /// <summary>Only the pieces, for the check. Nothing is saved.</summary>
        public static void Draw(Transform on) { dice = new System.Random(417); world = on; cell = 46f; posts.Clear(); Things(); cell = 13f; }

        // ---------- the ground ----------
`);
rep('Art.cs','        static System.IDisposable Track(string name)','        /// <summary>Everything drawn until this is closed counts as one thing.</summary>\n        public static System.IDisposable Track(string name)');
fs.copyFileSync(E+'../../../../Check.cs',E+'Check.cs');
