using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

namespace MonsterSuit
{
    /// <summary>
    /// Plays the game by itself when it is started with a test word. Does nothing in a normal game.
    /// It only uses the same keys and rules as a person, so what works here works for people.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public partial class AutoTest : MonoBehaviour
    {
        public static string Arg(string name) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        /// <summary>No screen and no graphics card, so there is no reason to look for places for things nobody sees.</summary>
        public static bool Silent => SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
        public static bool Runs => Arg("-msauto") != null || Arg("-msmenu") != null || Arg("-msspeed") != null || Arg("-mspink") != null || Arg("-msdo") != null || Arg("-msviews") != null || Arg("-msfun") != null || Arg("-mssight") != null || Arg("-mswalk") != null || Arg("-msscout") != null || Arg("-msear") != null;
        public static ushort Port => ushort.TryParse(Arg("-msport"), out var p) ? p : (ushort)0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void First() { if (!Runs) return; Options.Untouched = true; Options.Preset(Options.Now, int.Parse(Arg("-mspreset") ?? "1")); Options.Now.vsync = false; Options.Now.taught = Arg("-msmenu") == null; if (Arg("-msplan") != null) GameDirector.ForcePlan = Array.ConvertAll(Arg("-msplan").Split(','), int.Parse); if (Arg("-mstext") is { } big) Options.Now.textSize = float.Parse(big, CultureInfo.InvariantCulture); if (Arg("-mshints") == "0") Options.Now.help = false; if (Arg("-mspad") != null) { Keys.Always = true; } var o = Options.Now; o.name = Arg("-msname") ?? ""; o.color = int.Parse(Arg("-mscolor") ?? "0"); o.voice = 0; /* a test never opens a real microphone */ o.roomLevel = int.Parse(Arg("-mslevel") ?? "1"); o.roomMap = Arg("-msmap") ?? o.roomMap; Arrival.Skip = Arg("-msarrive") == null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Second() { if (!Runs || Session.Instance != null && Session.Instance.GetComponent<AutoTest>() != null) return; Session.Ensure(); Session.Instance.gameObject.AddComponent<AutoTest>(); }

        string dir; int shot; PlayerAvatar me; GameDirector g; NavMeshPath path; readonly List<Vector3> places = new List<Vector3>(); string doing = "", said = ""; float saidAt, stuck, sideUntil, flipAt, start, fpsTime, stateAt; int frames, worst; Vector3 lastAt; Fate was; Phase phase; Mood mood; WorkOrder lastOrder; float side = 1;
        Hush Him => g != null ? g.hush as Hush : null; ExitOrder Way => g != null ? g.last as ExitOrder : null;
        static string N(float f) => f.ToString("0.0", CultureInfo.InvariantCulture);
        void Log(string s) => Debug.Log("[Test] " + N(Time.time - start) + " " + s);
        void Picture(string name)
        {
            if (dir == null) return; if (!Application.isBatchMode) { ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png")); return; }
            if (Arg("-mspics") != null) Drawn.Shoot(Path.Combine(dir, name + ".jpg"), Arg("-msres") ?? "1280x720"); // a hidden game has no screen to copy
        }

        IEnumerator Start()
        {
            start = Time.time; path = new NavMeshPath(); if (Arg("-msauto") != null) StartCoroutine(StepDiary()); Application.wantsToQuit += () => { Log("the game is closing"); return true; }; dir = Arg("-msscout") ?? Arg("-msshots") ?? Arg("-mssight") ?? Arg("-mswalk") ?? Arg("-mspink") ?? Arg("-msmenu") ?? Arg("-msspeed"); if (dir != null) Directory.CreateDirectory(dir); if (Arg("-msdraw") != null) Drawn.Always(Arg("-msres") ?? "1920x1080"); Log("test on " + SystemInfo.graphicsDeviceName + ", " + Screen.width + "x" + Screen.height); StartCoroutine(Hitches()); if (Arg("-msear") != null) { yield return Listen(); Application.Quit(0); yield break; } yield return new WaitForSecondsRealtime(1.5f);
            if (Arg("-msscout") != null) yield return Guard(Scouting()); else if (Arg("-mspink") != null) yield return Pink(); else if (Arg("-msviews") != null) yield return Views(); else if (Arg("-msfun") != null) yield return Funny(); else if (Arg("-mssight") != null) yield return SightTest(); else if (Arg("-mswalk") != null) yield return Tour(); else if (Arg("-msmenu") != null) yield return Menus(); else if (Arg("-msspeed") != null) yield return Speed(); else if (Arg("-msdo") != null) yield return Do(Arg("-msdo")); else yield return Play(); Log("end"); yield return new WaitForSecondsRealtime(1f); Application.Quit(0);
        }

        /// <summary>Writes down every long frame. The line above it in the log tells what had just begun.</summary>
        IEnumerator Hitches() { int gc = 0; while (true) { yield return null; float ms = Time.unscaledDeltaTime * 1000f; int now = GC.CollectionCount(0); if (ms > 90f && me != null) Log("HITCH " + Mathf.RoundToInt(ms) + " ms in " + (Map.At(me.transform.position + Vector3.up)?.name ?? "?") + (now != gc ? ", memory was tidied" : "") + (g != null && g.hush != null && !g.hush.Away ? ", he is there" : "") + (Show.Busy ? ", show" : "")); gc = now; } }

        IEnumerator In(float seconds) { float t = 0; while ((PlayerAvatar.Local == null || Session.Busy) && (t += Time.unscaledDeltaTime) < seconds) yield return null; me = PlayerAvatar.Local; g = GameDirector.Instance; if (me == null) { Log("FAIL no player: " + Session.Message); Application.Quit(1); yield break; } Log("in the map after " + N(t)); }

        // ---------- pictures of every screen ----------

        /// <summary>Mr. Hush in the main menu, at every place where he can stand: do his legs and his apron keep apart?</summary>
        IEnumerator MenuHush()
        {
            var show = FindAnyObjectByType<MenuShow>(); if (show == null) { Log("APRON menu: nobody there"); yield break; } var h = show.hush; Apron.Always = true; h.Body.cullingMode = AnimatorCullingMode.AlwaysAnimate; var check = new ApronCheck(h.transform); int hits = 0, sunk = 0, seen = 0; float high = 0, deep = 0;
            var eye = new GameObject("Eye").AddComponent<Camera>(); eye.fieldOfView = 34; eye.enabled = false; var rt = new RenderTexture(800, 800, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); eye.targetTexture = rt; var tex = new Texture2D(800, 800, TextureFormat.RGB24, false);
            for (int i = 0; i < 480; i++)
            {
                yield return null; if (!h.gameObject.activeInHierarchy || i < 30) continue; if (i % 4 == 0) { var (n, far, _) = check.Look(); var (m, d, _) = check.Sunk(); seen++; if (n > 0) hits++; if (m > 0) sunk++; high = Mathf.Max(high, far); deep = Mathf.Max(deep, d); }
                if (i % 60 == 0) { var t = h.transform; var at = t.position + Quaternion.AngleAxis(i / 60 % 2 == 0 ? 0 : 35, Vector3.up) * t.forward * 2.6f + Vector3.up; eye.transform.SetPositionAndRotation(at, Quaternion.LookRotation(t.position + Vector3.up * 0.9f - at)); eye.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 800, 800), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, "hush_" + i.ToString("000") + ".jpg"), tex.EncodeToJPG(88)); }
            }
            Log("APRON menu: legs through it in " + hits + " of " + seen + ", " + (high * 100).ToString("0.0") + " cm, leather in a leg in " + sunk + ", " + (deep * 100).ToString("0.0") + " cm"); Destroy(eye.gameObject);
        }
        IEnumerator Menus()
        {
            if (Arg("-mshush") != null) { yield return MenuHush(); yield break; }
            var s = Screens.Instance; yield return new WaitForSecondsRealtime(2f); Picture("menu"); yield return new WaitForSecondsRealtime(0.5f); foreach (var p in new[] { "alone", "friends", "how", "credits", "settings0", "settings1", "settings2", "settings3", "settings4" }) { s.ShowForPicture(p); yield return new WaitForSecondsRealtime(0.7f); Picture(p); yield return new WaitForSecondsRealtime(0.4f); }
            s.ShowForPicture("main"); Session.Host(true); yield return new WaitForSecondsRealtime(0.4f); Picture("loading"); yield return In(60); Controls c = default; me.Bot = () => { var q = c; c.look = default; return q; }; yield return new WaitForSecondsRealtime(2f); Picture("lesson1"); yield return new WaitForSecondsRealtime(0.4f);
            c.move = new Vector2(0, 1); yield return new WaitForSecondsRealtime(1.6f); c.move = default; yield return new WaitForSecondsRealtime(0.5f); Picture("lesson_light"); yield return new WaitForSecondsRealtime(0.4f); c.light = true; yield return null; c.light = false; yield return new WaitForSecondsRealtime(0.7f); Picture("lesson_order"); yield return new WaitForSecondsRealtime(0.4f); c.order = true; yield return new WaitForSecondsRealtime(0.9f); Picture("board_lobby"); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForSecondsRealtime(1f); c.order = false; yield return new WaitForSecondsRealtime(1f); Picture("lesson_suit"); yield return new WaitForSecondsRealtime(0.4f); 
            c.suit = true; yield return new WaitForSecondsRealtime(0.9f); Picture("dressing"); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForSecondsRealtime(0.8f); c.suit = false; yield return new WaitForSecondsRealtime(1f); Picture("lesson_still"); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForSecondsRealtime(2.6f); Picture("lesson_air"); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForSecondsRealtime(5f); Picture("lesson_off"); yield return new WaitForSecondsRealtime(0.4f); c.suit = true; yield return new WaitForSecondsRealtime(1.8f); c.suit = false; yield return new WaitForSecondsRealtime(0.7f); Picture("lesson_clock"); yield return new WaitForSecondsRealtime(0.4f); 
            g.ServerClockIn(); yield return new WaitForSecondsRealtime(2f); Picture("order_call"); yield return new WaitForSecondsRealtime(5f); c.light = true; yield return null; c.light = false; yield return new WaitForSecondsRealtime(0.6f); Picture("torch"); yield return new WaitForSecondsRealtime(0.4f); c.order = true; yield return new WaitForSecondsRealtime(0.9f); Picture("board_power"); yield return new WaitForSecondsRealtime(0.4f); c.order = false;
            var box = (PowerOrder)g.first; box.fuses[2].Holder.Value = me.NetworkObjectId; me.MoveRpc(new Vector3(0, 0.05f, 0.6f), 0f); yield return new WaitForSecondsRealtime(1.2f); Picture("merry_nose"); yield return new WaitForSecondsRealtime(0.5f); foreach (var f in box.fuses) f.ServerRemove(); box.Face.Value = 7; yield return new WaitForSecondsRealtime(1f); Picture("merry_teeth"); yield return new WaitForSecondsRealtime(0.4f);
            g.first.ServerFinishForTest(); yield return new WaitForSecondsRealtime(1.5f); Picture("power_on"); yield return new WaitForSecondsRealtime(5f); c.order = true; yield return new WaitForSecondsRealtime(0.9f); Picture("board_order2"); yield return new WaitForSecondsRealtime(0.4f); c.order = false; s.ShowForPicture("pause"); yield return new WaitForSecondsRealtime(0.6f); Picture("pause"); yield return new WaitForSecondsRealtime(0.4f); s.ShowForPicture("none"); yield return Scenes(c);
        }

