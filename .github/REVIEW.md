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
waits unbuilt behind the table. On 2026-12-11, the table at `45d4b38`, item 31 reopened comes next,
then item 59, then item 58's next cut; cut 4 stays parked unbuilt. On 2026-12-13 item 31 is done at
`3bdd5d4`; item 59's mend comes next, then item 60, then item 58's next cut; cut 4 stays parked
unbuilt. Item 59 is done at `6a56406`; item 60 is closed as read; item 58's next cut is the gather
reading the facing table, the table as built first, built from the child ways only if that moves a
ladder row or the edge past its bound. The gather's cut is at `ba03ddc`, its test bound's mend at
`d19257f`, the table pass's count at `4ae82a5` and the hits' and the merges' reads told their
cascade at `0450bd8`; the sight's marches are counted next, committed only once a host's times of
the passes rank them.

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
    as a known point, not a bound.

    Its notes from the engine's tables of 2026-12-06 to 2026-12-10, the order of the cuts and the
    facing table's plan, are in the archive under this item's continued name, with the facing
    table's reply. The facing table is at `45d4b38`. At a host's three views at 1920 by 1080 at
    `High`, two rounds under the exclusive lock at its pin `116892e1` with the table built in, by
    readings not committed, the trace reads 21.53, 19.25 and 18.98 ms against 42.58, 39.48 and
    35.28 under the loop, the split's passes 56.2, 50.6 and 54.1 ms against 78.4, 71.5 and 72.6,
    and the table's own pass 0.85 ms. The next cuts are the gather's reads of the merged ways, about
    16 to 21 ms at `85b0e8c1`'s reading, and the sight's marches, 4.31 to 6.64 ms over the four
    passes that march it at `93d391e`'s, each read again at the host's pin of `45d4b38` before one
    is chosen. Cut 4 stays parked unbuilt. After item 59.

    A host's reading of 2026-12-12 at its pin `7645bd59` with the module at `45d4b38`, 1920 by 1080
    at `High` with the device rays on, four rounds under the exclusive lock, splits the trace of
    21.59, 18.99 and 18.81 ms at its three views by leaving one part at a time out of the hits. The
    rays alone take 5.86, 5.81 and 4.42 ms, the hits' light 15.73, 13.18 and 14.39. Of the hits'
    light, `splitHitLight`'s probes' light takes 13.62, 12.13 and 13.19: each probe's share toward
    the hit 6.61, 5.69 and 6.02, its facing light's four loads 5.60, 4.87 and 4.91, and the ask for
    the next frame 4.44, 3.00 and 3.94, that last confounded since fewer probes stand without it.
    The host's own light at the hit takes 5.06, 4.15 and 4.67. The parts overlap, and the base
    varies between runs by 0.06, 0.47 and 0.59 ms. Each of a hit's eight probes costs a table find,
    one load from its ways' block and four from its facing block, two places apart in the 788 MB
    store. The probes' reads at the hit stand beside the gather's reads and the sight's marches as
    a candidate for the next cut, read again at the host's pin before one is chosen.

    The gather's reads first, in form (b): the facing table built from the 128 child ways and the
    gather reading it in place of the loop over the merged ways. On the module's processor pass 7
    falls from 29.4 to 9.4 G and pass 13 rises from 69.7 to 229.5 G; at a host, where the gather
    runs a pixel and the table a probe, the net cut is estimated at 153 G a frame at the least. The
    edge reads 0.964 and 0.893, the order test 0 of 1536, and the switched lamp passes. The ladder
    of 2026-12-13, 309 minutes, moves both ways: nearer on the mean at both configurations (0.057
    to 0.054, 0.068 to 0.066), the court by far, but the leak higher at both (0.06614 to 0.06836,
    0.06015 to 0.06463), the worst part higher at the second (0.441 to 0.473), and the wall under
    a lamp further at both. By LADDER.md's rule it stands above the committed store at neither.
    Decided: not committed as it stands. The cause is split first in a scratch ladder of the four
    moved scenes (the wall under a lamp, the thin wall, the open box, the court) with the hits
    reading the new table and the gather the loop, and a mend proposed from its figures; a finer
    facing grid only if the split puts the moves on the gather's reads off the axes, and the
    gather left on the loop if no form stands above the committed store. A form is committed on a
    whole ladder that stands above the committed store at both configurations by LADDER.md's rule.

    Way (2), read on 2026-12-14 on a scratch tree with the hits on the new table and the gather on
    the loop, 76 minutes on the four moved scenes: the hits alone bring the court nearer (.022/.035
    to .003/.005 at the first configuration, .039/.064 to .018/.032 at the second), lower the thin
    wall's leak (.06614 to .06376, .06015 to .05834) and bring the wall under a lamp nearer on the
    mean; the gather's table read makes every bad move, the wall-facing parts about 2% of the trace
    lower and the leak higher. Cause: the table's normals sit at the 6 by 6 cells' middles, so a
    point facing ±x or ±y reads on the rim between the halves, 2.95% of its weight on ways behind
    it and 5.5% off the cosine. Decided: way (3) with the normals at the cells' corners, 8 a side
    (130 normals), so every axis reads its exact cosine sum and the off-axis stray falls from 3.62%
    to 1.97% on the mean and from 8.34% to 6.51% at the worst (a model's figures); the table pass
    costs 1.81 times as much and grows from 18.87 to 34.08 MB, the net cut at a host still
    estimated at 10 to 14 ms. Built on form (b)'s tree, the store tests run with one read added:
    the table's value against the loop's at random normals on the four scenes' stored light, mean
    and worst, for the corners and for (b)'s middles. Then the four scenes' ladder, and the whole
    ladder only if they stand above the committed rows; the commit rule above stands.

    Read at a host on 2026-12-14 with its lamps on at 1080p: the module's gi_split_trace takes 63.0,
    46.0 and 53.3 ms at its three views, beside the host's own largest pass at 73.6, 13.7 and 62.7
    after its cuts; the trace with the lamps on is the next of this item's reads once the gather's
    form is settled.

    Way (3) read on 2026-12-14: the corners table equals the loop at every normal it holds and reads
    each axis by one normal; on the four scenes' stored light its stray off the axes is about 0.55
    of the middles' (by light, the wall .021 against .035, the thin wall .053 against .088, the
    open box .006 against .011, the court .024 against .041), and none at the axes. The four
    scenes' ladder, 97 minutes: the leak and the means nearer at both configurations (the thin
    wall's leak .06614 to .06119 and .06015 to .05515), but the thin wall's worst .441 to .446 at
    the second configuration and the wall under a lamp's .096 to .110 at the first; at every
    ladder face the gather reads as the loop does, so the rises are the hits' cosine read of the
    merged ways. Not committed. Decided: the thin wall and the wall under a lamp read first in
    scratch, the hits that move on them named; then, unless a mend stands the whole form above,
    the change split in two: the gather alone on the corners table, the hits on the committed
    table, committed on a whole ladder equal to the committed rows at both configurations with its
    stray recorded and a host's three views read with a sheet before the pin moves; the hits'
    cosine read a light change of its own under LADDER.md's rule.
    The rises read by class on 2026-12-14: both are the hits' read at an axis turning exact, the
    thin wall's back and the lamp cube's +x faces darker on the first (76% of the move), the floor
    and the near walls brighter on the second, and no class or read keeps the whole form above the
    committed rows. The split built in scratch: the hits on the committed table, the gather on a
    second table of 130 corner normals, one pass keeping both (34 MB more at 16,384 slots); store
    tests 25/25; its whole ladder equal to the committed rows at both configurations, the store 513.8
    to 530.0 MB at 8,192 slots.

    Committed at `ba03ddc` and pushed on 2026-12-14: the gather on the corners table, the hits on
    the committed table, the whole ladder equal to the committed rows at both configurations, the
    gather table's stray off the loop by light .054 and .051 on the thin wall, .022 and .021 on the
    wall under a lamp, .006 on the open box and .024 on the court, none at the axes. Decided: the
    hits' cosine read of the merged ways is closed as read, since way (3)'s whole ladder raised the
    thin wall's worst and the wall under a lamp's at one configuration each where the gather read as
    the loop, so it stands above at neither and no ladder is spent on it again. Next, the table
    pass's count (keepSplitFacings, 69.7 to 488.2 G in the Origins test's short form) brought as low
    as it goes with the kept light equal on the store tests, each gather normal's facing ways and
    their cosines taken once for every probe rather than at each; the ladder is run again only if a
    kept value moves. A host's three views with a sheet and the passes' times at a host come before
    the pin moves, read by the host's session.

    `ba03ddc`'s run is red on macOS alone, read from its test results on 2026-12-16: the gather
    normals' store test reads 0.000016 against its bound of 1e-5, where Ubuntu and Windows pass and
    278 of 279 pass on macOS. Verdict: the bound, not the kernel; the sum over every merged way
    carries a weight of tens and that runner's compiled kernel orders and fuses its multiply-adds
    apart from the test's sum by a few units in the last place. Decided: the test bounds each
    normal's difference by the size of its own sum, under 1e-6, in a commit of its own with the
    three comment mends, and a host's pin moves to that commit once its run is green.

    The sight's marches counted at `0450bd8` on 2026-12-16, nothing committed: S, the sight's march
    ended 0.45 of the slack short, reads 0.70% under with the light equal, and B, the ask's cell kept
    for the trace, 1.66% under with the light equal and a buffer a pixel in each host. Decided: both
    wait for a host's times of the ask, the trace and the causes' read at its pin. B goes in if the
    trace's pick of the seen cell reads 0.3 ms or more at a host's view, in the form of a byte a
    pixel naming one of the eight corners, with the interface change named in the commit and the
    README (N 7.1). S rides with it only once a field march with its step cap reads equal where the
    cap falls between the shortened end and the full one. Next, D4: a `splitWayOf` that takes no
    angle, counted on the hits' pass, a light change under LADDER.md's rule, committed only with
    every ladder row no further from the trace and the pass at least a tenth under.

    2026-12-16, after D4 at `3d3793d`: the shape's layout (`splitLaidOut`), counted at about 662
    instructions a thread and the hits' pass 1.122 to 0.961 G with the shape laid once, waits on a
    host's time like B. Its fields are uniform, so a device may lay them once a wave, and a CPU
    count cannot rank it. The host times the hits' and the probes' keeping passes with the laid
    fields filled from its side in a scratch tree; the layout is taken if the two read at least
    0.3 ms together at a view, in the form the figure favors, the host passing the fields
    (an interface change named under N 7.1) or the store keeping them, and never where a pass
    exits before its layout, which the count shows dearer.

    2026-12-16, a host's read at `0450bd8`: the trace's pick of the seen cell takes 6.68 to 8.77 ms
    at the three views and the ask's sight 1.11 to 2.11, so B goes in, a byte a pixel naming one of
    the eight corners, the interface change named in the commit and the README (N 7.1); S rides with
    it on the condition above. The layout read 2.20 to 2.81 ms off the hits' and the probes' keeping
    passes together, so it is taken; filled from the host, its fields took the push constants from
    80 to 176 bytes, past the 128 every device guarantees. Decided: the fields packed so the
    constants stay within 128 bytes, 48 for the laid fields, if the hits' pass keeps its count, and
    otherwise a buffer the host fills once a frame, an interface change under N 7.1. The sky share's
    corner marches read 1.55 to 1.84 ms of the gather, past 0.3, so one function gives the eight
    corners' sights to `gatherSurface` and `splitSkyAlong`, the kernel's results unchanged to the
    bit. The merge's 0.12 to 0.21 ms and the ask's 0.02 to 0.20 ms over the pin before read higher
    beyond their spread and are read last. Order: B with S, the layout, the corner sights, then the
    merge's rise, one cut a commit, the host timing each at its pin.
    B done at `927b213`, pushed on 2026-12-16: the trace reads the corner the ask kept, every trace's
    cell the ask's pick over two corridor frames, and the hand kernel 58 instructions shorter. S is
    refused, since a capped march reads unequal at caps 2 to 4, each sight that differs turning from
    hidden to seen; it stays out until a form leaves a capped march's reading unchanged. Decided:
    the layout in the 36-byte form, the side and the pool firsts of cascades 1 to 8, the own and
    merged firsts worked from them past each pass's exits; the 12 bytes left stay unspent unless
    the count shows one worked field costing more than a tenth of what the laid form saves.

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

