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

    Done at `589a4bc`, closed with the commit carrying this line. What remains is a lender's part
    starting within a quarter cell of the point, which sees a different share of a low opening along
    a grazing way than the point does, and the probes' spacing cannot resolve it; the reach along
    grazing ways was read at the knee and taken out, since it lifted a host's door wall by 0.022
    with a third of that an overshoot while it raised the still eye's noise, worsened the ladder's
    mean and failed two of the host's floor tests, and its figures stand in the reply as the record
    of what a reach does and costs; the thin wall's gain under it is item 47's lead.

45. **The grazing face.** Written on 2026-12-03 from the same take. A ray leaving its face at a
    grazing angle meets that plane again in a coarser cascade's wider band and reads blocked, since
    the band is read against that cascade's cell; the shape reads the band against the finest cell
    or the face's own plane where the ray leaves it, with the walk and the thin wall before and
    after. After item 44.

    Closed on 2026-12-03 on its readings with no change, at `589a4bc`'s tree. Of 80 million seen
    rays 4.6 percent end at a part that met its own face's plane, nearly all at a march's first or
    second step on ways under a cosine of 0.1, about one percent of a cosine-weighted gather; the
    item's stated case, a met in a coarser field cascade's wider band, is 0.10 percent of the
    finest's parts and none at the module's configuration outside the lintel. The band against the
    finest cell breaks coarse walls (the closed box's floor at an engine's configuration 0.473
    against 0.768), and the band against the face's own plane removes every own-face met but raises
    the scenes already over their trace and worsens the ladder's mean at both configurations (the
    ten scenes' parts 0.0411 to 0.0439 and 0.0416 to 0.0445) for walk and thin wall gains inside the
    noise; what the self-met ways balance is the long parts' mixing that item 47 reads, where the
    case returns if that reading asks for it. The reply carries the counts, the rows under the three
    shapes and the walks.

46. **The hit's light read at the finest's own ways.** Written on 2026-12-03 from a host's reading
    at `eb8ea94`. Every hit's light reads eight finest probes through `splitProbeLight`, which walks
    64 facing ways a probe where it walked 16, so the 128 merged ways cost the trace pass as well as
    the seeds and the gather; at the host's door view the frame reads 115.7 ms at 128 ways and 37.5
    at 32, the trace 74.4 against 20.0. The shape reads the hit's light (the bounce) at the finest's
    own 32 ways, the mean of each way's four children kept beside them or formed on the read, while
    the gather of seen points keeps the 128; read on the ladder's bounce scenes and the walk, with
    the hit light's reads a point before and after. After item 44.

    Read on 2026-12-04 at 00:40, by readings not committed. The finest's merged light keeping the
    mean of each own way's four children beside its 128 (160 slots a probe) and the hit's light read
    from those 32 means weighed by the cosine at each way's middle cuts the hit light's reads a
    point from 65 to 17 at most ladder points, 249 to 65 at the lamp wall and 520 to 136 among eight
    probes, and costs the ladder's mean 0.0411 to 0.0446 at the module's configuration and 0.0416 to
    0.0469 at an engine's, the court's high wall 0.993 to 0.963, the long hall's opening 1.032 to
    1.044, the closed box's walls 0.746 to 0.724 and its floor 0.823 to 0.806, while the lamp wall's
    worst over (1.112 to 1.096) and the held-out room's mean (0.013 to 0.006) move nearer; the loss
    is the light differing among a way's four children, not the ways cut. Ruled at 00:45 to go in,
    the bounce's angular detail the right trade for the reads on the pass that carries most of a
    host's frame, the stride declared as splitMergedSlots beside splitMergedWays so a host looping
    the ways keeps 128.

47. **The lent light past a thin wall.** Written on 2026-12-03 from item 44's reading. A point
    beside a thin wall reads light lent by probes beyond it; the thin wall's shadow reads 0.182 of
    the lit light at the module's configuration against a trace of 0.0047, and under a uniform reach
    of every way's own interval it reads 0.0059 with the floor past the wall rising from 0.802 to
    0.892, while the same reach lowers the lamp wall's top row (its top middle 0.920 to 0.891) and
    raises the still eye's noise past its bound. The shape to read is how a point's reach or its
    lenders' sight stops at such a wall without lengthening every way; the first reading is whether
    a probe's slot mixes the zero all-through parts that skipped ways add to cascade 1, which would
    explain the top row's loss as well. After items 45 and 46.

