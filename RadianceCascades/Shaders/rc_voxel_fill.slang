// The fill of the store of filled voxels from triangles, in passes an engine dispatches one after
// another with its device's writes made visible between them.
//
// A batch is a list of regions, of any of the store's levels, with the eighths of each it fills and
// the groups of triangles that may reach them. The passes cut each triangle by the cells of its
// level, a piece for each cell it touches, find the planes of each cell from its pieces, and write
// the bricks and the records. What a region held in the eighths it is filled in is let go in the
// same batch. A region is found by rays once all of its eighths are in, and stays found while one
// of them is filled anew.
//
// A cell's planes come from sums of whole numbers, greatest values and joined bits, so the order a
// device runs the threads in changes no cell. It changes the places the records take alone. Where a
// sum needs a fraction, a chance that comes from the triangle rounds it up or down, so the sum's
// mean is right and the same triangles give the same sum.
//
// A pool too small for the batch refuses the regions it has no room for and no others. A region
// refused holds nothing after the batch, and its row says which pool refused it, so an engine that
// asks for all of its eighths again fills it as if it had never been refused.
//
// The passes run in the order they stand in here. cutVoxelTriangles goes over the chunks,
// openVoxelRegions and seatVoxelRegions are one thread, layVoxelSlots goes over 512 threads a
// region and leapVoxelRegions over the regions of the levels a batch names. The others go over what
// the passes before them counted, the groups of 64 threads the counts hold.
module rc_voxel_fill;

__exported import rc_voxel_store;
import rc_octahedron;

// A buffer of uints a pass clears by 16 bytes at a time, an engine's buffer of the cells bound as
// uint4 for that pass.
public interface IVoxelRows
{
    // Writes zeros to the four uints from four times index.
    void clear(uint index);
}

// A triangle in the store's space. The bits of openEdges name the edges that no other triangle of
// its mesh shares, from a to b, from b to c and from c to a, by which a leaf's or a fence's cells
// keep the share their faces cover. Both says that it is met from both its sides. The color is
// linear light, the mean of its corners' light, as voxelLinear gives it. Stands is the part of its
// picture that is not cut away, 1 for a solid face, and glow the light it sends of its own as a
// multiple of its color.
public struct VoxelTriangle
{
    public float3 a;
    public float3 b;
    public float3 c;
    public uint openEdges;
    public bool both;
    public float3 color;
    public float stands;
    public float glow;
};

// An engine's own way to read a triangle.
public interface IVoxelTriangles
{
    // A triangle of a copy's mesh, moved to where the copy stands.
    VoxelTriangle triangleAt(uint copy, uint triangle);
}

// The batch's uints, which the C# VoxelBatch lays out, what it fills and the most each pool holds,
// and a row for each of its levels.
static const uint BatchRegions = 0u;
static const uint BatchLevels = 1u;
static const uint BatchSide = 2u;
static const uint BatchCuts = 3u;
static const uint BatchPairs = 4u;
static const uint BatchPieces = 5u;
static const uint BatchCells = 6u;
static const uint BatchFulls = 7u;
static const uint BatchBlockPageUints = 8u;
static const uint BatchBrickAt = 9u;
static const uint BatchBrickPageUints = 10u;
static const uint BatchRecordAt = 11u;
static const uint BatchRecordPageUints = 12u;
static const uint BatchLevelAt = 16u;

// A level's row, the width of a cell, the corner of its box, its first entry, whether its full
// cells stop every ray, and the box of bricks it leaves out, its first and one past its last, which
// a finer level's box holds.
static const uint LevelCell = 0u;
static const uint LevelCorner = 1u;
static const uint LevelTop = 4u;
static const uint LevelSolid = 5u;
static const uint LevelInnerFrom = 6u;
static const uint LevelInnerTo = 9u;
static const uint LevelUints = 12u;

// A group of triangles, the copy its first belongs to, the mesh's first triangle, the triangles of
// a copy, where the group starts among those of the copies in a row, its count, 64 at most, and the
// row of its level.
static const uint ChunkUints = 6u;

// A region's row, its entry in the store, its place among its level's regions, the row of its
// level, the eighths asked for with a bit above them that lets go what the entry held of another
// region, then what the passes keep, its block or none, and which pools refused it.
static const uint RegionEntry = 0u;
static const uint RegionPlace = 1u;
static const uint RegionLevel = 2u;
static const uint RegionAsked = 3u;
static const uint RegionBlock = 4u;
static const uint RegionRefused = 5u;
static const uint RegionEighths = 8u;
static const uint RegionUints = 48u;
static const uint RegionAnew = 256u;

// An eighth's part of its region's row, its first brick, its bricks, its records, the first of them
// and how many its bricks have taken.
static const uint EighthFirst = 0u;
static const uint EighthMany = 1u;
static const uint EighthRecords = 2u;
static const uint EighthRecord = 3u;
static const uint EighthGiven = 4u;
static const uint EighthUints = 5u;

// The pools by the bit that names one that refused a region.
static const uint RefusedCuts = 1u;
static const uint RefusedPairs = 2u;
static const uint RefusedCells = 4u;
static const uint RefusedPieces = 8u;
static const uint RefusedFulls = 16u;
static const uint RefusedBlocks = 32u;
static const uint RefusedBricks = 64u;
static const uint RefusedRecords = 128u;

// The counts, four uints each, how many there are and the groups of 64 threads that go over them.
static const uint CountCuts = 0u;
static const uint CountPairs = 4u;
static const uint CountBricks = 8u;
static const uint CountPieces = 12u;
static const uint CountCells = 16u;
static const uint CountFulls = 20u;
static const uint CountPicked = 24u;

// A triangle in its level's cells, its three corners, its edges, sides, part that stands and light
// of its own, its color and a number of its own.
static const uint CutFlags = 9u;
static const uint CutColor = 10u;
static const uint CutNumber = 11u;
static const uint CutUints = 12u;
static const uint CutBoth = 8u;

// A triangle in a brick, the triangle, the region and the brick, and its pieces there.
static const uint PairUints = 3u;

// A triangle in a cell, the cell, its area there, its way, its middle there with its sides and
// whether the cell's first plane took it, and the triangle.
static const uint PieceUints = 5u;
static const uint PieceBoth = 1u << 30;
static const uint PieceTaken = 1u << 31;

// A cell's sums. The first plane and the second each keep the greatest rank of a piece, the sum of
// the ways, the area, the sum of the middles and that of the colors.
static const uint CellWhole = 0u;
static const uint CellFirst = 1u;
static const uint CellSecond = 12u;
static const uint PlaneWay = 1u;
static const uint PlaneArea = 4u;
static const uint PlaneMiddle = 5u;
static const uint PlaneColor = 8u;
static const uint CellFlags = 23u;
static const uint CellStand = 24u;
static const uint CellStandSecond = 25u;
static const uint CellFull = 26u;
static const uint CellWhere = 28u;
static const uint CellRegion = 29u;
static const uint CellGlow = 30u;
static const uint CellGlowSecond = 31u;
static const uint CellUints = 32u;

// Bits of a cell's flags, a free edge passes it, and a piece met from both sides is in its first
// plane or its second.
static const uint FlagRim = 1u;
static const uint FlagBoth = 2u;
static const uint FlagBothSecond = 4u;

// A full cell, the lines along each axis its faces stop, the parts of the cell they shut, its cell,
// the votes on its parts, two sums of 16 bits in a uint, the sum of its faces' ways by their areas
// and of how far out they lie by the same, and whether a face of it is cut out of a picture or met
// from both sides. The cell is cut into 8 parts a side.
static const int FullParts = 8;
static const uint FullShut = 6u;
static const uint FullCell = 22u;
static const uint FullVotes = 23u;
static const uint FullWay = 279u;
static const uint FullOff = 282u;
static const uint FullOther = 283u;
static const uint FullUints = 284u;

// A filled brick in the batch's list, its number, then its region with its slot above.
static const uint ListUints = 2u;

// The uints that keep which bricks of a region the batch's triangles touch, a bit a brick.
static const uint TouchedUints = 16u;

// The bricks and the records of a page, and the uints of a region's own row in the store, one more
// than its block with a bit above for each eighth that is in, and for each eighth its first page
// of bricks, their count, its first page of records and their count.
static const uint PageBricks = 16u;
static const uint PageRecords = 256u;
static const uint HeldUints = 33u;
static const uint HeldBlock = 0xFFFFFFu;

// A uint that names nothing.
static const uint None = ~0u;

// The whole numbers a cell's face of area 1 counts for, and what a face of a triangle that only
// touches a cell counts for, enough to keep its middle to a 64th.
static const float AreaUnit = 4194304.0;
static const uint LeastArea = 64u;

// The cosine under which two faces are of two planes, 45 degrees apart.
static const float OnePlane = 0.70710678;

// The part of a cell's area a further plane needs to count.
static const float PlaneShare = 0.02;

// The least area of a front that stands for a full cell. The middles of the faces that cancel are
// kept to a 1,000th of a cell, which a smaller front's place would be off by too much for.
static const float LeastFront = 0.1;

// The groups of 64 threads that go over a count.
uint groupsOf(uint n) { return (n + 63u) >> 6; }

// Counts n more of a kind and gives the first of them, or none where the pool holds no room for all
// of them, and keeps the groups that go over those that fit.
uint taken<C : IVoxelAtomics>(C counts, uint kind, uint n, uint pool, out uint first)
{
    first = counts.add(kind, n);
    if (first + n > pool)
        return None;
    counts.most(kind + 1u, groupsOf(first + n));
    return first;
}

// The places of a kind a pass goes over, those counted that the pool holds.
uint within<B : IVoxelReads, C : IVoxelReads>(B batch, C counts, uint kind, uint pool)
{
    return min(counts.load(kind), batch.load(pool));
}

uint regionAt(uint region, uint field) { return RegionUints * region + field; }
uint eighthAt(uint region, uint eighth, uint field) { return RegionUints * region + RegionEighths + EighthUints * eighth + field; }
uint levelAt(uint level, uint field) { return BatchLevelAt + LevelUints * level + field; }

