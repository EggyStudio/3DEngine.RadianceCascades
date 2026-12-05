namespace RadianceCascades;

/// <summary>
/// The shape of the split cascades' store, which an engine hands its passes as the Slang
/// <c>SplitStore</c> and lays out its buffers by, each setting at a default an engine may leave.
/// </summary>
/// <remarks>
/// <para>
/// The store keeps a pool of entries for each cascade, the slots for the finest, and for each above
/// twice the probes of its spacing over the square the finest pool's slots cover with a row more
/// along each edge (<see cref="PoolProbes"/>), and a table four times the finest pool's slots from
/// each probe's key to its entry. Its light takes a float4 for each way of each entry, once for the
/// probes' own light and once for the light merged from above, the finest's merged light at the
/// second cascade's ways and past them the mean of the four within each of its own
/// (<see cref="MergedSlots"/>), and the sums of the seen points' rays take
/// three uints in each of two halves for each way of the probes' own light. A probe of a coarse
/// cascade holds many ways, 32,768 at the sixth, so the coarse pools take most of the memory the
/// rows past the square's edges add.
/// </para>
/// <para>
/// A probe's key keeps the low nine bits of its cell along each axis, which tell apart the probes
/// within 256 cells of the eye, so the store holds probes for the points within 254 of the finest
/// spacings of the eye along each axis and none past them, 63.5 at the default spacing.
/// </para>
/// <para>
/// A probe is kept from frame to frame while the eye moves and turns, its light with it, until
/// its pool has too little room for the probes the next frame takes, when those asked for longest
/// ago are shed first. The store counts its probes by how many frames ago each was asked for, in
/// <see cref="AgeBins"/> bins for each cascade and as many for the finest cascade's probes holding
/// a seed, for each frame's parity, so where the finest pool presses its seeds go first.
/// </para>
/// <para>
/// A storage binding holds 2^27 bytes at most on the least device, and an engine binds each of the
/// store's buffers whole, the uints, each half of the sums and the light in three parts, the
/// probes' own (<see cref="OwnLights"/>), the finest's merged (<see cref="FinestMergedLights"/>)
/// and the coarse cascades' merged (<see cref="CoarseMergedLights"/>), which the light's passes
/// tell apart by its index. At the default 16,384 slots the own light takes 130,367,488 bytes, the
/// finest's merged 41,943,040, the coarse merged 121,978,880, a half of the sums as much as the own
/// light and the uints 2,857,764, each within that bound, and the shape's formulas put the own
/// light and a half of the sums past it from 16,385 slots, so a shape of 32,768 slots or more asks
/// a device that binds more. The merged light in one buffer passes it from 11,877 slots, so an
/// engine on a device that binds more may keep it in one. The eight uints of a way's sums in the
/// uints put them past it from 6,085 slots, which is why the sums are buffers of their own. The
/// store's test
/// prints each binding's bytes beside the shape, so a change to the layout is read against the
/// bound before an engine meets it.
/// </para>
/// </remarks>
public sealed record SplitStoreShape
{
    /// <summary>
    /// The entries of the finest cascade's pool, a power of two at least as large as the coarsest
    /// cascade's ways over the finest's, 16384 by default.
    /// </summary>
    public int Slots { get; init; } = 16384;

    /// <summary>
    /// The spacing of the finest cascade's probes in the engine's world unit, 0.25 by default.
    /// </summary>
    public float Spacing { get; init; } = 0.25f;

    /// <summary>
    /// The count of cascades, each spaced twice the one below on a grid fixed in the world, with
    /// four times its ways and an interval four times as long, from 1 to 8, 6 by default, whose
    /// coarsest interval ends 546 of the engine's units from a ray's start at the default spacing.
    /// </summary>
    public int Cascades { get; init; } = 6;

    /// <summary>
    /// The ways of a probe of the finest cascade, as the Slang <c>SplitBaseWays</c>.
    /// </summary>
    public const int BaseWays = 32;

    /// <summary>
    /// The bins each cascade's probes are counted in by how many frames ago each was asked for, and
    /// the finest cascade's probes holding a seed apart, as the Slang <c>SplitAgeBins</c>.
    /// </summary>
    public const int AgeBins = 32;

    /// <summary>
    /// The uints of an entry of a pool, as the Slang <c>SplitEntryUints</c>.
    /// </summary>
    public const int EntryUints = 8;

    /// <summary>
    /// The uints of each probe's way in each half of the sums, as the Slang <c>SplitSumUints</c>,
    /// the light's half holding its light in red, green and blue and the share that left the
    /// world, and the rays' half the share let through past its interval, its count of rays, the
    /// mean of the squares of the light its frames brought, with the sum of its frames past its
    /// light in that uint's low 8 bits, and the share that left the world its kept light holds, as
    /// a float, which the merge reads beside the light.
    /// </summary>
    public const int SumUints = 4;

