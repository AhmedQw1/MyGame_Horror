import {edit} from './rep.mjs';
edit('Scripts/PlayerAvatar.cs',[
[`        /// Your own computer moves you, so you never feel the distance to the host. The host only checks that nobody is faster than legs can be.
        /// The allowance grows while you stand still, so a line that stalls for a moment does not throw anybody back.
        /// </summary>
        bool Honest(float dt)
        {
            if (IsOwner || State.Value != Fate.Free || HiddenIn != null || Time.time < graceUntil) { stride_ = 24f; return true; } var step = transform.position - lastServerPos; step.y = 0; stride_ = Mathf.Min(24f, stride_ + 6.6f * dt) - step.magnitude; if (stride_ > 0) return true;
            Debug.LogWarning("[MonsterSuit] " + Called + " was too fast and is put back"); ServerMove(lastServerPos, transform.eulerAngles.y); return false;
        }
        float stride_ = 24f, graceUntil;
        /// <summary>The server puts you somewhere else.</summary>
        public void ServerMove(Vector3 to, float facing) { graceUntil = Time.time + 2.5f; MoveRpc(to, facing); }`,
`        /// Your own computer moves you, so you never feel the distance to the host. The host checks that nobody gets anywhere faster than legs could carry them,
        /// and somebody who comes out on the other side of a wall has to pay for the way around it.
        /// The allowance grows while you stand still, so a line that stalls for a moment does not throw anybody back.
        /// Whoever is put back can use nothing until their game has really gone there.
        /// </summary>
        bool Honest(float dt)
        {
            var at = transform.position; if (IsOwner || State.Value != Fate.Free || HiddenIn != null || Time.time < graceUntil) { good = at; credit = 14f; astray = false; return true; }
            if (astray) { if ((at - good).sqrMagnitude < 4f) { astray = false; credit = 5f; return true; } if (Time.time > orderAgain) { orderAgain = Time.time + 1.5f; MoveRpc(good, transform.eulerAngles.y); } return false; }
            credit = Mathf.Min(18f, credit + 6.6f * dt); if (Time.time < checkAt) return true; checkAt = Time.time + 0.15f; float way = Way(good, at, out bool stuck); if (stuck) return true; if (way <= credit) { credit -= way; good = at; return true; }
            Debug.LogWarning("[MonsterSuit] " + Called + " was too fast and is put back"); astray = true; orderAgain = Time.time + 1.5f; MoveRpc(good, transform.eulerAngles.y); return false;
        }
        /// <summary>How far somebody had to walk from here to there. Stuck: they are inside something solid just now, for example a door that swings.</summary>
        static float Way(Vector3 a, Vector3 b, out bool stuck)
        {
            stuck = false; if (b.y < -6f) return float.MaxValue; var flat = b - a; flat.y = 0; float d = flat.magnitude; if (d < 0.05f || !Physics.Linecast(a + Vector3.up * 1.2f, b + Vector3.up * 1.2f, 1, QueryTriggerInteraction.Ignore)) return d;
            if (Physics.CheckSphere(b + Vector3.up * 1.2f, 0.12f, 1, QueryTriggerInteraction.Ignore)) { stuck = d < 3f; return d; }
            if (!UnityEngine.AI.NavMesh.SamplePosition(a, out var from, 1.5f, UnityEngine.AI.NavMesh.AllAreas) || !UnityEngine.AI.NavMesh.SamplePosition(b, out var to, 1.5f, UnityEngine.AI.NavMesh.AllAreas)) return d;
            path ??= new UnityEngine.AI.NavMeshPath(); if (!UnityEngine.AI.NavMesh.CalculatePath(from.position, to.position, UnityEngine.AI.NavMesh.AllAreas, path) || path.status != UnityEngine.AI.NavMeshPathStatus.PathComplete) return d;
            float sum = 0; var c = path.corners; for (int i = 1; i < c.Length; i++) sum += Vector3.Distance(c[i - 1], c[i]); return Mathf.Max(d, sum - 2f);
        }
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] static UnityEngine.AI.NavMeshPath path;
        Vector3 good; float credit = 14f, graceUntil, checkAt, orderAgain; bool astray;
        /// <summary>The server puts you somewhere else.</summary>
        public void ServerMove(Vector3 to, float facing) { graceUntil = Time.time + 2.5f; MoveRpc(to, facing); }`],
[`(NetworkBehaviourReference what)
        {
            if (!what.TryGet(out Interactable it) || !CanUse(it)`,`(NetworkBehaviourReference what)
        {
            if (astray || !what.TryGet(out Interactable it) || !CanUse(it)`],
[`if (it != null && IsSpawned && CanUse(it)) it.ServerUse(this); }`,`if (it != null && IsSpawned && !astray && CanUse(it)) it.ServerUse(this); }`],
[`void DropRpc() { if (Big != null) Big`,`void DropRpc() { if (Big != null && !astray) Big`],
]);
