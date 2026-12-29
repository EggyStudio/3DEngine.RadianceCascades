# Review

Reviewed up to `2f688eda`, item 113's mend, pushed on 2026-12-28, its run green on every job. No
light passes the wall of one cell, and an engine may go to it. The heads before this one stand in
REVIEW-ARCHIVE.md under Earlier wordings.

## Now

The cascades come before everything else in both engines (the direction of 2026-11-25). On
2026-12-25 item 75 pauses and the split is made fast, by Decisions 13 and 14. Item 90 is done at
`e9d2b40b`, item 93 at `fb4ca3f7`, item 96 at `57d007bb`, item 102 at `58510b4c`, item 105 at
`810c0893`, item 100 at `52db539d`, item 101 at `4198a0de`, item 104 at `b163c3c9`, item 107 at
`8480a191`, item 109's take at `690e4655` and item 113 at `2f688eda`. Items 106 and 108 are closed
and not taken. By Decision 15 of 2026-12-28 the order from here is item 109's coarse pools, item
110, item 91 and item 111. Items 99, 103, 98, 92, 95, 97, 68, 112 and 114 wait. The corridor's whole
walk is run at each commit that touches the split store or the field, its largest step under 0.012.
A host does not rest by default before item 92 is done. An engine goes from `e9d2b40b` to `810c0893`
or later and to none between them, nor to `690e4655`. The orders before it stand in
REVIEW-ARCHIVE.md under Orders of the work and Earlier wordings.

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

