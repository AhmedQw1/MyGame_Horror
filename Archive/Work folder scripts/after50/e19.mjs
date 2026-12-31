import fs from 'fs'; import {ed} from './ed.mjs'; const R='st2/Assets/MonsterSuit/Editor/'
// the old versions go
let s=fs.readFileSync(R+'Outside.cs','utf8').replace(/\r\n/g,'\n'); const cut=(a,b)=>{const i=s.indexOf(a), k=s.indexOf(b,i+a.length); if(i<0||k<0) throw a; s=s.slice(0,i)+s.slice(k)}
cut('        static void Poles()\n','        static void Edges()\n'); cut('        static void Signs()\n','        // ---------- the industrial area ----------')
s=s.replace('if (q < 0 && a < 9.5f && Mathf.Abs(Mathf.Repeat(ss - Road.Before - 8 + 20.5f, 41) - 20.5f) < 2.2f) continue;','if (q < 0 && a < 9.8f && NearPole(ss)) continue;')
if(!s.includes('NearPole(ss)')) throw 'pole'
s=s.replace('{ if (D(0, 1) < 0.22f) continue; var p = Road.At(s + D(-1, 1), q * 4.25f, out var t); var r = t * Quaternion.Euler(D(-9, 9), 0, D(-9, 9));','{ if (D(0, 1) < 0.22f) continue; var p = Road.At(s + D(-1, 1), q * 4.25f, out var t); var r = t * Quaternion.Euler(D(-9, 9), 0, D(-9, 9)); int own = Mathf.RoundToInt(s * 2 + q); if (own % 7 == 3) r = t * Quaternion.Euler(own % 5 * 6 - 12, own * 17 % 60 - 30, q * -(62 + own % 3 * 9)); /* some were run over */')
if(!s.includes('run over')) throw 'post'
s=s.replace('new[] { (292f, 340f, 4.9f), (500f, 540f, -4.9f) }','new[] { (292f, 340f, 4.9f), (500f, 540f, -4.9f), (-18f, 14f, -4.9f) }'); s=s.replace('Street(); Poles(); Edges();','Street(); Poles(); Edges(); OldFences();')
fs.writeFileSync(R+'Outside.cs',s)
let d=fs.readFileSync(R+'Outside.Drive.cs','utf8').replace(/\r\n/g,'\n'); { const a='        static void Turned(float s', b='        static void BillLamp('; const i=d.indexOf(a), k=d.indexOf(b); if(i<0||k<0) throw 'bill'; d=d.slice(0,i)+d.slice(k)}
d=d.replace('(650, 689, -60, 60, true)\n','(650, 689, -60, 60, true),\n            (-36, -4, 7.0f, 9.1f, false), (18, 64, 7.1f, 9.2f, false), (62, 96, -10.7f, -8.6f, false), (139, 173, 7.2f, 9.3f, false), (400, 443, 7.1f, 9.2f, false), (414, 449, -10.8f, -8.7f, false), (601, 636, 7.1f, 9.2f, false) // the old fences\n'); if(!d.includes('the old fences')) throw 'clear'
fs.writeFileSync(R+'Outside.Drive.cs',d)
ed('Editor/Art.cs',[['bool cut = look == null && !set.StartsWith("Signs/") && File.Exists(ArtRoot + set + "_color.png");','bool plate = key == "Road_Bend" || key == "Road_Beast" || key == "Road_Speed", cut = look == null && (!set.StartsWith("Signs/") || plate) && File.Exists(ArtRoot + set + "_color.png");'],['m.SetFloat("_Cull", thin || cut || look','m.SetFloat("_Cull", thin || cut && !plate || look']])
