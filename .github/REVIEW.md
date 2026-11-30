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

36. **The gallery's near wall falls under the seeds' fixed order.** Found on 2026-11-29 in a host
    pinned to 6f01782 against its pin to d99169e, the same three views under the default layout with
    no screen layer. View 1 reads 1.01 of the reference at both and the door's left wall 1.04
    against 1.02, but the gallery falls to 0.95 of the reference with its near wall at 0.89 against
    0.98 and 0.99, and its lit pixels under a fifth of the reference rise to 2,520 against 1,851,
    the view's difference panel blue over the whole wall. The only change between the pins is item
    33, so which seeds stand along the gallery's wall under the order fixed by the cell about the
    eye, and which are turned away by the cap, is counted at 6f01782 against d99169e, the cause
    named and the fix read on the three views. After item 34, before item 35.

    A host's pin to 2486498 on 2026-11-30 reads the gallery's near wall at 1.13 of the reference
    where 29384cb read 0.95, the far doorway of its first view 1.42 against 1.26, the view 1.03
    against 1.01, the door's left wall 1.08 and its bottom third 0.73, 0.94 and 1.04; the gallery's
    specks fell from 2,771 to 1,564 and the first view's from 810 to 682. The wall over by 13
    percent with the pools doubled, where it fell under before, is a second count under this item,
    so it stays open for the cause, the probes above lending light from past their intervals as the
    lintel's parts read over, or the pool's probes standing closer than the pressed ones did.

    The count on 2026-11-30, by readings not committed over 96 frames. In the scratch gallery at
    16,384 slots the near wall reads 1.3380 at 29384cb and with the pools alone doubled, 1.3434 with
    the rank alone, at 2486498 and at d99169e, every pool holding its asks in all five, so the
    rank's part is 0.4 percent and the pools' none at that size. At 8,192 unpressed it reads 1.2957,
    1.3380, 1.3104 and 1.3434 in that order, since cascade 1's single pool of 2,304 holds 1,999
    probes while 2,747 are asked within 16 frames and about 300 are taken again each frame and lose
    their light, which the last frame's count of none short misses; pressed by a second view 1.1486
    with 304 short, 1.2496, 1.1606 with 397 short and 1.3180. Neither cause lifts the wall over the
    unpressed read, so the host's 1.13 is the pools filling and the over-reading is the merge's own
    once no pool goes short, item 37, the host's check two scratch reads of its wall, at 29384cb
    with only the pools doubled and at 2486498 with the pools at four times the square. The host's
    check, all scratch at 16,384 slots, disagrees on the rank's part. Its wall at 29384cb with only
    the pools doubled reads 0.91 in two runs, at 2486498 with the pools at four times the square
    1.1401 and the pin itself 1.1255 to 1.1401 over five runs, so the pools' fourfold moves it by
    0.01 and the doubling at 29384cb leaves about 0.22 of the reference to the rank at that wall.
    The item stays open for the finest pool's pressure at the host's gallery at both pins, the seeds
    asked, taken and standing at the last of 96 frames; a pressed pool choosing the wall's seeds
    would be the rank's part there and close the item. The host's 29384cb wall read 0.82 on
    2026-11-29 and 0.72 on 2026-11-30 with no cause found, and after a cold cache 0.7046, four runs
    on 2026-11-30 at 0.70 to 0.72, so the 0.82 is an unread cause on the host's side. The host's
    counts at the wall's frames, 96 after its field was whole, read as follows. The finest pool
    stands 15,360 of 16,384 at both pins with 1,024 free and takes no seed a frame while 2,085 to
    2,133 are asked at 2486498 and 2,581 to 2,676 at 29384cb, so it is pressed and still at both and
    the rank's seed choice does not act at those frames; the coarse pools at 29384cb are full at
    4,356, 1,156, 324 and 100 with about 1,107, 715, 121 and 5 takes asked a frame against 303, 13,
    4 and 0 free, and at 2486498 82 to 94 percent full with at most 6 takes asked, all served. By
    the module's reading of those counts the doubled pools alone at 29384cb hold a frame's coarse
    asks (cascade 1 at most 5,463 against 8,712 less the 544 its room keeps free, cascade 2 1,871
    against 2,312 less 144, cascade 3 445 against 648 less 40, cascade 4 105 against 200), a one-
    frame bound, so the 0.91 does not look like the pools going short; and the 1,024 free is the
    room's floor, a sixteenth of the slots, which the kept bins hold free and a take must fit within
    beside the room left, so a finest pool that is pressed and still never takes a seed again and
    holds the seeds the rank chose while it filled. That is the cause under this item, not yet read,
    fitting the rank carrying the host's wall at 2486498 and the scratch gallery, never pressed at
    16,384 with 5,963 standing, reading it at 0.4 percent. The item closes on the host's seeds taken
    in each of the gallery's first 96 frames at both pins, the finest entries standing in the wall's
    box, and the coarse counts at 29384cb with only the pools doubled.

    The host's three counts, scratch at 2486498 with the uints in two. The gallery's fill takes
    7,550 entries at all three builds, frame 0 the 1,024 free unseeded with 3,369 takes asked,
    frames 1 to 7 seeds 160, 1,662, 1,093, 741, 466, 56 and 3 at 2486498 (4,181, none from frame 8),
    4,154 at 29384cb (none from frame 9) and 4,162 with the pools doubled alone (none from frame
    11), 3,637 entries of the first view and the door holding their slots through the gallery at
    2486498 and 3,450 at 29384cb. The wall's box of 180 cells holds 130 finest entries at 2486498
    and 126 at 29384cb, 7 and 3 with a seed; of the 154 corners the wall's points gather from, 124
    stand at both pins and with the pools doubled, 123 the same cells with the same 2 seeds, 30
    empty at either. The coarse pools at 29384cb with the pools doubled alone stand 7,944 of 8,712
    with 768 free and no take asked at cascade 1, 2,190 of 2,312 with 140 asked, 621 of 648 with 13,
    188 of 200 and 63 of 72 with none, where undoubled the first four are full with 1,081, 745, 118
    and 8 asked. The wall reads 1.1352, 0.7997 and 0.9139 in these runs. So a pressed finest pool
    takes no seed after its fill, the wall's finest corners are the same at the three builds and the
    doubled pools are not short, yet the wall reads 0.91 doubled and 1.13 at the pin; the 0.22 is
    neither the finest pool's seeds nor the pools short, and the item's cause is where the rank acts
    outside the finest pool's take, the asks' order into the coarse pools or the neighbor rule
    weighing the level, counted on the coarse probes the wall's corners merge from at the three
    builds.

    The module's reading of them puts the rank's action outside the finest take in two places, the
    neighbor rule, where a seed leads its 27 cells only where no neighbor asks at a higher level,
    and the seeds that stand, which trace at every frame and feed every coarse probe whose patch of
    2^c cells a side holds them, the seen points' and the seeds' rays both in a way's mean. So the
    wall's corners stand on the same cells with the same 2 seeds while their probes above read other
    light, from the 4,181 against 4,154 seeds taken elsewhere in the gallery and the 3,637 against
    3,450 entries of the first view and the door that still stand. The host's next read is the
    wall's gather split by cascade at the three builds, each cascade's own light kept and the
    others' and the sky's zeroed before the merge, naming the cascade carrying the 0.22, and for
    that cascade alone the probes the wall's chain reads, their rays' counts, own light and the
    finest entries in their patches that traced. The item closes on that.

    The host's wall split by cascade at the gallery's frame, scratch, each part one cascade's own
    color kept with the others' zeroed and every share kept, then the merge and gather again, the
    seven parts summing to the whole within 0.000004. The wall reads 1.1428 at 2486498, 0.8013 at
    29384cb and 0.9203 with the pools doubled alone. By own light, cascades 0 to 5 then the sky, the
    wall's gather takes 0.001, 0.006, 0.687, 0.302, 0, 0 and 0.005 at 2486498, 0.001, 0.002, 0.892,
    0.097, 0, 0 and 0.008 at 29384cb, and 0.001, 0.003, 0.759, 0.232, 0, 0 and 0.005 with the pools
    doubled. Of the 0.22 from 2486498 to the doubled pools cascade 3 carries 0.586, cascade 2 0.394
    and cascade 1 0.015; of the fall to 29384cb cascade 3 carries 0.724 and cascade 2 0.264; the
    finest two carry under 0.02 of either. Cascade 3's share of the wall triples from 29384cb to the
    pin while cascade 2's falls, so the cause is read there, whether the rank's standing seeds fill
    cascade 3's patches that were empty or short before, and whether that is item 37's over in the
    coarse part.

    Each share by its gather puts cascade 2's part of the wall at 0.00171 at 29384cb, 0.00174 with
    the pools doubled and 0.00196 at the pin, and cascade 3's at 0.000186, 0.000531 and 0.000861, so
    the wall's change sits in what its chain takes from cascade 3, about 2.9 times from the
    doubling, which fits cascade 3's pool at 29384cb full at 324 with 121 takes asked a frame
    against 4 free, and 1.6 times more from the rank. The rank's part is not readable from the
    split, since the same probes could hold other rays from the seeds the rank stood in their
    patches, or other probes of the eight could stand and lend, two different fixes; the host's
    second read is on cascade 3 alone at the three builds, each probe the wall's chain reads with
    its standing, the frame taken, its rays' counts, its own light's mean, its merge weight and the
    finest entries in its patch that traced.

    The host's cascade 3 read, scratch at the three builds (2486498, 29384cb, 29384cb with the pools
    doubled), each chain 10 frames after its parts read. The wall's chain reads 36, 28 and 34 to 36
    places of cascade 3 and 30, 13 to 14 and 29 to 31 stand, the pool 607 of 648, 324 of 324 and 613
    to 618 of 648; the place with the largest share at the pin, 6.0 of 37 reads, stands in no frame
    at 29384cb with four others, and stands doubled. The standing probes trace 22,026, 10,392 and
    21,804 rays a frame over the chain's ways and hold 2,025,584, 1,066,652 and 1,862,766. The two
    probes the gallery took read 0.00504 and 0.00464 of own light over those ways at the pin against
    0.00292 and 0.00273 doubled, and four kept from earlier frames 0.82 to 0.92 of the pin's
    doubled; the share by light over cascade 2's reads is 0.2475, 0.0912 and 0.1674 and this run's
    cascade 3 parts 0.000843, 0.000148 and 0.000528. In the patches every standing finest entry
    traced, 983, 904 and 973 to 984, with 594 seen points in all three, seeds 389, 310 and 379 to
    390, and seeds last asked before the gallery 1, 0 and 0 to 1. So the same probes with nearly the
    same rays' counts and the same seen points hold 1.7 times the own light at the pin with ten more
    seeds in their patches; the rank's part is which seeds stand there, not how many, and the item
    closes on the module's reading of what those seeds see and whether the pin's reading or
    29384cb's is the right one.

    By the module's reading of it the rank does not fill cascade 3's patches differently, the same
    probes standing with the same weight, the same rays traced and held and the same finest entries
    tracing in their patches, so the rank's part is in the light those rays bring back, by one of
    two ways with different fixes, the bounce at the rays' hits, which reads the finest probes about
    each hit and so the seeds the rank takes first where most hits ask, or the seeds' own rays as
    origins at other places in the patch seeing other light. The doubling's part is separate and
    countable, half the chain's cascade 3 places not standing at 29384cb and the cascades below
    short. Neither way is item 37's over, which the lintel reads at the first round with no bounce.
    The host's last read before the cause is named splits the two gallery-taken probes' own light
    over the same 1,024 ways by the ray's origin, seen point or seed, and again into the hits' own
    cell light and the bounce they take with the share of hits that find a finest probe, at the pin
    and doubled.

    Closed on 2026-11-30 from the host's per-cell table, no fix. The rank's part is the light the
    rays bring back from their hits, not which seeds stand in the patches. One probe holds the same
    52 seen points and 2 seeds in all three builds, traces 1,937 to 2,063 rays a frame, holds 96,134
    to 97,547 and comes back lit on 419 to 432 of its 1,024 ways in every build, yet reads 0.00368
    at the pin, 0.00199 at 29384cb and 0.00270 with the pools doubled; another holds 81 seen and 12
    seeds at both 29384cb builds and reads 0.00165 against 0.00273 doubled. Each hit's own light is
    the same scene's in all three; what differs is the bounce a hit takes (splitHitLight), the mean
    of those of its eight finest probes that stand and none where none stand, and the rank stands
    the seeds the hits ask for, so fewer hits come back with no bounce, while the doubled pools
    stand more of the coarser cascades the finest probes take their light from. Where a patch's
    seeds do differ they move its light either way. So the pin's reading is the right one of the
    three and 29384cb's the short one; the merge's over at the lintel is item 37's, the merge the
    same in all three builds. The last host read is withdrawn. The close goes under this item in
    Replies with the light table's tie commit, and the item is archived the tick after that commit
    is green.