// The eighth of its region a brick lies in, by its number there, x first and then y and z.
uint eighthOf(uint brick) { return (brick >> 2 & 1u) | (brick >> 5 & 1u) << 1 | (brick >> 8 & 1u) << 2; }

// The bits of an eighth's bricks in each uint of the region's mask that holds some of them.
uint halfOf(uint eighth) { return (eighth & 1u) != 0u ? 0xF0F0F0F0u : 0x0F0F0F0Fu; }

// The uint of the region's mask that holds an eighth's bricks of one step along z, of four.
uint maskAt(uint eighth, uint step) { return (eighth >> 1 & 1u) + 2u * ((eighth >> 2) * 4u + step); }

int3 regionPlace(uint place, int regions)
{
    return int3(int(place) % regions, int(place) / regions % regions, int(place) / (regions * regions));
}
int3 brickPlace(uint brick) { return int3(brick & 7u, brick >> 3 & 7u, brick >> 6); }

// Whole numbers whose mean is the value, by a chance.
uint wholeOf(float v, float chance) { return uint(int(floor(v + chance))); }

// A way in 32 bits and back, for a piece until its cell's planes are found.
uint fineBits(float3 n)
{
    uint2 q = uint2(floor(clamp(octahedron(n), 0.0, 1.0) * 65534.0 + 0.5));
    return q.x | q.y << 16;
}
float3 fineWay(uint bits) { return fromOctahedron(float2(float(bits & 65535u), float(bits >> 16)) / 65534.0); }

// A piece's rank among those of its cell, its area to one part in 1,024, then whether it is met
// from both sides, then its way, so the greatest is one and the same in every order of the threads.
uint rankOf(uint area, bool both, uint way)
{
    uint e = firstbithigh(area), part = (e >= 10u ? area >> (e - 10u) : area << (10u - e)) & 1023u;
    return ((e << 10 | part) + 1u) << 17 | (both ? 1u << 16 : 0u) | way;
}

// Whether a triangle, its corners given from a box's middle, lies apart from the box of half a side
// h along an axis, along the axes across one of its edges, and whether it touches the box.
bool apart(float3 axis, float3 a, float3 b, float3 c, float h)
{
    float p = dot(axis, a), q = dot(axis, b), s = dot(axis, c), r = h * (abs(axis.x) + abs(axis.y) + abs(axis.z));
    return min(p, min(q, s)) > r || max(p, max(q, s)) < -r;
}
bool edgeApart(float3 e, float3 a, float3 b, float3 c, float h)
{
    return apart(float3(0.0, -e.z, e.y), a, b, c, h) || apart(float3(e.z, 0.0, -e.x), a, b, c, h)
        || apart(float3(-e.y, e.x, 0.0), a, b, c, h);
}
bool touches(float3 a, float3 b, float3 c, float3 n, float h)
{
    if (abs(dot(n, a)) > h * (abs(n.x) + abs(n.y) + abs(n.z)))
        return false;
    return !(edgeApart(b - a, a, b, c, h) || edgeApart(c - b, a, b, c, h) || edgeApart(a - c, a, b, c, h));
}

// Whether a triangle, its corners given from a box's middle in cells, goes into the box of half a
// side h and does more than end at its side. A box a face's rim borders on holds none of the face,
// whose plane there would stop the rays that pass beside the rim. A face that lies in a side of the
// box goes into it, and what a triangle reaches less than a thousandth of a cell into is met in the
// cell beside it.
bool enters(float3 a, float3 b, float3 c, float h)
{
    float3 lo = min(a, min(b, c)), hi = max(a, max(b, c)), wide = hi - lo;
    return all(min(hi, h) - max(lo, -h) >= select(wide < 1e-3, float3(-1e-4), min(0.25 * wide, 1e-3)));
}

// The part of a line from p to q within the slab of half a side 1/2 along one axis, its ends dp and
// dq from the middle.
void slab(float dp, float dq, inout float lo, inout float hi)
{
    float d = dq - dp;
    if (dp > 0.5 && dq > 0.5 || dp < -0.5 && dq < -0.5)
        hi = -1.0;
    if (dp > 0.5 && dq <= 0.5 || dp < -0.5 && dq >= -0.5)
        lo = max(lo, ((dp > 0.5 ? 0.5 : -0.5) - dp) / d);
    if (dq > 0.5 && dp <= 0.5 || dq < -0.5 && dp >= -0.5)
        hi = min(hi, ((dq > 0.5 ? 0.5 : -0.5) - dp) / d);
}

// Whether the line from p to q passes the box of a side 1 about 0.
bool passes(float3 p, float3 q)
{
    float lo = 0.0, hi = 1.0;
    slab(p.x, q.x, lo, hi);
    slab(p.y, q.y, lo, hi);
    slab(p.z, q.z, lo, hi);
    return lo < hi;
}

// Twice the area a rim goes round and the sum of its middles by area, line after line of the rim,
// each with the point o as a triangle.
struct Rim
{
    float twice;
    float3 sum;
};
void addLine(float3 p, float3 q, float3 n, float3 o, inout Rim rim)
{
    float w = dot(n, cross(p - o, q - o));
    rim.twice += w;
    rim.sum += (p + q + o) * (w / 3.0);
}
void addEdge(float3 p, float3 q, float3 n, float3 o, inout Rim rim)
{
    float lo = 0.0, hi = 1.0;
    slab(p.x, q.x, lo, hi);
    slab(p.y, q.y, lo, hi);
    slab(p.z, q.z, lo, hi);
    if (lo < hi)
        addLine(p + (q - p) * lo, p + (q - p) * hi, n, o, rim);
}

// The line a face of the box cuts from the triangle, from where the triangle's rim goes out of the
// box to where it comes in. The face lies along x here, and the caller turns the axes.
void addFace(float3 a, float3 b, float3 c, float side, float3 n, float3 o, inout Rim rim)
{
    float da = side * a.x - 0.5, db = side * b.x - 0.5, dc = side * c.x - 0.5;
    bool ia = da <= 0.0, ib = db <= 0.0, ic = dc <= 0.0;
    if (ia == ib && ib == ic)
        return;
    float3 ab = a + (b - a) * (da / (da - db)), bc = b + (c - b) * (db / (db - dc)), ca = c + (a - c) * (dc / (dc - da));
    float3 p = ia && !ib ? ab : ib && !ic ? bc : ca, q = !ia && ib ? ab : !ib && ic ? bc : ca;
    float lo = 0.0, hi = 1.0;
    slab(p.y, q.y, lo, hi);
    slab(p.z, q.z, lo, hi);
    if (lo < hi)
        addLine(p + (q - p) * lo, p + (q - p) * hi, n, o, rim);
}

// The area of a triangle inside the box of a side 1 about 0, and its middle there.
float areaIn(float3 a, float3 b, float3 c, float3 n, out float3 middle)
{
    float3 o = n * dot(n, a);
    Rim rim;
    rim.twice = 0.0;
    rim.sum = float3(0.0);
    addEdge(a, b, n, o, rim);
    addEdge(b, c, n, o, rim);
    addEdge(c, a, n, o, rim);
    addFace(a, b, c, 1.0, n, o, rim);
    addFace(a, b, c, -1.0, n, o, rim);
    float3 sum = rim.sum;
    rim.sum = float3(0.0);
    addFace(a.yzx, b.yzx, c.yzx, 1.0, n.yzx, o.yzx, rim);
    addFace(a.yzx, b.yzx, c.yzx, -1.0, n.yzx, o.yzx, rim);
    sum += rim.sum.zxy;
    rim.sum = float3(0.0);
    addFace(a.zxy, b.zxy, c.zxy, 1.0, n.zxy, o.zxy, rim);
    addFace(a.zxy, b.zxy, c.zxy, -1.0, n.zxy, o.zxy, rim);
    sum += rim.sum.yzx;
    middle = clamp(rim.twice > 1e-9 ? sum / rim.twice : (a + b + c) / 3.0, -0.5, 0.5);
    return max(rim.twice * 0.5, 0.0);
}

// The area of a plane through a point of the cell inside the cell.
float planeIn(float3 n, float3 m)
{
    float3 e = abs(n.x) < 0.7 ? float3(1.0, 0.0, 0.0) : float3(0.0, 1.0, 0.0), u = normalize(cross(n, e)) * 4.0, v = cross(n, u), none;
    return areaIn(m - u - v, m + u - v, m + u + v, n, none) + areaIn(m - u - v, m + u + v, m - u + v, n, none);
}

float3 cutCorner<K : IVoxelReads>(K cuts, uint cut, uint corner)
{
    uint at = CutUints * cut + 3u * corner;
    return float3(asfloat(cuts.load(at)), asfloat(cuts.load(at + 1u)), asfloat(cuts.load(at + 2u)));
}
void keepCorner<K : IVoxelWrites>(K cuts, uint cut, uint corner, float3 p)
{
    uint at = CutUints * cut + 3u * corner;
    cuts.store(at, asuint(p.x));
    cuts.store(at + 1u, asuint(p.y));
    cuts.store(at + 2u, asuint(p.z));
}