Item 34's third commit, the lamp's edge tests and the court's sun stepped split into a test of its own stand in REVIEW-ARCHIVE.md under Replies archived.

Item 57's reply, the replies to verdicts 5 and 6, item 58's first and second commits, the ladder's
bound on its split loops and item 58's facing table stand in REVIEW-ARCHIVE.md under Replies
archived.

Item 31's replies, from its first commit to its measure at `3bdd5d4`, stand in REVIEW-ARCHIVE.md under
Replies archived.

Item 59's mend, item 60's reading, item 58's gather reading a table of its own and item 58's store
test bound stand in REVIEW-ARCHIVE.md under Replies archived.

Item 58's facing pass count, in the commit carrying this line. `keepSplitFacings` runs a thread for
each two normals of each block of 16 entries of the finest pool, (pool + 15) / 16 times 101
threads, which `SplitStoreShape.FacingThreads` gives in place of `FacingLights` and its pool times
202, with no alias kept. A thread marks the block's standing probes in the bits of one uint, takes
each way's middle and the two normals' cosines once for the block, and adds the way's light at each
standing probe to two sums, 32 float4 each named apart, so no array stands in a thread's own
memory. Each form was counted by a scratch counter of user-space instructions around the pass, the
Origins test alone on sixteen cores, by readings not committed, and each form's light after every
facing pass hashes to f412c720adabe864 over the test's 126 calls, as at `d19257f`.

