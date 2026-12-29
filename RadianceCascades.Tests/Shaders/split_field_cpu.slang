// The split cascades' passes over a scene's field on the CPU, as an engine's compute kernels run
// them, one pass a dispatch, their rays traced through the field's march (FieldHits) and lit by
// the light each cell of the test's one cascade holds by the hit's place, or the field's own
// cell's, and by the bounce the setup holds or the bounce a store of the round before gives, so the
// corridor's walk and the ladder's scenes read the split store beside the dense levels on the same
// field. One kernel holds the passes, picked
// by a value of the setup, so each target compiles every function.
import rc_split;

// Each cell's distance, the plane it keeps and its share of light through, five floats a cell, as
// probe_field_cpu.slang builds them, the field's cascades one after another, finest first.
RWStructuredBuffer<float> cells;

// The pass at 0, the eye from 1, the bits of the frame's count at 4, since a float holds no count
// past 2^24 whole, the store's slots, spacing and cascades from 5, at 8 the order a pass's threads
// run in, their own where 0, the last first where 1 and those of odd index before those of even
// where 2, and at 9 the threads a pass runs, the cascade a pass of the cascades runs on at 11, the
// counts of seen points and of points gathered at 12 and 13, the field's cells along a side at 14
// and the count of its cascades at 15, each one's least corner and cell from 16, four floats each,
// the sky's light at 48, the least corner, the cell and the cells along a side of the grid
// cellLight holds from 49, the cap of steps a ray's part takes at 54, none where 0, at 55 one more
// than the frames within which a probe is fresh and at 56 one more than the spreads past which a
// way's frames disagree with its light, the store's own of each where 0, at 57 whether a hit takes
// the light of the field's cell it lies in rather than the light of its place, at 58 where the
// bounce a hit takes begins in cellLight, none where 0, and from 59 the least corner of the
// bounce's grid, its cell and its cells along a side, at 64 the count of the boxes the frame
// changed and from 65 each one's least and greatest corner, and at 125 whether the bounce's grid
// holds the share of its light each cell's surface reflects, of the light the store of the round
// before gives a hit there (splitHitLight), rather than the light it reflects, and at 126 whether
// it holds that share of the light the store itself gives the hit, each hit asking for the probe
// it reads (askHitProbe), from 128 the steps the frame's origin moved by along each axis
// (moveSplitOrigin), and from 131 the pools laid out on the CPU, the side of the square the finest
// pool's slots cover and the first entries of the pools of cascades 1 to 8, as an engine hands
// them.
RWStructuredBuffer<float> setup;

// The light of each cell of the grid the setup gives from 49, x fastest, or of each cell of the
// field as cells holds them where the setup asks for it, then the bounce's where it holds one.
RWStructuredBuffer<float> cellLight;

// The seen points, each two float4, its place with 1 in w where the eye sees it, then its normal.
RWStructuredBuffer<float4> seen;

// The points gathered, each two float4, its place, then its normal.
RWStructuredBuffer<float4> gathered;

RWStructuredBuffer<uint> uints;
RWStructuredBuffer<uint> lightSums;
RWStructuredBuffer<uint> raySums;
RWStructuredBuffer<float4> light;

// The light each point gathered takes.
RWStructuredBuffer<float4> taken;

// The uints and the light of the store of the round before, which a hit takes its bounce from where
// the setup asks for it.
RWStructuredBuffer<uint> beforeUints;
RWStructuredBuffer<float4> beforeLight;

// The corner each seen point's ask keeps for its trace, a uint a point, where an engine's takes a
// byte.
RWStructuredBuffer<uint> corners;

// The frame and the store's shape as the setup holds them.
SplitFrame setupFrame()
{
    SplitFrame frame;
    frame.eye = float3(setup[1], setup[2], setup[3]);
    frame.frame = asuint(setup[4]);
    return frame;
}

SplitStore setupShape()
{
    return SplitStore(uint(setup[5]), setup[6], uint(setup[7]), uint(setup[131]),
        uint4(uint(setup[132]), uint(setup[133]), uint(setup[134]), uint(setup[135])),
        uint4(uint(setup[136]), uint(setup[137]), uint(setup[138]), uint(setup[139])));
}

struct FieldCells : IProbeField
{
    // The store's shape the entry makes, which a hit's light lays out past its own test
    // (splitHitLight) where the setup asks for the store's light at a hit.
    SplitStore shape;