// Brings a triangle of a chunk into its level's cells and pairs it with each brick asked for that
// it touches. Goes over 64 threads a chunk, the chunk's index and the thread's place in it given.
// The entries hold for each region of each level of the batch one more than its row, with the
// eighths asked for in the highest byte, or 0.
public void cutVoxelTriangles<B : IVoxelReads, H : IVoxelReads, T : IVoxelTriangles, E : IVoxelReads, R : IVoxelAtomics,
    C : IVoxelAtomics, K : IVoxelWrites, P : IVoxelWrites, M : IVoxelAtomics>(B batch, H chunks, T triangles, E entries,
    R regions, C counts, K cuts, P pairs, M touched, uint chunk, uint thread)
{
    uint at = ChunkUints * chunk, i = chunks.load(at + 3u) + thread, own = chunks.load(at + 2u), level = chunks.load(at + 5u);
    if (thread >= chunks.load(at + 4u))
        return;
    uint copy = chunks.load(at) + i / own, triangle = chunks.load(at + 1u) + i % own;
    VoxelTriangle t = triangles.triangleAt(copy, triangle);
    float3 corner = float3(asfloat(batch.load(levelAt(level, LevelCorner))), asfloat(batch.load(levelAt(level, LevelCorner) + 1u)),
        asfloat(batch.load(levelAt(level, LevelCorner) + 2u)));
    float scale = 1.0 / asfloat(batch.load(levelAt(level, LevelCell)));
    float3 a = (t.a - corner) * scale, b = (t.b - corner) * scale, c = (t.c - corner) * scale, n = cross(b - a, c - a);
    float size = length(n);
    if (!(size > 1e-12))
        return;
    n /= size;
    int side = int(batch.load(BatchSide)), many = side / VoxelRegionCells;
    int3 lo = max(int3(floor(min(a, min(b, c)) - 1e-4)), 0), hi = min(int3(floor(max(a, max(b, c)) + 1e-4)), side - 1);
    if (any(lo > hi))
        return;
    lo /= VoxelBrickCells;
    hi /= VoxelBrickCells;
    uint inner = levelAt(level, LevelInnerFrom), past = levelAt(level, LevelInnerTo);
    int3 innerFrom = int3(int(batch.load(inner)), int(batch.load(inner + 1u)), int(batch.load(inner + 2u)));
    int3 innerTo = int3(int(batch.load(past)), int(batch.load(past + 1u)), int(batch.load(past + 2u)));
    float whole = float(VoxelBrickCells), half = 0.5 * whole;
    uint mine = None, entriesAt = level * uint(many * many * many);
    bool refused = false;
    for (int z = lo.z; z <= hi.z; z++)
        for (int y = lo.y; y <= hi.y; y++)
        {
            // Along x only the bricks the plane passes.
            int x0 = lo.x, x1 = hi.x;
            if (abs(n.x) > 1e-3)
            {
                float middle = (dot(n, a) - n.y * (whole * float(y) + half) - n.z * (whole * float(z) + half)) / n.x;
                float reach = half * (abs(n.y) + abs(n.z)) / abs(n.x) + 0.01;
                x0 = max(x0, int(floor(max((middle - reach) / whole, -1.0))));
                x1 = min(x1, int(floor(min((middle + reach) / whole, 4096.0))));
            }
            for (int x = x0; x <= x1; x++)
            {
                int3 p = int3(x, y, z), r = p >> 3, q = p & 7;
                uint entry = entries.load(entriesAt + uint(r.x + many * (r.y + many * r.z))), brick = uint(q.x + 8 * (q.y + 8 * q.z));
                if (entry == 0u || (entry >> 24 >> eighthOf(brick) & 1u) == 0u || all(p >= innerFrom) && all(p < innerTo))
                    continue;
                float3 m = whole * float3(p) + half;
                if (!enters(a - m, b - m, c - m, half) || !touches(a - m, b - m, c - m, n, half + 0.001))
                    continue;
                uint region = (entry & 0xFFFFFFu) - 1u;
                if (mine == None && !refused)
                {
                    mine = counts.add(CountCuts, 1u);
                    refused = mine >= batch.load(BatchCuts);
                    if (!refused)
                    {
                        keepCorner(cuts, mine, 0u, a);
                        keepCorner(cuts, mine, 1u, b);
                        keepCorner(cuts, mine, 2u, c);
                        uint stands = uint(saturate(t.stands) * 63.0 + 0.5);
                        cuts.store(CutUints * mine + CutFlags, (t.openEdges & 7u) | (t.both ? CutBoth : 0u) | voxelGlowCode(t.glow) << 4);
                        cuts.store(CutUints * mine + CutColor, voxelCode(t.color) | stands << 24);
                        cuts.store(CutUints * mine + CutNumber, voxelMix(triangle ^ voxelMix(copy + 1u)));
                    }
                }
                // Every region a triangle without room touches is refused, and those it leaves
                // alone are filled.
                if (refused)
                {
                    regions.join(regionAt(region, RegionRefused), RefusedCuts);
                    continue;
                }
                uint pair;
                if (taken(counts, CountPairs, 1u, batch.load(BatchPairs), pair) == None)
                {
                    regions.join(regionAt(region, RegionRefused), RefusedPairs);
                    continue;
                }
                pairs.store(PairUints * pair, mine);
                pairs.store(PairUints * pair + 1u, region << 9 | brick);
                touched.join(TouchedUints * region + (brick >> 5), 1u << (brick & 31u));
            }
        }
}

// The first uint of each pool's pages that may hold a page let go, so a search for pages passes the
// full ones before it once a batch.
struct PagesFrom
{
    uint blocks;
    uint bricks;
    uint records;
};

// Takes n pages in a row of one kind, or gives none where no row of n is free.
uint takePages<G : IVoxelWrites>(G pages, uint at, uint uints, uint n, inout uint from)
{
    while (from < uints && pages.load(at + from) == ~0u)
        from++;
    uint run = 0u;
    for (uint u = from; u < uints; u++)
    {
        uint bits = pages.load(at + u);
        if (bits == ~0u)
        {
            run = 0u;
            continue;
        }
        for (uint b = 0u; b < 32u; b++)
        {
            run = (bits >> b & 1u) != 0u ? 0u : run + 1u;
            if (run < n)
                continue;
            uint first = 32u * u + b + 1u - n;
            for (uint p = first; p < first + n; p++)
                pages.store(at + (p >> 5), pages.load(at + (p >> 5)) | 1u << (p & 31u));
            return first;
        }
    }
    return None;
}
void givePages<G : IVoxelWrites>(G pages, uint at, uint first, uint n, inout uint from)
{
    if (n == 0u)
        return;
    for (uint p = first; p < first + n; p++)
        pages.store(at + (p >> 5), pages.load(at + (p >> 5)) & ~(1u << (p & 31u)));
    from = min(from, first >> 5);
}
void letEighthGo<B : IVoxelReads, D : IVoxelWrites, G : IVoxelWrites>(B batch, D held, G pages, uint entry, uint eighth,
    inout PagesFrom from)
{
    uint at = HeldUints * entry + 1u + 4u * eighth;
    givePages(pages, batch.load(BatchBrickAt), held.load(at), held.load(at + 1u), from.bricks);
    givePages(pages, batch.load(BatchRecordAt), held.load(at + 2u), held.load(at + 3u), from.records);
    held.store(at + 1u, 0u);
    held.store(at + 3u, 0u);
}
void letRegionGo<B : IVoxelReads, D : IVoxelWrites, G : IVoxelWrites, O : IVoxelWrites>(B batch, D held, G pages, O tops,
    uint entry, inout PagesFrom from)
{
    for (uint e = 0u; e < 8u; e++)
        letEighthGo(batch, held, pages, entry, e, from);
    uint block = held.load(HeldUints * entry) & HeldBlock;
    if (block != 0u)
        givePages(pages, 0u, block - 1u, 1u, from.blocks);
    held.store(HeldUints * entry, 0u);
    tops.store(entry, 0u);
}

// Lets go what the eighths asked for held, and gives each region that something touches a block and
// each of those eighths its bricks. One thread.
public void openVoxelRegions<B : IVoxelReads, R : IVoxelWrites, M : IVoxelReads, D : IVoxelWrites, G : IVoxelWrites,
    O : IVoxelWrites, L : IVoxelWrites>(B batch, R regions, M touched, D held, G pages, O tops, L blocks)
{
    PagesFrom from;
    from.blocks = 0u;
    from.bricks = 0u;
    from.records = 0u;
    // Every page the batch lets go is let go before one is taken, so a pool that holds the batch's
    // regions holds them filled anew.
    uint many = batch.load(BatchRegions);
    for (uint r = 0u; r < many; r++)
    {
        uint entry = regions.load(regionAt(r, RegionEntry)), asked = regions.load(regionAt(r, RegionAsked));
        if ((asked & RegionAnew) != 0u || regions.load(regionAt(r, RegionRefused)) != 0u)
            letRegionGo(batch, held, pages, tops, entry, from);
        for (uint e = 0u; e < 8u; e++)
            if ((asked >> e & 1u) != 0u)
                letEighthGo(batch, held, pages, entry, e, from);
    }
    for (uint r = 0u; r < many; r++)
    {
        uint entry = regions.load(regionAt(r, RegionEntry)), asked = regions.load(regionAt(r, RegionAsked)), refused = 0u;
        uint block = held.load(HeldUints * entry) & HeldBlock, bricks = 0u;
        regions.store(regionAt(r, RegionBlock), None);
        if (regions.load(regionAt(r, RegionRefused)) != 0u)
            continue;
        for (uint e = 0u; e < 8u; e++)
        {
            uint own = 0u;
            for (uint step = 0u; step < 4u; step++)
                own += countbits(touched.load(TouchedUints * r + maskAt(e, step)) & halfOf(e));
            regions.store(eighthAt(r, e, EighthMany), own);
            bricks += own;
        }
        if (block == 0u && bricks == 0u)
            continue;
        if (block == 0u)
        {
            block = takePages(pages, 0u, batch.load(BatchBlockPageUints), 1u, from.blocks) + 1u;
            if (block == 0u)
            {
                regions.store(regionAt(r, RegionRefused), RefusedBlocks);
                letRegionGo(batch, held, pages, tops, entry, from);
                continue;
            }
            held.store(HeldUints * entry, held.load(HeldUints * entry) | block);
            for (uint w = 0u; w < 16u; w++)
                blocks.store(VoxelBlockUints * (block - 1u) + w, 0u);
        }
        for (uint e = 0u; e < 8u && refused == 0u; e++)
        {
            if ((asked >> e & 1u) == 0u)
                continue;
            for (uint step = 0u; step < 4u; step++)
            {
                uint w = maskAt(e, step), at = VoxelBlockUints * (block - 1u) + w;
                blocks.store(at, blocks.load(at) & ~halfOf(e) | touched.load(TouchedUints * r + w) & halfOf(e));
            }
            uint own = regions.load(eighthAt(r, e, EighthMany)), n = (own + PageBricks - 1u) / PageBricks;
            if (own == 0u)
                continue;
            uint first = takePages(pages, batch.load(BatchBrickAt), batch.load(BatchBrickPageUints), n, from.bricks);
            if (first == None)
            {
                refused = RefusedBricks;
                break;
            }
            held.store(HeldUints * entry + 1u + 4u * e, first);
            held.store(HeldUints * entry + 2u + 4u * e, n);
            regions.store(eighthAt(r, e, EighthFirst), first * PageBricks);
        }
        if (refused != 0u)
        {
            regions.store(regionAt(r, RegionRefused), refused);
            letRegionGo(batch, held, pages, tops, entry, from);
            continue;
        }
        regions.store(regionAt(r, RegionBlock), block - 1u);
    }
}

