import {ed} from '../after50/ed.mjs'
ed('Scripts/AutoTest.cs',[[`var o = Options.Now; o.name =`,`if (Arg("-mstext") is { } big) Options.Now.textSize = float.Parse(big, CultureInfo.InvariantCulture); if (Arg("-mshints") == "0") Options.Now.help = false; if (Arg("-mspad") != null) { Keys.Always = true; } var o = Options.Now; o.name =`]])