75. **The light swept through the field's cells.** Written on 2026-12-22 from the direction of that
    evening: global illumination that is fast at every window size, about 4 ms a frame as an aim and
    no cap, and nearer the reference than now, Decision 12. Rewritten on 2026-12-23, when the sleep
    by blocks gave way to the sleep by cascades; the text until then, with every reading in it,
    stands in REVIEW-ARCHIVE.md under Replies archived.

    Paused on 2026-12-25 by Decision 13: the kernels, their rows and their documents stay as they
    are, and item 83 and any mend of the texels that flip wait with it.

    The method. A light volume lies over the scene field's four cascades, cell for cell. Light is
    carried along a fixed set of directions, one slice of cells after another, a cell taking the
    light of the cells before it where the direction's line crosses their slice. A cell holding a
    surface stops that light and sends its own, its glow and its color times the light on the face
    the direction leaves by; a sheet the field keeps as a plane within a cell stops what crosses it.
    A finer cascade takes at its edge what the next coarser one carries there. What a cell keeps is
    the light through its six axis faces, and a pixel reads it by its place and normal. The sun, the
    sky and the lamps reach a surface cell through the host's hand, once a cell and not once a
    pixel; later bounces read the light last left on the face. No ray is drawn at random and no
    probe is placed. The method belongs to a published family, discrete ordinates and light
    propagation maps, whose known faults are streaks along the directions and blur with distance; no
    code is taken from a demonstration that names no license.

    Settled and read before 2026-12-23: the stops in three bits a cell and one for its steps out of
    the cascade, each step read in both cells it touches and at a cascade's side in both cascades;
    the taken light in two uints; surfaces compared with the light the volume was last swept with,
    past 3/4 of a stored step; the volume at rest equal to one worked from nothing; two sets of 24
    directions at places of their own for the 48. An emitter the host carries as a lamp sends
    nothing into the ways; its direct light is worked out in closed form with its shadow at the
    middles of the cells within its reach and added to what the cell takes, so neither the pixels
    nor the surfaces march for it. A glowing surface no host carries goes with the ways.

    The sleep by cascades, ruled on 2026-12-23: a cascade is swept whole or not at all. The host's
    times follow the longest group summed over the waves and not the blocks worked, so blocks asleep
    between made a moving lamp dearer, 9.9 to 11.0 ms against 7.0 to 7.1 with every block awake, and
    the best order by blocks came to 0.83 of the whole for a lamp and 0.93 for a sun, not clearly
    under. It costs total work, 16,384 octants a frame for a lamp in the hall against 2,582, which a
    card without room for a whole wave pays.

    The pairs. A finer cascade reads only the next coarser one, so the first and the third share the
    same 22 waves, and so do the second and the fourth, with the same light to the bit. A pair took
    2.55 to 2.66 ms on the host at 24 ways and one cascade alone 1.50 to 1.64, so about 0.55 is the
    waves and 1.05 each cascade's own work. 48 ways at once took 4.46 to 4.69 a pair and are out;
    more ways come by turns alone.

    How many cascades a frame works is the host's number, one, two or four, and one kernel: with one
    the order is the fourth, the third, the second, the first; with two the second and the fourth,
    then the first and the third. The module gives them from the frame's count. Each cascade keeps
    one uint, the frame it was last swept. It is swept in its turn where its surfaces' light moved
    or the next coarser one was swept since its last turn, and its surfaces are asked where it was
    swept in its last turn or the host says so. The price is the bounced light coming later in each
    cascade, a frame with two and up to three with one, the sun's and the lamps' direct light on a
    pixel staying exact in every frame. One is the count, ruled on 2026-12-23 on a host's table at
    96 ways: two took 4.07 to 5.32 ms on the median over the views and sizes, where one took 2.59 to
    3.91. A test keeps two right.

    The lag, on what a pixel draws in the long hall, from the same ways worked whole in every frame,
    read on 2026-12-23 at 96 ways in four sets. A surface that bounces the sum of the four sets
    feeds three old ones into each new sweep, so it bounces the set its cascade swept last alone,
    times the count of the sets and by 1.5 over that set's own sum of reaches. The light a surface
    sends is kept for each set, so a set is compared with its own value and the cascades still
    sleep. The pixel's total stays the sum of all four.

    After a lamp is switched on, one cascade a frame lies 0.187, 0.060, 0.030 and 0.014 off at
    frames 16, 24, 28 and 32, where the sum lay 0.315, 0.222, 0.172 and 0.132 off; put out it reads
    the same. A lamp carried lies 0.074 to 0.094 off against 0.090 to 0.126. The ladder reads 0.020
    and 0.019 on the mean and 0.089 at the worst, inside its bars of 0.021 and 0.093, the held out
    room 0.018 and 0.027 against 0.018 and 0.026. The lintel's scene became the worst and the
    court's high wall better.

    The rows of the sleep: at rest nothing is swept and no surface asked; a change only in the
    fourth cascade reaches the first and all four rest again, equal to the volume worked from
    nothing; one, two and four cascades a frame rest at the same volume. The sun's ring of blocks by
    age is out: every surface cell of a pair asked with the sun's shadow takes 0.18 to 0.24 ms, so a
    cascade's surfaces are asked whole and no block carries an age or a mark.

    Four commits are on main: the volume at one place with its sleep, `9ae769b`; 96 ways in four
    sets by turns with one total for the pixel, `7a583c6`; the bounce from the set swept last,
    `cac1fc4`; and the cascades that move with the eye, `976b796`. A turn works one set of 24, so
    what is at rest is exact while a frame pays for 24 ways. A cascade rests once every set was
    swept since the last change. The volume takes 104, 159 and 270 MB at 24, 48 and 96 ways.

    The distance from the trace decides whether the method replaces the split. With the same lamps
    carried the split's mean over the ladder is 0.020, its worst part 0.070 and 0.063, held out
    0.004 and 0.008. The sweep's mean was 0.078 at 24 ways, 0.037 at 48 and at 72, and 0.020 at 96,
    its worst part 0.764, 0.324, 0.212 and 0.093. So 96 meets the condition, a mean no larger than
    the split's, and misses the split's worst part and its held out ones. The held out parts do not
    follow the ways and the lintel reads 1.07 to 1.09 by its opening at every count, so no set past
    the fourth is built and what is left belongs to the cells. The thin wall leaks nothing in either
    method.

    The move. A cascade follows the eye by 16 cells, in its own turn alone, so its corner stays on
    the sides of the next coarser one's blocks. Cells and passed light go by their place in the
    world, wrapped. A cell of slack keeps an eye that wavers about the line from moving it each
    time. A cascade lies around the eye, its sides 23 to 41 cells off, and a plan that leads the eye
    does not fit, which the module's README says to a host. The field's own rebuilding at a move is
    no time of the lighting; a host read 4.8 ms at most at 16 cells against 3.5 to 3.9 at 8.

    The walk, read on the new bounce at 96 ways over 120 frames with four moves: no point's swept
    light steps by more than 0.012 at one cascade a frame and 0.014 at two, inside the 2%, and at
    rest the volume lies within 0.0047 of one worked from nothing. The sweeps after a move end 21 to
    46 frames later. The pixel's read goes from the finer cascade to the coarser by the eye's
    distance, counted in the finer one's cells and never from the cascade's own side, the finer
    having no weight left before 23 cells. No light is eased over frames for it.

    Two questions of the fourth commit, ruled on 2026-12-23. An eye that jumps farther between two
    turns than the coarsest cascade is wide leaves no cell that stayed: the failing row is written
    and the cells with none to take from start dark, a line or two, with the pixel's read. A count
    of changes for each cascade is not built, since it would cost code and save little.

    Next commit, the pixel's read, one function: the light onto a face turned any way at a place in
    the air, from the eight cells about it, on its own side of a surface. A plain lift of 0.5 or 1
    cell and one that goes 0.5, 1 and 1.5 are out, read on 2026-12-23: in a closed room of one even
    light they leave 41 to 75 percent of the points by an edge dark, since the middle of the cell
    there lies in the second wall and no lift along the pixel's own normal moves it out. The form in
    hand lifts the point until its cell's middle is clear of the pixel's own surface, pushes it
    clear of a second one along the field's slope, twice at most, and takes the eight cells about
    that point drawn back toward the surface: 0.03 to 0.05 percent dark anywhere and 0.5 to 0.7 by
    the edges. It is kept if it holds the ladder's bar, with a row for the room's edges and one for
    a dark gap between two sheets, which keeps outside light out from 1.25 cells wide up; a closer
    pair is a limit the README names. A point with no cell open says so and is not black, so that a
    host passes it over, and takes nothing from the coarser cascade, which lights a dark gap from
    outside.

    Read on 2026-12-23 on a grid of points a 16th of a cell apart over the walls of rooms with solid
    walls: the pushed point moves up to a quarter of a cell at once where a push sets in, so light
    read at that point draws lines 0.4 to 0.8 cells from an edge, up to 0.047 of the room's mean
    between neighbors. So the pushed point only picks the cell whose stops say which others are
    open, and the light is read at the pixel's own place, half a cell off its face, held within 0.95
    cells of that cell's middle: 0.008 at the most in rooms along the axes, against 0.006 for the
    lift of 0.5, and 0.052 at 43 of 86,016 pairs in a turned one, against 0.029 at 28. A row allows
    0.012 between neighbors in two rooms along the axes.

    In rooms of sheets, walls with no thickness, the distance has no sign, and 0.15 percent of the
    points, 2.2 within 0.4 cells of an edge, are pushed through the wall and take the light of its
    other side. That is a limit the README names, since telling such a point by its short slope
    shuts good points and pushing off the planes the field keeps adds jumps of its own; a row holds
    the share. The target scene has 310 double-sided triangles, all of glass. The field reads the
    form adds may take 0.1 ms at the most at 3840 by 2160 on the host.

    The read takes two directions: the face's own normal, which places it, and the way the light is
    taken along, which weighs a cell's six sides, so a normal map shapes the indirect light. A host
    passes the shaded normal as the way. The mirrored way at the same place comes with item 10 and
    shares the choice of cells. A host takes a cell's six sides over 6 pi as the mean light in fog.
    The sky's share along the mirrored way is neither swept nor marched for: a host weighs its map's
    reflection by the light the volume gives a face turned that way over what the map gives it, at
    most 1. A sheet of the trace, the split and the sweep follows, and the split's kernels stay
    until that sheet is ruled on.

    The ladder with the committed read, 2026-12-23. Every figure of the ladder before that day took
    the finest cascade alone, and the read passes over into the coarser one between 11 and 21 cells
    off the eye. With the plain weights of the eight cells it reads at the engine's configuration
    and 96 ways, mean and worst: the court 0.089 and 0.149, the long hall 0.035 and 0.051, the
    lintel 0.046 and 0.088, the door 0.017 and 0.026, and over the whole ladder 0.0260 and 0.149,
    the held out room 0.027 and 0.058. The bar stays at 0.021 and 0.093, read on the committed
    function in both configurations.

    The cause is the place that is read. By itself the third cascade, cells of 0.5 units, reads
    0.157 and 0.274 in the court against 0.013 on the mean for the second. The surface's one point a
    cell, the bounce and the spread of a beam are out: 16 points a cell read the same to three
    digits, the high wall is already at 1.63 of the trace before any bounce, and narrower shares of
    a way's light move it from 1.315 to 1.278 and 1.253 only, while they raise the streaks of a
    small square from 0.436 to 0.797 and 0.577. The third cascade reads that wall at 1.60, of which
    the place off the face gives 1.23 and the light past the arcade's edge within a cell the rest.
    The second cascade's good figure there comes from errors that cancel.

    So the read carries the light on in a line to the face, from two reads: one half a cell off the
    face and one a cell further, each between eight cells. One clear cell serves both, so the field
    and the stops are asked once. Where cells are shut off the line counts for less, by the share of
    each read that is open.

    A line from one group of eight cells was ruled in first and taken back on 2026-12-23. It steps
    wherever the next group takes over on a wall aslant the cells: up to 21,177 of 599,424
    neighboring points on an open turned wall lay over 2% of the room's mean apart, 0.156 at most,
    where two reads leave none and 0.018. The rows of steps and the ladder only had rooms in line
    with the cells, so the row of steps now has two turned rooms, its bound 0.02.

    Where the light falls toward the face a straight line overshoots and leaves dark places. There
    the read is near squared over near less the line's difference, by channel, never under 0 and
    meeting the line with the same slope. Read on the device by a glowing cube 2 cells wide 4 cells
    before a wall, every cell given its exact light: in three turned rooms the least light goes from
    0.19, 0 and 0 of the true to 0.78, 0.77 and 0.77, and the largest step from 0.268, 0.175 and
    0.197 to 0.098, 0.078 and 0.079. The room in line stays at 0.93 and 0.035.

    A far read shortened along the normal, where the cells about the clear one end before it, is
    out. It takes a third off the step in one turned room of three and makes the edges worse in all
    three, the largest from 0.093 to 0.117.

    The row `A_Small_Source_Near_A_Wall_Leaves_No_Place_On_It_Dark` holds it: a point source 4 cells
    off, one room in line and two turned, no place under half its light and no step over 0.12. It
    reads 1.02, 0.83 and 0.79 at the least, and the straight line fails it in both turned rooms. The
    true light of that row is what the six sides' sums give at the place itself; against the light
    on the wall's own normal the least is 0.57 and 0.54, since six sums lose light on slanted faces.

    By the final text the ladder reads 0.0149 and 0.0649 at the module's configuration and 0.0217
    and 0.0836 at the engine's, where the straight line read 0.0154 and 0.0857, and 0.0207 and
    0.0836. So the mean at the engine's configuration misses the bar by 0.0007 and lies 0.002 over
    the split's. The softened fall always reads over the line, and it shows most where a part is
    read from a coarser cascade: the court's high wall goes from 1.047 to 1.072 of the trace, the
    lintel by its opening from 1.010 to 1.018. It is taken all the same, since the line leaves
    places black beside a small source. The test holds that configuration's mean to 0.022, a
    constant of its own with its reason, and the module's to 0.021; the bar of this item stays 0.021
    and is noted as missed, for the ruling on the sheet and the table. The court's wall has no bound
    of its own.

    A small bright body is the method's weak place. A square 2 units wide lights a wall 12 units
    away at 1.5 times the trace on the mean and at 0.13 to 2.7 times by place, the ways being 96 in
    number, and a cube 2 cells wide a wall 3 to 6 cells away at 0.59 to 1.28 times on the mean over
    20 placings and at 0 to 2.8 by place. The cube's 1.8 to 4.3 named before was pi times too high,
    the true light divided by pi and the sweep's not. The ladder's scenes are lit too broadly to
    show it. The README names both, with a lamp of half a unit that sends nothing in the third
    cascade, which the host lights itself.

    Both are read with the split's layout at its engine configuration and by the sweep in the same
    harness on the same points, before the sweep becomes a default anywhere, and nothing is built
    for them before that. The guess that a body's stops stand about a cell wider than it is falls
    for the square: the faces shut cover 1.00 of it in every cascade. Summed over the room the
    square gives 0.993 of its light, so only the spread by place is wide and nothing is built for
    it. The cube gives 0.92 and 1.05 off the cells and 1.65 where its faces lie through the middles
    of the next cascade's cells, which shut 4 times its face there. That placing waits for the
    split's figure, for the cube as a white body in the sun, since 3DEngine carries glowing bodies
    up to 16 cells of its first cascade long as lights of their own, and for 8 placings an eighth of
    a coarse cell apart, which tell whether a carried body pulses. The court's high wall is read
    once by the split beside the sweep's 1.6.

    Read on 2026-12-24 in a black room, the wall across against the exact light, as a root mean
    square of its own mean at 24, 48 and 96 ways. With the walls 24 cells apart a square 4 cells
    wide strays by 1.45, 0.81 and 0.49, one 8 wide by 0.91, 0.34 and 0.26 and one 12 wide by 0.40,
    0.11 and 0.11. With cells half as wide the 4 cells become 8 of 48 and 96 ways stray by 0.76. The
    pattern is gone to the eye where the square is half as wide as its distance. The row holds 96
    ways at 24 cells to 0.49 for the square of 4 and 0.11 for the one of 12, each with a margin of
    0.02. The sheet goes in with it, and the split is read at the same two squares.

    The pixel's read picks its cascade by the eye's distance, and a field that trails a fast eye or
    a jump can leave a place within 21 cells of the eye outside the window, whose edge cell it then
    reads. Ruled on 2026-12-23: a place's distance in a cascade is the larger of that from the eye
    and that from the cascade's middle less 9 cells, on the axis it is largest along. Where the
    field follows the eye that is the eye's distance, and where it trails the pixel goes over to the
    coarser cascade before the window ends. The blend is left out where the place lies past the
    reach of the coarser cascade too, which happens while a jump is built, the finest cascade first.
    A place outside every cascade reads the coarsest one's edge cell, and the README says so.

    The read knows the field's corner alone, so field, stops and light lie at one corner in every
    frame that draws. A host holds the field's move of a cascade back until that cascade's own turn,
    however late its build ends, and moves the field, its walls, its stops and its light in that
    frame.

    The read's pushed point can pass a surface. The sheet's distance has no sign, so where the lift
    off the face or a push along the slope comes out past a floor or a shelf thinner than it, the
    slope there points on away and the cell that says which others are open lies on the wrong side.
    At a door's foot the coarsest cascade so gave the light under the floor, 0.0887 against the
    finer cascade's 0.0019. A place whose pushed point has passed a surface is not read from there.
    Two rows fail before the mend: a wall's foot on a floor thinner than a cell with light under it,
    and a gap between two sheets 0.5 to 1.5 cells apart with light past the farther one. The ladder
    is read before and after with the share of its places that read 0. This comes before the table
    and the sheet, and the comment on `lightOnto` says a caller takes a neighbor's light where the
    share is 0.

    Read on 2026-12-23 before the mend: in a gap of half a cell to a cell between two sheets the
    first lift lands past the far one at 46 to 94% of the places, and at 0 to 5% once a point behind
    the surface it was pushed off is not read, which costs no field read. At a wall's foot the
    pushes read in the place's own finer cascade leave no cell under the floor at the same number of
    reads, and up to 1.1% of the places on a floor a quarter to half a cell thick and 3.7% on a bare
    sheet read the light under it still, since the coarse cells' stops do not hold that floor. What
    needs another store or pass stays and the README names it. The read may settle on a dark cell
    the same way, as an engine's lines of black specks on lit stone do at a share of 1, so the rows
    count the places reading under a tenth of their neighbors' light beside those reading the far
    side.

    The thin wall's 32 points on the side away from the light look into the wall from 0.001 off it.
    They stay for the merges, and 32 points on the wall's dark face with its own normal are added,
    the split read at them too. The sweep's row of leaks is the floor, the ceiling and that face,
    all three read at 0 in both configurations, where the split leaks up to 0.0056 and 0.0032 of the
    lit light on that face. The 32 points that look into the wall go into the row of a dark gap,
    read over those points alone: all of the lit light at the module's configuration and 0.875 of it
    at the engine's, where 4 of the 32 are shut. The 0.22 and 0.25 named before were the same light
    spread over every point of the dark room. The README names the limit: a face closer than 1.25
    cells of its cascade to a wall may take the light behind that wall. The split reads at most
    0.0019 and 0.0013 at the 32 points.

    The ladder's other rows: the closed room under 0.005; the board and the door leaking no more
    than the split; a lamp put out leaving none of its first bounce once every set had its turn, and
    under a 20th of all its light by its cascade's 8th turn, 0.010 read against 0.102 with the sum
    of the sets; two runs and two places drawing the same; streaks, blur, the cascades' seam and a
    small lamp's light each a row of their own; and for the lamps at the cells' middles the edge of
    a shadow and a face turned halfway between two axes, since six sums give a light straight onto
    such a face 0.71 of itself.

    The lamps' sums are the host's, ruled on 2026-12-23 on a form of 83 lines that would work them
    out in the module. A host's own pass writes six sums a cell, in the air too, since fog reads
    them there, and only for the cells a changed lamp reaches. It adds them where the total is kept
    (`keepTotal`) and takes them in what a surface sends of its own (`ownLight`). A pass in the
    module would leave out the air, march for every lamp whenever a cascade wakes and take the last
    lines the sweep has. The rows of a small lamp, of a shadow's edge and of a face halfway between
    two axes read such sums from the tests' own hand.

    What the module changes is the read of the six sums, where the halfway face fails. The lesser of
    an axis's two sums counts as even light, by the square of the normal, and what one has over the
    other as a direction, by the normal itself. A lone lamp and an even light come out whole, and a
    face tilted by 45 degrees under half a sky at 1.12 of its light against 0.88. It is one
    function, `lightOnFace`, for the pixel and for a host's `ownLight`, and a host times the pixel's
    read of six sums in place of three. No number is fitted between the two reads.

    What a surface reflects keeps the squares of the normal alone, ruled on 2026-12-24. With the new
    read there too the ladder's mean and worst part went from 0.0149 and 0.0649 to 0.0161 and 0.0690
    in the module's placing and from 0.0217 and 0.0836 to 0.0236 and 0.0890 in an engine's, since
    the cells at an edge have a slanting normal and what they send too much comes back at every
    bounce. The turned box scenes stand 0.062 and 0.053 from their traces with the present read,
    0.038 and 0.036 with the new one in both places and 0.035 and 0.032 with it for the pixel alone.
    The form for the pixel alone goes in where the ladder reads as before, and the README says why
    the two reads differ.

    The code stays small enough to read in one sitting: the surface cells' own light, the sweep and
    the pixel's read, with one C# type for the volume's shape, its buffers and its turns; under
    1,000 lines in all, comments counted, against 3,541 in `rc_split.slang` alone. One path on every
    device, no ray query needed. The group's memory is 27,180 bytes, so a device has to give 32,768;
    where a test device gives less, the group's light and sums go into half floats behind the host's
    hand, 16,072 bytes. Settings are the directions, the cascades a frame, and on or off; every
    other number is a named constant with its reason beside it. A mend enters only when a row of the
    ladder fails without it, the simplest form that passes is the one kept, and a trial that lost
    leaves no code behind.

    What it must still carry, each with a row or a sheet: sun, sky, lamps and glowing surfaces,
    color bleeding, bounces without a set count, thin walls and doors that hold, moving things and
    lights, and light indoors and out at every cascade. Rough reflection reads the same volume
    later, under item 10; a mirror's sharp reflection is outside it.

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