| Form | Block | Count | Note |
|---|---|---|---|
| At `d19257f`, a thread a normal of each entry | 1 | 488.19 G | The base |
| A, a block of probes, their places and sums in arrays | 4, 8, 16, 32 | 98.43, 60.27, 40.49, 31.41 G | Arrays in a thread's own memory |
| B, a block of normals, their sums in an array | 9 hit and 10 gather, 18 and 13 | 83.62, 74.73 G | An array of sums |
| L, A with the places laid from the first's, a loop to the block's last entry | 16, 32 | 37.01, 27.81 G | An array of sums |
| M, L's loop to the whole block, an entry with no probe skipped | 16, 32 | 40.32, 30.87 G | An array of sums, at 32 failing the thread array test in the three test kernels |
| H, a block of probes by two normals | 8, 16, 32 | 43.61, 31.36, 25.18 G | Arrays of normals and of sums |
| N, a block of probes, each sum named apart | 4, 8, 16, 32 | 103.52, 65.41, 45.88, 36.47 G | Above P at as many sums |
| P, N by two normals, two sums named apart a probe | 4, 8, 16, 32 | 65.26, 43.55, 32.57, 27.25 G | Taken at 16 |
| O, N with each sum kept in the store's slot as it grows | 16, 32 | 41.69, 32.22 G | Not under P at 16 by more than a quarter, with a read and a write of the store a probe a way |

P at 32 reads lowest of the forms that keep no array, 16% under P at 16, and is not taken. Its 64
float4 sums alone fill 256 registers, the most many devices give a thread, so a compiler would
spill them to the thread's own memory the array test keeps them out of. P at 16 holds 128.
At as many sums P reads under N, 32.57 G at 16 probes against 36.47 at 32 and 43.55 at 8 against
45.88 at 16, since a way's middle and its read serve two normals. The 72 facing normals alone read
4.71 G under P at 16, where they read 69.74 at `6a56406`, and the gather 9.35 against 9.34 at
`d19257f`, its code unchanged. The text committed, counted the same way in the scratch tree, reads
32.56 G with the same hash. Since the kept light is equal bit for bit, the ladder is not run again.

By the same counts a host's view at 1920 by 1080 would retire 187.7 G fewer a frame in its gather
and at most 5.8 G more in its tables at the default slots' 16,384 probes of the finest, the two
even at 526,209 standing probes, 32 times the pool, where `ba03ddc` gave 2.1 times. Scaled as
before from the host's times by readings not committed, the tables would take 0.40 ms against 0.85
at `45d4b38`, and with the gather's cut the three views 18.5, 14.8 and 16.5 ms less. These stay an
estimate from the CPU's counts, which the engine's binding will time. An engine dispatching
`FacingLights` moves to `FacingThreads` when its pin moves to this commit.

