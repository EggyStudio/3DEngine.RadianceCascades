// Light swept through the field's cells. The light of the scene is carried along a fixed set of
// ways, a cell taking the light of the cells before it where the way's line crosses their slice. A
// surface between two cells stops the light that would pass and sends its own instead. A cell keeps
// the light that passes it toward each of the six axes, which its surface's bounces and a pixel
// read. No ray is drawn at random and no probe is placed.
//
// A cascade is worked in blocks of SweepBlock cells a side, a thread group a block, in waves: a
// block is worked along a way once the blocks the light passes before it have been (sweepBlock). A
// cascade takes at its edge the light the next coarser one carries there. Between blocks only the
// light leaving a block's faces is kept, a value a cell of the face and a way.
//
// A turn works one cascade or two that read nothing of each other, the light their surfaces send
// (sendLight), the sweep of it wave by wave (sweepBlock) and what a pixel reads of it (sumSets). A
// cascade carries light along one set of the ways in a turn, SweepSet of them, and along the next
// set in its next. It rests through all three while no light it takes changes.
module rc_sweep;

__exported import rc_field_read;

// The cells along each side of a block, whose light a thread group holds in its shared memory.
public static const int SweepBlock = 8;

// The lanes a block's work is shared among, one a cell of a slice of it.
public static const int SweepLanes = SweepBlock * SweepBlock;

// The floats of shared memory a group holds, three a value, the light of a block's cells and of the
// layer before them on each axis along one way, and the light its cells took toward three axes over
// the ways of one octant. They come to 27,180 bytes, under the 32 KB devices give a group.
public static const int SweepGroupLight = 3 * 9 * 9 * 9;
public static const int SweepGroupSums = 3 * 3 * 8 * 8 * 8;

// The ways of a set, one and those that turns and mirrors of the axes make of it.
public static const int SweepSet = 24;

// One dispatch of the sweep, the cells along a cascade's side, the cascades, the ways light goes
// along, 24, 48 or 96, the cascade and the set of the ways worked, which a turn sets for itself
// (takeTurn), the wave of its blocks, the count of the turn, the turns of a round, in which every
// cascade has one, 2 or 4, and the count of the turn that was about to be recorded when an engine
// last changed what the volume is worked from, the field, a lamp, the sun, the sky or a surface's
// color, or made the volume.
public struct SweepPass
{
    public int size;
    public int cascades;
    public int ways;
    public int cascade;
    public int set;
    public int wave;
    public uint turn;
    public uint round;
    public uint changed;
}

// What a pass that reads the volume's light binds of it (lightOnto, lightAlongBoth), the steps to
// the cells about a cell that a surface stops (sweepWalls, sweepStops) and the light a cell took
// toward each of the six axes, + after - on each, along every way (packLight).
public interface ISweepLight
{
    uint stopsAt(int cell);
    uint totalAt(int at);
}

// The volume's buffers, uints an engine binds, laid out as SweepShape counts them.
public interface ISweepVolume : ISweepLight
{
    void keepStops(int cell, uint stops);

    // The light the surface nearest a cell sends toward it along each set of ways (packLight).
    uint sentAt(int at);
    void keepSent(int at, uint light);

    // The light blocks pass on through their faces.
    uint passedAt(int at);
    void keepPassed(int at, uint light);

    // The light a cell took toward each of the six axes along each set of ways (packTaken), and
    // along them all (totalAt).
    uint2 takenAt(int at);
    void keepTaken(int at, uint2 light);
    void keepTotal(int at, uint light);

    // The light that comes along way from past the coarsest cascade's edge, where cell lies.
    float3 entering(float3 way, int3 cell);

    // The last turn in which the light a cascade's surfaces send moved, by atomics, since many
    // groups keep the same one.
    uint movedAt(int cascade);
    void keepMoved(int cascade, uint turn);

    // The least corner of a cascade counted in its cells from the world's origin, a whole number of
    // blocks on each axis, as it lies in its next turn or in the one worked, and as it lay in the
    // turn it had before. A cascade moves in its own turn alone, and the next coarser one has the
    // turn before, in which it keeps the light at the edge where the finer one is about to lie.
    int3 cornerOf(int cascade);
    int3 cornerBefore(int cascade);
}

// The surfaces of the field's cells as an engine shades them.
public interface ISweepSurfaces
{
    // The light the surface nearest a cell sends of its own at place, its glow and what it reflects
    // of the sun, the sky and the lamps, and in color the share of the light on it that it
    // reflects. The place is the surface's own and not the cell's middle (surfaceBy).
    float3 ownLight(int cascade, int3 cell, float3 place, float3 normal, out float3 color);
}

// The light of a few lamps onto a face that looks along way, of unit length, from their light onto
// faces there that look up the three axes and onto faces that look down them, a row an axis. An
// engine that adds its lamps to the sums works out what a surface takes of them by it.
//
// What a face takes over what its back does is the flow of the light along its normal, which the
// six hold whole for a face turned anyhow, so a small lamp's light comes whole onto a face between
// two axes. The lesser of the two they hold along the axes alone. Between those it goes by the
// squares of the normal, which add up to 1 and leave an even light as it is.
//
// It is exact for one lamp, and gives nothing to a face that looks away from it. Light from behind
// the face takes from the flow, so where much comes from both sides at once it falls short, and a
// pixel is read by lightOnPixel.
public float3 lightOnFace(float3x3 over, float3x3 under, float3 way)
{
    float3 even = float3(0.0);
    float3 flow = float3(0.0);
    for (int a = 0; a < 3; a++)
    {
        even += way[a] * way[a] * min(over[a], under[a]);
        flow += way[a] * (over[a] - under[a]);
    }
    return even + max(flow, 0.0);
}

// Where a cell's three steps up the axes lie in its uint of stops, past the 27 bits of the steps
// about it, the bit of its steps out of the cascade, and the bit that its middle lies in a surface,
// at the cell's own place among the 27. A cell in the air can have every step stopped, in the
// corner of a turned room, so the stops do not say the last.
public static const uint SweepUp = 27u;
public static const uint SweepOut = 1u << 30u;
public static const uint SweepInside = 1u << 13u;

