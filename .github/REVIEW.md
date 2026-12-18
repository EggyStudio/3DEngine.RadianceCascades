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
the passes rank them. On 2026-12-17 item 56 is worked in a scratch tree and committed only once
ruled, item 58's next cut drafted while its rows run and taken up after its commit, the host's times
having come the same evening; item 61 follows that cut. Later on 2026-12-17 the direction takes four cuts of the
frame's cost, two of them this module's: after item 62 and item 56's commit come item 63's first
commit, item 64, then item 63's published form, then item 61; item 58's split of the rise and its
half form wait behind them and are read again on their figures.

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

    Decided on 2026-12-17 from the plane tree's figures. The line test gains a level clause beside
    its step rule: each wall's points 0 to 16 sum to at least 0.8 of the trace's, at the test's own
    draw and frame count, at all four moves. The step rule compares the walls with each other, so it
    passes base cases whose walls stand 0.17 to 0.31 apart in level, and the far third, whose
    shortfall both starts keep, is left out of the sum. The plane start's least is 0.887 at 32
    frames and 0.896 at 64; the base's dim walls read 0.588 to 0.718 and fail the clause at no move,
    an eighth and a quarter, which the reply names. The walls bar's worst gaps at the moved places,
    0.034 to 0.037, lie within the four-draw mean's error and are the up wall's lead, the plane's up
    wall at no move the same to the bit as the base's, so the plane start meets the bar as read on
    2026-12-06; the lead paired by draw, 0.015 to 0.037, goes to item 38 with its figures. At the
    rotations 0 and 37 against item 57's commit, the court in a strip reads 0.036 to 0.044 further,
    past its spread, so it holds the commit under the rule above. It is read by cascade, and so are
    the host's long hall and vestibule. Where the rise lies at the cascade whose start the plane
    moves, the plane start is mended from that cause. Where the plane start reads nearer there and
    the rise comes from a lower cascade's shortfall that the base's start hid, the commit goes with
    that cause in its reply and the court's shortfall goes to item 38.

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

    Decided on 2026-12-17 from the draft over a host's figures at `d11a434`. The next cut is the
    hit's facing reads. The 45d4b38 to 0450bd8 rise is separated first by a scratch form with the
    gather facings in a region of their own, its first in the layout's spare bytes, the light the
    same to the bit. A host times that form's cascade 0 merge in pairs against `d11a434` and, in the
    same sitting, the trace with the facing reads left out, so one host run sizes both. The half
    form is built only if the leave-out saves at least a tenth of the trace at two of the three
    views. Before it is laid, the largest facing at the sunlit scenes is read against a half's range
    with room to spare, and a shared-exponent form in four bytes is counted beside it if it falls
    short. Its light is read against the ladder before any host time. The ask's rise of 0.008 to
    0.029 ms is the layout's running sum and is closed as read. The order: item 56's commit, the
    split of the rise, then the half form on those figures.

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