        /// <summary>What the screen says while he looks, when it gets late, at the show and at the end.</summary>
        IEnumerator States(Controls c)
        {
            me.SafeUntil = Time.time + 9999f; var bot = me.Bot; me.Bot = () => c; for (float t0 = Time.time; Time.time < t0 + 0.6f;) { me.Inspected.Value = true; yield return null; } Picture("he_checks"); yield return new WaitForSecondsRealtime(0.4f); me.Inspected.Value = false; yield return new WaitForSecondsRealtime(0.7f); Picture("he_believes"); yield return new WaitForSecondsRealtime(0.4f); GameDirector.Tell("SHOW|"); yield return new WaitForSecondsRealtime(1f); Picture("show_call"); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForSecondsRealtime(9f); GameDirector.Tell("CAUGHT|Ahmed 2"); yield return new WaitForSecondsRealtime(1f); Picture("friend_caught"); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForSecondsRealtime(8f); 
            g.StartedAt.Value -= g.Length.Value * 0.835f; yield return new WaitForSecondsRealtime(1.2f); Picture("five_o_clock"); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForSecondsRealtime(7f); for (int i = 0; i < 6 && g.State.Value == Phase.Night; i++) { if (g.Order != null) g.Order.ServerFinishForTest(); yield return new WaitForSecondsRealtime(1.5f); } Picture("escape_call"); yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForSecondsRealtime(10f); Picture("escape_goal"); yield return new WaitForSecondsRealtime(0.4f); c.order = true; yield return new WaitForSecondsRealtime(1f); Picture("board_escape"); yield return new WaitForSecondsRealtime(0.4f); c.order = false; me.Bot = bot; yield return new WaitForSecondsRealtime(0.5f); 
        }

        /// <summary>Places and figures worth a look, close up.</summary>
        IEnumerator Scenes(Controls c)
        {
            var spots = new (string, Vector3, float)[] { ("at_sew", new Vector3(3f, 0.05f, 13.2f), 180), ("at_dye", new Vector3(21.5f, 0.05f, 3.4f), 0), ("at_valve", new Vector3(13.6f, 0.05f, 4.9f), 270), ("at_safe", new Vector3(-19.4f, 4.05f, -7.6f), 270), ("at_tapes", new Vector3(-14.2f, 4.05f, 2.3f), 180), ("at_furnace", new Vector3(19.4f, 0.05f, -11.6f), 90), ("at_dock", new Vector3(-7.4f, 0.05f, -17.6f), 180), ("at_figures", new Vector3(-6f, 0.05f, 12f), 20), ("at_hooks", new Vector3(9.8f, 0.05f, 14.4f), 0), ("at_locker", new Vector3(-19.4f, 0.05f, 1.3f), 180), ("at_clock", new Vector3(-20.3f, 0.05f, -6.35f), 270), ("at_rail", new Vector3(-9.4f, 0.05f, 2f), 60) };
            foreach (var (name, at, yaw) in spots) { me.MoveRpc(at, yaw); yield return new WaitForSecondsRealtime(0.8f); Picture(name); yield return new WaitForSecondsRealtime(0.3f); }
            // A worker and Mr. Hush standing in front of you
            foreach (var w in g.workers) if (w.Up.Value) { me.SafeUntil = Time.time + 60f; var a = w.transform.position; var from = Map.Ground(a + w.transform.forward * 2.1f); me.MoveRpc(from, Quaternion.LookRotation(a - from).eulerAngles.y); yield return new WaitForSecondsRealtime(0.7f); Picture("worker"); yield return new WaitForSecondsRealtime(0.4f); break; }
            var h = Him; me.MoveRpc(new Vector3(0, 0.05f, -0.8f), 90f); me.SafeUntil = Time.time + 60f; h.enabled = false; yield return null; h.State.Value = Mood.Patrol; h.transform.SetPositionAndRotation(new Vector3(3.2f, 0, -0.8f), Quaternion.Euler(0, 270, 0)); foreach (var r in h.GetComponentsInChildren<Renderer>(true)) r.enabled = true; h.GetComponentInChildren<Puppet>(true).Release(); yield return new WaitForSecondsRealtime(1.2f); Picture("hush"); yield return new WaitForSecondsRealtime(0.3f); h.enabled = true;
            yield return States(c); me.SafeUntil = 0; me.ServerCatch(); yield return new WaitForSecondsRealtime(0.45f); Picture("scare1"); yield return new WaitForSecondsRealtime(0.85f); Picture("scare2"); yield return new WaitForSecondsRealtime(0.3f); Picture("scare3"); float until = Time.time + 45f; while (me.State.Value != Fate.Hook && Time.time < until) yield return null; yield return new WaitForSecondsRealtime(3.5f); Picture("hook"); yield return new WaitForSecondsRealtime(0.5f); me.State.Value = Fate.Safe; yield return new WaitForSecondsRealtime(2.5f); Picture("end"); yield return new WaitForSecondsRealtime(0.5f);
        }

