# Review

Reviewed up to `8cf27b7`, pushed on 2026-12-31, its run green on every job. Since `4924196` the
bounces take the light of up to 256 lamps in the place of four (item 124's first commit), and
`voxelCopyAbout` says whether a copy stands about a place. `Next` takes a `VoxelLamp` in the place
of a lamp's place, `WriteLamps` fills the lamps' table in every frame, `links` is atomic in
`shadeVoxelEnds` and `light` takes 5.5 MB for 4.7. An engine that comes from `eb1c30e` moves to
`4924196` first, with its notes in the head before this one, and takes this commit together with
item 124's second, by which a pixel reads its lamps from the cells. The split is as it was. The
heads before this one stand in REVIEW-ARCHIVE.md under Earlier wordings.

## Now

The cascades come before everything else in both engines (the direction of 2026-11-25). On
2026-12-25 item 75 pauses and the split is made fast, by Decisions 13 and 14. Item 90 is done at
`e9d2b40b`, item 93 at `fb4ca3f7`, item 96 at `57d007bb`, item 102 at `58510b4c`, item 105 at
`810c0893`, item 100 at `52db539d`, item 101 at `4198a0de`, item 104 at `b163c3c9`, item 107 at
`8480a191`, item 113 at `2f688eda`, item 109 at `14b6ba94`, item 110 at `23124259`, item 91 at
`dee6989a`, item 111 at `73193bef`, item 117 at `d41c695`, item 119 at `a21adcd`, item 118 at
`eb1c30e`, item 122 at `1326965` and item 120 at `4924196`. Items 106 and 108 are closed and not
taken. By Decision 15 of 2026-12-28 the order from here is item 124, the light of many lamps, item
123, what a thing that moves wakes, item 127, the light too bright after a jump, item 126, the rays
of a sun's turn, and item 121, the seams of walls thinner than a cell. Items 99, 103, 98, 92, 95,
97, 68, 112, 114 and 115 wait. The corridor's whole walk is run at each commit that touches the
split store or the field, its largest step under 0.012. A host does not rest by default before item
92 is done. An engine goes from `e9d2b40b` to `810c0893` or later and to none between them, nor to
`690e4655`. The orders before it stand in REVIEW-ARCHIVE.md under Orders of the work and Earlier
wordings.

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

123. **The light about what moves wakes every pass.** Written on 2026-12-30 from item 118, its first
    half done on 2026-12-31. A cube that turns at an engine's corner costs the same at 2,048 and at
    4,096 rays, and the light on its own faces is within 5% after 41 frames in the place of 61 to
    65, so 4,096 is the default. Read with one small thing.

    What is left is the time. The light with its fill takes 0.56 ms at rest there, 1.77 with one
    cube that turns, 2.18 with ten, 2.23 with forty and 1.87 with a box as large as a car that
    drives by, so most of it is that the passes are awake and little of it what moved. With one cube
    the cast takes 0.21, the claims 0.19, the renewal 0.15 and the two mixes 0.21. Only the renewal
    grows, to 0.51 at ten. First a reply that says which cells and ends each pass goes over in such
    a frame and how many of them a mover touches. Then the passes go over those alone.

    It holds when one small thing that turns costs no more than about 0.3 ms over rest and ten about
    0.6, when the light beside a thing that stopped is within 5% after 15 frames, or as near as the
    time allows, and when item 118's rows stand.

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
    when a lamp that goes off is gone in the frames a lamp takes today.

    The form is taken on 2026-12-30 as the two replies below have it. A cell of the view names four
    lamps, an end two, a name whose places all come back hidden is given up eight times at most, and
    four rays at even steps stand for the lamps left. In a street of 49 lamps with 49 more behind
    its walls a point's light then spreads by 2.7% over the draws, 6.3% at nine tenths, where one
    drawn lamp gave 14.0 and 26.7. It comes as two commits, first the 256 lamps with their changes
    and the ends, then the view's cells and the pixel. The first is done at `8cf27b7`, its reply
    below. A street of 49 lamps reads 0.975 of its trace over 20 draws, the same with 49 more behind
    the walls 0.982, and the light of four lamps as much on the same draws.

    With them are read the lamps' rays on a walk and what they do to the frames until a new cell has
    its 64 links, the spread behind a thin wall and at a door's edge, where the four cells of a
    pixel see different lamps, and the picture's pass in instructions beside today's. No pass is
    added where one of today's can carry the lamps' rays, and the walk through the copies stands in
    as few kernels as can be, since a device that draws on its CPU holds each of them in memory.

126. **A sun's turn sends four rays where one may do.** Written on 2026-12-31 from item 125's reply.
    A sun turned by 0.9 degrees has 20,595 ends ask again from each of their four places, 82,381
    rays that take 21 frames at 4,096 a frame, with the links read in 16 more, and the light takes
    1.4 ms for 0.44 meanwhile. An end asks from one of its places first and from the other three
    where the answer is not what it keeps. With a tenth of the ends in part lit that is 27,000 rays
    and 7 frames. A shadow's edge that passes between two places of an end is then seen late, so it
    is read how late.

    It comes after item 123. It holds when the light after a turn is within 5% of a light begun
    after in half the frames it takes today, when a sun led on by such steps leaves no edge behind,
    and when nothing is asked at rest.

127. **A part of the picture is twice as bright some frames after a jump.** Written on 2026-12-31
    from item 124's first reply. After the eye jumps, the road between two fronts reads 1.05 of its
    trace in the 6th frame, 1.11 in the 10th, 1.87 in the 15th, 1.32 in the 20th, 1.20 in the 30th
    and 1.04 in the 45th. The light of four lamps does the same, so it is older than the 256. A cut
    of the camera shows it as a flash.

    It comes after item 123. First its cause by a reading, among them whether the cells there read
    few links whose ends are lit before the rest, and whether a cell passes on light its own links
    have not yet met. It holds when no part of the street, of the two rooms and of the room past the
    doorway reads over 1.25 of its trace in any frame after a jump, over 20 draws, and when the
    light is no later than it is today.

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
its renewal, the doorway's row read over 40 draws, item 118's form and its two parts, item 122's
lookup with the build's two jobs, item 125's answer and item 120's front stand in REVIEW-ARCHIVE.md
under Replies archived.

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

**Item 124, first commit, the ends' lamps.** The figures are readings not committed but for the rows
named. 256 lamps stand in a table of 8 KB, an end names two and its first four places draw one each
from the rest, as in the form above. No pass is added and no pass more holds the copies' walk.

*The choice loses nothing.* A pair with the same draws sends the same links in the old light and in
the new one, so it parts the lamps' error from the links'.

| Reading of the street with 49 lamps | Light |
|---|---|
| New over the trace, a pair over 4 draws | 0.985 by 0.022 |
| Old over the trace, the lamps in groups of four, the same draws | 0.976 by 0.014 |
| New over old | 1.009 by 0.010 |
| New over the trace, 20 draws | 0.975 by 0.007 |
| The same with 49 more behind the walls | 0.982 by 0.007 |

The 2% that is left comes with the links and is in the old light too. The hidden lamps alone give
0.07% of the street's light with seven houses a side, and the old light has as much of the same
four.

*The rows*, each over 20 runs of its own:

| Row | Mean | A run's spread |
|---|---|---|
| A street of 14 lamps and 14 behind walls, over the trace of the 14 | 1.025 | 0.066 |
| The same in the 15th frame | 1.095 | 0.074 |
| One lamp of 18 comes, over a light begun after | 1.004 | 0.056 |
| It goes, by 0 rays | 1.012 | 0.050 |
| It moves | 1.007 | 0.058 |
| A doorway opens to 15 lamps that were given up | 0.915 | 0.081 |

*The door that opens* has no fault, and there is no commit to find. At the row's spot the light
reads 0.883 of one begun after with one lamp, over 20 draws, and read 1.035 at item 119. I took this
for a loss and named the ends' points and the ends that reach under the wall as its cause, and both
were wrong. The scene lies at one spot of the cells' grid in all draws. Over 24 spots the light
reads 0.965 by 0.030 of one begun after, and 0.929 by 0.016 and 0.971 by 0.026 of the trace. In
these rows some 60 ends two units wide carry two thirds of the near room's second bounce, and where
they lie moves the room by 8% to 13%, which any change of the order of the asks does too. So the low
bound of the row with one lamp goes from 0.75 to 0.67, by its reading of 0.883 and a spread of
0.076, and a word beside the rows says what they cannot show.

*The part twice as bright in the 15th frame* is in the light of four lamps too. It is the road
between two fronts, 0.147 in the trace, over 6 draws of the street with 14 lamps:

| Frame | 6 | 10 | 15 | 20 | 30 | 45 |
|---|---|---|---|---|---|---|
| New | 1.05 | 1.11 | 1.87 | 1.32 | 1.20 | 1.04 |
| Old, in groups of four | 1.06 | 1.10 | 1.81 | 1.36 | 1.22 | 1.04 |

It comes as the light builds up after the eye jumps, and its cause is not read.

*A turn's first frame* goes over the lamps for each end, so it grows with them. It tests a lamp's
way against the boxes before it weighs the lamp, and only a lamp that a change touches is weighed.
In CPU milliseconds over 8,479 ends, which are good for the ratio alone:

| Lamps | One box | Eight boxes |
|---|---|---|
| 4, the old light | 6.2 | 21 |
| 4 | 4.3 | 17 |
| 49 | 25 | 143 |
| 98 | 57 | 296 |

A host with many lamps reads `Renew` with something that moves in each turn, and the sixteenth of
the chance and a list of the lamps near the boxes are the levers if it is too much.

*For a host.* `Next` takes `VoxelLamp?` in place of a place, and `WriteLamps` fills the table that
`IVoxelLamps` reads, in every frame, with `LampCount` as the frame's `lamps`. The turn says `Sun`,
`SunBack` and `Lamps` in place of two sets of bits. `links` is atomic in `shadeVoxelEnds` too, and
`light` grows from 4.7 to 5.5 MB. A lamp that is switched off when it comes gives its `Most`. A
lamp's own mesh much smaller than a cell is best left out of the fill, or has its `Size` given.
`voxelCopyAbout` is the function you asked for. In its row 6,006 of 30,000 places have a copy about
them, and none that lies on a copy is missed.

**Item 123, a cause of the wakes at rest.** Found while the second commit of item 124 was read, and
committed before it since it is in today's light as well. A key of the light's table has up to four
points, a cell for each plane or room that meets there. Whoever looks for a cell stopped at the first
empty point. A cell no pixel reads is let go after 128 frames, and where it stood at the first point,
the cells behind it were found no more. Their pixels asked, a new cell was made at the empty point,
its 64 links and all passes were sent for it, and the cell that had stood died 128 frames later.

Pixels, the mix of a cell's neighbors and the claim now look past an empty point. In the new row a
doorway's leaf is gone and its cells are let go. On the kernel of `8cf27b7` the pixels beside it ask 4
times in the 90 frames after the 60th, and with the mend not once. In the draft of the lamps the same
showed as a step in the light, in 2 of 20 draws, about 130 frames after a door opened, and with the
mend in none of 20.

What it costs, in instructions on the CPU at 160 by 90, is 1.5% of the pixels' pass, 100.96 to 102.46
million, and 6% of the fine mix in a frame that mixes, 20.0 to 21.3. The other passes stay as they
were. The light's own rows, 47 cases, pass with bounds as they stood.

That a rested engine view wakes by this alone is not shown. Its readings, 3 asks in 2,025 frames and
7 in 4,024, are of this kind and size, and the same reading with this commit says whether any are
left.

**Item 124, second commit, the pixels' lamps.** The figures are readings not committed but for the
rows named. With the frame's `pixelLamps` a cell of the view names four lamps and draws eight of the
others. In the frame it is made it asks each from its own place, and after its first 16 links the
four from three more places of its side. A pixel works out the first two of each cell at its own
place and takes the others from the cell. No pass is added, and no pass more holds the copies' walk.

| Bar | Reading |
|---|---|
| Light within 5% of the trace, 20 draws of the street with 49 lamps | 0.998 |
| The same with 49 more behind its walls | 0.998 |
| The two rooms, over the trace through the store | 0.996 |
| Spread over the draws in the street, 3% at the middle and 8% at nine tenths | 1.1% and 2.2% |
| The same with the 49 hidden | 1.8% and 3.8%, with four draws 3.6% and 7.3% |
| None passes a wall 0.05 thick | 0 in the house, 0.006% of the picture beside the thin walls |
| No ray to a lamp at rest | 0 rays, and the picture stays to the bit |
| A lamp that goes off | gone in the same frame, by 0 rays |

*The two rooms* read 0.938 of the trace through the triangles at my grid of points. By pixels the
side of the eye reads 0.961 of the triangles and 0.991 of the trace through the store, which itself
reads 0.970 of the triangles. So the voxels are the cause, the bar is the trace through the store,
and the patches at 0.2 to 0.7 are in it. In the rooms 0.8% of the light lies where the store's ray
gives none. Those I looked at stand on the door's jamb, one pixel wide, where the face the depth
gives leans.

*The spread behind a thin wall and at a door.* On the floor within 0.6 behind a wall 0.05 thick it is
0.0% at the middle and at most 1.6% at nine tenths, and about the doorway 0.0% and 1.3%. In the room
with 18 lamps, 15 of them past the doorway, nine tenths read 12.3% over all lit pixels and 2.3% over
those with a fifth of the mean light or more. The row holds the second.

*On a walk* of the street with 49 lamps, 320 by 180, turning by 0.8 degrees a frame:

| Reading | With the lamps | Without |
|---|---|---|
| Rays of the cast in a frame, at most | 19,872 | 20,644 |
| Rays to links and to lights, the mean | 7,438 and 6,228 | 14,017 and 1,205 |
| Frames until a cell has asked its lamps, middle and nine tenths | 0 and 1 | |
| From all four places | 8 and 12 | |
| Until it has 16 links | 0 and 7 | 0 and 5 |
| Until it has 64 | 53 and 74 | 28 and 49 |

So the rays stay under what a frame sends today, and the price is that a new cell's bounced light is
whole 25 frames later. A lamp that a cell gives up on the way is a ray that no count held, so a cell
that asks counts 12 more. At 0 more the 64 links come after 47 frames and a small walk sends 20,746
rays, past the 16,384 a frame may. At 12 it sends 16,512, and its row holds it under 17,408.

*In instructions*, on the CPU at 160 by 90 with 49 lamps, in millions:

| Pass | Before | `pixelLamps` unset | Set |
|---|---|---|---|
| The pixels | 101 | 107 | 222 |
| `Want` at rest | 6.8 | 8.1 | 8.3 |
| `Renew`, one mover, in each of the last two frames of a turn | 1,009 | | 1,413 |
| The same with two movers | 1,904 | | 2,646 |

So the pixels' pass is 2.2 times what it was, with up to eight lamps worked out a pixel, two of each
cell it reads. `Renew` grows by two fifths in the half of a turn that goes over the view's cells, and
your 0.2 ms at the corner with all its lamps is the reading that says whether a list of the lamps
near the boxes comes first.

*A wall let light by.* A cell on a wall right beside a corner could take its place on the far side of
it, since the test only looked whether the place lay in the wall and not whether it had left its own
column. In a house without a lamp before a lit street, the picture had 0.0006 in the mean and 1.4 in
its brightest pixel, and has 0 and 0. The mend is in this commit and changes the bounced light of
such cells too.

*The rows*, each over 20 runs of its own, over the trace through the store or a light begun after:

| Row | Mean | A run's spread |
|---|---|---|
| The street of 14 lamps and 14 behind walls | 0.997 | 0.0001 |
| The two rooms | 0.998 | 0.0002 |
| Thin walls on a floor | 0.999 | 0.0001 |
| The room with 18 lamps | 0.988 | 0.0008 |
| A doorway opens to one lamp, in the 8th frame and at rest | 0.999 | 0 |
| A doorway opens to 18, the same | 0.997 | 0.0003 |
| A lamp moves, one of 18 moves, one of 18 comes | 1.000 | under 0.0001 |
| The lamps left after two go, in the same frame | 0.989 | 0.0003 |
| The second frame after a jump | 0.975 | 0.018 |
| A walk | 0.993 | 0.008 |
| On a copy, over the same faces in the store | 0.971 | 0.001 |
| On it once it has turned | 0.967 | 0.0001 |

*For a host.* `loadVoxelLooks` and `lightVoxelPixel` take the lamps after the levels, so the pixels'
pass binds their table too. `VoxelPixelLight` gives the lamps' own light as `lamps`, over pi as the
bounced one, and by index the two that give the most as `brightest` with the part of each that is
not hidden as `parts`. The group's notes are 1,856 uints, and `light` grows from 5.5 to 7.1 MB.
`pixelLamps` once set stays set, and a host that leaves it unset gets the light it had but for the
cells beside a corner. The figures of the light's rows are then those of `f47d55d` with that mend,
to the last digit, the street's aside, which I did not compare. A turn runs `Renew` in its last two
frames for a lamp alone too, whether or not the flag is set. Thin things and small moving ones cast
no shadow, as you accepted for the first form.

*A cell's names, the fault you held the commit for.* It is as you read it. A cell made on a number
wrote one uint past its four names, into the first name of the cell on the next number, which then
had lamp 0 there with the part of its own first lamp. The names are cleared by a count of their own
since. Two rows hold it, and both failed before the mend.

| Row | Before, 2 draws | After, 20 draws | A run's spread |
|---|---|---|---|
| A walk that gives numbers out again, over a light begun where it ends | 0.80 and 0.91 | 0.999 | 0.0002 |
| Its darkest square of 20 by 20 pixels | 0.66 and 0.76 | 0.994 | 0.002 |
| Its brightest | 1.01 and 1.07 | 1.002 | 0.001 |
| Pools of 256 cells and 256 ends that give out their last numbers | a pass writes behind `light` in the first frame | none in 16 frames | |

The walk has 3,072 cells, and in each draw 1,602 to 1,633 numbers stand for another cell after it
than before. It is looked at once no cell has asked and no ray has gone for six frames, 16 frames
after the eye stands. The light is not at rest by then, since it is still read without a ray. The
harness has 64 uints behind each of the five buffers and looks at them after every frame, so every
row of the light that runs on it holds this too.

*The walk's figures further up* are not read again. That walk is 60 frames long in a pool of 98,304
cells and the row's 16 frames, and a cell stands 128 frames unread in a pool that is not full. So
few numbers can have come back in either, and I did not count them.

*A pool nearly full is read for longer.* I met this on the way and have not looked for its cause. A
still picture of 2,349 cells in a pool of 2,560 was read until frame 160 in one draw of 19, the last
120 of them without a ray or an ask, and the other draws rested sooner. In a pool of 3,072 that draw
rests at frame 53.

*What ran.* The whole suite once, before the mend of the names, with one row of 574 failing. It held
the turn of a lamp to the ends alone, and holds the sun and a lamp each to what they go over since.
After the mend the light's rows and the source checks ran and passed, and the suite did not.
