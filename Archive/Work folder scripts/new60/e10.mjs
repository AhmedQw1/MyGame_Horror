import {ed} from '../after50/ed.mjs'
ed('Scripts/AutoTest.cs',[[`me.Inspected.Value = true; yield return new WaitForSecondsRealtime(0.5f); `,`for (float t0 = Time.time; Time.time < t0 + 0.6f;) { me.Inspected.Value = true; yield return null; } `]])
ed('Scripts/AutoTest.Things.cs',[[`yield return Take("merry_f",`,`yield return Take("mark_f", act.mark.position + new Vector3(0.5f, 1.7f, -1.7f), act.mark.position, 24); yield return Take("merry_f",`]])
ed('Scripts/HudView.cs',[[`bool lost = Rules.Help &&`,`if (me.State.Value != Fate.Free) on = false; bool lost = Rules.Help &&`]])