48. **The leaving march's band ends at a second face within it.** Written on 2026-12-04 from a
    host's reading at its pin move. `traceLeavingSheets` marches on through the band about a ray's
    start, so a ray meeting a second face within that band, two blocks meeting along an edge or a
    sheet within the band, ends past it, inside a solid or beyond the sheet, and a host lighting
    that hit takes the far side's light; with the host's own part (a face met from behind sending
    back no light) two blocks' edge reads 2 levels of a glow light against 4 and the sheets' room
    0.0544 of the open ground against 0.0604, and with the band ending at a second face within it
    (the first step's band the larger of the distance clamped under zero and the cell's negative hit
    band) the room reads 0.0331, the edge 0 and the pool 1.076. One line, read on the ladder's sheet
    and box scenes, the walk and the thin wall before and after. After item 46, before 47.

49. **Small emitters sampled by too few rays at a hit.** Written on 2026-12-04 from a host's
    reading. Where a host carries its glow lights' light at the split's hits through rays that trace
    meshes, emitters no wider than twice the finest spacing are sampled by too few rays at the
    host's highest quality, a bulb reading 1.57 of its face's light, a rod 1.145 one block out, a
    block 1.26 at 3.6 blocks against 1.02 near, a pool from forty blocks 0.88 of its reading from
    five, a wall past a pillar 0.680 against 0.814. The shape is read here, a hit's rays toward
    emitters under that width taken as a light sample of the emitter's face rather than a hit of the
    ray, or the finest's rays toward such emitters stratified, read on the ladder's lamp scenes with
    the host's six cases as the bar. After items 48 and 47.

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

Item 44, closed on 589a4bc, the ladder's correction. What remains is a lender's part starting within
a quarter cell of the point, which sees a different share of a low opening along a grazing way than
the point does, and the probes' spacing cannot resolve it. A knee was read at f4d572a on a local
branch, deleted when the engine's reading took the knee out, and its figures stand here as the
record of what a reach does and costs. Along a way at a cosine to its point's face under a half
(`SplitReachKnee`), the finest's part ran past the finest's end to that end times the half over the
cosine, at most to the second cascade's end (`splitFinestEnd(shape, way, normal)`), and the second
cascade's part started there, since a way grazing the face leaves the finest's interval a fraction
of a spacing off it, and the light it meets along the face would fall in the parts the probes above
hold from places standing off the face. The finest's part marched `offFace` to the finest's own end
and `along` past it (`splitFinestPart`), crossing no wall standing on the face, where marching off
the face the whole length left the closed room over a coarse field at 0.9474 at its darkest point. A
second cascade whose interval the finest's part covered took a part of no light that lets all
through, so its probe counts the ray and passes the light above on as the ray does. `splitPartStart`
stretched to the second cascade's start where the finest's part ended, and `splitWayCrosses` read a
finest way against the second cascade's end.

With the knee the closed room over a coarse field read 1.0000 at every point (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~Over_A_Coarse_Field`), and a split point's rays
added 467 parts of the second cascade whose interval the finest's part covers (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~A_Split_Points_Rays_Add_Each_Part`). The
corridor's lamp's edge fed by its own rays alone read 1.033 and 1.032 of its trace at the module's
configuration and an engine's against 1.182 and 1.192, within its twentieth, which would lift its
hold. Fed by every face it read 0.885 and 0.793 against 0.964 and 0.893 in the build's run and 0.876
and 0.799 against 0.959 and 0.900 under `RC_LADDER`, and it would be held under its eighth naming a
long part of a finest probe's way grazing its own point's face, which lends that point's light to
every point the probe serves, item 47's ground (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Corridors_Wall_Point`, the hold lifted). The dark room's points on the thin
wall's dark face took 0.00000 of the lit room's light at most against the 0.00502 589a4bc holds, the
lit room reading 0.954 of its trace in the build's frames and the ladder's, which would lift that
hold (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~Into_The_Dark_Room_On_The_Split_Probes`). The court's high wall gathered from the
finest level within half its spacing read 1.521 of its trace as at 589a4bc, since that gather reads
the dense levels, which the knee left as they are, so its test stays held as item 47's second scene
with that figure (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Court_Wall_Past_The_Finest_Probes`, the hold lifted).