// How far the light a surface sends moves before its cascade is swept again, in steps of the light
// as its uint holds it. Light that moves by less stays as it was, so a cascade holds what was swept
// of the value kept, and light that moves by less a turn is sent once it has moved so far in all. A
// wall's light is worked out from the one its cascade's last sweep left, so two walls that light
// each other hold one value in every other sweep and another between, and where every step was sent
// rounding could hold the two apart and the volume would never rest. A value rounded to the nearest
// is within half a step of its light, and turns back only where that light then turns by more than
// another half.
public static const float SweepBound = 0.75;

// The least cosine between a flat wall's normal and the way out from the steps it stops, a little
// under that of an axis and a corner, which a wall a cell away that stops the step to the corner
// alone comes near.
public static const float SweepAstray = 0.57;

// A thread group's lanes and shared memory. On a device each thread is a lane, from its own index
// to the next, and waits on a barrier. A test on the CPU runs every lane in one thread and waits on
// none.
public interface ISweepGroup
{
    int firstLane();
    int endLane();
    void wait();

    // The first lane's value, in every lane. WGSL lets a group wait only where all its threads are
    // sure to take the same path, and a value read from a buffer is not sure to be the same in
    // each, so what a block ends early on goes through this.
    uint agreed(uint value);
    float3 lightAt(int at);
    void keepLight(int at, float3 light);
    float3 sumAt(int at);
    void keepSum(int at, float3 light);
}

// Light in whole steps of bits a color, rounded to the nearest, and after them the exponent of 5
// bits the three share, up to 65,408.
uint4 stepsOf(float3 light, uint bits)
{
    light = clamp(light, 0.0, 65408.0);
    float most = max(light.x, max(light.y, light.z));
    int exponent = max(int(asuint(most) >> 23u) - 111, 0);
    float scale = asfloat(uint(142 + int(bits) - exponent) << 23u);
    if ((uint(most * scale + 0.5) >> bits) != 0u)
    {
        exponent++;
        scale *= 0.5;
    }
    return uint4(uint3(light * scale + 0.5), uint(exponent));
}

// Light as 9 bits a color in one uint, which what blocks pass on and what surfaces send are kept
// as.
public uint packLight(float3 light)
{
    uint4 steps = stepsOf(light, 9u);
    return steps.x | (steps.y << 9u) | (steps.z << 18u) | (steps.w << 27u);
}

public float3 lightOf(uint packed)
{
    return float3(float(packed & 511u), float((packed >> 9u) & 511u), float((packed >> 18u) & 511u))
        * asfloat(((packed >> 27u) + 103u) << 23u);
}

// Light as 19 bits a color in two uints, which what a cell takes is kept as. Four octants of the
// ways add to it in turn, each sum rounded, and a surface sends of it what its color reflects. In 9
// bits one step of it comes to more than one of the light sent, so two surfaces that light each
// other would hand a step to and fro and never let the volume rest.
public uint2 packTaken(float3 light)
{
    uint4 steps = stepsOf(light, 19u);
    return uint2(steps.x | (steps.y << 19u), (steps.y >> 13u) | (steps.z << 6u) | (steps.w << 25u));
}

public float3 takenOf(uint2 packed)
{
    return float3(float(packed.x & 0x7FFFFu), float((packed.x >> 19u) | ((packed.y & 63u) << 13u)), float((packed.y >> 6u) & 0x7FFFFu))
        * asfloat(((packed.y >> 25u) + 93u) << 23u);
}

// v with its x set along axis, its y along the next and its z along the one after.
int3 turned(int axis, int3 v) { return axis == 0 ? v : axis == 1 ? v.zxy : v.yzx; }
float3 turned(int axis, float3 v) { return axis == 0 ? v : axis == 1 ? v.zxy : v.yzx; }

// Whether a surface stops the step from a cell's middle to that of one beside it, read in its own
// cascade as far as the side the two share, that share of the step, and past it in the other's. The
// field is read at about quarters of a cell, as a march reads it, coming within MarchHit of one. A
// sheet is held a quarter of a cell either side, so the points lie nearer each other than a sheet
// is thick, and a step back reads the same ones. The shared side is read a little to each side of
// it, in both cells, since a cell by a sheet's edge keeps no plane, and the step would pass the
// sheet where that cell alone was read.
bool stopsStep<F : IFieldVolume>(F field, int cascade, int other, float3 from, float3 step, float side)
{
    bool stops = false;
    for (int k = 0; k < 6 && !stops; k++)
    {
        float3 at = from + step * (k < 3 ? 0.49 * side * float(k) : 1.0 - 0.49 * (1.0 - side) * float(5 - k));
        stops = fieldDistanceSheetIn(field, cascade, at) < MarchHit * field.cornerAndCell(cascade).w
            || (other != cascade && k > 1 && fieldDistanceSheetIn(field, other, at) < MarchHit * field.cornerAndCell(other).w);
    }
    return stops;
}

// Where a cell counted from the world's origin is kept. Its place is wrapped at the cascade's side,
// a power of two, so a cell stays where it is kept while the cascade moves, and those that come in
// take the places of those that left.
int storedIndex(SweepPass pass, int cascade, int3 cell)
{
    cell &= pass.size - 1;
    return ((cascade * pass.size + cell.z) * pass.size + cell.y) * pass.size + cell.x;
}

// Where a cell counted from its cascade's corner is kept in every buffer of a value a cell.
public int cellIndex<V : ISweepVolume>(V volume, SweepPass pass, int3 cell) { return storedIndex(pass, pass.cascade, volume.cornerOf(pass.cascade) + cell); }