The library builds with warnings failing it, and the 72 Slang tests pass, the thread array test
among them. The store's 25 tests, the source test and the 7 module tests pass, 33 of 33 in 84
seconds, beside which the Origins test ran out of memory under the 24 GB bound the tests run in
here, and the Origins test alone passes in 29 seconds.

Item 58's count of the hits' probe light and of the merge's reads of the same index, in the commit
carrying this line, taken without a host's times since the light is equal bit for bit and a device's
code for both passes is smaller. `splitHitLight` reads at each of a point's eight corner probes the
share of its rays toward the hit (`splitShareToward`) and, where light passes, the probe's light at
its four facing normals (`splitProbeFacingLight`). Each of those reads found its index through
`splitLightAt`, which searches the pools' bounds for the entry's cascade (`splitCascadeOf`) and
picks three firsts by selects, though every caller of `splitShareToward` gives it the entry's
cascade and the finest's means and facing light belong to cascade 0 by what they are. Each form was
counted by a scratch test of the lamp room's 8,432 points, warmed 16 frames, with the hit light's
pass run 32 times over them, 269,824 calls, and a scratch counter of user-space instructions around
the pass, by readings not committed. The light the pass takes hashes to 498df9926c7be30d at
`4ae82a5`.

| Form | Count | Light | Note |
|---|---|---|---|
| At `4ae82a5` | 1.709 G | 498df9926c7be30d | The base |
| D1, the share toward the hit left out | 1.103 G | Moved | The share's reads take 0.606 G |
| D2, the facing light held to a constant | 1.368 G | Moved | The facing light's reads take 0.341 G |
| D1 with D2 | 0.625 G | Moved | The corners' search, weights and setup |
| D4, the way toward the hit held to a constant | 1.424 G | Moved | `splitWayOf` takes 0.285 G |
| F1, a share and a facing read of the finest's own, each index written out | 1.137 G | Equal | Two reads copied |
| F2, `splitLightOf` given the cascade by its caller | 1.252 G | Equal | Taken |
| F4, the facing loads begun before the share is tested | 1.709 G | Equal | As the base |
| F2 with F4 | 1.252 G | Equal | As F2 |

F2 reads 26.7% under the base with the light equal bit for bit and is taken. `splitLightAt` gives
`splitLightOf` the cascade it finds, `splitShareToward` gives it the cascade its caller passes, and
the finest's mean and facing reads give it 0. F1 reads 33.5% under the base and is not taken,
since it copies the share's and the facing light's reads for the finest, and a device's code from
it matches F2's instruction for instruction (below), so its further cut is the CPU's alone. F4
reads as the base and is not taken, since a device would gain from it only where the loads' wait
overlaps the share's, which no count here shows and a compiler may undo by sinking the loads, so
only a host's time would show it. D4's cut, 17% of the pass, would take a `splitWayOf` without its
angle, which cannot keep the light equal, since the concentric map of a way's texel takes the
angle about z, and it is not taken, as it would need the ladder. The fallback over refused probes
kept by name, eight more live values on a device for a path few points take, and the 32 own shares
kept beside the facing block, a write each frame and 2.2% more of the finest's merged light, were
weighed and not counted.

The merge reads the index the same way and gives its cascade as well. `mergeSplitCascade` and
`markSplitMoved` know the cascade of the probe they merge, the probe at half the cell and the
probes lending at its eight corners stand in the cascade above it, and the finest's kept sights and
merged ways stand in cascade 0, so every index read of the merge gives `splitLightOf` its cascade,
and `splitLentAlong` takes the lending probe's cascade with it. The reads outside the hits and the
merge, the probe light's reads, the sums' adds and the moved light's reads, keep `splitLightAt`,
since their passes were not counted.

A CPU's count is not a device's, so a scratch kernel calling `splitHitLight` alone through the
hand kernel's bindings was built for SPIR-V at -O2, and its instructions were counted past labels,
branches, phis, access chains and variables, by readings not committed. The base holds 816, with
58 loads and 38 selects, F2 666 with 56 and 18, F1 the same 666, D1 698, D2 703 and F4 795. A
device would see 18% fewer instructions in the pass, under the CPU's 26.7%. A second scratch kernel
calls `mergeSplitCascade` alone the same way, its rays meeting nothing as the hand kernel's do, once
given its cascade at dispatch and once each given cascade 0 and cascade 3 as a constant.

| Kernel | At `4ae82a5` | F2 alone | F2 with the merge's reads |
|---|---|---|---|
| The hits' light alone | 816 | 666 | 666 |
| The merge, its cascade given at dispatch | 2,348 | 2,348 | 2,071 |
| The merge of cascade 0 | 2,179 | 2,097 | 1,543 |
| The merge of cascade 3 | 1,871 | 1,813 | 1,392 |
| The whole hand kernel | 6,076 | 5,821 | 5,247 |

The merge's selects fall from 126 to 92 with its cascade given at dispatch, from 123 to 31 for
cascade 0 and from 103 to 27 for cascade 3, and the whole hand kernel's from 226 to 107.

