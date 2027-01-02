# 3DEngine.RadianceCascades cheatsheet

Every public type of the library with its public members, in the order the README first names the
types, each member a line of its declaration and the first sentence of its summary. The list is
written by `Cheatsheet.Write` from the built library and checked against it by the tests, and the
text around it is written by hand.

<!-- written by Cheatsheet.Write from the built library -->
```csharp
class SceneFieldPlan<TMesh, TTag>                        // What the scene's distance field is built from each frame and where, worked out on the CPU from the meshes drawn that cast shadows, which says where each cascade lies around the eye, which cascades are built again this frame and from which still meshes, and which meshes are stamped as boxes because they moved
int MostRaise = 4;                                       // The most the triangle budget is raised to where the frame has room, as a multiple of BaseTriangleBudget
int CutRaise = 16;                                       // The triangles a frame builds while a cut lifts the budgets, as a multiple of BaseTriangleBudget
int CutQuietFrames = 30;                                 // The frames running that bring no mesh and leave nothing to build after which the lift a cut gave the builds' budgets ends
int CutLiftFrames = 300;                                 // The most frames after a cut the builds' budgets are lifted for
int RaiseFrames = 30;                                    // The frames over which the budget is set again from the room the frame has
int Resolution = 64;                                     // The cells along each side of a cascade
int Band = 4;                                            // How many cells from a surface the distances are exact, past which they hold that many
int SettleFrames = 8;                                    // How many frames running a mesh is drawn the same before it is still
int MobileSettleFrames = 1024;                           // How many frames running a mesh is drawn the same before it is still where it moved within as many frames, as a walking figure that stops for a while
int MaxShapes = 256;                                     // How many shapes are stamped a frame at most, the nearest the eye
int BrickCells = 4;                                      // The cells along each side of a brick a stamp writes
int SnapCells = 16;                                      // How many of its cells a cascade's corner moves by at least, two blocks of the light sweep's, so a cascade's sides lie along the sides of the next coarser one's blocks
int SlackCells = 1;                                      // How many of its cells past the middle between two places the eye goes before a cascade that lies around it moves, so an eye wavering about that middle moves none
int DefaultTriangleBudget = 32768;                       // How many triangles the builds splat a frame at most unless the engine says
SceneFieldPlan(int cascades, float cellSize, int budget, Func<TMesh, FieldBox> bounds, Func<TMesh, int> triangles, Func<TMesh, FieldPart[]?>? parts = null, Func<SceneFieldPlan<TMesh, TTag>.Instance, Vector3>? tint = null, int triangleBudget = 32768, float farCell = 0f, Func<SceneFieldPlan<TMesh, TTag>.Instance, bool>? carried = null, FieldPlanOptions? options = null);
int BaseTriangleBudget { get; }                          // The triangle budget the field was made with, which TriangleBudget is raised from
int BuildingTriangles { get; }                           // The triangles of the meshes the build in progress splats over its frames, or none
int Splatted { get; }                                    // How many triangles this frame's builds splat
int Waiting { get; }                                     // How many triangles of a build left for later frames wait to be splatted
int Arriving { get; }                                    // How many meshes drawn this frame came and have not moved and are not yet still, which the field holds nothing of until they settle and are built in, as a scene's on its first load
bool Whole { get; }                                      // Whether the field holds every mesh in reach, every cascade built and every mesh that came built in, so a ray that leaves it meeting nothing met no mesh there
bool Built { get; }                                      // Whether the field holds the scene as it stands, Whole with no build in progress and none waiting, every cascade built where the eye has it, so only what moves is stamped as boxes, which a picture of the scene waits for
int FramesBuilt { get; }                                 // How many frames running the field has been Built, 0 while it is not
FieldPlanOptions Options { get; }                        // The settings the plan was made with
int Cascades { get; }                                    // How many cascades, the far one among them where there is one
int Counted { get; }                                     // How many cascades there are but the far one, each twice as coarse as the one before
float FarCell { get; }                                   // The width of a cell of the far cascade, the last, or 0 where there is none
bool HasFar { get; }                                     // Whether the last cascade is a far one, its cells FarCell wide
float CellSize { get; }                                  // The width of a cell of the finest cascade
int Budget { get; }                                      // How many cascades are built a frame at most
int TriangleBudget { get; }                              // How many triangles the builds splat a frame at most, a mesh at least, raised where the frame has room (Raise)
List<SceneFieldPlan<TMesh, TTag>.Build> Builds { get; }  // The cascades built this frame, or the parts of their builds splatted this frame
List<FieldShape> Shapes { get; }                         // The shapes stamped this frame
List<(int Cascade, int X, int Y, int Z)> Bricks { get; }  // The bricks stamped this frame, by cascade and place in bricks
List<(int First, int Count)> BrickRanges { get; }        // The shapes that come within each of Bricks, where its run of BrickShapes begins and how long it is, none for a brick only put back
List<int> BrickShapes { get; }                           // The shapes of each brick one run after another, by their place in Shapes
int StillCount { get; }                                  // How many meshes are still
bool ReadByPlace { get; }                                // Whether the last frame drew the meshes the frame before did in the same order, and was read by place
bool DrawnTwiceInPlace { get; }                          // Whether a frame has drawn a mesh twice in one place, the same mesh, matrix and material, which no frame read by place may, since the plan counts each mesh's frames once
Vector3 Eye { get; }                                     // The eye the cascades lie around this frame, as Update was last given it
int Spent { get; }                                       // How much of the triangle budget this frame's builds spent, each mesh its triangles by the share of its bounds within the cells built, an eighth of them at least
long Frame { get; }                                      // The frames the plan has been updated for
(long From, long To, int Triangles) LastChange { get; }  // The frame the field last began to change, the frame after which it held the change whole, or -1 while it has not, and the triangles its builds splatted between
(int[] Cascades, int Waiting, int Kept) Unsettled { get; }  // What keeps the field from holding a change whole, the cascades to be built whole or to have a region built, the still meshes that wait for their cascades and those kept for meshes replacing them
void SetBudgets(int cascades, int triangles);            // Sets the cascades built a frame and the base triangle budget to new ones, keeping what the field holds and the builds in progress, the raised budget held between the new base and MostRaise times it
void Raise(double roomMs, double fieldMs);               // Sets the triangle budget each RaiseFrames frames from roomMs, the milliseconds a frame waits for the target frame rate, and fieldMs, what the field costs a frame on the CPU and the GPU, both averaged over the frames before, called before each Update
int TakeMostSplatted();                                  // The most triangles a frame's builds splatted since this was last asked, started afresh
bool IsStill(in SceneFieldPlan<TMesh, TTag>.Instance instance);
int CascadeOfProbes(int probes, int cascades);           // The cascade the probes of cascade probes of cascades stand in, its own number but for the last, which stands in the far cascade where there is one, as the field's readers look a probe's cascade up
float CellOf(int cascade);                               // The width of a cell of a cascade
float FarCellFor(float reach, int cascades, float cellSize);  // The width of a cell of a far cascade for reach, 0.85 of its width, at least twice as wide as the last counted cascade's of cascades from cellSize, or 0 for a reach of none or past every finite distance
Vector3? BuiltOrigin(int cascade);                       // Where a cascade lies as it was last built, its corner, or null for one not yet built
Vector3 OriginAround(int cascade, Vector3 eye, Vector3 ahead = default);  // Where a cascade's corner would lie around eye, its middle on the snap's grid nearest the eye, or where Lead is above 0, that share of its width ahead of it along ahead, a unit direction or zero
void Rebuild(int frames);                                // Marks every cascade to be built again at each of the next frames frames, as many a frame as the budget allows, so a profile over them times a build
void Update(Vector3 eye, IReadOnlyList<(SceneFieldPlan<TMesh, TTag>.Instance Instance, bool Skinned)> drawn, Vector3 ahead = default);
int Move(double x, double y, double z);                  // Moves every place the plan keeps by a whole step, in doubles, as a program moved every place it hands the engine by it

record struct FieldBox                                   // A box along the axes
FieldBox(Vector3 Min, Vector3 Max);
Vector3 Min { get; init; }                               // Its least corner
Vector3 Max { get; init; }                               // Its greatest corner
bool Overlaps(FieldBox other);                           // Whether this box and other share a point, a face touching among them
FieldBox Grown(float by);                                // The box grown by by on every side
FieldBox With(FieldBox other);                           // The box around this one and other
FieldBox Transformed(Matrix4x4 world);                   // The box around this one's eight corners moved by world
FieldBox Of(ReadOnlySpan<Vector3> positions);            // The box around positions, or a box of no size at the origin for none

record FieldPlanOptions                                  // How the field's plan places its cascades, stamps what has not settled, builds and settles a mesh painted again, each setting at a default an engine may leave
FieldPlanOptions();
float Lead { get; init; }                                // The share of its width a cascade's middle lies ahead of the eye along the way it looks, its corner snapped down and stepped clear of the eye, or 0 for a cascade around the eye on the snap nearest it
bool StampArrivals { get; init; }                        // Whether a mesh that came and has not moved, and a still one waiting for its cascades, are stamped as boxes until they are built, where by default only a mesh that moved is
bool WholeBuilds { get; init; }                          // Whether every build is of a whole cascade, where by default a cascade the eye moved by whole cells shifts and what came or went within a built cascade is built as a region of it
bool RepaintWaits { get; init; }                         // Whether a still mesh painted again where it stands is still at once only where it had stood still for SettleFrames frames since it settled, staying in the field as it was until its new paint settles, where by default it goes on from the frames the mesh painted had

record struct FieldPart                                  // A part of a mesh stamped as a box of its own, the box around the part's vertices at rest in the mesh's own space, and where the part's pose moves that space to, a joint's matrix for a skinned mesh's limb and none for a part of a mesh that does not bend
FieldPart(FieldBox Rest, Matrix4x4 Pose);
FieldBox Rest { get; init; }                             // The box around the part's vertices at rest, in the mesh's own space
Matrix4x4 Pose { get; init; }                            // Where the part's pose moves the mesh's space to, identity for none

class FieldTriangles                                     // The triangles the field's builds read, laid out as the splat reads them, with the open edges a mesh's corners carry and the parts a mesh that does not bend is stamped as
int Uints = 12;                                          // The uints a triangle takes, four a corner
uint White = 16777215;                                   // The color a corner takes where its mesh has none, white in sRGB bytes
uint Srgb(byte red, byte green, byte blue);              // A color as a corner takes it, three sRGB bytes, red in the lowest
int Write(Span<uint> into, ReadOnlySpan<Vector3> positions, ReadOnlySpan<uint> indices, ReadOnlySpan<uint> colors);  // Writes the corners of the triangles indices makes of positions into into, Uints a triangle, each corner's color from colors by its vertex, one a vertex as Srgb makes it, or White for every corner where it is empty, and the open edges OpenEdges finds
bool[] OpenEdges(ReadOnlySpan<Vector3> positions, ReadOnlySpan<uint> indices);  // Whether each edge of a mesh's triangles is open, its edge from each corner to the next, which no other triangle shares by the places of its ends, so a mesh whose faces keep vertices of their own, as a cube's do, is closed where its faces meet and a ground plane open at its rim
int PoolCapacity(int wanted, int needed, ulong? free);   // How many triangles a pool is made for, twice wanted, those of the build in progress, rounded up to a power of two, so its later parts fit, or where the device has less than twice that free, as many as half what it has free holds and those of this frame's meshes, needed, at least
FieldPart[]? Cut(ReadOnlySpan<Vector3> positions, ReadOnlySpan<uint> indices);  // A mesh that does not bend cut by its triangles into up to eight parts, each the box around its triangles, so a moving table or car is stamped as its shape rather than the box around all of it, or null for a mesh of fewer than 16 triangles, as a box or a slab, which is its one box

record GlowOptions                                       // How far the glow lights reach, which of the carried emitters are written, and where the block carries its count, each setting at a default an engine may leave
GlowOptions();
float Faint { get; init; }                               // The share of a light's own light a surface takes at its reach, past which the light is let go, a 300th by default
bool ReachFloor { get; init; }                           // Whether a light reaches at least as far as a surface takes Faint of what one half the first cascade's probe spacing from it takes, so a lamp's small bulb reaches the floor under it however dim it burns, on by default
bool NearestFirst { get; init; }                         // Whether the Most lights written are those nearest the eye, where by default they are those that send the most about the eye, each one's light times the surface it emits from over its squared distance from the eye
bool LightsAlone { get; init; }                          // Whether the block is the lights alone from its first byte, the places they take and the bits of those kept from the frame before handed apart through GlowPlaces, where by default a head of Head bytes lies ahead of the lights with their count, the box every light's reach lies in and those bits

class GlowLights                                         // The small emissive surfaces, which global illumination carries as lights of their own rather than by the rays that meet them, which of them are lights, and the block the glow kernel reads them from, each light 80 bytes as the kernel's GlowLight reads it
int Most = 64;                                           // How many carried emitters are lights at most, as the glow kernel's MostGlowLights
int KeptVectors = 1;                                     // The uint4 values of a bit a place in the head, saying which places hold the frame before's light, as the glow kernel's GlowKeptVectors
int Bytes = 80;                                          // The bytes of a light, its middle and reach, its three half sides and its light, as the glow kernel's GlowLight
int Head = 48;                                           // The bytes ahead of the lights, the count and the least corner of the box every light's reach lies in, the box's most corner, and a bit a place saying whether it holds the frame before's light, as the glow kernel's GlowLightsHead
int Size = 5168;                                         // The bytes the head and the lights take
bool Carries(Vector3 emission, IReadOnlyList<GlowPart> parts, Matrix4x4 world, float firstCell);  // Whether an instance emitting emission is carried as lights, every part of its mesh carried as Carries carries a box
bool Carries(Vector3 emission, FieldBox box, Matrix4x4 world, float firstCell);  // Whether an instance emitting emission is carried as a light, its box in the world no longer than twice the first cascade's probe spacing
int Write<TMesh, TTag>(Span<byte> bytes, IReadOnlyList<(SceneFieldPlan<TMesh, TTag>.Instance Instance, bool Skinned)> drawn, Vector3 eye, float firstCell, Func<TMesh, FieldBox> boxOf, Func<TMesh, float> shareOf, GlowPlaces? places = null, Func<TMesh, IReadOnlyList<GlowPart>>? partsOf = null, FrameOrigin origin = default, GlowOptions? options = null);
void Place(Span<byte> bytes, FrameOrigin origin, GlowPlaces? places = null);  // The lights Write wrote with their middles and the box about their reach taken against origin, a place no light holds left empty
List<GlowLight> Gather<TMesh, TTag>(IReadOnlyList<(SceneFieldPlan<TMesh, TTag>.Instance Instance, bool Skinned)> drawn, float firstCell, Func<TMesh, FieldBox> boxOf, Func<TMesh, float> shareOf, Func<TMesh, IReadOnlyList<GlowPart>>? partsOf = null, FrameOrigin origin = default);
GlowPart[] PartsOf(Vector3[]? corners, FieldBox box, float share);  // The parts of a mesh, its triangles joined where they share a corner, from its corners three a triangle in its own space, or the mesh whole, box with share, where its triangles are all joined or it has none
float ShareOf(Vector3[]? corners, FieldBox box);         // A mesh's surface over its box's, from its triangles' corners three a triangle in its own space, 1 where it has none
float ShareOf(double area, FieldBox box);                // A mesh's surface over its box's, from the area of its triangles in its own space, 1 where that is not known, 0 or less

record struct GlowPart                                   // A part of an emitter's mesh, the box around its triangles in the mesh's space, its surface over the box's faces it emits from, and which of those faces its triangles lie on
GlowPart(FieldBox Box, float Share, int Faces = 0);
FieldBox Box { get; init; }                              // The box around the part's triangles in the mesh's own space
float Share { get; init; }                               // The part's surface over that of the faces of its box it emits from
int Faces { get; init; }                                 // The faces of its box it emits from, as Faces names them, or 0 for every face

record struct FrameOrigin                                // The place a frame's places are taken against before the GPU sees them, in doubles, so a light or a seen point far from the world's origin stands in numbers as small as its distance from this place, and a float's step there is not the step between neighboring points
FrameOrigin(double X, double Y, double Z);
double X { get; init; }                                  // The origin along x
double Y { get; init; }                                  // The origin along y
double Z { get; init; }                                  // The origin along z
FrameOrigin Zero { get; }                                // The world's own origin, against which every place is as given
Vector3 Against(Vector3 place);                          // The place given less the origin, worked in doubles
Vector3 Against(double x, double y, double z);           // The place given in doubles less the origin, as an engine that keeps its world's places in doubles hands them, so a place far from the world's origin keeps its distance from this one to a float's step there
FrameOrigin Following(double x, double y, double z, double step);  // The origin of a frame whose eye stands at x, y and z in the world, this one along each axis where the eye lies within three quarters of step of it, and the whole multiple of step nearest the eye along each where it lies farther
(int X, int Y, int Z) StepsFrom(FrameOrigin before, double step);  // The whole steps of step this origin lies from the one given along each axis, which the Slang moveSplitOrigin moves the split store's probes by as the origin steps
FrameOrigin AtEye(Vector3 eye);                          // This origin moved by the eye a frame holds, the origin of every place but the eye's that an engine hands the split cascades' passes
Matrix4x4 Against(Matrix4x4 world);                      // A world matrix with its translation taken against the origin, worked in doubles

record struct FieldCells                                 // The cells of a cascade from the first to the last along each axis, both within
FieldCells(int X0, int Y0, int Z0, int X1, int Y1, int Z1);
int X0 { get; init; }                                    // The first cell along x
int Y0 { get; init; }                                    // The first cell along y
int Z0 { get; init; }                                    // The first cell along z
int X1 { get; init; }                                    // The last cell along x
int Y1 { get; init; }                                    // The last cell along y
int Z1 { get; init; }                                    // The last cell along z
int Count { get; }                                       // How many cells
bool Holds(FieldCells other);                            // Whether every cell of other is one of these
FieldCells With(FieldCells other);                       // The cells around these and other

record struct FieldShape                                 // A mesh stamped as a box, from its own space to the world, the box's middle and half extents there, the least scale from there to the world, the mesh's color in linear light, the share of light that passes a unit of its depth, its emission, linear, none where the engine carries the mesh as a glow light, its gloss, and the share of its diffuse light it sends through
int StampFloats = 32;                                    // The floats a shape takes as the stamp reads it, eight groups of four
FieldShape(Matrix4x4 World, Vector3 Center, Vector3 Extents, float Scale, Vector3 Color = default, float LightThrough = 0f, Vector3 Emission = default, Vector3 Gloss = default, float Transmission = 0f);
Matrix4x4 World { get; init; }                           // From the box's own space to the world
Vector3 Center { get; init; }                            // The box's middle in its own space
Vector3 Extents { get; init; }                           // The box's half extents in its own space
float Scale { get; init; }                               // The least scale from its own space to the world
Vector3 Color { get; init; }                             // The mesh's color, linear
float LightThrough { get; init; }                        // The share of light that passes a unit of its depth
Vector3 Emission { get; init; }                          // The mesh's emission, linear
Vector3 Gloss { get; init; }                             // The mesh's perceptual roughness, metallic share and reflectance
float Transmission { get; init; }                        // The share of its diffuse light the mesh sends through to its far side
Matrix4x4 ToOwn { get; }                                 // From the world into its own space, or nothing where its matrix has no inverse
bool Turns(Matrix4x4 world);                             // Whether a matrix has an inverse, which its translation leaves as it is
void WriteStamp(Span<float> into);                       // Writes the shape as the library's stamp reads it (StampShape in rc_field_stamp.slang) into into, StampFloats floats: the three rows of the matrix from the world into its own space, its middle and least scale, its half extents, its color and the share of light that passes a unit of its depth, its emission and the share of its diffuse light it sends through, and its gloss

record struct GlowLight                                  // A light as it is written, the middle of its box, half its side along each of the box's axes, its light, and its surface over that of the faces of its box it emits from
GlowLight(Vector3 Middle, Vector3 X, Vector3 Y, Vector3 Z, Vector3 Glow, float Share, int Faces = 0);
Vector3 Middle { get; init; }                            // The middle of its box, against the origin the lights were gathered against
Vector3 X { get; init; }                                 // Half its box's side along the box's first axis
Vector3 Y { get; init; }                                 // Half its box's side along the box's second axis
Vector3 Z { get; init; }                                 // Half its box's side along the box's third axis
Vector3 Glow { get; init; }                              // Its light, the emission of the meshes it is made of, linear
float Share { get; init; }                               // Its surface over that of the faces of its box it emits from
int Faces { get; init; }                                 // The faces of its box it emits from, or 0 for every face
Vector3 Key { get; init; }                               // Its middle in world numbers, in floats, worked from the world matrices as they are, which the lights are known by from frame to frame (GlowPlaces), ranked by and written with, the same wherever the frame's origin stands, where Middle takes a place against the origin the lights were gathered against

class GlowPlaces                                         // The place each glow light is written in, kept from frame to frame
GlowPlaces();
ReadOnlySpan<uint> Kept { get; }                         // The places whose light is the one the frame before had there, a bit a place, the first 32 in the first uint, as the head holds them
int Count { get; }                                       // How many places the lights the last frame wrote take, up to the last taken, as the head's count holds it, and where the count is given when the block carries the lights alone
void Move(double x, double y, double z);                 // Knows every light by its middle moved by a whole step the program moved its world by, worked in doubles, so each light keeps its place through the move
void Forget();                                           // Lets every place go, for a frame that writes no glow light

record struct SweepShape                                 // The shape of the light volume swept through the field's cells (rc_sweep.slang) and the sizes of the buffers an engine binds for it, all of uints
int Block = 8;                                           // The cells along each side of a block, as the Slang SweepBlock
int Set = 24;                                            // The ways a cascade carries light along in one turn, as the Slang SweepSet
SweepShape(int Size, int Cascades, int Ways);
int Cascades { get; init; }                              // The cascades, each one's cells twice as wide as the one before's
int Size { get; }                                        // The cells along each side of a cascade, a power of two of at least a block, at which the cells' places in the world are wrapped
int Ways { get; }                                        // The ways light is carried along, 24 or 96
int Sets { get; }                                        // The sets of the ways, one after another in a cascade's turns
int Side { get; }                                        // The blocks along each side of a cascade
int Waves { get; }                                       // The waves a turn is swept in, a dispatch of Side groups along x and y and Deep along z for each, with a barrier on the light the blocks pass on between one and the next
int Cells { get; }                                       // The volume's cells, a uint each for the steps stopped
int Sent { get; }                                        // The uints of the light the surfaces send, one a cell along each set
int Taken { get; }                                       // The uints of the light the cells took along each set, two toward each of the six axes
int Total { get; }                                       // The uints of the light the cells took along every way, one toward each of the six axes, which a pixel reads
int Passed { get; }                                      // The uints of the light blocks pass on, a face's cells on three axes along each way of a set for the two cascades a turn works, with what each cascade but the coarsest takes at its edge along every way after them
long Bytes { get; }                                      // The bytes of the volume's buffers, the last of them a uint a cascade for the turn in which the light its surfaces send last moved
int Deep(uint turn, int round);                          // The groups along z of a turn's dispatches, the blocks of the cascades that have the turn

record SplitStoreShape                                   // The shape of the split cascades' store, which an engine hands its passes as the Slang SplitStore and lays out its buffers by, each setting at a default an engine may leave
int BaseWays = 32;                                       // The ways of a probe of the finest cascade, as the Slang SplitBaseWays
int AgeBins = 32;                                        // The bins each cascade's probes are counted in by how many frames ago each was asked for, and the finest cascade's probes holding a seed apart, as the Slang SplitAgeBins
int EntryUints = 12;                                     // The uints of an entry of a pool, as the Slang SplitEntryUints, which says what each holds
int SumUints = 4;                                        // The uints of each probe's way in each half of the sums, as the Slang SplitSumUints, the light's half holding its light in red, green and blue and the share that left the world, and the rays' half the share let through past its interval, its count of rays, the mean of the squares of the light its frames brought, with the sum of its frames past its light in that uint's low 8 bits, and the share that left the world its kept light holds, as a float, which the merge reads beside the light
int AskUints = 5;                                        // The uints of the ask each slot of the table keeps beside it for a seed the hits ask for at a frame, the place and normal of one of those hits in four parts and the count of the hits that asked for it, as the Slang SplitAskUints
int SeedBins = 256;                                      // The bins the seeds asked for at a frame are counted in by the level of the hits asking for each and within it by their order, an eighth of the bins to each level, as the Slang SplitSeedBins, so the finest pool takes the first of them whatever order a device runs the threads in
int SeenBins = 256;                                      // The bins the seen points' probes the store holds none of at a frame are counted in by their distance from the eye's in the finest cells, as the Slang SplitSeenBins, so a pool too small for them all takes the nearest whatever order a device runs the threads in
long BindingBytes = 134217728;                           // The most bytes a storage binding holds on the least device, 2^27, as many as the Slang SplitBindingLights float4 take, which each part of the store an engine binds holds within (LightCut)
int FacingSide = 6;                                      // The normals along each side of each half's square, laid out on the sphere as a probe's ways are, that a probe of the finest cascade keeps its light facing, as the Slang SplitFacingSide
int Facings = 72;                                        // The normals a probe of the finest cascade keeps its light facing, a square of FacingSide a side for each half of the sphere, as the Slang SplitFacings
int GatherSide = 8;                                      // The texels along each side of each half's square, laid out on the sphere as a probe's ways are, whose corners are the normals a probe of the finest cascade keeps its light facing for the gather, as the Slang SplitGatherSide
int GatherFacings = 130;                                 // The normals a probe of the finest cascade keeps its light facing for the gather, the corners of the texels of a square of GatherSide a side for each half of the sphere, those on the circle between the halves held once, as the Slang SplitGatherFacings
int FacingProbes = 16;                                   // The entries of the finest pool, one after another, a thread of keepSplitFacings keeps the light facing its two normals for, each way's cosines taken once for all of them, as the Slang SplitFacingProbes
SplitStoreShape();
int Slots { get; init; }                                 // The entries of the finest cascade's pool, a power of two at least as large as the coarsest cascade's ways over the finest's, 16384 by default
float Spacing { get; init; }                             // The spacing of the finest cascade's probes in the engine's world unit, 0.25 by default
int Cascades { get; init; }                              // The count of cascades, each spaced twice the one below on a grid fixed in the world, with four times its ways and an interval four times as long, from 1 to 8, 6 by default, whose coarsest interval ends 546 of the engine's units from a ray's start at the default spacing
int PoolSide { get; }                                    // The probes along a side of the square of the finest cascade's probes the slots cover, the fewest whose square holds them, as the Slang splitPoolSide, which an engine hands the passes in a dispatch's constants with the pools' firsts (PoolFirst) as the Slang SplitStore's side
int Entries { get; }                                     // The entries of every pool
double OriginStep { get; }                               // The step a frame's origin moves by along an axis, 512 of the coarsest cascade's spacings, 4,096 of the engine's units at the default shape, whose whole multiples the origin an engine hands the passes' eye against takes, as Following gives it, every other place being handed against the eye (AtEye)
int LightCut { get; }                                    // The cascade at which an engine on the least device cuts the probes' own light, each half of the sums and the coarse cascades' merged light into two bindings each, as the Slang splitLightCut, the least from the third whose own light with every cascade's above it holds within BindingBytes, and no further than the coarsest
int FacingThreads { get; }                               // The threads an engine dispatches keepSplitFacings over once a frame after mergeSplitCascade at the finest and before gatherSurface and the next frame's trace, one for each two of Facings and of GatherFacings normals of each block of FacingProbes entries of the finest pool
int FinestMergedLights { get; }                          // The float4 of the finest cascade's merged light, MergedSlots a probe of its pool, which lies first past OwnLights, ending where the Slang splitMergedFirst at the second cascade does, and which an engine on the least device binds as a buffer of its own
int CoarseMergedLights { get; }                          // The float4 of the coarse cascades' merged light, laid out as their own light is, which lies past FinestMergedLights and which an engine on the least device binds as a buffer of its own
int MergedLights { get; }                                // The float4 of the light merged from above, the finest's (FinestMergedLights) and the coarse cascades' (CoarseMergedLights) after it
int OwnLights { get; }                                   // The float4 of every cascade's own light, which an engine dispatches keepSplitLight over, a thread each, the first part of Lights
int TableSlots { get; }                                  // The slots of the table, eight for each of the finest pool's entries, which an engine dispatches clearSplitTable, countSeedAsks and takeSeedAsks over, a thread each
int Uints { get; }                                       // The uints the store lays out, its counts, the ages' counts of both parities, its table, the asks beside it, AskUints a slot, the counts of the seeds asked for by their order, its pools, its free lists, the sights each way of the finest keeps over its frames, one along each of the four ways of cascade 1 within it, four uints a way of CascadeLights of the finest, the marks of the light a change moved, three frames and two bits a way of OwnLights, a bit a way for those that merge at the frame, and the sums of how far the light of the ways taking frames alone moved, eight uints for each of at most eight cascades in each of three frames, which the engine's buffer of uints holds
int Sums { get; }                                        // The uints of each half of the sums the seen points' rays add to each way of the probes' own light, SumUints a way, as the Slang splitSums, which the engine keeps in two buffers of uints of its own, the light's sums and the rays'
int Lights { get; }                                      // The float4 of light the store lays out, its probes' own light and past it the light merged from above (MergedLights), which the engine's buffers of light hold
long Bytes { get; }                                      // The bytes the store's buffers take, four a uint of Uints and of each half of Sums and sixteen a float4 of Lights, which an engine reads its memory by
int PoolProbes(int cascade);                             // The entries of a cascade's pool, as the Slang splitPoolProbes, the slots for the finest, for the second to the sixth cascade a share of the square of its spacing's probes across the square of the finest's probes the slots cover, the fewest a side whose square holds them, with six rows more along each edge, and for the seventh and eighth twice that square with a row more along each edge, no more than the slots
int PoolFirst(int cascade);                              // The first entry of a cascade's pool, as the Slang splitPoolFirst, the entries of the pools below it, Entries at the count of cascades and past it, which an engine hands the passes for the second to the fifth cascade as the Slang SplitStore's low and for the sixth to the ninth as its high
int CascadeLights(int cascade);                          // The float4 of a cascade's own light, a way of each entry of its pool, which an engine dispatches mergeSplitCascade over for that cascade, a thread each
int LightFirst(int cascade);                             // The first float4 of a cascade's own light, as the Slang splitLightFirst, the own light of every cascade below it, OwnLights at the count of cascades
int MergedFirst(int cascade);                            // The first float4 of a cascade's merged light past OwnLights, as the Slang splitMergedFirst, the merged light of every cascade below it, FinestMergedLights at the second cascade and MergedLights at the count of cascades
int MergedWays(int cascade);                             // The ways of a probe of a cascade's merged light, as the Slang splitMergedWays, the second cascade's at the finest and its own at each cascade above
int MergedSlots(int cascade);                            // The float4 a probe of a cascade's merged light holds, as the Slang splitMergedSlots, its merged ways (MergedWays) and at the finest past them the mean of the four within each of its own ways, past those its light facing each of Facings normals and past those its light facing each of GatherFacings normals, 362 there and its merged ways above
int Refused(ReadOnlySpan<uint> uints, int cascade);      // The probes of a cascade asked for in a frame that its pool had no free entry for, read from the store's uints after the frame's last pass and before the next frame's first, for a cascade above the finest the takes asked of its pool past the entries it freed at the frame's start, and for the finest the probes of the seen points its room could not hold

enum ProbeLayout                                         // Which probes light the surfaces the eye sees, the dense levels by default, which an engine keeps until the split cascades read its scenes nearer their trace
Dense = 0,                                               // Levels of probes on a grid about the eye, every probe of each level standing whether a surface is near it or not, gathered through the levels an engine hands as IGatherLevels
Split = 1,                                               // The split cascades' probes, kept only near the surfaces the eye sees in a store laid out by SplitStoreShape, gathered through gatherSurface of rc_split

record VoxelStoreShape                                   // The shape of the store of filled voxels, by which an engine lays out the store's buffers and those its fill works in, each pool at a default an engine may leave
int RegionCells = 64;                                    // The cells a side of a region, as the Slang VoxelRegionCells
int ThingSide = 128;                                     // The cells a side of a thing's box at each of its widths, as the Slang VoxelThingSide
int ThingRegions = 8;                                    // The regions of a thing's box, as the Slang VoxelThingRegions
int BatchWidths = 64;                                    // The most widths a batch of things fills
int BrickCells = 8;                                      // The cells a side of a brick, as the Slang VoxelBrickCells
int BlockUints = 528;                                    // The uints of a region's block, as the Slang VoxelBlockUints
int BrickUints = 37;                                     // The uints of a brick, as the Slang VoxelBrickUints
int RecordUints = 2;                                     // The uints of a record, as the Slang VoxelRecordUints
int HeldUints = 33;                                      // The uints the store keeps of each entry's pages, as the Slang HeldUints
int CutUints = 12;                                       // The uints of a triangle that reaches a brick, as the Slang CutUints
int PairUints = 3;                                       // The uints of a triangle in a brick, as the Slang PairUints
int PieceUints = 5;                                      // The uints of a triangle in a cell, as the Slang PieceUints
int CellUints = 32;                                      // The uints of a filled cell while a batch works on it, as the Slang CellUints
int FullUints = 284;                                     // The uints of a cell of more than two ways, as the Slang FullUints
int ListUints = 2;                                       // The uints of a filled brick in the batch's list, as the Slang ListUints
int PageBricks = 16;                                     // The bricks of a page, as the Slang PageBricks
int PageRecords = 256;                                   // The records of a page, as the Slang PageRecords
int MostGroups = 65535;                                  // The groups a dispatch holds along an axis on the least device, which bounds the pools whose passes run in groups of 64 threads
VoxelStoreShape();
int Levels { get; init; }                                // The count of levels, 7 by default
int Side { get; init; }                                  // The cells a side of each level's box, a multiple of RegionCells, 512 by default
float Finest { get; init; }                              // The width of the finest level's cells in the engine's world unit, a sixteenth by default
int SpareEntries { get; init; }                          // The entries for regions kept beside the levels' own, 0 by default
int ThingWidths { get; init; }                           // The widths of cells there is room for of all things that move together, 0 by default
int Blocks { get; init; }                                // The regions that hold a face the store has room for, a multiple of 32, 1024 by default
int BrickPages { get; init; }                            // The pages of PageBricks bricks, a multiple of 32, 16384 by default
int RecordPages { get; init; }                           // The pages of PageRecords records, a multiple of 32, 40960 by default
int Regions { get; init; }                               // The regions a batch fills at most, 512 by default
int Cuts { get; init; }                                  // The triangles of a batch that reach a brick it fills, 2,200,000 by default
int Pairs { get; init; }                                 // The bricks each of a batch's triangles touches, summed over them, 2,400,000 by default
int Pieces { get; init; }                                // The cells each of a batch's triangles touches, summed over them, 2,600,000 by default
int Cells { get; init; }                                 // The cells a batch fills, 655,360 by default
int Fulls { get; init; }                                 // The cells of a batch whose faces take more than two ways, 32,768 by default
int LevelRegions { get; }                                // The regions of a level
int Entries { get; }                                     // The entries of the store, a uint each, the levels' regions, past them the spare ones and then those of what moves
int PageUints { get; }                                   // The uints of the buffer that says which pages are taken, a bit a page
IReadOnlyDictionary<string, long> Bytes { get; }         // The bytes of each of the store's buffers and of those its fill works in, by the name the passes give it
string? Fault { get; }                                   // Why the shape cannot be laid out, or null where it can
int ThingEntry(int width);                               // The first entry of one of the widths kept for what moves
float CellOf(int level);                                 // The width of a level's cells, the finest at 0

class VoxelBatch                                         // A batch of the voxel store's fill, the regions it fills at any of the store's levels and the triangles that may reach them, laid out as the uints the passes read, with the dispatches that run it
int LevelAt = 16;                                        // The uint of a batch its levels' rows start at, as the Slang BatchLevelAt
int LevelUints = 12;                                     // The uints of a level's row, as the Slang LevelUints
int RegionUints = 48;                                    // The uints of a region's row, as the Slang RegionUints
int RefusedAt = 5;                                       // The uint of a region's row that says which pools refused it, as the Slang RegionRefused
int TouchedUints = 16;                                   // The uints that keep which bricks of a region a batch's triangles touch, a bit a brick, as the Slang TouchedUints
int CountUints = 28;                                     // The uints of the counts, four for each kind a pass goes over
int ChunkTriangles = 64;                                 // The triangles of a chunk, one group of Cut
VoxelBatch(VoxelStoreShape shape, bool things = false);
VoxelStoreShape Shape { get; }                           // The shape of the store the batch fills
bool OfThings { get; }                                   // Whether the batch fills things and not the store's levels
int Side { get; }                                        // The cells a side of each box the batch fills
int LevelRegions { get; }                                // The regions of each box the batch fills
int LevelCount { get; }                                  // The levels the batch names
int RegionCount { get; }                                 // The regions the batch fills
int ChunkCount { get; }                                  // The chunks of triangles the batch goes over
int AddLevel(float cell, Vector3 corner, int top, bool solid = false, (int X, int Y, int Z) innerFrom = default, (int X, int Y, int Z) innerTo = default);  // Names a level to the batch and gives its row, by which its regions and triangles are added
int AddRegion(int level, int place, int eighths = 255, bool anew = true, int? entry = null);  // Asks for a region of a level and gives its row, by which Refused names it
void AddTriangles(int level, int copy, int first, int triangles, int copies = 1);  // Adds the triangles of one copy of a mesh or of several in a row, which the batch cuts by the cells of a level
uint[] Uints();                                          // The batch's own uints, what it fills, the pools' sizes and a row for each level
uint[] Entries();                                        // For each region of each level the batch names, its row in the batch and the eighths asked for, or 0
uint[] Regions();                                        // The regions' rows, which the passes write to and an engine reads back for Refused
uint[] Chunks();                                         // The groups of triangles the batch goes over
uint[] Counts();                                         // The counts as a batch starts, none of each kind and one group along y and z, which a device takes a dispatch's size from
IReadOnlyList<VoxelStep> Steps();                        // The dispatches of the batch in their order, none for a batch that names no level, and for one that fills no region the count of empty regions alone
IReadOnlyList<(int Region, VoxelRefusal By)> Refused(ReadOnlySpan<uint> regions);  // The regions a batch had no room for, by their rows, and the pools that refused them, from the regions' rows read back after it

record struct VoxelStep                                  // A dispatch of a batch
VoxelStep(VoxelPass Pass, int Groups, int CountsAt);
VoxelPass Pass { get; init; }                            // The pass it runs
int Groups { get; init; }                                // The groups it runs, or 0 where a device takes them from the counts
int CountsAt { get; init; }                              // The byte of the counts' buffer the groups along each axis stand from, for a dispatch whose size the passes before it counted, or -1 where Groups says it

enum VoxelPass                                           // A pass of the voxel store's fill, each named by the Slang function an engine's kernel calls, in the order they run in
Cut = 0,                                                 // cutVoxelTriangles, over the batch's chunks of 64 triangles, a group a chunk
Open = 1,                                                // openVoxelRegions, one thread
Lay = 2,                                                 // layVoxelSlots, over the bricks of each region, 8 groups a region
Mark = 3,                                                // markVoxelCells, over the triangles in each brick
Rank = 4,                                                // rankVoxelCells, over the bricks
Wipe = 5,                                                // wipeVoxelCells, over the cells
Split = 6,                                               // splitVoxelPieces, over the triangles in each brick
TurnFirst = 7,                                           // turnVoxelFirst, over the pieces
JoinFirst = 8,                                           // joinVoxelFirst, over the pieces
TurnSecond = 9,                                          // turnVoxelSecond, over the pieces
JoinSecond = 10,                                         // joinVoxelSecond, over the pieces
Settle = 11,                                             // settleVoxelCells, over the cells
Pick = 12,                                               // pickVoxelPieces, over the pieces
Shut = 13,                                               // shutVoxelParts, over the pieces of full cells
Close = 14,                                              // closeVoxelCells, over the full cells
Seat = 15,                                               // seatVoxelRegions, one thread
Share = 16,                                              // shareVoxelRecords, over the bricks
Write = 17,                                              // writeVoxelRecords, over the cells
Leap = 18,                                               // leapVoxelRegions, over the regions of each level the batch names

enum VoxelRefusal                                        // The pools that refused a region room in a batch, read from the region's row after the batch
None = 0,                                                // The region was filled
Cuts = 1,                                                // Cuts
Pairs = 2,                                               // Pairs
Cells = 4,                                               // Cells
Pieces = 8,                                              // Pieces
Fulls = 16,                                              // Fulls
Blocks = 32,                                             // Blocks
Bricks = 64,                                             // BrickPages
Records = 128,                                           // RecordPages

class VoxelCopies                                        // What moves in the voxel store, the things an engine fills once in a space of their own and their copies, each a matrix, laid out as the buffer the walk reads
VoxelCopies(VoxelStoreShape store, VoxelCopyShape shape);  // Keeps things and copies beside a store's levels
VoxelStoreShape Store { get; }                           // The store's shape
VoxelCopyShape Shape { get; }                            // The buffer's sizes
float Wider { get; init; }                               // How many times as wide as the still store's a copy's cells may be, 1 by default
ReadOnlySpan<uint> Frame { get; }                        // What a frame uploads to the start of the buffer after Stand, the grids' places and the copies up to the highest number
ReadOnlySpan<uint> Things { get; }                       // The things' rows, uploaded at ThingsAt once a thing is added
int Standing { get; }                                    // The copies that stand in a grid since the last Stand
int EmptyGroups { get; }                                 // The groups of 64 threads of emptyVoxelGrids, none in a frame in which no copy stands
int StandGroups { get; }                                 // The groups of 64 threads of standVoxelCopies, none in a frame in which no copy stands
int? AddThing(Vector3 low, Vector3 high, float? cell = null, int widths = 5);  // Adds a thing by the box about its faces and gives its number, or null where the buffer has no room for a thing or the store none for its widths
(int First, int Count) Fill(VoxelBatch batch, int thing);  // Names a thing's widths and the regions its faces lie in to a batch of things, and gives the first of its levels' rows and their count, for each of which the engine adds the thing's triangles in the thing's own space
void RemoveThing(int thing);                             // Lets a thing go that has no copy left
int? AddCopy(int thing, in Matrix4x4 world);             // Adds a copy of a thing by the matrix that takes the thing to the world, and gives its number, or null where the buffer has no room for one
void MoveCopy(int copy, in Matrix4x4 world);             // Moves a copy to where a matrix takes its thing
void Tell(VoxelLightChanges changes);                    // Names to the light the boxes of the copies that came, that went and that went on, called once a frame after they moved and before Next
void RemoveCopy(int copy);                               // Takes a copy away
int Stand(Vector3 eye, IReadOnlyList<Vector3> corners);  // Lays out a frame, the grids about the eye, and for each copy the cells it stands in and the width its rays read it at, and gives the count of copies that stand in no grid

record VoxelCopyShape                                    // The sizes of the one buffer that holds what moves in the voxel store, the copies' matrices, the things they are copies of and the grids that say which copies stand where, as the Slang VoxelCopyShape
int MostCopies = 16384;                                  // The most copies, since an entry keeps a copy's number in 14 bits
int MostWidths = 5;                                      // The most widths a thing is held at
int Grids = 3;                                           // The grids about the eye, as the Slang VoxelGrids
int GridSide = 64;                                       // The cells a side of a grid, as the Slang VoxelGridSide
VoxelCopyShape();
int Copies { get; init; }                                // The copies there is room for, 4,096 by default and MostCopies at most
int Things { get; init; }                                // The things there is room for, 1,024 by default
int Entries { get; init; }                               // The cells of the grids the copies of a frame stand in, summed over them, 65,536 by default
int ThingsAt { get; }                                    // The uint of the buffer the things' rows start at, behind the copies'
int Uints { get; }                                       // The uints of the buffer
int EmptyThreads { get; }                                // The threads that empty the grids before the copies of a frame are written into them
string? Fault { get; }                                   // Why the shape cannot be laid out, or null where it can

record VoxelLightShape                                   // The sizes of the light kept in the voxel store's cells, of its pool and of a frame's lists, as rc_voxel_light.slang lays them out, with the dispatches of a frame
int CellUints = 8;                                       // The uints of a cell, as the Slang CellUints
int ViewLinks = 64;                                      // The links a cell the pixels read has room for, as the Slang ViewLinks
int EndLinks = 16;                                       // The links an end has room for, as the Slang EndLinks
int Lamps = 256;                                         // The most lamps whose light the bounces take, as the Slang VoxelLamps
int LampBytes = 8192;                                    // The bytes of the lamps' table that WriteLamps fills, two rows of four floats a lamp
int MostLevels = 7;                                      // The most levels of a store the light is kept in, since a cell's key holds its level in 3 bits and the last of their values is kept for the cells on what moves
int LookClaims = 384;                                    // The uints a group of the pixels' pass shares as atomics, as the Slang VoxelLookClaims
int LookNotes = 1856;                                    // The uints a group of the pixels' pass shares beside them, as the Slang VoxelLookNotes
VoxelLightShape();
int ViewCells { get; init; }                             // The cells the pixels read, 98,304 by default
int EndCells { get; init; }                              // The cells the links end in, 196,608 by default
int Rays { get; init; }                                  // The most rays a frame sends, 32,768 by default, in the frames after the eye jumped
int Asks { get; init; }                                  // The most cells a frame's pixels ask for, 65,536 by default, an even count no less than Rays
int TableSlots { get; }                                  // The slots of the table that finds a cell, the least power of two that leaves half of them free with the pool full
IReadOnlyDictionary<string, long> Bytes { get; }         // The bytes of each buffer, by the name the passes give it
string? Fault { get; }                                   // Why the shape cannot be laid out, or null where it can
IReadOnlyList<VoxelLightStep> Steps(int width, int height, VoxelLightTurn? turn = null);  // The dispatches of a frame in order, for a picture of a width and a height, with the turn Next gives for the frame, if any
void Steps(List<VoxelLightStep> steps, int width, int height, VoxelLightTurn? turn = null);  // Fills a list with the dispatches of a frame, for an engine that keeps one so that a frame allocates nothing

record VoxelLightSettings                                // The settings of the light kept in the voxel store's cells, which an engine writes into the Slang VoxelLightFrame, each at the default the module's tests read it at
VoxelLightSettings();
float CellPixels { get; init; }                          // How many pixels wide a cell the pixels read is at least, 8 by default, by the pixels of a picture 720 lines tall, so a taller picture keeps the same cells
float EndPixels { get; init; }                           // How many of those pixels wide an end is at least, 16 by default
float Band { get; init; }                                // The part of a level's reach over which a pixel mixes in the next level's light, 0.2 by default
float Kept { get; init; }                                // The part of the ends' pool kept for the links of the cells the pixels read, 0.25 by default
float Noises { get; init; }                              // How many times what chance explains two cells beside one another may differ and still mix, 2 by default
int JumpAsks { get; init; }                              // The asks of a frame past which the eye counts as having jumped, 16,384 by default
int JumpFrames { get; init; }                            // The frames after a jump that send all of Rays, 8 by default
int MovingRays { get; init; }                            // The most rays a frame sends again while copies go on and nothing else changes, 32,768 by default

enum VoxelLightPass                                      // The passes of the light kept in the voxel store's cells, in the order of a frame, each a function of rc_voxel_light.slang
Turn = 0,                                                // turnVoxelLight, one thread
Claim = 1,                                               // claimVoxelLights, over the round's asks
Make = 2,                                                // makeVoxelLights, over the round's asks
Tie = 3,                                                 // tieVoxelLights, over the round's asks
Renew = 4,                                               // renewVoxelLights, in the frames of a VoxelLightTurn alone, over the ends in its first and, where the store changed, over the ends in its second and half of the view's cells in each of its last two
Want = 5,                                                // wantVoxelLinks, over the pool
Cut = 6,                                                 // cutVoxelLinks, one thread
Send = 7,                                                // sendVoxelLinks, over the pool
Choose = 8,                                              // chooseVoxelLamps, over the asks of the lights
Cast = 9,                                                // castVoxelLinks, over the frame's rays
Take = 10,                                               // takeVoxelAsks, over the asks of the lights
Shade = 11,                                              // shadeVoxelEnds, over the places the lamps are asked from
ListEnds = 12,                                           // listVoxelEnds, over the ends
LightEnds = 13,                                          // lightVoxelEnds with second false, over the ends listed
LightEndsAgain = 14,                                     // lightVoxelEnds with second true, over the ends listed
ListViews = 15,                                          // listVoxelViews, over the view's cells
Gather = 16,                                             // gatherVoxelViews, over the view's cells listed
Pick = 17,                                               // pickVoxelViews, over the view's cells
MixWide = 18,                                            // mixVoxelViews with fine false, over the wide cells picked
MixFine = 19,                                            // mixVoxelViews with fine true, over the fine cells picked
Pixels = 20,                                             // clearVoxelLooks, noteVoxelPixel, loadVoxelLooks and lightVoxelPixel with a barrier on the group's memory after each, over the picture in groups of 8 by 8 pixels
Sweep = 21,                                              // sweepVoxelLights, over a fourth of the pool and the table

record struct VoxelLightStep                             // A dispatch of a frame of the light
VoxelLightStep(VoxelLightPass Pass, int GroupsX, int GroupsY);
VoxelLightPass Pass { get; init; }                       // The pass it runs
int GroupsX { get; init; }                               // The groups along x
int GroupsY { get; init; }                               // The groups along y, 1 but for the picture's

record struct VoxelLamp                                  // A lamp whose light the bounces take, a point that shines alike to all sides
VoxelLamp(Vector3 Place, Vector3 Light, float Size = 0f, float Most = 0f);
Vector3 Place { get; init; }                             // Its place in the world
Vector3 Light { get; init; }                             // Its light in this frame, what a face of a unit's area a unit off takes of it where it faces the lamp
float Size { get; init; }                                // How far about its place the faces of the store are its own and stop none of its light, 0 for a lamp that has none
float Most { get; init; }                                // The greatest part of a color its light may come to, by which the cells choose the lamps they ask, or 0 for that of Light as the lamp comes

class VoxelLightChanges                                  // Gathers what changed in the voxel store and among the lights into turns of four frames, by which the light in the store's cells sends the rays again that the change touches and no others
int MostBoxes = 8;                                       // The most boxes of a turn, as the Slang VoxelLightBoxes
int Frames = 4;                                          // The frames of a turn
VoxelLightChanges(VoxelStoreShape store);
int LampCount { get; }                                   // One more than the index of the last lamp that stands, for the Slang VoxelLightFrame.lamps
float SunStep { get; init; }                             // How far the sun turns before its shadows are asked for again, in degrees, 0.5 by default, its own width
float LampStep { get; init; }                            // How far a lamp goes before its shadows are asked for again, a finest cell of the store by default
bool Starts { get; }                                     // Whether the next call of Next may start a turn, which takes all that was named before it
void Add(Vector3 low, Vector3 high);                     // Names a box in which the store changed
VoxelLightTurn? Next(IReadOnlyList<Vector3> corners, Vector3? sunWay, IReadOnlyList<VoxelLamp?> lamps);  // The turn a frame is part of, or null where nothing changed, called once a frame before the light's passes with the corner of each level's box, the way to the sun and the lamps, null for one that does not stand
void WriteLamps(Span<byte> table);                       // Writes the lamps' table as the last call of Next found them, two rows of four floats each, which the Slang voxelLampOf reads

record struct VoxelLightTurn                             // One of the four frames in which the light looks for the links a change crosses and the ends whose lights it moved, as the Slang VoxelLightTurn
VoxelLightTurn(int Part, IReadOnlyList<VoxelLightBox> Boxes, bool Sun, bool SunBack, bool Lamps, bool Opens, bool Moves);
int Part { get; init; }                                  // Which of the turn's frames it is, from 0
IReadOnlyList<VoxelLightBox> Boxes { get; init; }        // What changed in the store, MostBoxes at most, in a list that is filled anew by the next call of Next
bool Sun { get; init; }                                  // Whether the sun moved or came
bool SunBack { get; init; }                              // Whether the sun came back to where it stood, for which the ends alone ask that took a place while it was gone
bool Lamps { get; init; }                                // Whether a lamp did either, which WriteLamps says of each
bool Opens { get; init; }                                // Whether more changed than in the turn that ran in the frame before, if one did, so the frames after it send all the rays
bool Moves { get; init; }                                // Whether nothing changed but the places of copies that stood before
VoxelLightBox About { get; }                             // The box about all Boxes with the widest of their margins, as the Slang IVoxelLightBoxes gives it

record struct VoxelLightBox                              // A box of the world in which a walk through the store reads something else than before, as the Slang VoxelLightBox
uint Several = 4294967295;                               // The Copy of a box in which several copies went on, as the Slang VoxelLightSeveral
VoxelLightBox(Vector3 Low, Vector3 High, float Margin, uint Copy = 0);
Vector3 Low { get; init; }                               // Its corner toward the lower end of each axis
Vector3 High { get; init; }                              // Its corner toward the upper end of each axis
float Margin { get; init; }                              // How much wider on each side a link's way is held against it
uint Copy { get; init; }                                 // One more than the number of the copy that went on in it and changed nothing else, or Several, and 0 for a change of the store and a copy that came or went
```
