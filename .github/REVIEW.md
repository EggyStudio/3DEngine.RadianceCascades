# Review

Reviewed up to `dee6989a`, item 91's store of filled voxels with its fill and its walk, pushed on
2026-12-30, its run green on every job. The pass before it is `23124259`. The split is as it stood
there, so an engine's picture does not change by moving to it. An engine that binds the store reads
the fill's time on a device in this form, half a millisecond for a slab that comes in, one for the
cubes and two seconds for all of Sponza. The heads before this one stand in REVIEW-ARCHIVE.md under
Earlier wordings.

## Now

The cascades come before everything else in both engines (the direction of 2026-11-25). On
2026-12-25 item 75 pauses and the split is made fast, by Decisions 13 and 14. Item 90 is done at
`e9d2b40b`, item 93 at `fb4ca3f7`, item 96 at `57d007bb`, item 102 at `58510b4c`, item 105 at
`810c0893`, item 100 at `52db539d`, item 101 at `4198a0de`, item 104 at `b163c3c9`, item 107 at
`8480a191`, item 113 at `2f688eda`, item 109 at `14b6ba94`, item 110 at `23124259` and item 91 at
`dee6989a`. Items 106 and 108 are closed and not taken. By Decision 15 of 2026-12-28 the order from
here is item 111's light as a commit of the module, then item 117, and then what moves, item 118.
Items 99, 103, 98, 92, 95, 97, 68, 112, 114 and 115 wait. The corridor's whole walk is run at each
commit that touches the split store or the field, its largest step under 0.012. A host does not rest
by default before item 92 is done. An engine goes from `e9d2b40b` to `810c0893` or later and to none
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

