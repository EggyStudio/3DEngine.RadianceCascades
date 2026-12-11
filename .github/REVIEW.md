# Review

Reviewed up to `040353c`, item 7, the interface written out, the ten things an engine gives a kernel
as declarations with each field's name in each engine and both forms shown where they differ, a
section of .github/KERNELS.md, pushed at 02:29 on 2026-11-14; it keeps the form, and `21761ff` and
`ad7841e` after it, pushed at 02:30 and at 02:31, take three sentences that named an item by number
out of the document. Before it `13d21db`, item 6, what holds each kernel today, 262 tests of the two
engines tabled a pair with their devices and gaps, the rooms both draw alike and the order of the
move, a section of .github/KERNELS.md, pushed at 02:15 on 2026-11-14; it keeps the form. Before it
`7806020`, item 5, the two engines' radiance cascades read side by side in .github/KERNELS.md, each
kernel paired with its like, where each pair differs, what stays an engine's own and the interface
of ten things an engine gives a kernel, a document alone that starts no run, pushed at 00:10 on
2026-11-14; it keeps the form. Before it `8cc387d`, item 2, pushed at 12:31 on 2026-10-31 with
`8811a8e`, item 1, after the repository's first commit, its run green at 12:35 on the three systems in
about three minutes, the first of this repository. Both commits keep the form, the three-mark
subject, one sentence, one identity as author and committer, no trailer (N 7.2 and N 7.6
kept at the first commit); the library references no engine (N 2.1). The documents are the engines'
with the engine's name replaced and the engine-only lines dropped, COMMITS.md the game's with N
7.1's pointer rule in place of the legacy branch line, .gitignore with the dump folder, .claude and
.ref; AGENTS.md's devlog row carries no link until DEVLOG.md exists and its table of areas gains the
rows item 2 adds. The skeleton sets ImportDirectoryBuildTargets false, since a submodule under
modules/ would inherit an engine's Directory.Build.targets, makes a missing summary an error, loads
the assembly by name in its one test, and build/version.sh prints 0.1.0; the strict build 0 warnings
and 0 errors, the test passing. After it `ff4bfe3`, the norm and the review's head alone, pushed at
14:51 on 2026-11-03, with no run since the build passes over the review's files; it keeps the form.
Before it `cbc0d97`, the repository's first commit alone.

## Now

