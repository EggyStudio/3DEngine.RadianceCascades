namespace RadianceCascades;

/// <summary>
/// The sizes of the one buffer that holds what moves in the voxel store, the copies' matrices, the
/// things they are copies of and the grids that say which copies stand where, as the Slang
/// <c>VoxelCopyShape</c>.
/// </summary>
/// <remarks>
/// At the defaults the buffer takes 4,128,836 bytes, 3.1 million of them the grids' cells. An
/// engine whose passes have no binding left keeps it behind another buffer they read.
/// </remarks>
public sealed record VoxelCopyShape
{
    /// <summary>
    /// The copies there is room for, 4,096 by default and <see cref="MostCopies"/> at most.
    /// </summary>
    public int Copies { get; init; } = 4096;

    /// <summary>
    /// The things there is room for, 1,024 by default.
    /// </summary>
    public int Things { get; init; } = 1024;

    /// <summary>
    /// The cells of the grids the copies of a frame stand in, summed over them, 65,536 by default.
    /// A copy stands in 27 at most.
    /// </summary>
    public int Entries { get; init; } = 65_536;

    /// <summary>
    /// The most copies, since an entry keeps a copy's number in 14 bits.
    /// </summary>
    public const int MostCopies = 16_384;

    /// <summary>
    /// The most widths a thing is held at.
    /// </summary>
    public const int MostWidths = 5;

    /// <summary>
    /// The grids about the eye, as the Slang <c>VoxelGrids</c>.
    /// </summary>
    public const int Grids = 3;

    /// <summary>
    /// The cells a side of a grid, as the Slang <c>VoxelGridSide</c>.
    /// </summary>
    public const int GridSide = 64;

    internal const int HeadUints = 16;
    internal const int CopyUints = 32;
    internal const int ThingUints = 24;
    private const int GridUints = GridSide * GridSide * GridSide + GridSide * GridSide * GridSide / 32;

    /// <summary>
    /// The uint of the buffer the things' rows start at, behind the copies'.
    /// </summary>
    public int ThingsAt => HeadUints + CopyUints * Copies;

    /// <summary>
    /// The uints of the buffer.
    /// </summary>
    public int Uints => ThingsAt + ThingUints * Things + Entries + EmptyThreads;

    /// <summary>
    /// The threads that empty the grids before the copies of a frame are written into them.
    /// </summary>
    public int EmptyThreads => 1 + Grids * GridUints;

    /// <summary>
    /// Why the shape cannot be laid out, or null where it can.
    /// </summary>
    public string? Fault =>
        Copies < 1 || Things < 1 || Entries < 27 ? "A buffer of copies has room for a copy, a thing and the 27 cells of one."
        : Copies > MostCopies ? "An entry keeps a copy's number in 14 bits, so the buffer holds 16,384 copies at most."
        : Things > 65_536 ? "A copy keeps its thing's number in 16 bits, so the buffer holds 65,536 things at most."
        : Entries >= (1 << 18) - 1 ? "An entry keeps the next one's number in 18 bits, so the buffer holds 262,142 entries at most."
        : null;
}
