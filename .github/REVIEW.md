# Review

Reviewed up to `6475428`, pushed on 2027-01-02, its run green on every job. Since `40364fb` each ray
of an ask has a thread of its own, one box about all boxes of a turn tells the cells far from it at
once, and a frame sends 32,768 rays at most and 8,192 beside none that moves. A host binds two
passes more, `chooseVoxelLamps` before the cast and `takeVoxelAsks` after it, and gives
`IVoxelLightBoxes.about` from `VoxelLightTurn.About`, without which it does not compile. `lists`
grows by 0.4 MB, and `ListRays` counts the rays a frame gives out. The heads before this one stand
in REVIEW-ARCHIVE.md under Earlier wordings.

## Now

The cascades come before everything else in both engines (the direction of 2026-11-25). On
2026-12-25 item 75 pauses and the split is made fast, by Decisions 13 and 14. Item 90 is done at
`e9d2b40b`, item 93 at `fb4ca3f7`, item 96 at `57d007bb`, item 102 at `58510b4c`, item 105 at
`810c0893`, item 100 at `52db539d`, item 101 at `4198a0de`, item 104 at `b163c3c9`, item 107 at
`8480a191`, item 113 at `2f688eda`, item 109 at `14b6ba94`, item 110 at `23124259`, item 91 at
`dee6989a`, item 111 at `73193bef`, item 117 at `d41c695`, item 119 at `a21adcd`, item 118 at
`eb1c30e`, item 122 at `1326965`, item 120 at `4924196`, item 124 at `fe4509c`, item 127 at
`5abba74` and item 131 at `6475428`. Items 106 and 108 are closed and not taken. By Decision 15 of
2026-12-28 the order from here is item 136, a wide cell's number given to another, item 138, a cell
whose place slid into a wall, item 139, the time of a turn's first part, item 137, a wall on the
border of two rows of cells, item 133, the dark frame of a mesh that begins to move, item 130, the
cells whose place is shut in, item 134, a lamp's cone and range and the gain of the bounces, item
135, the light of the air, item 129, the colored blotches of many lamps, item 128, the steps in a
still dark room, item 132, the light along the mirrored way, item 123's other steps, what a thing
that moves wakes, item 126, the rays of a sun's turn, and item 121, the seams of walls thinner than
a cell. Items 99, 103, 98, 92, 95, 97, 68, 112, 114 and 115 wait. The corridor's whole walk is run
at each commit that touches the split store or the field, its largest step under 0.012. A host does
not rest by default before item 92 is done. An engine goes from `e9d2b40b` to `810c0893` or later
and to none between them, nor to `690e4655`. The orders before it stand in REVIEW-ARCHIVE.md under
Orders of the work and Earlier wordings.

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

    The next cut was to be the hit's facing reads in half floats, which waits since 2026-12-25. By
    the direction of 2027-01-01 the split is brought to the lowest cost it can have once the light
    of the voxels is finished and an engine's default, and it stays beside it as a way of lighting
    an engine can choose. Nothing of it starts before. It starts with a fresh table of an engine's
    passes at 1920 by 1080 and 3840 by 2160, at rest and as the eye walks, since the older ones
    stand from before the half-size gather and the limited rays. Then come a store that rests where
    nothing changes (item 92), the lamps taken from cells as the voxels take them in place of a sum
    at each pixel, the half floats, and a cut in how many probes and rays a frame asks for, each
    read alone. The bar of the look is the split of today, no view further from the trace. The work
    ends where three cuts in a row each win less than a twentieth of the frame's light passes, and
    the last table is written here.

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
    grows, to 0.51 at ten.

    What each pass goes over was counted on 2026-12-31, with one cube before 3 lamps and before 49,
    and with ten. A frame reads some 5,000 ends for 49 to 289 that change, gathers about 2,000 cells
    for 38 to 725, and mixes 1,600 to 2,900 for 45 to 791. With one cube nine in ten of what changed
    lies on it or sent a ray, with ten cubes two thirds lie elsewhere, most within 4 units of one.
    The count shows a fault of its own. The ends' asks of their lamps stand before all links where
    copies alone go on, and with 49 lamps they take the whole room for what is sent again. No
    waiting link goes out then, 68,000 to 74,000 wait with one cube and 270,000 with ten, and the
    bounced light beside a mover stays old until it stands.

    The first two steps are done. At `4ddad4b` one walk over the lamps finds all the draws of an
    ask, which gains nothing on an engine's device. At `3b045ec` two sweeps share the room with the
    waiting links, one over the copies' cells and one over all other asks, so none keeps another
    back. With 49 lamps the light on the cube is 0.0% off 16 frames after it stopped for 13.9%
    before, and an ask waits 169 frames at most and 63 in the mean.

    The third step is done at `8b99877`. An ask sends a part of at most twelve rays to its names, or
    eight to its draws, in a frame, and up to three parts where no copy goes on. With 130 lamps and
    one cube the cast takes 1.33 ms at 4,096 rays for 2.62, its longest frame 1.85 for 4.70, and an
    ask waits 109 frames at most for 159. The 1 ms it missed is item 131's.

    Then the others, a commit each. After item 128, an end whose light is 0 waits its turn once it
    was read. Then one in 16 of the cells neither on a mover nor near one is read in a frame in
    place of one in 4, if an engine's times of the passes at 512, 1,024 and 4,096 rays say that they
    cost by what they go over, and if a wall 6 units from a cube still rests within a 50th 15 frames
    after the cube does. A turn's work spread over its four frames comes last, if that is not
    enough. A pool nearly full whose light was read for 120 frames without a ray, met beside item
    124, has its cause found here too.

    It holds when one small thing that turns costs no more than about 0.3 ms over rest and ten about
    0.6, when the light beside a thing that stopped is within 5% after 15 frames, or as near as the
    time allows, and when item 118's rows stand.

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

