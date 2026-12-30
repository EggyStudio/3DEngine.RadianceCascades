// The store of a scene's filled voxels, which rays walk (rc_voxel_walk) and an engine fills from
// its triangles (rc_voxel_fill). A field of a cascade's cells grows coarse fast with the distance
// from the eye, since it keeps every cell of its box, filled or empty. This store keeps the filled
// cells alone, so its boxes reach far at fine cells, and its cells stand fixed in the world, so a
// box that follows the eye changes no cell it goes on holding.
//
// A level is a box of cells of one width, a multiple of 64 along each side, and each level's cells
// are twice as wide as those of the level before it. The boxes hold one another, and a place is
// read from the finest level whose box holds it. A level is cut into regions of 64 cells a side, a
// region into 512 bricks of 8 cells a side, and only the regions and bricks that hold a face take
// memory. A region is filled by eighths of 4 bricks a side, each of which keeps its bricks and its
// records in pages of its own, so one eighth is filled anew while the other seven stand.
//
// A filled cell keeps one record or two, each the plane of the faces in it with their color. Faces
// within 45 degrees of one another are one plane, their mean by area. A cell whose faces take more
// than two ways is full. It keeps how much of it a line along each axis meets, and which of its
// sides one open space inside it reaches, so a ray passes a full cell by chance and between those
// sides alone.
//
// The levels hold what stands still. What moves is filled once in a space of its own, at entries
// past the levels', and stands as copies beside them (rc_voxel_copies).
module rc_voxel_store;

import rc_octahedron;

// The cells a side of a region, of a region's eighth and of a brick.
public static const int VoxelRegionCells = 64;
public static const int VoxelEighthCells = 32;
public static const int VoxelBrickCells = 8;

// The uints of a region's block, a mask of 512 bits, one for each brick, and then a slot for each.
// A slot's highest bit says that a brick stands there, whose index the slot's other bits hold, and
// an empty slot holds how many empty bricks lie all round it within the region.
public static const uint VoxelBlockUints = 528u;

// The uints of a brick, 512 bits of the cells that are filled, 512 of those that keep two records,
// four uints with the count of records before each of its eight blocks of 4 cells a side in 16
// bits, and the brick's first record.
public static const uint VoxelBrickUints = 37u;
public static const uint VoxelSeconds = 16u;
public static const uint VoxelBefore = 32u;
public static const uint VoxelRecordAt = 36u;

// The uints of a record. The first holds the plane's way in 16 bits, its distance from the cell's
// middle in 7, whether it is met from both sides, a bit that says the record is a full cell's, a
// bit that says a ray meets a pair of planes only where each lies behind the other, and in 6 the
// share of the rays crossing it that it stops. A full cell's first uint holds the share of each
// axis's lines it stops in 6 bits an axis, the sides its open space reaches in 6 more, the bit
// that says it is full and one for a cell no ray passes. The second uint holds the color in three
// bytes and the light the face sends of its own in the fourth.
public static const uint VoxelRecordUints = 2u;
public static const uint VoxelBoth = 1u << 23;
public static const uint VoxelFull = 1u << 24;
public static const uint VoxelConvex = 1u << 25;
public static const uint VoxelShut = 1u << 26;

// A slot or a region's entry whose highest bit is set names what stands there by its other bits.
public static const uint VoxelStands = 1u << 31;

// How far a plane may lie from the middle of its cell, in cells, a little over half its diagonal.
public static const float VoxelFarthest = 0.875;

// A level's box, the corner of its first cell, the width of a cell and the first of its regions'
// entries.
public struct VoxelLevel
{
    public float3 corner;
    public float cell;
    public uint top;
};

// A buffer of uints a pass reads.
public interface IVoxelReads
{
    // The uint at index.
    uint load(uint index);
}

// A buffer of uints a pass writes, each uint by one thread.
public interface IVoxelWrites : IVoxelReads
{
    // Writes value to the uint at index.
    void store(uint index, uint value);
}

// A buffer of uints whose threads change the same uint, which an engine keeps as atomics.
public interface IVoxelAtomics : IVoxelWrites
{
    // Adds value to the uint at index and gives what it held before.
    uint add(uint index, uint value);

    // Sets the bits of value in the uint at index.
    void join(uint index, uint value);

    // Keeps the greater of the uint at index and value.
    void most(uint index, uint value);
}

// A buffer of uints whose threads also claim a uint before one another.
public interface IVoxelClaims : IVoxelAtomics
{
    // Keeps the lesser of the uint at index and value.
    void least(uint index, uint value);