37. **The merge reads over the trace once no pool goes short.** Found on 2026-11-30 under item 36's
    count. With every pool holding its asks a host's gallery near wall reads 1.13 of the reference
    where it read 0.95 with cascade 1's pool short, its far doorway 1.42 against 1.26, and the
    lintel's parts read 1.075, 1.055 and 1.097 of their trace at 2486498 against 1.074, 1.052 and
    1.091 with 2,212 short, so the merge with full pools reads over by 5 to 13 percent where the
    probes above lend light from past their own intervals or a parent's far rays reach a part they
    do not see. A count first, the wall's light split into the store's part above the finest cascade
    and the finest's own at a pin, and the lintel's parts the same, then the fix at the merge's
    weights by what each probe above sees, read on the gallery's wall, the lintel's parts and the
    ladder, the walk's bound and the dark room held. A host's scratch read of the finest's merged
    light at its gallery wall splits it into 0.0007 of its own and 1.1267 from above of 1.1305 at
    2486498, and 0.0004 and 0.7017 of 0.7213 at 29384cb, the finest's own 0.06 percent at both, so
    the over sits in the part from above. After item 28's sums and draw read.

    The count's first round on the lintel, by readings not committed, puts the deep room's inside
    over in cascades 1 and 2 from x 4 to 10, mostly the test's light table, where a field cell of
    0.5 across a slab 0.5 thick takes its outer sky-lit face on a tie; with ties taken toward the
    room the inside ceiling's first round goes from 2.40 to 1.04 of the trace, the walls from 1.41
    to 1.14 and the floor from 1.32 to 1.22, the outside at 1.005 and 0.994 either way, and what
    remains is the floor's and walls' sky through the opening in cascades 3 and 4 at about 1.20 of
    the trace. So the lintel's over is not the gallery wall's cascade 3 rise under item 36; whether
    the ties account for the parts' steady 1.075, 1.055 and 1.097 is read in a full run at both
    configurations.

    The count's full run, by readings not committed, puts the parts at 1.0751, 1.0548 and 1.0971
    with the finest's own at the trace's; in points the over by cascade is 2.5, 1.1 and 4.0 at the
    opening (cascade 1, cascade 2, the sky of 3 and 4), 1.6, 3.9 and 0 between and 2.1, 5.7 and 1.8
    deepest. The light table's tie moves the deep room's faces a lot but the parts only to 1.0732,
    1.0502 and 1.0853, and the eight probes' weights add 1.4 to 2.9 points on the first round over
    the probe at half the cell alone (1.0471, 0.9552, 0.9523). Ruled on 2026-11-30: the table's tie
    goes in a commit of its own, test and ladder only, before the merge's; the next count is the
    lintel mirrored along x at both configurations, which names the merge's half-spacing start
    toward minus x, y and z if it reads under where the standing reads over, the eight probes'
    weights otherwise.

    The mirror count, by readings not committed at b75db3f, the lintel mirrored along x at 8,192
    slots with ties toward the room, the trace mirroring to the fourth place. At the steady state
    the mirrored room reads 1.0535 by the opening, 0.9748 between and 1.0347 deepest against the
    standing room's 1.0732, 1.0502 and 1.0853, the same at an engine's configuration; at the first
    round 1.0568, 0.8956 and 0.9433 against 1.0604, 0.9780 and 0.9774, and with the probe at half
    the cell alone 1.0526, 0.8742 and 0.9135 against 1.0462, 0.9536 and 0.9484. The eight's weights
    add the same in both rooms, 0.4 to 3.0 points, so the gap is the probe at half the cell's. By
    cascade in points, mirror against standing, cascade 2 reads minus 1.9 against 1.0 by the
    opening, 1.5 against 3.6 between and 1.1 against 4.9 deepest, and between's sky minus 5.1
    against minus 0.1, while cascade 1 moves 0.2 to 0.6. So the x lean of the merge's start carries
    2.1 to 3.8 points of cascade 2's over; the mean of the two rooms, 1.063, 1.013 and 1.060, leaves
    about 6 points at the opening and deepest for the lean along y or the weights. In
    splitAboveLight the lean weights 0.75 and 0.25 are the right trilinear weights, but the probe at
    half the cell takes its 0.42 whole while the other seven are cut by the share toward them and by
    agreement, so the read leans to the one half a spacing toward minus at an even cell, and a point
    and its mirror climb through probes on different sides. Ruled on 2026-11-30, two scratch counts
    at both rooms in this order, the probe at half the cell weighed by its share toward it as the
    other seven are, then the eight by lean alone as the bound of what the cuts cost; a count that
    closes the gap goes on to the dark room, the thin wall, the walk's bound and the gallery's wall
    before it becomes the fix.

    Neither weighing closes the gap, by readings not committed at the module's configuration. With
    the probe at half the cell weighed by its share toward it the merge collapses, the standing room
    at 0.5103, 0.2846 and 0.1991 and the mirror at 0.6506, 0.4434 and 0.3359, since where that share
    is none for all eight a way takes nothing from above; with the eight by lean alone the standing
    room reads 1.1875, 1.2741 and 1.2143 and the mirror 1.0530, 1.0636 and 1.1372, the gap growing
    to 13.5, 21 and 7.7 points and the over to 19 to 27. So the cuts take most of the over out
    rather than causing it, and neither goes on. The mirror count's premise is corrected. The
    store's lattice and its nesting are symmetric about x = 0.125, half the finest spacing, not
    about 0, a probe of cascade k standing at cell times spacing less half of (spacing less 0.25),
    so x to 0.25 less x maps cell c to 1 less c at every cascade, an even cell to an odd one, and
    the start's lean has no direction over a room. A mirror about 0 is that symmetry with a shift of
    0.25, so if the store's rules are symmetric the mirrored room reads as the standing room moved
    0.25 along x against the lattice, and the gap of 2.0, 7.5 and 5.1 points is the reading's
    dependence on where the room sits against the world-fixed lattice, not a lean. Two checks run,
    the room shifted 0.25 along x against the mirror's figures and the room mirrored about 0.125
    against the standing's.

    Neither check holds, by readings not committed. The room shifted 0.25 along x reads 1.0455,
    1.0086 and 1.0425 at the steady state, not the mirror's 1.0535, 0.9748 and 1.0347, and the room
    mirrored about 0.125 reads 1.0844, 1.0135 and 1.0697, not the standing's 1.0732, 1.0502 and
    1.0853, so the store's reading is not symmetric under its lattice's mirror and that asymmetry is
    the count. It shows at the first round in cascade 3 between, both mirrors reading 0.3177 and
    0.3268 of the trace's 0.4725 and both rooms on the standing side 0.3741 and 0.3686, so a
    direction moves it by 5 to 6 points whichever way the room sits while a shift of 0.25 moves it
    by 0.5; the shift alone moves the steady state by 2.8, 4.2 and 4.3 points, the lattice-place
    figure. The way layout and its nesting are symmetric under the mirror, the concentric map, the
    octahedron, the 2 by 2 blocks of ways above and the probe at half the cell; what is not is a
    floor at an exact tie, the finest probes standing at multiples of 0.25 and the coarser at
    multiples of 0.125, all on the faces of the field's cells of 0.125, where a march or a cell
    lookup starting on a face takes the cell on its plus side, which the mirror turns to the minus
    side. The check running is a mirror pair moved off those faces, the room shifted 0.01 along x
    and its mirror about 0.125; if the two read alike the asymmetry is the ties at the faces and the
    floor that takes them is found before any fix.

    The ties at the faces are not it, by readings not committed. The room shifted 0.01 along x reads
    1.0762, 1.0518 and 1.0843, within 0.3 points of the standing room, and its mirror about 0.125
    1.0852, 1.0122 and 1.0676, within 0.2 of the mirror at the faces; every room stands the same
    probes, 4,532, 4,516, 1,176, 272, 64 and 24 by cascade with none short. What the mirror changes
    and the 0.01 shift does not is the draw of each seen point's rays, a point drawing its way a
    frame from a sequence offset by a hash of its index and turned onto its normal by a frame that
    is not mirror-symmetric (splitRayWay), so the mirrored point casts a different set of rays over
    the round's 64 frames and a coarse way of cascade 3, 2,048 to a probe, is filled by few of them;
    the shift of 0.25 keeps the draws and moves every point a finest cell against the coarser
    probes, changing the binning. The count running rotates the seen points' indices by 7,919 in the
    standing room and its mirror, drawing every ray anew and changing nothing else; if the standing
    room moves by about the mirror's gap, the gap is the draw's noise at 64 frames and the over of 3
    to 5 points both rooms share is what this item counts.

    The mirror's gap is the draw's noise, by readings not committed. With every seen point's rays
    drawn anew by rotating the points' indices by 7,919 and nothing else changed, the standing room
    reads 1.0786, 1.0126 and 1.1911 against 1.0732, 1.0502 and 1.0853, moving 0.5, 3.8 and 10.6
    points, and the mirror about 0.125 1.1025, 1.0533 and 1.0919 against 1.0844, 1.0135 and 1.0697,
    moving 1.8, 4.0 and 2.2, where its gap to the standing room was 1.1, 3.7 and 1.6; at the first
    round the standing room moves from 0.9780 to 0.9124 between and from 0.9774 to 1.1667 deepest,
    most of it in cascades 3 and 4, whose ways number 2,048 and 8,192 to a probe and take few of the
    round's 64 frames of rays. The start has no lean measurable apart from that noise. All four
    readings read over, by 7.3 to 10.3 points by the opening, 1.3 to 5.3 between and 7.0 to 19.1
    deepest, 8.5, 3.2 and 11.0 on their mean, and every lintel figure under this item from one draw
    carries that spread, as does the ladder's lintel row. Running is the over's mean and spread over
    eight draws at 64 frames a round and two draws at 256; if the spread falls with the frames and
    the over with it, the over is a bias of few rays through a rule that reads a way's few rays (the
    agreement, the restart at SplitAgainRays), not the merge's weights, and if the over stays at 256
    it is the merge's and the fix is read against the mean of draws.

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