// Whether a row of a region's bricks holds one between two places.
bool rowHolds<L : IVoxelReads>(L blocks, uint block, int y, int z, int x0, int x1)
{
    uint row = blocks.load(VoxelBlockUints * block + uint((y >> 2) + 2 * z)) >> (8 * (y & 3)) & 255u;
    return (row >> x0 & ((2u << (x1 - x0)) - 1u)) != 0u;
}

// Writes the slots of each region, the brick where one stands and how many empty ones lie all round
// an empty one, over the eighths the region held before as well, since a brick that comes or goes
// changes theirs. Goes over 512 threads a region.
public void layVoxelSlots<B : IVoxelReads, R : IVoxelReads, M : IVoxelReads, C : IVoxelAtomics, L : IVoxelWrites, W : IVoxelWrites,
    I : IVoxelWrites>(B batch, R regions, M touched, C counts, L blocks, W bricks, I list, uint thread)
{
    uint r = thread >> 9, b = thread & 511u;
    if (r >= batch.load(BatchRegions))
        return;
    uint block = regions.load(regionAt(r, RegionBlock));
    if (block == None)
        return;
    uint e = eighthOf(b), at = VoxelBlockUints * block + 16u + b;
    if ((regions.load(regionAt(r, RegionAsked)) >> e & 1u) != 0u && (touched.load(TouchedUints * r + (b >> 5)) >> (b & 31u) & 1u) != 0u)
    {
        // The bricks of the eighth before this one, by the bits that are set.
        uint step = b >> 6 & 3u, before = countbits(touched.load(TouchedUints * r + maskAt(e, step)) & halfOf(e) & ((1u << (b & 31u)) - 1u));
        for (uint s = 0u; s < step; s++)
            before += countbits(touched.load(TouchedUints * r + maskAt(e, s)) & halfOf(e));
        uint brick = regions.load(eighthAt(r, e, EighthFirst)) + before;
        blocks.store(at, VoxelStands | brick);
        for (uint k = 0u; k < VoxelBrickUints; k++)
            bricks.store(VoxelBrickUints * brick + k, 0u);
        uint n = counts.add(CountBricks, 1u);
        counts.most(CountBricks + 1u, groupsOf(n + 1u));
        list.store(ListUints * n, brick);
        list.store(ListUints * n + 1u, r | b << 16);
        return;
    }
    if ((blocks.load(VoxelBlockUints * block + (b >> 5)) >> (b & 31u) & 1u) != 0u)
        return;
    int3 q = brickPlace(b);
    int far = 0;
    for (bool held = false; far < 7; far++)
    {
        int d = far + 1;
        int3 lo = max(q - d, 0), hi = min(q + d, 7);
        for (int z = lo.z; z <= hi.z && !held; z++)
            for (int y = lo.y; y <= hi.y && !held; y++)
                held = rowHolds(blocks, block, y, z, lo.x, hi.x);
        if (held)
            break;
    }
    blocks.store(at, uint(far));
}

// A triangle in a brick, its corners in the level's cells, its way, the cells of the brick within
// its box, and the brick's first uint. The cells are gone over column by column along the axis its
// plane faces most, so only those the plane passes are.
struct Columns
{
    float3 a;
    float3 b;
    float3 c;
    float3 n;
    int3 lo;
    int3 hi;
    int axis;
    float plane;
};

int3 placed(int axis, int along, int u, int v)
{
    return axis == 0 ? int3(along, u, v) : axis == 1 ? int3(v, along, u) : int3(u, v, along);
}
int3 turnedBy(int axis, int3 v) { return axis == 0 ? v : axis == 1 ? v.yzx : v.zxy; }
float3 turnedBy(int axis, float3 v) { return axis == 0 ? v : axis == 1 ? v.yzx : v.zxy; }
int widestOf(float3 n)
{
    float3 w = abs(n);
    return w.x > w.y ? (w.x > w.z ? 0 : 2) : (w.y > w.z ? 1 : 2);
}

Columns columnsOf<B : IVoxelReads, R : IVoxelReads, K : IVoxelReads>(B batch, R regions, K cuts, uint cut, uint region, uint brick)
{
    Columns s;
    int many = int(batch.load(BatchSide)) / VoxelRegionCells;
    int3 base = VoxelRegionCells * regionPlace(regions.load(regionAt(region, RegionPlace)), many) + VoxelBrickCells * brickPlace(brick);
    s.a = cutCorner(cuts, cut, 0u);
    s.b = cutCorner(cuts, cut, 1u);
    s.c = cutCorner(cuts, cut, 2u);
    s.n = normalize(cross(s.b - s.a, s.c - s.a));
    s.lo = max(int3(floor(min(s.a, min(s.b, s.c)) - 1e-4)), base);
    s.hi = min(int3(floor(max(s.a, max(s.b, s.c)) + 1e-4)), base + VoxelBrickCells - 1);
    s.axis = widestOf(s.n);
    s.plane = dot(s.n, s.a);
    return s;
}

// The cells of a column a plane passes, its way n and the box's ends turned so x is the column's.
void reachOf(float plane, float3 n, int3 lo, int3 hi, int u, int v, float wide, float more, out int from, out int to)
{
    float middle = (plane - n.y * (float(u) + 0.5) - n.z * (float(v) + 0.5)) / n.x;
    float reach = wide * (abs(n.y) + abs(n.z)) / abs(n.x) + more;
    from = max(lo.x, int(floor(middle - reach)));
    to = min(hi.x, int(floor(middle + reach)));
}

// The first uint of a brick of a batch's region.
uint brickOf<R : IVoxelReads, L : IVoxelReads>(R regions, L blocks, uint region, uint brick)
{
    uint slot = blocks.load(VoxelBlockUints * regions.load(regionAt(region, RegionBlock)) + 16u + brick);
    return VoxelBrickUints * (slot & ~VoxelStands);
}

// Marks the cells each pair's triangle touches. Goes over the pairs.
public void markVoxelCells<B : IVoxelReads, R : IVoxelReads, C : IVoxelReads, K : IVoxelReads, P : IVoxelWrites, L : IVoxelReads,
    W : IVoxelAtomics>(B batch, R regions, C counts, K cuts, P pairs, L blocks, W bricks, uint thread)
{
    if (thread >= within(batch, counts, CountPairs, BatchPairs))
        return;
    uint of = pairs.load(PairUints * thread + 1u), r = of >> 9, many = 0u;
    if (regions.load(regionAt(r, RegionBlock)) == None)
    {
        pairs.store(PairUints * thread + 2u, 0u);
        return;
    }
    Columns s = columnsOf(batch, regions, cuts, pairs.load(PairUints * thread), r, of & 511u);
    uint first = brickOf(regions, blocks, r, of & 511u);
    int3 lo = turnedBy(s.axis, s.lo), hi = turnedBy(s.axis, s.hi);
    float3 n = turnedBy(s.axis, s.n);
    for (int u = lo.y; u <= hi.y; u++)
        for (int v = lo.z; v <= hi.z; v++)
        {
            int from, to;
            reachOf(s.plane, n, lo, hi, u, v, 0.5, 1e-3, from, to);
            for (int k = from; k <= to; k++)
            {
                int3 q = placed(s.axis, k, u, v);
                float3 m = float3(q) + 0.5;
                if (!enters(s.a - m, s.b - m, s.c - m, 0.5) || !touches(s.a - m, s.b - m, s.c - m, s.n, 0.5001))
                    continue;
                uint code = voxelCodeOf(q);
                bricks.join(first + (code >> 5), 1u << (code & 31u));
                many++;
            }
        }
    pairs.store(PairUints * thread + 2u, many);
}

// Gives the cells of each brick their places among the batch's. Goes over the bricks.
public void rankVoxelCells<B : IVoxelReads, R : IVoxelAtomics, C : IVoxelAtomics, I : IVoxelReads, W : IVoxelWrites,
    S : IVoxelWrites>(B batch, R regions, C counts, I list, W bricks, S cells, uint thread)
{
    if (thread >= counts.load(CountBricks))
        return;
    uint brick = list.load(ListUints * thread), of = list.load(ListUints * thread + 1u), first = VoxelBrickUints * brick, many = 0u, base;
    for (uint g = 0u; g < 8u; g++)
    {
        uint at = first + VoxelBefore + (g >> 1);
        bricks.store(at, bricks.load(at) | many << (16u * (g & 1u)));
        many += countbits(bricks.load(first + 2u * g)) + countbits(bricks.load(first + 2u * g + 1u));
    }
    uint pool = batch.load(BatchCells);
    if (taken(counts, CountCells, many, pool, base) == None)
    {
        // The places before the pool's end hold no cell.
        for (uint at = base; at < pool; at++)
            cells.store(CellUints * at + CellWhere, None);
        regions.join(regionAt(of & 0xFFFFu, RegionRefused), RefusedCells);
        return;
    }
    bricks.store(first + VoxelRecordAt, base);
    uint at = CellUints * base;
    for (uint w = 0u; w < 16u; w++)
        for (uint left = bricks.load(first + w); left != 0u; left &= left - 1u)
        {
            cells.store(at + CellWhere, brick << 9 | 32u * w + firstbitlow(left));
            cells.store(at + CellRegion, of);
            cells.store(at + CellGlow, 0u);
            cells.store(at + CellGlowSecond, 0u);
            at += CellUints;
        }
}