        // ---------- which effect is broken ----------

        IEnumerator Pink()
        {
            yield return new WaitForSecondsRealtime(1f); var cam = Camera.main; var d = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(cam); var asset = (UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
            IEnumerator See(string n) { yield return new WaitForSecondsRealtime(0.4f); yield return new WaitForEndOfFrame(); var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); int pink = 0; var c = t.GetPixels32(); foreach (var q in c) if (q.r > 240 && q.b > 240 && q.g < 15) pink++; Log("PINK " + n + " " + pink * 100 / c.Length + "%"); File.WriteAllBytes(Path.Combine(dir, n + ".jpg"), t.EncodeToJPG(80)); Destroy(t); }
            yield return See("all"); d.renderPostProcessing = false; yield return See("no_post"); d.antialiasing = UnityEngine.Rendering.Universal.AntialiasingMode.None; yield return See("no_aa"); asset.renderScale = 1f; yield return See("scale_1"); asset.supportsHDR = false; yield return See("no_hdr");
            foreach (var f in asset.rendererDataList[0].rendererFeatures) { if (f == null) { Log("PINK empty feature"); continue; } f.SetActive(false); yield return See("no_" + f.name); } d.requiresColorTexture = false; d.requiresDepthTexture = false; yield return See("no_copies"); cam.cullingMask = 0; yield return See("nothing"); d.renderShadows = false; yield return See("no_shadows");
        }

        // ---------- how fast ----------

        IEnumerator Speed()
        {
            Session.Host(true); yield return In(60); me.Bot = () => new Controls { look = new Vector2(Time.deltaTime * 70f, 0) }; g.ServerClockIn(); yield return new WaitForSecondsRealtime(1f); g.first.ServerFinishForTest(); me.SafeUntil = Time.time + 9999f; yield return new WaitForSecondsRealtime(4f); QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; var at = new[] { new Vector3(-9f, 0.1f, 1f), new Vector3(9f, 0.1f, 6f), new Vector3(-10.9f, 4.1f, 6f), new Vector3(-6f, 0.1f, 15f), new Vector3(7f, 0.1f, 14f), new Vector3(19f, 0.1f, 5f), new Vector3(18f, 0.1f, -8f), new Vector3(7f, 0.1f, -14f), new Vector3(-9f, 0.1f, -15f), new Vector3(-17f, 0.1f, -5f), new Vector3(-17f, 4.1f, -4f), new Vector3(0, 0.1f, 39.6f), new Vector3(-6f, 1.1f, 45f), new Vector3(17f, 0.1f, 38f), new Vector3(20f, 0.1f, 21f), new Vector3(-17f, 0.1f, 20f), new Vector3(-9f, 0.1f, 26f), new Vector3(4f, -2.9f, 44f), new Vector3(-24f, 0.1f, 18f), new Vector3(30f, 0.1f, 22f), new Vector3(-9f, 0.1f, -26f) };
            string presets = Arg("-mspresets") ?? "0123"; if (Arg("-msat") is string here) at = at.Where(q => here.Split(',').Contains(Map.At(q + Vector3.up).name)).ToArray(); foreach (char p in presets) foreach (string own in (Arg("-msown") ?? "").Split(';'))
            {
                Options.Preset(Options.Now, p - '0'); Options.Now.vsync = false; if (own != "") foreach (var kv in own.Split(',')) { var f = typeof(OptionData).GetField(kv.Split('=')[0]); f.SetValue(Options.Now, Convert.ChangeType(kv.Split('=')[1], f.FieldType, CultureInfo.InvariantCulture)); } Options.Touch(); yield return new WaitForSecondsRealtime(2f); float all = 0, low = 999; string line = "";
                foreach (var q in at) { me.MoveRpc(q, 0); yield return new WaitForSecondsRealtime(0.6f); int n = 0; float t = 0, slow = 0; while (t < 2.6f) { t += Time.unscaledDeltaTime; slow = Mathf.Max(slow, Time.unscaledDeltaTime); n++; yield return null; } float f = n / t; all += f; low = Mathf.Min(low, f); line += " " + Map.At(q + Vector3.up).name + "=" + Mathf.RoundToInt(f) + "(" + Mathf.RoundToInt(slow * 1000) + "ms)"; }
                Log("PRESET " + p + (own != "" ? " [" + own + "]" : "") + " average " + N(all / at.Length) + " lowest " + N(low) + " |" + line + " | memory " + UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576 + " MB");
            }
        }

        // ---------- a whole night ----------

        IEnumerator Play()
        {
            string mode = Arg("-msauto"); int want = int.Parse(Arg("-msplayers") ?? "1"); if (mode == "solo") Session.Host(true); else { yield return Do(mode == "client" ? "join; ready" : "open lan cap " + want + (Arg("-mslevel") != null ? " level " + Arg("-mslevel") : "") + "; wait players " + want + "; start"); } yield return In(120); float t = 0; while (PlayerAvatar.Players.Count < want && (t += Time.deltaTime) < 60f) yield return null; Log("players " + PlayerAvatar.Players.Count + ", I am " + me.Number.Value); if (Arg("-msrestart") != null) { yield return new WaitForSecondsRealtime(3f); if (g.IsServer) g.ServerAgain(); yield return new WaitForSecondsRealtime(20f); Log("RESTART players " + PlayerAvatar.Players.Count + " me " + (PlayerAvatar.Local != null)); yield break; } if (Arg("-mshide") != null) { yield return Hiding(); yield break; } if (Arg("-msbody") != null) { yield return Body(); yield break; } if (Arg("-msclimb") != null) { yield return Climb(); yield break; } me.Bot = Think; Application.targetFrameRate = int.Parse(Arg("-msfps") ?? "60");
            if (Arg("-msarrive") != null) { yield return Arrive(); if (Arg("-msarrive") == "only") yield break; }
            if (Arg("-mscalm") != null) StartCoroutine(Calm()); if (Arg("-msend") != null) StartCoroutine(Finish()); StartCoroutine(Report()); float end = Time.time + float.Parse(Arg("-mslimit") ?? "1500", CultureInfo.InvariantCulture); while (g != null && g.State.Value != Phase.Won && g.State.Value != Phase.Lost && Time.time < end) yield return null; if (g == null) { Log("RESULT connection lost: " + Session.Message); yield break; }
            Log("RESULT " + g.State.Value + " me=" + me.State.Value + " orders=" + g.Current.Value + " clock=" + BoardView.Clock(g) + " caught=" + g.Caught.Value + " fooled=" + g.Fooled.Value + " failed=" + g.Failed.Value + " alarms=" + g.Alarms.Value + " trips=" + g.Trips.Value + " stitches=" + me.Stitches.Value); if (g.IsServer && g.hush is Hush him) Log("HABITS " + him.OddShare); yield return new WaitForSecondsRealtime(2f); Picture("end_" + me.Number.Value); yield return new WaitForSecondsRealtime(1f);
            if (Arg("-msagain") != null) { if (g.IsServer) g.ServerAgain(); yield return new WaitForSecondsRealtime(3f); float w = 0; while ((PlayerAvatar.Local == null || GameDirector.Instance == null || !GameDirector.Instance.IsSpawned) && (w += Time.deltaTime) < 40f) yield return null; g = GameDirector.Instance; me = PlayerAvatar.Local; Log("AGAIN " + (me != null && g != null && g.State.Value == Phase.Lobby) + " players " + PlayerAvatar.Players.Count); yield return new WaitForSecondsRealtime(2f); Picture("again_" + (me != null ? me.Number.Value : 9)); }
        }

        /// <summary>-mscalm 1: a night without him, to try the jobs. -msfast 2 lets the time run twice as fast.</summary>
        IEnumerator Calm(float fast = 0)
        {
            while (g != null && g.State.Value != Phase.Night) yield return null; if (g == null) yield break; Time.timeScale = fast > 0 ? fast : float.Parse(Arg("-msfast") ?? "1", CultureInfo.InvariantCulture); Log("CALM, time x" + Time.timeScale); while (g != null && g.State.Value == Phase.Night) { if (g.IsServer && Him != null && Him.gameObject.activeSelf) Him.gameObject.SetActive(false); me.SafeUntil = Time.time + 60f; yield return new WaitForSeconds(5f); }
        }

