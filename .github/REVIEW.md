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

    The first seven counts, from the first round to the mirror's gap read as the draw's noise, are
    in the archive under this item's name; every lintel figure after them is read against the mean
    of draws.

    The draw means, the splits by corner and cut, by side, by whole agreement and by way, the lead
    weight's reads, the lines', the count at the interval's start and the product and store split
    are in the archive under this item's continued name. The lead weight took 60 to 80 percent of
    the lintel's over on four draws and passed the ladder, the walk and the dark room, but raised
    the host's gallery wall from 1.13 to 1.15 and the far doorway from 1.42 to 1.45 and the ladder's
    leak from 2.20 to 2.58, the gallery split showing it moves light by which side is ahead and not
    by what the probe sees, so it is refused. The merge along lines, each probe above read along the
    line from the merged probe's middle through its own, held the dark room and climbed nowhere but
    read 1.4 to 1.8 of the trace alone and under by up to 26 points with the cuts kept, a move
    between cascades, so every form of the lines is put down with the figures on record.

    The sight split on both draws, read on 2026-12-01, the segment from the measured middle to a
    ray's start marched both ways, by readings not committed. No ray whose start a face hides from
    the middle lends to the lintel's parts, hidden starts being 7 percent of cascade 3's rays and 5
    percent of cascade 1's and taking none of the lent share or the gap; the over sits in seen
    starts past a quarter spacing, 3.7, 8.0 and 6.5 and 4.9, 5.7 and 9.7 of cascade 3's light and
    7.1 and 6.2 of cascade 1's pass by the opening, with only 2 to 5 percent of the rays starting
    within a quarter spacing of the middle. So the over is the light's curve with the depth. The
    shape, approved the same day before any code. Each probe holds a middle, the mean of the finest
    probes' places under it, built each frame from the finest up in four floats an entry. A seen
    point's ray is marched in parts, one a cascade, the part over a cascade's interval starting on
    the segment from the seen start toward that probe's middle a quarter of its spacing from the
    middle, or at the seen start where nearer, and at the seen start where the march to that point
    meets a face, so no start moves through a face. The way stays the seen point's draw, each part
    takes its own light and pass, the chain going on where the part passes and ending at a face or
    the world's edge, seed rays the same. The finest keeps its seen start, a quarter of its spacing
    being the lift off a surface at the eye, so its own near light and its over of 1.0, 2.5 and 3.9
    stay as read, to be taken on their own. The shape can take at most the store's own sum and
    cascade 1's pass gap and leaves the near starts, the weights' parallax, the pairing and the
    finest's own untouched; its cost is up to one march a cascade for each ray in place of one over
    the same length, a march of a quarter spacing a part for the face test and a pass a cascade a
    frame for the middles. The middle moves when finest probes come and go under a coarse probe, so
    its change between frames is counted on the walk as a figure of its own, and if it costs the
    walk the middle is built from the probes kept at the round's start and held through the round.
    Read against the four-draw mean, then the dark room, the thin wall, the walk bound, the CPU
    gallery and the host's gallery and three views before any commit, the cost line by cascade
    against today's.

    The host's read of the shape on 2026-12-01 at its pin, 16,384 slots, two runs with it and a
    load-matched run without against the night's two, by readings not committed. The far doorway
    falls from 1.42 to 1.11 and the gallery's near wall from 1.13 to 1.08 and 1.07; view 1 reads
    1.02 against 1.03 with its shade 1.11 against 1.16, the gallery view 0.99 against 1.01. Against
    that the door's left wall rises from 1.08 to 1.18 and its right thirds reach 2.6 to 3.0 at the
    top and 4.1 to 4.6 at the bottom against 1.2 to 1.4 and 1.05, a bright patch about the lantern,
    the doorway's alcove and the floor before it, the door's pixels over twice the reference going
    from 18,535 to 41,881 and 44,426. Specks 753, 1,063 and 1,630 against 682, 1,538 and 1,590; dark
    texels 519 and 489 in view 1, mostly the upper arches over the far doorway, against none between
    two runs without, the door's and the gallery's within the spread. GPU time at a load of 45 to
    64, traceSeenRays 10.22, 16.33 and 10.08 ms against 16.8, 23.3 and 16.2, the seeds 2.31, 1.75
    and 3.09 against 5.1, 3.7 and 6.1, the middles' pass 0.09, the split passes 24.46, 28.93 and
    25.09 against 34.0, 38.3 and 34.5, about 9.5 ms more a frame, the two runs with it within 0.2
    ms. So the shape takes the doorway's and the gallery wall's over and opens a new over about the
    door's lantern, which is read by cascade and by part before the shape goes further.

    The door's patch by part, dumped at the pin the same morning, 9,269 lit pixels about the
    lantern, the alcove and the floor reading 3.16 of the reference against 0.87 without, one run of
    25 frames and 231,725 rays, no ray crossing a sheet, by readings not committed. The parts' own
    light adds 62.6 against today's 59.1, so the patch is not the parts' light. The stretch from a
    moved start to its own interval's start, which nothing marches, meets a face for 16 percent of
    moved starts at cascade 1, 46 at 2, 93 at 3 and all at 4 and 5, and the face test's least
    distance does not sort them. The chain goes on past where the whole ray stopped for 2,755 rays,
    nearly all with that stretch meeting a face, and those pass to the cascade above 340, 195, 38
    and 24 times at cascades 2 to 5 where today had stopped, lending the light above whole; the
    passes read 6,768 against 6,147 at cascade 2, 323 against 103 at 3, 38 and 24 against none
    above. So the unmarched stretch hides the lantern's pane, its frame and the alcove's wall and
    the part passes past them. Ruled the same day. A part's start moves only where the stretch from
    the moved start to its own interval's start is clear as well as the segment to it, else the part
    keeps the seen start, and a part never passes where the whole ray from the seen start met a face
    within its interval. Read again on the lintel's four draws, the dark room, the thin wall, the
    walk and the CPU gallery, then the host's door, doorway and wall.

    The amended rule's first reads, 2026-12-01 morning, not committed. A part's start moves only
    where both marches are clear, from the seen start to the moved start and from there to the
    interval's start, and each interval is marched from the seen start as well, a part whose moved
    march passed where the seen march met a face taking the seen march, its light and no pass. In
    the lit corridor's store test 16,771 parts above the finest start toward the middle, 2 held for
    a face on the way there, 419 for a face on the stretch, 1,790 within a quarter spacing, and 363
    take the seen start's march. The closed room gathers its walls' light within a millionth, which
    the no-pass form alone had lost. Lintel four-draw mean at 256 frames and 8,192 slots, steady
    1.065, 1.066 and 1.067 against the base's 1.101, 1.089 and 1.108 and the first shape's 1.051,
    1.041 and 1.042. Over by the opening c1 +2.2, c2 +1.6, c34 +2.7 against +2.3, +0.0 and +7.2.
    Between c2 +6.1 and c34 -1.1. The CPU gallery at 16,384 slots, the near wall's near part 1.242
    against the base's 1.343 and the first shape's 1.331, its far part 1.108 against 1.293, the
    other z<0 faces 0.897 against 0.983, the z>=0 side 3.603 against 3.494. Cost on that draw, seen-
    ray steps 257,818 against the base's 73,267 (the seen parts 80,476, the moved parts 77,100, the
    face test 16,490, the stretch 83,752), the seen-ray pass 152.6 ms on the CPU against 69.4 and
    the first shape's 90.5, the middles' pass 2.0 ms. The walk fails its bound at the engine's
    configuration, worst step 0.016 against 0.012, the base 0.006 and the first shape 0.013, the
    99th part 0.003, with the eye still 0.009 against 0.005. The module's configuration passes at
    0.007 against 0.004. The middle's change on the first shape's walk moves no probe at the
    module's configuration and 0.31 to 5.66 percent of probe-frames at c1 to c5 at the engine's, by
    up to 0.43 to 0.80 of their spacing. Ruling. The walk's cause comes before the host's read,
    since a step twice the base's at the engine's configuration is the kind of fault the split shape
    exists to remove. Two diagnostics run, each middle frozen 16 frames after its probe is taken,
    and every start aimed at the probe's own place, with the ladder's merge table and the suite. The
    host reads the door, the doorway and the wall after the walk's cause is known and, where the
    cause is the middle's moving, after its mend. The stretch march at 83,752 steps is a third of
    the cost and is read after that, not before.

    The walk's two diagnostics and the suite on the rule, the same morning, not committed. The whole
    walk under RC_LADDER, worst step and worst with the eye still, engine's configuration then the
    module's. The base 0.006 and 0.005, 0.004 and 0.004, passes. The rule 0.016 and 0.009, 0.007 and
    0.006, fails. The middle frozen 16 frames after its take, and frozen at its take, read the same
    to three places, so the middle's moving is not the cause. The start aimed at the probe's own
    place reads 0.008 and 0.005, 0.005 and 0.004, and passes, so the middle as the target is the
    cause, the still noise 0.009 toward the middle against 0.005 toward the probe's place. The suite
    passes the dark room, the thin wall and the short walk and fails the corridor's wall point at
    the lamp's edge, bounded at every face within 0.125 of the trace and own rays within 0.05. The
    rule reads 0.840 and 0.830 at the module's configuration and 0.702 and 0.788 at the engine's
    against the base's 1.068, 0.981, 1.034 and 0.962. The first shape failed it too at 0.917, 0.830,
    0.775 and 0.788, as do the rule without the stretch test, without the seen start's march, with
    middles from the seen points' probes alone, and with cascade 1's parts unmoved. The probe's own
    place as the middle reads 0.936, 0.973, 0.843 and 0.923, short of the bound. Each moved start
    kept at least as far off its point's surface as the seen start, the start lifted by the normal
    times the seen start's height above it where the move sank, reads 1.083, 1.015, 1.013 and 1.002,
    within both bounds, from a scratch lift raised after the face test with the segment to the
    raised start untested, withdrawn until the library's lift, which tests that segment and the
    stretch from it, is read on both targets. The edge loses its light where a part's start comes
    nearer the point's own wall than the seen start. Ruling. The lift is part of the shape, since a
    moved start that sinks toward the point's own surface reads that surface's own wall in the
    probe's place and no count of the move meant that. The target is decided by figures and not by
    the walk alone. The lift's four-draw mean, walk and gallery are read with the middle as the
    target and with the probe's own place as the target, side by side, and the ladder's dark room
    and thin wall rows for both. The target that passes the walk's bound at the engine's
    configuration and keeps the lintel and the gallery nearest the reference is the shape's. If the
    middle alone keeps the lintel's gain and fails the walk, the middle's own noise is read before
    any smoothing of it, since the shape takes no history.

    The library's lift read with both targets, 2026-12-01 midday, not committed, the ladder's rows
    still running. Lintel four-draw mean, steady, opening, between and deepest. The middle 1.089,
    1.067 and 1.070. The probe's own place 1.081, 1.049 and 1.046. The base 1.101, 1.089 and 1.108,
    the unlifted rule 1.065, 1.066 and 1.067. The deepest draw's over by cascade, c2 +7.5 and c34
    -2.2 for the middle, c2 +6.6 and c34 -3.7 for the own place. The whole walk, engine then module,
    worst step and worst still. The middle 0.014 and 0.005, then 0.005 and 0.004. The own place
    0.014 and 0.005, then 0.004 and 0.008. Both fail the engine's bound of 0.012. Over the walk the
    engine reads 0.048 and 0.047 against the base's 0.050 and the unlifted rule's 0.025. The CPU
    gallery, near part, far part, other z<0 faces, the z>=0 side and the near wall at x 0. The
    middle 1.248, 1.158, 0.914, 3.522 and 1.200. The own place 1.252, 1.174, 0.912, 3.511 and 1.217.
    The base 1.343, 1.293, 0.983, 3.494 and 1.322. The lamp's edge, every face and own rays, module
    then engine. The middle 1.096 and 1.015, 1.036 and 1.002. The own place 1.094 and 1.048, 1.043
    and 1.035. Both within their bounds. The walk's worst step is one event, two wall points high on
    the wall at x 5.5 and 6, y 2.5, jumping at the eye's step to x 3.75 by 0.0140 and 0.0133, which
    the unlifted shape takes at 0.0048 and 0.0040 and the module's still field not at all, so the
    lift amplifies a jump the engine field's snap already makes. Lifted at cascade 1 alone the event
    reads 0.013, lifted at cascades 2 and up alone 0.008, which passes. The face test plays no part,
    without the stretch test 0.009, without the point's own march 0.016. Cascade 1's lifted parts
    slide along the wall at the point's height and part of their jump goes through the stretch
    test's outcome, which the snapped field flips. Ruling. The target is the probe's own place. It
    reads nearer the reference on all three lintel draws, level on the gallery and the lamp's edge,
    equal on the walk, and needs no middle built a frame nor its pass, so the measured middle goes,
    its 4 floats with it. The lift is kept at cascades 2 and up and cascade 1's parts keep the seen
    start where the lift would slide them along their own wall, read on the whole set, the lintel's
    four draws, the whole walk at both configurations, the CPU gallery, the lamp's edge and the
    ladder's dark room and thin wall rows, and the lamp's edge decides whether cascade 1's lift was
    carrying it. Then the host's door, doorway and wall through the engine's session, then the cost.
    The field's snap at the eye's step is read as its own item in the engine after that, since the
    unlifted shape's 0.005 comes from it too.

    The ruled shape read on the whole set, 2026-12-01 afternoon, not committed. The probe's own
    place as the target, the middle and its four floats gone (the entry back at eight uints, 437.9
    MB as the base), the lift at cascades 2 and up, cascade 1 held at the seen start where its start
    would sink. Lintel four-draw steady means 1.088, 1.052 and 1.050 against the base's 1.101, 1.089
    and 1.108, the draws spreading 0.008 to 0.020, so the hold's 0.003 to 0.007 against the full
    lift lies inside one draw's noise. The whole walk at the engine's configuration, over the walk
    0.047 and 0.034, between steps 0.006 and 0.003, with the eye still 0.005 and 0.003, worst and
    99th, and at the module's 0.023 and 0.013, 0.005 and 0.003, 0.004 and 0.003, all inside the
    bounds. CPU gallery 1.256, 1.181, 0.925, 3.507 and 1.223 against the base's 1.343, 1.293, 0.983,
    3.494 and 1.322, level with the full lift. Lamp's edge, every face then own rays, engine 1.058
    and 1.002, module 1.104 and 1.018, within bounds, cascade 1's lift having put the own-rays read
    0.03 over. Ladder rows against the base's table, the dark room level with its dark side at zero,
    the thin wall's shadow and leak level, its floor past the wall 0.962 against 0.923 at the
    engine's configuration but 1.126 against 1.012 at the module's, the closed box with one lamp at
    the module's 0.681 and 0.698 against 0.719 and 0.707 with its worst 0.384 against 0.346, the
    wall under a lamp's worst 0.162 and 0.183 against 0.152 and 0.148, the lintel, long hall,
    vestibule, court and door rows nearer at both, the split mean distance 0.066 and 0.061 against
    0.070 and 0.073. Parts test, 38,081 parts, 5,362 start toward the place, 822 held by a face,
    12,011 of cascade 1's 15,517 held for a sinking start, 901 within a quarter spacing, 38 pass, so
    cascade 1 starts almost wholly at the seen point. Suite 251 of 251. Ruling. The engine diff goes
    to the host for the door, the doorway and the wall, since every row the host reads at is level
    or nearer and the walk holds. The three rows moving the wrong way at the module's configuration
    alone, the thin wall's floor past it, the closed box and the wall under a lamp, are read in
    parallel on the own place lifted at every cascade, which splits the hold from the place, and on
    the unlifted rule, before any commit. A row the hold moves away by a tenth at one configuration
    is a fault of the hold's rule, not of the configuration, and is understood before the shape is
    kept.

    The host's read of the ruled shape on 2026-12-01 afternoon at its pin, 16,384 slots, two runs
    with it and one load-matched run without, nothing committed. The door's lantern patch is gone,
    the door's left wall 1.027 and 1.023 against 1.091 without and 1.18 on the first shape, its
    sixths 1.12, 1.25 and 1.25 over 0.70, 0.89 and 1.07 against the first shape's 1.20, 1.74 and
    2.99 over 0.68, 0.95 and 4.09, door pixels over twice the run without 48 and 93 against 9,927 on
    the first shape. View 1's dark texels 0 against 519. The far doorway 1.390 and 1.389 against
    1.417 without and 1.11 on the first shape, the gallery near wall 1.141 and 1.145 against 1.128
    and 1.07, so the first shape's gains there were its passes' and are gone with them. View 1 1.030
    against 1.033, its shade 1.154 against 1.165, the gallery view 1.016 against 1.014. Specks 691,
    1,653 and 1,682 against 682, 1,587 and 1,563. The trace of seen rays at view 1, the door and the
    gallery 27.0, 33.1 and 26.4 ms against 10.3, 16.8 and 10.2 without and the first shape's 16.8,
    23.3 and 16.2, the seeds 9.8, 7.0 and 11.4 against 2.3, 1.8 and 3.1, all split passes 49.6, 51.7
    and 50.6 against 24.6, 29.4 and 24.8, 25 ms more a frame, the frame 60 to 67 ms against 38 to
    46. Sheet 15-20-item-318-views-p41.png in the engine's dump. Ruling. The shape is the right one
    by construction and by every bound, a part reading its interval about its probe's place and
    never past a face its point's own ray meets, and the over it was found for, the lintel, reads
    nearer on the module's deeper draws. The host's over at the far doorway and the gallery wall is
    not this item's, since no form of the start's move took it without passing a face, and goes to
    item 34 with the umbra's remainder. The shape is kept and committed once the three module rows
    are explained. Its cost, the trace at two and a half times and the seeds at three to four, is
    read after the commit as its own count, the stretch march first since it is a third of the
    steps, and no part of the shape is traded for time before that count is on record.

    The three module rows split by shape at both configurations, 2026-12-01 late afternoon, by a
    scratch test running the ladder's split loop on the named scenes, which reproduces the table's
    rows. The thin wall's floor past it, module then engine, the base 1.012 and 0.923, the ruled
    shape 1.126 and 0.962, lifted at every cascade 1.271 and 1.088, the own place with no lift 1.136
    and 0.946, the middle without the lift 0.686 and 0.626, so the over at the module's
    configuration is the place target's, with or without the lift, the hold brings it nearer by
    0.145 and 0.126, and the middle overshoots the other way. The closed box with one lamp, the
    base's floor 0.719 and 0.731, the ruled 0.681 and 0.735, lifted 0.681 and 0.735, no lift 0.678
    and 0.732, the middle 0.703 and 0.723, so the hold moves nothing and a moved start of any form
    takes 0.02 to 0.04 off the module's floor. The wall under a lamp's top left, the base 1.165 and
    1.160, the ruled 1.176 and 1.201, lifted at every cascade 1.041 and 1.064, no lift 1.114, the
    middle 1.026. Where cascade 1's start would sink the hold returns the part to the seen start,
    which at the base is every part, so the lamp wall's top reads as the base's cascade 1 reads
    there, the over this item names from the seen start, which any move of cascade 1 toward its
    place takes off. The hold keeps 12,011 of the corridor's 15,517 cascade-1 parts at the seen
    start. Lifting cascade 1 takes the lamp wall's top to 1.04 but steps the engine's walk to 0.014
    against 0.012. Ruling. The three rows are understood, none a fault of the rule, the thin wall's
    floor and the box's floor the place's own reading at one configuration and the lamp wall's top
    the base's cascade 1 kept by the hold, so the shape is kept and committed with the review and
    the archive from the working tree. The lamp wall's top and the thin wall's floor at the module's
    configuration are this item's remainders and go to item 34 with the host's doorway and wall,
    where cascade 1's part behind a wall is read by cascade before any other move of it. The cost
    count follows the commit.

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

