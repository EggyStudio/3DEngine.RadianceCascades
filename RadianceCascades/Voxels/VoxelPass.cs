namespace RadianceCascades;

/// <summary>
/// A pass of the voxel store's fill, each named by the Slang function an engine's kernel calls, in
/// the order they run in.
/// </summary>
public enum VoxelPass
{
    /// <summary>
    /// <c>cutVoxelTriangles</c>, over the batch's chunks of 64 triangles, a group a chunk.
    /// </summary>
    Cut,

    /// <summary><c>openVoxelRegions</c>, one thread.</summary>
    Open,

    /// <summary><c>layVoxelSlots</c>, over the bricks of each region, 8 groups a region.</summary>
    Lay,

    /// <summary><c>markVoxelCells</c>, over the triangles in each brick.</summary>
    Mark,

    /// <summary><c>rankVoxelCells</c>, over the bricks.</summary>
    Rank,

    /// <summary><c>wipeVoxelCells</c>, over the cells.</summary>
    Wipe,

    /// <summary><c>splitVoxelPieces</c>, over the triangles in each brick.</summary>
    Split,

    /// <summary><c>turnVoxelFirst</c>, over the pieces.</summary>
    TurnFirst,

    /// <summary><c>joinVoxelFirst</c>, over the pieces.</summary>
    JoinFirst,

    /// <summary><c>turnVoxelSecond</c>, over the pieces.</summary>
    TurnSecond,

    /// <summary><c>joinVoxelSecond</c>, over the pieces.</summary>
    JoinSecond,

    /// <summary><c>settleVoxelCells</c>, over the cells.</summary>
    Settle,

    /// <summary><c>pickVoxelPieces</c>, over the pieces.</summary>
    Pick,

    /// <summary><c>shutVoxelParts</c>, over the pieces of full cells.</summary>
    Shut,

    /// <summary><c>closeVoxelCells</c>, over the full cells.</summary>
    Close,

    /// <summary><c>seatVoxelRegions</c>, one thread.</summary>
    Seat,

    /// <summary><c>shareVoxelRecords</c>, over the bricks.</summary>
    Share,

    /// <summary><c>writeVoxelRecords</c>, over the cells.</summary>
    Write,

    /// <summary><c>leapVoxelRegions</c>, over the regions of each level the batch names.</summary>
    Leap,
}

/// <summary>
/// The pools that refused a region room in a batch, read from the region's row after the batch.
/// </summary>
[Flags]
public enum VoxelRefusal
{
    /// <summary>The region was filled.</summary>
    None = 0,

    /// <summary><see cref="VoxelStoreShape.Cuts"/>.</summary>
    Cuts = 1,

    /// <summary><see cref="VoxelStoreShape.Pairs"/>.</summary>
    Pairs = 2,

    /// <summary><see cref="VoxelStoreShape.Cells"/>.</summary>
    Cells = 4,

    /// <summary><see cref="VoxelStoreShape.Pieces"/>.</summary>
    Pieces = 8,

    /// <summary><see cref="VoxelStoreShape.Fulls"/>.</summary>
    Fulls = 16,

    /// <summary><see cref="VoxelStoreShape.Blocks"/>.</summary>
    Blocks = 32,

    /// <summary><see cref="VoxelStoreShape.BrickPages"/>.</summary>
    Bricks = 64,

    /// <summary><see cref="VoxelStoreShape.RecordPages"/>.</summary>
    Records = 128,
}

/// <summary>
/// A dispatch of a batch.
/// </summary>
/// <param name="Pass">The pass it runs.</param>
/// <param name="Groups">The groups it runs, or 0 where a device takes them from the counts.</param>
/// <param name="CountsAt">
/// The byte of the counts' buffer the groups along each axis stand from, for a dispatch whose size
/// the passes before it counted, or -1 where <paramref name="Groups"/> says it.
/// </param>
public readonly record struct VoxelStep(VoxelPass Pass, int Groups, int CountsAt);