91. **A store of the scene's filled voxels, for the rays.** Written on 2026-12-25 from Decision 14,
    and by Decision 15 with a reach of about 1,000. The field's cells double in width with each
    cascade, so a ray that lands far from the eye meets a rough shape. A store of the filled cells
    alone holds fine cells much farther out and is fixed in the world, so the eye's motion changes
    no cell. The first wording stands in REVIEW-ARCHIVE.md under Earlier wordings.

    The form, ruled on by its counts on 2026-12-28 and 29. Boxes of 512 cells a side about the eye,
    seven levels of cells from 1/16 to 4, each moved by whole regions of 64 cells and holding the
    whole of its box; the level is taken by place and not by the ray's length, which ends 14.6% of
    the rays of 16 to 64 too early in Sponza where the place ends 2.0%. Bricks of 8 cells a side
    with a bit a cell. A filled cell keeps one or two planes, faces within 45 degrees being one,
    each with the light of both its sides, 16 bytes a plane. A cell of more ways is full, and lets a
    ray pass by its share, only between the sides its one open space reaches; at cells of 4 it is
    solid. The open space is found in 8 parts a side, in 4 for the moving cells of 1/16 and 1/8. A
    ray that starts at a face in a full cell starts out of it along the face's normal, no farther
    than two cells. A ray past the last level takes the sky by its way, or going down the light of
    the ground there.

    It holds 64 MB for Sponza and 139 for hills with 368 houses and 7,560 trees. A weak machine
    takes 384 cells and six levels from 1/8, 18 and 62.5 MB, and reaches 640. In 500,000 rays the
    worst of eight closed rooms lets out 9 at most up to cells of 1/4, 211 at 1/2 and 675 at 1,
    against bars of 50, 1,000 and 1,000. The drum of thin walls cut by the edge between cells of 1/2
    and 1 lets out 1,536, which is taken, since that edge lies over 100 from the eye. The light in
    such rooms is read in item 111.

    Read next: the million rays by their length on a device, by a host that binds the same kernel;
    the same rays against a field of the host's own cells; what ends the rays of the wide scene too
    early, 25% of them at 16 to 64; the fill of what stands and of what moves as a share of a frame;
    and a picture of the cells as they stand. No reading leans on a device that traces rays, and no
    code of the module changes before those figures are ruled on.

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