The order set on 2026-10-31 for the six modules, this one holding the cascades' CPU side,
their layout, the probes' placement, the field's build and the merge's rules, and the Slang shaders.
The documents first, then the rest as the other projects have it, then the engines taking the
module. Items 1 and 2 are the game's session's, being free while the game waits on the engine's
package; item 3 is the session's that owns the code today; item 4 is each engine's session's. Among
the six this module comes last, after the GI items of 3DEngine's Decision 75, since the cascades
change daily until then. By the direction of 2026-11-25 the cascades come before everything else in
both engines, and this module's next item is the gather's shared step the bridge waits on, proposed
by the session and written here; item 10 follows the probe passes. On 2026-11-27 the order after
19's first change is 20, 21, 22, 23 and 24, then the lintel's carry-over and item 10. From the
evening of 2026-12-06 the order is item 57's commit, then item 31 with the sun stepped an hour each
way as its first scene, then item 58, the passes' cost brought as low as it goes; items 56, 49, 38,
39, 35 and 10 wait behind it, 56's decisions and figures kept as written. On 2026-12-10 item 31's
bounded change comes next, then item 58's per-probe table of the hit's light, then item 59; cut 4
waits unbuilt behind the table.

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
    in the same host at the pin to d99169e, where with the store lighting its own hits four tests
    fail that pass with the grid's full bounce at the same pin, the floor behind the penumbra's wall
    at 0.00028, over a fiftieth of its peak, where the grid leaves it dark, the wick's reference at
    2.4 percent of its pixels off against a bound of 2, the grazing floor at 0.129 against 0.06, and
    the corridor walk at High swinging 1.159 against 1.07 where the grid's bounce swings 1.014; the
    door's settled wall reads 1.17 of the reference with its bottom right part at 2.66. The floor
    behind the wall is a leak and goes first. The hit's light read half a spacing off the hit
    (`splitHitLift`) or a seed standing past the wall lights a point the wall hides, and the ladder
    gets a scene of a lit floor behind a thin wall under a lamp. The other three are read for their
    cause after it, the swing on the walk against the store's history. No bound moves. After item
    33, before item 28. The host read the leak at the pin on 2026-11-29. The floor behind the wall
    takes 0.00023 against a path-traced 0.00002, 0.00007 with the hits' bounce at zero, and it comes
    through the hits on the wall's back face reading the finest probes on the lattice plane at x
    1.25, which lies on that face; leaving those probes out of a hit's read gives 0.00008, probes
    under a quarter spacing off the hit's face left out 0.00007, except with the lattice plane
    inside the wall, where 0.00035 to 0.00013 stays; neither the seeds nor the trilinear fallback
    moves it. A second leak stands under either bounce, the floor from 1.8 to 2.0 lit at 0.0072 to
    0.0116 where the reference holds it in the lamp's umbra at 0 to 0.0004, so the gather itself
    reads light past the wall there, read with the first. The door's part at 2.66 is the hits
    reading seeded probes, 0.90 and the wall 0.80 with none read, 1.56 and 1.04 with the seeds
    behind the reading hit's face left out, the part noisy to about 0.5. Counted on the CPU kernel
    in the host's penumbra scene on 2026-11-29, by readings not committed, the leak stands with no
    bounce at all, the umbra from 1.3 to 1.9 reading 0.0104 and 0.0098 against a traced 0.00095, so
    it comes through the cascade-1 merge. The cascade-1 probes at x 1.5 hold the rays of the wall
    top's points, which pass over the wall to the lamp, and the probe at 1.75 takes them at
    agreement 1.0 since both stop their rays within the interval, one at the lamp and one at the
    wall; a box-exact test of the segment from the probe's interval end to each corner's interval
    start drops those corners, 88 percent of the probe at 1.5's light. The rest, from 1.75 to 2.0,
    is the cascade-1 spacing pulling the umbra's edge about a finest spacing in through the open
    corners at x 2.0 and 2.5. The fix goes in the merge's corner weight and not the gather's sight
    rule, a field march of each corner's gap along the way, from the probe's interval end to the
    corner's interval start, which brings the field into the merge pass and the host's binding; its
    cost read on the CPU kernel and in the host's frame. The spacing's pull at the edge stays as the
    spacing's own and is read again after item 28. The hits' read of the finest probes on a face's
    plane stays under this item only where it reads over the trace once the merge's march is in.
    First commit at 29384cb on 2026-11-29, pushed at 22:52, 251 tests green on the desk in 21
    minutes. The merge marches the gap to each probe above but the one at half the cell
    (`splitGapSight`), a surface met within half the slack of either end passing, the slack an
    eighth of the spacing; the merge pass takes the field's hits, which a host rebinds. The walk
    steps 0.006 and 0.003 at an engine's configuration against 0.012, the dark room 0, the wall
    point 1.049 and 0.962, the swing at the worst points 0.0001 and 0.0003 against 0.046 and 0.038.
    The umbra reads 0.0083 and 0.0050 against 0.00095, so the item stays open for the world-fixed
    read of the field, tried if the host's floor test still fails at the pin. The ladder keeps the
    thin wall's scene, its shaded parts read in the leak form in both columns under the fiftieth's
    guard, and the split reads 0.070 and 0.346 at the module's configuration against 0.072 and
    0.349, its leak 2.199 and 1.275 at the shadow's edge against the grid's 5.629 and 3.329. The
    merge pass costs 167.2 s against 129.1 under the lintel. Its run is green on the three systems
    at 23:30, Linux in 38 minutes; the item stays open.

    On 2026-11-30 the world-fixed read of the field is refused by its figures. It takes the first
    cascade of the field holding the gap whose cell is at least the probe's spacing, but a gap past
    that cascade's reach falls into the next as the field's cascades snap about the eye, so the
    whole walk steps 0.042 against 0.012 at an engine's configuration, as with the gap's start read
    as met alone, and static it moves the umbra under 1 percent. The gap's start read as met brings
    the umbra at 1.3 to 1.5 to the trace, 0.00113 against 0.00111, and costs the walk the same
    0.042, so neither change is committed and the bound stands. The umbra at 1.6 to 1.9, 0.0059 to
    0.0183 against the trace's 0.0011 to 0.0006, lies on the line from the umbra's 0.0011 at 1.5 to
    the lit floor's 0.0217 at 2.0, cascade 1's probe seeing the lamp over the wall at its spacing of
    0.5, the lit floor at 2.2 to 2.5 reading under its trace as the other side of that spread; no
    variant moves it, so it is the spacing's own and is read after item 28, as ruled. The item stays
    open with nothing to commit; the host's floor test holds at 0.0190 of its peak at both pins. The
    world-fixed variant later passed its ladder 3 of 3 at both configurations and failed the whole
    walk at an engine's configuration as before, so it stays refused.

    The host's door wall swings between runs, read on 2026-12-02 at the pin with no code changed.
    The wall's bottom right sixth reads 1.16, 1.04, 1.36, 1.05 and 1.32 of its trace over five runs
    and its top right 1.82 once and 1.23 to 1.33 in the rest, each run's three frames within 0.03 of
    each other, the probes taken once a run about 375 frames before the first capture and held to
    the last, none younger than 16 frames, the gather's weights the same across runs to 0.002 and
    the pixels with identical weights carrying 0.96 to 1.00 of the change, so the swing lies in the
    store's light and not in the gather; a store with no history should read the same between runs
    to within the rays' noise. Read here with the remainders, by which probes of the sixth differ
    between two runs and whether their rays' ways or their hits differ.

    Read on 2026-12-02 by probe and way at the seated trace, every pair's light times its carried
    weight summed to the gather. No light merges along a finest way the point's ray ends at. The
    largest single term at both places is the point's ray start lifted a fixed 0.161 off the surface
    (+0.219 of the trace at the floor past the wall, +0.113 at the lamp wall's top left, linear in
    the height toward 1.00 at the seat); the stored light over the probes' places (+0.087 and
    +0.072) is the same start again through the deposits, and the merge's reach against the points'
    own rays (-0.375 and +0.023) is measured on a baseline the start sets. The shape ruled from the
    table is one change, the points' rays starting at the seat under the reference's own convention,
    a thousandth off along the normal with the own face not read as a hit and a ray that never
    leaves the surface band within a cell counted as blocked, no fixed or cell-scaled lift, the
    deposits following; the floor past the wall, the top left, the lamp's edge and the walk's step
    read seated against their bounds and the table read again on the new baseline before any commit.

    Read on 2026-12-02 at 17:20 with the seated start, by readings not committed. The start's term
    goes at both places and the lamp wall's top left comes to its trace (1.017 at the module, 1.031
    at the engine), while the floor past the wall reads under (0.681 and 0.706), the lamp's edge on
    every face reads 0.794 and 0.715 against a bound of 0.125, and the engine's walk steps 0.195 at
    worst where its still readings hold. At the floor past, the probes' places see 0.013 of the
    light at cascade 1 where the points' own seated rays deposit 0.354 and the stored light holds
    0.293, so the lift was masking the places' parallax at the shadow's edge. The seated start stays
    the candidate convention and nothing is committed. Two readings come before the next shape. The
    first is the trace's and the gather's profiles along the floor away from the shadow's edge and
    across the lamp's edge, a quarter cell a step over two cells each side, which tells a blur the
    spacing cannot resolve (the test point moves a cell from the edge and the item closes on the
    seated start) from an under everywhere past the edge (the gather's weights by agreement are the
    next shape). The second is the engine's step by cause, whether its rays end in the seat band in
    one frame and leave it in the next, the band read against the engine's field cell.

    Read on 2026-12-02 at 18:30, both readings by readings not committed. The profiles show the
    gather as the trace blurred over one spacing at the shadow's edge and agreeing beside it, then
    under by a near-constant share from a cell past the edge (the floor's rows 0.948, 0.461 and
    0.674 of the trace at a quarter, three quarters and five quarters of a cell past) and 0.75 to
    0.82 along the whole of the lamp's edge, with one probe carrying the whole weight at every knot,
    so the shortfall is in the probes' stored light from their feeders and not in the weights or the
    edges. The engine's walk steps from the band's block itself, whichever cell the band is read in,
    and a short walk with the band never blocking reads 0.009 at worst and 0.006 at the 99th part,
    inside its bounds. The band's block is ruled the first suspect for the rows and the edge too,
    since the grazing ways carry the faces' own bounce; the next reading is the rows, the edge, the
    top left, the walk and the ladder's thin wall and dark room with the band never blocking, which
    is the shape if the four are inside their bounds with no leak, and otherwise one probe's feeders
    by place and face against its place's trace.

    Read on 2026-12-02 at 19:40 with the band never blocking, by readings not committed. The walk
    holds at both (the engine 0.010 at worst and 0.004 at the 99th part), the dark room reads zero,
    the thin wall's shaded parts fall to 0.205, 0.118 and 0.075 of the lit light at the module
    against the committed 0.292, 1.165 and 0.167, while the lamp's edge on every face reads 0.835
    and 0.745, the floor past the wall 0.735 and 0.555 and the top left 1.087 and 1.082. The one
    probe at the lamp's edge is fed by four wall points whose light along the facing ways matches
    its place's within a percent, its light all through the merge, and it reads 0.948 of its place's
    trace. An analytic gather with every way holding its exact mean reads the lamp's edge 0.869 and
    0.815 through the finest's 16 ways a half and 0.994 and 0.981 through cascade 1's 64, the
    floor's rows 1.109, 0.937 and 1.112 through the 64, so the shortfall left is the finest
    cascade's angular resolution at the gather. Ruled at 19:45 in two steps. The seated start with
    the band never blocking is committed as the convention with every reading and the item open. The
    next shape is read before it is built, the gather merging the last step itself at cascade 1's
    angular resolution, each of the 64 ways a half taking the finest probe's own interval light and
    through along its finest parent and cascade 1's light along the way, weighed by the cosine at
    the way's middle, no new storage, its reads a point sized against the present gather's.

    Read on 2026-12-02 at 21:00, the gather merging the last step itself at cascade 1's 64 ways a
    half holds the whole walk at both configurations (the engine 0.011 at worst and 0.004 at the
    99th part) and costs about 43 times the present gather a point on matched cores (85 against 1.9
    microseconds at the module, 79 against 1.8 at the engine), since it reads the cascade above
    again for every way. Chosen at 21:15 from three ways put as a selection, the finest probes keep
    their merged light at cascade 1's 64 ways instead of 16, so the gather reads eight probes by 64
    ways with no read above and no new march, about twice the present reads, the finest probes'
    storage four times; read in a scratch tree at the module and the engine before it is built, with
    the lamp's edge, the rows, the top left, the thin wall, the dark room, the walk, the gather's
    time a point and the memory a finest probe and at the engine's slots.

    Read on 2026-12-02 at 23:50 in a scratch tree of 600c3cf with the chosen shape, by readings not
    committed. The ladder's eleven scenes read 0.058 and 0.065 from their trace on the mean at the
    module's configuration and an engine's, against 0.078 and 0.088 at 600c3cf and the dense grid's
    0.093 and 0.116; the worst parts 0.361 and 0.452 (0.432 and 0.588), the leak 0.182 and 0.164,
    the dark room 0, the lamp's edge fed by every face 0.959 and 0.900, the floor past 0.802 and
    0.636, the court's high wall 0.946 and 0.942 (0.796 and 0.791), every part moving toward its
    trace by more than three thousandths but the lamp wall's left column (1.100 and 1.112 at the
    module), the lintel's deepest part (1.023) and the vestibule's ceiling (1.047); the gather 2 to
    3 times the present a point (5.3 against 2.7 microseconds at the module), the frames unmoved,
    the finest probe 3,328 bytes against 1,792 and the engine's store at 32,768 slots 48 MiB more.
    Ruled as the item's change at 23:55 and built, with the merge into the finest keeping the four
    child ways, the finest probes storing 128 ways, the gather weighing each child by its middle
    cosine, the lamp's edge test's skip lifted, the store tests, sizes and README following, and
    every declaration a host must follow named in the reply.

    Read on 2026-12-03 at 02:30 on the built shape, by readings not committed. Under the ladder's
    warm the court's spreads sun step reads 0.743 of its start at frame 16 against the bound of 0.7
    (0.663 at `600c3cf`), the other eight cases passing; the court's lit points take all of their
    light from above, and a variant whose finest children keep the mean over the four ways reads as
    `600c3cf` to the third place, so the lag is the light above along one child way behind the step
    where the mean blended it with three others, not a stale way. Held with that cause in a test of
    its own, the bound unchanged, as the item's remainder beside the own rays' over; the shape's
    commit follows the ladder's run.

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

