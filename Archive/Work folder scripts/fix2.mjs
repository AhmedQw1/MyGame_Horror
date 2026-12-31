import fs from 'fs';
const M='proj/Assets/MonsterSuit/Editor/';
const rep=(f,a,b)=>{const s=fs.readFileSync(M+f,'utf8');if(!s.includes(a))throw new Error(f+': '+a);fs.writeFileSync(M+f,s.replace(a,()=>b));};
rep('Art.cs','r.renderingLayerMask = Map.Layer(b.room) | 1u;','r.renderingLayerMask = b.room >= 0 ? Map.Layer(b.room) : 1u;');
rep('Shell.cs',' data.affectsVolumetricFog = fog;','\n#if VOLUMETRIC_FOG\n            data.affectsVolumetricFog = fog;\n#endif\n           ');
rep('Factory.cs','RenderSettings.fog = false;','\n#if !VOLUMETRIC_FOG\n            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = 0.03f; RenderSettings.fogColor = new Color(0.018f, 0.022f, 0.026f);\n#endif\n           ');
