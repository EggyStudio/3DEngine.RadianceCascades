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
RWStructuredBuffer<Atomic<uint>> lightSumsPast;
RWStructuredBuffer<Atomic<uint>> raySums;
RWStructuredBuffer<Atomic<uint>> raySumsPast;
RWStructuredBuffer<float4> ownLight;
RWStructuredBuffer<float4> ownLightPast;
RWStructuredBuffer<float4> finestMerged;
RWStructuredBuffer<float4> coarseMerged;
RWStructuredBuffer<float4> coarseMergedPast;
RWStructuredBuffer<float4> written;
RWStructuredBuffer<Atomic<uint>> corners;

// The store's shape as an engine hands it in its constants, its slots, spacing and cascades and its
// pools laid out on the CPU, the side of the square the finest pool's slots cover and the first
// entries of the pools of cascades 1 to 4 in low and 5 to 8 in high (SplitStoreShape.PoolSide,
// SplitStoreShape.PoolFirst).
struct HandShape
{
    uint slots;
    float spacing;
    uint cascades;
    uint side;
    uint4 low;
    uint4 high;
};
ConstantBuffer<HandShape> sent;

// A pixel's place in xyz and its depth in w, its normal in the next, and w 0 where it sees the sky,
// and the corner its ask keeps for its trace in a byte, four pixels to a uint, cleared and set by
// atomics since a pixel's thread shares its uint with three others'.
struct BufferPoints : IVisiblePoints
{
    float3 placeAt(uint index) { return points[index * 2u].xyz; }
    float3 normalAt(uint index) { return points[index * 2u + 1u].xyz; }
    void keepTaken(uint index, float3 light) { taken[index] = float4(light, 1.0); }
    bool seenAt(uint index) { return points[index * 2u].w > 0.0; }

    void keepProbeCorner(uint index, uint corner)
    {
        uint shift = 8u * (index & 3u);
        corners[index >> 2u].and(~(255u << shift));
        corners[index >> 2u].or(corner << shift);
    }

    uint probeCornerAt(uint index) { return (corners[index >> 2u].load() >> (8u * (index & 3u))) & 255u; }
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

// The sums as buffers of atomics, as the uints are, each half in two parts cut where the own
// light is (splitLightCut), as an engine on the least device binds them.
struct BufferSums : IStoreSums
{
    uint cut;

    uint loadLight(uint index) { return index < cut ? lightSums[index].load() : lightSumsPast[index - cut].load(); }

    void storeLight(uint index, uint value)
    {
        if (index < cut)
            lightSums[index].store(value);
        else
            lightSumsPast[index - cut].store(value);
    }

    void addLight(uint index, uint value)
    {
        if (index < cut)
            lightSums[index].add(value);
        else
            lightSumsPast[index - cut].add(value);
    }

    uint loadRays(uint index) { return index < cut ? raySums[index].load() : raySumsPast[index - cut].load(); }

    void storeRays(uint index, uint value)
    {
        if (index < cut)
            raySums[index].store(value);
        else
            raySumsPast[index - cut].store(value);
    }

    void addRays(uint index, uint value)
    {
        if (index < cut)
            raySums[index].add(value);
        else
            raySumsPast[index - cut].add(value);
    }
}

struct OneSky : ISky
{
    float3 skyAlong(float3 way) { return float3(1.0); }
}

// The light in five buffers, the own light and the coarse cascades' merged light each cut at
// splitLightCut and the finest's merged light whole, as an engine on the least device binds it,
// each index counted from where its part starts.
struct BufferLight : IStoreLight
{
    uint ownCut;
    uint own;
    uint coarse;
    uint coarseCut;

    float4 lightAt(uint index)
    {
        return index < ownCut ? ownLight[index] : index < own ? ownLightPast[index - ownCut] : index < coarse ? finestMerged[index - own]
            : index < coarseCut ? coarseMerged[index - coarse] : coarseMergedPast[index - coarseCut];
    }

    void keepLight(uint index, float4 value)
    {
        if (index < ownCut)
            ownLight[index] = value;
        else if (index < own)
            ownLightPast[index - ownCut] = value;
        else if (index < coarse)
            finestMerged[index - own] = value;
        else if (index < coarseCut)
            coarseMerged[index - coarse] = value;
        else
            coarseMergedPast[index - coarseCut] = value;
    }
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
    takeSeenProbes(seen, store, frame, shape, index);
    askCascadeProbes(store, frame, shape, 0u, index);
    OneSky sky;
    NoSplitChanges none;
    traceSeenRays(seen, hits, store, sums, kept, frame, shape, index, none);
    splitHitLight(store, kept, frame, shape, place, seen.normalAt(index), true);
    countSeedAsks(store, frame, shape, index);
    takeSeedAsks(store, frame, shape, index);
    traceSeedRays(hits, store, sums, kept, frame, shape, index, none);
    keepSplitLight(store, sums, kept, frame, shape, index);
    mergeSplitCascade(hits, store, sums, kept, sky, frame, shape, 0u, index);
    keepSplitFacings(store, kept, shape, index);
    gatherSurface(hits, store, kept, frame, shape, seen, index);
    gatherSurface(hits, store, kept, frame, shape, seen, index, splitCornerSights(hits, store, frame, shape, place, seen.normalAt(index)));
    return float4(place, float(shape.slots + shape.cascades));
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID)
{
    BufferPoints seen;
    NoHits hits;
    BufferUints store;
    SplitFrame frame;
    frame.eye = float3(0.0, 1.5, 0.0);
    frame.frame = id.y;
    SplitStore shape = SplitStore(sent.slots, sent.spacing, sent.cascades, sent.side, sent.low, sent.high);
    SplitStore laid = splitLaidOut(shape);
    uint cut = splitLightCut(laid);
    BufferSums sums;
    sums.cut = SplitSumUints * splitLightFirst(laid, cut);
    BufferLight kept;
    kept.ownCut = splitLightFirst(laid, cut);
    kept.own = splitLightFirst(laid, laid.cascades);
    kept.coarse = kept.own + splitMergedFirst(laid, 1u);
    kept.coarseCut = kept.own + splitMergedFirst(laid, cut);
    written[id.x] = handed(seen, hits, store, sums, kept, frame, shape, id.x);
}