## Verdicts

Verdict 3 is settled at 16:36 on 2026-11-28, the build run on `bf355c1` green on the three systems,
the Linux job 30 minutes whole.

Verdict 1 is settled at 22:56 on 2026-11-21, the build run on `2f0dc8e` green on the three systems,
the Windows job 2 minutes with the CPU kernels built at full optimization.

1. **The Windows job runs the tests past its 30 minutes.** In run 44943704829 on `d446283`, read at
    21:57 on 2026-11-21, `test (windows-latest)` built in 18 seconds, began the tests and was
    stopped at its time limit 30 minutes after its start with no test's result printed, while Linux
    and macOS passed in 5 and 4 minutes. The job's time has grown over the day's pushes, 16 minutes
    on `41f0e09`, 28 on `0f0ff99`, past 30 here, so the tests added since cost Windows far more than
    the others. Run the suite on Windows by its log (the trx of an earlier green run names each
    test's time) or time the newest tests one by one, name which take minutes there and why (the
    fine traces of the closed room and the vestibule's kind, a kernel's compile, threads), and mend
    the cost, a coarser trace where the bound allows or the heavy cases behind one shared fixture. A
    larger limit is no mend. Settled when a run passes on the three systems with the Windows job's
    minutes stated.

3. **The build on `40e1a90` is cancelled at 09:36 on 2026-11-28 in the Linux job**, which ran past
    its hour, Windows green in 35 minutes and macOS in 18. The job before it, e68fd0f's, took 41
    minutes whole, so item 24's switch tests, the lamp on and off and the sun step at 16 by 16 seen
    points over their frames, add more than the hour has. The mend is one commit that keeps the
    switch tests' numbers while the push suite stays under the hour on the runner, the long frames
    run under the ladder's set as the walk is and a short form of each in the push suite, the
    runner's time read from the job's log before the push; the job's limit is not raised.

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

