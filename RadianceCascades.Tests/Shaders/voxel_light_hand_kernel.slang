// The light kept in the voxel store's cells over buffers bound as an engine binds them, those whose
// uints several threads change as atomics, with the memory the pixels of a group share, so a
// compile of this kernel holds that each pass takes them on every target the tests compile to. The
// CPU's compile takes no atomics, so voxel_light_cpu.slang runs the passes over plain uints.
import rc_voxel_light;
import rc_voxel_walk;
import rc_probes;

StructuredBuffer<uint> tops;
StructuredBuffer<uint> blocks;
StructuredBuffer<uint> bricks;
StructuredBuffer<uint> records;
RWStructuredBuffer<Atomic<uint>> cells;
RWStructuredBuffer<Atomic<uint>> links;
RWStructuredBuffer<Atomic<uint>> light;
RWStructuredBuffer<Atomic<uint>> table;
RWStructuredBuffer<Atomic<uint>> lists;
StructuredBuffer<float> depth;
StructuredBuffer<uint> ways;
RWStructuredBuffer<float4> image;
groupshared Atomic<uint> groupClaims[VoxelLookClaims];
groupshared uint groupNotes[VoxelLookNotes];

struct Sent
{
    uint pass;
    uint levels;
    uint side;
    float cell;
    float4 sky;
    float4 lamps[2u * VoxelLamps];
    VoxelLightShape shape;
    VoxelLightFrame frame;
    VoxelLightTurn turn;
    float4 boxes[2u * VoxelLightBoxes + 2u];
    VoxelCopyShape copies;
    uint copiesAt;
};
ConstantBuffer<Sent> sent;

// The copies of what moves lie behind the store's entries, so they take no binding.
struct Behind : IVoxelReads
{
    uint load(uint index) { return tops[sent.copiesAt + index]; }
};

struct Write : IVoxelWrites
{
    RWStructuredBuffer<uint> uints;

    uint load(uint index) { return uints[index]; }
    void store(uint index, uint value) { uints[index] = value; }
};
struct Shared : IVoxelClaims
{
    RWStructuredBuffer<Atomic<uint>> uints;

    uint load(uint index) { return uints[index].load(); }
    void store(uint index, uint value) { uints[index].store(value); }
    uint add(uint index, uint value) { return uints[index].add(value); }
    void join(uint index, uint value) { uints[index].or(value); }
    void most(uint index, uint value) { uints[index].max(value); }
    void least(uint index, uint value) { uints[index].min(value); }
    uint put(uint index, uint value) { return uints[index].exchange(value); }
    uint swap(uint index, uint expected, uint desired) { return uints[index].compareExchange(expected, desired); }
};
struct Looks : IVoxelClaims
{
    uint load(uint index) { return groupClaims[index].load(); }
    void store(uint index, uint value) { groupClaims[index].store(value); }
    uint add(uint index, uint value) { return groupClaims[index].add(value); }
    void join(uint index, uint value) { groupClaims[index].or(value); }
    void most(uint index, uint value) { groupClaims[index].max(value); }
    void least(uint index, uint value) { groupClaims[index].min(value); }
    uint put(uint index, uint value) { return groupClaims[index].exchange(value); }
    uint swap(uint index, uint expected, uint desired) { return groupClaims[index].compareExchange(expected, desired); }
};
struct Notes : IVoxelWrites
{
    uint load(uint index) { return groupNotes[index]; }
    void store(uint index, uint value) { groupNotes[index] = value; }
};
Write writes(RWStructuredBuffer<uint> uints)
{
    Write all;
    all.uints = uints;
    return all;
}
Shared shares(RWStructuredBuffer<Atomic<uint>> uints)
{
    Shared all;
    all.uints = uints;
    return all;
}

struct Store : IVoxelStore
{
    uint levels() { return sent.levels; }
    int side() { return int(sent.side); }

    VoxelLevel levelAt(uint level)
    {
        VoxelLevel l;
        l.cell = sent.cell * float(1u << level);
        l.corner = float3(-0.5 * float(sent.side) * l.cell);
        l.top = level * 512u;
        return l;
    }

    uint topAt(uint index) { return tops[index]; }
    uint blockAt(uint index) { return blocks[index]; }
    uint brickAt(uint index) { return bricks[index]; }
    uint recordAt(uint index) { return records[index]; }
};
struct Lamps : IVoxelLamps
{
    VoxelLamp lampAt(uint index)
    {
        return voxelLampOf(sent.lamps[2u * index], sent.lamps[2u * index + 1u]);
    }
};
struct Boxes : IVoxelLightBoxes
{
    VoxelLightBox boxAt(uint index)
    {
        VoxelLightBox box;
        box.low = sent.boxes[2u * index].xyz;
        box.high = sent.boxes[2u * index + 1u].xyz;
        box.margin = sent.boxes[2u * index].w;
        box.copy = asuint(sent.boxes[2u * index + 1u].w);
        return box;
    }