111. **The light kept in the voxels.** Written on 2026-12-28 from Decision 15, after item 91's
    figures are ruled on. A filled voxel keeps the bounced light its faces give back. A fixed count
    of rays a frame, whatever the picture's size, goes out from the voxels the eye's surroundings
    ask for, and a voxel whose light no longer moves rests until something it reads changes. A pixel
    sends no rays and reads the voxels about it.

    Direct light and shadows follow a change in the same frame. The bounced light may settle over
    about a quarter of a second at 60 frames a second, about 15 frames. Read first are the faults
    that a light held in cells has: light through a wall thinner than a cell, light in blocks on a
    flat wall, dark specks and pale feet of walls. The ladder and the closed rooms are read beside
    the split's. It is taken where a host finds its light as good as the split's in its own scenes,
    and the split stays until then.

    The form is settled on 2026-12-29 by its rooms on the processor, and nothing of it is built. A
    light cell, one side of a plane in a voxel or a side of a full one, keeps where its rays ended
    and not a mean of the light they brought, and reads the light at those ends anew each frame. A
    lamp off is gone within 15 frames but for 0.026 in a closed room of 0.8, and a still scene
    stands still to the bit. No light is without a side: faces that turn more than about 45 degrees
    from each other share none. The record's 4 bytes a side are the light cell's number, and the
    light of every cell stands in an array of its own, 4 bytes each, which the links read.

    A cell a pixel reads keeps 64 links and an end 16, in groups of four neighbors that take the
    four quarters of each part of the half-sphere. An end is a cell as wide as a third of its link's
    length, never finer than 16 pixels from the eye, with up to four points, each joined only by
    what one short ray sees from it, so that no two rooms share their light. It asks the lamps from
    where the links that join it ended, one place more for every four. A pixel mixes the levels over
    the last fifth of a level's reach and finds its cells by tiles of 8. The view's cells and the
    first two rings keep links. The third ring gives its direct light alone, which costs 0.2% of the
    light in an open view, and a link whose end finds no cell reads the next wider one that has one.
    The pool holds 262,144 cells by a setting. A cell is read from any ray's hit by its place and
    normal, so a host may trace with rays of its own. The bounce of a moving shadow may lag about 15
    frames, the cells in the moved box's shadow first.

    On the processor the closed rooms held 1.00 and 0.94 of their trace at frame 15 and no dark room
    let light through. A walk of 4 units a second asks for 3,200 to 11,300 rays a frame for its
    first links and a turn of 90 degrees a second for 13,000 to 19,100.

    The kernels are written and agree with the reader in the rooms within 1%. A light cell's number
    stands in the pool's table alone, and the pool has two parts, 98,304 cells for the view with 64
    links, 87.5% full at most on a walk through a wide scene, and 196,608 for ends with 16. A cell
    the view reads is 12 pixels wide at 1080 lines, a setting. Each new cell takes its k-th link
    before any takes its next.

    A view's cell takes the mean of itself and its neighbors on the same plane and side, taken on
    2026-12-29. In Sponza at 960 by 540, over the middle three quarters of its blocks, plain walls
    read 0.922 to 1.106 of their trace at frame 15 for 0.862 to 1.126 without, and 0.951 to 1.047
    settled for 0.937 to 1.042. A settled pixel changes from draw to draw by 0.055 of its light for
    0.072. The closed rooms read 1.001 and 0.976 settled, the long room 1.042, the bumped wall 0.958
    and the dark rooms 0. The doorway reads 0.892 for 0.908 over 128 draws, so a loss of 1 to 2%
    there is not ruled out. A pixel takes its cell by the depth's slope, and a bent normal weighs
    the light alone, 0.986 of the trace for 0.999 by the triangles' own faces.

    The pack went to a host on 2026-12-29, 17 kernels in `i111/pack/light` of the kept folder. Alone
    on the device at 960 by 540 they take 0.33 to 0.38 ms at rest, 1.0 to 1.4 from nothing, and on a
    walk of 4 units a second 1.5 in Sponza and 2.0 in the wide scene, with a longest frame of 1.9
    and 3.5. The mix over the neighbors is the most of a walk, 0.36 to 0.51. Bound in that host, the
    light at rest settles and stands within a few hundredths of the times above.

    The pool's fault is mended on the processor, by its turnover and not its size: at the end of a
    walk 31% of the ends are linked by nothing and only wait for the sweep. A refused link does not
    count, a cell with none left reads its wider one, a quarter of the ends is kept for the view,
    and the sweep goes over a quarter of the slots a frame. The wide walk's end then reads 1.028 and
    1.029 of the settled light with the threads in order and shuffled, for 0.953 and 0.867, with 458
    and 264 dark pixels of 518,400 for 9,244 and 12,541. A trial of a cell with no link first read
    0.934 to 1.159 on plain walls at frame 15 for 0.921 to 1.110 and is not taken.

    A record's color is taken to linear light, and the lean of a bent normal is taken over the
    cell's own face and bounded at 2, since over the pixel's slope it drew dots on the sides of
    pillars. With the slope jumping as a host's depth jumped there, 4,209 pixels of 515,404 are dots
    for 6,196 before, and 2,120 with the triangles' own faces, which a host therefore hands. The
    bumped wall reads 0.953 for 0.961. These kernels went out in `i111/pack/light2` on 2026-12-29.

    The sky's share along the mirrored way stands in `i111/pack/light3` of the kept folder. A cell's
    links are weighed by their nearness to that way and by the part of the half sphere each stands
    for, and the sum is mixed and read as the light is, which it leaves as it was to the bit.
    Against rays in the wide scene it is off by 0.183, 0.147 and 0.171 at a roughness of 0.4, 0.6
    and 0.8, where one share for all is off by 0.336, 0.296 and 0.275. On ground seen flat it gives
    too much sky under a roughness of 0.6, 0.451 for 0.204 traced at 0.2. One ray a cell would mend
    that for a quarter of a frame's rays, and is left out, since a host's two floors seen flat lie
    near the reference without it.

    The speed's form stands in `i111/pack/light4` since 2026-12-30, by counts, its times on a device
    still to come. On a walk 30,000 cells are mixed a frame in Sponza and 25,000 in the wide scene,
    for 78,000 and 87,000, and the links of 15,000 and 25,000 are summed. A change under a sixteenth
    waits for a cell's turn, one frame in four, a cell that no pixel has read for 9 to 12 frames
    rests, a cell without a link shows its wide cell's light unmixed, and at most 8,192 rays a frame
    ask whether two neighbors see each other, for some 155,000 in the first frame after a jump.
    Plain walls, the walk's end and the closed rooms read as before within the scatter, and over 48
    seeds the doorway reads 0.941 for 0.891 at frame 15.

    After a jump, a frame with more than 16,384 asks for cells, eight frames send 65,536 rays. Plain
    walls then lie within 0.894 to 1.066 of the trace at frame 5 in Sponza and 0.928 to 1.039 in the
    wide scene, where 16,384 rays reach 0.911 to 1.114 and 0.934 to 1.066 at frame 15. Walks of 4
    and 8 units a second never set it off, and one of 12 does so once in 150 frames. The count and
    the eight frames are settings. The far light read from shared places, item 116, was tried and is
    closed.

    The leaves' faults are mended in `i111/pack/light5`, otherwise equal to light4 to the bit. The
    sky's share is cut where the mirrored way runs below the face, which brings its error from 0.385
    to 0.268 at a bend of 60 degrees. And the lean took a cell's light as coming from one way, so a
    strongly bent normal went dark, 0.302 of its trace on the side away from the light. Over half a
    sphere about that way, with half of the light the face gives back, it reads 0.780. That half is
    a guess at the surface's color, which a cell's record may give instead.

    The dark slivers, 551 to 720 of Sponza's 518,269 pixels, are left. Most of their cells stand 1
    to 3 cm before a plane of the store that stops rays over a cell's whole width where the
    triangles cover a part of it, so they come with the store's resolution. The pale faces at a curb
    have no cause yet.

    Next come the commits, first the fill of item 91, then this light, each with its cases and
    bounds, its pools as settings and its kernels translated to WGSL, which refuses 13 of the 19
    passes today for atomics on plain buffers.

    The own light of a record, more than four lamps and what moves come after the commits. Two older
    misses wait: a floor behind a doorway at 0.72 in one part, and a floor lit by a small bright
    spot that scatters by 0.11 at 18 units.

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