    int cascades() { return int(setup[15]); }
    int size() { return int(setup[14]); }
    int index(int cascade, int3 at) { return ((cascade * size() + at.z) * size() + at.y) * size() + at.x; }
    int cascadeOf(float3 p, float margin)
    {
        for (int c = 0; c < cascades(); c++)
        {
            float4 oc = cornerAndCell(c);
            float3 q = (p - oc.xyz) / oc.w;
            if (all(q >= margin) && all(q <= float(size()) - margin))
                return c;
        }
        return -1;
    }
    float4 cornerAndCell(int cascade)
    {
        int at = 16 + cascade * 4;
        return float4(setup[at], setup[at + 1], setup[at + 2], setup[at + 3]);
    }
    float4 cellAt(int cascade, int3 at)
    {
        int i = index(cascade, at) * 5;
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
            sum += cellAt(cascade, clamp(base + offset, int3(0), int3(size() - 1))) * (lerps.x * lerps.y * lerps.z);
        }
        return sum;
    }
    float3 secondAt(int cascade, int3 at) { return float3(0.0); }
    float throughAt(int cascade, int3 at) { return cells[index(cascade, at) * 5 + 4]; }

    // The light of the cell of cellLight's grid the hit lies in, whatever cascade of the field
    // holds it, as the light traced to a point reads it, or the light of the field's cell where the
    // setup asks for it, and the bounce the setup holds.
    float3 hitLight(float3 place, float3 way, int cascade, int3 at)
    {
        if (setup[57] > 0.5)
            return float3(cellLight[index(cascade, at)]) + bounceAt(place, way, cascade);
        int n = int(setup[53]);
        int3 q = clamp(int3(floor((place - float3(setup[49], setup[50], setup[51])) / setup[52])), int3(0), int3(n - 1));
        return float3(cellLight[(q.z * n + q.y) * n + q.x]) + bounceAt(place, way, cascade);
    }

    // The light the round before lends a hit at place along way, of the cell of the bounce's grid a
    // cell back along the ray, the light the surface reflects of the probes there, as the dense
    // passes read it, or where the setup asks for it the share the surface reflects of the light
    // the store of the round before gives the hit (splitHitLight) facing the field's normal there,
    // or back along the ray where the field gives none, or the share it reflects of the light the
    // store itself gives the hit, which asks for the probe it reads (askHitProbe) on the rays of
    // traceSeenRays alone, and none where the setup holds no bounce or that point lies outside the
    // grid.
    float3 bounceAt(float3 place, float3 way, int cascade)
    {
        if (setup[58] < 0.5)
            return float3(0.0);
        int n = int(setup[63]);
        int3 q = int3(floor((place - way * setup[62] - float3(setup[59], setup[60], setup[61])) / setup[62]));
        if (any(q < 0) || any(q >= n))
            return float3(0.0);
        float bounce = cellLight[uint(setup[58]) + uint((q.z * n + q.y) * n + q.x)];
        if (setup[125] < 0.5 && setup[126] < 0.5 || bounce <= 0.0)
            return float3(bounce);
        float3 normal = fieldNormalIn(this, cascade, place);
        normal = all(normal == 0.0) ? -way : normal;
        if (setup[126] > 0.5)
        {
            PlainUints own;
            BufferLight kept;
            return bounce * splitHitLight(own, kept, setupFrame(), shape, place, normal, uint(setup[0]) == 4u);
        }
        BeforeUints uints;
        BeforeLight light;
        return bounce * splitHitLight(uints, light, setupFrame(), shape, place, normal, false);
    }
};

struct EvenSky : ISky
{
    float3 skyAlong(float3 way) { return float3(setup[48]); }
};

struct SeenPoints : IVisiblePoints
{
    float3 placeAt(uint index) { return seen[index * 2u].xyz; }
    float3 normalAt(uint index) { return seen[index * 2u + 1u].xyz; }
    void keepTaken(uint index, float3 value) {}
    bool seenAt(uint index) { return seen[index * 2u].w > 0.0; }
    void keepProbeCorner(uint index, uint corner) { corners[index] = corner; }
    uint probeCornerAt(uint index) { return corners[index]; }
};

struct GatheredPoints : ISurfacePoints
{
    float3 placeAt(uint index) { return gathered[index * 2u].xyz; }
    float3 normalAt(uint index) { return gathered[index * 2u + 1u].xyz; }
    void keepTaken(uint index, float3 value) { taken[index] = float4(value, 1.0); }
};