31. **The bounce follows a change within frames.** Read on 2026-11-29 in a host pinned to e1f3e50
    with its hits lit by the store alone. A way's bounce reads the store's own light, which lags
    over the mean of the last 256 rays, so a lamp switched on reads 0.659, 0.319, 0.107, 0.054 and
    0.016 of its settled light at frames 1, 4, 16, 32 and 64 keeping the mean and 0.669, 0.345,
    0.131, 0.078 and 0.029 starting again, where a host's grid bounce read 0.331, 0.086 and 0.037 at
    frames 1, 4 and 32, and a room closed after being seen open reads 0.042, 0.031 and 0.014 at
    frames 16, 32 and 96 at a sparse store and 0.0063, 0.0047 and 0.0016 at a dense one, against a
    bound of 0.002. The change's box drops the ways that cross it (item 26) but not the ways
    elsewhere whose hits read light the change moved; the item finds the rule by which a way's kept
    bounce follows a change within frames, read as item 26 was on the lamp switch, the sun step and
    the closed room, the walk's bound 2% kept, with the ladder and the store lit by itself reread.
    After item 28; a host's switch and closed-room tests are held until its pin.
    Decided on 2026-12-10: the combined commit waits on the test-time reading on the split probes
    and its mend, not on a whole ladder. LADDER.md's merge and split sections may stand as read at
    `a61debf` while the still scenes hash bit-identical to it, the file saying which sections were
    read on this tree; the whole ladder is reread on the final tree in a window with no engine
    timing, and its rows go in the next commit.
    The test time is read as user-space instructions counted on the small cores, which repeat to
    four digits while the wall time swung up to five times under load; the wall time goes beside
    them as a note. The still floor-alone room read about twice HEAD's in all three readings, and
    the commit waits on that being mended or shown to be the split probes' own cost, the counts
    before and after in its body.
    The extra time was found in pass 5 alone, 1019.8 G instructions against HEAD's 343.8 G, from
    the mark's reads laying out the store's pools before the empty-entry test; moved past that test
    it read 367.2 G, all passes 770.2 G against 747.8 G, accepted on 2026-12-10 as the split probes'
    own cost of one layout for each way of a standing entry, the light hashed identical frame by
    frame against the tree's kernel before the commit.
    The whole tests read, in user-space instructions at HEAD, in the tree and with the mend, the
    floor-alone room 798.4, 1472.9 and 822.1 G, the room with its lid 1156.4, 1505.3 and 1181.0 G,
    and the thin wall 982.6, 1152.9 and 1011.5 G, 3.0, 2.1 and 2.9% over HEAD; all 48 of the
    closing room's per-frame hashes matched the tree's kernel over both configurations.

    On 2026-12-06 taken first after item 57. A sun stepped an hour forward or back in Sponza
    gathers the bounce over many frames with grain while it settles, where the view held still
    reads stable. The sun's step of an hour joins the ladder as the item's first scene beside the
    lamp switch and the closed room, read as the frames to settle and the grain at each frame under
    the kept mean, item 24's restart rule and the rule this item finds. The bar: the bounce within a
    20th of its settled light by frame 8 after the step with no grain past the settled view's own,
    the walk's 2% and the ladder kept; where the bar cannot be met the figures are recorded. The
    engine reads the same step at Sponza at the pin.

    On 2026-12-07 the first commit takes the drop with linear weights on a dropped way's frames
    until it holds 256 rays, read beside the kept mean, item 24's restart and item 26's drop. At
    frame 8 it reads 0.003 and 0.036 of the settled light after the sun stepped back and forward
    against 0.009 and 0.050 under the drop alone, and 0.059, 0.097 and 0.194 with the lamp switched
    on, off and the room closed against 0.093, 0.130 and 0.209, and a scene with no change reads the
    same to the bit. The sun's step meets the 20th; its grain at frame 8, 0.024 and 0.042 against
    the settled view's 0.0008, and the lamp and the closed room miss the bar and are recorded. A way
    whose hits read a probe that restarted follows in the second commit.

    On 2026-12-08 the engine's suite at 3e844aa on the development device, in three runs each
    alternating with 040c942, fails two cases that pass there. A lamp carried away leaves 6.38,
    5.11, 4.29, 3.79 and 3.40 at frames 0 to 4 and 1.74 by frame 12 against 5.21, 4.00, 3.30, 2.91,
    2.60 and 1.37, read against its own frame 90, so frame 4 holds 0.532 of frame 0 against a
    bound of half. Read against a run whose lamp stands in the new place from the start, at that
    run's frame 90, frame 4 holds 0.762 of frame 0 at 3e844aa and 0.849 at 040c942, the order
    leaving 3.28 to 4.50 less light at every frame, and the carried runs' own frame 90 still holds
    7.161 and 12.265 over it. Neither state is settled: a finest way takes about 0.3 to 1 ray a
    frame, so the case's 48 frames before the carry and the 138 of the run beside it fall well
    short of 256 rays, and under the order that run is itself weighted by its frames, so the two
    rules read against different references. A let-go way's first frame differs between the rules
    too, its rays bouncing off a store each rule built before the carry.

    A wall taken away from a glowing lamp strays 0.01015 against a bound of 0.01, 0.00967 at
    040c942. The rise is in the mean of the signed shares along the line, 0.01012 against 0.00960,
    their spread 0.00832 and 0.00839 and the grain over time near 0.0002; 3e844aa's shares lie
    0.0000 to 0.0012 above 040c942's point by point, the largest among the first seven points,
    nearest the wall. The wall's change box, grown by the field's cell and the crossing margin,
    reaches about 2.26 along the line, so the ways of the points nearest the wall are let go under
    both rules and take the same share; what differs there is their hits' reading of the store and
    the coarse ways not let go, and the mark reaches neither. The open line averages the 18th to
    33rd frames after the wall goes, its ways under 256 rays, so the order moves it as well as the
    frame the wall goes, toward the lower settled light; which of the two moved is not yet read.

    On 2026-12-09 the restart, a changed way's held count reset to 0 at frames 1 to H after its
    let-go, reads beside the order in the module's configuration: the lamp switched off settles at
    frame 22 under the order, 14 at H = 2 and 8 at H = 4, switched on at 10, 6 and 5, the grain
    within 0.006 of the order's at every frame, and the engine's measure at frame 4 over frame 0
    against the settled target reads 0.401, 0.286 and 0.259. The closed room's floor at frame 8
    reads 0.194, 0.185 and 0.183, 0.076 with the mark and 0.054 at H = 2 with the mark: the
    restart moves the lamp both ways and hardly the room, the mark the room and not the lamp, and
    the two add. They go in one commit, H as large as its committed bits hold, 3 unless it reads
    worse than 2 at a frame by more than the settled grain of 0.003; the lamp switched on reads
    0.012 and 0.015 at frame 48 under H = 2 and 4 against the order's 0.008 and is read to frame
    96.

    The engine's reads of the same day: a run whose lamp stands in the new place from frame 0
    still brightens at frame 1024 under both rules, its frame 512 under it by 1.216 at 3e844aa and
    2.284 at 040c942, and 3e844aa's light lies over 040c942's by 5.955 at frame 90, 4.309 at 512
    and 3.241 at 1024, so the rules do not meet by frame 1024 and no settled image serves both.
    Against that run at the same count of frames, the lamp's first place the only difference, a
    run settled 512 frames before the carry holds 11.15 over it at the carry, 4.14 at frame 128,
    3.65 at 256 and 3.03 at 512 at 3e844aa, and 13.96, 8.04, 7.32 and 6.29 at 040c942: from frame
    128 the order leaves about half the old light, and under both a tail falls about a quarter
    over frames 128 to 512, the slow refresh the restart and the mark are for. In the glow case the
    opened line is the same at both commits within 0.00004, and the open line is 0.00048 lower at
    3e844aa at all 31 points, settled by frame 99 where 040c942's still falls to frame 114; the
    rise is the reference's, and against a settled open line the opened one strays about 0.0101
    under both rules.

    Each case reads against a twin, the same scene with the end state from frame 0, at the same
    count of frames: the lamp's left at a frame is its positive excess over the twin's light at
    that frame, and the opened line at frame 82 reads against the twin's line at frame 82. A rule's
    pace of settling then falls out of both sides and the measure is the old state's remainder
    alone. The bounds stay as written, the lamp's left at frame 4 under half its left at frame 0
    and the strays under 0.01; the engine reads both cases so, with the lamp's left at frame 90,
    at the combined commit, and the pin follows those figures.

    Read against the twins at the two earlier commits, the lamp at High holds 15.32 over its twin
    at the carry, 12.21 at frame 4 and 7.16 at frame 90 at 3e844aa, and 18.64, 16.28 and 12.27 at
    040c942, its left at frame 4 0.80 and 0.87 of its left at frame 0 against the bound's 0.5, so
    both fail, and Low at 040c942 fails too. The opened line strays 0.010098 at 3e844aa, over the
    bound by 0.0001, and 0.009997 at 040c942, under it by 0.000003, the lamp's placement reads
    passing at both. With the device's rays off, the field march the macOS job runs, the opened
    line strays 0.006720 and 0.006715 and the placement reads pass. The reads repeat to the bit on
    the device, and they are what the combined commit is read against.

    Read by the host on 2026-12-10 at `ec9ca86`, whose let-go takes each of the two frames after a
    change alone. The lamp case's left at frame 90 stays at 3 to 4 against twins settled 300 and 900
    frames longer, 3.916 and 3.003 with rays and 3.449 and 2.693 without, the base's twin itself
    still rising about 0.1 over 90 frames at 900 extra. With no order weighting under the restart's
    mark (A) it leaves 0.304 and 0.123 with rays and 0.218 and 0.126 without; with a let-go frame
    bringing no light as well (B), or B's drop under the let-go's rule (C), the held first frame
    fails, lacking 82.8 at frame 0. The next change is A bounded: the mark's bit clears after a fixed
    count of frames, read and not guessed, the first frame after a change keeps what it holds, and
    the tail kept from before the change is cleared. It is read on the lamp case at frames 0, 4, 30
    and 90 against a twin settled 900 frames longer, left[4] under half of left[0] and frame 90's
    left under 0.5, the opened line's stray under 0.01, the sun stepped an hour each way and the
    glow and the ladder held. Taken after item 58's cut 4 and before its next cut.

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