Item 37's part start, in the commit carrying this line. A seen point's ray is marched in parts, one
over each cascade's interval, the finest's from the point's start and each above's from the segment
toward its probe's own place, a quarter of that probe's spacing short of it (`SplitPartReach`), or
from the point's start where that lies nearer. A start lying nearer the point's surface than the
point's start is raised along the normal to the point's start's height above the second cascade, and
the second cascade's part keeps the point's start. A part keeps the point's start too where the
march to its start or on from there to its interval's start meets a face (`splitPartStart`), each
interval is marched from the point's start as well, and a part passing where that march met a face
takes that march. The middle and its four floats go with their pass, so an entry stays 8 uints and
the default shape 437.9 MB, and an engine dispatches nothing it did not before. In the lit corridor
18,985 rays add 38,081 parts, of those above the finest 5,362 starting toward their probe's place,
822 held by a face, 12,011 of the second cascade's kept at the point's start and 901 within a
quarter spacing, and 38 pass where the point's own march met a face, and the closed room's points
gather the walls' light within a millionth (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~SplitStoreTests`).

The whole walk steps 0.006 at worst and 0.003 at the 99th part at an engine's configuration and
0.005 and 0.003 at the module's, the eye still between readings 0.005 and 0.003 and 0.004 and 0.003,
the store standing as at 7cb60f3 (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~On_The_Split_Probes`). At the lamp's edge, fed by every face the eye
sees, the probes read 1.058 and 1.104 of the trace at an engine's configuration and the module's,
and fed by their own rays alone 1.002 and 1.018, against 1.049, 1.097, 0.962 and 0.981 (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~At_The_Lamps_Edge`). The ladder's split store
reads 0.066 from its trace on the mean and 0.384 at worst at the module's configuration and 0.061
and 0.346 at an engine's, against 0.070 and 0.346 and 0.073 and 0.369. Under the lintel its parts
read 1.048, 0.996 and 1.020 of their trace at the steady state against 1.067, 1.048 and 1.083 at
both configurations, and the long hall, the vestibule, the court and the room with a door come
nearer. The dark room takes 0.00000 of the lit room's light. The closed box with one lamp reads
0.681 and 0.698 at the module's against 0.719 and 0.707, the wall under a lamp's top left 1.176 and
1.201 against 1.165 and 1.160, and the floor past the thin wall 1.126 at the module's against 1.012
and 0.962 at an engine's against 0.923 (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`).

