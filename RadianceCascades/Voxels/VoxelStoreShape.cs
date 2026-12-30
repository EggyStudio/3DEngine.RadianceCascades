namespace RadianceCascades;

/// <summary>
/// The shape of the store of filled voxels, by which an engine lays out the store's buffers and
/// those its fill works in, each pool at a default an engine may leave.
/// </summary>
/// <remarks>
/// <para>
/// The store keeps <see cref="Levels"/> boxes of <see cref="Side"/> cells a side, each level's
/// cells twice as wide as those of the level before it. A box of 512 cells of a sixteenth reaches
/// 16 from its middle and the seventh of them 1,024. Memory goes to the regions, bricks and cells
/// that hold a face, from pools that are the same whatever the scene. At the defaults the blocks
/// take 2,162,688 bytes, the bricks 38,797,312 and the records 83,886,080, each within the 2^27
/// bytes the least device binds (<see cref="SplitStoreShape.BindingBytes"/>).
/// </para>
/// <para>
/// The pools a batch works in bound how much one batch fills. A batch that needs more has the
/// regions refused that found no room (<see cref="VoxelBatch.Refused"/>), so an engine gives fewer
/// regions a batch or a larger pool. An engine that fills as its eye moves asks for few regions a
/// frame and may keep pools smaller than these, which hold a whole scene's in some batches.
/// </para>
/// </remarks>
public sealed record VoxelStoreShape
{
    /// <summary>
    /// The count of levels, 7 by default. A weak device keeps 6 from a finest cell twice as wide.
    /// </summary>
    public int Levels { get; init; } = 7;

    /// <summary>
    /// The cells a side of each level's box, a multiple of <see cref="RegionCells"/>, 512 by
    /// default.
    /// </summary>
    public int Side { get; init; } = 512;

    /// <summary>
    /// The width of the finest level's cells in the engine's world unit, a sixteenth by default.
    /// </summary>
    public float Finest { get; init; } = 1f / 16f;

    /// <summary>
    /// The entries for regions kept beside the levels' own, 0 by default. An engine that moves a
    /// level's box fills the regions that come into it at such entries first, and puts them in
    /// their places once all of their eighths are in.
    /// </summary>
    public int SpareEntries { get; init; }

    /// <summary>
    /// The widths of cells there is room for of all things that move together, 0 by default. A
    /// thing is held at up to <see cref="VoxelCopyShape.MostWidths"/> of them, and each takes
    /// <see cref="ThingRegions"/> entries past the spare ones (<see cref="VoxelCopies"/>).
    /// </summary>
    public int ThingWidths { get; init; }

    /// <summary>
    /// The regions that hold a face the store has room for, a multiple of 32, 1024 by default.
    /// </summary>
    public int Blocks { get; init; } = 1024;

    /// <summary>
    /// The pages of <see cref="PageBricks"/> bricks, a multiple of 32, 16384 by default. An eighth
    /// of a region takes whole pages in a row.
    /// </summary>
    public int BrickPages { get; init; } = 16384;

    /// <summary>
    /// The pages of <see cref="PageRecords"/> records, a multiple of 32, 40960 by default. An
    /// eighth of a region takes whole pages in a row.
    /// </summary>
    public int RecordPages { get; init; } = 40960;

    /// <summary>
    /// The regions a batch fills at most, 512 by default.
    /// </summary>
    public int Regions { get; init; } = 512;

    /// <summary>
    /// The triangles of a batch that reach a brick it fills, 2,200,000 by default.
    /// </summary>
    public int Cuts { get; init; } = 2_200_000;

    /// <summary>
    /// The bricks each of a batch's triangles touches, summed over them, 2,400,000 by default.
    /// </summary>
    public int Pairs { get; init; } = 2_400_000;

    /// <summary>
    /// The cells each of a batch's triangles touches, summed over them, 2,600,000 by default. The
    /// time a batch takes follows them.
    /// </summary>
    public int Pieces { get; init; } = 2_600_000;

    /// <summary>
    /// The cells a batch fills, 655,360 by default.
    /// </summary>
    public int Cells { get; init; } = 655_360;

    /// <summary>
    /// The cells of a batch whose faces take more than two ways, 32,768 by default.
    /// </summary>
    public int Fulls { get; init; } = 32_768;

    /// <summary>
    /// The cells a side of a region, as the Slang <c>VoxelRegionCells</c>.
    /// </summary>
    public const int RegionCells = 64;

    /// <summary>
    /// The cells a side of a thing's box at each of its widths, as the Slang <c>VoxelThingSide</c>.
    /// </summary>
    public const int ThingSide = 128;

    /// <summary>
    /// The regions of a thing's box, as the Slang <c>VoxelThingRegions</c>.
    /// </summary>
    public const int ThingRegions = 8;

    /// <summary>
    /// The most widths a batch of things fills.
    /// </summary>
    public const int BatchWidths = 64;

    /// <summary>
    /// The cells a side of a brick, as the Slang <c>VoxelBrickCells</c>.
    /// </summary>
    public const int BrickCells = 8;

    /// <summary>
    /// The uints of a region's block, as the Slang <c>VoxelBlockUints</c>.
    /// </summary>
    public const int BlockUints = 528;

    /// <summary>
    /// The uints of a brick, as the Slang <c>VoxelBrickUints</c>.
    /// </summary>
    public const int BrickUints = 37;

    /// <summary>
    /// The uints of a record, as the Slang <c>VoxelRecordUints</c>.
    /// </summary>
    public const int RecordUints = 2;

    /// <summary>
    /// The uints the store keeps of each entry's pages, as the Slang <c>HeldUints</c>.
    /// </summary>
    /// <remarks>
    /// An engine that moves a region from one entry to another moves these and the entry's own
    /// uint together.
    /// </remarks>
    public const int HeldUints = 33;