56. **A part's start held to its point's height off the surface.** Written on 2026-12-06 from item
    55's reading. `splitPartStart` raises a start that sinks toward its point's surface back to the
    point's height, but lets a start whose probe's place stands in front of the surface rise off
    it, so a wall's light hangs on which side of it the probe's place falls. On item 51's scene the
    down-z wall's cascade 2 parts start 0.14 to 0.22 off the wall and read 0.799, 0.611 and 0.650 of
    the trace by thirds, against the up-z wall's 1.073, 0.825 and 0.768. The move along the wall
    alone reads within 0.003 of the kept start, and the rise alone carries the gap. The start is held
    to its point's height on either side for every cascade above the finest, its move along the
    surface's plane kept, in one commit. The bar: the mirrored walls within 0.03 of each other at
    every third with the room moved by 0, an eighth, a quarter and a half along z; the ladder's mean
    and worst at both configurations no further from the trace than at `fe9b68d`; the thin wall's
    and the closed box's leak readings held; the corridor walk's step beside. Where the plane form
    reads further from the trace than the kept start by more than a draw's 0.02 on any of those, the
    kept start is taken instead, with both forms' figures in the reply. The shortfall both walls
    keep over the far two thirds, 0.77 to 0.82 of the trace with the starts kept, is read after the
    mend by cascade, figures before any shape. After item 57.

    Decided on 2026-12-06 from the first figures. One draw's walls stand up to 0.057 apart under the
    plane start and 0.071 under the kept start at 256 frames, wider than the bar, so the walls bar is
    read as the mean of four draws at 256 frames, within 0.03 at every third and every move, each
    form's spread from draw to draw beside it. The 64-frame figures stand beside; an up wall still
    brighter at 64 frames over the four draws goes to item 38 with its figures. The form is not
    chosen by one draw. The plane start is taken, its walls agreeing at every move; the kept start is
    taken instead only where the plane start's ladder rows, the open floor (0.685 against the base's
    0.712) or the thin wall's leak (0.07002 against 0.06370 at `fe9b68d`) read further from the trace
    than at `fe9b68d` by more than a second draw's spread, which stands for the draw's 0.02 above.
    The far thirds' shortfall, 0.75 to 0.84 of the trace under both forms, is the reading after the
    mend and does not choose the form. Item 57 is committed first, and this item's chosen form is
    read on top of it, its ladder at its own tree. This item adds the line test's case at an eighth,
    left out at item 57, with the test's rule read again against the walls bar.

    Read on 2026-12-06 over four draws (the seen points' indices rotated by 0, 37, 101 and 211) at
    256 frames, with item 57's rule. The plane start's walls stand within 0.03 at every third and
    move but the first third at a quarter (0.031) and a half (0.034); those misses lie inside the
    four-draw mean's own error, about 0.009 at the smallest spread from draw to draw (0.026), so the
    plane start meets the walls bar. The kept start misses it by 0.016 (0.046 at an eighth's second
    third), and reads further from the trace than the plane start at the lintel (0.088 worst), so it
    is no longer the fallback. The up wall's lead at the moved places, 0.02 to 0.034 over the first
    two thirds at 256 frames and 0.027 to 0.075 at 64, goes to item 38 with its figures. The
    ladder's bar stands as written. Its rays take no draw, so its second draw is the seen points'
    indices rotated by 37: the plane start and the base, each with item 57's rule, at 0 and 37, read
    after item 57's commit. Each plane row is read against item 57's commit at the same rotation,
    the two rotations' difference as its spread. On one draw without item 57's rule the plane start
    reads further from the trace than at `fe9b68d` at the closed box (0.284 and 0.329 against 0.260
    and 0.305 in the module), the held-out points (0.025 and 0.032 against 0.006 and 0.012), the room
    with a door, the lintel and the thin wall's leak, and nearer on the floor past the thin wall
    (0.089 against 0.212). A row still further by more than its spread holds the commit, and that
    row is read by cascade, the closed box and the held-out points first, with its cause named
    before any shape.

57. **The line steps again with the room moved along z.** Written on 2026-12-06 from item 55's
    reading. With item 51's mend in place, the down-z wall's line steps by 0.121 at its steepest
    unmoved, 0.379 moved a quarter (0.358 on another draw) and 0.199 moved a half, where the up-z
    wall reads 0.105 to 0.129 at every move. Moved a half, the points' cascade 1 cell is odd, the
    probe at half that cell lies in cascade 2's layer behind the face, and its lenders in that layer
    lie along ways of the +z half, which hold no ray of points facing down z, while the layer in
    front holds no points; so that probe lends alone, as at item 51's tie, and the merge without its
    share reads 0.097. Moved a quarter, the finest cell is odd as well, and the share off reads
    0.216, the rest unread. Item 51 mends the tie alone, where the way toward the probe lies on the
    seam; the fault is the wider one of a lender whose way toward a probe lies in a half its points
    send no rays into. The quarter's rest is read first, then one rule for the share is named that
    holds at every move. The bar: the down-z wall's steepest step within 0.03 of the up-z wall's at
    0, an eighth, a quarter and a half, at 64 and 256 frames and on a second draw; the line test
    gaining the moves as cases; the ladder no further from the trace than at `fe9b68d`. One commit,
    figures before any shape. Before item 56, and then 49, 38, 39, 35, 31 and 10 as before.

    Decided on 2026-12-06 from the quarter's reading. Its rest is the gap's march, 0.216 with the
    share off and 0.109 with the march off. The rule proposed in the reply is taken: a lender whose
    way toward a probe lies in a half the probe's own rays never reach is weighed as one in the
    probe's own layer of cells, its share read along the way flattened onto the seam and its gap
    marched with no rise. At the base it brings the quarter from 0.379 to 0.109 and the half from
    0.199 to 0.108, every other reading the same to the bit. The bar is the one proposed beside it:
    the down-z wall's steepest step within 0.022 of the up-z wall's at all four moves, at 64 and 256
    frames, on two draws, under the base, the plane start and the kept start; the line test gaining
    the moves as cases; the ladder no further from the trace than at `fe9b68d`. Its ladder is read
    once item 56's current rows end, and it is committed before item 56.

    Corrected on 2026-12-06 from two draws. The base start's figure came from one draw. Under the
    base start the rule changes nothing at no move or an eighth, whose steps stand as at `fe9b68d`
    (0.024 apart at no move on a second draw at 64 frames; the line test's scene 0.140 against 0.116
    and 0.142 against 0.096). Those steps are the start's rise, which item 56 mends. This item's bar
    under the base start is therefore 0.022 at a quarter and a half (within 0.018 on both draws), no
    move and an eighth the same to the bit as at `fe9b68d`; under the plane and kept starts 0.022 at
    all four moves. The line test is committed here with three cases: no move, a quarter and a half,
    the last two failing without the rule (0.374 and 0.196). The eighth's case passes the test's rule
    by 0.002 under the base start, too close to hold across devices, so it is left out of the tree,
    with no skip, and item 56 adds it with its mend, the test's rule read again against the walls bar
    once the chosen start's figures stand.

    Held on 2026-12-06 at 23:30 by its ladder (6 h 59 m on sixteen cores), the suite at 266 of 268
    with the two held skips and the store and line tests at 19 of 19. Against `fe9b68d` the standing
    reads 0.057 and 0.305 in the module and 0.068 and 0.444 in the engine against 0.056, 0.305, 0.067
    and 0.444, the thin wall's leak 0.06371 and 0.05834 against 0.06370 and 0.05809, the closed box
    and the floor past the thin wall held. Two parts move: the held-out room's pillar reads 1.033
    and 1.023 against 0.999 and 0.991, the held-out points 0.014 and 0.033 in the module and 0.010
    and 0.023 in the engine against 0.006, 0.012, 0.006 and 0.009, and the lintel's deepest part
    1.043 against 1.034 at both configurations, its worst 0.042 against 0.034 and 0.033. The ladder
    takes no draw, so these are moves and hold the commit. The cause is read first, on those two
    scenes alone, by cascade and with the rule's level share and its flattened gap apart, beside the
    tie at `fe9b68d`. A shape is taken where it keeps the line bar and brings the pillar and the
    lintel within 0.003 of `fe9b68d`, read on those two scenes, the closed box and the thin wall
    first and the whole ladder once on the shape committed. Item 31 waits behind it.

58. **The passes' cost brought as low as it goes, the readings held.** Written on 2026-12-06 from
    the direction of that evening. The kernels this module owns take 27.2 to 30.0 ms of the
    engine's frame at its three Sponza views at 800 by 450, 9.1 to 10.2 ms of it the trace, with
    785 MB for the store. The engine's item 339 reads each pass's time at the pin after item 31; this item takes
    the largest first, each cut one commit with the CPU kernel's results unchanged to the bit or the
    ladder no further from the trace, the walk's step under 2%, the engine's times before and after
    beside it and the store's memory with them. The published method's 8.6 ms for its Sponza stands
    as a known point, not a bound. After item 31.

    Added on 2026-12-06 at 22:0x from the engine's first table, its `875dde5b` at the pin `fe9b68d`
    (its reply 204 and the global illumination document). At 1920 by 1080 at `High` with the
    device's rays on, the split's passes take 90.1 to 95.4 ms of a frame of 94.2 to 101.7 ms, the
    trace 51.6 to 56.0 ms of that, its rays 4.5 to 5.8 ms and the light at its hits 47.1 to 50.5 ms,
    the gather 21.2 to 26.1 ms and the merge 5.6 to 7.2 ms. In single runs taken for the order of
    the cuts and not as readings, the trace reads 8.7 to 10.3 ms with `splitHitLight` left out of
    each hit against 49.1 to 56.3 ms whole, 40.3 to 47.5 ms with `askHitProbe` left out and 47.6 to
    52.1 ms with `splitProbeSight` left out, every probe seen whole. A part left out can read more
    than the code it runs, the kernel being built without it, and no two add to the whole. These
    three are this module's, in `rc_split.slang`, so the store's probes' light read at a hit is this
    item's first part, its cost read in the kernel as built before any change to what it computes.
    The engine cuts its own parts of the hit's light under its item 339. Still after item 31.

    Added on 2026-12-06 at 23:15 from the engine's single runs after its first cut, `85b0e8c1`,
    at 1920 by 1080 at `High`, view 1, the door and the gallery in turn, each batch with a base run
    first and last, the base moving up to 4.7 ms within one batch. The trace reads 43.4, 42.3 and
    39.3 ms, of which this module's light read at a hit, `splitHitLight` with `askHitProbe`, takes
    34.6, 34.4 and 31.9 ms (the trace 8.8, 7.9 and 7.3 ms without it) and the engine's own light at
    the hit 5.0, 4.5 and 4.4 ms. The gather reads 26.5, 21.0 and 23.5 ms, of which the reads of
    the merged ways in `splitProbeLight` take about 21.4, 16.5 and 19.5 ms (the gather 5.2, 5.0 and
    4.5 ms without them); with `splitProbeMeanLight`'s read of the finest level's own ways in their
    place the gather is 10.0, 8.0 and 8.7 ms, a figure of the read's cost only, since those ways
    hold none of the far light the merge brings. The engine's parts left in its split passes are
    each about 5 ms or under, within the base's drift, so the engine holds its cuts after the first
    and reads its table again at the pins of items 57 and 31. These two reads of the store, at the
    hit and at the gather, are this item's first part, about 56 of the 70 ms the two passes take.
    Still after item 31.

    Added on 2026-12-07 from the engine's table at the pin `040c942`, its `18c8db6c` (its reply
    206). At 1920 by 1080 at `High` the split's passes take 78.4 to 83.9 ms of a frame of 82.4 to
    90.4 ms, the trace 39.4 to 43.7 ms and the merge 6.5 to 8.5 ms. In four back-to-back batches
    against `fe9b68d`, item 57's merge takes 0.79, 0.90 and 1.11 ms more at view 1, the door and
    the gallery, and the frame 0.85, 1.14 and 1.24 ms more, the trace, the seeds and the engine's
    passes holding within 0.08 ms. That millisecond of the merge is read under this item beside the
    two reads of the store. Still after item 31.

    Added on 2026-12-10 from the host's timing-only readings at `93d391e`, view 1, the door and the
    gallery, two rounds under the exclusive lock, half the spread at most 0.24 ms a pass. The trace
    reads 41.68, 39.98 and 36.77 ms. With `splitHitLight` returning before its finds it reads 8.60,
    7.36 and 6.85; with the eight finds kept 8.96, 7.58 and 7.35, the finds 0.21 to 0.50 ms; with
    the hit's ask kept as well 10.09, 8.54 and 8.35, the ask about 1 ms. The reads after them,
    `splitShareToward` and `splitProbeMeanLight`'s loop over the finest level's 32 ways, about 16
    reads a probe and 128 a hit, take 31.59, 31.44 and 28.42 ms, 76 to 79 percent of the trace.
    With `splitProbeSight` returning 1 the gather reads 0.66 to 1.05 ms less and the four passes
    that march it 4.31 to 6.64 ms less in all. So a table of the 160 way directions, at most the
    finds' 0.5 ms, is not taken, and the sight's marches wait behind the next cut. The next cut is
    a table a probe of the finest level's mean light facing a set of normals, built once a frame
    for the probes whose ways changed and read at a hit in one to four values a probe in place of
    the 32-way loop, the hit's reads cut by at least three quarters. It is not bit-identical: it
    is read on the ladder's scenes against the loop, each scene's mean and largest difference of
    the bounce at a hit recorded, the order test and the lamp case held, a host's cases within
    their bounds unwidened, a sheet of the bounce at the three views with the loop, with the table
    and their difference, the table's bytes beside the store's 787,974,708 and the host's timing
    at the three views in two rounds. Cut 4, the loop reordered, reorders reads this cut removes,
    so its patch is kept unbuilt and taken only if the table fails its bounds. Item 31's bounded
    change comes first, then this cut, then item 59.

