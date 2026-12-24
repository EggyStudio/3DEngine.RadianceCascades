// The sweep over cascades of cells given, on the CPU, each block worked by one thread, which runs
// the lanes a device gives a thread each. Passes 0 and 1 read the steps a surface stops from the
// field, a thread a cell, pass 2 works out the light the surfaces of a turn send, pass 3 sweeps a
// wave of it and pass 4 adds up what a pixel reads, a thread a block. Pass 5 reads the light onto a
// face, a thread a place, pass 6 finds the point of the surface by each cell, a thread a cell, and
// pass 7 reads the light onto a face along two ways by one call and by one for each.
import rc_sweep;

// The pass, the cells along a side, the cascades, the ways, the cascade, the wave, the turn, the
// turns of a round, the turn the scene changed before, the light that enters toward +x, the light
// that enters along any other way, the width of the finest cascade's cell, and for each cascade the
// light its cells kept and its surfaces asked for theirs, counted since the test last set them to
// 0.
RWStructuredBuffer<float> setup;

// Each cell's distance and the plane it keeps, four floats a cell, one cascade after another.
RWStructuredBuffer<float> cells;

// The second plane each cell keeps, three floats.
RWStructuredBuffer<float> seconds;
RWStructuredBuffer<uint> stops;
RWStructuredBuffer<uint> sent;
RWStructuredBuffer<uint> passed;
RWStructuredBuffer<uint> taken;
RWStructuredBuffer<float> shared;
RWStructuredBuffer<uint> total;
RWStructuredBuffer<uint> moved;

// The light each cell's surface sends of its own and the share of light it reflects, two floats.
RWStructuredBuffer<float> surfaces;

// For each cascade its corner in its next turn or the one worked, the one in its last and the one
// its field lies at, in its cells from the world's origin.
RWStructuredBuffer<float> corners;

// The light an engine's lamp brings each cell, onto the faces that look up and down x, y and z in
// turn, and after all of those what it brings the surface by each, or one float where it has none.
RWStructuredBuffer<float> lamps;

// The eye, and for each place read where it lies, the normal of its face, the way it takes light
// about, and the light read there with the share that was open. In pass 6 the points it finds. In
// pass 7 each place keeps a second way after the first, and then the light along both by one call,
// whether a bit of it is another than a call for each way gives, and how often the one call and a
// call for the first way alone read the field.
RWStructuredBuffer<float> points;
float3 pointAt(int i) { return float3(points[i], points[i + 1], points[i + 2]); }

int3 cornerAt(int cascade, int which)
{
    int i = 9 * cascade + 3 * which;
    return int3(int(corners[i]), int(corners[i + 1]), int(corners[i + 2]));
}

// How often this thread has read the field's distance.
static int asked = 0;

struct BuiltField : IFieldVolume
{
    int cascadeOf(float3 p, float margin) { return 0; }
    float4 cornerAndCell(int cascade)
    {
        float cell = setup[11] * float(1 << cascade);
        return float4(float3(cornerAt(cascade, 2)) * cell, cell);
    }
    int size() { return int(setup[1]); }
    float4 cellAt(int cascade, int3 at)
    {
        int i = (((cascade * size() + at.z) * size() + at.y) * size() + at.x) * 4;
        return float4(cells[i], cells[i + 1], cells[i + 2], cells[i + 3]);
    }
    float4 between(int cascade, float3 at)
    {
        asked++;
        float3 q = at - 0.5;
        int3 base = int3(floor(q));
        float3 f = q - float3(base);
        float4 sum = float4(0.0);
        for (int corner = 0; corner < 8; corner++)
        {
            int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
            float3 lerps = lerp(1.0 - f, f, float3(offset));
            sum += cellAt(cascade, clamp(base + offset, int3(0), int3(size() - 1))) * (lerps.x * lerps.y * lerps.z);
        }
        return sum;
    }
    float3 secondAt(int cascade, int3 at)
    {
        int i = (((cascade * size() + at.z) * size() + at.y) * size() + at.x) * 3;
        return float3(seconds[i], seconds[i + 1], seconds[i + 2]);
    }
}

struct BufferVolume : ISweepVolume
{
    uint stopsAt(int cell) { return stops[cell]; }
    void keepStops(int cell, uint bits) { stops[cell] = bits; }
    uint sentAt(int cell) { return sent[cell]; }
    void keepSent(int cell, uint light) { sent[cell] = light; }
    uint passedAt(int at) { return passed[at]; }
    void keepPassed(int at, uint light) { passed[at] = light; }
    uint2 takenAt(int at) { return uint2(taken[2 * at], taken[2 * at + 1]); }
    void keepTaken(int at, uint2 light)
    {
        int size = int(setup[1]);
        taken[2 * at] = light.x;
        taken[2 * at + 1] = light.y;
        setup[12 + 2 * (at / (6 * size * size * size) % int(setup[2]))] += 1.0;
    }
    uint totalAt(int at) { return total[at]; }
    void keepTotal(int at, uint light) { total[at] = lamps.getCount() > 1 ? packLight(lightOf(light) + lamps[at]) : light; }
    float3 entering(float3 way, int3 cell) { return float3(way.x > 0.0 && cell.x < 0 ? setup[9] : setup[10]); }
    uint movedAt(int cascade) { return moved[cascade]; }
    void keepMoved(int cascade, uint turn) { moved[cascade] = turn; }
    int3 cornerOf(int cascade) { return cornerAt(cascade, 0); }
    int3 cornerBefore(int cascade) { return cornerAt(cascade, 1); }
}

