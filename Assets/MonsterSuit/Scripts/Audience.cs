using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>The empty suits in the theater. They sit and watch the stage. Their heads turn, but never while you look.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Audience : NetworkBehaviour
    {
        public static Audience Instance { get; private set; }
        /// <summary>One guest for each seat: the whole figure, and its head.</summary>
        public GameObject[] guests; public Transform[] heads; public Transform stage;
        /// <summary>One bit for each seat that is taken.</summary>
        public readonly NetworkVariable<ulong> Seated = new NetworkVariable<ulong>();
        /// <summary>0 they are curious, 1 they watch the show.</summary>
        public readonly NetworkVariable<byte> Mood_ = new NetworkVariable<byte>();
        float[] stare; int turn; float quiet; void Awake() => stare = new float[guests.Length];
        void OnEnable() => Instance = this; void OnDisable() { if (Instance == this) Instance = null; }
        public override void OnNetworkSpawn() { Seated.OnValueChanged += (_, _) => Show(); Show(); foreach (var g in guests) Sight.Add(g.transform); }
        void Show() { for (int i = 0; i < guests.Length; i++) guests[i].SetActive((Seated.Value >> i & 1) != 0); }
        public bool Here(int seat) => (Seated.Value >> seat & 1) != 0;

        /// <summary>Server: so many of them sit down, by chance. The seats in "must" are always taken.</summary>
        public void ServerSeat(int count, ulong must = 0, ulong free = 0) { ulong s = must & ~free; int have = 0; for (int i = 0; i < guests.Length; i++) if ((s >> i & 1) != 0) have++; for (int tries = 0; have < count && tries < 900; tries++) { int k = Random.Range(0, guests.Length); if (((s | free) >> k & 1) != 0) continue; s |= 1ul << k; have++; } Seated.Value = s; }

        /// <summary>For a few seconds this head and the ones next to it look at a place, whoever watches them.</summary>
        public void Alarm(int seat, float seconds) { var p = guests[seat].transform.position; for (int i = 0; i < guests.Length; i++) if (Vector3.Distance(guests[i].transform.position, p) < 1.6f) stare[i] = Time.time + seconds * (i == seat ? 1f : Random.Range(0.5f, 0.9f)); }
        public void AlarmAll(float seconds) { for (int i = 0; i < stare.Length; i++) stare[i] = Time.time + seconds * Random.Range(0.7f, 1f); }

        void Update()
        {
            if (!IsSpawned || Seated.Value == 0) return; var me = PlayerAvatar.Local; var cam = Camera.main; if (me == null || cam == null || Vector3.Distance(cam.transform.position, stage.position) > 30f) return; var eyes = cam.transform.position; var ahead = cam.transform.forward;
            // A few of them each frame. That is more than enough for heads that move only behind your back.
            for (int n = 0; n < 8; n++)
            {
                turn = (turn + 1) % guests.Length; if (!guests[turn].activeSelf) continue; var h = heads[turn]; bool must = Time.time < stare[turn]; var to = h.position - eyes; float far = to.magnitude; bool seen = Vector3.Angle(ahead, to) < cam.fieldOfView * 0.82f; if (seen && !must) continue;
                var at = Mood_.Value == 1 ? stage.position : must || far < 15f ? eyes : stage.position; var flat = guests[turn].transform.InverseTransformPoint(at) - guests[turn].transform.InverseTransformPoint(h.position); float yaw = Mathf.Clamp(Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg, -118f, 118f), pitch = Mathf.Clamp(-Mathf.Atan2(flat.y, new Vector2(flat.x, flat.z).magnitude) * Mathf.Rad2Deg, -30f, 20f); var want = Quaternion.Euler(pitch, yaw, (turn * 37 % 11 - 5) * 1.4f);
                float off = Quaternion.Angle(h.localRotation, want); if (off < 4f) continue; h.localRotation = must && seen ? Quaternion.RotateTowards(h.localRotation, want, 26f) : want; if (off > 40f && far < 7f && Time.time > quiet) { quiet = Time.time + 1.4f; Sfx.At("cloth", h.position, 0.5f, 0.7f); }
            }
        }
    }
}
