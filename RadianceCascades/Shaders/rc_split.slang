// What an engine hands the passes of split radiance cascades, the passes that keep their store's
// probes, and the gather of a seen point's light from them. The split cascades keep probes only
// near the surfaces the eye sees. Each seen point of a frame inserts the nearest probe of the
// finest cascade into a store keyed by place and cascade, and each probe inserts the nearest probe
// of the cascade above, so the store holds probes where light is read and none in the air of a
// narrow room or inside its walls. Each cascade's probes stand on a grid fixed in the world, the
// finest's spacing the same at every distance from the eye and each above twice the one below, so
// a fixed point is read from the same probes wherever the eye stands. A probe stays in the store,
// its place and its light kept, while the eye moves and turns, until its cascade's pool fills and
// it is among those asked for longest ago. A ray is traced from each seen point, never from a
// probe, and its parts are split by how far along it they lie among the cascades' intervals. Each
// part's light, the share of light it lets through and a count are added to the nearest probe of
// that cascade and to its nearest way, and the store keeps each probe's light as their mean by
// count. The ways a point's rays take turn from frame to frame by the frame's count, so a probe's
// ways over frames cover what one frame's few rays cannot.
//
// An engine gives the seen points through IVisiblePoints, a part of a ray's trace through
// IRayHits, which FieldHits gives from the field's march, the store's memory through IStoreUints,
// IStoreSums and IStoreLight, and each frame's eye and the store's shape by value, as it hands a
// ProbeCascade. The store's uints and sums take only 32-bit atomics on a buffer, an add and a
// compare and exchange, which every target the module compiles to has, and a probe's light is
// added to the sums as a whole number, since an atomic add of a float is not on every target.
//
// The eye's place an engine hands the passes is taken against the frame's origin, a place it keeps
// in doubles at a whole multiple of 512 of the coarsest cascade's spacings along each axis, which
// follows the eye a step at a time. Every other place it hands, the seen points', the corners of
// the field its rays are traced through and the places of their hits, and the boxes a frame
// changed, is taken against the eye as the frame holds it (FrameOrigin.AtEye). The passes keep a
// probe's cell against the frame's origin, for its key and its slot, and work its place against
// the eye from the whole cells between it and the eye's cell and the eye's place within that cell
// (splitPlaceOf). The floats a pass works in are then as small as the store's reach about the eye
// wherever the eye stands from the origin, so a march's steps far from the world's origin round as
// they round near it. The first frame handed against a new origin runs moveSplitOrigin before its
// other passes, which moves the cells the store keeps by the step and leaves its keys, which keep
// the low nine bits of a cell, as they are.
module rc_split;

__exported import rc_probe_passes;

// What the split cascades' passes read of a frame, which the engine fills each frame.
public struct SplitFrame
{
    // The eye's place against the frame's origin, about which a probe's key is read back as its
    // cell and against which every other place the passes are handed is taken (splitPlaceOf).
    public float3 eye;

    // The frame's count from the engine's start, which the ways of a seen point's rays turn by and
    // a probe's age is counted in.
    public uint frame;
}

// The store's shape, which the engine sets once and lays out its uints and its light by, made once
// a dispatch as SplitStore(slots, spacing, cascades, side, low, high), the three and the pools as
// SplitStoreShape lays them out on the CPU, the side of the square the finest pool's slots cover
// (SplitStoreShape.PoolSide) and the first entries of the pools of cascades 1 to 4 in low and 5 to
// 8 in high (SplitStoreShape.PoolFirst), or as SplitStore(slots, spacing, cascades) or the three in
// braces, which hold the three alone. Each pass lays the store out once (splitLaidOut) past the
// tests that end most of its threads, the first own light and merged light of each cascade above
// the finest from the pools' firsts, and the pools first where the shape holds the three alone, and
// hands the shape so laid out to every read under it. So a thread that leaves at its first test
// pays for no layout, and the reads take each first from the shape where they once laid the pools
// out again at every read of the light. The pools' layout takes a root and a division for each
// cascade, which the CPU works out once for every thread of a dispatch, and the light's firsts take
// a running sum of a product a cascade, so a dispatch's constants carry the side and the pools'
// firsts, 36 bytes, where the light's firsts too would take 100 of the 128 bytes of push constants
// every device holds. Every read of a first or a count of the pools or the light (splitPoolFirst,
// splitLightFirst, splitMergedFirst, splitLightAt, splitEntries, splitUints, splitSums and the
// reads that call them) takes a shape laid out, and reads 0 for each first the constructor left
// unset, so an engine's own code that reads one lays its shape out past its own tests as a pass
// does. The three are read through properties without a setter, since a laid shape changed field by
// field would keep the layout of the three before. Each first is kept in a pair of uint4, cascades
// 1 to 4 and 5 to 8, and picked by selects (splitFirstOf), as an array a thread keeps in its own
// memory is one a kernel holds none of, and a first past the count of cascades holds the count of
// the whole, so the first at the count and the last of each pair read the whole and each entry of a
// pool lies under every first past its own cascade.
public struct SplitStore
{
    internal uint finestSlots;
    internal float finestSpacing;
    internal uint cascadeCount;
    internal uint poolSide;
    internal uint4 poolLow;
    internal uint4 poolHigh;
    internal uint4 ownLow;
    internal uint4 ownHigh;
    internal uint4 mergedLow;
    internal uint4 mergedHigh;

    // The most probes of the finest cascade the store holds, a power of two.
    public property uint slots { get { return finestSlots; } }

    // The spacing of the finest cascade's probes, in the engine's world unit.
    public property float spacing { get { return finestSpacing; } }

    // The count of cascades, each spaced twice the one below, with four times its ways and an
    // interval four times as long, at most 8.
    public property uint cascades { get { return cascadeCount; } }

    // The shape of slots, spacing and cascades, its pools not laid out (splitLaidOut).
    public __init(uint slots, float spacing, uint cascades)
    {
        finestSlots = slots;
        finestSpacing = spacing;
        cascadeCount = cascades;
        poolSide = 0u;
        poolLow = uint4(0u);
        poolHigh = uint4(0u);
        ownLow = uint4(0u);
        ownHigh = uint4(0u);
        mergedLow = uint4(0u);
        mergedHigh = uint4(0u);
    }

    // The shape of slots, spacing and cascades with its pools laid out on the CPU, the side of the
    // square the finest pool's slots cover and the first entries of the pools of cascades 1 to 4 in
    // low and 5 to 8 in high, each past the count of cascades the entries of every pool
    // (SplitStoreShape.PoolSide, SplitStoreShape.PoolFirst), its light not laid out (splitLaidOut).
    public __init(uint slots, float spacing, uint cascades, uint side, uint4 low, uint4 high)
    {
        finestSlots = slots;
        finestSpacing = spacing;
        cascadeCount = cascades;
        poolSide = side;
        poolLow = low;
        poolHigh = high;
        ownLow = uint4(0u);
        ownHigh = uint4(0u);
        mergedLow = uint4(0u);
        mergedHigh = uint4(0u);
    }
}

// The shape with its light laid out, the first own light and merged light of each cascade worked
// out from its pools' firsts, its pools laid out first where it holds the three alone, the side of
// the square the finest pool's slots cover (splitPoolSide) and the first of each cascade's pool,
// or the shape as it is where its light is laid out, which the finest's own light is never empty
// for, so a read a pass hands its laid shape to lays nothing out again. A cascade's own light holds
// its ways for each entry of its pool, and above the finest its merged light as many (splitWays,
// splitMergedSlots), so each first of the merged light is the own light's and, for each entry of
// the finest's pool, the slots its merged light holds past its own ways. A pass's tests before it
// lays its shape out read what they need of the pools from the three (splitPoolProbesOf,
// splitPoolFirstOf).
public SplitStore splitLaidOut(SplitStore shape)
{
    if (shape.ownHigh.w != 0u)
        return shape;
    SplitStore laid = shape;
    if (shape.poolSide == 0u)
    {
        uint slots = shape.slots;
        uint cascades = shape.cascades;
        uint side = splitSquareSide(slots);
        uint4 low = uint4(splitPoolCount(slots, side, cascades, 0u), splitPoolCount(slots, side, cascades, 1u),
            splitPoolCount(slots, side, cascades, 2u), splitPoolCount(slots, side, cascades, 3u));
        uint4 high = uint4(splitPoolCount(slots, side, cascades, 4u), splitPoolCount(slots, side, cascades, 5u),
            splitPoolCount(slots, side, cascades, 6u), splitPoolCount(slots, side, cascades, 7u));
        laid.poolSide = side;
        laid.poolLow = splitRunning(low, 0u);
        laid.poolHigh = splitRunning(high, laid.poolLow.w);
    }
    uint4 p = laid.poolLow;
    uint4 q = laid.poolHigh;
    uint o1 = p.x * splitWays(0u);
    uint o2 = o1 + (p.y - p.x) * splitWays(1u);
    uint o3 = o2 + (p.z - p.y) * splitWays(2u);
    uint o4 = o3 + (p.w - p.z) * splitWays(3u);
    uint o5 = o4 + (q.x - p.w) * splitWays(4u);
    uint o6 = o5 + (q.y - q.x) * splitWays(5u);
    uint o7 = o6 + (q.z - q.y) * splitWays(6u);
    uint o8 = o7 + (q.w - q.z) * splitWays(7u);
    uint over = p.x * (splitMergedSlots(0u) - splitWays(0u));
    laid.ownLow = uint4(o1, o2, o3, o4);
    laid.ownHigh = uint4(o5, o6, o7, o8);
    laid.mergedLow = uint4(o1 + over, o2 + over, o3 + over, o4 + over);
    laid.mergedHigh = uint4(o5 + over, o6 + over, o7 + over, o8 + over);
    return laid;
}

// The points of the surfaces the eye sees in a frame, a pixel's place read from its depth and its
// normal from the engine's normals, as the gather reads them (ISurfacePoints), whether the pixel
// sees a surface at all, and which of the eight probes of the finest cascade about its point it
// adds its rays to, kept by the ask for the trace of the same frame.
public interface IVisiblePoints : ISurfacePoints
{
    // Whether the pixel at index sees a surface, false where its depth is the far plane's and it
    // sees the sky, so its point inserts no probe and traces no ray.
    bool seenAt(uint index);

    // Keeps which of the eight probes of the finest cascade about the point at index it adds its
    // rays to, the probe's cell by its low two bits on each axis (splitCornerOf), which
    // askSeenProbes picks by the point's sight of each and traceSeenRays reads back in the same
    // frame (probeCornerAt). Six bits of a byte a pixel hold it, and a pixel the ask passes by
    // keeps none.
    void keepProbeCorner(uint index, uint corner);

    // The corner keepProbeCorner kept for the point at index in the frame, read by a point the ask
    // kept one for.
    uint probeCornerAt(uint index);
}

// A part of a ray from a seen point, where it meets a surface and the light that surface sends
// back along it, which the field's march gives (FieldHits) and an engine that traces rays its own
// way gives as it finds them. The passes trace a seen point's ray once, from its start to the end
// of the coarsest cascade's interval, and split it by where it ended, so a ray that meets nothing
// ends as RayPast at that end and one that leaves the world as RayLeft, the sky's light past it
// read through ISky at the merge, and read a probe's sight of a point along the part between them.
public interface IRayHits
{
    // The part of the ray from origin along way, of unit length, between start and end, how it
    // ended, where along it, the share of light carried through it and the light it met.
    ProbeRay along(float3 origin, float3 way, float start, float end);

    // The part of the ray from origin, a seen point's start off its face (splitRayOrigin), along
    // way, of unit length, from 0 to end, as along gives it with that face read as no hit. The
    // field's march meets nothing while the ray lies in the band it reads the face within, however
    // far it runs along the face, and a ray that goes into the face ends at the field's hit there
    // (traceLeavingRay, and traceLeavingSheets for a binding whose field is the sheets' alone). A
    // binding that traces its scene's meshes in place of the field reads the face alike, skipping
    // the primitive the ray leaves and starting the trace MarchHit of the field's cell at origin
    // along way, the band the march reads a face within, since far from the world's origin the seat
    // lies under a float's precision and a ray from it would meet the faces about its own.
    ProbeRay offFace(float3 origin, float3 way, float end);

    // The part of the ray as along gives it, how it ended, where along it and the share of light
    // carried through it, with no light, for a march whose end alone is read, as the test and the
    // stretch of a part's moved start (splitPartStart) and the merge's march across the gap
    // (splitGapSight) are. A binding's shading of a surface the ray meets is kept out of these
    // marches, so it compiles into the marches whose light a probe keeps alone (addSeenRay), and
    // a hit here asks for no probe.
    ProbeRay alongUnlit(float3 origin, float3 way, float start, float end);

    // The part of the ray as offFace gives it with no light, for the same reason, for the test of
    // a part's moved start, a point's sight of a probe (splitProbeSight) and a probe's sight over
    // its own interval from its place (splitPlaceSight). A probe's place may lie on a face, as a
    // probe of the finest does on its points' floor, and a face whose plane lies within the band
    // behind origin is read as no hit there as at a seen point's start.
    ProbeRay offFaceUnlit(float3 origin, float3 way, float end);
}

// The field F with no light at the surfaces a march meets, its distances, its cells' shares of
// light through and the rest read from F, so a march through it (traceProbeRay, traceLeavingRay)
// ends where the same march through F does and carries the same share, and F's light compiles into
// no such march.
public struct UnlitField<F : IProbeField> : IProbeField
{
    public F field;

    public int cascadeOf(float3 p, float margin) { return field.cascadeOf(p, margin); }
    public float4 cornerAndCell(int cascade) { return field.cornerAndCell(cascade); }
    public int size() { return field.size(); }
    public float4 between(int cascade, float3 cells) { return field.between(cascade, cells); }
    public float4 cellAt(int cascade, int3 cell) { return field.cellAt(cascade, cell); }
    public float3 secondAt(int cascade, int3 cell) { return field.secondAt(cascade, cell); }
    public float3 hitLight(float3 place, float3 way, int cascade, int3 cell) { return float3(0.0); }
    public float throughAt(int cascade, int3 cell) { return field.throughAt(cascade, cell); }
}

// The parts of a ray the field's march gives (traceProbeRay, and traceLeavingRay from a seen
// point's start), the light of a surface it meets as the engine shades it (IProbeField.hitLight),
// each taking at most cap steps, 0 for no count.
public struct FieldHits<F : IProbeField> : IRayHits
{
    public F field;
    public uint cap;

    public ProbeRay along(float3 origin, float3 way, float start, float end)
    {
        NoSteps steps;
        return traceProbeRay(field, origin, way, start, end, cap, steps);
    }

    public ProbeRay offFace(float3 origin, float3 way, float end)
    {
        NoSteps steps;
        return traceLeavingRay(field, origin, way, end, cap, steps);
    }

    public ProbeRay alongUnlit(float3 origin, float3 way, float start, float end)
    {
        NoSteps steps;
        UnlitField<F> unlit = { field };
        return traceProbeRay(unlit, origin, way, start, end, cap, steps);
    }

    public ProbeRay offFaceUnlit(float3 origin, float3 way, float end)
    {
        NoSteps steps;
        UnlitField<F> unlit = { field };
        return traceLeavingRay(unlit, origin, way, end, cap, steps);
    }
}

// The store's uints, which an engine keeps in a buffer of its own and changes atomically. The
// passes lay out in them the table from each probe's key to its entry, each entry's key, the frames
// it was taken and last asked for, its cell and the seed a ray's hit gave it, each cascade's free
// entries and the count of probes standing in each cascade, which an engine may read as a
// dispatch's argument.
public interface IStoreUints
{
    // The uint at index.
    uint load(uint index);

    // Writes value to the uint at index.
    void store(uint index, uint value);

    // Adds value to the uint at index and gives what it held before, an atomic add.
    uint add(uint index, uint value);

    // Writes desired to the uint at index where it holds expected and gives what it held before,
    // an atomic compare and exchange, by which a probe's key takes a slot. It may write nothing
    // and still give expected, as a target's weak form does (splitExchange).
    uint compareExchange(uint index, uint expected, uint desired);
}

// The sums the frame's rays add to each probe's ways, which an engine keeps in buffers of uints of
// its own apart from the store's uints, the light's sums and the rays' apart, and changes
// atomically (splitSums). A storage binding holds 2^27 bytes at most on the least device, which
// the eight uints of a way's sums in one buffer would pass at half the slots a way's float4 of own
// light does, so each half is kept apart, four uints a way as the own light's float4. Each half
// passes the bound at the default shape as the own light does, so an engine on such a device binds
// each in two parts, below SplitSumUints times splitLightFirst at splitLightCut and from there,
// and branches on the index between them, and one on a device that binds more may keep each half
// in one.
public interface IStoreSums
{
    // The uint at index of the light's sums.
    uint loadLight(uint index);

    // Writes value to the uint at index of the light's sums.
    void storeLight(uint index, uint value);

    // Adds value to the uint at index of the light's sums, an atomic add.
    void addLight(uint index, uint value);

    // The uint at index of the rays' sums.
    uint loadRays(uint index);

    // Writes value to the uint at index of the rays' sums.
    void storeRays(uint index, uint value);

    // Adds value to the uint at index of the rays' sums, an atomic add.
    void addRays(uint index, uint value);
}

// The store's light, which an engine keeps in buffers of float4 of its own. The passes lay out in
// it each probe's light along each of its ways, the share let through in w, kept and blended from
// frame to frame, and past it the light merged from the cascades above, which the gather reads,
// the finest's first (splitMergedFirst). A storage binding holds 2^27 bytes at most on the least
// device (SplitBindingLights), which the own light and the coarse cascades' merged light each pass
// at the default shape, so an engine on such a device keeps five buffers and branches on the
// index between them, the own light below splitLightFirst at splitLightCut and from there to
// splitLightFirst over every cascade, past that the finest's merged light below splitMergedFirst
// at cascade 1, and past the own light the coarse cascades' merged light below splitMergedFirst
// at splitLightCut and from there, and one on a device that binds more may keep fewer.
public interface IStoreLight
{
    // The light at index.
    float4 lightAt(uint index);

    // Keeps light at index.
    void keepLight(uint index, float4 light);
}

// A store's light that holds none, for the passes a host hands no light.
struct NoStoreLight : IStoreLight
{
    float4 lightAt(uint index) { return float4(0.0, 0.0, 0.0, -1.0); }
    void keepLight(uint index, float4 light) {}
}

// The boxes of the world whose surfaces or light changed at a frame, which an engine gives the
// passes that send rays (traceSeenRays, traceSeedRays), so a way at rest whose rays may cross one
// takes them at the frame, and keepSplitLight, so each way whose rays may cross one lets what it
// kept go. A box of surfaces is a build's of the field plan, the meshes that came, went or moved
// within its cascade grown by its cell, given on the frame whose rays first meet the cascade as
// built, its last part's. A box of light bounds every surface whose light the change alters, since
// the hits on each such surface send another light from that frame on, so a lamp switched or moved
// gives its place grown along each axis by its range, the distance past which its light on a
// surface falls below what the field's cells keep, and the sun or the sky gives the field's whole
// extent. A way given a box every frame holds that frame's rays alone. An engine tells every change
// of the scene's light, the sky's and the sun's among them, since a way at rest sends no ray that
// would find one (splitWayTakes) and merges none of the sky's light anew (splitWayMerges), so a
// change untold stays out of the light of the ways at rest until one told crosses them.
public interface ISplitChanges
{
    // The count of boxes the frame changed.
    uint changes();

    // The least and greatest corners of the box at k.
    float3 changeLow(uint k);
    float3 changeHigh(uint k);
}

// No box changed, as a scene that holds still gives.
public struct NoSplitChanges : ISplitChanges
{
    public uint changes() { return 0u; }
    public float3 changeLow(uint k) { return float3(0.0); }
    public float3 changeHigh(uint k) { return float3(0.0); }
}

// The ways of a probe of the finest cascade, each cascade above having four times as many.
public static const uint SplitBaseWays = 32u;

// The entry of a table's slot whose key no entry of the pools holds, where the pool was full or
// the thread that took the slot this frame has yet to give it one.
public static const uint SplitNone = 0xFFFFFFFFu;

// The entry of a table's slot whose key takes no entry for the rest of the frame, a seed a ray's
// hit asked for where one asked for about it goes before it (countSeedAsks), or a probe whose entry
// went to one its pool refused (splitServeRefused). A probe short of an entry holds SplitNone
// instead.
public static const uint SplitLeft = 0xFFFFFFFEu;

// The uints of the ask each slot of the table keeps beside it for a seed the hits ask for at a
// frame (askHitProbe), the place and normal of one of those hits in four parts, each with that
// hit's mark above it, and the count of the hits that asked for it.
public static const uint SplitAskUints = 5u;

// The bins the seeds asked for at a frame are counted in by the level of the hits asking for each
// (splitSeedLevel), an eighth of the bins to each level, and within it by their order
// (splitSeedOrder), so the finest pool takes the first of them whatever order the threads reach it
// in (takeSeedAsks).
public static const uint SplitSeedBins = 256u;

// The bins the seen points' probes the store holds none of at a frame are counted in by their
// distance from the eye's in the finest cells, a cell to a bin and those past the last in the
// last, so a pool too small for them all takes the nearest whatever order the threads reach it in
// (takeSeenProbes).
public static const uint SplitSeenBins = 256u;

// The uints ahead of the ages' counts, four for each of at most eight cascades, its free entries'
// count, the count of those taken this frame, the count of its probes standing and the count of
// those taken the frame before, and past them the finest's count of probes refused
// (SplitSeenRefused).
public static const uint SplitCounts = 33u;

// The uint past the counts of the cascades that counts the seen points' probes the finest pool had
// no room for at the frame (takeSeenProbes), those splitServeRefused then gives an entry among
// them. The finest's count of probes taken leaves them out, since takeSeenProbes reads its free
// entries by it and splitRoom the next frame's room.
public static const uint SplitSeenRefused = 32u;

// The bins the store counts each cascade's probes in by how many frames ago each was last asked for
// (splitAge, splitAgeBin), one for each of the first 16 frames and one for each doubling past them,
// and the finest cascade's probes holding a seed apart (askHitProbe).
public static const uint SplitAgeBins = 32u;

// The uints of an entry of a pool, its key, the frame it was last asked for, the frame it was
// taken, in the finest cascade the place of the seed a ray's hit gave it (askHitProbe), 0 where it
// holds none, and in those above the last frame a seed or a probe fed by seeds that leads up to it
// stood, 0 where one that seen points feed has led up to it (splitSeedFed), its cell along x, y and
// z, the seed's normal, the width of the finest cells of the field that have held its place, 0
// before any have, the frame finer ones last came to, the most rays each of its ways kept its light
// as the mean of there (splitWakeKept), and the frame a change last let a way of a probe of the
// finest cascade go (keepSplitLight), 0 before any has.
public static const uint SplitEntryUints = 12u;

// The rays a way keeps its light as the mean of at the frame finer cells of the field come to hold
// its probe, up to SplitKeptRays, where the cells before were as wide as its cascade's spacing
// (splitWakeKept).
public static const float SplitWakeRays = 512.0;

// How many times an exchange that wrote nothing is made again (splitExchange), past any run of such
// failures a device's threads are known to meet.
static const uint SplitSwapTries = 8u;

// The bit of a table's slot's entry that marks the point whose thread takes the slot's probe for
// all its points (takeSeenProbes), the point's index in the bits below it, which it writes over
// with an entry or with SplitLeft before its pass ends.
static const uint SplitTaker = 0x80000000u;

// How many slots of the table a key's search passes along from its own before it gives up, which
// at a table eight times the finest pool's slots is past any run a key meets but one built to meet
// it.
static const uint SplitSearch = 32u;

// The probes along a side of the square of the finest cascade's probes the store's slots cover,
// the fewest whose square holds the slots, as splitLaidOut keeps it.
public uint splitPoolSide(SplitStore shape)
{
    return shape.poolSide;
}

// The fewest probes along a side of a square that holds slots.
uint splitSquareSide(uint slots)
{
    uint side = uint(sqrt(float(slots)));
    while (side * side < slots)
        side++;
    while (side > 1u && (side - 1u) * (side - 1u) >= slots)
        side--;
    return side;
}

// The running sums of four counts from first, each the first of the cascade past its count's.
uint4 splitRunning(uint4 counts, uint first)
{
    return first + uint4(counts.x, counts.x + counts.y, counts.x + counts.y + counts.z, counts.x + counts.y + counts.z + counts.w);
}

// The first of cascade from 1 to 8 a pair of uint4 of the shape holds, cascades 1 to 4 in low and
// 5 to 8 in high, and 0 for the finest.
uint splitFirstOf(uint4 low, uint4 high, uint cascade)
{
    uint4 four = cascade > 4u ? high : low;
    uint k = (cascade - 1u) & 3u;
    uint first = k == 0u ? four.x : k == 1u ? four.y : k == 2u ? four.z : four.w;
    return cascade == 0u ? 0u : first;
}

// The entries of cascade's pool, the store's slots for the finest, and for cascades 1 to 5 a
// share of the square of the probes of its spacing across the square the finest pool's slots
// cover (splitPoolSide) with six rows more along each edge, in hundredths (splitPoolHundredths),
// no more than the slots, and for cascades 6 and 7 twice that square with a row more along each
// edge. The probes a surface's points ask for of a cascade above run past the surface's edges and
// across its thickness, and probes of the finest standing apart, as a room's points seen sparsely
// and the seeds a ray's hits ask for are, each ask for a probe of the cascade above of their own
// rather than one for four, so a small store asks more of its coarse pools against the square
// than a large one, which the six rows hold with one share at every count of slots.
// SplitStoreShape.PoolProbes holds the readings each share is set from.
public uint splitPoolProbes(SplitStore shape, uint cascade)
{
    return splitPoolProbesOf(shape.slots, shape.poolSide, cascade);
}

// The hundredths of the square with six rows more along each edge that the pool of cascade 1 to 5
// holds (splitPoolProbes), past the most probes read asked of the cascade against it.
uint splitPoolHundredths(uint cascade)
{
    return cascade == 1u ? 251u : cascade == 2u ? 343u : cascade == 3u ? 370u : cascade == 4u ? 225u : 125u;
}

// The entries of cascade's pool for a store of slots whose square has side probes along a side
// (splitPoolProbes).
uint splitPoolProbesOf(uint slots, uint side, uint cascade)
{
    if (cascade == 0u)
        return slots;
    uint across = (side + (1u << cascade) - 1u) >> cascade;
    uint wide = across + 6u;
    uint along = across + 2u;
    uint probes = cascade < 6u ? (splitPoolHundredths(cascade) * wide * wide + 99u) / 100u : 2u * along * along;
    return min(probes, slots);
}

// The entries of cascade's pool, none past the count of cascades, as splitLaidOut sums them.
uint splitPoolCount(uint slots, uint side, uint cascades, uint cascade)
{
    return cascade < cascades ? splitPoolProbesOf(slots, side, cascade) : 0u;
}

// The first entry of cascade's pool for a store of slots whose square has side probes along a side,
// summed over the pools below it, as a pass's tests read it before the pass lays its shape out.
uint splitPoolFirstOf(uint slots, uint side, uint cascade)
{
    uint first = 0u;
    for (uint c = 0u; c < cascade; c++)
        first += splitPoolProbesOf(slots, side, c);
    return first;
}

// The first entry of cascade's pool, the pools laid out one after another from the finest.
public uint splitPoolFirst(SplitStore shape, uint cascade)
{
    return splitFirstOf(shape.poolLow, shape.poolHigh, cascade);
}

// The entries of every pool, the last first of the pools the shape keeps.
public uint splitEntries(SplitStore shape)
{
    return shape.poolHigh.w;
}

// The cascade whose pool holds entry, the count of the firsts above the finest's it lies at or
// past, the coarsest for an entry past every pool.
public uint splitCascadeOf(SplitStore shape, uint entry)
{
    uint4 past = select(shape.poolLow <= entry, uint4(1u), uint4(0u)) + select(shape.poolHigh <= entry, uint4(1u), uint4(0u));
    return min(past.x + past.y + past.z + past.w, shape.cascades - 1u);
}

// The slots of the table, eight for each of the finest pool's entries, so the pools' entries fill
// under 41 hundredths of them from 1,024 slots, since a probe whose key meets every slot its search
// passes held by other keys as the store keeps it is let go though asked for (keepSplitProbes).
// SplitStoreShape.TableSlots holds the readings of how full the table may stand.
public uint splitTableSlots(SplitStore shape)
{
    return 8u * shape.slots;
}

// The first uint of the ages' counts of a frame, SplitAgeBins for each cascade and SplitAgeBins
// past them for the finest cascade's probes holding a seed, one half for the frames of even count
// and the other for those of odd, so a frame's clearSplitTable counts into one while it empties the
// other for the frame after.
public uint splitAgesAt(SplitStore shape, uint frame)
{
    return SplitCounts + (frame & 1u) * SplitAgeBins * (shape.cascades + 1u);
}

// The first uint of the table, each slot two, its key and its entry.
public uint splitTableAt(SplitStore shape)
{
    return SplitCounts + 2u * SplitAgeBins * (shape.cascades + 1u);
}

// The first uint of the asks, SplitAskUints for each slot of the table in the slots' order.
public uint splitAsksAt(SplitStore shape)
{
    return splitTableAt(shape) + 2u * splitTableSlots(shape);
}