By readings not committed, the lintel's four-draw mean at the steady state reads 1.088, 1.052 and
1.050 by the opening, between and deepest against the base's 1.101, 1.089 and 1.108, and the CPU
gallery's near wall 1.256 and 1.181 by its near and far part against 1.343 and 1.293. The three rows
that move away split by shape. The floor past the thin wall reads 1.271 and 1.088 with every
cascade's start raised and 1.136 and 0.946 with none raised, so its over at the module's
configuration is the place's own reading, which the hold brings nearer. The closed box reads 0.681
with every start raised, the hold moving nothing. The wall under a lamp's top left reads 1.041 and
1.064 with every start raised, so the hold gives back the base's second cascade there, the part from
the seen start where its probe's place lies behind the wall. Raising the second cascade's starts as
well steps the walk 0.014 at an engine's configuration against its bound of 0.012. The wall under a
lamp's top and the floor past the thin wall at the module's configuration stay this item's
remainders under item 34, where the second cascade's part behind a wall is read by cascade before
any other move of it. The cost is read after this commit as its own count, the stretch march first.

The pinned suite passed 251 of 251 in 24 min 24 s on four cores against 21 min 38 s at 6f01782,
which at 6f01782's Linux step of 34.5 minutes to its pinned suite comes to about 39 minutes under
the job's limit of 60.

