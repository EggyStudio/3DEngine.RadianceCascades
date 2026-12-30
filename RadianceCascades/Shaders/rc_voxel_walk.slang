// The walk of a ray through the store of filled voxels, which finds the first face the ray meets.
//
// The ray goes from cell to cell within a level and from level to level as it leaves one box for
// the next. An empty region, an empty brick and an empty block of 4 or 2 cells a side are each
// passed in one step, and an empty region or brick holds how many more lie empty all round it. In
// a filled cell the ray is held against the cell's planes between where it enters the cell and
// where it leaves it, so a wall thinner than a cell is met where it stands.
//
// A ray that leaves a face starts among the cells that hold the face. Within the cell it starts in
// it passes the plane of that face, and one that starts in a full cell is moved along the face's
// way out of the full cells first, by two of their cells at most, since a full cell keeps no plane
// to tell the ray's own face by.
//
// walkVoxels goes through what stands still. walkVoxelsAndCopies goes on through the copies of what
// moves (rc_voxel_copies) up to the place the ray met, each copy in its thing's own space.
module rc_voxel_walk;

__exported import rc_voxel_store;
__exported import rc_voxel_copies;

// What a ray met, nothing, a plane from its front or its back, or a full cell.
public static const uint VoxelMissed = 0u;
public static const uint VoxelFront = 1u;
public static const uint VoxelBack = 2u;
public static const uint VoxelFilled = 3u;

// The ray starts in a full cell of a level whose starts are moved out of them.
static const uint VoxelInside = 4u;

// How far past a cell's edge or a plane a ray may meet the plane, in cells, wider than the steps a
// record keeps its plane's place in, so two cells that share a face let no ray between them.
static const float VoxelSlack = 1.0 / 32.0;

// How near a plane a ray that leaves a face starts, in cells, for the plane to be the face's own.
static const float VoxelOwn = 1.0 / 32.0;

// The most cells, blocks and gaps a ray passes in one level.
static const uint VoxelMostSteps = 8192u;

// Where a ray ended. The place is found from the ray's start as it was moved out of a full cell,
// so it may lie off the line from the start the engine gave. The face is the way of the plane met,
// or of the side a full cell was entered by, against the ray's own way, the color the face's as
// linear light, and glow the light it sends of its own as a multiple of that color. The copy is the
// number of the one met and 1, or 0 for what stands still, and the level then the still store's
// where the copy was met.
public struct VoxelMet
{
    public uint kind;
    public uint level;
    public uint copy;
    public float3 place;
    public float3 face;
    public float3 color;
    public float glow;
};

// A ray within a level, its way and the way of the face it leaves.
struct VoxelRay
{
    float3 way;
    float3 left;
    bool leaving;
    uint seed;
};

// The way with none of its parts 0, so each has an inverse.
float3 inverseOf(float3 way, float least)
{
    return 1.0 / select(abs(way) < least, select(way < 0.0, float3(-least), float3(least)), way);
}

// Where a ray crosses a record's plane between where it enters a cell and where it leaves it, or -1
// where it meets none. The place is taken from the cell's middle. A plane met from one side alone
// stops a ray that comes from its back too, since such a ray went through a face at its rim or
// started behind it.
float crossesPlane(uint record, float3 place, VoxelRay ray, float enter, float leave, out bool back)
{
    float3 n = voxelWayOf(record & 0xFFFFu);
    float away = dot(n, place) - voxelOffOf(record), toward = dot(n, ray.way);
    bool both = (record & VoxelBoth) != 0u;
    back = toward > 0.0;
    if (abs(toward) < 1e-6)
        return -1.0;
    // The ray's own plane is one within 45 degrees of the face it leaves, on the side it goes to.
    float along = dot(n, ray.left);
    if (ray.leaving && abs(away) <= VoxelOwn && (both ? abs(along) >= 0.69 && along * toward > 0.0 : back))
        return -1.0;
    float t = -away / toward;
    if (ray.leaving && back && !both && t < 2.0)
        return -1.0;
    float a = away + toward * enter, b = away + toward * leave;
    bool met = back ? a <= VoxelSlack && b >= -VoxelSlack : a >= -VoxelSlack && b <= VoxelSlack;
    return met ? max(clamp(t, enter - VoxelSlack, leave + VoxelSlack), 0.0) : -1.0;
}