// The first uint of the counts of the seeds asked for at a frame by their level and order,
// SplitSeedBins, and past them the count of seeds the finest pool takes at the frame
// (countSeedAsks).
public uint splitSeedBinsAt(SplitStore shape)
{
    return splitAsksAt(shape) + SplitAskUints * splitTableSlots(shape);
}

// The first uint of the pools, each entry SplitEntryUints. The light an entry keeps from the
// probe that held it before is read as none from the frame it is taken.
public uint splitPoolAt(SplitStore shape)
{
    return splitSeenBinsAt(shape) + SplitSeenBins + 3u;
}

// The first uint of the counts of the seen points' probes the store holds none of at a frame by
// their distance from the eye (SplitSeenBins), past them the bin each of two frames refused its
// first probe at, one more than the bin, or 0 where it refused none, and after those the count of
// the refused probes whose keys a frame queues for splitServeRefused (takeSeenProbes).
public uint splitSeenBinsAt(SplitStore shape)
{
    return splitSeedBinsAt(shape) + SplitSeedBins + 1u;
}

// The bin of SplitSeenBins the probe of the finest cascade at cell is counted in at the frame.
uint splitSeenBin(SplitFrame frame, SplitStore shape, int3 cell)
{
    return min(uint(length(float3(cell - splitEyeNearest(frame, shape, 0u)))), SplitSeenBins - 1u);
}

// The count of the probes of the finest cascade the pool refused at the frame whose keys the free
// list keeps past its free entries for splitServeRefused (takeSeenProbes).
uint splitSeenServedAt(SplitStore shape)
{
    return splitSeenBinsAt(shape) + SplitSeenBins + 2u;
}

// The uint holding the bin the frame refused its first seen point's probe at (takeSeenProbes).
uint splitSeenEdgeAt(SplitFrame frame, SplitStore shape, uint at)
{
    return splitSeenBinsAt(shape) + SplitSeenBins + (at & 1u);
}

// The first uint of the free lists, each cascade's free entries from its pool's first and past them
// the keys of the probes the frame asked for that found none free (askSplitProbe).
public uint splitFreeAt(SplitStore shape)
{
    return splitPoolAt(shape) + SplitEntryUints * splitEntries(shape);
}

// The first uint of the finest's kept sights, four uints a way of the finest's own light laid out
// as that light is (splitLightAt), each the sight over the way's own interval from its probe's
// place along one of the four ways of cascade 1 within it (splitChildWay), kept over the way's
// fresh frames (splitKeptSight).
public uint splitSightAt(SplitStore shape)
{
    return splitFreeAt(shape) + splitEntries(shape);
}

// The first uint of the marks of light a change moved, its first the frame after the last at which
// a way was let go (keepSplitLight with changes), its second the frame after the last at which the
// merge marked a way holding light so let go (mergeSplitCascade), its third the frame after the
// last at which a change let a way go by crossing it (splitWayCrosses), then a bit a way of the
// probes' own light laid out as that light is (splitLightAt), set where the way's merged light
// holds such light, so a probe of the finest holds its ways' bits in one uint, then as many bits
// again, set where a ray of the way met a face whose light it reads from a way so marked
// (addSeenRay).
public uint splitMarkAt(SplitStore shape)
{
    return splitSightAt(shape) + 4u * shape.slots * splitWays(0u);
}

// The uints of each of the two planes of bits past splitMarkAt's first three, a bit a way of the
// probes' own light.
uint splitMarkWords(SplitStore shape)
{
    return (shape.ownHigh.w + 31u) / 32u;
}

// The first uint of the ways that merge at the frame, a bit a way of the probes' own light past the
// marks' two planes. keepSplitLight sets it where it keeps the way's light anew and clears it where
// not, and the merge sets it where the way reads one above it so set (splitWayMerges), so a way
// whose light and whose light above both stand keeps its merged light, and a probe of the finest
// with no way set its facing light (keepSplitFacings).
uint splitStirredAt(SplitStore shape)
{
    return splitMarkAt(shape) + 3u + 2u * splitMarkWords(shape);
}

// The first of the uints past those that sum, for each of the last three frames and each
// cascade, how far the light of the cascade's ways taking frames alone moved over the frame, eight
// uints a cascade (SplitSettleUints), which keepSplitLight reads at the frame after to tell when a
// way's frames taken alone end.
uint splitSettleAt(SplitStore shape)
{
    return splitStirredAt(shape) + splitMarkWords(shape);
}

// The uints the store lays out.
public uint splitUints(SplitStore shape)
{
    return splitSettleAt(shape) + SplitSettleUints;
}

// The uints of each half of the sums the seen points' rays add to each probe's ways (IStoreSums),
// SplitSumUints a way in each laid out as the probes' own light is (splitLightAt). The light's half
// holds the light along the way in red, green and blue and the share that left the world, and the
// rays' half the share let through past the way's interval, the count of rays, the mean of the
// squares of the light its frames brought with the sum of its frames past its light in the low 8
// bits, and the share that left the world its kept light holds, as a float, the last two of which
// the way keeps beside its light (keepSplitLight). Each light and share of a frame is a whole
// number of SplitSumScale, and the count keeps the parts of the frame's rays (SplitRayParts) in its
// low SplitCountBits and above them the parts of those the way's kept light is the mean of.
public uint splitSums(SplitStore shape)
{
    return SplitSumUints * shape.ownHigh.w;
}

// The ways of a probe of cascade.
public uint splitWays(uint cascade)
{
    return SplitBaseWays << (2u * cascade);
}

// The first float4 of cascade's own light, each cascade's light every way of every entry of its
// pool, the cascades one after another from the finest.
public uint splitLightFirst(SplitStore shape, uint cascade)
{
    return splitFirstOf(shape.ownLow, shape.ownHigh, cascade);
}

// The ways of a probe of cascade's merged light, cascade 1's at the finest and its own at each
// cascade above. The gather reads the finest probes' merged light alone, each way by the cosine at
// its middle, which stands for light falling unevenly across the way, and through the finest's 16
// ways a half it reads a point by a lamp's edge under its trace past the bound of the lamp's edge
// test even where each way holds its exact mean. So the merge into the finest keeps its light
// along each of the four ways of cascade 1 within each of its ways (mergeSplitCascade), and the
// light the probe keeps facing each of the gather normals, which the gather reads, weighs each of
// those by its own cosine (keepSplitFacings).
public uint splitMergedWays(uint cascade)
{
    return splitWays(max(cascade, 1u));
}

// The float4 a probe of cascade's merged light holds, its merged ways (splitMergedWays) and at the
// finest past them the mean of the four within each of its own ways (splitFinestMeanAt), past
// those its light facing each of the facing normals (splitFacingAt), which a ray's hit reads
// (splitHitLight) in four reads where the means take one for each way its face sees, and past
// those its light facing each of the gather normals (splitGatherFacingAt), which a point's gather
// reads (splitSeenLight) in four reads where its merged ways take one for each way its face sees.
// A pass that reads a probe's merged ways loops over splitMergedWays, and the merged light is laid
// out a probe every splitMergedSlots.
public uint splitMergedSlots(uint cascade)
{
    return splitMergedWays(cascade) + (cascade == 0u ? splitWays(0u) + SplitFacings + SplitGatherFacings : 0u);
}

// The first float4 of cascade's merged light past the probes' own light (splitLightFirst over every
// cascade), each cascade's merged light its slots (splitMergedSlots) for every entry of its pool,
// the cascades one after another from the finest, so the finest's merged light ends where
// cascade 1's starts, the bound between the two buffers of merged light an engine on the least
// device keeps (IStoreLight).
public uint splitMergedFirst(SplitStore shape, uint cascade)
{
    return splitFirstOf(shape.mergedLow, shape.mergedHigh, cascade);
}

// The float4 of light a storage binding holds on the least device, its 2^27 bytes, which each part
// of the store's light and of each half of its sums an engine binds holds within (splitLightCut).
public static const uint SplitBindingLights = 1u << 23;

// The cascade at which an engine on the least device cuts the probes' own light, each half of the
// sums and the coarse cascades' merged light into two bindings each, the own light and the sums
// below splitLightFirst at it and from there, and the coarse merged light below splitMergedFirst
// at it and from there, so the light's passes branch on the index at those two bounds. It is the
// least cascade from 2 whose own light with every cascade's above it holds within a binding
// (SplitBindingLights), and no further than the coarsest, so each part of the coarse merged light
// holds a cascade where the store has three or more. A cascade's merged light above the finest
// takes as many float4 as its own, and a way's sums in either half take four uints, as many bytes
// as its float4, so the own light's cut bounds the sums' and the coarse merged light's.
// SplitStoreShape.LightCut gives it an engine's buffers are sized by.
public uint splitLightCut(SplitStore shape)
{
    uint own = splitLightFirst(shape, shape.cascades);
    uint cut = min(2u, shape.cascades - 1u);
    while (cut + 1u < shape.cascades && own - splitLightFirst(shape, cut) > SplitBindingLights)
        cut++;
    return cut;
}

// Where the light of entry's probe along its way lies in the store's light, its own as its rays
// keep it, the way one of its cascade's (splitWays), or the light merged from the cascades above,
// the way one of its merged slots (splitMergedSlots), its merged ways first, which at the finest
// are cascade 1's. The probes' own light of every cascade comes first (splitLightFirst) and the
// merged after it (splitMergedFirst).
public uint splitLightAt(SplitStore shape, uint entry, uint way, bool merged)
{
    return splitLightOf(shape, splitCascadeOf(shape, entry), entry, way, merged);
}

// Where the light of entry's probe along its way lies as splitLightAt gives it, for a caller that
// knows the cascade its probe stands in, which spares the search over the pools' bounds
// (splitCascadeOf) at each read. The finest's pool, own light and merged light each start at 0, so
// a read of the finest that gives its cascade as 0 takes the index from entry and way alone.
uint splitLightOf(SplitStore shape, uint cascade, uint entry, uint way, bool merged)
{
    uint at = entry - splitPoolFirst(shape, cascade);
    if (merged)
        return shape.ownHigh.w + splitMergedFirst(shape, cascade) + at * splitMergedSlots(cascade) + way;
    return splitLightFirst(shape, cascade) + at * splitWays(cascade) + way;
}

// Where the mean of the finest probe at entry's merged light along the four ways of cascade 1
// within way, one of the finest's own ways, lies, past its merged ways (splitMergedSlots).
uint splitFinestMeanAt(SplitStore shape, uint entry, uint way)
{
    return splitLightOf(shape, 0u, entry, splitMergedWays(0u) + way, true);
}

// Where the light of the finest probe at entry facing the facing normal of index facing
// (splitFacing) lies, past the means within its own ways (splitFinestMeanAt), the facing normals
// one after another.
uint splitFacingAt(SplitStore shape, uint entry, uint facing)
{
    return splitLightOf(shape, 0u, entry, splitMergedWays(0u) + splitWays(0u) + facing, true);
}

// Where the light of the finest probe at entry facing the gather normal of index facing
// (splitGatherFacing) lies, past its light facing the facing normals (splitFacingAt), the gather
// normals one after another.
uint splitGatherFacingAt(SplitStore shape, uint entry, uint facing)
{
    return splitFacingAt(shape, entry, SplitFacings + facing);
}

// The float4 of light the store lays out, the probes' own and the merged.
public uint splitLights(SplitStore shape)
{
    return shape.ownHigh.w + shape.mergedHigh.w;
}

// The spacing of the probes of cascade, the finest spacing twice over for each cascade above.
public float splitSpacing(SplitStore shape, uint cascade)
{
    return shape.spacing * exp2(float(cascade));
}

// The cell of the finest cascade the eye lies in, against the frame's origin.
int3 splitEyeCell(SplitFrame frame, SplitStore shape)
{
    return int3(floor(frame.eye / shape.spacing));
}

// The eye's place within the finest cell it lies in, from the cell's least corner. A place against
// the eye moved by it stands against that corner, a whole count of finest spacings from every
// probe, so the passes work places and cells together from small floats and whole cells alone.
float3 splitEyeRest(SplitFrame frame, SplitStore shape)
{
    return frame.eye - float3(splitEyeCell(frame, shape)) * shape.spacing;
}

// The place of the probe at cell of cascade against the eye, from the whole finest cells between
// the probe's and the eye's cell and the eye's place within its cell, so it rounds as a place near
// the frame's origin rounds wherever the eye stands from that origin.
public float3 splitPlaceOf(SplitFrame frame, SplitStore shape, uint cascade, int3 cell)
{
    int3 cells = cell * int(1u << cascade) - splitEyeCell(frame, shape);
    return float3(cells) * shape.spacing - splitEyeRest(frame, shape);
}

// The cell of the finest cascade whose least corner lies nearest p at or below it along each axis,
// p taken against the eye, with p's place from that corner as a share of the finest spacing in f.
public int3 splitFinestCell(SplitFrame frame, SplitStore shape, float3 p, out float3 f)
{
    float3 g = (p + splitEyeRest(frame, shape)) / shape.spacing;
    float3 whole = floor(g);
    f = g - whole;
    return splitEyeCell(frame, shape) + int3(whole);
}

// The cell of cascade whose least corner lies nearest p at or below it along each axis, p taken
// against the eye as splitNearestCell takes it, with p's place from that corner as a share of the
// cascade's spacing in f.
int3 splitCascadeCell(SplitFrame frame, SplitStore shape, uint cascade, float3 p, out float3 f)
{
    int3 eye = splitEyeCell(frame, shape);
    int3 high = eye >> int(cascade);
    int3 low = eye - (high << int(cascade));
    float3 g = (float3(low) + (p + splitEyeRest(frame, shape)) / shape.spacing) / exp2(float(cascade));
    float3 whole = floor(g);
    f = g - whole;
    return high + int3(whole);
}

// The cell of the probe of cascade nearest p, p taken against the eye, the probes standing at
// whole multiples of their spacing from the frame's origin. The eye's finest cell is parted into
// the cascade's whole cells and the finest cells left over, so the rounding works from p's small
// place and whole cells alone.
public int3 splitNearestCell(SplitFrame frame, SplitStore shape, uint cascade, float3 p)
{
    int3 eye = splitEyeCell(frame, shape);
    int3 high = eye >> int(cascade);
    int3 low = eye - (high << int(cascade));
    float3 g = (p + splitEyeRest(frame, shape)) / shape.spacing;
    return high + int3(floor((float3(low) + g) / exp2(float(cascade)) + 0.5));
}

// The cell of the probe of cascade nearest the eye, against the frame's origin, about which a key
// is read back as its cell (splitCellOf).
int3 splitEyeNearest(SplitFrame frame, SplitStore shape, uint cascade)
{
    return int3(floor(frame.eye / splitSpacing(shape, cascade) + 0.5));
}

// The key of the probe at cell of cascade, the cascade one up in the top five bits so no key is
// 0, which marks a slot empty, and the low nine bits of the cell along each axis, which tell apart
// the probes within 256 cells of the eye's.
public uint splitKey(uint cascade, int3 cell)
{
    uint3 low = uint3(cell) & 511u;
    return ((cascade + 1u) << 27) | (low.x << 18) | (low.y << 9) | low.z;
}

// The cascade of the probe of key.
public uint splitCascadeOfKey(uint key)
{
    return (key >> 27) - 1u;
}

// The cell of the probe of key, the one whose low nine bits along each axis are the key's within
// 256 cells of the eye's, which every probe the store keeps is (splitReadsBack).
public int3 splitCellOf(SplitFrame frame, SplitStore shape, uint key)
{
    int3 eye = splitEyeNearest(frame, shape, splitCascadeOfKey(key));
    int3 low = int3((key >> 18) & 511u, (key >> 9) & 511u, key & 511u);
    int3 off = (low - eye) & 511;
    return eye + off - select(off >= 256, int3(512), int3(0));
}

// Whether the store holds a probe for the point at p, taken against the eye, every point within
// 254 of the finest spacings of the eye along each axis, past which a probe's key would read back
// as another cell. A point it does not hold asks for no probe, sends no ray and gathers no light,
// and the engine gives its pixel the far light it gives the sky, or raises the store's spacing so
// it holds its scene.
public bool splitHolds(SplitFrame frame, SplitStore shape, float3 p)
{
    float3 d3 = abs(p);
    return max(d3.x, max(d3.y, d3.z)) <= 254.0 * shape.spacing;
}

// Whether the entry of a pool whose uints begin at at holds a probe whose key reads back as the
// cell it keeps, which it does while that cell lies within 256 of its cascade's cells of the
// eye's along each axis. Past them the key would read back as another cell, nearer the eye, and
// the probe's light would be read there.
bool splitReadsBack<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint at)
{
    uint key = uints.load(at);
    int3 cell = int3(asint(uints.load(at + 4u)), asint(uints.load(at + 5u)), asint(uints.load(at + 6u)));
    return key != 0u && all(splitCellOf(frame, shape, key) == cell);
}

// The bin of the ages' counts a probe last asked for age frames ago is counted in, its age for
// the first 16 and past them one for each doubling, the last holding every probe asked for 2^19
// frames ago or more.
uint splitAgeBin(uint age)
{
    return age < 16u ? age : min(12u + firstbithigh(age), SplitAgeBins - 1u);
}

// A uint's bits mixed so that neighboring uints give unrelated ones, by which a key finds its slot
// and a point's rays their offset.
uint splitMix(uint h)
{
    h ^= h >> 16;
    h *= 0x7feb352du;
    h ^= h >> 15;
    h *= 0x846ca68bu;
    h ^= h >> 16;
    return h;
}

// The slot of the table a key's search passes at its kth step.
uint splitSlotAt(SplitStore shape, uint key, uint k)
{
    return splitTableAt(shape) + 2u * splitSlotIndex(shape, key, k);
}

// The index of the slot of the table a key's search passes at its kth step.
uint splitSlotIndex(SplitStore shape, uint key, uint k)
{
    return (splitMix(key) + k) & (splitTableSlots(shape) - 1u);
}

// The entry of the probe of key, or SplitNone where the store holds none this frame, a key left
// without one (SplitLeft) holding none.
public uint findSplitProbe<W : IStoreUints>(W uints, SplitStore shape, uint key)
{
    uint slot;
    return findSplitProbe(uints, shape, key, slot);
}

// The same with the index of the slot of the table key stands in, SplitNone where it stands in
// none.
uint findSplitProbe<W : IStoreUints>(W uints, SplitStore shape, uint key, out uint slot)
{
    slot = SplitNone;
    for (uint k = 0u; k < SplitSearch; k++)
    {
        uint at = splitSlotAt(shape, key, k);
        uint held = uints.load(at);
        if (held == key)
        {
            slot = splitSlotIndex(shape, key, k);
            uint entry = uints.load(at + 1u);
            return entry < SplitLeft ? entry : SplitNone;
        }
        if (held == 0u)
            return SplitNone;
    }
    return SplitNone;
}

// The uint of the asks that counts the seen points that ask for the probe standing in slot at the
// frame (askSeenProbes), by which they share its rays (traceSeenRays), and for a slot of a cascade
// above the finest whose probe its pool refused an entry the probes of the cascade below that seen
// points led to and that lead up to it (splitAskAbove). It lies in the slot's ask for a seed
// (askHitProbe), which no hit writes where the probe stands, and is emptied with it at every frame
// (clearSplitTable). A count kept in the probe's entry would miss the points that ask at the frame
// it is taken before the thread that takes it has written the entry.
uint splitAskersAt(SplitStore shape, uint slot)
{
    return splitAsksAt(shape) + SplitAskUints * slot + SplitAskUints - 1u;
}

// Writes desired to the uint at index where it holds expected and gives what it held before, as
// IStoreUints.compareExchange does, on a target too whose exchange may write nothing and still give
// the value it expected, as WGSL's and Metal's may. The uint is loaded after each such exchange,
// which stands where it holds desired and is made again where it still holds expected. After
// SplitSwapTries of them it gives the opposite of expected in every bit, which is never expected,
// so no claim reads as won with nothing written, one of an entry that expects SplitNone among them.
// For a claim of an empty slot that is SplitNone, which is no key, and the claim goes on to the
// next slot. Two threads that write the same value may both read it as theirs, so a claim one
// thread alone may win writes a value of its own.
uint splitExchange<W : IStoreUints>(W uints, uint index, uint expected, uint desired)
{
    for (uint t = 0u; t < SplitSwapTries; t++)
    {
        uint was = uints.compareExchange(index, expected, desired);
        if (was != expected)
            return was;
        if (uints.load(index) == desired)
            return expected;
    }
    return ~expected;
}

// Asks for the probe of key in a frame. Where the store holds it, it is marked asked for in the
// frame, and where it does not, the thread that takes its key's slot of the table takes an entry of
// its cascade's pool for it, the light that entry keeps read as none from the frame it is taken.
// Gives its entry, or SplitNone where the table or the pool is full or another thread took its slot
// this frame and has yet to give it one, which marks it asked for itself. A key a full pool refuses
// an entry is kept in the pool's free list past the entries free there, where askCascadeProbes
// finds it. Two threads that both read a refused key as theirs (splitExchange) keep it there twice,
// and askCascadeProbes may then serve it two entries. The slot leads to the one written last, and
// keepSplitProbes frees the other at the frame after.
public uint askSplitProbe<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint key)
{
    for (uint k = 0u; k < SplitSearch; k++)
    {
        uint slot = splitSlotAt(shape, key, k);
        uint held = splitExchange(uints, slot, 0u, key);
        if (held == 0u)
        {
            uint cascade = splitCascadeOfKey(key);
            uint taken = uints.add(4u * cascade + 1u, 1u);
            if (taken >= uints.load(4u * cascade))
            {
                if (taken < splitPoolProbes(shape, cascade))
                    uints.store(splitFreeAt(shape) + splitPoolFirst(shape, cascade) + taken, key);
                return SplitNone;
            }
            // The entry is this thread's alone, so of two that both read the key as theirs one
            // gives the slot its entry, and the other's stays free from the frame after
            // (keepSplitProbes).
            uint entry = uints.load(splitFreeAt(shape) + splitPoolFirst(shape, cascade) + taken);
            if (splitExchange(uints, slot + 1u, SplitNone, entry) != SplitNone)
                return SplitNone;
            splitTakeEntry(uints, frame, shape, key, entry, frame.frame, cascade > 0u ? frame.frame : 0u, 0u);
            return entry;
        }
        if (held == key)
        {
            uint entry = uints.load(slot + 1u);
            if (entry >= SplitLeft)
                return SplitNone;
            uints.store(splitPoolAt(shape) + SplitEntryUints * entry + 1u, frame.frame);
            return entry;
        }
    }
    return SplitNone;
}

// Writes into entry the probe of key taken at the frame, asked for at asked, and the seed's place
// and normal it holds, 0 for none, a probe above the finest taken with the mark of seeds alone in
// the place's stead (splitSeedFed), and counts it standing.
void splitTakeEntry<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint key, uint entry, uint asked, uint seed,
    uint normal)
{
    uint at = splitPoolAt(shape) + SplitEntryUints * entry;
    int3 cell = splitCellOf(frame, shape, key);
    uints.store(at, key);
    uints.store(at + 1u, asked);
    uints.store(at + 2u, frame.frame);
    uints.store(at + 3u, seed);
    uints.store(at + 4u, asuint(cell.x));
    uints.store(at + 5u, asuint(cell.y));
    uints.store(at + 6u, asuint(cell.z));
    uints.store(at + 7u, normal);
    uints.store(at + 8u, 0u);
    uints.store(at + 9u, 0u);
    uints.store(at + 10u, 0u);
    uints.store(at + 11u, 0u);
    uints.add(4u * splitCascadeOfKey(key) + 2u, 1u);
}

// The entries the pool of cascade keeps free at a frame for the probes the frame takes, twice
// taken, the probes taken the frame before, and at least a sixteenth of its entries and at most
// half of them (splitKeptBins). The coarsest above the finest keeps half free always, since no pass
// serves a probe it refuses (askCascadeProbes).
uint splitRoom(SplitStore shape, uint cascade, uint taken)
{
    uint pool = splitPoolProbes(shape, cascade);
    return clamp(2u * taken, cascade > 0u && cascade + 1u == shape.cascades ? pool / 2u : pool / 16u, pool / 2u);
}

// Sets bit in the uint at index, whose other bits other threads set at once, by compare and
// exchange, as the store's uints add and do not or. The uint is loaded after each exchange, so one
// that wrote nothing (splitExchange) is made again.
void setSplitBit<W : IStoreUints>(W uints, uint index, uint bit)
{
    uint held = uints.load(index);
    while ((held & bit) == 0u)
    {
        uints.compareExchange(index, held, held | bit);
        held = uints.load(index);
    }
}

// Adds value to a sum held in two uints, the one at index and the one four past it, which counts
// the times the first passed 2^32, so a sum of many adds holds past a uint. Value lies within a
// uint, so an add passes the first at most once, where what it held before lies past 2^32 less
// value.
void splitAddCarried<W : IStoreUints>(W uints, uint index, uint value)
{
    if (uints.add(index, value) > 0xFFFFFFFFu - value)
        uints.add(index + 4u, 1u);
}

// The sum splitAddCarried adds to at index, read whole as a float.
float splitCarried<W : IStoreUints>(W uints, uint index)
{
    return float(uints.load(index + 4u)) * 4294967296.0 + float(uints.load(index));
}

// Lowers the uint at index to value where it holds more, by compare and exchange, so the least of
// the values a pass's threads give it stands whatever order they reach it in. The uint is loaded
// after each exchange, as setSplitBit loads its own.
void splitLower<W : IStoreUints>(W uints, uint index, uint value)
{
    uint held = uints.load(index);
    while (value < held)
    {
        uints.compareExchange(index, held, value);
        held = uints.load(index);
    }
}

// Empties the table and the counts at a frame's start, a thread a slot of the table, ahead of
// keepSplitProbes, each cascade's count of probes taken kept as the frame before's. Counts each
// entry of every pool whose probe reads back (splitReadsBack) in its cascade's bin of how many
// frames ago it was last asked for (splitAge, splitAgeBin), or in the seeds' bin where it holds a
// seed, into the frame's half of the ages' counts, and empties the other half for the frame after,
// the asks with their counts of hits and the counts of the seeds by their level and order. The
// table has a slot for every entry and for every bin of the seeds' counts.
public void clearSplitTable<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint index)
{
    if (index < SplitSeedBins)
        uints.store(splitSeedBinsAt(shape) + index, 0u);
    if (index < SplitSeenBins)
        uints.store(splitSeenBinsAt(shape) + index, 0u);
    if (index == 0u)
    {
        uints.store(splitSeenEdgeAt(frame, shape, frame.frame), 0u);
        uints.store(splitSeenServedAt(shape), 0u);
    }
    if (index < SplitCounts && index % 4u != 3u)
    {
        if (index % 4u == 1u)
            uints.store(index + 2u, uints.load(index));
        uints.store(index, 0u);
    }
    if (index < SplitAgeBins * (shape.cascades + 1u))
        uints.store(splitAgesAt(shape, frame.frame + 1u) + index, 0u);
    if (index < splitPoolFirstOf(shape.slots, splitSquareSide(shape.slots), shape.cascades))
    {
        uint at = splitPoolAt(shape) + SplitEntryUints * index;
        if (splitReadsBack(uints, frame, shape, at))
        {
            SplitStore laid = splitLaidOut(shape);
            uint cascade = splitCascadeOf(laid, index);
            uint bins = cascade == 0u && uints.load(at + 3u) != 0u ? shape.cascades : cascade;
            uint bin = SplitAgeBins * bins + splitAgeBin(splitAge(uints, frame, cascade, at));
            uints.add(splitAgesAt(shape, frame.frame) + bin, 1u);
        }
    }
    if (index >= splitTableSlots(shape))
        return;
    uints.store(splitTableAt(shape) + 2u * index, 0u);
    uints.store(splitTableAt(shape) + 2u * index + 1u, SplitNone);
    for (uint k = 0u; k + 1u < SplitAskUints; k++)
        uints.store(splitAsksAt(shape) + SplitAskUints * index + k, SplitNone);
    uints.store(splitAsksAt(shape) + SplitAskUints * index + SplitAskUints - 1u, 0u);
}

// The count of the ages' bins from the first whose probes of cascade are kept at a frame, of the
// seeds' bins where seeds is set and of the cascade's own where not. The cascade's own are the most
// whose counts together leave its pool the room it keeps for the frame's takes (splitRoom), so each
// frame's new probes find entries, and at least the two first, so every probe asked for the frame
// before is kept, and every one above a seed that stood then (splitAge). The seeds' are the most
// whose counts with those of the cascade's own kept leave the same room, and none where those leave
// none, so where the finest pool presses its seeds go before the probes the seen points asked for.
// A seed is asked for the frame after (askHitProbe), so it reads a frame newer than a probe a seen
// point asked for at the same frame and would be kept before it in the same bins.
uint splitKeptBins<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint cascade, bool seeds)
{
    uint pool = splitPoolProbes(shape, cascade);
    uint room = splitRoom(shape, cascade, uints.load(4u * cascade + 3u));
    uint ages = splitAgesAt(shape, frame.frame) + SplitAgeBins * cascade;
    uint held = 0u;
    uint bin = 0u;
    while (bin < SplitAgeBins && (bin < 2u || held + uints.load(ages + bin) + room <= pool))
    {
        held += uints.load(ages + bin);
        bin++;
    }
    if (!seeds)
        return bin;
    ages = splitAgesAt(shape, frame.frame) + SplitAgeBins * shape.cascades;
    uint kept = 0u;
    while (kept < SplitAgeBins && held + uints.load(ages + kept) + room <= pool)
    {
        held += uints.load(ages + kept);
        kept++;
    }
    return kept;
}