117. **A claim that may be won without the key.** Written on 2026-12-30 from a reading of the fill's
    atomics. Slang writes compare-and-swap for WGSL and Metal in the weak form, which may fail and
    still give back the value that was expected. The split's claims, as `askSplitProbe`'s, read that
    value as won and would then take an entry for a slot that holds no key. No such failure was
    seen, and SPIR-V has the strong form.

    After the swap the slot is loaded again, and the claim is won only where it holds the key and
    the swap gave the expected value. Where it still holds none the same slot is tried again, a
    bounded number of times. Each other swap of the store is read for the same. It holds when the
    store is the same to the bit where the form is strong, and a row runs the claims over a swap
    that fails now and then and finds every key once.

118. **What moves, in the voxels.** Written on 2026-12-30 from item 91. What moves is not filled
    each frame: 1 ms pays for 88,000 cells, some 200 small cubes. A rigid thing is filled once in
    its own space, a store its copies share. Each frame a coarse grid says which copies' boxes stand
    where, and a ray that comes to one is turned by the copy's inverse matrix and walks the thing's
    own cells, its length unchanged. What bends is filled each frame, at cells two wide. This is
    written down before a kernel is: the grid's cell, the most copies in one, how a copy's scale
    picks the width of its cells, and the steps a ray among 10,000 cubes, where the walk over two
    bricks a slot takes 35.5.

## Verdicts

Verdicts 1 to 6 are settled and stand in REVIEW-ARCHIVE.md under Verdicts settled.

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

**Item 91, the fill and the walk, done.** The library holds `rc_voxel_store`, `rc_voxel_walk` and
`rc_voxel_fill`, 19 passes, with `VoxelStoreShape` and `VoxelBatch`, and the README has a section for
a host. Nothing in it moves.

*Against the forms before.* The fill leaves the same bits in every cell as the host's form with its
four trial mends, over three scenes of 498,887, 609,352 and 634,180 records, by readings not
committed. The walk gives the same place and face to the bit as light5's with the leaves' lines, over
3.2 million rays in four scenes through two levels, half of them leaving faces. Two mends stand
beside that, both found by the cases.

- A cut face let 0.464 of the rays by where its part asks for 0.492. The slack that closes the seams
  of solid faces had a ray that crosses near a cell's side take a chance in both cells. A cut face
  counts the crossings inside the cell alone, and 0.4922 pass. In a scene with half its things cut
  about 1% of the rays end elsewhere by it, so leaves stop a little less than in light5.
- A start stuck in full cells, 2 to 18 of 400,000, took the color of the store's first record. It
  takes that of the cell that holds it.

*The cases.*

| Case | Reads | Bound |
|---|---|---|
| Closed room, cells of 1/16, 1/8, 1/4 | 0, 0, 0 of 100,000 leave | 10 |
| Closed room, cells of 1/8 in the weak device's 384 a side | 0 leave | 10 |
| Closed room, cells of 1/2 and 1 | 17 and 175 | 200 |
| Closed room across the border of two levels | 0 leave, 27,723 cross, none ends in the empty rim | 10 |
| Rays that end over a cell off, strewn, along axes, in planes of two | 0.42%, 0.34%, 0.43% | 1% |
| Card cut by half, and solid | 0.4922 and 0 pass | 0.50 ± 0.02 and 0 |
| Own light of 37 and 3,000 | Back within 2.2% | 2.2% |
| Pools too small, eight kinds | Each names itself, the others fill as with room, no page kept | |

The orders of the threads, one batch over three levels, eighths, a store emptied and filled again,
an entry outside the level's own and a region refused and asked for again are alike to the bit. No
starred bound moved. The cases take 35 seconds on one thread, the longest 5.

*The atomics* cost nothing but their declaration, `RWStructuredBuffer<Atomic<uint>>` in the host's
struct. Six buffers need it. slangc's compile for a processor refuses the type, so the tests run the
passes over plain uints and `voxel_hand_kernel.slang` compiles them with atomics for the four targets.

