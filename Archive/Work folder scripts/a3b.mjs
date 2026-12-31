import fs from 'fs';const C='proj/Assets/MonsterSuit/Scripts/';let p,f;
const open=n=>{f=n;p=fs.readFileSync(C+n+'.cs','utf8')},save=()=>fs.writeFileSync(C+f+'.cs',p);
const r=(x,y)=>{if(!p.includes(x))throw f+' miss '+x;p=p.replace(x,()=>y)};
const cut=(a,b,by)=>{const i=p.indexOf(a),j=p.indexOf(b,i+1);if(i<0||j<0)throw f+' cut '+a;p=p.slice(0,i)+by+p.slice(j)};
open('Guest');r('            if (!IsSpawned) return;','            if (!IsSpawned || OutOfPlay) return;');
cut('        public void ServerReset()','        // Any friend',`        /// <summary>Moves the guest to where this level starts. The floor may have been rebuilt, so the agent has to step off and on.</summary>
        public void ServerMove(Vector3 to)
        {
            agent.enabled = false;
            home = to;
            transform.position = last = to;
            GetComponent<Unity.Netcode.Components.NetworkTransform>().Teleport(to, transform.rotation, transform.localScale);
            Feel(Mood.Calm, null);
            rest = kind == GuestKind.Moss ? 60f : 0f;
            stay = Random.Range(1f, 8f);
            agent.enabled = !OutOfPlay;
        }

`);
r('            agent.enabled = true;\n','            agent.enabled = !OutOfPlay;\n');
r('GameDirector.Instance.haunts;','GameDirector.Instance.OpenHaunts;');r('spots[Random.Range(0, Random.value < 0.6f ? Mathf.Min(6, spots.Length) : spots.Length)].position','spots[Random.Range(0, Random.value < 0.6f ? Mathf.Min(6, spots.Count) : spots.Count)]');
r('!(it is Guest g) || g == this','!(it is Guest g) || g == this || g.OutOfPlay');
save();

open('Hush');r('            if (now == Phase.Party) agent.Warp(home);\n            else agent.ResetPath();',`            if (now == Phase.Party) ServerMove(home);
            else agent.ResetPath();`);
r('        /// <summary>Something happened that he would notice.</summary>',`        /// <summary>Puts him at the start of this level. The floor may have been rebuilt, so the agent has to step off and on.</summary>
        public void ServerMove(Vector3 to)
        {
            home = to;
            agent.enabled = false;
            transform.position = lastPos = to;
            GetComponent<Unity.Netcode.Components.NetworkTransform>().Teleport(to, transform.rotation, transform.localScale);
            agent.enabled = true;
        }

        /// <summary>Something happened that he would notice.</summary>`);
r('gd.Hour < 10f','gd.Hour < gd.Now.roamsAt');r('gd.haunts[Random.Range(0, gd.haunts.Length)].position','gd.OpenHaunts[Random.Range(0, gd.OpenHaunts.Count)]');save();

open('PlayerAvatar');p=p.replace('Teleport(GameDirector.Instance.SpawnFor(Role.Value), 0f);','ToStart();');
r('        int FreeRole()','        /// <summary>To this level\'s start spot. Only the owner can move a player.</summary>\n        public void ToStart() => Teleport(GameDirector.Instance.SpawnFor(Role.Value), GameDirector.Instance.Now.spawnYaw);\n\n        int FreeRole()');
r('cabinets[Role.Value % 4].position','Cabinet(Role.Value)');r('if (it == this || !it.IsSpawned) continue;','if (it == this || !it.IsSpawned || it.OutOfPlay) continue;');
r('|| Gone || it == this ||','|| Gone || it == this || it.OutOfPlay ||');r('if (on && (Gone ||','if (on && (Gone || it.OutOfPlay ||');save();

