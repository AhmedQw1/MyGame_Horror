using UnityEngine;

namespace MonsterSuit
{
    /// <summary>
    /// The air outside. It drizzles on the road and in front of the factory, and it stops at the fence, as if the ground behind it were not under the same sky.
    /// The wind comes in gusts, an organ plays at a fairground that nobody can reach, and now and then a train passes that you never see.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Weather : MonoBehaviour
    {
        public Renderer rain; public Transform fair; AudioSource wind, wet, roof, organ; float much, train, hush, rushed; bool yard; MaterialPropertyBlock block; static readonly int Much = Shader.PropertyToID("_Much");
        public const float Fence = -36f;
        void Start()
        {
            Vector4 At(float s, float side) { var p = Road.At(s, out var q) + q * Vector3.right * side; var way = q * Vector3.forward; return new Vector4(p.x, p.z, way.x, way.z); } Shader.SetGlobalVectorArray("_RoofAt", new[] { At(Road.Tunnel, 0), At(246f, 9.4f) }); Shader.SetGlobalVectorArray("_RoofSize", new[] { new Vector4(Road.TunnelDeep, 4.95f, Road.At(Road.Tunnel, out _).y + 5.4f, 0), new Vector4(4.8f, 2.6f, Road.At(246f, out _).y + 3.8f, 0) });
            block = new MaterialPropertyBlock(); wind = Sfx.Endless(gameObject, "wind", 0f, 0f); wet = Sfx.Endless(gameObject, "rain", 0f, 0f); roof = Sfx.Endless(gameObject, "rain_roof", 0f, 0f); organ = Sfx.Endless(fair.gameObject, "organ", 0f, 0f); organ.pitch = 0.82f; var f = organ.gameObject.AddComponent<AudioLowPassFilter>(); f.cutoffFrequency = 620; train = 70 + Random.value * 60; rain.enabled = false;
        }
        void LateUpdate()
        {
            var cam = Camera.main; bool on = cam != null && OpenAir.On; var p = cam != null ? cam.transform.position : default; bool under = on && Sight.Roof(p); var me = PlayerAvatar.Local; bool car = me != null && me.Riding; float open = !on ? 0f : under ? 0.18f : car ? 0.45f : 1f;
            // The moment they drive in: the rain stays behind at the gate, and for half a minute nothing at all wants to be heard.
            var trip = Arrival.Instance; bool inside = trip != null && trip.IsSpawned && trip.Stage.Value == Trip.Yard && Van.Instance != null && Van.Instance.transform.position.z > Fence - 3f; if (inside && !yard) hush = 42f; yard = inside; hush = Mathf.Max(0, hush - Time.deltaTime); open *= Mathf.Lerp(1f, 0.1f, Mathf.Clamp01(hush / 14f)); if (hush > 0) train = Mathf.Max(train, 25f);
            float dry = on ? Road.Shelter(p) : 0f, want = on && !under ? Mathf.InverseLerp(Fence + 1f, Fence - 5f, p.z) * (1f - dry) : 0f; much = Mathf.MoveTowards(much, want, Time.deltaTime * (dry > 0 || rushed > 0 ? 5f : 0.7f)); rushed = dry > 0 ? 0.6f : rushed - Time.deltaTime; /* a roof stops the rain at once */ bool falls = much > 0.01f; if (rain.enabled != falls) rain.enabled = falls;
            if (falls) { rain.transform.position = p; block.SetFloat(Much, much); rain.SetPropertyBlock(block); }
            float g = Sway.Gust(Time.time); /* between trees one hears the trees, not the wind */ Sfx.Fade(wind, open * (on ? Mathf.Lerp(1f, 0.35f, Places.Forest(p)) : 1f) * (0.3f + 0.7f * g)); Sfx.Fade(wet, much * (car ? 0.25f : 0.5f)); Sfx.Fade(roof, car ? much * 0.8f : 0f);
            // You hear the fairground when the wind drops, and better behind the factory.
            Sfx.Fade(organ, open * (1f - g) * Mathf.InverseLerp(-60f, 10f, p.z) * 0.16f);
            if (on && (train -= Time.deltaTime) < 0) { train = 150 + Random.value * 120; if (!under) Sfx.At("train", p + new Vector3(18f, 3f, 34f), 0.55f, 1f, 120f); }
        }
    }
}