    /// <summary>
    /// The uints of the ask each slot of the table keeps beside it for a seed the hits ask for at
    /// a frame, the place and normal of one of those hits in four parts and the count of the hits
    /// that asked for it, as the Slang <c>SplitAskUints</c>.
    /// </summary>
    public const int AskUints = 5;

    /// <summary>
    /// The bins the seeds asked for at a frame are counted in by the level of the hits asking for
    /// each and within it by their order, an eighth of the bins to each level, as the Slang
    /// <c>SplitSeedBins</c>, so the finest pool takes the first of them whatever order a device
    /// runs the threads in.
    /// </summary>
    public const int SeedBins = 256;

    // The uints ahead of the ages' counts, as the Slang SplitCounts.
    private const int Counts = 32;

    /// <summary>
    /// The entries of a cascade's pool, as the Slang <c>splitPoolProbes</c>, the slots for the
    /// finest, and for each above twice the probes of its spacing over the square of the finest's
    /// probes the slots cover, the fewest a side whose square holds them, with a row more along
    /// each edge, no more than the slots.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The probes a surface's points ask for of a cascade above run past the surface's edges and
    /// across its thickness, so a quarter of the pool below, as the probes of a surface at twice
    /// the spacing are, would leave the coarse pools short where a side holds few probes beside
    /// those rows.
    /// </para>
    /// <para>
    /// Probes of the finest standing apart, as a room's points seen sparsely and the seeds a ray's
    /// hits ask for are, each ask for a probe of the second cascade of their own rather than one
    /// for four, so the square alone holds the second cascade's probes for a finest pool a quarter
    /// full of them, and twice the square for one half full, each cascade above being asked for
    /// about a quarter of the one below. A pool short of the probes asked of it leaves some probes
    /// below without the probe above, which then take no light from past their own interval.
    /// </para>
    /// </remarks>
    public int PoolProbes(int cascade)
    {
        var slots = Checked().Slots;
        if (cascade == 0)
            return slots;
        var side = (int)Math.Sqrt(slots);
        while (side * side < slots)
            side++;
        var along = ((side + (1 << cascade) - 1) >> cascade) + 2;
        return Math.Min(2 * along * along, slots);
    }

    /// <summary>The entries of every pool.</summary>
    public int Entries => Enumerable.Range(0, Checked().Cascades).Sum(PoolProbes);

    /// <summary>
    /// The float4 of a cascade's own light, a way of each entry of its pool, which an engine
    /// dispatches <c>mergeSplitCascade</c> over for that cascade, a thread each.
    /// </summary>
    public int CascadeLights(int cascade) => PoolProbes(cascade) * (BaseWays << (2 * cascade));

    /// <summary>
    /// The ways of a probe of a cascade's merged light, as the Slang <c>splitMergedWays</c>, the
    /// second cascade's at the finest and its own at each cascade above.
    /// </summary>
    /// <remarks>
    /// The gather reads the finest probes' merged light alone, each way by the cosine at its
    /// middle, and through the finest's 16 ways a half it reads a point by a lamp's edge under its
    /// trace past the bound of the lamp's edge test, so the merge into the finest keeps its light
    /// along each of the four ways of the second cascade within each of its ways, and the gather
    /// weighs each of those by its own cosine. A thread of <c>mergeSplitCascade</c> at the finest
    /// keeps four and their mean past them (<see cref="MergedSlots"/>).
    /// </remarks>
    public static int MergedWays(int cascade) => BaseWays << (2 * Math.Max(cascade, 1));

    /// <summary>
    /// The float4 a probe of a cascade's merged light holds, as the Slang
    /// <c>splitMergedSlots</c>, its merged ways (<see cref="MergedWays"/>) and at the finest past
    /// them the mean of the four within each of its own ways, 160 there and its merged ways above.
    /// </summary>
    /// <remarks>
    /// A ray's hit reads the finest's means, each by the cosine at its own way's middle, which
    /// reads a quarter of the merged light the gather reads at a probe, and the light a hit takes
    /// is the light its face reflects. A pass that reads a probe's merged ways loops over
    /// <see cref="MergedWays"/>, and the merged light is laid out a probe every
    /// <see cref="MergedSlots"/>, so an engine sizing its buffers by
    /// <see cref="FinestMergedLights"/> holds the means.
    /// </remarks>
    public static int MergedSlots(int cascade) => MergedWays(cascade) + (cascade == 0 ? BaseWays : 0);