    /// <summary>
    /// The uints of a triangle that reaches a brick, as the Slang <c>CutUints</c>.
    /// </summary>
    public const int CutUints = 12;

    /// <summary>
    /// The uints of a triangle in a brick, as the Slang <c>PairUints</c>.
    /// </summary>
    public const int PairUints = 3;

    /// <summary>
    /// The uints of a triangle in a cell, as the Slang <c>PieceUints</c>.
    /// </summary>
    public const int PieceUints = 5;

    /// <summary>
    /// The uints of a filled cell while a batch works on it, as the Slang <c>CellUints</c>.
    /// </summary>
    public const int CellUints = 32;

    /// <summary>
    /// The uints of a cell of more than two ways, as the Slang <c>FullUints</c>.
    /// </summary>
    public const int FullUints = 279;

    /// <summary>
    /// The uints of a filled brick in the batch's list, as the Slang <c>ListUints</c>.
    /// </summary>
    public const int ListUints = 2;

    /// <summary>
    /// The bricks of a page, as the Slang <c>PageBricks</c>.
    /// </summary>
    public const int PageBricks = 16;

    /// <summary>
    /// The records of a page, as the Slang <c>PageRecords</c>.
    /// </summary>
    public const int PageRecords = 256;

    /// <summary>
    /// The groups a dispatch holds along an axis on the least device, which bounds the pools whose
    /// passes run in groups of 64 threads.
    /// </summary>
    public const int MostGroups = 65535;

    /// <summary>
    /// The regions of a level.
    /// </summary>
    public int LevelRegions => Side / RegionCells * (Side / RegionCells) * (Side / RegionCells);

    /// <summary>
    /// The entries of the store, a uint each, the levels' regions, past them the spare ones and
    /// then those of what moves.
    /// </summary>
    public int Entries => ThingEntry(ThingWidths);

    /// <summary>
    /// The first entry of one of the widths kept for what moves.
    /// </summary>
    public int ThingEntry(int width) => Levels * LevelRegions + SpareEntries + ThingRegions * width;

    /// <summary>
    /// The uints of the buffer that says which pages are taken, a bit a page.
    /// </summary>
    public int PageUints => UintsOf(Blocks) + UintsOf(BrickPages) + UintsOf(RecordPages);

    /// <summary>
    /// The width of a level's cells, the finest at 0.
    /// </summary>
    public float CellOf(int level) => Finest * (1 << level);

    /// <summary>
    /// The bytes of each of the store's buffers and of those its fill works in, by the name the
    /// passes give it. The batch's chunks are left out, since an engine counts its triangles.
    /// </summary>
    public IReadOnlyDictionary<string, long> Bytes => new Dictionary<string, long>
    {
        ["tops"] = 4L * Entries,
        ["blocks"] = 4L * BlockUints * Blocks,
        ["bricks"] = 4L * BrickUints * PageBricks * BrickPages,
        ["records"] = 4L * RecordUints * PageRecords * RecordPages,
        ["held"] = 4L * HeldUints * Entries,
        ["pages"] = 4L * PageUints,
        ["batch"] = 4L * (VoxelBatch.LevelAt + VoxelBatch.LevelUints * Math.Max(Levels, Math.Min(ThingWidths, BatchWidths))),
        ["entries"] = 4L * Math.Max(Levels * LevelRegions, ThingRegions * Math.Min(ThingWidths, BatchWidths)),
        ["regions"] = 4L * VoxelBatch.RegionUints * Regions,
        ["counts"] = 4L * VoxelBatch.CountUints,
        ["touched"] = 4L * VoxelBatch.TouchedUints * Regions,
        ["cuts"] = 4L * CutUints * Cuts,
        ["pairs"] = 4L * PairUints * Pairs,
        ["pieces"] = 4L * PieceUints * Pieces,
        ["cells"] = 4L * CellUints * Cells,
        ["fulls"] = 4L * FullUints * Fulls,
        ["list"] = 4L * ListUints * PageBricks * BrickPages,
        ["picked"] = 4L * Pieces,
    };

    /// <summary>
    /// Why the shape cannot be laid out, or null where it can.
    /// </summary>
    public string? Fault =>
        Levels < 1 || Side < RegionCells || Side % RegionCells != 0 || !(Finest > 0)
            ? "A store has a level at least, of cells wider than 0, and a multiple of 64 of them a side."
        : Side > 1024 ? "A level has 1,024 cells a side at most, since a region's distance to the next is counted to 8."
        : Blocks < 32 || BrickPages < 32 || RecordPages < 32 || (Blocks | BrickPages | RecordPages) % 32 != 0
            ? "A store has a multiple of 32 of blocks and of pages of each kind, since a uint says which 32 of them are taken."
        : Regions < 1 || Cuts < 1 || Pairs < 1 || Pieces < 1 || Cells < 1 || Fulls < 1 || SpareEntries < 0 || ThingWidths < 0
            ? "A pool a batch works in holds one at least."
        : Blocks >= 1 << 24 ? "A region keeps its block in 24 bits."
        : (long)BrickPages * PageBricks > 1 << 23 ? "A cell keeps its brick in 23 bits."
        : Regions > MostGroups / 8 ? "A batch goes over 8 groups a region, so it fills 8,191 regions at most."
        : Math.Max(Math.Max(Pairs, Pieces), Math.Max(Cells, Fulls)) > 64 * MostGroups
            ? "A pass goes over 4,194,240 pairs, pieces or cells at most, 65,535 groups of 64."
        : null;

    internal static int UintsOf(int pages) => pages / 32;
}
