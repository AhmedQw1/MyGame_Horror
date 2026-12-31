import fs from 'fs'; const F='st2/Assets/MonsterSuit/Scripts/Apron.cs'; let s=fs.readFileSync(F,'utf8').replace(/\r\n/g,'\n'); const r=(a,b)=>{if(s.split(a).length!==2)throw (s.split(a).length-1)+'x '+a.slice(0,90);s=s.replace(a,()=>b)};
// every knot hangs from the one above it, so leather that lies on a knee falls down from the knee
r("float r = n / Cols / (float)(Rows - 1); v[n] = (v[n] + (aim[n] - p[n]) * (math.lerp(200f, 46f, r) * h)) * calm; var q","float r = n / Cols / (float)(Rows - 1); var below = p[n - Cols] + made[n] - made[n - Cols]; v[n] = (v[n] + ((below - p[n]) * 95f + (aim[n] - p[n]) * math.lerp(60f, 4f, r)) * h) * calm; var q");
// a leg that swings out beyond the edge still finds the edge in front of it
r("float lack = Bulge(math.abs(q.x - x), r) + Gap","float edge = made[Cols - 1].x; x = math.clamp(x, -edge, edge); float lack = Bulge(math.abs(q.x - x), r) + Gap");
fs.writeFileSync(F,s);