struct GivenSurfaces : ISweepSurfaces
{
    float3 ownLight(int cascade, int3 cell, float3 place, float3 normal, out float3 color)
    {
        int size = int(setup[1]);
        int i = 2 * (((cascade * size + cell.z) * size + cell.y) * size + cell.x);
        setup[13 + 2 * cascade] += 1.0;
        color = float3(surfaces[i + 1]);
        if (lamps.getCount() <= 1)
            return float3(surfaces[i]);
        int3 at = (cell + cornerAt(cascade, 0)) & (size - 1);
        int face = 6 * (((int(setup[2]) + cascade) * size + at.z) * size + at.y) * size + 6 * at.x;
        float3x3 over;
        float3x3 under;
        for (int a = 0; a < 3; a++)
        {
            over[a] = float3(lamps[face + 2 * a]);
            under[a] = float3(lamps[face + 2 * a + 1]);
        }
        return float3(surfaces[i]) + color * lightOnFace(over, under, normal) / 3.14159265;
    }
}

// Every lane of a block in one thread, its shared memory a buffer, as one block runs at a time.
struct OneThread : ISweepGroup
{
    int firstLane() { return 0; }
    int endLane() { return SweepLanes; }
    void wait() {}
    uint agreed(uint value) { return value; }
    float3 lightAt(int at) { return float3(shared[3 * at], shared[3 * at + 1], shared[3 * at + 2]); }
    void keepLight(int at, float3 light)
    {
        shared[3 * at] = light.x;
        shared[3 * at + 1] = light.y;
        shared[3 * at + 2] = light.z;
    }
    float3 sumAt(int at) { return lightAt(SweepGroupLight / 3 + at); }
    void keepSum(int at, float3 light) { keepLight(SweepGroupLight / 3 + at, light); }
}

[shader("compute")]
[numthreads(1, 1, 1)]
void test(uint3 id : SV_DispatchThreadID)
{
    SweepPass pass = { int(setup[1]), int(setup[2]), int(setup[3]), int(setup[4]), 0, int(setup[5]),
        uint(setup[6]), uint(setup[7]), uint(setup[8]) };
    BuiltField field;
    BufferVolume volume;
    OneThread group;
    GivenSurfaces given;
    int3 at = int3(id);
    if (setup[0] == 0.0)
        stops[cellIndex(volume, pass, at)] = sweepWalls(field, pass, at);
    else if (setup[0] == 1.0)
        sweepStops(volume, pass, at);
    else if (setup[0] == 2.0)
        sendLight(field, given, volume, group, pass, at);
    else if (setup[0] == 3.0)
        sweepBlock(volume, group, pass, at);
    else if (setup[0] == 4.0)
        sumSets(volume, group, pass, at);
    else if (setup[0] == 6.0)
    {
        int i = 3 * (((pass.cascade * pass.size + at.z) * pass.size + at.y) * pass.size + at.x);
        float3 normal;
        float3 found = surfaceBy(field, pass.cascade, at, stops[cellIndex(volume, pass, at)], normal);
        for (int a = 0; a < 3; a++)
            points[i + a] = found[a];
    }
    else if (setup[0] == 7.0)
    {
        int i = 3 + 17 * at.x;
        float2x3 ways = float2x3(pointAt(i + 6), pointAt(i + 9));
        int before = asked;
        float2x4 both = lightAlongBoth(field, volume, pass, pointAt(0), pointAt(i), pointAt(i + 3), ways);
        points[i + 15] = float(asked - before);
        before = asked;
        float4 first = lightOnto(field, volume, pass, pointAt(0), pointAt(i), pointAt(i + 3), ways[0]);
        points[i + 16] = float(asked - before);
        float4 second = lightOnto(field, volume, pass, pointAt(0), pointAt(i), pointAt(i + 3), ways[1]);
        points[i + 12] = both[0].x;
        points[i + 13] = both[1].x;
        points[i + 14] = any(asuint(both[0]) != asuint(first)) || any(asuint(both[1]) != asuint(second)) ? 1.0 : 0.0;
    }
    else
    {
        int i = 3 + 11 * at.x;
        float4 light = lightOnto(field, volume, pass, pointAt(0), pointAt(i), pointAt(i + 3), pointAt(i + 6));
        points[i + 9] = light.x;
        points[i + 10] = light.w;
    }
}