// Starts each cell's sums at 0, all but its last four uints, which rankVoxelCells wrote. Goes over
// the cells.
public void wipeVoxelCells<B : IVoxelReads, C : IVoxelReads, S : IVoxelRows>(B batch, C counts, S cells, uint thread)
{
    if (thread >= within(batch, counts, CountCells, BatchCells))
        return;
    for (uint k = 0u; k < CellWhere / 4u; k++)
        cells.clear(CellUints / 4u * thread + k);
}

// Writes the piece of each pair's triangle in each cell it touches, and adds its area to the
// cell's. Goes over the pairs.
public void splitVoxelPieces<B : IVoxelReads, R : IVoxelAtomics, C : IVoxelAtomics, K : IVoxelReads, P : IVoxelReads,
    L : IVoxelReads, W : IVoxelReads, Q : IVoxelWrites, S : IVoxelAtomics>(B batch, R regions, C counts, K cuts, P pairs,
    L blocks, W bricks, Q pieces, S cells, uint thread)
{
    if (thread >= within(batch, counts, CountPairs, BatchPairs))
        return;
    uint many = pairs.load(PairUints * thread + 2u), cut = pairs.load(PairUints * thread), of = pairs.load(PairUints * thread + 1u);
    uint r = of >> 9, at, pool = batch.load(BatchPieces);
    if (many == 0u || regions.load(regionAt(r, RegionRefused)) != 0u)
        return;
    if (taken(counts, CountPieces, many, pool, at) == None)
    {
        for (; at < pool; at++)
            pieces.store(PieceUints * at, None);
        regions.join(regionAt(r, RegionRefused), RefusedPieces);
        return;
    }
    Columns s = columnsOf(batch, regions, cuts, cut, r, of & 511u);
    uint first = brickOf(regions, blocks, r, of & 511u), base = bricks.load(first + VoxelRecordAt);
    uint flags = cuts.load(CutUints * cut + CutFlags), number = cuts.load(CutUints * cut + CutNumber);
    uint way = fineBits(s.n), coarse = voxelWayBits(s.n), end = at + many;
    bool both = (flags & CutBoth) != 0u;
    int3 lo = turnedBy(s.axis, s.lo), hi = turnedBy(s.axis, s.hi);
    float3 n = turnedBy(s.axis, s.n);
    for (int u = lo.y; u <= hi.y; u++)
        for (int v = lo.z; v <= hi.z; v++)
        {
            int from, to;
            reachOf(s.plane, n, lo, hi, u, v, 0.5, 1e-3, from, to);
            for (int k = from; k <= to; k++)
            {
                int3 q = placed(s.axis, k, u, v);
                float3 m = float3(q) + 0.5, a = s.a - m, b = s.b - m, c = s.c - m, middle;
                if (!enters(a, b, c, 0.5) || !touches(a, b, c, s.n, 0.5001))
                    continue;
                uint code = voxelCodeOf(q), g = code >> 6;
                uint2 below = voxelBelow(code & 63u);
                uint cell = base + (bricks.load(first + VoxelBefore + (g >> 1)) >> (16u * (g & 1u)) & 0xFFFFu)
                    + countbits(bricks.load(first + 2u * g) & below.x) + countbits(bricks.load(first + 2u * g + 1u) & below.y);
                float share = areaIn(a, b, c, s.n, middle);
                uint area = max(wholeOf(share * AreaUnit, voxelChance(voxelMix(number + code))), LeastArea);
                uint3 p = uint3(floor((middle + 0.5) * 1023.0 + 0.5));
                pieces.store(PieceUints * at, cell);
                pieces.store(PieceUints * at + 1u, area);
                pieces.store(PieceUints * at + 2u, way);
                pieces.store(PieceUints * at + 3u, p.x | p.y << 10 | p.z << 20 | (both ? PieceBoth : 0u));
                pieces.store(PieceUints * at + 4u, cut);
                at++;
                cells.add(CellUints * cell + CellWhole, area);
                cells.most(CellUints * cell + CellFirst, rankOf(area, both, coarse));
                if ((flags & 1u) != 0u && passes(a, b) || (flags & 2u) != 0u && passes(b, c) || (flags & 4u) != 0u && passes(c, a))
                    cells.join(CellUints * cell + CellFlags, FlagRim);
            }
        }
}

// Whether a way is one with a plane's, and by which sign.
bool onePlane(float3 n, bool both, float3 plane, uint rank, out float sign)
{
    float d = dot(n, plane);
    sign = both && (rank >> 16 & 1u) != 0u && d < 0.0 ? -1.0 : 1.0;
    return d * sign >= OnePlane;
}
float3 signedAt<S : IVoxelReads>(S cells, uint at)
{
    return float3(float(int(cells.load(at))), float(int(cells.load(at + 1u))), float(int(cells.load(at + 2u))));
}

// The mean way of a plane's pieces, or its greatest piece's where they cancel.
float3 meanWay<S : IVoxelReads>(S cells, uint plane)
{
    float3 s = signedAt(cells, plane + PlaneWay);
    float l = length(s);
    return l > 0.0 ? s / l : voxelWayOf(cells.load(plane) & 0xFFFFu);
}

// Whether enough of a cell's area is left for one more plane.
bool leavesArea<S : IVoxelReads>(S cells, uint cell, uint area)
{
    uint whole = cells.load(cell + CellWhole);
    return whole > area && float(whole - area) > PlaneShare * float(whole);
}

struct Piece
{
    uint cell;
    uint area;
    uint rank;
    uint cut;
    float3 n;
    float3 middle;
    bool both;
    bool taken;
    float chance;
};
Piece pieceOf<K : IVoxelReads, Q : IVoxelReads>(K cuts, Q pieces, uint i)
{
    Piece p;
    uint w = pieces.load(PieceUints * i + 3u);
    p.cell = CellUints * pieces.load(PieceUints * i);
    p.area = pieces.load(PieceUints * i + 1u);
    p.n = fineWay(pieces.load(PieceUints * i + 2u));
    p.both = (w & PieceBoth) != 0u;
    p.taken = (w & PieceTaken) != 0u;
    p.rank = rankOf(p.area, p.both, voxelWayBits(p.n));
    p.middle = float3(float(w & 1023u), float(w >> 10 & 1023u), float(w >> 20 & 1023u)) / 1023.0 - 0.5;
    p.cut = pieces.load(PieceUints * i + 4u);
    p.chance = voxelChance(voxelMix(cuts.load(CutUints * p.cut + CutNumber) ^ 0x5bd1e995u));
    return p;
}

// Whether a thread's place holds no piece.
bool noPiece<B : IVoxelReads, C : IVoxelReads, Q : IVoxelReads>(B batch, C counts, Q pieces, uint i)
{
    return i >= within(batch, counts, CountPieces, BatchPieces) || pieces.load(PieceUints * i) == None;
}

void addThree<S : IVoxelAtomics>(S cells, uint at, float3 v, float chance)
{
    cells.add(at, wholeOf(v.x, chance));
    cells.add(at + 1u, wholeOf(v.y, chance));
    cells.add(at + 2u, wholeOf(v.z, chance));
}

// Adds a piece's way to those of a plane of its cell where it is one with the plane's greatest.
void turnTo<S : IVoxelAtomics>(S cells, Piece p, uint plane)
{
    uint rank = cells.load(plane);
    float sign;
    if (onePlane(p.n, p.both, voxelWayOf(rank & 0xFFFFu), rank, sign) || p.rank == rank)
        addThree(cells, plane + PlaneWay, p.n * (sign * float(p.area)), p.chance);
}

// The light a piece sends of its own is summed as whole numbers of area 1 over 1,024, since a
// lamp's is thousands of times its color.
static const float GlowUnit = 1.0 / 4096.0;

// Adds a piece to a plane of its cell where it is one with the plane's mean way.
bool joinTo<K : IVoxelReads, S : IVoxelAtomics>(K cuts, S cells, Piece p, uint plane, bool second)
{
    uint rank = cells.load(plane);
    float sign;
    if (!onePlane(p.n, p.both, meanWay(cells, plane), rank, sign) && p.rank != rank)
        return false;
    uint color = cuts.load(CutUints * p.cut + CutColor), glow = cuts.load(CutUints * p.cut + CutFlags) >> 4 & 255u;
    float area = float(p.area);
    cells.add(plane + PlaneArea, p.area);
    cells.add(p.cell + (second ? CellStandSecond : CellStand), wholeOf(area * (float(color >> 24 & 63u) / 63.0), p.chance));
    addThree(cells, plane + PlaneMiddle, p.middle * area, p.chance);
    addThree(cells, plane + PlaneColor, voxelLinear(color) * area, p.chance);
    if (glow != 0u)
        cells.add(p.cell + (second ? CellGlowSecond : CellGlow), wholeOf(voxelGlowOf(glow) * area * GlowUnit, p.chance));
    if (p.both)
        cells.join(p.cell + CellFlags, second ? FlagBothSecond : FlagBoth);
    return true;
}

// Finds the mean way of the faces that are one with a cell's greatest. Goes over the pieces, as the
// three passes after it do.
public void turnVoxelFirst<B : IVoxelReads, C : IVoxelReads, K : IVoxelReads, Q : IVoxelReads, S : IVoxelAtomics>(B batch,
    C counts, K cuts, Q pieces, S cells, uint thread)
{
    if (noPiece(batch, counts, pieces, thread))
        return;
    Piece p = pieceOf(cuts, pieces, thread);
    turnTo(cells, p, p.cell + CellFirst);
}

// Adds the pieces that are one with that way to the first plane, and finds the greatest of the
// rest.
public void joinVoxelFirst<B : IVoxelReads, C : IVoxelReads, K : IVoxelReads, Q : IVoxelWrites, S : IVoxelAtomics>(B batch,
    C counts, K cuts, Q pieces, S cells, uint thread)
{
    if (noPiece(batch, counts, pieces, thread))
        return;
    Piece p = pieceOf(cuts, pieces, thread);
    uint at = PieceUints * thread + 3u;
    if (joinTo(cuts, cells, p, p.cell + CellFirst, false))
        pieces.store(at, pieces.load(at) | PieceTaken);
    else
        cells.most(p.cell + CellSecond, p.rank);
}