128. **A still dark room steps while its light comes to rest.** Written on 2026-12-31 from an
    engine's recording. An eye walks from a street into a closed dark room and stands. 1,282,887
    links wait then, 4,096 of them go a frame, and the fine cells' 609,024 stand last in the order.
    When their turn comes, 240 to 260 frames after the eye stands, blocks of the picture step by
    more than 2 of 255 for some 200 frames, 309 of 8,040 a frame at first. The light rests 425 to
    450 frames after the walk, and then none steps. The ends that are let go have no part in it,
    since the same is seen with all of them kept. Of the larger changes 40 of 100 come with the move
    of a cell's own mean and 30 with that mean nearly still, so from its eight neighbors.

    To try in this order, each read alone. First a bound on how far the light a cell shows moves in
    a frame toward its mix, for a change of links alone, a changed light or box going through at
    once as today, which Decision 15 allows for bounced light. Then fine cells and ends that send by
    turns. A neighbor's weight that runs to nothing toward the bound of the test on noise changes
    the light at rest as well, so it is read only if the steps stay, by itself and with the light at
    rest no farther from its trace than today. A row reads a faintly lit closed room, each pixel's
    change from frame to frame over its light until rest. With it is said whether every fine cell of
    such a room needs its 64 links, since seven seconds of full rays after a walk are a price on a
    weak machine.

    It holds when no more blocks step on that walk than with the split, which has 0.0 to 0.2 a
    frame, when the light at rest is what it is today to the bit, and when the frames until rest and
    the cells mixed in a frame are no more than today, or named.

    With `5abba74` 4,170 blocks step until the room past the doorway rests, for 5,489, the largest
    step 28.4 for 38.6. What is left comes from the 75th frame on, when the fine cells pass their
    16th link and take over from the wide ones, 53 blocks a frame at first and 3 at the 280th.

    An engine reads a light that waits by day too. After a turn of the eye it stands at 0.94 of its
    rest from the 12th to the 48th frame, in a window and in a picture drawn beside it alike. What
    those cells wait for is named first, and it holds when they have 0.97 by the 24th frame.

