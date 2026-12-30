# Review

Reviewed up to `eb1c30e`, pushed on 2026-12-30, its run green on every job. It carries the voxel
light to and from what moves (item 118), and before it stand the things and copies in the store and
the walk and the renewal of item 119. An engine that binds the light hands its passes `VoxelStill`
or `VoxelMoving` for the store's levels, gives each pixel's copy by `IVoxelPicture.copyAt`, names
each change of the store by `VoxelLightChanges.Add` and its copies by `VoxelCopies.Tell`, calls
`Next` once a frame and keeps each lamp at its index. Without copies the light is equal to the bit
to `b95b118`. It reads the light's time on a device, the four frames of a turn apart, and with a
thing that turns at 2,048 and 4,096 rays. The split is as it was, so an engine's picture does not
change by moving to it. The heads before this one stand in REVIEW-ARCHIVE.md under Earlier wordings.

## Now

The cascades come before everything else in both engines (the direction of 2026-11-25). On
2026-12-25 item 75 pauses and the split is made fast, by Decisions 13 and 14. Item 90 is done at
`e9d2b40b`, item 93 at `fb4ca3f7`, item 96 at `57d007bb`, item 102 at `58510b4c`, item 105 at
`810c0893`, item 100 at `52db539d`, item 101 at `4198a0de`, item 104 at `b163c3c9`, item 107 at
`8480a191`, item 113 at `2f688eda`, item 109 at `14b6ba94`, item 110 at `23124259`, item 91 at
`dee6989a`, item 111 at `73193bef`, item 117 at `d41c695`, item 119 at `a21adcd` and item 118 at
`eb1c30e`. Items 106 and 108 are closed and not taken. By Decision 15 of 2026-12-28 the order from
here is item 122, the pixels nobody asks for, item 124, the light of many lamps, whose form comes
before any kernel, item 120, the seams that run through a cell, and item 121, the seams of walls
thinner than one. Item 123, the light about what moves, waits for an engine's time of a frame. Items
99, 103, 98, 92, 95, 97, 68, 112, 114 and 115 wait. The corridor's whole walk is run at each commit
that touches the split store or the field, its largest step under 0.012. A host does not rest by
default before item 92 is done. An engine goes from `e9d2b40b` to `810c0893` or later and to none
between them, nor to `690e4655`. The orders before it stand in REVIEW-ARCHIVE.md under Orders of the
work and Earlier wordings.

3. **The code's move.** The source is 3DEngine's Rendering/Lighting and Shaders and the bridge's
render graph, each engine keeping its own resource binding, Slang compiling to SPIR-V for 3DEngine
and to WGSL for the bridge. One commit a part, the tests coming with the code, the strict build and
the suite green, a Shared line in the engines' REVIEW.md when a part lands. Items written by the
reviewing session when item 2 is green and the owning session is free.

4. **The engines take the module.** Each engine adds this repository as a git submodule under
`modules/` and references its project, its workflows checking submodules out, its own folder for
this code becoming the binding of the module's interfaces (N 2.1) and the rest deleted; a change
used by an engine is committed here first and pushed before the engine's commit that moves the
pointer. One commit an engine, after item 3's first part.

8. **A second merge, by line of sight and agreement, and a ladder the merges climb.** The module's
   merge lets a near probe's rays run past their interval and blends the farther cascade's probes by
   place. A host's own passes merge another way and read a room with a door nearer the traced
   reference on its walls, so that way is written into the module as a second merge a host selects,
   with the first unchanged. A near probe takes the farther cascade's probes about its own place,
   leaves out each one it has no clear line to through the distance field, leaves out each whose hit
   along the way disagrees with the occluder the near probe's own way finds, weighs the rest by
   place, and falls back to its own ray where none is left. The kernel is written once beside the
   first, with the same inputs and outputs, a setting naming which merge runs, and the pass graph
   the same for both. The source to read is the host's own merge shader, read in place and written
   anew to this module's form, its path given by the review. The module's own tests hold for both
   merges, each cascade's sum against a closed room's known light, no light through a wall of one
   cell, and a probe behind a lintel. The CPU reference's table in the README gains a row for each
   merge. The merges are kept as a ladder and not as a pair. A merge is one kernel behind one shape
   with a name, a host selects it by that name, and adding one touches no pass and no other merge. A
   ladder program in the module runs every merge over a set of scenes on the CPU reference with no
   graphics device, at least six, among them a room with a door, a closed box with one lamp, a lit
   room beside a dark one through a wall of one cell, a lintel, an open box under a sky and a long
   hall, and one more scene held out that no merge is tuned on. For each merge and scene it reads
   the parts' ratios to the traced answer and writes a table, the mean and the worst of the parts'
   distance from one as a logarithm, the light through the thin wall, and the count of rays and
   probe reads as the cost. A merge stands above another where it is nearer in the mean and no worse
   in the worst part, the leak and the cost, and the table names the one on top, which is the
   default. The table is kept in the README and a file of results with the date and the commit, so
   each new merge is read against every earlier one, and a merge that every other beats on every
   scene is deleted after the hosts have confirmed the order in their own target scenes on a device.
   This goes in one commit with the two merges as the ladder's first rungs. No host is named in the
   module's files.

9. **The ladder holds the bounce.** The ladder lights a hit with a fixed light and reads one gather,
    where a host lights each hit from its own probes frame over frame, so a merge that reads a
    little high or low at one gather is carried round the loop and grows or dies with every bounce.
    At a host's configuration the ladder reads a room's walls near 1.07 where the host's device
    reads 2.05 with the same merge, and the two part at the hit's light. The ladder gains that loop.
    Each merge is run to a steady state, a hit taking its light from the probes of the round before,
    with no history beyond that one round, and the traced answer it is read against follows light
    through as many bounces until it changes by under a hundredth. For each merge and scene the
    table gains the ratio after one gather beside the ratio at the steady state, the count of rounds
    to reach it, and the gain a round, the factor one bounce multiplies an error by. The standing is
    taken at the steady state. The first reading says whether the vestibule's walls then read high
    on the CPU with the merge at the ray's end, and which merge holds the loop nearest one. Where
    the CPU still reads near one, the Reply names the next place the device parts from it, and a
    host's session is asked for one probe's light after each of its first frames to set beside the
    CPU's rounds.

