using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>The settings: graphics, sound, controls and play. Every change works at once, and every line says what it does.</summary>
    public class SettingsView
    {
        public readonly VisualElement Root; readonly VisualElement tabs, side; readonly ScrollView list; readonly Label title, text, speed, foot; readonly List<Action> refresh = new List<Action>(); readonly List<Button> tab = new List<Button>(); int page; InputActionRebindingExtensions.RebindingOperation waiting; float fps, fpsAt; int frames;
        static OptionData O => Options.Now;
        static readonly string[] pages = { "Graphics", "Sound", "Controls", "Gameplay", "Friends" };
        public bool Waiting => waiting != null || Time.unscaledTime < quietUntil; float quietUntil;

        public SettingsView(VisualElement parent, Action back)
        {
            Root = Ui.Box(parent, "all page", PickingMode.Position); var head = Ui.Box(Root, "pagehead"); Ui.Text(head, "Settings", "h1"); speed = Ui.Text(head, "", "dim"); tabs = Ui.Box(Root, "tabs");
            for (int i = 0; i < pages.Length; i++) { int k = i; var b = new Button(() => { Sfx.Here("ui_press", 0.6f); Open(k); }) { text = pages[i] }; b.RemoveFromClassList("unity-button"); Ui.Classes(b, "tab"); tabs.Add(b); tab.Add(b); }
            var split = Ui.Box(Root, "split"); list = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden, mouseWheelScrollSize = 260 }; Ui.Classes(list, "list"); split.Add(list); side = Ui.Box(split, "side"); title = Ui.Text(side, "", "sidetitle"); text = Ui.Text(side, "", "sidetext");
            var bottom = Ui.Box(Root, "foot"); var left = Ui.Box(bottom, "row"); Ui.Small(left, "Back", back); Ui.Small(left, "Reset this page", () => { Options.Reset(page); Open(page); }); foot = Ui.Text(bottom, "", "dim"); Root.Show(false);
        }

        public void Open(int p)
        {
            page = p; for (int i = 0; i < tab.Count; i++) tab[i].EnableInClassList("on", i == p); list.Clear(); refresh.Clear(); Help(pages[p], ""); if (p == 0) Graphics(); else if (p == 1) Sound(); else if (p == 2) Controls(); else if (p == 3) Play(); else Mates(); foreach (var r in refresh) r(); list.scrollOffset = Vector2.zero; foot.Put(Keys.Pad ? "Left and right to change, B to go back" : "Arrow keys or mouse to change, Esc to go back");
        }
        public void Focus() { foreach (var e in list.Children()) if (e.focusable) { e.Focus(); return; } }
        public void Turn(int by) { Open((page + by + pages.Length) % pages.Length); Focus(); }
        void Help(string t, string s) { title.Put(t); text.Put(s); }

        /// <summary>Shows how fast the game runs right now, so nobody has to guess what a choice costs.</summary>
        public void Tick()
        {
            if (meter != null && page == 4) { float now = Voice.Me != null && Voice.Me.Open ? Voice.Me.Level : 0; meter.style.width = Length.Percent(now * 100); } frames++; if (Time.unscaledTime < fpsAt + 0.5f) return; fps = frames / (Time.unscaledTime - fpsAt); frames = 0; fpsAt = Time.unscaledTime; speed.Put(page == 0 ? Mathf.RoundToInt(fps) + " frames per second on " + SystemInfo.graphicsDeviceName.Replace(" with Max-Q Design", "") : "");
        }

        // ---------- building blocks ----------

        VisualElement Row(string name, string help)
        {
            var r = Ui.Box(list, "setrow", PickingMode.Position); r.focusable = true; Ui.Text(r, name, "setname"); void Say() { Help(name, help); } r.RegisterCallback<PointerEnterEvent>(_ => Say()); r.RegisterCallback<FocusEvent>(_ => { Say(); list.ScrollTo(r); Sfx.Here("ui_move", 0.3f); }); return r;
        }
        void Section(string name) => Ui.Text(list, name.ToUpperInvariant(), "section");
        void Changed() { Options.Touch(); foreach (var r in refresh) r(); }
        static void Sideways(VisualElement r, Action<int> step)
        {
            r.RegisterCallback<NavigationMoveEvent>(e => { int d = e.direction == NavigationMoveEvent.Direction.Left ? -1 : e.direction == NavigationMoveEvent.Direction.Right ? 1 : 0; if (d == 0) return; step(d); e.StopPropagation(); r.focusController?.IgnoreEvent(e); }); r.RegisterCallback<NavigationSubmitEvent>(e => { step(1); e.StopPropagation(); });
        }

        void Choice(string name, string help, Func<int> get, Action<int> set, params string[] names)
        {
            var r = Row(name, help); Label v = null; void Step(int d) { int n = Mathf.Clamp(get(), 0, names.Length - 1); set((n + d + names.Length) % names.Length); Sfx.Here("ui_move", 0.6f); Changed(); }
            Button Arrow(string s, int d) { var b = new Button(() => Step(d)) { text = s, focusable = false }; b.RemoveFromClassList("unity-button"); Ui.Classes(b, "arrow"); r.Add(b); return b; } Arrow("‹", -1); v = Ui.Text(r, "", "setval"); Arrow("›", 1); Sideways(r, Step); refresh.Add(() => v.Put(names[Mathf.Clamp(get(), 0, names.Length - 1)]));
        }
        void Switch(string name, string help, Func<bool> get, Action<bool> set) => Choice(name, help, () => get() ? 1 : 0, i => set(i == 1), "Off", "On");

        void Slider(string name, string help, Func<float> get, Action<float> set, float min, float max, float step, Func<float, string> show)
        {
            var r = Row(name, help); var bar = Ui.Box(r, "bar", PickingMode.Position); Ui.Box(bar, "barback"); var fill = Ui.Box(bar, "barfill"); var knob = Ui.Box(bar, "barknob"); var v = Ui.Text(r, "", "barval"); bool drag = false;
            void To(float x) { set(Mathf.Round(Mathf.Lerp(min, max, Mathf.Clamp01(x / Mathf.Max(1, bar.resolvedStyle.width))) / step) * step); Changed(); } bar.RegisterCallback<PointerDownEvent>(e => { drag = true; bar.CapturePointer(e.pointerId); To(e.localPosition.x); }); bar.RegisterCallback<PointerMoveEvent>(e => { if (drag) To(e.localPosition.x); }); bar.RegisterCallback<PointerUpEvent>(e => { drag = false; bar.ReleasePointer(e.pointerId); Sfx.Here("ui_move", 0.6f); });
            Sideways(r, d => { set(Mathf.Clamp(get() + d * Mathf.Max(step, (max - min) / 20f), min, max)); Changed(); }); refresh.Add(() => { float u = Mathf.InverseLerp(min, max, get()); fill.style.width = Length.Percent(u * 100); fill.style.top = 15; knob.style.left = Length.Percent(u * 100); knob.style.top = 4; v.Put(show(get())); });
        }
        static string Percent(float v) => Mathf.RoundToInt(v * 100) + "%";

        // ---------- pages ----------

        void Graphics()
        {
            void One(Action change) { change(); O.preset = 4; }
            Choice("Quality", "Sets everything below in one step. Medium is made for cards like a GTX 1650, High for an RTX 3060, Ultra for more than that.", () => O.preset, i => { if (i == 4) O.preset = 4; else Options.Preset(O, i); }, "Low", "Medium", "High", "Ultra", "My own");
            Section("Screen"); Choice("Display", "Borderless changes to other programs fastest.", () => O.window, i => O.window = i, "Borderless", "Full screen", "Window");
            var sizes = Screen.resolutions.Select(r => (r.width, r.height)).Distinct().Where(r => r.width >= 1024).OrderBy(r => r.width * r.height).ToList(); var names = new List<string> { "Same as the screen" }; names.AddRange(sizes.Select(r => r.width + " × " + r.height)); Choice("Resolution", "Lower is faster and softer. Try \"Picture scale\" first, menus and text stay sharp with it.", () => sizes.IndexOf((O.width, O.height)) + 1, i => { O.width = i == 0 ? 0 : sizes[i - 1].width; O.height = i == 0 ? 0 : sizes[i - 1].height; }, names.ToArray());
            Switch("V-Sync", "Stops the picture from tearing. Adds a tiny delay.", () => O.vsync, b => O.vsync = b); int[] limits = { 0, 30, 60, 75, 90, 120, 144, 165, 240 }; Choice("Frame limit", "Only works with V-Sync off. A limit keeps a laptop cool and quiet.", () => Mathf.Max(0, Array.IndexOf(limits, O.frames)), i => O.frames = limits[i], limits.Select(l => l == 0 ? "None" : l.ToString()).ToArray());
            Slider("Brightness", "Dark corners should be almost black, but you should still see that something is there.", () => O.brightness, v => O.brightness = v, 0, 1, 0.01f, Percent); Slider("Field of view", "How wide you see. Wider can help against motion sickness and costs a little speed.", () => O.view, v => O.view = v, 60, 100, 1, v => Mathf.RoundToInt(v) + "°");
            Section("Details"); Slider("Picture scale", "Draws the world smaller and sharpens it again. The biggest single help on a slow card.", () => O.scale, v => One(() => O.scale = v), 0.5f, 1f, 0.01f, Percent); Choice("Upscaling", "How a smaller picture is made large again. FSR is sharp, STP is calmer in motion.", () => O.scaler, i => One(() => O.scaler = i), "Simple", "FSR", "STP");
            Choice("Edge smoothing", "FXAA is the fastest, SMAA is sharper, TAA is the calmest but a little soft.", () => O.smooth, i => One(() => O.smooth = i), "Off", "FXAA", "SMAA", "TAA"); Choice("Textures", "How sharp surfaces are up close. Costs graphics memory, not speed.", () => O.textures, i => One(() => O.textures = i), "Low", "Medium", "High"); Choice("Shadows", "How sharp shadows are and how many lamps cast them.", () => O.shadows, i => One(() => O.shadows = i), "Low", "Medium", "High", "Ultra");
            Choice("Fog and light beams", "Real fog that lamps, windows and flashlights shine through. Simple uses plain fog instead.", () => O.fog, i => One(() => O.fog = i), "Simple", "Medium", "High", "Ultra"); Choice("Reflections", "Wet floors mirror what you see. Rooms only is much cheaper.", () => O.mirrors, i => One(() => O.mirrors = i), "Rooms only", "On", "High"); Choice("Contact shadows", "Soft darkness where things touch. Makes rooms look solid.", () => O.contact, i => One(() => O.contact = i), "Off", "On", "High");
            Section("Taste"); Slider("Motion blur", "Off by default.", () => O.blur, v => O.blur = v, 0, 1, 0.05f, Percent); Slider("Film grain", "A little noise over the picture, like old film.", () => O.grain, v => O.grain = v, 0, 1, 0.05f, Percent);
        }

        void Sound()
        {
            Slider("Everything", "The volume of the whole game.", () => O.master, v => O.master = v, 0, 1, 0.01f, Percent);
            Section("Captions"); Switch("Captions for speech", "Writes down what the radio, Merry and your crew say.", () => O.captions, b => O.captions = b); Switch("Captions for sounds", "For players who cannot hear well. Writes down steps, doors and Mr. Hush, with an arrow to where it comes from, also through walls. That makes the game easier and less scary.", () => O.soundCaptions, b => O.soundCaptions = b);
            Section("Mix"); Slider("Effects", "Steps, doors, machines.", () => O.effects, v => O.effects = v, 0, 1, 0.01f, Percent); Slider("Monsters", "Mr. Hush, the empty suits and the scares. You need to hear him coming, so do not turn this off.", () => O.monsters, v => O.monsters = v, 0, 1, 0.01f, Percent); Slider("Factory", "The building itself: wind, pipes, the rail. Also what you hear in the menu.", () => O.ambience, v => O.ambience = v, 0, 1, 0.01f, Percent); Slider("Music", "The low tone when something is near, and the end of a night.", () => O.music, v => O.music = v, 0, 1, 0.01f, Percent);
            Section("More"); Switch("Quiet in the background", "No sound while you look at another window.", () => O.quietAway, b => O.quietAway = b); Switch("Mr. Hush hears me during a check", "Only how loud you are, and only while your voice goes out to your friends. He looks at you a little longer then. Nothing is recorded.", () => O.hushHears, b => O.hushHears = b);
        }

        void Controls()
        {
            Slider("Mouse speed", "How far you turn when you move the mouse.", () => O.mouse, v => O.mouse = v, 0, 1, 0.01f, Percent); Slider("Stick speed", "For a gamepad.", () => O.stick, v => O.stick = v, 0, 1, 0.01f, Percent); Switch("Invert up and down", "Push the mouse or stick forward to look down.", () => O.invert, b => O.invert = b); Choice("Run", "Hold the key while you run, or press it once to keep running.", () => O.holdRun ? 0 : 1, i => O.holdRun = i == 0, "Hold the key", "Press once"); Choice("Crouch", "Hold the key while you crouch, or press it once to stay down.", () => O.holdCrouch ? 0 : 1, i => O.holdCrouch = i == 0, "Hold the key", "Press once"); Switch("Vibration", "Heartbeat and footsteps in the gamepad.", () => O.rumble, b => O.rumble = b);
            Section("Keys"); foreach (var q in Keys.List)
            {
                var k = q; var r = Row(k.title, "Press Enter or click a key, then press the new one. Esc cancels. If the key is taken, the two swap."); Button Make(int index, bool pad)
                {
                    var b = new Button { focusable = !pad && index >= 0 }; b.RemoveFromClassList("unity-button"); Ui.Classes(b, "keybtn"); r.Add(b); if (index < 0) { b.text = "Stick"; b.SetEnabled(false); return b; } refresh.Add(() => b.text = Keys.Show(k.action, index));
                    b.clicked += () => { if (Waiting) return; b.text = "Press a key"; b.AddToClassList("wait"); waiting = Keys.Change(k.action, index, pad, () => { waiting = null; quietUntil = Time.unscaledTime + 0.25f; b.RemoveFromClassList("wait"); foreach (var f in refresh) f(); }); }; return b;
                }
                r.focusable = false; Make(k.key, false); Make(k.pad, true);
            }
        }

        VisualElement meter;
        void Mates()
        {
            meter = null; var r = Row("Your name", "Friends see this name. Up to 14 letters. Rude names are not shown."); r.focusable = false; var f = new TextField { value = O.name, maxLength = 14 }; Ui.Classes(f, "field"); r.Add(f); Voice.Watch(f); f.RegisterValueChangedCallback(e => { O.name = e.newValue; Options.Save(); }); f.RegisterCallback<FocusOutEvent>(_ => { string n = Names.Clean(f.value); if (n != f.value) f.value = n; Crew.Me.Rename(n); });
            Choice("Your color", "Cap, arm bands and your name. If somebody else in the room has it, you get the next one.", () => O.color, i => { O.color = i; Crew.Me.Paint(i); }, Crew.ColorNames);
            Section("Voice"); Choice("Your voice", "Friends hear you as far as a voice carries. " + Keys.Show(Keys.Talk) + " is the key, you can change it under Controls. Your microphone is only on while you are with others.", () => O.voice, i => O.voice = i, "Off", "Hold the key", "Always open"); Slider("Voices of friends", "How loud the others are. Use the list in the pause menu to mute only one of them.", () => O.voices, v => O.voices = v, 0, 1, 0.01f, Percent);
            var mics = new List<string> { "The one Windows uses" }; mics.AddRange(Microphone.devices); Choice("Microphone", "Which one to use.", () => Mathf.Max(0, mics.IndexOf(O.micName)), i => O.micName = i == 0 ? "" : mics[i], mics.Select(m => m.Length > 24 ? m.Substring(0, 23) + "…" : m).ToArray()); Slider("Microphone volume", "Raise it if friends say that you are too quiet.", () => O.mic, v => O.mic = v, 0, 1, 0.01f, Percent); Slider("Leave out quiet sounds", "Only for \"Always open\". Higher keeps out fans and keyboards, but may cut off a whisper.", () => O.gate, v => O.gate = v, 0, 1, 0.01f, Percent);
            var level = Row("You right now", "Moves while you speak. It only works while you are in a room with somebody."); level.focusable = false; var bar = Ui.Box(level, "bar"); Ui.Box(bar, "barback"); meter = Ui.Box(bar, "barfill"); meter.style.top = 15; meter.style.width = 0;
            Section("Invitations"); Switch("Links open the game", "Lets Windows start the game when you click an invitation that begins with monstersuit://. It writes one entry for your user into Windows, and switching it off removes it.", () => O.links, b => { O.links = b; Doorbell.Register(b); });
            Section("Blocked"); if (O.blocked.Count == 0) Ui.Text(list, "Nobody. Somebody you block cannot come into your rooms, and you never hear them.", "para").style.marginLeft = 18; foreach (var b in O.blocked.ToArray()) { var q = b; var row = Row(b.name, "Let this player back in."); row.focusable = false; Ui.Small(row, "Unblock", () => { O.blocked.Remove(q); Options.Touch(); Open(4); }); }
        }

        void Play()
        {
            Section("Your look"); Choice("On your head", "One new thing for every three golden buttons you find. The others see it.", () => Mathf.Clamp(O.wear, 0, 4), i => O.wear = Mathf.Min(i, ButtonQuest.Clothes), "Nothing", "Party hat", "Red nose", "Golden glasses", "Merry's crown"); Ui.Text(list, "Your collection:  " + Awards.Collection + ".", "para").style.marginLeft = 18;
            Section("Help"); Switch("Hints on Normal", "How to do a job when you see it for the first time, tips on two nights, and help when the crew is lost. Easy always has them, Hard never does. The goal, the work order and the map are always there.", () => O.help, b => O.help = b); Switch("Film marks", "A round mark in the corner of the picture tells you that he is coming, as in an old cinema. The quicker, the closer.", () => O.marks, b => O.marks = b); Choice("First lesson", "Shows the short lesson and all tips again, as on your first night.", () => O.taught ? 0 : 1, i => { if (i == 0) O.taught = true; else O.Forget(); }, "Seen", "Show again"); Switch("Dot in the middle", "Helps you aim, and helps against motion sickness.", () => O.dot, b => O.dot = b); Slider("Text size", "Hints, captions and your work order.", () => O.textSize, v => O.textSize = v, 0, 1, 0.05f, v => Mathf.RoundToInt(Mathf.Lerp(80, 140, v)) + "%"); Switch("Names on the dye pipes", "Writes the color on every valve, for players who do not see all colors.", () => O.dyeNames, b => O.dyeNames = b);
            Section("Comfort"); Slider("Head movement", "How much the picture moves while you walk.", () => O.bob, v => O.bob = v, 0, 1, 0.05f, Percent); Slider("Shaking", "How much fear and heavy steps shake the picture.", () => O.shake, v => O.shake = v, 0, 1, 0.05f, Percent); Switch("Calm lights", "No flicker and no flashes. Turn this on if flashing light is dangerous for you.", () => O.calmLights, b => O.calmLights = b); Switch("Softer scares", "Mr. Hush still catches you, but quieter and without the shaking.", () => O.softScares, b => O.softScares = b);
        }
    }
}