By readings not committed, against 589a4bc's tree in the same run, the grazing bin of ways at a
cosine of 0.1 to 0.2 to the face, store over trace at the module's configuration and an engine's,
reads on the room with a door's floor 0.905 to 0.934 and 0.940 to 0.954, on the open box's walls
0.898 to 0.927 and 0.897 to 0.926 and its floor 1.083 to 1.035 and 1.082 to 1.034, on the roof
window's floor 1.214 to 1.095 and 1.103 to 1.048 and its pillar 0.873 to 0.912 and 0.864 to 0.904,
and on the lamp wall's top middle 1.154 to 1.028 and 1.145 to 1.013. The thin wall's shadow's middle
takes 0.182 to 0.042 and 0.164 to 0.033 of the lit light against 0.0047 traced. The lamp wall's
whole parts move 0.02 at most, its top left 1.100 to 1.080 and 1.100 to 1.074 and its top right
0.920 to 0.907 and 0.919 to 0.902.

Walked over the whole corridor with the knee, a fixed point's light stepped 0.012 of its mean at
worst and 0.005 at the 99th part at an engine's configuration against 0.011 and 0.004, moved over
the walk 0.035 and 0.018 against 0.024 and 0.015 and with the eye still 0.008 and 0.006 against
0.007 and 0.005, and at the module's configuration stepped 0.010 and 0.004 against 0.005 and 0.003,
moves 0.014 and 0.007 against 0.011 and 0.006 and with the eye still 0.007 and 0.004 against 0.006
and 0.003, the same in two runs (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~On_The_Split_Probes`). The engine's step bound moved to under 0.013 on
the branch with that measurement and stays under 0.012 at 589a4bc. In the build's run, walking the
first 2 units at an engine's configuration, the still eye read 0.048 at worst against its bound
under 0.048, from 0.025 at 589a4bc in four runs, and 0.044 against 0.023 at the module's, the knee
doubling the noise a still eye sees, so the branch's suite failed that test and the bound stayed as
it is (`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~On_The_Split_Probes`). By
readings not committed, an eye's four frames side by side on equal cores in two rounds take 0.994
and 0.999 of the time without the knee at the module's configuration and 0.989 and 0.986 at an
engine's, a gather 1.1 and 0.9 ms in each, so the trace a call costs no more past the rounds'
spread.

Over the ladder's eleven scenes the split store with the knee read a part 0.057 from its trace on
the mean and 0.296 at worst at the module's configuration against 0.053 and 0.293 at 589a4bc, and
0.068 and 0.528 at an engine's against 0.063 and 0.452. At the steady state, the module's
configuration first, the thin wall's shadow's middle took 0.042 and 0.033 of the lit light against
0.182 and 0.164, and the floor past the wall read 0.743 and 0.590 of its trace against 0.802 and
0.636. The court's high wall read 0.951 and 0.935 against 0.993 and 0.975, the scene 0.030 and 0.040
from its trace against 0.006 and 0.013, farther than the dense grid's 0.014 at the module's. The
long hall's parts read 1.036, 1.020 and 1.015 against 1.032, 1.012 and 1.005 at the module's, the
scene 0.023 from its trace against 0.016. The room with a door read 0.007 against 0.003, the open
box 0.011 against 0.006, the vestibule 0.037 against 0.045 and the closed box 0.239 against 0.244 at
the module's, and the lamp wall's top row 1.080, 0.917 and 0.907 against 1.100, 0.920 and 0.920. The
dark room beside the lit one took 0.00000 of the lit room's light at either configuration against
0.00013 and 0.00005 (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Ladder` on the branch, LADDER.md standing at 589a4bc's rows).

By the engine's reading at a scratch pin on f4d572a, not committed, its door's left wall rose from
0.647 to 0.669 of its reference, a third of that rise an overshoot to 1.92 at one patch, its walk's
still eye read 0.008 and 0.006 against 0.007 and 0.005, and two of its floor tests under an even sky
read 0.983 against 1 within 0.015. So the knee came out, the thin wall's gain going to item 47 to be
read there without lengthening every way, the knee's patch and its ladder rows kept in the session's
scratch for that reading.

What a host follows. Nothing, since the knee never reached main and 589a4bc stands as the last green
commit for the engines' pins, its `SplitStoreTests.cs` and `FieldReadCopiesTests.cs` taking
589a4bc's shaders as they are. The branch's suite ran 257 tests in 25 minutes on sixteen cores, 253
passing, 3 held and the short walk failing (`taskset -c 16-31 dotnet test RadianceCascades.Tests`),
and with the build clean under warnings as errors 589a4bc's suite, whose tree this commit leaves as
it is, passed 253 of 257 and skipped the four held tests in 13 minutes on sixteen cores (`taskset -c
0-15 dotnet test RadianceCascades.Tests`).

Item 45, closed on its readings with no change to the module's code, all of them by readings not
committed on 589a4bc's tree, where a scratch shape behind a setup slot read the march's band three
ways, shape 0 as the module reads it, shape 1 against the field's finest cell and shape 2 against
the face's own plane at the ray's height over it, and shape 0 read every row of LADDER.md as
written. Counted over every scene at both configurations, 4.6 percent of 80.0 million seen rays end
at a part that met its own face's plane. Nearly every such met lies at a march's first or second
step along a way under a cosine of 0.1 to the face, 70 to 94 percent of the ways under 0.05 and 10
to 16 percent of those from 0.05 to 0.1, where a part above the finest starts at 0.4 at a height
under the cell's tenth, and ways under 0.1 carry about one percent of a cosine-weighted gather. A
met in a coarser field cascade's wider band, the item's stated case, is 0.10 percent of the finest's
parts, and none at the module's configuration outside the lintel, whose field holds coarser cascades
at either.

The steady rows' mean distance from their trace under shapes 0, 1 and 2 reads at the module's
configuration and then an engine's on the closed box 0.216, 0.216 and 0.223 and 0.248, 0.568 and
0.256, shape 1 dropping an engine's floor and walls to 0.473 and 0.391 against 0.768 and 0.736 as
rays pass the coarse cells' walls, under the lintel 0.010, 0.034 and 0.011 and 0.009, 0.034 and
0.010, in the long hall 0.016, 0.016 and 0.026 and 0.016, 0.020 and 0.023, its opening rising from
1.032 to 1.045 under shape 2, in the vestibule 0.046, 0.046 and 0.057 and 0.040, 0.049 and 0.048, on
the lamp wall 0.066, 0.066 and 0.068 and 0.065, 0.066 and 0.067, its top row under shape 2 reading
1.077, 0.900 and 0.910 against 1.100, 0.920 and 0.920, in the room with a door 0.003, 0.003 and
0.005 and 0.004, 0.005 and 0.005, in the court 0.006, 0.006 and 0.006 and 0.013, 0.023 and 0.018, in
the open box 0.006, 0.006 and 0.004 and 0.007, 0.005 and 0.004, in the held out room with a roof
window 0.013, 0.013 and 0.008 and 0.006, 0.006 and 0.005, and in the lit room beside the dark one
0.045, 0.045 and 0.046 and 0.046, 0.046 and 0.047. The ten scenes' 32 parts read 0.0411, 0.0434 and
0.0439 on the mean at the module's configuration and 0.0416, 0.0664 and 0.0445 at an engine's.
Behind the thin wall the shadow's middle takes 0.182, 0.182 and 0.177 of the lit light and 0.164,
0.162 and 0.161, and the floor past the wall reads 0.802, 0.802 and 0.789 and 0.636, 0.560 and 0.626
of its trace.

Under shape 2 against shape 0, the build's run of the corridor reads the still eye 0.023 against
0.025 at an engine's configuration and 0.022 against 0.023 at the module's, and the light over the
walk 0.025 against 0.029 and 0.031 against 0.034. The whole walk under `RC_LADDER` reads over the
walk 0.021 against 0.024 and 0.010 against 0.011, an engine's step at worst 0.012 against 0.011, and
the still eye 0.007 at an engine's and 0.006 at the module's under both. The thin wall's dark face
takes 0.00480 of the lit light against 0.00502 and a hold under 0.001. Shape 1 moves an engine's
short walk within its noise and leaves the module's and the thin wall as they are.

What a host follows. Nothing, since the module's code stays as 589a4bc has it, and the case returns
under item 47 if the long parts' reading asks for it.

Item 46, in the commit carrying this line. The finest's merged light keeps past its 128 merged ways
the mean of the four within each of its own 32 ways, 160 float4 a probe (`splitMergedSlots`,
`SplitStoreShape.MergedSlots`), which `mergeSplitCascade` keeps beside the four, and a ray's hit
(`splitHitLight`) reads each probe about it at those 32 means, each weighed by the cosine at its own
way's middle (`splitProbeMeanLight`), while the gather, its fallback and `splitGatherCause` read the
128 merged ways. A hit reads 17 float4 of light a probe at most, the share's one and the 16 means
facing it, against 65, so 136 among eight probes against 520 and 65 at the lamp wall's points
against 249 (by readings not committed on 9f38922's tree, the reads counted at each hit). The store
test's merge reference reads each mean slot within 0.000000 of the four's mean (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~SplitStoreTests`).

LADDER.md, written again on it, reads the split store's parts 0.058 from their trace on the mean and
0.322 at worst at the module's configuration and 0.069 and 0.449 at an engine's, against 0.053 and
0.293 and 0.063 and 0.452 on 9f38922, the ten scenes' 32 parts with the thin wall apart 0.0446 and
0.0469 against 0.0411 and 0.0416, the cost the ruling names. The court's high wall takes 0.963 and
0.944 of its trace against 0.993 and 0.975, the closed box's walls 0.724 and 0.714 against 0.746 and
0.736 and its floor 0.806 and 0.750 against 0.823 and 0.768, the long hall's opening 1.044 and 1.041
against 1.032 and 1.029, and the lintel's deepest 1.036 and 1.035 against 1.023 at both, so at the
module's configuration the court and the closed box read farther from their trace than the dense
grid, 0.021 against 0.014 and 0.269 against 0.249 (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`). The closed box reads as a cost at
both configurations and not the gain the ruling names. The gains are the lamp wall's parts over
their trace, its top left 1.089 and 1.085 against 1.100 at both and its bottom left 1.096 and 1.083
against 1.112 and 1.103, its worst part 0.096 from its trace at the module's configuration against
0.106, though its top middle and top right fall to 0.916 and 0.909 and 0.914 and 0.904 against 0.920
and 0.920 and 0.922 and 0.919, the scene 0.069 and 0.070 from its trace against 0.065 at both and
its worst 0.101 at an engine's against 0.098, and the held out room with a roof window, 0.006 on the
mean at the module's configuration against 0.013 and 0.007 at an engine's against 0.006, while the
thin wall's shadow takes 0.18305 and 0.16488 of the lit light against 0.18161 and 0.16362. Each mean
weighed by the sum of its four ways' cosines in place of the cosine at its own way's middle reads
within 0.001 of it on the ladder's mean, 0.0446 and 0.0471, so the loss is the light differing among
a way's four, the angular detail within a way that the hits give up, and not the horizon's ways (by
readings not committed on 9f38922's tree).

The store lit by itself, the one test whose hits take the store's own light, reads its ten scenes
with the thin wall apart 0.0594 from their trace on the mean at frame 512 at the module's
configuration and 0.0614 at an engine's against 0.0543 and 0.0561, the closed box's walls 0.694 and
0.699 against 0.717 and 0.724, the court's high wall 0.978 and 0.963 against 1.008 and 0.994, and
the long hall nearer, 0.017 and 0.018 against 0.030 and 0.031 (`RC_LADDER=.github/LADDER.md dotnet
test RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`, which runs it, the base by a
reading not committed on 9f38922's tree). The corridor's walk takes none of the store's light at its
hits and reads the same, the still eye 0.025 at an engine's configuration and 0.023 at the module's,
its store 321.4 MB against 317.4 (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~Moves_Between_Steps_Of_The_Eye_On_The_Split_Probes`). The lamp switched and the
sun stepped read as on 9f38922, the second lamp within 0.05 of the steady state from the 5th frame
switched on and the 9th switched off, and the court's strip stepped given the spreads bringing its
points' 90th part from 0.700 to 0.495 by the 16th frame, 0.707 of its start, so that test stays held
(`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Lamp_Switched`, the held test read with its hold lifted in a scratch copy).

What a host follows. A host that sizes the finest's merged light by
`SplitStoreShape.FinestMergedLights` holds 160 float4 a probe, 41,943,040 bytes at the default shape
against 33,554,432, the merged light in one buffer 163,921,920 bytes and passing a binding of 2^27
bytes from 11,877 slots against 12,545, and the store 532.0 MB against 524.0 (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~SplitStoreTests`). A host that loops over a
finest probe's merged ways, as a pass reading the finest's light for fog does, keeps
`splitMergedWays`, 128, and one that indexes the merged light by its own stride takes
`splitMergedSlots`. `splitFinestLight` takes `byMeans` after `byShare`, false for a seen point's
light. A host takes it with its next pin. The suite reads 253 passed and 4 skipped of 257 in 26 m 47
s, on the E-cores beside the ladder's reading (`dotnet test RadianceCascades.Tests`).
