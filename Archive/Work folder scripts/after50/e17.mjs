import {ed} from './ed.mjs'; import fs from 'fs'
// leaves get their own shader
ed('Editor/Art.cs',[
 ['m = Saved(key, "Universal Render Pipeline/Lit");','bool leaf = Leafy(key), bark = key.EndsWith("Bark"); m = Saved(key, leaf ? "Monster Suit/Leaves" : "Universal Render Pipeline/Lit");'],
 ['Key(m, "_NORMALMAP", normal != null);','Key(m, "_NORMALMAP", normal != null && (!leaf || bark));'],
 ['        /// <summary>The tint that makes a photographed surface look like the wanted color from a few meters away.</summary>','        /// <summary>What grows. It is drawn with a shader of its own that is cheaper and knows the wind.</summary>\n        static bool Leafy(string key) => key.StartsWith("Fir") || key.StartsWith("Wood") || key.StartsWith("shrub_") || key.StartsWith("fern_") || key.StartsWith("grass_") || key == "Bush" || key == "Bramble";\n\n        /// <summary>The tint that makes a photographed surface look like the wanted color from a few meters away.</summary>'],
])
ed('Editor/Strip.cs',[['if (shader.name != "Universal Render Pipeline/Lit") {','if (shader.name == "Monster Suit/Leaves") { } else if (shader.name != "Universal Render Pipeline/Lit") {']])
ed('Scripts/OpenAir.cs',[
 ['if (!on) { RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black; return; }','if (!on) { RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black; Leaves(Color.black, Color.black, Color.black); return; }'],
 ['RenderSettings.ambientGroundColor = below * k; }','RenderSettings.ambientGroundColor = below * k; Leaves(above * k, RenderSettings.ambientEquatorColor, below * k); }\n        static readonly int Above = Shader.PropertyToID("_AirAbove"), Beside = Shader.PropertyToID("_AirBeside"), Below = Shader.PropertyToID("_AirBelow");\n        /// <summary>The same light for everything that grows. Its shader does not ask the engine, that would cost more than the leaves themselves.</summary>\n        static void Leaves(Color a, Color b, Color c) { Shader.SetGlobalVector(Above, a.linear); Shader.SetGlobalVector(Beside, b.linear); Shader.SetGlobalVector(Below, c.linear); }'],
])
// it does not rain in the tunnel, under the roof of the station and in the bus shelter
ed('Scripts/Road.cs',[['        /// <summary>How far beside the middle a point is.</summary>',`        /// <summary>How much of a roof is over a point outside: 1 in the tunnel, under the canopy of Merry Gas and in the shelter of the bus, 0 under the open sky.</summary>
        public static float Shelter(Vector3 p)
        {
            float bus = Mathf.Max(Mathf.Abs(p.x + 16.75f) - 0.95f, Mathf.Abs(p.z + 46.2f) - 2.3f); if (p.y < 2.6f && bus < 0) return Mathf.Clamp01(-bus * 3f); if (p.z > -60f) return 0f; float s = Near(p), side = Side(p, s), deep = TunnelDeep - Mathf.Abs(s - Tunnel); if (deep > -1f && Mathf.Abs(side) < 5.5f) return Mathf.Clamp01((deep + 0.3f) * 0.6f);
            float roof = Mathf.Min(2.6f - Mathf.Abs(side - 9.4f), 4.8f - Mathf.Abs(s - 246f)); return roof > 0 && p.y - At(s, out _).y < 3.8f ? Mathf.Clamp01(roof * 1.6f) : 0f;
        }

        /// <summary>How far beside the middle a point is.</summary>`]])
ed('Scripts/Weather.cs',[
 ['float want = on && !under ? Mathf.InverseLerp(Fence + 1f, Fence - 5f, p.z) : 0f; much = Mathf.MoveTowards(much, want, Time.deltaTime * 0.7f);','float dry = on ? Road.Shelter(p) : 0f, want = on && !under ? Mathf.InverseLerp(Fence + 1f, Fence - 5f, p.z) * (1f - dry) : 0f; much = Mathf.MoveTowards(much, want, Time.deltaTime * (dry > 0 || rushed > 0 ? 5f : 0.7f)); rushed = dry > 0 ? 0.6f : rushed - Time.deltaTime; /* a roof stops the rain at once */'],
 ['float much, train, hush;','float much, train, hush, rushed;'],
])