open('GameDirector');
r('haunts, jarSpots;','haunts, jarSpots;\n        public Level[] levels;\n        public Barricade[] barricades;');
r('        /// <summary>The first ones lie around loose and move every night. The rest are in cases.</summary>','        /// <summary>Everything that can be carried. The first ones are jars that lie around loose and move every night.</summary>');
r('        public VanKey key;\n','');
r('        public readonly NetworkVariable<int> Delivered = new NetworkVariable<int>();\n','        public readonly NetworkVariable<int> LevelIndex = new NetworkVariable<int>();\n');
r('public const int JarsNeeded = 3, AlarmsForHunt = 4;\n        public const float HourLength = 400f, DoorsLockAt','/// <summary>The level the host picked in the menu.</summary>\n        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] public static int Chosen;\n        public const string SaveKey = "MonsterSuit.Level";\n        public const float DoorsLockAt');
r('EndLength = 14f;','EndLength = 12f;');
r('        AudioSource[] band;\n        AudioSource bell;','        AudioSource[] band;\n        AudioSource bell, chime;\n        int questsSeen;');
r('Mathf.Min(12f, 9f + Mathf.Max(0, (float)(NetworkManager.ServerTime.Time - NightStart.Value)) / HourLength)','Mathf.Min(12f, Now.startHour + Mathf.Max(0, (float)(NetworkManager.ServerTime.Time - NightStart.Value)) / Now.hourLength)');
r('        void Awake()',`        public Level Now => levels[Mathf.Clamp(IsSpawned ? LevelIndex.Value : Chosen, 0, levels.Length - 1)];
        public int QuestsLeft { get { int n = 0; foreach (var q in Now.quests) if (!q.Done) n++; return n; } }
        /// <summary>Where the party goes this level. The spots around its heart come first.</summary>
        public readonly List<Vector3> OpenHaunts = new List<Vector3>();
        public Vector3 Cabinet(int role) => cabinets[Now.cabinetSet * 4 + role % 4].position;

        void Awake()`);