129. **Many small colored lamps leave colored blotches.** Written on 2026-12-31 from an engine's
    pictures of a street by night with 130 lamps, many of them small and colored. The far fronts
    stand near the trace, but on a pale door, its curtain and the cobbles lie blotches of violet,
    green and orange, 20 to 60 pixels wide. The spread read with item 124, 1.8% and 3.8% at nine
    tenths, is of the brightness. The eight lamps drawn for the rest differ from cell to cell, so
    with lamps of many colors the color jumps where the brightness hardly does.

    After a walk they are far stronger, on whole walls, and a hand to a window wide. They hardly
    fade in 53 frames and are mostly gone at rest, after 160. A new cell shows its lamps from its
    own place and four draws alone, and that is what is seen then. So the walk counts for more than
    the rest.

    First that is read, the street's lamps in colors as strong as those of party lights and the
    spread of each color over 20 draws beside the brightness's, at rest and in the 1st, 10th and
    53rd frame after a walk. Then the ways in a reply, before any kernel. The cell may keep one
    color of the rest from its walk over all lamps, and the rays of the draws say only how much of
    it comes through. A cell at rest may draw again a few times and keep the sum as light. A pixel
    may mix the rest over more cells than its four.

    It holds when no color spreads more than the brightness does at `fe4509c`, at rest, and from the
    10th frame after a walk no more than half as much again, when the light with hidden lamps of
    another color than the seen ones stays within 5% of the trace in each color, when nothing passes
    a wall 0.05 thick, and when the pixels' pass takes no more than today.

130. **A cell whose place is shut in shows a dark dash.** Written on 2026-12-31 from an engine's
    reading of far fronts by day, in cells of 0.5 on moldings with facets a few centimeters tall.
    Ledges carry rows of dark dashes, at rest as in motion, and one cell leaves a smudge half a unit
    wide. A cell sends all its links from the place of the pixel that asked for it first. Where that
    place lies in a groove which the store's voxels close, most of its rays are met at once.

    Over 16,500 cells in view, by the share of a cell's links met within 0.25, its light over the
    trace at its own place is 0.81 under a tenth, 0.69 to 0.2, 0.67 to 0.35, 0.58 to 0.5, 0.48 to
    0.8 and 0.13 over that. Of 1,652 steps of more than 1.5 between two cells on one facet of a wall
    1,046 go with a step of that share and 602 with a step of the trace. Two starts agree, so it is
    no noise of the draws. 62 to 64 cells are shut in while their pixels are open, and some 970 are
    shut in with them. The trace holds the first face's reflection, so the levels read low in the
    grooves by themselves, and the steps do not lean on that. The normal of the pixel plays no part.

    First a row of its own, a wall with grooves and ledges a tenth to a half of a cell deep, in
    cells of 0.5, each cell's light over the mean of the trace over the pixels that read it, and
    where the rays that are met near end, in the cell the place lies in, in the one beside it or on
    a true face. Then the ways, each read alone, the choice in a reply before the kernel. With it
    stands the side wall between two houses of the row's street, 12 places that rest at 1.45 of
    their trace, since the one place of each cell traces to 0.050 where its pixels trace to 0.033.

    The links may leave from several of the cell's places, as its asks of the lamps do, which evens
    the steps and may leave the level low. A cell that finds itself shut in after its first links
    may take the place of another of its pixels, once. And a face met nearer than the width of a
    cell, in the voxel the ray starts in or the next, may count as uncertain, since the store can
    not say on which side of it the place lies. That last one must let no light through a wall 0.05
    thick.

    It holds when the light of cells whose share is over 0.2 is within a fifth of that of the open
    ones, each over its trace, when the steps over 1.5 the trace does not have are a third of
    today's, when no row on thin walls, doorways and closed rooms moves by more than its spread, and
    when the cast at rest and with a mover takes no longer.

    On 2027-01-02 an engine reads a second scene for it, a robot of some 1.5 units at the street
    corner by night. As a still mesh in the store its own faces hold 0.60 of the trace and the
    ground about it 0.78 to 0.93, as 16 copies 0.64, and lit without its voxels 1.08. Its open faces
    carry dark patches a few cells wide with hard steps between them, in other places at another
    start. Whether their cells are shut in by the mesh's own filled cells is read first. A closed
    shell of thin walls, a sphere or a capsule some 20 cells wide under lamps, stands for it here,
    its lit faces 0.95 to 1.05 of a trace with no block of 8 by 8 pixels under 0.8. In the engine's
    scene the robot's faces hold 0.9 to 1.1.

