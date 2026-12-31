using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The bus stop at the gate. Three costumes sit there and wait for a bus that comes at ten past six. On the way home there is one more for everybody you lost,
    /// with the name around the neck. They turn their heads, but never while you look at them.
    /// </summary>
    public class BusStop : MonoBehaviour
    {
        public Puppet[] waiting, late; public Lettering[] names; bool told, posed; ExitOrder exit;
        void OnEnable() { posed = told = false; foreach (var p in late) p.gameObject.SetActive(false); }
        void LateUpdate()
        {
            if (!posed) { posed = true; foreach (var p in waiting) p.Hold("sitting-idle", 0.5f); } var cam = Camera.main; if (cam == null) return;
            foreach (var p in waiting) Turn(p, cam.transform); foreach (var p in late) if (p.gameObject.activeSelf) Turn(p, cam.transform); if (told) return;
            if (exit == null) exit = FindAnyObjectByType<ExitOrder>(); if (exit == null || !exit.IsSpawned || !exit.Started) return; told = true; int k = 0;
            foreach (var p in PlayerAvatar.Players) { if (k >= late.Length || p.State.Value == Fate.Free || p.State.Value == Fate.Safe) continue; late[k].gameObject.SetActive(true); late[k].Hold("idle", 0.5f); names[k].Text = p.Called.ToUpperInvariant(); k++; }
        }
        static void Turn(Puppet p, Transform eye) { var at = p.transform.position + Vector3.up * 1.2f; if (Vector3.Angle(eye.forward, at - eye.position) > 42f) p.watch = eye.position; }
    }
}