Replies of the items done up to 18 stand in REVIEW-ARCHIVE.md under Replies archived.

Items 19 and 20, the finest probes from the view kept and the cascades above on fixed world grids
that feed the merge alone, in the commit carrying this line, one commit for the two since the
keeping's count of ages and the fixed grids' keys share the clear and the entry's layout. Every seen
point asks for and gathers from the finest cascade's probes at the store's spacing, 0.25 by default,
on a grid fixed in the world, and each cascade above stands on a fixed grid of twice the spacing of
the one below and is never gathered from. The level by distance from the eye goes, and with it the
overlap's blend and its second trace. A probe is kept until its pool presses. `clearSplitTable`
counts each probe in its cascade's bin of how many frames ago it was last asked for, a bin a frame
for the first 16 and one for each doubling past them, and `keepSplitProbes` keeps the bins from the
newest while they leave the pool room for twice the probes taken in it the frame before and for a
sixteenth of its entries, at most half, so those asked for longest ago go first and every probe
asked for the frame before stays. A probe's key holds its cascade and nine bits of its cell along
each axis and its entry keeps the whole cell, so a probe whose key would read back about the eye as
another cell is freed. The pool's test holds 200 points' probes through 200 frames no point asks for
them, and as eleven groups more ask in turn the groups standing are the latest, each whole, and a
fixed point's gathered light reads the same within a millionth from three eyes along a line of
points (`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~SplitStoreTests`).

