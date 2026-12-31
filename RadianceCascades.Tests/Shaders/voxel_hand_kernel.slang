// The voxel store's fill and walk over buffers bound as an engine binds them, those whose uints
// several threads change as atomics and the cells as uint4 for the pass that clears them, so a
// compile of this kernel holds that each pass takes them on every target the tests compile to. The
// CPU's compile takes no atomics, so voxel_fill_cpu.slang runs the passes over plain uints. Its
// entry is test, as every kernel's of the tests is, since the compile names it and Metal reserves
// main.
import rc_voxel_store;
import rc_voxel_fill;
import rc_voxel_copies;
import rc_voxel_walk;

StructuredBuffer<uint> batch;
StructuredBuffer<uint> chunks;
StructuredBuffer<uint> entries;
StructuredBuffer<float4> points;
RWStructuredBuffer<Atomic<uint>> regions;
RWStructuredBuffer<Atomic<uint>> counts;
RWStructuredBuffer<Atomic<uint>> touched;
RWStructuredBuffer<uint> cuts;
RWStructuredBuffer<uint> pairs;
RWStructuredBuffer<uint> pieces;
RWStructuredBuffer<Atomic<uint>> cells;
RWStructuredBuffer<uint4> rows;
RWStructuredBuffer<Atomic<uint>> fulls;
RWStructuredBuffer<uint> list;
RWStructuredBuffer<uint> picked;
RWStructuredBuffer<uint> tops;
RWStructuredBuffer<uint> blocks;
RWStructuredBuffer<Atomic<uint>> bricks;
RWStructuredBuffer<uint> records;
RWStructuredBuffer<uint> held;
RWStructuredBuffer<uint> pages;
RWStructuredBuffer<Atomic<uint>> copies;
StructuredBuffer<uint> standing;
RWStructuredBuffer<float4> met;

struct Sent
{
    uint pass;
    uint levels;
    uint side;
    float cell;
    VoxelCopyShape copies;
};
ConstantBuffer<Sent> sent;

struct Read : IVoxelReads
{
    StructuredBuffer<uint> uints;

    uint load(uint index) { return uints[index]; }
};

struct Write : IVoxelWrites
{
    RWStructuredBuffer<uint> uints;

    uint load(uint index) { return uints[index]; }
    void store(uint index, uint value) { uints[index] = value; }
};

struct Shared : IVoxelAtomics
{
    RWStructuredBuffer<Atomic<uint>> uints;

    uint load(uint index) { return uints[index].load(); }
    void store(uint index, uint value) { uints[index].store(value); }
    uint add(uint index, uint value) { return uints[index].add(value); }
    void join(uint index, uint value) { uints[index].or(value); }
    void most(uint index, uint value) { uints[index].max(value); }
};

struct Claims : IVoxelClaims
{
    uint load(uint index) { return copies[index].load(); }
    void store(uint index, uint value) { copies[index].store(value); }
    uint add(uint index, uint value) { return copies[index].add(value); }
    void join(uint index, uint value) { copies[index].or(value); }
    void most(uint index, uint value) { copies[index].max(value); }
    void least(uint index, uint value) { copies[index].min(value); }
    uint put(uint index, uint value) { return copies[index].exchange(value); }
    uint swap(uint index, uint expected, uint desired) { return copies[index].compareExchange(expected, desired); }
};

struct Rows : IVoxelRows
{
    void clear(uint index) { rows[index] = uint4(0u); }
};

struct Triangles : IVoxelTriangles
{
    VoxelTriangle triangleAt(uint copy, uint triangle)
    {
        float4 a = points[3u * triangle], b = points[3u * triangle + 1u], c = points[3u * triangle + 2u];
        VoxelTriangle t;
        t.a = a.xyz + float(copy);
        t.b = b.xyz + float(copy);
        t.c = c.xyz + float(copy);
        t.openEdges = asuint(a.w);
        t.both = false;
        t.color = voxelLinear(asuint(b.w));
        t.stands = c.w;
        t.glow = 0.0;
        return t;
    }
};

struct Store : IVoxelStore
{
    uint levels() { return sent.levels; }
    int side() { return int(sent.side); }

    VoxelLevel levelAt(uint level)
    {
        VoxelLevel l;
        l.cell = sent.cell * float(1u << level);
        l.corner = float3(-0.5 * float(sent.side) * l.cell);
        l.top = level * 512u;
        return l;
    }

    uint topAt(uint index) { return tops[index]; }
    uint blockAt(uint index) { return blocks[index]; }
    uint brickAt(uint index) { return bricks[index].load(); }
    uint recordAt(uint index) { return records[index]; }
};