**Verdict 4.** In the commit carrying this line the push suite runs a short form of the split tests
the marches lengthened, each whole where RC_LADDER is set, with the job's limit as it was. The walk
and the wall point's store fed by every face warm 32 frames in place of 64, the turned surface sees
the faces toward -x for 16 frames in place of 32 and reads them 24 frames on in place of 48, the
switch tests take 16 frames in the light before in place of 32, the thin wall's split store runs
half the ladder's frames and the room closed reads 8 frames after its lid in place of 16. The closed
room seen at its floor runs its two stores side by side and the order test its three, since each
runs on about one thread. The short walk steps 0.017 and 0.012 at an engine's configuration and
0.022 and 0.011 with the eye still, and 0.014 and 0.007 and 0.018 and 0.013 at the module's, within
its bounds. The wall point reads 1.069 and 1.070 of its trace fed by every face at an engine's
configuration and the module's against the whole's 1.058 and 1.104, and 1.002 and 1.018 fed by its
own rays as the whole does. The turned surface's points settle at frames 8 and 10 at the module's
configuration and an engine's with 9 and 26 dark at the first frame, against the whole's 9 and 10
and 4 and 14. The switched lamp lies within 0.05 from the first frame switched on and off and the
sun's step from the second, the strip's 90th part 0.768 to 0.094 by the 16th. The thin wall's lit
room reads 0.952 of its trace as the whole does and its dark room 0.00000, and the closed room takes
0.0000 of the open floor's light at each of its 8 frames (`dotnet test RadianceCascades.Tests`, the
whole forms with `RC_LADDER=.github/LADDER.md`). The README cites the whole forms of the wall point
and the turned surface under RC_LADDER with the push suite's beside them, and the switch's push
suite figures.