The hand's change. `SplitStore` keeps the slots, the spacing and the cascades and loses the levels,
the reach and the age, its default 6 cascades. `clearSplitTable` takes the `SplitFrame`. An entry is
8 uints, `SplitEntryUints`, and the counts 32, four a cascade for up to 8, the ages' counts of both
parities after them, `SplitAgeBins` a cascade, all of which a binding sizing its buffers by
`SplitStoreShape.Uints` and `Lights` takes without change. `SplitStoreShape.Bytes` gives the memory,
157.3 MB at the default of 16,384 slots and 6 cascades, where 5 levels of 4 cascades took 104.9 MB,
and 78.6 MB at the walk's 8,192 (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~SplitStoreTests`). `splitLevelLight` becomes `splitFinestLight`, and
`splitLevelOf` and `splitLevelAt` go.

The whole walk steps 0.076 at worst and 0.005 at the 99th part at an engine's configuration and
0.007 and 0.004 at the module's, where it stepped 0.609 and 0.249 and 0.360 and 0.220, the eye still
between readings 0.011 and 0.006 and 0.007 and 0.005, and the short walk 0.031 and 0.018 and 0.027
and 0.013 (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~On_The_Split_Probes`). At the last eye the store stands 7,665, 1,740, 474, 114,
32 and 8 probes by cascade at an engine's configuration, 6,129 of the finest asked for at its last
frame and the others kept from the eyes before, those asked for taking 4.1 rays a frame each at the
mean, and 3,009, 756, 222, 48, 16 and 8 at the module's, all asked for. By a reading not committed,
the engine's worst step falls at the wall's points half a unit high from 4 to 6 along the corridor
as the eye crosses -3.25, and with the field held still about the corridor's middle the walk steps
0.015 and 0.005, and with the seen faces held as well 0.010 and 0.005, so what is left past the
rays' noise is the engine's field snapping about the eye. The wall's point at the lamp's edge reads
1.050 and 1.089 of its trace fed by every face and 1.011 and 1.020 fed by its own rays, where its
own level read 1.197 and 1.127 and 0.983 and 0.983 (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~At_The_Lamps_Edge`).

The split ladder reads 0.127 from the trace on the mean and 0.430 at worst at the module's
configuration and 0.125 and 0.421 at an engine's, where it read 0.107 and 0.459 and 0.108 and 0.459,
the leak 0 and the held out room 0.018 and 0.062 and 0.027 and 0.087. By scene at the module's, the
court falls from 0.109 to 0.052 and the room with a door from 0.020 to 0.012, the lintel rises from
0.316 to 0.341 and the lamp's closed box from 0.397 to 0.418, and the vestibule rises from 0.047 to
0.132 and the long hall from 0.040 to 0.083, every part of either above its trace
(`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Ladder`). A scene's points stand about one to a finest probe, 1.0 to 1.1 rays
a probe a frame, so they ask for nearly as many probes of the second cascade as of the finest, and
the pools, each a quarter of the one below, fill in the court, its finest and second, and under the
lintel, its second and third. By a reading not committed, a store of 32,768 slots that holds every
probe asked for reads the court 0.052, the vestibule 0.132 and the long hall 0.083 as before and the
lintel 0.368, its second cascade standing 4,516 probes beside the finest's 4,532, so the rise is not
the pools'. Under the levels by distance a far point's rays went to its own level's probes, and on
the fixed grids every point's rays share the coarse probes, so the likeliest reading is the lintel's
carry-over over a wider span, a probe above that a vestibule's or a hall's probe sees holding the
far parts of the rays of the court's or the opening's points. The lintel's item after 21 to 24 is
where it is mended.

Three things for the reviewing session's word. The key's nine bits a cell along each axis bound the
store at 254 of the finest spacings from the eye, 63.5 at the default 0.25, where the levels by
distance held 254 of the coarsest level's, 1,016, and a point past it asks for nothing and gathers
nothing, so a binding with a far view needs a coarser spacing or a wider key, a third uint a slot of
the table. The pools are each a quarter of the one below, as the probes of a surface the eye's
pixels cover are, and by a reading not committed the corridor at an engine's configuration asks 36
and 20 probes of its two coarsest pools, which hold 32 and 8, so some probes below them take no
light from past their own interval. The default store takes 157.3 MB, each cascade's ways and sums
the same share as the finest's.

