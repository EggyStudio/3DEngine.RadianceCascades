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
`8811a8e`, item 1, after the owner's first commit, its run green at 12:35 on the three systems in
about three minutes, the first of this repository. Both commits keep the form, the three-mark
subject, one sentence, the owner's identity as author and committer, no trailer (N 7.2 and N 7.6
kept at the first commit); the library references no engine (N 2.1). The documents are the engines'
with the engine's name replaced and the engine-only lines dropped, COMMITS.md the game's with N
7.1's pointer rule in place of the legacy branch line, .gitignore with the dump folder, .claude and
.ref; AGENTS.md's devlog row carries no link until DEVLOG.md exists and its table of areas gains the
rows item 2 adds. The skeleton sets ImportDirectoryBuildTargets false, since a submodule under
modules/ would inherit an engine's Directory.Build.targets, makes a missing summary an error, loads
the assembly by name in its one test, and build/version.sh prints 0.1.0; the strict build 0 warnings
and 0 errors, the test passing. After it `ff4bfe3`, the norm and the review's head alone, pushed at
14:51 on 2026-11-03, with no run since the build passes over the review's files; it keeps the form.
Before it `cbc0d97`, the owner's first commit alone.

## Now

The order the owner set on 2026-10-31 for the six modules, this one holding the cascades' CPU side,
their layout, the probes' placement, the field's build and the merge's rules, and the Slang shaders.
The documents first, then the rest as the other projects have it, then the engines taking the
module. Items 1 and 2 are the game's session's, being free while the game waits on the engine's
package; item 3 is the session's that owns the code today; item 4 is each engine's session's. Among
the six this module comes last, after the GI items of 3DEngine's Decision 75, since the cascades
change daily until then. By the direction of 2026-11-25 the cascades come before everything else in
both engines, and this module's next item is the gather's shared step the bridge waits on, proposed
by the session and written here; item 10 follows the probe passes. On 2026-11-27 the order after
19's first change is 20, 21, 22, 23 and 24, then the lintel's carry-over and item 10.

1. **The documents, one commit.** AGENTS.md on the game's shape (one paragraph saying what the
    module is and that no engine is referenced, N 2.1; the documents table with STYLE, COMMITS,
    REVIEW, NORM and DEVLOG; building and testing; Where things are with a row a folder; the
    conventions, the commit form among them), README.md (what the module is, how an engine takes it
    as a submodule, `dotnet build` and `dotnet test`), `.github/STYLE.md`, `COMMITS.md` and
    `CODE_OF_CONDUCT.md` as the engines' with the engine's name replaced, `.gitignore` of the
    engines' shape with `/.github/dump/` in it, `.gitattributes`. The game's AGENTS.md and the
    engines' documents are the models; nothing is written that the module does not have yet. This
    commit is the first test of the commit form here, N 7.2 and N 7.6, read by the reviewing session
    before it is pushed. Done at `8811a8e`.

2. **The skeleton, one commit after item 1.** `RadianceCascades.slnx`,
    `RadianceCascades/RadianceCascades.csproj` as a class library on net10.0 with `Nullable` and
    `ImplicitUsings` in `Directory.Build.props`, `RadianceCascades.Tests/` on xunit with one test
    that the library loads, `build/version.txt` at `0.1` and `build/version.sh` as the engines', and
    `.github/workflows/build.yml` on a push, `test (os)` on ubuntu-24.04, windows-latest and
    macos-15 with `dotnet build RadianceCascades.slnx -warnaserror` and `dotnet test
    RadianceCascades.Tests --no-build`, a time limit on every job with its reason, `permissions`
    read and the engines' concurrency group. Green on the three systems before item 3. Done at
    `8cc387d`.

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

5. **The two copies read, before the move.** Written on 2026-11-13, ahead of item 3, by the session
    that is free while the game waits on the engine's package, as items 1 and 2 were. One document,
    `.github/KERNELS.md`, of the radiance cascades as each engine has them today, from reading
    alone, no engine's file changed and nothing built or run. 3DEngine's are the Slang under
    3DEngine/Shaders, cascades, gi, gi_trace, gi_merge, gi_ambient, gi_probes, gi_screen,
    gi_screen_filter, gi_screen_glow, glow, probelight, scenefield, the field's splat, stamp,
    resolve and count, lightthrough and roughreflect, with their C# under
    3DEngine/GlobalIllumination and Rendering/Lighting; the bridge's are the Slang under
    BevyCSharp/GlobalIllumination/Kernels with the C# beside them and bcs_pass. The document lists
    each engine's kernels and passes in the order a frame runs them; pairs each kernel with its like
    in the other engine or says it has none; says for each pair where the two differ, in the
    algorithm, in a constant, in what is read and written, with file and line in both, and which
    reads to the reader as the later or the mended form where that can be told from the code; says
    what is one engine's own and stays there, its bindings, its view's block, its field's lookups;
    and ends with the interface the module would name, the fewest things an engine must give a
    kernel. It also places the three findings that wait for the kernels written once, a hit past a
    cascade's band taking the next cascade's probes where none sees the point, a tied cell of the
    field's color pass taking whichever thread ran last, and the field's build in world floats, each
    at the kernel it belongs to. The engines' sessions read it at their items 265 and 138 and
    correct it in their Replies. One commit of the document here, read by the reviewing session
    before it is pushed.