59. **The store's kept light reads far from the origin as at it.** Written on 2026-12-10 from a
    host's room with a mirror, a probe and soft shadows, read at the origin and at places from 4096
    to past a million along x and z. With the lamp held, the room past a million reads 63 and 59
    pixels past 1 against the room at the origin on a hardware device at `ec9ca86`, and 77 and 77 at
    `040c942`, about 35 of them flat on the lit floor in one cluster where the back wall meets the
    floor beside a box and a few on the wall; at 73728 it reads six, all at edges. The let-go of
    `ec9ca86` carries twelve of that cluster into the two frames after a lamp's move, where the whole
    relight before carried none, and a host's case past a million fails on a device whose rounding
    differs. Past a million a float's step is an eighth, half the finest probes' spacing. The item
    reads where the kernels' places round, the probes' corners and the fixed grids' keys, the points
    the gather reads from, and the rays' starts and hits, each read as an offset from a place the
    plan keeps in doubles near the eye, against the same room at the origin. It mends them so the
    held and the let-go frames read past a million as at the origin within the host's bound of 16
    pixels past 1, the order test and the ladder held to the bit at the origin. Taken after item 58;
    the host holds its two places past a million until it closes.

## Verdicts

Verdicts 1 to 6 are settled and stand in REVIEW-ARCHIVE.md under Verdicts settled.