    /// <summary>
    /// The float4 of the finest cascade's merged light, <see cref="MergedSlots"/> a probe of its
    /// pool, which lies first past <see cref="OwnLights"/>, ending where the Slang
    /// <c>splitMergedFirst</c> at the second cascade does, and which an engine on the least device
    /// binds as a buffer of its own.
    /// </summary>
    public int FinestMergedLights => PoolProbes(0) * MergedSlots(0);

    /// <summary>
    /// The float4 of the coarse cascades' merged light, laid out as their own light is, which lies
    /// past <see cref="FinestMergedLights"/> and which an engine on the least device binds as a
    /// buffer of its own.
    /// </summary>
    public int CoarseMergedLights => OwnLights - CascadeLights(0);

    /// <summary>
    /// The float4 of the light merged from above, the finest's (<see cref="FinestMergedLights"/>)
    /// and the coarse cascades' (<see cref="CoarseMergedLights"/>) after it.
    /// </summary>
    public int MergedLights => FinestMergedLights + CoarseMergedLights;

    /// <summary>
    /// The float4 of every cascade's own light, which an engine dispatches <c>keepSplitLight</c>
    /// over, a thread each, the first part of <see cref="Lights"/>.
    /// </summary>
    public int OwnLights => Enumerable.Range(0, Checked().Cascades).Sum(CascadeLights);

    /// <summary>
    /// The slots of the table, four for each of the finest pool's entries, which an engine
    /// dispatches <c>clearSplitTable</c>, <c>countSeedAsks</c> and <c>takeSeedAsks</c> over, a
    /// thread each.
    /// </summary>
    public int TableSlots => 4 * Checked().Slots;

    /// <summary>
    /// The uints the store lays out, its counts, the ages' counts of both parities, its table, the
    /// asks beside it, <see cref="AskUints"/> a slot, the counts of the seeds asked for by their
    /// order, its pools, its free lists and the sights each way of the finest keeps over its
    /// frames, one along each of the four ways of cascade 1 within it, four uints a way of
    /// <see cref="CascadeLights"/> of the finest, which the engine's buffer of uints holds.
    /// </summary>
    public int Uints => Counts + 2 * AgeBins * (Checked().Cascades + 1) + (2 + AskUints) * TableSlots + SeedBins + 1
        + (EntryUints + 1) * Entries + 4 * CascadeLights(0);

    /// <summary>
    /// The uints of each half of the sums the seen points' rays add to each way of the probes' own
    /// light, <see cref="SumUints"/> a way, as the Slang <c>splitSums</c>, which the engine keeps
    /// in two buffers of uints of its own, the light's sums and the rays'.
    /// </summary>
    public int Sums => SumUints * OwnLights;

    /// <summary>
    /// The float4 of light the store lays out, its probes' own light and past it the light merged
    /// from above (<see cref="MergedLights"/>), which the engine's buffers of light hold.
    /// </summary>
    public int Lights => OwnLights + MergedLights;

    /// <summary>
    /// The bytes the store's buffers take, four a uint of <see cref="Uints"/> and of each half of
    /// <see cref="Sums"/> and sixteen a float4 of <see cref="Lights"/>, which an engine reads its
    /// memory by.
    /// </summary>
    public long Bytes => 4L * Uints + 8L * Sums + 16L * Lights;

    /// <summary>
    /// The probes of a cascade asked for in a frame that its pool had no free entry for, read from
    /// the store's uints after the frame's last pass and before the next frame's first, the takes
    /// asked of the pool past the entries it freed at the frame's start.
    /// </summary>
    /// <remarks>
    /// A probe asked for in the frame or for the frame after is never let go, the Slang
    /// <c>splitKeptBins</c> keeping the two first bins of the ages whatever room they leave, so a
    /// pool too small for the probes the eye's points read and the probes above lending them light
    /// shows as this count above 0 and not as light that steps. A probe refused is asked for again
    /// at the frames after and stands once an entry is freed, and the probes below it take no light
    /// through it while it does not.
    /// </remarks>
    public static int Refused(ReadOnlySpan<uint> uints, int cascade) => (int)Math.Max(0L, (long)uints[4 * cascade + 1] - uints[4 * cascade]);

    // This shape, or the setting out of its bounds thrown.
    private SplitStoreShape Checked()
    {
        if (Cascades is < 1 or > 8)
            throw new ArgumentOutOfRangeException(nameof(Cascades), Cascades, "takes 1 to 8 cascades");
        if (Slots < 1 << (2 * (Cascades - 1)) || (Slots & (Slots - 1)) != 0)
            throw new ArgumentOutOfRangeException(nameof(Slots), Slots, "takes a power of two no smaller than 4 to the cascades above the finest");
        if (!(Spacing > 0))
            throw new ArgumentOutOfRangeException(nameof(Spacing), Spacing, "takes a spacing above 0");
        return this;
    }
}
