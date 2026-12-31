import fs from 'fs'; import {ed} from './ed.mjs'
// ---- shader
const S='proj/Assets/MonsterSuit/Shaders/'; let t=fs.readFileSync(S+'Leaves.shader','utf8').replace(/\r\n/g,'\n'); const rep=(a,b,all)=>{ if(!t.includes(a)) throw new Error('not found: '+a.slice(0,80)); t=all?t.replaceAll(a,b):t.replace(a,()=>b) }
rep('#pragma target 3.0','#pragma target 4.5',true)
rep('#pragma multi_compile_instancing','#pragma multi_compile_instancing\n            #pragma skip_variants INSTANCING_ON',true)
t=t.replace(/#pragma instancing_options renderinglayer/g,'#pragma instancing_options procedural:Planted renderinglayer')
// the two passes without rendering layers
for (const name of ['ShadowCaster','DepthOnly']) { const at=t.indexOf('Name "'+name+'"'), i=t.indexOf('#pragma skip_variants INSTANCING_ON',at); t=t.slice(0,i)+'#pragma instancing_options procedural:Planted\n            '+t.slice(i) }
rep('Varyings V(Attributes i) { UNITY_SETUP_INSTANCE_ID(i); i.positionOS = Windy(i.positionOS); return LitPassVertexSimple(i); }','Varyings V(Attributes i PLANTED, out nointerpolation half own : TEXCOORD13) { WHICH; UNITY_SETUP_INSTANCE_ID(i); i.positionOS = Windy(i.positionOS); float2 at = Foot().xz; own = frac(sin(dot(at, float2(12.9898, 78.233))) * 43758.5453); return LitPassVertexSimple(i); }')
rep('void F(Varyings i, out half4 color','void F(Varyings i, nointerpolation half own : TEXCOORD13, out half4 color')
rep('Varyings V(Attributes i) { UNITY_SETUP_INSTANCE_ID(i); i.positionOS = Windy(i.positionOS); return ShadowPassVertex(i); }','Varyings V(Attributes i PLANTED) { WHICH; UNITY_SETUP_INSTANCE_ID(i); i.positionOS = Windy(i.positionOS); return ShadowPassVertex(i); }')
rep('#include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"\n','#include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"\n            #define PLANTED_SHADOW 1\n')
rep('Varyings V(Attributes i) { UNITY_SETUP_INSTANCE_ID(i); i.position = Windy(i.position); return DepthOnlyVertex(i); }','Varyings V(Attributes i PLANTED) { WHICH; UNITY_SETUP_INSTANCE_ID(i); i.position = Windy(i.position); return DepthOnlyVertex(i); }')
rep('Varyings V(Attributes i) { UNITY_SETUP_INSTANCE_ID(i); i.positionOS = Windy(i.positionOS); return DepthNormalsVertex(i); }','Varyings V(Attributes i PLANTED) { WHICH; UNITY_SETUP_INSTANCE_ID(i); i.positionOS = Windy(i.positionOS); return DepthNormalsVertex(i); }')
const a=t.indexOf('SurfaceData s = (SurfaceData)0; s.albedo ='), b=t.indexOf('* _BaseColor.rgb;',a); let line=t.slice(a,b); t=t.slice(0,a)+line.replace('s.albedo = lerp(dot(pic.rgb, half3(0.3, 0.6, 0.1)).xxx, pic.rgb, 0.66) * half3(0.90, 0.94, 1.0) ','s.albedo = lerp(lerp(dot(pic.rgb, half3(0.3, 0.6, 0.1)).xxx, pic.rgb, 0.66) * half3(0.90, 0.94, 1.0), pic.rgb, _SpecColor.r) ')+t.slice(b)
const c=t.indexOf('#if defined(UNITY_INSTANCING_ENABLED)\n'), d=t.indexOf('#endif',c); t=t.slice(0,c)+`#if defined(UNITY_PROCEDURAL_INSTANCING_ENABLED)
                // No two are the same green.
                s.albedo *= lerp(lerp(half3(0.55, 0.55, 0.50), half3(0.82, 0.82, 0.80), _SpecColor.r), half3(1.00, 0.97, 0.88), own);
                #else // on a wall or a wagon
                s.albedo *= half3(0.72, 0.70, 0.64);
                `+t.slice(d)
rep('_SpecColor("Unused", Color) = (0,0,0,0)','_SpecColor("Stone, not a leaf", Color) = (0,0,0,0)')
fs.writeFileSync(S+'Leaves.shader',t)
let h=fs.readFileSync(S+'Leaves.hlsl','utf8').replace(/\r\n/g,'\n')
h=h.replace('float3 Foot()',`#if defined(UNITY_PROCEDURAL_INSTANCING_ENABLED)
// The whole forest is drawn in a few orders. Each point of the big mesh knows which model it belongs to, and this list says which plants of that model are standing around you (see Woods.cs).
struct Plant { float4 at; float size; };
StructuredBuffer<Plant> _Plants; StructuredBuffer<uint2> _First; static uint _Which;
#define PLANTED , float which : TEXCOORD3
#define WHICH _Which = (uint)(which + 0.5)
void Planted()
{
#ifndef SHADER_STAGE_FRAGMENT
    #ifdef PLANTED_SHADOW
    uint first = _First[_Which].y;
    #else
    uint first = _First[_Which].x;
    #endif
    Plant p = _Plants[first + unity_InstanceID]; float s, c; sincos(p.at.w, s, c); float k = p.size, q = 1 / max(k, 0.0001);
    unity_ObjectToWorld = float4x4(c * k, 0, s * k, p.at.x, 0, k, 0, p.at.y, -s * k, 0, c * k, p.at.z, 0, 0, 0, 1);
    unity_WorldToObject = float4x4(c * q, 0, -s * q, (s * p.at.z - c * p.at.x) * q, 0, q, 0, -p.at.y * q, s * q, 0, c * q, (-s * p.at.x - c * p.at.z) * q, 0, 0, 0, 1);
#endif
}
#else
#define PLANTED
#define WHICH
#endif

float3 Foot()`).replace('#if defined(UNITY_INSTANCING_ENABLED)\n    // Only what','#if defined(UNITY_PROCEDURAL_INSTANCING_ENABLED)\n    // Only what')
fs.writeFileSync(S+'Leaves.hlsl',h)
// ---- Woods.cs
const W='st2/Assets/MonsterSuit/Scripts/Woods.cs'; let w=fs.readFileSync(W,'utf8').replace(/\r\n/g,'\n'); const pick=w.slice(w.indexOf('        [BurstCompile]')); const head=`using System;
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
            if (ready.IsCreated || kinds == null || places == null || bulks == null) return; int n = places.Length, most = 0; foreach (var b in bulks) most += b.parts.Length * 2;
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
`
const m0=w.indexOf('            float far = Mathf.Min(cam.farClipPlane'), m1=w.indexOf('            for (int i = 0; i < kinds.Length; i++) for (int s = 0; s < Slots; s++)'); let mid=w.slice(m0,m1)
const tail=`            int all = 0; for (int i = 0; i < count.Length; i++) all += count[i]; if (all == 0) return;
            for (int i = 0; i < begins.Length; i++) begins[i] = new uint2((uint)first[i * 2], (uint)first[i * 2 + 1]);
            // Near models first, so the graphics card can skip what they hide. Models that nobody sees get no order.
            int have = 0; void Order(in Part p, int n) { if (n > 0) orders[have++] = new GraphicsBuffer.IndirectDrawIndexedArgs { indexCountPerInstance = (uint)p.count, instanceCount = (uint)n, startIndex = (uint)p.start }; }
            foreach (var b in bulks)
            {
                b.seen = have; foreach (var p in b.parts) { int s = (p.kind * Steps + p.step) * 2; Order(p, count[s] + count[s + 1]); } b.seenN = have - b.seen;
                b.cast = have; foreach (var p in b.parts) Order(p, count[(p.kind * Steps + p.step) * 2 + 1]); b.castN = have - b.cast;
            }
            if (have == 0) return; plantsOn.SetData(now, 0, 0, all); beginsOn.SetData(begins); ordersOn.SetData(orders, 0, 0, have); var ahead = cam.transform.forward;
            foreach (var b in bulks)
            {
                var r = new RenderParams(b.look) { worldBounds = new Bounds(eye + ahead * (b.parts[0].step == 2 ? 120f : 8f), Vector3.one * 2500f), shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, renderingLayerMask = Map.Outdoors, lightProbeUsage = LightProbeUsage.Off, matProps = lists };
                if (b.seenN > 0) Graphics.RenderMeshIndirect(r, b.mesh, ordersOn, b.seenN, b.seen); if (b.castN == 0) continue; r.shadowCastingMode = ShadowCastingMode.ShadowsOnly; Graphics.RenderMeshIndirect(r, b.mesh, ordersOn, b.castN, b.cast);
            }
        }

`
let p2=pick.replace('NativeArray<Matrix4x4> ready; [WriteOnly] public NativeArray<Matrix4x4> now;','NativeArray<Plant> ready; [WriteOnly] public NativeArray<Plant> now;').replace('m.m00 *= f; m.m10 *= f; m.m20 *= f; m.m01 *= f; m.m11 *= f; m.m21 *= f; m.m02 *= f; m.m12 *= f; m.m22 *= f;','m.size *= f;')
if(!p2.includes('m.size *= f;')||!p2.includes('<Plant> ready')) throw new Error('job')
fs.writeFileSync(W,head+mid+tail+p2)
// ---- editor
ed('Editor/Outside.cs',[
['var k = new Woods.Kind { name = name, until = until, shadow = shadow, meshes = new Mesh[models.Length], skins = new Material[models.Length * 2] };','var k = new Woods.Kind { name = name, until = until, shadow = shadow };'],
])
let o=fs.readFileSync('st2/Assets/MonsterSuit/Editor/Outside.cs','utf8').replace(/\r\n/g,'\n'); const i0=o.indexOf('                for (int i = 0; i < models.Length; i++) { var f = Asset(models[i])'), i1=o.indexOf('\n',i0); if(i0<0) throw new Error('kind loop')
o=o.slice(0,i0)+`                for (int i = 0; i < models.Length; i++) { var f = Asset(models[i]).GetComponentInChildren<MeshFilter>(); var mats = f.GetComponent<MeshRenderer>().sharedMaterials; k.tall = Mathf.Max(k.tall, f.transform.TransformVector(f.sharedMesh.bounds.size).Abs().y); for (int s = 0; s < f.sharedMesh.subMeshCount; s++) parts.Add((Wild(mats[Mathf.Min(s, mats.Length - 1)].name, keep), kinds.Count, i, f.sharedMesh, s, f.transform.localToWorldMatrix)); }`+o.slice(i1)
o=o.replace('var kinds = new List<Woods.Kind>(); string keep','var kinds = new List<Woods.Kind>(); var parts = new List<(Material look, int kind, int step, Mesh mesh, int sub, Matrix4x4 m)>(); string keep')
o=o.replace('w.kinds = kinds.ToArray();','w.kinds = kinds.ToArray(); w.bulks = parts.GroupBy(q => (q.look, q.step == 2 && kinds[q.kind].until.Length == 3)).Select(q => Melt(q.Key.look, q.OrderBy(p => p.step).ToList(), keep)).ToArray();')
o=o.replace('        static void Trees()\n',`        /// <summary>The material of a plant, a rock or a mushroom for the forest. What has no leaves gets one of its own with the shader of the leaves, because only that one can draw a whole forest at once.</summary>
        static Material Wild(string key, string keep)
        {
            var m = Mat(key); if (m.shader.name == "Monster Suit/Leaves") return m; string name = m.name + " wild"; foreach (var had in AssetDatabase.LoadAllAssetsAtPath(keep)) if (had is Material h && h.name == name) return h;
            var own = new Material(Shader.Find("Monster Suit/Leaves")) { name = name, enableInstancing = true }; foreach (string t in new[] { "_BaseMap", "_BumpMap" }) own.SetTexture(t, m.GetTexture(t)); own.SetTextureScale("_BaseMap", m.GetTextureScale("_BaseMap")); own.SetColor("_BaseColor", m.GetColor("_BaseColor")); own.SetColor("_SpecColor", Color.white); own.SetFloat("_Cutoff", m.GetFloat("_Cutoff")); own.SetFloat("_Cull", m.GetFloat("_Cull"));
            foreach (string word in new[] { "_NORMALMAP", "_ALPHATEST_ON" }) if (m.IsKeywordEnabled(word)) own.EnableKeyword(word); AssetDatabase.AddObjectToAsset(own, keep); return own;
        }
        /// <summary>All models that share a material become one mesh, and every point remembers which model it came from.</summary>
        static Woods.Bulk Melt(Material look, List<(Material look, int kind, int step, Mesh mesh, int sub, Matrix4x4 m)> parts, string keep)
        {
            var at = new List<Vector3>(); var up = new List<Vector3>(); var side = new List<Vector4>(); var pic = new List<Vector2>(); var which = new List<Vector2>(); var tris = new List<int>(); var list = new List<Woods.Part>();
            foreach (var p in parts)
            {
                var v = p.mesh.vertices; var n = p.mesh.normals; var t = p.mesh.tangents; var u = p.mesh.uv; var had = new Dictionary<int, int>(); int start = tris.Count;
                foreach (int i in p.mesh.GetTriangles(p.sub)) { if (!had.TryGetValue(i, out int k)) { had[i] = k = at.Count; at.Add(p.m.MultiplyPoint3x4(v[i])); up.Add(p.m.MultiplyVector(n[i]).normalized); var s = t.Length > 0 ? t[i] : new Vector4(1, 0, 0, 1); Vector3 d = p.m.MultiplyVector(s).normalized; side.Add(new Vector4(d.x, d.y, d.z, s.w)); pic.Add(u[i]); which.Add(new Vector2(p.kind * 3 + p.step, 0)); } tris.Add(k); }
                list.Add(new Woods.Part { kind = p.kind, step = p.step, start = start, count = tris.Count - start });
            }
            var mesh = new Mesh { name = look.name + (parts[0].step == 2 ? " far" : ""), indexFormat = at.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; mesh.SetVertices(at); mesh.SetNormals(up); mesh.SetTangents(side); mesh.SetUVs(0, pic); mesh.SetUVs(3, which); mesh.SetTriangles(tris, 0); mesh.RecalculateBounds(); AssetDatabase.AddObjectToAsset(mesh, keep); return new Woods.Bulk { look = look, mesh = mesh, parts = list.ToArray() };
        }

        static void Trees()
`)
o=o.replace('f.transform.TransformVector(f.sharedMesh.bounds.size).Abs().y','Mathf.Abs(f.transform.localToWorldMatrix.MultiplyVector(f.sharedMesh.bounds.size).y)')
fs.writeFileSync('st2/Assets/MonsterSuit/Editor/Outside.cs',o)
ed('Scripts/AutoTest.Cost.cs',[[' parts.Add(("shadow of trees from the finest", on => Woods.plain = !on));','']])
