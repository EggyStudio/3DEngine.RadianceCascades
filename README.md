[Devlog](https://github.com/EggyStudio/3DEngine.RadianceCascades/blob/main/DEVLOG.md) [Cheatsheet](https://github.com/EggyStudio/3DEngine.RadianceCascades/blob/main/CHEATSHEET.md)

# RadianceCascades

![A closed room lit by one of its walls, through the cascades beside its trace](.github/assets/readings/2026-11-22-readme-room.webp)

A closed room whose left wall gives the light, its other walls, floor and ceiling lit through the cascades on the CPU, beside the light traced to each point.

RadianceCascades is a library for any engine that binds it, taken as a git submodule, for the CPU
side of radiance cascades, their layout, the placement of their probes, the build of the scene field
and the rules of the merge, and their Slang shaders. It references no engine, window or graphics
API, and an engine gives it what it cannot work out where it binds the module.

## Taking it into an engine

An engine adds the repository as a git submodule under `modules/` and references its project, here
from a project one folder below the engine's root.

```bash
git submodule add https://github.com/EggyStudio/3DEngine.RadianceCascades.git modules/RadianceCascades
```

```xml
<ProjectReference Include="..\modules\RadianceCascades\RadianceCascades\RadianceCascades.csproj" />
```

The library's Slang lies under `RadianceCascades/Shaders`, a module a file, which an engine's
kernels import with that folder among the folders its slangc searches.

A clone of the engine fetches the module with `git clone --recurse-submodules`, or with
`git submodule update --init` in a clone made without it, and a workflow checks it out with
`submodules: true` on `actions/checkout`. A change the engine uses is committed and pushed here
before the engine's commit that moves its pointer, so the engine's history never names a commit
this repository does not have.

## Building and testing

The tests take the checks every module keeps from the Tools module, a git submodule under
`modules/Tools`, so a clone fetches it with `git clone --recurse-submodules`, or with
`git submodule update --init` in a clone made without it. An engine that takes the module builds
its library alone, which takes nothing of Tools', and clones with no recursion into it.

With the .NET 10 SDK, and slangc for the tests that compile the library's Slang to SPIR-V and to
WGSL, which `build/fetch-slang.sh` downloads into `build/tools` at the version the script pins:

```bash
build/fetch-slang.sh
dotnet build RadianceCascades.slnx
dotnet test RadianceCascades.Tests
```

Without slangc those tests are reported as skipped, with their reason. The tests that run a kernel
on the CPU take the system's C++ compiler as well, which slangc calls to build the kernel, and are
skipped with their reason where it finds none.

A binding whose light on its device parts from the CPU's can log one probe's trace and merge, each
call the passes make through the shapes it implements with its arguments and result, and each
texel's ray and kept light. `ParityReplayTests` runs the passes again on the CPU with every call
answered from that log, so the two part only where the passes' calls or their kept light part, and
a difference that remains lies in what the binding answers:

```bash
RC_PARITY=<folder of frames> dotnet test RadianceCascades.Tests --filter FullyQualifiedName~ParityReplay
```

Each frame is a folder of `header.json` (the cascades, the field's layout and each texel's place in
the log), `texels.json` (each texel's rays and kept light) and `calls.bin` (16 uints a call, the
kind, the arguments and the result).

## Binding it in your engine

An engine binds the module by making a `SceneFieldPlan<TMesh, TTag>` and handing it each frame the
eye and the meshes it drew. The plan says which cascades of the scene's distance field are built and
from which still meshes, and which moving meshes are stamped as boxes. The module declares no
interface for an engine to implement, and asks what it cannot work out through the plan's type
parameters and the functions its constructor takes.

| Asked | What the engine gives |
|---|---|
| `TMesh` | What it knows a mesh's vertices by, compared through `EqualityComparer<TMesh>.Default`, by reference for an array or a class with no equality of its own, and boxed on each comparison where it is a struct that does not implement `IEquatable<TMesh>` |
| `TTag` | Its own of each draw, an `IEquatable<TTag>` carried to the builds and compared with the rest of the draw, so a draw whose tag changes is its mesh painted again |
| `bounds` | The box around a mesh's vertices in its own space, a `FieldBox` |
| `triangles` | How many triangles a mesh has |
| `options` | Where it gives them, the plan's settings, a `FieldPlanOptions`, each at a default it may leave, as the table below says |
| `parts`, `tint`, `carried` | Where it gives them, the parts a rigid mesh is stamped as, each a `FieldPart`, which `FieldTriangles.Cut` cuts, the color a mesh's boxes are multiplied by, and whether it carries an emissive mesh as a glow light |
| `GlowOptions` | For `GlowLights.Write`, the box around a mesh's vertices, its surface over its box's, which `GlowLights.ShareOf` works out from its corners or its area, and where it gives them, the glow lights' settings, a `GlowOptions` |
| `GlowPart` | Where it gives them, the parts an emissive mesh is carried as, each a `GlowPart`, which `GlowLights.PartsOf` cuts from its corners, and whose boxes `GlowLights.Carries` reads for the plan's `carried` |
| `FrameOrigin` | Where it takes its places against an origin of its own, the frame's origin in doubles, which the glow lights are gathered against and `GlowLights.Place` places them against, and which the split cascades' eye is handed against, every other place of theirs against `FrameOrigin.AtEye`, stepped by `FrameOrigin.Following`, `FrameOrigin.Zero` where it takes none |

| Handed back | What it holds |
|---|---|
| `SceneFieldPlan<TMesh, TTag>.Builds` | Each cascade built this frame, or the part of its build splatted, with its corner, its cells' width and the still meshes it splats, and the `FieldCells` it builds where it builds a region or a shift's slab. The last part of a shift's build moves its cascade, by `ShiftCells` cells along `ShiftAxis`, before the slab's cells are turned into distances, and until then the cascade is read where it was |
| `SceneFieldPlan<TMesh, TTag>.Shapes` | The moving meshes stamped as boxes, each a `FieldShape`, with the bricks they come within in `Bricks`, `BrickRanges` and `BrickShapes` |
| `FieldTriangles` | The layout of the triangles a build's splat reads, 48 bytes a triangle, written by `FieldTriangles.Write`, a corner's color made by `FieldTriangles.Srgb`, and the size of the buffer that holds them by `FieldTriangles.PoolCapacity` |
| `GlowLights` | The block the glow kernel reads, written by `GlowLights.Write` into the span it is given, a head of `GlowLights.Head` bytes ahead of `GlowLights.Most` lights of `GlowLights.Bytes` each, or the lights alone, and how many carried emitters there were |
| `GlowLight` | A light `GlowLights.Gather` finds, its box's middle and half sides, its light, its share and the faces it emits from |
| `GlowPlaces` | The place each light is written in, kept from frame to frame by the one the engine hands `GlowLights.Write`, with the count of places taken and the bits of those whose light is the frame before's |

The library's Slang, under `RadianceCascades/Shaders`, asks an engine for its own images and
buffers through interfaces its kernels implement, each a struct of the engine's own handed to the
library's functions, and the engine keeps its bindings, its threads and its atomics.

| Slang interface | What the engine's struct reads or writes | Read or written by |
|---|---|---|
| `ISplatCells` | Keeps a cell's least code and the least code of a face it lies straight behind, an atomic minimum on a GPU | `splatCodes` |
| `IPaintCells` | Reads the code a cell kept and paints it its nearest surface's color, emission and gloss, and keeps the least way of the sheet whose code it kept, an atomic minimum on a GPU | `splatPaint` |
| `IResolvedCells` | Reads a cascade's resolved distances about a cell | `pinched` |
| `IStampShapes` | Reads the shapes of a brick's run, each as `FieldShape.WriteStamp` writes it | `stampCell` |
| `IFieldCells` | Reads a cascade's cells' paint, faces and distances | `paintFacing`, `paintAt` |
| `IFieldVolume` | Reads the finest cascade holding a point, a cascade's corner and cell, its field between cells and a cell as it is | `seamSheet`, `fieldDistanceIn`, `fieldDistanceSheetIn`, `fieldNormalIn`, `traceField`, `traceFieldSheets`, `traceLeavingSheets`, `reachAlong`, `reachTexel` |
| `IMarchSteps` | Takes each step a march makes, which `NoSteps` passes over | `traceField`, `traceFieldSheets`, `traceLeavingSheets`, `traceProbeRay`, `marchToOpenSpace`, `reachAlong`, `opaqueAlong`, `seesAcross`, `mergedLight`, `mergeTexel`, `stageProbe`, `gatherTraced` |
| `IProbeField` | Reads, beyond `IFieldVolume`, the light a surface a ray meets or crosses sends back along the ray as the engine shades it, from the hit's place, the ray's way, the cascade and the cell, and the share of light that passes a unit of a surface's depth | `traceProbeRay`, `marchToOpenSpace`, `opaqueAlong`, `seesAcross`, `mergedLight`, `traceTexel`, `mergeTexel`, `stageProbe`, `gatherAt`, `gatherTraced` |
| `IFarProbes` | Reads a far probe's light at a texel and how far its ray toward each way of its reach map went, the merged light and reach maps of the level above a merge's or of the finest level a gather's, which `TracedMeans` reads at fewer texels than traced | `mergedLight`, `farTexelsLight`, `farProbeSees`, `mergeTexel`, `gatherAt`, `gatherTraced` |
| `IFarSkyProbes` | Reads, beyond `IFarProbes`, the share of the sky in a far probe's texel's light, what it would be under a sky of 1 with every surface unlit, which `TracedSkyMeans` reads at fewer texels than traced | `mergedLight`, `farTexelsLight`, `mergeTexel`, `gatherAt`, `gatherTraced` |
| `IProbePlaces` | Reads where a cascade's probe stands, by the engine's own rule where it moves a probe off a surface, which `GridPlaces` gives as the grid's place | `traceTexel`, `reachTexel`, `mergedLight`, `mergeTexel`, `gatherAt`, `gatherTraced` |
| `ISky` | Reads the sky's light along a way, for a ray that leaves the field, which `UniformSky` gives as one light | `lastCascadeLight`, `mergedLight`, `settleTexel`, `mergeTexel`, `gatherTraced`, `mergeSplitCascade` |
| `ISkyShare` | Reads, beyond `ISky`, the share of a sky of 1 a ray leaving the field along a way takes, 1 for a sky lent whole, which `WholeShare` and `UniformSky` give | `lastCascadeSkyShare`, `mergedLight`, `settleTexel`, `mergeTexel`, `gatherTraced` |
| `IProbeLight` | Reads a probe's merged light at each of its texels | `lightTaken` |
| `IProbeRays` | Keeps the ray each texel of a cascade traced, how it ended, where, the share of light it carries and the light it met, and reads it back | `traceTexel`, `settleTexel`, `mergeTexel` |
| `IReachTexels` | Keeps how far each ray of a cascade's reach maps went, `ReachOpen` where it met no surface and `ReachInside` along every way of a probe inside a mesh, which `IFarProbes` reads back | `reachTexel` |
| `IMergedLight` | Keeps each texel's light merged from every distance past its probe, which `IFarProbes` reads back for the level below and the gather | `settleTexel`, `mergeTexel` |
| `IMergedSkyLight` | Keeps, beyond `IMergedLight`, the share of the sky in each texel's merged light, which `IFarSkyProbes` reads back | `settleTexel`, `mergeTexel` |
| `IMerge` | Brings a texel the light from past its ray's end out of the coarser cascade's probes, a merge of the ladder's under its own name, which `MergeAtRayEnd`, `MergeByReachSight`, `MergeByMarchedSight` and `MergeAboutProbe` give, and says whether it reads the per-probe stage | `mergeTexel`, `gatherTraced` |
| `IProbeStage` | Works out one value for a probe of a cascade from its place and the far cascade's probes, once a probe for every texel of it to read, which `FarSightLines` gives as the lines of sight to the eight far probes about it | `stageProbe` |
| `IStageKeep` | Keeps each probe's value of the per-probe stage, one uint a probe | `stageProbe` |
| `IStageValues` | Reads a probe's value of the per-probe stage back for a merge that reads it, which `NoStageValues` gives as none | `mergeTexel` |
| `ISurfacePoints` | Reads a surface point's place and normal and keeps the light it takes | `gatherSurface`, `gatherAt`, `gatherTraced` |
| `ISurfaceSkyPoints` | Keeps, beyond `ISurfacePoints`, the share of the sky in the light a surface point takes | `gatherSurface`, `gatherAt`, `gatherTraced` |
| `IHeldLight` | Keeps and reads the light each side of the surface nearest each of the field's cells within a cell and a tenth of a surface sends, its own apart from its probes' light, one side for a solid's cell and two for a sheet's (`heldSide`), and gives the share of the probes' light a hit takes, which the merge reads at a hit through `HeldHitLight` in place of the engine's shading | `holdCellLight`, `holdListedCell`, `HeldHitLight` |
| `IHeldShading` | Shades a held cell's surface, its own light and its probes' apart, which `WholeShading` gives from `IProbeField.hitLight` as its own alone | `holdCellLight`, `holdListedCell` |
| `IHeldList` | Keeps the list of the field's cells whose light is held, a cell added as `listHeldCell` finds it, the count of cells listed and each listed cell, which `holdListedCell` holds a thread a cell | `listHeldCell`, `holdListedCell` |
| `IGatherLevels` | Reads the levels a surface point is gathered from and a cone is read from, finest first, each level's cascade at the texels it keeps, a probe's merged light at a texel, its reach toward a way and its place, which `GatherLevelProbes` reads as one level's `IFarProbes` and `IProbePlaces` | `gatheredLevel`, `gatherSurface`, `coneLevel`, `ConeAtProbes` |
| `IGatherSkyLevels` | Reads, beyond `IGatherLevels`, the share of the sky in a level's probe's texel's light, which `GatherSkyLevelProbes` reads as one level's `IFarSkyProbes` | `gatherSurface` |
| `IConePoints` | Reads a point's place, normal, way toward the eye, roughness and the finest level its gather reads, and keeps the light its cone reflects | `readCone` |
| `IConeRead` | Brings the mean light of the cone a rough surface reflects toward the eye from the levels about it, one read behind one name, which `ConeAtProbes` is the first of | `readCone` |
| `IVisiblePoints` | Reads, beyond `ISurfacePoints`, whether a pixel sees a surface, false where its depth is the far plane's, by which a seen point asks the split cascades' store for its probes, and keeps and reads which of the eight probes of the finest cascade about its point it adds its rays to, the probe's cell by its low two bits on each axis in six bits of a byte a pixel, which `askSeenProbes` keeps (`keepProbeCorner`) and `traceSeenRays` reads in the same frame (`probeCornerAt`) | the split cascades' passes |
| `IRayHits` | Traces a part of a ray between a start and an end, from a seen point or across the gap between a probe's interval and the next cascade's, how it ended, where, the share of light carried and the light it met, and the part from a seen point's start with the face it leaves read as no hit (`offFace`), and each of the two with no light (`alongUnlit`, `offFaceUnlit`) for the marches whose end alone is read, which `FieldHits` gives from the field's march, its unlit marches through `UnlitField` | the split cascades' passes |
| `IStoreUints` | Reads, writes, adds to and compares and exchanges the store's uints, an atomic add and an atomic compare and exchange on a GPU, in which the passes keep the table from each probe's key to its entry, each entry's key, the frames it was taken and last asked for, its cell and the seed a ray's hit gave it, the free entries and the count standing in each cascade | the split cascades' passes |
| `IStoreSums` | Reads, writes and adds to the two halves of the sums the seen points' rays add to each way of the store's own light, the light's in red, green and blue and the share that left the world and the rays' share let through, count, squares and the kept share that left, an atomic add on a GPU, each half in two buffers on the least device, cut where the own light is (`splitLightCut`) | the split cascades' passes |
| `IStoreLight` | Reads and keeps the store's light, each probe's light along each of its ways with the share let through, kept from frame to frame, and past it the light merged from the cascades above, the finest's first along the second cascade's ways, in five buffers on the least device, the own light and the coarse cascades' merged light each cut at `splitLightCut`, split where `splitLightFirst` at the cut and over every cascade ends and where `splitMergedFirst` at the second cascade and at the cut ends past it | the split cascades' passes |
| `ISplitChanges` | Gives the boxes of the world whose surfaces or light changed at a frame, a build's box of the field plan grown by its cell, a lamp's place grown by its range, the field's extent for the sun or the sky, every one of them since a store at rest finds none by itself, which `NoSplitChanges` gives none of | `traceSeenRays`, `traceSeedRays`, `keepSplitLight` |
| `ISweepVolume` | Reads and keeps the swept volume's six buffers, the steps a surface stops about each cell, the light its surface sends along each set of the ways, the light a cell took toward each of the six axes along each set of the ways, the sum of those sets, the light blocks pass on and the last turn in which the light each cascade's surfaces send moved, the last by atomics, with the light that comes in past the coarsest cascade and where each cascade's corner lies and lay in its last turn | `sweepStops`, `sendLight`, `sweepBlock`, `sumSets` |
| `ISweepLight` | Reads the two of those buffers that hold what a pixel takes, the steps a surface stops about each cell and the sum of the light a cell took toward each axis, so a pass that draws binds these two alone | `lightOnto`, `lightAlongBoth` |
| `ISweepSurfaces` | Shades the surface nearest a cell, the light it sends of its own and the share of the light on it that it reflects | `sendLight` |
| `ISweepGroup` | Gives a thread group's lanes, its barrier, its shared memory, 27,180 bytes, and the first thread's value to all of them, which WGSL reads through `workgroupUniformLoad` | `sendLight`, `sweepBlock`, `sumSets` |
| `IVoxelStore` | Reads the store of filled voxels, its levels' boxes and a uint each of its entries, blocks, bricks and records | `walkVoxels`, `walkVoxelsAndCopies`, `VoxelStoreRays` |
| `IVoxelPlaces` | Gives, beyond `IVoxelLevels`, where each copy of what moves stands. `VoxelStill` and `VoxelMoving` are ready, for a store without copies and one with them | The passes of `rc_voxel_light` |
| `IVoxelLevels` | Gives the count of the store's levels, their cells a side and each level's box, for a pass that binds nothing else of the store | `voxelLevelOf` and the passes of `rc_voxel_light`, as each one's constraints name it |
| `IVoxelTriangles` | Gives a triangle of a copy's mesh where the copy stands, with its color, its open edges, the part of its picture that stands and the light it sends of its own | `cutVoxelTriangles` |
| `IVoxelReads` | Reads a buffer of uints a pass over the voxel store takes and leaves as it is | `walkVoxelsAndCopies` and the passes of `rc_voxel_fill` and `rc_voxel_light`, as each one's constraints name it |
| `IVoxelWrites` | Writes, beyond `IVoxelReads`, a uint that one thread changes | `emptyVoxelGrids` and the passes of `rc_voxel_fill` and `rc_voxel_light`, as each one's constraints name it |
| `IVoxelAtomics` | Adds to, beyond `IVoxelWrites`, joins the bits of or keeps the greatest of a uint that several threads change, an atomic on a GPU | The passes of `rc_voxel_fill` and `rc_voxel_light`, as each one's constraints name it |
| `IVoxelClaims` | Keeps, beyond `IVoxelAtomics`, the least of a uint, puts a value in it for the one it held and swaps one it expects for another, by which threads claim a uint before one another | `standVoxelCopies` and the passes of `rc_voxel_light`, as each one's constraints name it |
| `IVoxelRows` | Clears the cells' uints four at a time | `wipeVoxelCells` |
| `IVoxelLamps` | Gives the lamps whose light the bounces take and the pixels where they are to, 256 at most, each with its place, its light, the most it may give and whether it stands | `renewVoxelLights`, `shadeVoxelEnds`, `chooseVoxelLamps`, `castVoxelLinks`, `takeVoxelAsks`, `lightVoxelEnds`, `loadVoxelLooks`, `lightVoxelPixel` |
| `IVoxelLightBoxes` | Gives the boxes in which the store changed, eight at most, each with its margin, and the one about all of them | `turnVoxelLight`, `renewVoxelLights` |
| `IVoxelRays` | Sends a ray that leaves a face and gives what it meets, which `VoxelStoreRays` does by `walkVoxels` | `claimVoxelLights`, `makeVoxelLights`, `castVoxelLinks`, `shadeVoxelEnds`, `mixVoxelViews` |
| `IVoxelPicture` | Gives a pixel's depth, its face's way and the way it is shaded by | `noteVoxelPixel` |

The swept volume carries the light through the field's own cells along a fixed set of ways, with no
probe placed and no ray drawn, and [ARCHITECTURE.md](ARCHITECTURE.md) explains how. `rc_sweep.slang`
holds its passes and `SweepShape` the sizes of its buffers and the counts of its dispatches. An
engine makes the volume with its buffers at 0. Where the field changed it runs `sweepWalls` over the
cells and keeps what each gives in the stops, then `sweepStops` over them and the cells beside them,
with a barrier between. It counts the turns, and where the field, a lamp, the sun, the sky or a
surface's color changed, and where it made the volume, it keeps the count of the turn it is about to
record and hands it to every turn from then on (`SweepPass.changed`). A turn is a dispatch of
`sendLight`, `SweepShape.Side` groups along x and y and `SweepShape.Deep` along z, with a barrier on
the light sent and the turns kept after it, then one of `sweepBlock` over the same groups for each
of `SweepShape.Waves` waves, with a barrier on the light passed on and the light taken after each,
and last one of `sumSets` over the same groups, whose sums a pixel reads. A turn carries light along
24 of the ways, one set of `SweepShape.Sets`, so a volume of 96 ways takes no longer a frame than
one of 24 and four times the turns to answer a change. A frame works one, two or four cascades,
which `Deep` explains. `sweep_hand_kernel.slang` among the tests' kernels gives each interface over
buffers.

An engine lights a pixel by one call, `lightOnto` about one way or `lightAlongBoth` about two, in
whichever pass it shades in, with the eye the cascades lie about, the place seen, the normal of its
face, which places the read, and the way the light is taken about, the normal the pixel is shaded
with, so a normal map shapes this light too. It gives the light and a 1 beside it, or a 0 where
walls shut every cell about the place, and an engine takes a neighboring pixel's light there and
nowhere else. A pixel that also mirrors takes it by `lightAlongBoth`, about that normal and about
the way its view is mirrored along. The place is found once for both, so the field and the volume's
two buffers are read as often as for one, and each light is to the bit what `lightOnto` gives about
that way alone. A thin leaf's far side is asked with both normals turned about, and fog takes the
light onto the six axes, added up over 6 pi. Either call reads the field's distance once at most
pixels, in each of the one or two cascades it reads. By an edge it reads it 15 times there and up to
20 more on the way back to the face, by readings not committed. `sweep_read_hand_kernel.slang` among
the tests' kernels binds `lightAlongBoth`.

The read has ten limits, in cells of the cascade a place is read from.

- A face close to a thin wall that stands before it may take the light behind that wall. Before a
  box's face a wall without thickness that stands turned among the cells lets it through to 7 places
  in 10 at three tenths of a cell, to 6 in 10 at four tenths, to 1 in 20 at half a cell, to 1 in 40
  at six tenths and to 1 in 200 at the most from nine tenths on. A wall in line with the cells goes
  by where it lies in its cell. Between two cells it lets none through from four tenths on. In a
  cell's middle it does to 9 in 10 at four tenths, to 5 in 6 at half a cell, to 1 in 6 at six tenths
  and to none from seven tenths on. A wall half a cell thick lets it through to 1 place in 500 at
  the most. A thin wall that itself faces a box so close takes no light at most places, and an
  engine gives them a neighbor's. These are readings not committed.
- A floor thinner than half a cell lets some of the light under it through to the wall on it, since
  the cells' stops miss it. On a floor a quarter of a cell thick 1 place in 200 of the wall's lowest
  three cells takes some, by readings not committed. A wall whose face runs on down through its
  floor leaves the floor's inside open beside it, and there light comes to the wall's foot through a
  floor of nearly a cell too. Over a floor thinner than a cell whose top lies 0.3 to 0.65 of the way
  up its cell, some places at a wall's foot take light from under the floor. They are 820 of 12,000
  places on the walls of a room at the most, by readings not committed.
- In a room whose walls are thinner than a cell some places take no light, most of them near its
  edges, and an engine gives them a neighbor's. A cell of the room beside such a wall may count as
  inside it, and the way from the point that is read back to the face may come too near the wall. Of
  the places on the walls, the floor and the ceiling about 1 in 80 takes none with walls of six
  tenths of a cell and 1 in 6 with walls of a fifth, by where the walls lie among the cells. About 1
  in 600 and 1 in 50 take some light from outside. With walls of a cell every place takes light and
  none from outside (`Walls_A_Cell_Thick_Leave_No_Place_Of_A_Room_Without_Light`).
- A wall one or two cells high and no thicker than a cell lets light into its shadow where it
  stands turned or tilted among the cells, since the middle of a cell beside it may see over the
  wall where the floor under that cell does not. The floor behind such a wall beside a lamp takes up
  to 0.53 of the light past the shadow at one cell's height and up to 0.15 at two, by readings not
  committed.
- A wall with no thickness gives the field no side, so within a few hundredths of a cell of the edge
  two such walls meet along, and in a corner of three, a place may read the light of the wall's
  other side. Among walls with an inside none does.
- A small bright patch lights a wall unevenly, since the ways lie far apart for it. A square of
  light 4 cells wide sends 0.99 of its light over a whole room, while a wall 24 cells across from it
  takes 1.5 times the light it should on the mean and from 0.07 to 2.9 times it by place, least
  right across from the square. Where the square is half as wide as its distance no pattern is left
  to see, and the wall takes 0.80 to 1.48 times the light it should. Finer cells make it more
  uneven. The figures are by readings not committed.
- A bright body a cell or two wide sends more or less light than it has by how it lies among the
  cells, since their stops give it an outline of whole cells. A cube of light 2 cells of the finest
  cascade wide, moved through a room by a quarter of such a cell along each axis at a time, sends
  0.66 to 1.88 times its light, by readings not committed, so its light goes up and down as it
  moves. An engine lights by such a body itself, as by the lamp below.
- A lamp no wider than a cell may send nothing at all, since a cell asks the surface nearest its
  middle and the lamp may lie between two. An engine lights by such a lamp itself and gives the
  volume, as the light a surface sends of its own, what that light leaves there. To have the pixels
  and the fog read a lamp too, it adds the lamp's light onto a face up and one down each axis, its
  shadow taken off, to the sums a cell keeps in `keepTotal`, worked out at the cell's middle. In
  `ownLight` it gives the surface's share of what `lightOnFace` makes of such six worked out at the
  surface's point, which `surfaceBy` finds, since the middle lies nearer to the lamp and the surface
  would send more than it takes. The shadow of the middle serves for both. `sendLight` reads the
  swept light another way than `lightOnFace`, since the normal slants in the cells at an edge and
  what they send too much comes back at every bounce.
- A cell by a box's edge looks at two faces and sends one light for both, a mix of the two. In a
  room that is few cells wide such cells are many. One 4 cells across with a lamp and two turned
  boxes reads 0.98 or 1.30 times its light on the mean by where it lies among the cells, and one 8
  cells across 1.02 or 1.13 times, by readings not committed.
- Such a lamp's light is read uneven near the lamp. A wall 8 cells from it in line with the axes
  takes 1 to 1.3 times it by where the wall lies among the cells, so a wall a few degrees out of
  line may show bands of it. A wall halfway between two axes takes 0.92 to 0.97 of it and one
  halfway between three 0.84 to 0.89. Beside a shadow that falls aslant a place may take 1.6 times
  it, by readings not committed. Other light on a wall between the axes may be read too bright or
  too dark as well, 1.308 times what it is on the mean of a court's high wall that stands askew, and
  0.632 of it on a tilted wall where light from behind crosses only the cells within one of the
  wall, by readings not committed.

The volume's cascades lie where the field's do and move with them. A cascade whose field the eye
carries on moves in a turn of its own. The engine says its new corner from the turn before, the next
coarser cascade's, on (`ISweepVolume.cornerOf`) and the corner it had in its last turn beside it
(`cornerBefore`). Between those two turns it moves the field and runs `sweepWalls` and then
`sweepStops` over the cascade's cells, and it says the scene changed. Each cascade lies around the
eye. A step of 16 cells and one of slack leave the eye at most 9 cells off its middle
(`SweepTrail`), so its sides stand 23 cells from the eye or farther, and `lightOnto` leaves a
cascade 21 cells from the eye (`SweepReach`). Where the field trails the eye, by a small budget, a
fast eye or a jump, `lightOnto` leaves the cascade 30 cells from its middle, 2 before its side, and
takes nothing of a coarser cascade that does not hold the place yet. The light on a wall may shift
then as the cascade comes after. A place outside every cascade reads the cell at the coarsest one's
edge.

`lightOnto` knows no corner but the field's (`IFieldVolume.cornerAndCell`) and reads the stops and
the light by it, so in every frame that draws a cascade's field, its stops and its light have to lie
at one corner. A plan that leads the eye (`FieldPlanOptions.Lead`) brings a side nearer than the 23
cells, so the light on a wall would shift at its moves, and it does not fit the volume.

The split cascades keep probes only near the surfaces the eye sees, and `rc_split.slang` holds what
an engine hands their passes, the passes that keep their store and the gather from it. Each
cascade's probes stand on a grid fixed in the world, the finest at the store's spacing and each
above at twice the spacing of the one below. A seen point inserts the nearest probe of the finest
cascade into a store keyed by cascade and cell and traces its own rays, whose parts are added to a
probe of each cascade by how far along the ray they lie, so a probe keeps its place and its light
while the eye moves, and a fixed point reads the same probes from wherever the eye stands. Beside
the four interfaces above an engine hands those passes two structs by value, as it hands a
`ProbeCascade`. `SplitFrame` holds the eye's place, about which the store's keys are read back and
by whose distance a seen point's rays start off its surface, and the frame's count, which the ways
of a seen point's rays step along and a probe's age is counted in. `SplitStore` holds the store's
shape, the most probes of the finest cascade it holds, the finest cascade's spacing and the count of
cascades, made once a dispatch as `SplitStore(slots, spacing, cascades)` or the three in braces,
which hold the three without a setter. An engine that lays the pools out on the CPU makes it as
`SplitStore(slots, spacing, cascades, side, low, high)`, the side of the square the finest pool's
slots cover (`SplitStoreShape.PoolSide`) and the first entries of the pools of the second to the
fifth cascade in `low` and of the sixth to the ninth in `high` (`SplitStoreShape.PoolFirst`), 36
bytes of the dispatch's constants, so no thread takes the pools' root and division a cascade. Each
pass lays the store out once (`splitLaidOut`) past the tests that end most of its threads, the
light's firsts from the pools' and the pools' too where the shape holds the three alone, and an
engine's own code that reads a first of the pools or of the light, as `splitLightFirst` and
`splitLightAt` do, lays its shape out the same way, since a shape the constructor made reads 0 for
each first it was not handed. An entry that needs a first before any of its tests, as the light an
engine binds in parts needs where the own light is cut and where it ends (`splitLightFirst` at
`splitLightCut` and at the count of cascades) and where the finest's merged light and the coarse
merged light's part below the cut end (`splitMergedFirst` at the second cascade and at the cut),
takes it from `SplitStoreShape` on the CPU through the dispatch's constants, `LightFirst` at
`LightCut`, `OwnLights`, and `OwnLights` with `MergedFirst` at the second cascade and at the cut
added, so no thread lays the pools out for it. The store's uints take 32-bit atomics alone, which
every target the module compiles to has, and a probe's light is added to them as a whole number,
since an atomic add of a float is not on every target. An engine keeps them as a buffer of atomics,
`RWStructuredBuffer<Atomic<uint>>` in Slang, since WGSL changes a uint atomically only in an array
of atomics. `split_hand_kernel.slang` among the tests' kernels gives each interface over buffers so
and runs the store's passes over them, and compiles to SPIR-V, WGSL, HLSL and Metal (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~SlangTests`). The eye's place an engine hands
the split passes in `SplitFrame` is taken against the frame's origin, a `FrameOrigin` it keeps in
doubles at whole multiples of `SplitStoreShape.OriginStep` along each axis, 512 of the coarsest
cascade's spacings, 4,096 units at the default shape, worked out in doubles by
`FrameOrigin.Against(x, y, z)`. It hands every other place against the eye as the frame holds it,
the seen points' places (`IVisiblePoints`), the corners of the field its rays are traced through
(`IProbeField`), the places of the hits its own trace gives (`IRayHits`) and the boxes a frame
changed (`ISplitChanges`), each worked out by `origin.AtEye(eye).Against(x, y, z)` with `eye` the
float the frame holds. The places the passes give the engine are against the eye alike, the place
`IProbeField.hitLight` shades among them, so the lamps and shadows it lights a hit by take that
place against the eye, and `splitHolds` takes its point against the eye. The passes keep a probe's
cell against the frame's origin, for its key and its slot, and work its place out from the eye's
cell, so the floats they work in are no larger than the store's reach about the eye wherever the
eye stands, and a room 2,048 units from the origin, where a float's step is 1/4,096, keeps the light
it keeps at the origin to the bit (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Split_Room_2048_From`). Each frame it asks for the origin from the eye's place in doubles,
`origin.Following(x, y, z, shape.OriginStep)`, which keeps it along an axis until the eye lies more
than three quarters of a step from it and then takes the multiple nearest the eye, so an eye that
crosses back and forth over a boundary steps it once. Where the origin steps, the engine dispatches
`moveSplitOrigin` once over the store's entries (`SplitStoreShape.Entries`) before the frame's
other passes, handing it the steps `next.StepsFrom(origin, shape.OriginStep)` gives, which moves
each probe the store keeps to the new origin and leaves its key, the table and the light as they
are, so the store reads against the new origin as against the old. An engine whose world stays
near its origin hands its eye against `FrameOrigin.Zero`, never steps it, and takes the other
places against `FrameOrigin.Zero.AtEye(eye)` alike.

Each frame an engine runs the store's passes in order, a dispatch each. `clearSplitTable` empties
the table and the asks for seeds kept beside it, a thread a slot (`SplitStoreShape.TableSlots`), and
counts each probe of every cascade by how many frames ago a point last asked for it, the finest
cascade's probes holding a seed apart. `keepSplitProbes` puts back in it each probe asked for within
the frames its cascade's pool has room for, a thread an entry, and frees the others, so a probe no
point asks for stands until its pool presses, those asked for longest ago going first, and the eye
finds the probes it left still standing as it comes back. A probe of the finest cascade whose ways a
change let go is freed too where no point or hit has asked for it since. No ray goes to such a
probe, and a ray's hit that finds a probe standing reads its light and asks for no seed, so a lamp
switched while its walls are out of view would leave them dark in every face they light (`dotnet
test RadianceCascades.Tests --filter FullyQualifiedName~No_Point_Asks_For_Since_A_Change`). A probe
above the finest that seeds alone have led to stands while one of them does, its pool keeping
it as one asked for, and is freed once none does and none has asked for it within 16 frames
(`SplitFedFrames`), and the merge of the probes about it reads it without asking for it. The
seeds stand on walls out of view, their rays start from one place each, and the eye that turns
to those walls leads to other probes, so one left of the seeds' would lend them its light for
as long as it stood. Handed the field the rays march, it also has the ways of a probe let go
most of the rays they hold at the frame finer cells of the field come to hold its place than
any that have. A probe seen from far off fills its ways through the wide cells of a coarse
cascade, whose faces lie off the world's by up to a cell, and the mean over its rays would
carry that light through hundreds of frames after the eye has come near. A way whose light was
gathered through wider cells keeps fewer of those rays, all of them where the cells were
up to about as wide as its cascade's spacing, 32 where they were twice as wide, 2 at four times and
none past that (`splitWakeKept`, 512 times the fourth power of the spacing over the width,
`SplitKeptRays` at most). So the rays of a probe seen from far off go whole. Near the eye the cells
before were fine enough for a wall's light to be near right, and a mean of fewer rays would step as
the eye walks and the field moves with it. An entry of a pool takes 12 uints
(`SplitStoreShape.EntryUints`), its key, the frames it was asked for and taken, the place of its
seed, or above the finest the last frame a seed that led to it stood, 0 where seen points have led
to it, its cell along each axis, its seed's normal, the width of the finest cells that have held it,
the frame finer ones last came to, the rays a way kept there and the frame a change last let one of
its ways go. Since the width is kept, an eye walking to and fro over a cascade's edge lets the rays
go once. A wall, the floor before it and the side wall by it lie 0.099 of their trace from it at the
mean 16 frames after the eye has come beside them from 32 units off, and 0.064 after 64 (`dotnet
test RadianceCascades.Tests --filter FullyQualifiedName~A_Wall_First_Seen_From_Far_Off`), where the
pass handed no field leaves them 0.437 and 0.298 (by readings not committed). Each pool keeps room
for twice the probes taken in it the frame before and for a sixteenth of its entries, the
coarsest for half of them always, and keeps every probe asked for the frame before. The table
holds eight slots for each of the finest pool's entries, so the pools' entries fill under two
fifths of it from 1,024 slots, since a probe whose key meets every slot its search passes held
by other keys as `keepSplitProbes` puts it back is let go though asked for. The finest pool
keeps its seeds in the room its seen points' probes leave, so where it presses the seeds go
first, and takes an entry for a seed only where the pool would keep it at the next frame
(`takeSeedAsks`), since seeds taken past that would be shed there and the room their takes add
would shed the rest, so the seeds would be taken and shed by turns. `askSeenProbes` asks for
the probe of the finest cascade each seen point adds its rays to, the nearest of the eight
about it that it sees from where its rays start, or the nearest of all where it sees none
(`splitSeenCell`), a thread a point, keeps which of the eight it is for the frame's trace, which
takes the same points, and lets go the seed that probe holds, so it is kept as the seen points' and
takes their rays alone. The nearest of all stands behind the face a point lies on for half the
points of a face, and past a wall thinner than its spacing, where the gather would not read the
point's own rays. A view may ask for more probes of the finest cascade than its pool holds, as an
open floor seen from high above does. `askSeenProbes` counts the first point to ask for each probe
that does not stand in `SplitStoreShape.SeenBins` bins, 256, by the distance in cells of the probe's
cell from the eye's, and `takeSeenProbes` takes an entry for each, a thread a slot, where the asks
counted in its bin and those before it are no more than the pool has free. So the probes nearest the
eye stand first, the bin where the pool's room ends is refused whole, and a frame takes the same
probes in any order a device runs the threads in. A probe refused there asks for the probe of the
second cascade above its cell in its place (`splitAskInStead`), and `keepSplitProbes` sheds the
probes of the finest cascade that hold no seed from that bin out, the farthest first. A point none
of whose eight probes of the finest cascade stands reads the eight of the second cascade about it,
each by its weight by place times how much of it the point sees, those of the third where it sees
none of them and so upward (`splitGatherAbove`). It takes no light of a probe it does not see, since
the probes above the finest stand farther apart than a wall of one cell is thick and one past the
wall is among the eight nearest a point by it (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~PressedWall`). `SplitStoreShape.Refused` counts the probes refused at the last
frame. `askCascadeProbes` asks for the nearest probe of the cascade above for each
probe of a cascade asked for in the frame, or for the frame after by a ray's hit (`splitHitLight`),
a point's gather reading it or the merge of a probe it lends light to (`splitAskRead`), once for
each cascade but the coarsest. After a cut a view may ask for more probes than a pool has free. The
pass gives each one refused there that a seen point leads to the entry of a probe none does, by up
to 64 tries (`SplitServeTries`), the first 32 passing over the probes asked for, so where the pools
hold as many, every probe the view leads to stands at its first frame (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~A_Full_Pool_Refuses`). It serves none for the
coarsest cascade, whose pool keeps the more room. A probe above is taken as one that seeds alone
have led to, and where a probe that seen points have led to asks for it at a later frame it is so no
more, and each of its ways keeps its light as the mean of 4 rays at most (`SplitFedRays`), so the
seen points' rays soon outweigh the seeds'. The faces an eye turns to at once so read within 1.5
hundredths of a store that saw them from the start 32 frames after the turn and within one after a
thousand (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~SplitTurn`). `traceSeenRays` sends each seen point one ray a frame, or fewer
where many share a probe, a thread a point, to the probe the ask kept for it rather than marching
the point's sights again, its way stepping along a low-discrepancy sequence of the plane from an
offset of the point's own, one step a frame, laid on the half of the sphere its normal faces so each
step stands for an equal share of it. It starts a thousandth of a unit off the surface along the
normal, as a traced reference starts its rays (`splitRayOrigin`, `SplitSeat`), and the march from
there reads the face it leaves as no hit while it lies in the band the field reads that face within,
however far it runs along the face, a ray that goes into the face ending at the field's hit there
(`IRayHits.offFace`). A ray meeting a sheet within that band ends where it crosses the plane a cell
keeps of that sheet, one other than the sheet it leaves, so none of the rays off a floor at three
places passes a sheet lying 0.02, 0.05 or 0.1 above the floor or standing 0.01 or 0.03 off its
start, and none off a sheet's own face or an open floor ends near it (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~FieldReadTests`). The ray is marched in parts,
one over each cascade's interval, the finest 1.6 of the finest spacing long and each above reaching
four times as far past the one below. The finest's part starts at the point's start. Each part above
starts on the segment from the point's start toward its probe's place, a quarter of that probe's
spacing short of it (`SplitPartReach`), or at the point's start where that lies nearer. A start
lying nearer the point's surface than the point's start is raised along the normal to the point's
start's height above the second cascade, so no part reads its own surface in its probe's place, and
the second cascade's part keeps the point's start. A part keeps the point's start too where the
march to its start meets a face or where the march from there along the ray to its interval's start
does (`splitPartStart`), so the rays a coarse probe holds start near where it stands, no start moves
through a face, and no part reads past a face it was not marched to, and those two marches take no
light, their ends alone read (`IRayHits.alongUnlit`, `offFaceUnlit`). Each interval is marched from
the point's start as well, and where that march meets a face and the part passes, the part takes
that march, so the ray goes on past no face the point's own ray meets. Each part is added to the
probe of its cascade that the point's probe leads up to, at the way it falls in, as its light, the
share it lets through and the parts of a ray it counts, its light the light it met, its share what
it carries where it passes, and apart from that the share it carries where it leaves the world, by
which the merge takes the sky's light along the way, and the next part is marched where it passes
and none where it meets a face, leaves the world or reaches its cap. A point whose probe of the
finest cascade was taken within the last `SplitFreshFrames`, 16, sends `SplitFreshRays`, 4, rays a
frame rather than one, each a quarter of the sequence's steps past the last, which lays a frame's
four on a lattice over the square, so a surface coming into view fills its probes' ways within those
frames rather than over the many frames one ray a point takes to reach them. The points of a probe
together send it `SplitProbeRays` rays a frame at most, one along each of its ways, and
`SplitFreshRays` times that while it is fresh. `askSeenProbes` counts the points that ask for each
probe, and where they would send more, each sends the share the count gives it, its fraction by a
draw of the point and the frame. An engine hands both passes the same points, since one that asks
with a part of the points it traces sends a probe more than its rays by the ratio of the two. The
rays of a view so follow the probes that stand in it and not its pixels, and the light of a floor
many points crowd lies 0.005 from that of a ray a point (`dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~Points_That_Crowd_A_Split_Probe`). A change shows at its own frame,
since the ways it lets go take that frame's rays alone (`keepSplitLight`). From the next frame on
each probe of the finest cascade is asked along a way drawn for it and the frame and along the one
against it, and where a way there holds the change, all its points send more rays and it takes more
of them (`SplitLetGoRays`), until the ways' light is whole again, the mean of `SplitKeptRays` rays,
and for `SplitAskFrames`, 64, frames at most from the change that last let one of its ways go. A way
few of the points face takes hundreds of frames to its rays, and a probe that asked until then would
ask for every point's rays long after its other ways are whole (`dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~Send_No_Further_Rays_64_Frames`). The probes above it are asked at their
own cells along the same two ways while a way there takes the light of its frames alone. In the
cascades above the finest a fresh probe's points count each of their rays whole, and a point that
sends more after a change counts one ray a frame at most, each of its rays a share of one in eighths
(`splitRayParts`), so the points of a floor and of a wall under one probe weigh alike in its light.
Were each point to choose by its own ray and count every ray whole, those whose ray went a way let
go would weigh the more until the way was whole, and a store at rest would keep that lean for good.
A small lit place far off, which few rays meet, needs them past the frames a way takes alone, as the
court's strip of sun does (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Lamp_Switched`). A lamp or a sun that moves every frame keeps them there. A
store whose light has settled rests. For `SplitRestFrames`, 128, frames after a probe is taken or
woken each of its ways takes its rays. Past them a way takes rays only until its light is the mean
of enough to rest on (`splitWayTakes`), and a ray is marched no further than the last cascade whose
way takes it (`splitRayTakers`), so most points of a still view send none. A probe taken wakes the
probes it leads up to in the cascades above (`splitWakeAbove`), since their light comes from the
points under them, so a room first seen through a door does not rest on the light of the room before
it. In a room open to the sky a store at rest lies 0.005 from one that never rests, where two that
never rest and draw their ways otherwise lie 0.010 apart, and after a lamp is switched or the sky
doubles it lies within 0.002 from the first frame on (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Split_Store_At_Rest`). A way at rest keeps the rays of its first frames in its
mean, which met less light where light takes many bounces to fill, so a store at rest lies darker
than one that never rests. After 896 frames the floor and the wall of a small room open to the sky
lie 1.0 and 1.6 percent under, those of a second room entered through a door from one at rest 2.0
and 2.4, and those of a closed room whose faces give back 0.8 of the light they meet 11.9 and 12.0,
by readings not committed. The closed room lies 2.6 and 2.5 percent under at frame 224 (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~A_Closed_Room_Whose_Faces_Give_Back`), and it
keeps that light until a change reaches it. Beside a trace that takes every bounce it lies about 23
percent too dark at rest, and 12 to 13 percent at frame 896 where the store never rests. With faces
that give back 0.5 it lies 4 to 5 percent too dark at rest, by readings not committed. An engine
tells the store every change of the scene's light, the sky's and the sun's among them, since no ray
of a way at rest finds one. The sky doubled and told to no one brings the open room 0.15 of its step
in 16 frames. A change wakes at its own frame each way whose rays may cross one of its boxes,
wherever the rest of the store lies, so `traceSeenRays` and `traceSeedRays` take the frame's changes
as `keepSplitLight` does (`ISplitChanges`). The light it moved goes on past the box a bounce at a
time, and while any way holds the mark of it the rest of the store looks for it, each way in one
frame of `SplitLookFrames`, 4, and is let go where its ray meets it. So a small lamp that moves
keeps awake the part of the store its box and its light reach, and the light on the walls past the
box of one that goes off goes with it (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Small_Lamp_That_Goes_Off`). The passes that send the rays read the store's
light to tell a way at rest that lets none through, where a ray ends, and handed none they send
every ray at every frame. A hit of a seen point's ray asks for a seed as it is traced
(`splitHitLight`), lowering the ask its probe's slot of the table keeps to the hit of the least
mark, a mix of its place and normal, so the seed keeps that hit's place and normal whatever order
the threads reach the slot in, and counts the hits asking for it. `countSeedAsks` reads each slot's
ask, a thread a slot, leaves it to another where a seed asked for within a cell of it along each
axis comes before it, and counts the rest in `SplitStoreShape.SeedBins` bins, 256, by their level
and then by their order. A seed's level (`splitSeedLevel`) counts its hits by their doublings, 7 for
one and 0 for 128 or more, so the seeds most hits ask for go first and a pool that takes fewer seeds
than are asked for takes those that light the most hits, where an order by the cell alone would take
a seed one hit asks for as readily as one hundreds ask for. Its order is a mix of its cell about the
eye's (`splitSeedOrder`). `takeSeedAsks` takes an entry of the finest pool for each, a thread a
slot, where the asks counted in its bin and those before it are no more than the pool takes at the
frame, so a frame takes the same seeds in any order a device runs the threads in, and a scene seen
from the same place about the eye takes the same seeds wherever in the world it lies.
`traceSeedRays` sends each probe of the finest cascade that holds a seed `SplitSeedRays`, 32, rays a
frame while it stands, a thread a light of the finest pool (`SplitStoreShape.CascadeLights`), from
where a seen point's rays at the seed's place facing its normal would start, their ways stepping
along the sequence from an offset of the seed's order as a seen point's step from one of its index,
their parts added as a seen point's are. A seed is traced at every frame and not at those alone a
hit asks for it, since a seen point's rays meet its face in some frames alone. `keepSplitLight`
keeps each way's light from those sums, a thread a way, the mean of what it held over the rays it is
the mean of and of the frame's rays, the share that left the world kept beside it in the rays' half
of the sums, those counted up to `SplitKeptRays`, 256, past which each ray moves it by a 256th, so a
way settles as its rays come, and empties the sums, the count of rays its light is the mean of, in
eighths of a ray (`SplitRayParts`), kept above the frame's in the bits past `SplitCountBits`. Given
spreads, as an engine whose ways take many rays a frame passes `SplitAgreeSpread`, 5, a way whose
frames disagree with what it keeps lets its history go, so a lamp switched or the sun moved shows
within frames rather than over 256 rays. Each frame of a way of `SplitAgreeRays`, 16, rays or more
adds to a sum of its side, brighter or darker, the spreads it lies past the light kept, at most 2,
less a half, the spread read from the mean of the squares of its frames' light that the way keeps
beside its light and taken as at least a quarter of the greater light, and a way whose sum reaches
the spreads given starts again from the frame, its rays counted as at least `SplitAgainRays`, 8. One
frame cannot tell a lamp switched off from noise, since each dark frame of a way that saw the lamp
in part lies within the way's spread, where a sum over frames can. Given the boxes a change lights
(`ISplitChanges`), each way whose rays may cross one lets its history go, takes the light of each
frame from the change that brings rays alone, `SplitAloneFrames` of them at the least and more up to
`SplitLetGoFrames` while the frame before moved the light of its cascade's ways taking frames alone,
while `SplitAloneBit` marks it and the bits above `SplitCountBits` count the frames it has left to
take so, and weighs the frames from the last of them alike until it holds `SplitKeptRays` rays,
`SplitChangedBit` marking it from the change until then. The light a way's rays meet goes on moving
over the frames after a change, a bounce a frame as the probes its hits read take the change in
turn, so its first frames hold light the change has yet to reach. Weighed alike from the change they
hold the way back until its cap, where each frame taken alone holds the bounces the change has
reached by then at the grain of its own few rays, and the mean of the frames from the last of them
leaves the frames before it out. A room whose faces give back much of the light they meet takes more
bounces to settle than a fixed count of frames covers, so each way taking frames alone adds how far
its light moved over the frame to its cascade's sums of the frame, its moves up and down apart, its
light and the squares of its moves (`splitSettleAt`), each held in two uints that read it whole past
2^32 (`splitAddCarried`), and a way ends its frames taken alone at the frame whose frame before
moved the cascade's light by no more than the larger of `SplitSettleShare` of that light and
`SplitSettleSpreads` times the grain of its moves. A probe taken takes its ways' frames alone so
from its taking, from `SplitTakenLeast` of them up to `SplitTakenFrames` past those of a change, and
each of its ways weighs alike the rays of those frames that read still, whose frame before moved its
cascade's light within that bound, counting them up to 255 in the low 8 bits of its squares, which
in a way taking no frames alone hold the sum of the spreads its frames lie past its light. A frame
that reads moving gives the way its own light and counts none of its rays, so the mean starts again
at the frame after, leaving out the light from before the taking and keeping every ray a field
holding still brings. The sums add the moves up and down apart and read their difference, so a
change that lights one part of a cascade and darkens another reads as settled sooner than one that
moves its light all one way. A way whose rays no box crosses reads the change through the probes its
hits read, so the merge marks each way whose merged light holds the light of a way let go
(`SplitLetGoBit`, `splitMarkAt`), a mark that stands through a turn of `SplitLookFrames` frames for
the ways at rest to look at, and a way whose ray met a face lit through a finest way so marked is
let go at the frame after as a crossed way is, unless it holds the mark of a change, for
`SplitMarkFrames` frames after a change last let a way go by crossing it. The court's sun stepped an
hour from 14 to 13 and to 15, its store lit by itself, lies within a 20th of the light the store
settles to by its parts from the 2nd and the 5th frame, 0.015 and 0.025 at the 8th, at a grain about
each part of 0.055 and 0.055 there and 0.026 and 0.029 at the 16th, where weighing the frames alike
from the change it lies within a 20th from the 3rd and the 8th, 0.017 and 0.047 at the 8th, at a
grain of 0.067 and 0.087 there and 0.042 and 0.054 at the 16th (`RC_LADDER=.github/LADDER.md dotnet
test RadianceCascades.Tests --filter FullyQualifiedName~The_Courts_Sun_Stepped`). The lamp wall's
second lamp, its store lit by itself and at rest, lies 0.025 off at the 8th frame switched on and
0.042 switched off by the store's rule, within a 20th from the 7th frame both ways, and 0.097 and
0.133 given the box with its frames weighed alike, not within a 20th by the 48th. Given no box, a
store at rest keeps the old light by each way's history and by the spreads alike, and one that never
rests lies 0.410 and 0.374 off at the 8th frame switched on and 0.412 and 0.386 switched off.
Switched off and read against a store the lamp never lit, warmed as long, the store's rule leaves on
average 0.031, 0.027 and 0.024 a point over that store's light at the 8th, 16th and 30th frame (by
readings not committed). A room 8 wide and 8 high under the sky, open at its top for 64 frames and
lit by itself, then closed by its lid, keeps on its floor by the store's rule 0.023 of the light it
had open at the 8th frame after and 0.001 at the 48th, where keeping each way's history leaves 0.912
and 0.663, the spreads 0.911 and 0.618 and the lid's box with its frames weighed alike 0.215 and
0.150, all at the module's configuration, and by the store's rule 0.024 and 0.001 at an engine's (by
readings not committed). The build's run reads given the box alone over fewer frames, 16 before the
change and 40 after, against whose last 8 the lamp lies within 0.05 from the 1st frame switched on
and switched off and the strip's 90th part steps from 0.799 to 0.151 by the 16th (`dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~A_Lamp_Switched`). `keepSplitLight` with no
spreads keeps each way's history always, since a way of the corridor's walk below, whose probes take
4.1 to 4.5 rays a frame over their 32 ways, meets by chance a run of frames of one ray each past its
spread often enough to start again on noise. `mergeSplitCascade` merges each cascade's ways from the
coarsest down, a thread a way. A way merges at the frames that keep its own light anew and those at
which a way above that lends it light merged (`splitWayMerges`), a bit a way telling the cascade
below (`splitStirredAt`), and keeps its merged light at the others, so a store merges the ways with
news alone, awake or at rest. It merges its own light and, by the share it lets through, the mean of
the four ways above that its texel holds at the eight probes of the cascade above about it, along
each axis the one at half its cell rounded up, which its rays' next parts are added to, and the one
past the cell's other side, and the sky's above the coarsest, and the sky's along the way by the
share of its rays that left the world, which the sums keep beside its light, so the sky enters a
way's light where its rays left the world and nowhere else, by the light the sky sends at the frame,
and its w is the share of its rays that reach the sky past every cascade, the sky's share an engine
reads. A way with none merged above it takes none from above, so a room whose probes above hold no
ray along a way yet, as after a change lets their history go, takes no sky there. A way of the
finest keeps its merged light along each of the four ways of the second cascade within it apart
(`splitMergedWays`), each by the light lent along that way alone and by the mean over the four where
none lends along it, so the gather reads the finest at the second cascade's angular resolution. Each
is weighed by the trilinear weight of the probe's place among theirs, three quarters along each axis
for the one at half the cell and a quarter for the one past, since the one at half the cell holds
the rays of the probes at twice its cell and one less, and weights read from the cells alone would
lend each cascade the light from about half its own spacing toward minus x, y and z. Each but the
one at half the cell is weighed too by the share the probe's own rays let through along the way
toward it (`splitShareToward`) and by none where no ray of its reached that way, since a probe above
that stands behind the face of the points whose rays the probe holds stands where none of their rays
go. One in the same layer of cells as the probe stands along a way on the seam of the two halves of
its ways, which the half above holds and the points of a face facing down z send no ray into, so the
share there is the mean of the ways of the same texel in both halves that hold rays, and the probes
above beside a probe on a face lend to it whichever way the face faces. One in another layer of
cells along a way that holds no ray of the probe's own, where the probe's rays reach the way
straight along z away from that layer and none the way straight toward it, as the points of a face
facing along z send none into the half behind its plane, is read as one in the probe's own layer,
its share along the way level with the probe and its gap marched with no rise along z, so the probes
above beside a probe whose cell rounds up to a layer behind the face lend to it as well. Each of the
others lends each of the four ways only where the one at half the cell holds rays along it, by how
near the share its own rays let through along that way lies to that one's, since another holds the
rays of other points, which pass an edge where the probe's own points' rays meet it, as those of a
floor beneath a lintel pass under it where those of points higher up meet its face, and lends there
the light past the edge, which the probe's points do not see. Each of the others where it lends
light along each of the four ways is weighed too by how much of the gap the field's march passes
from where the probe's interval ends along that way to where that one's starts along it
(`splitGapSight`), each end at its probe's place, the middle of the finest cells whose rays its
chain holds, so the merge takes the hits the other passes take. The probe's way is wide, and where
its middle passes the top of a wall thinner than its spacing one of the four ways within it meets
the wall's back. A probe above whose place lies past a face from its cell, under a floor at the
floor's cells, holds the rays of points on the face, which start on its open side, so its gap ends
at its cell, the march from its cell to its place telling the two apart, since a gap ending under
the floor reads the floor in one of an engine's field's cascades otherwise than in the next, and the
probe above would go in and out of the merge as those cascades snap about the eye. One over a wall
thinner than its spacing holds the rays of the wall's top, which start past the wall and see what
the floor behind it does not, while its rays and the probe's both meet a surface within their
interval, so their shares agree. The one at half the cell holds the next parts of the probe's own
points' rays, which crossed the gap themselves, and is not marched. A gap within an eighth of the
spacing passes whole, and a surface the march meets within half of that of either end lets all of it
through, one met farther than an eighth from both lets none through and the share rises evenly
between, since a coarser cascade of the field meets a march within a tenth of its cell of a surface,
and a gap starting by the edge of a floor and a wall, met there and not in the finer cascade, would
take the probe above in and out of the merge as the field's cascades snap about the eye. Each of the
others that lends to a probe of the finest is weighed too by how much of the probe's own interval
along each of the four ways the march from the probe's place passes (`splitPlaceSight`), the place
the middle of the finest cells whose rays it holds, since a probe a step behind a wall thinner than
its spacing puts its interval's end inside the wall, where its gap toward one over the wall passes,
while the march over its own interval meets the wall. That march reads the face the place lies on as
no hit, as a seen point's rays do, since a probe of the finest stands on its points' floor. Each
sight is kept over the way's frames (`splitKeptSight`), the mean of its marches over the probe's 16
fresh frames and moving by a sixteenth a frame past them, since near a corner the march meets a
surface in one of an engine's field's cascades that the next passes, and the probe above would go in
and out of the merge as those cascades snap about the eye. The finest's ways alone keep them, four
uints a way, since the ways of the cascades above number about fifteen times the finest's. Each
probe above lending light along a way that merges at the frame to a probe asked for in the frame or
for the frame after is asked for the frame after (`splitAskRead`), so it stands while a point reads
through the probe below, where the ask `askCascadeProbes` carries up reaches the probe at half the
cell alone. Over a floor behind a thin wall beside a lamp, whose shadow takes of the lamp's light
only what the floor past it sends back, the split store lends the shadow's middle 0.021 of the
scene's lit light at the steady state and its edge 0.050 at the module's configuration and 0.009 and
0.029 at an engine's, against 0.005 and 0.004 traced, where the merge at the ray's end on the dense
grid lends 5.462 and 4.295 and 2.476 and 3.298 (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`). The one at half the cell alone
would give a probe the rays of a patch a cell past it along an axis, and the eight by their
trilinear weights alone would lend a way the light of points past a wall thinner than their spacing.
A way no ray reached merges to none and is left out of the ways below and of the gather, since
letting all its light through would let the sky into a closed room. `gatherSurface` over the store's
buffers gathers a point's light from the finest probes about it alone, each standing probe weighed
by its trilinear weight and by how much of it the point sees, the march toward it from where the
point's rays start as `splitSeenCell` reads it, over those standing that keep light facing the
point, and by the trilinear weights alone where it sees none, so a binding passes it the hits its
other passes take. Each finest probe keeps its merged light along the second cascade's 64 ways a
half, the four within each of its own 16 each taking its own light and the light merged above along
that way (`splitMergedWays`), and its light facing each of 130 gather normals weighs each of those
by the cosine at its middle (`keepSplitFacings`), since through the finest's own ways the gather
reads a point by a lamp's edge under its trace past the bound of the lamp's edge test even where
each way holds its exact mean. The gather reads each probe at the four gather normals about the
point's own by their bilinear weights (`splitGatherFacingSum`), four reads a probe where
`splitProbeLight` reads about 64 ways facing the point. The share a probe's own rays let through
along the way toward the point refuses the probes before the face whose rays along that way meet the
face within their interval, which see the point, and lets all through along a way no ray reached, as
none reaches a probe behind the face toward it, so a point weighed by that share takes its light
from past its face. A ray's hit (`splitHitLight`) takes the probes by that share, since a march
within a hit's own march does not recur. The cascades above feed the merge and are never gathered
from, so a fixed point's light is read from the same probes and the same chain above them wherever
the eye stands. The gather asks for each probe it reads with any weight for the frame after
(`splitAskRead`), so that probe and the probes above lending it their light stand while a point
reads them. No seen point asks for a probe beside the one it adds its rays to, and a pool that
presses would let that probe or a probe above lending it light go and take it again, the point
reading dark in the frames between. A point that sees none of the finest probes about it takes them
by their trilinear weights alone, which stand since it asks for one of them and hold its own rays. A
point whose probes about it all stand past a surface from its rays' start, as in a corner whose
probes lie within the walls about it, sees none of them, and such a point would otherwise be dark. A
probe's ways are the middles of the texels of a square of 4 a side for each half of the sphere at
the finest cascade, twice as many a side for each cascade above, laid on the half so each stands for
an equal share of the sphere. `splitHitLight` gives the light a ray's hit takes of the store, what a
point half a finest spacing off the hit's face along its normal (`SplitHitLift`) gathers of the
probes about it, each at its light facing the hit's normal, since the light a hit takes is the light
its face reflects, by the share each lets through toward it and where none lets any through by their
trilinear weights alone, since by a room's edge the rays of every probe about the place meet the
next face within their interval, past the place. After the merge into the finest each frame, and
before the gather, `keepSplitFacings` keeps, for each standing probe of the finest with a way merged
at the frame, its light facing each of 72 normals, laid out as its ways are at 6 a side for each
half of the sphere (`SplitFacingSide`), past the means of the four merged ways within each of its
own ways that the merge keeps (`splitMergedSlots`), each the mean of those means weighed by the
cosine at the way's middle, and past those its light facing each of the 130 gather normals, the
corners of the texels of a square of 8 a side for each half of the sphere laid out as its ways are
(`SplitGatherSide`), each the mean of its merged ways weighed by the cosine at the way's middle, a
thread for each two normals of each block of 16 entries of the finest pool
(`SplitStoreShape.FacingThreads`), each way's cosines taken once for the block's probes
(`SplitFacingProbes`). A hit reads each probe at the four normals about its own by their bilinear
weights (`splitProbeFacingLight`), four reads where the means would take one for each of the 16 of a
probe's 32 ways its face sees at the mean. Four normals' cosines blended by those weights make a
lobe wider than the face's own cosine, which takes light from ways behind the face, so the gather
normals stand at the texels' corners, where the six axes lie, and a face along an axis reads its own
cosine as the loop over the merged ways gives it. On the CPU the facing pass costs more than the
gather saves. Over the frames of the test of a store handed against its origin (`Origins`) the
gather takes 9.34 billion instructions and the facing pass 32.57, 41.92 in sum, where the gather
reading the merged ways took 29.45 and the facing pass keeping the 72 normals alone 4.71, 34.16 in
sum (by readings not committed). A host gathers far more points against as many probes, and at 1920
by 1080 points over the default slots' 16,384 probes of the finest those counts give a cut in sum
until the finest stands 32 times that pool, an estimate an engine's binding will time. A binding's
`hitLight` adds the face's albedo over pi times it to the face's own light, so the store's probes
carry the light's bounces from frame to frame with no grid of probes beside them. The probes a
face's points ask for stand about those points on the side the face faces (`splitSeenCell`), so the
eight about a place half a spacing off the face hold them wherever the face lies against the store's
grid, where those about a place a whole spacing off hold none of a face on one of the grid's planes.
A binding's `hitLight` calls `splitHitLight` with `asks` true for the hits of the seen points' rays,
which asks for the frame after the probe the hit reads its light from where none of the eight about
its place stands, the nearest of them on the side the face faces, as a seed, which keeps the place
and normal of the hit of the least mark among those asking for it once the finest pool takes it
(`takeSeedAsks`). A face out of the eye's view so holds probes for the hits that read it, traced
from their seeds (`traceSeedRays`). The hits of a seeded probe's own rays ask for none, so the seeds
stand one step off the seen faces, where seeds asked for by their own rays' hits would keep one
another standing with no seen face near and spread a face further each frame until they filled the
finest pool. A seeded probe stands while the seen points' hits ask for it and goes before the seen
points' probes where the pool presses, and as any probe does once none ask. `SplitStoreShape` gives
the store's shape at its defaults and the uints, the sums and the float4 of light an engine's
buffers hold, and `ProbeLayout` picks between the dense levels, its default, and the split cascades.
A point farther along an axis from the eye than 254 of the finest spacings, 63.5 at the default
spacing of 0.25, is not held by the store (`splitHolds`), since a probe's key holds nine bits of its
cell along each axis, and asks for no probe, sends no ray and gathers no light, so an engine gives
its pixel the far light it gives the sky, or raises the store's spacing until it holds its scene. A
cascade's pool above the finest holds a share of the square of its spacing's probes across the
square of the finest's probes the slots cover with six rows more along each edge, 2.51, 3.43, 3.70,
2.25 and 1.25 of it from the second cascade to the sixth, and the seventh and eighth twice the
square with a row more along each edge (`splitPoolProbes`), since the probes a surface's points ask
for of a cascade above run past its edges and across its thickness, and probes of the finest
standing apart, as a room's points seen sparsely and the seeds a ray's hits ask for are, each ask
for a probe of the cascade above of their own rather than one for four, so a small store asks more
of its coarse pools against the square than a large one. Each share holds the most probes its
cascade keeps against the square at any frame of any reading, those asked for and those that stand
above a standing seed, read with pools that refused none, at the ladder's scenes and the corridor's
walk at both configurations, the lamp box held still at 1,024 and 2,048 slots, and an engine's three
views, its eye moved across its world and a floor 420 units long with a wall along it at 16,384
slots. That floor keeps the most of each cascade above the finest, 11,996, 4,858, 1,431, 367 and
104, by readings not committed, and the fourth cascade's share stands a quarter past it, the fifth's
and the sixth's a fifth, and the second's and the third's 6 hundredths. At the default 16,384 slots
the pools hold 16,384, 12,299, 4,953, 1,791, 441 and 125 probes, and at the 8,192 of the walk's and
the ladder's store 8,192, 6,788, 2,885, 1,199, 324 and 102
(`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~SplitStoreTests`). The room under
the lintel, seen at 4,532 probes of the finest in a store of 8,192 slots, asks for 4,516 of the
second cascade, 1,176 of the third and 272 of the fourth (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder`). A pool too small for the probes
asked of it in a frame leaves some probes of the cascade below without the probe above, which then
take no light from past their own interval. A probe asked for in the frame or for the frame after
keeps its entry, except that one no seen point leads to gives it to a refused one that a seen point
does, so such a pool refuses the takes past the entries it frees and the asks it finds no other
entry for wait for the frames after. `SplitStoreShape.Refused` counts a cascade's refusals from the
store's uints. The ladder's scenes, the still lamp box and the walk each hold that no pool above the
finest refuses a take past a store's first 8 frames, and the walk and the still box that the finest
does not either, while the finest pool holds the slots an engine sets and the court lit in a strip
asks for more probes of the finest than 8,192 slots hold. The lamp box held still in a store of
2,048 slots and gathered at every frame leaves no corner of its lit points standing unasked for the
frame after, nor a probe above at half their cell, lets go no probe asked for and steps a point's
light between frames by 1.04 and 1.28 levels of a dark 8-bit pixel at the 99th part at an engine's
configuration and the module's (`taskset -c 0,2,4,6 dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Still_Lamp_Box`). No pool presses there, so without the gather's asks its light
reads the same while up to 246 and 238 of the corners its points read and 209 and 210 of the probes
above stand unasked at a frame, by readings not committed. The store's uints end in 192
(`SplitSettleUints`) past the marks of a change, the sums, for each of the last three frames and
each of at most eight cascades, of how far the light of the ways taking frames alone moved, each in
two uints, which `SplitStoreShape.Uints` counts, so an engine that sizes its buffer of uints by it
holds them. `SplitStoreShape.Bytes` gives the store's memory, 4 bytes a uint and 16 a float4 of
light, 1,131.2 MB at the default shape of 16,384 slots to the finest pool and 6 cascades, the coarse
pools taking most of it since a probe of the sixth cascade holds 32,768 ways. An engine binds the
uints and the finest's merged light (`SplitStoreShape.FinestMergedLights`) whole and cuts the
probes' own light (`SplitStoreShape.OwnLights`), each half of the sums and the coarse cascades'
merged light (`SplitStoreShape.CoarseMergedLights`) into two bindings each at the cascade
`SplitStoreShape.LightCut` gives, as `splitLightCut` does on the GPU, ten bindings in all, the own
light and each half of the sums below `SplitStoreShape.LightFirst` at the cut and from there, and
the coarse merged light below `SplitStoreShape.MergedFirst` at the cut past the own light and from
there. At the default shape the cut falls at the fifth cascade and each part holds within the 2^27
bytes a storage binding holds on the least device, the own light taking 132,839,424 of them below
the cut and 123,338,752 from it, a half of the sums as much, the coarse merged light 124,450,816 and
123,338,752, the finest's merged light 94,896,128 and the uints 19,939,204. The store's test holds
each part within the bound at 1,024, 2,048, 8,192 and 16,384 slots, the counts an engine ships, and
names the part and the count that passes it (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~SplitStoreTests`).

A binding that finds points reading dark against its own reference reads each with
`splitGatherCause` on its frames and its hits, a thread a point, which gives the sums of the weights
`gatherSurface` takes by how much of each probe the point sees and by the trilinear weights alone,
the share of the first lent by probes behind the point's plane, and the frames since the youngest of
the probes about it was taken. A dark point whose sums are both 0 gathers nothing, none of the
probes standing about it keeping light facing it from a way its rays reached, one whose first sum
alone is 0 takes the trilinear weights, one whose youngest probe is a few frames old takes the
light of probes that hold few rays, and one whose share from behind its plane is half or more takes
most of its light from probes on the face it lies on or past it (`dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~A_Split_Gathers_Cause`).

A binding's pass that reads the eight finest probes about a point more than once, as one that
gathers the point and reads the same probes' share of the sky along the mirror of the way toward the
eye, takes their entries and how much of each the point sees once with `splitCornerSights` and hands
them to `gatherSurface` and to its own read, which takes each corner's entry and sight with
`entryAt` and `sightAt`, where each read would find every probe in the table and march toward it
again. The gather handed them keeps the same light and asks for the same probes to the bit, at
points before a face and behind it (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~CornerSights`). `splitCornerSights` marches toward every standing probe the point
gives a trilinear weight, where the gather alone marches toward those keeping light facing the
point, so a pass that reads the probes once calls `gatherSurface` alone. Over 8,432 points of a wall
under a lamp, a pass that gathers each and reads its share of the sky took 2.92 billion instructions
on the CPU over 8 frames handed the sights, where it took 5.40 with each read marching for itself
and the gather alone took 2.74 (by readings not committed).

On the CPU over the inside faces of a corridor from an eye in it, a store of 4 cascades from a
spacing of 0.5 holds 1,164, 348, 78 and 28 probes by cascade where a dense grid of the finest over
the faces' bounds stands 3,150, each within 0.707 of its spacing of what asked for it, and over 16
quarter steps of the eye 25,888 probes kept their entries and none were taken or moved. A pool of
1,024 probes holds a group of 200 points' probes through 200 frames no point asks for them, and as
eleven groups more ask in turn it sheds the groups asked for longest ago first, each whole. Over a
line of points out to 16 from the eye, the finest probes each holding a light that rises with its
place, eyes at its start, its middle and past its end read each point's gathered light the same
within a millionth, and the light steps at most 0.0025 of itself between points a hundredth of a
unit apart. In the corridor lit as the merge's tests light it, 18,985 rays of as many seen points
add 38,102 parts to the probes, 15,073 reaching the second cascade and 349 the coarsest, of those
above the finest 7,612 starting toward their probe's place, 1,090 held at the point's start by a
face on the way there or on to their interval, 9,424 of the second cascade's kept there where their
start would lie nearer the point's surface and 991 lying within a quarter spacing of the place, and
47 passing where the point's own march met a face and taking that march, each sum the same as the
same parts marched apart give, and over 4,096 frames a point's rays take the share of each eighth of
their half's height within 0.004 of it. Each of the lit corridor's 18,985 seen points adds 4 rays a
frame to the finest cascade at its probe's first frame and its 16th, and one at its 17th.
Under a sky of 1 with nothing to meet the corridor's points gather pi, its irradiance, as the dense
passes' gather keeps a surface's light, and in a closed room whose walls all send 0.3 its 3,328
points gather pi times that light, each within a millionth, where letting the ways no ray reached
through would put 83,743 of the finest cascade's 106,752 merged ways a hundredth off it, the
brightest at the sky's 1 (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~SplitStoreTests`).

Walked along the corridor as the dense levels are, 4 frames at each quarter step after 256 at the
first eye, in a store of 8,192 slots to the finest pool and 6 cascades, 554.0 MB, a fixed point's
light on the split probes steps 0.011 of its mean at worst and 0.005 at the 99th part at an engine's
configuration, against the dense levels' 3.558 and 1.299, and 0.006 and 0.001 at the module's, the
rays' noise alone moving it between readings with the eye still 0.003 and 0.002 at both. A point
reads the same probes and the same chain above them from every eye, and their sight of it is read
from the rays they hold rather than marched through the field, so at the module's configuration it
steps by little past the rays' noise. At an engine's, whose field snaps about the eye, the wall's
point 1.5 high and half a unit past the gap in the roof steps the most, as the eye comes to 8.5 from
it along the corridor, within the 0.012 the whole walk's test holds there. At the last eye the store
stands 7,665, 2,316, 684, 150, 52 and 28 probes by cascade at an engine's configuration, 6,129 of
the finest asked for at its last frame and the others kept from the eyes before, each of those asked
for taking 4.5 rays a frame at the mean, those taken within its last 16 frames four for each of
their points, and 3,009, 756, 222, 48, 16 and 8 at the module's, no probe asked for at either left
without an entry in its pool (`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~On_The_Split_Probes`, the whole walk running where `RC_LADDER` is set
and the build's run walking its first 2 units at an engine's configuration from 32 warm frames). At
the wall's point at the lamp's edge, 2.5 high, with the eye 7.5 from it along the corridor, the
point traced takes 0.5006 at an engine's configuration and 0.5467 at the module's. Fed by every face
the eye sees its probes read 0.901 and 0.960 of that, holding beside its rays those of the faces
about it within a spacing, and the finest's merged light at the second cascade's ways giving the
gather the angular resolution the edge asks (`RC_LADDER=.github/LADDER.md dotnet test
RadianceCascades.Tests --filter FullyQualifiedName~The_Corridors_Wall_Point`). The build's run feeds
the store the faces within 4 units of the point alone and warms it 64 frames, after which they read
0.923 and 0.948 (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Corridors_Wall_Point`). Fed by its own rays alone they read 1.192 and 1.182
(`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~The_Corridors_Wall_Point`, the hold
lifted), past the twentieth of its trace that test bounds, the over lying in the light the point's
rays leave in the store, and that test is held until it reads within it.

Turned at the corridor's middle from the faces toward -x, seen for 32 frames, to those toward +x,
the 6,016 points newly seen come within a tenth of the light they read 160 frames on at the 95th
part by the 9th frame at the module's configuration and the 12th at an engine's, and 7 and 11 of
them read under a fifth of it at the first frame, where at one ray a point from the turn on they are
still past a tenth 24 frames on at either configuration, and 460 and 554 read under a fifth at the
first. The 6,332 points then seen send 25,091 rays at the first frame and 6,332 at the 24th
(`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~A_Surface_Turned_Into_View`, the build's run seeing the faces toward -x for 16
frames and reading the light 24 frames on, against which the points come within a tenth by the 9th
and the 15th frame and 2 and 14 read under a fifth at the first).

Over the ladder's eleven scenes, each round of the bounce run by a store anew that sees the scene's
points and the places of its bounce's cells for 64 frames, in the walk's store of 8,192 slots and 6
cascades, the split store reads a part 0.057 from its trace on the mean and 0.310 at worst at the
module's configuration and 0.069 and 0.441 at an engine's, against 0.110 and 0.440 and 0.125 and
0.719 by the merge at the ray's end on the dense grid, and the dark room beside the lit one takes
0.00001 of the lit room's light through their wall of one cell at either configuration, where the
dense grid takes none. A scene's points stand about one to a probe of the finest cascade, each such
probe taking 1.0 to 1.1 rays a frame, so they ask for nearly as many probes of the second cascade as
of the finest, and the finest pool fills in the court lit in a strip, holding 8,137 at the module's
configuration and 7,871 at an engine's at the last frame and refusing at most 236 and 564 at a
frame, while under the lintel the second and third pools hold the 4,516 and 1,176 asked for. It
reads nearer than the dense grid at the module's configuration in the room with a door, 0.006 from
its trace on the mean against 0.030, under the lintel, 0.016 against 0.299, in the open box under a
sky, 0.006 against 0.175, in the long hall, 0.030 against 0.063, each of whose parts reads above its
trace, and in the vestibule off the sunlit court, 0.038 against 0.088, and farther in the court,
whose high wall takes 0.966 of its trace, 0.022 against 0.014, in the closed box with one lamp,
whose floor and walls take 0.802 and 0.733 of their trace, 0.265 against 0.249, and behind the thin
wall, whose floor past it takes 0.812 of its trace, 0.209 against 0.129
(`RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~The_Ladder`).

`stampCell` takes the cascade's cell width, and stamps a box thinner than a cell along an axis of
its own a cell across there. A march meets a surface within a tenth of a cell of it (`MarchHit`), so
a moving wall a tenth of a unit thick, stamped at its own thickness, holds a ray only where a cell's
middle lies in it or within that tenth. Across eight places in a cell, a march passes it at none at
a cell of 0.125, 3 at 0.25, 5 at 0.5 and at 1, and 7 at 2. Stamped a cell across, it holds at every
place, and a thin moving mesh reads a cell thick. Its faces stand out from its own by half a cell
less half its thickness, 0.0125 of a unit at the cell of 0.125 an engine's finest cascade takes
about the eye, 0.075 at 0.25, 0.2 at 0.5, 0.45 at 1 and 0.95 at 2. So near a thin moving mesh, a ray
along that axis from a surface beside it meets it up to that much early, a probe within that much of
its face stands inside it, and a point on its face lies that far inside the field's wall. A box a
cell thick or more along each axis is stamped as before. `dotnet test RadianceCascades.Tests
--filter FullyQualifiedName~StampTests` reads it.

The engine's struct is handed to the library's functions by value, so an array it holds is copied
into each thread's own memory where it is read, which one macOS device reads wrong where every other
reads right. `IFieldVolume` asks for a cascade's corner and cell by its index and for the cells
along a side, never for a table of cascades, and the engine's struct reads them by index from a
buffer of its own or holds the one cascade it reads, never a table by value. An interface names a
struct's functions and never its fields, so no shape of it keeps an array out, and the tests hold
the module's own kernels to it instead: each is compiled to SPIR-V and none keeps an array in a
thread's own memory, a check an engine may run on its own kernels by the same reading.

The conventions the module stands on:

- Places, cells and reaches are in the engine's world unit, which the module's defaults and
  numbers take as meters, a first cell of 0.25 a quarter meter.
- A `Matrix4x4` of System.Numerics takes a point from a mesh's own space to the world as
  `Vector3.Transform` does, a row vector times the matrix, with the translation in `M41` to `M43`.
- The plan reads no up axis and no handedness, and the octahedron of a probe's directions folds
  along z as a mapping alone.
- `Color` and `Emission` are linear, and a corner's color is three sRGB bytes, red lowest.
- Emission is in the engine's own unit of light, which the plan carries and neither scales nor
  reads.
- A cell of an engine's field carries its nearest surface's share of light through, the share
  that passes a unit of its depth, as a value of its own, which `IProbeField.throughAt` reads, and
  not in the paint's alpha, which `lightThroughPaint` makes of it for the blend of colors alone.
- A ray that crosses a surface letting light through takes the surface's own light
  (`IProbeField.hitLight`) where the crossing has stopped half the light carried into it, or at its
  last point within where it passes more, since the light of the place a crown is met at, taken for
  all the crossing stops, reads its sunlit front for the shaded inside behind it: a crown lit from
  before it reads a probe there 0.96 of its trace, where taken where the ray met it read 1.58 times
  it, in the same steps. The light is weighed by what the surface keeps, one less what it passes,
  and by the share of light carried to it, and the ray carries on what the surface passes. A closed
  surface passes over the depth crossed, from where the march meets it to where it comes out, the
  share of the cell each step within began in to the power of that step's depth, so a crown whose
  leaves pass more at its edge than at its core dims what lies past it as its depth does: one 6
  units deep passing 0.9 a unit within a unit of its faces and 0.3 within, held as one region half a
  cell inside throughout, reads the sky a probe 2 units before it takes through it 0.99 of its
  trace, where with the share it was met at taken for its whole depth it read 1.23 times it, and a
  double- sided sheet thinner than a cell, which has no depth to cross, passes its share once, as a
  unit of depth would.
- A cascade's `stepCap` in its `ProbeCascade` is the most steps a march of its rays takes, 0 for no
  count. A ray that stops at it ends as `RayCapped` and is handed to the cascade above from where it
  stopped, as from its end, and at the coarsest cascade it takes no light past its stop. The
  marches past a ray's end, to open space and on itself, take the cascade above's cap.
- A cascade above keeps as many texels along each side of a probe's octahedron as the cascade below
  or a whole multiple of them, and each texel below takes the texels above that its solid angle
  covers, each weighed by its own (`farTexelsLight`). At any other count a texel below takes the
  one texel above its middle way falls in.
- A cascade's end, set in its `ProbeCascade`, lies no farther than twice its own spacing and past
  its spacing times the root of three, the coarsest's alone past the field's edge. A finer cascade's
  end is where its rays are handed to the cascade above, whose probes about that point stand up to a
  spacing of theirs off the ray and meet an edge where their own rays do, so a hand-off near an edge
  smears the edge over the ways about it. A ray that reaches its end where the field reads a surface
  nearer than a far spacing, or than the field's band where that is less, marches on itself to open
  space and is handed on there (`marchToOpenSpace`), which holds a sunlit wall 0.4 units past a
  probe's reach at its share of the light, where handed on at its end it read 37 percent under. The
  band is 4 cells, a unit at a first cell of a quarter, so an edge farther than that past a hand-off
  is still smeared. The lower bound keeps a cascade's reach map covering the cell about any point
  handed to it. Every cascade's rays begin at its probe. A binding may begin the rays of each
  cascade above the finest at the finer one's end, which took one engine's trace from 4.02 to 3.27
  ms and from 5.50 to 5.14 in two scenes, and leaves the near ray's next interval past its end
  untraced by the far probes about it, so that a floor in a box open to the sky took the sky's light
  along every way whose ray meets a wall there, 3.6 times what it should.
- Where the far probes about a hand-off that count disagree on where a surface lies along the ray,
  some meeting one within their reach and some none, or all meeting one at points of the ray
  farther apart than a quarter of the farther (`HitSpread`) and two cells, the ray takes none of
  them and marches on itself across the far interval, to the far cascade's own end past the
  hand-off, and is handed on where that march ends, or takes the surface it meets or the sky where
  it leaves (`mergedLight`). Far probes standing a spacing off a ray that ends short of an
  opening's edge see past the edge where the ray meets it, and the march meets the edge where they
  would smear it. In a room open to the sky under a lintel, at 8, 8, 16 and 16 texels a side, the
  probes 6.5 and 7.5 units in from the opening read their faces toward it 0.99 and 0.96 times the
  light traced finely against its surfaces on the mean, and 62 of the finest cascade's 64 probes
  read within a quarter of it, where with the far probes taken as they stand they read 1.47 and
  1.41 and 38 of 64. In a box open to the sky, four cascades 1, 2, 4 and 8 apart at the ends rule
  read the floor's middle by `gatherAt` 8 percent under its share of the sky, where with the far
  probes taken it read 4 percent over, and a middle cascade a unit apart reads the floor 0.3
  percent under reaching 2 and 4 alike, where it read 1.5 percent over and 12.4 percent under. A
  box open to the sky with a floor of albedo 1 under probes 2, 4, 8 and 16 apart, as an engine's
  binding lays them, reads the same with the rule and without it, within 0.0002. The merge takes
  about 1.15 times the steps under the lintel and in the four cascades' box. The rules lessen the
  smear and do not end it, in any chain, and the tests hold the boxes, the lids, the wall and the
  room under the lintel alone.
- A cascade is traced at `TracedMeans.perRead` texels along a side of each texel the cascade below
  and the gather read it at, 1 or 2 as a binding chooses for each cascade, and each texel they read
  is the mean of the traced texels it holds weighed by their solid angle, so at 2 its light is that
  of four ways spread over its solid angle. A binding wraps its own reads of the traced texels in
  `TracedMeans` and passes `readCascade`'s cascade beside it to `mergeTexel` and `gatherAt`. A
  texel's middle way alone reads a thin strip of sky the texel holds part of as all of it or none,
  and the merge's march past a ray's end runs along it too. In the room under the lintel lit by the
  sky alone, each cascade read at 16 texels a side and the finest gathered at 8, the face toward the
  opening of the probe 6.5 units in reads the light traced there as the table under this list gives,
  the stated limit of one ray a texel: the march past a finer cascade's ray's end meets the ground
  outside along the texel's middle way short of the ground's end, where a third of its solid angle
  sees the sky past it. A texel whose ray ends unlike a neighbor's, traced from its quarters, reads
  0.69 at 1.8 times the steps, since the finer cascades' rays end in open space and agree with their
  neighbors, and its quarters handed on with no march read 1.07 and lose what the march mends, the
  four cascades' open box reading up to 1.25 times its share. Each traced texel weighs by its solid
  angle, as `farTexelsLight` weighs the far texels a near texel covers: an even mean read the face
  0.94 with every cascade traced at 2, counting the texels by the octahedron's corner toward the
  opening, which see the sky and span the least solid angle, as whole ones.
- A probe whose place lies inside a mesh keeps `ReachInside` along every way of its reach map, which
  `reachTexel` writes, and the merge and the gather pass a far probe over by its reach alone
  (`farProbeSees`), reading the field at no far probe's place. A binding that writes its own reach
  maps keeps it the same way. The merge tests the far probes about a hand-off once, for the split
  and the light alike. Read for every ray at each of the eight far probes' places, twice where the
  split was tested, the field's distance came to two in three of the merge's reads of the field, and
  the reach toward the hand-off a third of its reads of the reach maps; with neither, every reading
  of the tests stands as it was.
- `mergedLight` takes the far cascade as it stands, its own end the one its probes' rays and reach
  maps run to, and after it `marchEnd`, the coarsest cascade's end, to which a march past every far
  interval runs. A binding that calls it itself, and not through `mergeTexel`, which takes both,
  passes the two apart, since a far cascade whose end is set to the coarsest's marches across to
  the coarsest's end wherever its probes disagree. `reachAlong` gives `ReachOpen`, 1e30, where its
  ray meets no surface before its end or leaves the field, and the merge reads a reach at or past
  it as no surface met. An engine's reach image keeps it so it reads back at or past `ReachOpen`. A
  32-bit float keeps it and a 16-bit float holds it as infinity, which reads past it, and an image
  that scales reaches into a fixed range reads its top back as `ReachOpen`, since a reach clamped
  short of it reads as a surface met where none is.
- The march calls `IProbeField.hitLight` at one place, and `mergedLight` marches at one place for
  every leg past a ray's end, so a trace kernel holds a binding's shading once where it held three
  copies and a merge kernel once where it held nine. A driver inlines the shading at every call, and
  one engine's, which shades with its sun's and lamps' shadows, took 46 s to compile in a trace and
  2.6 minutes and 3.75 GB in a merge. A binding shades a surface in hitLight itself, with nothing to
  gather after the march. The one call lies outside the loop the march's steps take, in a loop about
  it that shades once and goes on, since a shading inlined in the steps' loop is paid for at every
  step: one engine's trace took 4.02 and 5.50 ms in two scenes so, and 1.75 and 2.02 with its
  shading after the steps' loop.
- The engine's shading at the surfaces a merge's marches meet is most of what the merge costs: of a
  merge of three cascades that took 4.9 ms on Sponza and 9.2 on the Bistro on one engine, its
  marches and reads took 0.54 and 0.57. A merge that takes nothing at a hit reads the room's deep
  end under the lintel 0.51 of the light traced there against 0.82, 4 of its 64 probes within a
  quarter against 62, and a sunlit wall a little past the near rays' reach 44 percent under, and one
  that takes in its place the far probes' light about the hit reads an open box's floor 1.49 times
  its share, so the merge shades its hits. `mergeTexel` takes a field of its own, and a binding
  passes it a cheaper hit than its trace's, which keeps two things. It reads the sun's reach at the
  surface itself, its sun map at the hit or a march toward the sun where the map does not reach,
  since a sun's reach read at the probes about the hit read a sunlit passage 0.37 of its light and a
  shaded floor beside a sun patch 2.49 times its trace. And it reads the probes' light half a
  spacing off the surface toward the ray, so that a probe behind the surface counts for nothing. One
  engine's cheap hit, its probes' kept light in one filtered read and its sun map at the hit with no
  lamps, took the whole merge of five cascades 1.03 ms on Sponza and 1.07 on the Bistro. Beside it
  the module offers a held light, which a binding takes where its lamps fail under the cheap hit: an
  engine that holds the light of the field's cells (`IHeldLight`) passes the merge `HeldHitLight`,
  which reads at a hit the light held for the cell it lies in, and dispatches `holdCellLight` over
  every cell each frame, each within a cell and a tenth of a surface shaded once where a march
  toward it along its normal stops. Or it lists the cells to hold first (`listHeldCell`, into an
  `IHeldList` of its own) and dispatches `holdListedCell`, a thread a listed cell, since a thread a
  cell over the whole field leaves most threads with no cell to shade and a workgroup whose one
  thread shades takes as long as one whose every thread does: one engine's hold took 2.72 ms on
  Sponza and 2.95 on the Bistro over every cell and 1.60 and 1.71 listed first, the listing 0.048
  and 0.064 more, and on the CPU the listed cells hold the same light, the same 50,177 cells of
  524,288. The merge so took 0.55 and 0.56 ms, and shading every cell within a cell of a surface
  once 1.91 and 3.07 more, 170,000 and 125,000 cells of 1.3 million, and the sunlit wall reads 0.6
  percent under the light it takes shading its hits and the sunlit sheets 0.04 percent over. A share
  of the cells a frame, `share` above 1, lags a change in the scene by as many frames, so a binding
  whose lighting is to show a change in the next frame holds the cells whole. A cell holds a light a
  side and the read takes the side the ray meets, by the cell's normal, a kept sheet's plane's or
  the field's at its middle, the far side a sheet's or the far face of a solid thinner than a cell
  found within 1.2 cells of the middle, and side 0's light again where none lies there, since one
  light a cell read a sheet lit on one side by its lit side from the other, the foot of a thin
  room's wall lit by a lamp outside 2.11 times its light on one engine, and on the CPU a probe under
  a sheet lit from above alone 0.27710 where it takes nothing, and one before a solid wall 0.1 thick
  lit from beyond it 0.27366; the holding pass shades twice a sheet's cells, 6,272 of a lone sheet's
  9,860 held cells and 2,144 of a box's 27,856 under a sheet for a lid, and the cells about a thin
  solid, 2,944 about that wall, and reads the field up to 8 times more for each other held cell. A
  cell holds its own light apart from the light of the engine's probes it reflects (`IHeldShading`),
  and the read weighs the probes' light by the share the engine's own hit gives it
  (`IHeldLight.probeShare`), since a held light taking it whole kept a panel's light that went out
  at 5.67 times its light two frames on where the engine's gather lets it go within two, and on the
  CPU read a sunlit wall whose hits take a quarter of their probes' light 29 percent over and with
  the share 0.6 percent under. A held light gives up the gloss toward the eye a hit's own shading
  weighs.
- A field's resolve reads a cell's sheet plane from its code and the way the paint kept of the sheet
  whose code it is (`sheetOf(code, way)`), each cell's way `EmptySheetWay` before the paint, 4 bytes
  a cell beside its code and the code of the face behind it while the field builds, the field's
  images keeping the plane in the three channels they keep it in. Each cell keeps the plane through
  its own middle, and the eight bits of way a code keeps, read at their square's middle, lean a
  level sheet's plane 3.8 degrees, so a level sheet's cells kept planes 0.035 of a cell off it at
  their corners and a tilted one's 0.025, where along the kept way they lie 0.00066 and 0.00089 off,
  within the 1024ths the code keeps the offset in (`dotnet test RadianceCascades.Tests --filter
  FullyQualifiedName~FieldCodeTests`, the eight bits' figures by a reading not committed). A ray
  leaving a sheet's face read those planes' steps as a second face, and ended on its own face along
  9 to 11 of 288 ways at three places along it and along none on the kept way (by readings not
  committed).
- A field's build runs `seamSheet` over its resolved cells, as it runs the pinch, and keeps the
  plane it gives in the cell, whose distance stays its own. A sheet thinner than a cell resting on a
  solid's top passes over the cells in front of the solid's face, which keep the solid's code, and
  without the plane a neighboring cell lends them a march slips between their middles past the
  sheet: a lid laid on a box's walls let 0.81 percent of an open box's light through in three
  cascades and 0.70 in two, and none with it.
- The merge keeps beside each texel's light the share of the sky in it, what the light would be
  under a sky of 1 along every way with every surface unlit, so a binding that weighs a
  reflection of its sky by the share merges once where a second merge of every texel under that
  sky gave it. A ray that takes the sky brings the share it carries there
  (`lastCascadeSkyShare`), and at a hand-off the far probes' shares (`IFarSkyProbes`) weighed as
  their light is, times the share carried. Each pass and `mergedLight` has a form over
  `IFarSkyProbes` and `IMergedSkyLight` or `ISurfaceSkyPoints` that keeps the share, and its form
  over `IFarProbes` reads the probes through `NoSkyShares`, whose shares are none, so the march
  holds a binding's shading once in either. A ray that leaves the field takes the share the sky
  lends along its way (`ISkyShare.shareAlong`), so a binding that lends a cascade no sky, as one
  does before its field holds every mesh in reach, gives its share 0 there beside its light, and
  the share form of each pass takes an `ISkyShare`. Its form over `ISky` lends the sky whole
  through `WholeShare`.
- A surface point takes from `gatherAt` the light the finest cascade's probes about it bring at
  their own places, weighed as the merge weighs the probes about a ray's end, and nothing corrects
  it for a probe that stands off the surface. A probe a spacing above a floor sees what that height
  sees, more of the sky in a box open above it than the floor sees. A surface that wants its own
  light takes it from `gatherTraced`, which sends a ray from the point along each way of the
  cascade's octahedron that faces its normal, a cell off the surface, and hands each on through the
  merge it takes (`IMerge`, `MergeAtRayEnd` where it takes none) to the cascade's probes as a ray of
  a cascade finer than it that ended where it began, so it marches to open space and meets what lies
  between the surface and the probes. In a box open to the sky whose floor's probes stand 2 units
  over it, `gatherAt` reads the floor 1.23 times the light traced at it and `gatherTraced` 1.03, and
  under a solid slab with probes 0.6 over the floor 1.13 and 0.93 of the light traced as the field
  holds the slab, for 128 rays a point at 16 texels a side and 1,000 to 1,600 steps. A ray that
  leaves the field takes the sky, so a slab reaching past the coarsest cascade reads open past its
  edge, and against the whole slab the floor reads 1.68 and 1.39 times its light.
- A binding gathers each pixel with `gatherSurface`, handing it its levels (`IGatherLevels`), its
  field and its points, so each engine takes one rule for which probes light a pixel.
  `gatheredLevel` holds by a level a point that lies within half its spacing past its edge probes
  (`GatherRim`), the level's own cells, its edge probes taking it alone, and hands to the level
  above only a point past that rim, and `gatherSurface` gathers it there by `gatherAt`'s weights. A
  wall's points on its face, half a unit past the finest level's last probes, would otherwise go to
  the level above, whose probes stand a spacing off the wall and see what the wall does not. In a
  court lit in a strip between arcades at an engine's configuration, the high wall over the arcades'
  roof reads 2.905 of its trace gathered from the level above, whose probes see past the roof's edge
  onto the sunlit floor where the wall meets the roof, and 1.521 from the finest level's edge probes
  half a unit off, which see the strip past the roof's edge where the wall's points on its face do
  not, so `ProbeMergeTests.Court.cs` holds that gather's test until it reads the high wall under 1.3
  of its trace (`dotnet test RadianceCascades.Tests --filter
  FullyQualifiedName~A_Court_Wall_Past_The_Finest_Probes`, the hold lifted).
- Where no probe of the level a point is gathered from counts, each standing inside a mesh or not
  seeing the point by its reach, `gatherSurface` takes the level above's, and goes no further. The
  floor of a slot 0.6 wide and 2 deep between blocks, whose finest probes about it stand inside the
  blocks and the ground, as an engine that leaves its probes where they stand has them, read none
  of its light, and reads 1.513 to 1.546 of its trace from the level above's probes a unit over it,
  which see more of the sky than the floor does. In a slot 0.2 wide, narrower than the level
  above's cells, the floor reads 1.260 where that level sees it and stays dark where it does not,
  since a level further up sees a crevice that narrow only from over it, in the open, and lent two
  of its four points the open sky. The ground beside the blocks reads 1.017 of its trace either
  way, as `ProbeMergeTests.Lamp.cs` reads them.
- A wall's light over its trace comes from where its probes stand. Under a lamp in the ceiling a
  unit off the wall, at an engine's configuration, the wall's top middle reads 1.507 of its trace
  after one gather and 1.432 at the steady state. The finest level's probe half a unit before it
  keeps 1.140 of the light traced along its texels' ways from its place, and those ways take 1.834
  of what they take from the wall's point behind it, which sees the lamp lower, while the loop
  gains 0.486 a round where the trace gains 0.489, as `ProbeMergeTests.Lamp.cs` reads it.

The face under the lintel by how many of the four cascades are traced at 2, the rest at 1:

| Cascades traced at 2 | The face, of the light traced there | The trace's steps |
|---|---|---|
| None, the finest two read at 8 | 0.64 | 1 |
| The finest two, read at 16 | 0.83 | 2.2 |
| The coarser two | 0.64 | 2.8 |
| All four | 0.83 | 4.0 |

Each setting has a default an engine may leave, and each trades one thing for another.

| Setting | Default | What it does | What it trades |
|---|---|---|---|
| `FieldPlanOptions.Lead` | 0 | A cascade's middle lies that share of its width ahead of the eye along the way it looks | More of a cascade holds what the eye sees, and a turn of the eye builds the cascade again whole |
| `FieldPlanOptions.StampArrivals` | false | A mesh that came and has not moved is stamped as a box until it is built | The mesh stands in the field from its first frame, where a box stands in badly for a mesh larger than what it holds |
| `FieldPlanOptions.WholeBuilds` | false | Every build is of a whole cascade | The field's kernels build no region and shift no cascade, and each move past a snap or change within a cascade builds it again whole |
| `FieldPlanOptions.RepaintWaits` | false | A still mesh painted again settles at once only once it has stood still for eight frames | A mesh painted every frame is not built in each frame, and a new paint soon after a mesh settled waits a few frames |
| `GlowOptions.Faint` | a 300th | A glow light reaches as far as a surface takes this share of its light | A smaller share reaches farther, and more lights are weighed at each point |
| `GlowOptions.ReachFloor` | true | A light reaches at least as far as a surface half the first cascade's probe spacing from it | A small bulb lights the floor under it however dim it burns, past where its own light would end |
| `GlowOptions.NearestFirst` | false | The 64 lights written are those nearest the eye, not those that send the most about it | Faint emitters beside the eye take the places of a bright lantern down the street |
| `GlowOptions.LightsAlone` | false | The block is the lights alone, the count and the kept bits handed apart through `GlowPlaces` | A kernel reads a plain array, without the head's box that passes a point outside every light's reach |

The smallest binding, with `using System.Numerics;` and `using RadianceCascades;`, is a floor drawn
each frame and its triangles laid out for the splat. The kernels that splat a build's meshes into
its cascade and stamp the shapes into the bricks are the engine's.

```csharp
// This engine knows a mesh's vertices by their positions, which the plan tells apart by
// reference, and its own of a draw is an int it never sets.
var plan = new SceneFieldPlan<Vector3[], int>(cascades: 4, cellSize: 0.25f, budget: 1,
    bounds: positions => FieldBox.Of(positions),
    triangles: positions => positions.Length / 3);

// A floor eight meters a side, two triangles, its corners in its own space.
Vector3[] floor = [new(-4, 0, -4), new(4, 0, -4), new(4, 0, 4), new(-4, 0, -4), new(4, 0, 4), new(-4, 0, 4)];
uint[] corners = [0, 1, 2, 3, 4, 5];
var drawn = new List<(SceneFieldPlan<Vector3[], int>.Instance Instance, bool Skinned)>
{
    (new(Mesh: 1, Vertices: floor, World: Matrix4x4.Identity, DoubleSided: true, Color: new Vector3(0.8f)), false),
};

// Each frame the engine hands the plan the eye and what it drew, and lays out the
// triangles of each build's meshes for its splat.
var triangles = new uint[2 * FieldTriangles.Uints];
for (int frame = 0; frame < 32; frame++)
{
    plan.Update(new Vector3(0, 1.7f, 0), drawn);
    foreach (var build in plan.Builds)
        foreach (var instance in build.Instances)
            FieldTriangles.Write(triangles, instance.Vertices, corners, []);
}
```

## The voxel store

The store of filled voxels keeps the scene's faces in cells that stand fixed in the world, for rays
that run farther than a field's fine cells reach. Its levels are boxes about the eye, each level's
cells twice as wide as those of the level before it, and a place is read from the finest level whose
box holds it. At `VoxelStoreShape`'s defaults seven levels of 512 cells a side go from cells of 1/16
to cells of 4, whose box is 2,048 units wide. A weak device takes six levels of 384 cells from 1/8
(`new VoxelStoreShape { Levels = 6, Side = 384, Finest = 1f / 8f }`), the widest 1,536. Memory goes
to the regions of 64 cells a side, the bricks of 8 and the cells that hold a face. The levels hold
what stands still, and what moves stands beside them, as the next chapter says.

`rc_voxel_walk.slang` holds the walk. `walkVoxels` takes a ray through an engine's `IVoxelStore` and
gives the place it met, the face's way, its color as linear light and the light it sends of its own
as a multiple of that color. A ray that leaves a face hands the face's way with it. A cell keeps one
plane or two, and a cell whose faces take more ways is full and lets a ray by at the share its faces
leave open, between the sides one open space in it reaches. The coarsest level's full cells are
filled as solid, by `AddLevel`'s `solid`.

`rc_voxel_fill.slang` holds the fill in 19 passes, which the library's C# lays out.

| Type | What it gives |
|---|---|
| `VoxelStoreShape` | The store's levels, the sizes of its pools and of those a batch works in, each at a default an engine may leave, and every buffer's bytes |
| `VoxelBatch` | What a frame fills, as the uints the passes read, and the dispatches that fill it |
| `VoxelStep` | A dispatch of a batch, its pass and its groups or the byte of `counts` they stand at |
| `VoxelPass` | The passes in their order, each with the Slang function it calls |
| `VoxelRefusal` | The pools that refused a region room |

| Buffer | Uints | Holds |
|---|---|---|
| `tops` | 1 an entry | A region's block, or how many empty regions lie all round an empty one |
| `blocks`, `bricks`, `records` | 528 a region, 37 a brick, 2 a record | The faces |
| `held` | 33 an entry | The pages each region holds, by its eighths |
| `pages` | 1 for 32 pages | Which pages are taken |
| `batch`, `entries`, `regions`, `chunks`, `counts` | As `VoxelBatch` gives them | What one batch fills, uploaded for it |
| `touched` | 16 a region of the batch | Zeros as a batch starts |
| `cuts`, `pairs`, `pieces`, `cells`, `fulls`, `list`, `picked` | 12, 3, 5, 32, 284, 2 and 1 for each one | What the passes hand to one another, of which nothing is read in the next batch |

The first six are the store. They start as zeros and stay from batch to batch, and
`VoxelStoreShape.Bytes` gives every buffer's size. Several threads change one uint of `regions`,
`counts`, `touched`, `bricks`, `cells` and `fulls`, so an engine declares these as
`RWStructuredBuffer<Atomic<uint>>`, as `voxel_hand_kernel.slang` among the tests' kernels does, and
binds `cells` as `uint4` for `wipeVoxelCells`. No pass binds more than nine of the buffers, and
`cutVoxelTriangles` binds eight and the engine's own triangles.

A frame's fill goes in these steps:

1. Name each level that gains a region or whose box moved with `AddLevel`, ask for the regions with
   `AddRegion`, and give each level the triangles that may reach them with `AddTriangles`. One batch
   over several levels runs the passes once.
2. Upload the batch's five buffers and clear `touched`.
3. Dispatch `Steps()` in order with each pass's writes made visible to the next. A step whose
   `CountsAt` is 0 or more takes its groups from `counts` at that byte. A batch of no level has no
   step, and one of no region has the count of empty regions alone.
4. Read `regions` back and hand it to `VoxelBatch.Refused`, which names each region a pool had no
   room for and the pool. A region refused holds nothing, and the others are filled as with room. It
   is asked for again with all of its eighths once other regions are let go or a pool is larger.

The least step of a fill is an eighth of a region, 32 cells a side. The time of a batch follows its
pieces, the cells each of its triangles touches, so a cap on a frame's work counts pieces, and a
frame takes eighths until theirs reach the cap. One eighth may hold more than the cap and is then
filled alone. A region's first batch asks for `anew`, which lets go what its entry held, and rays
read the region as empty until its last eighth is in. An eighth of a region that stands is filled
anew with `anew` false, and rays go on finding the region.

A level's box moves by whole regions. Each region that stays in it is moved to the entry of its new
place, its uint of `tops` and its 33 of `held` together, while its block, bricks and records stay
where they are. The `held` uints of a region that leaves go to the entry of one that comes in, with 0
in `tops`, and the new region's first batch lets go what they name. An engine that would rather keep
the box until the regions that come in are whole fills them at spare entries
(`VoxelStoreShape.SpareEntries`, `AddRegion`'s `entry`) and moves the box then. A level leaves out
the bricks that a finer level's box holds but for a rim of one of the finer level's regions
(`AddLevel`'s `innerFrom` and `innerTo`), and its regions along that rim are filled anew as the finer
box moves.

Of 100,000 rays from inside a closed room of turned walls none leaves it at cells of 1/16, 1/8 and
1/4, 17 do at cells of 1/2 and 175 at cells of 1, and none does where the room lies across the border
of two levels. Under 0.5% of the rays through a yard of walls and small boxes end more than a cell
from the triangle they meet (`dotnet test RadianceCascades.Tests --filter
FullyQualifiedName~VoxelStoreTests`).

## What moves in the voxel store

A thing that moves without bending is filled once in a space of its own, and each place it stands at
is a copy, a matrix. A copy that moves fills nothing and touches no cell of what stands still. What
bends is a thing filled anew in each frame. `rc_voxel_copies.slang` holds the copies' layout and the
two passes of a frame, which write into three grids about the eye which copies stand where.
`walkVoxelsAndCopies` in `rc_voxel_walk.slang` takes a ray through the levels and the copies and
gives the nearest it meets, with one more than the copy's number in `copy`, or 0 on what stands
still. Where no copy stands it gives what `walkVoxels` does, to the bit.

| Type | What it gives |
|---|---|
| `VoxelCopies` | The things and their copies, what a frame uploads and the groups of its two passes |
| `VoxelCopyShape` | The room for copies, things and the grids' entries, each at a default an engine may leave, and the buffer's size |

One buffer holds all of it, of 4,128,836 bytes at the defaults (`VoxelCopyShape.Uints`). Several
threads of `standVoxelCopies` change one uint of it, so an engine declares it there as
`RWStructuredBuffer<Atomic<uint>>`. The walk only reads it, and an engine whose passes have no
binding left keeps it behind another buffer they read and adds its first uint in `load`.

1. Give the store room for the things by `VoxelStoreShape.ThingWidths`. A thing takes a width for
   its finest cells and one for each doubling down to 8 cells along its longest side, five at most.
2. Add a thing by the box about its faces with `VoxelCopies.AddThing`, and name it to a batch of
   things, `new VoxelBatch(shape, things: true)`, with `Fill`. Give each row it names the thing's
   triangles with `AddTriangles`, in the thing's own space, and run the batch as any other. Upload
   `Things` at `VoxelCopyShape.ThingsAt`.
3. Add a copy for each place the thing stands at with `AddCopy`.
4. In each frame move the copies that went on with `MoveCopy` and call `Stand` with the eye and the
   levels' corners, which gives the count of copies no grid had room for. Upload `Frame` to the
   buffer's start, then dispatch `emptyVoxelGrids` by `EmptyGroups` and `standVoxelCopies` by
   `StandGroups`, each in groups of 64 threads, with the writes of one made visible to the next.

A copy is read at the width whose cells in the world are no wider than the levels' where it stands,
or `VoxelCopies.Wider` times that. The grids reach 64, 256 and 1,024 units from the eye at the
default store's cells. A copy stands in the finest of them that reaches it and whose cells are at
least half as wide as the box about it, so one over 64 units wide stands in none.

Of 100,000 rays from inside a closed room that stands turned as a copy none leaves it. Under 1% of
the rays through 60 turned, stretched and mirrored copies end more than a cell from the triangle
they meet (`dotnet test RadianceCascades.Tests --filter FullyQualifiedName~VoxelCopiesTests`).

## The light in the voxel store

`rc_voxel_light.slang` keeps the bounced light of what stands in the voxel store, for an engine that
draws its picture in its own way and hands each pixel's depth and ways. A pixel sends no ray. It
reads the four cells about it in its own plane and asks for one that is missing, so the cells follow
the eye. The 64 pixels of a group look each cell up once for all of them, in a table of 128 places. A
pixel that finds the table full, or in it a cell of another plane alone, looks its cells up by itself
and asks for its own. A cell is one side of a plane in a cell of the store or of a copy. It keeps
where its rays ended, its links, and reads the light at those ends again in each frame in which
anything changes. A lamp that goes off is therefore gone from every bounce a few frames later, and a
ray is sent once for as long as its cell is read.

A pixel takes the light that bounced onto its surface over π, to be multiplied by its color, and the
share of the sky open along the way a mirror there would send the eye. Where the frame's `pixelLamps`
is set it takes the light the lamps give it themselves in the same measure, apart from the first, and
the two that give it the most. An engine adds the light that the sun gives the pixel itself, and that
of the lamps where it leaves `pixelLamps` unset.

| Type | What it gives |
|---|---|
| `VoxelLightShape` | The sizes of the cells' two pools and of a frame's rays and asks, each at a default an engine may leave, every buffer's bytes and a frame's dispatches |
| `VoxelLightSettings` | The settings a frame carries, among them how wide a cell is in pixels and what counts as a jump of the eye |
| `VoxelLightPass` | The passes in their order, each with the Slang function it calls |
| `VoxelLightStep` | A dispatch of a frame, its pass and its groups |
| `VoxelLamp` | A lamp whose light the bounces take, its place, its light, how far about it the faces are its own and the most it may give |
| `VoxelLightChanges` | Gathers the boxes in which the store changed and the lights that moved into turns of four frames, and writes the lamps' table |
| `VoxelLightTurn` | One of a turn's frames, with the boxes it looks for, the one about all of them and whether the sun or a lamp moved |
| `VoxelLightBox` | A box in which the store changed, with its margin |

| Buffer | Holds | Bytes at the defaults |
|---|---|---|
| `cells` | Eight uints a cell, its key, its place, its state and when it was last needed | 9.4 MB |
| `links` | A uint a link, the end it leads to and how long its ray was, behind all of them a bit for each that waits to be sent again, and two uints a cell for an ask of the lamps under way | 43.3 MB |
| `light` | What the ends send, the places they are lit at, the lamps they drew, what the pixels read and the lamps the view's cells name and drew with what is known of them | 7.5 MB |
| `table` | A uint a slot, from a cell's key to its number | 4.2 MB |
| `lists` | The counts, the free numbers, the asks and the rays of a frame, and what the copies that go on see of the lamps | 6.4 MB |

`VoxelLightShape.Bytes` gives each one's size. They start as zeros and stay from frame to frame.
Several threads change one uint of `cells`, `light`, `table` and `lists`, and in `shadeVoxelEnds` of
`links` too, so an engine declares these as `RWStructuredBuffer<Atomic<uint>>`, as
`voxel_light_hand_kernel.slang` among the tests' kernels does. No pass binds more than eight
buffers, the store's four among them. The pixels' pass shares 384 atomics and 1,856 uints in a
group's memory.

A frame of the light goes in these steps:

1. Write the eye, the picture's corner and steps, the sun and the settings into the Slang
   `VoxelLightFrame`, with the count of frames. `changed` is true in a frame in which the sun, a
   lamp, the sky or the store changed, and has the light read again. `pixelLamps` says whether the
   pixels take the lamps' own light. Once set it stays set.
2. Name each box in which the store changed by `VoxelLightChanges.Add`, and call `Next` once with
   the corners of the store's levels, the way to the sun and the lamps, 256 at most. Where it gives a
   turn, write it into the Slang `VoxelLightTurn`, and its boxes and `About`, the one about all of
   them, where `IVoxelLightBoxes` reads them. Where it gives none, write one of zeros, since
   `turnVoxelLight` takes the turn in every frame. A lamp that is gone is given as null and keeps
   its index. The turn's list of boxes is filled anew by the next call. Then have `WriteLamps` fill
   the lamps' table of 8 KB, which `IVoxelLamps` reads by `voxelLampOf`, and write `LampCount` into
   the frame's `lamps`.
3. Dispatch `Steps(width, height, turn)` in order, with each pass's writes made visible to the next.
   The groups are 64 threads, 8 by 8 pixels in the pixels' pass, and no count is read back. An
   engine whose frames allocate nothing hands `Steps` a list it keeps.
4. Take each pixel's `VoxelPixelLight` where the pixels' pass writes it. `found` is false where no
   cell stands yet, as in the first frame after the eye jumped.

A frame sends a fourth of `Rays` at most, or `MovingRays` beside copies that move. One that asks for
more than `JumpAsks` cells counts as a jump of the eye, and the `JumpFrames` after it send all of
them, so a room the eye comes to is lit within a few frames. Where the view's pool runs short, the
cells farthest from the eye give way to cells four times as wide, and where the ends' runs short, a
link takes the light of a wider cell.

A still picture comes to rest within some 60 to 95 frames. From then on it sends no ray, reads no
link and gives the same light to the bit. A cell that no pixel reads is let go after 128 frames,
after 48 where more than three quarters of the view's pool are taken, and after 4 to 8 where more
than seven eighths are. The links such a cell gave up make others read theirs again, so a picture
that nearly fills the pool rested after 107 frames in one scene and 188 in another, by readings not
committed. Ends that light one another could hand a step of their rounding round for good, so once
no ray has come for 64 frames an end takes no change below it.

An end takes the light of up to 256 lamps by a few of them. It chooses once, by the most each may
give its side of the cell, and names the two that may give it the most. Each of its places asks
those two, and each of its first four asks one of the others, drawn with a chance as large as its
part of what they may give, which then stands for that part of them all. A lamp no ray comes through
from is given up for the next, eight times at most, so lamps behind a wall take no name. An engine
gives a lamp that goes on and off the most it will give, and one whose own faces stand in the store
its size, within which no face stops its light. A lamp much smaller than a cell of the store is best
left out of the store, since the cell that holds it stops light all over.

With `pixelLamps` a cell of the view names four lamps and draws eight of the others. In the frame it
is made it asks each from its own place, before it sends any link, so a pixel has its lamps one
frame after its cell is asked for. After its first sixteen links it asks the four from three more
places of its side, and keeps for each the part of them a ray came through from, which makes a
shadow's edge as wide as a cell. A pixel works out the first two of each cell it reads at its own
place, so close to a lamp the light changes from pixel to pixel, and takes the others by what they
give the cell. All of it is worked out anew in each frame from the lamps as they stand, so a lamp
that goes off is gone in the same frame and sends no ray. A thing much thinner than a cell casts no
shadow of its own.

A device runs threads side by side for as long as the longest of them takes, so each ray has a
thread of its own. One pass chooses the lamps that the asks of a frame go to and lists their rays,
the next sends all rays of the frame, and the one after it takes what those of the asks found. An
ask is given four rays for each lamp it names, one from each place, and a place that is out of sight
or that the lamp lies behind sends none. Where it chose anew it has as many for the lamps next in
line, since each of them may take the place of a name no ray came through from. The draws hang on
the names, so their rays go in the frame after. A cell that chooses its lamps anew shows the ones it
had until all of its ask is through.

A face of a copy that turns has other lamps before it every few frames, sooner than the rays come
round to its cells. So the view's cells on a copy that goes on choose their names and draws in each
turn by what each lamp may give them where the copy stands, and send no ray for it. Which lamps are
in sight they take from the copy. It asks every lamp from eight parts of its box, cut in two three
times across what is then its longest side, so a long thing has them in a row, and a cell weighs the
parts beside it. A lamp that the copy itself hides from one of its faces is told by the links of the
cell that ended on the copy. What a cell's own rays find of a lamp it holds goes before both. A lamp
the copy does not see takes no name and keeps an eighth of its weight among the draws, and a draw
that falls on it gives eight times the light where its ray comes through. So what these few rays
miss is found late and never lost.

A frame sends two of these rays for each copy and lamp. They come out of `MovingRays` and take a
fourth of it at most. Among 130 lamps one copy takes 260 rays a frame and 8 take 2,080. For 40 the
fourth of the default is less than they ask for, 8,192 rays in place of 10,400, so each lamp is
asked again after some five frames in place of four. The buffer `lists` has room for 64 copies. A
copy whose number comes to the place of another that goes on has its cells' own rays alone.

`VoxelPixelLight` names the two lamps that give the pixel the most, each with the part of it that is
not hidden, for what a surface mirrors of them, and 256 where there is none.

A cell keeps where its rays ended and which of those places the sun and each lamp reached, so a
light's strength and color follow at once. For the rest a change takes a turn of four frames, which
goes over the ends in its first and, where the store changed, over the ends' links in its second and
those of the view's cells in its last two, with the lamps these name. The links that cross a box or
end in one wait to be sent again, and with them those that leave from beside it. An end whose way to
a light that moved, or across a box, may read otherwise asks for that light again from four of its
places, which it keeps. One whose own face a box touches gives up its places and its color, and every
link that leads to it is sent again, so it gets them as a new end does and shows the light it had
until then. What waits takes at most half of a frame's rays while other cells ask for some, and what
waited before the turn goes ahead of what the turn found. A frame outside a turn runs no pass more. A
sun that turned by less than half a degree and a lamp that went less than a finest cell are not asked
for again until their steps add up to it. A light that goes and comes back to its place is asked for
by those ends alone that took a place while it was gone, so a lamp that blinks sends no rays where
nothing else changed. If the store changed meanwhile all ends ask for it. An end that neither names
nor drew a lamp that comes, moves or has a box on its way chooses anew where the lamp may give it
more than the least it named, and draws anew where it may give less. Where all such lamps come to
under a sixteenth of what the end may take, it does so with a chance as large as their part of that.

A box is as wide as the thing that changed, since a wider one sends more rays again for the same
light. A store may fill while the light runs, each batch named by its box. A host that shows a
change of the store sets `changed` in that frame, which has all links read for a while.

After such a change no link that a pixel's cell reads ends elsewhere than its ray does in the store
as it stands, and the picture is held to one whose light began after it.

| Change | Runs | Of a light begun after | A run's spread | Without the turn | Rays | Frames to rest |
|---|---|---|---|---|---|---|
| A doorway opens | 20 | 1.034 | 0.099 | 0.033 | 71,060 | 32 to 225 |
| A store fills in four batches | 20 | 0.994 | 0.101 | 0.770 | 365 after the last | 19 to 21 |
| A lamp goes 4 units | 20 | 1.008 | 0.039 | 1.360 | 3,836 | 22 to 24 |
| A lamp comes back to ends that came while it was gone | 60 | 1.021 | 0.083 | 0.000 | 3,828 | 24 to 25 |
| A sun turns to the other side | 20 | 1.002 | 0.001 | 0.723 | 616 | 20 to 21 |

A doorway that shuts leaves a mean of 0.026 of the light and 0.060 at most, where it would leave
0.99 without the turn. A lamp that moves in each of 200 frames, with rays for 64 to 256 ends a frame
where some 2,000 wait, leaves none waiting for more than 13 of them, and the picture reads 1.036 of
a light begun after in the last frame. The runs are those of
`RC_VOXEL_RUNS=20 dotnet test RadianceCascades.Tests --filter FullyQualifiedName~VoxelLightChangesTests`,
with 60 in its place for the lamp that comes back, and those without the turn are means of 4 runs,
by readings not committed.

An end asks a light again from four places, which leans a little to the bright side. Over those 60
runs the ends held 1.008 of what they hold of a lamp that stood throughout, and those with nine
places or more 1.060, by readings not committed. It does not add up, since each asking takes the
place of the one before.

What moves takes light and sends it as what stands still does. A cell on a copy is counted in the
space of its thing, so it goes along with the copy and keeps what it knows of its own face, and its
rays leave from where the copy stands in the frame. An engine whose store has copies hands the
passes three things more.

1. `VoxelMoving` in place of `VoxelStill` for the levels and `VoxelCopyRays` in place of
   `VoxelStoreRays` for the rays, both with the copies' buffer.
2. The number of the copy a pixel shows and one more by `IVoxelPicture.copyAt`, 0 where it shows what
   stands still, with the matrix of the frame it was drawn in. An engine whose picture does not keep
   that number sends a short ray onto the pixel's face by `walkVoxelsAndCopies`, where
   `voxelCopyAbout` in `rc_voxel_copies.slang` says that a copy stands in the grids' cell about it.
3. A call of `VoxelCopies.Tell` in each frame, after the copies moved and before
   `VoxelLightChanges.Next`. A copy is named with the box of the places it stood at once a corner of
   its thing's box went a quarter of the thing's finest cell, or of the store's cell about it where
   that is wider, and one that came or went at once.

A box a copy went on in names the copy, by `VoxelLightBox.Copy`. It holds every place the copy took
since it was named last, as `Tell` gives it. An engine that names such boxes itself does the same.
With a box about the two ends alone, a cell that asked while the copy was between them may keep that
light once all rests. Of the links that cross the box those alone go again that ended on the copy or
come through the box about its thing where it stands, and beside them all links of its own cells. Of
the ends about it those give up their places whose cells the thing comes into.

A cell off the copies asks for a light again where the box about the thing, as it stands or as it
stood in the turn before, comes into its way, and not wherever the box of the turn does. The box
about the thing is held wider by how far the thing was from both between them, which for what goes
evenly is half the way it went. Where the thing lay on the way in both, the light comes through its
gaps if at all, and the cell asks in one turn of eight. A cell of the picture draws again where such
a way is one of its own draws. Past eight boxes in a turn, and for a copy whose place of the 64
another one has, the box of the turn decides.

While copies go on and nothing else changes, what waits takes `MovingRays` a frame at most, 32,768
by default. The next parts of asks under way have up to three fourths of them. Of what is left all
links keep three eighths, half of it for those of the copies' cells, since each turn sends all of
them again. Half of the others go to the cells of the picture that wait for a lamp they name. All
other asks have what remains, which are those for draws, those of the ends and those of the cells on
the copies, whose lamps each turn names without a ray.
Once the copies stood for a turn those cells ask with the names. Each has more where the others
leave it, and each goes round its cells, so nearly all of them wait for one round at most. An ask
under way sends its next part in each frame and goes on where it was when a turn marks its cell
again. One whose turn comes in a frame that has no ray left begins in the next. Among the links off
the copies those of the cells the picture shows go first, among them the cells that wait for the
most, and the ends' links last. What earlier turns left waiting there goes before what a turn adds.
Eight frames after the last turn what waits takes a frame's usual share. A copy that comes or goes
counts as a change of the store and sends all rays for `JumpFrames`. Past eight the boxes of a turn
are joined, and a box joined from several copies has every link sent again that crosses it, so many
copies that move far apart take more rays.

The light on a copy and about it follows by some frames, and the direct light of an engine takes no
part in it. By readings not committed, in a closed room with a picture of 80 by 45 pixels and
`MovingRays` at 2,048, a cube a unit wide that turned by 0.02 a frame took some 2,200 rays a frame
and kept the light on it within 1% of a light begun after. One that went by 0.05 to 0.16 a frame and
stopped had the light beside it within 5% of a light begun after 36 to 40 frames later, and until
then up to 1.4 times of it. A cube 1.6 units wide showed up to 1.18 times of it at a turn of 0.015 a
frame and 1.3 at 0.04. At 4,096 the light follows sooner and takes up to twice the rays. In a street
with 130 lamps a cube 1.8 units wide, with some 3,500 cells of its own in a picture of 320 by 180
pixels, turned by 2 degrees a frame. It showed 0.99 to 1.00 of the lamps' light it has at rest in
the same pose. One that walked there at 1.5 units a second had 97 in 100 blocks of 8 by 8 pixels of
the ground it had come over, and of the walls about it, within 0.15 of the lamps' light of a light
begun after. Of 40 cubes 0.36 units wide that turned there all together showed 1.00 of theirs, and
the least lit of them 0.93. A bar 6 units long through a wall that parts 90 lamps showed 0.98 to
1.01 on the side of most of them and 1.01 to 1.05 on the other. An engine that draws what bends and
fills no thing for it gives those pixels the depth 0.

The light a face sends of its own is not taken into the links.

The light is as fine as the store's cells. A cell's plane stops a ray over the cell's whole width
even where its triangles cover a part of it, so a strip narrower than a cell, as beside a curb or
behind a thin edge, may read too dark or too pale. A pixel where a wall meets a ceiling may stand
within the wall by up to half a cell and take light from the wall's hollow.

A draw of the rays moves the whole picture one way, so a light is judged by the mean of several
runs. Each run has rays of its own, and two of three have their threads in another order. The light
is given as a share of the light traced over the triangles, where a part is 2 units of a wall and a
run's spread is the standard deviation of the whole picture from run to run.

| Scene | Runs | All of the picture | A run's spread | Its parts | After 15 frames |
|---|---|---|---|---|---|
| A closed room that gives back 0.5 | 20 | 0.994 | 0.009 | 0.964 to 1.031 | 0.994 |
| A closed room that gives back 0.8 | 20 | 0.975 | 0.012 | 0.955 to 0.992 | 0.966 |
| The first with a normal map of waves | 20 | 0.987 | 0.009 | 0.951 to 1.029 | 0.986 |
| The second with a normal map of waves | 20 | 0.962 | 0.015 | 0.943 to 0.980 | 0.955 |
| A room lit through a doorway alone | 40 | 0.907 | 0.071 | 0.844 to 0.959 | 0.966 |
| A yard under an even sky | 20 | 1.000 | 0.000 | 0.994 to 1.001 | 1.000 |

The room behind the doorway is the hardest of them, since few of its rays find the lit room. One run
of it reads 0.80 to 1.11 and its parts 0.69 to 1.33. Fifteen frames after a lamp goes off a room
keeps 0.0007 of its light at most, and as long after the lamp goes on it has 0.998 of it. An eye
that walks for 40 frames sees 1.000 to 1.001 of the light it rests in. A dark room beside a lit one
takes a mean of 0.000009 at most, by the 6 to 69 of 14,400 pixels that stand within the wall between
the two. With 1,024 cells for a picture that asks for some 7,000 the room reads 0.994 to 1.029 of
its trace, with 512 ends in place of some 5,000 it reads 0.837 to 1.182, and 9 pixels of 14,400 at
most find no light. The runs are those of
`RC_VOXEL_RUNS=20 dotnet test RadianceCascades.Tests --filter FullyQualifiedName~VoxelLightTests`,
with 40 for the doorway.

## The ladder of merges

A merge brings a texel the light from past its ray's end, out of the coarser cascade's probes. Each
is one kernel behind one shape, `IMerge`, under a name of its own, and a binding takes one by
handing an instance of it to `mergeTexel` and `gatherTraced`, as `MergeByReachSight merge;` before
the call, their forms without one taking `MergeAtRayEnd`. A merge added is a struct of its own that
implements `IMerge` and touches no pass and no other merge.

A merge that works out a value once for each probe, in place of once for each of its texels, says
so (`IMerge.readsStage`). The binding then runs the per-probe stage, `stageProbe` over
`cascadeProbes` threads, before the cascade's merge, keeps each probe's value as one uint
(`IStageKeep`) and hands them to `mergeTexel` beside the merge (`IStageValues`). A merge that reads
none takes `NoStageValues` and pays nothing for the stage. The stage keeps no values in
groupshared memory, since a dispatch does not group its threads by probe at every count of texels.

- `MergeAtRayEnd`, in `rc_cascade_merge`, takes the far probes about where the ray ended that see
  that point by their reach maps, and marches the ray across the far interval itself where they
  disagree on where a surface lies along its way (`mergedLight`).
- `MergeByReachSight`, in `rc_reach_sight_merge`, takes the far probes about the near probe's own
  place that see that place by their reach maps and stand within the field. It marches the ray on
  to the far cascade's end, leaves out each probe whose own hit along the way lies off the surface
  that march meets, reads each toward the point of the ray nearest its hit, and takes its own
  march where none is left (`reachSightLight`). Where the far cascade's end lies at the coarsest's,
  the field's edge, the march runs to twice where the ray ended, since far probes standing higher
  than a ray along a way under the horizon see past the floor it meets there.
- `MergeByMarchedSight`, in `rc_marched_sight_merge`, takes the eight far probes about the near
  probe's own place, clamped onto the far grid, that the near probe sees along a line marched
  through the field past surfaces that let light through. The stage marches the lines once a probe
  (`FarSightLines`, one bit a far probe). Where the far cascade's end lies short of two and a half
  times the ray's, the ray marches on to it and leaves out each probe whose own hit lies off the
  surface that march meets. Each probe left is read toward the point of the ray nearest its hit,
  and where none agrees and the march met a surface the light from past the ray's end is none
  (`marchedSightLight`).
- `MergeAboutProbe`, in `rc_reach_sight_merge`, takes the far probes about the near probe's own
  place that see that place by their reach maps and stand within the field, each read toward the
  point of the ray nearest its own hit along the way (`farLightAbout`). No march past the ray's end
  leaves any out, and the ray marches on itself where none counts (`aboutProbeLight`). It is the
  merge by reach sight without that march.

The ladder runs every merge over eleven scenes on the CPU, no graphics device, at two
configurations, and reads each part of a scene against the light traced to its points. The module's
configuration is the tests' chain of four levels in one cascade of the field. An engine's is five
levels of 8 probes a side, every 8 cells of a field of five cascades of 64 cells from 0.125, the
finest two traced at 16 texels a side and read at 8, every ray from its probe to four times its
spacing but the last two's to the field's diagonal, and each point gathered from the finest level
whose probes stand about it or within half its spacing past its edge probes. The ladder writes each
scene's reading, with the date and the commit, to the file `RC_LADDER` names, and the merges'
standing to the table below, as:

```bash
RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter FullyQualifiedName~The_Ladder
```

Each merge runs to a steady state of the bounce, as an engine lights each hit from its own probes
frame over frame. A round runs the whole chain with every hit taking its surface's own light and
what the surface reflects of the light the probes gave it the round before, a half where it is not
black and the lintel room's 0.352, gathered at a cell of a grid over the scene's surfaces, and
nothing is kept past that one round. The light traced to the points follows the same rounds over the
same cells by tracing alone. Each loop stops at the first round that changes its points' light by
under a hundredth. The loops run side by side over half the machine's threads, each kernel run in a
library of its own.

A merge's distance is the logarithm of a part's light over its traced light at the steady state,
taken whole, pooled over every part of ten scenes, and its worst part the farthest of them. Its most
gain a round is the largest over the scenes of the change a loop's last round makes over the change
of the round before, the factor a bounce multiplies an error by. The leak is the most at the steady
state of the light a dark room takes through a wall of one cell beside a lit one and of the light of
a part read as a share, each on the mean as a share of the scene's lit light, the light traced on
the mean over the parts read against their trace. A part is read as a share where the scene sets it
as shaded, as the shadow and the wall's back behind a thin wall beside a lamp, which take of the
lamp's light only what the floor past them sends back, or where its traced light on the mean is
under a fiftieth of the lit light, and has no distance, since a ratio against a trace near none
would stand for the whole ladder's mean. The cost is a texel's steps past its ray's end, the
per-probe stage's among them, and its reads of the probes above, on the mean over every level's
texels. A merge stands above another at a configuration where it is nearer on the mean and no worse
in its worst part, its leak and its cost, and the one standing above every other at every
configuration is the default. The eleventh scene is held out of the standing, since no merge is
tuned on it. [.github/LADDER.md](.github/LADDER.md) holds each scene's parts after one gather and at
the steady state, and the vestibule's walls round by round.

| Configuration | Merge | Mean distance | Worst part | Leak | Steps a texel | Reads a texel | Most gain a round | Stands above | Held out, mean and worst |
|---|---|---|---|---|---|---|---|---|---|
| the module's | at the ray's end, `MergeAtRayEnd` | 0.110 | 0.440 | 5.46177 | 1.0 | 6.5 | 0.501 | by reach sight, about its own probe | 0.062 and 0.075 |
| the module's | by reach sight, `MergeByReachSight` | 0.113 | 0.472 | 5.46386 | 1.1 | 6.9 | 0.501 | none | 0.095 and 0.173 |
| the module's | about its own probe, `MergeAboutProbe` | 0.179 | 0.770 | 5.46339 | 0.0 | 7.6 | 0.501 | none | 0.095 and 0.200 |
| the module's | by marched sight, `MergeByMarchedSight` | 0.455 | 1.787 | 5.45432 | 1.0 | 6.6 | 0.475 | none | 0.241 and 0.383 |
| an engine's | at the ray's end, `MergeAtRayEnd` | 0.125 | 0.719 | 3.29763 | 0.6 | 15.1 | 0.501 | by reach sight, about its own probe | 0.055 and 0.069 |
| an engine's | by reach sight, `MergeByReachSight` | 0.135 | 0.719 | 3.29930 | 2.2 | 15.9 | 0.501 | none | 0.061 and 0.094 |
| an engine's | about its own probe, `MergeAboutProbe` | 0.244 | 0.720 | 3.30196 | 0.0 | 16.9 | 0.501 | none | 0.095 and 0.190 |
| an engine's | by marched sight, `MergeByMarchedSight` | 0.299 | 0.837 | 3.29923 | 1.4 | 13.4 | 0.497 | none | 0.137 and 0.232 |

No merge stands above every other at every configuration, so the default stays the merge at the ray's end, `MergeAtRayEnd`.

The ladder walks a corridor too, its walls fixed, 2.5 wide under a sun through a gap in its roof
and a lamp in the roof beside it. The field and its levels step along it with the eye in quarter
steps over several cells of every level, so each level's edge crosses the points on its floor and
one wall. Each point's gathered light at every eye is read against its own mean over the walk, at
both configurations by each merge, and [.github/LADDER.md](.github/LADDER.md) holds the worst and
the 99th part of those swings and of each step's change. A point moves little inside a level's
region, its probes keeping their places, and most where the region steps past it, since the levels
read it far apart and the coarser ones have no probe in the corridor's air.

## Rough reflections

A rough surface reflects the light of a cone of ways about the mirror of the way toward the eye, and
a probe's merged texels are that light by way, so `rc_cone_read` reads the cone from the probes and
traces nothing, whole each frame with no history. `readCone` takes a point's place, normal, way
toward the eye and roughness through `IConePoints` and the levels through `IGatherLevels`, as the
gather takes them, and keeps the lobe's mean light, the light a mirror would reflect blurred by the
lobe of a GGX surface whose alpha is the roughness squared, which the binding scales by its own
reflectance as a split sum does. The read stands behind `IConeRead`, so a second way of reading the
cone stands beside the first and is read against it as the merges are. The first, `ConeAtProbes`,
reads the finest level from the one the point gathers from up whose kept texels are as narrow as the
cone, a lobe no narrower than half a texel's width, at the probes about the point weighed as the
gather weighs them, so a wall hides what lies behind it. A binding hands it what its gather reads,
each level's merged light at the texels it keeps, its reach maps and its probes' places, and for
each point the way toward the eye, the roughness and the level its gather reads.

The ladder reads the cones on the CPU over its scenes and two of their own, a low room lit by a
small bright light and a red wall beside a gray floor, at six roughnesses after one gather, against
the same lobe traced with 4,096 rays a cone, and writes the table below with the rest of
[.github/LADDER.md](.github/LADDER.md). A part's difference is the sum over its points of the reading
less the trace, taken whole, over the count of its points times the scene's light, its traced light
on the mean at roughness 1.0, and the median scene the median of the scenes' means over their parts.
The cone widened is the share of it the lobe's widening to half a texel makes alone, the trace at
the read's alpha against the trace at the cone's own, and the trace's own noise the share its two
halves of rays differ by, the floor under which no difference is read.

| Configuration | Roughness | Mean difference | Median scene | Worst part | Of it the cone widened | The trace's own noise | Reading less the trace | Leak | Reads a point |
|---|---|---|---|---|---|---|---|---|---|
| the module's | 0.1 | 0.608 | 0.263 | 4.785 | 0.399 | 0.000 | +0.191 | 0.00000 | 157 |
| the module's | 0.2 | 0.484 | 0.214 | 4.091 | 0.263 | 0.003 | +0.171 | 0.00000 | 157 |
| the module's | 0.3 | 0.348 | 0.162 | 2.769 | 0.074 | 0.009 | +0.157 | 0.00000 | 157 |
| the module's | 0.5 | 0.411 | 0.147 | 4.171 | 0.000 | 0.017 | +0.157 | 0.00000 | 311 |
| the module's | 0.7 | 0.823 | 0.154 | 14.161 | 0.000 | 0.014 | +0.579 | 0.00000 | 311 |
| the module's | 1.0 | 1.919 | 0.141 | 37.290 | 0.000 | 0.021 | +1.631 | 0.00000 | 311 |
| an engine's | 0.1 | 0.662 | 0.342 | 7.906 | 0.399 | 0.000 | -0.271 | 0.10871 | 164 |
| an engine's | 0.2 | 0.629 | 0.332 | 7.221 | 0.263 | 0.003 | -0.291 | 0.10871 | 164 |
| an engine's | 0.3 | 0.605 | 0.419 | 5.841 | 0.074 | 0.009 | -0.305 | 0.10871 | 164 |
| an engine's | 0.5 | 0.320 | 0.279 | 1.334 | 0.000 | 0.017 | +0.024 | 0.00000 | 95 |
| an engine's | 0.7 | 0.456 | 0.209 | 4.381 | 0.000 | 0.014 | +0.171 | 0.00000 | 95 |
| an engine's | 1.0 | 0.754 | 0.185 | 9.330 | 0.000 | 0.021 | +0.462 | 0.00000 | 95 |

The cones read within a tenth of their trace on the median scene at no roughness of the six at the module's configuration and at no roughness of the six at an engine's, and on the mean over every part at no roughness of the six and at no roughness of the six.

## The kernels without the library

The Slang under `RadianceCascades/Shaders` needs nothing of the C# library, so an engine in any
language takes it with slangc alone, each file a module its kernels import with that folder among
the folders slangc searches. A kernel of the engine's own, here with its compute entry `run`,
compiles to each target slangc writes itself:

```bash
slangc kernel.slang -I RadianceCascades/Shaders -entry run -stage compute -target spirv -o kernel.spv
slangc kernel.slang -I RadianceCascades/Shaders -entry run -stage compute -target wgsl -o kernel.wgsl
slangc kernel.slang -I RadianceCascades/Shaders -entry run -stage compute -target hlsl -o kernel.hlsl
slangc kernel.slang -I RadianceCascades/Shaders -entry run -stage compute -target metal -o kernel.metal
```

Vulkan reads the SPIR-V and WebGPU the WGSL, and the HLSL and the Metal are compiled to DXIL and to
a Metal library by each platform's own compiler, dxc and Apple's metal, which slangc calls itself
where they are installed. Metal reserves the name `main`, so a kernel compiled for it names its
entry otherwise. The tests compile their own kernels, under `RadianceCascades.Tests/Shaders`, to the
four with the slangc `build/fetch-slang.sh` fetches.

## License

The Mozilla Public License 2.0, in [LICENSE](LICENSE).