*What a host changes.* A record takes 8 bytes where it took 16, since nothing writes or reads the
other two uints, so the default pool is 84 MB. `tops` has one uint an entry, a brick 37 and `held` 33, for
the eighths' pages, and a host that moves a box copies those of `tops` and `held`. A cell's work
takes 32 uints and a full cell's 279. The own light is a multiple of the color, a sixteenth of a
doubling a step from 1/16 to 3,750. Pools are multiples of 32, since a store of 5 blocks gave out the
others of its uint. The README says what a cap counts, pieces, taken an eighth at a time.

*Not read here* is the time on a device. `close` reads no buffer while it grows a space, where a
thread read 313 uints on average and 1,520 at most, and it keeps the space in four vectors. On a
processor, which works a vector a uint at a time, it takes 14 ms for 5 over 3,408 full cells. The bars
of 0.5 ms a slab, 1 ms for the cubes and two seconds for all of Sponza are for the host to time again
in this form.

**Item 111, the light, in the library.** `rc_voxel_light.slang` holds light5's passes, laid out by
`VoxelLightShape` with `VoxelLightSettings`, `VoxelLightPass` and `VoxelLightStep`, and the README has
a section for a host. The pools and the rule for a jump are settings. What moves and a face's own
light are left out, and the README says so.

*Against light5.* In a room with a lamp and on a floor under a sun and a sky the cells, the links, the
light, the table and the picture are light5's to the bit in every frame read of 96, through a walk, a
lamp that goes off and a jump, by readings not committed. These stand beside that since.

- The guessed half is gone. `make` sends one ray from a cell's width above the place back onto the
  face and keeps what its color gives back in four bits of the shown way, so no buffer is added. A
  room of 0.8 with waves on its walls reads 0.958 to 0.990 for 0.944 to 0.976 with the half, six runs
  each, which is what the flat room reads. At 0.5 nothing changes. A ray that meets nothing leaves
  the half.
- A pool nearly full never came to rest, as in light5. A pixel past the reach asks for a wide cell
  and may never read it, so the cell lapsed and was asked for again. And a pixel within the reach
  asks for a cell whose own place lies past it, which the sweep let go every fourth frame. The pixel
  keeps the wide cell it asked for, and the sweep lets go two cells' widths past the reach. The new
  case has rays in 64 and 14 of its last 140 frames before and in none after.
- A claim loads its slot again after the swap, as the fill's does.

*The cases*, at rest over the trace, six runs each, four of them with their threads shuffled.
The suite takes two runs, 7 to 26 seconds a case.

| Scene | All | Parts | After 15 frames | Bounds of the three |
|---|---|---|---|---|
| Closed room, 0.5 | 0.984 to 1.006 | 0.954 to 1.042 | 0.975 to 1.000 | 0.95 to 1.03, 0.90 to 1.07, 0.94 to 1.03 |
| Closed room, 0.8 | 0.958 to 0.985 | 0.945 to 1.001 | 0.946 to 0.974 | 0.93 to 1.02, 0.90 to 1.06, 0.91 to 1.01 |
| Waves, 0.5 | 0.980 to 1.005 | 0.947 to 1.053 | 0.978 to 1.004 | as at 0.5 |
| Waves, 0.8 | 0.952 to 0.996 | 0.941 to 1.014 | 0.940 to 0.980 | as at 0.8 |
| Doorway | 0.838 to 0.984 | 0.678 to 1.173 | 0.916 to 1.081 | 0.75 to 1.05, 0.60 to 1.20, 0.80 to 1.15 |
| Yard under a sky | 0.999 to 1.000 | 0.993 to 1.003 | 0.999 to 1.000 | 0.99 to 1.01, 0.98 to 1.02, 0.99 to 1.01 |

A lamp that goes off leaves 0.0007 after 15 frames (bound 0.002), and one that goes on gives 0.998
(0.98). A walk reads 1.000 of the light it rests in (0.98 to 1.02). A pool of 1,024 cells reads
0.999 to 1.029 (0.95 to 1.07) and one of 512 ends 0.846 to 1.147 (0.7 to 1.3), with 9 pixels of 14,400
dark at most (28).

*The dark room is not at 0.* 6 to 47 of its 14,400 pixels are lit, the brightest at 0.046, for a mean
of 0.000009 at most (0.0001). They lie where the wall between the rooms meets the ceiling. The plane
of a cell with both faces runs between them, so the pixel stands 1 cm within the wall and its rays
see the hollow. Neither the look at wider cells nor the lean on the wide cell has a part in it. It is
the store's resolution, as with the slivers.

*The sizes.* `VoxelStoreShape.Bytes` names what were bare numbers, and a row without a kernel reads
each `static const uint` out of the Slang files against its C# constant. It found `touched`'s 16 bare
in the fill's kernel, which has a name too.

