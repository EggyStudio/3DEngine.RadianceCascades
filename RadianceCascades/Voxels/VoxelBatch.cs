using System.Numerics;

namespace RadianceCascades;

/// <summary>
/// A batch of the voxel store's fill, the regions it fills at any of the store's levels and the
/// triangles that may reach them, laid out as the uints the passes read, with the dispatches that
/// run it.
/// </summary>
/// <remarks>
/// <para>
/// An engine adds the levels a frame fills regions of, those regions, and the triangles of each
/// level, then uploads <see cref="Uints"/>, <see cref="Entries"/>, <see cref="Regions"/>,
/// <see cref="Chunks"/> and <see cref="Counts"/>, writes zeros to the touched bricks'
/// <see cref="TouchedUints"/> uints a region, and runs <see cref="Steps"/>. One batch over several
/// levels takes the passes once, where a batch a level takes them once for each.
/// </para>
/// <para>
/// A batch fills a region by eighths, 32 cells a side, so an engine that bounds the work of a frame
/// bounds it by the pieces of the eighths it asks for (<see cref="VoxelStoreShape.Pieces"/>). A
/// single region of a street of small things holds 530,000 pieces, and its eighths may come in
/// batches of several frames. Rays find the region once all eight are in.
/// </para>
/// <para>
/// A batch fills the store's levels or things that move, since all of its boxes have as many cells
/// a side. A thing's widths stand in it as levels do, which <see cref="VoxelCopies.Fill"/> names.
/// </para>
/// </remarks>
/// <param name="shape">The shape of the store the batch fills.</param>
/// <param name="things">
/// Whether it fills things, whose boxes have <see cref="VoxelStoreShape.ThingSide"/> cells a side.
/// </param>
public sealed class VoxelBatch(VoxelStoreShape shape, bool things = false)
{
    /// <summary>
    /// The uint of a batch its levels' rows start at, as the Slang <c>BatchLevelAt</c>.
    /// </summary>
    public const int LevelAt = 16;

    /// <summary>
    /// The uints of a level's row, as the Slang <c>LevelUints</c>.
    /// </summary>
    public const int LevelUints = 12;

    /// <summary>
    /// The uints of a region's row, as the Slang <c>RegionUints</c>.
    /// </summary>
    public const int RegionUints = 48;

    /// <summary>
    /// The uint of a region's row that says which pools refused it, as the Slang
    /// <c>RegionRefused</c>.
    /// </summary>
    public const int RefusedAt = 5;

    /// <summary>
    /// The uints that keep which bricks of a region a batch's triangles touch, a bit a brick, as
    /// the Slang <c>TouchedUints</c>.
    /// </summary>
    public const int TouchedUints = 16;

    /// <summary>
    /// The uints of the counts, four for each kind a pass goes over.
    /// </summary>
    public const int CountUints = 28;

    /// <summary>
    /// The triangles of a chunk, one group of <see cref="VoxelPass.Cut"/>.
    /// </summary>
    public const int ChunkTriangles = 64;

    private const int ChunkUints = 6;
    private const uint Anew = 256;

    private readonly List<uint> levels = [];
    private readonly List<uint> regions = [];
    private readonly List<uint> chunks = [];
    private readonly List<uint> entries = [];

    /// <summary>
    /// The shape of the store the batch fills.
    /// </summary>
    public VoxelStoreShape Shape { get; } =
        shape.Fault is { } fault ? throw new ArgumentException(fault, nameof(shape)) : shape;

    /// <summary>
    /// Whether the batch fills things and not the store's levels.
    /// </summary>
    public bool OfThings => things;

    /// <summary>
    /// The cells a side of each box the batch fills.
    /// </summary>
    public int Side => things ? VoxelStoreShape.ThingSide : Shape.Side;

    /// <summary>
    /// The regions of each box the batch fills.
    /// </summary>
    public int LevelRegions => things ? VoxelStoreShape.ThingRegions : Shape.LevelRegions;

    /// <summary>
    /// The levels the batch names.
    /// </summary>
    public int LevelCount => levels.Count / LevelUints;

    /// <summary>
    /// The regions the batch fills.
    /// </summary>
    public int RegionCount => regions.Count / RegionUints;

    /// <summary>
    /// The chunks of triangles the batch goes over.
    /// </summary>
    public int ChunkCount => chunks.Count / ChunkUints;

