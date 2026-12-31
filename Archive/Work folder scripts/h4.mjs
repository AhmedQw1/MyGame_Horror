import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b] of list){const n=s.split(a).length-1;if(n!==1)throw new Error(f+': '+n+' times: '+a.slice(0,90));s=s.replace(a,()=>b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
let a=fs.readFileSync(d+'Editor/Art.cs','utf8'); console.log(a.match(/public static .*class Art.*/)[0]);
edit('Editor/Art.cs',[
[`public static class Art
`,`public static partial class Art
`],
[`{ "cloth gray", T(`,`{ "cloth black", T("velour_velvet", 0.8f, "17161a") }, { "merry", T("curly_teddy_natural", 0.9f, "b07a26") }, { "merry light", T("curly_teddy_natural", 0.9f, "c9b48a") }, { "cloth gray", T(`],
]);
fs.writeFileSync(d+'Editor/Art.Shapes.cs',`using System;
using System.Collections.Generic;
using UnityEngine;

namespace MonsterSuit.EditorTools
{
    /// <summary>Round and soft shapes that are not on any lathe: heads, pipes seen from inside.</summary>
    public static partial class Art
    {
        /// <summary>The strip between two rings of a pipe, seen from inside.</summary>
        static internal void Skin(string look, Vector3[] a, Vector3[] an, Vector3[] b, Vector3[] bn, float la, float lb, Vector3 along, Vector3 room)
        {
            var q = In(Mat(look), room, 1); int w = a.Length, s = q.v.Count; float wide = (a[1] - a[0]).magnitude;
            for (int r = 0; r < 2; r++) for (int k = 0; k < w; k++) { q.v.Add(r == 0 ? a[k] : b[k]); q.n.Add(r == 0 ? an[k] : bn[k]); q.t.Add(new Vector4(along.x, along.y, along.z, 1)); q.uv.Add(new Vector2(r == 0 ? la : lb, k * wide)); }
            for (int k = 0; k < w - 1; k++) { int i = s + k; q.tri.AddRange(new[] { i, i + 1, i + w, i + 1, i + w + 1, i + w }); }
        }

        /// <summary>A round body with three sizes. Cut leaves out the parts it says yes to, for a mouth or eye holes. Shape can push every point in or out.</summary>
        public static void Ball(string look, Vector3 at, Vector3 size, int sides = 32, int rows = 20, Func<Vector3, bool> cut = null, Quaternion? turn = null, bool inside = false, int shadows = 1, Func<Vector3, float> shape = null, Vector3? room = null)
        { using var track_ = Track("ball " + look);
            var b = In(Mat(look), room ?? at, shadows); var q = turn ?? Quaternion.identity; int s = b.v.Count; float around = Mathf.PI * (size.x + size.z) / 2;
            Vector3 Unit(int i, int k) { float u = k * Mathf.PI * 2 / sides, v = i * Mathf.PI / rows; return new Vector3(Mathf.Sin(v) * Mathf.Sin(u), Mathf.Cos(v), Mathf.Sin(v) * Mathf.Cos(u)); }
            Vector3 Point(Vector3 u) => Vector3.Scale(u, size / 2) * (shape != null ? shape(u) : 1f);
            for (int i = 0; i <= rows; i++) for (int k = 0; k <= sides; k++)
            {
                var u = Unit(i, k); var n = new Vector3(u.x / size.x, u.y / size.y, u.z / size.z).normalized; if (shape != null && i > 0 && i < rows) { var dx = Point(Unit(i, k) + Vector3.Cross(Vector3.up, u).normalized * 0.02f) - Point(Unit(i, k) - Vector3.Cross(Vector3.up, u).normalized * 0.02f); var ty = Vector3.Cross(u, Vector3.Cross(Vector3.up, u)).normalized * 0.02f; var dy = Point(u + ty) - Point(u - ty); var m = Vector3.Cross(dy, dx).normalized; n = Vector3.Dot(m, u) < 0 ? -m : m; }
                float a = k * Mathf.PI * 2 / sides; var t = q * new Vector3(Mathf.Cos(a), 0, -Mathf.Sin(a)); b.v.Add(at + q * Point(u)); b.n.Add(q * (inside ? -n : n)); b.t.Add(new Vector4(t.x, t.y, t.z, -1)); b.uv.Add(new Vector2(k * around / sides, -i * Mathf.PI * size.y / 2 / rows));
            }
            int w = sides + 1; for (int i = 0; i < rows; i++) for (int k = 0; k < sides; k++) { if (cut != null && cut(((Unit(i, k) + Unit(i + 1, k + 1)) / 2).normalized)) continue; int p = s + i * w + k; b.tri.AddRange(inside ? new[] { p, p + w, p + 1, p + 1, p + w, p + w + 1 } : new[] { p, p + 1, p + w, p + 1, p + w + 1, p + w }); }
        }
    }
}
`);
