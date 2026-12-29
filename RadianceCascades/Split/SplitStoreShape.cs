namespace RadianceCascades;

/// <summary>
/// The shape of the split cascades' store, which an engine hands its passes as the Slang
/// <c>SplitStore</c> and lays out its buffers by, each setting at a default an engine may leave.
/// </summary>
/// <remarks>
/// <para>
/// The store keeps a pool of entries for each cascade, the slots for the finest, and for each above
/// a share of the square of its spacing's probes across the square the finest pool's slots cover
/// with six rows more along each edge (<see cref="PoolProbes"/>), and a table eight times the
/// finest pool's slots from each probe's key to its entry (<see cref="TableSlots"/>). Its light
/// takes a float4 for each way of each entry, once for the probes' own light and once for the light
/// merged from above, the finest's merged light at the second cascade's ways, past them the mean of
/// the four within each of its own and past those its light facing each of <see cref="Facings"/>
/// normals and of <see cref="GatherFacings"/> more (<see cref="MergedSlots"/>), and the sums of
/// the seen points' rays take four uints in each of two halves for each way of the probes' own
/// light. A probe of a
/// coarse cascade holds many ways, 32,768 at the sixth, so the coarse pools take most of the
/// store's memory.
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
/// A storage binding holds 2^27 bytes at most on the least device (<see cref="BindingBytes"/>). An
/// engine binds the store's uints whole and the light merged into the finest
/// (<see cref="FinestMergedLights"/>) whole, and cuts the probes' own light
/// (<see cref="OwnLights"/>), each half of the sums and the coarse cascades' merged light
/// (<see cref="CoarseMergedLights"/>) into two bindings each at one cascade
/// (<see cref="LightCut"/>), ten bindings in all, which the light's passes tell apart by their
/// index. At the default 16,384 slots the cut falls at the fifth cascade, the own light takes
/// 132,839,424 bytes below it and 123,338,752 from it, a half of the sums as much, the coarse
/// merged light 124,450,816 below it and 123,338,752 from it, the finest's merged light 94,896,128
/// and the uints 19,939,204, each within that bound, and at 32,768 slots the own light below the
/// cut passes it, so such a shape asks a device that binds more. The store's test asserts each part
/// within the bound at 1,024, 2,048, 8,192 and 16,384 slots, the counts an engine ships, and names
/// the part and the count that passes it, since a store that outgrows two parts asks for its layout
/// to be read anew rather than a third cut (<c>dotnet test RadianceCascades.Tests --filter
/// FullyQualifiedName~SplitStoreTests</c>). The eight uints of a way's sums in the uints would pass
/// the bound at half the slots the own light does, which is why the sums are buffers of their own.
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
    /// The uints of an entry of a pool, as the Slang <c>SplitEntryUints</c>, which says what each
    /// holds.
    /// </summary>
    public const int EntryUints = 12;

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

    /// <summary>
    /// The bins the seen points' probes the store holds none of at a frame are counted in by their
    /// distance from the eye's in the finest cells, as the Slang <c>SplitSeenBins</c>, so a pool
    /// too small for them all takes the nearest whatever order a device runs the threads in.
    /// </summary>
    public const int SeenBins = 256;

    // The uints ahead of the ages' counts, as the Slang SplitCounts.
    private const int Counts = 33;

    // The uint that counts the probes the finest pool had no room for at a frame, as the Slang
    // SplitSeenRefused.
    private const int SeenRefused = 32;

    /// <summary>
    /// The entries of a cascade's pool, as the Slang <c>splitPoolProbes</c>, the slots for the
    /// finest, for the second to the sixth cascade a share of the square of its spacing's probes
    /// across the square of the finest's probes the slots cover, the fewest a side whose square
    /// holds them, with six rows more along each edge, and for the seventh and eighth twice that
    /// square with a row more along each edge, no more than the slots.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The probes a surface's points ask for of a cascade above run past the surface's edges and
    /// across its thickness, and probes of the finest standing apart, as a room's points seen
    /// sparsely and the seeds a ray's hits ask for are, each ask for a probe of the cascade above
    /// of their own rather than one for four, so a small store asks more of its coarse pools
    /// against the square than a large one, and the six rows hold both with one share a cascade.
    /// </para>
    /// <para>
    /// Each share, 2.51, 3.43, 3.70, 2.25 and 1.25 of the square from the second cascade up, holds
    /// the most probes its cascade keeps against the square at any frame of any reading, those
    /// asked for and those that stand above a standing seed, each read with pools that refused
    /// none, at the ladder's scenes and the corridor's walk at both configurations, the lamp box
    /// held still at 1,024 and 2,048 slots, and an engine's three views, its eye moved across its
    /// world and a floor 420 units long with a wall along it, all at 16,384 slots. That floor keeps
    /// the most of each cascade above the finest, 11,996, 4,858, 1,431, 367 and 104, by readings
    /// not committed. The fourth cascade's share stands a quarter past that, the fifth's and the
    /// sixth's a fifth, and the second's and the third's 6 hundredths. At the default 16,384 slots
    /// the pools hold 16,384, 12,299, 4,953, 1,791, 441 and 125 probes. A pool short of the probes
    /// asked of it refuses the takes past the
    /// entries it frees (<see cref="Refused"/>) and may leave probes below without the one above,
    /// which then take no light from past their own interval, and the ladder's scenes, the still
    /// box and the walk each hold that no cascade refuses past a store's first 8 frames
    /// (<c>RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
    /// FullyQualifiedName~The_Ladder</c>).
    /// </para>
    /// </remarks>
    public int PoolProbes(int cascade)
    {
        var slots = Checked().Slots;
        if (cascade == 0)
            return slots;
        long across = (PoolSide + (1 << cascade) - 1) >> cascade;
        var probes = cascade < 6 ? (PoolHundredths(cascade) * (across + 6) * (across + 6) + 99) / 100 : 2 * (across + 2) * (across + 2);
        return (int)Math.Min(probes, slots);
    }

    // The hundredths of the square with six rows more along each edge that the pool of the second
    // to the sixth cascade holds, as the Slang splitPoolHundredths.
    private static long PoolHundredths(int cascade) => cascade switch { 1 => 251, 2 => 343, 3 => 370, 4 => 225, _ => 125 };

    /// <summary>
    /// The probes along a side of the square of the finest cascade's probes the slots cover, the
    /// fewest whose square holds them, as the Slang <c>splitPoolSide</c>, which an engine hands the
    /// passes in a dispatch's constants with the pools' firsts (<see cref="PoolFirst"/>) as the
    /// Slang <c>SplitStore</c>'s <c>side</c>.
    /// </summary>
    public int PoolSide
    {
        get
        {
            var slots = Checked().Slots;
            var side = (int)Math.Sqrt(slots);
            while (side * side < slots)
                side++;
            return side;
        }
    }

    /// <summary>
    /// The first entry of a cascade's pool, as the Slang <c>splitPoolFirst</c>, the entries of the
    /// pools below it, <see cref="Entries"/> at the count of cascades and past it, which an engine
    /// hands the passes for the second to the fifth cascade as the Slang <c>SplitStore</c>'s
    /// <c>low</c> and for the sixth to the ninth as its <c>high</c>.
    /// </summary>
    /// <remarks>
    /// The pools' layout takes a root and a division for each cascade, so the CPU lays the pools
    /// out once for every thread of a dispatch, and each pass works the firsts of the light out
    /// from these past its own tests (the Slang <c>splitLaidOut</c>), a running sum of a product a
    /// cascade. The side and the eight firsts take 36 bytes of the dispatch's constants, where the
    /// light's firsts too would take 100 of the 128 bytes of push constants every device holds.
    /// </remarks>
    public int PoolFirst(int cascade) => Enumerable.Range(0, Math.Min(cascade, Checked().Cascades)).Sum(PoolProbes);

    /// <summary>The entries of every pool.</summary>
    public int Entries => Enumerable.Range(0, Checked().Cascades).Sum(PoolProbes);

    /// <summary>
    /// The step a frame's origin moves by along an axis, 512 of the coarsest cascade's spacings,
    /// 4,096 of the engine's units at the default shape, whose whole multiples the origin an
    /// engine hands the passes' eye against takes, as <see cref="FrameOrigin.Following"/> gives
    /// it, every other place being handed against the eye (<see cref="FrameOrigin.AtEye"/>).
    /// </summary>
    /// <remarks>
    /// A probe's key keeps the low nine bits of its cell, so a step of 512 of the coarsest's cells,
    /// a whole count of 512 of every cascade's, leaves every key as it was, and the Slang
    /// <c>moveSplitOrigin</c>, dispatched over <see cref="Entries"/> once the origin steps, moves
    /// each kept probe's cell by it, so the store reads against the new origin as against the old.
    /// </remarks>
    public double OriginStep => 512.0 * Checked().Spacing * (1 << (Cascades - 1));

    /// <summary>
    /// The float4 of a cascade's own light, a way of each entry of its pool, which an engine
    /// dispatches <c>mergeSplitCascade</c> over for that cascade, a thread each.
    /// </summary>
    public int CascadeLights(int cascade) => PoolProbes(cascade) * (BaseWays << (2 * cascade));

    /// <summary>
    /// The first float4 of a cascade's own light, as the Slang <c>splitLightFirst</c>, the own
    /// light of every cascade below it, <see cref="OwnLights"/> at the count of cascades.
    /// </summary>
    public int LightFirst(int cascade) => Enumerable.Range(0, Math.Min(cascade, Checked().Cascades)).Sum(CascadeLights);

    /// <summary>
    /// The first float4 of a cascade's merged light past <see cref="OwnLights"/>, as the Slang
    /// <c>splitMergedFirst</c>, the merged light of every cascade below it,
    /// <see cref="FinestMergedLights"/> at the second cascade and <see cref="MergedLights"/> at the
    /// count of cascades.
    /// </summary>
    public int MergedFirst(int cascade) => Enumerable.Range(0, Math.Min(cascade, Checked().Cascades)).Sum(c => PoolProbes(c) * MergedSlots(c));

    /// <summary>
    /// The most bytes a storage binding holds on the least device, 2^27, as many as the Slang
    /// <c>SplitBindingLights</c> float4 take, which each part of the store an engine binds holds
    /// within (<see cref="LightCut"/>).
    /// </summary>
    public const long BindingBytes = 1L << 27;

    /// <summary>
    /// The cascade at which an engine on the least device cuts the probes' own light, each half of
    /// the sums and the coarse cascades' merged light into two bindings each, as the Slang
    /// <c>splitLightCut</c>, the least from the third whose own light with every cascade's above
    /// it holds within <see cref="BindingBytes"/>, and no further than the coarsest.
    /// </summary>
    /// <remarks>
    /// The own light's part below the cut holds the float4 below <see cref="LightFirst"/> at it and
    /// the part from it the rest of <see cref="OwnLights"/>, and each half of the sums
    /// <see cref="SumUints"/> uints for each of those float4, as many bytes. The coarse merged
    /// light, which a cascade above the finest lays out as its own light, holds the float4 from
    /// <see cref="MergedFirst"/> at the second cascade to it at the cut in its part below it and as
    /// many as the own light's in its part from it. The light's passes branch on the index at those
    /// bounds, each past <see cref="OwnLights"/> for the merged light, and an engine binds
    /// the uints, four parts of the sums, two of the own light, the finest's merged light and two
    /// of the coarse merged light. The cut falls no lower than the third cascade, so each part of
    /// the coarse merged light holds a cascade where the store has three or more, and an engine on
    /// a device that binds more may keep each in one.
    /// </remarks>
    public int LightCut
    {
        get
        {
            var (cascades, own) = (Checked().Cascades, OwnLights);
            var cut = Math.Min(2, cascades - 1);
            while (cut + 1 < cascades && 16L * (own - LightFirst(cut)) > BindingBytes)
                cut++;
            return cut;
        }
    }

    /// <summary>
    /// The ways of a probe of a cascade's merged light, as the Slang <c>splitMergedWays</c>, the
    /// second cascade's at the finest and its own at each cascade above.
    /// </summary>
    /// <remarks>
    /// The gather reads the finest probes' merged light alone, each way by the cosine at its
    /// middle, and through the finest's 16 ways a half it reads a point by a lamp's edge under its
    /// trace past the bound of the lamp's edge test, so the merge into the finest keeps its light
    /// along each of the four ways of the second cascade within each of its ways, and the light the
    /// probe keeps facing each of the gather's normals, which the gather reads, weighs each of
    /// those by its own cosine (<c>keepSplitFacings</c>). A thread of <c>mergeSplitCascade</c> at
    /// the finest keeps four and their mean past them (<see cref="MergedSlots"/>).
    /// </remarks>
    public static int MergedWays(int cascade) => BaseWays << (2 * Math.Max(cascade, 1));

    /// <summary>
    /// The float4 a probe of a cascade's merged light holds, as the Slang
    /// <c>splitMergedSlots</c>, its merged ways (<see cref="MergedWays"/>) and at the finest past
    /// them the mean of the four within each of its own ways, past those its light facing each of
    /// <see cref="Facings"/> normals and past those its light facing each of
    /// <see cref="GatherFacings"/> normals, 362 there and its merged ways above.
    /// </summary>
    /// <remarks>
    /// A ray's hit reads the finest's light facing the four of the first normals about its face's,
    /// each kept by <c>keepSplitFacings</c> from the means by the cosine at each way's middle,
    /// since the light a hit takes is the light its face reflects, and a point's gather reads the
    /// four of the gather's normals about its own, each kept from the merged ways by the cosine at
    /// each way's middle. Four reads a probe take the place of one for each of the ways a face
    /// sees. A pass that reads a probe's merged ways loops over <see cref="MergedWays"/>, and the
    /// merged light is laid out a probe every <see cref="MergedSlots"/>, so an engine sizing its
    /// buffers by <see cref="FinestMergedLights"/> holds the means and the normals' light.
    /// </remarks>
    public static int MergedSlots(int cascade) => MergedWays(cascade) + (cascade == 0 ? BaseWays + Facings + GatherFacings : 0);

    /// <summary>
    /// The normals along each side of each half's square, laid out on the sphere as a probe's ways
    /// are, that a probe of the finest cascade keeps its light facing, as the Slang
    /// <c>SplitFacingSide</c>.
    /// </summary>
    public const int FacingSide = 6;

    /// <summary>
    /// The normals a probe of the finest cascade keeps its light facing, a square of
    /// <see cref="FacingSide"/> a side for each half of the sphere, as the Slang
    /// <c>SplitFacings</c>.
    /// </summary>
    public const int Facings = 2 * FacingSide * FacingSide;

    /// <summary>
    /// The texels along each side of each half's square, laid out on the sphere as a probe's ways
    /// are, whose corners are the normals a probe of the finest cascade keeps its light facing for
    /// the gather, as the Slang <c>SplitGatherSide</c>.
    /// </summary>
    /// <remarks>
    /// A face between four normals reads them by bilinear weights, whose cosines blended make a
    /// lobe wider than the face's own, so the normals stand at the corners, where the six axes lie,
    /// and a face along an axis reads its own cosine.
    /// </remarks>
    public const int GatherSide = 8;

    /// <summary>
    /// The normals a probe of the finest cascade keeps its light facing for the gather, the
    /// corners of the texels of a square of <see cref="GatherSide"/> a side for each half of the
    /// sphere, those on the circle between the halves held once, as the Slang
    /// <c>SplitGatherFacings</c>.
    /// </summary>
    public const int GatherFacings = 2 * GatherSide * GatherSide + 2;

    /// <summary>
    /// The entries of the finest pool, one after another, a thread of <c>keepSplitFacings</c>
    /// keeps the light facing its two normals for, each way's cosines taken once for all of them,
    /// as the Slang <c>SplitFacingProbes</c>.
    /// </summary>
    /// <remarks>
    /// A thread holds a sum for each normal at each of them through its loop over the ways, each
    /// named apart rather than in an array, which a thread keeps in its own memory, where one macOS
    /// device reads it wrong. It marks those with a probe in the bits of one uint, so they are at
    /// most 32, and at 32 its sums alone would fill 256 registers of a thread.
    /// </remarks>
    public const int FacingProbes = 16;

    /// <summary>
    /// The threads an engine dispatches <c>keepSplitFacings</c> over once a frame after
    /// <c>mergeSplitCascade</c> at the finest and before <c>gatherSurface</c> and the next frame's
    /// trace, one for each two of <see cref="Facings"/> and of <see cref="GatherFacings"/> normals
    /// of each block of <see cref="FacingProbes"/> entries of the finest pool.
    /// </summary>
    public int FacingThreads => (PoolProbes(0) + FacingProbes - 1) / FacingProbes * ((Facings + GatherFacings) / 2);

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
    /// The slots of the table, eight for each of the finest pool's entries, which an engine
    /// dispatches <c>clearSplitTable</c>, <c>countSeedAsks</c> and <c>takeSeedAsks</c> over, a
    /// thread each.
    /// </summary>
    /// <remarks>
    /// A probe whose key meets every slot its search passes held by other keys as the store keeps
    /// its probes at a frame's start is let go though asked for, so the table holds the pools'
    /// entries under 41 hundredths of its slots from 1,024 slots. With the pools of 1,024 slots
    /// full, none of 8,000 fillings of the table by random keys loses a key, the longest search
    /// passing all of its 32 slots, and with half of the table's slots full 44 of 4,000 do, by
    /// readings not committed.
    /// </remarks>
    public int TableSlots => 8 * Checked().Slots;

    /// <summary>
    /// The uints the store lays out, its counts, the ages' counts of both parities, its table, the
    /// asks beside it, <see cref="AskUints"/> a slot, the counts of the seeds asked for by their
    /// order, its pools, its free lists, the sights each way of the finest keeps over its frames,
    /// one along each of the four ways of cascade 1 within it, four uints a way of
    /// <see cref="CascadeLights"/> of the finest, the marks of the light a change moved, three
    /// frames and two bits a way of <see cref="OwnLights"/>, a bit a way for those that merge at
    /// the frame, and the sums of how far the light of the ways taking frames alone moved, eight
    /// uints for each of at most eight cascades in each of three frames, which the engine's buffer
    /// of uints holds.
    /// </summary>
    public int Uints => Counts + 2 * AgeBins * (Checked().Cascades + 1) + (2 + AskUints) * TableSlots + SeedBins + 1 + SeenBins + 3
        + (EntryUints + 1) * Entries + 4 * CascadeLights(0) + 3 + 3 * ((OwnLights + 31) / 32) + SettleUints;

    // The uints of the sums of how far the ways taking frames alone moved, as the Slang
    // SplitSettleUints.
    private const int SettleUints = 192;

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
    /// the store's uints after the frame's last pass and before the next frame's first, for a
    /// cascade above the finest the takes asked of its pool past the entries it freed at the
    /// frame's start, and for the finest the probes of the seen points its room could not hold. It
    /// reads the uints' first 33 alone.
    /// </summary>
    /// <remarks>
    /// A probe asked for in the frame or for the frame after keeps its entry, the Slang
    /// <c>splitKeptBins</c> keeping the two first bins of the ages whatever room they leave, except
    /// that one no seen point leads to gives it at the same frame to a refused one that a seen
    /// point does (<c>splitServeRefused</c>), which is counted here too. The coarsest cascade's
    /// pool gives none this way. A pool too small for the probes the eye's points read and the
    /// probes above lending them light shows as this count above 0 and not as light that steps. A
    /// probe that finds none is asked for again at the frames after and stands once an entry is
    /// freed, and the probes below it take no light through it while it does not.
    /// </remarks>
    public static int Refused(ReadOnlySpan<uint> uints, int cascade) =>
        cascade == 0 ? (int)uints[SeenRefused] : (int)Math.Max(0L, (long)uints[4 * cascade + 1] - uints[4 * cascade]);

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
