import fs from 'fs'; import {ed} from '../after50/ed.mjs'
ed('Scripts/GameDirector.cs',[[`{ lastState = now_; idle = 0; if (Stuck.Value != 0) Stuck.Value = 0; return; }`,`{ lastState = now_; idle = 0; if (Stuck.Value != 0) Stuck.Value = 0; return; }`]])
// the stopwatch, only for this measurement
fs.writeFileSync('st2/Assets/MonsterSuit/Scripts/Cost.cs',`using System.Collections.Generic; using System.Diagnostics;
namespace MonsterSuit { [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] public static class Cost { static readonly Dictionary<string, double> sum = new Dictionary<string, double>(); static int frames; static long at; public static readonly bool NoHud = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-msnohud") >= 0;
public static void Go() => at = Stopwatch.GetTimestamp(); public static void On(string n) { long t = Stopwatch.GetTimestamp(); sum.TryGetValue(n, out var s); sum[n] = s + (t - at) * 1000.0 / Stopwatch.Frequency; at = Stopwatch.GetTimestamp(); }
public static void Frame() { if (++frames % 400 != 0) return; string l = "COST"; foreach (var k in sum) l += " " + k.Key + " " + (k.Value / 400).ToString("0.000"); sum.Clear(); UnityEngine.Debug.Log(l); } } }
`)
let f='st2/Assets/MonsterSuit/Scripts/HudView.cs', t=fs.readFileSync(f,'utf8'); let i=t.indexOf('Line(); Aim(play'), j=t.indexOf('Cue(night && play && !menu);',i)
let part=t.slice(i,j); for(const n of ['Line','Aim','Order','Sign','Sense','Stitches','Clocks','Team','Air','Hang','Marks']) part=part.replace(new RegExp('((?:if \\((?:night|!noGoal)\\) )?'+n+'\\((?:[^()]|\\((?:[^()]|\\([^()]*\\))*\\))*\\);)'),m=>'{ Cost.Go(); '+m+' Cost.On("'+n+'"); }')
t=t.slice(0,i)+part+t.slice(j); t=t.replace('Root.Show(on); if (!on) return;','Root.Show(on && !Cost.NoHud); Cost.Frame(); if (!on || Cost.NoHud) return;'); fs.writeFileSync(f,t)
for (const [file,cls] of [['GameDirector','Nudge']]) { f='st2/Assets/MonsterSuit/Scripts/'+file+'.cs'; t=fs.readFileSync(f,'utf8'); t=t.replace(/(?<!void )\bNudge\(([^)]*)\);/,'{ Cost.Go(); Nudge($1); Cost.On("Nudge"); }'); fs.writeFileSync(f,t) }
