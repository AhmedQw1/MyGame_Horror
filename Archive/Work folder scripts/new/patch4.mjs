import fs from 'fs'; const f = process.argv[2] + '/Assets/MonsterSuit/Scripts/AutoTest.cs'; let s = fs.readFileSync(f, 'utf8').replace(/\r\n/g, '\n'); const r = (a, b) => { if (s.split(a).length !== 2) throw 'not once: ' + a; s = s.replace(a, () => b) };
r('            if (Arg("-msend") != null) StartCoroutine(Finish()); StartCoroutine(Report());', '            if (Arg("-mscalm") != null) StartCoroutine(Calm()); if (Arg("-msend") != null) StartCoroutine(Finish()); StartCoroutine(Report());');
r('        // ---------- the way to the job ----------\n', `        /// <summary>-mscalm 1: a night without him, to try the jobs. -msfast 2 lets the time run twice as fast.</summary>
        IEnumerator Calm()
        {
            while (g != null && g.State.Value != Phase.Night) yield return null; if (g == null) yield break; Time.timeScale = float.Parse(Arg("-msfast") ?? "1", CultureInfo.InvariantCulture); Log("CALM, time x" + Time.timeScale); while (g != null && g.State.Value == Phase.Night) { if (g.IsServer && Him != null && Him.gameObject.activeSelf) Him.gameObject.SetActive(false); me.SafeUntil = Time.time + 60f; yield return new WaitForSeconds(5f); }
        }

        // ---------- the way to the job ----------
`); fs.writeFileSync(f, s); console.log('ok');
