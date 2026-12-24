// What a cell of the scene's distance field keeps of the triangles near it and what it resolves to.
// The splat gives each cell within the band of a triangle a code, a uint ordered so the least any
// triangle gives is the one the cell keeps by an atomic minimum, and the resolve turns the code
// kept, with the code of the face the cell lies straight behind, into the distance a reader
// marches, below zero inside a mesh.
module rc_field_code;

// The code's fields, from its highest bits down. The distance from the cell's middle to the
// triangle's nearest point, in 1024ths of a cell, lies above this bit.
public static const uint DistanceShift = 19;

// Set where a double-sided face's nearest point to the cell lies off its plane's inside, on its
// rim or a corner of it, where its plane would stand past the face.
public static const uint Rim = 0x40000u;

// Set where the face is double-sided, a sheet with no inside, held at its distance with its plane.
public static const uint DoubleSided = 0x20000u;

// Set where the cell lies in front of a face, or on the side of a double-sided face's plane its
// face looks toward. Clear sorts first, so of two faces as near, one the cell lies behind wins,
// the cell being inside some mesh.
public static const uint Front = 0x10000u;

// The face's way in eight bits (wayCode) lies above this bit, and the instance's seven bits below
// it, so of two meshes' faces alike in all but the instance, as two boxes' sides in one plane, the
// same one keeps the cell in every run, whichever thread writes first.
public static const uint WayShift = 8;
public static const uint InstanceMask = 127u;

// The code a cell no triangle comes within the band of keeps, which resolves to the band's distance
// and keeps no plane.
public static const uint EmptyCode = 0xFFFFFFFFu;

// How far beyond its offset a double-sided face's plane is kept in a cell, in cells, so the vector
// of its way and its offset is never of no length (sheetOf).
public static const float SheetLength = 2.0;

// The point of the triangle abc nearest p, as Ericson's Real-Time Collision Detection finds it by
// the region of the triangle's plane p falls in, and in open whether that point lies on an edge the
// triangle shares with no other, as openEdges says of ab, bc and ca, or on a corner of one.
public float3 nearestOnTriangle(float3 p, float3 a, float3 b, float3 c, bool3 openEdges, out bool open)
{
    float3 ab = b - a, ac = c - a, ap = p - a;
    float d1 = dot(ab, ap), d2 = dot(ac, ap);
    open = openEdges.x || openEdges.z;
    if (d1 <= 0.0 && d2 <= 0.0)
        return a;
    float3 bp = p - b;
    float d3 = dot(ab, bp), d4 = dot(ac, bp);
    open = openEdges.x || openEdges.y;
    if (d3 >= 0.0 && d4 <= d3)
        return b;
    float vc = d1 * d4 - d3 * d2;
    open = openEdges.x;
    if (vc <= 0.0 && d1 >= 0.0 && d3 <= 0.0)
        return a + ab * (d1 / (d1 - d3));
    float3 cp = p - c;
    float d5 = dot(ab, cp), d6 = dot(ac, cp);
    open = openEdges.y || openEdges.z;
    if (d6 >= 0.0 && d5 <= d6)
        return c;
    float vb = d5 * d2 - d1 * d6;
    open = openEdges.z;
    if (vb <= 0.0 && d2 >= 0.0 && d6 <= 0.0)
        return a + ac * (d2 / (d2 - d6));
    float va = d3 * d6 - d5 * d4;
    open = openEdges.y;
    if (va <= 0.0 && (d4 - d3) >= 0.0 && (d5 - d6) >= 0.0)
        return b + (c - b) * ((d4 - d3) / ((d4 - d3) + (d5 - d6)));
    open = false;
    float denominator = 1.0 / (va + vb + vc);
    return a + ab * (vb * denominator) + ac * (vc * denominator);
}

// A face's way in eight bits, four along each side of the octahedron the sphere is folded onto,
// enough to tell faces that look apart from faces that meet square.
public uint wayCode(float3 n)
{
    n /= abs(n.x) + abs(n.y) + abs(n.z);
    float2 o = n.z >= 0.0 ? n.xy : (1.0 - abs(n.yx)) * float2(n.x >= 0.0 ? 1.0 : -1.0, n.y >= 0.0 ? 1.0 : -1.0);
    uint2 q = min(uint2((o * 0.5 + 0.5) * 16.0), uint2(15u));
    return q.x | (q.y << 4);
}

// The way the eight bits of wayCode stand for, the middle of their square of the octahedron.
public float3 wayOf(uint bits)
{
    float2 o = (float2(float(bits & 15u), float((bits >> 4) & 15u)) + 0.5) / 16.0 * 2.0 - 1.0;
    float3 n = float3(o, 1.0 - abs(o.x) - abs(o.y));
    if (n.z < 0.0)
        n.xy = (1.0 - abs(n.yx)) * float2(n.x >= 0.0 ? 1.0 : -1.0, n.y >= 0.0 ? 1.0 : -1.0);
    return normalize(n);
}