r('            muffle = game','            chime = new GameObject("Chime").AddComponent<AudioSource>();\n            chime.transform.SetParent(transform, false);\n            chime.playOnAwake = false;\n            chime.spatialBlend = 0;\n            chime.pitch = 1.9f;\n            muffle = game');
r('            BuildNavMesh();\n        }','        }\n\n        /// <summary>Opens this level\'s rooms, boards up the rest and puts out its quest things. Runs on every computer.</summary>\n        void ApplyLevel()\n        {\n            var l = Now;\n            foreach (var b in barricades)\n            {\n                bool a = l.Open(b.roomA), c = l.Open(b.roomB);\n                b.boards.SetActive(a != c);\n                if (b.door != null) b.door.SetInPlay(a && c);\n            }\n            foreach (var it in Interactable.Everything)\n            {\n                if (it is PlayerAvatar || it is Door) continue;\n                if (it is Guest g) { int n = System.Array.IndexOf(guests, g); g.SetInPlay(n < l.guestSpots.Length && l.guestSpots[n] != Vector3.zero); }\n                else if (it is Crawlway w) w.SetInPlay(l.Open(Map.RoomName(w.outside.position)) && l.Open(Map.RoomName(w.other.outside.position)));\n                else if (it is Wardrobe || it is TreatPlate) it.SetInPlay(l.Open(Map.RoomName(it.transform.position)));\n                else it.SetInPlay(System.Array.IndexOf(l.things, it) >= 0);\n            }\n            OpenHaunts.Clear();\n            foreach (var h in haunts) if (l.Open(Map.RoomName(h.position))) OpenHaunts.Add(h.position);\n            OpenHaunts.Sort((a, b) => Map.Far(a, l.guestSpots[0]).CompareTo(Map.Far(b, l.guestSpots[0])));\n            nav.Remove();\n            BuildNavMesh();\n            questsSeen = 0;\n            Debug.Log("[MonsterSuit] level " + (LevelIndex.Value + 1) + " " + l.title);\n        }');
r('            if (IsServer) { NightStart.Value = NetworkManager.ServerTime.Time; Set(Phase.Party); }','            if (IsServer) { LevelIndex.Value = Mathf.Clamp(Chosen, 0, levels.Length - 1); NightStart.Value = NetworkManager.ServerTime.Time; Set(Phase.Party); }\n            LevelIndex.OnValueChanged += (_, __) => ApplyLevel();\n            ApplyLevel();\n            if (PlayerAvatar.Local != null) PlayerAvatar.Local.ToStart();');
r('State.OnValueChanged += (_, now) => Debug.Log("[MonsterSuit] phase " + now);','State.OnValueChanged += (_, now) =>\n            {\n                Debug.Log("[MonsterSuit] phase " + now);\n                // Everyone in the crew keeps the progress, not only the host.\n                if (now == Phase.Ended && Saved.Value > 0) PlayerPrefs.SetInt(SaveKey, Mathf.Max(PlayerPrefs.GetInt(SaveKey), Mathf.Min(LevelIndex.Value + 1, levels.Length - 1)));\n            };');
r('{ if (IsServer) ShuffleJars(); }','{ if (IsServer) ServerSetUp(); }');
r('>= AlarmsForHunt','>= Now.alarms');r('- (hour - 9f) * HourLength;','- (hour - Now.startHour) * Now.hourLength;');
r('foreach (var z in exitZones)\n                if (','foreach (var z in exitZones)\n                if (Now.Open(Map.RoomName(z.center)) && ');
r('            rung = hour;','            rung = hour;\n            int done = Now.quests.Length - QuestsLeft;\n            if (done > questsSeen) chime.PlayOneShot(Synth.Bell, 0.35f);\n            questsSeen = done;');
r('it is Door d && !d.Locked.Value)','it is Door d && !d.OutOfPlay && !d.Locked.Value)');
cut('        void ShuffleJars()','        public Vector3 SpawnFor',`        /// <summary>Puts everything back to the start of the current level.</summary>
        void ServerSetUp()
        {
            foreach (var it in Interactable.Everything)
            {
                if (it is Door d) { d.Locked.Value = false; d.Open.Value = !d.OutOfPlay; }
                else it.ServerReset();
            }
            var free = new List<Vector3>();
            foreach (var s in jarSpots) if (Now.Open(Map.RoomName(s.position))) free.Insert(Random.Range(0, free.Count + 1), s.position);
            for (int i = 0; i < looseJars; i++) if (!jars[i].OutOfPlay) jars[i].ServerPlace(free[i % free.Count]);
            for (int i = 0; i < guests.Length; i++) guests[i].ServerMove(guests[i].OutOfPlay ? guests[i].transform.position : Now.guestSpots[i]);
            hush.ServerMove(Now.hushHome);
            dummy.Up.Value = false;
            Alarms.Value = 0;
            NightStart.Value = NetworkManager.ServerTime.Time;
        }

        void ResetNight()
        {
            // Someone got out, so the crew goes on to the next level.
            if (Saved.Value > 0) ServerLevel((LevelIndex.Value + 1) % levels.Length); else ServerLevel(LevelIndex.Value);
        }

        public void ServerLevel(int index)
        {
            LevelIndex.Value = index;
            foreach (var p in PlayerAvatar.Players)
            {
                p.Caught.Value = p.Escaped.Value = p.Hiding.Value = p.HasTreat.Value = false;
                p.Suit.Value = 1f;
                p.ServerDoubt(-9f);
                p.TeleportRpc(SpawnFor(p.Role.Value), Now.spawnYaw);
            }
            ServerSetUp();
            Set(Phase.Party);
        }

`);
r('public Vector3 SpawnFor(int role) => spawns[role % spawns.Length].position;','public Vector3 SpawnFor(int role) => Now.spawn + Quaternion.Euler(0, Now.spawnYaw, 0) * new Vector3(role % 2 == 0 ? -0.7f : 0.7f, 0.05f, role < 2 ? 0.6f : -0.6f);');
r('                roomLights[i].intensity = baseIntensity[i] * k;','                roomLights[i].intensity = baseIntensity[i] * k * (i % 3 == 0 ? 1f : Now.light);');
r('roomLights[i].enabled = here && k > 0.01f;','roomLights[i].enabled = here && k > 0.01f && (open || Now.Open(rooms[i]));');
r('            baseIntensity = new float[roomLights.Length];','            baseIntensity = new float[roomLights.Length];\n            rooms = new string[roomLights.Length];\n            for (int i = 0; i < rooms.Length; i++) rooms[i] = Map.RoomName(roomLights[i].transform.position - Vector3.up);');r('        float[] baseIntensity;','        float[] baseIntensity;\n        string[] rooms;');
r('? new Color(0.16f, 0.13f, 0.12f)','? new Color(0.16f, 0.13f, 0.12f) * Mathf.Lerp(0.4f, 1f, Now.light)');
p=p.replace('spawns, cabinets','cabinets');
p=p.replace('Mathf.Abs(at.x) < 14f && at.z > -10f && at.z < 12f && at.y > 0','Mathf.Abs(at.x) < 14f && at.z > -10f && at.z < 12f && at.y > 0');save();