// Which of a cell's steps up the three axes a surface stops, and whether one stops a step out of
// the cascade from it. Run over a cascade's cells where the field changed, before sweepStops over
// them and the cells beside them.
public uint sweepWalls<F : IFieldVolume>(F field, SweepPass pass, int3 cell)
{
    float4 oc = field.cornerAndCell(pass.cascade);
    float3 middle = oc.xyz + (float3(cell) + 0.5) * oc.w;
    // A surface three cells from the middle lies past the end of every step.
    float near = fieldDistanceSheetIn(field, pass.cascade, middle);
    if (near > 3.0 * oc.w)
        return 0u;
    uint walls = near < MarchHit * oc.w ? SweepInside : 0u;
    for (int a = 0; a < 3; a++)
        if (stopsStep(field, pass.cascade, pass.cascade, middle, turned(a, float3(oc.w, 0.0, 0.0)), 0.5))
            walls |= 1u << (SweepUp + uint(a));
    // The light past the cascade's side is the coarser one's, in the cell of it that holds the one
    // beside this (lightBefore), whose middle lies a cell and a half out. Past the coarsest it is
    // the engine's own, and the step goes a cell out.
    int3 leaves = select(cell == 0, int3(-1), select(cell == pass.size - 1, int3(1), int3(0)));
    for (int to = 1; to < 8 && any(leaves != 0); to++)
    {
        int3 by = leaves * int3(to & 1, (to >> 1) & 1, to >> 2);
        if (countbits(uint(to)) != uint(abs(by.x) + abs(by.y) + abs(by.z)))
            continue;
        float3 past = middle + float3(by) * oc.w;
        int other = min(pass.cascade + 1, pass.cascades - 1);
        float4 coarser = field.cornerAndCell(other);
        if (other != pass.cascade)
            past = coarser.xyz + (floor((past - coarser.xyz) / coarser.w) + 0.5) * coarser.w;
        if (stopsStep(field, pass.cascade, other, middle, past - middle, other != pass.cascade ? 1.0 / 3.0 : 0.5))
            walls |= SweepOut;
    }
    return walls;
}

// Which steps from the middle of a cell to the middles of the 26 cells about it a surface stops, a
// bit a step at its place among the 27 cells about and in the middle, x the fastest, put together
// from those cells' steps up the axes. A step across two or three axes is open where some order of
// its axes' steps is, since the cells about the edge two sheets meet along keep neither's plane and
// a step straight through that edge would pass both. The cell's own walls stay in the uint, so the
// cells beside it read them whether it has had its turn or not.
public void sweepStops<V : ISweepVolume>(V volume, SweepPass pass, int3 cell)
{
    // The steps stopped along x, y and z between the 27 cells, a bit at the cell each leaves. A
    // step over the cascade's side is the one its cell there takes out, and one between two cells
    // past the side, of which this cascade says nothing, is stopped, so light comes in over the
    // side first.
    uint3 shut = uint3(0u);
    for (int i = 0; i < 27; i++)
    {
        int3 at = cell + int3(i % 3, i / 3 % 3, i / 9) - 1;
        int3 near = clamp(at, 0, pass.size - 1);
        uint walls = volume.stopsAt(cellIndex(volume, pass, near));
        uint3 up = any(at != near) ? uint3(1u) : (uint3(walls) >> uint3(SweepUp, SweepUp + 1u, SweepUp + 2u)) & 1u;
        shut |= select(at < 0 || at == pass.size - 1, uint3((walls & SweepOut) != 0u ? 1u : 0u), up) << uint(i);
    }
    int index = cellIndex(volume, pass, cell);
    uint stops = volume.stopsAt(index) & (SweepInside | ~((1u << SweepUp) - 1u));
    for (int i = 0; i < 27 && any(shut != 0u); i++)
    {
        int3 step = (int3(i % 3, i / 3 % 3, i / 9) - 1) * int3(1, 3, 9);
        bool open = false;
        for (int order = 0; order < 6; order++)
        {
            int at = 13;
            bool free = true;
            for (int k = 0; k < 3; k++)
            {
                int axis = (order < 3 ? order + k : order - k) % 3;
                int by = axis == 0 ? step.x : axis == 1 ? step.y : step.z;
                uint walls = axis == 0 ? shut.x : axis == 1 ? shut.y : shut.z;
                free = free && (by == 0 || ((walls >> uint(min(at, at + by))) & 1u) == 0u);
                at += by;
            }
            open = open || free;
        }
        if (!open)
            stops |= 1u << uint(i);
    }
    volume.keepStops(index, stops);
}

// How far the ways of a set go along the axis each goes most along and along the next two. All the
// ways are of one weight, and the light they bring onto a face under an even sky comes to pi as
// they are, so a closed room of one light holds it (the reaches of a way add up to 3/2 on the mean
// over the sets). Light through a small opening falls between two ways where they stand far apart,
// so of the ways that keep that sum these are the ones whose widest gap is least. The first two
// sets of 96 are each other's mirror, and so are the last two.
float3 sweepReach(int ways, int set)
{
    if (ways == 24)
        return float3(0.9082483, 0.2958759, 0.2958759);
    if (ways == 48)
        return set == 0 ? float3(0.95285, 0.2145657, 0.2145657) : float3(0.6850168, 0.6850168, 0.248);
    float3 reach = set < 2 ? float3(0.9474, 0.1075, 0.3014) : float3(0.72, 0.6277, 0.2959);
    return (set & 1) == 0 ? reach : reach.xzy;
}

// v read along axis, the next and the one after, the other way about from turned.
int3 unturned(int axis, int3 v) { return axis == 0 ? v : axis == 1 ? v.yzx : v.zxy; }

// Places are counted along the light, from the side of the cascade it comes from, so the cell
// before another lies one less on every axis whatever the way's signs. This turns one of size to
// the grid's own count and back.
int3 along(int3 signs, int3 place, int size) { return select(signs > 0, place, size - 1 - place); }

// Which way along each axis the light of an octant of the ways goes.
int3 signsOf(int octant) { return int3(octant & 1, (octant >> 1) & 1, octant >> 2) * 2 - 1; }

