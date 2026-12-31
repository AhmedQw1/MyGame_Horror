// the show lamps in front of the floats: a real can on a bracket with a round glass
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const f=R+'Editor/Grounds.cs'; let t=fs.readFileSync(f,'utf8'); const a=t.indexOf('            void Foot(float x, float z, Vector3 aim'), b=t.indexOf('\n',a); if(a<0) throw 'no Foot';
const neu=`            void Foot(float x, float z, Vector3 aim, Color c, float power, float range, float angle, float broken, string glass = "lamp on")
            {
                float g = On(x, z); var at = V(x, g + 0.27f, z); var q = Quaternion.LookRotation(aim - at); var side = q * Vector3.right; var axle = at - q * V(0, 0, 0.12f); var foot = V(axle.x, g + 0.012f, axle.z);
                Lathe("black", at - q * V(0, 0, 0.27f), q * Vector3.forward, Line(0, 0, 0, 0.05f, 0.03f, 0.082f, 0.07f, 0.1f, 0.22f, 0.114f, 0.234f, 0.128f, 0.264f, 0.128f, 0.264f, 0.114f, 0.225f, 0.11f), 24, 0);
                Tube("iron", new[] { axle + side * 0.142f, foot + side * 0.142f, foot - side * 0.142f, axle - side * 0.142f }, 0.009f, 7, 0.03f, 0); foreach (var s in new[] { -1, 1 }) Lathe("iron", axle + side * s * 0.105f, side * s, Line(0, 0.02f, 0.03f, 0.02f, 0.034f, 0.034f, 0.062f, 0.034f, 0.066f, 0), 12, 0);
                var back = at - q * V(0, 0, 0.27f); var away = Vector3.ProjectOnPlane(q * Vector3.back, Vector3.up).normalized; Vector3 Lie(float d, float w) { var p = back + away * d + side * w; p.y = On(p.x, p.z) + 0.012f; return p; } Tube("rubber", new[] { back, back + away * 0.1f + Vector3.down * 0.03f, Lie(0.22f, 0.02f), Lie(0.5f, 0.12f), Lie(0.9f, 0.05f), Lie(1.3f, 0.2f) }, 0.009f, 6, 0.08f, 0);
                var l = Shell.Make("Show lamp", at + q * V(0, 0, 0.03f), aim - at, Lamp.Kind.Always, c, power, range, angle, false, broken, Vector3.zero, V(0.224f, 0.006f, 0.224f), glass, false); l.glass.transform.SetPositionAndRotation(at - q * V(0, 0, 0.03f), q * Quaternion.Euler(90, 0, 0)); Out(l);
            }`;
fs.writeFileSync(f,t.slice(0,a)+neu+t.slice(b));
