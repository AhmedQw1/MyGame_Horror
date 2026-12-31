import fs from 'fs'; const f='st2/Assets/MonsterSuit/Scripts/Woods.cs'; let s=fs.readFileSync(f,'utf8'); const nl=s.includes('\r\n'); s=s.replace(/\r\n/g,'\n')
const a=s.indexOf('    /// <summary>\n    /// The forest along the road'); if(a<0) throw 'start'
s=`using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonsterSuit
{
    /// <summary>
    /// The forest along the road: thousands of trees and plants without a single object. Where each one stands is worked out once. In every frame a quick job looks up what is near you,
    /// picks the simple version for everything farther away, and leaves the shadow away where it can't fall into the picture. Then each kind is drawn in one go.
    /// </summary>
    public class Woods : MonoBehaviour
    {
        [Serializable] public class Kind { public string name; public Mesh[] meshes; public float[] until; public Material[] skins; public bool shadow; [NonSerialized] public Material[][] use; }
        public Kind[] kinds;
        /// <summary>One plant each: place, turn, size and kind, sorted along the road. Starts says where each piece of ten meters begins.</summary>
        public Vector4[] places; public float[] sizes; public byte[] kind; public int[] starts; public float from;
        /// <summary>The trunks a car can hit. Y is how thick they are.</summary>
        public Vector3[] trunks;
        public const float Piece = 10f;
        /// <summary>How far the plants on the ground are drawn. The graphics settings can shorten it.</summary>
        [NonSerialized] public float reach = 1f;
        Bounds all = new Bounds(new Vector3(0, 0, -500), Vector3.one * 2500f); readonly Plane[] sides = new Plane[6];

        /// <summary>Three steps from fine to simple, each with and without a shadow.</summary>
        const int Steps = 3, Slots = Steps * 2;
        NativeArray<Matrix4x4> ready, now; NativeArray<float4> ball; NativeArray<byte> sort; NativeArray<float4> limits; NativeArray<float4> planes; NativeArray<int> count, first; NativeArray<short> slot;

        void OnEnable() => Prepare();
        void OnDestroy() => Free();

        void Prepare()
        {
            if (ready.IsCreated || kinds == null || places == null) return; int n = places.Length;
            foreach (var k in kinds)
            {
                k.use = new Material[k.meshes.Length][];
                for (int i = 0; i < k.meshes.Length; i++) { k.use[i] = new Material[k.meshes[i].subMeshCount]; for (int s = 0; s < k.use[i].Length; s++) k.use[i][s] = k.skins[i * 2 + Mathf.Min(s, 1)] != null ? k.skins[i * 2 + Mathf.Min(s, 1)] : k.skins[i * 2]; }
            }
            ready = new NativeArray<Matrix4x4>(n, Allocator.Persistent); now = new NativeArray<Matrix4x4>(n, Allocator.Persistent); ball = new NativeArray<float4>(n, Allocator.Persistent); sort = new NativeArray<byte>(kind, Allocator.Persistent); slot = new NativeArray<short>(n, Allocator.Persistent); planes = new NativeArray<float4>(4, Allocator.Persistent); limits = new NativeArray<float4>(kinds.Length, Allocator.Persistent); count = new NativeArray<int>(kinds.Length * Slots, Allocator.Persistent); first = new NativeArray<int>(kinds.Length * Slots, Allocator.Persistent);
            for (int i = 0; i < n; i++) { var p = places[i]; float tall = 0; foreach (var m in kinds[kind[i]].meshes) tall = Mathf.Max(tall, m.bounds.size.y); tall *= sizes[i]; ready[i] = Matrix4x4.TRS(new Vector3(p.x, p.y, p.z), Quaternion.Euler(0, p.w, 0), Vector3.one * sizes[i]); ball[i] = new float4(p.x, p.y + tall * 0.5f, p.z, tall); }
            // Plants are drawn without an object of their own, so the loader of pictures never learns that someone looks at them and keeps the coarse ones. Ask for the sharp ones by name.
            foreach (var k in kinds) foreach (var m in k.skins) if (m != null) foreach (int id in m.GetTexturePropertyNameIDs()) if (m.GetTexture(id) is Texture2D t && t.streamingMipmaps) t.requestedMipmapLevel = 0;
        }
        /// <summary>Gives the memory back. The game does that by itself, the map tools have to ask.</summary>
        public void Free() { if (!ready.IsCreated) return; ready.Dispose(); now.Dispose(); ball.Dispose(); sort.Dispose(); slot.Dispose(); planes.Dispose(); limits.Dispose(); count.Dispose(); first.Dispose(); }

        void LateUpdate() { if (!SystemInfo.supportsInstancing) return; /* a copy without a graphics card draws nothing */ var cam = Camera.main; if (cam != null) Draw(cam); }

        public void Draw(Camera cam)
        {
            if (kinds == null || starts == null || starts.Length < 2) return; Prepare(); var eye = cam.transform.position; float along = Road.Near(eye); GeometryUtility.CalculateFrustumPlanes(cam, sides); for (int i = 0; i < 4; i++) planes[i] = new float4(sides[i].normal, sides[i].distance);
            float far = Mathf.Min(cam.farClipPlane, 175f); int a = Mathf.Clamp((int)((along - far - from) / Piece), 0, starts.Length - 1), b = Mathf.Clamp((int)((along + far - from) / Piece) + 1, 0, starts.Length - 1);
            for (int i = 0; i < kinds.Length; i++) { var u = kinds[i].until; float lim = kinds[i].shadow ? 1f : reach; limits[i] = new float4(u[0] * lim, u.Length > 1 ? u[1] * lim : 0, u.Length > 2 ? u[2] * lim : 0, kinds[i].shadow ? 1 : 0); }
            // How the shadow of a tree lies on the ground: away from the moon, and longer than the tree is tall.
            var sun = RenderSettings.sun; float3 lies = 0; float shade = 0; if (sun != null && sun.isActiveAndEnabled && sun.shadows != LightShadows.None) { var d = sun.transform.forward; if (d.y < -0.05f) { lies = new float3(d.x / -d.y, 0, d.z / -d.y); shade = GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset q ? q.shadowDistance : 50f; } }
            new Pick { ready = ready, now = now, ball = ball, sort = sort, limits = limits, planes = planes, count = count, first = first, slot = slot, a = starts[a], b = starts[b], eye = eye, far = far, lies = lies, shade = shade }.Run();
            for (int i = 0; i < kinds.Length; i++) for (int s = 0; s < Slots; s++)
            {
                int have = count[i * Slots + s]; if (have == 0) continue; var k = kinds[i]; int lod = s / 2;
                for (int m = 0; m < k.use[lod].Length; m++)
                {
                    var r = new RenderParams(k.use[lod][m]) { worldBounds = all, shadowCastingMode = s % 2 == 1 ? ShadowCastingMode.On : ShadowCastingMode.Off, receiveShadows = true, renderingLayerMask = Map.Outdoors, lightProbeUsage = LightProbeUsage.Off, camera = null };
                    for (int at = 0; at < have; at += 1023) Graphics.RenderMeshInstanced(r, k.meshes[lod], m, now, Mathf.Min(1023, have - at), first[i * Slots + s] + at);
                }
            }
        }

        [BurstCompile]
        struct Pick : IJob
        {
            [ReadOnly] public NativeArray<Matrix4x4> ready; [WriteOnly] public NativeArray<Matrix4x4> now; [ReadOnly] public NativeArray<float4> ball, limits, planes; [ReadOnly] public NativeArray<byte> sort; public NativeArray<int> count, first; public NativeArray<short> slot; public int a, b; public float3 eye, lies; public float far, shade;

            bool Seen(float3 c, float r) { for (int i = 0; i < 4; i++) if (math.dot(planes[i].xyz, c) + planes[i].w < -r) return false; return true; }

            public void Execute()
            {
                for (int i = 0; i < count.Length; i++) count[i] = 0;
                for (int i = a; i < b; i++)
                {
                    slot[i] = -1; var q = ball[i]; float d = math.distance(q.xz, eye.xz); if (d > far) continue; int k = sort[i]; var lim = limits[k]; int lod = d <= lim.x ? 0 : d <= lim.y ? 1 : d <= lim.z ? 2 : 3; if (lod == 3) continue;
                    if (d > 20f && !Seen(q.xyz, q.w * 0.55f + 1f)) continue; int cast = 0;
                    if (lim.w > 0 && lod < 2 && shade > 0)
                    {
                        // From the foot of the tree to the end of its shadow: does any of that come close enough to be drawn, and into the picture?
                        var foot = new float3(q.x, q.y - q.w * 0.5f, q.z); var along = lies * q.w; float t = math.saturate(math.dot(eye.xz - foot.xz, along.xz) / math.max(0.01f, math.lengthsq(along.xz))); if (math.distance(foot.xz + along.xz * t, eye.xz) < shade + 3f && Seen(foot + along * 0.5f, math.length(along) * 0.5f + 4f)) cast = 1;
                    }
                    int n = k * Slots + lod * 2 + cast; slot[i] = (short)n; count[n]++;
                }
                int sum = 0; for (int i = 0; i < count.Length; i++) { first[i] = sum; sum += count[i]; count[i] = 0; }
                for (int i = a; i < b; i++) { int n = slot[i]; if (n < 0) continue; now[first[n] + count[n]] = ready[i]; count[n]++; }
            }
        }
    }
}
`
fs.writeFileSync(f,nl?s.replace(/\n/g,'\r\n'):s)