// The place of a block among those of a turn, which works two cascades at most. What blocks pass on
// is read within the turn, so the next turn's cascades keep theirs in its place.
int blockIndex(SweepPass pass, int3 block)
{
    int side = pass.size / SweepBlock;
    return ((pass.cascade / 2 * side + block.z) * side + block.y) * side + block.x;
}

// Where the light that leaves a block's face toward axis is kept, of the cell at place along way.
int passedIndex(SweepPass pass, int way, int axis, int3 place)
{
    int3 block = place / SweepBlock;
    int3 on = unturned(axis, place - block * SweepBlock);
    return ((blockIndex(pass, block) * SweepSet + way) * 3 + axis) * SweepLanes + on.z * SweepBlock + on.y;
}

// Where the light a cascade takes at its edge from the coarser one is kept, of the coarser one's
// cell at place, counted from the corner the light comes from and -1 along axis, after every
// block's. It is kept for every set, since the coarser one can rest while the cascade works.
int edgeIndex(SweepPass pass, int cascade, int way, int axis, int3 place)
{
    int side = pass.size / SweepBlock;
    int across = pass.size / 2 + 1;
    int3 on = unturned(axis, place) + 1;
    return (pass.cascades + 1) / 2 * side * side * side * SweepSet * 3 * SweepLanes
        + (((cascade * pass.ways + pass.set * SweepSet + way) * 3 + axis) * across + on.z) * across + on.y;
}

// Where the light a cell took along a set of the ways is kept, toward the first of the six axes.
int takenIndex(SweepPass pass, int set, int cell) { return 6 * (set * pass.cascades * pass.size * pass.size * pass.size + cell); }

// Where the light the surface by a cell sends along the set worked is kept. A surface sends each
// set what the one before brought it, and no two sets bring the same, at rest too, so what is sent
// along each is held against its own of the round before.
int sentIndex(SweepPass pass, int cell) { return pass.set * pass.cascades * pass.size * pass.size * pass.size + cell; }

int groupIndex(int3 at) { return ((at.z + 1) * 9 + at.y + 1) * 9 + at.x + 1; }

// The light along a way in the cell at place, the layer before a block, out of the block before it,
// the coarser cascade or from past the coarsest.
float3 lightBefore<V : ISweepVolume>(V volume, SweepPass pass, int way, int3 signs, float3 reach, int3 place, int axis)
{
    if (all(place >= 0))
        return lightOf(volume.passedAt(passedIndex(pass, way, axis, place)));
    if (pass.cascade == pass.cascades - 1)
        return volume.entering(float3(signs) * reach, along(signs, place, pass.size));
    int edge = place.x < 0 ? 0 : place.y < 0 ? 1 : 2;
    return lightOf(volume.passedAt(edgeIndex(pass, pass.cascade, way, edge, place >> 1)));
}

// The way out from the surfaces that stop a cell's steps, from the steps they stop.
float3 wayOut(uint stops)
{
    return float3(countbits(stops & uint3(0x1249249u, 0x1C0E07u, 0x1FFu))) - float3(countbits(stops & uint3(0x4924924u, 0x70381C0u, 0x7FC0000u)));
}

// Carries the light along one way into the cell a lane works in a slice of its block. The way's
// line crosses the slice before between four cells, each taken by how near it passes, and where a
// surface stops the step from one, the light that surface sends stands in for that cell's. A
// surface sends none behind itself. Along a way it looks away from, the cells left open stand in
// by their shares, which leaves an even light as it is. Where none is open, its own light does.
void sweepCell<V : ISweepVolume, G : ISweepGroup>(V volume, G group, SweepPass pass, int3 signs, int3 first, int axis, float2 across,
    int slice, int lane)
{
    int3 at = turned(axis, int3(slice, lane % SweepBlock, lane / SweepBlock));
    int cell = cellIndex(volume, pass, along(signs, first + at, pass.size));
    uint stops = volume.stopsAt(cell);
    float3 light = float3(0.0);
    float stopped = 0.0;
    for (int c = 0; c < 4; c++)
    {
        int3 step = turned(axis, int3(1, c & 1, c >> 1));
        float share = ((c & 1) != 0 ? across.x : 1.0 - across.x) * ((c >> 1) != 0 ? across.y : 1.0 - across.y);
        int3 to = signs * step;
        if (((stops >> uint(13 - to.x - 3 * to.y - 9 * to.z)) & 1u) != 0u)
            stopped += share;
        else
            light += share * group.lightAt(groupIndex(at - step));
    }
    if (stopped > 0.0 && stopped < 0.999 && dot(float3(signs) * turned(axis, float3(1.0, across)), wayOut(stops)) <= 0.0)
        light /= 1.0 - stopped;
    else if (stopped > 0.0)
        light += stopped * lightOf(volume.sentAt(sentIndex(pass, cell)));
    group.keepLight(groupIndex(at), light);
}

// Carries the light along one way through a block, whose first cell counted along the light is
// first, from the layer of cells before it to every cell of it, in the group's shared memory.
void carryLight<V : ISweepVolume, G : ISweepGroup>(V volume, G group, SweepPass pass, int octant, int k, int3 signs, int3 first)
{
    int way = octant * 3 + k;
    float3 most = sweepReach(pass.ways, pass.set);
    for (int lane = group.firstLane(); lane < group.endLane(); lane++)
        for (int i = lane; i < 3 * 81; i += SweepLanes)
        {
            int face = i / 81;
            int3 at = turned(face, int3(-1, i % 9 - 1, i % 81 / 9 - 1));
            // A cell before the block on two axes is filled once, by the first of them.
            if ((face > 0 && at.x < 0) || (face > 1 && at.y < 0))
                continue;
            group.keepLight(groupIndex(at), lightBefore(volume, pass, way, signs, turned(k, most), first + at, face));
        }
    group.wait();
    for (int slice = 0; slice < SweepBlock; slice++)
    {
        for (int lane = group.firstLane(); lane < group.endLane(); lane++)
            sweepCell(volume, group, pass, signs, first, k, most.yz / most.x, slice, lane);
        group.wait();
    }
}

