using System;
using System.Runtime.InteropServices;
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
    /// picks the simple version for everything farther away, and leaves the shadow away where it can't fall into the picture. Then the graphics card gets one list of plants and one order for
    /// each material. All models that share a material are melted into one mesh, because the processor needs as long for one order as the graphics card needs for a hundred trees.
    /// </summary>
    public class Woods : MonoBehaviour
    {
        [Serializable] public class Kind { public string name; public float[] until; public bool shadow; public float tall; [NonSerialized] public bool still; }
        /// <summary>Every model with this material, one after the other. In its fourth picture coordinate each point carries the number of its model: kind * 3 + step.</summary>
        [Serializable] public class Bulk { public Material look; public Mesh mesh; public Part[] parts; [NonSerialized] public int seen, seenN, cast, castN; }
        [Serializable] public struct Part { public int kind, step, start, count; }
        public Kind[] kinds; public Bulk[] bulks;
        /// <summary>One plant each: place, turn, size and kind, sorted along the road. Starts says where each piece of ten meters begins.</summary>
        public Vector4[] places; public float[] sizes; public byte[] kind; public int[] starts; public float from;
        /// <summary>The trunks a car can hit. Y is how thick they are.</summary>
        public Vector3[] trunks;
        public const float Piece = 10f;
        /// <summary>How far the plants on the ground are drawn. The graphics settings can shorten it.</summary>
        [NonSerialized] public float reach = 1f;
        readonly Plane[] sides = new Plane[6];

        /// <summary>Three steps from fine to simple, each with and without a shadow.</summary>
        const int Steps = 3, Slots = Steps * 2;
        [StructLayout(LayoutKind.Sequential)] struct Plant { public float4 at; public float size; }
        NativeArray<Plant> ready, now; NativeArray<float4> ball; NativeArray<byte> sort; NativeArray<float4> limits; NativeArray<float4> planes; NativeArray<int> count, first; NativeArray<short> slot; NativeArray<uint2> begins; NativeArray<GraphicsBuffer.IndirectDrawIndexedArgs> orders;
        GraphicsBuffer plantsOn, beginsOn, ordersOn; MaterialPropertyBlock lists;

        void OnEnable() => Prepare();
        void OnDestroy() => Free();

        void Prepare()
        {
            if (ready.IsCreated || kinds == null || places == null || places.Length == 0 || bulks == null || bulks.Length == 0) return; int n = places.Length, most = 0; foreach (var b in bulks) most += b.parts.Length * 2;
            ready = new NativeArray<Plant>(n, Allocator.Persistent); now = new NativeArray<Plant>(n, Allocator.Persistent); ball = new NativeArray<float4>(n, Allocator.Persistent); sort = new NativeArray<byte>(kind, Allocator.Persistent); slot = new NativeArray<short>(n, Allocator.Persistent); planes = new NativeArray<float4>(4, Allocator.Persistent); limits = new NativeArray<float4>(kinds.Length, Allocator.Persistent); count = new NativeArray<int>(kinds.Length * Slots, Allocator.Persistent); first = new NativeArray<int>(kinds.Length * Slots, Allocator.Persistent);
            begins = new NativeArray<uint2>(kinds.Length * Steps, Allocator.Persistent); orders = new NativeArray<GraphicsBuffer.IndirectDrawIndexedArgs>(most, Allocator.Persistent);
            for (int i = 0; i < n; i++) { var p = places[i]; float tall = kinds[kind[i]].tall * sizes[i]; ready[i] = new Plant { at = new float4(p.x, p.y, p.z, math.radians(p.w)), size = sizes[i] }; ball[i] = new float4(p.x, p.y + tall * 0.5f, p.z, tall); }
            // Plants are drawn without an object of their own, so the loader of pictures never learns that someone looks at them and keeps the coarse ones. Ask for the sharp ones by name.
            foreach (var b in bulks) foreach (int id in b.look.GetTexturePropertyNameIDs()) if (b.look.GetTexture(id) is Texture2D t && t.streamingMipmaps) t.requestedMipmapLevel = 0;
            if (!SystemInfo.supportsInstancing || !SystemInfo.supportsIndirectArgumentsBuffer || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            plantsOn = new GraphicsBuffer(GraphicsBuffer.Target.Structured, n, Marshal.SizeOf<Plant>()); beginsOn = new GraphicsBuffer(GraphicsBuffer.Target.Structured, begins.Length, 8); ordersOn = new GraphicsBuffer(GraphicsBuffer.Target.IndirectArguments, most, GraphicsBuffer.IndirectDrawIndexedArgs.size); lists = new MaterialPropertyBlock(); lists.SetBuffer("_Plants", plantsOn); lists.SetBuffer("_First", beginsOn);
        }
        /// <summary>Gives the memory back. The game does that by itself, the map tools have to ask.</summary>
        public void Free() { if (!ready.IsCreated) return; ready.Dispose(); now.Dispose(); ball.Dispose(); sort.Dispose(); slot.Dispose(); planes.Dispose(); limits.Dispose(); count.Dispose(); first.Dispose(); begins.Dispose(); orders.Dispose(); plantsOn?.Release(); beginsOn?.Release(); ordersOn?.Release(); plantsOn = beginsOn = ordersOn = null; }

        void LateUpdate() { var cam = Camera.main; if (cam != null) Draw(cam); }

        public void Draw(Camera cam)
        {
            if (kinds == null || starts == null || starts.Length < 2) return; Prepare(); if (plantsOn == null) return; /* a copy without a graphics card draws nothing */ var eye = cam.transform.position; float along = Road.Near(eye); GeometryUtility.CalculateFrustumPlanes(cam, sides); for (int i = 0; i < 4; i++) planes[i] = new float4(sides[i].normal, sides[i].distance);
            float far = Mathf.Min(cam.farClipPlane, 175f); int a = Mathf.Clamp((int)((along - far - from) / Piece), 0, starts.Length - 1), b = Mathf.Clamp((int)((along + far - from) / Piece) + 1, 0, starts.Length - 1);
            int quality = QualitySettings.GetQualityLevel(); reach = quality == 0 ? 0.62f : quality == 1 ? 0.82f : 1f; for (int i = 0; i < kinds.Length; i++) { var u = kinds[i].until; float lim = kinds[i].shadow ? 1f : reach; limits[i] = new float4(u[0] * lim, u.Length > 1 ? u[1] * lim : 0, u.Length > 2 ? u[2] * lim : 0, kinds[i].shadow && !kinds[i].still ? 1 : 0); }
            // How the shadow of a tree lies on the ground: away from the moon, and longer than the tree is tall.
            var sun = RenderSettings.sun; float3 lies = 0; float shade = 0; if (sun != null && sun.isActiveAndEnabled && sun.shadows != LightShadows.None) { var d = sun.transform.forward; if (d.y < -0.05f) { lies = new float3(d.x / -d.y, 0, d.z / -d.y); shade = GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset q ? q.shadowDistance : 50f; } }
            new Pick { ready = ready, now = now, ball = ball, sort = sort, limits = limits, planes = planes, count = count, first = first, slot = slot, a = starts[a], b = starts[b], eye = eye, far = far, lies = lies, shade = shade }.Run();
            int all = 0; for (int i = 0; i < count.Length; i++) all += count[i]; if (all == 0) return;
            for (int i = 0; i < begins.Length; i++) begins[i] = new uint2((uint)first[i * 2], (uint)first[i * 2 + 1]);
            // Near models first, so the graphics card can skip what they hide. Models that nobody sees get no order.
            int have = 0; void Order(in Part p, int n) { if (n > 0 || !Application.isPlaying) /* the map tools take many pictures within one frame, there every model keeps its own line */ orders[have++] = new GraphicsBuffer.IndirectDrawIndexedArgs { indexCountPerInstance = (uint)p.count, instanceCount = (uint)n, startIndex = (uint)p.start }; }
            foreach (var u in bulks)
            {
                u.seen = have; foreach (var p in u.parts) { int s = (p.kind * Steps + p.step) * 2; Order(p, count[s] + count[s + 1]); } u.seenN = have - u.seen;
                u.cast = have; foreach (var p in u.parts) Order(p, count[(p.kind * Steps + p.step) * 2 + 1]); u.castN = have - u.cast;
            }
            if (have == 0) return; plantsOn.SetData(now, 0, 0, all); beginsOn.SetData(begins); ordersOn.SetData(orders, 0, 0, have); var ahead = cam.transform.forward;
            foreach (var u in bulks)
            {
                var r = new RenderParams(u.look) { worldBounds = new Bounds(eye + ahead * (u.parts[0].step == 2 ? 120f : 8f), Vector3.one * 2500f), shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, renderingLayerMask = Map.Outdoors, lightProbeUsage = LightProbeUsage.Off, matProps = lists };
                if (u.seenN > 0) Graphics.RenderMeshIndirect(r, u.mesh, ordersOn, u.seenN, u.seen); if (u.castN == 0) continue; r.shadowCastingMode = ShadowCastingMode.ShadowsOnly; Graphics.RenderMeshIndirect(r, u.mesh, ordersOn, u.castN, u.cast);
            }
        }

        [BurstCompile]
        struct Pick : IJob
        {
            [ReadOnly] public NativeArray<Plant> ready; [WriteOnly] public NativeArray<Plant> now; [ReadOnly] public NativeArray<float4> ball, limits, planes; [ReadOnly] public NativeArray<byte> sort; public NativeArray<int> count, first; public NativeArray<short> slot; public int a, b; public float3 eye, lies; public float far, shade;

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
                for (int i = a; i < b; i++) { int n = slot[i]; if (n < 0) continue; var m = ready[i]; var l = limits[sort[i]]; float last = math.max(l.x, math.max(l.y, l.z)), f = math.saturate((last - math.distance(ball[i].xz, eye.xz)) / (last * 0.18f)); /* the last steps before it ends it is smaller, so nothing pops up in front of you */ if (f < 1f && last < 170f) { f = f * (2f - f); m.size *= f; } now[first[n] + count[n]] = m; count[n]++; }
            }
        }
    }
}