109. **A view that asks for more finest probes than the pool holds.** Written on 2026-12-27 from an
    engine's reading. An open floor seen from 20 units above at 1920 by 1080 asks for about 27,000
    probes of the finest cascade, and the pool holds 16,384 at the default slots whatever the
    window's size. It refuses 10,965 in every frame with the eye still, and the foreground has no
    bounced light at all. Item 107's rule cannot mend it where the view itself asks for more than
    there is. The finest spacing is the same near and far, so any wide open view may ask past the
    pool.

    The question is what a seen point takes where none of its eight probes stands. Three forms are
    weighed in writing before one is built. The point asks for the probe of the cascade above and
    reads that one's light, which lacks only the finest's short interval. Or a full pool serves
    first the cells of a wider lattice, every second one along each axis, so each point keeps one of
    its eight. Or a host sets the finest pool alone from its window and reach, with the memory a
    probe costs named beside it. Which probes stand is not to turn on the order of the threads, as
    in item 103.

    It holds when an open floor that asks for twice what the pool holds has no point under half its
    settled light, still and with the eye moving, when two starts show the same light, and when a
    scene that refuses nothing keeps its light to the bit. Passes, rays and memory are named beside
    it. It comes after item 108, and item 103 is read again after it.

    The three forms were weighed in writing on 2026-12-27 and the first is taken. A point none of
    whose eight finest probes stands asks for the probe of cascade 1 above its cell, and the gather
    reads the eight of cascade 1 by place and share. Where the pool presses, the asks are taken
    nearest the eye first, counted in bins by distance as the seeds are, and a probe is shed
    farthest first by the same bins. Which probes stand does not turn on the order of the threads in
    the bin where the pool's room ends either: that bin is taken by the cell's key or refused whole.
    The take is built and read alone first, two starts standing the same set, and the read above
    comes after it. A room's corner with the pool pressed lies within 10% of its light with the pool
    unpressed, and the wall of one cell passes no light with the pool pressed. Where the corner
    misses that, the second form is built in the first one's place. The third is a complement and is
    not built, since it cannot mend a view that asks past what a device binds. The largest step
    where a moving eye shifts the line between the near points and the far ones is named beside the
    walk.

    The coarse pools are sized in a commit of their own after the take. Since item 104 a coarse
    probe above a standing seed stands with it, and seeds stand where rays hit across the store's
    reach, not only in the square of the seen points, so item 53's shares, fitted before that item,
    do not count them. The sizes come from an engine's reading of the most entries each cascade
    above the finest holds at any frame, asked for or fed by a seed, in its floor and wall row at
    Low with every coarse pool raised so none refuses, refitted with item 53's margins. The memory
    each size costs is named beside it, about half a MiB an entry of the coarsest.

    The take is done at `690e4655`, pushed on 2026-12-28, its run green on every job. An engine's
    reading finds the most entries cascades 1 to 5 hold at 11,996, 4,858, 1,431, 367 and 104, from
    frames 15, 14, 13, 12 and 10 on, against pools of 11,613, 4,015, 1,302, 302 and 88, so each
    coarse pool refuses in that row and the finest, holding 15,360 of 16,384, does not. The coarse
    pools' commit comes after item 106's and is read against it, with the wall of one cell at 1,024
    slots read again in it.

    The refit takes 251, 343, 370, 225 and 125 hundredths of the shares' scale, so at 16,384 finest
    slots the coarse pools hold 12,299, 4,953, 1,791, 441 and 125 entries, and the store grows from
    878,649,196 to 1,131,159,424 bytes, by 28.7%. At 1,024 slots the table is filled to 40.2%, for
    which its bound becomes 41 hundredths with the table left at 8 times the slots. Filled so with
    random keys by the store's own hash it loses none, its longest walk all 32 places, while at 50%
    44 of 4,000 fillings lose a key. A light kept in voxels ends the need for this store, so its
    size is not worked on further.

