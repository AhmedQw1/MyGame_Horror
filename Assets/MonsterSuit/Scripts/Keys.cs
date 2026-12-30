using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MonsterSuit
{
    /// <summary>All controls in one place, for keyboard and gamepad. Every key can be changed in the settings.</summary>
    [NoAutoStaticsCleanup]
    public static class Keys
    {
        public static InputAction Move, Look, Run, Crouch, Jump, Use, Light, Suit, Order, Drop, Pause, Struggle, Talk;
        /// <summary>What the settings page lists: the action, its name, and which of its keys to change.</summary>
        public static readonly List<(InputAction action, string title, int key, int pad)> List = new List<(InputAction, string, int, int)>();
        static InputActionMap map;

        static Keys()
        {
            map = new InputActionMap("Game");
            Move = map.AddAction("Move", InputActionType.Value);
            Move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            Move.AddBinding("<Gamepad>/leftStick").WithProcessor("stickDeadzone(min=0.15)");
            Look = map.AddAction("Look", InputActionType.Value); Look.AddBinding("<Mouse>/delta");
            Row(Move, "Walk forward", 1, -1); Row(Move, "Walk back", 2, -1); Row(Move, "Walk left", 3, -1); Row(Move, "Walk right", 4, -1);
            Run = Button("Run", "<Keyboard>/leftShift", "<Gamepad>/leftStickPress", "Run");
            Crouch = Button("Crouch", "<Keyboard>/leftCtrl", "<Gamepad>/buttonEast", "Crouch");
            Jump = Button("Jump", "<Keyboard>/space", "<Gamepad>/buttonSouth", "Jump");
            Use = Button("Use", "<Keyboard>/e", "<Gamepad>/buttonWest", "Use, hold to work");
            Suit = Button("Suit", "<Keyboard>/g", "<Gamepad>/buttonNorth", "Suit on or off");
            Light = Button("Light", "<Keyboard>/f", "<Gamepad>/dpad/up", "Flashlight");
            Order = Button("Order", "<Keyboard>/tab", "<Gamepad>/dpad/down", "Look at the work order");
            Drop = Button("Drop", "<Keyboard>/q", "<Gamepad>/dpad/right", "Put down what you carry");
            Talk = Button("Talk", "<Keyboard>/v", "<Gamepad>/leftShoulder", "Talk to friends");
            Struggle = map.AddAction("Struggle", InputActionType.Button); Struggle.AddBinding("<Keyboard>/space"); Struggle.AddBinding("<Gamepad>/buttonSouth");
            Pause = map.AddAction("Pause", InputActionType.Button); Pause.AddBinding("<Keyboard>/escape"); Pause.AddBinding("<Gamepad>/start");
            Load(); map.Enable();
        }

        static void Row(InputAction a, string title, int key, int pad) => List.Add((a, title, key, pad));
        static InputAction Button(string name, string key, string pad, string title) { var a = map.AddAction(name, InputActionType.Button); a.AddBinding(key); a.AddBinding(pad); Row(a, title, 0, 1); return a; }

        public static void Load()
        {
            map.RemoveAllBindingOverrides();
            try { if (!string.IsNullOrEmpty(Options.Now.keys)) map.LoadBindingOverridesFromJson(Options.Now.keys); } catch (Exception e) { Debug.LogWarning("Saved keys were not readable. " + e.Message); }
        }
        public static void Store() { names.Clear(); Options.Now.keys = map.SaveBindingOverridesAsJson(); Options.Touch(); }

        /// <summary>True while the last thing touched was a gamepad, so prompts show the right button.</summary>
        internal static bool Always; // for the tests
        public static bool Pad
        {
            get
            {
                if (Always) return true; var g = Gamepad.current; if (g == null) return false;
                double k = Math.Max(Keyboard.current?.lastUpdateTime ?? 0, Mouse.current?.lastUpdateTime ?? 0); return g.lastUpdateTime > k;
            }
        }

        /// <summary>The key to show in a hint, such as E or Shift.</summary>
        public static string Show(InputAction a, int index = -1)
        {
            if (index < 0) index = Pad && a.bindings.Count > 1 && !a.bindings[0].isComposite ? 1 : 0;
            // Asking Unity for the name of a key takes half a millisecond, and the texts on the screen ask in every frame.
            if (Time.unscaledTime > namesUntil || Time.unscaledTime < namesUntil - 5f) { names.Clear(); namesUntil = Time.unscaledTime + 5f; } if (names.TryGetValue((a, index), out var known)) return known; return names[(a, index)] = Name(a, index);
        }
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] static readonly System.Collections.Generic.Dictionary<(InputAction, int), string> names = new System.Collections.Generic.Dictionary<(InputAction, int), string>(); [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] static float namesUntil;
        static string Name(InputAction a, int index)
        {
            if (a == Move && index == 0) { return a.GetBindingDisplayString(1) + a.GetBindingDisplayString(3) + a.GetBindingDisplayString(2) + a.GetBindingDisplayString(4); }
            string s = a.GetBindingDisplayString(index, InputBinding.DisplayStringOptions.DontIncludeInteractions);
            return s.Replace("Left Shift", "Shift").Replace("Left Control", "Ctrl").Replace("Left Ctrl", "Ctrl");
        }

        /// <summary>Waits for the next key press and gives it to this action. A key that another action used is swapped.</summary>
        public static InputActionRebindingExtensions.RebindingOperation Change(InputAction a, int index, bool pad, Action done)
        {
            string before = a.bindings[index].effectivePath; map.Disable();
            var op = a.PerformInteractiveRebinding(index).WithControlsExcluding("<Mouse>/position").WithControlsExcluding("<Mouse>/delta").WithControlsExcluding("<Pointer>/position").WithCancelingThrough("<Keyboard>/escape").OnMatchWaitForAnother(0.08f);
            op = pad ? op.WithControlsHavingToMatchPath("<Gamepad>") : op.WithControlsExcluding("<Gamepad>");
            void End(bool ok)
            {
                op.Dispose();
                if (ok)
                {
                    string now = a.bindings[index].effectivePath;
                    foreach (var r in List) { int i = pad ? r.pad : r.key; if (i >= 0 && !(r.action == a && i == index) && r.action.bindings[i].effectivePath == now) r.action.ApplyBindingOverride(i, before); }
                    Store();
                }
                map.Enable(); done();
            }
            op.OnComplete(_ => End(true)).OnCancel(_ => End(false)).Start(); return op;
        }

        /// <summary>How much you turn this frame, in degrees.</summary>
        public static Vector2 Turn(float dt)
        {
            var o = Options.Now; var v = Look.ReadValue<Vector2>() * Mathf.Lerp(0.02f, 0.18f, o.mouse);
            var g = Gamepad.current; if (g != null) { var s = g.rightStick.ReadValue(); float m = s.magnitude; if (m > 0.12f) v += s / m * Mathf.Pow(Mathf.InverseLerp(0.12f, 1f, m), 1.7f) * Mathf.Lerp(70f, 300f, o.stick) * dt; }
            if (o.invert) v.y = -v.y; return v;
        }

        static float rumbleUntil;
        public static void Rumble(float low, float high, float seconds)
        {
            var g = Gamepad.current; if (g == null || !Options.Now.rumble || !Pad) return;
            g.SetMotorSpeeds(low, high); rumbleUntil = Time.unscaledTime + seconds;
        }
        public static void Tick() { if (rumbleUntil > 0 && Time.unscaledTime > rumbleUntil) { rumbleUntil = 0; Gamepad.current?.ResetHaptics(); } }
    }
}
