import fs from 'fs';
const R='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',E=R+'st2/Assets/MonsterSuit/';
const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b]of l){if(t.split(a).length!==2)throw p+' '+t.split(a).length+' '+a;t=t.replace(a,()=>b)}fs.writeFileSync(p,t)};
ed(E+'Editor/Grounds.cs',[
 ['void Bit(float v0, float v1) { if (v1 - v0 > 0.01f) Face(','/* The rooms are only solid up to the middle of their walls. Whoever pressed against such a wall from outside had their eyes in it and saw through. */ void Bit(float v0, float v1) { if (v1 - v0 > 0.3f && w > 0.05f) Block("Wall", P(c, (v0 + v1) / 2, -0.005f), Size(w, v1 - v0, 0.25f)); if (v1 - v0 > 0.01f) Face('],
 ['Beam("wall concrete", V(-34.6f, 0.72f, Bank), V(25, 2.0f, 0.42f));','Beam("wall concrete", V(-34.6f, 0.735f, Bank), V(25, 2.03f, 0.42f));']]);
ed(E+'Editor/Outside.cs',[
 ['return Mathf.Lerp(0.018f, 0.125f,','return Mathf.Lerp(0.046f /* lower, and the gravel came up through the slabs */, 0.125f,'],
 ['void Behind(float x0, float x1, float h) { var at = V((x0 + x1) / 2, 2, -34); Face(Mat("wall old brick"), V((x0 + x1) / 2, h / 2, -35.85f), V(x0 - x1, 0, 0), Vector3.up * h, at, 1); Face(Mat("wall old brick"), V(x0, h / 2, -36), V(0, 0, -0.3f), Vector3.up * h, at, 1); Face(Mat("wall old brick"), V(x1, h / 2, -36), V(0, 0, 0.3f), Vector3.up * h, at, 1); }',
  'void Behind(float x0, float x1, float h) { var at = V((x0 + x1) / 2, 2, -34); const float deep = 0.5f; /* the forest floor is lower than the street, and the sky shone through below the wall */ float mid = (h - deep) / 2; var tall = Vector3.up * (h + deep); Face(Mat("wall old brick"), V((x0 + x1) / 2, mid, -35.85f), V(x0 - x1, 0, 0), tall, at, 1); Face(Mat("wall old brick"), V(x0, mid, -36), V(0, 0, -0.3f), tall, at, 1); Face(Mat("wall old brick"), V(x1, mid, -36), V(0, 0, 0.3f), tall, at, 1); }']]);
ed(E+'Editor/Shell.Show.cs',[['Solid("Column", V(x, 2, z), V(0.3f, 4, 0.3f));','Solid("Column", V(x, top / 2, z), V(0.3f, top, 0.3f)); /* all the way up, or somebody jumps from the balcony into it */']]);
ed(E+'Editor/Shell.cs',[['Solid("Column", p + Vector3.up * 2, new Vector3(0.3f, 4, 0.3f));','Solid("Column", p + Vector3.up * (top - 0.6f) / 2, new Vector3(0.3f, top - 0.6f, 0.3f));']]);
ed(E+'Scripts/AutoTest.Scout.cs',[
 ['spots.Add(("Walked", p + Vector3.up * 1.62f)); }','spots.Add(("Walked", p + Vector3.up * (RoamFree(p, RoamTall) ? 1.62f : 0.92f))); } /* where nobody can stand up they look from lower down */'],
 ['if (Map.At(new Vector3(x, 1, z)) == null && Stand(','if (Map.At(new Vector3(x, 1, z)) == null && (z < -36.3f || x < -25.3f) && Stand(']]);
// Water: rough ground and water never mix, because everything between them shines white against the moon.
ed(R+'proj/Assets/MonsterSuit/Shaders/Road.shader',[
 ['lerp(lerp(smooth_, 0.2, damp), 0.93, pool)','lerp(lerp(smooth_, 0.2, damp), 0.93, saturate(pool * 8))'],
 ['lerp(lerp(0.26 + 0.2 * (1 - mid), 0.36, wet), 0.93, film)','lerp(lerp(0.26 + 0.2 * (1 - mid), 0.36, wet), 0.93, saturate(film * 8))'],
 ['drift * (1 - film))','drift * (1 - saturate(film * 8)))'],
 ['float rim = lerp(4 * pool * (1 - pool), 4 * film * (1 - film), road); s.specular = 0.04 * (1 - 0.82 * rim) *','float water = lerp(pool, film, road), rim = 4 * water * (1 - water); s.specular = 0.04 * max(1 - saturate(water * 8), smoothstep(0.3, 0.75, water)) *'],
 ['max(pool * 0.97, damp * 0.25)','max(saturate(pool * 8) * 0.97, damp * 0.25)'],
 ['0.05, film))','0.05, saturate(film * 8)))']]);
