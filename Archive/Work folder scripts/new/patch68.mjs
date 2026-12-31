// puddles without a white rim, a test switch for the bounced light, and its strength in the style of the map
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Shaders/Road.shader',[[`            #define _NORMALMAP 1
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN`,`            #define _NORMALMAP 1
            #define _SPECULAR_SETUP 1
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN`],
[`s.smoothness = lerp(smooth_, tarS, road); s.metallic = 0;`,`s.smoothness = lerp(smooth_, tarS, road); s.metallic = 0;
                // Half wet ground is half smooth, and the moon drew a white line around every puddle there. It only shines where the water is really flat.
                s.specular = 0.04 * (1 - 0.82 * lerp(4 * pool * (1 - pool), smoothstep(0.15, 0.5, wet) * (1 - smoothstep(0.9, 1.0, wet)) * (1 - drift), road));`],
[`pool = smoothstep(0.605, 0.625, low) * flat_;`,`pool = smoothstep(0.605, 0.618, low) * flat_;`]],'proj/Assets/MonsterSuit/');
ed('Scripts/AutoTest.Scout.cs',[[`            if (Arg("-msnight") is { } night) foreach`,`            if (Arg("-msbounce") is { } bounce) foreach (var v in FindObjectsByType<Volume>(FindObjectsInactive.Include)) if (v.sharedProfile != null && v.sharedProfile.Has<StyleVolume>()) { if (!v.profile.TryGet<ProbeVolumesOptions>(out var b)) b = v.profile.Add<ProbeVolumesOptions>(); b.intensityMultiplier.Override(F(bounce)); }
            if (Arg("-msnight") is { } night) foreach`]]);
