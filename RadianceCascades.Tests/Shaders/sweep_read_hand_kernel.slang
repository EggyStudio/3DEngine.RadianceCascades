// The light the sweep left, read onto pixels as an engine binds it on a device, about the normal a
// pixel is shaded with and about the way its view is mirrored along. Of the volume it takes the
// stops and the total alone (ISweepLight), beside the field's cells.
import rc_sweep;

// Each cell's distance and plane, and each cascade's corner and cell.
StructuredBuffer<float4> cells;
StructuredBuffer<float4> corners;
StructuredBuffer<uint> stops;
StructuredBuffer<uint> total;

// The eye, then each pixel's place, its face's normal and the one it is shaded with, and the light
// read there about each way with a 1 or a 0 beside it.
StructuredBuffer<float4> pixels;
RWStructuredBuffer<float4> drawn;
ConstantBuffer<SweepPass> pass;

struct BufferLight : ISweepLight
{
    uint stopsAt(int cell) { return stops[cell]; }
    uint totalAt(int at) { return total[at]; }
}

struct BufferField : IFieldVolume
{
    int cascadeOf(float3 p, float margin) { return pass.cascade; }
    float4 cornerAndCell(int cascade) { return corners[cascade]; }
    int size() { return pass.size; }
    float4 cellAt(int cascade, int3 at) { return cells[((cascade * pass.size + at.z) * pass.size + at.y) * pass.size + at.x]; }
    float4 between(int cascade, float3 at) { return cellAt(cascade, clamp(int3(floor(at)), int3(0), int3(pass.size - 1))); }
    float3 secondAt(int cascade, int3 at) { return float3(0.0); }
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID)
{
    BufferField field;
    BufferLight light;
    uint at = 1 + 3 * id.x;
    float3 eye = pixels[0].xyz;
    float3 place = pixels[at].xyz;
    float3 shaded = pixels[at + 2].xyz;
    float2x3 ways = float2x3(shaded, reflect(normalize(place - eye), shaded));
    float2x4 along = lightAlongBoth(field, light, pass, eye, place, pixels[at + 1].xyz, ways);
    drawn[2 * id.x] = along[0];
    drawn[2 * id.x + 1] = along[1];
}