// Whether a point of a ray lies behind a record's plane, as each plane of a corner that points
// outward asks of the other.
bool behindPlane(uint record, float3 place, float3 way, float t)
{
    return dot(voxelWayOf(record & 0xFFFFu), place + way * t) - voxelOffOf(record) <= VoxelSlack;
}

// Whether a ray passes a face cut out of a picture, by the chance of the part that stands. The
// slack that closes the seams of solid faces would have a ray that crosses near a cell's side take
// a chance in the cell beyond it as well, so of a cut face the crossings inside the cell alone
// count.
bool passesCut(uint record, float t, float enter, float leave, uint draw)
{
    return record >> 26 < 63u && (t < enter || t >= leave || voxelChance(draw) * 63.0 >= float(record >> 26));
}

// Where a ray meets what a filled cell holds, or -1, and the record it met. In a full cell the side
// it leaves by and the one it came by, -1 where it started in the cell, say whether the open space
// lets it through.
float meetsCell<S : IVoxelStore>(S store, uint at, uint record, bool two, float3 place, VoxelRay ray, float enter, float leave,
    bool free, int leaves, int came, uint draw, out uint kind, out uint met)
{
    kind = VoxelMissed;
    met = at;
    if ((record & VoxelFull) != 0u)
    {
        if (free)
            return -1.0;
        uint sides = record >> 18 & 63u;
        bool open = (sides >> leaves & 1u) != 0u && (came < 0 || (sides >> came & 1u) != 0u);
        if (open && (record & VoxelShut) == 0u)
        {
            // The shares are those of lines from side to side, so a ray is stopped by as much of
            // the cell as it runs through.
            float3 shares = float3(float(record & 63u), float(record >> 6 & 63u), float(record >> 12 & 63u));
            float covered = dot(ray.way * ray.way, shares) / 63.0;
            covered = 1.0 - pow(1.0 - min(covered, 0.9999), max(leave - enter, 0.0));
            if (voxelChance(draw) >= covered)
                return -1.0;
        }
        kind = VoxelFilled;
        return enter;
    }
    bool backA, backB = false;
    float a = crossesPlane(record, place, ray, enter, leave, backA), b = -1.0;
    if (a >= 0.0 && passesCut(record, a, enter, leave, draw))
        a = -1.0;
    if (two)
    {
        uint second = store.recordAt(at + VoxelRecordUints);
        b = crossesPlane(second, place, ray, enter, leave, backB);
        if (b >= 0.0 && passesCut(second, b, enter, leave, voxelMix(draw ^ 0x5bd1e995u)))
            b = -1.0;
        if ((record & VoxelConvex) != 0u)
        {
            if (a >= 0.0 && !behindPlane(second, place, ray.way, a))
                a = -1.0;
            if (b >= 0.0 && !behindPlane(record, place, ray.way, b))
                b = -1.0;
        }
    }
    if (a < 0.0 && b < 0.0)
        return -1.0;
    bool first = b < 0.0 || a >= 0.0 && a <= b;
    kind = (first ? backA : backB) ? VoxelBack : VoxelFront;
    met = first ? at : at + VoxelRecordUints;
    return first ? a : b;
}

// The first uint of a filled cell's record, by its brick, its block of 4 cells a side with the bits
// of that block and its place there, and whether the cell keeps two.
uint recordOf<S : IVoxelStore>(S store, uint brick, uint group, uint bit, uint2 bits, out bool two)
{
    uint2 below = voxelBelow(bit);
    uint2 second = uint2(store.brickAt(brick + VoxelSeconds + 2u * group), store.brickAt(brick + VoxelSeconds + 1u + 2u * group));
    uint before = store.brickAt(brick + VoxelBefore + (group >> 1)) >> (16u * (group & 1u)) & 0xFFFFu;
    before += countbits(bits.x & below.x) + countbits(bits.y & below.y);
    before += countbits(second.x & below.x) + countbits(second.y & below.y);
    two = ((bit < 32u ? second.x : second.y) >> (bit & 31u) & 1u) != 0u;
    return VoxelRecordUints * (store.brickAt(brick + VoxelRecordAt) + before);
}