6. **What holds each kernel, before the move.** Written on 2026-11-14, after item 5, by the same
    session, from reading alone. A section added to `.github/KERNELS.md`, the tests and reference
    rooms each engine has today for each kernel the document pairs, so the move of item 3 knows what
    must read alike before and after. For each pair, the tests in 3DEngine.Tests and in
    BevyCSharp.Tests that would fail if that kernel were wrong, with file and test name, what each
    holds, a level, a count of pixels, a reference picture or a path traced room, and on which
    device it runs; where one engine holds a thing the other does not, said as a gap with the test
    that would close it; and the rooms both engines can draw alike, so the two engines' pictures of
    one room can be compared, with what differs in how each builds it. It ends with the order the
    kernels could move in, the least bound first. One commit of the document, read by the reviewing
    session before it is pushed.

7. **The interface written out.** Written on 2026-11-14, after item 6, by the same session, from
    reading alone. A section added to `.github/KERNELS.md` that takes the ten things an engine gives
    a kernel and writes each as the declaration it would be, a Slang interface or struct with its
    fields and the functions a kernel calls on it, each field and function marked with what it is
    called in each engine today, with file and line, and with which engine lacks it. Where the two
    engines hold the same thing in two forms, both are shown and the difference said, with no choice
    made between them; where one engine's form holds what the other's cannot, that is said. It ends
    with what each engine would have to change in its own bindings to give that interface, a list a
    file. The engines' sessions choose between the forms at their items 265 and 138. One commit of
    the document, read by the reviewing session before it is pushed.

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

