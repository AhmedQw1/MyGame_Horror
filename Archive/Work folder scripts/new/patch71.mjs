// smooth painted steel instead of tread plate on rails, boxes and pipes; a real guard rail
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Art.cs',[
[`{ "chrome", T("metal_plate", 0.9f, "8a8c8e") }`,`{ "chrome", T("green_metal_rust", 1.1f, "8a8c8e", 1f, 0.6f) }`],
[`{ "steel", T("metal_plate", 1.2f, "6d6e6c", 0.9f) }`,`{ "steel", T("green_metal_rust", 1.4f, "6d6e6c", 0.9f, 0.7f) }`],
[`{ "rail", T("metal_plate", 1.3f, "6a6c6a", 0.6f) }`,`{ "rail", T("green_metal_rust", 1.7f, "6a6c6a", 0.7f) }`],
[`{ "panel", T("metal_plate", 1.4f, "5c665e", 0.5f) }`,`{ "panel", T("green_metal_rust", 1.6f, "5c665e", 0.6f) }`]]);
const t=fs.readFileSync(R+'Editor/Outside.cs','utf8'); const a=t.indexOf('            foreach (var (a, b, side) in new[] { (292f, 340f, 4.9f), (500f, 540f, -4.9f) })'), b=t.indexOf('\n',a);
const neu=`            // Steel pressed into two waves on short posts, and at both ends it dives into the ground.
            foreach (var (a, b, side) in new[] { (292f, 340f, 4.9f), (500f, 540f, -4.9f) })
            {
                float way = Mathf.Sign(side); Vector3 At(float s, float lift, float off, out Quaternion t) { var p = Road.At(s, side, out t); float k = s - (a + b) / 2 - 4, bent = Mathf.Exp(-k * k / 14f), end = Mathf.Clamp01(Mathf.Max(a - s, s - b) / 3.6f); return p + t * Vector3.right * way * (bent * 1.1f - 0.08f - off + end * 0.35f) + Vector3.up * (Mathf.Lerp(0.6f, -0.22f, end * end * (3 - 2 * end)) - bent * 0.2f + lift); }
                for (float s = a; s <= b; s += 4f) { var foot = At(s, 0, -0.08f, out var t); float k = s - (a + b) / 2 - 4, bent = Mathf.Exp(-k * k / 14f); var turn = t * Quaternion.Euler(0, 0, -way * bent * 38); foot.y = Road.At(s, side, out _).y; Beam("rust", foot + Vector3.up * 0.27f, new Vector3(0.09f, 0.92f, 0.12f), turn); Lathe("iron", At(s, 0, 0.012f, out _), t * Vector3.right * -way, new[] { new Vector2(0, 0), new Vector2(0, 0.026f), new Vector2(0.012f, 0.022f), new Vector2(0.016f, 0) }, 8, 0); }
                var wave = new[] { (-0.156f, 0.004f), (-0.144f, 0.010f), (-0.126f, 0.050f), (-0.108f, 0.078f), (-0.086f, 0.084f), (-0.064f, 0.078f), (-0.044f, 0.048f), (-0.024f, 0.010f), (0f, 0f), (0.024f, 0.010f), (0.044f, 0.048f), (0.064f, 0.078f), (0.086f, 0.084f), (0.108f, 0.078f), (0.126f, 0.050f), (0.144f, 0.010f), (0.156f, 0.004f) };
                int n = Mathf.RoundToInt((b - a + 7.2f) / 0.8f); foreach (var (inside, shade) in new[] { (0f, 1), (-0.006f, 0) }) { var grid = new Vector3[n + 1, wave.Length]; for (int i = 0; i <= n; i++) for (int k = 0; k < wave.Length; k++) grid[i, k] = At(a - 3.6f + i * 0.8f, wave[k].Item1, wave[k].Item2 + inside, out _); var mid = At((a + b) / 2, 0, 0, out var q); Net("rail", grid, mid + q * Vector3.right * way * (inside < 0 ? 6 : -6), mid, shade); }
            }`;
if(a<0) console.log('guard rail not found'); else fs.writeFileSync(R+'Editor/Outside.cs', t.slice(0,a)+neu+t.slice(b));