132. **The light along the mirrored way.** Written on 2027-01-01 from an engine's reading. What a
    rough surface reflects of the scene is stood in for by the light gathered at the pixel, a mean
    over every way with the sky in it. By night the whole of it brings a street corner from 0.73 to
    0.90 of the trace outside the brightest places. By day it is mostly the sky's, which a mirrored
    way that meets the scene does not see, and the picture moves off the trace, so surfaces that are
    no metal take half of it and hold 0.82 by night.

    `gatherVoxelViews` weighs a cell's links by how near they lie to the eye's mirrored way, for the
    sky's share along it. With the same weights the light of the links that end on the scene is the
    light a rough surface reflects, without a ray. The cell keeps it beside the sky's share, it is
    mixed with the cells about it as the mean is, and the pixel hands it to the host. How wide the
    lobe is for a roughness is read first, and whether 64 links lie close enough together for it.

    It holds when an engine that takes it whole is nearer the trace by day and by night than with
    the stand-in, when no cell flickers as the eye walks, and when it costs less than 0.1 ms at
    rest. It comes after items 130, 129 and 128.

133. **A mesh that begins to move is dark for one frame.** Written on 2027-01-02 from an engine's
    recordings by night. In the first frame a copy stands, each pixel on it finds no cell, and the
    mesh is drawn at an eighth of its light. The fault is there at `a5686d35` already. A mesh that
    stood for 1,024 frames is part of the store again and its copy goes. When it moves it gets a new
    one, whose cells come the frame after its pixels ask for them.

    After 300 and 900 frames of rest no frame is dark. After 1,100 and 1,400 the first frame of the
    motion is, after 2,000 the second, and at the first motion of a run the 24th, since the copy
    stands late there and the cube has turned by 46 degrees. The engine tried the light of the still
    cells at the pixel's place where no cell of any width is found on the copy. That lights the mesh
    after each rest but for patches along one edge, and the first motion of a run stays dark.

    It holds when from the last frame at rest through the first 30 of the motion no block of 8 by 8
    pixels on the mesh falls under 0.8 of the frame before it, after rests of 300, 1,100 and 2,000
    frames, at the first motion of a run and where a copy goes back into the store. At rest it costs
    nothing, and at most 0.05 ms in the frame the copy comes.

134. **A lamp with a cone and a range, and a gain on the bounces.** Written on 2027-01-02 from an
    engine that cannot take the voxels by default without them. `VoxelLamp` shines alike to all
    sides and without an end, so a spot light is left out of the cells, and a point light lights the
    store past the range its own light ends at.

    `VoxelLamp` takes a way, the cosines of an inner and an outer angle and a range, by default a
    cone that holds all ways and a range of 0 for none. Its light at a place is taken times
    smoothstep between the two cosines and times the square of saturate(1 - (distance / range)^4),
    wherever it is read, as two functions a host can read too. The weight a cell chooses by takes
    the greatest of both over the cell's side, and so does what a copy sees from the eight parts of
    its box. A lamp has moved when its way turns or its cone or range changes by more than a step.
    `VoxelLightFrame` takes a `gain`, 1 for none, by which `lightOfEnd` takes the mean of its links
    before it adds the sun and the lamps, and a change of it wakes the light as the sun's does.

    In a closed room one spot light's bounced light holds 0.95 to 1.05 of a trace outside of the
    cone, a wall behind the lamp takes none straight, and after a turn of 30 degrees the room is
    within 2 in 100 of its rest as soon as after a point light moves. With a gain over 1 a white
    closed room settles. With none of them set every result is the same to the bit, and a device
    pays at most 0.05 ms beside a turning cube among 130 lamps.

