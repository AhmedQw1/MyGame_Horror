using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>Everything that makes the factory laugh at you: the voice, the show, the dancer, the toys, the machines, the things that fall over and the parade.</summary>
    public static partial class Works
    {
        static readonly Color[] crew = { new Color(1f, 0.93f, 0.8f), new Color(0.45f, 0.62f, 1f), new Color(0.5f, 1f, 0.55f), new Color(1f, 0.42f, 0.38f) };

        static void Fun() { Net<Intercom>(Art.Body("Intercom", root)); Stage_(); Dancer_(); Nonsense_(); Toys(); Machines_(); Piles(); Lost_(); Fans_(); }

        /// <summary>Paper in four colors.</summary>
        static ParticleSystem Confetti(string name, Transform parent, Vector3 at, int many, float fast, float angle, Quaternion turn)
        {
            var p = Puff(name, parent, at, Color.white, 1f, 0, 0.055f, 5f, false); p.transform.rotation = turn; var m = p.main; m.startSpeed = new ParticleSystem.MinMaxCurve(fast * 0.35f, fast); m.gravityModifier = 0.32f; m.maxParticles = many + 40; m.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.075f); m.startLifetime = new ParticleSystem.MinMaxCurve(3f, 6f); m.simulationSpace = ParticleSystemSimulationSpace.World;
            var mix = new Gradient { mode = GradientMode.Fixed }; mix.SetKeys(new[] { new GradientColorKey(new Color(0.8f, 0.12f, 0.1f), 0.25f), new GradientColorKey(new Color(0.95f, 0.72f, 0.2f), 0.5f), new GradientColorKey(new Color(0.2f, 0.45f, 0.75f), 0.75f), new GradientColorKey(new Color(0.93f, 0.89f, 0.8f), 1f) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) }); m.startColor = new ParticleSystem.MinMaxGradient(mix) { mode = ParticleSystemGradientMode.RandomColor };
            var e = p.emission; e.SetBursts(new[] { new ParticleSystem.Burst(0, (short)many) }); var s = p.shape; s.angle = angle; s.radius = 0.12f; var z = p.sizeOverLifetime; z.enabled = false; var o = p.colorOverLifetime; o.enabled = false; var l = p.limitVelocityOverLifetime; l.enabled = true; l.limit = 1.1f; l.dampen = 0.07f; var r = p.rotationOverLifetime; r.enabled = true; r.z = new ParticleSystem.MinMaxCurve(-4f, 4f); var n = p.noise; n.strength = 0.5f; var q = p.GetComponent<ParticleSystemRenderer>(); q.sharedMaterial = Paper(); return p;
        }
        static Material Paper() { string path = Root + "/Materials/Confetti.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Lit")); AssetDatabase.CreateAsset(m, path); } m.SetFloat("_Cull", 0); m.SetFloat("_Smoothness", 0.1f); EditorUtility.SetDirty(m); return m; }

        // ---------- the show ----------

        static void Stage_()
        {
            var t = Art.Body("Show", root); var s = Net<Show>(t); s.lamps = new Light[4]; s.rings = new Transform[4]; float[] from = { -4.5f, 4.5f, -1.6f, 1.6f };
            for (int i = 0; i < 4; i++)
            {
                int n = i; s.lamps[i] = Ray("Spot of player " + (i + 1), t, V(from[i], 7.1f, 38.6f), V(0, 1, 43.5f), crew[i], 95, 25, 16, false); var glow = Glass("Stage ring " + i, crew[i] * 0.8f, 1.5f);
                s.rings[i] = Part("Stage ring " + (i + 1), t, () => Ring("merry light", Vector3.up * 0.006f, 1.62f, 0.022f, Quaternion.Euler(90, 0, 0), 40)); foreach (var r in s.rings[i].GetComponentsInChildren<MeshRenderer>()) { r.sharedMaterial = glow; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
            }
            s.wash = new[] { Ray("Wash left", t, V(-9.5f, 6.6f, 39.6f), V(-2, 1.5f, 46.5f), Color.red, 34, 74, 17, false), Ray("Wash right", t, V(9.5f, 6.6f, 39.6f), V(2, 1.5f, 46.5f), Color.blue, 34, 74, 17, false) };
            s.voice = Spot("Show voice", V(0, 2.6f, 42.2f), 180, t); s.back = Spot("His place", V(0, 0.02f, 30.9f), 0, t); s.confetti = Confetti("Confetti over the stage", t, V(0, 6.6f, 43.6f), 260, 4f, 80, Quaternion.Euler(90, 0, 0)); s.curtain = UnityEngine.Object.FindAnyObjectByType<Curtain>(FindObjectsInactive.Include);
            // Folding chairs along the side aisles, for those who come straight from work.
            s.seats = Furnish.SideSeats().Select((p, i) => Spot("Side seat " + i, p + V(0, 0, 0.02f), p.x < 0 ? 12 : -12, t)).ToArray();
        }

        // ---------- the dancer and the nonsense ----------

        static NavMeshAgent Legs(Transform t, float r, float h, float turn = 300) { t.gameObject.AddComponent<NetworkTransform>(); var a = t.gameObject.AddComponent<NavMeshAgent>(); a.radius = r; a.height = h; a.acceleration = 12; a.angularSpeed = turn; a.stoppingDistance = 0.1f; a.enabled = false; a.avoidancePriority = 60; return a; }

        static void Dancer_()
        {
            var t = Art.Body("Dancer", root); t.position = V(4, 0, -43.4f); t.gameObject.layer = 2; t.gameObject.AddComponent<NetworkObject>(); Legs(t, 0.32f, 1.9f); var d = t.gameObject.AddComponent<Dancer>(); d.puppet = Person("SuitRabbit", t); d.dance = d.puppet.gameObject.AddComponent<Dance>(); d.pop = Confetti("Pop", t, t.position + Vector3.up, 90, 3.4f, 60, Quaternion.Euler(-90, 0, 0));
        }

        static readonly Vector3[] march = { V(50.6f, 0, 48.9f), V(46.4f, 0, 49.4f), V(42.8f, 0, 46.6f), V(42.6f, 0, 41.4f), V(43.6f, 0, 36.6f), V(44f, 0, 31.4f), V(43.9f, 0, 27.4f), V(41.4f, 0, 23.8f), V(38.4f, 0, 21.6f), V(37.2f, 0, 17.8f), V(37.6f, 0, 13f), V(36.4f, 0, 8.6f), V(32.4f, 0, 7f), V(29.6f, 0, 9.6f) };
        static void Nonsense_()
        {
            var t = Art.Body("Nonsense", root); var n = Net<Nonsense>(t);
            // Things that can come alive. Each of them has its own idea of walking.
            var stands = new (string model, float x, float z, float yaw, float y)[] { ("plastic_monobloc_chair_01", -10.7f, -4.6f, 80, 0), ("dressform", 10.7f, 16.4f, 220, 0), ("metal_stool_01", 10.9f, -11.2f, 30, 0), ("dressform", 14.6f, 40.2f, 120, 0), ("plastic_monobloc_chair_01", -13.1f, 17.6f, 250, 0), ("metal_stool_02", -4.6f, 27.7f, 10, 0), ("folding_wooden_stool", -9.6f, 20.9f, 70, 0) };
            n.things = stands.Select((s, i) => { var g = Art.Body("Alive " + i + " " + s.model, t); g.SetPositionAndRotation(Top(s.x, s.y, s.z), Yaw(s.yaw)); g.gameObject.layer = 2; g.gameObject.AddComponent<NetworkObject>(); Legs(g, 0.26f, 1f, 420); var k = g.gameObject.AddComponent<Stroller>(); k.body = Art.Body("Body", g); Prop(s.model, k.body, Vector3.zero); var box = g.gameObject.AddComponent<CapsuleCollider>(); box.radius = 0.24f; box.height = 0.9f; box.center = V(0, 0.45f, 0); return k; }).ToArray();
            // What rises from the floor when the floor lets go.
            var small = new[]
            {
                Part("Loose spool", t, () => { Lathe("wood", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.03f, 0.008f, 0.03f, 0.012f, 0.014f, 0.068f, 0.014f, 0.072f, 0.03f, 0.08f, 0.03f, 0.08f, 0), 12); Lathe("cloth red", Vector3.zero, Vector3.up, Line2(0.014f, 0.024f, 0.066f, 0.024f), 12, 0); }), Part("Loose ball", t, () => { Ball("felt blue", V(0, 0.06f, 0), V(0.12f, 0.12f, 0.12f), 12, 8); Ring("bone", V(0, 0.06f, 0), 0.058f, 0.004f, Quaternion.Euler(30, 0, 20), 16); }), Part("Loose eye", t, () => { Ball("bone", V(0, 0.045f, 0), V(0.09f, 0.09f, 0.09f), 12, 8); Ball("black", V(0, 0.045f, 0.035f), V(0.045f, 0.045f, 0.03f), 9, 6); }), Part("Loose glove", t, () => { Ball("bone", V(0, 0.03f, 0), V(0.13f, 0.06f, 0.15f), 10, 7); for (int i = 0; i < 4; i++) Tube("bone", new[] { V(-0.045f + i * 0.03f, 0.03f, 0.06f), V(-0.055f + i * 0.037f, 0.03f, 0.14f) }, 0.015f, 7, 0); }), Part("Loose cup", t, () => Lathe("bone", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.032f, 0.09f, 0.04f, 0.09f, 0.036f, 0.012f, 0.029f, 0.012f, 0), 14)), Part("Loose nose", t, () => Ball("hazard red", V(0, 0.05f, 0), V(0.1f, 0.1f, 0.1f), 12, 8))
            };
            n.loose = Enumerable.Range(0, 16).Select(i => { var g = Copy(small[i % small.Length], t, V(0, -30, 0), Quaternion.identity); g.name = "Loose " + i; return g; }).ToArray(); foreach (var g in small.Concat(n.loose)) g.gameObject.SetActive(false); n.hat = PartyHat("Birthday hat", t).gameObject; n.hat.SetActive(false);
            // The parade goes once through the float graveyard, from behind the covered float to behind the moon.
            var p = Art.Body("Parade", root); var q = Net<Parade>(p); n.parade = q; var way = new List<Vector3>(); for (int i = 0; i + 1 < march.Length; i++) { Vector3 a = march[Mathf.Max(0, i - 1)], b = march[i], c = march[i + 1], d = march[Mathf.Min(march.Length - 1, i + 2)]; int parts = Mathf.CeilToInt(Vector3.Distance(b, c) / 1.1f); for (int k = 0; k < parts; k++) { float u = k / (float)parts; way.Add(0.5f * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u * u * u)); } } way.Add(march[march.Length - 1]);
            q.path = way.Select((w, i) => { var at = Physics.Raycast(new Vector3(w.x, 2.2f, w.z), Vector3.down, out var hit, 5f, 1) ? hit.point : w; if (Physics.CheckCapsule(at + Vector3.up * 0.6f, at + Vector3.up * 1.6f, 0.34f, 1)) Debug.LogError("[MonsterSuit] the parade walks into something at " + at); return Spot("March " + i, at, 0, p); }).ToArray();
            q.band = Enumerable.Range(0, 7).Select(i => Person(kinds[(i * 2 + 1) % 3], p, 1f)).ToArray(); q.steps = q.band.Select(b => b.gameObject.AddComponent<Dance>()).ToArray(); for (int i = 0; i < 7; i++) q.band[i].transform.position = q.path[0].position + V(0, 0, i * 0.01f);
            // The first one carries the drum. Nobody beats it.
            var drum = Part("Parade drum", q.band[0].transform, () => { Lathe("cloth red", V(0, 1.02f, 0.18f), Vector3.forward, Line2(0, 0.3f, 0.34f, 0.3f), 24, 0); foreach (var z in new[] { 0f, 0.34f }) { Ring("brass", V(0, 1.02f, 0.18f + z), 0.305f, 0.014f, Quaternion.identity, 24); Lathe("bone", V(0, 1.02f, 0.18f + z), z > 0 ? Vector3.forward : Vector3.back, Line2(0, 0.3f, 0.004f, 0), 24, 0); } }); foreach (var r in drum.GetComponentsInChildren<Renderer>()) r.renderingLayerMask = Moving;
        }
        static Transform PartyHat(string name, Transform parent) => Part(name, parent, () => { Lathe("card yellow", Vector3.zero, Vector3.up, Line2(0, 0.088f, 0.22f, 0.004f), 18); for (int i = 1; i < 4; i++) Ring("cloth red", V(0, i * 0.052f, 0), 0.09f * (1 - i * 0.052f / 0.225f), 0.006f, Quaternion.Euler(90, 0, 0), 16); Ball("cloth red", V(0, 0.23f, 0), V(0.05f, 0.05f, 0.05f), 9, 6); });

        // ---------- toys and machines ----------

        static Item Toy(int kind, string extra = "") => Thing("Toy " + kind + extra, ItemKind.Toy, kind, Item.Toys[kind], false, b =>
        {
            Part("Toy " + kind, b, () =>
            {
                switch (kind)
                {
                    case 0: Lathe("felt pink", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.1f, 0.012f, 0.17f, 0.03f, 0.185f, 0.05f, 0.165f, 0.066f, 0.09f, 0.07f, 0), 22); Tube("felt pink", new[] { V(0, 0.03f, 0.16f), V(0, 0.03f, 0.27f) }, 0.03f, 9, 0); Beam("felt pink", V(0, 0.03f, 0.28f), V(0.1f, 0.018f, 0.05f)); break;
                    case 1: Ball("felt yellow", V(0, 0.07f, 0), V(0.17f, 0.14f, 0.23f), 16, 10); Ball("felt yellow", V(0, 0.18f, 0.06f), V(0.12f, 0.12f, 0.12f), 14, 9); Ball("paint red", V(0, 0.17f, 0.125f), V(0.07f, 0.024f, 0.07f), 10, 6); foreach (var s in new[] { -1, 1 }) Ball("black", V(s * 0.034f, 0.2f, 0.11f), V(0.018f, 0.022f, 0.014f), 7, 5); break;
                    case 2: Lathe("brass", V(0, 0.07f, 0), Vector3.forward, Line2(0.02f, 0.018f, 0.12f, 0.02f, 0.2f, 0.035f, 0.25f, 0.07f, 0.245f, 0.066f, 0.19f, 0.025f, 0.12f, 0.01f), 18); Ball("black", V(0, 0.07f, -0.04f), V(0.1f, 0.1f, 0.13f), 13, 9); break;
                    case 3: Ball("cloth red", V(0, 0.07f, 0.03f), V(0.17f, 0.12f, 0.34f), 14, 9, u => u.y < -0.55f); Ball("cloth red", V(0, 0.11f, -0.07f), V(0.15f, 0.16f, 0.15f), 12, 8, u => u.y > 0.6f); Beam("black", V(0, 0.018f, 0.02f), V(0.14f, 0.036f, 0.3f)); foreach (var z in new[] { 0.03f, 0.075f }) Tube("bone", new[] { V(-0.04f, 0.128f, z), V(0.04f, 0.128f, z) }, 0.006f, 5, 0, 0); break;
                    case 4: Lathe("steel", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.045f, 0.004f, 0.048f, 0.13f, 0.048f, 0.134f, 0.045f, 0.13f, 0.04f, 0.13f, 0), 20); Lathe("paper", Vector3.zero, Vector3.up, Line2(0.016f, 0.0487f, 0.118f, 0.0487f), 20, 0); break;
                    case 5: Lathe("glass", Vector3.zero, Vector3.up, Line2(0, 0, 0, 0.05f, 0.11f, 0.05f, 0.13f, 0.036f), 18, 0); Lathe("brass", V(0, 0.128f, 0), Vector3.up, Line2(0, 0.04f, 0.022f, 0.04f, 0.024f, 0), 18); Lathe("paper", Vector3.zero, Vector3.up, Line2(0.03f, 0.0508f, 0.085f, 0.0508f), 18, 0); break;
                    default: Ball("bone", V(0, 0.14f, -0.01f), V(0.17f, 0.17f, 0.24f), 16, 10); Ball("bone", V(0, 0.26f, 0.08f), V(0.09f, 0.11f, 0.09f), 12, 8); Ball("paint red", V(0, 0.325f, 0.075f), V(0.02f, 0.05f, 0.08f), 8, 6); Ball("paint yellow", V(0, 0.255f, 0.13f), V(0.03f, 0.025f, 0.05f), 8, 5); foreach (var s in new[] { -1, 1 }) { Ball("black", V(s * 0.034f, 0.275f, 0.11f), V(0.014f, 0.016f, 0.012f), 6, 5); Tube("paint yellow", new[] { V(s * 0.04f, 0.07f, 0), V(s * 0.04f, 0.008f, 0), V(s * 0.04f, 0.008f, 0.05f) }, 0.007f, 6, 0.01f); Ball("bone", V(s * 0.08f, 0.15f, -0.02f), V(0.03f, 0.09f, 0.16f), 9, 6); } Tube("brass", new[] { V(0.08f, 0.16f, 0.02f), V(0.13f, 0.16f, 0.02f) }, 0.008f, 7, 0); Beam("brass", V(0.14f, 0.16f, 0.02f), V(0.008f, 0.07f, 0.035f)); break;
                }
            }); if (kind == 4) Write(b, V(0, 0.067f, 0.0505f), 0, 0.034f, "MAYBE");
        }, V(0.24f, 0.2f, 0.24f), V(0.22f, -0.26f, 0.52f), V(0, 160, 0));

        static void Toys()
        {
            var t = Art.Body("Toybox", root); var b = Net<Toybox>(t); b.toys = new[] { Toy(0), Toy(0, " b"), Toy(0, " c"), Toy(0, " d"), Toy(1), Toy(1, " b"), Toy(1, " c"), Toy(2), Toy(3) };
            b.spots = Places("Toy places", (-6.2f, 0, 0.4f), (5.6f, 0, -4.2f), (10.2f, 0, 4.4f), (-13.4f, 0, -5.6f), (-17f, 0, 1f), (-2f, 0, 14.4f), (-6.9f, 0, 15f), (6.9f, 0, 12.6f), (19f, 0, 10f), (6f, 0, -13.6f), (-8f, 0, -17.2f), (0.2f, 0, 35.8f), (-7.4f, 0, 33.6f), (16.4f, 0, 43.6f), (14.4f, 0, 31.2f), (-2f, 0, 25f), (8.4f, 0, 26.4f), (15.2f, 0, 15.8f), (21.6f, 0, 21.2f), (-17.6f, 0, 15.2f), (7.8f, 0, 40f), (-6.6f, 1, 43.4f));
        }

        static void Machines_()
        {
            var v = Art.Body("Vending buttons", root); v.position = V(3.4f, 1.25f, 27.98f); var m = Net<Vending>(v); m.stock = new[] { Toy(3, " sold"), Toy(4), Toy(4, " b"), Toy(5), Toy(6) }; m.slot = Spot("Vending slot", V(3.3f, 0.1f, 27.55f), 180, v); m.lit = Dot("Vending light", v, V(0, 0.4f, -0.5f), new Color(1f, 0.85f, 0.62f), 1.6f, 3f);
            Write(v, V(0, 0.57f, 0.06f), 180, 0.11f, "THINGS"); Write(v, V(0, -0.72f, 0.06f), 180, 0.05f, "NO RETURNS. NO QUESTIONS.", "white");
            var c = Art.Body("Popcorn switch", root); c.position = V(-3.4f, 1.12f, 28.05f); var k = Net<Popcorn>(c); k.pops = Puff("Pops", c, V(-3.4f, 1.22f, 28.36f), new Color(1f, 0.96f, 0.84f), 1f, 26, 0.05f, 0.9f, true); { var pm = k.pops.main; pm.playOnAwake = false; pm.gravityModifier = 0.9f; pm.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 2.6f); pm.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.055f); var ps = k.pops.shape; ps.angle = 48; ps.radius = 0.05f; var pz = k.pops.sizeOverLifetime; pz.enabled = false; k.pops.GetComponent<ParticleSystemRenderer>().sharedMaterial = Paper(); }
            k.heap = Part("Popcorn heap", c, () => Heap("bone", Vector3.zero, 1.5f, 0.62f, 420, 0.06f, 11)); k.heap.position = V(-3.4f, 0.004f, 27.4f); k.heap.gameObject.SetActive(false);
            var under = Physics.RaycastAll(V(40.6f, 2.5f, 43.4f), Vector3.down, 5f, 1).Where(h => !h.collider.name.Contains("Cannon")).OrderBy(h => h.distance).ToArray(); var g = under.Length > 0 ? under[0].point : V(40.6f, 0, 43.4f); /* the ground, not the top of its own collision block */ var a = Art.Body("Confetti cannon", root); a.position = g + V(0, 0.955f, 0); a.rotation = Yaw(215); var w = Net<Cannon>(a); foreach (var own in UnityEngine.Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Include)) if (own.name.Contains("Cannon") && !own.isTrigger && !own.transform.IsChildOf(a)) own.transform.SetParent(a, true); /* its block belongs to it, so that the lever can be used */ Part("Cannon wagon", a, () => { Beam("paint blue", V(0, -0.42f, -0.1f), V(0.5f, 0.2f, 1.3f)); foreach (var s in new[] { -1, 1 }) { Lathe("paint red", V(s * 0.32f, -0.55f, 0.1f), Vector3.right * s, Line2(0, 0.4f, 0.09f, 0.4f, 0.09f, 0.32f, 0.03f, 0.3f, 0.03f, 0.09f, 0.12f, 0.08f, 0.13f, 0), 24); Beam("paint blue", V(s * 0.2f, -0.18f, 0.05f), V(0.06f, 0.42f, 0.4f)); } Tube("iron", new[] { V(0.2f, -0.3f, -0.6f), V(0.3f, 0.05f, -0.72f) }, 0.018f, 8, 0); Ball("paint red", V(0.31f, 0.09f, -0.73f), V(0.08f, 0.08f, 0.08f), 10, 7); });
            w.barrel = Part("Cannon barrel", a, () => { Lathe("paint yellow", V(0, 0, -0.45f), Vector3.forward, Line2(-0.12f, 0, -0.1f, 0.12f, 0, 0.22f, 0.3f, 0.21f, 1.1f, 0.17f, 1.16f, 0.21f, 1.24f, 0.21f, 1.24f, 0.13f, 0.9f, 0.12f), 26); foreach (var z in new[] { 0.05f, 0.45f }) Ring("cloth red", V(0, 0, z - 0.45f + 0.1f), 0.215f, 0.016f, Quaternion.identity, 26); }); w.barrel.localRotation = Quaternion.Euler(-42, 0, 0); w.blast = Confetti("Blast", a, w.barrel.TransformPoint(V(0, 0, 0.85f)), 420, 13f, 16, w.barrel.rotation);
        }

        // ---------- belts, piles, and the last picture ----------

        static void Belts()
        {
            var t = Art.Body("Belts", root); var friend = Part("Head of a friend", t, () => { Ball("merry light", V(0, 0.15f, 0), V(0.21f, 0.28f, 0.24f), 18, 12); foreach (var s in new[] { -1, 1 }) { Ball("bone", V(s * 0.045f, 0.18f, 0.1f), V(0.045f, 0.05f, 0.03f), 9, 6); Ball("black", V(s * 0.045f, 0.18f, 0.114f), V(0.018f, 0.02f, 0.012f), 7, 5); } Ball("merry light", V(0, 0.145f, 0.12f), V(0.035f, 0.05f, 0.04f), 8, 6); Tube("black", new[] { V(-0.04f, 0.085f, 0.1f), V(0, 0.095f, 0.112f), V(0.04f, 0.085f, 0.1f) }, 0.005f, 5, 0.01f, 0); Ball("felt blue", V(0, 0.2f, -0.01f), V(0.25f, 0.22f, 0.27f), 18, 12, u => u.y < 0.05f); Beam("felt blue", V(0, 0.215f, 0.16f), V(0.17f, 0.014f, 0.12f)); });
            Conveyor Belt(string name, Vector3 a, Vector3 b, int many, float yaw, float pace) { var g = Art.Body(name, t); var c = g.gameObject.AddComponent<Conveyor>(); c.a = a; c.b = b; c.pace = pace; c.heads = Enumerable.Range(0, many).Select(i => { var h = Art.Body("On the belt " + i, g); h.SetPositionAndRotation(Vector3.Lerp(a, b, (i + 0.5f) / many), Yaw(yaw)); if (i == many / 2) { var f = Copy(friend, h, Vector3.zero, Quaternion.identity); f.localScale = Vector3.one * 1.25f; } else if (i % 3 == 1) One(Part(name + " giant " + i, h, () => Outside.Rest(i * 3 + many, Vector3.zero, Quaternion.identity, 0.52f, 14))); else Prop(kinds[i % 3] + "_Head", h, Vector3.zero); return h; }).ToArray(); return c; }
            Belt("Belt of heads", V(24.9f, 0.805f, 19.75f), V(24.9f, 0.805f, 27.55f), 7, 270, 0.32f); Belt("Belt behind the window", V(13.5f, 1.325f, 13.72f), V(21.1f, 1.325f, 13.72f), 6, 180, 0.42f).wide = 0; friend.gameObject.SetActive(false);
        }

        static void Piles()
        {
            var t = Art.Body("Piles", root); int n = 0;
            void Boxes(float x, float z, float yaw) { var g = Art.Body("Boxes " + n++, t); g.SetPositionAndRotation(Top(x, 0, z), Yaw(yaw)); var p = Net<Tumble>(g); var list = new List<Transform>(); foreach (var (a, b, c, turn) in new[] { (-0.3f, 0f, 0f, 4f), (0.3f, 0f, 0.03f, -7f), (-0.02f, 0.345f, 0.02f, 12f), (0.03f, 0.69f, 0f, -16f), (-0.01f, 1.035f, 0.02f, 30f) }) { var q = Art.Body("Box", g); q.localPosition = V(a, b, c); q.localRotation = Yaw(turn); Prop("cardboard_box_01", q, Vector3.zero); list.Add(q); } p.parts = list.ToArray(); p.way = g.forward; p.wide = 0.95f; var k = g.gameObject.AddComponent<BoxCollider>(); k.center = V(0, 0.6f, 0); k.size = V(1.0f, 1.2f, 0.44f); p.block = new Collider[] { k }; }
            void Barrels(float x, float z, float yaw, float far) { var g = Art.Body("Barrels " + n++, t); g.SetPositionAndRotation(Top(x, 0, z), Yaw(yaw)); var p = Net<Tumble>(g); p.rolls = true; p.way = g.forward; p.far = far; p.wide = 1.0f; var list = new List<Transform>(); foreach (var (y, w) in new[] { (0.3f, 0.32f), (0.3f, -0.32f), (0.82f, 0f) }) { var q = Art.Body("Barrel", g); q.localPosition = V(0, y, w); q.localRotation = Quaternion.Euler(0, 0, 90); Prop(w == 0 ? "Barrel_02" : "Barrel_01", q, V(0, -0.44f, 0)); list.Add(q); } p.parts = list.ToArray(); foreach (var s in new[] { -0.3f, 0.3f }) Beam("wood", g.TransformPoint(V(s, 0.05f, 0.62f)), V(0.09f, 0.1f, 0.16f), g.rotation); var k = g.gameObject.AddComponent<BoxCollider>(); k.center = V(0, 0.55f, 0); k.size = V(0.9f, 1.1f, 1.2f); p.block = new Collider[] { k }; }
            Boxes(-13.6f, -19.6f, 0); Boxes(-6.7f, 22.3f, 180); Boxes(19.6f, 44.6f, 90); Boxes(9.4f, -19.9f, 0); Barrels(-16.4f, -18.9f, 0, 5.2f); Barrels(28.6f, 20.4f, 90, 6.4f);
        }

        /// <summary>Red straps on the overhead rail, next to the way of the suits. One in every part of the ring.</summary>
        static void Straps()
        {
            var all = Art.Body("Rail straps", root); int n = 0; foreach (var near in new[] { V(-7, 0, 4.4f), V(19, 0, 4.6f), V(7, 0, 14.4f), V(3f, 0, 39.5f), V(-7, 0, 15.6f) })
            {
                var p = Map.Rail(Map.RailNear(near), out var dir); var side = Vector3.Cross(Vector3.up, dir); float yaw = Quaternion.LookRotation(dir).eulerAngles.y; var t = Art.Body("Strap " + n++, all); t.SetPositionAndRotation(V(p.x, 0, p.z) + side * 0.46f, Yaw(yaw)); var s = Net<Strap>(t); s.hook = true; s.inside = Spot("Inside", p + Vector3.down * Strap.Below, yaw, t); s.outside = Spot("Outside", V(p.x, 0.05f, p.z) + side * 0.2f, yaw, t);
                Part("Strap arm", t, () => { Beam("iron", V(-0.22f, Map.RailHeight + 0.02f, 0), V(0.5f, 0.04f, 0.05f)); Tube("iron", new[] { V(0, Map.RailHeight, 0), V(0, Map.RailHeight - 0.16f, 0) }, 0.014f, 7, 0); });
                s.grip = Part("Strap grip", t, () => { Beam("cloth red", V(0, Map.RailHeight - 0.5f, 0), V(0.05f, 0.72f, 0.014f)); Beam("brass", V(0, Map.RailHeight - 0.2f, 0), V(0.075f, 0.05f, 0.03f)); Ring("cloth red", V(0, Map.RailHeight - 0.99f, 0), 0.13f, 0.021f, Quaternion.identity, 18); }).gameObject;
            }
        }

        /// <summary>The five who want an autograph while the big door rises. Their places are searched here, so nobody stands in a crate.</summary>
        static void Fans_()
        {
            var t = Art.Body("Fans", root); var q = t.gameObject.AddComponent<Fans>(); q.exit = (ExitOrder)director.last; q.from = Spot("Fans come from", V(-5, 0, -7.2f), 180, t); bool Free(Vector3 p) => !Physics.CheckCapsule(p + Vector3.up * 0.5f, p + Vector3.up * 1.6f, 0.3f, 1, QueryTriggerInteraction.Ignore); bool Way(Vector3 a, Vector3 b) { var d = b - a; return !Physics.CapsuleCast(a + Vector3.up * 0.5f, a + Vector3.up * 1.6f, 0.27f, d.normalized, d.magnitude, 1, QueryTriggerInteraction.Ignore); }
            var found = new List<Vector3>(); var middle = V(-8.6f, 0, -15.2f); var all = new List<Vector3>(); for (float x = -15; x < -1; x += 0.4f) for (float z = -18; z < -10.5f; z += 0.4f) all.Add(V(x, 0, z)); foreach (var p in all.OrderBy(p => Mathf.Abs(Vector3.Distance(p, middle) - 2.6f))) { if (found.Count == 5) break; if (p.x > -11f && p.x < -5.6f && p.z < -17f || found.Any(o => Vector3.Distance(o, p) < 1.5f) || !Free(p) || !Way(q.from.position, p)) continue; found.Add(p); }
            if (found.Count < 5) Debug.LogError("[MonsterSuit] only " + found.Count + " places for the fans"); q.spots = found.Select((p, i) => Spot("Fan stands " + i, p, 0, t)).ToArray(); q.fans = found.Select((p, i) => { var f = Person(kinds[(i + 1) % 3], t, 0.96f); f.transform.position = q.from.position; f.idle = "idle-subtle"; return f; }).ToArray();
            q.books = found.Select((p, i) => Part("Autograph book " + i, q.fans[i].transform, () => { Beam("cloth red", V(0, 0, 0), V(0.17f, 0.23f, 0.014f)); Beam("paper", V(0, 0.004f, -0.009f), V(0.15f, 0.2f, 0.008f)); Beam("brass", V(0.11f, 0.02f, -0.01f), V(0.012f, 0.15f, 0.012f), Quaternion.Euler(0, 0, 14)); }).gameObject).ToArray(); foreach (var b in q.books) foreach (var r in b.GetComponentsInChildren<Renderer>()) r.renderingLayerMask = Moving; foreach (var f in q.fans) f.gameObject.SetActive(false);
        }

        static void Lost_()
        {
            var t = Art.Body("Lost crew", root); var l = t.gameObject.AddComponent<LostCrew>(); l.eye = Art.Body("Eye", t); l.eye.position = V(0.3f, 2.15f, 41.3f); l.eye.rotation = Quaternion.LookRotation(V(0, 0.95f, 37.4f) - l.eye.position); l.bodies = new[] { -1.45f, 1.45f, 2.31f, -2.31f }.Select((x, i) => { var p = Person(kinds[i % 3], t); p.transform.SetPositionAndRotation(V(x, 0, 37.78f), Quaternion.identity); return p; }).ToArray(); foreach (var b in l.bodies) b.gameObject.SetActive(false); l.follow = Ray("Light on the lost crew", t, V(1.6f, 5.6f, 43.2f), V(0, 0.9f, 37.7f), Styles.Lamp, 120, 34, 16, true); l.follow.enabled = false;
            var van = UnityEngine.Object.FindAnyObjectByType<Van>(FindObjectsInactive.Include); if (van == null) return; var g = Art.Body("Passenger", van.shell); var q = g.gameObject.AddComponent<Passenger>(); q.body = Person("SuitGoat", g, 0.92f); q.body.transform.localPosition = van.shell.InverseTransformPoint(van.seats[3].position) + V(0.02f, -0.5f, -0.02f); q.body.gameObject.SetActive(false);
        }

        /// <summary>What golden buttons buy: it sits on the head that the others see.</summary>
        static GameObject[] Wears(Transform person)
        {
            var head = person.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head); var p = head.position; Transform Put_(Transform t, Vector3 at, Vector3 turn) { t.SetPositionAndRotation(p + at, Quaternion.Euler(turn)); foreach (var r in t.GetComponentsInChildren<Renderer>()) r.renderingLayerMask = Moving; t.gameObject.SetActive(false); return t; }
            // The mask, the goggles and the cap decide where a thing sits, so they are measured.
            var skin = new List<Vector3>(); foreach (var r in person.GetComponentsInChildren<SkinnedMeshRenderer>()) { var m = new Mesh(); r.BakeMesh(m, true); foreach (var v in m.vertices) skin.Add(r.transform.TransformPoint(v) - p); UnityEngine.Object.DestroyImmediate(m); } foreach (var r in person.GetComponentsInChildren<MeshFilter>()) foreach (var v in r.sharedMesh.vertices) skin.Add(r.transform.TransformPoint(v) - p);
            float Top_() => skin.Where(v => v.x * v.x + (v.z - 0.02f) * (v.z - 0.02f) < 0.0036f && v.y < 0.5f).Select(v => v.y).DefaultIfEmpty(0.22f).Max(); float Front(float a, float b, float wide) => skin.Where(v => v.y > a && v.y < b && Mathf.Abs(v.x) < wide && v.z < 0.5f).Select(v => v.z).DefaultIfEmpty(0.12f).Max(); float top = Top_(), nose = Front(0.02f, 0.09f, 0.05f), eyes = Front(0.1f, 0.15f, 0.08f); Debug.Log("[MonsterSuit] head: top " + top + " nose " + nose + " eyes " + eyes + " from " + skin.Count);
            return new[]
            {
                Put_(PartyHat("Wear hat", head), V(0, top - 0.03f, 0.015f), V(-8, 0, 9)), Put_(Part("Wear nose", head, () => Ball("hazard red", Vector3.zero, V(0.078f, 0.078f, 0.078f), 15, 10)), V(0, 0.06f, nose + 0.012f), Vector3.zero),
                Put_(Part("Wear glasses", head, () => { foreach (var s in new[] { -1, 1 }) { Ring("brass", V(s * 0.046f, 0, 0), 0.038f, 0.006f, Quaternion.identity, 20); Lathe("black", V(s * 0.046f, 0, -0.002f), Vector3.forward, Line2(0, 0.036f, 0.002f, 0), 18, 0); Tube("brass", new[] { V(s * 0.084f, 0, 0), V(s * 0.092f, 0, -0.12f) }, 0.003f, 6, 0); } Tube("brass", new[] { V(-0.009f, 0.006f, 0), V(0.009f, 0.006f, 0) }, 0.004f, 6, 0); }), V(0, 0.125f, eyes + 0.006f), Vector3.zero),
                Put_(Part("Wear crown", head, () => { Lathe("brass", Vector3.zero, Vector3.up, Line2(0, 0.098f, 0.055f, 0.102f, 0.055f, 0.097f, 0, 0.093f), 24); for (int i = 0; i < 7; i++) { var q = Yaw(i * 360f / 7); Tube("brass", new[] { q * V(0, 0.05f, 0.1f), q * V(0, 0.1f, 0.106f) }, 0.009f, 7, 0); Ball(i % 2 == 0 ? "dye red" : "dye blue", q * V(0, 0.115f, 0.107f), V(0.026f, 0.026f, 0.026f), 9, 6); } }), V(0, 0.2f, 0.015f), V(-6, 0, -6))
            }.Select(t => t.gameObject).ToArray();
        }
    }
}