// Keeps the light that leaves a block along one way in the cells a lane has of its three faces, and
// in those before the finer cascade's edge, which it starts from.
void leaveBlock<V : ISweepVolume, G : ISweepGroup>(V volume, G group, SweepPass pass, int octant, int k, int3 signs, int3 first, int lane)
{
    int way = octant * 3 + k;
    for (int face = 0; face < 3; face++)
    {
        int3 at = turned(face, int3(SweepBlock - 1, lane % SweepBlock, lane / SweepBlock));
        volume.keepPassed(passedIndex(pass, way, face, first + at), packLight(group.lightAt(groupIndex(at))));
    }
    if (pass.cascade == 0)
        return;
    int3 finer = along(signs, volume.cornerOf(pass.cascade - 1) / 2 - volume.cornerOf(pass.cascade)
        + select(signs > 0, int3(0), int3(pass.size / 2 - 1)), pass.size);
    int3 before = finer - 1 - first;
    for (int face = 0; face < 3; face++)
    {
        int3 at = turned(face, int3(face == 0 ? before.x : face == 1 ? before.y : before.z, lane % SweepBlock, lane / SweepBlock));
        int3 place = first + at - finer;
        if (all(at >= 0) && all(at < SweepBlock) && all(place >= -1) && all(place < pass.size / 2))
            volume.keepPassed(edgeIndex(pass, pass.cascade - 1, way, face, place), packLight(group.lightAt(groupIndex(at))));
    }
}

// The wave a block has its turn at along an octant's ways, the blocks before it counted along the
// light.
int sweepWave(SweepPass pass, int3 block, int octant)
{
    int3 turn = along(signsOf(octant), block, pass.size / SweepBlock);
    return turn.x + turn.y + turn.z;
}

// The cascade a group works in a turn. In a round of 2 turns it is every second one, the second and
// fourth and then the first and third, the groups of the finer of the two first along z, and in one
// of 4 each alone, the coarsest first. So the next coarser cascade, the one a cascade reads, always
// has the turn before its own, along the same set of the ways. The block becomes its place in the
// cascade.
void takeTurn(inout SweepPass pass, inout int3 block)
{
    int side = pass.size / SweepBlock;
    pass.cascade = int(pass.round - 1u - pass.turn % pass.round + pass.round * uint(block.z / side));
    pass.set = int((pass.turn + uint(pass.cascade)) / pass.round) % (pass.ways / SweepSet);
    block.z %= side;
}

// Whether the turn's cascade is swept, or was as many turns before as given. Once the scene changed
// it is swept along every set of the ways, and where the light its surfaces send along a set moved,
// along that one. Each finer cascade is swept after it, since it takes at its edge the light the
// next coarser one had the turn before.
bool isDue<V : ISweepVolume>(V volume, SweepPass pass, uint before)
{
    uint changed = pass.changed + pass.round * uint(pass.ways / SweepSet - 1);
    bool due = false;
    for (int c = pass.cascade; c < pass.cascades; c++)
        due = due || max(changed, volume.movedAt(c)) + pass.round + uint(c - pass.cascade) + before > pass.turn;
    return due;
}

// Works a block of a turn at a wave, along the ways of each octant whose light has reached it, the
// blocks before it counted along the light as many as the wave. A cascade takes
// 3 * (size / SweepBlock - 1) + 1 waves, and no two blocks of one pass light to each other, so
// light crosses the cascade within the turn.
//
// A cascade is worked whole or not at all (isDue). A block woken alone by the light that reaches it
// would first have to work the octants whose waves have passed, up to all eight in one wave, and a
// wave takes as long as its longest group.
public void sweepBlock<V : ISweepVolume, G : ISweepGroup>(V volume, G group, SweepPass pass, int3 block)
{
    takeTurn(pass, block);
    if (group.agreed(isDue(volume, pass, 0u) ? 1u : 0u) == 0u)
        return;
    int side = pass.size / SweepBlock;
    // The first octant to reach the block puts its light in place of the last sweep's, and the
    // others add to it.
    bool starts = true;
    for (int octant = 0; octant < 8; octant++)
        starts = starts && sweepWave(pass, block, octant) >= pass.wave;
    float weight = 4.0 * 3.14159265 / float(pass.ways);
    for (int octant = 0; octant < 8; octant++)
    {
        int3 signs = signsOf(octant);
        if (sweepWave(pass, block, octant) != pass.wave)
            continue;
        int3 first = along(signs, block, side) * SweepBlock;
        for (int k = 0; k < 3; k++)
        {
            carryLight(volume, group, pass, octant, k, signs, first);
            float3 reach = turned(k, sweepReach(pass.ways, pass.set)) * weight;
            for (int lane = group.firstLane(); lane < group.endLane(); lane++)
            {
                leaveBlock(volume, group, pass, octant, k, signs, first, lane);
                for (int i = lane; i < SweepLanes * SweepBlock; i += SweepLanes)
                {
                    float3 light = group.lightAt(groupIndex(int3(i % 8, i / 8 % 8, i / 64)));
                    for (int a = 0; a < 3; a++)
                        group.keepSum(3 * i + a, (k == 0 ? float3(0.0) : group.sumAt(3 * i + a)) + light * reach[a]);
                }
            }
            group.wait();
        }
        // Each lane adds to the same cells whatever the octant, by the grid's own count, so it
        // reads back what it wrote itself.
        for (int lane = group.firstLane(); lane < group.endLane(); lane++)
            for (int i = lane; i < SweepLanes * SweepBlock; i += SweepLanes)
            {
                int3 on = int3(i % 8, i / 8 % 8, i / 64);
                int3 summed = along(signs, on, SweepBlock);
                for (int a = 0; a < 3; a++)
                {
                    int up = signs[a] > 0 ? 1 : 0;
                    int at = takenIndex(pass, pass.set, cellIndex(volume, pass, block * SweepBlock + on)) + 2 * a;
                    float3 sum = group.sumAt(3 * ((summed.z * 8 + summed.y) * 8 + summed.x) + a);
                    volume.keepTaken(at + up, packTaken((starts ? float3(0.0) : takenOf(volume.takenAt(at + up))) + sum));
                    if (starts)
                        volume.keepTaken(at + 1 - up, uint2(0u));
                }
            }
        group.wait();
        starts = false;
    }
}