**Verdict 3.** The switch test runs whole where RC_LADDER is set, as the walk does, and the push
suite reads the given spreads alone after 32 frames, over 24 frames against the mean of the last 8
of 56, with the job's limit as it was. The short form reads the lamp within 0.05 from the 13th frame
switched on and the 10th switched off, 0.024 and 0.027 at the 16th, the floors 0.006 and 0.004, and
the strip's 90th part 0.858 to 0.486 by the 16th, where the whole form reads the 12th and 12th,
0.033 and 0.036, and 0.851 to 0.493 (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Lamp_Switched`, the whole under RC_LADDER). The job's log answers this
session's token with 403, so the runner's time is read from the jobs' step times, the test step at
40:31 on Linux, 27:00 on Windows and 14:56 on macOS for e68fd0f and past 59:42, 34:18 and 17:27 for
40e1a90. The short form takes 259 seconds of a desktop's processor time against the whole's 949, a
little over a quarter, which by those step times puts about 5 to 7 minutes on the Linux job over
e68fd0f's, about 46 to 48 minutes for its test step. Pushed at 11:00 on 2026-11-28 as 4527b67 after
the check; the run is read next tick and the Linux job's test step beside the 40:31 of e68fd0f.
Review of the run on 4527b67, 46133091888, green at 12:01 on 2026-11-28: the Linux job took 59:57 of
its hour and its test step 59:30, against the 46 to 48 minutes sized, so the suite holds by half a
minute and the next test added cancels it. The verdict stays open for a second cut before any other
push, the push suite's test step on Linux at 45 minutes or less, the frames and seen points of the
tests that grew since e68fd0f read by the trx of this run, the long forms under the ladder's set;
the job's limit is not raised. The second cut is in 422420b with the trx uploaded on every run. The
suite's processor time was 2,799 s at e68fd0f against 3,207 at 4527b67, the split tests grown by
about a ninth each from item 24 and the switch's 92 s new; the tests' independent parts run side by
side, five tests from 1,115 to 636 s with their output unchanged, the whole suite 24:03 on four
pinned desktop cores against 30:24 before, which puts the Linux step at about 44 to 47 minutes.
Pushed at 13:58 as the lintel's commit; the run's step time and its trx size the next cut, a short
form of the turned surface's 160 steady frames, if the step reads past 45. The run on 422420b,
46147265869, is green with the Linux test step at 47:42, 12 minutes under the hour and past the 45
asked, so the turned surface's short form goes in item 26's commit, sized by this run's trx, and the
verdict settles on the run that reads 45 or less. The third cut is in bf355c1, the turned surface at
48 steady frames and the wall point's every-face store warmed 64 frames, the long forms under the
ladder's set, the pinned suite 1,252 s against 1,450, about 41 minutes on Linux by the ratio; its
run settles the verdict if the step reads 45 or less. Settled at 16:36 on 2026-11-28: the run on
bf355c1, 46157966905, is green with the Linux job at 30 minutes whole, Windows 16 and macOS 10.

**Verdict 3, the second cut.** Run 46133091888 keeps no trx, since the upload step ran only for a
job failed or canceled, and in this commit it runs always so a green run's times by test are read.
The Linux job's test step read 48:42, 45:19, 36:24 and 40:31 for a99aae0, 4485327, 1dc336e and
e68fd0f against 23:57, 22:29, 18:37 and 27:00 on Windows, about twice Windows' but 1.50 times it for
e68fd0f, and 59:30 against 27:54 for 4527b67 (gh api repos/{owner}/{repo}/actions/runs/<id>/jobs).
By readings not committed, e68fd0f's suite and the tree's run side by side on a desktop took 2,799
and 3,207 seconds of processor time, the tree's 14.6 percent over, and the tests that grew are the
split store's by about a ninth each, the wall point at the lamp's edge 381 to 424 seconds, the walk
223 to 247, the surface turned into view 145 to 161, the closed room over a coarse field 92 to 101
and the wall under a lamp 48 to 56, with the switch's 92 added. The suite runs one test at a time
for 1,512 of its 1,552 seconds, and a store's kernel runs a dispatch on one thread, so on four of a
desktop's cores (taskset -c 0,2,4,6) the suite took 1,824 seconds, which 4527b67's 59:30 puts at
1.96 seconds of the Linux runner's each. The cut runs side by side what a test ran one after
another, the wall point's four reads, the walk's two configurations, the coarse room's four stores
and each switch case's two stores, and the dense walk over four threads where it took two, each test
printing what it printed before, and takes those five from 1,115 to 636 seconds on the four cores,
the suite to about 1,345 and the Linux step to about 44 minutes, or 41 at Linux's usual twice
Windows', with the job's limit unchanged. The walk's comment had kept 5 minutes and 108 seconds from
an earlier tree, where it takes 11 minutes whole and 128 seconds short on a desktop.

**Verdict 3, the third cut.** By run 46147265869's trx the Linux runner's tests took 2,989
seconds, the wall point at the lamp's edge 531 of them and the surface turned into view 395, 1.7
and 2.1 times their 307 and 185 within the suite's run on four of a desktop's cores (taskset -c
0,2,4,6), the step 1.97 times that run's 1,450 (gh api
repos/{owner}/{repo}/actions/runs/46147265869/artifacts). The turned surface's short form reads
each face against its light 48 frames on in place of 160, after the same 32 before the turn, and
takes 111 seconds on the four cores against the whole's 227, its faces settling at frames 10 and
11 against 11 and 12 and 31 and 49 of them dark at the first frame against 35 and 55. With it
alone and the closed room's 51 seconds the step would come to about 46 minutes, so in the build's
run the wall point's store fed by every face is warmed 64 frames in place of 256, reading 1.066
and 1.034 of the trace against 1.088 and 1.040 under a bound of 1.125, the test taking 93 seconds
against 307. The suite comes to about 1,193 seconds on the four cores and the Linux step to about
39 minutes at 1.97, the long forms under RC_LADDER and the job's limit unchanged, and the
workflow's limit comment takes run 46147265869's 13.4, 20.3 and 47.7 minutes.

Item 34's first commit, the merge's march across the gap to each probe above, in the commit carrying
this line, the item left open for the umbra's remainder. Each probe above but the one at half the
cell, where it lends light along a way, is weighed too by how much of the gap the field's march
passes from where the probe's interval ends along the way to where that one's interval starts
(`splitGapSight`), all of it where the march meets no surface or meets one within half the slack of
either end of the gap, none where it meets one farther than the slack from both and a share rising
evenly between, the slack an eighth of the probe's spacing. The merge pass takes the field's hits as
the other passes do, `mergeSplitCascade(hits, uints, light, sky, frame, shape, cascade, index)`, so
a host binds the field in the merge pass, a hand change. The one at half the cell is not marched,
since it holds the next parts of the probe's own points' rays, which crossed the gap themselves.
Marched too, by readings not committed, it took every probe above from 522 of the closed room's
7,912 ways of cascade 0 that let light through, 261 where the probe stood on a face's plane with its
interval's end free and 261 where that end lay inside a wall, and from 624 of 3,516 in cascade 1,
each of them with the one at half the cell lending.

With a surface met at the gap's start read as met, the whole walk at an engine's configuration
stepped 0.042 at worst against the bound of 0.012 and 0.004 at the 99th part, and 0.007 at worst
with the field held at the first eye's snap, so the step came of the field's snap about the eye.
Between the eyes at 6.75 and 7, with the field alone changed, 1,109 of cascade 0's 197,600 ways and
1,172 of cascade 1's 198,144 changed their sight by over a tenth, 86 of cascade 2's and none above,
most of them gaps starting where the field's cell went from 0.25 to 0.5, whose march meets a surface
within a tenth of its cell at once, all by readings not committed. With the start's half slack
passing, the whole walk steps 0.006 at worst and 0.003 at the 99th part at an engine's configuration
and 0.004 and 0.003 at the module's (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~On_The_Split_Probes`), and by readings not committed the shortcut swing
at the two worst points falls from 0.046 and 0.038 to 0.0001 and 0.0003.