The job's log answers this session's token with 403, so the runner's time is read from the jobs'
step times and the trx the runs kept. 9077028's Linux test step ran from 14:54:58 to 15:54:39 and
was cancelled with no trx kept, its Windows step took 27:27 against 22:13 at 7cb60f3 and its macOS
step 15:49 against 17:00 (`gh api repos/<repository>/actions/runs/46672776320/jobs`, 46418225453
for 7cb60f3). By the Windows trx its tests took 1,811 s against 1,432 at 7cb60f3, 26 percent more,
the tests the marches left alone as much as those they lengthened, where by readings not committed
the same tests pinned on four desktop cores took 1,662 s against 1,577, 5 percent more, so that
day's Windows runner ran about a fifth slower and its macOS runner 9 percent faster (`gh run
download 46672776320`). 7cb60f3's Linux trx reads 3,369 s of tests for a step of 53:49. The commit's
tests pinned take 1,366 s and the suite passes 251 of 251 in 21 min 35 s on four cores (`taskset -c
0,2,4,6 dotnet test RadianceCascades.Tests`), which by each test's ratio of its Linux time to its
pinned time at 7cb60f3 puts the Linux tests at 2,947 s and the step at about 47 minutes, and at
about 55 minutes on a runner as much slower as 9077028's Windows runner was. Item 37's last reply
sized 39 minutes by 6f01782's ratio of the Linux step to the pinned suite, which 7cb60f3's trx does
not bear out, so this sizing takes 7cb60f3's trx.
