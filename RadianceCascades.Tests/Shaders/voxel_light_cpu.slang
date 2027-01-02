// The light kept in the voxel store's cells on the CPU, one pass a run over buffers of plain uints,
// whose threads run one at a time in an order the setup gives, rising, falling or strewn, and the
// picture it lights, a ray a pixel through the store in a renderer's stead.
import rc_voxel_light;
import rc_voxel_walk;
import rc_probes;

// The pass, its threads, the order, a stride that shares no factor with the threads, the levels,
// the cells a side of each, then the pool's five sizes, the picture's two, the frame's number,
// whether a light changed, whether the sun shines, the asks and the frames of a jump, whether the
// face comes from the depth, the draw, whether a normal map bends the ways, a turn's part, its
// boxes, its lights, whether it opens and the lights that came back, the sizes of the copies'
// buffer, whether the pixels take the lamps' own light, and the count of the rays a pass walked.
RWStructuredBuffer<uint> setup;
// The eye with a pixel's width, the picture's corner and its two steps, the way to the sun with its
// light, the sky's light, the widths of the two kinds of cell, the band, the part kept and the
// noises, then the lamps, a place, a light and whether it stands, 7 floats each, and the turn's
// boxes and the one about them, two corners and the margin, 7 floats each.
RWStructuredBuffer<float> sent;
RWStructuredBuffer<uint> tops;
RWStructuredBuffer<uint> blocks;
RWStructuredBuffer<uint> bricks;
RWStructuredBuffer<uint> records;
// A level's corner and the width of its cells, 4 floats, the levels' entries one after another.
RWStructuredBuffer<float> levels;
RWStructuredBuffer<uint> cells;
RWStructuredBuffer<uint> links;
RWStructuredBuffer<uint> light;
RWStructuredBuffer<uint> table;
RWStructuredBuffer<uint> lists;
RWStructuredBuffer<float> depth;
RWStructuredBuffer<uint> ways;
// A pixel's light in a code, the sky's share in 8 bits, the lamps' own light in a code, and the two
// brightest of them in 9 bits each with 7 for the part of each, one after the other for all pixels.
RWStructuredBuffer<uint> image;
// The memory of every group of 8 by 8 pixels, the claims and then the notes.
RWStructuredBuffer<uint> looks;
// What moves, and one more than the copy each pixel sees.
RWStructuredBuffer<uint> copies;
RWStructuredBuffer<uint> numbers;

struct Uints : IVoxelClaims
{
    RWStructuredBuffer<uint> uints;
    uint first;

    uint load(uint index) { return uints[first + index]; }
    void store(uint index, uint value) { uints[first + index] = value; }
    uint add(uint index, uint value) { return put(index, uints[first + index] + value); }
    void join(uint index, uint value) { uints[first + index] |= value; }
    void most(uint index, uint value) { uints[first + index] = max(uints[first + index], value); }
    void least(uint index, uint value) { uints[first + index] = min(uints[first + index], value); }
    uint put(uint index, uint value)
    {
        uint was = uints[first + index];
        uints[first + index] = value;
        return was;
    }
    uint swap(uint index, uint expected, uint desired)
    {
        uint was = uints[first + index];
        if (was == expected)
            uints[first + index] = desired;
        return was;
    }
};
Uints over(RWStructuredBuffer<uint> uints, uint first = 0u)
{
    Uints all;
    all.uints = uints;
    all.first = first;
    return all;
}

struct Store : IVoxelStore
{
    uint levels() { return setup[4]; }
    int side() { return int(setup[5]); }

    VoxelLevel levelAt(uint level)
    {
        int regions = side() / VoxelRegionCells;
        VoxelLevel l;
        l.corner = float3(::levels[4u * level], ::levels[4u * level + 1u], ::levels[4u * level + 2u]);
        l.cell = ::levels[4u * level + 3u];
        l.top = level * uint(regions * regions * regions);
        return l;
    }

    uint topAt(uint index) { return tops[index]; }
    uint blockAt(uint index) { return blocks[index]; }
    uint brickAt(uint index) { return bricks[index]; }
    uint recordAt(uint index) { return records[index]; }
};

float3 sentAt(uint at) { return float3(sent[at], sent[at + 1u], sent[at + 2u]); }

struct Lamps : IVoxelLamps
{
    VoxelLamp lampAt(uint index)
    {
        uint at = 90u + 8u * index;
        return voxelLampOf(float4(sentAt(at), sent[at + 3u]), float4(sentAt(at + 4u), sent[at + 7u]));
    }
};

// The rays of the passes, counted as they go.
struct Counted : IVoxelRays
{
    VoxelCopyRays<Store, Uints> rays;

    VoxelMet met(float3 from, float3 way, float to, float3 face, uint seed)
    {
        setup[42] += 1u;
        return rays.met(from, way, to, face, seed);
    }
};