// Adds up the sets of a turn's block into the light a pixel reads, after the turn's last wave.
public void sumSets<V : ISweepVolume, G : ISweepGroup>(V volume, G group, SweepPass pass, int3 block)
{
    takeTurn(pass, block);
    if (!isDue(volume, pass, 0u))
        return;
    for (int lane = group.firstLane(); lane < group.endLane(); lane++)
        for (int face = 0; face < 6 * SweepBlock; face++)
        {
            int cell = cellIndex(volume, pass, block * SweepBlock + int3(lane % 8, lane / 8, face / 6));
            float3 sum = float3(0.0);
            for (int set = 0; set < pass.ways / SweepSet; set++)
                sum += takenOf(volume.takenAt(takenIndex(pass, set, cell) + face % 6));
            volume.keepTotal(6 * cell + face % 6, packLight(sum));
        }
}

// Gives a cell that came in with its cascade's move the light the coarser cascade's cell about it
// took along each set of the ways, in place of that of the cell that left, until the cascade has
// been swept along that set. The coarsest cascade's takes that of the nearest cell that stayed, or
// none where the eye jumped so far that none did.
void takeCoarser<V : ISweepVolume>(V volume, SweepPass pass, int3 cell)
{
    int3 corner = volume.cornerOf(pass.cascade);
    int3 before = volume.cornerBefore(pass.cascade);
    int3 stayed = clamp(corner + cell, before, before + pass.size - 1);
    if (all(stayed == corner + cell))
        return;
    int from = pass.cascade + 1 < pass.cascades ? storedIndex(pass, pass.cascade + 1, (corner + cell) >> 1) : storedIndex(pass, pass.cascade, stayed);
    bool none = pass.cascade + 1 == pass.cascades && any(abs(before - corner) >= pass.size);
    int index = cellIndex(volume, pass, cell);
    for (int set = 0; set < pass.ways / SweepSet; set++)
        for (int face = 0; face < 6; face++)
            volume.keepTaken(takenIndex(pass, set, index) + face, none ? uint2(0u) : volume.takenAt(takenIndex(pass, set, from) + face));
}

// The point of the surface by a cell and in normal its normal there, from the cell's stops, which
// are not 0. It lies as far from the cell's middle, against the normal, as the distance the field
// keeps for the cell.
//
// An engine that keeps its lamps' light works out here what the surface sends of it. The middle
// lies nearer to a lamp than the surface does, so from there a surface would send more light than
// it takes. Whether a lamp is seen may be asked from the middle, which is clear of the surface.
public float3 surfaceBy<F : IFieldVolume>(F field, int cascade, int3 cell, uint stops, out float3 normal)
{
    float4 oc = field.cornerAndCell(cascade);
    float3 middle = oc.xyz + (float3(cell) + 0.5) * oc.w;
    // The field's normal, or the way out from the steps the surface stops where the two lie
    // farther apart than one wall leaves them. By the edge of two sheets as near the middle as each
    // other the field's distance is flat, so its normal is none or points anywhere, and the cell
    // would take no light to reflect.
    normal = fieldNormalIn(field, cascade, middle);
    float3 away = wayOut(stops);
    if (dot(normal, away) < SweepAstray * length(away))
        normal = normalize(away);
    return middle - field.cellAt(cascade, cell).x * normal;
}

// Works out the light the surface by a cell sends into it, its own and its color's share of the
// light the cell last took toward it, and has the cascade swept where it moved past SweepBound.
//
// A cell takes the light on a face turned between the axes from the three it faces, by the squares
// of its normal, and not by lightOnFace. In light from all about the one falls as far short as the
// other goes over, and what goes over would come back and grow at every bounce.
//
// The light on it is that of the set of the ways the cascade was last swept along, which stands
// for all of them, so a lamp put out stops lighting the surfaces once one set was swept without it.
// In an even room a set brings its reaches' sum, 3/2 on the mean of the sets, so the one is scaled
// to what they all bring there.
void sendFrom<F : IFieldVolume, S : ISweepSurfaces, V : ISweepVolume>(F field, S surfaces, V volume, SweepPass pass, int3 cell)
{
    int index = cellIndex(volume, pass, cell);
    uint stops = volume.stopsAt(index);
    // Light neither enters nor leaves a cell whose middle lies in the surface, so the cells on
    // either side of it send for it.
    if (stops == 0u || (stops & SweepInside) != 0u)
        return;
    float3 normal;
    float3 place = surfaceBy(field, pass.cascade, cell, stops, normal);
    int sets = pass.ways / SweepSet;
    int last = (pass.set + sets - 1) % sets;
    float3 onto = float3(0.0);
    for (int a = 0; a < 3; a++)
        onto += normal[a] * normal[a] * takenOf(volume.takenAt(takenIndex(pass, last, index) + 2 * a + (normal[a] < 0.0 ? 1 : 0)));
    onto *= 1.5 * float(sets) / dot(sweepReach(pass.ways, last), float3(1.0));
    float3 color;
    float3 own = surfaces.ownLight(pass.cascade, cell, place, normal, color);
    float3 light = own + color * onto / 3.14159265;
    uint sent = packLight(light);
    float step = asfloat(((sent >> 27u) + 103u) << 23u);
    int kept = sentIndex(pass, index);
    if (all(abs(light - lightOf(volume.sentAt(kept))) <= SweepBound * step))
        return;
    volume.keepSent(kept, sent);
    volume.keepMoved(pass.cascade, pass.turn);
}

