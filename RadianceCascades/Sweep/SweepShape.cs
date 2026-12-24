namespace RadianceCascades;

/// <summary>
/// The shape of the light volume swept through the field's cells (<c>rc_sweep.slang</c>) and the
/// sizes of the buffers an engine binds for it, all of uints.
/// </summary>
/// <param name="Size">
/// The cells along each side of a cascade, a power of two of at least a block.
/// </param>
/// <param name="Cascades">The cascades, each one's cells twice as wide as the one before's.</param>
/// <param name="Ways">
/// The ways light is carried along, 24 or 96, in sets of <see cref="Set"/>.
/// </param>
public readonly record struct SweepShape(int Size, int Cascades, int Ways)
{
    /// <summary>
    /// The cells along each side of a cascade, a power of two of at least a block, at which the
    /// cells' places in the world are wrapped.
    /// </summary>
    public int Size { get; } = Size >= Block && int.IsPow2(Size) ? Size
        : throw new ArgumentOutOfRangeException(nameof(Size), Size, $"a cascade is a power of two of at least {Block} cells a side");

    /// <summary>The ways light is carried along, 24 or 96.</summary>
    public int Ways { get; } = Ways is 24 or 96 ? Ways
        : throw new ArgumentOutOfRangeException(nameof(Ways), Ways, "light is carried along 24 or 96 ways");

    /// <summary>The cells along each side of a block, as the Slang <c>SweepBlock</c>.</summary>
    public const int Block = 8;

    /// <summary>
    /// The ways a cascade carries light along in one turn, as the Slang <c>SweepSet</c>.
    /// </summary>
    public const int Set = 24;

    /// <summary>The sets of the ways, one after another in a cascade's turns.</summary>
    public int Sets => Ways / Set;

    /// <summary>The blocks along each side of a cascade.</summary>
    public int Side => Size / Block;

    /// <summary>
    /// The waves a turn is swept in, a dispatch of <see cref="Side"/> groups along x and y and
    /// <see cref="Deep"/> along z for each, with a barrier on the light the blocks pass on between
    /// one and the next. After the last and a barrier on the light taken, one more as wide adds up
    /// what a pixel reads (<c>sumSets</c>).
    /// </summary>
    public int Waves => 3 * (Side - 1) + 1;

    /// <summary>
    /// The groups along z of a turn's dispatches, the blocks of the cascades that have the turn.
    /// In a round of 2 turns they are the second and fourth and then the first and third, and in
    /// one of 4 the fourth, the third, the second and the first.
    /// </summary>
    /// <param name="turn">The count of the turn, the Slang <c>SweepPass.turn</c>.</param>
    /// <param name="round">The turns in which every cascade has one, 2 or 4.</param>
    /// <remarks>
    /// How many cascades a frame works is an engine's to set by what it can spend, one by a turn
    /// of a round of 4, two by a turn of a round of 2, and four by both turns of that round. Where
    /// it goes from one round to the other it says the scene changed (<c>SweepPass.changed</c>).
    /// </remarks>
    public int Deep(uint turn, int round) => Side * ((Cascades + (int)(turn % round)) / round);

    /// <summary>The volume's cells, a uint each for the steps stopped.</summary>
    public int Cells => Cascades * Size * Size * Size;

    /// <summary>The uints of the light the surfaces send, one a cell along each set.</summary>
    public int Sent => Cells * Sets;

    /// <summary>
    /// The uints of the light the cells took along each set, two toward each of the six axes.
    /// </summary>
    public int Taken => 12 * Cells * Sets;

    /// <summary>
    /// The uints of the light the cells took along every way, one toward each of the six axes,
    /// which a pixel reads.
    /// </summary>
    public int Total => 6 * Cells;

    /// <summary>
    /// The uints of the light blocks pass on, a face's cells on three axes along each way of a set
    /// for the two cascades a turn works, with what each cascade but the coarsest takes at its edge
    /// along every way after them.
    /// </summary>
    public int Passed => 3 * (Set * ((Cascades + 1) / 2) * Side * Side * Side * Block * Block + Ways * (Cascades - 1) * (Size / 2 + 1) * (Size / 2 + 1));

    /// <summary>
    /// The bytes of the volume's buffers, the last of them a uint a cascade for the turn in which
    /// the light its surfaces send last moved.
    /// </summary>
    public long Bytes => 4L * (Cells + Sent + Taken + Total + Passed + Cascades);
}