*What a host changes.* `make` binds the store's four buffers for its ray, eight in all, the most of
any pass. `cells`, `light`, `table` and `lists` are atomics in every pass that takes them as such,
and `lists` begins with 192 uints. `VoxelLightFrame` takes the settings by name in place of the bits
packed beside the eye. `voxel_light_hand_kernel.slang` compiles every pass so for the four targets
without a warning.

*Open.*

- Bistro at rest takes 0.51 to 0.55 ms in some frames for 0.343. Single cells of the view lapse
  unread for 128 frames, two and two are made again with 128 rays, and any ray wakes every pass for 16
  frames. The two mends above are not its cause, since its pool is a quarter full. A room and a
  doorway here send no ray for 385 frames after they rest. A guess is left. 64 pixels share 128 slots
  for the cells they read, and where they need more, as in leaves, the order of the threads says
  which are left out. A count of the pixels without a slot on the host would tell.
- With over three quarters of the view's pool taken, cells let go early take the links of others
  with them, and rest came at frames 107 and 188.
- The room behind the doorway reads 0.91 in the mean, as it did in light4 and light5.

*Not read here* is the time on a device in this form. Light5 took 1.216 ms in the mean on Sponza's
walk and 1.426 on Bistro's, 3.35 and 4.56 in the longest frame, and 0.441 and 0.392 at rest. The new
ray a view's cell in `make` comes to that.

**Item 117, exchanges that write nothing.** `splitExchange` in `rc_split.slang` loads the uint after
each exchange that gave the expected value. It stands where it holds what was written, is made again
where it still holds the expected value, and after 8 tries the claim goes on to its next slot.

| Function | What a lost exchange did | Now |
|---|---|---|
| `askSplitProbe` | An entry taken for a key in no slot | `splitExchange` for the key, then the entry into the slot by a second one |
| `splitKeepProbe` | A probe kept that no search found at the frame | `splitExchange` |
| `askSeenProbes` | An asker counted on a slot without its key | `splitExchange`, no thread needs to be first |
| `askHitProbe` | A seed asked for on a slot without its key | `splitExchange`, no thread needs to be first |
| `takeSeenProbes` | Two points might take one probe | `splitExchange` with the point's own mark |
| `splitServeRefused` | One entry might go to two keys | `splitExchange`, the key is the thread's own |
| `splitAskAbove` | The frame's mark lost, written again the frame after | `splitExchange`, though a loss did little |
| `setSplitBit`, `splitLower`, `splitRefuseSeen` | The bit, the least value or the edge lost, since the loop ended on the value given | The loop loads the uint again and ends on what it holds |

*Beyond the item's rule.* Two threads that write the same key may both read it as theirs, where the
first one's exchange was lost and the second one's was not. So where one thread alone may win it
writes a value of its own, the point's mark in `takeSeenProbes` and the entry in `askSplitProbe`. An
entry taken in vain is free again the frame after.

*Two entries for a frame.* Two threads refused the same key by a full pool above the finest may both
be served, where an exchange was lost as well. The slot leads to one of the two entries, and
`splitKeepProbe` frees the other the frame after. The comment at `askSplitProbe` says so.

*The row* is `A_Split_Store_Is_The_Same_To_The_Bit_Where_Every_Second_Exchange_Writes_Nothing`. It
walks an eye for 24 frames with every second exchange of a thread lost, against the same walk with
none lost. 1,599 probes are refused and 141 seeds stand on the way. Before the mend 5,991 of the
store's 209,620 uints differ at frame 1, and after it none do in any frame. With none lost the store
has the hash of the form before, `82d6f7afe0edb39a`. The threads run one after another there, so the
row does not hold the case of two threads at one slot, which is by reading the code.

*The corridor's whole walk* on this form, by `RC_LADDER`. A fixed point's light moves by 0.011 at
most between two steps of the eye at the engine's configuration, whose bound is 0.012, and by 0.006
at the module's, whose bound is 0.011. No probe is refused at the last frame of either. The whole
suite passes with 471 rows and 5 skipped.

*The doorway's row on macOS, read over draws.* You read it right, it is chance. All figures are of
the row's 400 places, by `RC_VOXEL_RUNS=40` for the doorway and 20 for the others.

1. The doorway reads 0.907 in the mean of 40 runs with a run's spread of 0.071, so the mean is known
   to 0.011 and the README's 0.91 stands. The Mac's 0.999 is 1.3 spreads off. The least part reads
   0.812 with a spread of 0.062 and the most 1.007 with 0.103. The spread of one part has three
   causes, told apart by 4,096 paths and 4,000 places. The light gives 0.085 of it, the trace's 256
   paths 0.061 and the few places 0.023, so a third of its variance was the test's. Most of the
   light's share is the whole picture that moves one way.
