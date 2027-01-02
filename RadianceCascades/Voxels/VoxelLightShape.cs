using System.Numerics;

namespace RadianceCascades;

/// <summary>
/// The sizes of the light kept in the voxel store's cells, of its pool and of a frame's lists, as
/// <c>rc_voxel_light.slang</c> lays them out, with the dispatches of a frame.
/// </summary>
/// <remarks>
/// Every buffer starts as zeros. A pass goes over all its list may hold and leaves at once where
/// there is nothing to do, so no count comes back to the engine and no dispatch takes its size from
/// a buffer.
/// </remarks>
public sealed record VoxelLightShape
{
    /// <summary>
    /// The cells the pixels read, 98,304 by default. Where they run short the farthest from the eye
    /// give way to cells four times as wide.
    /// </summary>
    public int ViewCells { get; init; } = 98_304;

    /// <summary>
    /// The cells the links end in, 196,608 by default. Where they run short a link takes the light
    /// of a wider cell about its end.
    /// </summary>
    public int EndCells { get; init; } = 196_608;

    /// <summary>
    /// The most rays a frame sends, 32,768 by default, in the frames after the eye jumped. The
    /// others send a fourth of them at most, or beside copies that move as many as <see
    /// cref="VoxelLightSettings.MovingRays"/>, and one that stands still in a scene at rest none.
    /// </summary>
    public int Rays { get; init; } = 32_768;

    /// <summary>
    /// The most cells a frame's pixels ask for, 65,536 by default, an even count no less than <see
    /// cref="Rays"/>. A pixel asks for two, its cell and the wide one it leans on, and one past the
    /// most asks again in the next frame.
    /// </summary>
    public int Asks { get; init; } = 65_536;

    /// <summary>
    /// The uints of a cell, as the Slang <c>CellUints</c>.
    /// </summary>
    public const int CellUints = 8;

    /// <summary>
    /// The links a cell the pixels read has room for, as the Slang <c>ViewLinks</c>.
    /// </summary>
    public const int ViewLinks = 64;

    /// <summary>
    /// The links an end has room for, as the Slang <c>EndLinks</c>.
    /// </summary>
    public const int EndLinks = 16;

    /// <summary>
    /// The most lamps whose light the bounces take, as the Slang <c>VoxelLamps</c>.
    /// </summary>
    public const int Lamps = 256;

    /// <summary>
    /// The bytes of the lamps' table that <see cref="VoxelLightChanges.WriteLamps"/> fills, two
    /// rows of four floats a lamp.
    /// </summary>
    public const int LampBytes = 32 * Lamps;

    /// <summary>
    /// The most levels of a store the light is kept in, since a cell's key holds its level in 3
    /// bits and the last of their values is kept for the cells on what moves.
    /// </summary>
    public const int MostLevels = 7;

    /// <summary>
    /// The uints a group of the pixels' pass shares as atomics, as the Slang
    /// <c>VoxelLookClaims</c>.
    /// </summary>
    public const int LookClaims = 384;

    /// <summary>
    /// The uints a group of the pixels' pass shares beside them, as the Slang
    /// <c>VoxelLookNotes</c>.
    /// </summary>
    public const int LookNotes = 1856;

    /// <summary>
    /// The slots of the table that finds a cell, the least power of two that leaves half of them
    /// free with the pool full.
    /// </summary>
    public int TableSlots => (int)BitOperations.RoundUpToPowerOf2((uint)(2 * (ViewCells + EndCells)));

    /// <summary>
    /// The bytes of each buffer, by the name the passes give it.
    /// </summary>
    public IReadOnlyDictionary<string, long> Bytes => new Dictionary<string, long>
    {
        ["cells"] = 4L * CellUints * (ViewCells + EndCells),
        ["links"] = 4L * (ViewLinks + ViewMarks) * ViewCells + 4L * (EndLinks + EndMarks) * EndCells
            + 4L * AskedUints * (ViewCells + EndCells),
        ["light"] = 4L * (5L * EndCells + 9L * ViewCells),
        ["table"] = 4L * TableSlots,
        ["lists"] = 4L * (ListHeads + ViewCells + EndCells + (1L + ShareUints) * Rays + (long)AskUints * Asks + SeenSlots + StampSlots + Math.Max(ViewCells, EndCells)
            + CopyPlaces * (4L + Lamps + WentUints) + 2L * (Rays / 4)),
    };

    /// <summary>
    /// Why the shape cannot be laid out, or null where it can.
    /// </summary>
    public string? Fault =>
        ViewCells < 64 || EndCells < 64 || Rays < 64 ? "A pool holds 64 cells of each kind at least, and a frame 64 rays."
        : ViewCells + EndCells > 1 << 20 ? "A slot of the table keeps a cell's number in 20 bits, so the pool holds 1,048,576 cells at most."
        : EndCells >= 0xFFFFD ? "A link keeps its end in 20 bits, three of whose numbers name no end."
        : Rays > Asks || Asks % 2 != 0 ? "The asks are an even count no less than the rays, since each ray asks for its end in their list."
        : Rays > 1 << 19 ? "A frame sends 524,288 rays at most, since an ask keeps where its own begin in 17 bits."
        : Asks > 64 * MostGroups ? "A pass goes over 4,194,240 asks at most, 65,535 groups of 64."
        : null;