// The second plane's mean way, as turnVoxelFirst, from the pieces the first did not take.
public void turnVoxelSecond<B : IVoxelReads, C : IVoxelReads, K : IVoxelReads, Q : IVoxelReads, S : IVoxelAtomics>(B batch,
    C counts, K cuts, Q pieces, S cells, uint thread)
{
    if (noPiece(batch, counts, pieces, thread))
        return;
    Piece p = pieceOf(cuts, pieces, thread);
    if (!p.taken && leavesArea(cells, p.cell, cells.load(p.cell + CellFirst + PlaneArea)))
        turnTo(cells, p, p.cell + CellSecond);
}

// Adds the pieces that are one with the second plane's way to it.
public void joinVoxelSecond<B : IVoxelReads, C : IVoxelReads, K : IVoxelReads, Q : IVoxelReads, S : IVoxelAtomics>(B batch,
    C counts, K cuts, Q pieces, S cells, uint thread)
{
    if (noPiece(batch, counts, pieces, thread))
        return;
    Piece p = pieceOf(cuts, pieces, thread);
    if (!p.taken && leavesArea(cells, p.cell, cells.load(p.cell + CellFirst + PlaneArea)))
        joinTo(cuts, cells, p, p.cell + CellSecond, true);
}

// How many planes a cell keeps, 3 for a full one.
uint planesOf<S : IVoxelReads>(S cells, uint cell)
{
    uint first = cells.load(cell + CellFirst + PlaneArea);
    if (cells.load(cell + CellSecond) == 0u || !leavesArea(cells, cell, first))
        return 1u;
    return leavesArea(cells, cell, first + cells.load(cell + CellSecond + PlaneArea)) ? 3u : 2u;
}

// Says whether a cell keeps one plane, two, or is full, and counts its records. Goes over the
// cells.
public void settleVoxelCells<B : IVoxelReads, R : IVoxelAtomics, C : IVoxelAtomics, S : IVoxelWrites, W : IVoxelAtomics,
    F : IVoxelWrites>(B batch, R regions, C counts, S cells, W bricks, F fulls, uint thread)
{
    uint cell = CellUints * thread;
    if (thread >= within(batch, counts, CountCells, BatchCells) || cells.load(cell + CellWhere) == None)
        return;
    uint of = cells.load(cell + CellRegion), r = of & 0xFFFFu, where = cells.load(cell + CellWhere), code = where & 511u;
    if (regions.load(regionAt(r, RegionRefused)) != 0u)
        return;
    uint planes = planesOf(cells, cell), n;
    regions.add(eighthAt(r, eighthOf(of >> 16), EighthRecords), planes > 1u ? 2u : 1u);
    if (planes > 1u)
        bricks.join(VoxelBrickUints * (where >> 9) + VoxelSeconds + (code >> 5), 1u << (code & 31u));
    if (planes < 3u)
        return;
    if (taken(counts, CountFulls, 1u, batch.load(BatchFulls), n) == None)
    {
        regions.join(regionAt(r, RegionRefused), RefusedFulls);
        return;
    }
    cells.store(cell + CellFull, n + 1u);
    for (uint k = 0u; k < FullUints; k++)
        fulls.store(FullUints * n + k, k == FullCell ? thread : 0u);
}

// Lists the pieces of full cells, a few of a hundred, so the pass that cuts them into parts goes
// over those alone. Goes over the pieces.
public void pickVoxelPieces<B : IVoxelReads, C : IVoxelAtomics, Q : IVoxelReads, S : IVoxelReads, X : IVoxelWrites>(B batch,
    C counts, Q pieces, S cells, X picked, uint thread)
{
    if (noPiece(batch, counts, pieces, thread) || cells.load(CellUints * pieces.load(PieceUints * thread) + CellFull) == 0u)
        return;
    uint n = counts.add(CountPicked, 1u);
    counts.most(CountPicked + 1u, groupsOf(n + 1u));
    picked.store(n, thread);
}

// Twice the area of the triangle a, b and p seen along an axis, less than 0 where they turn the
// other way.
float turnOf(float2 a, float2 b, float2 p) { return (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x); }

// The bits of the lines along x, one a part of a side, that meet the triangle inside the cell,
// whose corners are 0 and 1.
uint2 linesMet(float3 a, float3 b, float3 c)
{
    float many = float(FullParts), whole = turnOf(a.yz, b.yz, c.yz);
    uint2 met = uint2(0u);
    if (abs(whole) < 1e-9)
        return met;
    float2 lo = min(a.yz, min(b.yz, c.yz)), hi = max(a.yz, max(b.yz, c.yz));
    int2 from = max(int2(ceil(lo * many - 0.5 - 1e-3)), 0), to = min(int2(floor(hi * many - 0.5 + 1e-3)), FullParts - 1);
    for (int j = from.y; j <= to.y; j++)
        for (int i = from.x; i <= to.x; i++)
        {
            float2 p = (float2(float(i), float(j)) + 0.5) / many;
            float u = turnOf(p, c.yz, a.yz) / whole, v = turnOf(a.yz, b.yz, p) / whole, h = a.x + u * (b.x - a.x) + v * (c.x - a.x);
            if (u < 0.0 || v < 0.0 || u + v > 1.0 || h < 0.0 || h > 1.0)
                continue;
            int line = i + FullParts * j;
            if (line < 32)
                met.x |= 1u << line;
            else
                met.y |= 1u << (line - 32);
        }
    return met;
}

// The lines of those met that a piece cut out of a picture stops, each by a chance of its own.
uint2 linesKept(uint2 met, uint stands, uint seed)
{
    uint2 kept = uint2(0u);
    for (uint line = 0u; line < 64u; line++)
    {
        uint2 bit = line < 32u ? uint2(1u << line, 0u) : uint2(0u, 1u << (line - 32u));
        if (any((met & bit) != 0u) && voxelChance(voxelMix(seed ^ (line + 1u) * 0x2545F491u)) * 63.0 < float(stands))
            kept |= bit;
    }
    return kept;
}

// Cuts the pieces of full cells by the cell's parts, 8 a side. Each piece joins the lines along
// each axis it stops and the parts it shuts, and votes on the parts beside those, for one before
// its face and against one behind it. Goes over the pieces pickVoxelPieces listed.
public void shutVoxelParts<B : IVoxelReads, R : IVoxelReads, C : IVoxelReads, K : IVoxelReads, Q : IVoxelReads, S : IVoxelReads,
    X : IVoxelReads, F : IVoxelAtomics>(B batch, R regions, C counts, K cuts, Q pieces, S cells, X picked, F fulls, uint thread)
{
    if (thread >= counts.load(CountPicked))
        return;
    uint piece = PieceUints * picked.load(thread), cell = CellUints * pieces.load(piece), cut = pieces.load(piece + 4u);
    uint at = FullUints * (cells.load(cell + CellFull) - 1u), of = cells.load(cell + CellRegion), r = of & 0xFFFFu, code = cells.load(cell + CellWhere);
    int many = int(batch.load(BatchSide)) / VoxelRegionCells;
    // The cell's corner, from its region's, its brick's and its own place.
    int3 own = int3(code >> 6 & 1u, code >> 7 & 1u, code >> 8 & 1u) * 4 + int3(code >> 3 & 1u, code >> 4 & 1u, code >> 5 & 1u) * 2
        + int3(code & 1u, code >> 1 & 1u, code >> 2 & 1u);
    float3 corner = float3(VoxelRegionCells * regionPlace(regions.load(regionAt(r, RegionPlace)), many) + VoxelBrickCells * brickPlace(of >> 16) + own);
    float3 a = cutCorner(cuts, cut, 0u), b = cutCorner(cuts, cut, 1u), c = cutCorner(cuts, cut, 2u), n = normalize(cross(b - a, c - a));
    a -= corner;
    b -= corner;
    c -= corner;
    uint2 x = linesMet(a, b, c), y = linesMet(a.yzx, b.yzx, c.yzx), z = linesMet(a.zxy, b.zxy, c.zxy);
    uint stands = cuts.load(CutUints * cut + CutColor) >> 24 & 63u;
    if (stands < 63u)
    {
        uint number = cuts.load(CutUints * cut + CutNumber);
        x = linesKept(x, stands, number);
        y = linesKept(y, stands, number ^ 0x9E3779B9u);
        z = linesKept(z, stands, number ^ 0x85EBCA6Bu);
    }
    fulls.join(at, x.x);
    fulls.join(at + 1u, x.y);
    fulls.join(at + 2u, y.x);
    fulls.join(at + 3u, y.y);
    fulls.join(at + 4u, z.x);
    fulls.join(at + 5u, z.y);
    bool both = (cuts.load(CutUints * cut + CutFlags) & CutBoth) != 0u;
    if (both || stands < 63u)
        fulls.join(at + FullOther, 1u);
    // A piece cut out of a picture shuts no part, since light passes where the picture is cut away.
    if (stands < 63u || batch.load(levelAt(regions.load(regionAt(r, RegionLevel)), LevelSolid)) != 0u)
        return;
    Piece p = pieceOf(cuts, pieces, picked.load(thread));
    addThree(fulls, at + FullWay, p.n * float(p.area), p.chance);
    fulls.add(at + FullOff, wholeOf(dot(p.n, p.middle) * float(p.area), p.chance));
    a *= float(FullParts);
    b *= float(FullParts);
    c *= float(FullParts);
    int axis = widestOf(n);
    int3 lo = turnedBy(axis, clamp(int3(floor(min(a, min(b, c)) - 1e-3)), 0, FullParts - 1));
    int3 hi = turnedBy(axis, clamp(int3(floor(max(a, max(b, c)) + 1e-3)), 0, FullParts - 1));
    float3 turned = turnedBy(axis, n);
    float plane = dot(n, a);
    for (int u = lo.y; u <= hi.y; u++)
        for (int v = lo.z; v <= hi.z; v++)
        {
            int from, to;
            reachOf(plane, turned, lo, hi, u, v, 0.501, 2e-3, from, to);
            for (int k = from; k <= to; k++)
            {
                int3 place = placed(axis, k, u, v);
                float3 m = float3(place) + 0.5;
                if (!touches(a - m, b - m, c - m, n, 0.501))
                    continue;
                uint part = uint(place.x + FullParts * (place.y + FullParts * place.z));
                fulls.join(at + FullShut + (part >> 5), 1u << (part & 31u));
                if (both)
                    continue;
                for (int s = -2; s <= 2; s++)
                {
                    int3 q = int3(floor(m + n * float(s)));
                    if (s == 0 || any(q < 0) || any(q >= FullParts))
                        continue;
                    // The upper of a uint's two sums holds one less where the lower is below 0.
                    uint to = uint(q.x + FullParts * (q.y + FullParts * q.z));
                    fulls.add(at + FullVotes + (to >> 1), (s > 0 ? 1u : ~0u) << (16u * (to & 1u)));
                }
            }
        }
}