The start's pass gives back part of the umbra. In the host's penumbra scene on the CPU kernel, the
mean from 1.3 to 1.9 against a trace of 0.00095 read 0.0108 at the module's configuration and 0.0103
at an engine's with no march, 0.0070 and 0.0040 with the start read as met, and 0.0083 and 0.0050
with it passing, five to nine times the trace. About the umbra the ways it passes weigh 3.8 percent
of cascade 0's weight by the share let through, half of them starting inside the wall and half in or
under the floor, and 0.8 percent of cascade 1's, mostly the floor, all by readings not committed.
The host reads its floor test at the pin, and if it still fails, the field read for the march at
cells fixed in the world, the 0.25 cascade alone or a world-fixed read of the coarser one, is the
next try under this item before item 36.

The ladder holds a floor behind a thin wall beside a lamp in its standing, a wall a quarter thick
and half a unit high between a lamp and a floor 15 a side, read as the shadow's middle and edge, the
floor past the shadow and the wall's back from an eye above the floor past the wall. The scene sets
the shadow's parts and the wall's back as shaded, read in the dark room's leak form after one gather
and at the steady state as their light on the mean over the scene's lit light, the light traced to
the floor past the shadow, and any part of any scene whose trace on the mean is under a fiftieth of
the lit light is read so too, so no cell prints Infinity or NaN. The fiftieth alone left the shadow
a ratio at the steady state, since its parts hold 21 of the scene's 36 points and the wall's back 6,
and their traces at 1.8, 1.2 and 14 percent of the floor's clear a fiftieth of the mean over every
point. At the steady state the split store lends the shadow's middle 0.535 of the lit light and its
edge 2.199 at the module's configuration and 0.398 and 1.275 at an engine's, against 0.018 and 0.012
traced, and the wall's back 0.513 and 0.495 against 0.143, where the dense grid's merge at the ray's
end lends 5.629, 4.429 and 0.512 and 2.499, 3.329 and 0.346. The split's leak column carries the
edge's 2.199 and 1.275 and falls as this item is fixed. No other scene has a part under the
fiftieth, and the split reads 0.070 on the mean and 0.346 at worst at the module's configuration and
0.073 and 0.369 at an engine's against 0.072 and 0.349 and 0.072 and 0.372 at 6f01782, the new
scene's floor past the shadow 0.011 and 0.080 from its trace, and the dense grid 0.096 and 0.329 and
0.116 and 0.727, the last its floor past the shadow at 2.068 of its trace
(`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Ladder`).

The cost on the CPU kernel under the lintel over 64 frames after 16, side by side and by readings
not committed, is 167.2 s for the merge pass against 129.1 s with no march, and 239.4 s for all the
passes against 204.6 s, the standing the same in both, 2,448, 1,797, 559, 154, 43 and 21. The
start's pass changes the march's weight and not its steps. The pinned suite passed 251 of 251 in 21
min 25 s on four cores against 21 min 38 s at 6f01782, which at 6f01782's Linux step of 34.5 minutes
to its pinned suite comes to about 34 minutes under the job's limit of 60.

The back face's hits reading probes on a face's plane stand as the host's test judges them with the
march in. The wick at 2.4 percent, the grazing floor at 0.129 and the walk at High at 1.159 are read
for cause under this item after the host's reading, with the door's part under the seeds' sight.

Items 36 and 28, the finest pool taking first the seeds most hits ask for and each pool above it
holding twice its square, in the commit carrying this line, 2486498 pushed at 05:15 on 2026-11-30
and green on the three systems at 06:06, Linux in 50 minutes, one commit for the two since the
gallery's reading needs both, item 36 done and item 28 left open for the rays' draw, read once no
pool goes short. The gallery's fall needs the finest pool pressed, since unpressed both pins meet by
the eighth frame. In a scratch gallery under the test kernel, pressed mildly by a second view's
points beside its own at 8,192 slots, the near wall by the eye read 0.873 of the unpressed at
6f01782 and 0.954 at d99169e, beside the host's 0.89 and 0.98. Cascade 1's pool of 2,304 was short
of the probes above the seeds at both pins, 573 of 1,435 seeds standing without one and reading
dark, and even unpressed it took and shed about 300 a frame. With that pool doubled the pins still
parted, 0.928 against 0.991 of d99169e's unpressed reading, since the order by the cell with the
neighbor rule turned away seeds many hits asked for, and the seeds held stood under 0.935 of the
near wall's hits against 1.000 at d99169e, all by readings not committed.

Each ask counts the hits asking for its seed in a fifth uint (`askHitProbe`), and the finest pool
takes its seeds by the level of that count, 7 for one hit and one less for each doubling to 0 at 128
or more (`splitSeedLevel`), an eighth of the count's bins to each level, and within a level by the
order fixed by the seed's cell about the eye, so the seeds that light the most hits go first and the
set holds whatever order the threads run in. The neighbor rule weighs the level before the order.
Each pool above the finest holds twice the square it held (`splitPoolProbes`), since probes of the
finest standing apart each ask for a probe of the second cascade of their own. Against d99169e's
unpressed gallery with the pools doubled, the near wall reads 0.984 pressed mildly and 0.949 pressed
harder, where d99169e reads 0.991 and 0.898. The asker rank with the pools as they were, 0.866,
every standing seed about a hit refreshed, 0.846, and the seeds nearest the eye first, 0.821, were
tried and refused, all by readings not committed.