// Walks a ray through a box of a number of cells a side, a level's or a thing's, from one length
// along it to another, and gives where it met something or -1. A box that moves its starts has a
// ray that starts in a full cell moved out of it first, and in another the ray passes that cell.
// The seed's chances differ from cell to cell and not with the ray's steps.
float walkLevel<S : IVoxelStore>(S store, VoxelLevel level, int side, bool moves, float3 origin, VoxelRay ray, float from, float to,
    bool moved, out uint kind, out uint met, out int came)
{
    int regions = side / VoxelRegionCells;
    float3 o = (origin - level.corner) / level.cell, inv = inverseOf(ray.way, 1e-7);
    float t = from / level.cell, end = to / level.cell;
    int3 at = clamp(int3(floor(o + ray.way * t)), int3(0), int3(side - 1)), start = at;
    int3 inRegion = int3(-1), inBrick = int3(-1), inBlock = int3(-1);
    uint region = 0u, slot = 0u, brick = 0u;
    uint2 bits = uint2(0u);
    kind = VoxelMissed;
    met = 0u;
    came = -1;
    for (uint step = 0u; step < VoxelMostSteps; step++)
    {
        if (any(at < 0) || any(at >= side) || t >= end)
            return -1.0;
        int3 r = at >> 6, b = at >> 3, lo, hi;
        if (any(r != inRegion))
        {
            inRegion = r;
            inBrick = int3(-1);
            region = store.topAt(level.top + uint(r.x + regions * (r.y + regions * r.z)));
        }
        bool filled = false;
        uint group = 0u, bit = 0u;
        if ((region & VoxelStands) == 0u)
        {
            int far = int(region);
            lo = (r - far) << 6;
            hi = (r + far + 1) << 6;
        }
        else
        {
            if (any(b != inBrick))
            {
                inBrick = b;
                inBlock = int3(-1);
                int3 q = b & 7;
                slot = store.blockAt(VoxelBlockUints * (region & ~VoxelStands) + 16u + uint(q.x + 8 * (q.y + 8 * q.z)));
                brick = VoxelBrickUints * (slot & ~VoxelStands);
            }
            if ((slot & VoxelStands) == 0u)
            {
                int far = int(slot);
                lo = max((b - far) << 3, r << 6);
                hi = min((b + far + 1) << 3, (r + 1) << 6);
            }
            else
            {
                int3 q = at >> 2;
                group = voxelSpread(q);
                if (any(q != inBlock))
                {
                    inBlock = q;
                    bits = uint2(store.brickAt(brick + 2u * group), store.brickAt(brick + 2u * group + 1u));
                }
                if ((bits.x | bits.y) == 0u)
                {
                    lo = q << 2;
                    hi = lo + 4;
                }
                else
                {
                    uint small = voxelSpread(at >> 1);
                    uint few = (small < 4u ? bits.x : bits.y) >> (8u * (small & 3u)) & 255u;
                    lo = few == 0u ? (at >> 1) << 1 : at;
                    hi = lo + (few == 0u ? 2 : 1);
                    bit = 8u * small + voxelSpread(at);
                    filled = (few >> voxelSpread(at) & 1u) != 0u;
                }
            }
        }
        // The side is chosen by the inverse's sign, since a way of exactly 0 along an axis has one
        // there and none of its own.
        float3 ends = (float3(select(inv > 0.0, hi, lo)) - o) * inv;
        int axis = ends.x <= ends.y && ends.x <= ends.z ? 0 : ends.y <= ends.z ? 1 : 2;
        float next = max(ends[axis], t);
        if (filled)
        {
            bool two;
            uint record = recordOf(store, brick, group, bit, bits, two), packed = store.recordAt(record);
            uint draw = voxelMix(ray.seed ^ (uint(at.x + 1024 * at.y) * 0x9E3779B9u + uint(at.z) * 0x85EBCA6Bu));
            bool own = ray.leaving && all(at == start);
            if (own && moves && !moved && (packed & VoxelFull) != 0u)
            {
                kind = VoxelInside;
                met = record;
                return -1.0;
            }
            float hit = meetsCell(store, record, packed, two, o - (float3(at) + 0.5), ray, t, next, own && !moves,
                2 * axis + (inv[axis] > 0.0 ? 1 : 0), came, draw, kind, met);
            if (hit >= 0.0)
                return hit * level.cell;
        }
        int3 went = clamp(int3(floor(o + ray.way * next)), lo, hi - 1);
        went[axis] = inv[axis] > 0.0 ? hi[axis] : lo[axis] - 1;
        at = went;
        came = 2 * axis + (inv[axis] > 0.0 ? 0 : 1);
        t = next;
    }
    return -1.0;
}