// The store's uints changed plainly, which the CPU's dispatch, running its threads one after
// another, leaves as an atomic change would.
struct PlainUints : IStoreUints
{
    uint load(uint index) { return uints[index]; }
    void store(uint index, uint value) { uints[index] = value; }

    uint add(uint index, uint value)
    {
        uint held = uints[index];
        uints[index] = held + value;
        return held;
    }

    uint compareExchange(uint index, uint expected, uint desired)
    {
        uint held = uints[index];
        if (held == expected)
            uints[index] = desired;
        return held;
    }
};

// The sums changed plainly, as the store's uints are.
struct PlainSums : IStoreSums
{
    uint loadLight(uint index) { return lightSums[index]; }
    void storeLight(uint index, uint value) { lightSums[index] = value; }
    void addLight(uint index, uint value) { lightSums[index] = lightSums[index] + value; }
    uint loadRays(uint index) { return raySums[index]; }
    void storeRays(uint index, uint value) { raySums[index] = value; }
    void addRays(uint index, uint value) { raySums[index] = raySums[index] + value; }
};

// The boxes the frame changed, as the setup holds them from 64.
struct SetupChanges : ISplitChanges
{
    uint changes() { return uint(setup[64]); }
    float3 changeLow(uint k) { uint at = 65u + 6u * k; return float3(setup[at], setup[at + 1u], setup[at + 2u]); }
    float3 changeHigh(uint k) { uint at = 68u + 6u * k; return float3(setup[at], setup[at + 1u], setup[at + 2u]); }
};

struct BufferLight : IStoreLight
{
    float4 lightAt(uint index) { return light[index]; }
    void keepLight(uint index, float4 value) { light[index] = value; }
};

// The store of the round before, read alone.
struct BeforeUints : IStoreUints
{
    uint load(uint index) { return beforeUints[index]; }
    void store(uint index, uint value) {}
    uint add(uint index, uint value) { return beforeUints[index]; }
    uint compareExchange(uint index, uint expected, uint desired) { return beforeUints[index]; }
};

struct BeforeLight : IStoreLight
{
    float4 lightAt(uint index) { return beforeLight[index]; }
    void keepLight(uint index, float4 value) {}
};

