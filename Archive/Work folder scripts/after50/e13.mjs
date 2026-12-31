import {ed} from './ed.mjs'
ed('Scripts/Map.cs',[['        public static Room[] rooms =>',`        /// <summary>Boxes that lie completely inside of the building, from corner to corner. Nobody sees through them, see <see cref="Behind"/>.</summary>
        public static (Vector3, Vector3)[] Blocks => plan != null ? System.Array.Empty<(Vector3, Vector3)>() : blocks;
        static (Vector3, Vector3) B(float x0, float z0, float x1, float z1, float h) => (new Vector3(x0, -0.5f, z0), new Vector3(x1, h, z1));
        static readonly (Vector3, Vector3)[] blocks =
        {
            B(-21.9f, -8.9f, 25.9f, 26.9f, 3.3f), B(-11.9f, -20.9f, 11.9f, 48.9f, 3.5f), B(-19.9f, -20.9f, 11.9f, 8.9f, 4.1f), B(-21.9f, -8.9f, 11.9f, 8.9f, 7.1f), B(-11.9f, -8.9f, 25.9f, 22.9f, 4.5f), B(12.1f, -16.9f, 25.9f, 28.9f, 4.9f), B(-11.9f, 29.1f, 11.9f, 48.9f, 7.9f), B(-11.9f, 29.1f, 21.9f, 48.9f, 5.9f),
            // The front wall above the yard.
            B(-21.9f, -21.2f, 13.2f, -20.8f, 10.2f),
        };
        public static Room[] rooms =>`]])
ed('Scripts/Sight.cs',[
['public static bool drawAll;','public static bool drawAll;\n        /// <summary>Nothing may be left out now.</summary>\n        public static bool All => off || drawAll;'],
['uint now, before = uint.MaxValue, lit','bool through; int[] airy; Vector3[] mid, half; bool[] masked; Vector3 asked = Vector3.one * 9999f; bool blocks; uint now, before = uint.MaxValue, lit'],
['            uint deck = 1u <<','            // Pieces that only stand under the sky can be hidden by the building.\n            masked = new bool[pieces.Length]; var sky = new List<int>(); for (int i = 0; i < pieces.Length; i++) if (faces[i] == 1u && pieces[i] != null) sky.Add(i); airy = sky.ToArray(); mid = new Vector3[airy.Length]; half = new Vector3[airy.Length]; for (int i = 0; i < airy.Length; i++) { var b = pieces[airy[i]].bounds; mid[i] = b.center; half[i] = b.extents; }\n            uint deck = 1u <<'],
['            now = 0; visits = 0;\n','            now = 0; visits = 0; through = false;\n'],
['Visit(from, new Vector4(-1, -1, 1, 1), 0, 0, from);\n            }','Visit(from, new Vector4(-1, -1, 1, 1), 0, 0, from, -1);\n            }\n            Behind.From(cam.transform.position, !All && !through && !Roof(cam.transform.position));'],
['bool show = (f & draw) != 0; if (show == ((f & before) != 0) && before != uint.MaxValue) continue; if (pieces[i] != null) pieces[i].forceRenderingOff = !show; }','bool show = (f & draw) != 0; if (show == ((f & before) != 0) && before != uint.MaxValue) continue; if (pieces[i] != null) pieces[i].forceRenderingOff = !show || masked[i]; }'],
['            turn = (turn + 1) % Slices;\n','            turn = (turn + 1) % Slices; bool jump = (eye - asked).sqrMagnitude > 9f || blocks != Behind.On; asked = eye; blocks = Behind.On; bool air = (draw & 1) != 0;\n            for (int k = jump ? 0 : turn % 4; k < airy.Length; k += jump ? 1 : 4) { bool hide = Behind.Hides(mid[k], half[k], 2f); int i = airy[k]; if (hide == masked[i]) continue; masked[i] = hide; if (pieces[i] != null) pieces[i].forceRenderingOff = hide || !air; }\n'],
['bool look = i % Slices == turn; if (!look && !changed) continue;','bool look = i % Slices == turn; if (!look && !changed && !jump) continue;'],
['bool hide = (t.where & draw) == 0; if (hide != t.hidden)','bool hide = (t.where & draw) == 0; if (!hide && t.where == 1u && Behind.On) { var b = t.r.bounds; hide = Behind.Hides(b.center, b.extents, 3.5f); } if (hide != t.hidden)'],
['void Visit(int room, Vector4 left, uint path, int depth, int start)','void Visit(int room, Vector4 left, uint path, int depth, int start, int via)'],
['int to = p.a == room ? p.b : p.a; if ((path','int to = p.a == room ? p.b : p.a; if (to == 0 && start == 0 && depth > 0 && i != via && Open(p)) through = true; if ((path'],
['Visit(to, left, path, depth + 1, start); continue; }','Visit(to, left, path, depth + 1, start, i); continue; }'],
['Visit(to, box, path, depth + 1, start); }','Visit(to, box, path, depth + 1, start, i); }'],
])
ed('Editor/Outside.Small.cs',[['if (most < 260f) { what.Add(r); until.Add(most); small++; }','what.Add(r); until.Add(most < 260f ? most : 9999f); if (most < 260f) small++;']])
ed('Scripts/AutoTest.Tour.cs',[
['spots.Add(new Vector3(-9, 1.6f, -44));','foreach (var (x, z) in new[] { (-9f, -44f), (-9f, -60f), (-9f, -105f), (1f, -41f), (-20f, -41f), (24f, -46f), (-44f, -46f), (-60f, -20f), (62f, -8f), (-9f, -34f) }) spots.Add(new Vector3(x, 1.6f, z));'],
['Color32[] Shoot() { RenderTexture.active','Color32[] Shoot() { var ask = new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = small }; if (UnityEngine.Rendering.RenderPipeline.SupportsRenderRequest(cam, ask)) UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam, ask); RenderTexture.active'],
['cam.targetTexture = small; var read','var read']])