// Whether a cell of a box is full.
bool fullAt<S : IVoxelStore>(S store, VoxelLevel level, int side, int3 at)
{
    int regions = side / VoxelRegionCells;
    if (any(at < 0) || any(at >= side))
        return false;
    int3 r = at >> 6, q = (at >> 3) & 7;
    uint region = store.topAt(level.top + uint(r.x + regions * (r.y + regions * r.z)));
    if ((region & VoxelStands) == 0u)
        return false;
    uint slot = store.blockAt(VoxelBlockUints * (region & ~VoxelStands) + 16u + uint(q.x + 8 * (q.y + 8 * q.z)));
    if ((slot & VoxelStands) == 0u)
        return false;
    uint brick = VoxelBrickUints * (slot & ~VoxelStands), code = voxelCodeOf(at), group = code >> 6, bit = code & 63u;
    uint2 bits = uint2(store.brickAt(brick + 2u * group), store.brickAt(brick + 2u * group + 1u));
    if (((bit < 32u ? bits.x : bits.y) >> (bit & 31u) & 1u) == 0u)
        return false;
    bool two;
    return (store.recordAt(recordOf(store, brick, group, bit, bits, two)) & VoxelFull) != 0u;
}

// The finest level whose box holds a place, or the count of levels where none does.
public uint voxelLevelOf<S : IVoxelLevels>(S store, float3 place)
{
    uint levels = store.levels();
    for (uint l = 0u; l < levels; l++)
    {
        VoxelLevel level = store.levelAt(l);
        float3 q = (place - level.corner) / level.cell;
        if (all(q >= 0.0) && all(q < float(store.side())))
            return l;
    }
    return levels;
}

// Moves a start in a full cell along its face's way through full cells alone, so it passes no
// plane, by two cells of its box at most, and says whether it is out of them.
bool leavesFull<S : IVoxelStore>(S store, VoxelLevel level, int side, float3 face, inout float3 origin)
{
    float3 inv = inverseOf(face, 1e-6), p = (origin - level.corner) / level.cell;
    float went = 0.0;
    while (fullAt(store, level, side, int3(floor(p))))
    {
        // A way along an axis leaves by no side of the others.
        float3 ends = (select(face > 0.0, floor(p) + 1.0, floor(p)) - p) * inv;
        ends = select(abs(face) < 1e-6, float3(1e9), ends);
        float step = max(min(min(ends.x, ends.y), ends.z), 0.0) + 1e-3;
        went += step;
        if (went > 2.0)
        {
            origin = level.corner + p * level.cell;
            return false;
        }
        p += face * step;
    }
    if (went > 0.0)
        origin = level.corner + p * level.cell;
    return true;
}

// Moves a start out of the still store's full cells. A move that ends in another level's box goes
// on there while that level holds the place in a full cell too.
bool movedOut<S : IVoxelStore>(S store, float3 face, inout float3 origin)
{
    uint l = voxelLevelOf(store, origin);
    for (uint again = 0u; again < store.levels() && l + 1u < store.levels(); again++)
    {
        if (!leavesFull(store, store.levelAt(l), store.side(), face, origin))
            return false;
        uint now = voxelLevelOf(store, origin);
        if (now == l)
            break;
        l = now;
    }
    return true;
}