## Decisions

Decisions 1 to 5 stand in REVIEW-ARCHIVE.md under Decisions; the last five follow.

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

## Replies

The replies of items 19 and 20 and verdict 3's three cuts stand in REVIEW-ARCHIVE.md under Replies archived.

Replies of the items done up to 18 and of items 50, 51, 53, 54 and 55 stand in REVIEW-ARCHIVE.md under Replies archived.

Item 34's third commit, the finest probes keeping their merged light at cascade 1's angular
resolution, in the commit carrying this line, the item left open on the two remainders below. A way
of the finest keeps its merged light along each of the four ways of cascade 1 within it
(`splitMergedWays`, `splitChildWay`), each its own light and, by the share it lets through, the
light above along that way alone, the mean over the four where no probe above lends along it
(`mergeSplitCascade`, `keepSplitFinestMerged`), and the gather weighs each of the 128 by the cosine
at its middle (`splitProbeLight`). The merged light lies past the own light, the finest's first
(`splitMergedFirst`), so a host on the least device binds the light in three buffers, the own light,
the finest's merged and the coarse merged, at the default shape of 16,384 slots 130,367,488,
33,554,432 and 121,978,880 bytes against the bound of 2^27, the merged light in one 155,533,312, and
the layout test checks each binding and each half of the sums against the bound (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~SplitStoreTests`). `SplitStoreShape.Bytes` gives
461.9 MiB at 16,384 slots against 437.9 at `600c3cf`, and by readings not committed 885.9 against
837.9 at 32,768 and 279.4 against 267.4 at 8,192, a finest probe 3,328 bytes against 1,792. The
gather takes 5.3 against 2.7 microseconds a point at the module's configuration and 4.8 against 1.6
at an engine's, by readings not committed in the scratch tree of the shape, the frames unmoved.

What a host follows, each a hand change in both engines. In Slang `splitMergedWays(cascade)` gives a
probe's merged ways, cascade 1's 128 at the finest and its own above, `splitMergedFirst(shape,
cascade)` the first float4 of a cascade's merged light past the own, `splitLightAt(shape, entry,
way, true)` at the finest takes a way of cascade 1, and `splitLights` gives the own and the merged
where it gave twice the own. `IStoreLight`'s comment names the three buffers, split where
`splitLightFirst` over every cascade ends and where `splitMergedFirst` at cascade 1 ends past it. In
C# `SplitStoreShape.MergedWays(cascade)`, `FinestMergedLights`, `CoarseMergedLights` and
`MergedLights` are new, and `Lights` is `OwnLights` and `MergedLights` where it was twice
`OwnLights`. `mergeSplitCascade` is dispatched over each cascade's own ways as before
(`CascadeLights`), a thread of the finest keeping four. 3DEngine's `GpuSplitStore.Bytes` sizes the
merged buffer as the own light, 16 bytes a float4 of `OwnLights`, and changes to `MergedLights`, or
to `FinestMergedLights` and `CoarseMergedLights` in two buffers, and `StoreLightHalves` in
`gi_split_store.slang`, which splits at the own light alone, gains the second bound,
`splitMergedFirst(shape, 1)` past `first`, and a third buffer, since the merged light in one passes
2^27 at the default shape it binds. BevyCSharp's `SplitLight` in `gi_split.slang` changes alike,
with its merged light sized by `MergedLights`.

A mesh trace's start is the module's convention as the field's march's is, both in
`IRayHits.offFace`'s comment, so both hosts read one rule. The field's march starts at the seat a
thousandth of a unit off the face (`SplitSeat`) and reads the face within its band as no hit, and a
host tracing its meshes skips the primitive the ray leaves and starts the trace `MarchHit` of the
field's cell at the origin along the way, the band the march reads a face within.

The lamp's edge tests stand in a class of their own nested in `ProbeMergeTests`
(`ProbeMergeTests.LampsEdge`), which xunit runs beside the chain. Fed by every face the point warms
192 frames in the build's run and reads 0.964 and 0.893 of its trace, inside the eighth, the
engine's margin 0.018 against its largest swing of 0.010 over 16 frames, and 0.959 and 0.900 under
the ladder's warm (`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~LampsEdge`). By
readings not committed an engine's configuration reads it 0.857 at a warm of 16 frames, 0.884 at 96,
0.886 at 128, 0.893 at 192, 0.900 at 256 and 0.912 at 384, and the module's 0.94 to 0.97 at each.
Fed by its own rays alone it reads 1.182 and 1.192 against the twentieth and is held under a skip
naming its cause, the light the point's own rays leave in the store, the item's first remainder. In
the suite the class ran 5.8 minutes beside the chain, and the Linux job's wall is read on the
commit's run.

The court's sun stepped given the spreads alone moves into a test of its own, held under a skip
naming the cause, its bound at 0.7 as it stands (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~The_Sun_Stepped`, the hold lifted), the item's
second remainder, and the switched lamp's other cases pass in their test. By readings not committed
the court's points' 90th part at frames 0, 4, 8, 12 and 16 reads 0.679, 0.625, 0.549, 0.487 and
0.450 at `600c3cf`, 0.670, 0.624, 0.571, 0.542 and 0.498 on the shape, and 0.680, 0.626, 0.550,
0.491 and 0.451 on the shape with each child way keeping the mean over the four. The lit points take
about none of their light from the finest's own, 0.043 to 0.047 from cascade 1 and 0.953 to 0.957
from above, so the lag is the light above along one child way still behind the step where the mean
blended it with three others, not a stale way, and nothing is mended.

LADDER.md, written with the commit in 3.7 hours on twelve cores (`RC_LADDER=.github/LADDER.md dotnet
test RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`), reads the split store 0.058
from its trace on the mean and 0.361 at worst at the module's configuration and 0.065 and 0.452 at
an engine's, against 0.078 and 0.432 and 0.088 and 0.588 at `600c3cf` and the dense grid's 0.093 and
0.332 and 0.116 and 0.719, its leak 0.182 and 0.164 against 0.205 and 0.183, and its held out room
0.009 and 0.025 and 0.013 and 0.028 against 0.023 and 0.041 and 0.030 and 0.044. The court's high
wall reads 0.946 and 0.942 against 0.796 and 0.791, the closed box's walls 0.697 and 0.701 against
0.649 and 0.657, the floor past the thin wall 0.802 and 0.636 against 0.735 and 0.555 and the long
hall by the opening 1.038 and 1.030 against 1.063 and 1.056, while the lamp wall's top left reads
1.100 and 1.100 against 1.087 and 1.082, the lintel's deepest part 1.023 and 1.023 against 0.997 and
0.996 and the vestibule's ceiling 1.047 and 1.037 against 1.038 and 1.030. The dark room leaks
nothing, and the walk at an engine's configuration swings 0.024 and 0.015 and steps 0.011 and 0.004
against 0.026, 0.017, 0.010 and 0.004. The README's figures of the ladder's split rows, the thin
wall's shadow, the switched lamp's cases and the surface turned into view are this LADDER.md's and
the build's runs', and the merge's paragraph and the store's sizes and bindings follow the shape.
With the build clean under warnings as errors the suite passed 251 of 253 and skipped the two held
tests in 29 minutes on sixteen cores beside the ladder (`taskset -c 12-27 dotnet test
RadianceCascades.Tests`).