135. **The light of the air.** Written on 2027-01-02 from an engine's ask. The voxels' light stands
    on faces alone, so a point in the air, as a fog asks for, has none to read. A cell of the air is
    one of the view's cells with a side of its own, 6 in the three bits of the side, no plane and
    its place in the middle of its cell. Its links part the whole sphere evenly with no cosine and
    end as the others do, so the bounced light of the sun and the lamps comes with them, and what
    moves wakes them too. It holds the mean light over the sphere. The sun's own light stays out,
    which a fog takes from its shadow map, and the lamps drawn apart are in by what the cell sees of
    them over four pi, none nearer than half the cell's width. A cell whose middle stands in a
    filled voxel has none.

    The width goes with the distance, one unit up to 16 units from the eye and an eighth of the
    distance beyond, since one unit everywhere would take over a million cells in 128 units. They
    take at most an eighth of the view's cells and come after the pixels' own, in the room and in
    the rays. 16 links are held against 64 and the figures choose.

    A read beside the pixels' one takes a place and a least width, mixes the eight cells about it,
    asks for those that are missing and says whether it found any. It sends no ray for each of the
    eight, which would be millions a frame. A cell keeps a bit for each of its 26 neighbors, whether
    its middle sees theirs, found once when it is made, and only a place in a cell that holds
    something filled sends a ray of its own.

    In a closed room whose walls send one even light the air holds 0.98 to 1.02 of it. In a room
    closed to the sky by day it holds under 2 in 100 of the air outside. In a room lit by a panel it
    holds 0.9 to 1.1 of 4,096 rays sent from the same points. At rest it sends no ray, the pixels'
    light comes to rest in at most a tenth more frames than without it, and a frame that asks for
    none of it is the same to the bit and in time. The engine reads the trace at its street by night
    and the time, at most 0.5 ms more than its fog takes.

136. **A wide cell's number given to another.** Written on 2027-01-02 from the reply to the verdict
    on item 131. A fine cell with few links leans on a wide one and keeps its number. Where the
    view's pool is short the wide cell is let go first, its place goes to another, and the fine cell
    mixes what stands there, the light of another place. In a street that the eye walks through 6 to
    26 of some 15,700 cells at 16,384 had such a number, and none at 32,768. A host that draws a
    second picture beside its window takes about twice the cells, so a short pool is a case that
    happens.

    The fine cell holds the wide cell's key against the one it looks for and mixes nothing where
    they differ, or finds the cell anew. It holds when in that street at 16,384 no fine cell mixes
    from a cell of another place, in a row, when the light with a pool that is long enough is the
    same to the bit, and when it takes no time that can be read. Said with it is how far the light
    of those cells was off.

137. **A wall on the border of two rows of cells is read from both.** Written on 2027-01-02 from an
    engine's reading. `columnOf` floors the place across the face, so where a face lies on the
    border of two rows the last bit of a point's place says which row it reads. Both rows are made,
    each holds the light of its own rays, and the two lie 5 to 10 in 100 apart. Two views of one
    room whose walls lay so agreed within 5 in 100 at 78 of 100 points, in patches as large as a
    cell, and within 1 in 1,000 at 98 of 100 with the walls 0.03 off the border. In a game built on
    a grid most walls lie so, and such a wall keeps twice the cells.

    The place goes a part of a cell along the face's way before it is floored, the same for a pixel,
    a link's end, a neighbor and a cell that is made, so a face on a border has one row. How large a
    part is chosen by what the rounding of a place comes to at the far end of a level, and by a
    leaning face, whose four columns are to stay its own. It holds when a room on the grid, its
    walls, its floor and its ceiling, has one row of cells a face at each width, in a row with the
    eye at 1,000 units from the origin too, when two eyes read such a wall within 1 in 1,000 once
    all rests, and when the light of faces off the grid is as near its trace as before. Said with it
    is how many cells such a room keeps before and after.

