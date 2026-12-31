// the ground behind the factory slides under the road's ground, so no line stays open between the two; the list test draws nothing but the lists
import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=S+'st2/Assets/MonsterSuit/Editor/',C=S+'st2/Assets/MonsterSuit/Scripts/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a.slice(0,140);t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Grounds.cs',[
 ['new[] { -21f, Bank, 27f, 29f, 49f, Lane }','new[] { South - 0.9f, -21f, Bank, 27f, 29f, 49f, Lane }'],
 ['        /// <summary>The ground behind the factory in one fine piece.</summary>','        /// <summary>Where the road\'s own ground ends. The ground of the factory goes on a little below it, so no line stays open between the two.</summary>\n        const float South = -36f;\n        /// <summary>The ground behind the factory in one fine piece.</summary>'],
 ['v.Add(V(x, Level(x, z, south), z)); var dx','v.Add(V(x, Level(x, z, south) - (z < South - 0.1f ? 0.16f : 0), z)); var dx'],
]);
ed(C+'AutoTest.Scout.cs',[['if (mode == "sheet") { yield return','if (mode == "sheet") { foreach (var q in Camera.allCameras) q.enabled = false; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; yield return']]);
