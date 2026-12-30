// The voxel store's fill on the CPU, one pass a run over buffers of plain uints, whose threads run
// one at a time. The setup gives the pass and the order of the threads, rising, falling or strewn,
// so a test reads whether the order changes a cell.
import rc_voxel_fill;

// The pass, its threads, the order and a stride that shares no factor with the threads.
RWStructuredBuffer<uint> setup;
RWStructuredBuffer<uint> batch;
RWStructuredBuffer<uint> chunks;
// A triangle's corners, the bits of its open edges and the codes of its corners' colors, 13 floats.
RWStructuredBuffer<float> triangles;
// A copy's matrix in three rows, the code of its tint, the part of its picture that stands, its own
// light and whether it is met from both sides, 16 floats.
RWStructuredBuffer<float> copies;
RWStructuredBuffer<uint> entries;
RWStructuredBuffer<uint> regions;
RWStructuredBuffer<uint> counts;
RWStructuredBuffer<uint> touched;
RWStructuredBuffer<uint> cuts;
RWStructuredBuffer<uint> pairs;
RWStructuredBuffer<uint> pieces;
RWStructuredBuffer<uint> cells;
RWStructuredBuffer<uint> fulls;
RWStructuredBuffer<uint> list;
RWStructuredBuffer<uint> picked;
RWStructuredBuffer<uint> tops;
RWStructuredBuffer<uint> blocks;
RWStructuredBuffer<uint> bricks;
RWStructuredBuffer<uint> records;
RWStructuredBuffer<uint> held;
RWStructuredBuffer<uint> pages;

struct Uints : IVoxelAtomics, IVoxelRows
{
    RWStructuredBuffer<uint> uints;

    uint load(uint index) { return uints[index]; }
    void store(uint index, uint value) { uints[index] = value; }
    uint add(uint index, uint value)
    {
        uint was = uints[index];
        uints[index] = was + value;
        return was;
    }
    void join(uint index, uint value) { uints[index] |= value; }
    void most(uint index, uint value) { uints[index] = max(uints[index], value); }
    void clear(uint index)
    {
        for (uint k = 0u; k < 4u; k++)
            uints[4u * index + k] = 0u;
    }
};

struct Triangles : IVoxelTriangles
{
    float3 moved(uint copy, uint at)
    {
        float4 p = float4(triangles[at], triangles[at + 1u], triangles[at + 2u], 1.0);
        uint m = 16u * copy;
        return float3(dot(float4(copies[m], copies[m + 1u], copies[m + 2u], copies[m + 3u]), p),
            dot(float4(copies[m + 4u], copies[m + 5u], copies[m + 6u], copies[m + 7u]), p),
            dot(float4(copies[m + 8u], copies[m + 9u], copies[m + 10u], copies[m + 11u]), p));
    }

    VoxelTriangle triangleAt(uint copy, uint triangle)
    {
        uint at = 13u * triangle, m = 16u * copy;
        VoxelTriangle t;
        t.a = moved(copy, at);
        t.b = moved(copy, at + 3u);
        t.c = moved(copy, at + 6u);
        t.openEdges = uint(triangles[at + 9u]);
        t.both = copies[m + 15u] > 0.5;
        t.color = (voxelLinear(uint(triangles[at + 10u])) + voxelLinear(uint(triangles[at + 11u])) + voxelLinear(uint(triangles[at + 12u]))) / 3.0
            * voxelLinear(uint(copies[m + 12u]));
        t.stands = copies[m + 13u];
        t.glow = copies[m + 14u];
        return t;
    }
};

Uints over(RWStructuredBuffer<uint> uints)
{
    Uints all;
    all.uints = uints;
    return all;
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID)
{
    uint pass = setup[0], many = setup[1], i = id.x;
    if (i >= many)
        return;
    if (setup[2] == 1u)
        i = many - 1u - i;
    if (setup[2] == 2u)
        i = (i * setup[3] + many / 3u) % many;
    switch (pass)
    {
    case 0: cutVoxelTriangles(over(batch), over(chunks), Triangles(), over(entries), over(regions), over(counts), over(cuts), over(pairs), over(touched), i / 64u, i % 64u); break;
    case 1: openVoxelRegions(over(batch), over(regions), over(touched), over(held), over(pages), over(tops), over(blocks)); break;
    case 2: layVoxelSlots(over(batch), over(regions), over(touched), over(counts), over(blocks), over(bricks), over(list), i); break;
    case 3: markVoxelCells(over(batch), over(regions), over(counts), over(cuts), over(pairs), over(blocks), over(bricks), i); break;
    case 4: rankVoxelCells(over(batch), over(regions), over(counts), over(list), over(bricks), over(cells), i); break;
    case 5: wipeVoxelCells(over(batch), over(counts), over(cells), i); break;
    case 6: splitVoxelPieces(over(batch), over(regions), over(counts), over(cuts), over(pairs), over(blocks), over(bricks), over(pieces), over(cells), i); break;
    case 7: turnVoxelFirst(over(batch), over(counts), over(cuts), over(pieces), over(cells), i); break;
    case 8: joinVoxelFirst(over(batch), over(counts), over(cuts), over(pieces), over(cells), i); break;
    case 9: turnVoxelSecond(over(batch), over(counts), over(cuts), over(pieces), over(cells), i); break;
    case 10: joinVoxelSecond(over(batch), over(counts), over(cuts), over(pieces), over(cells), i); break;
    case 11: settleVoxelCells(over(batch), over(regions), over(counts), over(cells), over(bricks), over(fulls), i); break;
    case 12: pickVoxelPieces(over(batch), over(counts), over(pieces), over(cells), over(picked), i); break;
    case 13: shutVoxelParts(over(batch), over(regions), over(counts), over(cuts), over(pieces), over(cells), over(picked), over(fulls), i); break;
    case 14: closeVoxelCells(over(batch), over(regions), over(counts), over(cells), over(fulls), i); break;
    case 15: seatVoxelRegions(over(batch), over(regions), over(held), over(pages), over(tops)); break;
    case 16: shareVoxelRecords(over(regions), over(counts), over(list), over(bricks), i); break;
    case 17: writeVoxelRecords(over(batch), over(regions), over(counts), over(cells), over(fulls), over(bricks), over(records), i); break;
    default: leapVoxelRegions(over(batch), over(tops), i); break;
    }
}
