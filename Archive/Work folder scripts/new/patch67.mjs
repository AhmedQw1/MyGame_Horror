// foot of the outer walls, needles from the side, puddle rims, teddy cloth
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Grounds.cs',[[`                foreach (var g in holes.Where(g => Mathf.Abs(g.at - c) < g.w / 2)) { Bit(y, g.y); y = g.y + g.h; } Bit(y, y1);`,
`                foreach (var g in holes.Where(g => Mathf.Abs(g.at - c) < g.w / 2)) { Bit(y, g.y); y = g.y + g.h; } Bit(y, y1);
                // Rooms nobody can see are not drawn, and then the moon shone below the wall: a bright line along its foot. This piece only throws a shadow.
                if (y0 < 0.2f && !holes.Any(g => Mathf.Abs(g.at - c) < g.w / 2)) Beam(look, P(c, y0 + 0.35f, -0.2f), Size(w, 1.5f, 0.05f), null, 3, room);`]]);
ed('Editor/ArtImport.cs',[[`            t.mipmapEnabled = true; t.streamingMipmaps = true;`,`            t.mipmapEnabled = true; t.streamingMipmaps = true;
            // A bough seen from its tip is a very flat picture. With less than this it falls apart into a lace of holes.
            if (Name.StartsWith("Fir_") || Name.StartsWith("FirFar_")) { t.anisoLevel = 16; t.streamingMipmaps = false; }`]]);
ed('Editor/Art.cs',[[`            bool cloth = key == "Merry" || key.StartsWith("Float_"); Key(m, "_DETAIL_MULX2", cloth);`,`            bool heads = key == "Mascots", cloth = key == "Merry" || heads || key.StartsWith("Float_"); Key(m, "_DETAIL_MULX2", cloth);`],
[`if (cloth) { m.SetTexture("_DetailAlbedoMap", Tex("Surfaces/velour_velvet_detail")); m.SetTexture("_DetailNormalMap", Tex("Surfaces/velour_velvet_normal")); m.SetTextureScale("_DetailAlbedoMap", Vector2.one * (key == "Merry" ? 26 : 18)); m.SetFloat("_DetailAlbedoMapScale", 1f); m.SetFloat("_DetailNormalMapScale", 0.6f); }`,
`if (cloth) { m.SetTexture("_DetailAlbedoMap", Tex("Surfaces/curly_teddy_natural_detail")); m.SetTexture("_DetailNormalMap", Tex("Surfaces/curly_teddy_natural_normal")); m.SetTextureScale("_DetailAlbedoMap", heads ? new Vector2(36, 18) : Vector2.one * (key == "Merry" ? 24 : 18)); m.SetFloat("_DetailAlbedoMapScale", heads ? 0.8f : 1f); m.SetFloat("_DetailNormalMapScale", heads ? 0.7f : 0.9f); }`]]);
ed('Shaders/Road.shader',[[`            #define InitializeStandardLitSurfaceData(u, s) Paint(u, input.positionWS, s)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"`,`            #define InitializeStandardLitSurfaceData(u, s) Paint(u, input.positionWS, s)
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"`]],'proj/Assets/MonsterSuit/');