    /// <summary>
    /// The dispatches of a frame in order, for a picture of a width and a height, with the turn
    /// <see cref="VoxelLightChanges.Next"/> gives for the frame, if any. An engine makes the writes
    /// of each visible to the next.
    /// </summary>
    public IReadOnlyList<VoxelLightStep> Steps(int width, int height, VoxelLightTurn? turn = null)
    {
        var steps = new List<VoxelLightStep>();
        Steps(steps, width, height, turn);
        return steps;
    }

    /// <summary>
    /// Fills a list with the dispatches of a frame, for an engine that keeps one so that a frame
    /// allocates nothing.
    /// </summary>
    public void Steps(List<VoxelLightStep> steps, int width, int height, VoxelLightTurn? turn = null)
    {
        steps.Clear();
        static int Groups(int threads) => (threads + 63) / 64;
        void Over(VoxelLightPass pass, int threads) => steps.Add(new(pass, Groups(threads), 1));
        void Round(int asks)
        {
            Over(VoxelLightPass.Turn, 1);
            Over(VoxelLightPass.Claim, asks);
            Over(VoxelLightPass.Make, asks);
            Over(VoxelLightPass.Tie, asks);
        }
        Round(Asks);
        // The ends in a turn's first frame. Where the store changed their links in the second, and
        // the view's cells in the last two, which name lamps as the ends do.
        if (turn is { } now && (now.Part == 0 || now.Boxes.Count > 0 || now.Lamps && now.Part >= VoxelLightChanges.Frames / 2))
            Over(VoxelLightPass.Renew, now.Part < VoxelLightChanges.Frames / 2 ? EndCells : (ViewCells + 1) / (VoxelLightChanges.Frames / 2));
        Over(VoxelLightPass.Want, ViewCells + EndCells);
        Over(VoxelLightPass.Cut, 1);
        Over(VoxelLightPass.Send, ViewCells + EndCells);
        // An ask has four rays at least and a copy's for a lamp two.
        Over(VoxelLightPass.Choose, Rays / 4);
        Over(VoxelLightPass.Cast, Rays);
        Over(VoxelLightPass.Take, Rays / 2);
        Round(Rays);
        Over(VoxelLightPass.Shade, Rays);
        Over(VoxelLightPass.ListEnds, EndCells);
        Over(VoxelLightPass.LightEnds, EndCells);
        Over(VoxelLightPass.LightEndsAgain, EndCells);
        Over(VoxelLightPass.ListViews, ViewCells);
        Over(VoxelLightPass.Gather, ViewCells);
        Over(VoxelLightPass.Pick, ViewCells);
        Over(VoxelLightPass.MixWide, ViewCells);
        Over(VoxelLightPass.MixFine, ViewCells);
        steps.Add(new(VoxelLightPass.Pixels, (width + 7) / 8, (height + 7) / 8));
        Over(VoxelLightPass.Sweep, TableSlots / SweepParts);
    }

    private const int ViewMarks = 4;
    private const int EndMarks = 2;
    private const int AskedUints = 2;
    private const int ListHeads = 355;
    private const int AskUints = 9;
    private const int ShareUints = 5;
    private const int SeenSlots = 32_768;
    private const int StampSlots = 262_144;
    private const int SweepParts = 4;
    private const int CopyPlaces = 64;
    private const int WentUints = 33;
    private const int MostGroups = 65_535;
}

/// <summary>
/// The settings of the light kept in the voxel store's cells, which an engine writes into the Slang
/// <c>VoxelLightFrame</c>, each at the default the module's tests read it at.
/// </summary>
public sealed record VoxelLightSettings
{
    /// <summary>
    /// How many pixels wide a cell the pixels read is at least, 8 by default, by the pixels of a
    /// picture 720 lines tall, so a taller picture keeps the same cells.
    /// </summary>
    public float CellPixels { get; init; } = 8;

    /// <summary>
    /// How many of those pixels wide an end is at least, 16 by default.
    /// </summary>
    public float EndPixels { get; init; } = 16;

    /// <summary>
    /// The part of a level's reach over which a pixel mixes in the next level's light, 0.2 by
    /// default.
    /// </summary>
    public float Band { get; init; } = 0.2f;

    /// <summary>
    /// The part of the ends' pool kept for the links of the cells the pixels read, 0.25 by default.
    /// </summary>
    public float Kept { get; init; } = 0.25f;

    /// <summary>
    /// How many times what chance explains two cells beside one another may differ and still mix, 2
    /// by default.
    /// </summary>
    public float Noises { get; init; } = 2;

    /// <summary>
    /// The asks of a frame past which the eye counts as having jumped, 16,384 by default.
    /// </summary>
    public int JumpAsks { get; init; } = 16_384;

    /// <summary>
    /// The frames after a jump that send all of <see cref="VoxelLightShape.Rays"/>, 8 by default.
    /// More of them light a room the eye comes to sooner and make each of those frames dearer.
    /// </summary>
    public int JumpFrames { get; init; } = 8;

    /// <summary>
    /// The most rays a frame sends again while copies go on and nothing else changes, 32,768 by
    /// default. More of them have the light about a copy follow it sooner, and fewer make each of
    /// those frames cheaper.
    /// </summary>
    /// <remarks>
    /// Past <see cref="VoxelLightShape.Rays"/> more of them have no effect, since that is all a
    /// frame has room for.
    /// </remarks>
    public int MovingRays { get; init; } = 32_768;
}