// The parts of a cell as bits, 8 a side, two steps along z in each uint4 and half a step in a uint.
struct Parts
{
    uint4 a;
    uint4 b;
    uint4 c;
    uint4 d;
};
bool anyOf(Parts p) { return any((p.a | p.b | p.c | p.d) != 0u); }
uint countOf(Parts p)
{
    uint4 n = countbits(p.a) + countbits(p.b) + countbits(p.c) + countbits(p.d);
    return n.x + n.y + n.z + n.w;
}

// The parts of two steps along z and those beside them, along x and y within a uint, along y into
// the uint beside it, and along z into the other step and the steps before and after.
uint4 grown(uint4 v, uint4 before, uint4 after)
{
    uint4 beside = (v & 0x7F7F7F7Fu) << 1 | (v & 0xFEFEFEFEu) >> 1 | v << 8 | v >> 8;
    uint4 across = uint4(v.y << 24, v.x >> 24, v.w << 24, v.z >> 24);
    return v | beside | across | v.zwxy | uint4(before.zw, after.xy);
}
// The open parts beside those of v, each uint4 grown from the one before it as grown, by which a
// space takes an eighth fewer steps.
Parts grownIn(Parts v, Parts open)
{
    Parts now;
    now.a = grown(v.a, uint4(0u), v.b) & open.a;
    now.b = grown(v.b, now.a, v.c) & open.b;
    now.c = grown(v.c, now.b, v.d) & open.c;
    now.d = grown(v.d, now.c, uint4(0u)) & open.d;
    return now;
}

// The lowest bit of the first uint that holds one.
uint4 lowest(uint4 v)
{
    uint4 bit = v & (~v + 1u);
    return v.x != 0u ? uint4(bit.x, 0u, 0u, 0u) : v.y != 0u ? uint4(0u, bit.y, 0u, 0u) : v.z != 0u ? uint4(0u, 0u, bit.z, 0u) : uint4(0u, 0u, 0u, bit.w);
}
Parts lowestOf(Parts p)
{
    Parts one;
    bool a = any(p.a != 0u), b = any(p.b != 0u), c = any(p.c != 0u);
    one.a = a ? lowest(p.a) : uint4(0u);
    one.b = !a && b ? lowest(p.b) : uint4(0u);
    one.c = !a && !b && c ? lowest(p.c) : uint4(0u);
    one.d = !a && !b && !c ? lowest(p.d) : uint4(0u);
    return one;
}

// The sides of the cell the parts lie at, two bits an axis.
uint sidesOf(Parts p)
{
    uint4 all = p.a | p.b | p.c | p.d;
    uint each = all.x | all.y | all.z | all.w;
    uint sides = ((each & 0x01010101u) != 0u ? 1u : 0u) | ((each & 0x80808080u) != 0u ? 2u : 0u);
    sides |= ((all.x | all.z) & 0xFFu) != 0u ? 4u : 0u;
    sides |= ((all.y | all.w) & 0xFF000000u) != 0u ? 8u : 0u;
    return sides | ((p.a.x | p.a.y) != 0u ? 16u : 0u) | ((p.d.z | p.d.w) != 0u ? 32u : 0u);
}

// The votes on the parts of a uint, whose sums start at an index.
int votesOf<F : IVoxelReads>(F fulls, uint at, uint parts)
{
    int votes = 0;
    for (uint left = parts; left != 0u; left &= left - 1u)
    {
        uint part = firstbitlow(left), sums = fulls.load(at + (part >> 1));
        int low = int(sums << 16) >> 16;
        votes += (part & 1u) == 0u ? low : int(sums - uint(low)) >> 16;
    }
    return votes;
}
int votesOf<F : IVoxelReads>(F fulls, uint at, uint4 parts)
{
    return votesOf(fulls, at, parts.x) + votesOf(fulls, at + 16u, parts.y) + votesOf(fulls, at + 32u, parts.z) + votesOf(fulls, at + 48u, parts.w);
}
uint4 shutAt<F : IVoxelReads>(F fulls, uint at) { return uint4(fulls.load(at), fulls.load(at + 1u), fulls.load(at + 2u), fulls.load(at + 3u)); }

// The one plane a full cell holds where its other faces cancel, or 0 where it holds more. The sides
// of two slabs that touch lie on one another and look opposite ways, so in the sum of the faces'
// ways by their areas the front alone is left, and no ray comes to the sides behind it. The front
// has to cover its whole cut through the cell, and no face may stand before it, since a sheet of
// two faces cancels too.
uint frontOf<F : IVoxelReads>(F fulls, uint at)
{
    float3 way = signedAt(fulls, at + FullWay) / AreaUnit;
    float area = length(way);
    if (fulls.load(at + FullOther) != 0u || area < LeastFront)
        return 0u;
    float3 n = way / area;
    float off = float(int(fulls.load(at + FullOff))) / AreaUnit / area;
    if (abs(off) >= VoxelFarthest || abs(area - planeIn(n, n * off)) > PlaneShare * area)
        return 0u;
    // How far a part of the cell reaches from its middle along the front's way.
    float reach = (abs(n.x) + abs(n.y) + abs(n.z)) * 0.5 / float(FullParts);
    for (uint part = 0u; part < 512u; part++)
    {
        float3 m = (float3(float(part & 7u), float(part >> 3 & 7u), float(part >> 6)) + 0.5) / float(FullParts) - 0.5;
        float away = dot(n, m) - off;
        bool shut = (fulls.load(at + FullShut + (part >> 5)) >> (part & 31u) & 1u) != 0u;
        if (shut ? away > reach + 1.0 / 64.0 : abs(away) < 0.75 * reach)
            return 0u;
    }
    return voxelWayBits(n) | uint((off / VoxelFarthest * 0.5 + 0.5) * 126.0 + 0.5) << 16 | 63u << 26;
}

// Finds the plane that stands for a full cell where one does, and for each other a full cell's
// shares, whether its open parts are one space, and which of the cell's sides
// that space reaches. A space behind faces of one side that takes under a quarter of the cell is
// the hollow of a thin thing and does not count. The space is grown in the thread's own vectors,
// since the longest thread of the pass is one whose space winds, and reads of the buffer at each
// step would make it longer. Goes over the full cells.
public void closeVoxelCells<B : IVoxelReads, R : IVoxelReads, C : IVoxelReads, S : IVoxelReads, F : IVoxelWrites>(B batch,
    R regions, C counts, S cells, F fulls, uint thread)
{
    if (thread >= within(batch, counts, CountFulls, BatchFulls))
        return;
    uint at = FullUints * thread, packed = 0u, spaces = 0u, sides = 0u;
    for (uint axis = 0u; axis < 3u; axis++)
    {
        uint lines = countbits(fulls.load(at + 2u * axis)) + countbits(fulls.load(at + 2u * axis + 1u));
        packed |= uint(floor(float(lines) / float(FullParts * FullParts) * 63.0 + 0.5)) << (6u * axis);
    }
    uint r = cells.load(CellUints * fulls.load(at + FullCell) + CellRegion) & 0xFFFFu;
    Parts open, left;
    open.a = ~shutAt(fulls, at + FullShut);
    open.b = ~shutAt(fulls, at + FullShut + 4u);
    open.c = ~shutAt(fulls, at + FullShut + 8u);
    open.d = ~shutAt(fulls, at + FullShut + 12u);
    left = open;
    bool solid = batch.load(levelAt(regions.load(regionAt(r, RegionLevel)), LevelSolid)) != 0u;
    uint front = solid ? 0u : frontOf(fulls, at);
    if (front != 0u)
    {
        fulls.store(at, front);
        return;
    }
    while (!solid && spaces < 2u && anyOf(left))
    {
        Parts now = lowestOf(left);
        for (bool grew = true; grew;)
        {
            Parts next = grownIn(now, open);
            grew = any(next.a != now.a) || any(next.b != now.b) || any(next.c != now.c) || any(next.d != now.d);
            now = next;
        }
        left.a &= ~now.a;
        left.b &= ~now.b;
        left.c &= ~now.c;
        left.d &= ~now.d;
        uint reached = sidesOf(now);
        if (reached == 0u)
            continue;
        if (countOf(now) * 4u < uint(FullParts * FullParts * FullParts))
        {
            uint votes = at + FullVotes;
            if (votesOf(fulls, votes, now.a) + votesOf(fulls, votes + 64u, now.b) + votesOf(fulls, votes + 128u, now.c)
                + votesOf(fulls, votes + 192u, now.d) < 0)
                continue;
        }
        spaces++;
        sides = reached;
    }
    fulls.store(at, packed | VoxelFull | (spaces == 1u ? sides << 18 : VoxelShut));
}

