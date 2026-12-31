import {ed} from './ed.mjs'
ed('Scripts/AutoTest.Views.cs',[
['yield return new WaitForSecondsRealtime(0.35f); if (Arg("-mscost") != null) yield return Cost(q[0]);','yield return new WaitForSecondsRealtime(0.35f); if (Arg("-mscost") != null) yield return Cost(q[0]); if (Arg("-mshear") != null) yield return Hear(cam, q[0]);'],
['        /// <summary>The player or Mr. Hush from close by, in the light of the hall.</summary>',`        /// <summary>-mshear 40: stands there for so long, writes down what you hear and names every single sound.</summary>
        IEnumerator Hear(Camera cam, string name)
        {
            var ear = cam.GetComponent<Ear>(); if (ear == null) { foreach (var l in FindObjectsByType<AudioListener>()) l.enabled = false; cam.gameObject.AddComponent<AudioListener>(); ear = cam.gameObject.AddComponent<Ear>(); } yield return new WaitForSecondsRealtime(2.5f); var said = new System.Collections.Generic.List<string>(); float secs = float.Parse(Arg("-mshear"), CultureInfo.InvariantCulture), began = Time.realtimeSinceStartup;
            void Note(string n) => said.Add((Time.realtimeSinceStartup - began).ToString("0") + "s " + n); Sfx.Played += Note; ear.Listen(secs); while (ear.Heard < secs - 0.1f && Time.realtimeSinceStartup - began < secs + 15f) yield return null; Sfx.Played -= Note; ear.Save(Path.Combine(Arg("-msshots"), name + ".wav")); Log("HEAR " + name + ": " + (said.Count == 0 ? "no single sound" : string.Join(", ", said)));
        }

        /// <summary>The player or Mr. Hush from close by, in the light of the hall.</summary>`]])
ed('Scripts/Sfx.cs',[
['        AudioSource Play(string name, Vector3? at, float volume, float pitch, float range)\n        {','        /// <summary>Tests listen here.</summary>\n        public static event Action<string> Played;\n\n        AudioSource Play(string name, Vector3? at, float volume, float pitch, float range)\n        {\n            Played?.Invoke(name);']])
