// The split cascades' hand implemented over buffers as an engine would, each function of its
// interfaces called once and each pass of the store run over it, so a compile of this kernel holds
// that the hand is given and the store kept on every target the tests compile to with 32-bit
// atomics on a buffer alone. Its entry is test, as every kernel's
// of the tests is, since the compile names it and Metal reserves main.
import rc_split;

RWStructuredBuffer<float4> points;
RWStructuredBuffer<float4> taken;
RWStructuredBuffer<Atomic<uint>> uints;
RWStructuredBuffer<Atomic<uint>> lightSums;
RWStructuredBuffer<Atomic<uint>> raySums;
RWStructuredBuffer<float4> light;
RWStructuredBuffer<float4> written;

// A pixel's place in xyz and its depth in w, its normal in the next, and w 0 where it sees the sky.
struct BufferPoints : IVisiblePoints
{
    float3 placeAt(uint index) { return points[index * 2u].xyz; }
    float3 normalAt(uint index) { return points[index * 2u + 1u].xyz; }
    void keepTaken(uint index, float3 light) { taken[index] = float4(light, 1.0); }
    bool seenAt(uint index) { return points[index * 2u].w > 0.0; }
}

// A ray part that meets nothing, as one with no world to meet would end.
struct NoHits : IRayHits
{
    ProbeRay along(float3 origin, float3 way, float start, float end)
    {
        ProbeRay ray;
        ray.ended = RayPast;
        ray.t = end;
        ray.carried = 1.0;
        ray.light = float3(0.0);
        return ray;
    }

    ProbeRay offFace(float3 origin, float3 way, float end) { return along(origin, way, 0.0, end); }

    ProbeRay alongUnlit(float3 origin, float3 way, float start, float end) { return along(origin, way, start, end); }

    ProbeRay offFaceUnlit(float3 origin, float3 way, float end) { return along(origin, way, 0.0, end); }
}

// The uints as a buffer of atomics, since WGSL changes a uint atomically only in an array of
// atomics, and a plain buffer's uint taken atomically compiles to an atomic add on a plain uint,
// which WGSL does not allow.
struct BufferUints : IStoreUints
{
    uint load(uint index) { return uints[index].load(); }
    void store(uint index, uint value) { uints[index].store(value); }
    uint add(uint index, uint value) { return uints[index].add(value); }
    uint compareExchange(uint index, uint expected, uint desired) { return uints[index].compareExchange(expected, desired); }
}

// The sums as two buffers of atomics, each bound whole, as the uints are.
struct BufferSums : IStoreSums
{
    uint loadLight(uint index) { return lightSums[index].load(); }
    void storeLight(uint index, uint value) { lightSums[index].store(value); }
    void addLight(uint index, uint value) { lightSums[index].add(value); }
    uint loadRays(uint index) { return raySums[index].load(); }
    void storeRays(uint index, uint value) { raySums[index].store(value); }
    void addRays(uint index, uint value) { raySums[index].add(value); }
}

struct OneSky : ISky
{
    float3 skyAlong(float3 way) { return float3(1.0); }
}

struct BufferLight : IStoreLight
{
    float4 lightAt(uint index) { return light[index]; }
    void keepLight(uint index, float4 value) { light[index] = value; }
}

float4 handed<P : IVisiblePoints, H : IRayHits, W : IStoreUints, S : IStoreSums, L : IStoreLight>(P seen, H hits, W store,
    S sums, L kept, SplitFrame frame, SplitStore shape, uint index)
{
    if (!seen.seenAt(index))
        return float4(0.0);
    float3 place = seen.placeAt(index);
    ProbeRay ray = hits.along(place, seen.normalAt(index), 0.0, shape.spacing);
    uint slot = store.compareExchange(index % shape.slots, 0u, frame.frame + 1u);
    store.store(shape.slots + slot % shape.slots, store.add(index, 1u) + store.load(index));
    kept.keepLight(index, kept.lightAt(index) + float4(ray.light, ray.carried));
    seen.keepTaken(index, ray.light);
    clearSplitTable(store, frame, shape, index);
    keepSplitProbes(store, frame, shape, index);
    askSeenProbes(seen, hits, store, frame, shape, index);
    askCascadeProbes(store, frame, shape, 0u, index);
    OneSky sky;
    traceSeenRays(seen, hits, store, sums, frame, shape, index);
    askHitProbe(store, frame, shape, place, seen.normalAt(index));
    countSeedAsks(store, frame, shape, index);
    takeSeedAsks(store, frame, shape, index);
    traceSeedRays(hits, store, sums, frame, shape, index);
    keepSplitLight(store, sums, kept, frame, shape, index);
    mergeSplitCascade(hits, store, sums, kept, sky, frame, shape, 0u, index);
    gatherSurface(hits, store, kept, frame, shape, seen, index);
    return float4(place - frame.eye, float(shape.slots + shape.cascades));
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID)
{
    BufferPoints seen;
    NoHits hits;
    BufferUints store;
    BufferSums sums;
    BufferLight kept;
    SplitFrame frame;
    frame.eye = float3(0.0, 1.5, 0.0);
    frame.frame = id.y;
    SplitStore shape = SplitStore(1024u, 0.25, 6u);
    written[id.x] = handed(seen, hits, store, sums, kept, frame, shape, id.x);
}