// Keeps in the table the probe of entry while its key reads back as its cell (splitReadsBack)
// and it was asked for within the frames its cascade's pool has room for (splitKeptBins), the
// longest ago going first, a thread an entry of every pool after clearSplitTable, and frees its
// entry onto its cascade's free list where it is not, or where the table holds its key already or
// is full about it. A probe stays while the eye moves and turns, so the eye finds the probes it
// left still standing as it comes back, until its pool presses, and a probe holding a seed is kept
// by the seeds' bins. A freed entry lets its seed go (askHitProbe). A pool cleared to 0 frees every
// entry.
public void keepSplitProbes<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint entry)
{
    splitKeepProbe(uints, frame, splitLaidOut(shape), entry);
}

// The same for a store whose rays march the field given, where the ways of a probe kept let go most
// of the rays they hold at the frame finer cells of the field come to hold its place than any that
// have (splitWakeProbe). A host whose rays march no field takes the one without.
public void keepSplitProbes<F : IFieldVolume, W : IStoreUints>(F field, W uints, SplitFrame frame, SplitStore shape, uint entry)
{
    shape = splitLaidOut(shape);
    if (splitKeepProbe(uints, frame, shape, entry))
        splitWakeProbe(field, uints, frame, shape, entry);
}

// The most rays a way of a probe of cascade keeps its light as the mean of at the frame finer cells
// of the field come to hold the probe, where the finest before were width wide. The faces a field
// gives lie off the world's by a share of its cells, so rays marched through cells many times the
// cascade's spacing met other faces than the world's and go whole, and those marched through cells
// up to about the spacing met the world's and all stay. Between the two the count falls with the
// fourth power of the spacing over width, from SplitWakeRays where they are alike and up to
// SplitKeptRays, so of the rays marched through cells twice the spacing enough stay that no new
// ray moves a way by more than about a thirtieth. A mean of fewer would step as the eye walks and
// the field's cells move with it, at a wall whose light before was near right.
uint splitWakeKept(SplitStore shape, uint cascade, float width)
{
    float share = splitSpacing(shape, cascade) / width;
    return uint(min(SplitWakeRays * share * share * share * share, float(SplitKeptRays)));
}

// Has the ways of the probe of entry let go most of the rays they hold where finer cells of the
// field hold its place than any that have. A probe seen from far off fills its ways with rays
// marched through the wide cells of a coarse cascade, and a mean over SplitKeptRays rays would
// carry that light through the hundreds of frames after the eye has come near. The entry keeps the
// frame and the count its ways keep there (splitWakeKept), which keepSplitLight reads. It keeps the
// width of the finest cells that have held it, so an eye walking to and fro over a cascade's edge
// lets the rays go once. The width and not the cascade's number is kept, since a host may lay its
// field out anew with cells of another width.
void splitWakeProbe<F : IFieldVolume, W : IStoreUints>(F field, W uints, SplitFrame frame, SplitStore shape, uint entry)
{
    uint at = splitPoolAt(shape) + SplitEntryUints * entry;
    int3 cell = int3(asint(uints.load(at + 4u)), asint(uints.load(at + 5u)), asint(uints.load(at + 6u)));
    uint cascade = splitCascadeOf(shape, entry);
    int holds = field.cascadeOf(splitPlaceOf(frame, shape, cascade, cell), 1.0);
    if (holds < 0)
        return;
    float width = field.cornerAndCell(holds).w;
    float finest = asfloat(uints.load(at + 8u));
    if (finest > 0.0 && width >= finest)
        return;
    uints.store(at + 8u, asuint(width));
    if (finest <= 0.0)
        return;
    uints.store(at + 9u, frame.frame);
    uints.store(at + 10u, splitWakeKept(shape, cascade, finest));
}

// Whether the finest probe whose uints begin at at holds ways a change let go and no point or hit
// has asked for it since. No ray goes to such a probe, so its ways would stand without light for
// as long as it does, and a ray's hit that finds a probe standing reads its light there and asks
// for no seed, so a lamp switched while its walls are out of view would leave them dark in every
// face they light. A probe asked for at the frame of the change has a frame's rays at most and
// goes too, unless it is asked for at the frame after, and one that holds a seed takes the seed's
// rays and stays.
bool splitLeftDark<W : IStoreUints>(W uints, SplitFrame frame, uint at)
{
    uint asked = uints.load(at + 1u);
    uint went = uints.load(at + 11u);
    return went != 0u && int(asked - went) <= 0 && frame.frame - asked > 1u && uints.load(at + 3u) == 0u;
}

// The frames a probe above the finest that seeds alone have fed stands with none asking for it and
// none of those that led up to it standing. A seed the pool sheds may be asked for again a few
// frames later, and finds its probes above with their light within them.
public static const uint SplitFedFrames = 16u;

// The most rays each way of a probe above the finest keeps its light as the mean of as one that
// seen points feed first leads up to it (askCascadeProbes), few enough that the rays of those
// points outweigh the seeds' in a few frames, and more than none, so that no way's light is that of
// its next ray alone.
public static const uint SplitFedRays = 4u;

// Whether the probe above the finest cascade whose uints begin at at holds the light of seeds
// alone, each probe that led up to it holding a seed (askHitProbe) or fed by seeds itself. A probe
// is taken with the mark whatever led up to it and loses it where one that seen points feed does
// (askCascadeProbes). A thread that meets the probe before the thread taking it has written its
// entry leaves that to the frame after, so the mark is read from the second frame on.
bool splitSeedFed<W : IStoreUints>(W uints, SplitFrame frame, uint at)
{
    return uints.load(at + 3u) != 0u && frame.frame - uints.load(at + 2u) > 1u;
}

// Whether the probe of cascade whose uints begin at at is given back though its pool has room, one
// of the finest left dark (splitLeftDark), or one above that seeds alone have fed, once none of the
// probes that led up to it stands (askCascadeProbes) and none has asked for it within
// SplitFedFrames. The eye that turns to the walls the seeds stood on takes other probes there, and
// one left of the seeds' would lend them its light for as long as it stood, with no ray to bring it
// nearer theirs. While a seed stands so do those above it, asked for or not (splitAge), since a hit
// that meets the seed again reads the light it merged from them.
bool splitGivenBack<W : IStoreUints>(W uints, SplitFrame frame, uint cascade, uint at)
{
    return cascade == 0u ? splitLeftDark(uints, frame, at) : splitSeedFed(uints, frame, at)
        && frame.frame - uints.load(at + 3u) > 1u && frame.frame - uints.load(at + 1u) > SplitFedFrames;
}

// How many frames ago the probe of cascade whose uints begin at at was last asked for, or, where it
// is one above the finest that seeds alone have fed and that came later, how many ago a probe that
// led up to it last stood (askCascadeProbes). So a pool that presses keeps the probes above a
// standing seed as it keeps those asked for.
uint splitAge<W : IStoreUints>(W uints, SplitFrame frame, uint cascade, uint at)
{
    uint asked = frame.frame - uints.load(at + 1u);
    uint stood = uints.load(at + 3u);
    return cascade == 0u || stood == 0u ? asked : min(asked, frame.frame - stood);
}

// Whether the probe of the finest cascade whose uints begin at at lies at or past the bin the frame
// before refused its first seen point's probe at (takeSeenProbes), against the eye as it stands at
// the frame.
bool splitPastSeenEdge<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint at)
{
    uint edge = uints.load(splitSeenEdgeAt(frame, shape, frame.frame + 1u));
    int3 cell = int3(asint(uints.load(at + 4u)), asint(uints.load(at + 5u)), asint(uints.load(at + 6u)));
    return edge != 0u && splitSeenBin(frame, shape, cell) + 1u >= edge;
}

// Whether the probe of entry is kept, as keepSplitProbes keeps it, the shape laid out.
bool splitKeepProbe<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint entry)
{
    if (entry >= splitEntries(shape))
        return false;
    uint cascade = splitCascadeOf(shape, entry);
    uint at = splitPoolAt(shape) + SplitEntryUints * entry;
    uint key = uints.load(at);
    bool seeded = cascade == 0u && uints.load(at + 3u) != 0u;
    if (splitReadsBack(uints, frame, shape, at) && !splitGivenBack(uints, frame, cascade, at)
        && (cascade > 0u || seeded || !splitPastSeenEdge(uints, frame, shape, at))
        && splitAgeBin(splitAge(uints, frame, cascade, at)) < splitKeptBins(uints, frame, shape, cascade, seeded))
    {
        for (uint k = 0u; k < SplitSearch; k++)
        {
            uint slot = splitSlotAt(shape, key, k);
            uint held = splitExchange(uints, slot, 0u, key);
            if (held == 0u)
            {
                uints.store(slot + 1u, entry);
                uints.add(4u * cascade + 2u, 1u);
                return true;
            }
            if (held == key)
                break;
        }
    }
    uints.store(at, 0u);
    uints.store(at + 3u, 0u);
    uint free = uints.add(4u * cascade, 1u);
    uints.store(splitFreeAt(shape) + splitPoolFirst(shape, cascade) + free, entry);
    return false;
}

// Moves each probe the store keeps to the frame's origin stepped along each axis by the whole
// steps of 512 of the coarsest cascade's spacings in by, a thread an entry of every pool, which an
// engine dispatches once before the passes of the first frame it hands against the new origin.
// The eye's place it hands lies the steps nearer and the places taken against the eye are the
// same, so each probe's cell moves by 512 of the coarsest's cells a step, each 2^(cascades - 1 - c)
// of its own cascade c's cells, and its key, the low nine bits of its cell along each axis, stays
// as it is, as do the table and the light. A seed's place is kept against its probe's cell, and no
// other uint of the store keeps a place, so after the pass the store reads against the new origin
// as it read against the old one.
public void moveSplitOrigin<W : IStoreUints>(W uints, SplitStore shape, int3 by, uint entry)
{
    shape = splitLaidOut(shape);
    if (entry >= splitEntries(shape))
        return;
    uint at = splitPoolAt(shape) + SplitEntryUints * entry;
    if (uints.load(at) == 0u)
        return;
    int3 cell = int3(asint(uints.load(at + 4u)), asint(uints.load(at + 5u)), asint(uints.load(at + 6u)))
        - by * int(512u << (shape.cascades - 1u - splitCascadeOf(shape, entry)));
    uints.store(at + 4u, asuint(cell.x));
    uints.store(at + 5u, asuint(cell.y));
    uints.store(at + 6u, asuint(cell.z));
}

// Asks for the probe of the finest cascade the point at index adds its rays to (splitSeenCell), a
// thread a point after keepSplitProbes, for a point the eye sees, keeps which corner about the
// point it stands at for the frame's trace (IVisiblePoints.keepProbeCorner), and lets go the seed
// it holds (askHitProbe), so a probe a seen point asks for is counted and kept as the seen points'
// and takes their rays alone. The points that ask for a probe are counted (splitAskersAt), so they
// share the rays it takes at the frame. The trace reads the corner rather than picking again, which
// would march the eight sights a second time to the same cell, so a host hands both passes the same
// points. One that asks with a part of the points it traces would send a probe more than its rays
// by the ratio of the two. A probe the store holds none of takes its key's slot of the table and is
// counted by its distance from the eye (splitSeenBin), and takeSeenProbes gives it its entry.
public void askSeenProbes<P : IVisiblePoints, H : IRayHits, W : IStoreUints>(P points, H hits, W uints, SplitFrame frame, SplitStore shape,
    uint index)
{
    if (!points.seenAt(index) || !splitHolds(frame, shape, points.placeAt(index)))
        return;
    shape = splitLaidOut(shape);
    float3 p = points.placeAt(index);
    float3 origin = splitRayOrigin(frame, shape, p, points.normalAt(index));
    int3 cell = splitSeenCell(hits, frame, shape, p, origin);
    points.keepProbeCorner(index, splitCornerOf(shape, p, cell));
    uint key = splitKey(0u, cell);
    for (uint k = 0u; k < SplitSearch; k++)
    {
        uint held = splitExchange(uints, splitSlotAt(shape, key, k), 0u, key);
        if (held != 0u && held != key)
            continue;
        uint slot = splitSlotIndex(shape, key, k);
        uint entry = uints.load(splitTableAt(shape) + 2u * slot + 1u);
        if (uints.add(splitAskersAt(shape, slot), 1u) == 0u && entry == SplitNone)
            uints.add(splitSeenBinsAt(shape) + splitSeenBin(frame, shape, cell), 1u);
        if (entry >= SplitLeft)
            return;
        uint at = splitPoolAt(shape) + SplitEntryUints * entry;
        uints.store(at + 1u, frame.frame);
        if (uints.load(at + 3u) != 0u)
            uints.store(at + 3u, 0u);
        return;
    }
}

// Gives an entry of the finest pool to the probe the point at index asked for where the store held
// none of it (askSeenProbes), a thread a point after askSeenProbes and before askCascadeProbes,
// the first thread to reach the probe's slot of the table taking it for all its points. The pool
// takes the probes of a bin of the seen ones' counts (splitSeenBin) where those of that bin and of
// all nearer ones together are no more than its free entries, so which probes stand turns on their
// distance from the eye and on no thread's order, and a bin the room cannot hold whole is refused
// whole. Where the frame before refused none, as at a cut from a view whose probes fill the pool,
// the free list keeps each refused key past its free entries and splitServeRefused gives it the
// entry of a probe no seen point leads to. A probe refused and not served holds its slot as left
// (SplitLeft), so no seed takes it, and its points read the probe of cascade 1 over it, which it
// asks for in its stead (splitRefuseSeen). The bin of the nearest such is kept for the frame after
// (splitSeenEdgeAt), whose keepSplitProbes lets go the probes standing at it and past it, so a pool
// that presses as the eye moves keeps the probes nearest the eye, and that frame serves none, so
// the probes standing at the edge of a pool that stays pressed turn on no thread's order either.
// Where the pool has room for every probe, each is taken in the order of its first point.
public void takeSeenProbes<P : IVisiblePoints, W : IStoreUints>(P points, W uints, SplitFrame frame, SplitStore shape, uint index)
{
    if (!points.seenAt(index) || !splitHolds(frame, shape, points.placeAt(index)))
        return;
    shape = splitLaidOut(shape);
    int3 cell = splitCornerCell(frame, shape, points.placeAt(index), points.probeCornerAt(index));
    uint key = splitKey(0u, cell);
    uint slot;
    findSplitProbe(uints, shape, key, slot);
    // The mark is the thread's own until it gives the slot its entry or leaves it, so one alone of
    // a probe's points takes it (splitExchange).
    if (slot == SplitNone || splitExchange(uints, splitTableAt(shape) + 2u * slot + 1u, SplitNone, SplitTaker | index) != SplitNone)
        return;
    uint bins = splitSeenBinsAt(shape);
    uint bin = splitSeenBin(frame, shape, cell);
    uint held = 0u;
    for (uint b = 0u; b <= bin; b++)
        held += uints.load(bins + b);
    if (held <= uints.load(0u))
    {
        uint taken = uints.add(1u, 1u);
        uint entry = uints.load(splitFreeAt(shape) + taken);
        splitTakeEntry(uints, frame, shape, key, entry, frame.frame, 0u, 0u);
        uints.store(splitTableAt(shape) + 2u * slot + 1u, entry);
        return;
    }
    uints.store(splitTableAt(shape) + 2u * slot + 1u, SplitLeft);
    uints.add(SplitSeenRefused, 1u);
    if (shape.cascades > 1u && uints.load(splitSeenEdgeAt(frame, shape, frame.frame + 1u)) == 0u)
    {
        uint queued = uints.load(0u) + uints.add(splitSeenServedAt(shape), 1u);
        if (queued < splitPoolProbes(shape, 0u))
        {
            uints.store(splitFreeAt(shape) + queued, key);
            return;
        }
    }
    splitRefuseSeen(uints, frame, shape, cell);
}

// Keeps the bin of the probe of the finest cascade at cell, one the pool refused, as the nearest
// refused for the frame after where it is nearer than those before it (splitSeenEdgeAt), and asks
// for the probe of cascade 1 over it in its stead, whose light its points read.
void splitRefuseSeen<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, int3 cell)
{
    uint bin = splitSeenBin(frame, shape, cell);
    uint edge = splitSeenEdgeAt(frame, shape, frame.frame);
    uint was = uints.load(edge);
    while (was == 0u || bin + 1u < was)
    {
        uints.compareExchange(edge, was, bin + 1u);
        was = uints.load(edge);
    }
    if (shape.cascades > 1u)
        splitAskInStead(uints, frame, shape, splitKey(1u, (cell + 1) >> 1));
}

// Asks for the probe of key in cascade 1 for the points of a probe of the finest the pool refused
// (takeSeenProbes), as splitAskAbove asks for the one over a probe seen points feed.
void splitAskInStead<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint key)
{
    uint above = askSplitProbe(uints, frame, shape, key);
    if (above == SplitNone)
    {
        uint slot;
        findSplitProbe(uints, shape, key, slot);
        if (slot != SplitNone)
            uints.add(splitAskersAt(shape, slot), 1u);
        return;
    }
    uint at = splitPoolAt(shape) + SplitEntryUints * above;
    if (uints.load(at + 3u) == 0u)
        return;
    if (splitSeedFed(uints, frame, at))
    {
        uints.store(at + 9u, frame.frame);
        uints.store(at + 10u, SplitFedRays);
    }
    uints.store(at + 3u, 0u);
}

// Wakes each probe standing that the probe of key leads up to in the cascades above, as
// splitWakeProbe does, its ways keeping their light as the mean of SplitWokenRays at most. A coarse
// probe's light comes from the points whose probes lead up to it, so a probe taken under it brings
// it points it never held rays of, and a store at rest would keep it on the light of the points
// before, as where the eye enters a second room and a part of its wall stays dark. One within
// SplitRestFrames of its own taking or waking takes every ray and is left as it is, so an eye that
// walks on wakes each once in as many frames.
void splitWakeAbove<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint key)
{
    int3 cell = splitCellOf(frame, shape, key);
    for (uint cascade = splitCascadeOfKey(key) + 1u; cascade < shape.cascades; cascade++)
    {
        cell = (cell + 1) >> 1;
        uint entry = findSplitProbe(uints, shape, splitKey(cascade, cell));
        if (entry >= SplitLeft)
            continue;
        uint at = splitPoolAt(shape) + SplitEntryUints * entry;
        if (frame.frame - max(uints.load(at + 2u), uints.load(at + 9u)) < SplitRestFrames)
            continue;
        uints.store(at + 9u, frame.frame);
        uints.store(at + 10u, SplitWokenRays);
    }
}

// Asks for the probe of the cascade above nearest each probe of cascade asked for in the frame or,
// by a ray's hit, a point's gather or the merge of a probe it lends light to, for the frame after
// (askHitProbe, splitAskRead), a thread an entry of cascade's pool, after askSeenProbes for the
// finest cascade and after this pass of the cascade below for each above, so each probe asked for
// has its nearest probe above asked for in turn. The thread of an index the free list keeps a
// refused key at serves that one first (splitServeRefused). The hits of askSeenProbes' own sight
// tests ask for the frame after before this pass runs, so a seeded probe they reach holds the frame
// after here at every frame and would otherwise never have its probe above.
public void askCascadeProbes<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint cascade, uint index)
{
    uint side = splitSquareSide(shape.slots);
    if (cascade + 1u >= shape.cascades || index >= splitPoolProbesOf(shape.slots, side, cascade))
        return;
    uint queued = cascade == 0u ? uints.load(0u) + uints.load(splitSeenServedAt(splitLaidOut(shape))) : uints.load(4u * cascade + 1u);
    if (index >= uints.load(4u * cascade) && index < queued)
        splitServeRefused(uints, frame, splitLaidOut(shape), cascade, index);
    splitAskAbove(uints, frame, shape, cascade, splitPoolAt(shape) + SplitEntryUints * (splitPoolFirstOf(shape.slots, side, cascade) + index));
}

// The entries a probe refused one tries (splitServeRefused), and the first of them, which take none
// of a probe asked for.
static const uint SplitServeTries = 64u;
static const uint SplitServeFirst = 32u;

// Gives the probe whose key the free list of cascade's pool keeps at index, one the full pool
// refused an entry (askSplitProbe), the entry of a probe the view does not lead to, where seen
// points led to it. A cut asks for more probes than a pool keeps free, and the points about each
// one refused would read dark for the frame. The entries it tries are drawn by its key and the
// frame. The first take one no thread asked for at the frame or for the frame after, and the rest
// one asked for that no seen point leads to either, in the finest a seed or a probe a gather alone
// read (splitAskRead), as every probe the view before a cut read was at its last frame, and above
// one that seeds alone have fed (splitSeedFed).
// One thread takes an entry, by an exchange of the key it held. Another that meets it then reads
// the key it was given, whose askers are counted (splitAskersAt), and passes it over as it does
// every probe with askers. The count is whole here, since the passes before this one write it, as
// they do every ask for a probe of cascade. The entry's own thread may have read the key that goes
// and ask for the probe above that one, which stands until its pool presses. The slot of the key
// that goes holds no entry for the frame and is left (SplitLeft), so no seed is taken for it
// (takeSeedAsks).
void splitServeRefused<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint cascade, uint index)
{
    uint first = splitPoolFirst(shape, cascade);
    uint key = uints.load(splitFreeAt(shape) + first + index);
    uint slot;
    findSplitProbe(uints, shape, key, slot);
    if (slot == SplitNone || uints.load(splitAskersAt(shape, slot)) == 0u)
        return;
    uint from = splitMix(key + frame.frame);
    for (uint k = 0u; k < SplitServeTries; k++)
    {
        uint entry = first + splitMix(from + k) % splitPoolProbes(shape, cascade);
        uint at = splitPoolAt(shape) + SplitEntryUints * entry;
        uint held = uints.load(at);
        bool asked = uints.load(at + 1u) - frame.frame <= 1u;
        if (held == 0u || asked && (k < SplitServeFirst || cascade > 0u && uints.load(at + 3u) == 0u))
            continue;
        uint left;
        findSplitProbe(uints, shape, held, left);
        if (left == SplitNone || uints.load(splitAskersAt(shape, left)) != 0u || splitExchange(uints, at, held, key) != held)
            continue;
        uints.store(splitTableAt(shape) + 2u * left + 1u, SplitLeft);
        splitTakeEntry(uints, frame, shape, key, entry, frame.frame, 0u, 0u);
        uints.add(4u * cascade + 2u, 0xFFFFFFFFu);
        uints.store(splitTableAt(shape) + 2u * slot + 1u, entry);
        splitAskAbove(uints, frame, shape, cascade, at);
        return;
    }
    if (cascade == 0u)
        splitRefuseSeen(uints, frame, shape, splitCellOf(frame, shape, key));
}

// Asks for the probe above nearest the probe of cascade whose uints begin at at, as
// askCascadeProbes does for each, where it is asked for, and counts it among the askers of one its
// pool refuses an entry where seen points led to it (splitAskersAt). A probe of the cascade above
// stands at every other probe's place along each axis, the nearest of a probe between two the one
// past it. A probe above that seeds alone have fed (splitSeedFed) loses the mark where the probe
// asking for it holds no seed and is not fed by seeds alone itself, and each of its ways keeps its
// light as the mean of SplitFedRays at most from there, since a mean over the seeds' rays, which
// start from one place each, would carry their light through hundreds of frames after the eye has
// turned to their walls. One that does hold a seed or the mark tells the probe above the frame it
// stands at, asked for itself or not, so that one stands as long (splitAge, splitGivenBack), and
// does so by an exchange, since another thread may take the mark away at the same time.
void splitAskAbove<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint cascade, uint at)
{
    uint key = uints.load(at);
    bool asked = uints.load(at + 1u) - frame.frame <= 1u;
    bool seeds = uints.load(at + 3u) != 0u;
    if (key == 0u || !asked && !seeds)
        return;
    shape = splitLaidOut(shape);
    uint aboveKey = splitKey(cascade + 1u, (splitCellOf(frame, shape, key) + 1) >> 1);
    uint above = asked ? askSplitProbe(uints, frame, shape, aboveKey) : findSplitProbe(uints, shape, aboveKey);
    uint aboveAt = splitPoolAt(shape) + SplitEntryUints * above;
    uint fed = above != SplitNone ? uints.load(aboveAt + 3u) : 0u;
    if (fed != 0u && seeds)
        splitExchange(uints, aboveAt + 3u, fed, frame.frame);
    else if (fed != 0u)
    {
        if (splitSeedFed(uints, frame, aboveAt))
        {
            uints.store(aboveAt + 9u, frame.frame);
            uints.store(aboveAt + 10u, SplitFedRays);
        }
        uints.store(aboveAt + 3u, 0u);
    }
    if (!asked)
        return;
    uint slot = SplitNone;
    if (above == SplitNone && !seeds)
        findSplitProbe(uints, shape, aboveKey, slot);
    if (slot != SplitNone)
        uints.add(splitAskersAt(shape, slot), 1u);
    // A seed is taken after this pass of its frame, so the frame after wakes those above it.
    if (frame.frame - uints.load(at + 2u) <= 1u)
        splitWakeAbove(uints, frame, shape, key);
}

// The share of its own rays the probe at entry of cascade, standing at from, lets through along the
// way toward place over its own interval, as keepSplitLight keeps it, so a probe whose rays toward
// the place are blocked within that interval lends it no weight, all of it where the place lies
// within slack of the probe, and none where no ray reached that way, which a hit's read
// (splitHitLight) takes as all of it and the merge as none. A way with z exactly 0 lies on the seam
// of the two halves, which splitWayOf gives to the half above, and the merge's probe above in the
// same layer of cells as the probe below stands there. The points of a face facing down z send no
// ray into the half above, so where seam is true the share there is the mean of the ways of the
// same texel in both halves that hold rays, and the probes above beside a probe on such a face lend
// to it as they do on a face facing up z. A stray ray in one half moves that mean by half its share
// at most, so the read does not switch from one half to the other between frames.
public float splitShareToward<L : IStoreLight>(L light, SplitStore shape, uint entry, uint cascade, float3 from, float3 place,
    float slack, float none, bool seam)
{
    float3 toward = place - from;
    float distance = length(toward);
    if (distance <= slack)
        return 1.0;
    uint way = splitWayOf(cascade, toward / distance);
    float through = light.lightAt(splitLightOf(shape, cascade, entry, way, false)).w;
    if (seam && toward.z == 0.0)
    {
        uint side = 4u << cascade;
        float below = light.lightAt(splitLightOf(shape, cascade, entry, way + side * side, false)).w;
        through = through < 0.0 ? below : below < 0.0 ? through : 0.5 * (through + below);
    }
    return through < 0.0 ? none : through;
}

// How much of the gap from origin to place the field's march passes, all of it where the march
// meets no surface or meets one within half of slack of either end, none where it meets one farther
// than slack from both, and a share rising evenly between. The merge marches the gap from where a
// probe's interval ends along a way, where its own points' rays along that way end, so a surface at
// the origin is weighed by the share those rays let through. A cascade of the field coarser than
// the one before meets a march within a tenth of its cell of a surface, and a gap starting near the
// edge of a floor and a wall, met at once there and not in the finer one, would take the probe
// above in or out of the merge as the field's cascades snap about the eye.
public float splitGapSight<H : IRayHits>(H hits, float3 origin, float3 place, float slack)
{
    float3 toward = place - origin;
    float distance = length(toward);
    if (distance <= slack)
        return 1.0;
    ProbeRay ray = hits.alongUnlit(origin, toward / distance, 0.0, distance);
    if (ray.ended == RayPast || ray.ended == RayLeft)
        return 1.0;
    if (ray.ended != RayMet)
        return 0.0;
    return max(saturate(2.0 * (slack - ray.t) / slack), saturate(2.0 * (ray.t - distance + slack) / slack));
}

// How much of a probe's interval along way, from place to end along it, the field's march passes,
// all of it where the march meets no surface or meets one within half of slack of the interval's
// end, none where it meets one short of the end by slack or more, and a share rising evenly
// between. The march reads the face the place lies on as no hit (IRayHits.offFaceUnlit), since a
// probe of the finest stands on the face of the points whose rays it holds, where a march meets
// that face at once along every way, and a way into the face meets it there.
public float splitPlaceSight<H : IRayHits>(H hits, float3 place, float3 way, float end, float slack)
{
    ProbeRay ray = hits.offFaceUnlit(place, way, end);
    if (ray.ended == RayPast || ray.ended == RayLeft)
        return 1.0;
    if (ray.ended != RayMet)
        return 0.0;
    return saturate(2.0 * (ray.t - end + slack) / slack);
}

