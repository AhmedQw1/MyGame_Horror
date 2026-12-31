import fs from 'fs';let p,f;const open=n=>{f='proj/Assets/MonsterSuit/'+n;p=fs.readFileSync(f,'utf8')},save=()=>fs.writeFileSync(f,p);
const r=(x,y)=>{if(!p.includes(x))throw f+' miss '+x;p=p.replace(x,()=>y)};
open('Scripts/GameDirector.cs');
r('                    default: k = 1f; break;',`                    default:
                        // Lamps burn low where he walks. Whoever watches the light knows before they see him.
                        k = 1f;
                        float d = State.Value == Phase.Party ? Map.Far(at, hush.transform.position + Vector3.up * (at.y - hush.transform.position.y)) : 99f;
                        if (d < 6.5f && Map.Floor(at.y - 1f) == Map.Floor(hush.transform.position.y)) k = Mathf.Lerp(0.22f + 0.2f * Mathf.PerlinNoise(Time.time * 7f, i), 1f, d / 6.5f);
                        break;`);
r('            UpdateMusic();\n',`            UpdateMusic();
            HouseSounds();
`);
r('        void UpdateMusic()',`        /// <summary>An old house is never quite silent. Something creaks behind you, never close and never twice the same.</summary>
        void HouseSounds()
        {
            if ((creakIn -= Time.deltaTime) > 0) return;
            bool tense = State.Value == Phase.Hunt || State.Value == Phase.Quiet;
            creakIn = Random.Range(tense ? 7f : 18f, tense ? 16f : 40f);
            var me = PlayerAvatar.Local;
            if (me == null || State.Value == Phase.Ended || State.Value == Phase.Blackout) return;
            var way = Quaternion.Euler(0, Random.Range(110f, 250f), 0) * me.transform.forward;
            house.transform.position = me.transform.position + way * Random.Range(7f, 13f) + Vector3.up * Random.Range(0f, 3f);
            house.pitch = Random.Range(0.55f, 0.95f);
            house.PlayOneShot(Random.value < 0.7f ? Synth.Creak : Synth.Thud, tense ? 0.55f : 0.28f);
        }

        void UpdateMusic()`);
r('        int questsSeen;','        AudioSource house;\n        float creakIn = 20f;\n        int questsSeen;');
r('            muffle = game','            house = Synth.Source(new GameObject("House sounds"), 24f);\n            muffle = game');save();