Read reads(StructuredBuffer<uint> uints)
{
    Read all;
    all.uints = uints;
    return all;
}
Write writes(RWStructuredBuffer<uint> uints)
{
    Write all;
    all.uints = uints;
    return all;
}
Shared shares(RWStructuredBuffer<Atomic<uint>> uints)
{
    Shared all;
    all.uints = uints;
    return all;
}

[shader("compute")]
[numthreads(64, 1, 1)]
void test(uint3 id : SV_DispatchThreadID, uint3 group : SV_GroupID, uint3 local : SV_GroupThreadID)
{
    uint i = id.x;
    switch (sent.pass)
    {
    case 0: cutVoxelTriangles(reads(batch), reads(chunks), Triangles(), reads(entries), shares(regions), shares(counts), writes(cuts), writes(pairs), shares(touched), group.x, local.x); break;
    case 1:
        if (i == 0u)
            openVoxelRegions(reads(batch), shares(regions), shares(touched), writes(held), writes(pages), writes(tops), writes(blocks));
        break;
    case 2: layVoxelSlots(reads(batch), shares(regions), shares(touched), shares(counts), writes(blocks), shares(bricks), writes(list), i); break;
    case 3: markVoxelCells(reads(batch), shares(regions), shares(counts), writes(cuts), writes(pairs), writes(blocks), shares(bricks), i); break;
    case 4: rankVoxelCells(reads(batch), shares(regions), shares(counts), writes(list), shares(bricks), shares(cells), i); break;
    case 5: wipeVoxelCells(reads(batch), shares(counts), Rows(), i); break;
    case 6: splitVoxelPieces(reads(batch), shares(regions), shares(counts), writes(cuts), writes(pairs), writes(blocks), shares(bricks), writes(pieces), shares(cells), i); break;
    case 7: turnVoxelFirst(reads(batch), shares(counts), writes(cuts), writes(pieces), shares(cells), i); break;
    case 8: joinVoxelFirst(reads(batch), shares(counts), writes(cuts), writes(pieces), shares(cells), i); break;
    case 9: turnVoxelSecond(reads(batch), shares(counts), writes(cuts), writes(pieces), shares(cells), i); break;
    case 10: joinVoxelSecond(reads(batch), shares(counts), writes(cuts), writes(pieces), shares(cells), i); break;
    case 11: settleVoxelCells(reads(batch), shares(regions), shares(counts), shares(cells), shares(bricks), shares(fulls), i); break;
    case 12: pickVoxelPieces(reads(batch), shares(counts), writes(pieces), shares(cells), writes(picked), i); break;
    case 13: shutVoxelParts(reads(batch), shares(regions), shares(counts), writes(cuts), writes(pieces), shares(cells), writes(picked), shares(fulls), i); break;
    case 14: closeVoxelCells(reads(batch), shares(regions), shares(counts), shares(cells), shares(fulls), i); break;
    case 15:
        if (i == 0u)
            seatVoxelRegions(reads(batch), shares(regions), writes(held), writes(pages), writes(tops));
        break;
    case 16: shareVoxelRecords(shares(regions), shares(counts), writes(list), shares(bricks), i); break;
    case 17: writeVoxelRecords(reads(batch), shares(regions), shares(counts), shares(cells), shares(fulls), shares(bricks), writes(records), i); break;
    case 18: leapVoxelRegions(reads(batch), writes(tops), i); break;
    case 19: emptyVoxelGrids(sent.copies, Claims(), i); break;
    case 20: standVoxelCopies(sent.copies, Claims(), i); break;
    case 21:
    {
        float4 from = points[2u * i], way = points[2u * i + 1u];
        VoxelMet m = walkVoxelsAndCopies(Store(), sent.copies, reads(standing), from.xyz, way.xyz, way.w, float3(0.0), false, i);
        met[2u * i] = float4(m.place, float(m.kind));
        met[2u * i + 1u] = float4(m.color + m.face, m.glow + float(m.level + m.copy) + (voxelCopyAbout(sent.copies, reads(standing), from.xyz) ? 1.0 : 0.0));
        break;
    }
    default:
    {
        float4 from = points[2u * i], way = points[2u * i + 1u];
        VoxelMet m = walkVoxels(Store(), from.xyz, way.xyz, way.w, float3(0.0), false, i);
        met[2u * i] = float4(m.place, float(m.kind));
        met[2u * i + 1u] = float4(m.color + m.face, m.glow + float(m.level));
        break;
    }
    }
}