        // ---------- the way to the job ----------

        /// <summary>Skips the work and goes straight to the escape, with pictures of the way out.</summary>
        float inside = -1;
        IEnumerator Finish()
        {
            while (g.State.Value != Phase.Night) yield return null; yield return new WaitForSeconds(3f); while (g.IsServer && g.State.Value == Phase.Night) { g.ServerOrderDone(g.OrderAt(g.Current.Value)); yield return new WaitForSeconds(0.5f); }
            if (Arg("-mswait") != null && g.IsServer)
            {
                // Sits in the car and calls him, to see what he does to it.
                me.Bot = () => default; me.SafeUntil = Time.time + 999f; yield return new WaitForSeconds(1f); g.last.JobUse(0, me); while (Way.Rise < 1f) yield return null; g.last.JobUse(1, me); StartCoroutine(Call()); IEnumerator Call() { yield return new WaitForSeconds(1f); var v = Way.van.transform; while (me.Riding) { if (g.hush.Away) g.hush.ServerCome(v.position, 6f); else { g.hush.ServerArea(v.position, 2f); g.hush.ServerHear(v.position + Vector3.right * 2f, 90f); } Log("he is " + N(Vector3.Distance(g.hush.transform.position, v.position)) + " from the car, " + Him.State.Value); yield return new WaitForSeconds(2f); } Log("out of the car: " + me.State.Value + " because " + me.Why.Value); me.Bot = Think; }
            }
            var ex = Way; if (ex == null) yield break; int k = 0; float next = 0; Gear was = ex.van.Mode.Value; int seat = -1; string who = "_p" + me.Number.Value; while (true) { if (ex.van.Mode.Value != was || me.Seat != seat) { was = ex.van.Mode.Value; seat = me.Seat; Log("CAR " + was + ", seats " + ex.van.Seats.Value.ToString("X4") + ", mine " + seat + ", at " + ex.van.transform.position.ToString("0.0") + ", he is at " + g.hush.transform.position.ToString("0.0") + " " + Him.State.Value); next = 0; } if (ex.Rise > 0.05f && Time.time > next && k < 40) { next = Time.time + (me.Riding ? 1.2f : 3f); Picture("end_" + k++.ToString("00") + who); } yield return null; }
        }

        /// <summary>Drives, looks around, gets out, takes the suit, reads the job and walks in. With a picture of every part.</summary>
        IEnumerator Arrive()
        {
            var a = Arrival.Instance; var van = a.van; Trip was = (Trip)99; float next = 0, begin = Time.time, stage = 0; int k = 0, slow = 0, n = 0; float all = 0, top = 0; string who = "_p" + me.Number.Value; var marks = (Arg("-msat") ?? "").Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries).Select(q => float.Parse(q, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); int mark = 0; // -msat 225,240: a picture each time the car gets that far
            while (a != null && !a.Over && Time.time - begin < 300f)
            {
                if (a.Stage.Value != was) { if (n > 30) Log("TRIP " + was + " took " + N(Time.time - stage) + " s, fps " + Mathf.RoundToInt(n / Mathf.Max(0.01f, all)) + ", slow frames " + slow + ", top speed " + N(top * 3.6f) + " km/h"); was = a.Stage.Value; stage = Time.time; n = slow = 0; all = 0; next = Time.time + 0.6f; k = 0; Log("TRIP " + was + ", my seat " + me.Seat + ", the car at " + N(van.Along)); }
                while (mark < marks.Length && van.Along > marks[mark] && was >= Trip.Road) Picture("at_" + marks[mark++].ToString("000") + who);
                n++; all += Time.unscaledDeltaTime; if (Time.unscaledDeltaTime > 0.05f) slow++; top = Mathf.Max(top, van.Speed); float every = was == Trip.Road ? 5f : was == Trip.Intro ? 1.5f : was == Trip.Yard ? 2.5f : 2f; if (Time.time > next && k < 30) { next = Time.time + every; if (was == Trip.Road) { float gap = Arrival.FigureAt - van.Along; if (gap > 38f && gap < 38f + van.Speed * every) next = Time.time + (gap - 38f) / Mathf.Max(1f, van.Speed); } Picture("trip_" + (int)was + "_" + k++.ToString("00") + who); if (was == Trip.Road) Log("road " + N(van.Along) + " side " + N(Road.Side(van.transform.position, van.Along)) + " speed " + N(van.Speed) + " me at " + me.transform.position.ToString("0.0")); } yield return null;
            }
            Log(a != null && a.Over ? "ARRIVED after " + N(Time.time - begin) + " s at " + me.transform.position.ToString("0.0") : "ARRIVAL FAILED in " + was); Picture("trip_end" + who); yield return new WaitForSecondsRealtime(1f);
        }
        void Ride(Arrival a)
        {
            var van = a.van; float t = a.Seconds; doing = "ride"; var s = a.Stage.Value; if (s == Trip.Wait) { c.use = g.IsServer && PlayerAvatar.Players.Count >= int.Parse(Arg("-msplayers") ?? "1") && t > 3f; return; }
            if (s == Trip.Intro && t > 3f && Arg("-msquit") == "driver" && g.IsServer && PlayerAvatar.Players.Count > 1) for (int k = 0; k < 30 && van.At(Van.Driver) == me; k++) van.ServerShuffle(); if (s == Trip.Road && t > 12f && Arg("-msquit") != null && !g.IsServer) { Log("I LEAVE, my seat was " + me.Seat); Application.Quit(0); } if (s == Trip.Road && me.Seat == Van.Driver) { float v = van.Speed; var to = Road.At(van.Along + 8f + v * 0.75f, Road.Lane, out _) - van.transform.position; float turn = Mathf.DeltaAngle(van.transform.eulerAngles.y, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); c.move = new Vector2(Mathf.Clamp(turn / Mathf.Lerp(26f, 7f, Mathf.Clamp01(v / 14f)), -1, 1), Arg("-mscrash") != null && t > 20 && t < 23 ? 1 : v < 14f ? 1f : 0f); if (Arg("-mscrash") != null && t > 20 && t < 23) c.move.x = 1; if (t % 20f < 0.03f) c.use = true; }
            // Heads go around, bodies lean, lights go on: everything a bored passenger does.
            float want = s < Trip.Out ? Mathf.Sin(t * 0.55f + me.Number.Value) * (me.Seat == Van.Driver ? 28f : 95f) : 0; if (s == Trip.Road && t < 4f || s == Trip.Yard) want = 0; float now = Mathf.DeltaAngle(van.transform.eulerAngles.y, me.transform.eulerAngles.y); c.look = new Vector2((want - now) * Mathf.Min(1f, Time.deltaTime * 3f), 0); if (me.Seat != Van.Driver && s == Trip.Road) c.move = new Vector2(Mathf.Sin(t * 0.8f), Mathf.Sin(t * 0.47f)); if (s == Trip.Road && (t > 12f && !me.Torch.Value && t < 26f || t > 26f && me.Torch.Value) && Time.frameCount % 30 == 0) c.light = true;
        }
        void Straight(Vector3 to) { var pos = me.transform.position; var dir = Flat(to) - Flat(pos); if (dir.magnitude < 0.3f) return; float turn = Mathf.DeltaAngle(me.transform.eulerAngles.y, Quaternion.LookRotation(dir).eulerAngles.y); c.look = new Vector2(turn * Mathf.Min(1, Time.deltaTime * 8f), 0); if (Mathf.Abs(turn) < 60f) { var m = Quaternion.Euler(0, -me.transform.eulerAngles.y, 0) * dir.normalized; c.move = new Vector2(m.x, m.z); } }

        string Step() { if (g.Order == null) return ""; var l = new List<Line>(); g.Order.Lines(l); string s = ""; foreach (var q in l) s += q.text + q.done + ";"; return s; }