// How much of the probe at place a point at p whose rays start at origin sees, all of it where its
// march toward the place meets no surface short of it by more than half of slack, none where it
// meets one short of it by slack or more, and a share rising evenly between. A probe of the finest
// cascade stands up to a spacing from a point along each axis, past a wall thinner than that, where
// it holds the rays of the points on the wall's far side nearest it, so a point that read it would
// take the light of the room beyond. A probe on the plane of the face the point lies on, or before
// it, or behind it by less than half of slack, is marched to lifted off the face as the origin is
// lifted off p, so the march runs beside the face, which it reads as no hit however far it runs
// along it (IRayHits.offFaceUnlit). A share that fell from all to none at one distance would move a
// probe's whole weight in or out of the gather as the march's end crossed it, which a step of the
// field's cells as the eye moves carries it across.
public float splitProbeSight<H : IRayHits>(H hits, float3 p, float3 origin, float3 place, float slack)
{
    float3 lift = origin - p;
    float height = length(lift);
    if (height > 0.0 && dot(place - p, lift) > -0.5 * slack * height)
        place += lift;
    float3 toward = place - origin;
    float distance = length(toward);
    if (distance <= slack)
        return 1.0;
    ProbeRay ray = hits.offFaceUnlit(origin, toward / distance, distance);
    if (ray.ended == RayPast || ray.ended == RayLeft)
        return 1.0;
    return ray.ended == RayMet ? saturate(2.0 * (ray.t - distance + slack) / slack) : 0.0;
}

// The cell of the probe of the finest cascade a point at p whose rays start at origin asks for and
// adds its rays to, the nearest of the eight about it the point sees at least half of
// (splitProbeSight), or the nearest of all where it sees none so. The nearest of all stands behind
// the face a point lies on for half the points of a face, and past a wall thinner than its spacing,
// where its own rays toward the point are blocked within its interval and the gather would not read
// the point's own rays.
public int3 splitSeenCell<H : IRayHits>(H hits, SplitFrame frame, SplitStore shape, float3 p, float3 origin)
{
    float slack = SeeingSlack * shape.spacing;
    int3 nearest = splitNearestCell(frame, shape, 0u, p);
    if (splitProbeSight(hits, p, origin, splitPlaceOf(frame, shape, 0u, nearest), slack) >= 0.5)
        return nearest;
    float3 f;
    int3 base = splitFinestCell(frame, shape, p, f);
    int3 best = nearest;
    float least = 1e30;
    for (int corner = 0; corner < 8; corner++)
    {
        int3 cell = base + int3(corner & 1, (corner >> 1) & 1, corner >> 2);
        float3 place = splitPlaceOf(frame, shape, 0u, cell);
        float distance = length(place - p);
        if (all(cell == nearest) || distance >= least || splitProbeSight(hits, p, origin, place, slack) < 0.5)
            continue;
        best = cell;
        least = distance;
    }
    return best;
}

// Which of the eight cells of the finest cascade about p cell is, kept as the cell's low two bits
// on each axis, x's in the lowest pair, then y's and z's, six bits in all. The ask that keeps it
// and the trace that reads it back are kernels compiled apart, and at a cell's face the two may
// floor the same place to cells a float step apart, so the bits name the cell itself rather than
// its step from the keeper's floor, which splitCornerCell reads back whole wherever the reader's
// floor is the keeper's or one cell from it on any axis.
public uint splitCornerOf(SplitStore shape, float3 p, int3 cell)
{
    uint3 low = uint3(cell & 3);
    return low.x | (low.y << 2u) | (low.z << 4u);
}

// The cell of the finest cascade whose low two bits on each axis are corner's, the one nearest p's
// own floor. The keeper's cell lies at the keeper's floor or one past it, and the reader's floor
// lies within one cell of the keeper's, so the cell lies from one below the reader's floor to two
// above it, four cells the two bits tell apart.
public int3 splitCornerCell(SplitFrame frame, SplitStore shape, float3 p, uint corner)
{
    float3 f;
    int3 base = splitFinestCell(frame, shape, p, f);
    int3 low = int3(int(corner & 3u), int((corner >> 2u) & 3u), int((corner >> 4u) & 3u));
    return base - 1 + ((low - base + 1) & 3);
}

// The light the point facing n takes of the finest probe at entry, its merged light along its
// merged ways, cascade 1's (splitMergedWays), weighed by the cosine of each way's middle off n over
// their sum, a way merged to none (mergeSplitCascade) left out and the cosines taken over those
// kept, with that sum in facing, 0 where it holds no way facing n. A way facing away from n is
// passed over before its light is read, which halves the reads. The probe keeps this sum facing
// each of the gather normals (keepSplitFacings), and a point's gather reads those
// (splitGatherFacingSum) in place of this loop.
float3 splitProbeLight<L : IStoreLight>(L light, SplitStore shape, uint entry, float3 n, out float facing)
{
    float3 taken = float3(0.0);
    facing = 0.0;
    for (uint way = 0u; way < splitMergedWays(0u); way++)
    {
        float cosine = max(dot(n, splitWay(1u, way)), 0.0);
        if (cosine <= 0.0)
            continue;
        float4 merged = light.lightAt(splitLightAt(shape, entry, way, true));
        if (merged.w >= 0.0)
        {
            taken += merged.xyz * cosine;
            facing += cosine;
        }
    }
    return facing > 0.0 ? taken / facing : float3(0.0);
}

// The light facing n of the finest probe at entry, the mean of its merged light within each of its
// own ways (splitFinestMeanAt) weighed by the cosine of each way's middle off n over their sum, as
// splitProbeLight weighs its merged ways, with that sum in facing. It reads a quarter of the float4
// splitProbeLight reads. The probe keeps this sum facing each of the facing normals
// (keepSplitFacings), and a ray's hit reads those (splitProbeFacingLight) in place of this loop.
float3 splitProbeMeanLight<L : IStoreLight>(L light, SplitStore shape, uint entry, float3 n, out float facing)
{
    float3 taken = float3(0.0);
    facing = 0.0;
    for (uint way = 0u; way < splitWays(0u); way++)
    {
        float cosine = max(dot(n, splitWay(0u, way)), 0.0);
        if (cosine <= 0.0)
            continue;
        float4 mean = light.lightAt(splitFinestMeanAt(shape, entry, way));
        if (mean.w >= 0.0)
        {
            taken += mean.xyz * cosine;
            facing += cosine;
        }
    }
    return facing > 0.0 ? taken / facing : float3(0.0);
}

// The light a ray's hit facing the normal read stands for takes of the finest probe at entry, its
// light facing each of the four facing normals about that normal (splitFacingAt) by its weight
// over the sum of the cosines that light was kept by, which comes back in facing, so at one of the
// facing normals it gives the cosine-weighted mean of the means within its ways that face it, as
// the loop over its ways gives it (splitProbeMeanLight).
float3 splitProbeFacingLight<L : IStoreLight>(L light, SplitStore shape, uint entry, SplitFacingRead read, out float facing)
{
    uint at = splitFacingAt(shape, entry, 0u);
    float4 sum = light.lightAt(at + read.facings.x) * read.weights.x + light.lightAt(at + read.facings.y) * read.weights.y
        + light.lightAt(at + read.facings.z) * read.weights.z + light.lightAt(at + read.facings.w) * read.weights.w;
    facing = sum.w;
    return facing > 0.0 ? sum.xyz / facing : float3(0.0);
}

// The light of the finest probe at entry facing the normal read stands for, its light facing each
// of the four gather normals about that normal (splitGatherFacingAt) by its weight, the light
// summed by the cosines it was kept by and the sum of those cosines in w, so at one of the gather
// normals it gives the sums the loop over its merged ways facing it gives (splitProbeLight).
float4 splitGatherFacingSum<L : IStoreLight>(L light, SplitStore shape, uint entry, SplitFacingRead read)
{
    uint at = splitGatherFacingAt(shape, entry, 0u);
    return light.lightAt(at + read.facings.x) * read.weights.x + light.lightAt(at + read.facings.y) * read.weights.y
        + light.lightAt(at + read.facings.z) * read.weights.z + light.lightAt(at + read.facings.w) * read.weights.w;
}

// The entries of the finest pool, one after another, a thread of keepSplitFacings keeps the
// light facing its two normals for, each way's cosines taken once for all of them, since the
// normals and the way are the same at each. A thread holds a sum for each normal at each of them
// through its loop over the ways, each named apart rather than in an array, which a thread keeps in
// its own memory, where one macOS device reads it wrong. It marks those with a probe in the bits of
// one uint, so they are at most 32, and at 32 its sums alone would fill 256 registers of a thread.
public static const uint SplitFacingProbes = 16u;

// Keeps the light of the probes of the finest cascade facing one of the facing normals
// (splitFacing) or of the gather normals (splitGatherFacing), a thread for each two of SplitFacings
// and of SplitGatherFacings normals of each block of SplitFacingProbes entries of the finest pool,
// which an engine dispatches once a frame after the merge into the finest (mergeSplitCascade) and
// before the gather (gatherSurface). Facing a facing normal it keeps the sum of the means within
// a probe's own ways the merge kept at the frame (splitFinestMeanAt), each by the cosine of its
// way's middle off the normal, so a hit reads a probe's light facing its face in four reads
// (splitProbeFacingLight). Facing a gather normal it keeps the sum of a probe's merged light along
// its merged ways (splitMergedWays), each by the cosine of its way's middle off the normal, so a
// point's gather reads it in four reads (splitGatherFacingSum), since kept from the means it reads
// a point by a lamp's edge under its trace past the bound of the lamp's edge test, as the gather
// through those ways does. Each keeps the sum of its cosines in w, a way merged to none left out.
// The light of the block's entries lies splitMergedSlots apart, so each way's middle, the costly
// part of the loop, stands for the reads at every probe of the block and for both normals, an even
// one and the next, since SplitFacings and SplitGatherFacings are each twice a count and a pair
// never holds one of each. A probe none of whose ways merged at the frame (splitStirredAt) keeps
// the facing light it has, and an entry with no probe is neither read nor kept, since neither a hit
// nor a point finds a probe there.
public void keepSplitFacings<W : IStoreUints, L : IStoreLight>(W uints, L light, SplitStore shape, uint index)
{
    uint side = splitSquareSide(shape.slots);
    uint pairs = (SplitFacings + SplitGatherFacings) / 2u;
    uint probes = splitPoolProbesOf(shape.slots, side, 0u);
    if (index >= (probes + SplitFacingProbes - 1u) / SplitFacingProbes * pairs)
        return;
    uint first = index / pairs * SplitFacingProbes;
    uint pool = splitPoolFirstOf(shape.slots, side, 0u);
    uint held = 0u;
    for (uint p = 0u; p < SplitFacingProbes; p++)
        if (first + p < probes && uints.load(splitPoolAt(shape) + SplitEntryUints * (pool + first + p)) != 0u)
            held |= 1u << p;
    if (held == 0u)
        return;
    shape = splitLaidOut(shape);
    for (uint p = 0u; p < SplitFacingProbes; p++)
        if ((held & (1u << p)) != 0u && uints.load(splitStirredAt(shape) + splitLightAt(shape, pool + first + p, 0u, false) / 32u) == 0u)
            held -= 1u << p;
    if (held == 0u)
        return;
    uint facing = index % pairs * 2u;
    uint at = splitLightAt(shape, pool + first, 0u, true);
    float4 even0 = float4(0.0);
    float4 odd0 = float4(0.0);
    float4 even1 = float4(0.0);
    float4 odd1 = float4(0.0);
    float4 even2 = float4(0.0);
    float4 odd2 = float4(0.0);
    float4 even3 = float4(0.0);
    float4 odd3 = float4(0.0);
    float4 even4 = float4(0.0);
    float4 odd4 = float4(0.0);
    float4 even5 = float4(0.0);
    float4 odd5 = float4(0.0);
    float4 even6 = float4(0.0);
    float4 odd6 = float4(0.0);
    float4 even7 = float4(0.0);
    float4 odd7 = float4(0.0);
    float4 even8 = float4(0.0);
    float4 odd8 = float4(0.0);
    float4 even9 = float4(0.0);
    float4 odd9 = float4(0.0);
    float4 even10 = float4(0.0);
    float4 odd10 = float4(0.0);
    float4 even11 = float4(0.0);
    float4 odd11 = float4(0.0);
    float4 even12 = float4(0.0);
    float4 odd12 = float4(0.0);
    float4 even13 = float4(0.0);
    float4 odd13 = float4(0.0);
    float4 even14 = float4(0.0);
    float4 odd14 = float4(0.0);
    float4 even15 = float4(0.0);
    float4 odd15 = float4(0.0);
    // A facing normal reads the means past the merged ways (splitFinestMeanAt) along the
    // finest's own ways, and a gather normal the merged ways along cascade 1's.
    bool hit = facing < SplitFacings;
    float3 even = hit ? splitFacing(facing) : splitGatherFacing(facing - SplitFacings);
    float3 odd = hit ? splitFacing(facing + 1u) : splitGatherFacing(facing + 1u - SplitFacings);
    uint ways = hit ? splitWays(0u) : splitMergedWays(0u);
    uint past = hit ? splitMergedWays(0u) : 0u;
    for (uint way = 0u; way < ways; way++)
    {
        float3 middle = splitWay(hit ? 0u : 1u, way);
        float evenCosine = max(dot(even, middle), 0.0);
        float oddCosine = max(dot(odd, middle), 0.0);
        if (evenCosine <= 0.0 && oddCosine <= 0.0)
            continue;
        uint read = at + past + way;
        splitAddFacings(light, held, 0u, read, evenCosine, oddCosine, even0, odd0);
        splitAddFacings(light, held, 1u, read, evenCosine, oddCosine, even1, odd1);
        splitAddFacings(light, held, 2u, read, evenCosine, oddCosine, even2, odd2);
        splitAddFacings(light, held, 3u, read, evenCosine, oddCosine, even3, odd3);
        splitAddFacings(light, held, 4u, read, evenCosine, oddCosine, even4, odd4);
        splitAddFacings(light, held, 5u, read, evenCosine, oddCosine, even5, odd5);
        splitAddFacings(light, held, 6u, read, evenCosine, oddCosine, even6, odd6);
        splitAddFacings(light, held, 7u, read, evenCosine, oddCosine, even7, odd7);
        splitAddFacings(light, held, 8u, read, evenCosine, oddCosine, even8, odd8);
        splitAddFacings(light, held, 9u, read, evenCosine, oddCosine, even9, odd9);
        splitAddFacings(light, held, 10u, read, evenCosine, oddCosine, even10, odd10);
        splitAddFacings(light, held, 11u, read, evenCosine, oddCosine, even11, odd11);
        splitAddFacings(light, held, 12u, read, evenCosine, oddCosine, even12, odd12);
        splitAddFacings(light, held, 13u, read, evenCosine, oddCosine, even13, odd13);
        splitAddFacings(light, held, 14u, read, evenCosine, oddCosine, even14, odd14);
        splitAddFacings(light, held, 15u, read, evenCosine, oddCosine, even15, odd15);
    }
    uint kept = at + splitMergedWays(0u) + splitWays(0u) + facing;
    splitKeepFacings(light, held, 0u, kept, even0, odd0);
    splitKeepFacings(light, held, 1u, kept, even1, odd1);
    splitKeepFacings(light, held, 2u, kept, even2, odd2);
    splitKeepFacings(light, held, 3u, kept, even3, odd3);
    splitKeepFacings(light, held, 4u, kept, even4, odd4);
    splitKeepFacings(light, held, 5u, kept, even5, odd5);
    splitKeepFacings(light, held, 6u, kept, even6, odd6);
    splitKeepFacings(light, held, 7u, kept, even7, odd7);
    splitKeepFacings(light, held, 8u, kept, even8, odd8);
    splitKeepFacings(light, held, 9u, kept, even9, odd9);
    splitKeepFacings(light, held, 10u, kept, even10, odd10);
    splitKeepFacings(light, held, 11u, kept, even11, odd11);
    splitKeepFacings(light, held, 12u, kept, even12, odd12);
    splitKeepFacings(light, held, 13u, kept, even13, odd13);
    splitKeepFacings(light, held, 14u, kept, even14, odd14);
    splitKeepFacings(light, held, 15u, kept, even15, odd15);
}

// Adds the light along a way of the probe p entries past the first of a block of keepSplitFacings,
// read past the first's at read, to the sums of the even normal and the next by their cosines,
// where the probe stands and its light along the way is known and the normal faces the way.
void splitAddFacings<L : IStoreLight>(L light, uint held, uint p, uint read, float evenCosine, float oddCosine,
    inout float4 even, inout float4 odd)
{
    if ((held & (1u << p)) == 0u)
        return;
    float4 x = light.lightAt(read + p * splitMergedSlots(0u));
    if (!(x.w >= 0.0))
        return;
    if (evenCosine > 0.0)
        even += float4(x.xyz, 1.0) * evenCosine;
    if (oddCosine > 0.0)
        odd += float4(x.xyz, 1.0) * oddCosine;
}

// Keeps the sums of keepSplitFacings at the probe p entries past the first of its block, the even
// normal's at kept past the first's and the next's after it, where the probe stands.
void splitKeepFacings<L : IStoreLight>(L light, uint held, uint p, uint kept, float4 even, float4 odd)
{
    if ((held & (1u << p)) == 0u)
        return;
    light.keepLight(kept + p * splitMergedSlots(0u), even);
    light.keepLight(kept + p * splitMergedSlots(0u) + 1u, odd);
}

// Asks for the probe at entry, which a point's gather reads in the frame or which lends light to a
// probe asked for (splitAboveLight), for the frame after, as a ray's hit asks for a seed
// (askHitProbe), so the probe is kept at that frame and asks for its probe above there
// (askCascadeProbes), and that one for its own. No seen point asks for a probe of the finest beside
// the one it adds its rays to, so its age would count from its take (keepSplitProbes), and a pool
// that presses would let it or a probe above lending it light go and take it again, the point
// reading dark while it stood empty and taking the light of a probe holding few rays after. The
// asked frame is written only where it differs, since every point about a probe reads it.
void splitAskRead<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint entry)
{
    uint at = splitPoolAt(shape) + SplitEntryUints * entry + 1u;
    if (uints.load(at) != frame.frame + 1u)
        uints.store(at, frame.frame + 1u);
}

// The light the point at p facing n takes from the finest probes about it, each standing probe by
// its light toward n, the means within its own ways (splitProbeMeanLight) where byMeans is true and
// its merged ways (splitProbeLight) where it is false, and by its trilinear weight times the share
// its own rays let through along the way toward p (splitShareToward, all of it within SeeingSlack
// of the spacing) where byShare is true and alone where it is false, over the sum of those weights
// of the probes standing that hold a way facing n, with the sum in weights, 0 where none of the
// eight does. Where asks is true it asks for each probe it reads for the frame after
// (splitAskRead).
public float3 splitFinestLight<W : IStoreUints, L : IStoreLight>(W uints, L light, SplitFrame frame, SplitStore shape, float3 p,
    float3 n, bool byShare, bool byMeans, bool asks, out float weights)
{
    float spacing = shape.spacing;
    float3 f;
    int3 base = splitFinestCell(frame, shape, p, f);
    float3 sum = float3(0.0);
    weights = 0.0;
    for (int corner = 0; corner < 8; corner++)
    {
        int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
        float3 lerps = lerp(1.0 - f, f, float3(offset));
        float weight = lerps.x * lerps.y * lerps.z;
        uint entry = findSplitProbe(uints, shape, splitKey(0u, base + offset));
        if (weight <= 0.0 || entry == SplitNone)
            continue;
        if (byShare)
            weight *= splitShareToward(light, shape, entry, 0u, splitPlaceOf(frame, shape, 0u, base + offset), p, SeeingSlack * spacing, 1.0, false);
        float facing;
        float3 taken = byMeans ? splitProbeMeanLight(light, shape, entry, n, facing) : splitProbeLight(light, shape, entry, n, facing);
        if (weight <= 0.0 || facing <= 0.0)
            continue;
        if (asks)
            splitAskRead(uints, frame, shape, entry);
        sum += taken * weight;
        weights += weight;
    }
    return weights > 0.0 ? sum / weights : float3(0.0);
}

// The entry of the finest probe at the corner of the cell at base its bits give, or SplitNone where
// it does not stand or a point at the share f of the cell gives it no trilinear weight.
uint splitCornerEntry<W : IStoreUints>(W uints, SplitStore shape, int3 base, float3 f, int corner)
{
    int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
    float3 lerps = lerp(1.0 - f, f, float3(offset));
    if (lerps.x * lerps.y * lerps.z <= 0.0)
        return SplitNone;
    return findSplitProbe(uints, shape, splitKey(0u, base + offset));
}

// The entries of the eight finest probes about a point and how much of each the point sees from
// where its rays start, as splitCornerSights gives them, so a pass that reads those probes more
// than once, the gather (gatherSurface) and a binding's own read of their light, finds each in the
// table and marches toward it once. Corner k is the corner of the point's cell whose bits give its
// offset along x, y and z, corners 0 to 3 kept in the low vectors and 4 to 7 in the high ones and
// picked by selects (entryAt, sightAt), as an array a thread keeps in its own memory is one a
// kernel holds none of. An entry is SplitNone where its probe does not stand or the point gives it
// no trilinear weight (splitCornerEntry), and a sight is how much of the probe the point sees, from
// 0 to 1 as splitProbeSight reads it, and 0 where the entry is SplitNone.
public struct SplitCornerSights
{
    // The entries of the probes at corners 0 to 3 and at 4 to 7.
    public uint4 entriesLow;
    public uint4 entriesHigh;

    // How much of the probes at corners 0 to 3 and at 4 to 7 the point sees.
    public float4 sightsLow;
    public float4 sightsHigh;

    // The entry of the probe at corner, from 0 to 7.
    public uint entryAt(int corner)
    {
        uint4 four = corner < 4 ? entriesLow : entriesHigh;
        int k = corner & 3;
        return k == 0 ? four.x : k == 1 ? four.y : k == 2 ? four.z : four.w;
    }

    // How much of the probe at corner, from 0 to 7, the point sees.
    public float sightAt(int corner)
    {
        float4 four = corner < 4 ? sightsLow : sightsHigh;
        int k = corner & 3;
        return k == 0 ? four.x : k == 1 ? four.y : k == 2 ? four.z : four.w;
    }
}

// Corner sights with every entry SplitNone and every sight 0, a point's where the store does not
// hold it, and the ones the gather is handed where it finds and marches each probe itself.
SplitCornerSights splitNoCornerSights()
{
    SplitCornerSights sights;
    sights.entriesLow = uint4(SplitNone);
    sights.entriesHigh = uint4(SplitNone);
    sights.sightsLow = float4(0.0);
    sights.sightsHigh = float4(0.0);
    return sights;
}

// Keeps entry and sight as those of the probe at corner, from 0 to 7, of sights.
void splitKeepCornerSight(inout SplitCornerSights sights, int corner, uint entry, float sight)
{
    if (corner < 4)
    {
        sights.entriesLow[corner] = entry;
        sights.sightsLow[corner] = sight;
    }
    else
    {
        sights.entriesHigh[corner - 4] = entry;
        sights.sightsHigh[corner - 4] = sight;
    }
}

// The entries of the eight finest probes about the seen point at p facing n and how much of each
// it sees from where its rays start (SplitCornerSights), the march toward each standing probe the
// point gives a trilinear weight as the gather takes it (splitSeenLight, splitProbeSight). A
// binding's pass that reads those probes more than once, as one that gathers the point and reads
// the same probes' share of the sky along the eye's mirror, takes them here once and hands them to
// gatherSurface and to its own read, where each read would find every probe in the table and march
// toward it again, and the gather takes the same light to the bit from them. Every standing probe
// with a weight is marched, where the gather alone marches only those keeping light facing n, so a
// pass that reads the probes once takes gatherSurface alone. A point the store does not hold
// (splitHolds) is given no probe, every entry SplitNone. The shape is laid out here (splitLaidOut),
// so a binding hands it as it hands gatherSurface.
public SplitCornerSights splitCornerSights<H : IRayHits, W : IStoreUints>(H hits, W uints, SplitFrame frame, SplitStore shape,
    float3 p, float3 n)
{
    SplitCornerSights sights = splitNoCornerSights();
    if (!splitHolds(frame, shape, p))
        return sights;
    shape = splitLaidOut(shape);
    float3 origin = splitRayOrigin(frame, shape, p, n);
    float3 f;
    int3 base = splitFinestCell(frame, shape, p, f);
    for (int corner = 0; corner < 8; corner++)
    {
        uint entry = splitCornerEntry(uints, shape, base, f, corner);
        float sight = 0.0;
        if (entry != SplitNone)
        {
            float3 place = splitPlaceOf(frame, shape, 0u, base + int3(corner & 1, (corner >> 1) & 1, corner >> 2));
            sight = splitProbeSight(hits, p, origin, place, SeeingSlack * shape.spacing);
        }
        splitKeepCornerSight(sights, corner, entry, sight);
    }
    return sights;
}

// One of splitSeenLight's eight probes, at the corner of the cell at base its bits give, standing
// at entry, its light facing the normal read stands for (splitGatherFacingSum) added to the sums by
// trilinear weight alone and by that weight times how much of it the point sees, the probe asked
// for where asks is true and the point sees it. How much of it the point sees is sight where that
// is 0 or more, as splitCornerSights gives it, and is marched here where it is below 0, so the
// march is paid only for a probe that keeps light facing n. A probe that keeps none is passed over.
// Its bit in alone is set where it adds to the sums by weight alone.
void splitSeenCorner<H : IRayHits, W : IStoreUints, L : IStoreLight>(H hits, W uints, L light, SplitFrame frame, SplitStore shape,
    float3 p, float3 n, float3 origin, int3 base, float3 f, int corner, uint entry, float sight, SplitFacingRead read, bool asks,
    inout float3 sum, inout float weights, inout float behind, inout float3 plain, inout float plainWeights, inout uint alone)
{
    if (entry == SplitNone)
        return;
    float4 taken = splitGatherFacingSum(light, shape, entry, read);
    if (taken.w <= 0.0)
        return;
    int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
    float3 lerps = lerp(1.0 - f, f, float3(offset));
    float weight = lerps.x * lerps.y * lerps.z;
    float3 light = taken.xyz / taken.w;
    plain += light * weight;
    plainWeights += weight;
    alone |= 1u << uint(corner);
    float3 place = splitPlaceOf(frame, shape, 0u, base + offset);
    if (sight < 0.0)
        sight = splitProbeSight(hits, p, origin, place, SeeingSlack * shape.spacing);
    weight *= sight;
    if (weight <= 0.0)
        return;
    if (asks)
        splitAskRead(uints, frame, shape, entry);
    sum += light * weight;
    weights += weight;
    behind += dot(place - p, n) < 0.0 ? weight : 0.0;
}

// The light the seen point at p facing n takes from the finest probes about it, each standing
// probe by its light facing n (splitGatherFacingSum) and by its trilinear weight times how much of
// it the point sees (splitProbeSight), the march toward it from where the point's rays start
// (splitRayOrigin) as the point's probe is picked by (splitSeenCell), over the sum of those
// weights of the probes standing that keep light facing n, with the sum in weights and of those
// behind the point's plane in behind, 0 where the point sees none of the eight. The share a
// probe's own rays let through toward the point (splitShareToward) refuses the probes before the
// face whose rays along that way meet the face the point lies on within their interval, which see
// the point, and lets all through where no ray reached the way, as it reaches none of the ways of
// a probe behind the face toward it, so a point weighed by it takes its light from past the face
// and reads dark where those probes hold none. The light of the probes by their trilinear weights
// alone, as splitFinestLight reads it, goes in plain with its weights in plainWeights. Where asks
// is true it asks for each probe it reads for the frame after (splitAskRead), and where the point
// sees none of them, for each probe the read by weight alone takes. A probe's light facing n is
// four reads of the light it keeps facing the gather normals (keepSplitFacings), where
// splitProbeLight reads each of the about 64 merged ways facing n, since the gather reads eight
// probes at every point the eye sees.
public float3 splitSeenLight<H : IRayHits, W : IStoreUints, L : IStoreLight>(H hits, W uints, L light, SplitFrame frame,
    SplitStore shape, float3 p, float3 n, bool asks, out float weights, out float behind, out float3 plain, out float plainWeights)
{
    return splitSightedLight(hits, uints, light, frame, shape, p, n, asks, false, splitNoCornerSights(), weights, behind, plain,
        plainWeights);
}

// The light splitSeenLight takes, each probe's entry and how much of it the point sees taken from
// sights where given is true, as splitCornerSights gave them for p and n, and found in the table
// and marched toward for each probe that keeps light facing n where it is false.
float3 splitSightedLight<H : IRayHits, W : IStoreUints, L : IStoreLight>(H hits, W uints, L light, SplitFrame frame,
    SplitStore shape, float3 p, float3 n, bool asks, bool given, SplitCornerSights sights, out float weights, out float behind,
    out float3 plain, out float plainWeights)
{
    float3 origin = splitRayOrigin(frame, shape, p, n);
    float3 f;
    int3 base = splitFinestCell(frame, shape, p, f);
    SplitFacingRead read = splitGatherRead(n);
    float3 sum = float3(0.0);
    weights = 0.0;
    behind = 0.0;
    plain = float3(0.0);
    plainWeights = 0.0;
    uint alone = 0u;
    for (int corner = 0; corner < 8; corner++)
    {
        uint entry;
        float sight = -1.0;
        if (given)
        {
            entry = sights.entryAt(corner);
            sight = sights.sightAt(corner);
        }
        else
            entry = splitCornerEntry(uints, shape, base, f, corner);
        splitSeenCorner(hits, uints, light, frame, shape, p, n, origin, base, f, corner, entry, sight, read, asks, sum, weights, behind,
            plain, plainWeights, alone);
    }
    if (asks && weights <= 0.0)
    {
        for (int corner = 0; corner < 8; corner++)
        {
            if ((alone & (1u << uint(corner))) == 0u)
                continue;
            uint entry;
            if (given)
                entry = sights.entryAt(corner);
            else
                entry = findSplitProbe(uints, shape, splitKey(0u, base + int3(corner & 1, (corner >> 1) & 1, corner >> 2)));
            splitAskRead(uints, frame, shape, entry);
        }
    }
    plain = plainWeights > 0.0 ? plain / plainWeights : float3(0.0);
    return weights > 0.0 ? sum / weights : float3(0.0);
}