    // Writes value to the uint at index and gives what it held before.
    uint put(uint index, uint value);

    // Writes desired to the uint at index where it holds expected and gives what it held before.
    // WGSL's and Metal's swap may give expected and write nothing, so a pass that claims by it
    // loads the uint again.
    uint swap(uint index, uint expected, uint desired);
}

// The boxes of the store's levels, which an engine gives from its constants.
public interface IVoxelLevels
{
    // The count of levels, and the cells a side of each.
    uint levels();
    int side();

    // The level at an index, the finest at 0.
    VoxelLevel levelAt(uint level);
}

// The store as a ray reads it, over buffers an engine binds for reading alone.
public interface IVoxelStore : IVoxelLevels
{
    // A region's entry, its block with the highest bit set, or how many empty regions lie all
    // round an empty one.
    uint topAt(uint index);

    // The uint at index of the regions' blocks, of the bricks and of the records.
    uint blockAt(uint index);
    uint brickAt(uint index);
    uint recordAt(uint index);
}

// Mixes the bits of a number, so numbers close to one another give chances that are not.
public uint voxelMix(uint h)
{
    h ^= h >> 16;
    h *= 0x7feb352du;
    h ^= h >> 15;
    h *= 0x846ca68bu;
    h ^= h >> 16;
    return h;
}

// A number's chance from 0 to 1, from its highest 24 bits.
public float voxelChance(uint h) { return float(h >> 8) / 16777216.0; }

// A cell's place in its block of 2 a side, a block of 2's in its block of 4 and a block of 4's in
// its brick, each by the lowest bit along each axis.
public uint voxelSpread(int3 a) { return uint((a.x & 1) + 2 * (a.y & 1) + 4 * (a.z & 1)); }

// A cell's number in its brick, by blocks of 4 a side first, then of 2, then its own place, so a
// ray that finds a block of either width empty passes it in one step.
public uint voxelCodeOf(int3 c)
{
    return voxelSpread(c >> 2) << 6 | voxelSpread(c >> 1) << 3 | voxelSpread(c);
}

// The bits below one of a block of 64, in two uints.
public uint2 voxelBelow(uint bit)
{
    return bit < 32u ? uint2((1u << bit) - 1u, 0u) : uint2(~0u, (1u << (bit - 32u)) - 1u);
}

// A way in 16 bits and back, by its place on the octahedron, whose middle is one of the 255 steps
// along each side, so a way along an axis comes back as it went in.
public uint voxelWayBits(float3 n)
{
    uint2 q = uint2(floor(clamp(octahedron(n), 0.0, 1.0) * 254.0 + 0.5));
    return q.x | q.y << 8;
}
public float3 voxelWayOf(uint bits)
{
    return fromOctahedron(float2(float(bits & 255u), float(bits >> 8 & 255u)) / 254.0);
}

// A record's distance of its plane from the cell's middle, in cells.
public float voxelOffOf(uint record)
{
    return (float(record >> 16 & 127u) / 126.0 * 2.0 - 1.0) * VoxelFarthest;
}

// A color's three bytes as linear light, and linear light as three bytes, by the sRGB curve. A
// mean of colors is the mean of their light, so an engine takes its colors to light before it adds
// them, and light taken from a record is taken from its bytes by voxelLinear.
public float3 voxelLinear(uint code)
{
    float3 v = float3(float(code & 255u), float(code >> 8 & 255u), float(code >> 16 & 255u)) / 255.0;
    return select(v <= 0.04045, v / 12.92, pow((v + 0.055) / 1.055, float3(2.4)));
}
public uint voxelCode(float3 light)
{
    float3 v = saturate(light);
    v = select(v <= 0.0031308, 12.92 * v, 1.055 * pow(v, float3(1.0 / 2.4)) - 0.055);
    uint3 c = uint3(v * 255.0 + 0.5);
    return c.x | c.y << 8 | c.z << 16;
}

// The light a face sends of its own as a multiple of its color, in a byte and back. The byte steps
// by a sixteenth of a doubling from a sixteenth to 3,750, so a light comes back within 2.2%, and 0
// is a face that sends none.
public uint voxelGlowCode(float glow)
{
    return glow <= 0.0 ? 0u : uint(clamp(floor((log2(glow) + 4.0) * 16.0 + 0.5) + 1.0, 1.0, 255.0));
}
public float voxelGlowOf(uint code)
{
    return code == 0u ? 0.0 : exp2((float(code) - 1.0) / 16.0 - 4.0);
}
