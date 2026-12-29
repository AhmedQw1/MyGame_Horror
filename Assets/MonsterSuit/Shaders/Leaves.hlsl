// The wind, for everything that grows and is drawn in bulk. The same bend in every pass, or shadows and depth would not fit the picture.
#ifndef MONSTERSUIT_LEAVES
#define MONSTERSUIT_LEAVES
float4 _AirAbove, _AirBeside, _AirBelow; // light from the whole sky, set by OpenAir

#if defined(UNITY_PROCEDURAL_INSTANCING_ENABLED)
// The whole forest is drawn in a few orders. Each point of the big mesh knows which model it belongs to, and this list says which plants of that model are standing around you (see Woods.cs).
struct Plant { float4 at; float size; };
StructuredBuffer<Plant> _Plants; StructuredBuffer<uint2> _First; static uint _Which;
#define PLANTED , float which : TEXCOORD3
#define WHICH _Which = (uint)(which + 0.5)
void Planted()
{
#ifndef SHADER_STAGE_FRAGMENT
    #ifdef PLANTED_SHADOW
    uint first = _First[_Which].y;
    #else
    uint first = _First[_Which].x;
    #endif
    Plant p = _Plants[first + unity_InstanceID]; float s, c; sincos(p.at.w, s, c); float k = p.size, q = 1 / max(k, 0.0001);
    unity_ObjectToWorld = float4x4(c * k, 0, s * k, p.at.x, 0, k, 0, p.at.y, -s * k, 0, c * k, p.at.z, 0, 0, 0, 1);
    unity_WorldToObject = float4x4(c * q, 0, -s * q, (s * p.at.z - c * p.at.x) * q, 0, q, 0, -p.at.y * q, s * q, 0, c * q, (-s * p.at.x - c * p.at.z) * q, 0, 0, 0, 1);
#endif
}
#else
#define PLANTED
#define WHICH
#endif

float3 Foot() { return float3(UNITY_MATRIX_M._m03, UNITY_MATRIX_M._m13, UNITY_MATRIX_M._m23); }
float4 Windy(float4 p)
{
#if defined(UNITY_PROCEDURAL_INSTANCING_ENABLED)
    // Only what stands on its own. Roots and vines are part of a wall, those keep still.
    float3 foot = Foot(), w = mul(UNITY_MATRIX_M, float4(p.xyz, 1)).xyz; float h = max(0, w.y - foot.y), t = _Time.y, late = dot(foot.xz, float2(0.11, 0.17)); float2 out_ = w.xz - foot.xz; float r = saturate(length(out_) * 0.9);
    float gust = 0.5 + 0.5 * sin(t * 0.33 + dot(foot.xz, float2(0.021, 0.013))) * sin(t * 0.127 + 1.7);
    // A tree leans as a whole and its branches rock on their own, grass only nods.
    float lean = h < 2.2 ? h * 0.075 : 0.165 + (h - 2.2) * (h - 2.2) * 0.0006, beat = h < 2.2 ? 1.7 : 0.75; float3 o = float3(0.8, 0, 0.6) * lean * gust * (0.55 + 0.45 * sin(t * beat + late + w.x * 0.05));
    float rock = sin(t * 2.0 + late * 3 + w.y * 0.8 + out_.x * 1.3) * 0.030 * r * r * (0.35 + 0.65 * gust); o += float3(rock * 0.5, rock, rock * 0.4);
    p.xyz += mul((float3x3)UNITY_MATRIX_I_M, o * smoothstep(0, 0.25, h));
#endif
    return p;
}
#endif