// Gathers the light the point at index takes from the store's finest probes, a thread a point,
// from the probes standing about the point, each by how much of it the point sees from where its
// rays start (splitSeenLight), and where it sees none from those standing by their trilinear
// weights alone, which stand since the point asks for one of them and hold its own rays. A point
// whose weighed probes all stand past a surface from its rays' start, as in a corner whose probes
// lie within the walls about it, sees none of them, and a point that took none would be dark. A
// point none of whose eight finest probes stands, as where the pool refused the probe it asked for
// (takeSeenProbes), takes the light of the probes it sees of the lowest cascade above that it sees
// any of (splitGatherAbove). A point the store does not hold (splitHolds) takes none. The light
// kept is pi times the cosine-weighted mean, the irradiance, as the dense passes' gather keeps it,
// so a binding reads the same light whichever layout it takes. A binding passes the hits its other
// passes take, which the gather marches toward each of the eight probes about a point that holds a
// way facing it. It asks for each probe it reads with any weight for the frame after
// (splitAskRead), so the probes a point reads, and the probes above lending them their light, stand
// while it reads them.
public void gatherSurface<H : IRayHits, W : IStoreUints, L : IStoreLight, A : ISurfacePoints>(H hits, W uints, L light,
    SplitFrame frame, SplitStore shape, A surfaces, uint index)
{
    splitGatherSighted(hits, uints, light, frame, shape, surfaces, index, false, splitNoCornerSights());
}

// Gathers the light the point at index takes as the gatherSurface above does, each of the eight
// probes about it taken at the entry and by how much of it the point sees that sights holds, as
// splitCornerSights gave them for the point's place and normal and the same shape, so a binding's
// pass that reads those probes again for its own light finds and marches each once for both. The
// light kept and the probes asked for are the same to the bit as the gatherSurface above keeps and
// asks for.
public void gatherSurface<H : IRayHits, W : IStoreUints, L : IStoreLight, A : ISurfacePoints>(H hits, W uints, L light,
    SplitFrame frame, SplitStore shape, A surfaces, uint index, SplitCornerSights sights)
{
    splitGatherSighted(hits, uints, light, frame, shape, surfaces, index, true, sights);
}

// Whether none of the eight finest probes about p that give a point there any trilinear weight
// stands, each entry taken from sights where given is true, as splitSightedLight takes them.
bool splitNoFinestStands<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, float3 p, bool given, SplitCornerSights sights)
{
    float3 f;
    int3 base = splitFinestCell(frame, shape, p, f);
    for (int corner = 0; corner < 8; corner++)
    {
        uint entry;
        if (given)
            entry = sights.entryAt(corner);
        else
            entry = splitCornerEntry(uints, shape, base, f, corner);
        if (entry != SplitNone)
            return false;
    }
    return true;
}

// The light the seen point at p facing n takes of the cascades above the finest where none of the
// eight finest probes about it stands (splitNoFinestStands), as where the pool refused the probe
// the point asked for and the point asked for the probe of cascade 1 over it in its stead
// (splitRefuseSeen). It takes the eight of cascade 1 about it, those of the cascade above where it
// sees none of them and so upward, and none past the coarsest. The finest gather falls back to its
// probes' trilinear weights alone where the point sees none of them (splitSightedLight), since the
// point's own ask puts one on its side of a wall. A probe above stands at least twice as far apart
// and may stand past the wall, so its light is taken by sight alone.
float3 splitGatherAbove<H : IRayHits, W : IStoreUints, L : IStoreLight>(H hits, W uints, L light, SplitFrame frame,
    SplitStore shape, float3 p, float3 n)
{
    float3 origin = splitRayOrigin(frame, shape, p, n);
    for (uint cascade = 1u; cascade < shape.cascades; cascade++)
    {
        float weights;
        float3 taken = splitCascadeLight(hits, uints, light, frame, shape, cascade, p, n, origin, weights);
        if (weights > 0.0)
            return taken;
    }
    return float3(0.0);
}

// The light a point at p facing n, its rays starting at origin, takes of the eight probes of
// cascade about it, each weighed by its trilinear weight times how much of it the point sees
// (splitProbeSight), with their weights' sum, 0 where the point sees none of them. A probe above
// the finest keeps no light facing the gather normals, so its merged ways are read here, which only
// a point none of whose finest probes stands pays for. It asks for each probe it reads for the
// frame after (splitAskRead).
float3 splitCascadeLight<H : IRayHits, W : IStoreUints, L : IStoreLight>(H hits, W uints, L light, SplitFrame frame,
    SplitStore shape, uint cascade, float3 p, float3 n, float3 origin, out float weights)
{
    weights = 0.0;
    float3 f;
    int3 base = splitCascadeCell(frame, shape, cascade, p, f);
    float3 sum = float3(0.0);
    for (int corner = 0; corner < 8; corner++)
    {
        int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
        float3 lerps = lerp(1.0 - f, f, float3(offset));
        float weight = lerps.x * lerps.y * lerps.z;
        if (weight <= 0.0)
            continue;
        uint entry = findSplitProbe(uints, shape, splitKey(cascade, base + offset));
        if (entry == SplitNone)
            continue;
        weight *= splitProbeSight(hits, p, origin, splitPlaceOf(frame, shape, cascade, base + offset), SeeingSlack * shape.spacing);
        if (weight <= 0.0)
            continue;
        float facing = 0.0;
        float3 taken = float3(0.0);
        for (uint way = 0u; way < splitMergedWays(cascade); way++)
        {
            float cosine = max(dot(n, splitWay(cascade, way)), 0.0);
            if (cosine <= 0.0)
                continue;
            float4 merged = light.lightAt(splitLightOf(shape, cascade, entry, way, true));
            if (merged.w >= 0.0)
            {
                taken += merged.xyz * cosine;
                facing += cosine;
            }
        }
        if (facing <= 0.0)
            continue;
        splitAskRead(uints, frame, shape, entry);
        sum += taken / facing * weight;
        weights += weight;
    }
    return weights > 0.0 ? sum / weights : float3(0.0);
}

// The gather of both gatherSurface, the sights taken from sights where given is true
// (splitSightedLight).
void splitGatherSighted<H : IRayHits, W : IStoreUints, L : IStoreLight, A : ISurfacePoints>(H hits, W uints, L light,
    SplitFrame frame, SplitStore shape, A surfaces, uint index, bool given, SplitCornerSights sights)
{
    float3 p = surfaces.placeAt(index);
    if (!splitHolds(frame, shape, p))
    {
        surfaces.keepTaken(index, float3(0.0));
        return;
    }
    shape = splitLaidOut(shape);
    float3 n = surfaces.normalAt(index);
    float weights, behind, plainWeights;
    float3 plain;
    float3 taken = splitSightedLight(hits, uints, light, frame, shape, p, n, true, given, sights, weights, behind, plain, plainWeights);
    if (plainWeights <= 0.0 && splitNoFinestStands(uints, frame, shape, p, given, sights))
        taken = splitGatherAbove(hits, uints, light, frame, shape, p, n);
    else if (weights <= 0.0)
        taken = plain;
    surfaces.keepTaken(index, taken * 3.14159265);
}

// The light a ray's hit at p on a face facing n takes of the store, the irradiance a point
// SplitHitLift of the finest spacing off the face along n takes of the finest probes about it, as
// splitFinestLight weighs them, each by its light facing n (splitProbeFacingLight), by the share
// each lets through toward it, and where none lets any through by their trilinear weights alone,
// and none where the store does not hold that place (splitHolds). A binding's hitLight adds the
// face's albedo over pi times it to the face's own light, so the store's probes carry the light's
// bounces from frame to frame and the binding keeps no grid of probes beside them. By a room's edge
// the rays of every probe about the place meet the next face within their interval, past the place,
// so a hit there that took the probes by their share alone would take none. Where asks is true the
// hit asks for the probe it reads for the frame after (askHitProbe). Each of the eight probes is
// found in the table once, for the read and the ask together, which the trace pays for at every
// hit. A probe whose share toward the place is none is read only where the read by share takes
// none, and the read by weight alone then takes those probes alone, since any other probe holding a
// way facing n would have given the read by share its weight.
public float3 splitHitLight<W : IStoreUints, L : IStoreLight>(W uints, L light, SplitFrame frame, SplitStore shape,
    float3 p, float3 n, bool asks)
{
    float spacing = shape.spacing;
    float3 q = p + n * (SplitHitLift * spacing);
    if (!splitHolds(frame, shape, q))
        return float3(0.0);
    shape = splitLaidOut(shape);
    SplitFacingRead read = splitFacingRead(n);
    float3 f;
    int3 base = splitFinestCell(frame, shape, q, f);
    float3 sum = float3(0.0);
    float weights = 0.0;
    uint refused = 0u;
    bool standing = false;
    int3 nearest = base;
    uint nearestEntry = SplitNone;
    float least = 1e30;
    for (int corner = 0; corner < 8; corner++)
    {
        int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
        int3 cell = base + offset;
        uint entry = findSplitProbe(uints, shape, splitKey(0u, cell));
        standing = standing || entry != SplitNone;
        float3 place = splitPlaceOf(frame, shape, 0u, cell);
        float distance = length(place - q);
        if (dot(place - p, n) >= 0.0 && distance < least)
        {
            nearest = cell;
            nearestEntry = entry;
            least = distance;
        }
        float3 lerps = lerp(1.0 - f, f, float3(offset));
        float weight = lerps.x * lerps.y * lerps.z;
        if (weight <= 0.0 || entry == SplitNone)
            continue;
        weight *= splitShareToward(light, shape, entry, 0u, place, q, SeeingSlack * spacing, 1.0, false);
        if (weight <= 0.0)
        {
            refused |= 1u << uint(corner);
            continue;
        }
        float facing;
        float3 taken = splitProbeFacingLight(light, shape, entry, read, facing);
        if (facing <= 0.0)
            continue;
        sum += taken * weight;
        weights += weight;
    }
    if (asks)
        askHitProbe(uints, frame, shape, p, n, standing, nearest, nearestEntry);
    if (weights <= 0.0)
    {
        for (int corner = 0; corner < 8; corner++)
        {
            if ((refused & (1u << uint(corner))) == 0u)
                continue;
            int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
            float3 lerps = lerp(1.0 - f, f, float3(offset));
            float facing;
            float3 taken = splitProbeFacingLight(light, shape, findSplitProbe(uints, shape, splitKey(0u, base + offset)), read, facing);
            if (facing <= 0.0)
                continue;
            float weight = lerps.x * lerps.y * lerps.z;
            sum += taken * weight;
            weights += weight;
        }
    }
    return (weights > 0.0 ? sum / weights : float3(0.0)) * 3.14159265;
}

// The seed a ray's hit gives a probe of the finest cascade (askHitProbe), the hit's place as a
// share of the finest spacing off the probe's place, within two of those spacings along each axis,
// in ten bits an axis below a mark, so a seed is never 0, and its face's normal on the octahedron
// in sixteen bits an axis.
uint splitSeedPlace(SplitFrame frame, SplitStore shape, int3 cell, float3 p)
{
    float3 off = (p + splitEyeRest(frame, shape)) / shape.spacing - float3(cell - splitEyeCell(frame, shape));
    uint3 q = uint3(clamp((off + 2.0) * 256.0, 0.0, 1023.0));
    return 0x40000000u | (q.x << 20) | (q.y << 10) | q.z;
}

float3 splitSeedPlaceOf(SplitFrame frame, SplitStore shape, int3 cell, uint seed)
{
    float3 q = float3(uint3(seed >> 20, seed >> 10, seed) & 1023u) + 0.5;
    float3 off = float3(cell - splitEyeCell(frame, shape)) + q / 256.0 - 2.0;
    return off * shape.spacing - splitEyeRest(frame, shape);
}

uint splitSeedNormal(float3 n)
{
    uint2 q = uint2(saturate(octahedron(n)) * 65535.0 + 0.5);
    return (q.x << 16) | q.y;
}

float3 splitSeedNormalOf(uint packed)
{
    return fromOctahedron(float2(uint2(packed >> 16, packed & 65535u)) / 65535.0);
}

// Asks for the frame after the probe of the finest cascade a ray's hit at p on a face facing n
// reads its light from (splitHitLight), so a face no seen point lies on, as one out of the eye's
// view, holds probes for its hits, given whether any of the eight probes about the place
// SplitHitLift of the finest spacing off the face stands, the nearest of them to that place on the
// side the face faces and that one's entry, as the read's finds give them. Where none of the eight
// stands, the nearest is asked for as a seed, which keeps the place and normal of one of the hits
// asking for it and starts its rays from there (traceSeedRays). Each hit lowers the four uints of
// the ask its key's slot of the table keeps to its mark (splitSeedMark) above a part of its place
// and normal, so the parts that stand are those of the hit of the least mark whatever order the
// threads reach the slot in, and adds one to the ask's count of the hits asking for it. The finest
// pool takes the seeds after every hit has asked (takeSeedAsks), so no hit finds a seed asked for
// at the frame standing and which seeds the hits ask for is the same in any order. Where that probe
// stands and holds a seed it is asked for the frame after, so it stands while hits ask for it, and
// where it stands as a seen point's alone it is left as it is. A binding's hitLight asks through
// splitHitLight, with the face's normal, for the hits of the rays traceSeenRays traces alone, and
// not for those of a seeded probe's own (traceSeedRays) or of a pass that takes probes, so the
// seeds stand one step off the seen faces and go once no seen point's hit asks for them. Seeds
// asked for by their own rays' hits would keep one another standing with no seen face near and
// spread a face further each frame until they filled the pool, and a hit of a pass that takes
// probes would find them standing by the order the threads reach the table. A probe asked for the
// frame after is kept at that frame and asks for its probes above as a seen point's does
// (askCascadeProbes), and one taken at the frame is read as none until the frame after, as any
// probe taken is.
void askHitProbe<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, float3 p, float3 n, bool standing, int3 nearest,
    uint entry)
{
    uint key = splitKey(0u, nearest);
    if (standing)
    {
        if (entry == SplitNone)
            return;
        uint at = splitPoolAt(shape) + SplitEntryUints * entry;
        if (uints.load(at + 3u) != 0u)
            uints.store(at + 1u, frame.frame + 1u);
        return;
    }
    for (uint k = 0u; k < SplitSearch; k++)
    {
        uint slot = splitSlotIndex(shape, key, k);
        uint held = splitExchange(uints, splitTableAt(shape) + 2u * slot, 0u, key);
        if (held == 0u || held == key)
        {
            uint place = splitSeedPlace(frame, shape, nearest, p);
            uint normal = splitSeedNormal(n);
            uint mark = splitSeedMark(place, normal) << 16;
            uint at = splitAsksAt(shape) + SplitAskUints * slot;
            splitLower(uints, at, mark | ((place >> 15) & 0x7FFFu));
            splitLower(uints, at + 1u, mark | (place & 0x7FFFu));
            splitLower(uints, at + 2u, mark | (normal >> 16));
            splitLower(uints, at + 3u, mark | (normal & 0xFFFFu));
            uints.add(at + 4u, 1u);
            return;
        }
    }
}

// The mark of a hit's ask for a seed (askHitProbe), a mix of its place and normal under 65,535,
// so no uint of an ask reaches SplitNone, which marks it empty.
uint splitSeedMark(uint place, uint normal)
{
    return splitMix(place ^ splitMix(normal)) % 65535u;
}

// The order of the seed of the probe at cell among those asked for at a frame, a mix of its cell
// about the eye's, so a scene seen from the same place about it orders its seeds the same wherever
// in the world it lies. A seed's rays are drawn by it (traceSeedRays) as a seen point's are by the
// point's index, and not by its entry, which the order the threads freed and took entries gives.
uint splitSeedOrder(SplitFrame frame, SplitStore shape, int3 cell)
{
    return splitMix(splitKey(0u, cell - splitEyeNearest(frame, shape, 0u)));
}

// The level of a seed that askers hits ask for at a frame, 7 for one and one less for each
// doubling, 0 for 128 or more, so the seeds most hits ask for go first (countSeedAsks) and a pool
// taking fewer seeds than are asked for takes those that light the most hits. An order by the cell
// alone would take a seed one hit asks for as readily as one asked for by hundreds, and under such
// a pool leave many hits reading no seed. The count is taken by its doublings so that a seed's
// level holds from frame to frame as the hits asking for it vary by a few, and the order within a
// level takes the same seeds at the next frame.
uint splitSeedLevel(uint askers)
{
    return 7u - min(uint(firstbithigh(max(askers, 1u))), 7u);
}

// The seeds the finest pool takes at a frame past the probes the seen points took, the most whose
// takes with theirs and the room they leave the next frame (splitRoom) leave no more than the
// entries free, none where theirs leave none. A seed taken past that would go before the seen
// points' probes at the next frame (splitKeptBins), and the room its take adds would shed the other
// seeds taken with it, so the seeds would be taken and shed by turns and none keep its light.
uint splitSeedsTaken<W : IStoreUints>(W uints, SplitStore shape)
{
    uint free = uints.load(0u);
    uint low = uints.load(1u);
    if (low + splitRoom(shape, 0u, low) > free)
        return 0u;
    uint taken = low;
    uint high = free + 1u;
    while (high - low > 1u)
    {
        uint middle = (low + high) / 2u;
        if (middle + splitRoom(shape, 0u, middle) <= free)
            low = middle;
        else
            high = middle;
    }
    return low - taken;
}

// The slot of the table holding the ask for the seed of key, SplitNone where none asked for it.
uint splitAskOf<W : IStoreUints>(W uints, SplitStore shape, uint key)
{
    for (uint k = 0u; k < SplitSearch; k++)
    {
        uint slot = splitSlotIndex(shape, key, k);
        uint held = uints.load(splitTableAt(shape) + 2u * slot);
        if (held == key)
            return uints.load(splitAsksAt(shape) + SplitAskUints * slot) != SplitNone ? slot : SplitNone;
        if (held == 0u)
            return SplitNone;
    }
    return SplitNone;
}

// Reads the ask for a seed the slot of the table at index keeps, a thread a slot after
// traceSeenRays and before takeSeedAsks, and leaves it to another (SplitLeft) where its four parts
// do not read back one hit's place and normal by their mark, or where a seed asked for at the frame
// within a cell of its own along each axis comes before it by the level of the hits asking for each
// (splitSeedLevel) and then by their order (splitSeedOrder), and counts it in the bin of its level
// and order where not. A hit asks for one seed of the eight probes about it and none once one of
// them stands, so two seeds within a cell of one another may be asked for by hits that would have
// asked for one alone had the threads met in turn, and the first by their level and order goes
// before the other. The hits ask for the other again at the frames after where none of their eight
// then stands. The thread of the first slot keeps the count of seeds the finest pool takes at the
// frame (splitSeedsTaken).
public void countSeedAsks<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint index)
{
    if (index == 0u)
        uints.store(splitSeedBinsAt(shape) + SplitSeedBins, splitSeedsTaken(uints, splitLaidOut(shape)));
    if (index >= splitTableSlots(shape))
        return;
    uint key = uints.load(splitTableAt(shape) + 2u * index);
    uint at = splitAsksAt(shape) + SplitAskUints * index;
    uint lowest = uints.load(at);
    if (key == 0u || lowest == SplitNone)
        return;
    uint place = 0x40000000u | ((lowest & 0x7FFFu) << 15) | (uints.load(at + 1u) & 0x7FFFu);
    uint normal = (uints.load(at + 2u) << 16) | (uints.load(at + 3u) & 0xFFFFu);
    int3 cell = splitCellOf(frame, shape, key);
    uint order = splitSeedOrder(frame, shape, cell);
    uint level = splitSeedLevel(uints.load(at + 4u));
    bool leads = splitSeedMark(place, normal) == lowest >> 16;
    for (int k = 0; k < 27 && leads; k++)
    {
        int3 near = cell + int3(k % 3, (k / 3) % 3, k / 9) - 1;
        uint other = k == 13 ? SplitNone : splitAskOf(uints, shape, splitKey(0u, near));
        if (other == SplitNone)
            continue;
        uint theirs = splitSeedLevel(uints.load(splitAsksAt(shape) + SplitAskUints * other + 4u));
        leads = theirs > level || theirs == level && splitSeedOrder(frame, shape, near) > order;
    }
    if (!leads)
    {
        uints.store(splitTableAt(shape) + 2u * index + 1u, SplitLeft);
        return;
    }
    uints.store(at + 1u, place);
    uints.store(at + 2u, normal);
    uint orders = SplitSeedBins / 8u;
    uints.store(at + 3u, level * orders + order / (0xFFFFFFFFu / orders + 1u));
    uints.add(splitSeedBinsAt(shape) + uints.load(at + 3u), 1u);
}

// Takes an entry of the finest pool for the seed the slot of the table at index asks for, a thread
// a slot after countSeedAsks and before traceSeedRays, where the seeds counted in its order's bin
// and those before it are no more than the pool takes at the frame, so the pool takes the first
// seeds by their level and order whatever order the threads reach it in. The seed is asked for the
// frame after and keeps its hit's place and normal. A seed it does not take holds its slot of the
// table for the frame with no entry, as a probe its pool is short of does.
public void takeSeedAsks<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint index)
{
    if (index >= splitTableSlots(shape))
        return;
    uint slot = splitTableAt(shape) + 2u * index;
    uint key = uints.load(slot);
    uint at = splitAsksAt(shape) + SplitAskUints * index;
    if (key == 0u || uints.load(at) == SplitNone || uints.load(slot + 1u) != SplitNone)
        return;
    uint bins = splitSeedBinsAt(shape);
    uint held = 0u;
    for (uint bin = 0u; bin <= uints.load(at + 3u); bin++)
        held += uints.load(bins + bin);
    if (held > uints.load(bins + SplitSeedBins))
        return;
    uint taken = uints.add(1u, 1u);
    if (taken >= uints.load(0u))
        return;
    shape = splitLaidOut(shape);
    uint entry = uints.load(splitFreeAt(shape) + taken);
    splitTakeEntry(uints, frame, shape, key, entry, frame.frame + 1u, uints.load(at + 1u), uints.load(at + 2u));
    uints.store(slot + 1u, entry);
}

// What a binding counts a point by where the light gatherSurface gives it reads dark against the
// binding's own reference, read on its frames as gatherSurface reads the point at p facing n with
// the hits it passes. Its x is the sum of the weights splitSeenLight takes by how much of each
// probe the point sees and its y the sum by the trilinear weights alone, which gatherSurface falls
// back to where x is 0, so a point whose x and y are both 0 gathers no light, none of the probes
// standing about it keeping light facing it from a way its rays reached. Its z is the share of x
// lent by probes behind the point's plane, so a point whose z is half or more takes most of its
// light from probes on the face it lies on or past it. Its w is the frames since the youngest of
// the probes standing about the point was taken, -1 where none of the eight stands, so a point
// whose w is a few frames takes the light of probes that hold few rays. A point the store does not
// hold (splitHolds) reads 0, 0, 0 and -1.
public float4 splitGatherCause<H : IRayHits, W : IStoreUints, L : IStoreLight>(H hits, W uints, L light, SplitFrame frame,
    SplitStore shape, float3 p, float3 n)
{
    if (!splitHolds(frame, shape, p))
        return float4(0.0, 0.0, 0.0, -1.0);
    float weights, behind, plainWeights;
    float3 plain;
    splitSeenLight(hits, uints, light, frame, shape, p, n, false, weights, behind, plain, plainWeights);
    float3 f;
    int3 base = splitFinestCell(frame, shape, p, f);
    float youngest = -1.0;
    for (int corner = 0; corner < 8; corner++)
    {
        int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
        uint entry = findSplitProbe(uints, shape, splitKey(0u, base + offset));
        if (entry == SplitNone)
            continue;
        float age = float(frame.frame - uints.load(splitPoolAt(shape) + SplitEntryUints * entry + 2u));
        youngest = youngest < 0.0 ? age : min(youngest, age);
    }
    return float4(weights, plainWeights, weights > 0.0 ? behind / weights : 0.0, youngest);
}

// The point of a disk of radius 1 a point of the square from -1 to 1 stands for, by the concentric
// map, which keeps each patch's share of the area.
float2 splitDisk(float2 uv)
{
    if (all(uv == 0.0))
        return float2(0.0);
    float r, phi;
    if (abs(uv.x) > abs(uv.y))
    {
        r = uv.x;
        phi = 0.785398163 * (uv.y / uv.x);
    }
    else
    {
        r = uv.y;
        phi = 1.570796327 - 0.785398163 * (uv.x / uv.y);
    }
    return r * float2(cos(phi), sin(phi));
}

// The way of index among the ways of a probe of cascade, the middle of its texel of a square of 4
// texels a side for the finest cascade and twice as many for each above, one square for each half
// of the sphere, laid out on the half by the concentric map onto a disk lifted to it by its equal
// area, so each way stands for an equal share of the sphere.
public float3 splitWay(uint cascade, uint index)
{
    return splitSquareWay(4u << cascade, index);
}

// The middle of the texel of index among two squares of side texels a side, the first for the half
// of the sphere above z and the second for the half below, as splitWay lays out a probe's ways.
float3 splitSquareWay(uint side, uint index)
{
    uint texel = index % (side * side);
    return splitSquareLift((float2(float(texel % side), float(texel / side)) + 0.5) / float(side) * 2.0 - 1.0, index < side * side);
}

// The point on the sphere of uv on a half's square, by the concentric map to the disk (splitDisk)
// and the equal-area lift to the half above z where upper is true and below it where false.
float3 splitSquareLift(float2 uv, bool upper)
{
    float2 d = splitDisk(uv);
    float r2 = dot(d, d);
    float z = 1.0 - r2;
    return float3(d * sqrt(max(2.0 - r2, 0.0)), upper ? z : -z);
}

// The index of the way of a probe of cascade that way falls in, the texel of splitWay's squares
// holding it, by the equal-area lift and the concentric map taken back.
public uint splitWayOf(uint cascade, float3 way)
{
    uint side = 4u << cascade;
    float2 uv = splitSquareOf(way);
    uint2 texel = uint2(clamp(int2(floor((uv + 1.0) * 0.5 * float(side))), int2(0), int2(int(side) - 1)));
    return (way.z >= 0.0 ? 0u : side * side) + texel.y * side + texel.x;
}

// The point of the square from -1 to 1 that way falls at on the square of its half of the sphere
// (splitSquareWay), by the equal-area lift and the concentric map taken back. The map takes the
// angle about z to a place along the side of the square's quarter the way falls in, 4/π of the
// arctangent of the smaller coordinate over the larger, and an odd polynomial to degree 13 in
// that ratio gives it without the angle. Its coefficients are fitted to the least worst error
// over the ratios from -1 to 1, and at a ratio of 1 it gives 1 exactly in floats, so a way
// between two quarters falls on the diagonal between them. The way's texel (splitWayOf) is taken
// for each probe a hit or a gathered point reads and in the merge, and an arctangent of two
// arguments costs a range reduction and a polynomial of its own besides the quarters' branches.
float2 splitSquareOf(float3 way)
{
    float az = abs(way.z);
    float2 d = way.xy / sqrt(1.0 + az);
    float r = length(d);
    if (!(r > 0.0))
        return float2(0.0);
    bool wide = abs(d.x) > abs(d.y);
    float t = wide ? d.y / d.x : d.x / d.y;
    float u = t * t;
    float s = r * (t * (1.27323425 + u * (-0.424200207 + u * (0.252111644 + u * (-0.168145984
        + u * (0.100737244 + u * (-0.0422199741 + u * 0.00848299731)))))));
    float2 uv = wide ? float2(r, s) : float2(s, r);
    return (wide ? d.x : d.y) > 0.0 ? uv : -uv;
}

// The normals along each side of each half's square that a probe of the finest cascade keeps its
// light facing (keepSplitFacings), laid out on the sphere as its ways are (splitSquareWay). A hit
// reads the four about its face's normal (splitFacingRead) where splitProbeMeanLight reads the 16
// of the 32 ways its face sees. A way's light falls across the share of the sphere the way stands
// for, and at 6 a side the four normals a hit reads by their bilinear weights follow that share as
// the loop over the ways does. Fewer normals smear the light of a lamp that falls along a single
// way over the normals about it, and more bring the read no nearer the light a face takes, since
// the merge keeps one mean a way.
public static const uint SplitFacingSide = 6u;

