import {ed} from '../after50/ed.mjs'
ed('Scripts/HudView.cs',[[`if (Chased || senseLoud && Time.time < senseUntil) {`,`if (Chased || Time.time < senseUntil) {`]])
ed('Scripts/HudView.Goal.cs',[[`bool senseLoud; void Say(string big, string small, float seconds, bool red) { senseLoud = red; `,`void Say(string big, string small, float seconds, bool red) { `]])