// The level a ray runs in from a length along it and how far it runs there, up to a nearer end. The
// boxes hold one another, so it is the finest level whose box holds the place, and the ray runs in
// it until it leaves the box or comes to a finer one's. The count of levels is none.
uint levelFrom<S : IVoxelStore>(S store, float3 origin, float3 way, float now, inout float until)
{
    uint levels = store.levels();
    float3 inv = 1.0 / select(abs(way) < 1e-7, float3(1e-7), way);
    for (uint l = 0u; l < levels; l++)
    {
        VoxelLevel level = store.levelAt(l);
        float3 a = (level.corner - origin) * inv, b = (level.corner + float(store.side()) * level.cell - origin) * inv;
        float3 near = min(a, b), far = max(a, b);
        float enter = max(max(near.x, near.y), near.z), leave = min(min(far.x, far.y), far.z), least = now + 1e-4 * level.cell;
        if (enter >= leave || leave <= least)
            continue;
        if (enter <= least)
        {
            until = min(until, leave);
            return l;
        }
        until = min(until, enter);
    }
    return levels;
}

// What a ray met by the record it met there, the color, the light sent and the face, of a full cell
// the side the ray came by.
VoxelMet metOf<S : IVoxelStore>(S store, uint kind, uint record, uint level, int came, float3 place, float3 way)
{
    VoxelMet met;
    met.kind = kind;
    met.level = level;
    met.copy = 0u;
    met.place = place;
    met.face = -way;
    met.color = float3(0.0);
    met.glow = 0.0;
    if (kind == VoxelMissed)
        return met;
    uint color = store.recordAt(record + 1u);
    met.color = voxelLinear(color);
    met.glow = voxelGlowOf(color >> 24);
    if (kind == VoxelFilled)
    {
        float3 a = abs(way);
        int axis = came >= 0 ? came >> 1 : a.x >= a.y && a.x >= a.z ? 0 : a.y >= a.z ? 1 : 2;
        met.face = float3(0.0);
        met.face[axis] = way[axis] > 0.0 ? -1.0 : 1.0;
        return met;
    }
    float3 n = voxelWayOf(store.recordAt(record) & 0xFFFFu);
    met.face = dot(n, way) > 0.0 ? -n : n;
    return met;
}

// Walks a ray through what stands still and says how far along it lies what it met, or -1.
VoxelMet walkStill<S : IVoxelStore>(S store, float3 origin, float3 way, float to, float3 face, bool leaving, uint seed, out float t)
{
    uint levels = store.levels(), kind = VoxelMissed, record = 0u, level = 0u;
    float now = 0.0;
    int came = -1;
    bool moved = false;
    VoxelRay ray;
    ray.way = way;
    ray.left = face;
    t = -1.0;
    for (uint part = 0u; part < 4u * levels + 1u; part++)
    {
        float until = to;
        uint l = levelFrom(store, origin, way, now, until);
        if (l == levels)
            break;
        level = l;
        ray.leaving = leaving && now == 0.0;
        ray.seed = voxelMix(seed * 2u + 1u) + l;
        t = walkLevel(store, store.levelAt(l), store.side(), l + 1u < levels, origin, ray, now, until, moved, kind, record, came);
        if (kind == VoxelInside)
        {
            kind = VoxelMissed;
            moved = true;
            if (movedOut(store, face, origin))
                continue;
            level = min(voxelLevelOf(store, origin), levels - 1u);
            kind = VoxelFilled;
            t = 0.0;
            came = -1;
        }
        if (kind != VoxelMissed || until >= to)
            break;
        now = until;
    }
    // The last cell reaches past the ray's end, and a face met there is not met.
    if (t > to)
    {
        kind = VoxelMissed;
        t = -1.0;
    }
    return metOf(store, kind, record, level, came, origin + way * max(t, 0.0), way);
}

// Walks a ray from a place along a way of length 1 to a length along it, and gives what it met. A
// ray that leaves a face gives the face's way and is moved out of a full cell it starts in. The
// seed decides the chances by which the ray passes the cells that stop a share of the rays, so two
// rays with one seed are let through alike.
public VoxelMet walkVoxels<S : IVoxelStore>(S store, float3 origin, float3 way, float to, float3 face, bool leaving, uint seed)
{
    float t;
    return walkStill(store, origin, way, to, face, leaving, seed, t);
}

