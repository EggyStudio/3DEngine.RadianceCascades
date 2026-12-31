// What moves, beside the levels of the voxel store. A rigid thing is filled once in a space of its
// own, by the passes that fill the levels (rc_voxel_fill), and each of its copies is a matrix. A
// ray that comes to a copy is turned into the thing's space and walks the thing's cells
// (rc_voxel_walk), so a copy that moves fills nothing and touches no cell of what stands still.
//
// A thing is held at up to five widths of cells, each twice the last, in a box of 128 cells a side
// each, whose 8 regions stand at entries of the store past its levels'. A copy is read at the width
// the host chooses by the still store's cells where the copy stands.
//
// Three grids about the eye say which copies stand where, of 64 cells a side, the cells of each
// four times as wide as those of the one before. A copy stands in one grid, in up to 27 of its
// cells. The grids are made anew in each frame in which a copy stands. emptyVoxelGrids goes over
// their uints and then standVoxelCopies over the copies.
//
// All of it lies in one buffer, which the host's C# VoxelCopies fills up to the grids. An engine
// whose passes have no binding left keeps it behind another buffer they read.
module rc_voxel_copies;

__exported import rc_voxel_store;

// The cells a side of a thing's box at each width, and the entries of its regions.
public static const int VoxelThingSide = 128;
public static const uint VoxelThingRegions = 8u;

// The grids, the cells a side of each and the uints of each one's bits, 64 bits for each block of
// 4 cells a side.
public static const uint VoxelGrids = 3u;
public static const int VoxelGridSide = 64;
static const uint GridCells = 262144u;
static const uint GridBits = 8192u;

// The head, each grid's corner with the width of its cells, then one past the highest number of a
// copy, and the count of copies that stand in each grid.
static const uint HeadCopies = 12u;
static const uint HeadStanding = 13u;
static const uint HeadUints = 16u;

// A copy's uints, the matrix that takes the world to its thing and then the one that takes the
// thing to the world, each by rows of three factors and a step, the sphere about it, its thing with
// the width it is read at from bit 16, the cells it stands in, the count that tells it from the
// copies that had its number before, and how much wider than the thing it is along its longest way,
// 0 for a number no copy has.
public static const uint VoxelCopyInward = 0u;
public static const uint VoxelCopyOutward = 12u;
public static const uint VoxelCopyMiddle = 24u;
public static const uint VoxelCopyRadius = 27u;
public static const uint VoxelCopyThing = 28u;
public static const uint VoxelCopyCells = 29u;
public static const uint VoxelCopyCount = 30u;
public static const uint VoxelCopyScale = 31u;
static const uint CopyUints = 32u;

// A thing's uints, the low corner of its faces with the width of its finest cells, their high
// corner with the first of its entries, and the corner of its box at each width.
public static const uint VoxelThingLow = 0u;
public static const uint VoxelThingCell = 3u;
public static const uint VoxelThingHigh = 4u;
public static const uint VoxelThingTop = 7u;
public static const uint VoxelThingCorner = 8u;
static const uint ThingUints = 24u;

// An entry of a cell's list holds a copy's number in its low bits and above them the next entry's
// number and 1, or 0 where it is the last.
public static const uint VoxelCopyBits = 14u;

// The sizes of the buffer's pools, as the C# VoxelCopyShape gives them.
public struct VoxelCopyShape
{
    public uint copies;
    public uint things;
    public uint entries;
};

// Where a copy's uints and a thing's start.
public uint voxelCopyAt(uint copy) { return HeadUints + CopyUints * copy; }
public uint voxelThingAt(VoxelCopyShape shape, uint thing) { return voxelCopyAt(shape.copies) + ThingUints * thing; }

