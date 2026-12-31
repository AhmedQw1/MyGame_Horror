import fs from 'fs';const ed=(f,...r)=>{let s=fs.readFileSync(f,'utf8').replace(/\r\n/g,'\n');for(const[a,b]of r){if(s.split(a).length!==2)throw f+': '+(s.split(a).length-1)+' x '+a.slice(0,90);s=s.replace(a,()=>b)}fs.writeFileSync(f,s)};
ed('Scripts/Hush.Odd.cs',
['if (!There(0.3f)) { if (Stuck','if (!There(next == Odd.Watch ? 0.13f : 0.3f)) { if (Stuck'],
['if (o == Odd.Watch && !SeesHalf(transform.position, other)) {','if (o == Odd.Watch && !SeesHalf(transform.position, other) && !Map.Clear(other.transform.position + Vector3.up * EyeOf(other), transform.position + Vector3.up * 2.1f)) {'],
['if (v > best) { best = v; who = p; } } if (who == null) return false;','if (v > best) { best = v; who = p; } } if (who == null) return false; foreach (var p in PlayerAvatar.Players) if (!p.Gone && Map.Far(p.transform.position, transform.position) < Habits.tooClose + 1f) return false;']);
let t=fs.readFileSync('Scripts/AutoTest.Odd.cs','utf8').replace(/\r\n/g,'\n');const r=(a,b)=>{if(t.split(a).length!==2)throw 'test '+(t.split(a).length-1)+' '+a.slice(0,60);t=t.replace(a,()=>b)};
r('Time.timeScale = 5f; Application.targetFrameRate = -1; Odd last','Odd last');r('Time.timeScale = 5f; hint -=','hint -=');r('t < 900;','t < 450;');r('patrol of 15 minutes','patrol of 7.5 minutes');r(' Must("all of them come", Enum.GetValues(typeof(Odd)).Cast<Odd>().All(o => o == Odd.None || o == Odd.Listen || h.counted[(int)o] > 0));',' Log("ODD moods " + string.Join(", ", moods.Select(q => q.Key + " " + q.Value.ToString("0"))));');
r('hint -= Time.deltaTime;','hint -= Time.deltaTime; moods[h.State.Value] = (moods.TryGetValue(h.State.Value, out var had) ? had : 0) + Time.deltaTime;');r('int twice = 0, all = 0;','int twice = 0, all = 0; var moods = new Dictionary<Mood, float>();');
r('var hip = ','var leather = new ApronCheck(pup.transform); Apron.Always = true; var hip = ');
r('string parts = "";','string parts = ""; int looks = 0, through = 0; float deepest = 0;');
r('slip = Mathf.Max(slip, pup.Slip);','slip = Mathf.Max(slip, pup.Slip); if (looks++ % 6 == 5 && t > 0.5f) { var (n, far, _) = leather.Look(); if (n > 0) through++; deepest = Mathf.Max(deepest, far); }');
r('" s, head leans "','" s, legs through the apron in " + through + " of " + looks / 6 + " looks, " + (deepest * 100).ToString("0.0") + " cm, head leans "');
fs.writeFileSync('Scripts/AutoTest.Odd.cs',t);
