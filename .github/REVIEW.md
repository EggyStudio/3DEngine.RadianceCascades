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

32. **A seed's own hits seed no probe.** Found on 2026-11-29 in a host pinned to e1f3e50 with its
    hits lit by the store alone. A seeded probe's rays hit faces that ask for seeds in turn, so the
    seeds reach over every face the light reaches and after one view the pool's 16,384 slots hold
    seeds and the view's own probes churn; the host's second view then reads 0.444 of the reference
    with 126,008 dark pixels against 0.931 and 2,675 for the view alone, 0.823 and 66,221 with the
    seeds cut, and a pool four times the size only delays it (0.911 and 26,877). The rule is the
    pool's, a hit from a seeded probe's ray asks for no seed, so the seeds stand one step off the
    seen faces and no further, and when the pool presses the seeds go before the probes the view
    asked for, the keeping's bins counting them apart. Read on the ladder's store lit by itself, the
    walk, the dark room and the lintel, and the seeds' count and share of the pool at a host's
    views. One commit, ahead of item 28, since item 27 is not done without it and a host's pin waits
    on it.

28. **The coarse pools hold what a dense face asks.** A cascade's pool above the finest holds the
    square of the root of the slots over two to its level plus two, sized for a face whose points
    ask a quarter of the probes below at each cascade up, while the lintel's room asks nearly as
    many probes of the second cascade as of the finest, 4,516 against 4,532 at 32,768 slots. At
    8,192 slots 2,212 probes of its second cascade and 83 of its third find no entry, and its places
    inside gather 0.070 of the trace's light against 1.020 at 32,768 slots, where none goes short,
    by readings not committed. The pools are sized so that no probe of the second cascade asked for
    goes short at the default slots, read on the lintel's room and the store's memory beside. After
    item 29, since the order runs 27, 30, 29 and then 28.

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

Item 32, a seed's own hits seed no probe, in the commit carrying this line. The count is taken on
the CPU kernel by readings not committed. The corridor read at 2,048 slots for 64 frames in one view
and then in a second keeps 1,406 of the 1,452 probes of the finest cascade the second view asks from
its second frame to its 64th, with 1,302 to 1,090 probes asked with no entry a frame, where the
second view read alone keeps every one, 13 asked with no entry, and the seeds hold 642 entries,
0.313 of the pool. The ladder's room under the lintel at 8,192 slots and 64 points holds 7,479 seeds
at frame 128, 0.913 of the pool, the second cascade going short by 1,420 and the third by 186.

The cause is the seeds' own asks. The hits of a seeded probe's own rays asked for seeds in turn
(`traceSeedRays`), so the seeds kept one another standing with no seen face near and spread a face
further each frame over the faces the light reaches until they held what the seen points' probes
left, and a larger pool fills later. A seed is asked for the frame after (`askHitProbe`), so it read
a frame newer than a seen point's probe asked at the same frame, and where the pool pressed the seen
points' probes went first.

The fix has four parts. A binding's hitLight lights the hits of a seeded probe's own rays and asks
for no probe at them, the CPU binding's tenth pass and an engine's ninth, so the seeds stand one
step off the seen faces and go once no seen point's hit asks for them. The ages' counts take
`SplitAgeBins` bins past the cascades' for the finest cascade's probes holding a seed, 64 uints more
in the store (`SplitStoreShape.Uints`), a pool keeps its seeds by those bins in the room its seen
points' probes leave and none where they leave none, so where it presses the seeds go first, and
`askSeenProbes` lets go the seed of a probe a seen point asks for. A seed takes an entry only where
its pool keeps it at the next frame, the entries the frame has taken with it and the room they leave
the next frame no more than those free (`takeSplitProbe`), and a seed so turned away holds its slot
of the table for the frame and counts as asked with no entry. A seed traces its rays at every frame
it stands and not at those alone a hit asks for it, since a seen point's rays meet a seed's face in
some frames alone.

Each part is read alone, by readings not committed. Without the cap the seeds' bins shed and take
the lintel's seeds by turns at 8,192 slots, the room the pool keeps following the takes and growing
with them, and the room reads 0.352 from the trace on the mean and 0.407 at worst at frame 128. A
cap by the room of the frame before leaves the corridor's second view read alone with no seed from
its second frame, 406 taken and none by turns, and counted with the room its own takes add the seeds
come to 468. The seeds' bins and the cap with the seeds asking one another read the lintel's room
0.064 and 0.104 at 8,192 slots with 7,407 seeds, and 0.091 and 0.140 at 2,048 with 3,968 seeds
turned away at frame 128. With the seeds tracing only while a hit asks for them, the closed room
seen at its floor alone reads its hits 0.8291 to 1.0000 of its light after 32 frames against a bound
of a 200th, and the store lit by itself reads at frames 128, 256 and 512 at the module's
configuration 0.059, 0.037 and 0.021 from the trace on the mean in the room with a door, 0.130,
0.106 and 0.089 in the lit room beside the dark one, 0.035, 0.020 and 0.010 in the open box, 0.046,
0.022 and 0.012 in the long hall, 0.034, 0.054 and 0.069 under the lintel and 0.144, 0.119 and 0.100
in the court.

The seeds at 8,192 slots at frame 128 hold under the fix and at b19afae 1,363 entries, 0.166 of the
pool, against 1,713 and 0.209 in the room with a door, 2,052 and 0.250 at both in the lamp's closed
box, 1,138 and 0.139 against 1,161 and 0.142 in the lit room beside the dark one, 2,572 and 0.314
against 7,479 and 0.913 under the lintel, 1,786 and 0.218 against 1,864 and 0.228 in the open box,
864 and 0.105 against 918 and 0.112 in the long hall, 1,537 and 0.188 against 2,373 and 0.290 in the
vestibule, 3,412 and 0.417 against 3,497 and 0.427 in the court, 1,257 and 0.153 against 1,294 and
0.158 at the wall under a lamp and 1,324 and 0.162 against 1,349 and 0.165 in the held out room, and
no scene goes short at any cascade, where the lintel went short by 1,420 and 186 and the court by 67
and 80, all by readings not committed. A seed's rays ask for none, so the seeds' count is the same
with or without each tracing at every frame, and they take 32 rays a frame each (`SplitSeedRays`),
82,304 under the lintel.