At 8,192 slots the pools above the finest hold 4,608, 1,250, 392, 128 and 50 against 2,304, 625,
196, 64 and 25. The lintel's room, seen at 4,532 probes of the finest, asks 4,516, 1,176, 272, 64
and 24 of the cascades above, and the pools hold them all, 92 to spare in the second, where the
pools as they were left 2,212 and 83 short (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`). The court lit in a strip asks
2,081, 488, 92, 16 and 4 with its finest pool full and 410 more asked for, and the gallery pressed
mildly 2,674 of the second cascade at its last frame and 2,863 within 64 frames, unpressed 1,663 and
2,871, all within the 4,608, by readings not committed. Twice the square is the first size the count
holds, the pools at four times it reading the gallery the same. The store grows from 141.2 MB to
267.4 at 8,192 slots, 0.1 of it the fifth uint, and from 233.8 MB to 437.9 at the default 16,384
(`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~SplitStoreTests`), the coarse
pools' ways taking the most of it.

The whole walk steps 0.006 at worst and 0.003 at the 99th part at an engine's configuration and
0.004 and 0.003 at the module's, as at 29384cb, the store standing 7,665, 2,316, 684, 150, 52 and 28
at its last eye at an engine's against 7,665, 2,076, 572, 150, 52 and 20, none short
(`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~On_The_Split_Probes`). The dark room takes 0.00000 of the lit room's light in the
ladder's rounds and lit by itself. Under the lintel the parts read 1.075, 1.055 and 1.097 of their
trace at the steady state against 1.074, 1.052 and 1.091, 0.073 from it on the mean against 0.070
and 0.093 at worst against 0.087, the probes that went short lending light from past their own
intervals to parts that already read over their trace. The ladder's other scenes read as before, the
split's mean at the module's configuration 0.071 against 0.070 (`RC_LADDER=.github/LADDER.md dotnet
test RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`). The README takes the walk's,
the wall point's and the turned surface's readings of this tree. The pinned suite passed 251 of 251
in 27 min 59 s on four cores against 21 min 38 s at 6f01782, which at 6f01782's Linux step of 34.5
minutes to its pinned suite comes to about 45 minutes under the job's limit of 60.

Item 34's cost in the host, Sponza's view 1 on an RTX 4070 over a 60-frame profile, by the host's
reading, is 4.36 ms for the merge pass at 29384cb against 3.89 at 6f01782, 12 percent more, and
34.16 ms for the frame against 33.81, the march adding 2 copies of the table, 26 against 24. The
item stays open for the umbra's remainder, the world-fixed read of the field its next try, held to
the trace's order in the umbra and to the host's floor under a hundredth of its peak with the walk's
bound kept.

Item 37's count on 2026-11-30 at b75db3f, by readings not committed, the lintel's parts at the
module's configuration at 8,192 slots with every pool holding its asks. The parts read 1.0751 by the
opening, 1.0548 between and 1.0971 deepest of the traced loop at the steady state, and the same at
the engine's configuration and at 16,384 slots. The finest cascade's own light reads 0.0079, 0.0055
and 0.0052 against 0.0081, 0.0051 and 0.0040 traced to 0.4, so the whole over comes from above.
Split by each cascade's own light carried through the merge, in points of the trace, the opening's
over is 2.5 in cascade 1, 1.1 in cascade 2 and 4.0 in the sky of cascades 3 and 4, between's 1.6,
3.9 and none, and the deepest's 2.1, 5.7 and 1.8, cascade 1 reading 1.30, 1.40 and 1.73 of the
trace's band from 0.4 to 2.0. The opening reads 1.0614 at the first round and the others 0.9795 and
0.9810, and the bounce's rounds lift them, the room's inside faces reading 1.32, 2.40 and 1.41 of
the trace at the floor, the ceiling and the walls at the first round where the ground outside reads
1.006. Most of the inside faces' over is the test's light and not the merge. A field cell of 0.5
lying across a slab 0.5 thick takes the slab's outer, sky-lit face on a tie, and the store's hits
deep in the room read that cell where the trace reads the cell before the face. With ties taken
toward the room the first round's faces read 1.22, 1.04 and 1.14, the ceiling from x 6 to 8 from
20.4 times the trace to 1.07, yet the parts' steady state moves to 1.0732, 1.0502 and 1.0853 at
either configuration. What stays is the probes above's own light. The first round reads 1.0471,
0.9552 and 0.9523 with the probe at half the cell alone against 1.0614, 0.9795 and 0.9810 with the
eight, so the eight's weights add 1.4 to 2.9 points and the probe at half the cell carries the rest,
cascade 1's part at the opening 0.0511 of the trace either way. The merge's remarks name the probe
at half the cell starting its rays half a spacing below toward minus x, y and z at an even cell,
which in this room would bring them nearer the floor and the opening. The count before the weights'
fix is the lintel mirrored along x, whose opening toward plus x reads under if that offset carries
the over. The table's tie is a fault of the test, to be fixed beside the merge so the ladder's
lintel takes the light the trace takes.

Item 37's table part, test and ladder only and before the merge's commit as ruled. A field cell of
0.5 lying across a slab 0.5 thick lies as near both of its faces, and the lintel's light table, its
rule moving a probe off a surface and its hits' nearest face take the face looking toward the room's
eye, where they took the first face found, the floor's underside and the outsides of the side walls
and the lintel. By readings not committed at b75db3f, at the module's configuration and 8,192 slots
with the tie taken toward the room's middle, the room's inside faces after one gather read 1.32,
2.40 and 1.41 of the trace at the floor, the ceiling and the walls before and 1.22, 1.04 and 1.14
after, the ceiling from x 6 to 8 from 20.4 times the trace to 1.07. The ladder's lintel at the split
store reads 1.054, 0.978 and 0.977 of the trace by the opening, between and deepest after one gather
and 1.067, 1.048 and 1.083 at the steady state, against 1.061, 0.979 and 0.981 and 1.075, 1.055 and
1.097, its mean distance from 0.073 to 0.064 and its worst part from 0.093 to 0.080 at either
configuration, an engine's deepest after one gather 0.978 (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`). The pinned suite passed 251 of 251
in 23 min 17 s on four cores against 21 min 38 s at 6f01782, which at 6f01782's Linux step of 34.5
minutes to its pinned suite comes to about 37 minutes under the job's limit of 60. The time was
taken with readings not committed running on the desk's other cores.

Item 34's world-fixed read with the gap's start met, by readings not committed at b75db3f. The
ladder passes 3 of 3 at both configurations, and the whole walk fails 1 of 7 at an engine's
configuration, a fixed point moving 0.050 of its mean at worst over the walk and 0.036 at the 99th
part and 0.042 between steps at worst against the bound of 0.012, where the module's configuration
reads 0.025, 0.013 and 0.004. It stays refused by the walk.

Item 36 done, no fix, by the host's per-cell table at 2486498, 29384cb and 29384cb with the pools
doubled, by readings not committed. The same origins and rays bring back different light, one
probe's 52 seen points and 2 seeds coming back lit on 419 to 432 of its 1,024 ways in every build
and reading 0.00368, 0.00199 and 0.00270. So the rank's part is the bounce the hits take of their
eight finest probes (splitHitLight), which the rank stands where the hits ask, and the pin's reading
is the right one of the three.