    /// <summary>
    /// Names a level to the batch and gives its row, by which its regions and triangles are added.
    /// </summary>
    /// <param name="cell">The width of its cells.</param>
    /// <param name="corner">The corner of its box.</param>
    /// <param name="top">The store's first entry of its regions.</param>
    /// <param name="solid">
    /// Whether its full cells stop every ray, as the coarsest level's do, whose cells are too wide
    /// for their open parts to say what lies beside them.
    /// </param>
    /// <param name="innerFrom">The first brick along each axis it leaves out, by default
    /// none.</param>
    /// <param name="innerTo">
    /// One past the last brick it leaves out. A level leaves out what a finer level's box holds but
    /// for a rim of one of the finer level's regions, since a ray reads that place from the finer
    /// one.
    /// </param>
    public int AddLevel(float cell, Vector3 corner, int top, bool solid = false,
        (int X, int Y, int Z) innerFrom = default, (int X, int Y, int Z) innerTo = default)
    {
        if (!things && LevelCount == Shape.Levels)
            throw new InvalidOperationException($"A batch names each of the store's {Shape.Levels} levels once at most.");
        if (things && LevelCount == Math.Min(Shape.ThingWidths, VoxelStoreShape.BatchWidths))
            throw new InvalidOperationException($"A batch fills {LevelCount} widths of things at most.");
        if (top < 0 || top + LevelRegions > Shape.Entries)
            throw new ArgumentOutOfRangeException(nameof(top), top, $"The store has {Shape.Entries} entries, and a level takes {LevelRegions} of them.");
        levels.AddRange(
        [
            BitConverter.SingleToUInt32Bits(cell), BitConverter.SingleToUInt32Bits(corner.X), BitConverter.SingleToUInt32Bits(corner.Y),
            BitConverter.SingleToUInt32Bits(corner.Z), (uint)top, solid ? 1u : 0u, (uint)innerFrom.X, (uint)innerFrom.Y, (uint)innerFrom.Z,
            (uint)innerTo.X, (uint)innerTo.Y, (uint)innerTo.Z,
        ]);
        entries.AddRange(new uint[LevelRegions]);
        return LevelCount - 1;
    }

