// The copies of what moves on the CPU, the two passes that write them into the grids, whose threads
// run one at a time in an order the setup gives, rays walked through the store and the copies, a
// thread a ray, and whether a copy stands about the start of each.
import rc_voxel_walk;

// The pass, its threads, a stride that shares no factor with them, the first of them, the levels,
// the cells a side of each and the sizes of the copies' buffer.
RWStructuredBuffer<uint> setup;
RWStructuredBuffer<uint> tops;
RWStructuredBuffer<uint> blocks;
RWStructuredBuffer<uint> bricks;
RWStructuredBuffer<uint> records;
RWStructuredBuffer<uint> copies;
// A level's corner and the width of its cells, 4 floats, the levels' entries one after another.
RWStructuredBuffer<float> levels;
// A ray's start, its way, how far it runs and the way of the face it leaves, or 0 for one that
// leaves none, 10 floats.
RWStructuredBuffer<float> rays;
// What a ray met, the level, the place, the face, the color, the light sent and the copy, 13
// floats.
RWStructuredBuffer<float> met;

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

struct Copies : IVoxelClaims
{
    uint load(uint index) { return copies[index]; }
    void store(uint index, uint value) { copies[index] = value; }
    uint add(uint index, uint value) { return put(index, copies[index] + value); }
    void join(uint index, uint value) { copies[index] |= value; }
    void most(uint index, uint value) { copies[index] = max(copies[index], value); }
    void least(uint index, uint value) { copies[index] = min(copies[index], value); }
    uint put(uint index, uint value)
    {
        uint was = copies[index];
        copies[index] = value;
        return was;
    }
    uint swap(uint index, uint expected, uint desired)
    {
        uint was = copies[index];
        if (was == expected)
            copies[index] = desired;
        return was;
    }
};

void keep(uint at, float3 v)
{
    met[at] = v.x;
    met[at + 1u] = v.y;
    met[at + 2u] = v.z;
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID)
{
    if (id.x >= setup[1])
        return;
    VoxelCopyShape shape;
    shape.copies = setup[6];
    shape.things = setup[7];
    shape.entries = setup[8];
    uint thread = (setup[3] + id.x * setup[2]) % setup[1];
    if (setup[0] == 0u)
        emptyVoxelGrids(shape, Copies(), thread);
    else if (setup[0] == 1u)
        standVoxelCopies(shape, Copies(), thread);
    else if (setup[0] == 3u)
        met[id.x] = voxelCopyAbout(shape, Copies(), float3(rays[10u * id.x], rays[10u * id.x + 1u], rays[10u * id.x + 2u])) ? 1.0 : 0.0;
    else
    {
        uint at = 10u * id.x;
        float3 origin = float3(rays[at], rays[at + 1u], rays[at + 2u]), way = float3(rays[at + 3u], rays[at + 4u], rays[at + 5u]);
        float3 face = float3(rays[at + 7u], rays[at + 8u], rays[at + 9u]);
        VoxelMet m = walkVoxelsAndCopies(Store(), shape, Copies(), origin, way, rays[at + 6u], face, any(face != 0.0), id.x);
        uint to = 13u * id.x;
        met[to] = float(m.kind);
        met[to + 1u] = float(m.level);
        keep(to + 2u, m.place);
        keep(to + 5u, m.face);
        keep(to + 8u, m.color);
        met[to + 11u] = m.glow;
        met[to + 12u] = float(m.copy);
    }
}