138. **A cell's place slides into the wall beside it.** Written on 2027-01-02 from a reading for
    item 137. A pixel at the edge of a room has a way that leans. `askLook` slides its place along
    the plane of that way until it stands in the row of the cell it asks for, and at an edge the
    plane runs into the wall beside. The cell then stands in the wall and sends its rays from there.
    In a closed room 0.03 off the grid 32 of the view's cells stand up to 0.09 behind a wall, and
    809 to 951 of about 4,100 ends lie outside of the room.

    The place does not slide. The ask keeps the pixel's own and, in two bits, the step of one row to
    the cell's, and the cell keeps that step in two bits of its state, written before it is alive.
    It holds when that room has no cell behind a wall and no end outside, when a thin wall lets no
    lamp through at four places of the grid, when no step in the leaning rooms is more than one row,
    and when the light of the rooms and the street is as near its trace as before. The readings of
    item 130 are taken before and after, since its cells are shut in as well. It comes before item
    137, whose move changes which pixels slid.

139. **A turn's first part takes ten times as long beside one thing that moves.** Written on
    2027-01-02 from an engine's times of `40364fb`. With one cube that turns among 130 lamps by
    night the first part of `renewVoxelLights` takes 5.80 and 5.86 ms, where it took 0.55. The
    second takes 0.20 as before and the last two 0.56 to 0.61 for 0.49. The light whole takes 5.78
    ms for 4.43 in the mean and 9.8 in every fourth frame. With one figure the part takes 2.03 for
    1.37 and with sixteen 2.38 for 1.63. The times on a processor do not show it.

    `crossed` runs for each end and each lamp whose way comes through a box, and loads the copy's
    pose and the rows of its two poses each time, though they hang on the cell and the box alone.
    They are loaded once a cell, with the cell's place in both, and the way to the lamp alone stays
    in the loop, by which every mark is the same to the bit. Half of the ends' lamps are weighed in
    the second part. It holds when no part takes more than 0.6 ms beside the cube and none more than
    1.0 beside sixteen figures. An engine times the form before a suite is run on it.

    The rays of a frame in which nothing changed but the eye become a setting of their own, 4,096 by
    default. With an eye that walks 6,144 of them take 0.14 to 0.18 ms more than 4,096, and nothing
    more at rest. What moves and the frames after a jump keep the 32,768.

    A figure that walks by night leaves 0.84 and 0.77 of the squares of the ground about it within
    0.85 to 1.15 at two of three places, for a bar of nine of ten, and 142 of 2,140 under 0.7 at the
    worst. It has sixteen parts where a turn has eight boxes, so its boxes are joined and a cell
    asks by the whole box again, without the poses. An engine reads it again at `6475428`, and then
    it is decided whether a turn is to have more boxes.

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

The replies of every item not named here stand in REVIEW-ARCHIVE.md under Replies archived.

**Renew's long frame.** It is the turn's first part, which weighs all lamps for every end. The
engine reads the same from the order of the frames. Without lamps the four parts take 0.044, 0.189,
0.179 and 0.181 ms, and with 130 lamps 0.540, 0.180, 0.211 and 0.212. To leave the lamps out where
all boxes lie behind the cell's face keeps the bits and takes 6% off the pass on the processor with
49 lamps, so I did not take it. To weigh half of the ends' lamps in the second part would bring the
two to about 0.29 and 0.43 ms with the same sum. Say if you want that.

Review: not before the names' table is timed on a device, since that has the cells on a copy weigh
all lamps too. Both are then read together.

**A wide cell's number given to another, its cause.** A new fine cell that leans on a wide cell
which stands there leaves that one's age as it was. In a pool that is nearly full the sweep lets a
cell go that no pixel read for more than one count of four frames. So the wide cell goes before the
fine one's first sweep makes it young again. To make it young where the fine cell takes its number
is one line in `tieVoxelLights`, and the mix needs no test of the key. In the street at 16,384 up to
31 cells named the cell of another place and up to 19 of them showed its light. That moved what such
a cell showed by 0.75 of it down to 0.93 of it up, and by more than a tenth in 141 of 204 readings.
So it may have been seen, in some cells for some frames. With the line there are none at 16,384, and
at 32,768 every bit of the light is the same with it and without it. A row walks the same street
with 4,096 cells at 80 by 45 pixels. Before the line 211 of 46,963 readings of a fine cell named a
wide one of another place, and none do after it.