62. **The kept corner read back whatever floor the reader takes.** Written on 2026-12-17 from a
    host's ask after a red run on a device without rays. `splitCornerOf` keeps the step of the
    point's cell from the floor of its place, and `splitCornerCell` adds it to its own floor of the
    place. Two kernels compiled apart can round a place one float step apart at a cell face, so the
    trace sends that pixel's rays to the neighboring probe. A host that moved the trace's cell by
    two float steps alone failed three far-origin cases by over a thousand texels. Decided:
    `splitCornerOf` keeps the cell's low two bits on each axis, `low.x | (low.y << 2u) |
    (low.z << 4u)` with `low = uint3(cell & 3)`, six bits in the byte. `splitCornerCell` reads back
    the cell with those bits nearest its own floor, `base - 1 + ((low - base + 1) & 3)` with
    `base = int3(floor(p / spacing))`, which is exact where the two floors differ by one either way.
    The remarks that call it a corner from 0 to 7 say what it keeps. SplitStoreTests gains the read
    back at the cell, and with the reader's floor one below and one above, on each axis and at
    negative cells. One commit, ahead of item 56's, carrying the review's working copy; the host
    pins it with its mask in the commit that mends the red run.

63. **A part's hit shaded once, then the published single march read.** Written on 2026-12-17 from
    the direction of that evening, which takes four cuts of the frame's cost, two of them this
    module's. At a host's three views at 1920 by 1080 at its pin of `d11a434` the trace reads 43.14,
    29.71 and 36.21 ms of split passes of 63.1, 54.3 and 59.2. `addSeenRay` marches each interval
    from the point lit (`IRayHits.along`), and where the part's start moves it marches the start's
    two tests unlit and the part again lit, keeping the point's march only where that met a surface
    the part passed. A hit of the point's march above the finest is then shaded where its light is
    thrown away, and shading a hit asks the host for its lights and its probe. Decided, first: the
    start is found before the point's march, and where it moves the point's march is unlit
    (`alongUnlit`), the point's interval marched again lit only where the part passes and that march
    met a surface. A thrown-away hit's ask for its seed (`askHitProbe`) goes with its light: the
    ladder, which asks nothing, and the tests that ask nothing unchanged to the bit, the tests that
    ask within their present bounds with none widened, and the seeds asked a frame and the frames a
    fresh view takes to fill read before and after. Where a bound fails or the fill takes longer,
    the unlit march asks for its hit's seed without the lights and every result is unchanged to the
    bit. One commit, timed by a host in pairs. Second, in a scratch tree after item 64: the published
    form, every part taken from the point's one march with no start moved and none of the three
    further marches, read on the ladder under LADDER.md's rule, on item 56's walls with the level
    clause at 0.8 and on the thin wall's and the closed box's leaks. It is committed only where
    every row is no further from the trace than the first form's and the walls hold; otherwise its
    figures close it, and the start's stretch march, the longest of the three, is the next lever
    read.

64. **Rays from one pixel in four a frame.** Written on 2026-12-17 under the same direction. Each
    seen pixel sends one ray a frame, four where its finest probe is fresh, and neighboring pixels
    mostly ask the same finest probe, so most rays add to a mean already full. Decided: the trace's
    threads are laid over one pixel of each two by two block, the pixel taken in turn over four
    frames, so no lane idles; a pixel whose probe is fresh sends four times its fresh rays, so a
    fresh probe takes as many a frame as now. The share is a field of the frame, 1 meaning every
    pixel with the kernels' results then unchanged to the bit, and a host binds it with its
    dispatch, an interface change named in the commit and the README (N 7.1). The bar at 1 in 4: the
    ladder's rows no further from the trace under LADDER.md's rule, the walk's step under 2%, and
    the restart on disagreement firing on the frame after the lamp switch and the sun step on the
    ladder's scenes, as at the pin. Where the restart fires later, 1 in 2 is read on the same bar;
    where that fails too, the item closes as read with its figures, and `SplitAgreeRays` is not
    lowered to pass it. A host binds and times it in pairs at the three views, the lamp switch's
    frames beside. One commit, after item 63's first.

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

Item 59's mend, item 60's reading, item 58's gather reading a table of its own, item 58's store
test bound, its facing pass count, its count of the hits' probe light and the merge's reads, its
count of the sight's marches, D4, B and the laid layout stand in REVIEW-ARCHIVE.md under Replies
archived.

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

Item 58's merge and ask, read at a host's two pins and closed as read, in the commit carrying this
line. A host timed the merge 0.19, 0.12 and 0.21 ms higher at its three views and the ask's pass
0.20, 0.02 and 0.15 ms higher with the module at `0450bd8` than at `45d4b38`, in the same rounds.
The module's code at the five commits from the one to the other, `45d4b38`, `6a56406`, `ba03ddc`,
`4ae82a5` and `0450bd8`, raises neither pass, by readings not committed.

Each pass was counted by its user-space instructions over the lamp's room and four grids warmed 16
frames, the merge summed over its six cascades.

| Commit | The ask | The merge |
|---|---|---|
| `45d4b38` | 0.804 G | 79.779 G |
| `6a56406` | 0.804 G | 79.779 G |
| `ba03ddc` | 0.804 G | 79.790 G |
| `4ae82a5` | 0.804 G | 79.663 G |
| `0450bd8` | 0.804 G | 74.282 G |

The merge falls at `0450bd8` at every cascade, from 24.487 to 22.947 G at the finest and from
17.612 to 16.245 G at the coarsest, since there it reads each probe's light at the cascade it
knows, which spares the search for the cascade. Each commit keeps the same probes, 620, 189, 61,
22, 12 and 7 standing from the finest, as many asked, and each cascade's cells with what each asked
and took hashing alike, so the merge at the later pin has no more probes to merge.

Each pass was compiled alone to SPIR-V by the module's slangc, the CPU kernel's entry holding that
pass's one call, at slangc's default level and at -O2, and its instructions were counted with names
and decorations left out.

| Commit | The ask | The ask at -O2 | The merge | The merge at -O2 |
|---|---|---|---|---|
| `45d4b38`, `6a56406`, `ba03ddc`, `4ae82a5` | 6,208 | 3,710 | 23,283 | 12,380 |
| `0450bd8` | 6,208 | 3,710 | 22,527 | 11,668 |
| `927b213` | 6,224 | 3,724 | 22,535 | 11,648 |
| `3d3793d` | 6,208 | 3,710 | 22,535 | 11,648 |
| `4a196c7`, `6bd0147` | 6,262 | 3,770 | 22,481 | 11,694 |

At -O2 the ask's code is the same byte for byte at the five commits of the two pins, so a host runs
one ask at both. The merge's code at `6a56406` is that of `45d4b38`, and at `ba03ddc` it differs
in two constants alone, both of the finest's merged slots, since from that commit each finest
probe's merged light holds the gather's 130 facing normals past the hits' 72
(`splitMergedSlots(0)`, 232 to 362). So the merge writes the finest probes' merged light 362 float4
apart where it wrote it 232 apart, and the store a host gave grows by those normals at 16,384
slots, 32.5 MB, from 769.47 to 801.97 MB. That stride is the one change of the module's that a
host's device meets and a count of instructions does not see. Past the pins, the ask's code is 14
instructions longer at `927b213` for the corner it keeps, counts as at `0450bd8` at `3d3793d`, and
is 60 longer at the layout, `4a196c7`, which a host's next timing reads with the rest.

The ask a host runs is the same code at both pins and the merge is shorter with the same probes, so
each rise comes from the host's own changes between its pins or from the finest's wider block,
which no reading here parts. The part taken is the shape laid once at `4a196c7`, whose form filled
from the host at `3d3793d` a host timed 0.12, 0.07 and 0.11 ms off the merge. A host's next timing
at its pin gives cascade 0's merge apart, and the facing tables move to a block of their own apart
from the finest's merged light only if that cascade carries the rise.

Item 62's kept corner, in the commit carrying this line. `splitCornerOf` keeps the cell's low two
bits on each axis in six bits of the byte, and `splitCornerCell` reads back the cell with those bits
nearest its own floor, as decided, with the remarks at `keepProbeCorner` and at the two functions
and the README's row of `IVisiblePoints` saying what is kept.
`A_Split_Points_Kept_Corner_Reads_Back_Its_Cell_Where_The_Readers_Floor_Is_One_Away` keeps each of
the eight corners about the middles of the finest cells (-3, -2, -1), (-1, 0, 2) and (5, -7, 3) and
reads each back at that middle and at its six neighbors' middles, and at each cell's low face along
x from the face to a float step below it and the other way, 216 reads, 192 of them where the reader
floors the place one cell away. At the parent commit it fails at its first such read, corner 0 of
(-3, -2, -1) read from the next cell along x giving (-2, -2, -1). With the change every read gives
its cell, and 284 of the suite's 286 tests pass with 2 skipped (`dotnet test
RadianceCascades.Tests`, 16 min 19 s on cores 16 to 31 beside other readings), the test of
`ProbeMergeTests+Origins` passing alone under its own memory scope where the whole run beside those
readings ran out of memory in it. Where the ask and the trace floor a place alike, as the module's
CPU kernel does in its one compiled code, the old and the new forms read back the same cell, so no
kept figure moves and the ladder was not run again.

Item 63's first form, in the commit carrying this line. Where a part's start moves
(`splitPartStart`), which is found before the march from the probe's origin, that march takes no
light and asks the host for no light and no probe at its hit (`IRayHits.alongUnlit`), and the part
is marched from its start with its light. Where the march from origin met a surface within the
interval and the part passed it, the interval is marched from origin once more with its light and
the part takes that, so a hit asks for its seed only where a part takes its light. Over every
frame's light, a hash read the same at the parent commit and with the change in
`A_Hit_On_A_Closed_Room_Whose_Every_Face_Sends_The_Same_Light_Takes_That_Light_Of_The_Split_Probes`,
`A_Closed_Room_Whose_Every_Face_Sends_The_Same_Light_Reads_That_Light_At_Every_Point_On_The_Split_Probes_Over_A_Coarse_Field`,
`A_Closed_Room_Seen_At_Its_Floor_Alone_Holds_Split_Probes_Its_Hits_Seed_Over_Every_Face`,
`The_Split_Store_Lit_By_Itself_Reads_The_Same_Light_Whatever_Order_Its_Passes_Threads_Run_In` and
`The_Corridors_Wall_Point_At_The_Lamps_Edge_Reads_Within_An_Eighth_Of_Its_Trace_On_The_Split_Probes_Fed_By_Every_Face`,
the last of which marches parts above the finest from moved starts, and the closed room at its
floor and the order test seed the same probes at both, by readings not committed. The ladder asks
for no seed and its light takes the same code, so it was not run again.

The test that asks moves within its bounds, none widened.
`A_Still_Lamp_Box_Gathered_At_Every_Frame_Asks_For_The_Probes_Its_Points_Read_And_Keeps_Their_Light`,
in the build's form, reads a point's step at the 99th part 1.131 against 1.173 at the engine's
configuration and 1.189 against 1.094 at the module's, held under 2, and its move at the 99th part
4.746 against 3.880 and 3.663 against 3.050, held under 6, the parent commit's figure first in each
pair. The seeds its two configurations asked over 51 frames sum to 5,003 and 5,091 at the parent
and 4,949 and 4,769 with the change, a fresh view asking 590, 514, 454, 361, 270 and 188 at its
first six frames against 580, 515, 438, 337, 260 and 195 and near 100 a frame by its tenth in both.
The view fills to a quarter of the kept rays at frame 35 in both forms, the probes asked at
cascades 0 to 2 go from 999, 1,233 and 439 to 928, 1,206 and 452 at the engine's configuration and
from 1,023, 1,257 and 454 to 906, 1,210 and 447 at the module's, and no probe is lost, unasked,
refused or let go in either, by readings not committed. No bound fails and the fill ends at the
same frame, so the unlit march asks for no seed.
With the change 284 of the suite's 286 tests pass with 2 skipped (`dotnet test
RadianceCascades.Tests`, 13 min 24 s on cores 16 to 31), the build stopping at no warning.

Item 56's plane start, in the commit carrying this line. Each part's start above the finest cascade
is held along the normal at origin's height off the point's surface on either side, its move along
the surface's plane kept (`splitPartStart`), where the parent commit raised a start sunk toward the
surface and kept origin at the second cascade. At 32 frames the line's first two thirds read 0.677
and 0.588 of the light traced at the parent commit on the wall facing down z unmoved and moved an
eighth, and 0.647 and 0.718 on the mirrored wall moved an eighth and a quarter, against a least of
0.887 with the change and 0.896 at 64 frames, by readings not committed, and the test of the line
holds each wall at 0.8 of the light traced (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Line_Of_Light`). Over 256 frames the walls' worst gaps at the moved places read
0.034 to 0.037 against the four draws' error of 0.015 to 0.028, which meets the walls' bar as read
on 2026-12-06, and the leaks hold, by readings not committed.