// Works out the light the surfaces of a turn's block send, before the turn's light is passed on,
// where the scene changed or the cascade was swept in its last turn and so took other light to
// reflect. A lane takes a cell of each layer, three rows on from the one before, so a flat wall
// across any axis gives each lane one and a turned one is shared out too.
public void sendLight<F : IFieldVolume, S : ISweepSurfaces, V : ISweepVolume, G : ISweepGroup>(F field, S surfaces, V volume, G group,
    SweepPass pass, int3 block)
{
    takeTurn(pass, block);
    if (!isDue(volume, pass, pass.round))
        return;
    for (int lane = group.firstLane(); lane < group.endLane(); lane++)
        for (int k = 0; k < SweepBlock; k++)
        {
            int3 cell = block * SweepBlock + int3((lane + k) % 8, (lane / 8 + 3 * k) % 8, k);
            takeCoarser(volume, pass, cell);
            sendFrom(field, surfaces, volume, pass, cell);
        }
}

// How many cells farther out than it needs to be a point is put to be clear of a surface, and how
// much less than that it may read there. The field rounds a distance, and a point put out by the
// bare need would read as short of it on a flat wall.
static const float SweepSpare = 0.02;

// How many cells out a point lies from a surface that faces it along v where the middle of the cell
// that holds the point is sure to be clear of the surface (SweepInside).
float clearOf(float3 v) { return 0.5 * dot(abs(v), float3(1.0)) + MarchHit + SweepSpare; }

// How far off a face the way back to it from a pushed point ends, in cells of the field it is asked
// in. Nearer than that the other wall of an edge is met, which counts as met SheetHalf and MarchHit
// before it.
static const float SweepBack = 0.6;

// The light onto a pixel's face that looks along way, of unit length, from the same six as
// lightOnFace has, here of all the light there is.
//
// The cells it is read from stand off the face, and light that comes past the face's edges from
// behind it crosses them beside the light before it. The face takes none of that, but the flow is
// less by it, so lightOnFace falls short there. The three sides the face looks to, by the squares
// of its normal, leave the light from behind out. Between the axes they fall short of a small
// lamp's light, which lightOnFace has whole. What a face sends of its own comes from behind it too,
// which the lesser of the two sides gives back. So the pixel takes the greater of the two.
float3 lightOnPixel(float3x3 over, float3x3 under, float3 way)
{
    float3 squares = float3(0.0);
    for (int a = 0; a < 3; a++)
        squares += way[a] * way[a] * (way[a] < 0.0 ? under[a] : over[a]);
    return max(squares, lightOnFace(over, under, way));
}

// The light toward each of two ways between the eight cells about a point counted in a cascade's
// cells from its corner, by how near each one's middle lies, and in w the share of them open to the
// cell home. The point stays near enough home for that one to have a share.
float2x4 lightBetween<L : ISweepLight>(L volume, SweepPass pass, int cascade, int3 corner, int3 home, float3 at, float2x3 ways)
{
    uint stops = volume.stopsAt(storedIndex(pass, cascade, corner + home));
    at = clamp(at - 0.5, float3(home) - 0.95, float3(home) + 0.95);
    int3 least = int3(floor(at));
    float3x3 over = float3x3(0.0);
    float3x3 under = float3x3(0.0);
    float open = 0.0;
    for (int c = 0; c < 8; c++)
    {
        int3 by = int3(c & 1, (c >> 1) & 1, c >> 2);
        int3 cell = clamp(least + by, 0, pass.size - 1);
        int3 step = cell - home;
        if (((stops >> uint(13 + step.x + 3 * step.y + 9 * step.z)) & 1u) != 0u)
            continue;
        float3 near = lerp(1.0 - (at - float3(least)), at - float3(least), float3(by));
        float share = near.x * near.y * near.z;
        open += share;
        int face = 6 * storedIndex(pass, cascade, corner + cell);
        for (int a = 0; a < 3; a++)
        {
            over[a] += share * lightOf(volume.totalAt(face + 2 * a));
            under[a] += share * lightOf(volume.totalAt(face + 2 * a + 1));
        }
    }
    return float2x4(float4(lightOnPixel(over, under, ways[0]) / max(open, 1e-6), open),
        float4(lightOnPixel(over, under, ways[1]) / max(open, 1e-6), open));
}