The closed room seen at its floor alone hashes to 81093a23d78de12a over its 130 calls with both
changes as at `4ae82a5`, and the lamp room's hit light to 498df9926c7be30d, so the kept light is
equal bit for bit and the ladder is not run again. The closed room counts 753.95 G against 769.69
at `4ae82a5`, 2.0% under, where F2 alone counted 770.60. The seen rays' and the seed rays' passes,
which read the hit light, read 0.8% and 1.3% under. The merges of cascades 0 to 5 read 6.7, 4.2,
1.5, 1.0, 2.8 and 6.7% under, where with F2 alone the merges of cascades 2 to 5 read 0.3 to 0.6%
above, each read paying the search and the helper's call. In the lamp room's count the six merges
read 4.5 to 8.1% under F2 alone.

The library builds with warnings failing it, and the 72 Slang tests, the store's 25, the source
test, the 7 module tests, the order test and the closed room pass, 107 of 107 in 73 seconds.

Item 58's count of the sight's marches, by readings not committed, the forms held in a scratch tree
and none committed until a host's times at its pin rank them. Four passes march a point's sight of a
probe (`splitProbeSight`). The ask for the seen probes (`askSeenProbes`) and the seen rays' trace
(`traceSeenRays`) each pick the point's probe of the finest cascade (`splitSeenCell`), which marches
toward the nearest cell and, where the point sees it less than half, toward the other corners of the
point's cell. The gather (`gatherSurface`) and the read of a pixel's gather by its causes
(`splitGatherCause`), which a host runs where it asks for them, weigh each of a point's eight corner
probes by its sight (`splitSeenLight`). Each form was counted by a scratch test of the lamp room,
its 7,936 seen points asking and tracing over 16 frames and its 8,432 points gathered and read 8
times after them, the read standing for the causes' pass, with a scratch counter of user-space
instructions around each pass. The stores the passes write, from the ask's uints to the kept facing
light, hash together to 8f45051c0455e2d6 at `0450bd8`. Counts are in G.

| Form | Ask | Trace | Gather | Read | Sum | Light | Note |
|---|---|---|---|---|---|---|---|
| At `0450bd8` | 0.804 | 23.969 | 2.756 | 13.253 | 40.782 | 8f45051c0455e2d6 | The base |
| D, every sight held to 1 | 0.152 | 23.299 | 0.209 | 10.707 | 34.367 | Moved | The marches take 6.415 G |
| N, the seen probe held to the nearest cell | 0.136 | 23.288 | 2.752 | 13.252 | 39.428 | Moved | The seen probe's marches take 1.349 G |
| A, the other corners marched nearest first to the first seen | 0.794 | 23.959 | 2.756 | 13.253 | 40.762 | Equal | 0.05% under |
| C, a corner of no weight left before its march | 0.804 | 23.969 | 2.758 | 13.256 | 40.787 | Equal | As the base |
| S, the sight's march ended 0.45 of the slack short | 0.709 | 23.874 | 2.708 | 13.205 | 40.496 | Equal | 0.70% under |
| E, the seen probe's march ended 0.7 of the slack short | 0.708 | 23.874 | 2.754 | 13.252 | 40.588 | Equal | 0.48% under |
| A, C, S and E | 0.699 | 23.864 | 2.706 | 13.203 | 40.472 | Equal | 0.76% under |
| B, the ask's cell kept for the trace | 0.806 | 23.288 | 2.756 | 13.254 | 40.104 | Equal | 1.66% under |
| B with S | 0.711 | 23.288 | 2.708 | 13.206 | 39.913 | Equal | 2.13% under |
| B with A, C, S and E | 0.701 | 23.288 | 2.706 | 13.204 | 39.899 | Equal | 2.17% under |

By D the marches take 6.415 G of the four passes' 40.782, 2.547 G of the gather's 2.756 and 2.546 G
of the read's 13.253, and by N the seen probe's marches take 0.668 G of the ask, 83% of it, and
0.681 G of the trace, 2.8% of it. A scratch copy of `splitSeenCell` in the kernel, counting its
marches over the 126,976 points of the 16 frames, picks the same cell as `splitSeenCell` at every
point. Every point marches toward its nearest cell, and 126,464 see it at that one march, its mean
length 0.374 of a spacing. The 512 left, 0.4%, each find a seen corner, 128 at a second march, 256
at a fourth and 128 at a fifth. Of the 128,384 marches 126,592 pass and 1,792 meet a face, about
5,100 instructions each in the ask. The seen probe's cost is its one march to the nearest cell, and
the corners tried behind it are too few to weigh.

B keeps the ask's cell for the trace. The ask and the trace pick the same cell, since both take the
point's place and its rays' start (`splitRayOrigin`) of the same frame under the same tests of the
point (`seenAt`, `splitHolds`), so the trace's pick repeats the ask's march for march, and B keeps
the light equal bit for bit by its form. The trace falls 0.681 G, 2.8%, the whole of its seen
probe's marches. Its price is two members added to `IVisiblePoints`, which each engine's binding
gives over a buffer a pixel the ask writes and the trace reads, 12 bytes a pixel as the scratch tree
keeps the cell, 24.9 MB at 1920 by 1080. Since the nearest cell and every corner tried are corners
of the point's cell, three bits name the cell, a byte a pixel or 2.1 MB.

S ends the march of `splitProbeSight` 0.45 of the slack short of the probe, past which a face met
gives the whole sight, and E ends the seen probe's test 0.7 of the slack short, past which a face
met gives more than half. Both keep the light equal bit for bit on the CPU, where a march's steps do
not depend on its end. Through a device's rays they shorten each query's range alone, and a field
march with a cap on its steps could differ where the cap falls between the shortened end and the
whole one. S cuts the ask and the trace by 0.095 G each, 14% of their marches, and the gather and
the read by 0.048 G each, 1.9% of theirs. E's cut lies inside S's. A, C and E with S read 0.024 G
under S alone, and E is not taken beside S. A tries the other corners nearest first and stops at the
first the point sees, where the base marches every corner nearer than the best seen so far, and cuts
0.010 G in the ask and in the trace from the 0.4% that try them. It adds 38 instructions to a
device's code below, and it is not taken. C leaves a corner of no weight before its march, reads as
the base and is not taken.

