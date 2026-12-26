using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace MonsterSuit
{
    /// <summary>Asking Gerald, after he has his hat.</summary>
    public class GeraldTalk : Interactable { public GeraldQuest quest; public Transform spot; public override Vector3 Point => spot.position; public override bool Bare => false; public override string Prompt(PlayerAvatar who) => quest.IsSpawned && quest.Done.Value ? "Ask Gerald where he is" : null; public override void ServerUse(PlayerAvatar who) => quest.ServerAsk(); }
}