**A cell whose place slid into a wall, mended, and a second way through a thin wall.** An ask keeps
the pixel's own place and carries the step to the cell's row in two bits. A cell's state has no two
bits left, since the frame's number fills the last five. So a cell of the view keeps its height
where its plane crosses the middle of its column, the place its row is found by, and the place
itself is read back along the plane. Nothing of it can be older than the cell. The wide cell a fine
one leans on is found by the same rule. By readings not committed but for the two rows,

| | at `d377c2e` | after |
|---|---|---|
| cells of the view behind a wall, room 0.03 off the grid | 32, by 0.094 at most | 0 of 3,214 |
| ends outside that room | 909 of 4,039 | 0 of 2,742 |
| cells and ends of the room leaning by 17 degrees | 1,964 and 4,419 | 1,942 and 3,184 |
| the same by 45 degrees | 1,826 and 4,330 | 1,752 and 3,238 |
| the thin wall at 12 places of the grid, brightest pixel | 0.0405 | 0 |

- **One row is enough.** Half a cell along both axes of a side moves the plane by one cell at the
  most, since the side is the one the way leans least from. The leaning rooms count no step past it.
- **The second cause.** With the place mended the thin wall still let 0.0121 to 0.0405 through at
  three of the 12 places. There a cell at the foot of the wall asks its lamps from the places beside
  its own, along the plane of a way that leans. It looks for them lifted by an eighth of a cell,
  which is out of the wall, and sent the lamps' rays from 0.001 over the plane, which is 5 mm in the
  wall. They now leave from the point that was seen. No pixel is lit at any of the 12.
  `No_Lamp_Lights_A_Pixel_Through_A_Thin_Wall` holds four of them, and its brightest pixel stays
  under 0.001 in place of 0.01, since it reads 0. What a cell is given where the store gives none
  goes from 0.00006 to 0.00015 among the screens and from 0.00024 to 0.00037 in the street, with
  bounds of 0.001 and 0.002, as a start an eighth of a cell higher sees a little past an edge.
- **The light against its trace.** A draw moves the closed room that gives back 0.8 by 0.018, so I
  read it over six. Its light is 1.0923 before and 1.0912 after. The rows' two draws go from 0.986
  to 0.957 of the trace in it, from 0.998 to 0.980 in the one of 0.5, from 1.036 to 0.998 past the
  doorway and from 1.009 to 1.046 in the street.
- **The order of the threads.** `Make` writes no new bits. In three orders it makes the same cells
  by their keys but for one, and 946 of 9,722 have another pixel's point, 947 of 9,711 before. The
  first to come gives a cell its point, as before.
- **The places that take a cell's place to lie in its box.** The places beside its own and the most
  a lamp may give take the cell's bounds across the face alone and the height from the plane. The
  neighbors of the mix and the four columns of a pixel find a row where the plane crosses the middle
  of a column, which is the rule the cell is made by now. The marks of a turn go by columns whatever
  their height. The boxes of a turn start from the place itself and are wider by a cell, and the
  place is now the pixel's own, on the face. The sweep lets a fine cell go two of its widths past
  the reach, counted from its place. That was the room for the slide and is the room for the other
  pixels that read the cell, so it stays. None needed a change but that comment.
- **Item 130's two readings,** the light over the trace in four draws and in blocks of 8 by 8
  pixels, without what the lamps give a face themselves. The side wall between two houses holds
  1.012 before and 0.999 after, with 31 of 708 blocks over 1.25 and 27 under 0.8 before, 27 and 24
  after. So its steps stay and are the item's own. A closed ball 20 cells wide with walls 0.05 thick
  holds 0.993 and 0.997 on itself and 0.996 and 0.999 about it, with no block under 0.8 in any draw.
  It does not show the robot's fault, so a closed thin shell alone is not the cause.