Item 57, in the commit carrying this line. A probe above in another layer of cells along a way that
holds no ray of the probe's own is read as one in the probe's own layer, its share along the way
level with the probe and its gap marched with no rise along z, where the probe's way straight along
z toward that layer holds no ray and its way straight along z away from it holds rays
(`splitAboveLight`, and the merge's CPU rule in `MergedBy`). The test of those two ways reads at the
probe the rule's premise, a face looking along z, whose points send no ray into the half behind it.
Read without that test the rule moved the held-out room's pillar and the lintel. By readings not
committed at the module's configuration, the pillar's move, 1.033 against 0.999, came from the
finest alone, 0.999 with the rule at each of cascades 1 to 4 alone, and from the level share, 1.033
with the gap keeping its rise. A probe above straight along z from a point facing -x, read level,
lies within the slack of the probe's place and lends all of its light. With the rule narrowed
instead to probes whose way mirrored across z holds rays, the lintel's deepest part, read with each
round's store lit by a chain of stores under the other rule, took 0.005 from the gather's merge, at
the probes of its points facing -x, whose ways grazing their face hold a ray in one half by chance,
and 0.003 from the bounce. With the test of the two ways along z the pillar reads 0.999, the gather
alone 1.035 and the bounce alone 1.037, the bounce's 0.003 coming from probes whose two ways along z
mark the side walls at z of -3.5 and 3.5, which face along z, so the premise holds there. The
merge's CPU test agrees with the kernel within 0.000000 and reads 0.267 apart with the test of the
two ways left out of its rule (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Split_Merge_Takes_Each_Way`).

The line test, a class of its own, reads the wall facing down z 0.140, 0.118 and 0.118 at its
steepest at no move, a quarter and a half against 0.116, 0.104 and 0.114 on the mirrored wall
(`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~A_Line_Of_Light`), the last two
failing without the rule (0.374 and 0.196). By readings not committed on two draws at 64 frames, the
down wall's steepest step lies within 0.018 of the up wall's at a quarter and a half, and at no move
and an eighth reads the same to the bit as at `fe9b68d`.

LADDER.md, written with the commit in 3 h 21 m on sixteen cores (`RC_LADDER=.github/LADDER.md dotnet
test RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`), reads the split store 0.056
and 0.305 at the module's configuration and 0.068 and 0.444 at an engine's against 0.056, 0.305,
0.067 and 0.444 at `fe9b68d`, the thin wall's leak 0.06371 and 0.05809 against 0.06370 and 0.05809,
and the held-out points 0.006 and 0.012 and 0.006 and 0.010 against 0.006, 0.012, 0.006 and 0.009,
where the rule read without the test of the two ways along z read 0.014, 0.033, 0.010 and 0.023. The
held-out room's pillar reads 0.999 and 0.991, as at `fe9b68d`. Every part of every scene lies within
0.003 of `fe9b68d` but the lintel's deepest part at the module's configuration, 1.038 against 1.034,
which reads 1.037 against 1.034 at an engine's, the lintel's worst 0.037 at both against 0.034 and
0.033. For the lintel's carry-over, item 25, that part moves by the bounce off the side walls, where
the premise holds. The walk at an engine's configuration swings 0.022 and 0.015 and steps 0.011 and
0.004 at worst and at the 99th part, the same as at `f6878cc`, its worst step under its bound of
0.012 (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Corridors_Fixed_Point_Moves_Between_Steps_Of_The_Eye_On_The_Split_Probes`). The
README's merge paragraph carries the rule, and its figures of the ladder's split rows are this
LADDER.md's. With the build clean under warnings as errors the suite passed 266 of 268 and skipped
the two held tests in 44 minutes on eight cores beside the ladder (`taskset -c 16-23 dotnet test
RadianceCascades.Tests`).

**Verdict 5.** In the commit carrying this line the line's three cases read 32 frames in the push
suite and 64 where RC_LADDER is set, and the long tests of the probe merge's tail run in nested
classes of their own beside each other, no bar moved and the job's limit as it was. At 32 frames the
wall facing down z steps 0.135, 0.118 and 0.118 at no move, a quarter and a half against 0.119,
0.096 and 0.112 on the mirrored wall, in 37 seconds a case within the suite's run against 62 to 83
at 64 frames, and by readings not committed 0.416 at no move without both halves read and 0.372 and
0.195 moved without the level rule, against bounds of 0.179, 0.143 and 0.168. The classes are the
walk on the split probes with the turned surface (`ProbeMergeTests.MovingEye`), the still lamp box
(`StillBox`), the eight cases of the room under the lintel (`Lintels`), the walk on the dense levels
(`DenseWalk`) and the lamp switched with the sun stepped (`Switches`). Alone on four pinned cores
the suite passes 266 of 268 with the two held tests skipped in 1,147 seconds against 1,509 at
e425012, 0.71 of a58ecae's 1,613 read beside e425012, its scope's memory at most 5,038 MB (`taskset
-c 0,2,4,6 dotnet test RadianceCascades.Tests`). The lamp's edge point runs from the start to 1,128
seconds and the merge's own class ends at 1,146, so the suite ends with them, and a cut past this
one shortens the lamp's edge point or the passes, item 58's work. The line's 32 frames alone moved
the suite little, 1,630 seconds against 1,631 at e425012 read side by side, since its cases ran
beside the merge's tail. The walk, the turned surface and the switch name their times within the
suite's run, 605, 274 and 197 seconds, each longer than alone since it runs beside the others.

Item 31's first commit, in the commit carrying this line, the item left open on its second commit,
which marks the ways whose hits read a probe that restarted. Given the boxes a change lights, a way
a box crosses lets its history go and weighs the frames after by their order until it holds 256
rays, a frame of c rays moving it by 2c over h + c, h the rays it holds with them, the count word's
highest bit marking it until then (`SplitChangedBit`). A way no box crosses keeps its light as at
`040c942`, and with no change the closed room lit by itself over 64 frames, its light, uints, sums
and gather, and the short walk at both configurations hash the same as at `040c942` by a scratch
test not committed. The store test fails without the weights, its way 1.1667 off the 17 over 3 it
holds, and passes in 16 seconds within the suite's run (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Split_Way_A_Change_Lets_Go`).

The court's sun stepped an hour reads the four rules side by side on copies of one store warmed 512
frames under the sun at 14, against targets each the mean of the last 16 of 640 frames of a store
under the sun at 13 and at 15, the warm-up and the targets made once for all four. At frame 8 the
worst part reads 0.003 and 0.036 by order, 0.009 and 0.050 under the drop alone, 0.101 and 0.373
under the restart on spreads and 0.124 and 0.445 keeping the history, by order within a 20th from
frames 2 and 5 and alone from frames 2 and 9. The grain at frame 8 reads 0.024 and 0.042 by order
and 0.022 and 0.051 alone. The test holds the 20th at frame 8 by order for both steps and the grain
there at 0.030 and 0.053, a quarter over its readings, which are the scratch reading's to the third
place (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Courts_Sun_Stepped`). At frame 48 the sun at 13 reads 0.015 by order against
0.009 alone, its floor, the worst part there, above its settled light from frame 9 by order and from
frame 16 alone, and the sun at 15 reads 0.021 against 0.029. At an engine's configuration, by
readings not committed, the steps read 0.004 and 0.036 at frame 8 by order with a grain of 0.024 and
0.042, within a 20th from frames 2 and 6, against 0.011 and 0.052 alone with 0.026 and 0.054, from
frames 3 and 9, 0.100 and 0.370 on spreads and 0.124 and 0.443 keeping the history. The lamp and the
closed room under the four rules, read the same way by readings not committed, stand in the README
beside the court. At frame 8 the lamp switched on reads 0.371, 0.283, 0.093 and 0.059 keeping the
history, on spreads, alone and by order, and switched off 0.387, 0.327, 0.130 and 0.097, and the
closed room's floor keeps 0.952, 0.801, 0.209 and 0.194 of its open light, and 0.779, 0.325, 0.159
and 0.150 at frame 48. Switches' bounds stand. Given the box the lamp lies within 0.05 from frame 2
both ways, 0.017 at frame 8, and the strip's 90th part steps from 0.753 to 0.116 by frame 16 against
0.066 alike, under its bound of 0.151, its mean over frames 11 to 24 0.099 against 0.086, 1.15
times, the square root of 4 over 3 that three quarters of the rays' worth gives on light standing
still.

The whole form takes 6,950 seconds on 16 cores, since a store lit by itself asks for every probe its
hits read, about five times a plain store's frame. A short form of 16 frames before and 40 after
took 307 seconds on four cores, past the minute, and its stores did not settle, the sun at 13
drifting 0.096 from its own target, so it gives no reading a bound could hold. No short form runs in
the push suite. The test runs only where RC_LADDER is set, in a class of its own
(`ProbeMergeTests.SunSteps`), and the push suite holds the rule by the store test and by Switches'
lamp and strip given the box, which run it. Alone on four pinned cores the suite passes 268 of 270
with the two held tests skipped in 1,181 seconds against 1,147 at `040c942`, the store test taking
16 of them, its scope's memory at most 8,672 MB against 5,038 with the nested classes starting in
another order, the switches, the still lamp box and the lamps' edge together at the start (`taskset
-c 0,2,4,6 dotnet test RadianceCascades.Tests`). The lamps' edge ends at 1,081 seconds and the probe
merge's own class at 1,179, so the suite ends with that class.

The grain's cause was read once as asked, by a reading not committed. The court standing still under
the sun at 14 with every way let go at frame 0 reads a grain of 0.096, 0.062, 0.036, 0.026, 0.017
and 0.009 at frames 1, 2, 4, 8, 16 and 48 by order, and 0.026 at frame 8 alike. The count's part at
frame 8 is then 0.026, all of the step's 0.024 under the sun at 13 and 0.6 of its 0.042 at 15, the
rest there, about 0.033 in quadrature, the step's own. The settled 0.0008 is a frame read against
the mean of its own store's last 16 frames, which share its rays, and the court kept at 256 rays a
way read against the target settled apart reads 0.003. The count's 0.026 is 8.7 times that, against
6.5 for three quarters of eight rays' worth against 256, the rest not split, and the still court's
grain falls by 1.4 and 1.5 a doubling of frames from 4 to 16, near the square root of 2 of a count
alone. More rays on a fresh way cut the grain where it is the count's, all of it under the sun at 13
and 0.6 of it at 15, by the square root of the rays' ratio.

The sheet of the worst part and the grain by frame under the four rules
(`2026-12-07-item-31-sun-step.webp`) and the court unfolded at frame 8 under the drop alone and by
order beside its settled light, with each less the settled light in red and blue at a quarter of its
mean (`2026-12-07-item-31-court-views.webp`), go in .github/assets/readings with their captions,
drawn by Tools' chart.py and sheet.py from the layouts the test writes where RC_PICTURES names a
folder. In the views the step to 15 leaves the floor and the north wall brighter than settled under
both rules, less so by order, and the step to 13 lies about as far from settled under both. Every
row LADDER.md holds reads the same as at `e425012` to the last digit at both configurations, the
file taking `040c942` as its tree in its two lines naming it, in 4 hours 29 minutes on twelve cores
(`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Ladder`). The whole walk moves 0.022 and 0.015 of its mean and steps 0.011
and 0.004 at worst and at the 99th part at an engine's configuration and 0.011, 0.006, 0.005 and
0.003 at the module's, as its rows hold (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter
FullyQualifiedName~A_Corridors_Fixed_Point_Moves_Between_Steps_Of_The_Eye_On_The_Split_Probes`).
With the build clean under warnings as errors the suite passed 268 of 270 and skipped the two held
tests in 57 minutes on eight of the slower cores beside the ladder (`taskset -c 16-23 dotnet test
RadianceCascades.Tests`).

**Verdict 6.** In the commit carrying this line `Slangc.Compile` waits ten minutes on a compile
before it ends it, its message naming that bound, and its comment says the bound ends a compiler
that hangs and stands far past a kernel's compile at full optimization on a runner's few cores
beside the suite's other tests. The build is clean under warnings as errors and the compile tests
pass 72 of 72 (`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~SlangTests`). The
commit carries the verdict and the reviewer's NORM.md.

**Verdict 6, its settled line.** In the commit carrying this line the build's job is bound at 90
minutes, and its comment says the bound ends a job whose restore, download of slangc or test hangs.

Item 58's first commit, in the commit carrying this line, the item left open on the gather and the
merge. A ray's hit finds each of the eight finest probes about its place once, for its read and its
ask together (`splitHitLight`, whose `asks` takes the place of a binding's call to `askHitProbe`
beside it), where it found them once for the read by share, once more for the read by weight alone
where that took none, and once more for the ask. The hit light reads the same to the bit, as do the
store's uints, light and sums and the gather, in five rooms of the CPU kernel. In the floor room lit
by itself a hit finds 1.95 of the eight standing and falls back to the read by weight alone at 3.6%
of hits, and the table probes a hit takes fall from 17.3 to 8.1 and its loads of the store from 56
to 42. Counted by the user-space instructions of four of the slower cores, pass by pass, the hit
light alone falls 3.3%, the hit light with its ask 7.1%, the seen points' rays 2.4% to 3.9% in three
of the rooms and 0.0% in the fourth, and the seeds' rays 0.7% to 1.0%, the whole of each test moving
less than 0.05%. The figures are by readings not committed, and the device's times decide.

Item 58's second commit, in the commit carrying this line, the item left open on the merge. The
gather takes each of the 128 merged ways' cosines once for the eight probes about a point, each
probe's light summed apart in the same order of its ways (`splitSeenLight`), and reads the probes by
their trilinear weights alone from the same sums, where it took each probe's 128 cosines apart and
read the eight once more where the point saw none of them. Every read is the same to the bit in the
same five rooms. Counted as above, the gather falls 31.8% by a wall of one cell at 3.74 standing
probes a point, 18.0% in the room whose passes' threads run in any order at 1.92, and 17.4% in the
floor room's reads, and rises 14.1% in the room its lid closes after it was seen open, whose points
each stand by one probe, since the gather there pays the 128 cosines and seven empty checks a way
where it paid the 128 cosines alone. The pass taking the seeds asked for, which reads no gather,
rises 13%, and the seen points' rays, the hit light and the seeds' rays 0.1% to 0.6%, with the same
results, put down to the CPU compiler's inlining of the table's find, which the gather calls at
eight more places. The figures are by readings not committed, and the device's times decide, with no
path of its own for a point by one probe before them.

The ladder's bound on its split loops, `d6090f0`, with the rows in the commit carrying this line.
Each round's store lets go of the one before it once it has gathered (`SplitRun.LetGoOfBefore`), so
a loop holds the two stores `SplitLoopBytes` counts, and the bound's test holds 14 loops of 28
threads within three quarters of 24 GiB and asserts that a store which has let go holds no array of
the one before it. Read under `systemd-run --user --scope -p MemoryMax=24G` on 28 threads, the
ladder ran its split loops 14 at once with 18,757,565,600 bytes free at 1,164,398,118 a loop, the
scope's `memory.peak` read 16,699 MB, and the run took 103 minutes. Every row of .github/LADDER.md
reads the same to the bit as the rows of `ec9ca86`, the cones' with them, and the store's size reads
504.8 MB where it read 502.9, for the marks of the light a change moved that `ec9ca86` added.
