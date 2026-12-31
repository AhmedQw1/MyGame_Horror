import fs from 'fs'; const F='st2/Assets/MonsterSuit/Scripts/Apron.cs'; let s=fs.readFileSync(F,'utf8').replace(/\r\n/g,'\n'); const r=(a,b)=>{if(s.split(a).length!==2)throw (s.split(a).length-1)+'x '+a.slice(0,90);s=s.replace(a,()=>b)};
r("fat = new float[9];","fat = new float[9]; Transform joint = bones[at[from]], next = bones[at[to]]; var part_ = new bool[bones.Length]; for (int i = 0; i < bones.Length; i++) part_[i] = bones[i] != null && bones[i].IsChildOf(joint) && !bones[i].IsChildOf(next); // The twist bones carry most of the calf.");
r("if (weights[i].boneIndex0 != at[from] || mine.Contains(i)) continue;","if (!part_[weights[i].boneIndex0] || mine.Contains(i)) continue;");
r("legs; NativeArray<float> thick;","legs; NativeArray<float> thick, spare;"); r("thick.Dispose();","thick.Dispose(); spare.Dispose();");
r("for (int n = 0; n < All; n++) made[n] = rest[n];","for (int n = 0; n < All; n++) made[n] = rest[n];\n            // As the apron was made it touches the legs here and there. That is meant to be, so nothing pushes there.\n            spare = new NativeArray<float>(All, Allocator.Persistent); for (int j = 0; j < 6; j++) legs[j] = body.MultiplyPoint3x4(Joint(2 + j)); for (int k = 0; k < 6; k++) legs[6 + k] = legs[4 + k / 3] + new float3(0, -0.03f - 0.02f * (k % 3), 0.09f * (k % 3)); var hang = new Hang { made = made, legs = legs, thick = thick, spare = spare }; for (int n = Cols; n < All; n++) { float lack = 0; for (int e = 0; e < 12; e++) { var q = made[n]; q.z += lack; if (math.lengthsq(hang.Way(q, 0)) < 1e-8f) break; lack += 0.01f; } spare[n] = lack; }");
r("legs = legs, thick = thick, h = h","legs = legs, thick = thick, spare = spare, h = h");
r("[ReadOnly] public NativeArray<float> thick; public float h","[ReadOnly] public NativeArray<float> thick, spare; public float h");
const i=s.indexOf("            bool Push(int a, int b)"),j=s.indexOf("            /// <summary>The front of something round"); if(i<0||j<0) throw 'push';
s=s.slice(0,i)+`            bool Push(int a, int b)
            {
                var way = a == b ? Way(p[a], spare[a]) : Way((p[a] + p[b]) * 0.5f, (spare[a] + spare[b]) * 0.5f); int row = math.max(a, b) / Cols; if (row < 3) way *= row == 1 ? 0.4f : 0.8f; // At the waist the leather is tied to him.
                if (math.lengthsq(way) < 1e-10f) return false; if (a == b || b < Cols) { p[a] += b < Cols ? way * 1.5f : way; return true; } p[a] += way; p[b] += way; return true;
            }
            /// <summary>The way out of both legs and both feet.</summary>
            public float3 Way(float3 q, float give)
            {
                var way = Out(q, 0, give); way += Out(q + way, 1, give); q += way; float lack = 0; for (int i = 6; i < 12; i++) { var t = legs[i]; if (t.z + 0.055f + Gap - q.z <= lack) continue; lack = math.max(lack, t.z + Bulge(math.length(q.xy - t.xy), 0.055f) + Gap - q.z); } way.z += lack; return way;
            }

`+s.slice(j);
r("float3 Out(float3 q, int leg)","float3 Out(float3 q, int leg, float give)"); r("+ Gap - sign * best; if (lack","+ Gap - give - sign * best; if (lack");
// no zigzag: every knot leans a little towards the middle of its neighbours
r("                    hit = hit2 = 0; for","                    for (int n = Cols; n < All - Cols; n++) { var l = p[n]; l.yz += ((p[n - Cols].yz + p[n + Cols].yz - made[n - Cols].yz - made[n + Cols].yz) * 0.5f + made[n].yz - l.yz) * 0.2f; p[n] = l; }\n                    for (int n = Cols; n < All; n++) { int c = n % Cols; if (c == 0 || c == Cols - 1) continue; var l = p[n]; l.yz += ((p[n - 1].yz + p[n + 1].yz - made[n - 1].yz - made[n + 1].yz) * 0.5f + made[n].yz - l.yz) * 0.1f; p[n] = l; }\n                    hit = hit2 = 0; for");
fs.writeFileSync(F,s);
