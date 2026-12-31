import fs from 'fs'; const d=process.argv[2]+'/proj/Assets/MonsterSuit/';
function edit(f,list){let s=fs.readFileSync(d+f,'utf8');for(const [a,b] of list){const n=s.split(a).length-1;if(n!==1)throw new Error(f+': '+n+' times: '+a.slice(0,90));s=s.replace(a,()=>b);}fs.writeFileSync(d+f,s);console.log('ok',f);}
edit('Scripts/Lift.cs',[
[` readonly List<Item> load = new List<Item>();`,` bool moved;`],
[`            if (!IsServer) return; load.Clear(); foreach (var i in Item.All) if (i.IsSpawned && !i.Held && Over(i.transform.position) && Mathf.Abs(i.transform.position.y - was) < 0.25f) load.Add(i); foreach (var i in load) i.transform.position += Vector3.up * step;`,
`            foreach (var i in Item.All) if (Lies(i, was)) i.transform.position += Vector3.up * step; moved = true;`],
[`if (hole.enabled != carve) hole.enabled = carve; if (step == 0) return;`,`if (hole.enabled != carve) hole.enabled = carve;
            if (step == 0) { if (IsServer && moved && !Moves) { moved = false; foreach (var i in Item.All) if (Lies(i, shown)) i.Rest.Value = i.transform.position; } return; }`],
[`        void Show() {`,`        /// <summary>Things that were dropped on the lift ride along. The host writes down where they are when it stops.</summary>
        bool Lies(Item i, float y) => i.IsSpawned && !i.Gone.Value && i.Holder.Value == ulong.MaxValue && Over(i.transform.position) && Mathf.Abs(i.transform.position.y - y) < 0.25f;
        void Show() {`],
]);
edit('Scripts/Rail.cs',[]);
let r=fs.readFileSync(d+'Scripts/Rail.cs','utf8'); console.log(r.match(/.*Fast.*/g).join('\n'));
edit('Scripts/PlayerAvatar.cs',[
[`body.isGrounded && transform.position.y > -3f) stood`,`body.isGrounded && transform.position.y > -3.6f) stood`],
[`            Dress(c, dt); bool crouch =`,`            if (carried != null) { Ridden(dt); return; }
            Dress(c, dt); bool crouch =`],
[`        /// <summary>Hold the suit key. It takes a moment`,`        // ---------- carried by something: the slide, for now ----------

        System.Func<float, (Vector3 at, Vector3 dir)> carried; System.Action landed; float carriedAt, carriedFor;
        public bool Carried => carried != null;
        /// <summary>The server allows somebody to go faster than legs could carry them for a moment. Nobody can grab them on the way.</summary>
        public void ServerCarry(float seconds) { graceUntil = Time.time + seconds + 3f; SafeUntil = Mathf.Max(SafeUntil, Time.time + seconds + 0.5f); }
        /// <summary>Something moves you along a line, and you can only look around. Only on your own computer.</summary>
        public void Carry(System.Func<float, (Vector3, Vector3)> way, float seconds, System.Action end) { carried = way; carriedAt = Time.time; carriedFor = seconds; landed = end; body.enabled = false; Target = null; jolt = 1.5f; }
        void Ridden(float dt)
        {
            float t = Time.time - carriedAt; var (at, dir) = carried(Mathf.Min(t, carriedFor)); transform.position = at; float ease = 1f - Mathf.Exp(-4f * dt); yaw = Mathf.LerpAngle(yaw, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, ease); pitch = Mathf.Lerp(pitch, Mathf.Asin(-dir.y) * Mathf.Rad2Deg * 0.6f, ease); tilt = Mathf.Sin(t * 5f) * 5f; Busy.Value = false; Target = null;
            if (t >= carriedFor || State.Value != Fate.Free) { carried = null; tilt = 0; fall = -1.5f; body.enabled = State.Value == Fate.Free; jolt = 2.5f; lastPos = transform.position; if (State.Value == Fate.Free) landed?.Invoke(); }
            if (!scared) Look(dt, false, 0); Dread(dt);
        }
        /// <summary>Moves you along with the floor you stand on.</summary>
        public void Shift(Vector3 by) { if (body.enabled) body.Move(by); }

        /// <summary>Hold the suit key. It takes a moment`],
]);