2. The rows hold the mean of their two runs now, and the doorway's trace takes 1,024 paths, which
   halves its share. Its bounds are four spreads of such a mean, 0.70 to 1.11 for the picture, 0.65
   to 1.28 for its parts and 0.75 to 1.18 after 15 frames. More places would not narrow them. So the
   row finds a light a fifth off and not less. The closed rooms hold what is finer.
3. Of the other rows three stood closer than four spreads. The two closed rooms with waves spread
   0.013 and 0.018 a run, nearly twice the plain ones, and get 0.94 to 1.04 and 0.90 to 1.03. The
   picture with 512 ends spreads 0.096 a run, so its 0.7 to 1.3 stands and is held by the mean of
   the two runs. The plain closed rooms, the yard, the dark room, the lamp switched, the walk and the
   picture with 1,024 cells keep their bounds, which lie farther.
4. The README's table gives the runs, the mean and the spread.

The whole suite ran on the split store's form before this change of the rows. The rows of the light,
the gate and the document rows ran again after it.

**Item 119, the form of the renewal.** Nothing is built. Figures marked *read* come from the tests'
two rooms with a door put into the doorway or taken out, and from a figure of 0.6 by 1.8 by 0.6 that
comes into the room or goes, by readings not committed. For them the kernel walked every kept link
again in the changed store and compared. Before the change none of 540,000 links differs, so the
comparison is exact.

*The fault is wider than I told you.* A light's place has it too (*read*, 200 frames after the
change, no ray sent in them).

| Change | The light kept | A light begun after it |
|---|---|---|
| The doorway shuts | 0.0188 | 0.00000006 |
| The doorway opens | 0.00002 | 0.0189 |
| The lamp moves within its room | 0.0335 | 0.0152, another draw 0.0182 |
| The sun turns to the yard's other side | 0.0241 | 0.0560, another draw 0.0558 |

An end takes a light's strength, color and angle as they stand and its shadow as its places found it
once. So the renewal takes lights that moved as well as boxes. Until it is there the README has to
say so of lights too.

*A turn.* The host gives what changed to a class of the library, which gathers it into a turn of
four frames. What comes during a turn waits for the next, so at most four frames. A turn has up to 8
boxes, those merged first whose union grows least, and a bit for each light that moved. One pass,
`renew`, runs in these frames alone, before `want`. In the first it goes over all ends, and in each
of the four over a quarter of the cells and their links. In other frames the host leaves the pass
out, and `want` and `send` read one uint more a thread, the count of marked links.

*1. The boxes.* As you ruled. A host names a place where a walk reads something else than before.
That covers what was filled for the first time, and leaves out a region that comes into a finer
level, one that falls out of the last, and one that was empty and stays so. The box is the changed
thing's own or that of the blocks changed, not the region's. The door marks 5% of all links by its
own box, 10% by its blocks and some 60% by its region (*read*).

*2. What the test allows for.* A link's way follows from its key and its number to the bit, and its
start is the cell's place. Its length gets 0.4% more and the box a margin. A link to the sky, or one
whose end found no cell and so kept no length, is tested along its whole way.

| Margin in cells | Changed links missed, six cases, cells of 1/16 and 1/4 |
|---|---|
| 0 | 42 to 6,916 of the view's or the ends' in a case |
| 1/2 | 0 to 910 |
| 1 | 0 of the view's, and 10 of 6,451 of the ends' where the door opens |
| 1 1/2 | the same 10 |
| 1 1/2, and all links of a cell within 3 cells of the box | 0 of all, in all six cases |

The 10 are links of the bounces whose cell stands right beside the box. Their way runs clear of it,
but their ray starts in a full voxel, and from there the walk looks up to two cells along the face
for a way out. So what decides them is the start and not the way. The form covers them by a rule of
their own. A cell whose place lies within three cells of a box sends all of its links again,
whatever their way, two cells for that search and one for the margin. Read with it, no link is
missed. The test then marks 1.8 links for each one that changed where the door shuts and 2.5 where
it opens.

A ray sent when the eye stood farther off walked wider cells at the box and may have ended before it
by one of them. So the margin is a cell of the level after the one the walk reads there, by the part
of the box where that is widest. The class works it out from the levels and hands it over with the
box. That is two cells of today's, and by the run of the figures the door then marks some 6%. A link
that saw the box two levels wider and still lives may be missed.

*3. An end's light from the lamps and the sun.* In a turn's first frame each end tests the ways from
its place to the sun and the lamps against the boxes, grown by its own width, since its places lie
anywhere in it. A light that moved counts as crossed for each end that faces it. An end so found
empties its count of places, its sums and its color, and sets a bit, for which its count of links
goes from 18 bits to 17. It shows the light it had until its first new place has come, so nothing
falls dark.