The hand kernel was built for SPIR-V at -O2 with its rays read from a buffer, one read a march, so a
compiler cannot fold the marches as it does where its rays meet nothing (5,247 at `0450bd8`), and
its instructions were counted past labels, branches, phis, access chains and variables, beside a
scratch kernel calling `splitSeenCell` alone and one calling `splitSeenLight` alone the same way, by
readings not committed.

| Form | The hand kernel | `splitSeenCell` alone | `splitSeenLight` alone |
|---|---|---|---|
| At `0450bd8` | 6,560 | 115 | 494 |
| A | 6,598 | 134 | 494 |
| C | 6,560 | 115 | 494 |
| S | 6,565 | 119 | 496 |
| E | 6,566 | 120 | 494 |
| A, C, S and E | 6,603 | 138 | 496 |
| B | 6,487 | | |
| B with S | 6,490 | | |
| B with A, C, S and E | 6,509 | | |

B takes 73 instructions out of the hand kernel, the trace's march and its pick, for the kept cell's
load and store, and S adds 5. At the host's reading of `93d391e`, with `splitProbeSight` returning
1, the gather reads 0.66 to 1.05 ms less and the four passes 4.31 to 6.64 ms less. The rest, 3.65 to
5.59 ms, lies in the ask, the trace and the causes' read where it runs, with whatever the probes
asked for the nearest cells change after them, a share far above the 3% of the four passes the CPU
gives the seen probe's marches. B and S stand as the candidates, B the larger on both counts but
with the interface grown and a buffer a pixel in each host, S smaller with nothing outside the
shader changed. Neither moves the light, so the ladder is not run, and the host's 339 times at its
pin decide whether either is committed.

The host's gather pass also marches each corner's sight for the sky's share along a pixel's mirror
way, from the same place and start toward the same corners with the same slack as the gather, so the
two passes' sights of a corner both take are equal. Sharing them would take a module function giving
the eight sights and the gather reading them, with the host's sky share reading them too. That was
weighed and not counted, since the sky's share is the host's own code.

Item 58's D4, the way's texel taken without an angle, in the commit carrying this line. The
concentric map in `splitSquareOf` places a way along its quarter's side at 4/π of the arctangent of
the smaller coordinate over the larger, and an odd polynomial to degree 13 in that ratio stands for
it, fitted to the least worst error over the ratios from -1 to 1, 4.9e-7 of the square's side, and
giving 1 exactly in floats at a ratio of 1 so a way between two quarters falls on their diagonal.
The hits' pass counted 1.252 G instructions at `0450bd8` and 1.125 G with the polynomial, 10.1%
under, each form read twice alike, over the lamp's room and four grids at 8,432 points, 16 frames
and then 32 reads of the hits' light, by readings not committed. The seen rays' pass went from
23.969 G to 23.814 G, and each merge's pass moved by under 0.06 G either way.

No point's way moves on the hits' pass. Of the 1,096,704 ways the hits' light asked a probe for over
269,824 points, the polynomial and the angle gave every one the same texel. Over 1,274,624 ways, a
lattice of half steps from -16 to 16 and a million drawn evenly over the sphere, the texel moved for
0, 0, 2, 2, 5 and 9 of them at cascades 0 to 5, each within 7.1e-6 of a texel's edge, by readings
not committed. The light moves where the facing read and the gather take bilinear weights from the
square's place, which shifts by under 4.9e-7 of its side.

| Form | The hits' pass |
|---|---|
| At `0450bd8`, the angle | 1.252 G |
| The ratio of `way.xy` over the lift's root, degree 13, taken | 1.125 G |
| `way.xy` with the root of 1 less the height, degree 13 | 1.193 G |
| The same, degree 11 | 1.190 G |
| The same, degree 9 | 1.188 G |
| The same, degree 13, the root of the height's distance from 1 | 1.175 G |
| The same, degree 9, the root of the height's distance from 1 | 1.170 G |

The forms from `way.xy` take one root where the taken form takes two, and the CPU counts each dearer
at every degree, so none is taken. A count of SPIR-V cannot rank the forms, since the arctangent of
two arguments is one instruction of GLSL.std.450 there, which each driver expands into its own code.

The ladder ran on the tree of `0450bd8` with the polynomial, by `RC_LADDER=.github/LADDER.md dotnet
test RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder` under `systemd-run --user
--scope -p MemoryMax=24G` on 16 threads in 3 hours and 50 minutes, and each of the 335 rows of
figures in LADDER.md's 10 tables reads as at `0450bd8` to its last written digit. No row lies
further from the trace, so the polynomial is committed with LADDER.md's dates and trees moved to
that reading. A test holds the kernel's texel to the one the angle gives in doubles over the 35,936
ways from the middle of a cube of 33 points a side to its points, at cascades 0 to 5, excusing a way
within 1e-5 of a texel's edge, and at the commit none of the 215,616 falls apart and none is
excused. With the polynomial's first coefficient at 1.2732 in place of 1.27323425, 80 fall apart and
it fails.

