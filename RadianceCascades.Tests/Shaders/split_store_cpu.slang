// The split cascades' store over buffers on the CPU, one pass a run picked by the setup's first
// float, so the tests read what the store keeps over the frames of a walk with no GPU. The CPU runs
// a dispatch's threads one after another, so the store's uints and sums change in place with no
// atomics, which the CPU target has none of on a buffer, where an engine's change atomically as
// split_hand_kernel.slang's do.
//
// The setup holds the pass first, the eye from 1, the frame's count at 4, the store's slots,
// spacing and cascades from 5, the cascade a pass of the cascades asks above at 11, the count of
// points at 12, the count of boxes at 13, the world's half width about its middle at 14, the sky's
// light at 15, the frames within which a probe is fresh at 16, 0 for one ray a point always, and
// the spreads past which a way's frames disagree with its light at 17, 0 for a way that keeps its
// history always, and the boxes the frame changed at 18, 0 or 1, the box's low corner from 19 and
// its high corner from 22, the steps the frame's origin moved by along each axis from 25, and the
// pools laid out on the CPU from 28, the side of the square the finest pool's slots cover and the
// first entries of the pools of cascades 1 to 8, as an engine hands them, and the world's middle
// from 37, taken against the eye as the points and the boxes are, and 1 at 40 for an exchange that
// writes nothing every second time a thread makes one and still gives the value it expected, as
// WGSL's and Metal's may. A point is two float4,
// its place with 1 in w where the eye sees it, then its normal, and a box two, its low corner with
// the light it sends in w, then its high corner. The corner each point's ask keeps for its trace
// takes a uint a point, where an engine's takes a byte.
import rc_split;

RWStructuredBuffer<float> setup;
RWStructuredBuffer<float4> points;
RWStructuredBuffer<uint> uints;
RWStructuredBuffer<uint> lightSums;
RWStructuredBuffer<uint> raySums;
RWStructuredBuffer<float4> light;
RWStructuredBuffer<float4> taken;
RWStructuredBuffer<float4> boxes;
RWStructuredBuffer<uint> corners;

struct BufferPoints : IVisiblePoints
{
    float3 placeAt(uint index) { return points[index * 2u].xyz; }
    float3 normalAt(uint index) { return points[index * 2u + 1u].xyz; }
    void keepTaken(uint index, float3 value) { taken[index] = float4(value, 1.0); }
    bool seenAt(uint index) { return points[index * 2u].w > 0.0; }
    void keepProbeCorner(uint index, uint corner) { corners[index] = corner; }
    uint probeCornerAt(uint index) { return corners[index]; }
}

// The box the frame changed, as the setup holds it from 18.
struct SetupChange : ISplitChanges
{
    uint changes() { return uint(setup[18]); }
    float3 changeLow(uint k) { return float3(setup[19], setup[20], setup[21]); }
    float3 changeHigh(uint k) { return float3(setup[22], setup[23], setup[24]); }
}

// The exchanges the thread has made.
static uint swaps = 0u;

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
        bool lost = setup[40] > 1.0 ? expected == ~0u : setup[40] > 0.0 && swaps++ % 2u == 0u;
        if (held == expected && !lost)
            uints[index] = desired;
        return held;
    }
}

// The parts of a ray among the boxes, each meeting the nearest box it enters within its interval,
// or that it starts within, with the box's light, or leaving the world's cube where it leaves it
// first, or passing.
struct BoxHits : IRayHits
{
    ProbeRay along(float3 origin, float3 way, float start, float end)
    {
        float3 inv = 1.0 / select(abs(way) < 1e-8, float3(1e-8), way);
        float nearest = end, lit = 0.0;
        for (uint b = 0u; b < uint(setup[13]); b++)
        {
            float4 low = boxes[2u * b], high = boxes[2u * b + 1u];
            float3 t0 = (low.xyz - origin) * inv, t1 = (high.xyz - origin) * inv;
            float enter = max(max(min(t0.x, t1.x), min(t0.y, t1.y)), min(t0.z, t1.z));
            float leave = min(min(max(t0.x, t1.x), max(t0.y, t1.y)), max(t0.z, t1.z));
            float t = max(enter, start);
            if (enter <= leave && leave >= start && t < nearest)
            {
                nearest = t;
                lit = low.w;
            }
        }
        float3 middle = float3(setup[37], setup[38], setup[39]);
        float3 wall = (select(way >= 0.0, float3(setup[14]), float3(-setup[14])) + middle - origin) * inv;
        float leaves = min(wall.x, min(wall.y, wall.z));
        ProbeRay ray;
        ray.carried = 1.0;
        ray.light = float3(0.0);
        ray.t = end;
        ray.ended = RayPast;
        if (nearest < end && nearest <= leaves)
        {
            ray.ended = RayMet;
            ray.t = nearest;
            ray.light = float3(lit);
        }
        else if (leaves < end)
        {
            ray.ended = RayLeft;
            ray.t = max(leaves, start);
        }
        return ray;
    }