The links find the places again. In the quarter of its cell a link whose end has the bit is marked
by chance, 8 links an end or all where it has fewer. A link that comes to an end with the bit always
gives it a place. Such a link is right as it stands. So its ray starts 1% and two cells before the
length it kept and goes twice that far, and gives the place and its color without the long walk. The
places then come from where links end, as at first, which places drawn on the end's face would not.
The next turn takes the bit back from each end that has a place.

*4. The links in the middle.* A bit a link says that it is sent again, 64 bits a cell of the view
and 16 an end, 1.6 MB beside today's 60. The link keeps the end it has until its new one is tied, so
a cell never reads fewer links than before. The count in the state stays as it is.

In the order a cell's first marked link counts as its first link, its second as its second, and so
on, beside the links it has not sent. So the wide cells' first eight come first, then the ends'
first four, then the rest, and every cell gets its first before one gets its last. A cell no pixel
reads keeps its marks and sends once one does. A turn that follows a frame without one opens the
eight frames of a jump, so a door gets 16,384 rays a frame. Turns that follow each other have the
4,096 of a still frame, and what is left waits with its marks.

*5. What it costs.* The view's pass reads 25,272 cells of 64 links in 0.063 ms on Bistro's walk
(*read* on the host, light5), with the way and the light of each. The rest I expect.

| Part | Links | ms |
|---|---|---|
| A frame of a turn, full pools | 2.4 million | 0.09 with one box, 0.2 with 8 |
| The same with the pools a quarter full, as Bistro's rest | 0.6 million | 0.03 to 0.05 |
| All in one frame, full pools | 9.4 million | 0.4 to 0.8, so four frames |
| The ends' first frame | none | 0.03 at most |
| A frame without a turn | none | None |

The rays come on top at their cost of today. In the rooms the door marks 29,000 links when it shuts
and 41,000 when it opens, two to three frames of them. A light that moves asks every end that faces
it, some 100,000 on a wide view with 8 short rays each. That is 50 frames at 16,384 rays and 200 at
4,096, with each end's first place in the first 6. I would read 4 places beside 8 there, and keep
the rays of a jump until the marks of a moved light are sent. A sun that turns all day is named each
time it has gone half a degree, its own width.

*6. The sights.* A cell of the view within its own reach of a box, two of its cells, forgets which
neighbors it sees and asks again under the pass's own bound. One within a cell of the box also asks
again how much light its face gives back. It is 300 to 500 of 7,200 cells for the door (*read*).

*What stays.* A cell that comes back into view within 128 frames of a change shows its old light for
the frames its links take. A box that stands before much of the sky marks more links than eight
frames have rays for, so the last of them follow late.

*Cases.* Each fails first where it can.

- The doorway shuts, and opens. After the light rests its mean lies within two draws' scatter of a
  light begun after the change, and no kept link differs from a walk in the store as it stands.
- The store is filled in four batches with the light running from the first, held in the same way to
  one begun after the last.
- A box that no link crosses sends no ray, and the light is the same to the bit as without it.
- The lamp moves, and the sun turns, held to a light begun after.
- A light with no turn is the same to the bit as today's.

**Item 118, the form of what moves.** Nothing is built. Figures marked *read* are from item 91's
readings or from a count over its 10,000 cubes and a million rays, by readings not committed. The
others are what I expect.

*What is kept.*

| What | Holds | Bytes |
|---|---|---|
| A thing | Its faces in its own space, filled once by the fill's own passes into the store's pools, under entries of `tops` past the levels'. Its cells are 1/16 wide where that makes it 128 cells or fewer along its longest side, else wider, and it is held at each width twice the last down to 8 cells | A cube of 1 unit some 15 KB, a box of 4 units some 300 KB |
| A copy | Its matrix and the inverse, its thing, its scale, how far it went since the frame before, and a count that tells it from the last copy of its number | 128 |
| The grids | Three about the eye of 64 cells a side, 2, 8 and 32 units wide, each cell with the first of its list of copies, and 64 bits for each block of 4 by 4 by 4 cells that say which hold any | 3.7 MB with 65,536 entries |

A copy stands in the finest grid whose cell is at least half as wide as the copy's box and whose
reach holds it, so it takes 27 cells at most. The grids are made anew each frame by one pass over
the copies. What bends is a thing filled anew each frame, its cells twice as wide, with a box and a
copy of its own. So nothing that moves touches a cell of what stands still.

*The ray.* It walks the still store first, then the grids up to the place it met. For each copy of a
cell it tests a sphere, then the box by the inverse matrix, and walks the thing's own cells with the
walk there is. A way of any length keeps its measure through the matrix, so the lengths compare. The
width is the one whose cells in the world are no wider than the still store's at the copy, or twice
that where the host asks for it. Rays to a cube end short in 2.7% at the same width, 5.8% at twice
and 16.2% at four times (*read*).