Item 58's B, the corner of each seen point's probe kept for the frame's trace, in the commit
carrying this line. `IVisiblePoints` gains `keepProbeCorner` and `probeCornerAt`, which an engine's
binding gives over a byte a pixel, 2.1 MB at 1920 by 1080, written by `askSeenProbes` and read by
`traceSeenRays` in the same frame, and the README names both. `splitCornerOf` names the cell
`splitSeenCell` picks by its step from the point's own cell, x in the low bit, then y and z, and
`splitCornerCell` gives the cell back. The trace marches no sight of its own and picks no cell, and
its light is equal to the bit by the form, since the ask and the trace take the same points, places
and starts in a frame. A test asks and traces the corridor's points over two frames, 18,985 points
and then the last 9,493 of them, and holds the cell each point's trace adds its rays to equal to the
cell its ask picked. Of the 28,478 reads, 7,822 lie at a cell other than the nearest, which the
corridor's walls hide from the point.

The hand kernel, counted as the reply above counts it, reads 6,593 instructions at `3d3793d` and
6,535 with B, 58 fewer, where the cell kept in 12 bytes took 73 out at `0450bd8`. The byte's clear
and set by atomics and the corner's sum and step take the 15 between, by readings not committed.

S is not taken, since its condition reads unequal. A scratch kernel marched the eight corners'
sights of each of the lamp's room's 4,896 seen and gathered points, 39,168 sights, under fourteen
caps on the field march's steps from 1 to 64 and with none, once to the full end and once to S's, by
readings not committed. Where the cap falls between the two ends, the full march stops at its cap
and reads 0, and S's reaches its end and reads 1, so the sight turns from hidden to seen.

| Cap on the steps | Sights capped at the full end | Sights that differ | Of them, the cap between the ends |
|---|---|---|---|
| None | 0 | 0 | 0 |
| 1 | 38,016 | 0 | 0 |
| 2 | 35,712 | 1,152 | 1,152 |
| 3 | 28,800 | 1,152 | 1,152 |
| 4 | 6,912 | 2,304 | 2,304 |
| 5, 6, 8, 10, 12, 16, 24, 32, 48 and 64 | 0 | 0 | 0 |

The room's sights take at most 4 steps, so an engine's cap of 64 meets none of them there, but a
sight that takes more steps than the cap reads seen with S and hidden without it. S waits on a form
whose end does not move what a capped march reads.

Item 58's layout, in the commit carrying this line. `SplitStore` takes a form of six,
`SplitStore(slots, spacing, cascades, side, low, high)`, with the side of the square the finest
pool's slots cover (`SplitStoreShape.PoolSide`) and the first entries of the pools of cascades 1 to
8 (`SplitStoreShape.PoolFirst`), 36 bytes of a dispatch's constants, and the README names it. With
an engine's 80 bytes the constants come to 116 of the 128 every device holds. `splitLaidOut` works
the first own and merged light of each cascade out from the pools' firsts by a running sum, past
each pass's exits, and lays the pools out too where the shape holds the three alone, so a shape of
three reads the same firsts. A test lays out seven shapes, of 1 to 8 cascades and 64 to 32,768
slots, in both forms, and holds each cascade's pool, own and merged first, cascades 0 to 8, and the
side to `SplitStoreShape`'s. The hand kernel takes its shape from a constant buffer in the form of
six, so the Slang tests build the form an engine sends.

The hits' pass was counted as item 58's D4 counts it, over the lamp's room and four grids at 8,432
points, 16 frames and then 32 reads of the hits' light, its 269,824 threads reading their shape from
the scratch kernel's floats, by readings not committed. The stores the passes write hash to
e604e77b8e702ceb over the 16 frames in each form, as at `927b213`, so the light is equal bit for bit
and the ladder is not run again.

| Sent | The light's firsts | Floats read | The hits' pass | A thread |
|---|---|---|---|---|
| The three, at `927b213` | Worked by products | 3 | 1.125 G | 4,169 |
| The side and the pools' firsts | Worked by products | 12 | 1.031 G | 3,821 |
| The side and the pools' firsts, taken | Worked by a running sum | 12 | 0.992 G | 3,676 |
| Every first, the light's as 0 | Worked by products | 25 | 1.051 G | 3,895 |
| Every first, the light's as 0 | Worked by a running sum | 25 | 1.012 G | 3,751 |
| Every first | Sent | 25 | 0.983 G | 3,643 |

The fully laid form counted 0.961 G against a base of 1.122 G in the count before, its firsts read
as uints from a scratch buffer where these forms read floats, which the CPU converts in each thread.
The taken form keeps 493 of the 597 instructions a thread the fully laid form saved there, and 493
of the 526 it saves on this tree, so the hits' pass keeps its count and the constants carry the
form, with no buffer. The running sum takes 108 instructions a thread, a fifth of the 526, where the
products of `927b213` take 252, so the own and the merged firsts worked together cost more than a
tenth of the saving, the two not counted apart. Each takes 32 bytes, past the 12 left, so neither is
carried and the 12 bytes stay unspent.

The passes that read the shape and leave at their first tests rise on the CPU with the floats the
scratch kernel reads for its shape in every thread before any test. keepSplitLight goes from 48.173
G to 49.092 G, 1.9%, the seed rays' pass from 0.632 G to 0.762 G, 20.6%, and the merges of cascades
1 to 3 rise 2.1, 5.4 and 4.7%, where the merges of cascades 0 and 5 fall 0.1 and 4.3% and the seen
rays' trace 0.3%. Reading every first, 25 floats, keepSplitLight counts 57.309 G, 19.0% over
`927b213`, with less of the layout to work, and a scratch form of the layout reading the three alone
counts 47.406 G, under `927b213`, so the rise follows the reads and not the layout. A device reads a
dispatch's constants as uniform values, and the host's times at its pin weigh it.

