// the list test had hidden the list it looks at; a sheet that could not be measured now counts as a fault
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',C=S+'st2/Assets/MonsterSuit/Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(C+'BoardView.cs',[
 ['proving = true; var all = files','proving = true; doc.rootVisualElement.style.display = DisplayStyle.Flex; var all = files'],
 ['if (Time.frameCount > wait + 60) settled = true; return; }','if (Time.frameCount > wait + 60) { settled = true; Used = 9; } return; }'],
 ['hard.Min(q => q.size + Mathf.Ceil(-q.size)).ToString("0.00") + ", folded " + hard.Count(q => q.size < 0.1f)','hard.Min(q => q.small).ToString("0.00") + ", folded " + hard.Count(q => q.size < 0.45f)'],
 ['var hard = new List<(float size, Sheet s, string how)>();','var hard = new List<(float size, Sheet s, string how, float small)>();'],
 ['hard.Add((size - fold, s, full ? "full" : "real"));','hard.Add((size - fold, s, full ? "full" : "real", size));'],
]);
ed(C+'AutoTest.Scout.cs',[['foreach (var q in Camera.allCameras) q.enabled = false;','foreach (var q in Camera.allCameras) q.cullingMask = 0;']]);