| Copies within 50 of the eye | Steps in the grid of 2 | Uints read | Most in a cell | 99th part's steps |
|---|---|---|---|---|
| 20 | 5.4 | 13 | 1 | 22 |
| 200 | 5.5 | 14 | 2 | 22 |
| 2,000 | 7.7 | 22 | 3 | 31 |
| 10,000 | 15.9 | 60 | 7 | 61 |

*Read* for cubes of 1 unit. Cells of 1 take 13.9 steps among the 10,000 for 2.5 times the entries,
and cells of 4 take 26.1. The still walk's 26.9 steps come before these, so 10,000 cubes take some
45 steps with the thing's own cells, where moving bricks took 35.5. That is dearer. It buys a frame
without a fill, which took 17.2 ms for those cubes, and with 200 copies it costs 6 steps.

*How the light reaches a moving thing.* A light cell on it has its key in the thing's own space,
with the copy's number and count. Its links go out from the place the matrix gives at the frame.
Since the thing goes on and turns, a cell sends its links again in turns while its copy moves.

*How its light reaches the rest.* A link that meets a copy ends in a cell of the copy, whose light
is read anew each frame as any end's is. So the thing's color and light come to the walls beside it.

*How it leaves again.* By item 119's renewal and no second one. Each turn of four frames gets the
boxes of what moved, each around the thing's places since the turn before. The links that cross or
end in one are sent again, whether the thing came, went on or is gone, and the ends whose way to a
lamp or the sun it crossed ask for that light again. So the class that gathers a turn takes the
copies' boxes beside those of the store, and the kernels do not know which is which.

- A box is the thing's own, with a cell of the thing for margin. A figure of 0.6 by 1.8 marks 3.6%
  of the links where it comes and 9.5% where it goes, in a room of 6 by 6 where every cell is near
  (*read* in the still store).
- With turns that follow each other a frame has 4,096 rays. On a view with 1.5 million links the
  figure marks 50,000 to 150,000 a turn at most, so a link waits 14 to 37 frames and the shadow in
  the gathered light trails by that. The sun's and the lamps' light on a pixel is the host's and
  does not trail.
- Past 8 things the boxes merge by the least growth. A crowd ends as one box, whose links then go
  again in turns by their marks. That is dearer than the crowd is worth but never wrong.
- An end in a figure's shadow empties its places each turn and has 8 at most, so its light scatters
  more while the figure moves. The view's cells take 64 links and even it out, which I would read.

*How a pixel on it is lit.* The host writes the copy's number beside depth and normal, 0 for what
stands. `pixels` takes the place and the face through the inverse matrix and reads four cells about
it as it does on what stands, with the wide cell as its first light. On a thing that bends the host
gives the place in the mesh at rest, which is the key, and the pixel leaves its own place in the
world in the cell for the cell's rays.

*What I expect it to cost.*

| Part | Each frame | Rests on |
|---|---|---|
| Fill, a rigid thing | None. Once 0.02 ms for the cube and 0.4 ms for the box of 4 units | 88,000 cells a ms (*read*) |
| Fill, one that bends | 0.05 ms for 3,000 triangles, 0.5 ms for 30,000. The triangles cost, not the cells, so a host hands a coarse mesh | 77,000 pieces a ms (*read*) |
| The grids | 0.1 ms at most with 10,000 copies, most of it for emptying 3 MB | Not read |
| Rays | 0.02 ms for 4,096 rays, with 10,000 copies 0.03 | 5.1 ms a million on what stands (*read*), the rest by the uints |
| The renewal | 0.03 to 0.2 ms by the pools and the boxes, in every frame in which something moves | Item 119's table, not read |
| The light's passes | 0.8 to 1.0 ms over the rest's, in every frame in which something moves in reach | Light5's walks against its rest (*read*) |

The last line is the one that counts. Any ray wakes every pass, so one thing that turns in a corner
keeps the whole light awake. The lists hold only cells that changed and a quarter of the others, so
a small thing should come to less than a walk. I would read that on the host before the kernels are
settled, since a wake by region is a larger change.

*What does not hold.* A small fast thing is lit by the mean of its last places. A copy stretched
unevenly keeps right lengths but not right widths, and past twice as long one way as another it is a
thing of its own. What is thinner than two of its cells has the faults such things have standing.

*Cases that would hold it.* A cube that stands as a copy reads as the same cube in the still store.
A cube that crosses a closed room leaves the walls within the room's scatter one turn after it has
left. A door that shuts ends the light behind it. A cube that turns under a lamp reads within the
doorway's bounds of its trace. A picture in which nothing moves is the same to the bit as without
the part.

*For your ruling.* Whether 45 steps among 10,000 are taken for a frame without a fill, and whether a
moving thing's renewal may share the boxes with the store's, as written here. After item 119 I would
build things and copies in the store and the walk first, then the light on them.