// Where the entries start, and past them their count, the grids' bits and the first entry of each
// cell.
public uint voxelEntryAt(VoxelCopyShape shape, uint entry) { return voxelThingAt(shape, shape.things) + entry; }
uint countAt(VoxelCopyShape shape) { return voxelEntryAt(shape, shape.entries); }
public uint voxelGridBitsAt(VoxelCopyShape shape, uint grid, int3 cell)
{
    uint3 block = uint3(cell >> 2);
    return countAt(shape) + 1u + GridBits * grid + 2u * (block.x + 16u * (block.y + 16u * block.z));
}
public uint voxelGridCellAt(VoxelCopyShape shape, uint grid, int3 cell)
{
    uint3 c = uint3(cell);
    return countAt(shape) + 1u + GridBits * VoxelGrids + GridCells * grid + c.x + 64u * (c.y + 64u * c.z);
}

// One past the highest number of a copy, and how many copies stand in a grid.
public uint voxelCopiesOf<C : IVoxelReads>(C copies) { return copies.load(HeadCopies); }
public uint voxelStandingIn<C : IVoxelReads>(C copies, uint grid) { return copies.load(HeadStanding + grid); }

// Three floats of the buffer, and a grid's corner with the width of its cells.
public float3 voxelFloats<C : IVoxelReads>(C copies, uint at)
{
    return float3(asfloat(copies.load(at)), asfloat(copies.load(at + 1u)), asfloat(copies.load(at + 2u)));
}
public float4 voxelGridOf<C : IVoxelReads>(C copies, uint grid)
{
    return float4(voxelFloats(copies, 4u * grid), asfloat(copies.load(4u * grid + 3u)));
}

// Whether a copy stands about a place, in the cell of a grid that holds it. A copy that a grid
// holds stands in every cell its box comes into, a thousandth of a cell about it included, so a
// place on such a copy always has one about it. A place beside a copy may have one too. It reads
// three uints where no copy stands, and five more for each grid that holds one.
public bool voxelCopyAbout<C : IVoxelReads>(VoxelCopyShape shape, C copies, float3 place)
{
    for (uint grid = 0u; grid < VoxelGrids; grid++)
    {
        if (voxelStandingIn(copies, grid) == 0u)
            continue;
        float4 box = voxelGridOf(copies, grid);
        float3 at = floor((place - box.xyz) / box.w);
        if (any(at < 0.0) || any(at >= float(VoxelGridSide)))
            continue;
        int3 cell = int3(at);
        uint bit = voxelCodeOf(cell) & 63u;
        if ((copies.load(voxelGridBitsAt(shape, grid, cell) + (bit >> 5)) >> (bit & 31u) & 1u) != 0u)
            return true;
    }
    return false;
}

// Where a copy stands, the rows that take a place of the world to its thing and those that take one
// of the thing to the world, the corner of the thing's finest cells with their width, the width the
// copy is read at, its count and how much wider than the thing it is.
public struct VoxelPose
{
    public float4 inX;
    public float4 inY;
    public float4 inZ;
    public float4 outX;
    public float4 outY;
    public float4 outZ;
    public float3 low;
    public float cell;
    public float scale;
    public uint width;
    public uint count;

    // The corners of the box about the thing's faces in its own space.
    public float3 least;
    public float3 most;
};
public VoxelPose voxelNoPose()
{
    VoxelPose p;
    p.inX = p.inY = p.inZ = p.outX = p.outY = p.outZ = float4(0.0);
    p.low = p.least = p.most = float3(0.0);
    p.cell = p.scale = 0.0;
    p.width = p.count = 0u;
    return p;
}
float4 rowOf<C : IVoxelReads>(C copies, uint at) { return float4(voxelFloats(copies, at), asfloat(copies.load(at + 3u))); }
public VoxelPose voxelPoseOf<C : IVoxelReads>(VoxelCopyShape shape, C copies, uint copy)
{
    uint at = voxelCopyAt(copy), inward = at + VoxelCopyInward, outward = at + VoxelCopyOutward;
    uint named = copies.load(at + VoxelCopyThing), thing = voxelThingAt(shape, named & 0xFFFFu);
    VoxelPose p;
    p.inX = rowOf(copies, inward);
    p.inY = rowOf(copies, inward + 4u);
    p.inZ = rowOf(copies, inward + 8u);
    p.outX = rowOf(copies, outward);
    p.outY = rowOf(copies, outward + 4u);
    p.outZ = rowOf(copies, outward + 8u);
    p.low = voxelFloats(copies, thing + VoxelThingCorner);
    p.cell = asfloat(copies.load(thing + VoxelThingCell));
    p.scale = asfloat(copies.load(at + VoxelCopyScale));
    p.width = named >> 16;
    p.count = copies.load(at + VoxelCopyCount);
    p.least = voxelFloats(copies, thing + VoxelThingLow);
    p.most = voxelFloats(copies, thing + VoxelThingHigh);
    return p;
}