// Walks a ray through a copy up to the nearest length it met something at, and where it meets the
// copy before that keeps the length and what it met. The way is turned by the copy's matrix and
// brought back to a length of 1, so its lengths there are those in the world times a factor.
void walkCopy<S : IVoxelStore, C : IVoxelReads>(S store, VoxelCopyShape shape, C copies, uint copy, float3 origin, float3 way, float3 face,
    bool leaving, uint seed, inout float nearest, inout VoxelMet met)
{
    uint at = voxelCopyAt(copy);
    float3 toward = voxelFloats(copies, at + VoxelCopyMiddle) - origin;
    float radius = asfloat(copies.load(at + VoxelCopyRadius)), along = dot(toward, way), past = dot(toward, toward) - radius * radius;
    if (past > 0.0 && (along <= 0.0 || along * along < past || along - radius > nearest))
        return;
    uint inward = at + VoxelCopyInward, outward = at + VoxelCopyOutward;
    float3 x = voxelFloats(copies, inward), y = voxelFloats(copies, inward + 4u), z = voxelFloats(copies, inward + 8u);
    float3 steps = float3(asfloat(copies.load(inward + 3u)), asfloat(copies.load(inward + 7u)), asfloat(copies.load(inward + 11u)));
    float3 start = float3(dot(x, origin), dot(y, origin), dot(z, origin)) + steps, turned = float3(dot(x, way), dot(y, way), dot(z, way));
    float longer = length(turned), to = nearest * longer;
    uint named = copies.load(at + VoxelCopyThing), thing = voxelThingAt(shape, named & 0xFFFFu), width = named >> 16;
    VoxelLevel box;
    box.corner = voxelFloats(copies, thing + VoxelThingCorner + 3u * width);
    box.cell = asfloat(copies.load(thing + VoxelThingCell)) * float(1u << width);
    box.top = copies.load(thing + VoxelThingTop) + VoxelThingRegions * width;
    VoxelRay ray;
    ray.way = turned / longer;
    // The thing's faces with a cell about them, so a ray comes to a face from the cell before it.
    float3 inv = inverseOf(ray.way, 1e-7);
    float3 a = (voxelFloats(copies, thing + VoxelThingLow) - box.cell - start) * inv;
    float3 b = (voxelFloats(copies, thing + VoxelThingHigh) + box.cell - start) * inv, near = min(a, b), far = max(a, b);
    float enter = max(max(max(near.x, near.y), near.z), 0.0), leave = min(min(min(far.x, far.y), far.z), to);
    if (enter >= leave)
        return;
    float3 outX = voxelFloats(copies, outward), outY = voxelFloats(copies, outward + 4u), outZ = voxelFloats(copies, outward + 8u);
    ray.leaving = leaving && enter == 0.0;
    ray.left = outX * face.x + outY * face.y + outZ * face.z;
    ray.left /= max(length(ray.left), 1e-20);
    ray.seed = voxelMix(seed * 2u + 1u) + 8u + copy;
    uint kind = VoxelMissed, record = 0u;
    int came = -1;
    float t = -1.0;
    for (uint moved = 0u; moved < 2u; moved++)
    {
        t = walkLevel(store, box, VoxelThingSide, true, start, ray, enter, leave, moved != 0u, kind, record, came);
        if (kind != VoxelInside)
            break;
        if (!leavesFull(store, box, VoxelThingSide, ray.left, start))
        {
            kind = VoxelFilled;
            t = 0.0;
            came = -1;
            break;
        }
    }
    if (kind == VoxelMissed || t > to)
        return;
    t /= longer;
    if (t > nearest || t == nearest && met.kind != VoxelMissed && copy + 1u >= met.copy)
        return;
    nearest = t;
    float3 p = start + ray.way * (t * longer);
    met = metOf(store, kind, record, 0u, came, p, ray.way);
    met.copy = copy + 1u;
    steps = float3(asfloat(copies.load(outward + 3u)), asfloat(copies.load(outward + 7u)), asfloat(copies.load(outward + 11u)));
    met.place = float3(dot(outX, p), dot(outY, p), dot(outZ, p)) + steps;
    met.face = normalize(x * met.face.x + y * met.face.y + z * met.face.z);
    met.level = min(voxelLevelOf(store, met.place), store.levels() - 1u);
}