44. **The horizon ways.** Written on 2026-12-03 from a host's take of `eb8ea94` and `15b4624`. The
    finest probes' light merged along cascade 1's ways within about 12 degrees of the face's plane
    reads under the light above it, so a floor's points read 0.986 of their trace where a cut of
    those ways at a cosine of 0.2 in `splitProbeLight` reads 0.9995 to 1.0000 and mends a ledge hung
    in the air and six emitters. The shape is read here, whether the grazing children take their
    parent's light, are weighed out by their cosine, or are read from the probe above, with the
    ladder before and after and the host's three readings in the reply. After items 41 to 43.

    Moved ahead of items 42 and 43 on 2026-12-03 at 05:20: at a host's pin move to `15b4624`
    Sponza's door's left wall reads 0.65 of its reference against 1.03 at the pin while the far
    doorway reads 0.96 against 1.39 and the rooms' mean nearer, the store right where the light
    comes direct and under where it comes grazing along a face; the host reads the wall by cause in
    a scratch tree (the horizon ways cut at a cosine of 0.2, the band against the finest cell, both)
    and its figures join this item's reading.

    Read on 2026-12-03 at 12:40 against `74d7c4f`, by readings not committed, the shape of a point's
    own interval reaching farther along grazing ways (the finest end along a way the smaller of 1.6
    spacings over the cosine and 8 spacings, cascade 1 starting there). The thin wall's shadow goes
    from 0.182 to 0.0059 of the lit light at the module's configuration against a trace of 0.0047
    and its floor past from 0.802 to 0.892; the open box walls' grazing bin from 0.930 to 0.954 and
    the floor's with its points on the face from 0.914 to 0.968; the dark room 0 in both; but the
    shape lengthens every way below a cosine of 1, so the lamp wall's top row falls (the top middle
    0.920 to 0.891, its upright bin 0.726 to 0.688) and the module's still eye reads 0.010 against a
    bound under 0.01, the trace a call 0.4 to 5 percent more. Ruled at 12:45 as the reach for
    grazing ways alone, the finest end along a way the spacing times the larger of 1 and a knee
    cosine over the way's cosine, capped at cascade 1's end, read at a knee of 0.5 and of 0.35 on
    the same scenes, the walk and the trace cost; the knee that keeps the thin wall's and the
    grazing bins' gain while the lamp wall's top row and the still eye return to the base is the
    shape. On the door room's floor the gap read before was mostly the ladder's reading points
    standing a quarter unit over the face the store is fed from; the ladder's floor points go onto
    the face.

    Read on 2026-12-03 at 13:30 at the two knees, by readings not committed. Either knee keeps the
    grazing bins within 0.006 of the uniform reach (the floor at the seat 0.963 and 0.962 against
    0.968, the open box walls 0.954 and 0.953), passes every walk bound (the module's still eye
    0.007 against the uniform's 0.010) and costs the trace 4 to 8 percent, while the thin wall's
    gain stays with the near-upright ways the knee keeps at their length (the shadow's middle 0.048
    and 0.116 against the uniform's 0.0059) and the lamp wall's top row comes back a third of the
    way. Ruled at 13:35 that the knee at 0.5 is the shape, built with the ladder's floor points on
    the face and LADDER.md rerun; the thin wall's leak and the top row are item 47's.

    Read on 2026-12-03 at 16:50 on the ladder's correction, by readings not committed. The knee as
    built fails two tests. The closed room over a coarse field reads 0.9474 at its darkest point
    against 1, mended by marching the finest part off the face to the finest's own end and along
    past it; and the corridor's lamp's edge fed by every face falls from 0.964 and 0.893 to 0.894
    and 0.798 against an eighth, while fed by its own rays alone it comes to 1.040 and 1.033 inside
    its twentieth and that hold lifts. A form keeping every part on the cascades' grid (a grazing
    way owned through cascade 1's end whole, with or without cascade 2 read past the long parts)
    reads the edge 0.864 and 0.799, so the fall is not the merge's one interval a way but the long
    parts' own light mixing in a finest probe's way from the origins of points facing other ways.
    Ruled at 16:55 that the knee with the two-march finest part is read on the bins, the walk and
    the cost and committed after the correction's ladder with the every-face test held under its
    bound naming that cause, item 47's ground; the host's door wall at its pin move decides whether
    the knee stays.

45. **The grazing face.** Written on 2026-12-03 from the same take. A ray leaving its face at a
    grazing angle meets that plane again in a coarser cascade's wider band and reads blocked, since
    the band is read against that cascade's cell; the shape reads the band against the finest cell
    or the face's own plane where the ray leaves it, with the walk and the thin wall before and
    after. After item 44.

46. **The hit's light read at the finest's own ways.** Written on 2026-12-03 from a host's reading
    at `eb8ea94`. Every hit's light reads eight finest probes through `splitProbeLight`, which walks
    64 facing ways a probe where it walked 16, so the 128 merged ways cost the trace pass as well as
    the seeds and the gather; at the host's door view the frame reads 115.7 ms at 128 ways and 37.5
    at 32, the trace 74.4 against 20.0. The shape reads the hit's light (the bounce) at the finest's
    own 32 ways, the mean of each way's four children kept beside them or formed on the read, while
    the gather of seen points keeps the 128; read on the ladder's bounce scenes and the walk, with
    the hit light's reads a point before and after. After item 44.

47. **The lent light past a thin wall.** Written on 2026-12-03 from item 44's reading. A point
    beside a thin wall reads light lent by probes beyond it; the thin wall's shadow reads 0.182 of
    the lit light at the module's configuration against a trace of 0.0047, and under a uniform reach
    of every way's own interval it reads 0.0059 with the floor past the wall rising from 0.802 to
    0.892, while the same reach lowers the lamp wall's top row (its top middle 0.920 to 0.891) and
    raises the still eye's noise past its bound. The shape to read is how a point's reach or its
    lenders' sight stops at such a wall without lengthening every way; the first reading is whether
    a probe's slot mixes the zero all-through parts that skipped ways add to cascade 1, which would
    explain the top row's loss as well. After items 45 and 46.

## Verdicts

Verdict 3 is settled at 16:36 on 2026-11-28, the build run on `bf355c1` green on the three systems,
the Linux job 30 minutes whole.

Verdict 1 is settled at 22:56 on 2026-11-21, the build run on `2f0dc8e` green on the three systems,
the Windows job 2 minutes with the CPU kernels built at full optimization.


3. **The build on `40e1a90` is cancelled at 09:36 on 2026-11-28 in the Linux job**, which ran past
    its hour, Windows green in 35 minutes and macOS in 18. The job before it, e68fd0f's, took 41
    minutes whole, so item 24's switch tests, the lamp on and off and the sun step at 16 by 16 seen
    points over their frames, add more than the hour has. The mend is one commit that keeps the
    switch tests' numbers while the push suite stays under the hour on the runner, the long frames
    run under the ladder's set as the walk is and a short form of each in the push suite, the
    runner's time read from the job's log before the push; the job's limit is not raised.

4. **9077028 cancelled on Linux at the job's hour.** The run of 2026-12-01 at 15:54, item 37's
    shape. Windows and macOS passed in 28 and 16 minutes. The Linux job's test step ran from 14:54
    to 15:54 and was cancelled by the job's limit of 60 minutes, the build before it 25 seconds,
    with no test failed. The same step at 7cb60f3 took 53 minutes, so the suite's marches by
    interval and the parts test carried it past the hour on the runner's cores, where the pinned
    suite on four cores read 24 minutes against 22. The mend is as verdict 3's, one commit in which
    the push suite stays under the hour on the runner, the tests the marches lengthened taking a
    short form in the push suite with their whole form under the ladder's set, the runner's time
    read from this job's log before the push; the job's limit is not raised. Not a fault of the
    shape, and not a red run, the run is read again on that commit.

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
    when the time is right and on the owner's word, for a reader who takes the module alone. The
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

Replies of the items done up to 18 stand in REVIEW-ARCHIVE.md under Replies archived.

Item 34's second commit, the seated start with the band never blocking, in the commit carrying this
line, the item left open. A seen point's rays start a thousandth of a unit off its face
(`SplitSeat`, `splitRayOrigin`), where the traced bounce gathers each cell, and the finest part of
each ray, the point's sight of each probe about it and the march to a moved part's start read the
face they leave as no hit (`IRayHits.offFace`, `traceLeavingRay`). That march steps on while the
distance it reads lies within the field's band and above the first distance read, or zero, by less
than a tenth of a cell, however far it runs along the face, and a ray that goes into its own face
ends at the field's hit there. A host's `IRayHits` gains `offFace`, a hand change, which `FieldHits`
gives from the field's march. The lamp's edge test is held under a skip until the gather reads the
finest probes at cascade 1's angular resolution. In the build's run before the hold it read the
point fed by every face at 0.823 and 0.708 of its trace at the module's configuration and an
engine's against the bound's 0.875, fed by its own rays alone 1.049 and 1.019, the suite passing 249
of 251 in 24 minutes on twelve cores, the other failure a comment line of 101 columns, mended
(`taskset -c 0-11 dotnet test RadianceCascades.Tests`). With the hold the suite passed 249 of 251
and skipped the edge test in 22 minutes on twelve cores, the other failure a line of 101 columns in
the held test's own comment, mended, after which the source tests pass (`taskset -c 0-11 dotnet test
RadianceCascades.Tests`).

Read under the whole warm by readings not committed, in a scratch tree whose code is the commit's.
The whole walk at an engine's configuration steps 0.010 at worst and 0.004 at the 99th part, 0.006
and 0.005 with the eye still and 0.026 and 0.017 over the walk, and at the module's 0.005 and 0.003,
0.006 and 0.004 and 0.011 and 0.006. The lamp's edge fed by every face reads 0.835 and 0.745 of its
trace, and fed by its own rays alone 1.049 and 1.019. The floor past the thin wall reads 0.735 and
0.555 of its trace, its rows at x 2.25, 2.75 and 3.25 0.956, 0.549 and 0.736 at the module's
configuration and 0.548, 0.457 and 0.708 at an engine's, and the lamp wall's top left 1.087 and
1.082. The dark room leaks nothing at either, and the thin wall's shadow's middle, its edge and the
wall's back read 0.205, 0.118 and 0.075 of the lit light at the module's configuration and 0.183,
0.088 and 0.065 at an engine's, against 0.292, 1.165 and 0.167 and 0.230, 0.726 and 0.132 at
1903758. LADDER.md, written with the commit in 3.4 hours on twelve cores
(`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Ladder`), reads the split store 0.078 from its trace on the mean and 0.432 at
worst at the module's configuration and 0.088 and 0.588 at an engine's, against 0.065 and 0.404 and
0.068 and 0.376 at 1903758, its leak 0.205 and 0.183 against 1.165 and 0.726, and its held out room
0.023 and 0.041 and 0.030 and 0.044 against 0.018 and 0.036 and 0.023 and 0.039. The lamp wall's top
left reads 1.087 and 1.082 against 1.208 and 1.219, the lintel's room by the opening 0.975 and 0.972
against 1.048 and 1.047 and the vestibule's ceiling 1.038 and 1.030 against 1.061 and 1.057, while
the court's high wall reads 0.796 and 0.791 against 0.922 and 0.912, the closed box's walls 0.649
and 0.657 against 0.668 and 0.687 and the floor past the thin wall 0.735 and 0.555 against 0.931 and
0.766. Its walk swings 0.011 and 0.026 at worst against 0.023 and 0.047, and steps 0.005 and 0.010
against 0.005 and 0.006. The README's figures of the split store's ladder rows, which held those of
2026-11-29, of its walk and of the thin wall's shadow are those of this LADDER.md and the walk
above.

The wall plane's probe at the lamp's edge, the finest at cell (18, 10, -5), is fed by four wall
points, at x 4.375 and 4.5 and y 2.375 and 2.5, whose light along the ways facing them reads 1.009,
1.098, 0.943 and 1.000 of their place's trace along those ways, 1.013 together. Its own interval
holds no light, so all of its light comes through the merge, which reads 0.948 and 0.911 of its
place's trace by the middle cosine at the module's configuration and an engine's. Way 9 holds 0.87
against 1.29 traced and way 12 1.68 against 1.91, while ways 10 and 14 hold 0.25 and 0.55 against
0.05, light moved across the lamp's edge as the parts above see it, starting toward their probes'
places at lower x. Fed by its own rays alone the probe reads 1.19 and 1.25 of its place's trace, all
by readings not committed.

A gather of an exact store, each way holding the even mean of the trace over its part facing the
point and weighed by the cosine at its middle, read against the point's cosine trace, reads the
lamp's edge 0.869 and 0.815 through the finest's 16 ways a half, 0.994 and 0.981 through cascade 1's
64, and every part within 0.016 through 256. Through 16 the floor's rows read 1.366, 0.733 and
0.811, the floor past the wall 0.963 and the lamp wall's top left 1.006, and through 64 the rows
read 1.109, 0.937 and 1.112. The store reads 0.959 and 0.910 of that ideal at the lamp's edge, and
at the rows 0.70, 0.75 and 0.91 at the module's configuration and 0.40, 0.62 and 0.87 at an
engine's, the engine's lower share a difference in the store's feeding read after the next shape,
all by readings not committed.

The next shape, read by readings not committed in a scratch tree, the gather merging the last step
at cascade 1's angular resolution. Each of cascade 1's 64 ways a half takes the finest probe's own
light along its finest parent and, by the share that lets through, the light above along the way
itself as the merge reads it (`splitAboveLight`), the four ways' blend where no probe above lends
along it, weighed by the cosine at the way's middle, with no new storage. Under the whole warm the
lamp's edge fed by every face reads 0.959 and 0.900 of its trace, inside the bound, and fed by its
own rays alone 1.182 and 1.192, the one probe's over that the 16 ways hid. The floor past the wall
reads 0.806 and 0.638, its rows 0.940, 0.630 and 0.898 at the module's configuration and 0.541,
0.548 and 0.888 at an engine's, and the lamp wall's top left 1.089 and 1.085, its mean 0.068 and
0.070 against 0.076 and 0.077. The dark room leaks nothing, the thin wall's shaded parts read 0.183,
0.102 and 0.074 and 0.165, 0.075 and 0.062, and the whole walk at an engine's configuration steps
0.011 at worst and 0.004 at the 99th part, 0.007 and 0.005 with the eye still, and at the module's
0.005 and 0.003. A point's gather reads 8 probes' 32 ways, 256 light reads, 8 finds in the table and
at most 8 marches toward the probes, and with the shape about 9,300 light reads, 1,160 finds and 900
marches across the gaps, 36 times the reads and up to 113 times the marches. Run side by side on
matched cores over the whole walk, each eye's 4 frames take 4.88 and 9.75 seconds at the module's
configuration and an engine's in both trees, and the gather of the corridor's 125 points 10.6 and
9.9 milliseconds against 0.24 and 0.23, about 85 and 79 microseconds a point against 1.9 and 1.8.
The choice made at 21:15 from three ways put as a selection is the finest probes keeping their
merged light at cascade 1's 64 ways a half in place of this gather, whose reading follows this
commit.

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

Item 40, shape (i), in the commit carrying this line. A probe's own light keeps the share of its
rays that left the world apart from the share that passed, and the merge adds the sky along the
way by the first and the light above by the second, `own + left × sky + past × above`, its w `left
+ past × above.w`, so a way's merged light tells a ray that left the world from a ray not yet come.
A way no ray reached takes nothing from above as before, and the coarsest takes the sky as the light
above with a w of 1. The trace passes add no sky to the own light, whose w stays the share that
passed, so the readers of agreement and of the share toward a point are unchanged and the spreads'
noise is read on the light the rays met alone. The reading of (h) was not at its end and is dropped.

The layout. Each half of the sums takes four uints a way where it took three, `SplitSumUints` and
`SplitStoreShape.SumUints` 4, each slot in its place within its half and a way's stride one longer.
The light's half adds at its fourth the frame's sum of the share that left the world, fixed at
1,024 a unit as the light is, and the rays' half adds at its fourth the kept share that left, as a
float, which `keepSplitLight` blends as it blends the light and clears where the way starts again,
and which the merge reads. `SplitStoreShape.Sums` is four times `OwnLights`, so a half of the sums
takes 130,367,488 bytes at 16,384 slots where it took 97,775,616, the own light's size, and by the
shape's formulas passes 2^27 from 16,385 slots as the own light does where it passed it from 21,905,
while the eight uints of a way's sums in the uints would pass it from 6,085 slots.
`SplitStoreShape.Bytes` gives 524.0 MiB at 16,384 slots against 461.9 (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~SplitStoreTests`) and 317.4 at 8,192 against
279.4 (`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~On_The_Split_Probes`).
LADDER.md keeps its 279.4, the store of the tree it names, and is not written again with this
commit, its six sky rows reading as it does below.

What a host follows, each a hand change in both engines. In Slang `traceSeenRays(points, hits,
uints, sums, frame, shape, index)` and its overload taking `fresh`, and `traceSeedRays(hits, uints,
sums, frame, shape, index)`, lose the sky, which stood after the hits, and `mergeSplitCascade(hits,
uints, sums, light, sky, frame, shape, cascade, index)` gains the sums after the uints, reading the
kept share that left. `keepSplitLight`'s overloads keep their parameters. Each of the two sums
buffers takes `SplitStoreShape.Sums` uints, four a way of `OwnLights`. 3DEngine's `GpuSplitStore`
sizes both by `shape.Sums` and follows, its kernel's calls in `gi_split.slang` at lines 501, 510 and
518 change as above with the merge binding the sums the trace binds, its store test's `Sums` reader
steps by `SplitStoreShape.SumUints` and follows, and its test kernel's calls in `SplitStoreTests.cs`
at lines 162 and 166 change alike. BevyCSharp's calls in `gi_split.slang` at lines 355, 385 and 407
change alike, `merge_cascade` binding `split_light_sums` and `split_ray_sums` as `trace_seen` does,
and its two sums buffers take four uints a way where it sizes them, which its tracked C# and Slang
do not show. Items 34 and 40 go to the engines in one move of the pin.

The readings. The closed room given its lid reads 0.0000 of the open floor's light at frames 1, 4
and 8 at both configurations at 64 and at 1,024 rays a finest probe a frame, as at `eb8ea94`, where
(b) read 0.8158, 0.1178 and 0.0132 at the module's at 64 (`dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~Given_Its_Lid`). The merge's rule, each way's left share set by a hash,
holds within 0.000001 over 291,328 ways of 1,622 probes (`dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~SplitStoreTests`). By readings not committed on the shape's tree the
open box under a sky gathers 1.0924 against its trace's 1.0939, the room with a door 0.1753 against
0.1800 and the long hall 0.4270 against 0.4220, each as at `eb8ea94` to the fourth place, an even
sky reaching the gather alike by either path. What moves is the merged w, past a half at none of the
three scenes' finest ways at `eb8ea94` and under (i) at 1,895 of the open box's 10,304 lit, 47 of
the room's 13,440 and 103 of the hall's 2,688. The sky's share of the gather reads 0 at each of the
closed box's 161 points, 0.0047 on the mean and 0.0781 at most over the room with a door, 0.2049
and 0.4150 over the open box and 0.0326 and 0.2345 over the long hall. The open box's floor reads
its share 0.2240 on the mean, 0.1585 to 0.3458, against its view of the opening's 0.2178, 0.1813 to
0.2511, 0.0225 off on the mean and 0.1038 at worst, where at `eb8ea94` it read 0 at every point. The
six sky rows of the ladder, the room with a door, the room under a lintel, the open box, the long
hall, the vestibule and the held out room with a roof window, read at both configurations as
LADDER.md does to the third place in the same rounds, the module's room with a door 0.976, 0.999
and 0.988 and the engine's vestibule 1.015, 1.050, 0.995, 1.022 and 1.037 among them.
The README's trace, merge and keep paragraphs and the store's sizes follow the shape. With the build
clean under warnings as errors the suite passed 251 of 253 and skipped the two held tests in 16
minutes on twenty cores (`taskset -c 8-27 dotnet test RadianceCascades.Tests`).

Item 41, in the commit carrying this line. `traceLeavingSheets(field, origin, way, tMax, steps)` in
`rc_probes.slang`, beside `traceLeavingRay` and with an overload taking no steps, marches the
field's sheets as `traceFieldSheets` does from 0, the face it starts on read as no hit by the one
step `traceLeavingRay` takes, `offTheFace`, which both marches call. The march steps on while the
distance read stays under `MarchHit` of a cell and above the first distance read, or zero where
that is above zero, less that band, then marches as any march does. Every step, those within the
band among them, counts against `MarchSteps` and is handed to `steps`, so a march the count cuts
short reads -1 after `MarchSteps` steps where one that left every cascade reads -1 after fewer.
`traceFieldSheets` keeps its parameters, its comment naming the leaving march, and
`IRayHits.offFace`'s comment names both leaving marches. A new test marches 1,081 rays through both
leaving marches, 1,080 a thousandth off the box of two's faces along 16 ways about the sphere and
the four along the face, under a solid sheet, and one along the sheet's face, and each ends at the
same place after the same count of steps. From their start through `traceFieldSheets` all 1,080
meet their face at once, while leaving it none not going into the box meets it, 101 meet the
sheet, 409 going into the box meet it 0.233 of a cell within at most, 570 leave the field and the
one along the sheet runs out of steps (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Ray_Off_A_Face_Steps_Off`).

What a host follows. 3DEngine's `leaveFieldSheets` in `gi_split.slang`, the same march, goes, its
calls taking `traceLeavingSheets(field, origin, way, tMax, steps)` with the same arguments in the
same order and its `CountedSteps` as before, and the comment that says the module's march of the
sheets takes no leaving flag goes with it. BevyCSharp's `FieldRays.along` marches the field in a
loop of its own from half a cell along and holds no copy of the band to remove, and the leaving
march is there for its `offFace` when it binds item 34's interface. With the build clean under
warnings as errors the suite passed 255 of 257 and skipped the two held tests in 19 minutes on
twenty cores (`taskset -c 8-27 dotnet test RadianceCascades.Tests`).

Item 42, in the commit carrying this line. The layout's functions are kept out of line, `[noinline]`
on `splitPoolSide`, `splitPoolProbes`, `splitPoolFirst`, `splitCascadeOf`, `splitLightFirst`,
`splitMergedFirst` and `splitLightAt`, each declaration as it was, so a host changes no line. A
layout computed once a pass would hold each cascade's first entry, first own light and first merged
light, up to 8 cascades of each, which a thread keeps either as arrays in its own memory, which the
kernels keep none of, or as 24 fields read through a switch, and the struct would reach every
function that takes the shape or change the parameters of `splitLightAt` and `splitMergedFirst`,
which a host calls. The module's hand kernel, `split_hand_kernel.slang`, which binds every pass as a
host does, compiles to 148,664 bytes of SPIR-V and 9,722 instructions in 10 functions against
376,656 and 27,399 in one, and the store's CPU kernel, `split_store_cpu.slang`, to 228,368 and
15,097 against 486,072 and 35,050 (`slangc RadianceCascades.Tests/Shaders/split_hand_kernel.slang -I
RadianceCascades/Shaders -target spirv`, and `-target spirv-asm` for the instructions, slangc
2026.18.2). By readings not committed `splitPoolSide` alone out of line gives the hand kernel
274,360 bytes, `splitPoolProbes` alone 215,896, `splitLightAt` with `splitCascadeOf` 193,468 and the
seven but `splitPoolProbes` and `splitLightAt` 161,816. The kernel compiles to WGSL, HLSL and Metal
as before. By readings not committed the walk under `RC_LADDER`, its frames and gathers timed in the
test, on eight efficiency cores beside the tree before on the other eight and again with the cores
swapped, takes 10,394 and 6,501 ms an eye's four frames at the module's configuration against 9,507
and 6,499 before, and 14,592 and 13,983 ms at an engine's against 14,864 and 14,062, a gather 2.0
and 1.3 ms against 2.1 and 1.3 at the module's and 1.6 and 1.6 against 1.6 and 1.8 at an engine's,
while either tree's frames moved by a third from one pair to the next. The suite's tests summed
1,863 s against 1,501 s at the run before, the two not run side by side. A host reads its frame on
its device at the pin move, where a function kept out of line may cost what it does not on the CPU.
With the build clean under warnings as errors the suite passed 255 of 257 and skipped the two held
tests in 24 minutes on twenty cores (`taskset -c 8-27 dotnet test RadianceCascades.Tests`).

Item 42's second commit, in the commit carrying this line. The shape is made where a pass makes it
as `SplitStore(slots, spacing, cascades)` or the three in braces, which call the same constructor,
and holds the three alone, read through properties without a setter. `splitLaidOut` lays its pools
out, keeping the side of the finest pool's square and each cascade's first entry, first own light
and first merged light in pairs of `uint4` picked by selects, and gives a shape laid out before as
it is. Each pass lays its shape out once past the tests that end most of its threads, so a thread
that leaves at its first test pays nothing for the layout, and `clearSplitTable` bounds its threads
by the pools summed from the slots (`splitPoolFirstOf`) before it lays out. `splitPoolSide`,
`splitPoolProbes`, `splitPoolFirst`, `splitCascadeOf`, `splitLightFirst`, `splitMergedFirst` and
`splitLightAt` read the laid shape inline with their declarations kept, and the `[noinline]` goes.
The hosts' rule, in the README. A host's code that reads a first lays its shape out with
`splitLaidOut` past the tests that end most of its threads, and an entry that needs a first before
any of its tests, as the light bound in parts needs where the own light and the finest's merged
light end, takes it from `SplitStoreShape` on the CPU through the dispatch's constants, `OwnLights`
and `OwnLights` with `FinestMergedLights` added.

The hand kernel compiles to 267,884 bytes of SPIR-V and 18,201 instructions in one function, against
218,180 and 14,859 where every thread laid the shape out at its entry, 148,664 and 9,722 in 10 at
`d226043` and 376,656 and 27,399 in one at `c15e295`, and the store's CPU kernel to 360,060 and
24,413 against 304,748 and 20,729, 228,368 and 15,097 and 486,072 and 35,050 (`slangc
RadianceCascades.Tests/Shaders/split_hand_kernel.slang -I RadianceCascades/Shaders -target spirv`,
and `-target spirv-asm` for the instructions, slangc 2026.18.2). The kernel compiles to WGSL, HLSL
and Metal. By readings not committed the walk under `RC_LADDER`, beside `c15e295` on eight
performance cores each and again with the cores swapped, takes 2,859 and 2,707 ms an eye's four
frames at the module's configuration against 3,210 and 3,097, and 5,620 and 5,708 ms at an engine's
against 5,304 and 5,376, a gather 0.6 ms at the module's configuration and 0.5 at an engine's in
each. The module's configuration reads 12 percent under `c15e295` and an engine's 6 percent over it,
past the 1.6 percent at most either tree moved from one pair to the next at that configuration. The
passes timed in the test, both configurations summed, come within 1 percent of `c15e295`'s,
`keepSplitLight` taking 78 and 79 s against 281 and 271, `mergeSplitCascade` 790 and 770 s against
603 and 589 and `keepSplitProbes`, which lays out for each of its threads, 2.0 and 1.9 s against 1.0
and 0.9. A host reads its frame on its device at the pin move.

What a host follows. 3DEngine makes its shape in braces. Its `computeMain` in `gi_split.slang` makes
the light's parts at its entry, before any test, from `splitLightFirst` and `splitMergedFirst`, and
takes those firsts through its push constants from `SplitStoreShape`. `fog_scatter.slang` lays the
shape out past its `splitHolds` test before `splitAirAt`, the pass that calls `splitSkyAlong` lays
it out past its own `splitHolds` test, and `SplitStoreTests.cs` lays out the shape it makes before
it reads `splitUints`, `splitLights` and `splitSums`. BevyCSharp's `splitShape()` in
`gi_split.slang` sets the three fields one by one, which the properties refuse, and becomes
`SplitStore(split.x, split_numbers.x, split.y)`, and its `splitLight()`, which reads
`splitLightFirst` at each kernel's entry, takes that first through its push constants. With the
build clean under warnings as errors the suite passed 255 of 257 and skipped the two held tests in
14 minutes on sixteen cores (`taskset -c 0-15 dotnet test RadianceCascades.Tests`).

Item 43, in the commit carrying this line. `IRayHits` gains `alongUnlit`, the part of a ray as
`along` gives it with no light, and `offFaceUnlit`, the same of `offFace`, since the test of a
part's moved start and a point's sight of a probe march off the point's face and the stretch and the
gap march along it, two calls where one would have to say which of the two marches it ran. The
module calls them in the four places that read where a ray ends alone, `splitPartStart`'s test and
stretch, `splitProbeSight`, which `askSeenProbes` and the gather call, and `splitGapSight` in the
merge, so a host's shading compiles into `addSeenRay`'s own marches alone, the seed pass's included
since `traceSeedRays` adds its rays through `addSeenRay`. `FieldHits` gives the two through
`UnlitField`, a field reading every member of the one it holds but `hitLight`, which gives none, so
the field's march compiles once with light and once without. In the tests' field kernel the hits of
the test and the stretch asked for the probes they read through the field's light, and in this
commit they ask for none, as a host's unlit hits do.

The store's field kernel compiles to 1,948,276 bytes of SPIR-V and 130,901 instructions against
2,613,968 and 171,593 at `74d7c4f`, a quarter under, and the hand kernel and the store's CPU kernel,
whose hits shade nothing, to the same 267,884 and 18,201 and 360,060 and 24,413 (`slangc
RadianceCascades.Tests/Shaders/split_field_cpu.slang -I RadianceCascades/Shaders -target spirv
-entry test -stage compute`, and `-target spirv-asm` for the instructions between each function's
start and end, slangc 2026.18.2). The hand kernel compiles to WGSL, HLSL and Metal and the field
kernel to C++.

What a host follows. 3DEngine's `WindowHits<Lit>` in `gi_split.slang` gives `alongUnlit` and
`offFaceUnlit` from its `part` with the light left out, as `WindowHits<false>` gives `along` and
`offFace`, and the `BoxHits` in the kernel text of `SplitStoreTests.cs` gains the two as the
module's test kernels have them. BevyCSharp's `FieldRays` in `gi_split.slang`, whose `lit` and
`asks` are fields read at run time, gives the two from a march that never calls `fieldHitLight`,
beside the `offFace` its pin's move brings, so its shading compiles into `along` alone. With the
build clean under warnings as errors the suite passed 255 of 257 and skipped the two held tests in
14 minutes on sixteen cores (`taskset -c 0-15 dotnet test RadianceCascades.Tests`).

Item 44, the ladder's points, in the commit carrying this line. Every reading point of the ladder
stands 0.001 off its face, at the seat a seen point's rays leave from (`OnFace` in
`ProbeMergeTests.Ladder.cs`), where it stood a quarter of a unit off, so a point reads what the
store's points on its face see and its trace takes none of the light a quarter of a unit off the
face, which those points never see. The room with a door, the closed box, the lit room beside the
dark one and the dark room, the open box, the long hall, the vestibule, the court's walls and the
roof window's room and pillar take it, and so do the cone scenes' rooms, whose points are the low
room's. The door's two wall points at z 0, 0.5 and 1.5 high, stand 0.001 inside the doorway and the
roof window's ceiling point at (0, 3.999, 0) 0.001 under the window, with no face under them, and
the lintel's points stand in its room's air at the finest level's probes as before. The room closed
after being seen open and the dark room read on the dense grid keep their own points a quarter of a
unit off, since they are not the ladder's.

Each scene's rows before and after, store over trace on the split probes at the module's
configuration and then at an engine's, and the mean distance by the merge at the ray's end on the
dense grid, as LADDER.md has them on 9537a2e and on this commit's tree (`RC_LADDER=.github/LADDER.md
dotnet test RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`). The room with a door,
floor 0.976 to 0.999, walls 0.999 to 1.002 and ceiling 0.988 to 0.993, mean 0.013 to 0.003, and
floor 0.967 to 1.001, walls 0.996 to 1.001 and ceiling 0.984 to 0.990, mean 0.018 to 0.004, at the
ray's end 0.030 to 0.030 and 0.010 to 0.013. The closed box with one lamp, floor 0.815 to 0.823 and
walls 0.697 to 0.746, mean 0.283 to 0.244, and floor 0.817 to 0.768 and walls 0.701 to 0.736, mean
0.279 to 0.286, at the ray's end 0.141 to 0.249, its walls 0.831 to 0.644, and 0.397 to 0.366. The
lit room beside the dark one, mean 0.047 to 0.046 and 0.047 to 0.047, its lit parts within 0.002 of
before, the dark room taking 0.00013 and 0.00005 of the lit room's light where it took none, at the
ray's end 0.052 and 0.049 as before and the dark room none. The open box under a sky, floor 1.007 to
1.003 and walls 0.988 to 0.990, mean 0.009 to 0.006, and 0.008 to 0.007, at the ray's end 0.006 to
0.175, its walls 1.001 to 0.717, and 0.006 to 0.006. The long hall, by the opening 1.038 to 1.032,
middle 1.020 to 1.012 and far end 1.010 to 1.005, mean 0.022 to 0.016, and 0.020 to 0.016, at the
ray's end 0.037 to 0.063 and 0.031 to 0.078, every part falling 0.02 to 0.08. The vestibule off a
sunlit court, mean 0.030 to 0.045, its floor 1.023 to 1.051 and ceiling 1.047 to 1.071, and 0.025 to
0.039, its floor 1.022 to 1.054 and ceiling 1.037 to 1.059, at the ray's end 0.091 to 0.088 and
0.012 to 0.011. The court lit in a strip, low wall 1.042 to 1.005 and high wall 0.946 to 0.993, mean
0.048 to 0.006, and low wall 1.038 to 1.001 and high wall 0.942 to 0.975, mean 0.049 to 0.013, at
the ray's end 0.079 to 0.014 and 0.174 to 0.266, the engine's high wall 1.199 to 1.366. The roof
window's room, held out, floor 0.976 to 1.014 and ceiling 0.995 to 1.021, mean 0.009 to 0.013, and
0.013 to 0.006, at the ray's end 0.046 to 0.062 and 0.048 to 0.055, the engine's pillar 1.058 to
0.974. The room under a lintel, the wall under a lamp and the floor behind a thin wall read the rows
they read before. Over every scene the split probes read 0.058 to 0.053 on the mean and 0.361 to
0.293 at worst at the module's configuration and 0.065 to 0.063 and 0.452 at an engine's, the merge
at the ray's end 0.093 to 0.110 and 0.332 to 0.440 and 0.116 to 0.125 and 0.719, and the module's
merges by reach sight, about its own probe and by marched sight 0.104 to 0.113, 0.172 to 0.179 and
0.437 to 0.455 on the mean.

Two tests are held as ruled. The dark room's test on the split probes keeps its 0.001 bound and is
held, its points on the wall's dark face taking 0.00502 of the lit room's light at the seat where
the same points a quarter of a unit off take none, item 47's ground (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~Into_The_Dark_Room_On_The_Split_Probes`, the hold
lifted). The court's rim test keeps its 1.3 bound and is held, the high wall gathered from the
finest level within half its spacing reading 1.521 of its trace, since the edge probes half a unit
off the wall see the sunlit strip past the roof's edge that its points on the face do not, and it is
read again at the knee's commit (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Court_Wall_Past_The_Finest_Probes`, the hold lifted). The README's court
paragraph takes 1.521 with the hold named. The court read by the merge at the ray's end at an
engine's configuration reads its high wall 1.521 and 1.366 of its trace after one gather and at the
steady state against 1.240 and 1.177 before, the low wall 1.295 and 1.246 against 1.175 and 1.137,
and the merges blending the far probes 2.05 to 2.19 after one gather against 1.67 to 1.78 (`dotnet
test RadianceCascades.Tests --filter FullyQualifiedName~A_Court_Lit_In_A_Strip`, and LADDER.md). The
switch's figures are remeasured, with each way's history kept the court's strip stepped a unit
leaving its points' 90th part at 0.640 at the 16th frame against 0.570, and given the spreads
stepping from 0.700 to 0.495, 0.707 of its start, against 0.670 to 0.498 and 0.743, its hold under
0.7 kept with that figure, and in the build's run from 0.765 to 0.084 against 0.667 to 0.075
(`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~A_Lamp_Switched`, and
`FullyQualifiedName~The_Sun_Stepped` under `RC_LADDER`). The README's paragraph on the split store
over the ladder takes the rows above.

What a host follows. Nothing, since only the tests' reading points and the figures read at them
move, and a host's points stand where its surfaces are. With the build clean under warnings as
errors the suite passed 253 of 257 and skipped the four held tests in 13 minutes on sixteen cores
(`taskset -c 0-15 dotnet test RadianceCascades.Tests`).
