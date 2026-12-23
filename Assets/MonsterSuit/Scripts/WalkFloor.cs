using UnityEngine;
using UnityEngine.AI;

namespace MonsterSuit
{
    /// <summary>Hands the ready-made walkable floor to the engine as soon as the map is there.</summary>
    [DefaultExecutionOrder(-200)]
    public class WalkFloor : MonoBehaviour
    {
        public NavMeshData data; NavMeshDataInstance floor;
        void OnEnable() => floor = NavMesh.AddNavMeshData(data);
        void OnDisable() => floor.Remove();
    }
}
