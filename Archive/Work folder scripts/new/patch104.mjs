import fs from 'fs';
const E='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/st2/Assets/MonsterSuit/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Editor/Grounds.cs',[
 ['var g = V(-38.6f, 0, 8.2f); Beam("board", g + V(0, 1.1f, 0), V(0.09f, 2.4f, 0.09f)); Beam("board", g + V(0, 1.72f, 0), V(1.7f, 0.08f, 0.08f)); Put("SuitGoat_Hung", g + V(0, 0.32f, 0.12f), 62, 1); Block("Gerald", g + V(0, 1.1f, 0), V(0.7f, 2.2f, 0.6f));',
  'var g = V(-38.6f, 0, 8.2f); var face = Quaternion.Euler(0, 62, 0); Beam("board", g + V(0, 1.0f, 0), V(0.09f, 2.2f, 0.09f), face); Beam("board", g + face * V(0, 1.7f, 0.085f), V(1.9f, 0.08f, 0.08f), face); Put("SuitGoat_Hung", g + face * V(0, 0.32f, 0.27f), 62, 1); Block("Gerald", g + face * V(0, 1.1f, 0.2f), V(0.8f, 2.2f, 0.7f), face);\n            foreach (float turn in new[] { 45f, -45f }) for (int i = -1; i <= 1; i++) Beam("rope", g + face * V(0, 1.7f, 0.04f) + face * Quaternion.Euler(0, 0, turn) * V(i * 0.022f, 0, 0), V(0.018f, 0.17f, 0.2f), face * Quaternion.Euler(0, 0, turn), 0);']]);
let p=E+'Editor/Works.Quests.cs',t=fs.readFileSync(p,'utf8');
const rep=(a,b)=>{if(t.split(a).length!==2)throw t.split(a).length+' '+a;t=t.replace(a,()=>b)};
rep('var g = V(-38.6f, ground, 8.2f); q.head = Spot("Gerald\'s head", g + V(0, 1.95f, 0.12f), 62, t);','var g = V(-38.6f, ground, 8.2f); var face = Quaternion.Euler(0, 62, 0); q.head = Spot("Gerald\'s head", g + face * V(0, 1.95f, 0.45f), 62, t);');
rep('q.worn = Copy(top, t, g + V(0, 2.34f, 0.1f), Quaternion.Euler(6, 62, -8))','q.worn = Copy(top, t, g + face * V(0, 2.25f, 0.5f), Quaternion.Euler(6, 62, -8))');
const i=t.indexOf('q.arm.position = g + V(0, 1.86f, 0);'),j=t.indexOf('\n',i);if(i<0)throw 'arm';
t=t.slice(0,i)+`q.arm.position = g + face * V(0.93f, 1.7f, 0.085f); q.arm.rotation = Quaternion.LookRotation(V(0, -1, 0.1f)); // at the end of his crossbar, where nothing of him is in its way
            Part("Gerald's arm stick", q.arm, () =>
            {
                Beam("board", V(0, 0, 0.42f), V(0.05f, 0.05f, 0.86f)); Lathe("cloth blue", V(0, 0, -0.07f), Vector3.forward, Line2(0, 0, 0, 0.055f, 0.03f, 0.076f, 0.18f, 0.084f, 0.3f, 0.074f, 0.44f, 0.083f, 0.56f, 0.076f, 0.7f, 0.088f, 0.71f, 0.097f, 0.77f, 0.097f, 0.78f, 0.085f, 0.75f, 0.03f), 22);
                Lathe("cloth white", V(0, 0, 0.75f), Vector3.forward, Line2(0, 0.02f, 0, 0.05f, 0.012f, 0.062f, 0.035f, 0.062f, 0.048f, 0.05f, 0.1f, 0.05f), 20); Ball("cloth white", V(0, 0, 0.91f), V(0.155f, 0.1f, 0.2f), 20, 14);
                void Finger(float r, params Vector3[] way) { Tube("cloth white", way, r, 12, 0.02f); Ball("cloth white", way[^1], Vector3.one * r * 2f, 12, 8); }
                Finger(0.025f, V(0.047f, 0.01f, 0.95f), V(0.05f, 0.012f, 1.17f)); foreach (float x in new[] { 0.004f, -0.034f }) Finger(0.023f, V(x, 0.012f, 0.96f), V(x, 0.008f, 1.03f), V(x, -0.05f, 1.02f), V(x, -0.055f, 0.95f)); Finger(0.027f, V(0.05f, -0.01f, 0.87f), V(0.1f, -0.03f, 0.92f), V(0.095f, -0.045f, 0.98f));
                foreach (float x in new[] { 0.03f, 0, -0.03f }) Beam("black", V(x, 0.047f, 0.91f), V(0.006f, 0.008f, 0.075f), null, 0);
            });`+t.slice(j);
rep('Work(q, 0, g + V(0, 1.6f, 0.1f), 2.7f);','Work(q, 0, g + face * V(0, 1.6f, 0.4f), 2.7f);');
rep('talk.position = g + V(0, 1.6f, 0.1f);','talk.position = g + face * V(0, 1.6f, 0.4f);');
fs.writeFileSync(p,t);
ed(E+'Scripts/AutoTest.Scout.cs',[['string mode = Arg("-msmode") ?? "see"; if','if (Arg("-msdone") is { } done) { foreach (var q in FindObjectsByType<WorkOrder>(FindObjectsInactive.Exclude)) if (q.IsSpawned && done.Split(\',\').Any(d => q.title != null && q.title.Contains(d))) { q.Done.Value = true; Log("DONE " + q.title); } yield return new WaitForSecondsRealtime(6f); } string mode = Arg("-msmode") ?? "see"; if']]);
