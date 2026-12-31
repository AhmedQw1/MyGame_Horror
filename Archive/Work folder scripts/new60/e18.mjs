import fs from 'fs'; import {ed} from '../after50/ed.mjs'
let f='st2/Assets/MonsterSuit/Scripts/WallMap.cs', t=fs.readFileSync(f,'utf8'); const r=(a,b)=>{ if(t.split(a).length!==2) throw 'once: '+a; t=t.replace(a,()=>b) }
r('RenderTexture page; float tick;','RenderTexture page, shown; float tick; string drawn; bool busy;')
r('if (AutoTest.Silent) {','if (AutoTest.Silent || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-msnomap") >= 0) {')
r('{ name = "Factory map", useMipMap = true, autoGenerateMips = true, anisoLevel = 8, filterMode = FilterMode.Trilinear };','{ name = "Factory map, being drawn" }; shown = new RenderTexture(1200, 1080, 0, RenderTextureFormat.ARGB32) { name = "Factory map", useMipMap = true, autoGenerateMips = false, anisoLevel = 8, filterMode = FilterMode.Trilinear }; shown.Create();')
let i=t.indexOf('var r = doc.rootVisualElement;'), j=t.indexOf('var m = paper.material;'); let build=t.slice(i,j).trim(); t=t.slice(0,i)+'doc.enabled = false; '+t.slice(j)
t=t.replace('m.mainTexture = page','m.mainTexture = shown').replace('SetTexture("_EmissionMap", page)','SetTexture("_EmissionMap", shown)')
r('|| map == null) return;','|| busy) return;'); r('doc.rootVisualElement.style.display = near ? DisplayStyle.Flex : DisplayStyle.None; if (!near) return;','if (!near && drawn != null) return;')
i=t.indexOf('map.Set(step.rooms'); j=t.indexOf('\n',i); let fill=t.slice(i,j).trimEnd().replace('BoardView.Hooks()','hooks')
t=t.slice(0,i)+`var hooks = System.Linq.Enumerable.ToList(BoardView.Hooks()); string now = step.Text + "|" + step.Where + "|" + step.Way + "|" + string.Join(",", step.rooms) + "|" + string.Join(",", hooks); if (now == drawn) return; drawn = now; StartCoroutine(Draw(hooks));
        }
        /// <summary>A page that is drawn in every frame costs time everywhere in the factory. So it is drawn when something on it changes, and then it is only a picture.</summary>
        System.Collections.IEnumerator Draw(System.Collections.Generic.List<string> hooks)
        {
            busy = true; doc.enabled = true; ${build.replace('var r = doc.rootVisualElement;','var r = doc.rootVisualElement; r.Clear();')}
            ${fill}
            for (int i = 0; i < 5; i++) yield return null; Graphics.CopyTexture(page, 0, 0, shown, 0, 0); shown.GenerateMips(); doc.enabled = false; busy = false;`+t.slice(j)
r('if (page != null) { page.Release(); Destroy(page); }','foreach (var q in new[] { page, shown }) if (q != null) { q.Release(); Destroy(q); }')
fs.writeFileSync(f,t)
ed('Scripts/HudView.cs',[[`Order((night ||`,`if (!noGoal) Order((night ||`]])
ed('Scripts/HudView.Goal.cs',[[`        bool senseLoud;`,`        static readonly bool noGoal = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-msnogoal") >= 0; bool senseLoud;`]])
ed('Scripts/BoardView.cs',[[`q.text.Length > 0 && q.layout.width > 0)`,`q.text.Length > 0 && q.layout.width > 0 && q.GetFirstAncestorOfType<FactoryMap>() == null)`],[`if (texts[i].worldBound.yMax > texts[i + 1].worldBound.yMin + 1.5f)`,`if (texts[i].worldBound.yMax > texts[i + 1].worldBound.yMin + 1.5f && texts[i].worldBound.xMax > texts[i + 1].worldBound.xMin + 1.5f)`]])
f='ct/scenarios.mjs'; t=fs.readFileSync(f,'utf8'); t=t.replace("wait 7; words; wait 7; words; leave')","wait 7; words; wait 7; words; leave',{players:2,args:['-msarrive','1']})").replace("wait 14; words; wait ending')],{limit:240}","wait 14; words; wait ending',{players:2,args:['-msarrive','1']})],{limit:240}"); fs.writeFileSync(f,t)
