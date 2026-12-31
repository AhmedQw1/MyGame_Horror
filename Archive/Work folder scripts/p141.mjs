import fs from 'fs'; const F='st2/Assets/MonsterSuit/Scripts/Apron.cs'; let s=fs.readFileSync(F,'utf8').replace(/\r\n/g,'\n');
const i=s.indexOf("            void Step()\n"),j=s.indexOf("            bool Push(int a, int b)"); if(i<0||j<0) throw 'cut';
s=s.slice(0,i)+`            void Step()
            {
                float calm = math.exp(-3.4f * h); ulong hit = 0, hit2 = 0;
                for (int n = 0; n < All; n++) { old[n] = p[n]; if (n < Cols) { p[n] = aim[n]; continue; } float r = n / Cols / (float)(Rows - 1); v[n] = (v[n] + (aim[n] - p[n]) * (math.lerp(200f, 46f, r) * h)) * calm; var q = p[n] + v[n] * h; q.x = aim[n].x + math.clamp(q.x - aim[n].x, -0.07f * r, 0.07f * r); p[n] = q; }
                // Leather is a sheet and not a bundle of ropes. A strip keeps its place in the width, and what one strip does its neighbours have to follow.
                for (int k = 0; k < 8; k++)
                {
                    for (int n = Cols; n < All; n++)
                    {
                        if (n % Cols == Cols - 1) continue; var d = p[n + 1].yz - p[n].yz - (made[n + 1].yz - made[n].yz); float far = math.length(d), may = 0.75f * math.abs(made[n + 1].x - made[n].x); if (far <= may) continue; d *= (far - may) / far;
                        float a = Hit(n, hit, hit2) ? 0.15f : 1f, b = Hit(n + 1, hit, hit2) ? 0.15f : 1f, all = a + b; var l = p[n]; l.yz += d * (a / all); p[n] = l; l = p[n + 1]; l.yz -= d * (b / all); p[n + 1] = l;
                    }
                    for (int n = Cols; n < All; n++) { var d = p[n].yz - p[n - Cols].yz; float far = math.length(d); if (far < 1e-5f) continue; d *= (far - math.distance(made[n].yz, made[n - Cols].yz)) / far; float up = n < Cols * 2 ? 0 : Hit(n - Cols, hit, hit2) ? 0.1f : 0.35f; var l = p[n]; l.yz -= d * (1 - up); p[n] = l; l = p[n - Cols]; l.yz += d * up; p[n - Cols] = l; }
                    hit = hit2 = 0; for (int n = Cols; n < All; n++) if (Push(n, n)) { if (n < 64) hit |= 1ul << n; else hit2 |= 1ul << (n - 64); }
                    // Between two knots the leather is straight, and a knee is not.
                    for (int n = Cols; n < All; n++) { bool right = n % Cols < Cols - 1; if (right) Push(n, n + 1); Push(n, n - Cols); if (right) Push(n, n - Cols + 1); }
                }
                for (int n = Cols; n < All; n++)
                {
                    var q = p[n]; q.y = math.max(q.y, floor); p[n] = q; var fast = (q - old[n]) / h; if (Hit(n, hit, hit2)) fast = math.lerp(v[n], fast, 0.35f); // A leg lifts the leather, it does not kick it away.
                    float quick = math.length(fast); v[n] = quick > 3.2f ? fast * (3.2f / quick) : fast;
                }
            }
            static bool Hit(int n, ulong hit, ulong hit2) => ((n < 64 ? hit >> n : hit2 >> (n - 64)) & 1) != 0;

`+s.slice(j); fs.writeFileSync(F,s);
const L='st2/Assets/MonsterSuit/Editor/ApronLab.cs'; let l=fs.readFileSync(L,'utf8'); const r=(a,b)=>{if(l.split(a).length!==2)throw a;l=l.replace(a,()=>b)}; r('cam.fieldOfView = 34;','cam.fieldOfView = 27;'); r('foreach (var a in acts)\n','string only = Arg("-only"); foreach (var a in acts)\n'); r('                var body = Works.Person(','                if (only != null && !only.Split(\',\').Contains(a.name)) continue; var body = Works.Person('); fs.writeFileSync(L,l);