// The normals a probe of the finest cascade keeps its light facing, a square of SplitFacingSide a
// side for each half of the sphere.
public static const uint SplitFacings = 2u * SplitFacingSide * SplitFacingSide;

// The facing normal of index, the middle of its texel of the squares of SplitFacingSide a side
// laid out as a probe's ways are (splitSquareWay).
public float3 splitFacing(uint index)
{
    return splitSquareWay(SplitFacingSide, index);
}

// The four normals about a face's normal of a table a probe of the finest keeps its light facing
// and the weight of each, the bilinear weights about the normal's point on its half's square
// (splitSquareOf), the facing normals (splitFacing) a hit reads (splitFacingRead) and the gather
// normals (splitGatherFacing) a point's gather reads (splitGatherRead), of each of the eight
// probes about its place.
public struct SplitFacingRead
{
    public uint4 facings;
    public float4 weights;
}

// The four facing normals about n and their weights (SplitFacingRead).
public SplitFacingRead splitFacingRead(float3 n)
{
    float2 t = (splitSquareOf(n) + 1.0) * 0.5 * float(SplitFacingSide) - 0.5;
    int2 low = int2(floor(t));
    float2 f = t - float2(low);
    bool above = n.z >= 0.0;
    SplitFacingRead read;
    read.facings = uint4(splitFacingOf(low, above), splitFacingOf(low + int2(1, 0), above), splitFacingOf(low + int2(0, 1), above),
        splitFacingOf(low + int2(1, 1), above));
    read.weights = float4((1.0 - f.x) * (1.0 - f.y), f.x * (1.0 - f.y), (1.0 - f.x) * f.y, f.x * f.y);
    return read;
}

// The index of the facing normal at texel of the square of the half of the sphere above z where
// above is true and below it where false. A texel one past an edge of the square along one axis
// stands for the texel at that edge of the other half's square, since both squares' edges lie on
// the circle between the halves, each point of one edge on the same point of the other's, and one
// past an edge along both axes for the corner texel of its own half, so the read is the same from
// either half at the corner, where both squares' corners meet.
uint splitFacingOf(int2 texel, bool above)
{
    int last = int(SplitFacingSide) - 1;
    bool outX = texel.x < 0 || texel.x > last;
    bool outY = texel.y < 0 || texel.y > last;
    uint2 at = uint2(clamp(texel, int2(0), int2(last)));
    bool upper = outX != outY ? !above : above;
    return (upper ? 0u : SplitFacingSide * SplitFacingSide) + at.y * SplitFacingSide + at.x;
}

// The texels along each side of each half's square whose corners are the normals a probe of the
// finest cascade keeps its light facing for the gather (keepSplitFacings), laid out on the sphere
// as its ways are (splitSquareWay). A point's gather reads the four about its face's normal by
// their bilinear weights (splitGatherRead), where splitProbeLight reads each merged way the face
// sees. Four normals' cosines blended by those weights make a lobe wider than the face's own
// cosine, which takes light from ways behind the face, so the normals stand at the texels'
// corners, where the six axes and the circle between the halves lie, and a face along an axis
// reads its own cosine as the loop does. More a side bring the lobe nearer the face's cosine off
// the axes, and the facing pass keeps each normal more at every probe of the finest.
public static const uint SplitGatherSide = 8u;

// The normals a probe of the finest cascade keeps its light facing for the gather, the corners of
// the texels of a square of SplitGatherSide a side for each half of the sphere, those on a
// square's edge, on the circle between the halves, held once for both halves.
public static const uint SplitGatherFacings = 2u * SplitGatherSide * SplitGatherSide + 2u;

// The gather normal of index, a corner of the texels of the squares of SplitGatherSide a side laid
// out as a probe's ways are (splitSquareWay), the upper half's corners first, its edge among them,
// and then the lower half's corners within its edge.
public float3 splitGatherFacing(uint index)
{
    uint across = SplitGatherSide + 1u;
    uint within = SplitGatherSide - 1u;
    bool upper = index < across * across;
    uint below = upper ? 0u : index - across * across;
    uint2 corner = upper ? uint2(index % across, index / across) : uint2(below % within, below / within) + 1u;
    return splitSquareLift(float2(corner) / float(SplitGatherSide) * 2.0 - 1.0, upper);
}

// The four gather normals about n and their weights (SplitFacingRead), the corners of the texel of
// its half's square holding n's point (splitSquareOf) by their bilinear weights, so a normal at a
// corner reads that gather normal alone, and one on the square's edge reads the corners along that
// edge alone, which both halves hold.
public SplitFacingRead splitGatherRead(float3 n)
{
    float2 t = clamp((splitSquareOf(n) + 1.0) * 0.5 * float(SplitGatherSide), float2(0.0), float2(float(SplitGatherSide)));
    int2 low = min(int2(floor(t)), int2(int(SplitGatherSide) - 1));
    float2 f = t - float2(low);
    bool above = n.z >= 0.0;
    SplitFacingRead read;
    read.facings = uint4(splitGatherFacingOf(low, above), splitGatherFacingOf(low + int2(1, 0), above),
        splitGatherFacingOf(low + int2(0, 1), above), splitGatherFacingOf(low + int2(1, 1), above));
    read.weights = float4((1.0 - f.x) * (1.0 - f.y), f.x * (1.0 - f.y), (1.0 - f.x) * f.y, f.x * f.y);
    return read;
}

// The index of the gather normal at corner of the texels of the square of the half of the sphere
// above z where above is true and below it where false (splitGatherFacing). A corner on the
// square's edge is the upper half's, since both squares' edges lie on the circle between the
// halves, each point of one edge on the same point of the other's, so the read is the same from
// either half there.
uint splitGatherFacingOf(int2 corner, bool above)
{
    uint across = SplitGatherSide + 1u;
    uint2 at = uint2(corner);
    bool edge = at.x == 0u || at.y == 0u || at.x == SplitGatherSide || at.y == SplitGatherSide;
    return above || edge ? at.y * across + at.x : across * across + (at.y - 1u) * (SplitGatherSide - 1u) + at.x - 1u;
}

// The length of the finest cascade's interval as a share of its spacing, each cascade above
// reaching four times as far past where the one below ends.
public static const float SplitBaseInterval = 1.6;

// How far off the surface along its normal a seen point's ray starts, in units of the world, as a
// traced reference starts its rays. The march from there reads the face it leaves as no hit
// (IRayHits.offFace), so the start stands at the point. A start lifted off the face let the
// point's rays, and so its probe's stored light, see over a wall the point does not.
public static const float SplitSeat = 0.001;

// How far short of its probe's place, along the line from its point's start, the part of a seen
// point's ray over the interval of a cascade above the finest starts, as a share of that cascade's
// spacing (splitPartStart). The finest's start is its point's own (splitRayOrigin).
public static const float SplitPartReach = 0.25;

// How far off the face along its normal a ray's hit reads the store (splitHitLight), as a share of
// the finest spacing. The probes a face's seen points ask for stand about those points on the side
// the face faces (splitSeenCell), so the eight about a place half a spacing off the face hold them
// wherever the face lies against the store's grid, where the eight about a place a whole spacing
// off hold none of a face on one of the grid's planes, whose points ask for the probes on it.
public static const float SplitHitLift = 0.5;

// How many parts of one a ray's light and its share let through are added to the store's sums as,
// each part a whole number, so light below a 2048th of one is lost to rounding and a ray's light is
// held at 16384 at most, since a way's sums hold 2^32 parts. A cascade above the finest adds the
// parts once for each part the ray counts (SplitRayParts), after they are rounded, so a ray that
// counts little loses no more of its light than one that counts whole.
public static const float SplitSumScale = 1024.0;

// The most rays a way's kept light is the mean of, past which each ray of a frame replaces one
// part in this of it, so a way's light settles as its rays come and then follows a change of
// light over this many of them.
public static const uint SplitKeptRays = 256u;

// The parts a whole ray counts in a way's count. A seen point that sends several rays a frame after
// a change counts as one ray in the cascades above the finest, each of its rays a share of one
// (splitRayParts), so the points about a coarse probe weigh alike in its light whichever of them
// send more. In the finest the points of a probe send alike, and each ray counts whole. A fresh
// probe's points count each of their rays whole in every cascade, since the light a still scene
// keeps is for long the mean of those first frames, and shares would leave it that of fewer rays.
public static const uint SplitRayParts = 8u;

// The bits of a way's count of rays that count the parts of the frame's rays (SplitRayParts), the
// 12 bits above them keeping how many parts its kept light is the mean of, the one above those the
// mark of a way let go in the turn (SplitLetGoBit), the next SplitAloneBit and the highest the mark
// of a change (SplitChangedBit). While a way holds SplitAloneBit the lowest SplitLeftBits of the 12
// keep the frames it has left to take alone and the 3 above them the parts past the whole rays the
// low 8 bits of its squares count (keepSplitLight).
public static const uint SplitCountBits = 17u;
public static const uint SplitLeftBits = 9u;

// The bit of a way's count of rays that marks a way a change let go (keepSplitLight with changes)
// until its kept light is the mean of SplitKeptRays rays, while which it is not let go in turn
// (readSplitMoved).
public static const uint SplitChangedBit = 1u << 31u;

// The bit of a way's count of rays that marks a way a change let go or a probe taken while it takes
// the light of each frame alone, its 9 bits above SplitCountBits counting the frames it has left to
// take so in place of its rays, those of a probe taken counted past SplitTakenFrames.
public static const uint SplitAloneBit = 1u << 30u;

// The bit of a way's count of rays that marks a way let go until the turn it was let go in ends
// (SplitLookFrames), which the merge reads to mark the ways whose merged light holds its light
// (markSplitMoved).
public static const uint SplitLetGoBit = 1u << 29u;

// The fewest frames from the one a change lets a way go at that replace its light with their own,
// each that brings rays, after which its light is the plain mean of its frames from the last of
// them up to SplitKeptRays rays, a frame with no rays keeping what the way holds and counting among
// them. After a change the light a way's rays meet goes on moving over the frames that follow, a
// bounce a frame as the probes its hits read take the change in turn, so a frame soon after the
// change holds light the change has yet to reach, and a way that keeps that frame in its mean
// gives it back to the ways whose hits read it, a loop that lets it go no sooner than the way's
// mean lets the frame go. Frames taken alone let it fall a bounce a frame, and each holds the
// grain of its own few rays until the mean of the frames after it holds enough of them, so past
// these a way takes frames alone only while its cascade's field moves (SplitLetGoFrames). Taken
// alone and no more, six leave
// of a lamp switched off in a room lit by itself 0.037, 0.024 and 0.019 a point over a store the
// lamp never lit at the 8th, 16th and 30th frame, where two taken alone and the frames after
// weighed by their order leave 0.046, 0.029 and 0.021, and a court every way of which was let go
// with no light changed reads a grain about each part of 0.042 at the 8th frame and 0.022 at the
// 16th, as two do by the 16th. Eight leave 0.026, 0.018 and 0.015 of the lamp, though a lamp
// switched on in a store not lit by itself then lies further than a 20th from its steady light at
// the 8th frame (by readings not committed).
public static const uint SplitAloneFrames = 6u;

// The most frames from the one a change lets a way go at that take their light alone. Past its
// SplitAloneFrames a way ends them at the first frame that brings rays after one over which the
// light of the ways of its cascade taking frames alone held still (SplitSettleShare), and that
// frame starts its mean. A change's light falls a bounce a frame through the probes whose hits read
// it, over more frames in a room lit by itself, and a way whose mean starts while that goes on
// keeps the light of a field the change had yet to settle in its mean for as many rays as it
// takes, which a lamp switched off shows as light the lamp left long after. A lamp switched off in
// a room whose faces give back 1.2 times the light they meet, where every way let go took six
// frames alone and no more, left 0.078 of the light it gave a point over a store it never lit at
// the 90th frame, and 0.021 under this bound and the frames a probe taken takes alone
// (SplitTakenFrames), 0.033 and 0.013 in a room whose faces give back all they meet, and a sun
// stepped across a court holds its 90th part at the 16th frame within 0.002 of the six alone (by
// readings not committed).
public static const uint SplitLetGoFrames = 64u;

// The count a probe taken counts its frames taken alone past, so its count holds them apart from a
// change's. A probe taken in a field that moves takes the light the field holds at its first
// frames, the store's own first frames among them, so it takes frames alone from its taking as a
// way let go does, up to SplitLetGoFrames, ending them past SplitTakenLeast. A store that keeps
// its probes' first frames holds light of its own first frames the field had yet to reach, and
// copied and let go everywhere with no change it reads 1.021 of its light at the 90th frame, where
// a store warmed under this reads 1.006 of its own (by readings not committed).
public static const uint SplitTakenFrames = 256u;

// The fewest frames from a probe's taking that take their light alone. A store's ways add how far
// their light moved to the sums its frame after reads (splitSettleAt) from the second frame they
// hold light, so the third is the first a probe taken at a store's first frame can read them, and
// a probe taken in a field that holds still takes the third's rays to start its mean.
public static const uint SplitTakenLeast = 3u;

// The share of the light the ways of a cascade taking frames alone brought over a frame that the
// sum of how far each moved from the frame before, those moved down taken from those moved up,
// stays within for the frame to read as still (keepSplitLight). A field a change goes on lighting
// moves most of its ways one way, and a field that holds still moves them by the grain of their few
// rays either way. Where only a change's let-go is so bounded, the light the lamp switched off that
// SplitLetGoFrames names leaves a point at the 90th frame reads alike at a share of 0.002, 0.005
// and 0.010.
public static const float SplitSettleShare = 0.005;

// How many times the root of the sum of the squares of those moves the sum must also pass for the
// frame to read as moving, so a cascade of few ways taking frames alone, whose sum of their grain
// lies past the share of their light, holds still. Taken once, the root lets the lamp switched off
// in a room whose faces give back all they meet fall below a store copied from the steady store and
// let go with no change.
public static const float SplitSettleSpreads = 3.0;

// The most light, and the most of its square, a way adds to its cascade's sums of how far it moved,
// in SplitSumScale, which keeps an add within a uint so it passes the uint it adds to at most once.
// A sum's first uint passes 2^32 where more ways than 2^32 over the most in SplitSumScale add the
// most a frame, so an add that passes it counts one in the uint four past it (splitAddCarried) and
// the frame after reads the sum whole.
public static const float SplitSettleMost = 64.0;
public static const float SplitSettleSquareMost = 256.0;

// The uints past the marks that sum how far the ways taking frames alone moved (splitSettleAt),
// eight for each of at most eight cascades in each of three frames, the one the frame adds to, the
// one before it reads and the one the frame after adds to, which the first thread of the frame
// empties. The first four hold the moves up, the moves down, the light brought and the squares of
// the moves, and the four past them the times each passed 2^32 (splitAddCarried).
public static const uint SplitSettleUints = 192u;

// How many frames after a change last let a way go by crossing it the marks follow the light it
// moved, so the ways whose rays meet faces lit through a way let go are let go in turn
// (addSeenRay), those at rest among them, which look one frame in SplitLookFrames for as long as a
// mark stands (splitWayTakes). A way let go is not let go again while it holds the mark of a change
// (SplitChangedBit), its SplitAloneFrames frames and those after until its light is the mean of
// SplitKeptRays rays, so ways that read each other along a loop of more frames than those could let
// each other go in turn without end, which this bounds.
public static const uint SplitMarkFrames = 32u;

// The frames of a turn, in one of which each way at rest takes its rays while a mark stands, the
// ways of a probe in the same one, so the light a change moved on past its box is met by the ways
// at rest for a share of the rays an awake store takes. A mark stands from the last frame of one
// turn to that of the next, so each way looks at it once. A longer turn finds the light later, and
// marks that outlast the frames a way let go holds the mark of its change let ways go again by
// their own light.
public static const uint SplitLookFrames = 4u;

// The uints of each way in each half of the sums (splitSums).
public static const uint SplitSumUints = 4u;

// How far a way's frames must lie from the light it keeps, summed over the frames running, before
// the way lets its history go and starts again from the frame (keepSplitLight), in the spread of
// its frames' light about what it keeps, so a lamp switched or the sun moved shows within the
// frames that sum takes rather than over SplitKeptRays rays. Each frame of a way taking no frames
// alone whose light is the mean of SplitAgreeRays rays or more adds to the sum of its side,
// brighter or darker, the spreads it lies past the light kept, at most SplitAgreeMost, less
// SplitAgreeSlack, so a frame within the slack takes from the sum, which stops at none, and the
// way keeps the greater of the two sides.
// The spread is taken as at least SplitAgreeShare of the greater of the frame's light and the light
// kept, so a way whose frames hardly vary is not let go for a small change. A way that starts again
// counts the frame's rays as at least SplitAgainRays, so a frame of a ray or two moves it by their
// share of that many rather than putting their light alone in place of its history. The spreads
// are those an engine whose ways take many rays a frame passes keepSplitLight with spreads, and
// keepSplitLight alone keeps each way's history always.
public static const float SplitAgreeSpread = 5.0;
public static const float SplitAgreeMost = 2.0;
public static const float SplitAgreeSlack = 0.5;
public static const float SplitAgreeShare = 0.25;
public static const uint SplitAgreeRays = 16u;
public static const uint SplitAgainRays = 8u;

// Where along its interval of cascade a part of a ray ends, the finest cascade's interval
// SplitBaseInterval spacings long and each above reaching four times as far past the one below.
public float splitIntervalEnd(SplitStore shape, uint cascade)
{
    return SplitBaseInterval * shape.spacing * float((1u << (2u * (cascade + 1u))) - 1u) / 3.0;
}

// The way of the ray the point at index facing n sends in a frame. Each point steps along the
// plane's sequence of the plastic number from an offset of its own, one step a frame, so over
// frames its ways lie evenly over the half of the sphere its normal faces, and two points beside
// each other step from unrelated offsets. A step's point of the square is laid on the half by the
// concentric map and the equal-area lift, as the probes' ways are, and turned onto n.
public float3 splitRayWay(float3 n, uint index, uint frame)
{
    uint seed = splitMix(index * 2u + 1u);
    uint2 u = uint2(seed, splitMix(seed)) + frame * uint2(3242174889u, 2447445414u);
    float2 d = splitDisk(float2(u >> 8) / 16777216.0 * 2.0 - 1.0);
    float r2 = dot(d, d);
    float3 local = float3(d * sqrt(max(2.0 - r2, 0.0)), 1.0 - r2);
    float s = n.z >= 0.0 ? 1.0 : -1.0;
    float a = -1.0 / (s + n.z);
    float b = n.x * n.y * a;
    float3 t = float3(1.0 + s * n.x * n.x * a, s * b, -s * n.x);
    float3 bt = float3(b, s + n.y * n.y * a, -n.y);
    return normalize(local.x * t + local.y * bt + local.z * n);
}

// Where the ray of a seen point at p facing n starts, SplitSeat off the surface along n, the
// marches from it reading that surface as no hit (IRayHits.offFace). The frame and the shape are
// taken as the passes and the bindings that call it pass them.
public float3 splitRayOrigin(SplitFrame frame, SplitStore shape, float3 p, float3 n)
{
    return p + n * SplitSeat;
}

// Adds a part of a ray to the sums of entry's probe along its way, its light, the share it lets
// through past its interval's end and the share it lets leave the world, each weight times, and the
// parts it counts (SplitRayParts).
void addSplitLight<S : IStoreSums>(S sums, SplitStore shape, uint entry, uint way, float3 light, float through, float left, uint weight,
    uint parts)
{
    uint at = SplitSumUints * splitLightAt(shape, entry, way, false);
    uint3 lit = weight * uint3(min(max(light, 0.0), 16384.0) * SplitSumScale + 0.5);
    sums.addLight(at, lit.x);
    sums.addLight(at + 1u, lit.y);
    sums.addLight(at + 2u, lit.z);
    sums.addLight(at + 3u, weight * uint(saturate(left) * SplitSumScale + 0.5));
    sums.addRays(at, weight * uint(saturate(through) * SplitSumScale + 0.5));
    sums.addRays(at + 1u, parts);
}

// The rays a point of a probe that askers points ask for sends a frame, rays of them where the
// probe's points send at most bound together, and else its share of the bound, the fraction of a
// ray by draw, a number from 0 to 1 the frame gives the point.
public uint splitPointRays(uint rays, uint bound, uint askers, float draw)
{
    return min(rays, uint(float(bound) / float(max(askers, 1u)) + draw));
}

// The parts of SplitRayParts each ray splitPointRays gives a point that sends more after a change
// counts in the cascades above the finest, where a probe's points that send one ray each send at
// most most together. The rays a point sends over frames come so to the rays it would send as one
// of those, whatever it sends more, the fraction of a part by draw, another number from 0 to 1,
// since a share rounded to the nearest part would lean all rays of a probe one way.
public uint splitRayParts(uint rays, uint most, uint bound, uint askers, float draw)
{
    float asks = float(max(askers, 1u));
    return uint(float(SplitRayParts) * min(1.0, float(most) / asks) / min(float(rays), float(bound) / asks) + draw);
}

// The frames from its taking within which a probe of the finest cascade is fresh, and the rays
// each seen point that adds its rays to a fresh probe sends a frame rather than one, so a surface
// coming into view fills in within those frames rather than reading dark and noisy over the many
// frames one ray a point takes to reach each way of its probe that faces it.
public static const uint SplitFreshFrames = 16u;
public static const uint SplitFreshRays = 4u;

// The most rays the seen points of a probe of the finest cascade send it a frame together, one
// along each of its ways, and SplitFreshRays times that while it is fresh. The rays a view takes so
// follow the probes that stand in it and not the pixels that see them, since past a ray a way a
// frame a probe's light gains little that its mean over frames does not give.
public static const uint SplitProbeRays = SplitBaseWays;

// The most rays the seen points of a probe of the finest cascade send it a frame together where a
// way drawn for it holds light a change let go, within SplitAskFrames of the change. They are more
// than a fresh probe's, since a way let go shows the light of its frames alone, each by itself,
// while a lamp goes on moving, and since the light of a small lit place far off, which few rays
// meet, keeps its grain until enough of them have. As many for the way's frames alone would leave
// that grain to the few rays a frame that follow.
public static const uint SplitLetGoRays = 8u * SplitProbeRays;

// The frames from the one a change last let a way of a probe of the finest cascade go at within
// which the probe asks its seen points for further rays. The rays its ways hold alone would bound
// them late, since a way few of the points face takes hundreds of frames to its SplitKeptRays, and
// its probe would ask for every point's rays, which go along all its ways, long after the others
// hold theirs. They are as many frames as the most a way takes alone, so the finest's asking ends
// with that of the probes above it.
public static const uint SplitAskFrames = SplitLetGoFrames;

// Sends the seen point at index its frame's rays (splitRayWay), a thread a point after
// askCascadeProbes, SplitFreshRays where its probe of the finest, at the corner the frame's ask
// kept for it (IVisiblePoints.probeCornerAt), was taken within the last SplitFreshFrames frames and
// one otherwise, and fewer where its probe's points together would send more than SplitProbeRays,
// as traceSeenRays with fresh frames gives. A probe finer cells of the field came to hold
// (splitWakeProbe) is not fresh again, since more rays there would bring the light those cells show
// in a single step, at the step of the eye that brought them. The changes are those the frame gives
// keepSplitLight, which lets the ways they cross go, and a way at rest handed none here would be
// let go with no ray of the frame to hold and read as unlit for it.
public void traceSeenRays<P : IVisiblePoints, H : IRayHits, W : IStoreUints, S : IStoreSums, L : IStoreLight, C : ISplitChanges>(
    P points, H hits, W uints, S sums, L light, SplitFrame frame, SplitStore shape, uint index, C changes)
{
    traceSeenRays(points, hits, uints, sums, light, frame, shape, index, SplitFreshFrames, SplitProbeRays, SplitLetGoRays,
        SplitRestFrames, changes);
}

// The same for a host that hands no store's light, whose ways never rest (splitWayTakes), since a
// way at rest is read by its light.
public void traceSeenRays<P : IVisiblePoints, H : IRayHits, W : IStoreUints, S : IStoreSums>(P points, H hits, W uints, S sums,
    SplitFrame frame, SplitStore shape, uint index)
{
    NoStoreLight light;
    NoSplitChanges changes;
    traceSeenRays(points, hits, uints, sums, light, frame, shape, index, SplitFreshFrames, SplitProbeRays, SplitLetGoRays, 0u, changes);
}

// The same with the frames within which a probe is fresh given, 0 for one ray a point always, and
// the most rays a probe's points send it a frame together, 0 for no such bound, and again, the most
// where the probe's ways hold light a change let go. Points that would send more each send the
// share of the bound their count gives them (splitAskersAt), its fraction by a draw of the point
// and the frame, so over frames every point of a probe sends alike and the probe takes about the
// bound. Each ray is marched in parts, one over each cascade's interval, each added to the probe of
// its cascade the point's probe of the finest leads up to (askCascadeProbes), at the way it falls
// in, as the light it met, the share it lets through where it reached its interval's end and the
// march from the point's start met no surface within it, the share it lets leave the world where it
// left it, none of either otherwise, and the parts it counts, a whole ray, or above the finest,
// where the point sends more after a change, the share that leaves the point one ray a frame
// (splitRayParts), so the sky's light past a part that left the world enters its way at the merge
// (mergeSplitCascade), by the light the sky sends then. The finest's part starts at the point's
// start, and each above's toward its probe's place where the way there and on to its interval is
// clear (splitPartStart), so a probe takes the light of its interval about where it stands rather
// than about each of its points, as the merge reads it. The ray goes on to the next cascade's part
// where a part reached its interval's end and the march from the point's start met no surface
// within it, and ends where either met a surface, the part left the world or it ended at the
// coarsest interval's end, so a cascade's probe takes only the rays that reach its interval. A part
// whose march was capped adds nothing and ends the ray, and a binding's cap counts each part's
// steps. A fresh probe's point's further rays of a frame take the steps of its sequence a quarter
// of their range past the frame's, each moving the step's point of the square a quarter across it
// and half up it, so the frame's rays lie on a lattice of four over the square.
public void traceSeenRays<P : IVisiblePoints, H : IRayHits, W : IStoreUints, S : IStoreSums, L : IStoreLight, C : ISplitChanges>(
    P points, H hits, W uints, S sums, L light, SplitFrame frame, SplitStore shape, uint index, uint fresh, uint most, uint again, uint rest, C changes)
{
    if (!points.seenAt(index) || !splitHolds(frame, shape, points.placeAt(index)))
        return;
    shape = splitLaidOut(shape);
    float3 p = points.placeAt(index);
    float3 n = points.normalAt(index);
    float3 origin = splitRayOrigin(frame, shape, p, n);
    int3 cell = splitCornerCell(frame, shape, p, points.probeCornerAt(index));
    uint slot;
    uint finest = findSplitProbe(uints, shape, splitKey(0u, cell), slot);
    uint rays = finest != SplitNone && frame.frame - uints.load(splitPoolAt(shape) + SplitEntryUints * finest + 2u) < fresh
        ? SplitFreshRays : 1u;
    uint bound = most * rays;
    // Where a way of the point's probes holds light a change let go, until its light is the mean of
    // SplitKeptRays rays again (SplitChangedBit) and in the finest cascade for SplitAskFrames at
    // most, the point takes as many rays as a fresh probe's, so a way whose light a lamp carried
    // away takes fresh light soon rather than one ray a point at a time. The probe of the finest
    // cascade asks for all its points, along a way drawn for it and the frame and along the one
    // against it, since its points may face either half. Where each point asked along its own ray,
    // those whose ray went a way let go would weigh the more in its light, and the light of a floor
    // and a wall under one probe would lean to one of them until the way holds its rays. The probes
    // above are asked at their own cells only while their way takes the light of its frames alone
    // (SplitAloneBit), a light of few rays, which a point's further rays steady since each goes a
    // way of its own. Past those frames a point counts there as one ray a frame however many it
    // sends (splitRayParts), so its further rays would bring the way to its whole count no sooner.
    // A way that waits at the last of its frames alone for a ray to reach it takes no more of them,
    // since a wall may stand before its interval for good. Given no fresh frames a point takes one
    // ray as above.
    bool shared = false;
    if (rays == 1u && fresh > 0u)
    {
        uint went = finest == SplitNone ? 0u : uints.load(splitPoolAt(shape) + SplitEntryUints * finest + 11u);
        bool asks = went != 0u && frame.frame - went <= SplitAskFrames;
        uint coarsest = shape.cascades - 1u;
        float3 along = splitWay(coarsest, splitMix(splitMix(splitKey(0u, cell)) + frame.frame) % splitWays(coarsest));
        int3 at = cell;
        for (uint c = 0u; c < shape.cascades && !shared; c++)
        {
            uint entry = c > 0u ? findSplitProbe(uints, shape, splitKey(c, at)) : asks ? finest : SplitNone;
            for (uint side = 0u; entry != SplitNone && side < 2u; side++)
            {
                uint counts = sums.loadRays(SplitSumUints
                    * splitLightAt(shape, entry, splitWayOf(c, side == 0u ? along : -along), false) + 1u);
                uint left = (counts >> SplitCountBits) & ((1u << SplitLeftBits) - 1u);
                shared = shared || (counts & SplitChangedBit) != 0u && ((counts & SplitAloneBit) != 0u ? left > 1u : c == 0u);
            }
            at = (at + 1) >> 1;
        }
        if (shared)
        {
            rays = SplitFreshRays;
            bound = again;
        }
    }
    uint drawn = splitMix(splitMix(index) + frame.frame);
    bool bounded = most > 0u && finest != SplitNone;
    uint askers = bounded ? uints.load(splitAskersAt(shape, slot)) : 1u;
    if (!bounded)
    {
        most = 1u;
        bound = rays;
    }
    uint sent = splitPointRays(rays, bound, askers, float(drawn >> 8u) / 16777216.0);
    for (uint ray = 0u; ray < sent; ray++)
    {
        uint parts = shared ? splitRayParts(rays, most, bound, askers, float(splitMix(drawn + ray + 1u) >> 16u) / 65536.0) : SplitRayParts;
        addSeenRay(hits, uints, sums, light, frame, shape, origin, n, splitRayWay(n, index, frame.frame + ray * 1073741824u), cell, parts,
            rest, changes);
    }
}

