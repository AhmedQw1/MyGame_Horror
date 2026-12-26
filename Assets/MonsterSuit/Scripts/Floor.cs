using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MonsterSuit
{
    /// <summary>What one stands on, for the sound of steps. The builder writes it down for every quarter of a meter after it has drawn the map, see Editor/Floors.cs. A map without such a list sounds like stone.</summary>
    [NoAutoStaticsCleanup]
    public static class Floor
    {
        public enum Kind : byte { Stone, Wood, Metal, Soft, Tile, Gravel, Grass, Dirt }
        public const float Cell = 0.25f, X0 = -54f, Z0 = -37f; public const int Wide = 448, Deep = 416, Layers = 3;
        static byte[] kinds; static string of;

        /// <summary>The cellar, the ground, or upstairs.</summary>
        public static int Layer(float y) => y < -1.5f ? 0 : y < 2.6f ? 1 : 2;
        public static int Index(Vector3 p) { int x = Mathf.FloorToInt((p.x - X0) / Cell), z = Mathf.FloorToInt((p.z - Z0) / Cell); return x < 0 || z < 0 || x >= Wide || z >= Deep ? -1 : (Layer(p.y) * Deep + z) * Wide + x; }
        /// <summary>Two answers in one byte: the floor itself, and the highest thing on it that somebody could stand on.</summary>
        public static byte Pack(Kind low, Kind high) => (byte)((int)low | (int)high << 4);

        public static Kind At(Vector3 feet)
        {
            string map = SceneManager.GetActiveScene().name; if (map != of) { of = map; var t = Resources.Load<TextAsset>("Maps/" + map + " floor"); kinds = t != null ? t.bytes : null; }
            if (kinds == null) return Kind.Stone;
            if (feet.z < Z0 + 0.5f) { float s = Road.Near(feet), side = Mathf.Abs(Road.Side(feet, s)); return side < 3.4f ? Kind.Stone : side < 5f || s > Road.District ? Kind.Gravel : side < 7.5f ? Kind.Grass : Kind.Dirt; }
            int i = Index(feet + Vector3.up * 0.05f); if (i < 0) return Kind.Dirt; var r = Map.At(feet + Vector3.up); return (Kind)(feet.y - (r != null ? r.y : 0f) > 0.28f ? kinds[i] >> 4 : kinds[i] & 15);
        }
        /// <summary>The middle height each layer is looked at from, and the deepest point it writes down.</summary>
        public static float From(int layer) => layer == 0 ? -2.4f : layer == 1 ? 1.2f : 4.6f; public const float Under = 1.95f;
        /// <summary>Is something really there at this height, or only the box around a chair? A thing somebody puts down must not hang in the air.</summary>
        public static bool Rests(Vector3 at)
        {
            At(at); if (kinds == null || kinds.Length < 2 * Wide * Deep * Layers || at.z < Z0 + 0.5f) return true; var r = Map.At(at + Vector3.up * 0.4f); if (Mathf.Abs(at.y - (r != null ? r.y : 0f)) < 0.2f) return true;
            int i = Index(at); if (i < 0) return true; int h = kinds[Wide * Deep * Layers + i]; return h == 0 || Mathf.Abs(From(Layer(at.y)) - Under + (h - 1) * 0.01f - at.y) < 0.08f;
        }
        public static string Sound(Kind k) => k switch { Kind.Wood => "step_wood", Kind.Metal => "step_metal", Kind.Soft => "step_soft", Kind.Tile => "step_tile", Kind.Gravel => "step_gravel", Kind.Grass => "step_grass", Kind.Dirt => "step_dirt", _ => "step" };
    }
}
