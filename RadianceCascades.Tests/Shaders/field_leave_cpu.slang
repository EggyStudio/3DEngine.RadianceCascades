// The march of rays given from the faces they leave, through the field's sheets and as the probes'
// rays are marched, over the cells given, one cascade of 32 cells of a quarter unit a side about
// the origin, every surface letting no light through, a thread a ray.
import rc_probes;

// Each cell's distance and the plane it keeps, four floats a cell, as the resolve wrote them.
RWStructuredBuffer<float> cells;

// Each ray's origin, way and most distance, eight floats, and what its marches give, eight floats,
// where the sheets' march from the origin meets a surface, where the sheets' leaving march meets
// one and its steps, and where the probes' leaving march ends, how and its steps.
RWStructuredBuffer<float> rays;
RWStructuredBuffer<float> hits;

static const int Size = 32;
static const float Cell = 0.25;

struct BuiltField : IProbeField
{
    int cascadeOf(float3 p, float margin)
    {
        float3 q = (p - corner()) / Cell;
        return all(q >= margin) && all(q <= float(Size) - margin) ? 0 : -1;
    }
    float3 corner() { return float3(-Size * Cell * 0.5); }
    float4 cornerAndCell(int cascade) { return float4(corner(), Cell); }
    int size() { return Size; }
    float4 cellAt(int cascade, int3 at)
    {
        int i = ((at.z * Size + at.y) * Size + at.x) * 4;
        return float4(cells[i], cells[i + 1], cells[i + 2], cells[i + 3]);
    }
    float4 between(int cascade, float3 at)
    {
        float3 q = at - 0.5;
        int3 base = int3(floor(q));
        float3 f = q - float3(base);
        float4 sum = float4(0.0);
        for (int corner = 0; corner < 8; corner++)
        {
            int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
            float3 lerps = lerp(1.0 - f, f, float3(offset));
            sum += cellAt(cascade, clamp(base + offset, int3(0), int3(Size - 1))) * (lerps.x * lerps.y * lerps.z);
        }
        return sum;
    }
    float3 secondAt(int cascade, int3 at) { return float3(0.0); }
    float3 hitLight(float3 place, float3 way, int cascade, int3 cell) { return float3(1.0); }
    float throughAt(int cascade, int3 cell) { return 0.0; }
};

// The count of a march's steps.
struct CountedSteps : IMarchSteps
{
    int taken;
    [mutating]
    void at(float t, float d)
    {
        taken++;
    }
};

[shader("compute")]
[numthreads(1, 1, 1)]
void test(uint3 id : SV_DispatchThreadID)
{
    BuiltField field;
    int i = int(id.x);
    if (i >= int(rays[0]))
        return;
    int at = 1 + i * 8;
    float3 origin = float3(rays[at], rays[at + 1], rays[at + 2]);
    float3 way = float3(rays[at + 3], rays[at + 4], rays[at + 5]);
    float end = rays[at + 6];
    hits[i * 8] = traceFieldSheets(field, origin, way, 0.0, end);
    CountedSteps sheets = { 0 };
    hits[i * 8 + 1] = traceLeavingSheets(field, origin, way, end, sheets);
    hits[i * 8 + 2] = float(sheets.taken);
    CountedSteps probes = { 0 };
    ProbeRay ray = traceLeavingRay(field, origin, way, end, uint(MarchSteps), probes);
    hits[i * 8 + 3] = ray.t;
    hits[i * 8 + 4] = float(ray.ended);
    hits[i * 8 + 5] = float(probes.taken);
}