// Gives each eighth the pages its records need, and puts each region whose eighths are all in where
// rays find it. One thread.
public void seatVoxelRegions<B : IVoxelReads, R : IVoxelWrites, D : IVoxelWrites, G : IVoxelWrites, O : IVoxelWrites>(B batch,
    R regions, D held, G pages, O tops)
{
    PagesFrom from;
    from.blocks = 0u;
    from.bricks = 0u;
    from.records = 0u;
    uint many = batch.load(BatchRegions);
    // What a pool of the batch refused is let go before a page of records is taken.
    for (uint r = 0u; r < many; r++)
        if (regions.load(regionAt(r, RegionRefused)) != 0u)
            letRegionGo(batch, held, pages, tops, regions.load(regionAt(r, RegionEntry)), from);
    for (uint r = 0u; r < many; r++)
    {
        uint entry = regions.load(regionAt(r, RegionEntry)), asked = regions.load(regionAt(r, RegionAsked)) & 255u;
        if (regions.load(regionAt(r, RegionRefused)) != 0u)
            continue;
        uint bricks = 0u;
        bool refused = false;
        for (uint e = 0u; e < 8u && !refused; e++)
        {
            uint at = HeldUints * entry + 1u + 4u * e, records = regions.load(eighthAt(r, e, EighthRecords));
            regions.store(eighthAt(r, e, EighthGiven), 0u);
            bricks += held.load(at + 1u);
            if ((asked >> e & 1u) == 0u || records == 0u)
                continue;
            uint n = (records + PageRecords - 1u) / PageRecords;
            uint first = takePages(pages, batch.load(BatchRecordAt), batch.load(BatchRecordPageUints), n, from.records);
            refused = first == None;
            if (refused)
                break;
            held.store(at + 2u, first);
            held.store(at + 3u, n);
            regions.store(eighthAt(r, e, EighthRecord), first * PageRecords);
        }
        if (refused)
        {
            regions.store(regionAt(r, RegionRefused), RefusedRecords);
            letRegionGo(batch, held, pages, tops, entry, from);
            continue;
        }
        uint row = held.load(HeldUints * entry) | asked << 24, block = row & HeldBlock;
        if (block != 0u && bricks == 0u)
        {
            givePages(pages, 0u, block - 1u, 1u, from.blocks);
            row &= ~HeldBlock;
            block = 0u;
        }
        held.store(HeldUints * entry, row);
        tops.store(entry, block != 0u && row >> 24 == 255u ? VoxelStands | (block - 1u) : 0u);
    }
}

// Gives each brick its records among those of its eighth, and counts those before each of its
// blocks of 4 cells a side. Goes over the bricks.
public void shareVoxelRecords<R : IVoxelAtomics, C : IVoxelReads, I : IVoxelReads, W : IVoxelWrites>(R regions, C counts,
    I list, W bricks, uint thread)
{
    if (thread >= counts.load(CountBricks))
        return;
    uint first = VoxelBrickUints * list.load(ListUints * thread), of = list.load(ListUints * thread + 1u), r = of & 0xFFFFu, e = eighthOf(of >> 16), many = 0u;
    if (regions.load(regionAt(r, RegionRefused)) != 0u)
        return;
    for (uint g = 0u; g < 8u; g++)
    {
        uint at = first + VoxelBefore + (g >> 1);
        bricks.store(at, (g & 1u) == 0u ? many : bricks.load(at) & 0xFFFFu | many << 16);
        many += countbits(bricks.load(first + 2u * g)) + countbits(bricks.load(first + 2u * g + 1u));
        many += countbits(bricks.load(first + VoxelSeconds + 2u * g)) + countbits(bricks.load(first + VoxelSeconds + 1u + 2u * g));
    }
    bricks.store(first + VoxelRecordAt, regions.load(eighthAt(r, e, EighthRecord)) + regions.add(eighthAt(r, e, EighthGiven), many));
}

uint3 threeAt<S : IVoxelReads>(S cells, uint at) { return uint3(cells.load(at), cells.load(at + 1u), cells.load(at + 2u)); }

// A record's second uint, from the sums of the colors, the area and the sum of the light its faces
// send of their own.
uint colorOf(uint3 sum, uint area, uint glow)
{
    float whole = float(max(area, 1u));
    return voxelCode(float3(sum) / whole) | voxelGlowCode(float(glow) / (whole * GlowUnit)) << 24;
}

// Writes the records of each cell. Goes over the cells.
public void writeVoxelRecords<B : IVoxelReads, R : IVoxelReads, C : IVoxelReads, S : IVoxelReads, F : IVoxelReads, W : IVoxelReads,
    V : IVoxelWrites>(B batch, R regions, C counts, S cells, F fulls, W bricks, V records, uint thread)
{
    uint cell = CellUints * thread;
    if (thread >= within(batch, counts, CountCells, BatchCells) || cells.load(cell + CellWhere) == None)
        return;
    if (regions.load(regionAt(cells.load(cell + CellRegion) & 0xFFFFu, RegionRefused)) != 0u)
        return;
    uint where = cells.load(cell + CellWhere), first = VoxelBrickUints * (where >> 9), code = where & 511u, g = code >> 6;
    uint2 below = voxelBelow(code & 63u);
    uint at = bricks.load(first + VoxelRecordAt) + (bricks.load(first + VoxelBefore + (g >> 1)) >> (16u * (g & 1u)) & 0xFFFFu);
    at += countbits(bricks.load(first + 2u * g) & below.x) + countbits(bricks.load(first + 2u * g + 1u) & below.y);
    at += countbits(bricks.load(first + VoxelSeconds + 2u * g) & below.x) + countbits(bricks.load(first + VoxelSeconds + 1u + 2u * g) & below.y);
    at *= VoxelRecordUints;
    uint planes = planesOf(cells, cell), area1 = cells.load(cell + CellFirst + PlaneArea), area2 = cells.load(cell + CellSecond + PlaneArea);
    uint glow1 = cells.load(cell + CellGlow), glow2 = cells.load(cell + CellGlowSecond);
    uint3 color1 = threeAt(cells, cell + CellFirst + PlaneColor), color2 = threeAt(cells, cell + CellSecond + PlaneColor);
    if (planes == 3u)
    {
        uint full = fulls.load(FullUints * (cells.load(cell + CellFull) - 1u));
        uint color = colorOf(color1 / 2u + color2 / 2u, area1 / 2u + area2 / 2u, glow1 / 2u + glow2 / 2u);
        bool front = (full & VoxelFull) == 0u;
        if (front && dot(meanWay(cells, cell + CellFirst), voxelWayOf(full & 0xFFFFu)) > 0.99)
            color = colorOf(color1, area1, glow1);
        else if (front && dot(meanWay(cells, cell + CellSecond), voxelWayOf(full & 0xFFFFu)) > 0.99)
            color = colorOf(color2, area2, glow2);
        // The cell has its two places, so a plane that stands for it is written in both.
        records.store(at, full);
        records.store(at + 1u, color);
        records.store(at + 2u, front ? full : 0u);
        records.store(at + 3u, front ? color : 0u);
        return;
    }
    uint flags = cells.load(cell + CellFlags), pair = 0u;
    float3 n1 = meanWay(cells, cell + CellFirst), n2 = float3(0.0), m2 = float3(0.0);
    float3 m1 = signedAt(cells, cell + CellFirst + PlaneMiddle) / float(max(area1, 1u));
    if (planes == 2u)
    {
        n2 = meanWay(cells, cell + CellSecond);
        m2 = signedAt(cells, cell + CellSecond + PlaneMiddle) / float(max(area2, 1u));
        if ((flags & (FlagBoth | FlagBothSecond)) == 0u && dot(n1, m2 - m1) + dot(n2, m1 - m2) < 0.0)
            pair = VoxelConvex;
    }
    for (uint p = 0u; p < planes; p++)
    {
        float3 middle = p == 0u ? m1 : m2;
        uint way = voxelWayBits(p == 0u ? n1 : n2), part = 63u;
        float3 n = voxelWayOf(way);
        if (planes == 1u && (flags & (FlagRim | FlagBoth)) == (FlagRim | FlagBoth))
        {
            // The part of the plane's cut through the cell its faces cover, kept where a free edge
            // passes.
            float all = planeIn(n1, m1);
            if (all > 1e-6)
                part = uint(clamp(float(area1) / AreaUnit / all, 0.0, 1.0) * 63.0 + 0.5);
        }
        float area = float(max(p == 0u ? area1 : area2, 1u)), stands = float(cells.load(cell + (p == 0u ? CellStand : CellStandSecond))) / area;
        if (stands < 0.995)
        {
            // How often the plane's faces cover its cut through the cell, one after another, each
            // stopping a ray by the part that stands.
            float layers = area / AreaUnit / max(planeIn(n, middle), 1e-3);
            part = uint((layers <= 1.0 ? layers * stands : 1.0 - pow(1.0 - stands, layers)) * 63.0 + 0.5);
        }
        uint off = uint(clamp(dot(n, middle) / VoxelFarthest * 0.5 + 0.5, 0.0, 1.0) * 126.0 + 0.5);
        uint both = (flags & (p == 0u ? FlagBoth : FlagBothSecond)) != 0u ? VoxelBoth : 0u;
        records.store(at + 2u * p, way | off << 16 | both | pair | part << 26);
        records.store(at + 2u * p + 1u, p == 0u ? colorOf(color1, area1, glow1) : colorOf(color2, area2, glow2));
    }
}

// Counts how many empty regions lie all round each empty one, over every region of each level the
// batch names, a thread a region. An engine that moves a level's box runs it with a batch that
// names the level and fills no region.
public void leapVoxelRegions<B : IVoxelReads, O : IVoxelWrites>(B batch, O tops, uint thread)
{
    int many = int(batch.load(BatchSide)) / VoxelRegionCells, far = 0;
    uint own = uint(many * many * many), level = thread / own;
    if (level >= batch.load(BatchLevels))
        return;
    uint top = batch.load(levelAt(level, LevelTop)), at = top + thread % own;
    if ((tops.load(at) & VoxelStands) != 0u)
        return;
    int3 q = regionPlace(thread % own, many);
    for (bool held = false; far < 8; far++)
    {
        int d = far + 1;
        int3 lo = max(q - d, 0), hi = min(q + d, many - 1);
        for (int z = lo.z; z <= hi.z && !held; z++)
            for (int y = lo.y; y <= hi.y && !held; y++)
                for (int x = lo.x; x <= hi.x && !held; x++)
                    held = (tops.load(top + uint(x + many * (y + many * z))) & VoxelStands) != 0u;
        if (held)
            break;
    }
    tops.store(at, uint(far));
}
