import fs from 'fs'; import {ed} from '../after50/ed.mjs'
ed('Scripts/Keys.cs',[[`                var g = Gamepad.current; if (g == null) return false;`,`                if (Always) return true; var g = Gamepad.current; if (g == null) return false;`],[`        public static bool Pad
`,`        internal static bool Always; // for the tests
        public static bool Pad
`]])
ed('Scripts/Screens.cs',[[`        void OnDestroy() { Session.Changed`,`        /// <summary>Everything that is written on the screen of the game right now, for the tests.</summary>
        internal string Words() { var s = new System.Text.StringBuilder(); void Go(VisualElement e) { if (e.resolvedStyle.display == DisplayStyle.None || e.resolvedStyle.opacity < 0.05f || e.resolvedStyle.visibility == Visibility.Hidden) return; if (e is Label { text: { Length: > 0 } } l) s.Append(l.text).Append(" | "); foreach (var c in e.Children()) Go(c); } Go(hud.Root); return s.ToString().Replace('\\n', '/'); }
        void OnDestroy() { Session.Changed`]])
ed('Scripts/AutoTest.Crew.cs',[[`                case "dump": Log(`,`                case "words": Log("WORDS " + Screens.Instance.Words()); break;
                case "out": foreach (var p in PlayerAvatar.Players) if (p.Number.Value == Whole(A(1), 0)) p.State.Value = Fate.Out; break;
                case "dump": Log(`]])
let f='ct/scenarios.mjs', t=fs.readFileSync(f,'utf8'); t=t.replace("  late:S(",`  clear:S('what the screen says to everybody: working, caught, joined late, out, on the way out',[
    H('open lan cap 4; wait players 3; inside; start; wait night; wait all; safe; clockin; still; wait 14; words; wait 1; skip 1; wait 11; words; catch 1; wait 2; words; wait 14; words; mark late; wait crew 4; wait all; wait 14; words; out 1; wait 5; words; skip 3; wait 4; words; wait 12; words; mark bye; wait 3; leave'),
    F('ali','join; ready; wait night; still; wait 33; words; wait 12; words; wait file bye 200; words; wait ending'),F('bea','join; ready; wait night; still; wait 33; words; wait file bye 200; words; wait ending'),F('cem','wait file late 200; join; wait night; still; wait 2; words; wait 8; words; wait file bye 200; words; wait ending')],{limit:300}),
  late:S(`); fs.writeFileSync(f,t)