    // The box about all of them stands behind the boxes.
    VoxelLightBox about()
    {
        VoxelLightBox box = boxAt(VoxelLightBoxes);
        box.copy = 0u;
        return box;
    }
};
struct Sky : ISky
{
    float3 skyAlong(float3 way) { return sent.sky.xyz; }
};
struct Picture : IVoxelPicture
{
    float depthAt(uint2 pixel) { return depth[pixel.x + sent.frame.size.x * pixel.y]; }
    uint waysAt(uint2 pixel) { return ways[pixel.x + sent.frame.size.x * pixel.y]; }
    uint copyAt(uint2 pixel) { return ways[pixel.x + sent.frame.size.x * (sent.frame.size.y + pixel.y)]; }
};

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID, uint3 group : SV_GroupID, uint3 local : SV_GroupThreadID)
{
    uint i = id.x;
    VoxelLightShape shape = sent.shape;
    VoxelLightFrame frame = sent.frame;
    Store store;
    Behind copies;
    VoxelMoving<Store, Behind> places = { store, sent.copies, copies };
    VoxelCopyRays<Store, Behind> rays = { store, sent.copies, copies };
    switch (sent.pass)
    {
    case 0:
        if (i == 0u)
            turnVoxelLight(shape, frame, sent.turn, places, Boxes(), shares(lists));
        break;
    case 1: claimVoxelLights(shape, places, rays, shares(cells), shares(table), shares(lists), i); break;
    case 2: makeVoxelLights(shape, frame, places, rays, shares(cells), shares(light), shares(table), shares(lists), i); break;
    case 3: tieVoxelLights(shape, frame, places, shares(cells), shares(links), shares(table), shares(lists), i); break;
    case 4: renewVoxelLights(shape, frame, sent.turn, places, Lamps(), Boxes(), shares(cells), shares(links), shares(light), shares(lists), i); break;
    case 5: wantVoxelLinks(shape, frame, shares(cells), shares(links), shares(lists), i); break;
    case 6:
        if (i == 0u)
            cutVoxelLinks(shape, shares(lists));
        break;
    case 7: sendVoxelLinks(shape, frame, shares(cells), shares(links), shares(lists), i); break;
    case 8: chooseVoxelLamps(shape, frame, places, Lamps(), shares(cells), shares(links), shares(light), shares(lists), i); break;
    case 9: castVoxelLinks(shape, frame, places, rays, Lamps(), shares(cells), shares(links), shares(light), shares(lists), i); break;
    case 10: takeVoxelAsks(shape, frame, places, Lamps(), shares(cells), shares(links), shares(light), shares(lists), i); break;
    case 11: shadeVoxelEnds(shape, frame, places, rays, Lamps(), shares(cells), shares(links), shares(light), shares(lists), i); break;
    case 12: listVoxelEnds(shape, frame, shares(cells), shares(light), shares(lists), i); break;
    case 13: lightVoxelEnds(shape, frame, places, Lamps(), Sky(), shares(cells), shares(links), shares(light), shares(lists), false, i); break;
    case 14: lightVoxelEnds(shape, frame, places, Lamps(), Sky(), shares(cells), shares(links), shares(light), shares(lists), true, i); break;
    case 15: listVoxelViews(shape, frame, shares(cells), shares(lists), i); break;
    case 16: gatherVoxelViews(shape, frame, places, Sky(), shares(cells), shares(links), shares(light), shares(lists), i); break;
    case 17: pickVoxelViews(shape, frame, shares(cells), shares(light), shares(lists), i); break;
    case 18: mixVoxelViews(shape, frame, places, rays, shares(cells), shares(light), shares(table), shares(lists), false, i); break;
    case 19: mixVoxelViews(shape, frame, places, rays, shares(cells), shares(light), shares(table), shares(lists), true, i); break;
    case 21: sweepVoxelLights(shape, frame, places, shares(cells), shares(links), shares(table), shares(lists), i); break;
    }
    // The pixels' pass by itself, since a barrier stands where every thread of a group comes by.
    if (sent.pass == 20u)
    {
        uint2 at = 8u * group.xy + uint2(local.x & 7u, local.x >> 3);
        clearVoxelLooks(Looks(), Notes(), local.x);
        GroupMemoryBarrierWithGroupSync();
        noteVoxelPixel(frame, places, Picture(), Looks(), Notes(), local.x, at);
        GroupMemoryBarrierWithGroupSync();
        loadVoxelLooks(shape, frame, places, Lamps(), shares(cells), shares(light), shares(table), shares(lists), Looks(), Notes(), local.x);
        GroupMemoryBarrierWithGroupSync();
        VoxelPixelLight pixel = lightVoxelPixel(shape, frame, places, Lamps(), shares(cells), shares(light), shares(table), shares(lists), Notes(), local.x);
        uint to = at.x + frame.size.x * at.y, all = frame.size.x * frame.size.y;
        if (at.x >= frame.size.x || at.y >= frame.size.y)
            return;
        image[to] = float4(pixel.light, pixel.sky);
        image[all + to] = float4(pixel.lamps, 0.0);
        image[2u * all + to] = float4(float2(pixel.brightest), pixel.parts);
    }
}
