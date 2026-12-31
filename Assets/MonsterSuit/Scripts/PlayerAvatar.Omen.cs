using UnityEngine;
using UnityEngine.AI;

namespace MonsterSuit
{
    /// <summary>
    /// How you know that he is coming before you see him. The factory goes quiet, so his steps and his scissors are all that is left. And the night is an old film:
    /// a round mark burns in the corner of the picture, the sign for the man at the projector that the next reel is about to start. The closer he is, the quicker it comes back.
    /// Everything here is about the way he really has to walk, not about the straight line through a ceiling.
    /// </summary>
    public partial class PlayerAvatar
    {
        const float Heard = 24f, Beside = 4f;
        /// <summary>How many meters he has to walk to get to you.</summary>
        public float Path { get; private set; } = 99f;
        /// <summary>0 far away or not here, 1 right beside you.</summary>
        public float Near { get; private set; }
        /// <summary>How bright the mark burns right now, from 0 to 1, and which mark it is. No two look the same.</summary>
        public float Mark { get; private set; } public int Marks { get; private set; }
        float wayIn, markIn = 1f, markAge = 9f, listenIn, closing; int told; NavMeshPath route;

        static bool Same(Vector3 a, Vector3 b) => Mathf.Abs(a.y - b.y) < 1.6f;
        float WayFrom(Vector3 at)
        {
            float straight = Map.Far(at, transform.position); if (straight > Heard * 1.6f) return straight; route ??= new NavMeshPath(); if (!NavMesh.CalculatePath(Map.Ground(at), Map.Ground(transform.position), NavMesh.AllAreas, route) || route.status != NavMeshPathStatus.PathComplete) return straight;
            float sum = 0; var c = route.corners; for (int i = 1; i < c.Length; i++) sum += Vector3.Distance(c[i - 1], c[i]); return Mathf.Max(sum, Vector3.Distance(at, transform.position));
        }

        void Omen(float dt)
        {
            var h = Monster.Closest(transform.position); bool hunted = Monster.Hunted(this); wayIn -= dt;
            if (h == null) told = 0; if (h == null || Gone) { Path = 99f; closing = 0; } else if (wayIn <= 0) { wayIn = 0.35f; float was = Path; Path = WayFrom(h.transform.position); closing = was > 90f ? 1f : Mathf.Lerp(closing, (was - Path) / 0.35f, 0.4f); }
            Near = Mathf.MoveTowards(Near, Mathf.Clamp01((Heard - Path) / (Heard - Beside)), dt * 0.8f);

            // Once he runs after you there is nothing left to announce.
            markIn -= dt; markAge += dt; bool tell = Options.Now.marks && h is not Hush { State: { Value: Mood.Hang } } && (Rules.level == Level.Calm || told < 2) && Near > 0.03f && !hunted && !Inspected.Value && !scared && State.Value == Fate.Free && (closing > -0.25f || Path < 9f);
            if (tell && markIn <= 0) { markAge = 0; Marks++; told++; markIn = Mathf.Lerp(5.5f, 1.15f, Near); Sfx.Here("cue", Mathf.Lerp(0.4f, 0.9f, Near)); }
            if (Options.Now.calmLights) Mark = markAge < 1.1f ? Mathf.Sin(markAge / 1.1f * Mathf.PI) * 0.8f : 0f; else Mark = markAge < 0.22f || Near > 0.66f && markAge > 0.36f && markAge < 0.58f ? 1f : 0f;

            // Nobody should open a door and find him there without a chance to know it.
            listenIn -= dt; if (listenIn > 0 || h == null || h.Angry || HiddenIn != null || State.Value != Fate.Free || h is Hush { Rides: true }) return; listenIn = 0.2f; var ear = transform.position; var him = h.transform.position;
            foreach (var d in Door.All)
            {
                if (!d.Tight || !Same(d.transform.position, ear) || !Same(d.transform.position, him)) continue; var to = d.transform.position - ear; to.y = 0; var from = him - d.transform.position; from.y = 0; if (to.magnitude > 2.6f || from.magnitude > 3.6f || Vector3.Dot(d.transform.forward, to) * Vector3.Dot(d.transform.forward, from) <= 0) continue;
                d.Listen(); Sfx.At("hush_sniff", d.Point + from.normalized * 0.2f, 0.85f, 0.94f); listenIn = 2.4f; break;
            }
        }
    }
}