The lintel's room at 1,024, 2,048, 4,096 and 8,192 slots reads under the fix 0.260, 0.125, 0.033 and
0.039 from the trace on the mean and 0.363, 0.148, 0.056 and 0.057 at worst at frame 128, the seeds
holding 896, 1,856, 2,572 and 2,572 entries and 420, 14, 0 and 0 turned away, and without the cap
0.389, 0.230, 0.072 and 0.034 on the mean with the seeds tracing only while asked, by readings not
committed. The seeds asking one another read nearer at 2,048 slots and farther at 8,192, as above,
since there they reach the deep room past the first step off the seen faces and here they fill the
pool.

The corridor at 2,048 slots keeps every probe of the finest cascade its second view asks from the
second view's second frame, 5,199 of its 5,932 pixels dark at its first frame against 5,410 and none
from its second as at b19afae, with 1,405, 952, 45 and 9 seeds turned away at its first, second,
eighth and 64th frames, and read alone keeps them from its first with 1,021, 372, 47 and 15, the
seeds holding 458 to 468 entries, 0.224 to 0.229 of the pool, by readings not committed. At 4,096
and 8,192 slots no probe goes short past the first frame after the turn. The seeds' count and share
at a host's views are read once its binding follows.

The store lit by itself reads at frames 128, 256 and 512 at the module's configuration under the fix
0.048, 0.029 and 0.016 from the trace on the mean in the room with a door against 0.045, 0.026 and
0.014 at b19afae, 0.465, 0.451 and 0.440 against 0.470, 0.457 and 0.447 in the lamp's closed box,
0.103, 0.086 and 0.073 against 0.095, 0.077 and 0.064 in the lit room beside the dark one, 0.039,
0.058 and 0.073 against 0.068, 0.081 and 0.090 under the lintel, its worst part 0.057, 0.077 and
0.097 against 0.105, 0.120 and 0.134, 0.022, 0.011 and 0.005 as before in the open box, 0.018, 0.013
and 0.016 against 0.015, 0.020 and 0.029 in the long hall, 0.021, 0.024 and 0.032 against 0.021,
0.025 and 0.035 in the vestibule, 0.176, 0.166 and 0.157 against 0.157, 0.149 and 0.143 in the
court, 0.076, 0.062 and 0.051 against 0.074, 0.060 and 0.049 at the wall under a lamp and 0.076,
0.060 and 0.046 against 0.076, 0.059 and 0.046 in the held out room, the leak 0 in each and no probe
asked with no entry. At an engine's configuration the lintel reads 0.040, 0.058 and 0.073 against
0.068, 0.081 and 0.090, the long hall 0.019, 0.012 and 0.015 against 0.014, 0.019 and 0.028, the lit
room 0.103, 0.086 and 0.072 against 0.095, 0.078 and 0.064 and the court 0.197, 0.187 and 0.181
against 0.180, 0.172 and 0.165, the rest within 0.003 of b19afae (`RC_LADDER=.github/LADDER.md
dotnet test RadianceCascades.Tests --filter FullyQualifiedName~The_Split_Store_Lit_By_Itself`). The
long hall holds near the trace over the frames, where at b19afae it moves away from it, the lintel
moves away from it as at b19afae from nearer, and the court and the lit room read farther, the court
nearer with the seeds tracing only while asked, a difference whose cause is not counted.

The closed room seen at its floor alone reads its hits 1.0000 to 1.0000 with the hits asking, and
1,152 of its 1,280 hits on its walls and ceiling none with the hits asking for nothing, as at
b19afae (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Closed_Room_Seen_At_Its_Floor`). The ladder's rows are as they were, its split
rows lighting no seed (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Ladder`). The short walk reads 0.018 and 0.012 over the walk, 0.016 and 0.008
between steps and 0.014 and 0.011 with the eye still at an engine's configuration and 0.050 and
0.027, 0.014 and 0.007 and 0.010 and 0.009 at the module's, and the whole walk 0.050 and 0.036,
0.006 and 0.003 and 0.005 and 0.004 at an engine's and 0.026 and 0.014, 0.004 and 0.003 and 0.004
and 0.003 at the module's, as at b19afae (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~On_The_Split_Probes`). The dark room's points
take none of the lit room's light, the lit room reading 0.951 of its trace (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~No_Light_Passes_A_Wall`). The wall point at the
lamp's edge fed by every face reads 1.069 and 1.036 of its trace in the short form and 1.098 and
1.051 in the whole form, and fed by its own rays 0.981 and 0.962, as at b19afae (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~The_Corridors_Wall_Point`, the whole form under
RC_LADDER). The sun's step comes within 0.05 from frame 3 and the lamp's switch on and off from
frames 2 and 1, the lid drops the sky to 0.0000 at every frame read, and the turned surface's points
come within a tenth at the 95th part at frame 9, their mean distance 0.221, 0.087 and 0.014 at
frames 1, 4 and 16, all as at b19afae (`dotnet test RadianceCascades.Tests`).

An engine's binding follows with its ninth pass's hits lit and asking for none, the store's layout
holding 64 uints more of ages before the table, 256 bytes, and the tracing of every standing seed
waits on the reviewing session's word should a host's view cost it too many rays.