// The boxes of the store's levels with the copies beside them, by which the light finds where its
// cells stand.
public interface IVoxelPlaces : IVoxelLevels
{
    // Whether any copy may stand. A constant false leaves the light no more to do for one than it
    // has without them.
    bool moves();

    // Where a copy stands, by its number.
    VoxelPose poseOf(uint copy);
}

// The places of a store in which nothing moves.
public struct VoxelStill<L : IVoxelLevels> : IVoxelPlaces
{
    public L still;

    public uint levels() { return still.levels(); }
    public int side() { return still.side(); }
    public VoxelLevel levelAt(uint level) { return still.levelAt(level); }
    public bool moves() { return false; }
    public VoxelPose poseOf(uint copy) { return voxelNoPose(); }
};

// The places of a store and of the copies in a buffer.
public struct VoxelMoving<L : IVoxelLevels, C : IVoxelReads> : IVoxelPlaces
{
    public L still;
    public VoxelCopyShape shape;
    public C copies;

    public uint levels() { return still.levels(); }
    public int side() { return still.side(); }
    public VoxelLevel levelAt(uint level) { return still.levelAt(level); }
    public bool moves() { return true; }
    public VoxelPose poseOf(uint copy) { return voxelPoseOf(shape, copies, copy); }
};

// The cells a copy stands in by the uint that names them, the first of them in 6 bits an axis, how
// many more along each axis in 2, their grid in 2 and whether it stands at all.
public int3 voxelFirstCell(uint cells) { return int3(int(cells & 63u), int(cells >> 6 & 63u), int(cells >> 12 & 63u)); }
public int3 voxelLastCell(uint cells)
{
    return voxelFirstCell(cells) + int3(int(cells >> 18 & 3u), int(cells >> 20 & 3u), int(cells >> 22 & 3u));
}
uint gridOf(uint cells) { return cells >> 24 & 3u; }

// Empties the grids, a thread a uint of their count, bits and cells.
public void emptyVoxelGrids<C : IVoxelWrites>(VoxelCopyShape shape, C copies, uint thread)
{
    if (thread < 1u + (GridBits + GridCells) * VoxelGrids)
        copies.store(countAt(shape) + thread, 0u);
}

// Writes each copy into the lists of the cells it stands in, a thread a copy. The threads change
// the order within a list alone, and a ray that meets two copies at one length takes the lower
// number.
public void standVoxelCopies<C : IVoxelClaims>(VoxelCopyShape shape, C copies, uint thread)
{
    if (thread >= voxelCopiesOf(copies))
        return;
    uint cells = copies.load(voxelCopyAt(thread) + VoxelCopyCells), grid = gridOf(cells);
    if ((cells & VoxelStands) == 0u)
        return;
    int3 first = voxelFirstCell(cells), last = voxelLastCell(cells);
    for (int z = first.z; z <= last.z; z++)
        for (int y = first.y; y <= last.y; y++)
            for (int x = first.x; x <= last.x; x++)
            {
                int3 cell = int3(x, y, z);
                uint entry = copies.add(countAt(shape), 1u);
                if (entry >= shape.entries)
                    return;
                uint next = copies.put(voxelGridCellAt(shape, grid, cell), entry + 1u), bit = voxelCodeOf(cell) & 63u;
                copies.store(voxelEntryAt(shape, entry), thread | next << VoxelCopyBits);
                copies.join(voxelGridBitsAt(shape, grid, cell) + (bit >> 5), 1u << (bit & 31u));
            }
}