// Walks a ray through a grid of copies up to the nearest length it met something at. A copy stands
// in cells next to one another, so the ray walks through it where it comes into the first of them
// and in no other.
void walkGrid<S : IVoxelStore, C : IVoxelReads>(S store, VoxelCopyShape shape, C copies, uint grid, float3 origin, float3 way, float3 face,
    bool leaving, uint seed, inout float nearest, inout VoxelMet met)
{
    float4 box = voxelGridOf(copies, grid);
    float3 o = (origin - box.xyz) / box.w, inv = inverseOf(way, 1e-7);
    float3 a = -o * inv, b = (float(VoxelGridSide) - o) * inv, near = min(a, b), far = max(a, b);
    float t = max(max(max(near.x, near.y), near.z), 0.0), end = min(min(far.x, far.y), far.z);
    int3 at = clamp(int3(floor(o + way * t)), int3(0), int3(VoxelGridSide - 1)), before = int3(-1);
    for (uint step = 0u; step < VoxelMostSteps; step++)
    {
        if (any(at < 0) || any(at >= VoxelGridSide) || t >= end || t * box.w > nearest)
            return;
        uint own = voxelGridBitsAt(shape, grid, at);
        uint2 bits = uint2(copies.load(own), copies.load(own + 1u));
        bool none = (bits.x | bits.y) == 0u;
        int3 lo = none ? (at >> 2) << 2 : at, hi = lo + (none ? 4 : 1);
        uint bit = voxelCodeOf(at) & 63u;
        if (((bit < 32u ? bits.x : bits.y) >> (bit & 31u) & 1u) != 0u)
        {
            uint next = copies.load(voxelGridCellAt(shape, grid, at));
            for (uint many = 0u; many < shape.copies && next != 0u; many++)
            {
                uint entry = copies.load(voxelEntryAt(shape, next - 1u)), copy = entry & ((1u << VoxelCopyBits) - 1u);
                uint cells = copies.load(voxelCopyAt(copy) + VoxelCopyCells);
                next = entry >> VoxelCopyBits;
                if (any(before < voxelFirstCell(cells)) || any(before > voxelLastCell(cells)))
                    walkCopy(store, shape, copies, copy, origin, way, face, leaving, seed, nearest, met);
            }
        }
        float3 ends = (float3(select(inv > 0.0, hi, lo)) - o) * inv;
        int axis = ends.x <= ends.y && ends.x <= ends.z ? 0 : ends.y <= ends.z ? 1 : 2;
        t = max(ends[axis], t);
        at = clamp(int3(floor(o + way * t)), lo, hi - 1);
        before = at;
        before[axis] = inv[axis] > 0.0 ? hi[axis] - 1 : lo[axis];
        at[axis] = inv[axis] > 0.0 ? hi[axis] : lo[axis] - 1;
    }
}

// Walks a ray as walkVoxels does and on through the copies of what moves, whose buffer an engine
// binds for reading, and gives the nearest it met. Where no copy stands it reads three uints more
// and gives what walkVoxels does.
public VoxelMet walkVoxelsAndCopies<S : IVoxelStore, C : IVoxelReads>(S store, VoxelCopyShape shape, C copies, float3 origin, float3 way,
    float to, float3 face, bool leaving, uint seed)
{
    float nearest;
    VoxelMet met = walkStill(store, origin, way, to, face, leaving, seed, nearest);
    if (met.kind == VoxelMissed)
        nearest = to;
    for (uint grid = 0u; grid < VoxelGrids; grid++)
        if (voxelStandingIn(copies, grid) != 0u)
            walkGrid(store, shape, copies, grid, origin, way, face, leaving, seed, nearest, met);
    return met;
}
