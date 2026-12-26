using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>One night in twenty somebody sits in the back of the car. When you look again, nobody does.</summary>
    public class Passenger : MonoBehaviour
    {
        public Puppet body; bool seen, gone; void Start() => body.gameObject.SetActive(false);
        void Update()
        {
            if (gone) return; var n = Nonsense.Me; var a = Arrival.Instance; var me = PlayerAvatar.Local; if (n == null || !n.IsSpawned || a == null || me == null) return; bool on = n.Tonight.Value == Nonsense.Night.Passenger && a.Riding && PlayerAvatar.Players.Count < 4; if (body.gameObject.activeSelf != on) { body.gameObject.SetActive(on); if (on) body.Hold("sitting-idle", 0.4f); } if (!on) { if (seen) gone = true; return; }
            var cam = Camera.main; if (cam == null) return; float off = Vector3.Angle(cam.transform.forward, body.transform.position + Vector3.up * 0.9f - cam.transform.position); body.watch = cam.transform.position; if (off < 38f) seen = true; else if (seen && off > 80f) { gone = true; body.gameObject.SetActive(false); Sfx.At("cloth", body.transform.position + Vector3.up, 0.8f, 0.8f); }
        }
    }
}