// The way a cell keeps of the sheet whose plane it keeps before the paint gives it one, the most a
// uint holds, which no way sheetWayCode gives reaches, so the least of a cell's ways is a sheet's.
public static const uint EmptySheetWay = 0xFFFFFFFFu;

// A sheet's way in 32 bits, 16 along each side of the octahedron the sphere is folded onto, an
// axis's way kept whole. A cell keeps a sheet's plane through its own middle, and eight bits read
// at their square's middle lean a plane, so two cells beside each other along one sheet would hold
// planes standing apart where they meet.
public uint sheetWayCode(float3 n)
{
    n /= abs(n.x) + abs(n.y) + abs(n.z);
    float2 o = n.z >= 0.0 ? n.xy : (1.0 - abs(n.yx)) * float2(n.x >= 0.0 ? 1.0 : -1.0, n.y >= 0.0 ? 1.0 : -1.0);
    uint2 q = uint2(round(saturate(o * 0.5 + 0.5) * 65534.0));
    return q.x | (q.y << 16);
}

// The way the 32 bits of sheetWayCode stand for.
public float3 sheetWayOf(uint bits)
{
    float2 o = float2(float(bits & 0xFFFFu), float(bits >> 16)) / 65534.0 * 2.0 - 1.0;
    float3 n = float3(o, 1.0 - abs(o.x) - abs(o.y));
    if (n.z < 0.0)
        n.xy = (1.0 - abs(n.yx)) * float2(n.x >= 0.0 ? 1.0 : -1.0, n.y >= 0.0 ? 1.0 : -1.0);
    return normalize(n);
}

// Whether the triangle abc holds a surface. One of next to no area beside its longest side, as a
// sphere's last row has at a pole whose corners the rounding of sin(pi) leaves apart, has a face
// turned whichever way that rounding took it, which at a distance the triangles about it share
// would say cells outside lie behind it, and is passed over.
public bool holdsSurface(float3 a, float3 b, float3 c)
{
    float3 face = cross(b - a, c - a);
    float longest = max(dot(b - a, b - a), max(dot(c - b, c - b), dot(a - c, a - c)));
    return dot(face, face) > 1e-8 * longest * longest;
}

// The code the cell whose middle is p, cell wide, takes of the triangle abc of the instance given,
// its corners in the world, with in distance how far the cell lies from the triangle, which a cell
// past the band takes nothing at, and in behind the code of the face the cell lies straight behind,
// its distance in 1024ths of a cell above its way's eight bits, or EmptyCode where it does not.
public uint cellCode(float3 p, float3 a, float3 b, float3 c, bool3 openEdges, bool doubleSided, uint instance, float cell,
    out float distance, out uint behind)
{
    float3 face = cross(b - a, c - a);
    float faceLength = length(face);
    bool sided = !doubleSided && dot(face, face) > 1e-20;
    uint way = dot(face, face) > 1e-20 ? wayCode(face) : 0u;
    bool open;
    float3 q = nearestOnTriangle(p, a, b, c, openEdges, open);
    float d = length(p - q);
    distance = d;
    // A cell lies behind a face only where the way from the face's nearest point to it lies within
    // 60 degrees of straight back, so where an edge or a corner is nearest a face the way runs
    // along does not put the cell inside, and one whose nearest point lies on an open edge, as a
    // ground plane's rim, is in front. A double-sided face's front bit is the side of its plane the
    // cell lies on, and its rim bit is set where the way from its nearest point leaves the plane's
    // normal.
    uint front = sided ? (!open && dot(p - q, face) < -0.5 * d * faceLength ? 0u : 1u) : (dot(p - a, face) >= 0.0 ? 1u : 0u);
    uint rim = !sided && abs(dot(p - q, face)) < 0.999 * d * faceLength ? 1u : 0u;
    uint tenths = uint(d / cell * 1024.0);
    // Straight behind, its nearest point inside the face and not on an edge, as a wall's far face
    // lies behind a cell by its near one, which the resolve reads for a wall thinner than a cell.
    behind = sided && front == 0u && dot(p - q, face) < -0.999 * d * faceLength ? (tenths << WayShift) | way : EmptyCode;
    return (tenths << DistanceShift) | (rim * Rim) | (sided ? 0u : DoubleSided) | (front * Front) | (way << WayShift) | (instance & InstanceMask);
}

// The distance a cell's code resolves to, cell wide, held to band cells, from the least code the
// cell kept and the least code of a face it lies straight behind. A double-sided face is held at
// its distance, its plane kept beside it (sheetOf). A cell in front of one face and straight behind
// another that looks the other way, less than a cell beyond it, lies against a wall thinner than a
// cell, held as a sheet is at thinHold either side of the wall's middle, so a ray between the cells
// on either side meets it, where the faces of a box's edge, which meet square, do not make one.
// thinHold is half a cell, since with less a march may pass a thin wall that stands at a slant to
// the cells. A cell behind its nearest face lies inside and is below zero.
public float resolvedDistance(uint code, uint behind, float cell, float band, float thinHold)
{
    float d = min(float(code >> DistanceShift) / 1024.0, band) * cell;
    float beyond = float(behind >> WayShift) / 1024.0 * cell;
    bool thin = (code & (DoubleSided | Front)) == Front && behind != EmptyCode && beyond - d < cell
        && dot(wayOf(code >> WayShift), wayOf(behind)) < -0.7;
    if ((code & DoubleSided) != 0u)
        return d;
    if (thin)
        return (d + beyond) * 0.5 - thinHold;
    return (code & Front) == 0u ? -d : d;
}