        /// <summary>Is a locker really safe when he did not see you, and not safe when he did?</summary>
        IEnumerator Hiding()
        {
            var h = Him; Hide lk = null; me.Bot = () => c; c = default; g.ServerClockIn(); yield return new WaitForSeconds(0.5f); g.first.ServerFinishForTest(); float close = 99f; foreach (var q in Hide.All) { float f = Vector3.Distance(q.outside.position, new Vector3(0, 0, 0)); if (!q.hook && f < close) { close = f; lk = q; } } if (lk == null) { Log("HIDE no locker"); yield break; } var front = lk.outside.position;
            IEnumerator Bring(float yaw) { me.SafeUntil = Time.time + 9999f; if (lk.Inside != null) lk.ServerOut(); while (!h.Away) { h.ServerSendAway(); yield return new WaitForSeconds(0.3f); } h.ServerCome(front, 3f); float t = 0; while (h.State.Value == Mood.Away || h.State.Value == Mood.Ride) { t += Time.deltaTime; if (t > 60f) break; yield return null; } }
            me.MoveRpc(front, 0); yield return Bring(0); lk.ServerUse(me); me.SafeUntil = 0; yield return new WaitForSeconds(0.6f); Picture("hide_unseen"); int sniffs = 0; float near = 99f; for (float t = 0; t < 70f && me.State.Value == Fate.Free; t += 0.5f) { if (h.State.Value == Mood.Patrol || h.State.Value == Mood.Check) h.ServerHear(front, 90f); near = Mathf.Min(near, Vector3.Distance(h.transform.position, front)); yield return new WaitForSeconds(0.5f); if (near < 1.8f && sniffs++ == 0) Picture("hide_sniff"); }
            Log((me.State.Value == Fate.Free ? "HIDE OK" : "HIDE FAILED") + " unseen: he came as close as " + N(near) + ", I am " + me.State.Value);
            yield return Bring(0); lk.ServerOut(); yield return null; var spot = Map.Ground(front + lk.outside.forward * 4f); h.GetComponent<NavMeshAgent>().Warp(spot); h.transform.rotation = Quaternion.LookRotation(front - spot); me.MoveRpc(front, 0); me.SafeUntil = 0; float s = 0, stare = -1; while (h.State.Value != Mood.Chase && s < 12f) { s += Time.deltaTime; if (stare < 0 && h.Stare.Value == me.NetworkObjectId) { stare = s; Picture("stare"); } yield return null; } Log("STARE after " + N(stare) + ", chase after " + N(s)); yield return new WaitForSeconds(0.25f); lk.ServerUse(me); yield return new WaitForSeconds(0.5f); Picture("hide_seen"); float w = 0; while (me.State.Value == Fate.Free && w < 25f) { w += Time.deltaTime; yield return null; }
            Log((me.State.Value == Fate.Rail && me.Why.Value == Blame.Locker ? "HIDE OK" : "HIDE FAILED") + " seen: caught after " + N(w) + " because " + me.Why.Value); yield return new WaitForSeconds(4.2f); Picture("why"); yield return new WaitForSeconds(1f);
        }

