import {ed} from '../after50/ed.mjs'
ed('Scripts/AutoTest.Things.cs',[[`const int size = 320;`,`const int size = 640;`]])
ed('Scripts/AutoTest.cs',[[`        IEnumerator States(Controls c)
        {
`,`        IEnumerator States(Controls c)
        {
            me.SafeUntil = Time.time + 9999f; `]])