// The corners of sights whose entry is not the finest probe the table holds at that corner of the
// cell about p where the store holds p and p gives it a trilinear weight, SplitNone elsewhere, or
// whose sight is not the march toward it from where the point's rays start, 0 where the entry is
// SplitNone, each found and marched here apart from splitCornerSights.
uint cornerMisses(FieldHits<FieldCells> hits, PlainUints store, SplitFrame frame, SplitStore shape, float3 p, float3 n,
    SplitCornerSights sights)
{
    bool holds = splitHolds(frame, shape, p);
    SplitStore laid = splitLaidOut(shape);
    float3 origin = splitRayOrigin(frame, laid, p, n);
    float3 f;
    int3 base = splitFinestCell(frame, laid, p, f);
    uint misses = 0u;
    for (int corner = 0; corner < 8; corner++)
    {
        int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
        float3 lerps = lerp(1.0 - f, f, float3(offset));
        uint entry = SplitNone;
        if (holds && lerps.x * lerps.y * lerps.z > 0.0)
            entry = findSplitProbe(store, laid, splitKey(0u, base + offset));
        float sight = 0.0;
        if (entry != SplitNone)
            sight = splitProbeSight(hits, p, origin, splitPlaceOf(frame, laid, 0u, base + offset), SeeingSlack * laid.spacing);
        if (sights.entryAt(corner) != entry || sights.sightAt(corner) != sight)
            misses++;
    }
    return misses;
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID)
{
    // The order the setup asks for, so a test reads whether the store's passes give the same in
    // any order of their threads, as a device's dispatch may run them.
    uint threads = uint(setup[9]);
    uint index = setup[8] < 0.5 ? id.x : setup[8] < 1.5 ? threads - 1u - id.x
        : id.x < threads / 2u ? 2u * id.x + 1u : 2u * (id.x - threads / 2u);
    uint pass = uint(setup[0]);
    SplitFrame frame = setupFrame();
    SplitStore shape = setupShape();
    uint cascade = uint(setup[11]);
    SeenPoints points;
    GatheredPoints surfaces;
    PlainUints store;
    PlainSums sums;
    BufferLight kept;
    EvenSky sky;
    SetupChanges changes;
    FieldHits<FieldCells> hits;
    hits.field.shape = shape;
    hits.cap = uint(setup[54]);
    if (pass == 0u)
        clearSplitTable(store, frame, shape, index);
    else if (pass == 1u)
        keepSplitProbes(hits.field, store, frame, shape, index);
    else if (pass == 2u && index < uint(setup[12]))
        askSeenProbes(points, hits, store, frame, shape, index);
    else if (pass == 3u)
        askCascadeProbes(store, frame, shape, cascade, index);
    else if (pass == 16u && index < uint(setup[12]))
        takeSeenProbes(points, store, frame, shape, index);
    else if (pass == 4u && index < uint(setup[12]))
        traceSeenRays(points, hits, store, sums, kept, frame, shape, index, setup[55] > 0.0 ? uint(setup[55]) - 1u : SplitFreshFrames,
            setup[10] > 0.0 ? uint(setup[10]) - 1u : SplitProbeRays, SplitLetGoRays,
            setup[127] > 0.0 ? uint(setup[127]) - 1u : SplitRestFrames, changes);
    else if (pass == 5u && setup[64] > 0.0)
        keepSplitLight(store, sums, kept, frame, shape, index, setup[56] > 0.0 ? setup[56] - 1.0 : 0.0, changes);
    else if (pass == 5u && setup[56] > 0.0)
        keepSplitLight(store, sums, kept, frame, shape, index, setup[56] - 1.0);
    else if (pass == 5u)
        keepSplitLight(store, sums, kept, frame, shape, index);
    else if (pass == 6u)
        mergeSplitCascade(hits, store, sums, kept, sky, frame, shape, cascade, index);
    else if (pass == 7u && index < uint(setup[13]))
        gatherSurface(hits, store, kept, frame, shape, surfaces, index);
    else if (pass == 8u && index < uint(setup[13]))
    {
        // Each point's light from the probes about it, each by how much of it the point sees, and
        // from those standing by their trilinear weights alone, and the weights of each.
        float3 p = surfaces.placeAt(index);
        float weights, behind, plainWeights;
        float3 n = surfaces.normalAt(index);
        SplitStore laid = splitLaidOut(shape);
        float3 seenPlain;
        float seenPlainWeights;
        float3 seen = splitSeenLight(hits, store, kept, frame, laid, p, n, false, weights, behind, seenPlain, seenPlainWeights);
        float3 plain = splitFinestLight(store, kept, frame, laid, p, n, false, false, false, plainWeights);
        taken[index] = float4(seen.x, plain.x, weights, plainWeights);
    }
    else if (pass == 9u && index < uint(setup[13]))
        taken[index] = float4(splitHitLight(store, kept, frame, shape, surfaces.placeAt(index), surfaces.normalAt(index), false), 1.0);
    else if (pass == 10u)
        traceSeedRays(hits, store, sums, kept, frame, shape, index,
            setup[127] > 0.0 ? uint(setup[127]) - 1u : SplitRestFrames, changes);
    else if (pass == 11u)
        countSeedAsks(store, frame, shape, index);
    else if (pass == 12u)
        takeSeedAsks(store, frame, shape, index);
    else if (pass == 13u)
        keepSplitFacings(store, kept, shape, index);
    else if (pass == 14u)
        moveSplitOrigin(store, shape, int3(int(setup[128]), int(setup[129]), int(setup[130])), index);
    else if (pass == 15u && index < uint(setup[13]))
    {
        // The gather handed the corner sights of the point's place and normal, as a binding that
        // reads those probes again hands them, with in w the count of the corners it sees any of
        // where every corner's entry and sight are those found and marched apart (cornerMisses),
        // and minus the count of those that are not where any is not.
        float3 p = surfaces.placeAt(index);
        float3 n = surfaces.normalAt(index);
        SplitCornerSights sights = splitCornerSights(hits, store, frame, shape, p, n);
        uint misses = cornerMisses(hits, store, frame, shape, p, n, sights);
        uint sighted = 0u;
        for (int corner = 0; corner < 8; corner++)
            sighted += sights.sightAt(corner) > 0.0 ? 1u : 0u;
        gatherSurface(hits, store, kept, frame, shape, surfaces, index, sights);
        taken[index].w = misses > 0u ? -float(misses) : float(sighted);
    }
}