The court lit in a strip reads 0.036 to 0.044 further at rotations 0 and 37, so it was read by
cascade, as were the long hall and the vestibule at an engine's configuration, each point's light
from the store and from the trace split by the cascade whose interval reaches it and the sky past
the last, by readings not committed. On the court's high wall, whose trace takes 0.54 of its light
from cascade 2 and 0.45 from cascade 3, cascade 2's error over the part's traced light reads +0.059
and +0.054 at the parent commit at rotations 0 and 37 against -0.023 and -0.030 with the change at
an engine's configuration, and +0.070 and +0.071 against -0.009 and -0.013 at the module's. Cascade
3's reads -0.130 and -0.137 against -0.095 and -0.102 at an engine's and -0.114 and -0.123 against
-0.076 and -0.084 at the module's, and the summed size of the errors falls from 0.198 and 0.202 to
0.126 and 0.141 and from 0.193 and 0.204 to 0.094 and 0.107. The plane reads nearer at the cascade
whose start it moves, and the parent commit's surplus there cancelled the shortfall of cascade 3,
the cascade above it, so the wall's whole error reads -0.062 and -0.073 against -0.109 and -0.122 at
an engine's configuration and -0.035 and -0.043 against -0.076 and -0.088 at the module's. The low
wall, 0.80 of its light from cascade 2, reads +0.017 to +0.025 there against -0.010 to -0.014 at
both configurations. By the long hall's opening the rise lies in the sky, +0.013 and +0.018 against
+0.021 and +0.025, and the vestibule's ceiling reads +0.075 and +0.074 at cascade 2 against +0.082
and +0.083, a surplus both forms carry, its sky going from -0.016 to +0.006. Item 38 takes the
court's shortfall at cascade 3, the ceiling's surplus at cascade 2, the sky's surplus by the hall's
opening, and the lead of 0.015 to 0.037 that the mirrored wall moved a quarter reads over itself
unmoved, paired by draw.