110. **Probes that stand unasked after 100,000 frames.** Written on 2026-12-28 from item 106's
    readings. With its first frame at 100,000 the store fails SplitStill's check that no probe
    stands unasked. At an engine's 9 points and 2,048 slots at most 496 corners and 422 probes above
    stand unasked, and 161 and 161 at its 1 point. With its first frame at 0 it passes. A program
    that draws 60 frames a second reaches that frame in under half an hour.

    The cause is read first: what of the frame's number the asks, the table or the letting go take,
    and at which frame it begins. It holds when the check passes with the first frame at 0, at
    100,000 and near the largest number the frame's count can hold, and a row reads it there.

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

112. **Cascade 1 refuses at a thin wall with 1,024 slots.** Written on 2026-12-28 from item 109's
    coarse pools. With the refit and without, cascade 1, capped at the finest pool's slots, refuses
    358 probes at the last frame and 365 at most, 3 of the 80 lit points read 0, and the lit room
    holds 0.902 of its trace. At `8480a191` the same row stands 501 probes of cascade 1 and refuses
    none, so the asks a refused finest probe makes of cascade 1 in its stead since `690e4655` may be
    the cause, which is not read apart. It waits behind items 91 and 111. If the split still stands
    as a method shown after them, the reading is whether the cap or the count of slots is what a
    small store lacks.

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

