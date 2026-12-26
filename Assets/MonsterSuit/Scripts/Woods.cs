using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MonsterSuit
{
    /// <summary>
    /// The forest along the road: thousands of trees and plants without a single object. It looks up what stands near you, picks the simple version for
    /// everything farther away, and draws each kind in one go.
    /// </summary>
    public class Woods : MonoBehaviour
    {
        [Serializable] public class Kind { public string name; public Mesh[] meshes; public float[] until; public Material[] skins; public bool shadow; [NonSerialized] public List<Matrix4x4>[] now; [NonSerialized] public Material[][] use; }
        public Kind[] kinds;
        /// <summary>One plant each: place, turn, size and kind, sorted along the road. Starts says where each piece of ten meters begins.</summary>
        public Vector4[] places; public float[] sizes; public byte[] kind; public int[] starts; public float from;
        /// <summary>The trunks a car can hit. Y is how thick they are.</summary>
        public Vector3[] trunks;
        public const float Piece = 10f;
        /// <summary>How far the plants on the ground are drawn. The graphics settings can shorten it.</summary>
        [NonSerialized] public float reach = 1f;
        Bounds all = new Bounds(new Vector3(0, 0, -500), Vector3.one * 2500f); readonly Plane[] sides = new Plane[6]; Matrix4x4[] buffer = new Matrix4x4[1023]; float along = float.NaN;

        void OnEnable()
        {
            foreach (var k in kinds)
            {
                k.now = new List<Matrix4x4>[k.meshes.Length]; k.use = new Material[k.meshes.Length][];
                for (int i = 0; i < k.meshes.Length; i++) { k.now[i] = new List<Matrix4x4>(256); k.use[i] = new Material[k.meshes[i].subMeshCount]; for (int s = 0; s < k.use[i].Length; s++) k.use[i][s] = k.skins[i * 2 + Mathf.Min(s, 1)] != null ? k.skins[i * 2 + Mathf.Min(s, 1)] : k.skins[i * 2]; }
            }
            along = float.NaN;
            // Plants are drawn without an object of their own, so the loader of pictures never learns that someone looks at them and keeps the coarse ones. Ask for the sharp ones by name.
            foreach (var k in kinds) foreach (var m in k.skins) if (m != null) foreach (int id in m.GetTexturePropertyNameIDs()) if (m.GetTexture(id) is Texture2D t && t.streamingMipmaps) t.requestedMipmapLevel = 0;
        }

        void LateUpdate() { if (!SystemInfo.supportsInstancing) return; /* a copy without a graphics card draws nothing */ var cam = Camera.main; if (cam != null) Draw(cam); }

        public void Draw(Camera cam)
        {
            if (kinds == null || starts == null || starts.Length < 2) return; if (kinds[0].now == null) OnEnable(); var eye = cam.transform.position; along = Road.Near(eye); GeometryUtility.CalculateFrustumPlanes(cam, sides); foreach (var k in kinds) foreach (var l in k.now) l.Clear();
            float far = Mathf.Min(cam.farClipPlane, 175f); int a = Mathf.Clamp((int)((along - far - from) / Piece), 0, starts.Length - 1), b = Mathf.Clamp((int)((along + far - from) / Piece) + 1, 0, starts.Length - 1);
            for (int i = starts[a]; i < starts[b]; i++)
            {
                var p = places[i]; var k = kinds[kind[i]]; float x = p.x - eye.x, z = p.z - eye.z, d = Mathf.Sqrt(x * x + z * z); float lim = k.shadow ? 1f : reach; int lod = 0; while (lod < k.until.Length && d > k.until[lod] * lim) lod++; if (lod >= k.meshes.Length || d > far) continue;
                float size = sizes[i], tall = k.meshes[lod].bounds.size.y * size; if (d > 20f && !Seen(new Vector3(p.x, p.y + tall * 0.5f, p.z), tall * 0.55f + 1f)) continue;
                k.now[lod].Add(Matrix4x4.TRS(new Vector3(p.x, p.y, p.z), Quaternion.Euler(0, p.w, 0), Vector3.one * size));
            }
            foreach (var k in kinds) for (int l = 0; l < k.now.Length; l++)
            {
                var list = k.now[l]; for (int from_ = 0; from_ < list.Count; from_ += 1023)
                {
                    int n = Mathf.Min(1023, list.Count - from_); list.CopyTo(from_, buffer, 0, n);
                    for (int s = 0; s < k.use[l].Length; s++) { var r = new RenderParams(k.use[l][s]) { worldBounds = all, shadowCastingMode = k.shadow && l < 2 ? ShadowCastingMode.On : ShadowCastingMode.Off, receiveShadows = true, renderingLayerMask = Map.Outdoors, lightProbeUsage = LightProbeUsage.Off, camera = null }; Graphics.RenderMeshInstanced(r, k.meshes[l], s, buffer, n); }
                }
            }
        }
        bool Seen(Vector3 c, float r) { for (int i = 0; i < 4; i++) if (sides[i].GetDistanceToPoint(c) < -r) return false; return true; }
    }
}