// The distances of a cascade's cells as the resolve made them, which the pinch reads about a cell,
// an engine's over its own images or the codes it kept.
public interface IResolvedCells
{
    // The cells along each side of the cascade.
    int size();

    // A cell's distance, below zero inside.
    float resolvedAt(int3 at);
}

// The axis of an index, made from it and kept in no array, since an array a function keeps lies in
// a thread's own memory, which one device reads wrong (README, Binding it in your engine).
int3 axisOf(int a)
{
    return int3(a == 0 ? 1 : 0, a == 1 ? 1 : 0, a == 2 ? 1 : 0);
}

// How far apart the distances of two cells beside each other may lie at the most, in cells, where
// both are to one solid, their middles a cell apart, with room for what the codes round.
static const float PinchStep = 1.0 + 1.0 / 64.0;

// Whether a cell outside every surface lies between two cells beside it along two axes that lie
// inside one, while the cell across the diagonal from it lies outside and no nearer a surface. Two
// blocks that meet along an edge leave that pattern in the cells about it. Such a cell is held
// inside at its distance, so a march through the edge between the two blocks meets the field there,
// where between the four cells about the edge the distance never falls below zero, and a march
// from the floor on one side of a wall whose halves meet along one edge would see part of a lamp on
// the other side and light the floor about the edge, which no light reaches.
//
// The nearer of the two open cells closes the edge with the two inside, and two as near as each
// other are both held. Where an edge runs steeply across the cells the nearer one changes sides
// from layer to layer, and a few marches pass between.
//
// A room's corner leaves the pattern too, and its cell, held inside, would send a read of the light
// there out through the wall or the floor. Between walls thinner than a cell, whose cells read a
// hair inside, the cell across from the room's lies next to both walls, so it is the one held as a
// rule. Where the walls lie so among the cells that the room's own is as near or nearer, that one
// is held and the corner takes no light.
// Between walls of single faces it is nearest to their open edges, which it reads as in front of
// it, and may lie farther off than the room's. It then differs from a cell behind the faces by more
// than the way between the two, which no distance to a solid does (PinchStep).
public bool pinched<R : IResolvedCells>(R cells, int3 c, float cell)
{
    int size = cells.size();
    float most = PinchStep * cell;
    float own = cells.resolvedAt(c);
    [loop]
    for (int a = 0; a < 3; a++)
        [loop]
        for (int b = a + 1; b < 3; b++)
            [loop]
            for (int signs = 0; signs < 4; signs++)
            {
                int3 one = c + axisOf(a) * ((signs & 1) != 0 ? 1 : -1);
                int3 other = c + axisOf(b) * ((signs & 2) != 0 ? 1 : -1);
                int3 across = one + other - c;
                if (any(min(min(one, other), across) < 0) || any(max(max(one, other), across) >= size))
                    continue;
                // The two that must lie inside are asked first and one by one, so an open cell far
                // from every surface, as most are, reads one cell a pair.
                float first = cells.resolvedAt(one);
                if (first >= 0.0)
                    continue;
                float second = cells.resolvedAt(other);
                if (second >= 0.0)
                    continue;
                float past = cells.resolvedAt(across);
                if (past > 0.0 && own <= past && past - min(first, second) <= most)
                    return true;
            }
    return false;
}

// The plane of the double-sided face a code is of, where its nearest point lies on the face's
// inside, its way times two cells more than the plane's offset from the cell's middle along it, in
// cells, or nothing where the face is not double-sided, is nearest at its rim, past which the plane
// would stand where no face does, or lies a cell or more off, where a march within the cell comes
// no nearer it than half a cell. A march through the field meets the plane where it passes the
// cell, from either side, wherever the sheet lies between the cells' middles.
public float3 sheetOf(uint code)
{
    if (!holdsSheet(code))
        return float3(0.0);
    float offset = float(code >> DistanceShift) / 1024.0;
    return wayOf(code >> WayShift) * (((code & Front) != 0u ? -offset : offset) + SheetLength);
}

// Whether a code is of a double-sided face whose plane a cell keeps (sheetOf).
public bool holdsSheet(uint code)
{
    return (code & (Rim | DoubleSided)) == DoubleSided && (code >> DistanceShift) < 1024u;
}

// The plane of the double-sided face a code is of (sheetOf) along the way the paint kept of the
// sheet whose code the cell kept (sheetWayCode), or along the code's own eight bits where it kept
// none, so a sheet's cells keep one plane and a march along it reads its distance even.
public float3 sheetOf(uint code, uint way)
{
    float3 coded = sheetOf(code);
    return way == EmptySheetWay ? coded : sheetWayOf(way) * length(coded);
}