// Where the part over cascade's interval of a ray along way whose point's start is origin, off a
// surface facing normal, starts, for the probe at cell of a cascade above the finest, on the line
// from origin to the probe's place SplitPartReach of its spacing short of it, or at origin where
// origin lies nearer the place than that. A start lying nearer the point's surface than origin, as
// one does where the probe's place lies along or behind that surface, is raised along the normal to
// origin's height off it above the second cascade, and the second cascade's part keeps origin. A
// start sunk toward its point's own surface reads that surface in the probe's place, which the move
// never meant. The part starts at origin too where the march from origin to its start, which
// reads the point's face as no hit (IRayHits.offFaceUnlit), meets or crosses a surface, reaches
// the field's edge or takes its cap, or where the march from its start along way to the interval's
// start does. A part's march begins at its interval's start, so nothing would march the stretch
// from a moved start to it, and a pane, a frame or a wall standing there would let the part read
// what lies past it. The two marches read where they end and what they carry alone, as the sight
// tests do, so they take no light (IRayHits.alongUnlit).
float3 splitPartStart<H : IRayHits>(H hits, SplitFrame frame, SplitStore shape, uint cascade, int3 cell, float3 origin,
    float3 normal, float3 way)
{
    float spacing = splitSpacing(shape, cascade);
    float3 toward = splitPlaceOf(frame, shape, cascade, cell) - 0.5 * (spacing - shape.spacing) - origin;
    float distance = length(toward);
    float reach = SplitPartReach * spacing;
    if (distance <= reach)
        return origin;
    float3 start = origin + toward * ((distance - reach) / distance);
    float sunk = dot(origin - start, normal);
    if (sunk > 0.0 && cascade == 1u)
        return origin;
    start += normal * max(sunk, 0.0);
    float3 move = start - origin;
    float moved = length(move);
    if (moved <= 0.0)
        return origin;
    ProbeRay test = hits.offFaceUnlit(origin, move / moved, moved);
    if (test.ended != RayPast || test.carried < 1.0)
        return origin;
    ProbeRay stretch = hits.alongUnlit(start, way, 0.0, splitIntervalEnd(shape, cascade - 1u));
    return stretch.ended == RayPast && stretch.carried >= 1.0 ? start : origin;
}

// Whether a way may hold the merge's mark at the frame, the marks at splitMarkAt given. A mark set
// at a frame stands until the last frame of the turn it was set in or, set at that frame, of the
// next (keepSplitLight).
bool splitMarksStand<W : IStoreUints>(W uints, SplitFrame frame, uint marks)
{
    return frame.frame - uints.load(marks + 1u) < SplitLookFrames;
}

// Marks the way at index of the probes' own light whose ray along way met a face at hit, where the
// way holds no mark of a change (SplitChangedBit) and a finest probe about the hit standing before
// the frame holds a way facing back along the ray that the merge before marked (markSplitMoved), so
// the way is let go (keepSplitLight with changes). The hit's light is read about the place
// SplitHitLift of the finest spacing off the face along its normal (splitHitLight), within the
// store's reach of the eye (splitHolds), each finest way by its cosine to the normal, and the march
// does not give the normal, so the ray's way back stands for it. A probe taken at the frame holds
// no light, and its entry may hold the marks of the probe let go from it. A probe of the finest
// holds its ways' marks in one uint.
void readSplitMoved<W : IStoreUints, S : IStoreSums>(W uints, S sums, SplitFrame frame, SplitStore shape, uint index,
    float3 hit, float3 way)
{
    uint marks = splitMarkAt(shape);
    uint read = marks + 3u + splitMarkWords(shape) + index / 32u;
    uint bit = 1u << (index % 32u);
    float3 p = hit - way * (SplitHitLift * shape.spacing);
    uint counts = sums.loadRays(SplitSumUints * index + 1u);
    if ((uints.load(read) & bit) != 0u || (counts & SplitChangedBit) != 0u || !splitHolds(frame, shape, p))
        return;
    float3 f;
    int3 base = splitFinestCell(frame, shape, p, f);
    for (int corner = 0; corner < 8; corner++)
    {
        int3 offset = int3(corner & 1, (corner >> 1) & 1, corner >> 2);
        float3 lerps = lerp(1.0 - f, f, float3(offset));
        uint entry = lerps.x * lerps.y * lerps.z > 0.0 ? findSplitProbe(uints, shape, splitKey(0u, base + offset)) : SplitNone;
        bool stood = entry != SplitNone && uints.load(splitPoolAt(shape) + SplitEntryUints * entry + 2u) != frame.frame;
        uint held = stood ? uints.load(marks + 3u + splitLightAt(shape, entry, 0u, false) / 32u) : 0u;
        for (uint w = 0u; held != 0u && w < splitWays(0u); w++)
            if (((held >> w) & 1u) != 0u && dot(splitWay(0u, w), way) < 0.0)
            {
                setSplitBit(uints, read, bit);
                return;
            }
    }
}

// The frames from a probe's taking or waking (splitWakeProbe, splitWakeAbove) within which each of
// its ways takes every ray. A store filled from nothing gains its light a bounce a frame as its
// ways fill, so a way that rested once it held its rays would keep the light of before the last of
// them.
public static const uint SplitRestFrames = 128u;

// The fewest rays a way's light rests on, those of the third cascade and above, the finest's
// resting on SplitKeptRays and the second's on a quarter of them. A cascade's ways are four times
// as many as those below it, and a point takes its light over about as many times more of them, so
// each may hold fewer for the same grain at the point.
public static const uint SplitRestRays = 32u;

// The most rays a way of a probe that one taken under it wakes keeps its light as the mean of
// (splitWakeAbove). Fewer let the light of the new points in sooner. A store that does not rest is
// woken as one that does, its ways the mean of up to SplitKeptRays, and a woken way keeps enough of
// them that such a store stays as steady while an eye walks and takes probes at every step.
public static const uint SplitWokenRays = 64u;

// Whether the way whose light lies at index lightAt, of the probe of cascade at entry, takes a ray
// at a frame no change of which crosses it. It does within rest frames of its probe's taking or
// waking, and past them until its light is the mean of enough rays to rest on. One at rest does at
// one frame of each SplitLookFrames where the store looks for the light a change moved, which goes
// on past the change's box a bounce at a time, and lets go what it kept where its ray meets it
// (readSplitMoved). A way keeps its light else, so a host tells the store every change that moves
// its light.
bool splitWayTakes<W : IStoreUints, S : IStoreSums>(W uints, S sums, SplitFrame frame, SplitStore shape, uint cascade, uint entry,
    uint lightAt, uint rest, bool looks)
{
    uint at = splitPoolAt(shape) + SplitEntryUints * entry;
    if (frame.frame - max(uints.load(at + 2u), uints.load(at + 9u)) < rest || looks && (frame.frame + entry) % SplitLookFrames == 0u)
        return true;
    uint counts = sums.loadRays(SplitSumUints * lightAt + 1u);
    return (counts & SplitAloneBit) != 0u
        || (counts & ~(SplitChangedBit | SplitLetGoBit)) >> SplitCountBits
            < SplitRayParts * max(SplitKeptRays >> (2u * cascade), SplitRestRays);
}

// The cascades, a bit each from the finest, whose probes that cell of the finest leads up to take a
// ray along way at the frame, where their way takes one by itself (splitWayTakes) or one of the
// frame's changes crosses it (splitWayCrosses), since keepSplitLight lets it go at the frame and it
// holds the rays of the frame alone from there on. A way at rest that lets no light through ends
// them, since its rays all met a surface within its interval and none reaches the cascades past it.
uint splitRayTakers<W : IStoreUints, S : IStoreSums, L : IStoreLight, C : ISplitChanges>(W uints, S sums, L light, SplitFrame frame,
    SplitStore shape, int3 cell, float3 way, uint rest, bool looks, C changes)
{
    uint takers = 0u;
    for (uint cascade = 0u; cascade < shape.cascades; cascade++)
    {
        int3 at = cell;
        uint entry = findSplitProbe(uints, shape, splitKey(cascade, at));
        cell = (cell + 1) >> 1;
        if (entry == SplitNone)
            continue;
        uint along = splitWayOf(cascade, way);
        uint lightAt = splitLightAt(shape, entry, along, false);
        if (splitWayTakes(uints, sums, frame, shape, cascade, entry, lightAt, rest, looks)
            || splitWayCrosses(changes, frame, shape, cascade, at, along))
            takers |= 1u << cascade;
        else if (light.lightAt(lightAt).w <= 0.0)
            break;
    }
    return takers;
}

// Marches one ray of a seen point from origin, off a surface facing normal, along way in its parts
// and adds them to the probes cell of the finest cascade leads up to, as traceSeenRays lays them.
// Each interval is marched from origin, the finest's reading the point's face as no hit
// (IRayHits.offFace). Where the part's start moves (splitPartStart), which is found before that
// march, the march from origin takes no light (IRayHits.alongUnlit) and the part is marched again
// from its start and takes that march's light and share let through. Where the march from origin
// met a surface within the interval and the part passed, the interval is marched from origin once
// more with its light and the part takes that, so the ray goes on past no surface its point's own
// ray meets and the part holds that surface's light, as a closed room's rays hold its walls' light
// whichever start a part takes. A march whose light no part takes is shaded nowhere, so it asks the
// host for no light and no probe at its hit. A cascade standing no probe at its cell takes the
// march from origin, so the ray goes on past it as far as it would without the probe. A part's
// marches with light lie in one loop of at most two passes, its start first and origin second,
// since a host's binding inlines its shading at each place a march with light lies in the kernel.
// The ray is marched no further than the last cascade whose probe takes it (splitRayTakers), and
// over the interval of one that rests from origin with no light, which finds whether it goes on.
void addSeenRay<H : IRayHits, W : IStoreUints, S : IStoreSums, L : IStoreLight, C : ISplitChanges>(H hits, W uints, S sums, L light,
    SplitFrame frame, SplitStore shape, float3 origin, float3 normal, float3 way, int3 cell, uint parts, uint rest, C changes)
{
    uint marks = splitMarkAt(shape);
    bool watch = splitMarksStand(uints, frame, marks) && frame.frame - uints.load(marks + 2u) < SplitMarkFrames;
    uint takers = rest == 0u ? 0xFFFFFFFFu : splitRayTakers(uints, sums, light, frame, shape, cell, way, rest, watch, changes);
    for (uint cascade = 0u; cascade < shape.cascades && takers >> cascade != 0u; cascade++)
    {
        uint entry = findSplitProbe(uints, shape, splitKey(cascade, cell));
        float from = cascade == 0u ? 0.0 : splitIntervalEnd(shape, cascade - 1u);
        float end = splitIntervalEnd(shape, cascade);
        if ((takers >> cascade & 1u) == 0u)
        {
            ProbeRay past = cascade == 0u ? hits.offFaceUnlit(origin, way, end) : hits.alongUnlit(origin, way, from, end);
            if (past.ended != RayPast)
                return;
            cell = (cell + 1) >> 1;
            continue;
        }
        float3 start = cascade > 0u && entry != SplitNone
            ? splitPartStart(hits, frame, shape, cascade, cell, origin, normal, way) : origin;
        bool moved = any(start != origin);
        bool met = false;
        if (moved)
        {
            ProbeRay own = hits.alongUnlit(origin, way, from, end);
            if (own.ended == RayCapped)
                return;
            met = own.ended == RayMet;
        }
        ProbeRay part;
        float3 marched = moved ? start : origin;
        [loop]
        for (uint pass = 0u;; pass++)
        {
            if (cascade == 0u)
                part = hits.offFace(origin, way, end);
            else
                part = hits.along(marched, way, from, end);
            if (part.ended == RayCapped)
                return;
            if (pass > 0u || !met || part.ended != RayPast)
                break;
            marched = origin;
        }
        if (watch && entry != SplitNone && part.ended == RayMet)
            readSplitMoved(uints, sums, frame, shape, splitLightAt(shape, entry, splitWayOf(cascade, way), false),
                marched + way * part.t, way);
        if (entry != SplitNone)
            addSplitLight(sums, shape, entry, splitWayOf(cascade, way), part.light, part.ended == RayPast ? part.carried : 0.0,
                part.ended == RayLeft ? part.carried : 0.0, cascade == 0u ? 1u : parts, cascade == 0u ? SplitRayParts : parts);
        if (part.ended != RayPast)
            return;
        cell = (cell + 1) >> 1;
    }
}

// The rays a probe of the finest cascade holding a seed sends a frame (traceSeedRays), one along
// each of its ways, so a seeded probe's ways take their rays as fast as those of a probe its seen
// points ask for at a few points a way.
public static const uint SplitSeedRays = SplitBaseWays;

// Sends a ray of a probe of the finest cascade's pool from the seed a ray's hit gave it
// (askHitProbe), a thread a light of the finest pool (SplitStoreShape.CascadeLights), the entry at
// index over SplitSeedRays and the ray at the rest, after takeSeedAsks, for every entry holding a
// seed, asked for at the frame or not. A seed stands one step off the seen faces and a seen point's
// ray meets its face in some frames alone, so a seed traced only while a hit asks for it would hold
// the rays of those frames alone and read its ways short of their light. A thread a ray keeps a
// seeded probe's rays apart on a device, where a loop of them in one thread would hold its group
// for all the marches. The rays start where a seen point's at the seed's place facing its normal
// would (splitRayOrigin), step along the sequence of splitRayWay from the offset of the seed's
// order (splitSeedOrder), SplitSeedRays steps a frame, so they lie evenly over the half of the
// sphere the seed's face faces, and add their parts to the probe and to those it leads up to as a
// seen point's do (addSeenRay). A face out of the eye's view so holds the light its hits read. A
// binding's hitLight asks for no probe at the hits of these rays (askHitProbe), so the seeds stand
// one step off the seen faces.
public void traceSeedRays<H : IRayHits, W : IStoreUints, S : IStoreSums, L : IStoreLight, C : ISplitChanges>(H hits, W uints, S sums,
    L light, SplitFrame frame, SplitStore shape, uint index, C changes)
{
    traceSeedRays(hits, uints, sums, light, frame, shape, index, SplitRestFrames, changes);
}

// The same for a host that hands no store's light, whose ways never rest, as traceSeenRays without
// one.
public void traceSeedRays<H : IRayHits, W : IStoreUints, S : IStoreSums>(H hits, W uints, S sums, SplitFrame frame,
    SplitStore shape, uint index)
{
    NoStoreLight light;
    NoSplitChanges changes;
    traceSeedRays(hits, uints, sums, light, frame, shape, index, 0u, changes);
}

// The same with the frames given from a probe's taking or waking within which its ways take every
// ray (splitWayTakes), 0 for always.
public void traceSeedRays<H : IRayHits, W : IStoreUints, S : IStoreSums, L : IStoreLight, C : ISplitChanges>(H hits, W uints, S sums,
    L light, SplitFrame frame, SplitStore shape, uint index, uint rest, C changes)
{
    if (index >= shape.slots * SplitSeedRays)
        return;
    uint entry = index / SplitSeedRays;
    uint at = splitPoolAt(shape) + SplitEntryUints * entry;
    uint seed = uints.load(at + 3u);
    if (uints.load(at) == 0u || seed == 0u)
        return;
    int3 cell = int3(asint(uints.load(at + 4u)), asint(uints.load(at + 5u)), asint(uints.load(at + 6u)));
    float3 p = splitSeedPlaceOf(frame, shape, cell, seed);
    float3 n = splitSeedNormalOf(uints.load(at + 7u));
    if (!splitHolds(frame, shape, p))
        return;
    shape = splitLaidOut(shape);
    float3 origin = splitRayOrigin(frame, shape, p, n);
    uint draw = splitSeedOrder(frame, shape, cell);
    addSeenRay(hits, uints, sums, light, frame, shape, origin, n,
        splitRayWay(n, draw, frame.frame * SplitSeedRays + index % SplitSeedRays), cell, SplitRayParts, rest,
        changes);
}

// Whether the rays of way of the probe of cascade at cell may cross a box of changes over the
// cascade's interval. The probe holds the rays of points whose finest cells climb to its cell,
// which lie within a span of its spacing along each axis, from half the finest spacing past its
// place back, each ray starting SplitSeat off its surface, along a way within its texel, which
// lies within twice the angle of a disk of the texel's share of the sphere about the way's middle.
// The box is grown by half the span, by a finest spacing for a hit lying past the surface it
// meets, by the seat and by the width the texel spreads to at the interval's end, and
// the part of the interval along the way's middle from the middle of the span is tested against it.
public bool splitWayCrosses<C : ISplitChanges>(C changes, SplitFrame frame, SplitStore shape, uint cascade, int3 cell, uint way)
{
    float spacing = splitSpacing(shape, cascade);
    float3 place = splitPlaceOf(frame, shape, cascade, cell) - 0.5 * (spacing - shape.spacing);
    float3 dir = splitWay(cascade, way);
    float start = cascade == 0u ? 0.0 : splitIntervalEnd(shape, cascade - 1u);
    float end = splitIntervalEnd(shape, cascade);
    float spread = sin(min(4.0 / sqrt(float(splitWays(cascade))), 1.570796327));
    float margin = 0.5 * (spacing + shape.spacing) + shape.spacing + SplitSeat + end * spread;
    for (uint k = 0u; k < changes.changes(); k++)
    {
        float3 low = changes.changeLow(k) - margin;
        float3 high = changes.changeHigh(k) + margin;
        float3 inverse = 1.0 / select(abs(dir) > 1e-6, dir, float3(1e-6));
        float3 a = (low - place) * inverse;
        float3 b = (high - place) * inverse;
        float near = max(max(min(a.x, b.x), min(a.y, b.y)), max(min(a.z, b.z), start));
        float far = min(min(max(a.x, b.x), max(a.y, b.y)), min(max(a.z, b.z), end));
        if (near <= far)
            return true;
    }
    return false;
}

// Keeps each way's light from the frame's sums, a thread a way of every probe's own light after
// traceSeenRays, and empties the sums. A way its rays reached takes the mean of its kept light
// over the rays it is the mean of and of the frame's rays, its light and the share let through,
// those rays counted up to SplitKeptRays, so it holds the mean of all its rays until that many
// and moves by a share of one over SplitKeptRays a ray after. A way no ray reached keeps its light
// and its count, and a probe taken this frame first reads none along each way, its w -1, of no
// rays, so the light its entry kept for the probe before is let go, and a way of the finest lets
// its kept sights go with it (splitKeptSight). A way keeps its history always, as keepSplitLight
// with spreads of 0 does, since a way that takes about a ray in several frames meets by chance a
// run of frames of one ray each past its spread often enough to start again on noise, and an engine
// whose ways take many rays a frame, a ray a pixel of its window, passes SplitAgreeSpread to
// keepSplitLight with spreads so a lamp switched shows within frames.
public void keepSplitLight<W : IStoreUints, S : IStoreSums, L : IStoreLight>(W uints, S sums, L light, SplitFrame frame,
    SplitStore shape, uint index)
{
    keepSplitLight(uints, sums, light, frame, shape, index, 0.0);
}

// The same with the spreads past which a way's frames disagree given, 0 for a way that keeps its
// history always. The light a frame brings along a way, the mean of its red, green and blue, is
// read against the mean of the light kept, and the way keeps beside its light the mean of the
// squares of its frames' light over the same rays, so the spread of its frames about what it keeps
// is the root of that mean less the square of the light kept, and in the low 8 bits of that uint
// the sum of its frames past it in 127ths of the spreads given, its side by its sign. A way whose
// sum reaches the spreads given starts again from the frame, its rays counted as SplitAgainRays
// less the frame's, or none where the frame brings that many, before the frame's, and its sum
// emptied. One frame of a ray that meets a lamp the way rarely sees lies many spreads past its
// light, as a lamp switched on does, and a lamp switched off leaves each frame of a way that saw
// it in part within the way's spread, so the sum over frames tells either from noise where one
// frame cannot, and the spreads are read on scenes whose light holds still as well as on those
// whose light changes.
public void keepSplitLight<W : IStoreUints, S : IStoreSums, L : IStoreLight>(W uints, S sums, L light, SplitFrame frame,
    SplitStore shape, uint index, float spread)
{
    NoSplitChanges none;
    keepSplitLight(uints, sums, light, frame, shape, index, spread, none);
}

// The same with the boxes the frame changed given. A way whose rays may cross one
// (splitWayCrosses) lets its light and its count go as a probe taken this frame does, so it reads
// the frame's rays alone where some came and none, its w -1, where none did, which the merge and
// the gather leave out until a ray comes. A way's kept light is the mean of all its rays up to
// SplitKeptRays, so without it a way that took most of its rays before a change keeps their share
// of the light before, a way a change cuts off from its rays keeps that light whole, and a change
// of the share let through moves no light of its frames, so a rule read from a way's own frames
// cannot tell it in time, and the scene that changed names where. A way it lets go takes the light
// of each frame from that one that brings rays alone (SplitAloneBit), its history from before the
// change let go with it, SplitAloneFrames of them and more while the frame before moved the light
// of its cascade's ways taking frames alone (splitSettleAt) up to SplitLetGoFrames, weighs the
// frames from the last of them alike, and holds the mark of the change (SplitChangedBit) until it
// holds SplitKeptRays rays. The ways of a probe taken take frames alone so from its taking, from
// SplitTakenLeast of them, so no way's mean starts in a field that moves, and weigh alike the rays
// of those that read still from the last that read moving. A way whose ray met a face lit through
// a way let go at the frame before (readSplitMoved) is let go as a crossed way is, where it holds
// no mark of a change, so the bounces of the light a change moved reach the ways that read them,
// and while no change lets a way go every way keeps its light as a store given none does.
public void keepSplitLight<W : IStoreUints, S : IStoreSums, L : IStoreLight, C : ISplitChanges>(W uints, S sums, L light,
    SplitFrame frame, SplitStore shape, uint index, float spread, C changes)
{
    // The first thread empties the sums of how far the ways taking frames alone moved that the
    // frame after adds to, which no thread of this frame adds to or reads.
    if (index == 0u)
    {
        uint emptied = splitSettleAt(splitLaidOut(shape)) + SplitSettleUints / 3u * ((frame.frame + 1u) % 3u);
        for (uint k = 0u; k < SplitSettleUints / 3u; k++)
            uints.store(emptied + k, 0u);
    }
    uint side = splitSquareSide(shape.slots);
    uint cascade = 0u;
    uint first = 0u;
    uint lights = 0u;
    uint probes = splitPoolProbesOf(shape.slots, side, 0u);
    while (cascade < shape.cascades && index >= lights + probes * splitWays(cascade))
    {
        lights += probes * splitWays(cascade);
        first += probes;
        cascade++;
        probes = splitPoolProbesOf(shape.slots, side, cascade);
    }
    if (cascade >= shape.cascades)
        return;
    uint entry = first + (index - lights) / splitWays(cascade);
    uint at = splitPoolAt(shape) + SplitEntryUints * entry;
    uint summed = SplitSumUints * index;
    uint counts = sums.loadRays(summed + 1u);
    if (uints.load(at) == 0u)
    {
        if (counts > 0u || sums.loadRays(summed + 2u) != 0u || sums.loadRays(summed + 3u) != 0u)
            for (uint k = 0u; k < SplitSumUints; k++)
            {
                sums.storeLight(summed + k, 0u);
                sums.storeRays(summed + k, 0u);
            }
        return;
    }
    bool crosses = changes.changes() > 0u
        && splitWayCrosses(changes, frame, shape, cascade, splitCellOf(frame, shape, uints.load(at)),
            (index - lights) % splitWays(cascade));
    bool taken = uints.load(at + 2u) == frame.frame;
    // The mark's bits are read past the test of an empty entry, which ends most of the pass's
    // threads, so a thread that leaves at its first test pays for no layout (splitLaidOut). An
    // entry emptied holds the bits set on it until a probe takes it, and the way taken clears
    // them here before any read meets them, since readSplitMoved passes over a probe taken at the
    // frame and a way taken is not let go in turn.
    SplitStore laid = splitLaidOut(shape);
    uint marks = splitMarkAt(laid);
    uint bit = 1u << (index % 32u);
    // A mark goes at the last frame of a turn, before the merge of that frame sets it anew where
    // the way's merged light still holds light let go, and the ways let go in the turn stand as let
    // go to that merge, so a mark stands a whole turn at least, for each way at rest to look at it
    // once.
    bool turn = frame.frame % SplitLookFrames == 0u;
    bool reads = false;
    if (splitMarksStand(uints, frame, marks) || taken)
    {
        uint holds = marks + 3u + index / 32u;
        uint read = holds + splitMarkWords(laid);
        if ((turn || taken) && (uints.load(holds) & bit) != 0u)
            uints.add(holds, 0u - bit);
        reads = (uints.load(read) & bit) != 0u;
        if (reads)
            uints.add(read, 0u - bit);
    }
    bool follows = reads && !crosses && !taken && (counts & SplitChangedBit) == 0u;
    bool letGo = crosses || follows;
    bool fresh = taken || letGo;
    // The frame from which the points of a finest probe send further rays (traceSeenRays), the same
    // written by each of its ways let go at it.
    if (letGo && cascade == 0u)
        uints.store(at + 11u, frame.frame);
    uint count = counts & ((1u << SplitCountBits) - 1u);
    uint stirred = splitStirredAt(laid) + index / 32u;
    bool stands = !fresh && (counts & SplitLetGoBit) != 0u && (frame.frame - 1u) % SplitLookFrames != 0u;
    bool stirs = fresh || count > 0u || stands && turn;
    if (stirs != ((uints.load(stirred) & bit) != 0u))
        uints.add(stirred, stirs ? bit : 0u - bit);
    bool woken = uints.load(at + 9u) == frame.frame;
    // A way no ray reached keeps all it holds unless its frames alone count down.
    if (!stirs && !woken && (counts & (SplitAloneBit | SplitLetGoBit)) == 0u)
        return;
    for (uint k = 0u; fresh && cascade == 0u && k < 4u; k++)
        uints.store(splitSightAt(laid) + 4u * index + k, 0u);
    float4 kept = fresh ? float4(0.0, 0.0, 0.0, -1.0) : light.lightAt(index);
    float left = fresh ? 0.0 : asfloat(sums.loadRays(summed + 3u));
    uint packed = fresh ? 0u : sums.loadRays(summed + 2u);
    float squares = asfloat(packed & 0xFFFFFF00u);
    // A way that takes frames alone counts in place of its rays the frames it has left to take so,
    // which a frame that lets it go sets anew.
    uint stored = fresh ? 0u : (counts & ~(SplitChangedBit | SplitAloneBit | SplitLetGoBit)) >> SplitCountBits;
    bool alone = !fresh && (counts & SplitAloneBit) != 0u;
    bool changed = letGo || !fresh && (counts & SplitChangedBit) != 0u;
    uint frames = letGo ? SplitLetGoFrames : taken ? SplitTakenFrames + SplitLetGoFrames : alone ? stored & ((1u << SplitLeftBits) - 1u) : 0u;
    uint held = alone ? 0u : stored;
    // The frames taken alone count down, a probe taken's past SplitTakenFrames, and end at the last
    // that brings rays, or past the fewest of their kind at the first that brings rays where the
    // frame before moved the light of the cascade's ways taking frames alone by no more than
    // SplitSettleShare of it or SplitSettleSpreads times the root of the squares of their moves,
    // sums this pass adds nothing to.
    bool taking = frames > SplitTakenFrames;
    bool least = taking ? frames + SplitTakenLeast <= SplitTakenFrames + SplitLetGoFrames + 1u
        : frames + SplitAloneFrames <= SplitLetGoFrames + 1u;
    bool still = false;
    if (count > 0u && frames > 0u)
    {
        uint read = splitSettleAt(laid) + SplitSettleUints / 3u * ((frame.frame + 2u) % 3u) + 8u * cascade;
        float moved = splitCarried(uints, read) - splitCarried(uints, read + 1u);
        float grain = SplitSettleSpreads * sqrt(splitCarried(uints, read + 3u) * SplitSumScale);
        still = abs(moved) <= max(SplitSettleShare * splitCarried(uints, read + 2u), grain);
    }
    bool settled = still && least;
    // A way let go takes each of its frames alone's light alone, and the frame they end at holds
    // its rays as the start of its mean. A probe taken's frames alone weigh alike the rays of those
    // that read still, which the low 8 bits of its squares count up to 255 in place of the sum of
    // the spreads its frames lie past its light (past), which a way taking frames alone keeps none
    // of, the parts past whole rays above its frames left, so the frames a still field brings lose
    // none of their rays. One that reads moving keeps its own light and counts none of its rays, so
    // the mean starts again at the next, and the light from before its taking takes no share.
    if (taking)
        held = count == 0u || still ? SplitRayParts * (packed & 0xFFu) + (stored >> SplitLeftBits) : 0u;
    // A probe finer cells of the field came to hold keeps each way's light as the mean of few of
    // its rays or none, the light standing until the way's next ray comes (splitWakeProbe).
    if (woken)
        held = min(held, SplitRayParts * uints.load(at + 10u));
    float past = spread > 0.0 && frames == 0u ? float(int(packed << 24u) >> 24) / 127.0 * spread : 0.0;
    if (count > 0u)
    {
        // The finest adds each ray's light once and those above it once for each part it counts.
        float weight = SplitSumScale * float(count) / (cascade == 0u ? float(SplitRayParts) : 1.0);
        float4 mean = float4(float(sums.loadLight(summed)), float(sums.loadLight(summed + 1u)), float(sums.loadLight(summed + 2u)),
            float(sums.loadRays(summed))) / weight;
        float brought = (mean.x + mean.y + mean.z) / 3.0;
        float had = (kept.x + kept.y + kept.z) / 3.0;
        // A way taking frames alone that held light adds how far the frame's light moved from what
        // it held to its cascade's sums of the frame, its moves up and down apart, which the frame
        // after reads.
        if (alone && kept.w >= 0.0)
        {
            uint adds = splitSettleAt(laid) + SplitSettleUints / 3u * (frame.frame % 3u) + 8u * cascade;
            float moved = brought - had;
            splitAddCarried(uints, adds + (moved >= 0.0 ? 0u : 1u), uint(round(min(abs(moved), SplitSettleMost) * SplitSumScale)));
            splitAddCarried(uints, adds + 2u, uint(round(min(brought, SplitSettleMost) * SplitSumScale)));
            splitAddCarried(uints, adds + 3u, uint(round(min(moved * moved, SplitSettleSquareMost) * SplitSumScale)));
        }
        if (spread > 0.0 && frames == 0u && held >= SplitRayParts * SplitAgreeRays)
        {
            float noise = max(sqrt(max(squares - had * had, 0.0)), SplitAgreeShare * max(brought, had));
            float lies = noise > 0.0 ? clamp((brought - had) / noise, -SplitAgreeMost, SplitAgreeMost) : 0.0;
            float brighter = max(max(past, 0.0) + lies - SplitAgreeSlack, 0.0);
            float darker = max(max(-past, 0.0) - lies - SplitAgreeSlack, 0.0);
            past = brighter >= darker ? brighter : -darker;
            if (abs(past) >= spread)
            {
                held = SplitRayParts * SplitAgainRays - min(count, SplitRayParts * SplitAgainRays);
                past = 0.0;
            }
        }
        else
            past = 0.0;
        held = min(held + count, SplitRayParts * SplitKeptRays);
        float share = min(float(count) / float(held), 1.0);
        kept = lerp(kept, mean, share);
        left = lerp(left, float(sums.loadLight(summed + 3u)) / weight, share);
        squares = lerp(squares, brought * brought, share);
        for (uint k = 0u; k < SplitSumUints; k++)
            sums.storeLight(summed + k, 0u);
        sums.storeRays(summed, 0u);
    }
    if (letGo || stands && turn)
        uints.store(marks, frame.frame + 1u);
    if (crosses)
        uints.store(marks + 2u, frame.frame + 1u);
    bool window = frames > 0u && !(count > 0u && (frames == 1u || frames == SplitTakenFrames + 1u || settled));
    // The parts of the rays a probe taken's frames alone brought, their whole rays in the low 8
    // bits of the squares and the parts past those above the frames left.
    bool alike = window && taking && (count == 0u || still);
    uint brings = alike ? min(held, 256u * SplitRayParts - 1u) : 0u;
    uint leaves = max(frames, taking ? SplitTakenFrames + 2u : 2u) - 1u;
    uint counted = window ? (brings % SplitRayParts << SplitLeftBits | leaves) << SplitCountBits | SplitAloneBit : held << SplitCountBits;
    if (changed && (window || held < SplitRayParts * SplitKeptRays))
        counted |= SplitChangedBit;
    sums.storeRays(summed + 1u, counted | (letGo || stands ? SplitLetGoBit : 0u));
    int sum = spread > 0.0 ? int(round(clamp(past / spread, -1.0, 1.0) * 127.0)) : 0;
    uint low = alike ? brings / SplitRayParts : uint(sum) & 0xFFu;
    sums.storeRays(summed + 2u, (asuint(squares) & 0xFFFFFF00u) | low);
    sums.storeRays(summed + 3u, asuint(left));
    light.keepLight(index, kept);
}
// The sight over a finest way's own interval from its probe's place along the way k of the four of
// cascade 1 within it (splitChildWay), as splitPlaceSight marches it, kept over the way's frames,
// which the merge weighs the probes above by along that way in place of the frame's march alone. A
// way of the finest is wide, and where its middle passes the top of a wall thinner than its
// spacing one of the four ways within it meets the wall's back, so each of the four is marched
// along itself. An engine's field snaps its cascades about the eye, and where its cascade about a
// probe near a corner changes, the march meets a surface in one cascade that the other passes, so
// a probe above would lend whole at one frame and not at all at the next. The way's four uints at
// splitSightAt hold the sights kept, each a float whose low 5 bits hold the frames it is kept
// over, up to SplitFreshFrames, and each frame's march moves it by a share of one over those
// frames, so it is the mean of the marches over the probe's fresh frames and moves by one part in
// SplitFreshFrames a frame past them, and such a switch comes in over about as many frames as a
// fresh probe takes to fill in. keepSplitLight empties them where the way's light starts again,
// and the first frame's march after is kept whole.
float splitKeptSight<H : IRayHits, W : IStoreUints>(H hits, W uints, SplitStore shape, uint entry, uint way, uint k, float3 place)
{
    float march = splitPlaceSight(hits, place, splitWay(1u, splitChildWay(0u, way, k)), splitIntervalEnd(shape, 0u),
        SeeingSlack * shape.spacing);
    uint at = splitSightAt(shape) + 4u * splitLightOf(shape, 0u, entry, way, false) + k;
    uint packed = uints.load(at);
    uint frames = min((packed & 31u) + 1u, SplitFreshFrames);
    float kept = lerp(asfloat(packed & ~31u), march, 1.0 / float(frames));
    uints.store(at, (asuint(kept) & ~31u) | frames);
    return kept;
}

