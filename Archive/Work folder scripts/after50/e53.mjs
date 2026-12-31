import {ed} from './ed.mjs'
ed('Scripts/AutoTest.Views.cs',[
['Sfx.Played += Note; ear.Listen(secs);','Sfx.Played += Note; Log("LOOPS " + name + ": " + string.Join(", ", FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude).Where(a => a.isPlaying && a.volume > 0.005f && a.clip != null && !a.mute).Select(a => (a, d: Vector3.Distance(a.transform.position, cam.transform.position))).Where(q => q.a.spatialBlend < 0.5f || q.d < q.a.maxDistance).OrderByDescending(q => q.a.volume).Select(q => q.a.clip.name + " " + q.a.volume.ToString("0.00") + (q.a.spatialBlend < 0.5f ? "" : " at " + q.d.ToString("0") + " of " + q.a.maxDistance.ToString("0") + " m")))); ear.Listen(secs);'],
])
ed('Scripts/Places.cs',[
['if (under || (rare -= dt) > 0) return;','if (under || inside > 0.3f || (rare -= dt) > 0) return;'],
])