    /// <summary>
    /// Asks for a region of a level and gives its row, by which <see cref="Refused"/> names it.
    /// </summary>
    /// <param name="level">The level's row.</param>
    /// <param name="place">
    /// The region's place in the level's box, x first and then y and z. Its faces are cut by the
    /// cells of this place whichever entry it is kept at.
    /// </param>
    /// <param name="eighths">
    /// The eighths to fill, a bit each, by which half of the region it lies in along x, y and z.
    /// </param>
    /// <param name="anew">
    /// Whether what the entry held of all eight is let go first, which the first batch of a region
    /// asks for. An eighth of a region that stands is filled anew with this false, and the region
    /// stays found.
    /// </param>
    /// <param name="entry">
    /// The store's entry it is kept at, by default the level's own for its place.
    /// </param>
    public int AddRegion(int level, int place, int eighths = 255, bool anew = true, int? entry = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(level);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(level, LevelCount);
        ArgumentOutOfRangeException.ThrowIfNegative(place);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(place, LevelRegions);
        ArgumentOutOfRangeException.ThrowIfLessThan(eighths, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(eighths, 255);
        if (RegionCount == Shape.Regions)
            throw new InvalidOperationException($"A batch fills {Shape.Regions} regions at most.");
        int at = level * LevelRegions + place, kept = entry ?? (int)levels[level * LevelUints + 4] + place;
        if (kept < 0 || kept >= Shape.Entries)
            throw new ArgumentOutOfRangeException(nameof(entry), kept, $"The store has {Shape.Entries} entries.");
        if (entries[at] != 0)
            throw new InvalidOperationException($"The batch names region {place} of level {level} twice.");
        var row = new uint[RegionUints];
        (row[0], row[1], row[2], row[3]) = ((uint)kept, (uint)place, (uint)level, (uint)eighths | (anew ? Anew : 0));
        regions.AddRange(row);
        entries[at] = (uint)RegionCount | (uint)eighths << 24;
        return RegionCount - 1;
    }

    /// <summary>
    /// Adds the triangles of one copy of a mesh or of several in a row, which the batch cuts by the
    /// cells of a level.
    /// </summary>
    /// <param name="level">The level's row.</param>
    /// <param name="copy">The first copy, as the engine's <c>IVoxelTriangles</c> counts
    /// them.</param>
    /// <param name="first">The mesh's first triangle.</param>
    /// <param name="triangles">The mesh's count of triangles.</param>
    /// <param name="copies">The count of copies.</param>
    public void AddTriangles(int level, int copy, int first, int triangles, int copies = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(level);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(level, LevelCount);
        long all = (long)triangles * copies;
        if (ChunkCount + (all + ChunkTriangles - 1) / ChunkTriangles > VoxelStoreShape.MostGroups)
            throw new InvalidOperationException($"A batch goes over {VoxelStoreShape.MostGroups} chunks of {ChunkTriangles} triangles at most.");
        for (long start = 0; start < all; start += ChunkTriangles)
            chunks.AddRange([(uint)copy, (uint)first, (uint)triangles, (uint)start, (uint)Math.Min(ChunkTriangles, all - start), (uint)level]);
    }

    /// <summary>
    /// The batch's own uints, what it fills, the pools' sizes and a row for each level.
    /// </summary>
    public uint[] Uints()
    {
        var uints = new uint[LevelAt + levels.Count];
        int blocks = VoxelStoreShape.UintsOf(Shape.Blocks), bricks = VoxelStoreShape.UintsOf(Shape.BrickPages);
        uint[] head =
        [
            (uint)RegionCount, (uint)LevelCount, (uint)Side, (uint)Shape.Cuts, (uint)Shape.Pairs, (uint)Shape.Pieces, (uint)Shape.Cells,
            (uint)Shape.Fulls, (uint)blocks, (uint)blocks, (uint)bricks, (uint)(blocks + bricks), (uint)VoxelStoreShape.UintsOf(Shape.RecordPages),
        ];
        head.CopyTo(uints, 0);
        levels.CopyTo(uints, LevelAt);
        return uints;
    }

    /// <summary>
    /// For each region of each level the batch names, its row in the batch and the eighths asked
    /// for, or 0.
    /// </summary>
    public uint[] Entries() => [.. entries];

    /// <summary>
    /// The regions' rows, which the passes write to and an engine reads back for
    /// <see cref="Refused"/>.
    /// </summary>
    public uint[] Regions() => [.. regions];

    /// <summary>
    /// The groups of triangles the batch goes over.
    /// </summary>
    public uint[] Chunks() => [.. chunks];

    /// <summary>
    /// The counts as a batch starts, none of each kind and one group along y and z, which a device
    /// takes a dispatch's size from.
    /// </summary>
    public static uint[] Counts()
    {
        var counts = new uint[CountUints];
        for (int kind = 0; kind < CountUints; kind += 4)
            (counts[kind + 2], counts[kind + 3]) = (1, 1);
        return counts;
    }

    /// <summary>
    /// The dispatches of the batch in their order, none for a batch that names no level, and for
    /// one that fills no region the count of empty regions alone.
    /// </summary>
    public IReadOnlyList<VoxelStep> Steps()
    {
        if (LevelCount == 0)
            return [];
        var leap = new VoxelStep(VoxelPass.Leap, (LevelCount * LevelRegions + 63) / 64, -1);
        if (RegionCount == 0)
            return [leap];
        VoxelStep Over(VoxelPass pass, int kind) => new(pass, 0, 4 * (4 * kind + 1));
        const int pairs = 1, bricks = 2, pieces = 3, cells = 4, fulls = 5, picked = 6;
        List<VoxelStep> steps = ChunkCount == 0 ? [] : [new(VoxelPass.Cut, ChunkCount, -1)];
        steps.AddRange([new(VoxelPass.Open, 1, -1), new(VoxelPass.Lay, 8 * RegionCount, -1)]);
        if (ChunkCount > 0)
            steps.AddRange(
            [
                Over(VoxelPass.Mark, pairs), Over(VoxelPass.Rank, bricks), Over(VoxelPass.Wipe, cells), Over(VoxelPass.Split, pairs),
                Over(VoxelPass.TurnFirst, pieces), Over(VoxelPass.JoinFirst, pieces), Over(VoxelPass.TurnSecond, pieces),
                Over(VoxelPass.JoinSecond, pieces), Over(VoxelPass.Settle, cells), Over(VoxelPass.Pick, pieces), Over(VoxelPass.Shut, picked),
                Over(VoxelPass.Close, fulls),
            ]);
        steps.Add(new(VoxelPass.Seat, 1, -1));
        if (ChunkCount > 0)
            steps.AddRange([Over(VoxelPass.Share, bricks), Over(VoxelPass.Write, cells)]);
        steps.Add(leap);
        return steps;
    }

    /// <summary>
    /// The regions a batch had no room for, by their rows, and the pools that refused them, from
    /// the regions' rows read back after it.
    /// </summary>
    /// <remarks>
    /// A region refused holds nothing, whatever it held before the batch. It is asked for again
    /// with all of its eighths, once a pool is larger or other regions are let go.
    /// </remarks>
    public static IReadOnlyList<(int Region, VoxelRefusal By)> Refused(ReadOnlySpan<uint> regions)
    {
        var refused = new List<(int, VoxelRefusal)>();
        for (int r = 0; r < regions.Length / RegionUints; r++)
            if (regions[r * RegionUints + RefusedAt] != 0)
                refused.Add((r, (VoxelRefusal)regions[r * RegionUints + RefusedAt]));
        return refused;
    }
}