// The light merged above the way of cascade of the probe of key, the mean of the four ways of the
// cascade above that its texel holds, at twice its place along each side of its half, at the eight
// probes of that cascade about it, along each axis the one its rays' next parts are added to
// (traceSeenRays), at half its cell rounded up, and the one past the cell's other side. Each is
// weighed by the trilinear weight of the probe's place among theirs, three quarters along each axis
// for the one at half the cell and a quarter for the one past, a probe's place the middle of the
// finest cells whose rays its chain holds, and each but the one at half the cell by the share the
// probe's own rays let through along the way toward it (splitShareToward), none where no ray of its
// reached that way. One in another layer of cells along a way that holds no ray of the probe's own,
// where the probe's rays reach the way straight along z away from that layer and none the way
// straight toward it, is read as one in the probe's own layer, its share along the way level with
// the probe and its gap marched with no rise along z. The points of a face facing along z send no
// ray into the half behind it, and where a probe's cell rounds up to a layer behind the face, those
// beside the one at half the cell would lend it none, and the light along the face would step from
// each probe above to the next. The points of a face facing along x or y reach the two ways
// straight along z alike, and beside such a face one straight along z from the probe, read level,
// would lie within the slack of the probe's own place and lend all of its light with no gap
// marched, and those along a way grazing the face would lend where a ray of the probe's fell in one
// half by chance. Each other lends each of the four ways only where the one at half the cell
// holds rays along it, by how near the share its own rays let through along that way over its
// interval lies to that one's, all of it where the two agree and none where one lets all through
// and the other none, and by the share toward it alone where the one at half the cell does not
// stand. A way merged to none is left out and the mean is taken over those kept, w holds the share
// let through to the sky, and w is -1 where none is kept or no such probe stands. The probe at half
// the cell rounded up holds the rays of the probes below at twice its cell and one less along each
// axis, so its rays start half a spacing of the cascade below toward minus x, y and z of the
// probe's own at an even cell and toward plus at an odd one, and weights read from the cells alone,
// all of it to that one at an even cell and alike to the two about an odd one, would lend each
// cascade the light from about half its own spacing toward minus x, y and z, which the cascades
// below add to, so a room whose opening lies that way reads high and one whose opening lies the
// other way low. A probe read through the one at half the cell alone would take the rays of a patch
// reaching a probe past it along each axis, and the probes of a surface by turns the light from
// past either side, a step of the eye moving a point between them stepping its light. The probes
// about it weighed by the share the probe's own rays let through toward them take the light from
// both sides where the surface is open and none from past a wall thinner than their spacing. The
// probe's own rays decide rather than those of the probe above, since a probe above past such a
// wall holds the rays of points on the wall's far side, which face away from the probe, so its way
// toward the probe holds no ray, and a probe above behind the face of the points whose rays the
// probe holds lies along ways none of their rays take. A probe above beside the one at half the
// cell holds the rays of other points, which pass an edge where the probe's own points' rays meet
// it, as those of a floor beneath a lintel pass under it where those of points higher up meet its
// face, so its light along such a way is the light past the edge, which the probe's points do not
// see. The one at half the cell holds no ray along a way the probe's points' rays did not reach
// past their interval, and lets through about as much as another does where the two see the same,
// so the others lend their light where the probe's own points' rays would take it, and a probe
// between two takes the light of both where they see the same. Each probe above but the one at half
// the cell is weighed too, where it lends light along each of the four ways, by how much of the gap
// the field's march passes from where the probe's interval ends along that way to where that one's
// starts along it (splitGapSight), the stretch its light would cross to reach the probe's rays,
// from the probe's place to that one's, a probe's place the middle of the finest cells whose rays
// its chain holds. The probe's way is wide, and where its middle passes the top of a wall thinner
// than its spacing one of the four ways within it meets the wall's back, so each of the four is
// marched along itself. A probe above whose place lies past a face from its cell, under a floor at
// the floor's cells, holds the rays of points on the face, which start on its open side, so its gap
// ends at its cell, and the march from its cell to its place, read once a probe above, tells the
// two apart. A gap toward its place, ending under the floor, reads the floor in one of an engine's
// field's cascades otherwise than in the next, and the probe above would go in and out of the merge
// as those cascades snap about the eye. A probe above over a wall thinner than its spacing holds
// the rays of the points on the wall's top, which start past the wall and see the light the floor
// behind it does not, and its rays and the probe's own both meet a surface within their interval,
// so the shares they let through agree and the share toward it lets it through, and the floor
// behind the wall took the light past the wall's top. The one at half the cell holds the next parts
// of the probe's own points' rays, which crossed that gap themselves, and a probe on a wall's plane
// would put either end of its gap inside the wall along the ways beside it, where a march meets the
// wall at once. A probe a step behind a wall thinner than its spacing puts its interval's end
// inside the wall as well, so its gap toward the probe above over the wall passes, and that probe's
// light past the wall's top comes in by the share of the probe's rays that pass. Each probe above
// but the one at half the cell is weighed too, where it lends light to a probe of the finest, by
// how much of the probe's own interval along each of the four ways the march from the probe's place
// passes, kept over the way's frames (splitKeptSight), so a probe whose march meets a wall within
// its interval takes no light lent from past it, and the one at half the cell still lends the next
// parts of the rays that passed. The finest's ways alone keep them, four uints a way, since the
// ways of the cascades above number about fifteen times the finest's. The mean is given over the
// four ways, and each of the four's own in along0 to along3, -1 in w where no probe above lends
// along it, which the merge into the finest keeps apart. The four are held apart rather than in an
// array, which a thread keeps in its own memory, where one macOS device reads it wrong.
float4 splitAboveLight<H : IRayHits, W : IStoreUints, L : IStoreLight>(H hits, W uints, L light, SplitFrame frame,
    SplitStore shape, uint key, uint entry, uint cascade, uint way, out float4 along0, out float4 along1,
    out float4 along2, out float4 along3)
{
    int3 cell = splitCellOf(frame, shape, key);
    int3 high = (cell + 1) >> 1;
    int3 beyond = high + 1 - 2 * (cell & 1);
    float spacing = splitSpacing(shape, cascade);
    // The share the probe at half the cell rounded up lets through along each of the four ways
    // over its own interval, -1 where no ray of its reached that way, which the others are read by.
    uint own = findSplitProbe(uints, shape, splitKey(cascade + 1u, high));
    float4 mine = float4(-1.0);
    for (uint k = 0u; own != SplitNone && k < 4u; k++)
        mine[k] = light.lightAt(splitLightOf(shape, cascade + 1u, own, splitChildWay(cascade, way, k), false)).w;
    float4 sum0 = float4(0.0), sum1 = float4(0.0), sum2 = float4(0.0), sum3 = float4(0.0);
    float4 weights = float4(0.0);
    // The probe's place, the middle of the finest cells whose rays its chain holds.
    float3 here = splitPlaceOf(frame, shape, cascade, cell) - 0.5 * (spacing - shape.spacing);
    // How much of its own interval along each of the four ways the march from the probe's place
    // passes, kept over the way's frames for a probe of the finest and all of it above, read once
    // at the first probe above that needs it, -1 before.
    float4 reaches = float4(-1.0);
    // Whether the probe is asked for in the frame or for the frame after, as askCascadeProbes reads
    // it, so each probe above lending it light along a way is asked for the frame after
    // (splitAskRead). The ask askCascadeProbes carries up reaches the probe at half the cell alone,
    // and as a pool pressed the others lending light to a probe a point reads would be let go and
    // taken again, its light moving with each. One that seeds alone have fed is not asked for here,
    // since the probes about it would keep it on the seeds' light long after the seeds have gone.
    bool asked = uints.load(splitPoolAt(shape) + SplitEntryUints * entry + 1u) - frame.frame <= 1u;
    for (uint corner = 0u; corner < 8u; corner++)
    {
        int3 offset = int3(int(corner & 1u), int((corner >> 1u) & 1u), int(corner >> 2u));
        int3 place = high + offset * (beyond - high);
        float3 lean = 0.75 - 0.5 * float3(offset);
        uint upper = findSplitProbe(uints, shape, splitKey(cascade + 1u, place));
        float3 from = splitPlaceOf(frame, shape, cascade, cell);
        float3 to = splitPlaceOf(frame, shape, cascade + 1u, place);
        float share = corner == 0u || upper == SplitNone ? 1.0
            : splitShareToward(light, shape, entry, cascade, from, to, SeeingSlack * spacing, -1.0, true);
        // One in another layer of cells along a way that holds no ray of the probe's own, where the
        // probe's rays reach the way straight along z away from that layer and none the way
        // straight toward it, as on a face facing along z, is read level with the probe.
        float3 along = float3(0.0, 0.0, sign(to.z - from.z));
        bool level = share < 0.0 && to.z != from.z
            && light.lightAt(splitLightOf(shape, cascade, entry, splitWayOf(cascade, along), false)).w < 0.0
            && light.lightAt(splitLightOf(shape, cascade, entry, splitWayOf(cascade, -along), false)).w >= 0.0;
        if (level)
            share = splitShareToward(light, shape, entry, cascade, from, float3(to.xy, from.z), SeeingSlack * spacing, 0.0, true);
        float weight = upper == SplitNone ? 0.0 : lean.x * lean.y * lean.z * max(share, 0.0);
        bool trusted = corner == 0u || own == SplitNone;
        float weight0, weight1, weight2, weight3;
        float4 lent0 = splitLentAlong(light, shape, cascade + 1u, upper, splitChildWay(cascade, way, 0u), weight, trusted, mine.x, weight0);
        float4 lent1 = splitLentAlong(light, shape, cascade + 1u, upper, splitChildWay(cascade, way, 1u), weight, trusted, mine.y, weight1);
        float4 lent2 = splitLentAlong(light, shape, cascade + 1u, upper, splitChildWay(cascade, way, 2u), weight, trusted, mine.z, weight2);
        float4 lent3 = splitLentAlong(light, shape, cascade + 1u, upper, splitChildWay(cascade, way, 3u), weight, trusted, mine.w, weight3);
        float4 lentWeights = float4(weight0, weight1, weight2, weight3);
        // The marches run last, where the probe above lends light, since they cost more than the
        // reads before them, and each gap's only where the probe lends along its way and the
        // probe's own interval along it passes.
        float4 sights = float4(1.0);
        if (corner != 0u && any(lentWeights > 0.0))
        {
            if (reaches.x < 0.0)
                reaches = cascade == 0u ? float4(splitKeptSight(hits, uints, shape, entry, way, 0u, here),
                    splitKeptSight(hits, uints, shape, entry, way, 1u, here), splitKeptSight(hits, uints, shape, entry, way, 2u, here),
                    splitKeptSight(hits, uints, shape, entry, way, 3u, here)) : float4(1.0);
            // The probe above's place, or its cell's where the march from its cell to its place
            // meets a face.
            float3 cellAbove = splitPlaceOf(frame, shape, cascade + 1u, place);
            float3 above = cellAbove - 0.5 * (2.0 * spacing - shape.spacing);
            float apart = length(above - cellAbove);
            ProbeRay inward = hits.alongUnlit(cellAbove, (above - cellAbove) / apart, 0.0, apart);
            above = inward.ended == RayPast || inward.ended == RayLeft ? above : cellAbove;
            for (uint k = 0u; k < 4u; k++)
            {
                float3 end = here + splitWay(cascade + 1u, splitChildWay(cascade, way, k)) * splitIntervalEnd(shape, cascade);
                float3 gap = level ? float3(above.xy - here.xy, 0.0) : above - here;
                sights[k] = reaches[k] > 0.0 && lentWeights[k] > 0.0
                    ? reaches[k] * splitGapSight(hits, end, end + gap, SeeingSlack * spacing) : 0.0;
            }
        }
        sum0 += lent0 * sights.x;
        sum1 += lent1 * sights.y;
        sum2 += lent2 * sights.z;
        sum3 += lent3 * sights.w;
        weights += lentWeights * sights;
        if (asked && any(lentWeights * sights > 0.0) && !splitSeedFed(uints, frame, splitPoolAt(shape) + SplitEntryUints * upper))
            splitAskRead(uints, frame, shape, upper);
    }
    float4 none = float4(0.0, 0.0, 0.0, -1.0);
    along0 = weights.x > 0.0 ? sum0 / weights.x : none;
    along1 = weights.y > 0.0 ? sum1 / weights.y : none;
    along2 = weights.z > 0.0 ? sum2 / weights.z : none;
    along3 = weights.w > 0.0 ? sum3 / weights.w : none;
    float all = weights.x + weights.y + weights.z + weights.w;
    return all > 0.0 ? (sum0 + sum1 + sum2 + sum3) / all : none;
}

// The light the probe above at upper, one of cascade, lends along toward, its merged light there by
// weight and by how far the share it lets through along toward agrees with mine, the share the
// probe at half the cell lets through along it, none where it holds no merged light or the two do
// not agree, and its weight in lentWeight. A trusted probe, the one at half the cell or any where
// that one is absent, lends by weight alone.
float4 splitLentAlong<L : IStoreLight>(L light, SplitStore shape, uint cascade, uint upper, uint toward, float weight,
    bool trusted, float mine, out float lentWeight)
{
    lentWeight = 0.0;
    if (weight <= 0.0)
        return float4(0.0);
    float4 merged = light.lightAt(splitLightOf(shape, cascade, upper, toward, true));
    float agree = trusted ? 1.0 : mine < 0.0 ? 0.0
        : saturate(1.0 - abs(light.lightAt(splitLightOf(shape, cascade, upper, toward, false)).w - mine));
    if (merged.w < 0.0 || agree <= 0.0)
        return float4(0.0);
    lentWeight = weight * agree;
    return merged * weight * agree;
}

// The kth of the four ways of cascade + 1 within way of cascade, a way's square of texels halved
// along each side at the cascade above (splitWay).
uint splitChildWay(uint cascade, uint way, uint k)
{
    uint side = 4u << cascade;
    uint above = 2u * side;
    return (way / (side * side)) * above * above + 2u * ((way / side) % side) * above + 2u * (way % side) + (k & 1u) + (k >> 1u) * above;
}

// A way's merged light from its own, the share of it that left the world and the sky's light along
// the way, and the light merged above along it, none where no ray reached the way and otherwise its
// own, the sky's by the share that left, and by the share let through past its interval the light
// above where any is merged there, with the share let through to the sky in w.
float4 splitMergedOf(float4 own, float left, float3 sky, float4 above)
{
    if (own.w < 0.0)
        return float4(0.0, 0.0, 0.0, -1.0);
    float4 merged = float4(own.xyz + left * sky, left);
    return above.w < 0.0 ? merged : merged + own.w * above;
}

// Merges each way of cascade's probes into their merged light, a thread a way, once for each
// cascade from the coarsest down after keepSplitLight. A way's merged light is its own light, the
// sky's along the way by the share of its rays that left the world, which its sums keep beside its
// light (splitSums), and, by the share its own light lets through past its interval, the light
// merged above it (splitAboveLight), the sky's along the way above the coarsest, with the share let
// through to the sky in w, so the sky enters a way's light where its rays left the world and
// nowhere else, by the light the sky sends at the frame, and w is the share of its rays that reach
// the sky past every cascade, the sky's share a host reads. A way no ray reached merges to none,
// its w -1, which the ways below and the gather leave out, so a way no ray tells of is not read as
// letting the sky through, and a way letting some through past its interval with none merged above
// it takes none from above, so a room whose probes above hold no ray along a way yet, as after a
// change lets their history go, takes no sky there. Each probe above is read through the field's
// march across the gap between the two intervals along the way (hits), so a binding passes the
// merge the hits its other passes take, and only where the way's own light holds rays, since a way
// no ray reached merges to none whatever lies above. A way of the finest keeps its merged light
// along each of the four ways of cascade 1 within it (splitMergedWays), each its own light, the
// sky's along that way of cascade 1 by the share that left, and, by the share it lets through, the
// light merged above along that way, the mean over the four where no probe above lends along it,
// and the sky's along it where the finest is the coarsest, so a thread of the finest keeps four,
// and past the finest's merged ways their mean (splitFinestMeanAt), which a ray's hit reads, and an
// engine dispatches each cascade over its own ways alike.
public void mergeSplitCascade<H : IRayHits, W : IStoreUints, S : IStoreSums, L : IStoreLight, K : ISky>(H hits, W uints, S sums,
    L light, K sky, SplitFrame frame, SplitStore shape, uint cascade, uint index)
{
    uint side = splitSquareSide(shape.slots);
    uint ways = splitWays(cascade);
    if (cascade >= shape.cascades || index >= splitPoolProbesOf(shape.slots, side, cascade) * ways)
        return;
    uint entry = splitPoolFirstOf(shape.slots, side, cascade) + index / ways;
    uint way = index % ways;
    uint at = splitPoolAt(shape) + SplitEntryUints * entry;
    uint key = uints.load(at);
    if (key == 0u)
        return;
    shape = splitLaidOut(shape);
    uint ownAt = splitLightOf(shape, cascade, entry, way, false);
    float4 own = light.lightAt(ownAt);
    if (!splitWayMerges(uints, frame, shape, key, cascade, way, ownAt, own.w > 0.0))
        return;
    float left = own.w < 0.0 ? 0.0 : asfloat(sums.loadRays(SplitSumUints * ownAt + 3u));
    float4 none = float4(0.0, 0.0, 0.0, -1.0);
    float4 along0 = none, along1 = none, along2 = none, along3 = none;
    float4 above = none;
    if (cascade + 1u >= shape.cascades)
        above = float4(sky.skyAlong(splitWay(cascade, way)), 1.0);
    else if (own.w >= 0.0)
        above = splitAboveLight(hits, uints, light, frame, shape, key, entry, cascade, way, along0, along1, along2, along3);
    if (uints.load(splitMarkAt(shape)) == frame.frame + 1u)
        markSplitMoved(uints, sums, frame, shape, key, entry, cascade, way, own.w > 0.0);
    if (cascade > 0u)
    {
        float3 skyLight = left > 0.0 ? sky.skyAlong(splitWay(cascade, way)) : float3(0.0);
        light.keepLight(splitLightOf(shape, cascade, entry, way, true), splitMergedOf(own, left, skyLight, above));
        return;
    }
    float4 kept0 = keepSplitFinestMerged(light, sky, shape, entry, splitChildWay(0u, way, 0u), own, left, along0, above);
    float4 kept1 = keepSplitFinestMerged(light, sky, shape, entry, splitChildWay(0u, way, 1u), own, left, along1, above);
    float4 kept2 = keepSplitFinestMerged(light, sky, shape, entry, splitChildWay(0u, way, 2u), own, left, along2, above);
    float4 kept3 = keepSplitFinestMerged(light, sky, shape, entry, splitChildWay(0u, way, 3u), own, left, along3, above);
    light.keepLight(splitFinestMeanAt(shape, entry, way), (kept0 + kept1 + kept2 + kept3) * 0.25);
}

// Whether the way of the probe of cascade at the cell of key merges at the frame, where its own
// light was kept anew (splitStirredAt) or where it lets light through and one of the ways above
// that lend it light merged, which it sets its own bit for, as the ways below read it.
bool splitWayMerges<W : IStoreUints>(W uints, SplitFrame frame, SplitStore shape, uint key, uint cascade, uint way, uint ownAt,
    bool through)
{
    uint stirred = splitStirredAt(shape);
    if ((uints.load(stirred + ownAt / 32u) & (1u << (ownAt % 32u))) != 0u)
        return true;
    if (!through || cascade + 1u >= shape.cascades)
        return false;
    int3 cell = splitCellOf(frame, shape, key);
    int3 high = (cell + 1) >> 1;
    int3 beyond = high + 1 - 2 * (cell & 1);
    for (uint corner = 0u; corner < 8u; corner++)
    {
        int3 offset = int3(int(corner & 1u), int((corner >> 1u) & 1u), int(corner >> 2u));
        uint upper = findSplitProbe(uints, shape, splitKey(cascade + 1u, high + offset * (beyond - high)));
        for (uint k = 0u; upper != SplitNone && k < 4u; k++)
        {
            uint at = splitLightOf(shape, cascade + 1u, upper, splitChildWay(cascade, way, k), false);
            if ((uints.load(stirred + at / 32u) & (1u << (at % 32u))) != 0u)
            {
                setSplitBit(uints, stirred + ownAt / 32u, 1u << (ownAt % 32u));
                return true;
            }
        }
    }
    return false;
}

// Marks the way of the probe at entry of cascade whose merged light holds light a change let go in
// the turn (splitMarkAt), its own where the way was let go (SplitLetGoBit), or where it lets light
// through, one of the four ways within it of the probe above its rays go on to, which the merge
// from the coarsest cascade down has marked before it.
void markSplitMoved<W : IStoreUints, S : IStoreSums>(W uints, S sums, SplitFrame frame, SplitStore shape, uint key,
    uint entry, uint cascade, uint way, bool through)
{
    uint marks = splitMarkAt(shape);
    uint ownAt = splitLightOf(shape, cascade, entry, way, false);
    bool holds = (sums.loadRays(SplitSumUints * ownAt + 1u) & SplitLetGoBit) != 0u;
    if (!holds && through && cascade + 1u < shape.cascades)
    {
        uint upper = findSplitProbe(uints, shape, splitKey(cascade + 1u, (splitCellOf(frame, shape, key) + 1) >> 1));
        for (uint k = 0u; upper != SplitNone && k < 4u; k++)
        {
            uint at = splitLightOf(shape, cascade + 1u, upper, splitChildWay(cascade, way, k), false);
            holds = holds || (uints.load(marks + 3u + at / 32u) & (1u << (at % 32u))) != 0u;
        }
    }
    if (!holds)
        return;
    setSplitBit(uints, marks + 3u + ownAt / 32u, 1u << (ownAt % 32u));
    uints.store(marks + 1u, frame.frame + 1u);
}

// Keeps a finest way's merged light along child, a way of cascade 1 within it, from its own light,
// the sky's along child by the share that left, and the light above along child, the mean over the
// four ways, above, where no probe above lends along child, and the sky's along child where the
// finest is the coarsest, and gives the light kept. A way merged to none keeps a w of -1 along each
// of its four, so their mean keeps a w of -1 as well.
float4 keepSplitFinestMerged<L : IStoreLight, K : ISky>(L light, K sky, SplitStore shape, uint entry, uint child,
    float4 own, float left, float4 along, float4 above)
{
    float3 skyLight = left > 0.0 || shape.cascades <= 1u ? sky.skyAlong(splitWay(1u, child)) : float3(0.0);
    float4 up = shape.cascades <= 1u ? float4(skyLight, 1.0) : along.w >= 0.0 ? along : above;
    float4 kept = splitMergedOf(own, left, skyLight, up);
    light.keepLight(splitLightOf(shape, 0u, entry, child, true), kept);
    return kept;
}