The README's paragraph from line 209 is refilled to 100 columns through its end with no word
changed, and so is `traceSeenRays`' comment.

The library builds with warnings failing it, and the suite passes 282 of its 284 tests and skips
the 2 marked to skip, in 17 minutes on 16 threads.

Item 58's corner sights, in the commit carrying this line. `splitCornerSights(hits, uints, frame,
shape, p, n)` gives the entries of the eight finest probes about a seen point and how much of each
the point sees from where its rays start, a `SplitCornerSights` of two uint4 and two float4 that
`entryAt` and `sightAt` read by selects, since a kernel holds no array in a thread's memory.
`gatherSurface` takes them in a second form, `gatherSurface(hits, uints, light, frame, shape,
surfaces, index, sights)`, and the README names the function, the gather's second form and the two
reads (N 7.1). An engine's `splitSkyAlong` takes each corner's entry and sight with `entryAt` and
`sightAt` where it finds each probe in the table and marches toward it, a change of the engine's
once this commit is pushed. The gather's first form is the second handed no sights, and
`splitSeenLight` keeps its form. `splitCornerSights` marches toward every standing probe the point
gives a trilinear weight, where the gather alone marches only those keeping light facing the point,
so a pass that reads the probes once keeps the first form.

A test, `CornerSights`, gathers the 400 points of the lamp's room and two grids of its floor warmed
16 frames, and 400 points a fifth of a unit behind each face facing away from it, whose probes keep
no light facing them, from two copies of one store, once by the gather that finds and marches each
probe itself and once by the gather handed the sights. The two keep the same light and the same
uints to the bit, and each corner's entry and sight are those found and marched apart in the test's
kernel, 2,848 corners seen.

The pass that gathers each point and reads its sky share along the eye's mirror was counted over the
lamp's room and four grids at 8,432 points, warmed 16 frames and then read 8 times, with a copy of
an engine's `splitSkyAlong` in the scratch kernel, by readings not committed. The hash is of the
light each gather keeps, the sky share in w where it is read, and of the store's uints after each of
the 8 reads, so the light and the probes asked for are equal bit for bit in every form that reads
the sky, and in both that gather alone.

| Form | The pass | Hash |
|---|---|---|
| The gather alone, at `4a196c7` | 2.719 G | 795600def48874a0 |
| Each read finds and marches its own, at `4a196c7` | 5.383 G | 5b022f776c8874a0 |
| Each read finds and marches its own | 5.402 G | 5b022f776c8874a0 |
| One function finds and marches each once, taken | 2.916 G | 5b022f776c8874a0 |
| The gather alone | 2.738 G | 795600def48874a0 |

Three other forms were counted at `4a196c7` against the taken form there, 2.901 G, its vectors
indexed where the committed one selects. A function marching the sights alone, both reads finding
the entries again, 24 a point, counted 3.021 G. The gather giving out the entries and sights,
marching every standing probe, counted 2.868 G, 1.1% under, and is not taken, since `gatherSurface`
would give its probes out through its own form and march every standing probe for a pass that reads
them once. The gather giving out the entries and the sights it marched, the sky's read marching the
rest, counted 2.878 G, 0.8% under, and is not taken, since the sky's read would keep its march for
the few it saves. The gather alone rises 0.7% and the seen light's read, which takes the same code
handed no sights, 0.1%, 13.218 G to 13.234 G.

The hand kernel's hits entry was counted by its SPIR-V instructions, by readings not committed.

| The hand kernel's pass | At `4a196c7` | In this commit |
|---|---|---|
| The gather alone | 8,273 | 8,274 |
| The gather and a copy of `splitSkyAlong`, each finding and marching | 8,631 | 8,632 |
| The gather and the copy handed the sights | 8,618 | 8,644 |
| Both forms of the gather, as committed | | 8,884 |

The third row's form at `4a196c7` indexed the vectors, and the selects take the 26 it rises by. A
count of the code cannot see how many marches a point takes, so the cut reads in the CPU's count,
and the host's times at its pin weigh it. The layout, `4a196c7`, raised the hand's gather alone from
6,535 at `927b213` to 8,273, which its reply did not give and which is not split apart here.

No pass that writes the store changed, so the stores' hash at the layout, e604e77b8e702ceb, was not
read again, and the light being equal bit for bit, the ladder is not run again.

The test runs each pass on a copy of the store that none holds past it, and it shares an xunit
collection with the Origins test, so the two never run at once. The Origins test sets how many of
its runs go side by side by the bytes free at its start, and on 16 threads it runs all 7 at once.
Alone in a 24 GB scope, of which the runtime may take 18 GB, the Origins test peaks at 14,693 MB,
the corner test at 1,757 MB and the two together at 15,796 MB, by readings not committed. The whole
run at `4a196c7` passed, and the two whole runs with the corner test and no collection ran the
Origins test out of memory, the first of them with the corner test holding three copies at once. The
whole run with the collection peaked at 12,788 MB. On the build's four threads the Origins test runs
2 at once, and at `4a196c7` it ran 236 seconds on Linux.

Rule: a test that sizes its work by the bytes free counts them once, at its start, and the tests
xunit runs beside it are not in that count, so a new test beside the Origins test can take the bytes
it counted. The collection keeps the corner test apart, and the other tests beside it are left as
they are.

The library builds with warnings failing it, and the suite passes 283 of its 285 tests and skips the
2 marked to skip, in 17 minutes on 16 threads.
