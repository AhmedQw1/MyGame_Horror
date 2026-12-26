using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    public enum Blame : byte { Seen, Locker, Moved, NoAir, Dressed, Pattern, Car, Lost }

    /// <summary>
    /// Whatever hunts the crew on a map. Mr. Hush is one. The night, the players, the doors and the screens only know this class, so another monster needs
    /// its own class with its own mind and nothing else: it is found by itself, it is paced by the director, and every computer sees the same.
    /// Thinking happens only on the server. What the others have to see goes into network variables.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public abstract partial class Monster : NetworkBehaviour
    {
        public static readonly List<Monster> All = new List<Monster>();
        public Puppet puppet; public string called = "Mr. Hush";
        /// <summary>Who it is after, and who it is staring at without being sure.</summary>
        public readonly NetworkVariable<ulong> Prey = new NetworkVariable<ulong>(ulong.MaxValue), Stare = new NetworkVariable<ulong>(ulong.MaxValue);
        protected static GameDirector G => GameDirector.Instance;
        protected virtual void OnEnable() => All.Add(this);
        protected virtual void OnDisable() => All.Remove(this);

        // ---------- what everybody may ask ----------

        public Puppet Puppet => puppet;
        /// <summary>Not in the building.</summary>
        public abstract bool Away { get; }
        /// <summary>It knows that somebody is here and wants them.</summary>
        public abstract bool Angry { get; }
        public virtual bool Hunts(PlayerAvatar p) => Angry && Prey.Value == p.NetworkObjectId;
        public bool Near(Vector3 at, float d) => !Away && Vector3.Distance(at, transform.position) < d;
        /// <summary>The nearest one that is in the building, or null.</summary>
        public static Monster Closest(Vector3 at) { Monster best = null; float near = float.MaxValue; foreach (var m in All) { if (!m.IsSpawned || m.Away) continue; float d = (m.transform.position - at).sqrMagnitude; if (d < near) { near = d; best = m; } } return best; }
        public static bool Hunted(PlayerAvatar p) { foreach (var m in All) if (m.IsSpawned && m.Hunts(p)) return true; return false; }

        // ---------- what the director tells it (server) ----------

        /// <summary>Come to a rough area. When it leaves again it must call G.ServerLeft(this).</summary>
        public abstract void ServerCome(Vector3 near, float radius);
        public abstract void ServerSendAway();
        /// <summary>Look around somewhere else.</summary>
        public virtual void ServerArea(Vector3 at, float size) { }

        // ---------- what happens around it (server) ----------

        public virtual void ServerHear(Vector3 at, float range) { }
        /// <summary>Somebody opened a door. If it stands right behind it, both are surprised.</summary>
        public virtual void ServerDoor(Vector3 at) { }
        /// <summary>Somebody in a suit did something odd.</summary>
        public virtual void ServerDoubt(PlayerAvatar p, float amount) { }
        /// <summary>Somebody climbed into or out of a suit.</summary>
        public virtual void ServerDressed(PlayerAvatar p) { }
        public virtual void ServerWatchedHiding(PlayerAvatar p) { }
        /// <summary>Drags somebody out of a place that is no longer safe.</summary>
        public virtual void ServerPull(PlayerAvatar p) => p.ServerCatch(Blame.Car, this);
        /// <summary>For tests: go after this one now.</summary>
        public virtual void ServerHunt(PlayerAvatar p) { }
    }
}