**Item 113, done in the commit that adds this reply.** A point none of whose finest probes stands
takes the light of the probes of cascade 1 it sees, of cascade 2 where it sees none of those and so
upward, and none past the coarsest (`splitGatherAbove`). Cascade 1 alone was read first. It leaves
the lit room's point at (-6.50, 0.50, -2.50) at 0 with every place seen at 1,024 slots, which holds
light at 8,192, so the rule's second form is the one taken.

The most of the lit room's mean light a point of the dark room takes, the module's configuration
before the engine's:

| Seen | Slots | The finest refuses | `690e4655`, 16 frames | `690e4655`, 64 frames | Mended, both |
|---|---|---|---|---|---|
| The lit room alone | 1,024 | 2,096 and 2,211 | 1.051 and 1.052 | 1.048 and 1.051 | 0.00000 |
| Every place | 1,024 | 5,178 and 5,212 | 1.162 and 1.180 | 0.00000 | 0.00000 |
| Every third place | 1,024 | 1,248 and 1,248 | 0.00000 | 0.00000 | 0.00000 |
| Every fifth place | 512 | 979 and 979 | 0.00000 | 0.00000 | 0.00000 |
| Every tenth place | 256 | 573 and 573 | 0.00000 | 0.00000 | 0.00000 |

- The suite's row reads the first two views, and all five with `RC_LADDER` set (`RC_LADDER=1 dotnet
  test RadianceCascades.Tests --filter FullyQualifiedName~PressedWall`). It holds the dark room under
  0.002 after 16 and after 64 frames, and each lit point without a finest probe above 0. The figures
  at `690e4655` are by readings not committed, as is every place at 8,192 slots, where the dark room
  takes 0.00000 in both.
- No lit point without a finest probe about it reads 0 in any view. With one standing, 2, 13 and 16
  of the 80 read 0 in the second, fourth and fifth views, the same points as at `690e4655`. They are
  item 112's.
- With the pool pressed the floor's points keep 0.751 of their light at least and the corner 0.953
  to 0.959 (`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~PressedPool`).
- The 20 other self-lit cases after 64 frames and both stores of the room entered through a door
  read the light of `690e4655` to the bit, by readings not committed. The wall's two cases pass
  0.00000 where they passed 0.24219 and 0.24280.
- `SplitStoreShape.Refused` counts the finest's refused probes in a uint of its own, past the counts
  of the cascades. The store's header grows from 32 uints to 33 and the store by 4 bytes, so a host
  that reads the header back reads one uint more. The finest refuses none in the 22 self-lit cases
  after 64 frames and none in the room entered through a door.
- The suite passed in 39 min 49 s on four cores beside another reading, 413 passed and 5 skipped.
- The corridor's walk runs on the tree that holds the coarse pools too, and its figures come with
  them.

For item 112, `8480a191` leaves 2 of the 80 lit points at 0 with every place seen at 1,024 slots
after 16 frames. The lit room's share of its trace was not read there.

**Item 109's coarse pools, done in the commit that adds this reply.** The shares of cascades 1 to 5
are 251, 343, 370, 225 and 125 hundredths, fitted with item 53's margins to the most entries the
engine's floor and wall row keeps, 11,996, 4,858, 1,431, 367 and 104.

| Slots | Pools from the finest up | Store before | Store after |
|---|---|---|---|
| 1,024 | 1,024, 1,024, 673, 370, 144, 62 | 215,320,772 | 294,571,796 |
| 2,048 | 2,048, 2,048, 1,112, 533, 183, 80 | 300,270,612 | 405,916,464 |
| 8,192 | 8,192, 6,788, 2,885, 1,199, 324, 102 | 580,893,540 | 762,303,240 |
| 16,384 | 16,384, 12,299, 4,953, 1,791, 441, 125 | 878,649,200 | 1,131,159,428 |

- **What a host binds.** The bytes above count the header's 33rd uint. At 16,384 slots the coarse
  pools take 96, 155, 224, 221 and 250 MiB, against 91, 125, 163, 151 and 176. The cut of the
  light's bindings (`SplitStoreShape.LightCut`) moves from the fourth cascade to the fifth at 8,192
  and 16,384 slots. The own light below it takes 132,839,424 of the 134,217,728 bytes a binding
  holds on the least device, so 1.0% is left there, and any growth of cascades 0 to 3 asks for the
  layout to be read anew.
- **The table.** It stays at 8 times the slots, and its bound is 41 hundredths filled, for the
  search of 32 slots finding every key. Filled with random keys by the store's own hash in 8,192
  slots, by readings not committed:

  | Keys | Filled | Fillings | That lose a key | Longest walk of 32 |
  |---|---|---|---|---|
  | 3,005 | 36.7% | 8,000 | 0 | 31 |
  | 3,297 | 40.2% | 8,000 | 0 | 32 |
  | 4,096 | 50% | 4,000 | 44 | past 32 |
  | 4,915 | 60% | 2,000 | 657 | past 32 |

  Two limits stand. Random keys stand in for cells, and the asks of seeds and refused keys come on
  top of the pools' entries.
- **At 1,024 slots.** The pressed floor, the thin wall, the lamp and the closed room let go as many
  probes under the new shares as under the old ones. The thin wall's cascade 1 holds the slots at
  most under both, so it refuses 365 at most and the lit room holds 0.902 of its trace, which is
  item 112's.
- **The corridor's whole walk.** Its largest step is 0.011 at an engine's configuration and 0.006
  at the module's, and its worst swing 0.041 and 0.005. Every cascade refuses none. At the last eye
  7,665, 2,316, 684, 150, 52 and 28 probes stand at an engine's.
- **The ladder.** It is read whole on `2f688eda` with these pools. The split store's mean distance
  is 0.057 at the module's configuration and goes from 0.068 to 0.069 at an engine's, against the
  table of `770a48f`, its worst part 0.441 and its leak 0.05976 the same in both. One scene moves
  by more than 0.001, the court lit in a strip, from 0.039 and 0.063 to 0.050 and 0.081 at an
  engine's and from 0.022 and 0.035 to 0.023 and 0.038 at the module's. The high wall goes from
  0.939 to 0.922 and the low wall from 0.986 to 0.980 at an engine's.
- **What moved the strip.** The court read alone on `2f688eda` with the old pools gives the same
  0.050 and 0.081 and the same 0.023 and 0.038, so the pools moved none of it. It moved between
  `770a48f` and `2f688eda`, and the commits between are not read apart. The two that change what a
  refused point reads are the take at `690e4655`, from which it takes light of the cascades above,
  and the mend at `2f688eda`, which holds that light to the probes it sees. The finest pool still
  refuses in this scene, 564 at most at a frame at an engine's and 236 at the module's.
- **The two tests of loops at once.** The ladder's loops and the self-lit cases size their loops by
  the free memory, and with the larger store all 14 and all 22 hold under a bound of 32 GiB, where
  24 held them. The ladder ran under 24, so in fewer loops at once.

**Item 110, done in the commit that adds this reply.** The probes were not left unasked. The still
test compared the frame a probe was last asked for with the count of its own loop, which is the
store's count of frames only where the store starts at 0. From 100,000 on, every standing probe
read as unasked. The test reads the store's own count (`SplitRun.LastFrame`) and starts stores at
100,000 too, and in the whole form at 4,294,966,295, 1,000 frames before the last a uint holds.

- **The test's setup rounded late frames.** It handed the count to the kernel as a float, which
  holds none past 2^24 whole, so 4,294,966,295 reached the kernel as 4,294,966,272 for some 200
  frames and no way filled. The setup holds the count's bits now. The module's frame is a uint
  (`SplitFrame.frame`), and no code of the module changes.
- **No probe stands unasked** at any of the 21 first frames read, and none asked for is let go.
- **The light by first frame.** At an engine's configuration with nine points a lit point in 2,048
  slots, in the build's form, by readings not committed. The move is over 16 frames at the 99th
  part, in levels of a dark 8-bit pixel, and the light the mean at the last frame:

  | First frame | Move | Light | First frame | Move | Light |
  |---|---|---|---|---|---|
  | 0 | 4.631 | 0.2559 | 4,294,965,295 | 4.871 | 0.2566 |
  | 1 | 7.138 | 0.2552 | 4,294,966,231 | 3.986 | 0.2602 |
  | 2 | 3.124 | 0.2557 | 4,294,966,293 | 7.701 | 0.2526 |
  | 3 | 2.726 | 0.2576 | 4,294,966,294 | 3.775 | 0.2521 |
  | 64 | 4.189 | 0.2537 | 4,294,966,295 | 6.069 | 0.2513 |
  | 1,000 | 5.201 | 0.2589 | 4,294,966,359 | 3.394 | 0.2579 |
  | 7,919 | 2.970 | 0.2584 | 4,294,966,423 | 3.653 | 0.2561 |
  | 100,000 | 5.025 | 0.2578 | 4,294,966,600 | 3.406 | 0.2563 |
  | 2,147,483,148 | 4.260 | 0.2574 | 4,294,966,795 | 5.064 | 0.2578 |
  | 3,000,000,000 | 3.807 | 0.2558 | 4,294,967,000 | 4.100 | 0.2574 |
  | | | | 4,294,967,200 | 4.413 | 0.2532 |

- **Two low draws.** The three starts from 4,294,966,293 share nearly all their frames and read
  0.2513 to 0.2526, and 4,294,967,200 reads 0.2532, where every other start lies from 0.2537 to
  0.2602. The rays' ways turn on the frame's count, starts on both sides of the first draw read
  0.2602 and 0.2579, and nothing falls toward the last frame, so both are taken for the draw. With
  the whole form's longer fill the module's light reads 0.2551 from 0, 0.2586 from 100,000 and
  0.2583 from 4,294,966,295.
- **The bound of the move.** The build's form held it under 6 levels, which a start at 0 keeps and
  one at 1 goes past, at 7.138, so the test held by the first frame chosen. It is 8, over the
  largest read, 7.701. The whole form's bounds stay, and it passes at all eight cases in 29.6
  minutes on four cores.
- **The wrap is left out.** None of these runs reaches 4,294,967,295. Past it three things go
  wrong. A stamp of 0 stands for none, the later of two stamps is taken by `max` and picks the
  older one, and the three turns of the settle sums slip by one, since 2^32 is no multiple of 3. A
  program at 60 frames a second reaches it after about 2.3 years.
