import fs from 'fs';
let s=fs.readFileSync('draft/AutoTest.cs','utf8'); const r=(a,b)=>{if(!s.includes(a))throw new Error(a);s=s.replace(a,b)};
r('Vector3.Distance(spot, me.transform.position) > 0.6f','Vector3.Distance(spot, me.transform.position) > 2f');
r('me.Bot = Think;','if (Arg("-msclimb") != null) { yield return Climb(); yield break; } me.Bot = Think;');
r('        IEnumerator Report()',`        /// <summary>Walks up and down both stairs with the same keys a player has.</summary>
        IEnumerator Climb()
        {
            Vector3 goal = default; me.Bot = () => { c = default; doing = "climb"; Go(goal, 0.5f, false); return c; };
            foreach (var (name, from, to) in new[] { ("west up", new Vector3(-8f, 0.05f, -6f), new Vector3(-11f, 4f, 0.5f)), ("west down", new Vector3(-11f, 4.05f, 0.5f), new Vector3(-8f, 0, -6f)), ("east up", new Vector3(9f, 0.05f, -2f), new Vector3(9f, 4f, 7.9f)), ("east down", new Vector3(9f, 4.05f, 7.9f), new Vector3(9f, 0, -2f)), ("into the office", new Vector3(-8f, 0.05f, -6f), new Vector3(-15f, 4f, -3f)), ("into the records", new Vector3(9f, 0.05f, -2f), new Vector3(-15f, 4f, 5f)) })
            {
                goal = from; me.MoveRpc(from, 0); yield return new WaitForSeconds(0.6f); goal = to; float t = 0; while (t < 45f && Vector3.Distance(me.transform.position, Map.Ground(to)) > 0.9f) { t += Time.deltaTime; if (name == "west up" && t > 3f && t < 3f + Time.deltaTime * 1.5f) Picture("climb_west"); yield return null; }
                Log((t < 45f ? "CLIMB OK " : "CLIMB FAILED ") + name + " after " + N(t) + " at " + me.transform.position.ToString("0.0")); Picture("climb_" + name.Replace(' ', '_')); yield return new WaitForSecondsRealtime(0.5f);
            }
        }

        IEnumerator Report()`);
fs.writeFileSync('draft/AutoTest.cs',s);