// The light lightAlongBoth reads of one cascade, with 1 in w, or 0 throughout where no cell about
// the place is open to it. The field is read in the place's own cascade, here finer, since a cell
// twice as wide may take a place on a thin floor for one under it.
float2x4 lightIn<F : IFieldVolume, L : ISweepLight>(F field, L volume, SweepPass pass, int cascade, int finer, float3 place, float3 normal, float2x3 ways)
{
    float4 oc = field.cornerAndCell(cascade);
    // The cell about the place whose stops say which of the others are open to it has to be clear
    // of every surface. It holds a point lifted clear of the face's own, and by an edge pushed off
    // the other wall too, along the field's slope, since a lift alone leaves the point beside that
    // wall however far it goes. A room's corner takes two pushes. Between two walls too near each
    // other for a clear cell none is read.
    float own = clearOf(normal);
    float3 face = (place - oc.xyz) / oc.w;
    float3 from = face + (own + SheetHalf) * normal;
    float d;
    int push = 0;
    for (; ; push++)
    {
        d = fieldDistanceSheetIn(field, finer, oc.xyz + from * oc.w) / oc.w;
        if (d > own - SweepSpare || push == 2)
            break;
        float3 slope;
        for (int a = 0; a < 3; a++)
        {
            float3 h = turned(a, float3(0.25, 0.0, 0.0));
            slope[a] = fieldDistanceSheetIn(field, finer, oc.xyz + (from + h) * oc.w)
                - fieldDistanceSheetIn(field, finer, oc.xyz + (from - h) * oc.w);
        }
        slope /= max(length(slope), 1e-6);
        from += max(clearOf(slope) - d, 0.0) * slope;
    }
    // A push off a box may send the point back through a thin wall that the face is on, to cells
    // that hold the light behind it.
    if (d < SheetHalf || dot(from - face, normal) < 0.0)
        return float2x4(0.0);
    // The lift passes a sheet that hangs nearer the face than it is long, and the pushes go on away
    // from that sheet, whose far side the field cannot tell from its near one. The cells there hold
    // the far side's light, so nothing is read where a surface lies on the way back to the face.
    // The steps pass over none.
    float cell = field.cornerAndCell(finer).w;
    float3 back = normalize(face - from) * cell / oc.w;
    for (float t = 2.0 * MarchHit; push > 0 && dot(from + t * back - face, normal) > SweepBack * cell / oc.w; t += 2.0 * MarchHit)
        if (fieldDistanceSheetIn(field, finer, oc.xyz + (from + t * back) * oc.w) < MarchHit * cell)
            return float2x4(0.0);
    int3 home = clamp(int3(floor(from)), 0, pass.size - 1);
    int3 corner = int3(round(oc.xyz / oc.w));
    // The light is read half a cell off the face and a cell further out, and carried on in a
    // straight line to the face. A cell of a coarse cascade is wide, and the light half of one
    // before a wall is another light than the one on it where a ledge or a strip of sun ends near.
    // It takes two reads. One group of eight cells carried on past itself would do on a wall in
    // line with the cells, and on a slanted one it would step wherever the next group takes over.
    // Neither read lies at the pushed point, which moves at once where a push sets in and would
    // draw a line along the edge.
    float off = own - MarchHit;
    float2x4 light = lightBetween(volume, pass, cascade, corner, home, face + off * normal, ways);
    float2x4 far = lightBetween(volume, pass, cascade, corner, home, face + (off + 1.0) * normal, ways);
    if (light[0].w <= 0.0)
        return float2x4(0.0);
    for (int w = 0; w < 2; w++)
    {
        // Where cells are shut off the open ones stand in for them, and a read lies elsewhere than
        // the line has it, so the line counts for less by the share of each read that is open.
        float4 near = light[w];
        float3 more = off * near.w * far[w].w * (near.xyz - far[w].xyz);
        // Beside a small bright thing the light falls so fast toward the face that a line would end
        // at no light or under it. It ends on a curve there that leaves the near read by the line's
        // slope and never comes to 0.
        float3 falls = near.xyz * near.xyz / max(near.xyz - more, float3(1e-20));
        light[w] = float4(select(more < 0.0, falls, near.xyz + more), 1.0);
    }
    return light;
}

// Between how many cells from the eye, on the axis it lies farthest along, a cascade's light goes
// over into the next coarser one's. A cascade's side lies 23 cells from the eye or farther where
// the field follows it (SceneFieldPlan.SnapCells), and no read reaches past it.
public static const float SweepFade = 16.0;
public static const float SweepReach = 21.0;

// How many cells off a cascade's middle the eye lies at the most where the field follows it, half
// a step of SceneFieldPlan.SnapCells and one cell of slack.
public static const float SweepTrail = 9.0;

// How many of a cascade's cells a place lies out, on the axis it lies farthest along, from the eye
// or from SweepTrail short of the cascade's middle, whichever is more. While the field follows the
// eye that is the eye's distance at every place, so no light shifts on a wall when the cascade
// moves. Where it trails the eye, after a jump or under a small budget, a place is given up 30
// cells from the middle, before the cascade's side.
float outOf<F : IFieldVolume>(F field, SweepPass pass, int cascade, float3 eye, float3 place)
{
    float4 oc = field.cornerAndCell(cascade);
    float3 far = max(abs(place - eye) / oc.w, abs((place - oc.xyz) / oc.w - 0.5 * float(pass.size)) - SweepTrail);
    return max(far.x, max(far.y, far.z));
}

// The light a face at place takes about each of two ways, in xyz, with 1 in w, or 0 throughout
// where surfaces shut every cell of its cascade about it. The face looks along normal, on whose
// side of it the light is read, and an engine gives the normal it shades with as the first way, so
// a normal map shapes this light too, and as the second the way its view is mirrored along, for a
// reflection. All are of unit length. The ways do not change where the light is read, so the field
// and the cells are read once for both. Where w is 0 a caller takes a neighbor's light. The coarser
// cascade's does not stand in, since its cells lie as near the same walls and see past more of
// them, so its light comes into a narrow dark gap.
public float2x4 lightAlongBoth<F : IFieldVolume, L : ISweepLight>(F field, L volume, SweepPass pass, float3 eye, float3 place, float3 normal,
    float2x3 ways)
{
    int cascade = 0;
    float most = outOf(field, pass, cascade, eye, place);
    while (cascade + 1 < pass.cascades && most >= SweepReach)
    {
        cascade++;
        most = outOf(field, pass, cascade, eye, place);
    }
    // After a jump the coarser cascade may lie where the eye was and not hold the place.
    bool goes = cascade + 1 < pass.cascades && outOf(field, pass, cascade + 1, eye, place) < SweepReach;
    float over = goes ? saturate((most - SweepFade) / (SweepReach - SweepFade)) : 0.0;
    float2x4 light = lightIn(field, volume, pass, cascade, cascade, place, normal, ways);
    if (over > 0.0 && light[0].w > 0.0)
    {
        float2x4 wider = lightIn(field, volume, pass, cascade + 1, cascade, place, normal, ways);
        for (int w = 0; w < 2; w++)
            light[w].xyz = lerp(light[w].xyz, wider[w].xyz, over * wider[w].w);
    }
    return light;
}

// The same about one way.
public float4 lightOnto<F : IFieldVolume, L : ISweepLight>(F field, L volume, SweepPass pass, float3 eye, float3 place, float3 normal,
    float3 way)
{
    return lightAlongBoth(field, volume, pass, eye, place, normal, float2x3(way, way))[0];
}
