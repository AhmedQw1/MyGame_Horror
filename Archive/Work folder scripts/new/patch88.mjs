import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Scripts/AutoTest.Roam.cs',[
[`            foreach (bool open in new[] { false, true })
            {
                foreach (var d in Door.All) {`,`            var doors = Door.All.ToArray(); foreach (bool open in new[] { false, true })
            {
                foreach (var d in doors) {`],
[`        /// <summary>Nobody on foot should ever get here.`,`        /// <summary>Runs a test so that a mistake in it ends the game at once instead of leaving it standing there for hours.</summary>
        IEnumerator Guard(IEnumerator body)
        {
            while (true)
            {
                object now; try { if (!body.MoveNext()) yield break; now = body.Current; } catch (System.Exception e) { Log("BROKEN " + e); Application.Quit(3); yield break; }
                if (now is IEnumerator inner) yield return StartCoroutine(Guard(inner)); else yield return now;
            }
        }

        /// <summary>Nobody on foot should ever get here.`]]);