        /// <summary>A second camera looks at a body from outside. Alone it is your own body, else that of a friend.</summary>
        IEnumerator Body()
        {
            bool alone = PlayerAvatar.Players.Count < 2, watcher = alone || g.IsServer; float aim = 0; Vector3 goal = me.transform.position; bool go = false, run = false, sneak = false, light = false, face = false; float yaw = 0;
            me.Bot = () => { c = default; if (go) Go(goal, 0.6f, run); c.run = go && run; c.crouch = sneak; c.light = light; light = false; if (!go || aim != 0) c.look = new Vector2(face ? Mathf.DeltaAngle(me.transform.eulerAngles.y, yaw) * 0.2f : c.look.x, Mathf.DeltaAngle(aim, me.Cam.transform.eulerAngles.x) * 0.2f); return c; };
            if (g.IsServer && Arg("-msbody") != "dark") { g.ServerClockIn(); yield return new WaitForSeconds(0.5f); g.first.ServerFinishForTest(); } me.SafeUntil = Time.time + 9999f; PlayerAvatar it = me; if (!alone && watcher) foreach (var q in PlayerAvatar.Players) if (q != me) it = q; if (watcher && !alone) me.MoveRpc(new Vector3(-10.5f, 0, -8f), 0); if (alone) foreach (var r in me.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            Camera spy = null; Light fill = null; if (watcher) { spy = new GameObject("Spy").AddComponent<Camera>(); spy.depth = 50; spy.nearClipPlane = 0.05f; spy.fieldOfView = 42; foreach (var h in FindObjectsByType<Hands>(FindObjectsInactive.Include)) foreach (var r in h.GetComponentsInChildren<Renderer>(true)) { r.gameObject.layer = 31; } spy.cullingMask = ~(1 << 31); if (alone) { fill = spy.gameObject.AddComponent<Light>(); fill.type = LightType.Point; fill.intensity = 5; fill.range = 9; fill.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalLightData>().renderingLayers = uint.MaxValue; } }
            Vector3 a = new Vector3(-15f, 0, -13f), b = new Vector3(-2f, 0, -13f); if (it == me) me.MoveRpc(a, 90); yield return new WaitForSeconds(alone ? 6f : 8f); if (it == me) light = true;
            // Every step lasts equally long on both computers, so they do not have to talk to each other.
            foreach (var step in new[] { "stand", "up", "down", "walk", "run", "sneak", "sneak_walk", "off", "suit", "suit_walk", "suit_run", "suit_sneak" })
            {
                if (it == me) { bool move = step.Contains("walk") || step.Contains("run"); go = false; aim = step == "up" ? -38f : step == "down" ? 38f : 0f; run = step.Contains("run"); sneak = step.Contains("sneak"); if (step == "off") { light = true; } if (step == "suit") { me.Suit.Value = true; yield return null; light = !me.Torch.Value; } if (move) { me.MoveRpc(a, 90); yield return new WaitForSeconds(0.4f); goal = b; go = true; face = false; } else { yaw = 90; face = true; yield return new WaitForSeconds(0.4f); } } else yield return new WaitForSeconds(0.4f);
                if (g.IsServer && it.Suit.Value != step.StartsWith("suit")) it.Suit.Value = step.StartsWith("suit"); yield return new WaitForSeconds(1.1f);
                if (alone) { foreach (var r in me.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; }
                if (spy != null) foreach (var (n, off) in new[] { ("front", new Vector3(-1.1f, 1.5f, 2.1f)), ("side", new Vector3(2.2f, 1.3f, 0.5f)), ("back", new Vector3(0.9f, 1.75f, -2.2f)) }) { for (int i = 0; i < 3; i++) { spy.transform.position = it.transform.TransformPoint(off); spy.transform.LookAt(it.transform.position + Vector3.up * (it.Crouched.Value ? 0.75f : 1.1f)); yield return new WaitForEndOfFrame(); } Picture("body_" + step + "_" + n); yield return new WaitForEndOfFrame(); spy.transform.position = it.transform.TransformPoint(off); spy.transform.LookAt(it.transform.position + Vector3.up * (it.Crouched.Value ? 0.75f : 1.1f)); yield return null; }
                else yield return new WaitForSeconds(0.25f);
            }
            if (alone)
            {
                // And now with your own eyes: a lamp behind you throws your shadow in front of you.
                me.Suit.Value = false; foreach (var r in me.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; spy.enabled = false; fill.type = LightType.Spot; fill.spotAngle = 70; fill.shadows = LightShadows.Soft; fill.intensity = 220; fill.range = 16; if (!me.Torch.Value) light = true; me.MoveRpc(a, 90); aim = 24; go = false; yield return new WaitForSeconds(1f);
                for (int k = 0; k < 2; k++) { goal = b; run = k > 0; go = run; for (float t = 0; t < 1.6f; t += Time.deltaTime) { spy.transform.position = me.transform.TransformPoint(-0.9f, 2.7f, -2.4f); spy.transform.LookAt(me.transform.TransformPoint(0.3f, 0.3f, 1.2f)); yield return null; } Picture("shadow_" + (run ? "run" : "stand")); for (int i = 0; i < 3; i++) yield return null; }
            }
            yield return new WaitForSeconds(1f);
        }

        /// <summary>Walks up and down both stairs with the same keys a player has.</summary>
        IEnumerator Climb()
        {
            Vector3 goal = default; me.Bot = () => { c = default; doing = "climb"; Go(goal, 0.5f, false); return c; };
            foreach (var (name, from, to) in new[] { ("west up", new Vector3(-8f, 0.05f, -6f), new Vector3(-11f, 4f, 0.5f)), ("west down", new Vector3(-11f, 4.05f, 0.5f), new Vector3(-8f, 0, -6f)), ("east up", new Vector3(9f, 0.05f, -2f), new Vector3(9f, 4f, 7.9f)), ("east down", new Vector3(9f, 4.05f, 7.9f), new Vector3(9f, 0, -2f)), ("into the office", new Vector3(-8f, 0.05f, -6f), new Vector3(-15f, 4f, -3f)), ("into the records", new Vector3(9f, 0.05f, -2f), new Vector3(-15f, 4f, 5f)) })
            {
                goal = from; me.MoveRpc(from, 0); yield return new WaitForSeconds(0.6f); goal = to; float t = 0; while (t < 45f && Vector3.Distance(me.transform.position, Map.Ground(to)) > 0.9f) { t += Time.deltaTime; if (name == "west up" && t > 3f && t < 3f + Time.deltaTime * 1.5f) Picture("climb_west"); yield return null; }
                Log((t < 45f ? "CLIMB OK " : "CLIMB FAILED ") + name + " after " + N(t) + " at " + me.transform.position.ToString("0.0")); Picture("climb_" + name.Replace(' ', '_')); yield return new WaitForSecondsRealtime(0.5f);
            }
        }

        IEnumerator Report()
        {
            float next = 0, still = Time.time; Vector3 spot = default; string job = ""; while (g != null && me != null)
            {
                frames++; fpsTime += Time.unscaledDeltaTime; if (Time.unscaledDeltaTime > 0.05f) worst++; if (g.State.Value != phase) { phase = g.State.Value; Log("PHASE " + phase); } if (g.Order != lastOrder) { lastOrder = g.Order; Log("ORDER " + lastOrder?.title); Picture("order" + g.Current.Value + "_p" + me.Number.Value); } if (me.State.Value != was) { was = me.State.Value; Log("I AM " + was + " at " + me.transform.position); } if (Him.State.Value != mood) { mood = Him.State.Value; Log("HUSH " + mood + " far " + N(Map.Far(g.hush.transform.position, me.transform.position))); if (shot < 14 && (mood == Mood.Chase || mood == Mood.Inspect || mood == Mood.Approach) && Map.Far(g.hush.transform.position, me.transform.position) < 9f) { shot++; Picture("hush" + shot + "_" + mood + "_p" + me.Number.Value); } }
                if (Vector3.Distance(spot, me.transform.position) > 2f || job != doing + Step() || !g.hush.Away && doing != g.Order?.title || me.State.Value != Fate.Free) { spot = me.transform.position; still = Time.time; job = doing + Step(); } if (Time.time - still > 45f && PlayerAvatar.Players.Count == 1 && Arg("-msdo") == null) { Log("STALL at " + spot.ToString("0.00") + " doing " + doing + ", using " + (use != null ? use.name + " " + use.Point.ToString("0.0") : "nothing") + ", in front " + (me.Target != null ? me.Target.name + " (" + me.Target.Prompt(me) + ", " + me.Target.Blocked(me) + ")" : "nothing") + ", carries " + (me.Big != null ? me.Big.name : "nothing") + ", busy " + me.Busy.Value + ", step " + job); Picture("stall"); yield return new WaitForSecondsRealtime(1.5f); Application.Quit(); yield break; }
                if (Time.time > next) { next = Time.time + 15f; Log("at " + me.transform.position.ToString("0.0") + " doing " + doing + " | fps " + Mathf.RoundToInt(frames / Mathf.Max(0.01f, fpsTime)) + " slow frames " + worst + " | clock " + BoardView.Clock(g) + " air " + N(me.Air.Value) + " suit " + me.Suit.Value + " hush " + Him.State.Value); frames = worst = 0; fpsTime = 0; } yield return null;
            }
        }

        // ---------- the player that thinks ----------

        Controls c; Interactable use; float useSince, pressAt, hideUntil, dressAt; Hide hide; readonly Dictionary<Interactable, float> bad = new Dictionary<Interactable, float>();

        // The costume button has to be let go once before it works the other way round.
        bool dressed; float letGo;
        Controls Think() { var k = Decide(); if (me.Suit.Value != dressed) { dressed = me.Suit.Value; letGo = Time.time + 0.2f; } if (Time.time < letGo) k.suit = false; return k; }
        Controls Decide()
        {
            c = default; if (g == null || !g.IsSpawned) return c; var h = Him; float d = Map.Far(h.transform.position, me.transform.position); bool here = !h.Away && h.State.Value != Mood.Grab; if (me.State.Value == Fate.Hook) { doing = "hook"; c.struggle = g.Size < 2 || g.Now - me.HungSince.Value > 45; return c; } if (me.State.Value != Fate.Free) return c;
            var trip = Arrival.Instance; if (g.State.Value == Phase.Lobby && trip != null && !trip.Over)
            {
                if (trip.Riding) { Ride(trip); return c; } if (trip.Seconds < 2.5f) return c; doing = "yard"; var p0 = me.transform.position; if (!trip.Has(me)) { Do(JobOf(trip, 0)); return c; } if (!trip.Read.Value) { if (me.Number.Value == 0) Do(JobOf(trip, 1)); return c; }
                if (trip.PaperUntil > Time.time) { if (trip.PaperUntil - Time.time > 87f) return c; trip.PaperUntil = 0; trip.PaperShut = Time.time; } if (trip.door.Locked.Value && p0.z > -20.5f) { doing = "inside"; return c; } var goal = trip.inside[me.Number.Value].position; if (p0.z < -20.4f && p0.x > -19.8f) Straight(p0.z < -25.5f && p0.x > -9.5f ? new Vector3(-9.8f, 0, p0.x > -8.8f ? p0.z : -24.6f) : new Vector3(-21f, 0, -23.4f)); else Straight(p0.z < -22f && Mathf.Abs(p0.x + 21f) > 0.45f ? new Vector3(-21f, 0, -23f) : goal); return c;
            }
            if (me.Riding) { doing = "in the car"; if (Arg("-mswait") != null && inside < 0) inside = Time.time; if (Arg("-mswait") != null && Time.time - inside < float.Parse(Arg("-mswait"), CultureInfo.InvariantCulture)) return c; int free0 = 0, inCar = 0; foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Free) { free0++; if (p.Riding) inCar++; } if (me.Seat == Van.Driver && (inCar == free0 || Way.Started)) c.move = new Vector2(Mathf.Clamp((-9f - Way.van.transform.position.x) * -0.5f, -1, 1), 1); return c; }
            if (g.State.Value == Phase.Lobby) { doing = "clock in"; Interactable k = null; foreach (var i in Interactable.Everything) if (i is TimeClock) k = i; if (me.Number.Value == 0 && k != null && Time.time - start > 6f && PlayerAvatar.Players.Count >= int.Parse(Arg("-msplayers") ?? "1")) Do(k); return c; }
            bool sees = here && Map.Clear(h.transform.position + Vector3.up * 2.2f, me.Chest); bool hunted = h.Hunts(me); if (sees) lastSaw = Time.time; if (!hunted) seenAt.Clear();
            // hiding
            if (me.HiddenIn != null) { doing = "hidden"; if (!(here && d < 11f) && Time.time > hideUntil) { use = me.HiddenIn; Press(); } return c; }
            if (h.State.Value == Mood.Ride && Vector3.Distance(h.transform.position, me.transform.position) < 26f && !me.Suit.Value && me.Air.Value > 0.8f && me.Big == null && g.Order != null) { doing = "hears him"; c.suit = true; return c; }
            if (hunted) { doing = "run"; Flee(h, d); if (me.Suit.Value) c.suit = true; else if (me.Big != null) c.drop = Time.frameCount % 20 == 0; return c; }
            if (me.Inspected.Value) { doing = "inspected"; return c; }
            if (OnStage()) return c;
            bool worry = here && (d < 16f && sees || d < 9f || h.Stare.Value == me.NetworkObjectId); if (worry && !me.Suit.Value) { doing = "suit up"; if (me.Big != null) { c.drop = Time.frameCount % 20 == 0; return c; } if (me.Air.Value > 0.25f || d < 5f) { c.suit = true; return c; } Flee(h, d); return c; }
            if (me.Suit.Value) { doing = "stand still"; if (worry && me.Air.Value > 0.02f) return c; if (!h.Away && d < 22f && me.Air.Value > 0.25f) return c; if (here && d < 14f && sees && me.Air.Value > 0.02f) return c; c.suit = true; return c; }
            foreach (var p in PlayerAvatar.Players) if (p != me && (p.State.Value == Fate.Hook) && Nearest(p.transform.position)) { doing = "help " + p.Called; Do(p); return c; }
            Job(); return c;
        }

        /// <summary>-msshow 1: goes on stage and plays along. -msshow 8: the same, and the show starts eight seconds after the light.</summary>
        bool OnStage()
        {
            string how = Arg("-msshow"); var s = Show.Me; if (how == null || s == null || !s.IsSpawned) return false; if (g.IsServer && s.Now_.Value == Show.Part.Waiting && g.Power.Value && g.Now - g.PowerSince.Value > int.Parse(how) && int.Parse(how) > 1) s.ServerStart(); if (!Show.Busy) return false; doing = "show"; int n = me.Number.Value & 3; float t = s.Time_; bool on = s.Now_.Value == Show.Part.On; var to = s.Spot(n, on ? t + 0.35f : 0f); var p = me.transform.position; if (me.Load != null) { c.drop = Time.frameCount % 20 == 0; return true; }
            if (p.y < 0.8f || p.z < 40.8f || p.z > 48.8f || Mathf.Abs(p.x) > 11.8f) { if (me.Suit.Value) { c.suit = true; return true; } Go(to, 1f, true); return true; } if (!me.Suit.Value) { c.suit = true; return true; } if (on && s.Frozen(t)) return true; if (on && t > Show.Bow + 0.4f) { c.crouch = true; return true; } to.y = p.y; if (Vector3.Distance(p, to) > 0.4f) Straight(to); return true;
        }

        /// <summary>Only the closest free player goes to help.</summary>
        bool Nearest(Vector3 at) { float mine = Map.Far(me.transform.position, at); foreach (var p in PlayerAvatar.Players) if (p != me && p.State.Value == Fate.Free && Map.Far(p.transform.position, at) < mine - 0.1f) return false; return true; }

        void Job()
        {
            var o = g.Order; if (o == null) return; int free = 0, rank = 0; foreach (var p in PlayerAvatar.Players) if (p.State.Value == Fate.Free) { if (p.Number.Value < me.Number.Value) rank++; free++; } Interactable pick = null; if (rank == 0 && SideJob()) return; doing = o.title;
            if (me.Busy.Value && me.Target is Job { order: RehearsalOrder re, id: 0 } stand) { doing = o.title; c.move = re.Keys_; Look(stand.Point); Press(); return; } var seek = o.Seek(me, rank); if (seek != null) { Do(seek); return; } int next = o.NextJob(me, rank); if (next == -2) { Wander(rank); return; } if (next == -3) { doing = "watch"; return; } if (next >= 0) { Do(JobOf(o, next)); return; }
                        if (o is ExitOrder ex) { if (ex.Since.Value < 0) { if (rank > 0) Wander(rank); else Do(JobOf(o, 0)); return; } doing = "leave " + N(ex.Rise); if (ex.Rise < 0.5f) { Go(new Vector3(-14f + rank * 2f, 0, -12f), 1f, false); return; } int seat = ex.van.At(0) == null && rank == 0 ? 1 : ex.van.At(1) == null && rank == 1 ? 2 : 3; if (ex.Leaving) { Go(new Vector3(-9f, 0, -35f), 0.5f, true); if (me.transform.position.z < -34f) Straight(new Vector3(-9f, 0, -50f)); return; } var dj = JobOf(ex, seat); var p1 = me.transform.position; if (p1.z > -23.5f) Go(new Vector3(seat == 1 ? -7f : -11f, 0, -25.4f), 0.6f, true); else Do(dj); return; }
            if (o is LostOrder lost && g.IsServer && !wronged && Arg("-mswrong") != null) { wronged = true; foreach (var w in lost.coats) if ((lost.Asked.Value >> w.variant & 1) == 0 && w.variant != lost.Alive.Value && me.Pocket < 4) w.Holder.Value = me.NetworkObjectId; Log("WRONG COATS in the pockets: " + me.Pocket); }
            places.Clear(); o.Places(places); if (places.Count == 0) { Wander(rank); return; } places.Sort((a, b) => Map.Far(a, me.transform.position).CompareTo(Map.Far(b, me.transform.position))); var at = places[Mathf.Min(rank, places.Count - 1)]; if (free > 1 && places.Count > 1) { foreach (var q in places) { bool other = false; foreach (var p in PlayerAvatar.Players) if (p != me && p.State.Value == Fate.Free && Map.Far(p.transform.position, q) + 1f < Map.Far(me.transform.position, q)) other = true; if (!other) { at = q; break; } } }
            float near = 0.9f; foreach (var i in Interactable.Everything) { if (i == me || !i.IsSpawned || i is Door || i is Hide || i is PlayerAvatar) continue; float d = Vector3.Distance(i.Point, at); if (d < near && i.Prompt(me) != null && i.Blocked(me) == null) { near = d; pick = i; } } if (pick == null && me.Pocket >= 4 && Map.Far(at, me.transform.position) < 2f && Item.All.Exists(i => !i.big && i.IsSpawned && !i.Gone.Value && i.Holder.Value == ulong.MaxValue && Vector3.Distance(i.Point, at) < 0.9f)) { c.drop = Time.frameCount % 40 == 0; if (c.drop) Log("puts something down, pockets are full"); return; } if (pick != null) Do(pick); else Go(at, 1.2f, false);
        }
        /// <summary>-msside 1: plays the side quests first, one after the other, as soon as the light is on.</summary>
        bool SideJob()
        {
            if (Arg("-msside") == null || !g.Power.Value || me.Load != null && me.Has(ItemKind.Hat) == null) return false; foreach (var q in SideQuest.All)
            {
                if (!q.IsSpawned || !q.Active.Value) continue; bool over = q.Done.Value; Interactable it = null; if (q is GeraldQuest a && !over) it = me.Has(ItemKind.Hat) != null ? JobOf(q, 0) : a.hat; else if (q is PortraitQuest p && !over) { int k = -1; for (int i = 0; i < p.years.Length; i++) if ((p.Straight.Value >> i & 1) == 0 && (k < 0 || p.years[i] < p.years[k])) k = i; it = JobOf(q, k); } else if (q is ButtonQuest b) { float far = float.MaxValue; for (int i = 0; i < b.spots.Length; i++) if ((b.Here.Value >> i & 1) != 0) { float d = Map.Far(me.transform.position, b.spots[i].position); if (d < far) { far = d; it = JobOf(q, i); } } }
                if (it == null) { if (sides.Add(q)) Log("SIDE QUEST DONE " + q.name); continue; } doing = "side: " + q.name; Do(it); return true;
            }
            return false;
        }
        readonly HashSet<SideQuest> sides = new HashSet<SideQuest>();
        static Interactable JobOf(WorkOrder o, int id) { foreach (var j in o.GetComponentsInChildren<Job>()) if (j.id == id) return j; return null; }
        void Wander(int k) { doing = "wait"; Go(Map.Get(k == 1 ? "Hall" : k == 2 ? "Store" : "Clock").Center + new Vector3(k * 2 - 3, 0, -1), 1.5f, false); }

        // ---------- hands and feet ----------

        bool wronged;
        void Do(Interactable it)
        {
            if (it == null) return; if (use != it) { use = it; useSince = Time.time; standFor = Vector3.positiveInfinity; } if (!(Vector3.Distance(standFor, it.Point) < 0.6f)) { standFor = it.Point; standAt = Beside(it.Point); } var flat = it.Point - me.transform.position; float up = Mathf.Abs(flat.y); flat.y = 0; bool close = (flat.magnitude < 1.35f || Vector3.Distance(me.transform.position, standAt) < 0.35f) && up < 2.4f; if (!close) { Go(standAt, 0.3f, false); if (flat.magnitude < 2f && Time.time - useSince > 1f) Look(it.Point); if (me.Target != it) return; } Look(it.Point);
            if (me.Target == it && me.Big == null && it is Item { big: false } && me.Pocket >= 4) { useSince = Time.time; c.drop = Time.frameCount % 40 == 0; if (c.drop) Log("puts down " + me.Spare.name + ", pockets are full"); } else if (me.Target == it && me.Big != null && it.Blocked(me) != null) { c.drop = Time.frameCount % 20 == 0; if (c.drop) Log("puts down " + me.Big.name + ", because of " + it.name + ": " + it.Blocked(me)); } else if (me.Target == it) { useSince = Time.time; Press(); } else if (Time.time - useSince > 14f) { useSince = Time.time; Log("CANNOT REACH " + it.name + " at " + it.Point.ToString("0.0") + " from " + me.transform.position.ToString("0.0") + ", in front of me: " + (me.Target != null ? me.Target.name : "nothing")); Picture("cannot_" + it.name.Replace(' ', '_') + "_" + shot++); side = -side; sideUntil = Time.time + 1.2f; }
            if (Time.time < sideUntil) { c.move = new Vector2(side, -0.5f); }
        }
        Vector3 standFor, standAt;
        /// <summary>One place to stand next to a thing. Without it he can not decide between two ways round a rack that are equally long.</summary>
        Vector3 Beside(Vector3 p)
        {
            var best = p; float far = float.MaxValue; foreach (float r in new[] { 0.8f, 1.15f, 1.5f }) { if (far < float.MaxValue) break; for (int i = 0; i < 16; i++) { var at = Map.Ground(p + Quaternion.Euler(0, i * 22.5f + 7, 0) * Vector3.forward * r); if (!NavMesh.SamplePosition(at, out var hit, 0.3f, NavMesh.AllAreas)) continue; var eye = hit.position + Vector3.up * 1.6f; if (Mathf.Abs(hit.position.y - Map.Ground(p).y) > 0.5f || Physics.Raycast(eye, p - eye, Vector3.Distance(eye, p) - 0.25f, 1, QueryTriggerInteraction.Ignore)) continue; if (!NavMesh.CalculatePath(Map.Ground(me.transform.position), hit.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) continue; float d = i * 0.01f; for (int k = 1; k < path.corners.Length; k++) d += Vector3.Distance(path.corners[k - 1], path.corners[k]); if (d < far) { far = d; best = hit.position; } } } return best;
        }
        /// <summary>Hold the key, and let go for a moment after every use, like a person.</summary>
        void Press() { if (Time.time > pressAt + 6f) pressAt = Time.time; bool keep = me.Target != null && me.Target.KeepHeld; float since = Time.time - pressAt, need = me.Target != null ? me.Target.HoldTime(me) + 0.25f : 0.2f; if (!keep && since > need) { if (since > need + 0.2f) pressAt = Time.time; return; } c.useHeld = !keep || me.Busy.Value || Time.frameCount % 10 < 8; c.use = since < 0.05f || keep && !me.Busy.Value && Time.frameCount % 10 == 0; }
        void Look(Vector3 at) { if (me.Cam == null) return; var to = at - me.Cam.transform.position; var q = Quaternion.LookRotation(to).eulerAngles; var e = me.Cam.transform.eulerAngles; float y = Mathf.DeltaAngle(e.y, q.y), p = Mathf.DeltaAngle(e.x, q.x), k = Mathf.Min(1f, Time.deltaTime * 9f); c.look = new Vector2(y * k, -p * k); }

        void Go(Vector3 to, float near, bool run)
        {
            to = Map.Ground(to); var pos = me.transform.position; if (Map.Far(pos, to) < near) return; if (!NavMesh.CalculatePath(Map.Ground(pos), to, NavMesh.AllAreas, path) || path.corners.Length < 2) { doing += " (no way)"; if (NavMesh.SamplePosition(pos, out var off, 3f, NavMesh.AllAreas)) Straight(off.position); return; } int k = 1; while (k < path.corners.Length - 1 && Vector3.Distance(Flat(path.corners[k]), Flat(pos)) < 0.14f) k++; var dir = Flat(path.corners[k]) - Flat(pos); float want = Quaternion.LookRotation(dir.sqrMagnitude > 0.001f ? dir : Vector3.forward).eulerAngles.y, turn = Mathf.DeltaAngle(me.transform.eulerAngles.y, want); float pitch = me.Cam != null ? Mathf.DeltaAngle(me.Cam.transform.eulerAngles.x, 4f) : 0; c.look = new Vector2(turn * Mathf.Min(1, Time.deltaTime * 8f), -pitch * Mathf.Min(1, Time.deltaTime * 3f)); if (Mathf.Abs(turn) < 70f) { var m = Quaternion.Euler(0, -me.transform.eulerAngles.y, 0) * dir.normalized; c.move = new Vector2(m.x, m.z); } c.run = run || path.corners.Length > 0 && me.Stamina > 0.5f && Map.Far(pos, to) > 14f && g.hush.Away; if (Understudy.With(me) && !Him.Hunts(me)) c.run = false;
            foreach (var d in Door.All) if (d.Shut && Vector3.Distance(d.Point, me.Chest) < 1.5f && Vector3.Dot(d.Point - me.Chest, dir) > 0) { Look(d.Point); if (me.Target == d) { if (Time.time > pressAt + 0.7f) { pressAt = Time.time; c.use = c.useHeld = true; } } c.move *= 0.4f; }
            if (me.Suit.Value) return; if (Vector3.Distance(pos, lastAt) > 0.5f) { lastAt = pos; stuck = 0; } else stuck += Time.deltaTime; if (stuck > 2.5f) { sideUntil = Time.time + 0.7f; stuck = 0; side = -side; if (Time.time > saidAt) { saidAt = Time.time + 10f; Log("STUCK at " + pos.ToString("0.00") + " on the way to " + to.ToString("0.0") + ", " + doing); } } if (Time.time < sideUntil) { c.move = new Vector2(side, -0.3f); c.jump = Time.frameCount % 30 == 0; } if (!me.Torch.Value && !g.Power.Value && Time.frameCount % 60 == 0) c.light = true; if (me.Torch.Value && !g.hush.Away && Time.frameCount % 60 == 0) c.light = true;
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0, v.z);

        // Whoever climbs into a cupboard while he looks gets pulled out again. So: run past it to the next one until he has lost sight.
        readonly HashSet<Hide> seenAt = new HashSet<Hide>(); float lastSaw = -9;
        void Flee(Hush h, float d)
        {
            if (hide == null || Time.time > hideUntil) { hide = null; float best = -99; foreach (var q in Hide.All) { if (q.hook || q is Strap || seenAt.Contains(q) || q.Who.Value != ulong.MaxValue) continue; float mine = Map.Far(q.outside.position, me.transform.position), his = Map.Far(q.outside.position, h.transform.position); float s = his - mine * 1.2f + (Map.Clear(h.transform.position + Vector3.up * 2f, q.outside.position + Vector3.up) ? -5f : 0f) - (Vector3.Dot((q.outside.position - me.transform.position).normalized, (h.transform.position - me.transform.position).normalized) > 0.5f ? 14f : 0f); if (s > best) { best = s; hide = q; } } hideUntil = Time.time + 9f; }
            if (hide == null) return; var to = hide.outside.position; if (Map.Far(to, me.transform.position) > 1.1f) { Go(to, 0.6f, true); c.run = true; return; } if (Time.time - lastSaw < 1.9f) { seenAt.Add(hide); hide = null; if (seenAt.Count > 6) seenAt.Clear(); return; } Look(hide.Point); if (me.Target == hide) { hideUntil = Time.time + 12f; Press(); }
        }
    }
}
