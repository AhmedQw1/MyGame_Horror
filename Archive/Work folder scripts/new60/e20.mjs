import fs from 'fs'; import {ed} from '../after50/ed.mjs'
ed('Scripts/Keys.cs',[[`        public static string Show(InputAction a, int index = -1)
        {
            if (index < 0) index = Pad && a.bindings.Count > 1 && !a.bindings[0].isComposite ? 1 : 0;`,`        public static string Show(InputAction a, int index = -1)
        {
            if (index < 0) index = Pad && a.bindings.Count > 1 && !a.bindings[0].isComposite ? 1 : 0;
            // Asking Unity for the name of a key takes half a millisecond, and the texts on the screen ask in every frame.
            if (Time.unscaledTime > namesUntil || Time.unscaledTime < namesUntil - 5f) { names.Clear(); namesUntil = Time.unscaledTime + 5f; } if (names.TryGetValue((a, index), out var known)) return known; return names[(a, index)] = Name(a, index);
        }
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] static readonly System.Collections.Generic.Dictionary<(InputAction, int), string> names = new System.Collections.Generic.Dictionary<(InputAction, int), string>(); [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] static float namesUntil;
        static string Name(InputAction a, int index)
        {`],[`public static void Store() { `,`public static void Store() { names.Clear(); `]])
ed('Scripts/HudView.Goal.cs',[[` string suit = Keys.Show(Keys.Suit);
`,`
`]])