    // The box's faces are exact, so a ray leaving one meets it no more and is traced as along.
    ProbeRay offFace(float3 origin, float3 way, float end) { return along(origin, way, 0.0, end); }

    // The same with no light, which a box's light, read where the ray ends, costs nothing to leave.
    ProbeRay alongUnlit(float3 origin, float3 way, float start, float end)
    {
        ProbeRay ray = along(origin, way, start, end);
        ray.light = float3(0.0);
        return ray;
    }

    ProbeRay offFaceUnlit(float3 origin, float3 way, float end) { return alongUnlit(origin, way, 0.0, end); }
}

struct EvenSky : ISky
{
    float3 skyAlong(float3 way) { return float3(setup[15]); }
}

struct BufferLight : IStoreLight
{
    float4 lightAt(uint index) { return light[index]; }
    void keepLight(uint index, float4 value) { light[index] = value; }
}

// The sums changed plainly, as the store's uints are.
struct PlainSums : IStoreSums
{
    uint loadLight(uint index) { return lightSums[index]; }
    void storeLight(uint index, uint value) { lightSums[index] = value; }
    void addLight(uint index, uint value) { lightSums[index] = lightSums[index] + value; }
    uint loadRays(uint index) { return raySums[index]; }
    void storeRays(uint index, uint value) { raySums[index] = value; }
    void addRays(uint index, uint value) { raySums[index] = raySums[index] + value; }
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID)
{
    SplitFrame frame;
    frame.eye = float3(setup[1], setup[2], setup[3]);
    frame.frame = uint(setup[4]);
    SplitStore shape = SplitStore(uint(setup[5]), setup[6], uint(setup[7]), uint(setup[28]),
        uint4(uint(setup[29]), uint(setup[30]), uint(setup[31]), uint(setup[32])),
        uint4(uint(setup[33]), uint(setup[34]), uint(setup[35]), uint(setup[36])));
    uint pass = uint(setup[0]), index = id.x;
    BufferPoints seen;
    PlainUints store;
    PlainSums sums;
    BufferLight kept;
    BoxHits hits;
    EvenSky sky;
    if (pass == 0u)
        clearSplitTable(store, frame, shape, index);
    else if (pass == 1u)
        keepSplitProbes(store, frame, shape, index);
    else if (pass == 2u && index < uint(setup[12]))
        askSeenProbes(seen, hits, store, frame, shape, index);
    else if (pass == 29u && index < uint(setup[12]))
        takeSeenProbes(seen, store, frame, shape, index);
    else if (pass == 30u && index < uint(setup[12]))
        // Each point as the place a ray hits, whose light asks for a seed where no probe is by it.
        taken[index] = float4(splitHitLight(store, kept, frame, shape, seen.placeAt(index), seen.normalAt(index), true), 1.0);
    else if (pass == 31u)
        countSeedAsks(store, frame, shape, index);
    else if (pass == 32u)
        takeSeedAsks(store, frame, shape, index);
    else if (pass == 3u)
        askCascadeProbes(store, frame, shape, uint(setup[11]), index);
    else if (pass == 4u && index < uint(setup[12]))
        gatherSurface(hits, store, kept, frame, shape, seen, index);
    else if (pass == 5u && index == 0u)
    {
        // The layout, which the tests hold the library's sizes to, each uint's bits in a float,
        // since a float holds a whole number exactly only up to 2 to the 24th and the default
        // shape's uints run past it, with the light's two bounds, where its own light ends and
        // where the finest's merged light does, and last the cascade the bindings are cut at and
        // the cut's bounds in the own light and in the light past it.
        SplitStore laid = splitLaidOut(shape);
        uint own = splitLightFirst(laid, laid.cascades);
        uint cut = splitLightCut(laid);
        taken[0] = asfloat(uint4(splitUints(laid), splitLights(laid), splitEntries(laid), splitTableSlots(laid)));
        taken[1] = asfloat(uint4(splitTableAt(laid), splitPoolAt(laid), splitFreeAt(laid), splitSums(laid)));
        taken[2] = asfloat(uint4(splitAgesAt(laid, 0u), splitAgesAt(laid, 1u), own, own + splitMergedFirst(laid, 1u)));
        taken[3] = asfloat(uint4(cut, splitLightFirst(laid, cut), own + splitMergedFirst(laid, cut), 0u));
    }
    else if (pass == 6u && index < uint(setup[12]))
    {
        // The place of the finest probe each point adds its rays to, and its entry, -1 where the
        // store holds none.
        float3 p = seen.placeAt(index);
        float3 origin = splitRayOrigin(frame, shape, p, seen.normalAt(index));
        int3 cell = splitSeenCell(hits, frame, shape, p, origin);
        uint entry = findSplitProbe(store, shape, splitKey(0u, cell));
        taken[index] = float4(float3(cell) * shape.spacing, entry == SplitNone ? -1.0 : float(entry));
    }
    else if (pass == 7u && index < splitEntries(splitLaidOut(shape)))
    {
        // Each entry's probe, its place and its cascade, or -1 where it holds none.
        uint key = uints[splitPoolAt(shape) + SplitEntryUints * index];
        uint cascade = splitCascadeOfKey(key);
        float3 place = float3(splitCellOf(frame, shape, key)) * splitSpacing(shape, cascade);
        taken[index] = float4(place, key == 0u ? -1.0 : float(cascade));
    }
    else if (pass == 8u && index < 160u)
    {
        // The ways of the two finest cascades, the finest's first.
        taken[index] = float4(index < 32u ? splitWay(0u, index) : splitWay(1u, index - 32u), 0.0);
    }
    else if (pass == 9u && index < uint(setup[12]))
    {
        NoSplitChanges none;
        traceSeenRays(seen, hits, store, sums, kept, frame, shape, index, uint(setup[16]), SplitProbeRays,
            SplitLetGoRays, 0u, none);
    }
    else if (pass == 10u)
    {
        SetupChange changes;
        keepSplitLight(store, sums, kept, frame, shape, index, setup[17], changes);
    }
    else if (pass == 14u)
        mergeSplitCascade(hits, store, sums, kept, sky, frame, shape, uint(setup[11]), index);
    else if (pass == 11u && index < uint(setup[12]))
    {
        // The first point's ray at the frame of the thread's count, and the finest way it falls in.
        float3 way = splitRayWay(seen.normalAt(0u), 0u, index);
        taken[index] = float4(way, float(splitWayOf(0u, way)));
    }
    else if (pass == 15u && index < uint(setup[12]))
    {
        // The way of the cascade at 11 each point's normal falls in, which the tests read the
        // merge's shares by.
        taken[index] = float4(float(splitWayOf(uint(setup[11]), seen.normalAt(index))), 0.0, 0.0, 0.0);
    }
    else if (pass == 16u && index < uint(setup[12]))
        taken[index] = splitGatherCause(hits, store, kept, frame, splitLaidOut(shape), seen.placeAt(index), seen.normalAt(index));
    else if (pass == 17u && index < 8u * uint(setup[12]))
    {
        // How much of each of the eight probes about each point the point sees from where its rays
        // start, a thread a point and a corner, which the tests read the gather's weights by.
        float3 p = seen.placeAt(index / 8u), n = seen.normalAt(index / 8u);
        uint corner = index % 8u;
        float3 f;
        int3 cell = splitFinestCell(frame, shape, p, f) + int3(corner & 1u, (corner >> 1u) & 1u, corner >> 2u);
        float3 place = splitPlaceOf(frame, shape, 0u, cell);
        taken[index] = float4(splitProbeSight(hits, p, splitRayOrigin(frame, shape, p, n), place, SeeingSlack * shape.spacing), 0.0, 0.0, 0.0);
    }
    else if (pass == 18u && index < splitWays(uint(setup[11])))
    {
        // Each way of the cascade at 11 and the end of its interval, which the tests read the
        // merge's march across a gap by.
        taken[index] = float4(splitWay(uint(setup[11]), index), splitIntervalEnd(shape, uint(setup[11])));
    }
    else if (pass == 19u)
        keepSplitFacings(store, kept, shape, index);
    else if (pass == 20u && index < SplitFacings)
        taken[index] = float4(splitFacing(index), 0.0);
    else if (pass == 21u && index < uint(setup[12]))
    {
        // The four facing normals a hit facing each point's normal reads and their weights.
        SplitFacingRead read = splitFacingRead(seen.normalAt(index));
        taken[2u * index] = float4(read.facings);
        taken[2u * index + 1u] = read.weights;
    }
    else if (pass == 25u && index < uint(setup[12]))
    {
        // The place of the finest probe the trace adds each point's rays to, read from the corner
        // the frame's ask kept for it, and 1 where that probe is the nearest of all to the point.
        float3 p = seen.placeAt(index);
        int3 cell = splitCornerCell(frame, shape, p, seen.probeCornerAt(index));
        taken[index] = float4(float3(cell) * shape.spacing, all(cell == splitNearestCell(frame, shape, 0u, p)) ? 1.0 : 0.0);
    }
    else if (pass == 27u && index < 4u * uint(setup[12]))
    {
        // The cell each of the eight corners about a pair's first point names, read back from the
        // corner splitCornerOf keeps for it at the pair's second point, as a trace whose floor of
        // the place differs from its ask's reads it, and 1 where that is the cell the corner named
        // and the corner fits the byte an engine keeps it in.
        uint pair = index / 8u, corner = index % 8u;
        float3 p = seen.placeAt(2u * pair), reader = seen.placeAt(2u * pair + 1u);
        float3 f;
        int3 cell = splitFinestCell(frame, shape, p, f)
            + int3(int(corner & 1u), int((corner >> 1u) & 1u), int(corner >> 2u));
        uint code = splitCornerOf(shape, p, cell);
        int3 back = splitCornerCell(frame, shape, reader, code);
        taken[index] = float4(float3(back), all(back == cell) && code < 256u ? 1.0 : 0.0);
    }
    else if (pass == 23u && index < SplitGatherFacings)
        taken[index] = float4(splitGatherFacing(index), 0.0);
    else if (pass == 24u && index < uint(setup[12]))
    {
        // The four gather normals a point's gather facing each point's normal reads and their
        // weights.
        SplitFacingRead read = splitGatherRead(seen.normalAt(index));
        taken[2u * index] = float4(read.facings);
        taken[2u * index + 1u] = read.weights;
    }
    else if (pass == 12u && index < splitWays(uint(setup[11])))
        taken[index] = float4(float(splitWayOf(uint(setup[11]), splitWay(uint(setup[11]), index))), 0.0, 0.0, 0.0);
    else if (pass == 13u && index < uint(setup[12]))
    {
        // Each point's ray of the frame marched in its parts, two float4 a cascade, the light the
        // part met and how it ended, or where it passed and the march from the point's start met a
        // face within the interval that march's light and 4, then the entry and the way of the
        // cascade's probe the point's finest leads up to, the share the part carries and where it
        // starts, 1 toward the probe's place, 2 at the point's start for a face met on the way to
        // it, 3 for a face met from it to the interval's start, 4 at the point's start for a start
        // of the second cascade lying nearer the point's surface than the point's start and 0
        // within a quarter spacing of the place, each start taken from the probe's place and raised
        // off the point's surface by the rule splitPartStart states.
        float3 p = seen.placeAt(index), n = seen.normalAt(index);
        float3 way = splitRayWay(n, index, frame.frame);
        uint at = 2u * index * shape.cascades;
        float3 origin = splitRayOrigin(frame, shape, p, n);
        int3 cell = splitSeenCell(hits, frame, shape, p, origin);
        for (uint c = 0u; c < shape.cascades; c++)
        {
            uint entry = findSplitProbe(store, shape, splitKey(c, cell));
            float from = c == 0u ? 0.0 : splitIntervalEnd(shape, c - 1u);
            float end = splitIntervalEnd(shape, c);
            float3 start = origin;
            float moved = 0.0;
            if (c > 0u && entry != SplitNone)
            {
                float spacing = splitSpacing(shape, c);
                float3 toward = splitPlaceOf(frame, shape, c, cell) - 0.5 * (spacing - shape.spacing) - origin;
                float distance = length(toward);
                float reach = SplitPartReach * spacing;
                float3 there = origin + toward * ((distance - reach) / distance);
                float sunk = dot(origin - there, n);
                there += n * max(0.0, sunk);
                float span = length(there - origin);
                if (distance > reach && c == 1u && sunk > 0.0)
                    moved = 4.0;
                else if (distance > reach && span > 0.0)
                {
                    ProbeRay test = hits.offFace(origin, (there - origin) / span, span);
                    ProbeRay stretch = hits.along(there, way, 0.0, from);
                    bool clear = test.ended == RayPast && test.carried >= 1.0;
                    bool open = stretch.ended == RayPast && stretch.carried >= 1.0;
                    start = clear && open ? there : origin;
                    moved = !clear ? 2.0 : !open ? 3.0 : 1.0;
                }
            }
            ProbeRay own = c == 0u ? hits.offFace(origin, way, end) : hits.along(origin, way, from, end);
            ProbeRay part = hits.along(start, way, from, end);
            bool refused = part.ended == RayPast && own.ended == RayMet;
            float ended = own.ended == RayCapped ? float(RayCapped) : refused ? 4.0 : float(part.ended);
            float3 light = refused ? own.light : part.light;
            taken[at + 2u * c] = float4(light, ended);
            taken[at + 2u * c + 1u] = float4(entry == SplitNone ? -1.0 : float(entry), float(splitWayOf(c, way)), part.carried, moved);
            cell = (cell + 1) >> 1;
        }
    }
    else if (pass == 22u)
        moveSplitOrigin(store, shape, int3(int(setup[25]), int(setup[26]), int(setup[27])), index);
    else if (pass == 28u && index < 900u)
    {
        // The rays a point of a probe that index % 300 + 1 points ask for counts a frame above the
        // finest, the mean over even draws, where it sends one, as many as a probe whose ways a
        // change let go, and those over the calls of a host that sends them in three, and the rays
        // it sends.
        uint kind = index / 300u, askers = index % 300u + 1u;
        uint rays = kind == 0u ? 1u : SplitFreshRays;
        uint calls = kind == 1u ? 3u : 1u;
        uint most = SplitProbeRays / calls;
        uint bound = kind == 0u ? most : SplitLetGoRays / calls;
        uint sent = 0u, counted = 0u;
        for (uint k = 0u; k < 1024u; k++)
        {
            uint sends = splitPointRays(rays, bound, askers, (float(k) + 0.5) / 1024.0);
            sent += sends;
            for (uint j = 0u; j < 64u && sends > 0u; j++)
                counted += sends * splitRayParts(rays, most, bound, askers, (float(j) + 0.5) / 64.0);
        }
        taken[index] = float4(float(counted) / (65536.0 * float(SplitRayParts)), float(sent) / 1024.0, 0.0, 0.0);
    }
    else if (pass == 26u && index < 9u)
    {
        // The first entry of the pool, own light and merged light of the cascade at index from 0
        // to 8 and the side of the square, each uint's bits in a float, laid out from the pools the
        // setup holds, then the same laid out from the three alone.
        SplitStore host = splitLaidOut(shape);
        SplitStore three = splitLaidOut(SplitStore(shape.slots, shape.spacing, shape.cascades));
        taken[index] = asfloat(uint4(splitPoolFirst(host, index), splitLightFirst(host, index),
            splitMergedFirst(host, index), splitPoolSide(host)));
        taken[9u + index] = asfloat(uint4(splitPoolFirst(three, index), splitLightFirst(three, index),
            splitMergedFirst(three, index), splitPoolSide(three)));
    }
}