struct Boxes : IVoxelLightBoxes
{
    VoxelLightBox boxAt(uint index)
    {
        VoxelLightBox box;
        box.low = sentAt(27u + 7u * index);
        box.high = sentAt(30u + 7u * index);
        box.margin = sent[33u + 7u * index];
        box.copy = setup[31u + index];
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
    float3 skyAlong(float3 way) { return sentAt(19u); }
};

struct Picture : IVoxelPicture
{
    float depthAt(uint2 pixel) { return depth[pixel.x + setup[11] * pixel.y]; }
    uint waysAt(uint2 pixel) { return ways[pixel.x + setup[11] * pixel.y]; }
    uint copyAt(uint2 pixel) { return numbers[pixel.x + setup[11] * pixel.y]; }
};

VoxelCopyShape copiesSent()
{
    VoxelCopyShape shape;
    shape.copies = setup[26];
    shape.things = setup[27];
    shape.entries = setup[28];
    return shape;
}
VoxelMoving<Store, Uints> placesSent()
{
    Store store;
    VoxelMoving<Store, Uints> places = { store, copiesSent(), over(copies) };
    return places;
}

VoxelLightShape shapeSent()
{
    VoxelLightShape shape;
    shape.view = setup[6];
    shape.ends = setup[7];
    shape.slots = setup[8];
    shape.rays = setup[9];
    shape.asks = setup[10];
    return shape;
}
VoxelLightFrame frameSent()
{
    VoxelLightFrame frame;
    frame.eye = sentAt(0u);
    frame.pixel = sent[3];
    frame.corner = sentAt(4u);
    frame.right = sentAt(7u);
    frame.down = sentAt(10u);
    frame.size = uint2(setup[11], setup[12]);
    frame.number = setup[13];
    frame.changed = setup[14] != 0u;
    frame.sun = setup[15] != 0u;
    frame.sunWay = sentAt(13u);
    frame.sunLight = sentAt(16u);
    frame.cellPixels = sent[22];
    frame.endPixels = sent[23];
    frame.band = sent[24];
    frame.kept = sent[25];
    frame.noises = sent[26];
    frame.jumpAsks = setup[16];
    frame.jumpFrames = setup[17];
    frame.movingRays = setup[30];
    frame.lamps = setup[39];
    frame.pixelLamps = setup[41] != 0u;
    frame.slope = setup[18] != 0u;
    frame.draw = setup[19];
    return frame;
}

VoxelLightTurn turnSent()
{
    VoxelLightTurn turn;
    turn.part = setup[21];
    turn.boxes = setup[22];
    turn.sun = setup[23] != 0u;
    turn.opens = setup[24] != 0u;
    turn.moves = setup[29] != 0u;
    turn.sunBack = setup[25] != 0u;
    turn.lamps = setup[40] != 0u;
    return turn;
}

// The way a normal map of waves bends a face to at a place.
float3 bent(float3 p, float3 n)
{
    float3 u = normalize(cross(n, abs(n.x) > 0.5 ? float3(0.0, 1.0, 0.0) : float3(1.0, 0.0, 0.0)));
    return normalize(n + u * (0.5 * sin(p.x * 9.0 + p.y * 5.0)) + cross(n, u) * (0.5 * sin(p.z * 8.0 - p.y * 7.0)));
}

// What the pixels of a group see, by a ray each.
void see(VoxelLightFrame frame, uint2 at)
{
    if (at.x >= frame.size.x || at.y >= frame.size.y)
        return;
    float3 way = frame.corner + frame.right * (float(at.x) + 0.5) + frame.down * (float(at.y) + 0.5);
    float long = length(way);
    uint to = at.x + frame.size.x * at.y;
    VoxelMet met = walkVoxelsAndCopies(Store(), copiesSent(), over(copies), frame.eye, way / long, 4000.0, float3(0.0), false, to);
    numbers[to] = met.copy;
    depth[to] = met.kind == VoxelMissed ? 0.0 : distance(met.place, frame.eye) / long;
    ways[to] = voxelWayBits(met.face) | voxelWayBits(setup[20] != 0u ? bent(met.place, met.face) : met.face) << 16;
}

// A group's pixels read the light in the four steps a device's threads take together, each step by
// all 64 before the next. The threads note their pixels in the run's order, since those that come
// last may find the group's table full.
void readPixels(VoxelLightShape shape, VoxelLightFrame frame, uint2 group)
{
    uint first = (VoxelLookClaims + VoxelLookNotes) * (group.x + (frame.size.x + 7u) / 8u * group.y);
    Uints claims = over(looks, first), notes = over(looks, first + VoxelLookClaims);
    for (uint i = 0u; i < 64u; i++)
        clearVoxelLooks(claims, notes, i);
    for (uint i = 0u; i < 64u; i++)
    {
        uint o = setup[2] == 0u ? i : setup[2] == 1u ? 63u - i : (37u * i + 11u) & 63u;
        noteVoxelPixel(frame, placesSent(), Picture(), claims, notes, o, 8u * group + uint2(o & 7u, o >> 3));
    }
    for (uint i = 0u; i < 64u; i++)
        loadVoxelLooks(shape, frame, placesSent(), Lamps(), over(cells), over(light), over(table), over(lists), claims, notes, i);
    for (uint i = 0u; i < 64u; i++)
    {
        uint2 at = 8u * group + uint2(i & 7u, i >> 3);
        if (at.x >= frame.size.x || at.y >= frame.size.y)
            continue;
        VoxelPixelLight pixel = lightVoxelPixel(shape, frame, placesSent(), Lamps(), over(cells), over(light), over(table), over(lists), notes, i);
        uint to = at.x + frame.size.x * at.y, all = frame.size.x * frame.size.y;
        uint2 parts = uint2(pixel.parts * 127.0 + 0.5);
        image[to] = voxelLightCode(pixel.light);
        image[all + to] = uint(pixel.sky * 255.0 + 0.5) | (pixel.found ? 256u : 0u);
        image[2u * all + to] = voxelLightCode(pixel.lamps);
        image[3u * all + to] = pixel.brightest.x | parts.x << 9 | pixel.brightest.y << 16 | parts.y << 25;
    }
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID, uint3 group : SV_GroupID, uint3 local : SV_GroupThreadID)
{
    uint pass = setup[0], threads = setup[1], i = id.x;
    bool pixels = pass == 20u || pass == 22u;
    if (i >= threads && !pixels)
        return;
    i = setup[2] == 0u || pixels ? i : setup[2] == 1u ? threads - 1u - i : uint(i * setup[3]) % threads;
    VoxelLightShape shape = shapeSent();
    VoxelLightFrame frame = frameSent();
    Store store;
    VoxelMoving<Store, Uints> places = placesSent();
    Counted rays = { { store, copiesSent(), over(copies) } };
    switch (pass)
    {
    case 0: turnVoxelLight(shape, frame, turnSent(), places, Boxes(), over(lists)); break;
    case 1: claimVoxelLights(shape, places, rays, over(cells), over(table), over(lists), i); break;
    case 2: makeVoxelLights(shape, frame, places, rays, over(cells), over(light), over(table), over(lists), i); break;
    case 3: tieVoxelLights(shape, frame, places, over(cells), over(links), over(table), over(lists), i); break;
    case 4: renewVoxelLights(shape, frame, turnSent(), places, Lamps(), Boxes(), over(cells), over(links), over(light), over(lists), i); break;
    case 5: wantVoxelLinks(shape, frame, over(cells), over(links), over(lists), i); break;
    case 6: cutVoxelLinks(shape, over(lists)); break;
    case 7: sendVoxelLinks(shape, frame, over(cells), over(links), over(lists), i); break;
    case 8: chooseVoxelLamps(shape, frame, places, Lamps(), over(cells), over(links), over(light), over(lists), i); break;
    case 9: castVoxelLinks(shape, frame, places, rays, Lamps(), over(cells), over(links), over(light), over(lists), i); break;
    case 10: takeVoxelAsks(shape, frame, places, Lamps(), over(cells), over(links), over(light), over(lists), i); break;
    case 11: shadeVoxelEnds(shape, frame, places, rays, Lamps(), over(cells), over(links), over(light), over(lists), i); break;
    case 12: listVoxelEnds(shape, frame, over(cells), over(light), over(lists), i); break;
    case 13: lightVoxelEnds(shape, frame, places, Lamps(), Sky(), over(cells), over(links), over(light), over(lists), false, i); break;
    case 14: lightVoxelEnds(shape, frame, places, Lamps(), Sky(), over(cells), over(links), over(light), over(lists), true, i); break;
    case 15: listVoxelViews(shape, frame, over(cells), over(lists), i); break;
    case 16: gatherVoxelViews(shape, frame, places, Sky(), over(cells), over(links), over(light), over(lists), i); break;
    case 17: pickVoxelViews(shape, frame, over(cells), over(light), over(lists), i); break;
    case 18: mixVoxelViews(shape, frame, places, rays, over(cells), over(light), over(table), over(lists), false, i); break;
    case 19: mixVoxelViews(shape, frame, places, rays, over(cells), over(light), over(table), over(lists), true, i); break;
    case 21: sweepVoxelLights(shape, frame, places, over(cells), over(links), over(table), over(lists), i); break;
    case 22: see(frame, 8u * group.xy + uint2(local.x & 7u, local.x >> 3)); break;
    default:
        if (local.x == 0u)
            readPixels(shape, frame, group.xy);
        break;
    }
}