The split store's rows in LADDER.md were read on the tree of d11a434 with the change by a test not
committed that runs the ladder's split loop, which reads the parent's rows as the file gave them to
the last digit. The mean distance from the trace goes from 0.057 to 0.062 at the module's
configuration and from 0.068 to 0.075 at an engine's, the worst part from 0.310 to 0.318 and from
0.441 to 0.442, the leak from 0.06614 to 0.06353 and from 0.06015 to 0.05993, and the pair held out
from 0.005 and 0.009 to 0.004 and 0.009 and from 0.008 and 0.012 to 0.012 and 0.016. The walk's
worst step at an engine's configuration goes from 0.011 to 0.009 and the module's reads the same, no
row's probes standing move, and the court's asks read 181 and 243 with no entry at cascade 0 in both
forms. The ladder asks for no seed, so its light reads the same on the tree of 1ff08e1.

With the change 285 of the suite's 287 tests pass with 2 skipped (`dotnet test
RadianceCascades.Tests`, 14 min 19 s on cores 16 to 31 at a peak of 14,698 MB), the build stopping
at no warning, and the comment test, read once more after two comment lines were wrapped to 100
columns, passes. The test added is the line's wall moved an eighth.

Item 63's first form timed against its parent by one engine at 1080p on its Sponza scene, at
engine ca261661 with twelve paired profiles at each of three views (first view, door, gallery), by
readings not committed. With its lamps lit the trace goes from 43.84 to 54.80 ms, from 30.26 to
35.42 ms and from 36.77 to 46.19 ms, slower by 11.0, 5.2 and 9.4 ms beyond the spread at every view,
and the frame from 121.2 to 131.5 ms, from 70.0 to 74.9 ms and from 114.4 to 122.8 ms. With its
lamps off the trace goes from 15.32 to 14.23 ms, from 13.88 to 10.57 ms and from 13.24 to 11.92 ms,
faster beyond the spread at every view. Its captures read within the noise, and its split tests on
the first form pass 21 with 5 skipped and none failing. The engine read the cost in `addSeenRay`,
whose parts above the finest marched with light (`IRayHits.along`) at three places in the first
form against two in the parent, the march from origin where the start holds, the part from its
start and the march from origin once more, and a host's binding inlines its lamp shading at each.

The mend, in the commit carrying this line, lays a part's marches with light in one loop of at most
two passes, the part from its start first, and from origin second only where the part passed and
the unlit march from origin met a surface within the interval. Where the start holds, the loop's
one pass is the part's march from origin. A seen point's ray and a seed's march with light at two
places in the kernel, the finest's off its face and the loop, counted by `slangc` as the atomics of
a binding that takes one in each march with light
(`A_Seen_Points_Ray_Marches_With_Light_At_Two_Places_In_The_Kernel`), which read 3 on the parent's
shaders and 4 on the first form's by readings not committed. The loop marches the same intervals
from the same points in the same order as the first form, and its second pass takes the steps of
the unlit march from origin before it, which was not capped, so the cap it reads there ends no ray
and the light is the first form's. The march from origin that finds whether the part's hit lies
past the probe's own takes no light where the start moves, so the gain with the lamps off holds.
Shading once after the loop from the chosen hit asks the binding for a new method, an interface
change, and waits on the engine's timing of this form.

With the change 287 of the suite's 289 tests pass with 2 skipped (`dotnet test
RadianceCascades.Tests`, 26 min 28 s on cores 16 to 31 at a peak of 13,371 MB), the build stopping
at no warning.
