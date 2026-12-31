import fs from 'fs';
const root='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
function sub(file, pairs){ let t=fs.readFileSync(root+file,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [a,b,many] of pairs){ const n=t.split(a).length-1; if(many?n<1:n!==1){ console.log('NOT ONCE ('+n+') in '+file+': '+a.slice(0,90)); process.exitCode=1; continue; } t=t.split(a).join(b); } if(crlf) t=t.replace(/\n/g,'\r\n'); fs.writeFileSync(root+file,t); console.log('ok '+file); }
sub('Scripts/Item.cs',[
 [`        public void ServerDrop(Vector3 near)
        {
            if (Physics.Raycast(near + Vector3.up * 0.9f, Vector3.down, out var hit, 6f, 1, QueryTriggerInteraction.Ignore)) near = hit.point; ServerPlace(near, Random.value * 360f);
        }
`,`        public void ServerDrop(Vector3 near) => ServerDrop(near, near);
        /// <summary>Near is where it should go, feet is where the one stands who lets go of it.</summary>
        public void ServerDrop(Vector3 near, Vector3 feet) => ServerPlace(Land(near, feet), Random.value * 360f);
        /// <summary>Where a thing ends up that somebody lets go of: always where a hand can reach it again. Not behind a wall or a fence, not inside a cupboard, not in the pipe, not on a roof.</summary>
        public static Vector3 Land(Vector3 near, Vector3 feet)
        {
            const QueryTriggerInteraction no = QueryTriggerInteraction.Ignore; var chest = feet + Vector3.up * 0.75f; var to = near - feet; to.y = 0; float far = to.magnitude;
            if (Map.At(feet + Vector3.up * 0.4f) is { name: "Throat" }) { feet = near = Slide.At(Slide.Length, out _); far = 0; } // Nobody can stop in there. It comes out at the bottom, like everybody else.
            if (far > 0.02f && Physics.SphereCast(chest, 0.13f, to / far, out var wall, far + 0.12f, 1, no)) near = feet + to / far * Mathf.Max(0, wall.distance - 0.12f);
            bool Under(Vector3 p, out Vector3 spot) { spot = p; if (Physics.CheckSphere(p + Vector3.up * 0.9f, 0.04f, 1, no) || !Physics.Raycast(p + Vector3.up * 0.9f, Vector3.down, out var hit, 6f, 1, no)) return false; spot = hit.point; return !Physics.Linecast(p + Vector3.up * 0.9f, spot + Vector3.up * 0.06f, 1, no); }
            if (!Under(near, out var at) && !Under(feet, out at)) at = feet;
            if (NavMesh.SamplePosition(at, out _, 1.8f, NavMesh.AllAreas)) return at; return NavMesh.SamplePosition(feet, out var floor, 3f, NavMesh.AllAreas) || NavMesh.SamplePosition(feet, out floor, 40f, NavMesh.AllAreas) ? floor.position : at;
        }
`],
 ['using Unity.Netcode;\nusing UnityEngine;\n','using Unity.Netcode;\nusing UnityEngine;\nusing UnityEngine.AI;\n'],
]);
sub('Scripts/PlayerAvatar.cs',[
 ['it.ServerDrop(transform.position + transform.forward * 0.55f); }','it.ServerDrop(transform.position + transform.forward * 0.55f, transform.position); }'],
 ['if (Gone) return; Why.Value = why; foreach (var i in Item.All) if (i.Holder.Value == NetworkObjectId) i.ServerDrop(transform.position); var h = HiddenIn;','if (Gone) return; Why.Value = why; foreach (var i in Item.All) if (i.Holder.Value == NetworkObjectId) i.ServerDrop(Feet); var h = HiddenIn;'],
 ['        public void ServerDropAll() { foreach (var i in Item.All) if (i.big && i.Holder.Value == NetworkObjectId) i.ServerDrop(transform.position); }','        public void ServerDropAll() { foreach (var i in Item.All) if (i.big && i.Holder.Value == NetworkObjectId) i.ServerDrop(Feet); }\n        /// <summary>Where things fall that this player loses. Whoever is inside a locker loses them in front of it.</summary>\n        Vector3 Feet => HiddenIn is { } h && h.outside != null ? h.outside.position : transform.position;'],
]);
sub('Scripts/LostOrder.cs',[['i.ServerDrop(who.transform.position + who.transform.forward * 1.1f);','i.ServerDrop(who.transform.position + who.transform.forward * 1.1f, who.transform.position);']]);
