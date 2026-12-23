// The sweep as an engine binds it on a device, a thread group a block, its threads the lanes and
// its shared memory the group's. For a turn an engine dispatches SweepShape.Side groups along x and
// y and SweepShape.Deep along z for the light the surfaces send, here as a wave of -1, with a
// barrier on sent and moved after them, then for each of SweepShape.Waves waves, with a barrier on
// passed and taken after each, and once more for what a pixel reads, here as the wave past the
// last. sweep_read_hand_kernel reads the light onto an engine's pixels.
import rc_sweep;

// Each cell's distance and plane, and each cascade's corner and cell with its corner before.
StructuredBuffer<float4> cells;
StructuredBuffer<float4> corners;

// The light the surface by a cell sends of its own, and the share of light it reflects in w.
StructuredBuffer<float4> surfaces;

RWStructuredBuffer<uint> stops;
RWStructuredBuffer<uint> sent;
RWStructuredBuffer<uint> passed;
RWStructuredBuffer<uint2> taken;
RWStructuredBuffer<uint> total;
RWStructuredBuffer<Atomic<uint>> moved;
ConstantBuffer<SweepPass> pass;

groupshared float groupLight[SweepGroupLight];
groupshared float groupSums[SweepGroupSums];
groupshared uint groupValue;

struct BufferVolume : ISweepVolume
{
    uint stopsAt(int cell) { return stops[cell]; }
    void keepStops(int cell, uint bits) { stops[cell] = bits; }
    uint sentAt(int cell) { return sent[cell]; }
    void keepSent(int cell, uint light) { sent[cell] = light; }
    uint passedAt(int at) { return passed[at]; }
    void keepPassed(int at, uint light) { passed[at] = light; }
    uint totalAt(int at) { return total[at]; }
    uint2 takenAt(int at) { return taken[at]; }
    void keepTaken(int at, uint2 light) { taken[at] = light; }
    void keepTotal(int at, uint light) { total[at] = light; }
    float3 entering(float3 way, int3 cell) { return float3(max(way.y, 0.0)); }
    uint movedAt(int cascade) { return moved[cascade].load(); }
    void keepMoved(int cascade, uint turn) { moved[cascade].store(turn); }
    int3 cornerOf(int cascade) { return int3(round(corners[2 * cascade].xyz / corners[2 * cascade].w)); }
    int3 cornerBefore(int cascade) { return int3(round(corners[2 * cascade + 1].xyz / corners[2 * cascade].w)); }
}

int cellOf(int cascade, int3 at) { return ((cascade * pass.size + at.z) * pass.size + at.y) * pass.size + at.x; }

struct BufferField : IFieldVolume
{
    int cascadeOf(float3 p, float margin) { return pass.cascade; }
    float4 cornerAndCell(int cascade) { return corners[2 * cascade]; }
    int size() { return pass.size; }
    float4 cellAt(int cascade, int3 at) { return cells[cellOf(cascade, at)]; }
    float4 between(int cascade, float3 at) { return cellAt(cascade, clamp(int3(floor(at)), int3(0), int3(pass.size - 1))); }
    float3 secondAt(int cascade, int3 at) { return float3(0.0); }
}

struct BufferSurfaces : ISweepSurfaces
{
    float3 ownLight(int cascade, int3 cell, float3 place, float3 normal, out float3 color)
    {
        float4 surface = surfaces[cellOf(cascade, cell)];
        color = float3(surface.w);
        return surface.xyz;
    }
}

struct ThreadLane : ISweepGroup
{
    int lane;
    int firstLane() { return lane; }
    int endLane() { return lane + 1; }
    void wait() { GroupMemoryBarrierWithGroupSync(); }
    uint agreed(uint value)
    {
        if (lane == 0)
            groupValue = value;
        GroupMemoryBarrierWithGroupSync();
        return workgroupUniformLoad(groupValue);
    }
    float3 lightAt(int at) { return float3(groupLight[3 * at], groupLight[3 * at + 1], groupLight[3 * at + 2]); }
    void keepLight(int at, float3 light)
    {
        groupLight[3 * at] = light.x;
        groupLight[3 * at + 1] = light.y;
        groupLight[3 * at + 2] = light.z;
    }
    float3 sumAt(int at) { return float3(groupSums[3 * at], groupSums[3 * at + 1], groupSums[3 * at + 2]); }
    void keepSum(int at, float3 light)
    {
        groupSums[3 * at] = light.x;
        groupSums[3 * at + 1] = light.y;
        groupSums[3 * at + 2] = light.z;
    }
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 block : SV_GroupID, uint lane : SV_GroupIndex)
{
    BufferVolume volume;
    ThreadLane group = { int(lane) };
    if (pass.wave < 0)
    {
        BufferField field;
        BufferSurfaces shaded;
        sendLight(field, shaded, volume, group, pass, int3(block));
    }
    else if (pass.wave > 3 * (pass.size / SweepBlock - 1))
        sumSets(volume, group, pass, int3(block));
    else
        sweepBlock(volume, group, pass, int3(block));
}
