namespace RadianceCascades;

/// <summary>
/// The shape of the light volume swept through the field's cells (<c>rc_sweep.slang</c>) and the
/// sizes of the buffers an engine binds for it, all of uints.
/// </summary>
/// <param name="Size">The cells along each side of a cascade, a whole number of blocks.</param>
/// <param name="Cascades">The cascades, each one's cells twice as wide as the one before's.</param>
/// <param name="Ways">The ways light is carried along, 24 or 48.</param>
public readonly record struct SweepShape(int Size, int Cascades, int Ways)
{
    /// <summary>The cells along each side of a cascade, a whole number of blocks.</summary>
    public int Size { get; } = Size > 0 && Size % Block == 0 ? Size
        : throw new ArgumentOutOfRangeException(nameof(Size), Size, $"a cascade is a whole number of blocks of {Block} cells a side");

    /// <summary>The cells along each side of a block, as the Slang <c>SweepBlock</c>.</summary>
    public const int Block = 8;

    /// <summary>The blocks along each side of a cascade.</summary>
    public int Side => Size / Block;

    /// <summary>
    /// The waves a turn is swept in, a dispatch of <see cref="Side"/> groups along x and y and
    /// <see cref="Deep"/> along z for each, with a barrier on the light the blocks pass on between
    /// one and the next.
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

    /// <summary>The volume's cells, a uint each for the steps stopped and the light sent.</summary>
    public int Cells => Cascades * Size * Size * Size;

    /// <summary>The uints of the light the cells took, two toward each of the six axes.</summary>
    public int Taken => 12 * Cells;

    /// <summary>
    /// The uints of the light blocks pass on, a face's cells on three axes along each way, with
    /// what each cascade but the coarsest takes at its edge after them.
    /// </summary>
    public int Passed => Ways * 3 * (Cascades * Side * Side * Side * Block * Block + (Cascades - 1) * (Size / 2 + 1) * (Size / 2 + 1));

    /// <summary>
    /// The bytes of the volume's five buffers, the fifth a uint a cascade for the last turn it was
    /// swept in.
    /// </summary>
    public long Bytes => 4L * (2L * Cells + Taken + Passed + Cascades);
}
