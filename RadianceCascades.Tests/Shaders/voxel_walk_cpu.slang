// Rays walked through the voxel store on the CPU, a thread a ray.
import rc_voxel_walk;

// The levels, the cells a side of each and the rays.
RWStructuredBuffer<uint> setup;
RWStructuredBuffer<uint> tops;
RWStructuredBuffer<uint> blocks;
RWStructuredBuffer<uint> bricks;
RWStructuredBuffer<uint> records;
// A level's corner and the width of its cells, 4 floats, the levels' entries one after another.
RWStructuredBuffer<float> levels;
// A ray's start, its way, how far it runs and the way of the face it leaves, or 0 for one that
// leaves none, 10 floats.
RWStructuredBuffer<float> rays;
// What a ray met, the level, the place, the face, the color and the light sent, 12 floats.
RWStructuredBuffer<float> met;

struct Store : IVoxelStore
{
    uint levels() { return setup[0]; }
    int side() { return int(setup[1]); }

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
    if (id.x >= setup[2])
        return;
    uint at = 10u * id.x;
    float3 origin = float3(rays[at], rays[at + 1u], rays[at + 2u]), way = float3(rays[at + 3u], rays[at + 4u], rays[at + 5u]);
    float3 face = float3(rays[at + 7u], rays[at + 8u], rays[at + 9u]);
    VoxelMet m = walkVoxels(Store(), origin, way, rays[at + 6u], face, any(face != 0.0), id.x);
    uint to = 12u * id.x;
    met[to] = float(m.kind);
    met[to + 1u] = float(m.level);
    keep(to + 2u, m.place);
    keep(to + 5u, m.face);
    keep(to + 8u, m.color);
    met[to + 11u] = m.glow;
}