10. **Rough reflections read from the cascades.** The next large step after the probe passes is
    reflection, and its rough half is tried first here, whole each frame with no history (the
    lighting's rule stays). A rough surface reflects a cone about the mirror direction, and a cone
    of light by direction is the thing a cascade stores, so a kernel reads it and traces nothing.
    The kernel takes a point, a normal, a view direction and a roughness and gives the reflected
    light, choosing by the cone's width the cascade whose rays are as wide and reading it across the
    cone at the point's probes, with the same sight weighting the gather uses so a wall hides what
    lies behind it. It is written once beside the merges and behind a shape of its own, so a second
    way of reading the cone can stand next to the first and be compared as the merges are. The
    reading is on the CPU against a traced reference that samples the same cone with many rays, on
    the ladder's scenes plus one with a small bright light and one with a colored wall beside a gray
    floor, at roughness 0.1, 0.2, 0.3, 0.5, 0.7 and 1.0. It gives the mean and worst difference by
    roughness, the leak through the thin wall, the cost in reads a point, and above all the
    roughness below which the cascades' directions are too few and the reading parts from the
    reference by more than 0.10, since a traced ray takes over below that mark in a later item. A
    sheet shows a row of spheres or a floor strip by roughness, the kernel beside the reference with
    a difference panel. The Reply says the mark, what sets it (rays a probe, probe spacing, or the
    far cascades' sky share) and what a host needs to hand the kernel. No host is named and nothing
    is taken from one.

11. **A merge that blends about its own probe, and a ladder scene that ranks as a host's device
    does.** A host read three ways of lighting a ray past its interval in a real scene, a sunlit
    floor under a roof's edge beside shaded walls, with the bounce at zero and settled. The merge at
    the ray's end read 0.739 and 1.382 of the reference on a wall where the host's own merge reads
    0.524 and 1.064, and the wall's upper parts carried the surplus. The host's merge differs in
    where and how it reads the far probes, and with its march test off it still holds those upper
    parts, so the place and the read carry it and not the test. The ladder ranked these the other
    way round on its own scenes, so it does not yet hold the case that decides. Two things follow.
    First a merge behind the shape, in the form the host asked for. `farLightAbout` takes the near
    probe's place and blends the far probes about that place and not about the ray's end, and reads
    each far probe along the way from it toward the point of the near ray nearest that far probe's
    reach. The two go together, the blend about the probe without that read fell to 0.271 and 0.615.
    The sight test stays a separate choice on top. Second a ladder scene that holds the case, a
    floor lit by the sun through an opening with the shadow line of an edge across it, walls in
    shade lit by that floor alone, and a low part and a high part of the wall read apart, at the
    host's configuration and the module's, with the bounce at zero and settled. The pass mark for
    the scene is that it ranks the merge at the ray's end above the reference on the wall's high
    part as the device did. The Reply gives the ladder's standing with the fourth merge and the new
    scene, says whether the merge at the ray's end stays the default, and names what a host hands
    the new merge that it does not hand today.

12. **What carries the high wall's surplus in the arcade court.** Every merge on the ladder reads
    the court's high wall at 2.37 to 2.73 of the trace at a host's configuration, so the surplus
    lies outside the hand-off, in a scene made to hold a host's case. This item finds its source on
    the CPU by taking one thing out at a time, as the host's readings did. Read the high wall with
    the far cascades' light set to zero (the near interval alone), with the sky share set to zero,
    with each cascade's rays a probe doubled, with the probe spacing halved, and with the probes
    that stand inside or behind the roof left out, and give the wall's reading for each beside the
    trace. Follow one probe at the high wall through its texels as the parity replay does and name
    the texels that carry the surplus and where their rays end. The Reply names the source in one
    reading or says it is suspected, says whether the same source is in the module's configuration
    (the high wall there), and proposes the mend with its cost. No mend is made in this item unless
    it is a fault in a kernel, which is mended with a test.

19. **The finest probes from the view, kept; the coarse levels as fixed world grids.** The direction
    of 2026-11-26 at 16:3x (Decision 11), after item 18's fallback for a point no probe sees and
    before the lintel's carry-over and the single trace. Two changes to the split store. A probe,
    once placed from the view, is kept until memory presses rather than freed the frame after it is
    last asked for, with the store's memory read and a rule for what goes first when it fills, so a
    turn of the eye finds the probes it left behind still standing; and the levels above the finest
    are plain world-space grids that never move with the eye, the finest level alone placed from the
    visible surfaces, so a fixed point's level is set by where it stands and never changes as the
    eye comes near, in place of the level by distance from the eye. Read on the corridor walk
    against today's 0.360 and 0.609 worst step and on the whole ladder, the store's memory beside;
    the walk's bound moves toward 2% with it. One or two commits, the hand's change said if any.
    Ruled on the second change at 16:4x, the level by distance dropped outright. Every surface point
    asks for and gathers from cascade-0 probes at the world's 0.25 spacing placed from its surface
    and kept, and the levels above are further cascades on fixed world cells of 0.25 times two to
    the level; far surfaces take as many probes as near ones, their rays a frame fewer a probe and
    filled over frames by the keeping, with the probe count, the rays a probe and the memory read on
    the corridor and the ladder. On 2026-11-27 at 19:01 both changes are recorded at 10c530a with
    item 20, one commit because the keeping's age bins and the fixed grids' keys share the clear and
    the entry layout, 241 tests green, pushed, its run read next tick. The hand changes. SplitStore
    loses levels, reach and age and defaults to 6 cascades; clearSplitTable takes the frame; an
    entry is 8 uints; splitLevelLight becomes splitFinestLight; splitLevelOf and splitLevelAt go.
    Last eye 7,665, 1,740, 474, 114, 32 and 8 probes by cascade, 6,129 asked, 4.1 rays a probe; 78.6
    MB at 8,192 slots and 157.3 MB at the default. Review, the key bounds the store at 63.5 units
    from the eye at 0.25 and the corridor at the engine's configuration asks 36 and 20 probes of its
    coarsest pools, which hold 32 and 8, so the two coarsest pools are read for fullness at the
    engine's reach under item 21 or a sixth change to this item, the pool sizes set from the reach
    and the spacing rather than fixed. The sixth change, the pools, is in a99aae0 with item 21. The
    first cascade holds the slots and each cascade above the square of the root of the slots over
    two to its level plus two, 8,192, 2,304, 625, 196, 64 and 25 against the corridor's asks of
    1,740, 474, 114, 36 and 20; memory 130.7 MB at 8,192 slots and 216.3 MB at the default, the walk
    leaving no probe without an entry. Two scenes still ask past their pools, the court for 410
    finest probes and the lintel for 2,212 second- and 83 third-cascade probes, the lintel 0.339
    against the quarter pools' 0.319, carried into the lintel's item.

34. **The store's bounce read against the grid's full bounce at four places.** Found on 2026-11-29
    in a host whose split store lights its own hits: the floor behind a thin wall lit where the grid
    leaves it dark, the wick's reference, the grazing floor and the corridor walk off their bounds.
    Its readings, its rulings and the shapes that were read and built stand in REVIEW-ARCHIVE.md
    under Item 34, its text until 2026-12-23.

    Open are three. The umbra's edge is pulled in about a finest spacing by the cascade above. A
    host's door wall swings between runs, its bottom right sixth from 1.04 to 1.36 of its trace, by
    the store's light and not by the gather. The court's spreads sun step reads 0.743 of its start
    at frame 16 against a bound of 0.7, by the light above along one child way behind the step.

    Nothing is built for them while item 75 is read. The item closes with the split's removal where
    the sweep is ruled in, and is taken up again where it is not.

35. **Every way of a probe above holds a ray within a bounded count of frames.** Found on 2026-11-29
    under item 33, by readings not committed. The closed room seen at its floor alone reads its hits
    0.9922 of their light at frame 32 against a bound of a 200th, through one way of a second-
    cascade probe still holding no ray, which a finest way letting light through takes as none from
    above. Over 24 draw offsets the bound at frame 32 misses for 4 draws under the entry-ordered
    draw and 8 under the order-fixed one, and every draw of the 48 holds by frame 64, so the test
    held at d99169e by its draw alone. A probe above fills its ways from the rays of the probes
    below that happen to fall in them, with no bound on the frames a way waits. The fix bounds it, a
    probe above tracing a ray of its own into each way that no ray below has reached within a set
    count of frames, or the rays below drawn so that each way above is reached within that count,
    the count read on the ladder and the cost on the CPU kernel. Item 33 reads the closed room at 64
    frames with this cause named; the test goes back to 32 frames under this item. After item 34,
    before item 28.

38. **A changed probe's light follows the change at one pace wherever the probe's cell lies.** Found
    on 2026-12-01 by the engine's moved-origin room, which holds that a scene reads the same far
    from the world's origin as at it. With a lamp moved, the room's back wall the lamp lights reads
    darker for the two frames after the move where the room lies half a repeat of the store's keys
    off the origin than where it lies a whole repeat off, 42 to 48 pixels of the wall apart by more
    than one on a CPU device and none on a hardware device, none with the lamp held still and none
    30 frames after the move; the keys are taken against the store's origin, the finest cascades'
    keys the same at both places and the coarse cascades' different, so the pace a changed probe's
    light is refreshed at follows its slot in the table on a CPU device. The item reads where the
    pace comes from, the order the slots are visited in, a probe's fresh frames or the merge's walk
    over the entries, with the room's two frames after the move read at whole and at half repeats on
    the CPU kernel and on a device, and makes the pace a function of the probe's cell and the frame
    alone, the order test holding to the bit as it does. Taken after item 34's first change; the
    engine holds its half-repeat cases until it closes.

39. **Air asks the store for probes.** Written on 2026-12-02 from the engine's fog under the split
    cascades. Finest probes stand only near seen points and the hits' seeds, and a coarser probe's
    merged light starts at its interval, 0.4, 2.0 and 8.4 units out, so a fog cell more than a
    spacing from any face takes no light from the store, and the engine's air reads a quarter of
    what it read from the grid's probes; a read of the coarser cascades by the field's distance
    lifts nothing, since the field keeps its distances exact within four cells alone. The module
    lets a host ask for finest probes at places in the air as seen points ask, on a stride of its
    fog cells, their rays over the whole sphere, with their pool's growth as the finest pool's alone
    (about 1.9 KB a probe, against 25.6 KB a slot where every pool grows), read on the ladder's
    rooms with fog and sized by the host, which at 800 by 450 and a stride of two asks for about
    5,800 probes, one ray a probe about 0.33 ms with a way refreshed every 32 frames and one ray a
    way about 10.5 ms; the shape that lights the open air within a tenth of the trace at the lesser
    cost is the item's. Taken after item 34's first change and item 38.

40. **A ray that leaves the field carries the sky's through share.** Written on 2026-12-02 from a
    host's reading. In `rc_split.slang`, `addSplitLight` adds the sky's light for a ray the field's
    march ends as `RayLeft` but gives a through share only to `RayPast`, so a host reading the sky's
    share along a way (an environment reflection weighed by the store's sky share) reads 0 wherever
    its rays march the field and leave it, and the share reads right only on a device whose rays
    trace past the field. The shape is one change, `RayLeft` taking the same through share as
    `RayPast` where the ray carries the sky, with the ladder's sky scenes read before and after and
    the hosts' sky-share readings in the reply. After the convention's commit and the 64-way reading
    of item 34.

41. **The sheets' march takes the leaving step.** Written on 2026-12-03 from a host's take of
    `600c3cf`. `traceFieldSheets` has no leaving flag, so a host whose field is the sheets' carries
    `traceLeavingRay`'s band itself. The module gives the sheets' march the same leaving step as
    `traceLeavingRay`, stepping on while the distance stays under `MarchHit` times the cell and
    above the first distance less that band, then marching as any march does with the counted steps
    kept so a capped march reads capped, declared once beside `traceLeavingRay` so every host's rays
    start the same way through either field; the hosts' copies go when it lands. After items 34 and
    40.

42. **The pool layout computed once a pass.** Written on 2026-12-03 from a host's reading of its
    split kernel. With the host's ray kept out of line, `rc_split.slang` is 22,807 of the kernel's
    42,669 instructions, most of it the pool layout, `splitPoolSide`'s square root and two while
    loops inlined through `splitPoolProbes`, `splitPoolFirst` and `splitLightFirst` at every use,
    five lines of it about 7,250 instructions. The layout is computed once a pass into a small
    struct the passes take, or its functions are kept out of line, whichever keeps every host's
    declarations, with the kernel's instruction count and SPIR-V size before and after in the reply.
    After items 34, 40 and 41.

    Open again on 2026-12-03 at 08:05: at a host's device `d226043` costs every split pass about ten
    times (its door view's trace 69 to 772 ms, seeds 24 to 214, gather 7 to 74, merge 7 to 44), the
    out-of-line functions paid as calls in every way loop, which the CPU walk did not show. The
    second commit computes the layout once a dispatch into a small struct the passes take, the
    pool's firsts, sides and counts by cascade, with the hot readers inlined again and the
    `[noinline]` gone, read against `d226043` and `c15e295` on the SPIR-V, the instruction count and
    the CPU walk; the host reads its device at the pin move and pins `c15e295` until it lands.

43. **A ray whose end alone is read takes a call of its own.** Written on 2026-12-03 from a host's
    reading of its kernel. Of the ten places a host's lit hits compile into the split's kernel, six
    read only where a ray ends: `splitPartStart`'s test and stretch in `addSeenRay` in the trace and
    seed passes, two more in the seed pass, and the marches of `splitProbeSight`, `askSeenProbes`
    and the merge's gap. `IRayHits` gains a second call for a ray whose end alone is read, with no
    light, and the module calls it there, so a host's shading compiles only into `addSeenRay`'s own
    and part; the hosts' declarations and the kernel's SPIR-V size before and after in the reply.
    After item 42.

49. **Small emitters sampled by too few rays at a hit.** Written on 2026-12-04 from a host's
    reading. Where a host carries its glow lights' light at the split's hits through rays that trace
    meshes, emitters no wider than twice the finest spacing are sampled by too few rays at the
    host's highest quality, a bulb reading 1.57 of its face's light, a rod 1.145 one block out, a
    block 1.26 at 3.6 blocks against 1.02 near, a pool from forty blocks 0.88 of its reading from
    five, a wall past a pillar 0.680 against 0.814. The shape is read here, a hit's rays toward
    emitters under that width taken as a light sample of the emitter's face rather than a hit of the
    ray, or the finest's rays toward such emitters stratified, read on the ladder's lamp scenes with
    the host's six cases as the bar.

58. **The passes' cost brought as low as it goes, the readings held.** Written on 2026-12-06 from
    the direction of that evening: each pass of the split at a host's three views, the largest
    first, each cut one commit with the kernel's results unchanged to the bit or the ladder no
    further from the trace, the walk's step under 2%. Its readings and rulings stand in
    REVIEW-ARCHIVE.md under Item 58, its text until 2026-12-23.

    In are the facing table (`45d4b38`), the gather on a table of 130 corner normals (`ba03ddc`),
    a way found without an angle (`3d3793d`), the ask's corner kept for the trace (`927b213`), the
    shape's layout laid once in 36 bytes and the corner sights in one function. Refused are the hits
    on the corners table and the sight's march ended short.

    The next cut was to be the hit's facing reads in half floats. It is not built while item 75 is
    read, whose sweep takes these passes' place where it is ruled in. The item closes then, and goes
    on from the half floats where it is not.

61. **Following rounds half up.** Written on 2026-12-17 from a host's ask. `FrameOrigin.Following`
    takes the multiple of step nearest the eye with `Math.Round`, which goes to the even multiple
    where the eye stands midway between two. A room midway between two steps then stands past its
    origin at one midpoint and short of it at the next. A host that keeps a store's first origin
    rounds it half up itself for that reason. Decided: `Along` takes `Math.Floor(eye / step + 0.5)`,
    which rounds toward the greater multiple on either sign, and the remark says so. `StepsFrom` is
    left as it is, since the origins it parts are whole multiples apart. SplitStoreTests gains the
    midpoints at 1.5, 2.5, -1.5 and -2.5 steps on each axis, each taking the greater multiple, with
    the three-quarter hold unchanged. One commit, the README's line on Following brought to it if
    it says how it rounds, and the change named in the commit under N 7.1, since a host's store
    can then take its first origin from Following again. It comes after item 58's next cut.

67. **A probe's seed place does not hang on which hit asks first.** Written on 2026-12-19 from a
    host's door speck at `c724d59`, read over 8 runs with each corner of the speck's pixels dumped
    in a scratch copy, nothing committed. The speck shows in 1 run of 8: its pixel 0.0142 against
    0.00018 to 0.00030. Every run has the same corners and weights, corners 4 to 7 seen with
    weights summing to 0.377, corner 0 behind the wall, corners 1 to 3 holding no probe. What
    differs is corner 7's probe, cell base plus (1, 1, 1): its light facing the wall reads 0.151 in
    the speck's run against 0.0022 to 0.0027 in the seven others, 0.91 of the pixel's light. Its
    seed sits in one of three places set by which hit seeds the probe first, at the view switch or
    about 60 frames later: in the speck's run 0.14 above the corner on a face whose normal meets
    the wall's at 0.27, in the others on faces at 0.03. The probes' age is the same in runs with
    and without the speck, and the cause and corner are those read at `2028895`. Eight more runs
    with the corner's 128 merged ways dumped showed no speck and four further seed places, none
    the speck run's, three of them not seen from the point; in every run the 14 brightest ways met
    a face unlit from both the seed and the point, so the corner's light is bounced light, and in
    three runs the seed's marches along three ways meet a face at 0.005 where the point's run 5.18,
    the seed set against a face the point clears. Leak against real light in the speck run stays
    unread. Decided: a
    probe's seed place is a function of its cell and the world alone, whatever hit asks first and
    in whatever order a frame's asks run (`askHitProbe`, `splitSeedPlace`, `takeSeedAsks`), and a
    seed on a face turned toward a surface the probe lights from behind is not taken. The bar: the
    host's door speck absent in 16 runs of 16 with its pixel within 0.0003, the ladder's rows no
    further from the trace under LADDER.md's rule, the walk's step under 2%, and the order test
    holding to the bit. One commit, after item 63's second and before item 61; the host reads the
    door at it.

    Form decided on 2026-12-21: every hit on a plane asks for the foot of the probe's place on that
    plane, asks ordered by the plane's quantized distance from the probe's place first and the mix
    of place and normal second, and a standing seed's hits lower their ask too so that the seed
    moves to an ask ordered before it; the clause reads as the seed failing sight of its probe's
    place, tested in `countSeedAsks` with one march for each asked slot, so a failing ask is never
    taken and a probe whose least ask fails holds no seed. The march's binding is named under N 7.1
    in the reply, and the count of asks refused by sight over the ladder's scenes stands beside its
    figures; a probe left without a seed where a row reads it is read before any mark that passes to
    the next plane.

    Revised the same day after the first build: the order test held to the bit, but the closed
    room's seeds read 0.887 to 1.0 against 0.005 and 13 of 25 probes seeded in two views stood
    apart, as a seed built from a hit's sample keeps the march's varying stop short of the face and
    a plane's foot can lie off the face or across a thin wall. Decided: an asked slot marches from
    the probe's place along all six axis ways with a reach of 4 spacings and takes the nearest face
    turned toward the probe, by the march's distance in 256ths of a spacing and then the way's
    index, its seed the march's own hit place with the way reversed as its normal, as a march
    returns no normal; the march is the sight test, and a probe whose six ways meet no such face
    holds no seed, a march that ends at its start in a solid meeting none. The seed is then a
    function of the cell and the world by construction, with no mask of asked ways, and a probe
    marches once in its life. The marches' share of the passes is read with item 73's counting
    beside the figures.

    Read on 2026-12-22 with that form: the corridor's whole walk steps by 0.011 at worst at a host's
    settings and 0.005 at the module's, against the bar of 2%, and moves by 0.022 and 0.011 from end
    to end. The ladder's rows are running.

    Parked on 2026-12-23. On 976b796 the whole suite passes 337, skips 5 and fails 1: the still lamp
    box moves 9.150 levels over 16 frames at the engine's configuration, against its bound of 6 and
    4.631 without the change. The leaks of its own rows are 0. The patch is kept outside the
    repository, and the item is taken up again only if the split stays a layout a host draws with.

68. **The pillar room's two walls lit alike under item 65's start.** Written on 2026-12-19 from
    item 65's readings at `c0d1ea3` with the start of `c724d59` in its two-site loop, nothing
    committed. Under that start the pillar room's lines fail at three of four moves at 32 frames:
    at move 0 the down level reads 0.677 against 0.8, steps 0.135 and 0.119, the mirrored level
    0.887; at 0.125 the down step reads 0.140 over 1.5 times 0.092, levels 0.588 and 0.647; at 0.25
    the mirrored level reads 0.718 against 0.8, steps 0.118 and 0.096; move 0.5 passes. In boxes at
    64 frames over draws 0, 37, 101 and 211 the two walls' levels lie further apart than under the
    start before it at every move, 0.138, 0.208, 0.278 and 0.219 against 0.076, 0.127, 0.120 and
    0.170. The same start's ladder rows read further from the trace at the room with a door (worst
    0.007 to 0.011 at the module, 0.006 to 0.013 at a host), the open box (0.006 to 0.009 and 0.007
    to 0.012), the thin wall's shadow (0.02010 to 0.02067) and leak (0.06353 to 0.06614 against the
    traced 0.06387) and the corridor walk's worst step (0.009 to 0.011), and nearer at the lintel,
    the hall, the vestibule, the court strip and the closed box. Decided: a part's march starts at a
    place set by the probe, its interval and the world alone, never by the height or plane of the
    point that asks, so that a probe lights both walls alike whichever side asks first, and a
    host's three cases item 65 mended stay mended. The bar: the pillar room's lines asserting and
    passing at all four moves, the walls in boxes no further apart than 0.076, 0.127, 0.120 and
    0.170 at the four moves, a host's far room under 1.5, eye walk under 0.02 and glow with the wall
    taken away under 0.0105, the ladder's rows under LADDER.md's rule with the five rows above read
    in the reply, and the walk's step under 2%. One commit, after item 67 and before item 61; the
    host reads its three cases at it.

75. **The light swept through the field's cells.** Written on 2026-12-22 from the direction to a
    light fast at every size. It pauses, off, since the split was chosen over it on 2026-12-25, and
    stands whole with its readings in REVIEW-ARCHIVE.md under Earlier wordings. The light in the
    voxels, item 111, is what follows both.

83. **The ways' own error, and a table that may make less of it.** Written on 2026-12-24 from the
    reading of a bright square on a black wall. The wall across takes 1.52 times its light on the
    mean from a square of 4 cells 24 cells away, and 1.33 times from one of 12, where the split
    takes 1.07 and 1.04 and lies three times nearer by place (item 75's archived reply holds the
    table).

    **The cells do not cause it.** The light the 96 ways carry straight from the same squares onto
    the same wall, summed by hand with no cells between, comes to 1.50 and 1.31 times the exact
    share. At 48 cells it is 1.38 for a square of 4 and 1.52 for one of 16. So the read and the
    spreading add next to nothing, and the excess is the table's. Its eight ways nearest an axis lie
    18.7 degrees off it. They stand for a twelfth of all directions, and for the light onto a wall
    across that cap is balanced near 23 degrees, so a wall that fills the middle of the view takes
    too much of them and one that fills more takes too little.

    **One other table was read and stays out.** It was of the same form and cost, the first set's
    reaches 0.932, 0.0945 and 0.350 and the third's 0.7635, 0.584 and 0.276. Read on 2026-12-24,
    today's figure first: the squares' light on the mean 1.52 and 1.19 for 4 cells, 1.33 and 1.11
    for 12, and the ladder's worst part 0.0630 and 0.0341 at the module's setting, 0.0738 and 0.0587
    at an engine's. But the ladder's mean goes from 0.0147 to 0.0155 and from 0.0212 to 0.0227, the
    streaks from 0.482 to 0.745 and from 0.106 to 0.180, and the floor behind the tipped wall from
    0.289 to 0.377, over its bound. Today's table stays, and no third one is tried.

    **The same square in a room that reflects** half of its light, read on 2026-12-24 on the wall
    across at 24 cells. The sweep takes 1.27 of the trace for a square of 4 cells, from 0.47 to 2.02
    by place, and 1.18 for one of 12, from 0.90 to 1.30. The split takes 1.01 for both, from 0.77 to
    1.32 and from 0.88 to 1.12. The light straight from the square is 0.58 and 0.57 of the whole
    there. With that share taken at the 1.52 and 1.33 of the black room, what bounces reads 0.93 and
    0.98 of the trace, a rough figure from two runs. So the bounce gains nothing and hides the fault
    only by its share.

    **Not begun: 192 ways in eight sets.** A lap of 32 frames is what it would cost. An engine's
    lamps come by their own sums and not by the ways, so what the ways carry straight is the sky's
    light, glowing faces and the first bounce of a patch of sun. The room lit by such a patch alone,
    read at the binding, decides whether that error shows in a picture, and the lever is ruled on
    there.

92. **The slow climb of a closed bright room.** Written on 2026-12-25 from item 90. In a closed room
    whose faces give back 0.8 of the light, a store that never rests lies 20.7% under a trace with
    every bounce at frame 224 after its lamp came back and 12.5% under it at 896. One that rests
    lies 23% under it at 224, 896 and 2,048 alike. Its light is made of bounces off bounces, so a
    mean of all frames climbs slowly and the frames a way takes alone, which climb fast, end too
    early. With 64 frames taken alone it lies 2.6% too bright. So the mean holds the light down and
    the rest only keeps it there.

    Out by their readings: a frame in 16 taken at rest, a heavier weight for the rays of ways a
    change let go, and a stricter test of a frame's move, by one spread, by eight frames or by both.
    The full readings stand in REVIEW-ARCHIVE.md under Earlier wordings.

    A third form is read in a scratch tree: a way keeps its mean but forgets sooner while the rays
    around it come in brighter or darker than the light it holds, and does not rest while they do.
    At 5% missing the rays come in only about 1% brighter, so they are summed over frames. They are
    summed over a part of the world and not over a whole cascade, or a lamp that never stands still
    in one room would keep every other room awake. A row reads that. If it fails the court or the
    walk, a fourth form is read once: the held light is scaled by the ratio of the rays to it, part
    by part, which adds no grain. If neither holds, the README tells the shift and the item is
    parked.

    A closed room whose faces give back 0.5 lies 4.8% under its trace at rest at frame 896, where a
    store that never rests lies 0.3% under it. Of an engine's fourteen rooms thirteen lie within
    2.5% of the same room awake. The one that does not is lit through a door that stands ajar, so
    few rays find its light: it is 6.0% darker at rest and 11% in its darkest twentieth. So the
    third form is read in a second room behind a narrow gap too.

    It holds once that room and its darkest twentieth lie within 5% of an awake store's. The door's
    scene of item 93 at rest after its lamp went off lies up to 5.2% off a room that never held the
    lamp, at the lamp's own wall, and a sixteenth there must lie within 4%. That table is taken anew
    on item 96's form before the third form is built. A host rests by default once this item is
    done.

95. **The step that starts a way again by its spread goes.** Written on 2026-12-26. `keepSplitLight`
    takes spreads past which a way's frames disagree with its light, for a host whose ways take many
    rays a frame. No host is left that does. One leaves the step off, and since it sends a limited
    count of rays a probe, its ways take few rays a frame, which the comment itself gives as the
    reason to leave it off. A change is told by its box, and the rest lets go of what is lit through
    it.

    So the spreads leave `keepSplitLight`, with `SplitAgreeSpread`, `SplitAgreeMost`,
    `SplitAgreeSlack`, `SplitAgreeShare`, `SplitAgreeRays` and `SplitAgainRays`, the README's
    sentences and the rows that read the step alone. The mean of the squares of a way's light goes
    too, since the step alone reads it, unless item 92's form has come to read it. Its uint then
    holds the count a way of a probe just taken keeps in its low bits, and nothing else. The walk
    and the ladder read the same to the digit, since every host passes 0. After items 92 and 93, and
    after the host's own setting is gone (3DEngine item 370), so that no pointer breaks a build.

97. **A seed asked for behind a face.** Written on 2026-12-26 from item 93's readings. On the path
    of a host's own ray query, a ray that meets a face from behind lights its hit and asks for a
    seed there, where the march of the field ends early at such a face. Rays that meet the face from
    in front then keep that seed, since `askHitProbe` checks only that the probe stands and holds a
    seed. So a seed may stand on the wrong side of a wall and light it from there.

    The case that matters is read first, an eye that walks into a room from outside, where the hits
    from behind come before those from in front. If the light it leaves is off by more than the
    store's own grain, a hit from behind asks for no seed. If not, the reading closes the item.

98. **A second change soon after a first.** Written on 2026-12-26 from item 96's readings. A way
    that let its light go for a change holds `SplitChangedBit` until it has 256 rays again, and
    `keepSplitLight` has it follow no other change until then. The bar keeps two ways from starting
    each other again without end. It also has them miss a change that is new. A lamp put off and on
    again within about a second leaves the floor beside it 12.4% too dark at rest and 8.2% awake 64
    frames after it came on. With every mark cleared as it comes on, that is 0.7% too bright in
    both.

    It follows item 96 and comes before item 92's third form. The bounds are the floor and the wall
    16, 32 and 64 frames after the lamp comes on, at rest and awake, within the draws of the run
    whose marks are cleared. Three rows may read no worse than before: item 93's ring, a lamp that
    moves at every frame for 64 frames, and a light that dims by a hundredth about every ten frames.
    A way that followed every telling of the last two would start again each time and never settle.

    Two forms are tried, the simpler first. In the first the bar ends sooner, read at 32 and at 64
    rays. In the second the bar is for one change: each telling has a number of two bits, a way
    keeps the number of the change it last followed, and it passes over a way only where that one
    holds the same number.

99. **The finest's merging ways packed into full groups.** Written on 2026-12-26 from an engine's
    readings after a cut, and changed the same day. The first form, which passed over a probe
    nothing reads, is out: such probes merge 6% of the ways at that engine's door and 1 to 2% in the
    module's scenes. It stands in REVIEW-ARCHIVE.md under Earlier wordings.

    At the door at 1920 by 1080, 100 frames after a plain cut, the merges take 6.1 ms and the
    facings 3.1. Where the store is emptied at the cut they take 4.9 and 2.3, so the probes left
    behind cost 2 ms. The 2.7 and 1.2 ms of a lamp put off and on are no yardstick, since many
    probes were then never lit again, which item 101 mends. The merges' time follows the groups of
    64 threads that hold at least one way that merges: 0.67 ms, 0.50 more for each thousand such
    groups at the finest and 0.053 for each thousand above, which fits 18 readings within 0.05 ms.
    After the cut 7,700 of the finest's 8,192 groups hold one, with about 30 of their 64 threads
    each. So 3.9 of the 6.1 ms go to the finest's groups, half of them empty threads.

    A pass with a thread for each way of the finest writes the ways that merge (`splitWayMerges`)
    into a list, and the merge into the finest is dispatched by the list's count. By the fit that
    leaves about 3,650 groups and 1.8 ms, before the list's own cost, which only a trial tells. The
    cascades above stay as they are, since they cost 1.5 ms together and most of that is the part
    that never falls.

    It is taken if the light is the same to the bit, over a cut, a walk and a lamp switched, at rest
    and awake, and an engine reads the merges at its door after a plain cut at least 1 ms cheaper
    and no view dearer by more than 0.1 ms. If not, it is left and its figures are written here. A
    host binds one buffer more and a dispatch by count. Items 101 and 104 change how many ways
    merge, so the groups that hold one are counted again before the trial.

    The light pass runs over a pool's empty entries too: pools 27% larger took 0.25 to 0.28 ms more
    there in a scene that refuses nothing, and the merges 0.11 to 0.12. If the list is taken, the
    same is tried for the light pass, by the ways that hold rays, under the same two conditions.

103. **A probe whose parent the pool refused.** Written on 2026-12-26 from item 102's readings. A
    scene can always ask for more probes than a pool holds. In the same scene with the rays marching
    the field, up to 187, 235, 23 and 6 takes a frame are refused in the third to the sixth cascade,
    and patches come and go on the wall and the floor. Pools for that case take 307 MiB and about
    0.6 ms more, so they are out.

    The question is what a probe below takes in place of the missing one's light, so that a full
    pool shows little anywhere and the same in every start. The probes beside the missing one lend
    already where they stand. Three forms are weighed in writing before one is built. The probe
    reads the cascade above the missing one, which skips the missing interval, so light can come
    through a wall that stands in it. Or the pool gives its places by a rule that does not turn on
    the order of the threads, first to the probes most points ask for. Or a way that lost its parent
    keeps the light it last held from there.

    It holds when the marched scene over 16 starts has no patch past the row's bounds that wide
    pools do not have too, with a wall in the skipped interval letting no light through. It comes
    after item 99.

112. **Cascade 1 refuses at a thin wall with 1,024 slots.** Written on 2026-12-28 from item 109's
    coarse pools. With the refit and without, cascade 1, capped at the finest pool's slots, refuses
    358 probes at the last frame and 365 at most, 3 of the 80 lit points read 0, and the lit room
    holds 0.902 of its trace. At `8480a191` the same row stands 501 probes of cascade 1 and refuses
    none, while 2 of the 80 lit points read 0 there after 16 frames, so the asks a refused finest
    probe makes of cascade 1 in its stead since `690e4655` may be the cause, which is not read
    apart. It waits behind items 91 and 111. If the split still stands as a method shown after them,
    the reading is whether the cap or the count of slots is what a small store lacks.

114. **A table full of finest probes leaves the coarse ones no slot.** Written on 2026-12-28 from
    item 113's readings, a fault that stands at `8480a191` and before the take. With every place of
    the bounce seen at 512 and 256 slots no probe of any coarse cascade stands, none is counted
    refused, and 64 of the 80 lit points read 0. At `690e4655` all 80 do. The view asks for about
    eight times its finest pool, the finest's keys fill the table's 4,096 and 2,048 slots, and a
    coarse probe finds none free.

    An engine's widest view read so far, an open floor at 3840 by 2160, asks for about 32,000 finest
    probes against a table of 131,072 slots, so no view read there comes near it. It waits with item
    112 behind items 91 and 111. If the split still stands as a method shown then, a key the table
    has no slot for is counted first, so the store is not dark without a sign of it, and the coarse
    cascades keep a share of the table no finest key can take.

115. **A refused probe asks for one that may lie inside the wall.** Written on 2026-12-29 from an
    engine's reading at `23124259`. A finest probe the pool refuses asks in its stead for cascade
    1's cell at half its own, `(cell + 1) >> 1`. On a face that looks toward the minus side and lies
    on an odd cell that probe lies inside the wall, no other is asked, and the point sees none. In
    that engine's rooms 55 to 70% of the refused points on such a wall take no light, and moving the
    wall by one cell moves the fault to the ceiling.

    It shows only where the pool refuses, and a host's picture fills those points from their
    neighbors. It waits with items 112 and 114 behind items 91 and 111. If the split still stands as
    a method shown then, the probe asked for is the one on the side the point sees, by the point's
    normal, read on faces that look both ways along each axis at odd and at even cells.

    The same gather gives 0 to a point that sees no probe above and to one that sees probes without
    light, and a host that lights the first from beyond the probes then lights the second too, so an
    unlit room seen from far with the pool full may take the sky's light. If this item is taken, the
    gather tells the two apart.

120. **Walls that only touch let a ray through a seam inside a cell.** Written on 2026-12-30 from
    item 118's first part. Slabs and sheets tiled edge to edge, their seams half a cell into a cell,
    let 65 and 55 of 100,000 rays through that are aimed beside a seam, before and after the fill's
    mend alike, where seams in the cells' sides or a hundredth of a cell in let none. A scene's
    floors and walls are tiled from pieces, so it is 0 that is asked. The cause is written before a
    mend. To test first: the cell holds two pieces of one plane from two faces, and a ray is held
    against the extent of one of them, or the two shares are drawn as separate chances.

    It holds when both rows read 0 at half a cell and at a quarter, the closed rooms at the two
    widest cells, which let 17 and 175 rays out, read no more than that, and the fill's time on the
    tests' garden is within a tenth of what it was.

121. **Walls thinner than a cell let rays through at their seams.** Written on 2026-12-30 from item
    120's reading. In cells of 0.5, on the fill item 120 mends, plain slabs 0.1 to 0.75 of a cell
    thick let none of 200,000 rays a side through at any of 12 places in their cell. The same slabs
    tiled from pieces of 2 cells let up to 2.03% through at 0.1 of a cell, 0.84% at 0.25 and 0.43%
    at 0.5, and none at 0.75. A store of seven levels has cells of 0.5 from 32 units on, so a dark
    room far off takes some of the light outside. To test first: once a seam's two side faces
    cancel, the front and the back are left, and the cell stays full and stops a slanted ray by
    chance, where a plain slab's cell of the same front and back stops all.

    It comes after item 120 and holds when each of those rows reads 0, the thin post and the corner
    stay as item 120 has them, and the garden's fill is within a tenth of its time.

122. **A pixel whose key another pixel answers for finds no cell.** Written on 2026-12-30 from an
    engine's reading at `b95b118`. In a closed room with walls 0.05 thick, 142 of 1,536 points have
    no cell on a CPU device and 6 on a GPU, the same after 1, 14, 80 and 600 frames. No number runs
    out, no claim stays open, the longest run of taken slots is 3 of 16, and the points are never
    asked for. Read in the code: `loadLook` takes one pixel a key and group, the highest thread, and
    asks where no cell of the key fits that one. A pixel of the group that lies on another plane of
    the same cell, such as a wall behind a bar, is then never asked for and falls to a wider cell or
    to none.

    It comes before item 120. Counted from the picture's top, the 142 points lie in rows 0 to 3 of
    their group of 8 by 8, 29, 62, 37 and 14 of them, and none in rows 4 to 7. The thread that asks
    for a key is the same in whatever order a device runs a group, so that alone does not give 142
    points on one device and 6 on another. A second cause does, that the table a group of 64 pixels
    shares runs full. It holds 128 keys where a pixel takes 4 or 8, and leaves out whoever comes
    last. In the module's own closed room of 48 by 32 points 93 lack a cell with the threads in
    rising order, 90 of them without a slot, and 6 in a mixed one. In a picture as fine as 720 rows
    no pixel lacks a slot, and the first cause alone leaves 1 point of 6,144 beside bars. Both are
    counted apart before a mend, in rising, falling and mixed order, with a table of 128 and of 256,
    and the keys of a group at 1,280 by 720 with them.

    The mend to read first is for both. A pixel whose level gives it nothing, or a column of which
    got no slot, looks its own columns up alone, and asks for its own key where fewer than four
    points stand under it, by the same tag a frame. A wider table is weighed against it by the
    group's shared memory and by the time.

    It holds when no point of a closed room lacks a cell at rest, over the draws, on two planes half
    a cell to a cell apart that face one way as well, when a still picture without such planes is
    the same to the bit, and when nothing is asked for at rest. A picture's time stays within a
    twentieth.

123. **The light about what moves follows late.** Written on 2026-12-30 from item 118. With at most
    2,048 rays a frame sent again for copies that go on, the light beside a cube that stopped is
    within 5% of a light begun after 36 to 40 frames, where 13 to 15 did without the bound, and
    until then up to 1.4 times of it. A cube 1.6 units wide shows 1.18 times of it at a turn of
    0.015 a frame after 40 frames and 1.3 times at 0.04. It is asked to be within 5% after 15
    frames, a quarter of a second, and to show no more than 1.1 at a turn of 0.04.

    It waits for an engine's time of a frame with a thing that turns, at 2,048 and at 4,096 rays. If
    4,096 stay under 0.3 ms over rest, the bound grows with the cells of the copies in view. If they
    do not, what a copy marks is made narrower first. No kernel is changed before those figures
    stand here.

124. **The light of many lamps in the cells.** Written on 2026-12-30 from an engine's readings. A
    street of its takes 33 to 37 ms a frame at rest with this light and up to 64 glowing lamps
    beside it, and 6.4 without the lamps. The fill takes under 0.02 of it and the light 0.33 to
    0.45. The rest goes to rays from each point of the picture to the lamps and to a sum over the
    lamps at each pixel, both made anew in each frame, though neither lamp nor wall moves.

    To weigh first, in a reply. Up to 256 lamps by index in the place of the four, each a place, a
    size, a light and a reach, of which a cell of the view and an end choose a few by what each
    would give there and send rays to those alone. What a cell finds of a still lamp past still
    walls is kept with its links, and a lamp or a thing that changes is named by `VoxelLightChanges`
    as today. A pixel takes the lamps' light from its cells with the bounced light. That makes a
    shadow's edge as wide as a cell, and close to a lamp the light changes faster than a cell does.
    Where that shows, the nearest one or two lamps stay with the pixel, named by the cell with their
    unhidden part. The reply gives the memory of a cell for it and what names a changed lamp where a
    bit for each, as today, does not carry 256.

    What the engine reads in that street. It carries 130 lamps and lights 64, which leaves a wall
    dark. From 18 to 41 reach a point one cell wide. The brightest holds 0.58 of what arrives there,
    two 0.76 to 0.80 and four 0.89 to 0.91, so a fixed few leaves a tenth out, and one more drawn by
    chance from the others and kept could stand for it. The lamps are 0.07 to 0.36 units long and
    one 0.90. A fifth of the traced light by night is the first face's reflection of the lamps, so a
    cell that names its brightest two with the unhidden part of each lets a pixel reflect them. A
    lamp's reach will change with the exposure, and that is no change of the lamp.

    It holds when the light is within 5% of the reference over 20 draws in a room and in a street
    with 49 lamps, when none of it passes a wall 0.05 thick, when no ray goes to a lamp at rest, and
    when a lamp that goes off is gone in the frames a lamp takes today. No kernel is written before
    the form is answered.

125. **What the light waits for at rest and after a turn.** Written on 2026-12-30 from an engine's
    readings, to be explained in a reply after item 122 before anything is changed. At rest the
    passes take 0.44 ms, but in a street they wake for about 38 frames every 245 to 290 frames, up
    to 1.0 ms, with nothing changed, and after a jump they stay near 1.1 for most of a minute. A sun
    turned by 0.9 degrees takes them from 0.43 to about 1.4 ms for 16 to 20 frames, where the turn
    has four, the cast 0.42 more, the gather 0.15 and the two passes over the ends 0.23. The reply
    says what each waits for, and a mend is chosen by it.

## Verdicts

Verdicts 1 to 7 are settled and stand in REVIEW-ARCHIVE.md under Verdicts settled.

## Decisions

Decisions 1 to 5 stand in REVIEW-ARCHIVE.md under Decisions; the last seven follow.

6. **The module is worked by a session of its own.** Decided at 16:43 on 2026-11-18 for the seven
    modules at once. From its first commit the module's session alone writes the module's source,
    tests and documents, and the engines' sessions write here no longer; an engine's coder that
    needs something of the module asks the module's session in a message and takes the commit by
    moving its submodule's pointer. Every open item above that names an engine's or the game's
    session as its worker is the module's session's, apart from the binding inside an engine, which
    stays that engine's. The session's first Reply reads this file against the tree and says what is
    done, what is open and the order it proposes; the review answers, and that order stands. The
    rules are NORM.md's as before, among them no engine referenced (N 2.1), tests that need no
    window and no GPU, the commit's form, a failing test before a mend, a picture on a white ground
    where a thing is seen, and any GPU program through the lock of N 7.9 with a waiting file. The
    session reports each checked commit to the reviewing session, which reads it, pushes it and
    reads its run; it does not push. Here the session owns the kernels' Slang and the interface the
    engines bind through, and the move of 3DEngine's item 265 and BevyCSharp's item 138 is done with
    both engines' coders, each engine's coder keeping its bindings, its tests and its rooms; the
    read of where the two copies differ is written three ways, this module's Reply holding the
    interface.

7. **The module is agnostic enough that a stranger binds it in an engine of their own from its
    README alone (2026-11-18 17:28).** It asks a README section, Binding it in your engine, with
    every interface the module declares, the conventions it stands on and the smallest binding that
    works, a small host in the tests that implements those interfaces with no engine and that the
    section's steps are run against, a test that fails where the library references an engine, a
    window or a graphics API, the form in the Tools module's ReferenceTests.cs, and no engine's name
    in a public member or its summary. The two engines appear in the README as examples. A public
    shape that fits the two engines alone is named in a Reply before it changes. The Slang kernels
    are the part an engine in any language can take, so the README says how to compile them without
    the C# library.

8. **The package id and the assembly are 3DEngine.RadianceCascades and the namespace stays
    RadianceCascades (2026-11-18 17:28).** The prefix gives a unique name. A package is published
    when the time is right and once it is asked for, for a reader who takes the module alone. The
    engines keep taking the module as a git submodule, compiled with them and carried inside each
    engine's one package. Folders and project file names stay.

9. **The radiance cascades before everything else, until they work.** The direction of 2026-11-25,
    given after the machine's restart. This module's next item is the gather's shared step the
    bridge's item 157 waits on, proposed by the session in a few lines and written here, with what
    each engine hands it and the test that holds it; item 10 follows the engine's probe passes. The
    engine runs 313, 304, 316 and 311, the bridge 162, 150 and 157; the other modules and the game
    stay idle until the cascades work.

10. **The module adopts split radiance cascades.** The direction of 2026-11-26, on the published
    sparse method and its demonstration. After item 17's corridor reading the module replaces its
    dense grid about the eye with sparse persisted probes near the visible surfaces and rays split
    by hit distance from the surface points, item 18, measured on the corridor's number and the
    engine's door before the engines rebind; the dense grid's remaining misses are not chased
    further, and the screen cascades stay as they are on top of whichever world probes exist.

11. **The finest probes from the view and kept, the coarse levels fixed in the world.** The
    direction of 2026-11-26, item 19. Probes placed from the view are cached in world space and kept
    until memory presses, and the levels above the finest are fixed world grids rather than levels
    by distance from the eye, so nothing a fixed point reads changes with the eye's place; the
    finest level alone follows the view onto the surfaces.

12. **Fast global illumination at every size, by a sweep of the field's cells.** The direction of
    2026-12-22, said again on 2026-12-23: about 4 ms a frame is an aim and no cap, and a mend of the
    look that costs a few tenths of a millisecond is not left out for the time. The split's passes
    read 67 to 77 ms on a host at 1920 by 1080 with the lamps on, their trace growing with the
    pixels and their merge alone above 4, so cuts do not reach that and the structure changes: item
    75 is read as the main light. Decisions 10 and 11 stand for the split as it is until item 75's
    sheet is ruled on. Item 67 is committed if the run in hand meets its bar and is else parked with
    its patch kept; item 74 is closed by the shortest mend, item 72's lending taken out where the
    host's nine cases pass without it; items 58, 61, 68 and 73 and the host's ask on the slow fill
    wait behind item 75, and come back only if the split stays. The passes at `475ed88` read 34 to
    38 ms at the same size with the lamps on, about half; which of the two the host's base confirms
    is written here with it, and neither is near the aim.

    Simple code is a bound, as the look is: the method is to be easy to understand and to implement
    without losing a needed feature, both listed in item 75. Where two forms pass the ladder, the
    simpler is taken even at some cost in time. Once the sweep is ruled in, the split's kernels and
    the probe grids' with their merges leave the module in the commits after it, so that one method
    stands and not three.

13. **The split store is made fast, and the sweep pauses.** The direction of 2026-12-25, on seeing
    the light of both side by side in a host's scene: the split looks clearly better, so its cost
    comes down with what the sweep taught, under 5 ms a frame as an aim and no cap. Item 90 comes
    first. Decision 12's halt on the split's items ends: 58, 34, 61, 67 and 68 are open again after
    it. The sweep stays in the module, whole and working, until a host's figures for the resting
    store are read.

15. **The world as voxels, with its light in them.** The direction of 2026-12-28. The split's cost
    grows with the picture, and hosts are to run well on weak machines. So the scene the rays read
    becomes a store of filled voxels fixed in the world, out to about 1,000 from the eye, and the
    bounced light is kept in those voxels by a fixed count of rays a frame. About 1 ms for the fill
    and 1 ms for the light are the size of the wish and no cap. It needs no device that traces rays.
    Voxels carry light and are not what a host draws. A history is allowed for the bounced light
    alone.

    Items 109 and 110 end the split's faults first, then items 91 and 111 come before all else. The
    distance field and the split stay until a host rules on item 111's sheet, and the field's other
    readers in a host are counted before it goes. This takes Decision 14's place, which stands in
    REVIEW-ARCHIVE.md.

## Replies

The replies of items 19 and 20 and verdict 3's three cuts stand in REVIEW-ARCHIVE.md under Replies archived.

Replies of the items done up to 18 and of items 50, 51, 53, 54 and 55 stand in REVIEW-ARCHIVE.md under Replies archived.

Item 34's third commit, the lamp's edge tests and the court's sun stepped split into a test of its own stand in REVIEW-ARCHIVE.md under Replies archived.

Item 57's reply, the replies to verdicts 5 and 6, item 58's first and second commits, the ladder's
bound on its split loops and item 58's facing table stand in REVIEW-ARCHIVE.md under Replies
archived.

Item 31's replies, from its first commit to its measure at `3bdd5d4`, stand in REVIEW-ARCHIVE.md under
Replies archived.

Item 59's mend, item 60's reading, item 58's gather reading a table of its own, item 58's store
test bound, its facing pass count, its count of the hits' probe light and the merge's reads, its
count of the sight's marches, D4, B and the laid layout, item 58's corner sights, its merge and ask
read at two pins, and item 62's kept corner stand in REVIEW-ARCHIVE.md under Replies archived.

Item 64's share, closed as read, stands in REVIEW-ARCHIVE.md under Replies archived.

Item 63's two forms and item 71's sizing and bar stand in REVIEW-ARCHIVE.md under Replies
archived.

Item 56's plane start, closed, stands in REVIEW-ARCHIVE.md under Replies archived.

Item 65's start, closed, stands in REVIEW-ARCHIVE.md under Replies archived.

Item 66's rule, item 69's frame and item 70's loops stand in REVIEW-ARCHIVE.md under Replies
archived.

Item 72's carried lamp, its forms and readings, stands in REVIEW-ARCHIVE.md under Replies archived.

Item 73's reading, closed, item 74's mend and item 75's first six commits stand in REVIEW-ARCHIVE.md
under Replies archived.

Item 75's mend of the read's pushed point, its bodies and its read of the six sums, item 77's shift
and item 81's reading, closed, stand in REVIEW-ARCHIVE.md under Replies archived.

Item 79's shift by the steps together and its cap on the raise stand in REVIEW-ARCHIVE.md under
Replies archived.

Item 80's rule for a surface's facing, with the readings of the turned walls, stands in
REVIEW-ARCHIVE.md under Replies archived.

Item 75's row on the streaks of a bright square, with its table, stands in REVIEW-ARCHIVE.md under
Replies archived.

Item 82's pinch and item 79's mark on a jump stand in REVIEW-ARCHIVE.md under Replies archived.

Item 84's limit with its table of holds and item 83's reading of a room that reflects stand in
REVIEW-ARCHIVE.md under Replies archived.

Item 85's form and its mend for a small lamp, with their tables, stand in REVIEW-ARCHIVE.md under
Replies archived.

Item 86's distance with its tables stands in REVIEW-ARCHIVE.md under Replies archived.

Item 87's sign with its tables stands in REVIEW-ARCHIVE.md under Replies archived.

Item 88's call for the light along two ways stands in REVIEW-ARCHIVE.md under
Replies archived.

Item 89's count of ways with its guard stands in REVIEW-ARCHIVE.md under
Replies archived.

Item 90's wake for finer cells with its tables stands in REVIEW-ARCHIVE.md under
Replies archived.

Item 90's limit of the rays a probe with its tables stands in REVIEW-ARCHIVE.md under
Replies archived.

Item 90's ways that rest with their tables stand in REVIEW-ARCHIVE.md under
Replies archived.

**Item 108, closed and not taken.** Its readings, with the third form's way (a), stand under item
108 in REVIEW-ARCHIVE.md.

Item 109's pressed take, done at `690e4655`, stands in REVIEW-ARCHIVE.md under Replies archived.

Item 113's sight, item 109's coarse pools and item 110's frame count stand in REVIEW-ARCHIVE.md
under Replies archived.

Item 91's fill and walk, item 111's light in the library, item 117's exchanges, item 119's form and
its renewal, the doorway's row read over 40 draws and item 118's form and its two parts stand in
REVIEW-ARCHIVE.md under Replies archived.

**Item 122, a pixel's own lookup, a longer run of slots and the build in two jobs.** Two causes left
points without a cell, as the item says, and a third let an ask go on for ever. The points without a
cell in the closed room of 48 by 32 points, by the order of the threads, those without a slot in the
group's table first and those whose key another plane answered second:

| Scene | Rising | Falling | Mixed |
|---|---|---|---|
| Table of 128, no bars | 90 and 3 | 94 and 7 | 4 and 2 |
| Table of 128, bars 0.05 high | 82 and 5 | 73 and 12 | 22 and 12 |
| Table of 256, no bars | 0 in all | 1 in all | 0 in all |
| Table of 256, bars 0.05 high | 10 in all | 0 in all | 5 in all |
| Table of 128 or 256 with the mend, each scene | 0 | 0 | 0 |

Whether the highest or the lowest thread asks moves no point. The rows they lie in follow the order,
rows 4 to 7 of a group with the threads rising and rows 0 to 3 with them falling, as on the engine's
CPU device. The table of 256 leaves points in either scene and takes 14 KB of a group's memory where
the one of 128 takes 8, so the lookup stands alone.

At 1,280 by 720 a group notes 8.2 keys in the room, 10.6 in the corner with bars and 7.7 in the
yard, and 58, 83 and 38 at most. At 1,920 by 1,080 the corner's fullest group notes 87. No group
runs out of slots there, so what those pictures lacked was the second cause's.

| The corner with bars, at rest | 1,280 by 720 | 1,920 by 1,080 |
|---|---|---|
| Points without a cell before | 21 | 52, 0.0025% |
| Points lit by a wider cell before | 326 | 748, 0.036% |
| Both with the mend | 0 | 0 |
| Pixels that look up alone | 368, 0.040% | 810, 0.039% |
| Groups that hold one, and the most in a group | 169 of 14,400, 21 | 448 of 32,400, 24 |
| The picture's pass before, G instructions | 6.280 | 14.056 |
| The picture's pass with the mend | 6.408, 2.0% more | 14.345, 2.1% more |

The engine's corner read 0.07% without a cell and 0.51% lit by a wider one, more than mine by a
factor of 28 and 14, so its next reading says whether something else stands behind the rest. While
the eye walks 0.080% of the pixels look up alone, 24 in the fullest group.

**Asks.** While the eye walks a frame makes 291 asks where it made 278, and 1,762 at most where it
was 1,682, of room for 65,536. The points without a cell on the way fall from 31.7 to 17.3
a frame, and after the stop from 12 to none. A still picture asks for nothing.

**The third cause.** In a pool of 16,384 cells and as many ends one ask came back in every frame
after the eye stood, for a cell that was never made, and kept every pass awake. A claim looks for a
free slot among the 16 that follow its key's, and 17 were taken there, in a table 47% full whose
longest run was 27. The kernel before had the same fault. A claim now looks through 64. The cell is
made and nothing is asked for at rest. The pictures are the same to the bit and the picture's pass
takes the same instructions, since a lookup stops at the first slot never taken. At the pools of an
engine the table is a fourth to three eighths full, where a run of 16 is rare but not ruled out.

**What holds it.** A closed room in three orders of the threads, without bars, with bars 0.05 high,
and close to bars 0.035 and 0.0625 high whose tops share a cell with the floor. No point lacks a
cell from the third frame on, and nothing is asked for or sent at rest. The kernel before fails it
in each order, by 93, 101 and 6 points. A second test puts runs of 40 taken slots in a table under
half full, which a search of 16 slots and one of 32 fail. A picture whose every pixel has its slot
and its cell is the same to the bit in all 80 frames of the room at 96 by 64, in two orders.
`lightVoxelPixel` takes `lists` after `table`, which a host's binding follows, and README.md says
how a pixel looks up alone.

**The build's time.** The ten longest rows are the walk of the split corridor (1,168 s of a runner's
time), the still boxes (741), the small lamp that rests (738), the turned surface (605), the room
through a door (605), the pressed pool (452), the shared origins (435), the dense walk (425), the
ladder's court (332) and the lamp's edge (309). No row was cut and no bar moved. Building optimized
takes 2% off the five longest, since their kernels are native code of the compiler's second level in
either build, so it was left. The workflow runs the tests in two jobs a system, those of the merge
and the rest, by one filter and its opposite, so each test runs in one of the two. `LongestFirst`
starts the longest classes first, so none is left to run alone at the end. By the rows' times of the
last two Ubuntu runs the longer job takes 41 and 49 minutes where the one job took 59 and 72.

**Item 124, the form, before any kernel.** Each cell names a few of 256 lamps and keeps how much of
each reaches it. A pixel sums what its four cells name and sends no ray.

*What a cell names.* A cell of the view names the four lamps that give it the most and one more drawn
from all the others, each with a chance as large as its share of what they give. The drawn one stands
for the others by its light over that chance, so their sum is right in the mean whatever a lamp gives
later, and the tenth your street leaves out is there. An end names the two that give it the most and
one drawn. A cell reads it as one of 64 links, so its noise falls away in the mean. A choice weighs
all 256 lamps by the light each may give at most and by its distance, once when the cell is made. It
sees neither the exposure nor a reach.

*What it costs.* A name is 8 bits and the part of the lamp that is not hidden 8 more, with 8 bits
for the chance of the drawn one and a bit for each name that waits for a ray. That is three uints
more for a cell of the view and one more for an end, whose two uints of the four lamps' sums are
used again, 1.97 MB at the default pools or 3% of the light's 65.1. A cell sends one ray to each of
its five from its own point, before its links, and then one from each of three more places on its
plane that a short ray from the point sees. It sends 20 rays beside its 64 links, once, and none at
rest. A place of an end asks three lamps and the sun where it asks four lamps and the sun today. The
lamps stand in a table of 8 KB that a host gives as constants, so no pass binds another buffer.

*What names a change.* The turn's frame carries a bit for each of the 256, 8 uints. A cell holds its
own few names against them and marks those that moved, with a bit a name in the place of a bit a
lamp. A lamp that comes, moves or grows brighter than it was given for may belong among the names of
a cell that lacks it, so the turn weighs it against the least of the names, and the cell chooses anew
where it gives more. A box names a cell's lamps by the ways that cross it, as today. A lamp's light is
read as it stands in each frame, so one that goes off is gone from the pixels in that frame and from
the bounces in the frames it takes today. A flicker, an exposure or a reach changes no name and sends
no ray.

*What a pixel takes.* The two brightest names of each of its four cells stay out of the light the cell
shows. The pixel works those eight out at its own place and way, each by the part its cell keeps, and
the other two names and the drawn one come with the bounced light. So the light close to a lamp is
the pixel's own and has no step where two cells name different lamps. A light that comes with the
cell is off by 0.75 times the square of the cell's width over the lamp's distance, under 5% from four
widths on. The group's table takes one uint more a slot, 128 beside the 1,984 it has. The pixel gives
back the two of the eight that give it the most, by index and unhidden part, so a host reflects them
without a ray and with no more memory.

*What is lost.* A shadow's edge is as wide as a cell, 0.0625 near the eye and a few pixels further
off, and a shadow thinner than that is gone, such as a chair's leg on the floor. The shadow of a thing
that moves comes the four frames of a turn late and then waits for its rays. If that shows, a pixel
whose way to one of its named lamps crosses the box of a moving thing can ask that lamp itself while
the thing moves, which belongs to item 123. After a jump a cell shows its wide cell's light until its
first five rays are back.

*Glowing faces met by chance* are too noisy. A lamp 0.2 units wide at 3 units takes about 0.0014 of
what a cell sees, so its 64 links meet it once in eleven cells, and the light of one cell is then off
by three times its mean. A face that stands for a lamp gives nothing where a link meets it, or it
would count twice.

*Your bars.* The two brightest carry 0.76 to 0.80 of the light and are exact but for the part hidden,
and the rest is right in the mean, so 5% over 20 draws should hold in the room and in the street of 49
lamps. A lamp's rays start where a cell's links start or where a short ray from there sees, so none
starts behind a wall 0.05 thick. No ray goes out at rest. I add one bar, how far one point's light
spreads over the draws, since a drawn lamp may leave a pattern of cells that a mean over 20 does not
show. Its bound comes with its reading.

*In what order.* First a reading outside the library in the street of 49 lamps, of two, three and four
names with a drawn one, by the light and by its spread. Then the 256 lamps, their changes and the
ends as one commit, and the view's cells with the pixel as a second. A host changes its lamps' table,
the turn's bits and the pixel's call.

**Item 125, what the light waits for.** By the engine's reading of the light's lists once a frame at
`eb1c30e`. Nothing is mended here.

*At rest* a wake begins with one cell that is asked for. A cell that no pixel reads for 128 frames is
let go, and the ask that makes it anew wakes the passes for the frames its links take and 16 more. A
still picture moves its pixels through eight places in turn, so a cell let go is one whose read is
missing. That read is item 122's. On a GPU the pixels of a group race for the slots of their table,
and where a group has more keys than slots a rare outcome lets in a key that is left out otherwise.
Its pixel asks, the cell is made, and nobody reads it again. By a reading not committed, of the
closed room of 48 by 32 points with one frame of 150 in another order of the threads, over frames
301 to 1,000:

| Kernel | Frames that ask | Frames that read links | Cells |
|---|---|---|---|
| Before item 122, no bars | 3 | 68 | 1,402 to 1,914 |
| Before item 122, bars 0.05 high | 3 | 112 | 1,313 to 1,678 |
| With item 122, no bars | 0 | 0 | 1,711 |
| With item 122, bars 0.05 high | 0 | 0 | 1,477 |

Whether the street's wakes are these is for the engine's next reading to say, and no longer wait is
proposed before it.

*After a turn of the sun* by 0.9 degrees 82,381 rays wait, four for each of 20,595 ends. The turn's
four frames only name them. They go out at 4,096 a frame, which is 21 frames, and the links are read
in 16 more after the last. Two mends to weigh, the first to be read before the second:

1. An end asks from one of its four places first, and from the other three where the answer is not
   what it keeps. An end wholly lit or wholly dark then sends one ray in the place of four. With a
   tenth of the ends in part lit 82,381 rays become 27,000, which is 7 frames.
2. While the sun alone turns by a small step, a fourth of the ends is read in a frame as at rest and
   not all of them, and half the rays go out. The reading takes 0.23 ms and the rays 0.42, and the
   bar is 0.3 for both.

*After a jump* the frames go to the 64 links of 40,000 to 65,000 cells at 4,096 a frame, 628 to
1,017 frames by that count, and 700 were read. Nothing waits or repeats there, and the light only
grows finer meanwhile. Fewer frames would take more rays in each or fewer links in a cell whose
neighbors agree with it.

**Item 124, the gaps closed and the reading.** By a reading outside the library, not committed, over
700 points of the road and the house fronts and 24 draws, with cells 0.125 wide. One street has 49
lamps. The other has 49 more behind walls and a floor 0.05 thick, many nearer to the cells than any
they see. A point's light is mixed from four cells, and each figure is the middle point's and the one
at nine tenths. In that street the brightest lamp gives 0.40 of a point's light, two 0.59 and four
0.75, less than in the engine's, so more is left to the rest.

| Names | Hidden ones given up | The rest | Spread, 49 lamps | Spread, 98 lamps | Rays a cell |
|---|---|---|---|---|---|
| 4 | no | one drawn | 0.7%, 9.1% | 18.4%, 33.1% | 23 |
| 4 | yes | one drawn | 0.7%, 8.1% | 14.0%, 26.7% | 31 |
| 2 | yes | 4 rays | 0.4%, 5.1% | 4.1%, 9.2% | 17 |
| 3 | yes | 4 rays | 0.2%, 4.4% | 3.3%, 7.3% | 24 |
| 4 | yes | 4 rays | 0.2%, 3.7% | 2.7%, 6.3% | 31 |
| 4 | yes | 8 rays | 0.1%, 2.5% | 1.4%, 3.6% | 35 |

With 49 lamps the rows of 4 and 8 rays were read without giving up, which moves 0.1 names a cell
there. One drawn lamp fails the bar of 3% and 8% whatever its number, since behind a wall half of
those it is drawn from are hidden. Four rays hold it with four names. The light over all points is
0.999 to 1.001 of the truth in every row, and with four names and four rays a point's mean over the
draws is off by 0.3% and 2.0%.

*The rest.* Four rays go to four lamps of those left, taken at even steps over what these may give
together, from a start that differs between neighbors by a fixed step. A cell keeps the names of
those that arrived. Their light over their chance is the rest's, read as the lamps stand, so a lamp of
the rest that goes off is gone in that frame too.

*Hidden names.* A name whose four places all come back hidden is given up for the next in the order,
eight times at most. The street of 98 gives up 2.0 names a cell and four at nine tenths, and a depth
of 32 moves nothing against 8. A new cell sends 31 rays in the mean, 39 at nine tenths and 55 at
worst beside its 64 links. It keeps the last lamp it came to by its index. What weighs more than that
one and is not named was given up, so no list is kept of them. Where a turn says that something opens
and its box lies on the way to one of those, the cell chooses anew.

*What a cell keeps.* Four names of 8 bits with 4 for the part that is not hidden, since four rays tell
five parts apart and one code says that a name waits. The last lamp in 8, the four of the rest in 32
and what the rest may give together in 8. That is 96 bits, the three uints of the form above. An end
keeps the same three, with two names, and one thread asks for it from the places it keeps.

*On a walk* of the room at 1,280 by 720 a frame makes 291 asks in the mean and 1,762 at most, two for
each new fine cell, so some 150 new cells and 880 at most. A new cell first sends one ray to each name
and the four of the rest, 1,170 rays of a frame's 4,096, so it has its lamps in the frame it is made
and in the second at the most. All 31 rays of each take 1.1 frames and 7 at the most. This is
worked out from the asks and is to be counted in the library.

*The pixel.* A lamp that one of the four cells holds among its first two is worked out once, by the
sum of those cells' parts and weights. A cell that does not hold it there shows it in its own light
or in its rest, so it adds nothing for it and does not count as hidden, and no step comes where names
change, since what a cell brings goes to nothing with its weight either way. For the reflection a
lamp's part is the mean over the cells that name it as one of four. Where these have less than half of
the pixel's weight it fades with their weight, so a highlight has no step either. The group's table
takes two uints more a slot for it, 256 beside its 1,984.

**Item 120, a front where the faces behind it cancel.** The seam's cell in the slabs at half a cell
holds their front and the two side faces that touch there. Two faces that look at each other and a
third made it a full cell, and a full cell stops a slanted ray by a chance, the share of its three
ways over the length the ray runs in it. So 127 of 1,000,000 rays passed at half a cell, each through
one or two such cells at the front and one or two at the back. It is your first guess but for the
extent, two faces in one cell and their being taken as a full one.

The sheets have no fault, and my 55 was the reading's fault. It aimed at the plane z = 0 while the
wall begins half a cell behind it, so a slanted ray came to the wall's outer rim, where cells are
covered by half and let such a ray through by that half, as a rim should. The committed row aims at
the wall's own plane and counts the rays that meet a triangle.

*The mend.* The figures below are readings not committed but for the rows of the seams. The fill
sums the ways of a full cell's faces by their areas and how far out they lie. Two sides that lie on
one another cancel there and leave the front, and the cell is written as that one plane with its
whole part. It is so only where the front covers its whole cut through the cell, where no face
stands before it, and where no face is cut out of a picture or met from both sides.

| Reading | Before | After |
|---|---|---|
| Slabs at half a cell, of 1,000,000 rays | 127 | 0 |
| Slabs at a quarter, sheets and corners at both, of 1,000,000 rays | 0 | 0 |
| The closed rooms at the two widest cells, rays out | 17 and 175 | 17 and 175 |
| The garden's fill, ms | 394 | 383 |
| The garden's fill at half the cell, ms | 888 | 925 |
| The buffer of full cells, uints a cell | 279 | 284 |

The store's records do not grow, since a full cell has two places and the plane is written in both.
The buffer of full cells grows by 655,360 bytes at the default shape, 0.15% of all buffers, and the
garden's 2,820 full cells take 56 KB of it. A host's buffer follows `VoxelStoreShape.FullUints`.

*What stays a full cell*, a row each in
`A_Full_Cell_Is_Written_As_A_Front_Only_Where_One_Whole_Front_Is_Left`:

- A corner where two fronts meet, since the sum of two fronts covers neither.
- A thin post whose sides cancel in pairs, which is not written as nothing, since nothing is left.
- A wall thinner than a cell, whose front and back cancel, which stays as it was.

**`MovingRays` at 4,096**, by your word, in the settings, README.md and CHEATSHEET.md. The row of a
cube that turns reads 1.057 on it and 0.980 beside it of a light begun after, by 3,328 rays a frame.
Its bound on the rays stays at 4,096, which is the cap itself in place of twice the cap
(`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~VoxelLightOnCopiesTests`).
