using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary> The split cascades' store run on the CPU over the frames of a walk, read as which
/// probes it keeps, where they stand, whether a probe keeps its entry while the eye moves, which go
/// first when a pool fills, and how a point takes the same light from wherever the eye stands.
/// </summary>
public sealed class SplitStoreTests(ITestOutputHelper output)
{
    // A store the tests can run in a moment, the finest cascade's probes half a unit apart.
    private static readonly SplitStoreShape Shape = new() { Slots = 4096, Spacing = 0.5f, Cascades = 4 };

    // A store's buffers kept from frame to frame and the passes of a frame run over them, its rays
    // traced among boxes, each its low corner and its light then its high corner, in a world's cube
    // 128 a side about its middle under a sky of 1, one box out past the world where none is given.
    // Each seen point sends one ray a frame unless the frames within which a probe is fresh are
    // given.
    private sealed class Store(SplitStoreShape shape, float[]? boxes = null)
    {
        public readonly uint[] Uints = new uint[shape.Uints];
        public readonly uint[] LightSums = new uint[shape.Sums];
        public readonly uint[] RaySums = new uint[shape.Sums];
        public readonly float[] Light = new float[4 * shape.Lights];
        private readonly float[] setup = new float[41];
        public readonly float[] Boxes = boxes is { Length: > 0 } ? boxes : [1000, 1000, 1000, 0, 1001, 1001, 1001, 0];

        // The corner each seen point's ask keeps for the frame's trace (IVisiblePoints'
        // keepProbeCorner), a uint a point, grown to the points a pass is handed and kept between
        // passes, so the trace reads what the ask of its frame kept.
        private uint[] corners = new uint[1];

        // Where the test's room stands in the store's frame, the store's origin where none is
        // given. The eye, the points, the boxes and the box changed are given about the room, and
        // the world's cube stands about the room's middle.
        public (double X, double Y, double Z) Room { get; init; }

        public float[] Run(int pass, Vector3 eye, uint frame, float[] points, int threads, int cascade = 0)
        {
            var count = points.Length / 8;
            // The eye taken against the store's origin, and every other place against the eye as
            // the frame holds it, worked in doubles as an engine hands them (FrameOrigin.AtEye).
            var origin = new FrameOrigin(-Room.X, -Room.Y, -Room.Z);
            var seen = origin.Against(eye.X, eye.Y, eye.Z);
            var against = origin.AtEye(seen);
            (setup[0], setup[1], setup[2], setup[3], setup[4]) = (pass, seen.X, seen.Y, seen.Z, frame);
            Shaped(setup, shape);
            (setup[11], setup[12], setup[13], setup[14], setup[15], setup[16], setup[17]) = (cascade, count, Boxes.Length / 8, 64, 1, FreshFrames, AgreeSpread);
            var middle = against.Against(0, 0, 0);
            (setup[37], setup[38], setup[39], setup[40]) = (middle.X, middle.Y, middle.Z, Barred ? 2 : Weak ? 1 : 0);
            var (low, high) = Change is { } box ? (against.Against(box.Low.X, box.Low.Y, box.Low.Z), against.Against(box.High.X, box.High.Y, box.High.Z))
                : (Vector3.Zero, Vector3.Zero);
            (setup[18], setup[19], setup[20], setup[21], setup[22], setup[23], setup[24]) = (Change is null ? 0 : 1, low.X, low.Y, low.Z, high.X, high.Y, high.Z);
            var taken = new float[4 * Math.Max(Math.Max(2 * shape.Cascades * count, shape.Entries), Math.Max(160, threads))];
            if (corners.Length < count)
                Array.Resize(ref corners, count);
            CpuKernel.Run("split_store_cpu.slang", ((uint)(threads + 63) / 64, 1, 1), setup, points.Length == 0 ? new float[8] : AgainstEye.Places(points, against, false),
                Uints, LightSums, RaySums, Light, taken, AgainstEye.Places(Boxes, against, true), corners);
            return taken;
        }

        // A frame's passes, the table emptied, the probes kept refilled in it, the seen points'
        // probes asked for and each cascade's asked for from the one below, and where rays is set
        // the seen points' rays traced into them, their sums kept and merged where keep is set.
        public void Frame(Vector3 eye, uint frame, float[] points, bool rays = false, bool keep = true)
        {
            Run(0, eye, frame, points, shape.TableSlots);
            Run(1, eye, frame, points, shape.Entries);
            Run(2, eye, frame, points, points.Length / 8);
            Run(29, eye, frame, points, points.Length / 8);
            for (int c = 0; c + 1 < shape.Cascades; c++)
                Run(3, eye, frame, points, shape.PoolProbes(c), c);
            if (rays)
                Run(9, eye, frame, points, points.Length / 8);
            if (rays && keep)
            {
                Keep(eye, frame);
                Merge(eye, frame);
            }
        }

        // Marks every way as one whose own light the frame kept anew (splitStirredAt), as a test
        // that lays the light by hand does, since a way with no news keeps what it merged.
        public void Stir() => Uints.AsSpan(Uints.Length - SettleUints - (shape.OwnLights + 31) / 32, (shape.OwnLights + 31) / 32).Fill(uint.MaxValue);

        // Merges each cascade's ways from the coarsest down and keeps the finest's light facing
        // the facing normals and the gather normals (keepSplitFacings), which a hit and the
        // gather read, as an engine dispatches it after the merge into the finest.
        public void Merge(Vector3 eye, uint frame)
        {
            for (int c = shape.Cascades - 1; c >= 0; c--)
                Run(14, eye, frame, [], shape.CascadeLights(c), c);
            Run(19, eye, frame, [], shape.FacingThreads);
        }

        // Keeps each way's light from the frame's sums.
        public void Keep(Vector3 eye, uint frame) => Run(10, eye, frame, [], shape.OwnLights);

        // Moves the store's probes to the frame's origin stepped by whole steps of the shape's
        // OriginStep along each axis (moveSplitOrigin).
        public void StepOrigin(int x, int y, int z, uint frame)
        {
            (setup[25], setup[26], setup[27]) = (x, y, z);
            Run(22, Vector3.Zero, frame, [], shape.Entries);
        }

        // The frames within which a probe of the finest cascade is fresh, its seen points sending
        // SplitFreshRays a frame, 0 for one ray a point always.
        public int FreshFrames { get; init; }

        // The spreads past which a way's frames disagree with its light, 0 for a way that keeps its
        // history always.
        public float AgreeSpread { get; init; }

        // Whether every second exchange a thread makes writes nothing and still gives the value it
        // expected, as WGSL's and Metal's may.
        public bool Weak { get; init; }

        // Whether every exchange that expects SplitNone, by which a thread takes a probe's entry,
        // writes nothing and still gives the value it expected.
        public bool Barred { get; init; }

        // Asks for a seed at each of points as a hit's place and takes those the pool has room for.
        public void Seed(Vector3 eye, uint frame, float[] points)
        {
            Run(30, eye, frame, points, points.Length / 8);
            Run(31, eye, frame, points, shape.TableSlots);
            Run(32, eye, frame, points, shape.TableSlots);
        }

        // The box the frame changed, whose ways that may cross it its keeping lets go
        // (keepSplitLight with changes), or none.
        public (Vector3 Low, Vector3 High)? Change { get; set; }

        // The uint k of way i's sums read as WayUints a way, its light in red, green and blue and
        // the share that left the world from the light's half, then the share let through, the
        // count, the squares and the kept share that left from the rays'.
        public ref uint Sum(int i, int k) => ref k < SplitStoreShape.SumUints ? ref LightSums[SplitStoreShape.SumUints * i + k]
            : ref RaySums[SplitStoreShape.SumUints * i + k - SplitStoreShape.SumUints];

        // The sums of the first ways, as Sum reads them one after another.
        public uint[] Sums(int ways) => [.. Enumerable.Range(0, WayUints * ways).Select(j => Sum(j / WayUints, j % WayUints))];

        // The layout the library gives the store, its uints, its float4 of light, its entries and
        // its table's slots, then where its table, its pools and its free lists begin and the
        // uints of each half of its sums, then where the ages' counts of each parity begin, where
        // its own light ends and where the finest's merged light does, then the cascade its light
        // is cut at and where the cut falls in its own light and in the coarse merged light, each
        // passed as a uint's bits.
        public int[] Layout() => [.. Run(5, Vector3.Zero, 0, [], 1)[..15].Select(BitConverter.SingleToInt32Bits)];

        // Each entry's probe standing, its place and its cascade.
        public List<(int Entry, Vector3 Place, int Cascade)> Probes(Vector3 eye, uint frame)
        {
            var taken = Run(7, eye, frame, [], shape.Entries);
            return Enumerable.Range(0, shape.Entries).Where(e => taken[4 * e + 3] >= 0)
                .Select(e => (e, new Vector3(taken[4 * e], taken[4 * e + 1], taken[4 * e + 2]), (int)taken[4 * e + 3])).ToList();
        }

        // Takes each standing probe SplitRestFrames before the frame it was, past the frames from
        // its taking within which it is awake by itself.
        public void Age()
        {
            var pool = Layout()[5];
            foreach (var (entry, _) in Keys().Values)
                Uints[pool + SplitStoreShape.EntryUints * entry + 2] -= RestFrames;
        }

        // Each entry's key and the frame it was taken, by key.
        public Dictionary<uint, (int Entry, uint Taken)> Keys()
        {
            var pool = Layout()[5];
            const int stride = SplitStoreShape.EntryUints;
            return Enumerable.Range(0, shape.Entries).Where(e => Uints[pool + stride * e] != 0)
                .ToDictionary(e => Uints[pool + stride * e], e => (e, Uints[pool + stride * e + 2]));
        }
    }

    // Puts a shape's slots, spacing and cascades from 5 of a run's setup and its pools laid out on
    // the CPU from 28, the side of the square the finest pool's slots cover and the first entries
    // of the pools of cascades 1 to 8, as an engine hands them.
    private static void Shaped(float[] setup, SplitStoreShape shape)
    {
        (setup[5], setup[6], setup[7], setup[28]) = (shape.Slots, shape.Spacing, shape.Cascades, shape.PoolSide);
        for (int c = 1; c <= 8; c++)
            setup[28 + c] = shape.PoolFirst(c);
    }

    // The inside faces of the corridor of the merge's tests seen from an eye in it, which sees them
    // all, from -12 to 12 along it an eighth of a unit apart, the gap in its roof left out.
    private static float[] CorridorFaces() => ProbeMergeTests.CorridorSeenFaces(-12, 12);

    // The corridor's boxes, each sending a twentieth, with the lamp in its roof sending 5 and the
    // floor under its gap 0.6, as the merge's tests light them, each a box a hundredth of a unit
    // into the corridor off the face it lights.
    private static readonly float[] CorridorLitBoxes =
    [
        .. new (Vector3 Low, Vector3 High, float Light)[]
        {
            (new(-61, -1, -2.25f), new(61, 0, 2.25f), 0.05f), (new(-61, 0, -2.25f), new(61, 3.5f, -1.25f), 0.05f),
            (new(-61, 0, 1.25f), new(61, 3.5f, 2.25f), 0.05f), (new(-61, 3.5f, -2.25f), new(-1, 4.5f, 2.25f), 0.05f),
            (new(1, 3.5f, -2.25f), new(61, 4.5f, 2.25f), 0.05f), (new(-61, 0, -1.25f), new(-60, 3.5f, 1.25f), 0.05f),
            (new(60, 0, -1.25f), new(61, 3.5f, 1.25f), 0.05f), (new(3, 3.49f, -0.75f), new(4.5f, 3.5f, 0.75f), 5),
            (new(-1, 0, -1.25f), new(1, 0.01f, 1.25f), 0.6f),
        }.SelectMany(b => new[] { b.Low.X, b.Low.Y, b.Low.Z, b.Light, b.High.X, b.High.Y, b.High.Z, 0 }),
    ];

    private static float[] Floats(IEnumerable<(Vector3 Place, Vector3 Normal)> points) =>
        points.SelectMany(p => new[] { p.Place.X, p.Place.Y, p.Place.Z, 1f, p.Normal.X, p.Normal.Y, p.Normal.Z, 0f }).ToArray();

    private static Vector3 PlaceOf(float[] points, int k) => new(points[8 * k], points[8 * k + 1], points[8 * k + 2]);

    [CpuKernelFact]
    public void A_Split_Stores_Layout_Is_The_Size_The_Library_Gives()
    {
        foreach (var shape in new[] { Shape, new SplitStoreShape(), Shape with { Cascades = 1, Slots = 64 } })
        {
            var layout = new Store(shape).Layout();
            Assert.Equal(shape.Uints, layout[0]);
            Assert.Equal(shape.Lights, layout[1]);
            Assert.Equal(shape.Entries, layout[2]);
            Assert.Equal(shape.TableSlots, layout[3]);
            Assert.Equal(shape.Sums, layout[7]);
            Assert.Equal(33 + SplitStoreShape.AgeBins * (shape.Cascades + 1), layout[9]);
            Assert.Equal(shape.OwnLights, layout[10]);
            Assert.Equal(shape.OwnLights + shape.FinestMergedLights, layout[11]);
            Assert.Equal(shape.Lights, shape.OwnLights + shape.MergedLights);
            var cut = shape.LightFirst(shape.LightCut);
            Assert.Equal(shape.LightCut, layout[12]);
            Assert.Equal(cut, layout[13]);
            Assert.Equal(shape.OwnLights + shape.MergedFirst(shape.LightCut), layout[14]);
            Assert.Equal(shape.FinestMergedLights, shape.MergedFirst(Math.Min(1, shape.Cascades)));
        }
        // A storage binding holds 2^27 bytes at most on the least device, and an engine binds the
        // uints and the finest's merged light whole and the own light, each half of the sums and
        // the coarse merged light in two parts each, cut at a cascade (SplitStoreShape.LightCut),
        // so each part is held within it at every count of slots an engine ships. A part past it
        // fails the test by its name and the count, since a store that outgrows two parts asks for
        // its layout to be read anew rather than a third cut.
        foreach (var slots in new[] { 1024, 2048, 8192, 16384 })
        {
            var shape = new SplitStoreShape { Slots = slots };
            var cut = shape.LightFirst(shape.LightCut);
            (string Name, long Bytes)[] parts =
            [
                ("the uints", 4L * shape.Uints), ("the own light below the cut", 16L * cut), ("the own light from the cut", 16L * (shape.OwnLights - cut)),
                ("a half of the sums below the cut", 4L * SplitStoreShape.SumUints * cut),
                ("a half of the sums from the cut", 4L * SplitStoreShape.SumUints * (shape.OwnLights - cut)),
                ("the finest's merged light", 16L * shape.FinestMergedLights), ("the coarse merged light below the cut", 16L * (shape.MergedFirst(shape.LightCut) - shape.FinestMergedLights)),
                ("the coarse merged light from the cut", 16L * (shape.MergedLights - shape.MergedFirst(shape.LightCut))),
            ];
            Assert.Equal(16L * shape.CoarseMergedLights, parts[^2].Bytes + parts[^1].Bytes);
            Assert.Equal(4L * shape.Sums, parts[3].Bytes + parts[4].Bytes);
            output.WriteLine($"{slots} slots to the finest pool, its spacing {shape.Spacing} and {shape.Cascades} cascades, pools of "
                + $"{string.Join(", ", Enumerable.Range(0, shape.Cascades).Select(shape.PoolProbes))} probes, {shape.Bytes} bytes, the light "
                + $"cut at cascade {shape.LightCut}, " + string.Join(", ", parts.Select(p => $"{p.Name} {p.Bytes}")));
            foreach (var (name, bytes) in parts)
                Assert.True(bytes <= SplitStoreShape.BindingBytes,
                    $"at {slots} slots {name} takes {bytes} bytes, past the {SplitStoreShape.BindingBytes} a binding holds on the least device");
            // A probe whose key meets every slot its search passes held by other keys as the store
            // keeps its probes is let go though asked for, so the full pools' entries stay under
            // the 41 hundredths of the table up to which a search of its 32 slots finds every key
            // (SplitStoreShape.TableSlots).
            Assert.True(100L * shape.Entries < 41L * shape.TableSlots,
                $"at {slots} slots the pools' {shape.Entries} entries are past the most of the table's {shape.TableSlots} slots "
                + "at which a search of 32 slots is read to find every key");
        }
        Assert.Throws<ArgumentOutOfRangeException>(() => (Shape with { Slots = 4000 }).Uints);
        Assert.Throws<ArgumentOutOfRangeException>(() => (Shape with { Slots = 32 }).Uints);
        Assert.Throws<ArgumentOutOfRangeException>(() => (Shape with { Cascades = 9, Slots = 1 << 16 }).Lights);
        Assert.Throws<ArgumentOutOfRangeException>(() => (Shape with { Spacing = 0 }).Lights);
    }

    [CpuKernelFact]
    public void A_Split_Stores_Layout_From_Its_Pools_Laid_Out_On_The_CPU_Is_The_Layout_Of_Its_Three()
    {
        // An engine hands the store the side of the finest pool's square and the pools' first
        // entries, which the kernel would take a root and a division a cascade to lay out, and the
        // kernel works each cascade's first own and merged light out from them. Each first and the
        // side, laid out from those and from the slots, spacing and cascades alone, are the
        // library's at every cascade to the ninth, past a shape's count of cascades the whole. The
        // shapes run alone with buffers of a float or a uint, since the pass reads no store.
        foreach (var shape in new[]
        {
            Shape, new SplitStoreShape(), Shape with { Cascades = 1, Slots = 64 }, new SplitStoreShape { Slots = 1024 },
            new SplitStoreShape { Slots = 2048 }, new SplitStoreShape { Cascades = 8 }, new SplitStoreShape { Slots = 1 << 15, Cascades = 7 },
        })
        {
            var setup = new float[41];
            setup[0] = 26;
            Shaped(setup, shape);
            var taken = new float[72];
            CpuKernel.Run("split_store_cpu.slang", (1, 1, 1), setup, new float[8], new uint[1], new uint[1], new uint[1], new float[4], taken,
                new float[8], new uint[1]);
            var bits = taken.Select(BitConverter.SingleToInt32Bits).ToArray();
            for (int c = 0; c <= 8; c++)
            {
                (int, int, int, int) library = (shape.PoolFirst(c), shape.LightFirst(c), shape.MergedFirst(c), shape.PoolSide);
                Assert.Equal(library, (bits[4 * c], bits[4 * c + 1], bits[4 * c + 2], bits[4 * c + 3]));
                Assert.Equal(library, (bits[36 + 4 * c], bits[37 + 4 * c], bits[38 + 4 * c], bits[39 + 4 * c]));
            }
        }
    }

    [CpuKernelFact]
    public void A_Split_Store_Holds_Probes_Only_Beside_The_Points_The_Eye_Sees()
    {
        // Each seen point asks for its nearest probe of the finest cascade, so every probe of it
        // stands within half a cell's diagonal of a point, and each above within half its own of a
        // probe below. A dense grid over the faces' bounds stands every probe of the finest
        // spacing within them, where the store stands those beside the corridor's faces.
        var points = CorridorFaces();
        var eye = new Vector3(0.3f, 1.5f, 0);
        var store = new Store(Shape);
        store.Frame(eye, 1, points);
        var probes = store.Probes(eye, 1);
        var near = store.Run(6, eye, 1, points, points.Length / 8);
        for (int k = 0; k < points.Length / 8; k++)
            Assert.True(near[4 * k + 3] >= 0, $"point {k} at {PlaceOf(points, k)} finds no probe of the finest cascade");
        var seen = Enumerable.Range(0, points.Length / 8).Select(k => PlaceOf(points, k)).ToArray();
        var far = 0f;
        foreach (var (_, place, cascade) in probes)
        {
            var spacing = Shape.Spacing * MathF.Pow(2, cascade);
            var nearest = cascade == 0
                ? seen.Min(p => Vector3.Distance(p, place))
                : probes.Where(p => p.Cascade == cascade - 1).Min(p => Vector3.Distance(p.Place, place));
            far = MathF.Max(far, nearest / spacing);
        }
        var counts = Enumerable.Range(0, Shape.Cascades).Select(c => probes.Count(p => p.Cascade == c)).ToArray();
        var standing = Enumerable.Range(0, Shape.Cascades).Select(c => (int)store.Uints[4 * c + 2]).ToArray();
        var (low, high) = (seen.Aggregate(Vector3.Min), seen.Aggregate(Vector3.Max));
        var cells = (high - low) / Shape.Spacing + Vector3.One * 2;
        var dense = (int)cells.X * (int)cells.Y * (int)cells.Z;
        var said = $"the store holds {string.Join(", ", counts)} probes by cascade against a dense grid's {dense} of the finest over "
            + $"the faces' bounds, each at most {far:0.000} of its spacing from what asked for it";
        output.WriteLine(said);
        Assert.Equal(counts, standing);
        Assert.True(far <= MathF.Sqrt(3) / 2 + 1e-4f && counts[0] < dense / 2, said);
    }

    [CpuKernelFact]
    public void A_Split_Points_Trace_Adds_Its_Rays_To_The_Probe_Its_Ask_Picked()
    {
        // The trace reads the cell of each seen point's probe of the finest cascade from the corner
        // its frame's ask kept (IVisiblePoints' keepProbeCorner) rather than marching the sights
        // again, so that cell is the one splitSeenCell picks, at the nearest cell of all and at the
        // others a point picks where the corridor's walls hide its nearest, and a later frame's ask
        // of other points keeps theirs over what the first kept.
        var points = CorridorFaces();
        var eye = new Vector3(0.3f, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        var count = points.Length / 8;
        var (half, apart) = (count / 2, 0);
        foreach (var (frame, seen) in new[] { (1u, points), (2u, points[(8 * half)..]) })
        {
            store.Frame(eye, frame, seen);
            var picked = store.Run(6, eye, frame, seen, seen.Length / 8);
            var traced = store.Run(25, eye, frame, seen, seen.Length / 8);
            for (int k = 0; k < seen.Length / 8; k++)
            {
                var (pick, trace) = (new Vector3(picked[4 * k], picked[4 * k + 1], picked[4 * k + 2]), new Vector3(traced[4 * k], traced[4 * k + 1], traced[4 * k + 2]));
                Assert.True(pick == trace, $"at frame {frame} point {k} at {PlaceOf(seen, k)} asks for the probe at {pick} and traces into {trace}");
                apart += traced[4 * k + 3] == 0 ? 1 : 0;
            }
        }
        var said = $"over two frames of {count} and {count - half} points, {apart} add their rays to a probe other than their nearest";
        output.WriteLine(said);
        Assert.True(apart > 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Points_Kept_Corner_Reads_Back_Its_Cell_Where_The_Readers_Floor_Is_One_Away()
    {
        // The ask and the trace are kernels compiled apart, so at a cell's face one may floor a
        // point's place to the cell and the other to its neighbor a float step away. The corner
        // the ask keeps names its cell by the cell's low two bits on each axis, which the trace
        // reads back nearest its own floor, so each of the eight cells about a point reads back
        // whole where the reader floors the place to the writer's cell, one below it or one above
        // it on any axis, at negative cells as at positive ones. Each pair is the writer's place,
        // then the reader's, from a cell's middle to its own and its six neighbors' middles, and
        // at the cell's low face along x from the face to a float step below it and back.
        var s = Shape.Spacing;
        var places = new List<(Vector3 Writer, Vector3 Reader)>();
        foreach (var cell in new[] { new Vector3(-3, -2, -1), new Vector3(-1, 0, 2), new Vector3(5, -7, 3) })
        {
            var middle = (cell + new Vector3(0.5f)) * s;
            foreach (var shift in new[] { Vector3.Zero, Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitZ })
                places.Add((middle, middle + shift * s));
            var face = middle with { X = cell.X * s };
            var below = face with { X = MathF.BitDecrement(face.X) };
            places.AddRange([(face, below), (below, face)]);
        }
        var points = Floats(places.SelectMany(p => new[] { (p.Writer, Vector3.UnitY), (p.Reader, Vector3.UnitY) }));
        var count = points.Length / 8;
        var read = new Store(Shape).Run(27, Vector3.Zero, 1, points, 4 * count);
        var (reads, moved) = (8 * places.Count, 0);
        for (int k = 0; k < reads; k++)
        {
            var (writer, reader) = places[k / 8];
            var floors = Vector3.Abs(Floor(writer / s) - Floor(reader / s));
            moved += floors == Vector3.Zero ? 0 : 1;
            Assert.True(read[4 * k + 3] == 1, $"corner {k % 8} kept at {writer} reads back the cell {new Vector3(read[4 * k], read[4 * k + 1], read[4 * k + 2])} at {reader}");
        }
        output.WriteLine($"{reads} reads of a kept corner, {moved} of them where the reader's floor is one away, each read back the cell its corner named");
        Assert.Equal(8 * 3 * 8, moved);

        static Vector3 Floor(Vector3 v) => new(MathF.Floor(v.X), MathF.Floor(v.Y), MathF.Floor(v.Z));
    }

    [CpuKernelFact]
    public void A_Split_Stores_Probe_Keeps_Its_Entry_While_The_Eye_Moves()
    {
        // The eye walks the corridor in quarter steps. A probe asked for at one step and the next
        // keeps its key and its entry, and the frame it was taken, so the light it keeps stays with
        // it, and since each probe stands on a grid fixed in the world, every point asks for the
        // same probe from every step and no probe is taken after the first.
        var points = CorridorFaces();
        var store = new Store(Shape);
        Dictionary<uint, (int Entry, uint Taken)>? before = null;
        int kept = 0, fresh = 0, moved = 0;
        for (uint frame = 1; frame <= 17; frame++)
        {
            store.Frame(new(-2 + (frame - 1) * 0.25f, 1.5f, 0), frame, points);
            var keys = store.Keys();
            if (before is not null)
                foreach (var (key, (entry, taken)) in keys)
                {
                    if (!before.TryGetValue(key, out var was))
                        fresh++;
                    else if (was == (entry, taken))
                        kept++;
                    else
                        moved++;
                }
            before = keys;
        }
        var said = $"over 16 steps of the eye {kept} probes kept their entries, {fresh} were taken and {moved} moved";
        output.WriteLine(said);
        Assert.True(moved == 0 && fresh == 0 && kept > 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Stores_Probe_Is_Kept_Until_Its_Pool_Fills_And_Those_Asked_For_Longest_Ago_Go_First()
    {
        // A pool of 1,024 probes of one cascade. A group of 200 points asks for its probes once,
        // and they stand through 200 frames no point asks for any. Then eleven groups of 200 ask in
        // turn, a group a frame, and the pool, keeping room for twice the probes the frame before
        // took, sheds those asked for longest ago first, so the groups standing are the latest
        // ones, each whole, and once the pool presses at least three stand. The frame after the
        // last group sheds what leaves room for twice its probes, and through 300 frames more with
        // no point asking every probe that stood then still does.
        var shape = new SplitStoreShape { Slots = 1024, Spacing = 0.5f, Cascades = 1 };
        const int group = 200, groups = 12;
        var cells = Enumerable.Range(0, group * groups).Select(k => new Vector3(k % 50 * 0.5f + 0.1f, 0, k / 50 * 0.5f + 0.1f)).ToArray();
        float[] Group(int g) => Floats(cells[(g * group)..((g + 1) * group)].Select(c => (c, Vector3.UnitY)));
        static int GroupOf(Vector3 place) => ((int)MathF.Round(place.Z / 0.5f) * 50 + (int)MathF.Round(place.X / 0.5f)) / group;
        var eye = new Vector3(12, 1.5f, 12);
        var store = new Store(shape);
        // The groups standing, each by its number where all of its probes stand and by its number
        // less one, negated, where some do.
        int[] Standing(uint frame) => [.. store.Probes(eye, frame).GroupBy(p => GroupOf(p.Place)).OrderBy(g => g.Key)
            .Select(g => g.Count() == group ? g.Key : -1 - g.Key)];
        uint frame = 1;
        store.Frame(eye, frame, Group(0));
        while (frame < 201)
            store.Frame(eye, ++frame, Floats([]));
        var idle = Standing(frame);
        var said = new List<string> { $"after 200 frames unasked {string.Join(", ", idle)} stand" };
        var (ordered, least) = (true, groups);
        for (int g = 1; g < groups; g++)
        {
            store.Frame(eye, ++frame, Group(g));
            var standing = Standing(frame);
            said.Add(string.Join(" ", standing));
            ordered &= standing.SequenceEqual(Enumerable.Range(g - standing.Length + 1, standing.Length));
            if (g >= 6)
                least = Math.Min(least, standing.Length);
        }
        store.Frame(eye, ++frame, Floats([]));
        var settled = Standing(frame);
        for (int k = 0; k < 300; k++)
            store.Frame(eye, ++frame, Floats([]));
        var after = Standing(frame);
        var free = (int)store.Uints[0];
        var message = $"{string.Join("; ", said)}, the frame after {string.Join(" ", settled)}, after 300 frames more "
            + $"{string.Join(" ", after)}, {free} entries free";
        output.WriteLine(message);
        Assert.True(idle.SequenceEqual([0]) && ordered && least >= 3 && settled.Length >= 3 && settled[^1] == groups - 1
            && settled.SequenceEqual(Enumerable.Range(groups - settled.Length, settled.Length)) && after.SequenceEqual(settled)
            && free == shape.Slots - group * settled.Length, message);
    }

    [CpuKernelFact]
    public void A_Split_Gather_Takes_The_Same_Light_At_A_Point_From_Wherever_The_Eye_Stands()
    {
        // Points along a line out to 16 from the eye, each finest probe holding along every merged
        // way a light that rises with its place, its light facing the gather normals kept from
        // those ways (keepSplitFacings), so a point takes pi times the probes' light about it by
        // their trilinear weights. The eye at the line's start, at its middle and past its
        // end reads each point the same, the probes standing on a grid fixed in the world, and the
        // light steps nowhere along the line.
        var line = Enumerable.Range(0, 1601).Select(i => (new Vector3(i * 0.01f, 1.5f, 0.2f), Vector3.UnitY)).ToArray();
        var points = Floats(line);
        var eyes = new Vector3[] { new(0, 1.5f, 0), new(8, 1.5f, 0), new(20, 1.5f, 0) };
        var store = new Store(Shape);
        store.Frame(eyes[0], 1, points);
        foreach (var (entry, place, _) in store.Probes(eyes[0], 1).Where(p => p.Cascade == 0))
            for (int way = 0; way < SplitStoreShape.MergedWays(0); way++)
            {
                var at = 4 * MergedAt(0, entry, way);
                var light = 1 + place.X / 4;
                (store.Light[at], store.Light[at + 1], store.Light[at + 2]) = (light, light, light);
            }
        store.Stir();
        store.Run(19, eyes[0], 1, [], Shape.FacingThreads);
        var taken = eyes.Select(eye => store.Run(4, eye, 1, points, line.Length)).ToArray();
        float worst = 0, apart = 0, steepest = 0;
        for (int k = 0; k < line.Length; k++)
        {
            var expected = MathF.PI * (1 + line[k].Item1.X / 4);
            worst = MathF.Max(worst, MathF.Abs(taken[0][4 * k] - expected) / expected);
            apart = MathF.Max(apart, taken.Max(t => MathF.Abs(t[4 * k] - taken[0][4 * k])) / expected);
            if (k > 0)
                steepest = MathF.Max(steepest, MathF.Abs(taken[0][4 * k] - taken[0][4 * k - 4]) / taken[0][4 * k - 4]);
        }
        var said = $"the gathered light lies {worst:0.000000} of the probes' blend off it at worst, the three eyes read it "
            + $"{apart:0.000000} apart and it steps {steepest:0.0000} of itself between points a hundredth of a unit apart at most";
        output.WriteLine(said);
        Assert.True(worst < 1e-4f && apart < 1e-6f && steepest < 0.01f, said);
    }

    [CpuKernelFact]
    public void A_Split_Room_2048_From_The_Stores_Origin_Keeps_The_Light_It_Keeps_At_The_Origin_To_The_Bit()
    {
        // The corridor at the store's origin and the same corridor standing 2048 along x and z in
        // the store's frame, where a float's step is 1/4096, its points a hundredth of a unit off
        // that step along x. Every place the passes are handed is taken against the eye, worked in
        // doubles as an engine hands it, so the far corridor's places are the near one's to the
        // bit, and the far probes' cells, 4096 of the finest along, keep the low nine bits of the
        // near ones', so each probe keeps the same key and entry. Over frames of rays, keeps and
        // merges the two stores keep the same light and sums and gather the same light to the
        // bit, and each probe stands 2048 along.
        var points = CorridorFaces();
        for (int i = 0; i < points.Length; i += 8)
            points[i] += 0.01f;
        var eye = new Vector3(0.375f, 1.5f, 0.625f);
        var home = new Store(Shape, CorridorLitBoxes);
        var far = new Store(Shape, CorridorLitBoxes) { Room = (2048, 0, 2048) };
        const uint frames = 8;
        for (uint f = 1; f <= frames; f++)
        {
            home.Frame(eye, f, points, rays: true);
            far.Frame(eye, f, points, rays: true);
        }
        var count = points.Length / 8;
        var near = home.Run(4, eye, frames, points, count)[..(4 * count)];
        var away = far.Run(4, eye, frames, points, count)[..(4 * count)];
        static int Apart(float[] a, float[] b) => a.Zip(b).Count(p => BitConverter.SingleToInt32Bits(p.First) != BitConverter.SingleToInt32Bits(p.Second));
        var light = Apart(home.Light, far.Light);
        var sums = home.LightSums.Zip(far.LightSums).Count(p => p.First != p.Second) + home.RaySums.Zip(far.RaySums).Count(p => p.First != p.Second);
        var gathered = Apart(near, away) / 4;
        var worst = near.Zip(away).Max(p => MathF.Abs(p.First - p.Second) / MathF.Max(MathF.Abs(p.First), 1e-6f));
        var by = new Vector3(2048, 0, 2048);
        var (standing, moved) = (home.Probes(eye, frames), far.Probes(eye, frames));
        var astray = standing.Count != moved.Count ? -1 : standing.Zip(moved)
            .Count(p => p.First.Entry != p.Second.Entry || p.First.Cascade != p.Second.Cascade || p.First.Place + by != p.Second.Place);
        var said = $"of {home.Light.Length} light floats {light} differ, of the sums' uints {sums}, of {count} gathered points {gathered}, "
            + $"at worst {worst:0.0e0} of the light, and of {standing.Count} probes {astray} stand anywhere but 2048 along";
        output.WriteLine(said);
        Assert.True(light == 0 && sums == 0 && gathered == 0 && astray == 0 && standing.Count > 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Probes_Ways_Each_Stand_For_An_Equal_Share_Of_The_Sphere()
    {
        // The ways of the two finest cascades are unit ways whose sums cancel, and each way of the
        // finest holds the same count of the second's ways nearest it, four, as a way standing
        // for an equal share of the sphere does.
        var store = new Store(Shape);
        var ways = store.Run(8, Vector3.Zero, 0, [], 160);
        var finest = Enumerable.Range(0, 32).Select(i => new Vector3(ways[4 * i], ways[4 * i + 1], ways[4 * i + 2])).ToArray();
        var second = Enumerable.Range(32, 128).Select(i => new Vector3(ways[4 * i], ways[4 * i + 1], ways[4 * i + 2])).ToArray();
        Assert.All(finest.Concat(second), w => Assert.InRange(w.Length(), 0.9999f, 1.0001f));
        Assert.True(finest.Aggregate(Vector3.Zero, (a, w) => a + w).Length() < 1e-4f && second.Aggregate(Vector3.Zero, (a, w) => a + w).Length() < 1e-4f);
        var held = new int[32];
        foreach (var w in second)
            held[Enumerable.Range(0, 32).MaxBy(i => Vector3.Dot(finest[i], w))]++;
        Assert.All(held, h => Assert.Equal(4, h));
    }

    [CpuKernelFact]
    public void A_Split_Way_Falls_In_The_Texel_The_Concentric_Maps_Angle_Gives_It()
    {
        // The ways from the middle of a cube of 33 points a side to each of its points, each read
        // at cascades 0 to 5 by the kernel's polynomial in place of the concentric map's angle
        // (splitWayOf), fall in the texel the angle gives them taken in doubles, but for a way
        // whose place on the square lies within 1e-5 of a texel's edge and not on it, which the
        // polynomial's worst error of 4.9e-7 and the kernel's floats may move across the edge.
        var ways = (from x in Enumerable.Range(-16, 33) from y in Enumerable.Range(-16, 33) from z in Enumerable.Range(-16, 33)
                    where x != 0 || y != 0 || z != 0
                    select Vector3.Normalize(new(x, y, z))).ToArray();
        var points = Floats(ways.Select(w => (Vector3.Zero, w)));
        var store = new Store(Shape);
        var (apart, excused, within) = (0, 0, 0.0);
        for (int c = 0; c <= 5; c++)
        {
            var side = 4 << c;
            var taken = store.Run(15, Vector3.Zero, 0, points, ways.Length, c);
            for (int k = 0; k < ways.Length; k++)
            {
                var (u, v) = SquareOfByAngle(ways[k]);
                var expected = (ways[k].Z >= 0 ? 0 : side * side) + TexelOf(v, side) * side + TexelOf(u, side);
                if ((int)taken[4 * k] == expected)
                    continue;
                var near = Math.Min(EdgeDistance(u, side), EdgeDistance(v, side));
                if (near > 0 && near < 1e-5)
                    (excused, within) = (excused + 1, Math.Max(within, near));
                else
                    apart++;
            }
        }
        var said = $"of {6 * ways.Length} ways over six cascades {apart} fell in another texel than the angle's away "
            + $"from an edge and {excused} within {within:0.0e0} of one";
        output.WriteLine(said);
        Assert.True(apart == 0, said);

        static int TexelOf(double at, int side) => Math.Clamp((int)Math.Floor((at + 1) * 0.5 * side), 0, side - 1);

        static double EdgeDistance(double at, int side)
        {
            var texels = (at + 1) * 0.5 * side;
            return Math.Abs(texels - Math.Round(texels)) * 2 / side;
        }
    }

    // The place on the square from -1 to 1 of its half of the sphere that way falls at, by the
    // equal-area lift and the concentric map taken back with the map's angle, in doubles, the
    // smaller coordinate's arctangent over the larger's along the side of the quarter it falls in.
    private static (double U, double V) SquareOfByAngle(Vector3 way)
    {
        var lift = Math.Sqrt(1 + Math.Abs((double)way.Z));
        var (x, y) = (way.X / lift, way.Y / lift);
        var r = Math.Sqrt(x * x + y * y);
        if (r <= 0)
            return (0, 0);
        if (Math.Abs(x) > Math.Abs(y))
        {
            var along = r * 4 / Math.PI * Math.Atan(y / x);
            return x > 0 ? (r, along) : (-r, -along);
        }
        var across = r * 4 / Math.PI * Math.Atan(x / y);
        return y > 0 ? (across, r) : (-across, -r);
    }

    // The index of the way of entry's probe of cascade among the probes' own light, the cascades
    // below first, then its pool's entries in order, each its ways.
    private static int LightAt(int cascade, int entry, int way) =>
        Enumerable.Range(0, cascade).Sum(Shape.CascadeLights)
        + (entry - Enumerable.Range(0, cascade).Sum(Shape.PoolProbes)) * (SplitStoreShape.BaseWays << 2 * cascade) + way;

    // The index of the merged slot of entry's probe of cascade in the store's light, past the
    // probes' own light, the cascades below first, then its pool's entries in order, each its
    // merged slots, cascade 1's ways at the finest and the mean of the four within each of its own
    // ways past them.
    private static int MergedAt(int cascade, int entry, int way) =>
        Shape.OwnLights + Enumerable.Range(0, cascade).Sum(c => Shape.PoolProbes(c) * SplitStoreShape.MergedSlots(c))
        + (entry - Enumerable.Range(0, cascade).Sum(Shape.PoolProbes)) * SplitStoreShape.MergedSlots(cascade) + way;

    [CpuKernelFact]
    public void A_Split_Points_Rays_Fall_Evenly_Over_The_Half_Their_Normal_Faces()
    {
        // A point's rays over 4,096 frames each fall in the half its normal faces, the share of
        // them within each eighth of the half's height is an eighth, as rays spread evenly over a
        // half of the sphere fall, their mean is half the normal, and facing up each of the
        // finest cascade's 16 ways of the upper half takes a sixteenth of them. Each way of every
        // cascade is read back as itself.
        const int frames = 4096;
        var store = new Store(Shape);
        var tilted = Vector3.Normalize(new(0.3f, 0.8f, -0.52f));
        var (worstBand, worstWay, meanOff, below) = (0f, 0f, 0f, 0f);
        foreach (var n in new[] { Vector3.UnitZ, tilted })
        {
            var taken = store.Run(11, Vector3.Zero, 0, Floats(Enumerable.Repeat((Vector3.Zero, n), frames)), frames);
            var rays = Enumerable.Range(0, frames).Select(i => new Vector3(taken[4 * i], taken[4 * i + 1], taken[4 * i + 2])).ToArray();
            Assert.All(rays, r => Assert.InRange(r.Length(), 0.9999f, 1.0001f));
            below = MathF.Min(below, rays.Min(r => Vector3.Dot(r, n)));
            var bands = new int[8];
            foreach (var r in rays)
                bands[Math.Min((int)(Vector3.Dot(r, n) * 8), 7)]++;
            worstBand = MathF.Max(worstBand, bands.Max(b => MathF.Abs(b - frames / 8f)) / (frames / 8f));
            meanOff = MathF.Max(meanOff, (rays.Aggregate(Vector3.Zero, (a, r) => a + r) / frames - n / 2).Length());
            if (n == Vector3.UnitZ)
            {
                var ways = new int[32];
                for (int i = 0; i < frames; i++)
                    ways[(int)taken[4 * i + 3]]++;
                Assert.All(ways[16..], w => Assert.Equal(0, w));
                worstWay = ways[..16].Max(w => MathF.Abs(w - frames / 16f)) / (frames / 16f);
            }
        }
        for (int c = 0; c < Shape.Cascades; c++)
        {
            var count = SplitStoreShape.BaseWays << 2 * c;
            var back = store.Run(12, Vector3.Zero, 0, [], count, c);
            Assert.All(Enumerable.Range(0, count), i => Assert.Equal(i, (int)back[4 * i]));
        }
        var said = $"over {frames} frames a point's rays fall {below:0.000000} of their normal at the lowest, each eighth of the half's height "
            + $"takes its share within {worstBand:0.000} of it, their mean lies {meanOff:0.0000} from half the normal and each way of the "
            + $"finest cascade takes its share within {worstWay:0.000} of it";
        output.WriteLine(said);
        Assert.True(below >= -1e-5f && worstBand < 0.02f && meanOff < 0.005f && worstWay < 0.04f, said);
    }

    [CpuKernelFact]
    public void A_Split_Points_Rays_Add_Each_Part_To_The_Probe_Of_The_Interval_It_Lies_In()
    {
        // Each seen point's ray in the lit corridor is marched in parts, one over each cascade's
        // interval, the finest's from the point's start and each above's toward its probe's place,
        // raised off the point's surface to the point's start's height above the second cascade and
        // kept at the point's start in the second where it would sink toward that surface, where no
        // face lies on the way there or on from there to the interval's start, and adds to the
        // probe of each cascade its finest probe leads up to the light its part met there, the
        // share it carries where it reached its interval's end and apart from it the share it
        // carries where it left the world, or where it passed and the march from the point's start
        // met a face within the interval that face's light and none let through, and nothing past
        // the part that let none through, as the same parts marched by the store's kernel from the
        // starts the rule gives, and every part finds its probe. The count of starts is taken from
        // the parts marched apart and the sums from the kernel, so a kernel that keeps every part
        // above the finest at the point's start fails on the sums while the count reads as the
        // rule gives.
        var points = CorridorFaces();
        var count = points.Length / 8;
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        store.Frame(eye, 1, points, rays: true, keep: false);
        var parts = store.Run(13, eye, 1, points, count);
        var own = Shape.OwnLights;
        var expected = new uint[WayUints * own];
        var missing = 0;
        var reached = new int[Shape.Cascades];
        var (starts, stopped) = (new int[5], 0);
        static uint Parts(float light) => (uint)(Math.Clamp(light, 0, 16384) * 1024 + 0.5f);
        for (int k = 0; k < count; k++)
            for (int c = 0; c < Shape.Cascades; c++)
            {
                var at = 4 * (2 * Shape.Cascades * k + 2 * c);
                var (ended, entry, way, carried) = ((uint)parts[at + 3], (int)parts[at + 4], (int)parts[at + 5], parts[at + 6]);
                if (ended == 3)
                    break;
                reached[c]++;
                if (c > 0)
                    starts[(int)parts[at + 7]]++;
                if (entry < 0)
                    missing++;
                else
                {
                    var sums = WayUints * LightAt(c, entry, way);
                    // Above the finest a ray's light is added once for each part it counts, all of
                    // them where its point sends one.
                    var weight = c == 0 ? 1u : RayParts;
                    for (int i = 0; i < 3; i++)
                        expected[sums + i] += weight * Parts(parts[at + i]);
                    expected[sums + 3] += ended == 2 ? weight * (uint)(Math.Clamp(carried, 0, 1) * 1024 + 0.5f) : 0;
                    expected[sums + 4] += ended == 1 ? weight * (uint)(Math.Clamp(carried, 0, 1) * 1024 + 0.5f) : 0;
                    expected[sums + 5] += RayParts;
                }
                stopped += ended == 4 ? 1 : 0;
                if (ended != 1)
                    break;
            }
        var got = store.Sums(own);
        var off = Enumerable.Range(0, expected.Length).Count(i => got[i] != expected[i]);
        var touched = Enumerable.Range(0, own).Count(i => expected[WayUints * i + 5] > 0);
        var said = $"{count} seen points' rays add {reached.Sum()} parts to {touched} ways, {string.Join(", ", reached)} reaching each "
            + $"cascade from the finest, those above starting {starts[1]} toward their probe's place, {starts[2]} at the point's start "
            + $"for a face on the way there, {starts[3]} for a face on from there to the interval's start, {starts[4]} of the second "
            + $"cascade's for a start nearer the point's surface and {starts[0]} at it within a quarter spacing of the place, "
            + $"{stopped} passing where the point's own march met a face and taking that march, "
            + $"{missing} parts finding no probe and {off} of the sums' uints off the parts marched apart";
        output.WriteLine(said);
        Assert.True(missing == 0 && off == 0 && reached[Shape.Cascades - 1] > 0 && starts[1] > 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Point_Whose_Finest_Probe_Is_Fresh_Sends_Four_Rays_A_Frame_Until_Its_Probe_Is_16_Frames_Old()
    {
        // Each seen point of the lit corridor whose probe of the finest cascade was taken within
        // the last 16 frames (SplitFreshFrames) adds 4 rays a frame to it (SplitFreshRays), at the
        // first frame and the 16th of its probes, and one at the 17th.
        var points = CorridorFaces();
        var count = points.Length / 8;
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes) { FreshFrames = 16 };
        var finest = Shape.CascadeLights(0);
        int Rays() => Enumerable.Range(0, finest).Sum(i => (int)((store.Sum(i, 5) & FrameParts) / RayParts));
        var rays = new List<int>();
        var standing = 0;
        for (uint frame = 1; frame <= 17; frame++)
        {
            store.Frame(eye, frame, points, rays: frame is 1 or 16 or 17, keep: false);
            if (frame is not (1 or 16 or 17))
                continue;
            rays.Add(Rays());
            if (frame == 1)
            {
                var whole = store.Run(13, eye, 1, points, count);
                standing = Enumerable.Range(0, count).Count(k => whole[4 * (2 * Shape.Cascades * k + 1)] >= 0);
            }
            store.Keep(eye, frame);
        }
        var said = $"{count} seen points, {standing} of whose probes stand, add {string.Join(", ", rays)} rays to the finest cascade at frames 1, 16 and 17";
        output.WriteLine(said);
        Assert.True(rays[0] == 4 * standing && rays[1] == 4 * standing && rays[2] == standing && standing > 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Point_Counts_The_Rays_Above_The_Finest_It_Would_Send_One_At_A_Time_However_Many_It_Sends()
    {
        // The rays a point counts a frame in the cascades above the finest (splitRayParts), the
        // mean over even draws, where 1 to 300 points ask for its probe and it sends one ray, the
        // four of a probe whose ways a change let go, or those in each of the three calls of a host
        // that parts the probe's rays among them. Each comes to what a point sending one counts, 1
        // up to the points the probe's rays reach and its share of them past those, so the points
        // about a coarse probe weigh alike whichever send more. A share rounded to the nearest part
        // misses by up to a third between 32 and 64 points.
        var store = new Store(Shape);
        var points = Floats([(new(0, 0, 0), Vector3.UnitY)]);
        var counted = store.Run(28, Vector3.Zero, 1, points, 900);
        var off = Enumerable.Range(0, 900).Max(i => MathF.Abs(counted[4 * i] / MathF.Min(1, (i / 300 == 1 ? 10f : 32f) / (i % 300 + 1)) - 1));
        var (one, many) = (counted[4 * 600 + 1], counted[4 * 663 + 1]);
        var said = $"a point's rays count within {off:0.0000} of one ray's share whichever it sends, {one:0.00} for one point of a probe "
            + $"whose ways a change let go and {many:0.00} for one of 64";
        output.WriteLine(said);
        Assert.True(off < 0.02f && one == 4 && many == 4, said);
    }

    [CpuKernelFact]
    public void A_Split_Probes_Points_Send_As_Many_Rays_As_Each_Other_While_Some_Of_Its_Ways_Hold_A_Change()
    {
        // The lit corridor past the frames its probes are fresh, with a box across its middle
        // changed at the 33rd. Over the 8 frames after, the points of each probe of the finest send
        // one ray each or four each, by the probe's ways the change let go, and never some one and
        // some four. Where each point chose by its own ray, those whose ray went a way let go would
        // weigh the more in its light. Above the finest each point counts one ray at most. Then no
        // way holds a change but those of one probe of the third cascade. While they take the light
        // of their frames alone the points below that probe send four rays each and every other
        // point one, and once they weigh their frames alike all send one, though they hold the
        // change until they have taken their rays.
        var points = CorridorFaces();
        var count = points.Length / 8;
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes) { FreshFrames = 16 };
        for (uint frame = 1; frame <= 33; frame++)
        {
            store.Change = frame == 33 ? (new(-1, -1, -2.25f), new(1, 4.5f, 2.25f)) : null;
            store.Frame(eye, frame, points, rays: true);
        }
        store.Change = null;
        var (ones, fours, apart, most) = (0, 0, 0, 0f);
        for (uint frame = 34; frame <= 41; frame++)
        {
            store.Frame(eye, frame, points, rays: true, keep: false);
            var parts = store.Run(13, eye, frame, points, count);
            var askers = Enumerable.Range(0, count).Select(k => (int)parts[4 * 2 * Shape.Cascades * k + 4]).Where(entry => entry >= 0)
                .CountBy(entry => entry).ToArray();
            foreach (var (entry, asks) in askers)
            {
                var rays = Enumerable.Range(0, SplitStoreShape.BaseWays).Sum(w => (int)((store.Sum(LightAt(0, entry, w), 5) & FrameParts) / RayParts));
                ones += rays == asks ? 1 : 0;
                fours += rays == 4 * asks ? 1 : 0;
                apart += rays != asks && rays != 4 * asks ? 1 : 0;
            }
            for (int c = 1; c < Shape.Cascades; c++)
                most = MathF.Max(most, Enumerable.Range(0, Shape.CascadeLights(c)).Sum(i => (int)(store.Sum(LightAt(c, Shape.PoolFirst(c), 0) + i, 5) & FrameParts))
                    / (float)(RayParts * askers.Sum(a => a.Value)));
            store.Keep(eye, frame);
        }
        var below = new List<(int Sent, int Points, bool Below, bool Alone)>();
        for (uint frame = 42; frame <= 43; frame++)
        {
            var alone = frame == 42;
            for (int i = 0; i < Shape.OwnLights; i++)
                store.Sum(i, 5) &= ~(AloneBit | 1u << 31);
            var first = store.Run(13, eye, frame - 1, points, count);
            int EntryAt(int k, int c) => (int)first[4 * 2 * (Shape.Cascades * k + c) + 4];
            var asked = Enumerable.Range(0, count).Select(k => EntryAt(k, 2)).First(entry => entry >= 0);
            for (int w = 0; w < SplitStoreShape.BaseWays << 4; w++)
                store.Sum(LightAt(2, asked, w), 5) = (alone ? LetGoFrames / 2 << CountBits | AloneBit : RayParts * 64 << CountBits) | 1u << 31;
            store.Frame(eye, frame, points, rays: true, keep: false);
            below.AddRange(Enumerable.Range(0, count).Where(k => EntryAt(k, 0) >= 0).GroupBy(k => EntryAt(k, 0)).Select(probe =>
                (Enumerable.Range(0, SplitStoreShape.BaseWays).Sum(w => (int)((store.Sum(LightAt(0, probe.Key, w), 5) & FrameParts) / RayParts)),
                probe.Count(), EntryAt(probe.First(), 2) == asked, alone)));
            store.Keep(eye, frame);
        }
        var (more, one) = (below.Where(b => b.Below && b.Alone).ToArray(), below.Where(b => !(b.Below && b.Alone)).ToArray());
        var said = $"over 8 frames after a change {ones} times a probe's points sent one ray each, {fours} times four each and {apart} times "
            + $"neither, and the points counted {most:0.000} of a ray each at most in a cascade above the finest, and with a change held in one probe of the third "
            + $"{more.Count(b => b.Sent == 4 * b.Points)} of {more.Length} probes below it sent four a point while its ways were alone and {one.Count(b => b.Sent == b.Points)} of "
            + $"{one.Length} sent one elsewhere or after";
        output.WriteLine(said);
        Assert.True(ones > 0 && fours > 0 && apart == 0 && most is > 0 and <= 1 && more.Length > 0 && more.All(b => b.Sent == 4 * b.Points)
            && one.Any(b => b.Below) && one.All(b => b.Sent == b.Points), said);
    }

    [CpuKernelFact]
    public void A_Split_Probes_Points_Send_No_Further_Rays_64_Frames_After_A_Change_Though_Ways_Few_Of_Them_Face_Hold_It()
    {
        // The lit corridor's faces about its lamp past the frames their probes are fresh, with the
        // lamp switched off and the box of its reach changed at the 18th frame, and changed once
        // more 6 frames after. The points send further rays for 64 frames from the last change and
        // one a frame from there on, as in a store nothing changed, while ways that few of a
        // probe's points face are yet to take the 256 rays they hold the change for. Points that
        // sent further rays until those held theirs would go on for hundreds of frames, and a count
        // of frames from the first change would end 6 short.
        var all = CorridorFaces();
        float[] points = [.. Enumerable.Range(0, all.Length / 8).Where(i => all[8 * i] is > 2.5f and < 4.5f).SelectMany(i => all.Skip(8 * i).Take(8))];
        var count = points.Length / 8;
        var eye = new Vector3(0, 1.5f, 0);
        var small = Shape with { Slots = 1024, Cascades = 3 };
        const int First = 18, Changed = 24, Asks = 64;
        var store = new Store(small, [.. CorridorLitBoxes]) { FreshFrames = 16 };
        var sent = new int[Changed + Asks + 8];
        for (int frame = 1; frame <= sent.Length; frame++)
        {
            store.Change = frame is First or Changed ? (new(0, -1, -2.25f), new(7.5f, 4.5f, 2.25f)) : null;
            if (frame == First)
                store.Boxes[8 * 7 + 3] = 0;
            store.Frame(eye, (uint)frame, points, rays: true, keep: false);
            sent[frame - 1] = Enumerable.Range(0, small.CascadeLights(0)).Sum(i => (int)((store.Sum(i, 5) & FrameParts) / RayParts));
            store.Keep(eye, (uint)frame);
            store.Merge(eye, (uint)frame);
        }
        var (within, past) = (sent[First..(Changed + Asks)], sent[(Changed + Asks)..]);
        // The finest ways past their frames alone that hold the change yet.
        var held = Enumerable.Range(0, small.CascadeLights(0)).Count(i => (store.Sum(i, 5) & (AloneBit | 1u << 31)) == 1u << 31);
        var said = $"{count} points send {within.Min()} to {within.Max()} rays a frame from a change to 64 frames after a second and {past.Min()} to {past.Max()} "
            + $"over the 8 past them, {held} ways of the finest cascade yet to take their 256 rays";
        output.WriteLine(said);
        Assert.True(within.Min() > 3 * count && past.All(rays => rays == count) && held > 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Finest_Probe_No_Point_Asks_For_Since_A_Change_Let_Its_Ways_Go_Is_Given_Back()
    {
        // The lit corridor seen whole for 20 frames and then on the side of its middle away from
        // the lamp alone, the lamp switched off at the 24th frame and on again at the 28th, each
        // with the box of its reach changed. The finest probes of the side out of view stand, and
        // those whose ways the box let go would hold them without light, no ray going to them, and
        // a hit that finds them standing would read them dark. So none of them stands two frames
        // after a change, while the probes out of view that hold all their ways stay, and so does
        // every probe the points in view ask for.
        var all = CorridorFaces();
        float[] near = [.. Enumerable.Range(0, all.Length / 8).Where(i => all[8 * i] < -1).SelectMany(i => all.Skip(8 * i).Take(8))];
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, [.. CorridorLitBoxes]) { FreshFrames = 16 };
        var pool = store.Layout()[5];
        // The finest probes standing, whether each was asked for at the frame, and whether it holds
        // ways let go that no point has asked for since.
        (int Asked, int Kept, int Left) Standing(uint frame)
        {
            var (asked, kept, left) = (0, 0, 0);
            for (int e = 0; e < Shape.PoolProbes(0); e++)
            {
                var entry = store.Uints.AsSpan(pool + SplitStoreShape.EntryUints * e, SplitStoreShape.EntryUints);
                if (entry[0] == 0)
                    continue;
                if (entry[1] == frame)
                    asked++;
                else if (entry[11] != 0 && entry[1] <= entry[11])
                    left++;
                else
                    kept++;
            }
            return (asked, kept, left);
        }
        var read = new List<(int Asked, int Kept, int Left)>();
        for (uint frame = 1; frame <= 32; frame++)
        {
            store.Change = frame is 24 or 28 ? (new(0, -1, -2.25f), new(7.5f, 4.5f, 2.25f)) : null;
            if (store.Change != null)
                store.Boxes[8 * 7 + 3] = frame == 24 ? 0 : 5;
            store.Frame(eye, frame, frame <= 20 ? all : near, rays: true);
            if (frame is 23 or 24 or 26 or 32)
                read.Add(Standing(frame));
        }
        var said = $"of the finest probes {string.Join(", ", read.Select(r => $"{r.Asked} asked for, {r.Kept} kept and {r.Left} left without light"))} "
            + "before the lamp goes off, at the frame it does, 2 frames on and 4 after it comes on again";
        output.WriteLine(said);
        Assert.True(read[0].Left == 0 && read[1].Left > 100 && read[2].Left == 0 && read[3].Left == 0
            && read[2].Kept > 100 && read.All(r => r.Asked == read[0].Asked), said);
    }

    [CpuKernelFact]
    public void A_Split_Probe_Above_That_Seeds_Alone_Led_To_Keeps_Few_Of_Their_Rays_And_Stands_As_Long_As_They_Do()
    {
        // The lit corridor seen on one side of its middle for 8 frames, the finest probes of the
        // other side standing as seeds, their first frame's rays the only ones they hold. Then the
        // eye turns to a part of that other side and no hit asks for a seed. The probes above that
        // the points in view now lead to, which seeds alone led to before, keep their light as the
        // mean of SplitFedRays at most at that frame, since it is the seeds'. Those no point leads
        // to stand while their seeds do, though no hit asks for one, since a hit that meets a seed
        // again reads the light it merged from them. Once the seeds are let go they are gone too,
        // though the merge of the probes about them reads them, while those the first side's
        // points led to stand on for an eye that turns back. Where the pools above are full of
        // probes asked for later than they were, those above the seeds stand on and the others go.
        var all = CorridorFaces();
        float[] Between(float low, float high) => [.. Enumerable.Range(0, all.Length / 8).Where(i => all[8 * i] >= low && all[8 * i] <= high).SelectMany(i => all.Skip(8 * i).Take(8))];
        var (first, second) = (Between(-12, -1), Between(4, 8));
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, [.. CorridorLitBoxes]) { FreshFrames = 16 };
        var pool = store.Layout()[5];
        Span<uint> Entry(int e) => store.Uints.AsSpan(pool + SplitStoreShape.EntryUints * e, SplitStoreShape.EntryUints);
        (int, int, int) Cell(int e) => ((int)Entry(e)[4], (int)Entry(e)[5], (int)Entry(e)[6]);
        // The standing entries of a cascade, and the cells of the cascades above that the finest
        // probes given lead up to, each the nearest at twice the spacing.
        int[] Stand(int c) => [.. Enumerable.Range(Shape.PoolFirst(c), Shape.PoolProbes(c)).Where(e => Entry(e)[0] != 0)];
        HashSet<(int Cascade, (int, int, int) Cell)> Led(IEnumerable<int> finest)
        {
            var led = new HashSet<(int, (int, int, int))>();
            foreach (var e in finest)
            {
                var (x, y, z) = Cell(e);
                for (int c = 1; c < Shape.Cascades; c++)
                    led.Add((c, (x, y, z) = ((x + 1) >> 1, (y + 1) >> 1, (z + 1) >> 1)));
            }
            return led;
        }
        void Frame(uint frame, float[] seen, bool seeds)
        {
            store.Run(0, eye, frame, seen, Shape.TableSlots);
            store.Run(1, eye, frame, seen, Shape.Entries);
            store.Run(2, eye, frame, seen, seen.Length / 8);
            store.Run(29, eye, frame, seen, seen.Length / 8);
            foreach (var e in seeds ? Stand(0).Where(e => (int)Entry(e)[4] >= 0) : [])
                (Entry(e)[1], Entry(e)[3]) = (frame, 1);
            for (int c = 0; c + 1 < Shape.Cascades; c++)
                store.Run(3, eye, frame, seen, Shape.PoolProbes(c), c);
            store.Run(9, eye, frame, seen, seen.Length / 8);
            store.Keep(eye, frame);
            store.Merge(eye, frame);
        }
        for (uint frame = 1; frame <= 8; frame++)
            Frame(frame, frame == 1 ? all : first, true);
        var seen = Led(Stand(0).Where(e => Entry(e)[3] == 0));
        int[] Above() => [.. Enumerable.Range(1, Shape.Cascades - 1).SelectMany(Stand)];
        (int, (int, int, int)) At(int e) => (Enumerable.Range(1, Shape.Cascades - 1).Last(c => Shape.PoolFirst(c) <= e), Cell(e));
        var before = Above().Where(e => !seen.Contains(At(e))).ToHashSet();
        Frame(9, second, false);
        var led = Led(Stand(0).Where(e => Entry(e)[1] == 9));
        var turned = before.Where(e => led.Contains(At(e))).ToArray();
        var kept = turned.Count(e => Entry(e)[9] != 9 || Entry(e)[10] != 4);
        int Left() => Above().Count(e => !seen.Contains(At(e)) && !led.Contains(At(e)));
        for (uint frame = 10; frame <= 28; frame++)
            Frame(frame, second, false);
        var held = Left();
        var (uints, aside) = (store.Uints.ToArray(), before.Where(e => !led.Contains(At(e))).ToArray());
        foreach (var e in Stand(0).Where(e => Entry(e)[3] != 0))
            Entry(e)[0] = 0;
        for (uint frame = 29; frame <= 34; frame++)
            Frame(frame, second, false);
        var (left, stands) = (Left(), Above().Count(e => seen.Contains(At(e)) && !led.Contains(At(e))));
        uints.CopyTo(store.Uints, 0);
        var later = new List<int>();
        for (int c = 1; c < Shape.Cascades; c++)
            foreach (var e in Enumerable.Range(Shape.PoolFirst(c), Shape.PoolProbes(c)).Where(e => Entry(e)[0] == 0))
            {
                var (x, y, z) = (later.Count % 100, 60, later.Count / 100);
                Entry(e).Clear();
                (Entry(e)[0], Entry(e)[1], Entry(e)[2]) = ((uint)(c + 1) << 27 | (uint)x << 18 | (uint)y << 9 | (uint)z, 18, 1);
                (Entry(e)[4], Entry(e)[5], Entry(e)[6]) = ((uint)x, (uint)y, (uint)z);
                later.Add(e);
            }
        var keys = aside.Concat(later).ToDictionary(e => e, e => Entry(e)[0]);
        for (uint frame = 29; frame <= 30; frame++)
            Frame(frame, second, false);
        var (pressed, others) = (aside.Count(e => Entry(e)[0] == keys[e]), later.Count(e => Entry(e)[0] == keys[e]));
        var said = $"of {before.Count} probes above the finest that seeds alone led to {turned.Length} come to hold the rays of points in view as the eye turns, "
            + $"{kept} of them keeping more than 4 of the seeds' rays, and {held} that no point leads to stand 20 frames on beside their seeds and {left} once those are gone, beside {stands} that the points seen before did, "
            + $"where in full pools {pressed} of them stand on beside their seeds and {others} of the {later.Count} probes asked for later than they were";
        output.WriteLine(said);
        Assert.True(pressed == held && others == 0 && before.Count > turned.Length && turned.Length > 20 && kept == 0 && held == before.Count - turned.Length && left == 0 && stands > 20, said);
    }

    [CpuKernelFact]
    public void A_Split_Probe_A_Full_Pool_Refuses_Stands_In_The_Entry_Of_One_No_Seen_Point_Leads_To()
    {
        // The lit corridor seen on one side for 20 frames, every entry the pools have left filled
        // with probes no point in view leads to, asked for from 2 to 16 frames before or, below the
        // coarsest cascade, at the frame before alike, as after a cut from a view that asked for
        // all of them. Then the eye sees a part of that side and the other, which asks for more
        // probes than the pools keep free. Every probe the points in view lead to stands in that
        // frame, those that stood before in the entries they held, and no entry stands for two
        // keys. The coarsest pool serves none, so it keeps room for all the view asks of it.
        var all = CorridorFaces();
        float[] Between(float low, float high) => [.. Enumerable.Range(0, all.Length / 8).Where(i => all[8 * i] >= low && all[8 * i] <= high).SelectMany(i => all.Skip(8 * i).Take(8))];
        var (first, second) = (Between(-12, 0), Between(-4, 9));
        var (eye, shape) = (new Vector3(0, 1.5f, 0), new SplitStoreShape { Slots = 2048, Spacing = 0.5f, Cascades = 6 });
        foreach (var together in new[] { false, true })
        {
            var store = new Store(shape, [.. CorridorLitBoxes]) { FreshFrames = 16 };
            var (table, pool) = (store.Layout()[4], store.Layout()[5]);
            var asks = table + 2 * shape.TableSlots;
            Span<uint> Entry(uint e) => store.Uints.AsSpan(pool + SplitStoreShape.EntryUints * (int)e, SplitStoreShape.EntryUints);
            for (uint frame = 1; frame <= 20; frame++)
                store.Frame(eye, frame, first, rays: true);
            var filled = 0;
            for (int c = 0; c < shape.Cascades; c++)
                foreach (var e in Enumerable.Range(shape.PoolFirst(c), shape.PoolProbes(c)).Select(e => (uint)e).Where(e => Entry(e)[0] == 0))
                {
                    var (x, z) = ((uint)filled % 100, (uint)filled / 100);
                    Entry(e).Clear();
                    (Entry(e)[0], Entry(e)[1], Entry(e)[2]) = ((uint)(c + 1) << 27 | x << 18 | 60 << 9 | z, together && c + 1 < shape.Cascades ? 20 : 5 + (uint)filled % 15, 1);
                    (Entry(e)[4], Entry(e)[5], Entry(e)[6]) = (x, 60, z);
                    filled++;
                }
            var before = store.Keys();
            store.Frame(eye, 21, second);
            var slots = Enumerable.Range(0, shape.TableSlots).Select(s => (Key: store.Uints[table + 2 * s], Entry: store.Uints[table + 2 * s + 1],
                Askers: store.Uints[asks + SplitStoreShape.AskUints * s + SplitStoreShape.AskUints - 1])).Where(s => s.Key != 0).ToArray();
            var held = slots.Where(s => s.Entry < shape.Entries).ToDictionary(s => s.Key, s => s.Entry);
            // The keys the points in view lead to, each finest probe's with askers and those of the
            // nearest probes above it.
            var led = new HashSet<uint>();
            foreach (var key in slots.Where(s => s.Askers != 0 && s.Key >> 27 == 1).Select(s => s.Key))
            {
                var (x, y, z) = ((int)(key << 5) >> 23, (int)(key << 14) >> 23, (int)(key << 23) >> 23);
                led.Add(key);
                for (uint c = 2; c <= shape.Cascades; c++)
                {
                    (x, y, z) = ((x + 1) >> 1, (y + 1) >> 1, (z + 1) >> 1);
                    led.Add(c << 27 | ((uint)x & 511) << 18 | ((uint)y & 511) << 9 | (uint)z & 511);
                }
            }
            var refused = Enumerable.Range(0, shape.Cascades).Select(c => SplitStoreShape.Refused(store.Uints, c)).ToArray();
            var (missing, moved) = (led.Count(k => !held.ContainsKey(k)), led.Count(k => before.TryGetValue(k, out var b) && held.TryGetValue(k, out var e) && e != b.Entry));
            var wrong = held.Count(h => Entry(h.Value)[0] != h.Key || Entry(h.Value)[1] != 21 && led.Contains(h.Key));
            var said = $"with the pools full of probes asked for {(together ? "the frame" : "2 to 16 frames")} before, of {led.Count} probes the points in view lead to {missing} do not stand and {moved} left their entries, "
                + $"{string.Join(", ", refused)} by cascade refused a free one, {held.Count - held.Values.Distinct().Count()} entries stand for two keys and {wrong} for a key not theirs";
            output.WriteLine(said);
            Assert.True(missing == 0 && moved == 0 && wrong == 0 && held.Values.Distinct().Count() == held.Count && refused[0] > 100 && refused[^1] == 0 && (!together || refused[..^1].All(r => r > 0)), said);
        }
    }

    [CpuKernelFact]
    public void A_Split_Store_Is_The_Same_To_The_Bit_Where_Every_Second_Exchange_Writes_Nothing()
    {
        // The lit corridor seen from an eye that walks along it, once through exchanges that always
        // write and once through ones that every second time write nothing and still give the value
        // they expected. Hits ahead of the seen part ask for seeds while the pools have room, and
        // from frame 13 the eye sees more than they hold, so probes are taken, refused, served in
        // another's entry, kept and let go, and seeds taken. A claim that trusts the value alone
        // leaves its probe out of the table.
        var all = CorridorFaces();
        float[] Between(float low, float high) => [.. Enumerable.Range(0, all.Length / 8).Where(i => i % 3 == 0 && all[8 * i] >= low && all[8 * i] <= high).SelectMany(i => all.Skip(8 * i).Take(8))];
        var shape = new SplitStoreShape { Slots = 256, Spacing = 0.5f, Cascades = 5 };
        var (sure, weak) = (new Store(shape, [.. CorridorLitBoxes]) { FreshFrames = 16 }, new Store(shape, [.. CorridorLitBoxes]) { FreshFrames = 16, Weak = true });
        var (table, pool) = (sure.Layout()[4], sure.Layout()[5]);
        var (refused, seeds, fed) = (new int[shape.Cascades], 0, 0);
        for (uint frame = 1; frame <= 24; frame++)
        {
            var x = -8 + 0.5f * frame;
            var (eye, seen, hit) = (new Vector3(x, 1.5f, 0), Between(x - 0.5f, x + (frame <= 12 ? 0.5f : 6)), Between(x + 2, x + 3));
            foreach (var store in new[] { sure, weak })
            {
                store.Frame(eye, frame, seen, rays: true);
                store.Seed(eye, frame, hit);
            }
            for (int c = 0; c < shape.Cascades; c++)
                refused[c] += SplitStoreShape.Refused(sure.Uints, c);
            seeds += Enumerable.Range(0, shape.PoolProbes(0)).Count(e => sure.Uints[pool + SplitStoreShape.EntryUints * e] != 0 && sure.Uints[pool + SplitStoreShape.EntryUints * e + 3] != 0);
            fed += Enumerable.Range(shape.PoolFirst(1), shape.PoolProbes(1)).Count(e => sure.Uints[pool + SplitStoreShape.EntryUints * e] != 0 && sure.Uints[pool + SplitStoreShape.EntryUints * e + 3] != 0);
            var keys = Enumerable.Range(0, shape.TableSlots).Select(s => weak.Uints[table + 2 * s]).Where(k => k != 0).ToArray();
            var lost = weak.Keys().Keys.Except(keys).Count();
            var apart = Enumerable.Range(0, shape.Uints).Count(i => sure.Uints[i] != weak.Uints[i]);
            var said = $"at frame {frame} {apart} uints of {shape.Uints} differ, {lost} probes of the pools stand in no slot and {keys.Length - keys.Distinct().Count()} keys in two";
            Assert.True(apart == 0 && lost == 0 && keys.Distinct().Count() == keys.Length && sure.LightSums.AsSpan().SequenceEqual(weak.LightSums)
                && sure.RaySums.AsSpan().SequenceEqual(weak.RaySums) && sure.Light.AsSpan().SequenceEqual(weak.Light), said);
        }
        var hash = 14695981039346656037ul;
        foreach (var u in sure.Uints.Concat(sure.LightSums).Concat(sure.RaySums).Concat(sure.Light.Select(BitConverter.SingleToUInt32Bits)))
            hash = (hash ^ u) * 1099511628211ul;
        output.WriteLine($"over 24 frames {string.Join(", ", refused)} probes were refused by cascade, {seeds} seeds stood and {fed} probes of cascade 1 that seeds alone fed, the store's hash {hash:x}");
        Assert.True(refused[0] > 0 && seeds > 0 && fed > 0, "the walk refuses no probe or takes no seed");
    }

    [CpuKernelFact]
    public void A_Claim_Whose_Exchanges_All_Write_Nothing_Takes_No_Probe()
    {
        // Seen points and hits ask for probes whose keys find their slots and whose entries no
        // exchange writes, so none is taken, by a point or by an ask.
        var shape = new SplitStoreShape { Slots = 256, Spacing = 0.5f, Cascades = 5 };
        var store = new Store(shape, [.. CorridorLitBoxes]) { Barred = true };
        var all = CorridorFaces();
        float[] seen = [.. Enumerable.Range(0, all.Length / 8).Where(i => MathF.Abs(all[8 * i]) < 1).SelectMany(i => all.Skip(8 * i).Take(8))];
        store.Frame(new(0, 1.5f, 0), 1, seen);
        var (table, pool) = (store.Layout()[4], store.Layout()[5]);
        int keys = Enumerable.Range(0, shape.TableSlots).Count(s => store.Uints[table + 2 * s] != 0);
        int taken = Enumerable.Range(0, shape.Entries).Count(e => store.Uints[pool + SplitStoreShape.EntryUints * e] != 0);
        output.WriteLine($"{keys} keys stand in the table and {taken} entries are taken");
        Assert.True(keys > 0 && taken == 0, $"{taken} entries are taken for {keys} keys though no exchange gave a key its entry");
    }

    [CpuKernelFact]
    public void A_Split_Ways_Keep_The_Mean_Of_Their_Rays_And_Follow_It_By_Their_Count()
    {
        // Over the 31st and 32nd frames in the lit corridor each way its rays reach takes the mean
        // of light, of the share let through and of the share that left the world of the rays its
        // kept light is the mean of and the frame's, a way taking frames alone after a change takes
        // the frame's mean as a fresh way does, a probe's way taking them from its taking until
        // their cascade's light holds still takes the mean of the rays its frames that read still
        // brought, as the low 8 bits of its squares count them, or the frame's alone where it reads
        // moving, a way no ray reached keeps what it held, and the sums are emptied with the count
        // of rays the kept light is the mean of left above the frame's. Over 32 frames
        // the rays reach most of the finest cascade's ways, and a way whose count would pass the
        // cap moves by a share of one over the cap a ray.
        var points = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        var own = Shape.OwnLights;
        float worst = 0;
        var (fresh, followed, held) = (0, 0, 0);
        for (uint frame = 1; frame <= 30; frame++)
            store.Frame(eye, frame, points, rays: true);
        for (uint frame = 31; frame <= 32; frame++)
        {
            store.Frame(eye, frame, points, rays: true, keep: false);
            var sums = store.Sums(own);
            var before = store.Light[..(4 * own)];
            var probes = store.Probes(eye, frame);
            var keys = store.Keys();
            var takenNow = keys.Values.Where(v => v.Taken == frame).Select(v => v.Entry).ToHashSet();
            var still = Enumerable.Range(0, Shape.Cascades).Select(c => Still(store, c, frame)).ToArray();
            store.Keep(eye, frame);
            foreach (var (entry, _, cascade) in probes)
                for (int way = 0; way < SplitStoreShape.BaseWays << 2 * cascade; way++)
                {
                    var i = LightAt(cascade, entry, way);
                    var counts = sums[WayUints * i + 5];
                    var n = counts & FrameParts;
                    var alone = (counts & AloneBit) != 0;
                    var taking = alone && (counts >> CountBits & 0x1FF) > TakenFrames;
                    var rays = takenNow.Contains(entry) || alone && !(taking && (n == 0 || still[cascade])) ? 0
                        : taking ? RayParts * (sums[WayUints * i + 6] & 0xFF) + (counts >> CountBits + 9 & 7) : counts >> CountBits;
                    var after = n == 0 ? rays : Math.Min(rays + n, RayParts * KeptRays);
                    worst = MathF.Max(worst, Kept(store, i, sums, before, takenNow.Contains(entry), after));
                    if (n == 0)
                        held++;
                    else if (rays == 0)
                        fresh++;
                    else
                        followed++;
                }
        }
        var finest = store.Probes(eye, 32).Where(p => p.Cascade == 0).ToList();
        var known = finest.Sum(p => Enumerable.Range(0, SplitStoreShape.BaseWays).Count(w => store.Light[4 * LightAt(0, p.Entry, w) + 3] >= 0));
        var share = known / (float)(finest.Count * SplitStoreShape.BaseWays);

        // Each known finest way handed sums of 10 rays of light 3, half let through and a quarter
        // let leave the world, as though it were the mean of KeptRays less 4, so its count passes
        // the cap.
        store.Frame(eye, 33, points, keep: false);
        var capped = finest.SelectMany(p => Enumerable.Range(0, SplitStoreShape.BaseWays).Select(w => LightAt(0, p.Entry, w)))
            .Where(i => store.Light[4 * i + 3] >= 0).ToList();
        foreach (var i in capped)
        {
            for (int k = 0; k < 5; k++)
                store.Sum(i, k) = k < 3 ? 10 * 3 * 1024u : k == 3 ? 10 * 256u : 10 * 512u;
            store.Sum(i, 5) = RayParts * (KeptRays - 4) << CountBits | RayParts * 10;
        }
        var (capSums, capBefore) = (store.Sums(own), store.Light[..(4 * own)]);
        store.Keep(eye, 33);
        var worstCapped = capped.Max(i => Kept(store, i, capSums, capBefore, false, RayParts * KeptRays));
        var said = $"over two frames {fresh} ways took their rays' mean, {followed} moved toward it and {held} kept their light, each "
            + $"within {worst:0.000000} of it, over 32 frames the rays reached {share:0.000} of the finest cascade's ways, and "
            + $"{capped.Count} ways past the cap moved by a share of one over it a ray within {worstCapped:0.000000}";
        output.WriteLine(said);
        Assert.True(worst < 1e-5f && worstCapped < 1e-5f && fresh > 0 && followed > 0 && held > 0 && capped.Count > 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Way_A_Change_Lets_Go_Takes_Frames_Alone_While_Its_Cascade_Moves_Then_Weighs_Its_Frames_Alike_Until_It_Holds_256_Rays()
    {
        // Each known way of the finest cascade's probes in the lit corridor after 32 frames is
        // handed sums of 8 rays at each of 48 frames more, the first of which names a box about
        // the corridor as changed, of light k at the kth frame up to the 12th, 12 at the 13th and
        // 14th and two below k after, but for the 4th, which brings none. Each way lets its light
        // and history go and takes the light of each frame alone, the 4th keeping the 3rd's, and
        // from the 6th (SplitAloneFrames) only while the frame before moved the light of its
        // cascade's ways taking frames alone (splitSettleAt). The 5th reads the 4th's sums, which
        // hold no move, and takes its light alone since it comes before the 6th. The 13th brings
        // the 12th's light, so the 14th reads no move, takes its light alone and ends the frames
        // taken so, and the way weighs the frames from it alike, so after the 45th it holds their
        // mean, 27.5, of 256 rays. Its count holds the frames it has left to take alone of the 64
        // a change opens (SplitLetGoFrames) and their mark while it takes them, its rays after
        // them, the mark of the change until it holds 256 rays and of its let-go to the end of the
        // first frame's turn (SplitLookFrames), its light at each frame as that rule moves it.
        var points = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        for (uint frame = 1; frame <= 32; frame++)
            store.Frame(eye, frame, points, rays: true);
        var finest = store.Probes(eye, 32).Where(p => p.Cascade == 0).ToList();
        var known = finest.SelectMany(p => Enumerable.Range(0, SplitStoreShape.BaseWays).Select(w => LightAt(0, p.Entry, w)))
            .Where(i => store.Light[4 * i + 3] >= 0).ToList();
        var (kept, held, frames, worst, fifth, sixth, last, moved) = (0f, 0u, 0u, 0f, 0f, 0f, 0f, 0f);
        var (marks, changed, ended) = (true, false, 0u);
        for (uint k = 1; k <= 48; k++)
        {
            var rays = k == 4 ? 0u : 8u;
            var lit = k <= 12 ? k : k <= 14 ? 12 : k - 2;
            store.Frame(eye, 32 + k, points, keep: false);
            foreach (var i in known)
            {
                for (int c = 0; c < 3; c++)
                    store.Sum(i, c) = rays * lit * 1024;
                store.Sum(i, 5) = store.Sum(i, 5) & ~FrameParts | RayParts * rays;
            }
            store.Change = k == 1 ? (new(-61, -1, -2.25f), new(61, 4.5f, 2.25f)) : null;
            store.Keep(eye, 32 + k);
            var left = k == 1 ? LetGoFrames : frames;
            var alone = k > 1 && left > 0;
            var settled = rays > 0 && left > 0 && left + AloneFrames <= LetGoFrames + 1 && moved == 0;
            moved = alone && rays > 0 ? lit - kept : 0;
            held = left > 0 ? 0 : held;
            if (rays > 0)
            {
                held = Math.Min(held + rays, KeptRays);
                kept += (lit - kept) * rays / held;
            }
            var window = left > 0 && !(rays > 0 && (left == 1 || settled));
            ended = left > 0 && !window ? k : ended;
            frames = window ? Math.Max(left, 2) - 1 : 0;
            changed = (k == 1 || changed) && (window || held < KeptRays);
            var counted = (window ? frames << CountBits | 1u << 30 : RayParts * held << CountBits) | (changed ? 1u << 31 : 0) | (k <= 4 ? 1u << 29 : 0);
            worst = MathF.Max(worst, known.Max(i => MathF.Abs(store.Light[4 * i] - kept) / kept));
            marks &= known.All(i => store.Sum(i, 5) == counted);
            if (k == 5)
                fifth = known.Max(i => MathF.Abs(store.Light[4 * i] - 5));
            if (k == 6)
                sixth = known.Max(i => MathF.Abs(store.Light[4 * i] - 6));
            if (k == 45)
                last = known.Max(i => MathF.Abs(store.Light[4 * i] - 27.5f));
        }
        var said = $"{known.Count} ways let go kept within {fifth:0.000000} of 5 after the 5th frame, {sixth:0.000000} of 6 after "
            + $"the 6th and {last:0.000000} of 27.5 after the 45th, ended their frames taken alone at the {ended}th, each frame "
            + $"within {worst:0.000000} of the rule's light as a share of it, and {(marks ? "held" : "did not hold")} the frames "
            + "left, the marks and the rays";
        output.WriteLine(said);
        Assert.True(known.Count > 9 && ended == 14 && changed == false && fifth < 1e-5f && sixth < 1e-5f && last < 1e-4f
            && worst < 1e-5f && marks, said);
    }

    [CpuKernelFact]
    public void A_Split_Probe_Taken_Weighs_Alike_The_Rays_Of_Its_Frames_Alone_That_Read_Still_And_Starts_Again_After_One_That_Reads_Moving()
    {
        // Each way of the probes of the two finest cascades that the lit corridor's first frame
        // takes is handed sums of 8, 24, none and 32 rays of light 2, 6, 0 and 9 at its first four
        // frames, where the sums of how far each cascade's ways taking frames alone moved
        // (splitSettleAt) read still at each but cascade 1's at the second, which reads moving. A
        // way of the finest weighs the rays of its frames alike, the third keeping the second's
        // light, and the fourth, past the fewest a probe taken takes alone (SplitTakenLeast),
        // reads still and ends them, so it holds 7, the mean of all 64 rays. A way of cascade 1
        // takes the second frame's light alone and counts none of its rays, so it ends at the
        // fourth frame's light alone, 9 of 32 rays. Each holds the frames it has left to take alone
        // of those a probe taken opens and their mark while it takes them, its rays after them,
        // and the rays of its frames that read still in the low 8 bits of its squares while it
        // takes frames alone.
        var points = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        var (lit, rays) = (new float[] { 2, 6, 0, 9 }, new uint[] { 8, 24, 0, 32 });
        uint Left(uint k) => TakenFrames + LetGoFrames - k;
        // The light, the count and the rays counted in the low 8 bits of the squares each way of
        // the two cascades holds after each frame.
        (float Light, uint Counted, uint Low)[][] want =
        [
            [(2, Left(1) << CountBits | AloneBit, 8), (5, Left(2) << CountBits | AloneBit, 32), (5, Left(3) << CountBits | AloneBit, 32), (7, RayParts * 64 << CountBits, 0)],
            [(2, Left(1) << CountBits | AloneBit, 8), (6, Left(2) << CountBits | AloneBit, 0), (6, Left(3) << CountBits | AloneBit, 0), (9, RayParts * 32 << CountBits, 0)],
        ];
        List<(int Way, int Cascade)> ways = [];
        var (worst, marks) = (0f, true);
        for (uint k = 1; k <= 4; k++)
        {
            store.Frame(eye, k, points, keep: false);
            if (k == 1)
            {
                var taken = store.Keys().Values.Where(v => v.Taken == 1).Select(v => v.Entry).ToHashSet();
                ways = [.. store.Probes(eye, 1).Where(p => p.Cascade < 2 && taken.Contains(p.Entry))
                    .SelectMany(p => Enumerable.Range(0, SplitStoreShape.BaseWays << 2 * p.Cascade).Select(w => (LightAt(p.Cascade, p.Entry, w), p.Cascade)))];
            }
            foreach (var (i, cascade) in ways)
            {
                for (int c = 0; c < 3; c++)
                    store.Sum(i, c) = (uint)(rays[k - 1] * lit[k - 1] * 1024) * (cascade == 0 ? 1 : RayParts);
                store.Sum(i, 5) = store.Sum(i, 5) & ~FrameParts | RayParts * rays[k - 1];
            }
            for (int c = 0; c < 2; c++)
            {
                var at = store.Uints.Length - SettleUints + SettleUints / 3 * (int)((k + 2) % 3) + 8 * c;
                for (int j = 0; j < 8; j++)
                    store.Uints[at + j] = c == 1 && k == 2 && (j == 0 || j == 2) ? 100 * 1024u : 0;
            }
            store.Keep(eye, k);
            foreach (var (i, c) in ways)
            {
                var (light, counted, low) = want[c][k - 1];
                worst = MathF.Max(worst, MathF.Abs(store.Light[4 * i] - light) / light);
                marks &= store.Sum(i, 5) == counted && (store.Sum(i, 6) & 0xFF) == low;
            }
        }
        var (finest, above) = (ways.Count(w => w.Cascade == 0), ways.Count(w => w.Cascade == 1));
        var said = $"{finest} ways of the finest cascade and {above} of cascade 1 taken at the first frame kept within {worst:0.000000} "
            + $"of the rule's light as a share of it at each of four frames, and {(marks ? "held" : "did not hold")} the frames left, "
            + "the marks and the rays";
        output.WriteLine(said);
        Assert.True(finest > 0 && above > 0 && worst < 1e-5f && marks, said);
    }

    [CpuKernelFact]
    public void A_Split_Cascades_Sums_Of_How_Far_Its_Ways_Taking_Frames_Alone_Moved_Read_Whole_Past_A_Uint()
    {
        // Each known way of the finest cascade's probes in the lit corridor after 32 frames, and
        // the first 16,384 of cascade 1's, is let go by a change and handed sums of 8 rays of light
        // 1 and k 32nds at the kth frame after, so each moves up by a 32nd a frame and each frame
        // before the 6th reads its cascade as moving. At the 6th frame, the first whose ways end
        // their frames taken alone where the frame before held still (SplitAloneFrames), the
        // finest's sum of the light its ways brought and cascade 1's sum of the squares of their
        // moves start short of 2^32 by about half what the frame adds to them, so the adds pass the
        // first uint of each sum and carry into the uint four past it (splitAddCarried). Read
        // whole, the finest's move lies within SplitSettleShare of its light and cascade 1's within
        // SplitSettleSpreads times the root of its squares, so the 7th frame ends their frames
        // taken alone, where the first uint of either sum read alone holds a part of what the frame
        // added and reads its cascade as moving. Only cascade 1's first 16,384 ways are handed
        // rays, so their moves lie within SplitSettleSpreads times the root of squares that passed
        // 2^32 once.
        var points = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        for (uint frame = 1; frame <= 32; frame++)
            store.Frame(eye, frame, points, rays: true);
        var probes = store.Probes(eye, 32);
        List<int> Known(int cascade, int most) => [.. probes.Where(p => p.Cascade == cascade)
            .SelectMany(p => Enumerable.Range(0, SplitStoreShape.BaseWays << 2 * cascade).Select(w => LightAt(cascade, p.Entry, w)))
            .Where(i => store.Light[4 * i + 3] >= 0).Take(most)];
        List<int>[] known = [Known(0, int.MaxValue), Known(1, 16384)];
        var handed = known[0].Concat(known[1]).ToList();
        // The sums the 6th frame adds to, eight uints a cascade, sum k of cascade c read whole or
        // as its first uint alone, and whether they read cascade c as still by keepSplitLight's
        // rule, its moves up less its moves down within SplitSettleShare of its light or
        // SplitSettleSpreads times the root of its squares.
        var sixth = store.Uints.Length - SettleUints + SettleUints / 3 * (int)((32 + 6) % 3);
        double Settle(int c, int k, bool whole) =>
            store.Uints[sixth + 8 * c + k] + (whole ? 4294967296.0 * store.Uints[sixth + 8 * c + k + 4] : 0);
        bool Still(int c, bool whole) => Math.Abs(Settle(c, 0, whole) - Settle(c, 1, whole))
            <= Math.Max(0.005 * Settle(c, 2, whole), 3 * Math.Sqrt(Settle(c, 3, whole) * 1024));
        bool Alone(int i) => (store.Sum(i, 5) & AloneBit) != 0;
        var (aloneThroughSixth, endedAtSeventh, light, squares) = (true, false, 0u, 0u);
        var (whole, cut) = ((false, false), (true, true));
        for (uint k = 1; k <= 7; k++)
        {
            store.Frame(eye, 32 + k, points, keep: false);
            foreach (var i in handed)
            {
                for (int c = 0; c < 3; c++)
                    store.Sum(i, c) = 8 * (1024 + 32 * k) * (i < Shape.CascadeLights(0) ? 1 : RayParts);
                store.Sum(i, 5) = store.Sum(i, 5) & ~FrameParts | 8 * RayParts;
            }
            store.Change = k == 1 ? (new(-61, -1, -2.25f), new(61, 4.5f, 2.25f)) : null;
            if (k == 6)
            {
                store.Uints[sixth + 2] = (uint)(4294967296L - 608L * known[0].Count);
                store.Uints[sixth + 8 + 3] = (uint)(4294967296L - known[1].Count / 2);
            }
            store.Keep(eye, 32 + k);
            if (k > 1 && k < 7)
                aloneThroughSixth &= handed.All(Alone);
            if (k == 6)
                (light, squares, whole, cut) = (store.Uints[sixth + 2 + 4], store.Uints[sixth + 8 + 3 + 4],
                    (Still(0, true), Still(1, true)), (Still(0, false), Still(1, false)));
            if (k == 7)
                endedAtSeventh = !handed.Any(Alone);
        }
        var said = $"{known[0].Count} ways of the finest and {known[1].Count} of cascade 1 "
            + $"{(aloneThroughSixth ? "took" : "did not take")} frames alone through the 6th and "
            + $"{(endedAtSeventh ? "ended" : "did not end")} them at the 7th, the finest's light passing its first uint "
            + $"{light} times and cascade 1's squares {squares} times, read whole as still at the finest {whole.Item1} and "
            + $"cascade 1 {whole.Item2} and by the first uint alone {cut.Item1} and {cut.Item2}";
        output.WriteLine(said);
        Assert.True(known[0].Count > 9 && known[1].Count > 9 && aloneThroughSixth && light == 1 && squares == 1
            && whole == (true, true) && cut == (false, false) && endedAtSeventh, said);
    }

    [CpuKernelFact]
    public void A_Split_Way_Whose_Ray_Meets_A_Face_Lit_Through_A_Way_A_Change_Let_Go_Is_Let_Go_The_Frame_After()
    {
        // The lit corridor after 31 frames of rays is read at the 32nd, the last of a turn
        // (SplitLookFrames), with every way of the probes' own light marked by the merge before
        // (splitMarkAt), as if a change had let ways go SplitMarkFrames frames before, and then
        // given a box across its middle as changed at the 33rd. The marks past that bound let no
        // way go, and the 32nd takes them back. The ways whose rays may cross the box are let go at
        // its frame, and the merge marks each way whose merged light holds their light, a mark that
        // stands to the turn's last frame or past it. At the 34th, with no box, each way that holds
        // no mark of a change and whose ray met a face lit through a finest way so marked is let go
        // in turn, so ways no box crossed are let go, none of them let go at the 33rd, and the ways
        // so let go fall to under a tenth of the first by the 41st.
        var points = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        for (uint frame = 1; frame <= 31; frame++)
            store.Frame(eye, frame, points, rays: true);
        var words = (Shape.OwnLights + 31) / 32;
        var marks = store.Uints.Length - SettleUints - 3 - 3 * words;
        var still = store.Uints[marks] == 0 && store.Uints[marks + 1] == 0 && store.Uints[marks + 2] == 0;
        // A way let go at the frame holds the mark of its let-go (SplitLetGoBit), which stands to
        // the turn's end, and all but one of the frames alone it is given (SplitLetGoFrames).
        List<int> LetGo() => [.. Enumerable.Range(0, Shape.OwnLights).Where(i => (store.Sum(i, 5) & 1u << 29) != 0 && (store.Sum(i, 5) >> CountBits & 0x1FF) == 63)];
        (store.Uints[marks + 1], store.Uints[marks + 2]) = (32, 0);
        Array.Fill(store.Uints, uint.MaxValue, marks + 3, words);
        store.Frame(eye, 32, points, rays: true);
        var past = LetGo().Count;
        store.Change = (new(-1, -1, -2.25f), new(1, 4.5f, 2.25f));
        store.Frame(eye, 33, points, rays: true);
        var crossed = LetGo();
        store.Change = null;
        var counts = new List<int>();
        var followed = new List<int>();
        for (uint frame = 34; frame <= 41; frame++)
        {
            store.Frame(eye, frame, points, rays: true);
            var letGo = LetGo();
            if (frame == 34)
                followed = letGo;
            counts.Add(letGo.Count);
        }
        var again = followed.Intersect(crossed).Count();
        var said = $"a still store {(still ? "let none go" : "let ways go")}, marks past the bound let {past} go, the box let {crossed.Count} ways "
            + $"go, {followed.Count} more went the frame after, {again} of them let go before, and the frames after let go {string.Join(", ", counts)}";
        output.WriteLine(said);
        Assert.True(still && past == 0 && crossed.Count > 0 && followed.Count > 0 && again == 0 && 10 * counts[^1] < counts[0], said);
    }

    [CpuKernelFact]
    public void A_Split_Way_Whose_Frames_Sum_Past_Its_Spreads_Starts_Again_From_The_Frame()
    {
        // Each way of the finest cascade's probes in the lit corridor handed a kept light of 1,
        // the mean of 64 rays, the mean of its frames' squares 1.01, so its frames' light lies a
        // tenth about it, a sum of its frames past it, and a frame of light, in a store whose ways
        // let their history go past 5 spreads. Each frame's spread is at least a quarter of the
        // greater light, so a frame of 3 lies 2 spreads past it at most and adds 1.5 to the sum,
        // and from a sum of 4 the way starts again, its 2 rays counted of 8 and its 8 rays alone. A
        // frame of 0.25 does the same from a sum of 4 darker. A frame of 1.25 adds 0.3 to the sum
        // and one of 1.05 takes 0.31 from it, moving the way by its share of the rays, and a way
        // of 8 rays, fewer than SplitAgreeRays, or a store whose ways keep their history always
        // moves by its share with its sum emptied.
        var points = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        (int Ways, float Worst) Case(float spread, uint held, float light, uint rays, float past, uint after, float wantPast)
        {
            var store = new Store(Shape, CorridorLitBoxes) { AgreeSpread = spread };
            store.Frame(eye, 1, points, rays: true);
            store.Frame(eye, 2, points, keep: false);
            var ways = store.Probes(eye, 2).Where(p => p.Cascade == 0)
                .SelectMany(p => Enumerable.Range(0, SplitStoreShape.BaseWays).Select(w => LightAt(0, p.Entry, w))).ToList();
            var handed = spread > 0 ? unchecked((uint)(int)MathF.Round(past / spread * 127)) & 0xFF : 0;
            foreach (var i in ways)
            {
                (store.Light[4 * i], store.Light[4 * i + 1], store.Light[4 * i + 2], store.Light[4 * i + 3]) = (1, 1, 1, 0.5f);
                for (int k = 0; k < 3; k++)
                    store.Sum(i, k) = (uint)(rays * light * 1024);
                store.Sum(i, 3) = 0;
                store.Sum(i, 4) = rays * 512;
                store.Sum(i, 5) = RayParts * held << CountBits | RayParts * rays;
                store.Sum(i, 6) = BitConverter.SingleToUInt32Bits(1.01f) & 0xFFFFFF00 | handed;
                store.Sum(i, 7) = 0;
            }
            store.Keep(eye, 2);
            var share = (float)rays / after;
            var (want, squares) = (1 + (light - 1) * share, 1.01f + (light * light - 1.01f) * share);
            var worst = ways.Max(i =>
            {
                var kept = BitConverter.UInt32BitsToSingle(store.Sum(i, 6) & 0xFFFFFF00);
                var sum = spread > 0 ? unchecked((sbyte)(store.Sum(i, 6) & 0xFF)) / 127f * spread : 0;
                // The squares lose the low 8 bits the sum holds, a part in 32,768 at most, so
                // they are held to ten times the light's bound.
                return store.Sum(i, 5) != RayParts * after << CountBits || MathF.Abs(sum - wantPast) > Math.Max(spread, 1) / 127 ? float.PositiveInfinity
                    : MathF.Max(MathF.Max(MathF.Abs(store.Light[4 * i] - want) / want, MathF.Abs(store.Light[4 * i + 3] - 0.5f)),
                        MathF.Abs(kept - squares) / squares / 10);
            });
            return (ways.Count, worst);
        }
        var cases = new[]
        {
            ("a frame of 3 of 2 rays from a sum of 4 starts again of 8", Case(5, 64, 3, 2, 4, 8, 0)),
            ("a frame of 3 of 8 rays from a sum of 4 starts again from the frame", Case(5, 64, 3, 8, 4, 8, 0)),
            ("a frame of 0.25 from a sum of 4 darker starts again of 8", Case(5, 64, 0.25f, 2, -4, 8, 0)),
            ("a frame of 3 from no sum adds 1.5", Case(5, 64, 3, 2, 0, 66, 1.5f)),
            ("a frame of 1.25 from a sum of 4 adds 0.3", Case(5, 64, 1.25f, 2, 4, 66, 4.3f)),
            ("a frame of 1.05 from a sum of 3 takes 0.31", Case(5, 64, 1.05f, 2, 3, 66, 3 + 0.05f / 0.2625f - 0.5f)),
            ("a frame of 3 at a way of 8 rays empties its sum", Case(5, 8, 3, 2, 4, 10, 0)),
            ("a frame of 3 in a store that keeps its history moves by its share", Case(0, 64, 3, 2, 0, 66, 0)),
        };
        var said = string.Join(", ", cases.Select(c => $"{c.Item1} at {c.Item2.Ways} ways within {c.Item2.Worst:0.000000}"));
        output.WriteLine(said);
        Assert.True(cases.All(c => c.Item2.Ways > 0 && c.Item2.Worst < 1e-5f), said);
    }

    // The uints of a way's sums in both halves, as Store.Sum reads them.
    private const int WayUints = 2 * SplitStoreShape.SumUints;

    // The most rays a way's kept light is the mean of, as the Slang SplitKeptRays.
    private const uint KeptRays = 256;

    // The parts a whole ray counts in a way's count, as the Slang SplitRayParts, the bits of the
    // count that hold the frame's, as the Slang SplitCountBits, and those bits set.
    private const uint RayParts = 8;
    private const int CountBits = 17;
    private const uint FrameParts = (1u << CountBits) - 1;

    // The fewest frames from the one a change lets a way go at that take their light alone, as the
    // Slang SplitAloneFrames.
    private const uint AloneFrames = 6;

    // The most frames from the one a change lets a way go at that take their light alone, as the
    // Slang SplitLetGoFrames.
    private const uint LetGoFrames = 64;

    // The frames from a probe's taking or waking within which it is awake by itself, as the Slang
    // SplitRestFrames.
    private const uint RestFrames = 128;

    // The uints past the marks of a change that sum how far the ways taking frames alone moved, as
    // the Slang SplitSettleUints.
    private const int SettleUints = 192;

    // The bit of a way's count that marks it taking frames alone, as the Slang SplitAloneBit.
    private const uint AloneBit = 1u << 30;

    // The frames a probe taken's ways take alone past those a change opens, as the Slang
    // SplitTakenFrames.
    private const uint TakenFrames = 256;

    // Whether the frame before frame moved the light of cascade c's ways taking frames alone by no
    // more than a 200th of it or three times the root of the squares of their moves, the sums
    // keepSplitLight reads at frame to end their frames alone, each carried past a uint.
    private static bool Still(Store store, int c, uint frame)
    {
        var at = store.Uints.Length - SettleUints + SettleUints / 3 * (int)((frame + 2) % 3) + 8 * c;
        double Sum(int k) => store.Uints[at + k] + 4294967296.0 * store.Uints[at + k + 4];
        return Math.Abs(Sum(0) - Sum(1)) <= Math.Max(0.005 * Sum(2), 3 * Math.Sqrt(Sum(3) * 1024));
    }

    // How far the light kept at way i lies from the mean of what it held, of no rays where fresh,
    // over the parts of rays its sums' count kept above the frame's and of the frame's rays in its
    // sums, those counted up to after, as a share of that mean, or the share that left the world it
    // keeps in its sums from the same mean where that lies farther, or infinity unless the store's
    // sums of way i are emptied with after kept above the frame's count, or with the frames it has
    // left to take alone and their mark in place of it.
    private static float Kept(Store store, int i, uint[] sums, float[] before, bool fresh, uint after)
    {
        var (n, rays) = (sums[WayUints * i + 5] & FrameParts, fresh ? 0 : sums[WayUints * i + 5] >> CountBits);
        var weight = 1024f * Math.Max(n, 1) / (i < Shape.CascadeLights(0) ? RayParts : 1);
        var kept = fresh ? new Vector4(0, 0, 0, -1) : new Vector4(before[4 * i], before[4 * i + 1], before[4 * i + 2], before[4 * i + 3]);
        var mean = new Vector4(sums[WayUints * i], sums[WayUints * i + 1], sums[WayUints * i + 2], sums[WayUints * i + 4]) / weight;
        var share = Math.Min(n / (float)Math.Max(after, 1), 1);
        var want = n == 0 ? kept : Vector4.Lerp(kept, mean, share);
        var keptLeft = fresh ? 0 : BitConverter.UInt32BitsToSingle(sums[WayUints * i + 7]);
        var wantLeft = n == 0 ? keptLeft : keptLeft + (sums[WayUints * i + 3] / weight - keptLeft) * share;
        var got = new Vector4(store.Light[4 * i], store.Light[4 * i + 1], store.Light[4 * i + 2], store.Light[4 * i + 3]);
        var window = (store.Sum(i, 5) & AloneBit) != 0 && (store.Sum(i, 5) & ~(0xFFFu << CountBits | AloneBit)) == 0;
        var emptied = Enumerable.Range(0, 5).All(k => store.Sum(i, k) == 0) && (store.Sum(i, 5) == after << CountBits || window);
        return emptied ? MathF.Max((got - want).Length() / MathF.Max(want.Length(), 1e-3f),
            MathF.Abs(BitConverter.UInt32BitsToSingle(store.Sum(i, 7)) - wantLeft)) : float.PositiveInfinity;
    }

    [CpuKernelFact]
    public void A_Split_Probe_Taken_Wakes_Those_Above_It_Past_Their_Own_Frames_Awake_Once()
    {
        // Two points of a floor stand for SplitRestFrames, then a third beside the first asks for
        // probes at the second frame and a fourth beside that at the third. Each probe standing
        // above one the second frame takes is woken at it, its ways keeping their light as the mean
        // of at most SplitWokenRays rays, and no other is, neither those the far point asked for
        // alone nor those above the probes of the third frame, which are awake by then.
        const uint wokenRays = 64, first = RestFrames + 1, second = first + 1, third = second + 1;
        var (near, beside, next, far) = (Floats([(new(0.25f, 0, 0), Vector3.UnitY)]), Floats([(new(0.75f, 0, 0), Vector3.UnitY)]),
            Floats([(new(1.25f, 0, 0), Vector3.UnitY)]), Floats([(new(30, 0, 0), Vector3.UnitY)]));
        var store = new Store(Shape);
        store.Frame(Vector3.Zero, first, [.. near, .. far]);
        store.Age();
        store.Frame(Vector3.Zero, second, [.. near, .. beside, .. far]);
        var pool = store.Layout()[5];
        uint At(int entry, int k) => store.Uints[pool + SplitStoreShape.EntryUints * entry + k];
        var standing = store.Keys().Values.Select(p => p.Entry).ToArray();
        int CascadeOf(int entry) => Enumerable.Range(0, Shape.Cascades).Last(c => entry >= Shape.PoolFirst(c));
        (int, int, int, int) Cell(int entry) => (CascadeOf(entry), (int)At(entry, 4), (int)At(entry, 5), (int)At(entry, 6));
        var byCell = standing.ToDictionary(Cell);
        var above = new HashSet<int>();
        foreach (var taken in standing.Where(e => At(e, 2) == second))
            for (var (c, x, y, z) = Cell(taken); c + 1 < Shape.Cascades;)
            {
                (c, x, y, z) = (c + 1, (x + 1) >> 1, (y + 1) >> 1, (z + 1) >> 1);
                if (byCell.TryGetValue((c, x, y, z), out var entry) && At(entry, 2) != second)
                    above.Add(entry);
            }
        var woken = standing.Where(e => At(e, 9) != 0).ToHashSet();
        var kept = woken.All(e => At(e, 9) == second && At(e, 10) == wokenRays);
        store.Frame(Vector3.Zero, third, [.. near, .. beside, .. next, .. far]);
        var (later, again) = (store.Keys().Values.Count(p => p.Taken == third), store.Keys().Values.Count(p => At(p.Entry, 9) == third));

        var said = $"{woken.Count} of {standing.Length} probes are woken by {standing.Count(e => At(e, 2) == second)} taken under {above.Count} of them, to {wokenRays} rays each {kept}, "
            + $"and {again} again by {later} taken a frame later";
        output.WriteLine(said);
        Assert.True(above.Count > 0 && above.Count < standing.Length && woken.SetEquals(above) && kept && later > 0 && again == 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Store_Holds_No_Probe_Past_What_Its_Keys_Tell_Apart()
    {
        // A point within 254 of the finest spacings of the eye asks for its probe, and one past
        // them asks for none and gathers no light, so no probe's key stands for a cell its bits
        // would read back elsewhere, each probe within 255 of its own spacings. A probe kept as the
        // eye walks away from it is freed once its key would read back as another cell.
        var points = Floats([(new(250 * Shape.Spacing, 0, 0), Vector3.UnitY), (new(258 * Shape.Spacing, 0, 0), Vector3.UnitY)]);
        var store = new Store(Shape);
        store.Frame(Vector3.Zero, 1, points);
        var asked = store.Run(6, Vector3.Zero, 1, points, 2);
        var gathered = store.Run(4, Vector3.Zero, 1, points, 2);
        var probes = store.Probes(Vector3.Zero, 1);
        var far = probes.Max(p => MathF.Abs(p.Place.X) / (Shape.Spacing * (1 << p.Cascade)));
        var back = new Vector3(-10 * Shape.Spacing, 0, 0);
        store.Frame(back, 2, Floats([]));
        var left = store.Probes(back, 2).Count(p => p.Cascade == 0);
        var said = $"the near point's probe is entry {asked[3]}, the far point's {asked[7]}, the far point gathers {gathered[4]}, "
            + $"the farthest of {probes.Count} probes stands {far:0.0} of its spacings from the eye, and {left} of the finest stand "
            + "once the eye steps ten spacings back";
        output.WriteLine(said);
        Assert.True(asked[3] >= 0 && asked[7] < 0 && gathered[4] == 0 && far <= 255 && left == 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Stores_Origin_Stepped_Moves_Each_Probes_Cell_By_The_Step_And_Keeps_Every_Other_Uint()
    {
        // An engine whose frame's origin steps hands every place the steps nearer and moves the
        // store's probes with them (moveSplitOrigin), each probe's cell by 512 of the coarsest's
        // cells a step, so each reads back about the eye handed against the new origin at its
        // place handed against it, and every other uint, the keys, the table and the counts among
        // them, stays as it was. The steps back give the store as it was to the bit.
        var points = CorridorFaces();
        var eye = new Vector3(0.3f, 1.5f, 0);
        var store = new Store(Shape);
        store.Frame(eye, 1, points, rays: true);
        var (before, probes) = (store.Uints.ToArray(), store.Probes(eye, 1));
        var by = new Vector3(1, -2, 3) * (float)Shape.OriginStep;
        store.StepOrigin(1, -2, 3, 1);
        var after = store.Probes(eye - by, 1);
        var (pool, want, steps) = (store.Layout()[5], before.ToArray(), new[] { 1, -2, 3 });
        foreach (var (entry, _, cascade) in probes)
            for (int k = 0; k < 3; k++)
            {
                var at = pool + SplitStoreShape.EntryUints * entry + 4 + k;
                want[at] = (uint)((int)before[at] - steps[k] * (512 << (Shape.Cascades - 1 - cascade)));
            }
        var wrong = Enumerable.Range(0, before.Length).Count(i => store.Uints[i] != want[i]);
        var misplaced = probes.Zip(after).Count(p => p.First.Entry != p.Second.Entry || p.First.Cascade != p.Second.Cascade
            || p.First.Place - by != p.Second.Place);
        store.StepOrigin(-1, 2, -3, 1);
        var back = Enumerable.Range(0, before.Length).Count(i => store.Uints[i] != before[i]);
        var said = $"of {probes.Count} probes, {after.Count} stand past the step and {misplaced} read back elsewhere, {wrong} of "
            + $"{before.Length} uints are not as the step gives them, and {back} differ from the store before once stepped back";
        output.WriteLine(said);
        Assert.True(probes.Count > 0 && after.Count == probes.Count && misplaced == 0 && wrong == 0 && back == 0, said);
    }

    [Fact]
    public void A_Split_Stores_Origin_Steps_Once_For_An_Eye_That_Crosses_A_Boundary_Back_And_Forth()
    {
        // The origin steps along an axis only where the eye lies more than three quarters of a step
        // from it, to the multiple nearest the eye, so an eye crossing back and forth over the
        // middle between two multiples holds it, one crossing back and forth over three quarters
        // of a step steps it once, and one that leaps steps it to the multiple nearest it.
        var step = Shape.OriginStep;
        var origin = FrameOrigin.Zero;
        var steps = 0;
        void Eye(double x, double y, double z)
        {
            var next = origin.Following(x, y, z, step);
            if (next != origin)
                steps++;
            origin = next;
        }
        for (int k = 0; k < 20; k++)
            Eye(step * (k % 2 == 0 ? 0.49 : 0.51), 1.5, 0);
        var middle = (steps, origin);
        for (int k = 0; k < 20; k++)
            Eye(step * (k % 2 == 0 ? 0.76 : 0.74), 1.5, -step * (k % 2 == 0 ? 0.76 : 0.74));
        var quarters = (steps, origin);
        var before = origin;
        Eye(10.4 * step, -3.6 * step, 0);
        var leapt = (origin, origin.StepsFrom(before, step));
        var said = $"the eye about the middle steps the origin {middle.steps} times to {middle.origin}, about three quarters "
            + $"{quarters.steps} times to {quarters.origin}, and a leap to {leapt.origin}, {leapt.Item2} steps";
        output.WriteLine(said);
        Assert.True(middle == (0, FrameOrigin.Zero) && quarters == (1, new FrameOrigin(step, 0, -step))
            && leapt == (new FrameOrigin(10 * step, -4 * step, 0), (9, -4, 1)), said);
        Assert.Throws<ArgumentOutOfRangeException>(() => origin.Following(0, 0, 0, 0));
    }

    // A probe's cell, its place over its spacing.
    private static (int, int, int) CellOf((int Entry, Vector3 Place, int Cascade) p)
    {
        var q = p.Place / (Shape.Spacing * (1 << p.Cascade));
        return ((int)MathF.Round(q.X), (int)MathF.Round(q.Y), (int)MathF.Round(q.Z));
    }

    // The merged light of each way of every standing probe as the merge's rule gives it from the
    // store's own light and the share that left the world its sums keep beside it, which takes the
    // sky of 1, each probe above weighed by the share the probe's own rays let through along the
    // way toward it and by none where no ray reached that way, one in its own layer of cells by the
    // mean of the ways on the seam of the two halves that hold rays, one in another layer along a
    // way that holds no ray, where the probe's rays reach the way straight along z away from that
    // layer alone, as one in its own layer, its gap marched with no rise along z, the one at half
    // its cell rounded up by all of it, each other along each way above by how near its own share
    // let through lies to that one's, none where that one's way holds no ray, and where it lends
    // light along each of the four ways above within the way by how much of the probe's own
    // interval along that way the march among the store's boxes passes from the probe's place
    // (PlaceSight), all of it above the finest, and, where any of it does, how much of the gap from
    // the probe's interval's end along that way to its own interval's start it passes (GapSight),
    // each from its probe's place, the middle of the finest cells whose rays its chain holds, or
    // for the probe above from its cell's where the march from its cell to its place meets a box,
    // the sky of 1 above the coarsest cascade, the finest keeping its light along each of the four
    // ways of cascade 1 within each of its ways, each by the mean the probes above lend along it
    // and by the mean over the four where none lends along it, and the mean of the four it keeps
    // past its merged ways, and where through is set a way no ray reached letting all through in
    // place of merging to none, with the count of the probes above at half a cell rounded up that
    // do not stand, of the others about a probe standing toward which its rays let some through and
    // let none through, of the ways of those others weighed by less than all for their share, of
    // the ways those others lend by less than all for the gap's march, of the ways of cascade 1
    // within the finest probes' ways whose own interval's march passes less than all where another
    // lends, and of those others lending from their cell's place.
    private static (Dictionary<(int, int), Vector4[]> Merged, int Missing, int Seen, int Unseen, int Apart, int Marched, int Short,
        int Inside) MergedBy(
        Store store, List<(int Entry, Vector3 Place, int Cascade)> probes, bool through = false)
    {
        var standing = probes.ToDictionary(p => (p.Cascade, CellOf(p)), p => p.Entry);
        var merged = new Dictionary<(int, int), Vector4[]>();
        var (missing, seen, unseen, apart, marched, cut, inside) = (0, 0, 0, 0, 0, 0, 0);
        // The way of each cascade that each step of the lattice of cells falls in, by the kernel's
        // own reading of a way, a probe above standing up to two steps from the probe below along
        // each axis, one where the probe below lies between two and two past the one its rays go
        // to where it lies under that one.
        (Vector3, Vector3)[] steps = [.. from x in Enumerable.Range(-2, 5) from y in Enumerable.Range(-2, 5) from z in Enumerable.Range(-2, 5)
                                         select (Vector3.Zero, x == 0 && y == 0 && z == 0 ? Vector3.UnitY : Vector3.Normalize(new(x, y, z)))];
        var wayOf = Enumerable.Range(0, Shape.Cascades).Select(c => store.Run(15, Vector3.Zero, 0, Floats(steps), steps.Length, c)).ToArray();
        // Each cascade's ways and the end of its interval, by the kernel's own reading.
        var waysOf = Enumerable.Range(0, Shape.Cascades).Select(c => store.Run(18, Vector3.Zero, 0, [], SplitStoreShape.BaseWays << 2 * c, c))
            .ToArray();
        for (int c = Shape.Cascades - 1; c >= 0; c--)
            foreach (var p in probes.Where(p => p.Cascade == c))
            {
                var (side, ways) = (4 << c, SplitStoreShape.BaseWays << 2 * c);
                var (x, y, z) = CellOf(p);
                var corners = new List<(float Weight, int Entry, bool High, bool Level, Vector3 Place)>();
                var spacing = Shape.Spacing * (1 << c);
                var from = new Vector3(x, y, z) * spacing;
                var own = -1;
                var high = ((x + 1) >> 1, (y + 1) >> 1, (z + 1) >> 1);
                var beyond = (high.Item1 + 1 - 2 * (x & 1), high.Item2 + 1 - 2 * (y & 1), high.Item3 + 1 - 2 * (z & 1));
                (int, int, int) PlaceOf(int corner) => ((corner & 1) == 0 ? high.Item1 : beyond.Item1,
                    (corner >> 1 & 1) == 0 ? high.Item2 : beyond.Item2, (corner >> 2) == 0 ? high.Item3 : beyond.Item3);
                for (int corner = 0; c + 1 < Shape.Cascades && corner < 8; corner++)
                {
                    var (ox, oy, oz) = (corner & 1, corner >> 1 & 1, corner >> 2);
                    var place = PlaceOf(corner);
                    if (!standing.TryGetValue((c + 1, place), out var above))
                    {
                        missing += corner == 0 ? 1 : 0;
                        continue;
                    }
                    // The trilinear weight of the probe's place among those of the probes above,
                    // three quarters along each axis for the one at half the cell and a quarter for
                    // the one past.
                    var lean = (ox == 0 ? 0.75f : 0.25f) * (oy == 0 ? 0.75f : 0.25f) * (oz == 0 ? 0.75f : 0.25f);
                    own = corner == 0 ? above : own;
                    // The share the probe's rays let through along the way of a step of the
                    // lattice, all of it for no step, and along a way on the seam of the two
                    // halves, which the kernel gives the half above, the mean of the ways of the
                    // same texel in both halves that hold rays, -1 where none does.
                    float ShareAlong(int dx, int dy, int dz)
                    {
                        if (dx == 0 && dy == 0 && dz == 0)
                            return 1;
                        var way = (int)wayOf[c][4 * ((dx + 2) * 25 + (dy + 2) * 5 + dz + 2)];
                        var through = store.Light[4 * LightAt(c, p.Entry, way) + 3];
                        if (dz != 0)
                            return through;
                        var below = store.Light[4 * LightAt(c, p.Entry, way + side * side) + 3];
                        return through < 0 ? below : below < 0 ? through : 0.5f * (through + below);
                    }
                    var (dx, dy, dz) = (2 * place.Item1 - x, 2 * place.Item2 - y, 2 * place.Item3 - z);
                    var share = corner == 0 ? 1 : ShareAlong(dx, dy, dz);
                    // One in another layer of cells along a way that holds no ray of the probe's
                    // own, where the probe's rays reach the way straight along z away from that
                    // layer and none the way straight toward it, is read as one in the probe's own
                    // layer, its share along the way level with the probe and its gap marched with
                    // no rise along z.
                    var level = share < 0 && dz != 0 && ShareAlong(0, 0, Math.Sign(dz)) < 0 && ShareAlong(0, 0, -Math.Sign(dz)) >= 0;
                    share = level ? ShareAlong(dx, dy, 0) : share;
                    var weight = share < 0 ? 0f : share;
                    (seen, unseen) = corner == 0 ? (seen, unseen) : weight > 0 ? (seen + 1, unseen) : (seen, unseen + 1);
                    if (weight > 0)
                        corners.Add((lean * weight, above, corner == 0, level,
                            new Vector3(place.Item1, place.Item2, place.Item3) * 2 * spacing));
                }
                // The merged ways and at the finest their means, the light kept facing the facing
                // normals and the gather normals past them read by their own tests.
                var result = new Vector4[SplitStoreShape.MergedWays(c) + (c == 0 ? SplitStoreShape.BaseWays : 0)];
                static Vector4 Of(Vector4 self, float left, Vector4 up) => self.W < 0 ? new(0, 0, 0, -1)
                    : new Vector4(self.X + left, self.Y + left, self.Z + left, left) + (up.W < 0 ? Vector4.Zero : self.W * up);
                for (int w = 0; w < ways; w++)
                {
                    var i = 4 * LightAt(c, p.Entry, w);
                    var self = new Vector4(store.Light[i], store.Light[i + 1], store.Light[i + 2], store.Light[i + 3]);
                    var left = self.W < 0 ? 0 : BitConverter.UInt32BitsToSingle(store.Sum(i / 4, 7));
                    if (self.W < 0 && through)
                        self = new(0, 0, 0, 1);
                    var up = Vector4.One;
                    var first = w / (side * side) * 4 * side * side + 2 * (w / side % side) * 2 * side + 2 * (w % side);
                    var (sums, weights) = (new Vector4[4], new float[4]);
                    if (c + 1 < Shape.Cascades)
                    {
                        var interval = waysOf[c][4 * w + 3];
                        // Each of the four ways of the cascade above within the way.
                        Vector3 Child(int k)
                        {
                            var toward = 4 * (first + (k & 1) + (k >> 1) * 2 * side);
                            return new(waysOf[c + 1][toward], waysOf[c + 1][toward + 1], waysOf[c + 1][toward + 2]);
                        }
                        // The probe's place, the middle of the finest cells whose rays its chain
                        // holds, and its march over its interval along each of the four, marched
                        // for the finest where another lends, the store's first frame keeping its
                        // march whole.
                        var here = from - new Vector3(0.5f * (spacing - Shape.Spacing));
                        float[]? reaches = null;
                        foreach (var (weight, e, isHigh, level, place) in corners)
                        {
                            var (lent, lentWeights) = (new Vector4[4], new float[4]);
                            for (int k = 0; k < 4; k++)
                            {
                                var toward = first + (k & 1) + (k >> 1) * 2 * side;
                                var m = merged[(c + 1, e)][toward];
                                var mine = own < 0 ? -1 : store.Light[4 * LightAt(c + 1, own, toward) + 3];
                                var agree = isHigh || own < 0 ? 1 : mine < 0 ? 0
                                    : Math.Clamp(1 - MathF.Abs(store.Light[4 * LightAt(c + 1, e, toward) + 3] - mine), 0, 1);
                                apart += m.W >= 0 && agree < 1 ? 1 : 0;
                                if (m.W >= 0 && agree > 0)
                                    (lent[k], lentWeights[k]) = (m * weight * agree, weight * agree);
                            }
                            var sights = new[] { 1f, 1f, 1f, 1f };
                            if (!isHigh && lentWeights.Any(x => x > 0))
                            {
                                if (reaches == null)
                                {
                                    reaches = [.. Enumerable.Range(0, 4).Select(k => c > 0 ? 1
                                        : PlaceSight(store.Boxes, here, Child(k), interval, SeeingSlack * spacing))];
                                    cut += reaches.Count(x => x < 1);
                                }
                                // The probe above's place, or its cell's where the march from its
                                // cell to its place meets a box.
                                var above = place - new Vector3(0.5f * (2 * spacing - Shape.Spacing));
                                var distance = (above - place).Length();
                                if (Nearest(store.Boxes, place, (above - place) / distance, distance) < distance)
                                    (above, inside) = (place, inside + 1);
                                for (int k = 0; k < 4; k++)
                                {
                                    var end = here + Child(k) * interval;
                                    var passes = reaches[k] > 0 && lentWeights[k] > 0;
                                    var across = level ? new Vector3(above.X - here.X, above.Y - here.Y, 0) : above - here;
                                    var gap = passes ? GapSight(store.Boxes, end, end + across, SeeingSlack * spacing) : 1;
                                    marched += gap < 1 ? 1 : 0;
                                    sights[k] = passes ? reaches[k] * gap : 0;
                                }
                            }
                            for (int k = 0; k < 4; k++)
                                (sums[k], weights[k]) = (sums[k] + lent[k] * sights[k], weights[k] + lentWeights[k] * sights[k]);
                        }
                        var all = weights.Sum();
                        up = all > 0 ? (sums[0] + sums[1] + sums[2] + sums[3]) / all : new(0, 0, 0, -1);
                    }
                    if (c > 0)
                    {
                        result[w] = Of(self, left, up);
                        continue;
                    }
                    // The finest keeps each of the four ways of cascade 1 within the way, the sky
                    // of 1 along each where it is the coarsest, and their mean past its merged
                    // ways.
                    var mean = Vector4.Zero;
                    for (int k = 0; k < 4; k++)
                    {
                        var each = c + 1 < Shape.Cascades && weights[k] > 0 ? sums[k] / weights[k] : up;
                        result[first + (k & 1) + (k >> 1) * 2 * side] = Of(self, left, each);
                        mean += Of(self, left, each) / 4;
                    }
                    result[SplitStoreShape.MergedWays(0) + w] = mean;
                }
                merged[(c, p.Entry)] = result;
            }
        return (merged, missing, seen, unseen, apart, marched, cut, inside);
    }

    // The seeing slack of the library's shaders, an eighth of a probe's spacing, within which a
    // march's end counts as reaching its place.
    private const float SeeingSlack = 0.125f;

    // How much of the gap from end to start the box kernel's march passes, as splitGapSight reads
    // it, all of it where the gap lies within slack or the march meets no box or meets one within
    // half of slack of either end, none where it meets one farther than slack from both and a share
    // rising evenly between, a gap within the world's cube.
    private static float GapSight(float[] boxes, Vector3 end, Vector3 start, float slack)
    {
        var toward = start - end;
        var distance = toward.Length();
        if (distance <= slack)
            return 1;
        var nearest = Nearest(boxes, end, toward / distance, distance);
        return nearest < distance
            ? MathF.Max(Math.Clamp(2 * (slack - nearest) / slack, 0, 1), Math.Clamp(2 * (nearest - distance + slack) / slack, 0, 1)) : 1;
    }

    // How much of a probe's interval along way from place to end the box kernel's march passes, as
    // splitPlaceSight reads it, all of it where the march meets no box or meets one within half of
    // slack of the end, none where it meets one short of the end by slack or more and a share
    // rising evenly between. The box kernel's faces are exact, so its march leaving a face reads no
    // face as one it starts on, and a place on a box's face meets that box at once along every way.
    private static float PlaceSight(float[] boxes, Vector3 place, Vector3 way, float end, float slack)
    {
        var nearest = Nearest(boxes, place, way, end);
        return nearest < end ? Math.Clamp(2 * (nearest - end + slack) / slack, 0, 1) : 1;
    }

    // Where along way from origin the box kernel's march meets the nearest box it enters within
    // distance, or that it starts within, or distance where it meets none, the boxes within the
    // world's cube.
    private static float Nearest(float[] boxes, Vector3 origin, Vector3 way, float distance)
    {
        static float Inverse(float a) => 1 / (MathF.Abs(a) < 1e-8f ? 1e-8f : a);
        var inverse = new Vector3(Inverse(way.X), Inverse(way.Y), Inverse(way.Z));
        var nearest = distance;
        for (int b = 0; b < boxes.Length / 8; b++)
        {
            var (low, high) = (new Vector3(boxes[8 * b], boxes[8 * b + 1], boxes[8 * b + 2]), new Vector3(boxes[8 * b + 4], boxes[8 * b + 5], boxes[8 * b + 6]));
            var (t0, t1) = ((low - origin) * inverse, (high - origin) * inverse);
            var enter = MathF.Max(MathF.Max(MathF.Min(t0.X, t1.X), MathF.Min(t0.Y, t1.Y)), MathF.Min(t0.Z, t1.Z));
            var leave = MathF.Min(MathF.Min(MathF.Max(t0.X, t1.X), MathF.Max(t0.Y, t1.Y)), MathF.Max(t0.Z, t1.Z));
            var t = MathF.Max(enter, 0);
            if (enter <= leave && leave >= 0 && t < nearest)
                nearest = t;
        }
        return nearest;
    }

    // The inside faces of a closed room 8 by 4 by 6 about the eye at (0, 2, 0), a quarter of a
    // unit apart an eighth in from each edge, and its six walls as boxes a unit thick, each sending
    // light.
    private static (float[] Points, float[] Boxes) Room(float light)
    {
        var points = new List<(Vector3 Place, Vector3 Normal)>();
        for (float a = -3.875f; a < 4; a += 0.25f)
            for (float b = -2.875f; b < 3; b += 0.25f)
            {
                points.Add((new(a, 0, b), Vector3.UnitY));
                points.Add((new(a, 4, b), -Vector3.UnitY));
            }
        for (float h = 0.125f; h < 4; h += 0.25f)
        {
            for (float b = -2.875f; b < 3; b += 0.25f)
            {
                points.Add((new(-4, h, b), Vector3.UnitX));
                points.Add((new(4, h, b), -Vector3.UnitX));
            }
            for (float a = -3.875f; a < 4; a += 0.25f)
            {
                points.Add((new(a, h, -3), Vector3.UnitZ));
                points.Add((new(a, h, 3), -Vector3.UnitZ));
            }
        }
        var walls = new (Vector3 Low, Vector3 High)[]
        {
            (new(-5, -1, -4), new(5, 0, 4)), (new(-5, 4, -4), new(5, 5, 4)), (new(-5, 0, -4), new(-4, 4, 4)),
            (new(4, 0, -4), new(5, 4, 4)), (new(-4, 0, -4), new(4, 4, -3)), (new(-4, 0, 3), new(4, 4, 4)),
        };
        return (Floats(points), walls.SelectMany(w => new[] { w.Low.X, w.Low.Y, w.Low.Z, light, w.High.X, w.High.Y, w.High.Z, 0 }).ToArray());
    }

    [CpuKernelFact]
    public void A_Split_Merge_Takes_Each_Way_From_The_Probes_Above_That_Stand()
    {
        // Each probe's own light set along every way, a fifth of them reached by no ray, with a
        // share that left the world beside it, the merge gives each way its own light, the sky's of
        // 1 by the share that left, and, by the share it lets through, the mean of the four ways
        // above it that hold light at the eight probes of the cascade above about it, along each
        // axis the one at half its cell rounded up, which its rays' next parts are added to, and
        // the one past the cell's other side, each by the trilinear weight of the probe's place
        // among theirs, each but the one at half the cell by the share the probe's own rays let
        // through along the way toward it, along each way above by how near its own share let
        // through lies to that one's and, where it lends light along that way, by how much of the
        // probe's own interval along it the march among the corridor's boxes passes from the
        // probe's place, for a probe of the finest, and by how much of the gap from the probe's
        // interval's end along it to its own interval's start it passes, from its own place or from
        // its cell's where a box lies between them, as the rule read on the CPU gives it.
        var points = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        store.Frame(eye, 1, points);
        var probes = store.Probes(eye, 1);
        var unknown = HashedLight(store, probes);
        store.Stir();
        store.Merge(eye, 1);
        var (merged, missing, seen, unseen, apart, marched, cut, inside) = MergedBy(store, probes);
        float worst = 0;
        var ways = 0;
        foreach (var ((cascade, entry), want) in merged)
            for (int w = 0; w < want.Length; w++, ways++)
            {
                var i = 4 * MergedAt(cascade, entry, w);
                var got = new Vector4(store.Light[i], store.Light[i + 1], store.Light[i + 2], store.Light[i + 3]);
                worst = MathF.Max(worst, (got - want[w]).Length());
            }
        var said = $"over {ways} ways of {probes.Count} probes, {unknown} reached by no ray, {missing} probes above them "
            + $"not standing and {seen} others about them toward which their own rays let some through and {unseen} none, {apart} ways of those "
            + $"others weighed by less than all for their share, {marched} lent by less than all for the gap's march, {cut} ways of cascade 1 "
            + $"within the finest probes' ways whose own interval's march passes less than all and {inside} lending from their cell's place, "
            + $"the merge lies within {worst:0.000000} of its rule";
        output.WriteLine(said);
        Assert.True(worst < 1e-5f && unknown > 0 && seen > 0 && unseen > 0 && apart > 0 && marched > 0 && cut > 0 && inside > 0, said);
    }

    // Sets each standing probe's own light along every way from a hash of its entry and the way, a
    // fifth of the ways reached by no ray, with a share that left the world beside each other one,
    // and gives the count of those reached by none.
    private static int HashedLight(Store store, List<(int Entry, Vector3 Place, int Cascade)> probes)
    {
        var unknown = 0;
        foreach (var (entry, _, cascade) in probes)
            for (int w = 0; w < SplitStoreShape.BaseWays << 2 * cascade; w++)
            {
                var i = 4 * LightAt(cascade, entry, w);
                var h = (uint)HashCode.Combine(entry, w);
                var none = h % 5 == 0;
                unknown += none ? 1 : 0;
                (store.Light[i], store.Light[i + 1], store.Light[i + 2]) = none ? (0, 0, 0) : ((h >> 4) % 97 / 96f, (h >> 11) % 89 / 88f, (h >> 18) % 83 / 82f);
                store.Light[i + 3] = none ? -1 : (h >> 25) % 65 / 64f;
                store.Sum(i / 4, 7) = BitConverter.SingleToUInt32Bits(none ? 0 : (uint)HashCode.Combine(h) % 33 / 64f);
            }
        return unknown;
    }

    // The float4 at index of a pass's taken light, its first three as a vector.
    private static Vector3 TakenAt(float[] taken, int index) => new(taken[4 * index], taken[4 * index + 1], taken[4 * index + 2]);

    [CpuKernelFact]
    public void A_Split_Finest_Probe_Keeps_Its_Light_Facing_Each_Normal_As_Its_Means_By_The_Cosines_Of_Their_Ways()
    {
        // The corridor's probes after the merge of the light hashed along their ways, each probe
        // of the finest keeps its light facing each of the 72 facing normals (keepSplitFacings) as
        // the sum of the means within its own ways, each by the cosine of its way's middle off the
        // normal where the way faces it, with the sum of those cosines in w, a way merged to none
        // left out, so a hit facing one of those normals reads the light the loop over the
        // probe's ways gives it.
        var points = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        store.Frame(eye, 1, points);
        var probes = store.Probes(eye, 1);
        HashedLight(store, probes);
        store.Stir();
        store.Merge(eye, 1);
        var ways = store.Run(18, Vector3.Zero, 0, [], SplitStoreShape.BaseWays);
        var normals = store.Run(20, Vector3.Zero, 0, [], SplitStoreShape.Facings);
        var (means, unmerged, facings) = (SplitStoreShape.MergedWays(0), 0, 0);
        float worst = 0;
        foreach (var (entry, _, _) in probes.Where(p => p.Cascade == 0))
        {
            for (int w = 0; w < SplitStoreShape.BaseWays; w++)
                unmerged += store.Light[4 * MergedAt(0, entry, means + w) + 3] < 0 ? 1 : 0;
            for (int f = 0; f < SplitStoreShape.Facings; f++, facings++)
            {
                var want = Vector4.Zero;
                for (int w = 0; w < SplitStoreShape.BaseWays; w++)
                {
                    var cosine = MathF.Max(Vector3.Dot(TakenAt(normals, f), TakenAt(ways, w)), 0);
                    var i = 4 * MergedAt(0, entry, means + w);
                    if (cosine > 0 && store.Light[i + 3] >= 0)
                        want += new Vector4(store.Light[i], store.Light[i + 1], store.Light[i + 2], 1) * cosine;
                }
                var at = 4 * MergedAt(0, entry, means + SplitStoreShape.BaseWays + f);
                worst = MathF.Max(worst, (new Vector4(store.Light[at], store.Light[at + 1], store.Light[at + 2], store.Light[at + 3]) - want).Length());
            }
        }
        var said = $"over {facings} normals of {probes.Count(p => p.Cascade == 0)} probes of the finest, {unmerged} of their means merged to none, "
            + $"the light kept facing each lies within {worst:0.000000} of the means by their cosines";
        output.WriteLine(said);
        Assert.True(worst < 1e-5f && unmerged > 0, said);
    }

    [CpuKernelFact]
    public void A_Split_Finest_Probe_Keeps_Its_Light_Facing_Each_Gather_Normal_As_Its_Merged_Ways_By_The_Cosines_Of_Their_Middles()
    {
        // The corridor's probes after the merge of the light hashed along their ways, each probe
        // of the finest keeps its light facing each of the 130 gather normals (keepSplitFacings)
        // past its light facing the facing normals as the sum of its merged light along the second
        // cascade's ways, each by the cosine of the way's middle off the normal where the way faces
        // it, with the sum of those cosines in w, a way merged to none left out, so a point facing
        // one of those normals reads the light the loop over the probe's merged ways gives it. Each
        // normal's difference is read as a share of the size of its own sum, at least 1, since over
        // every merged way w reaches tens and a compiled kernel that orders or fuses its
        // multiply-adds apart from this sum lands units in its last place off it.
        var points = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        store.Frame(eye, 1, points);
        var probes = store.Probes(eye, 1);
        HashedLight(store, probes);
        store.Stir();
        store.Merge(eye, 1);
        var ways = store.Run(18, Vector3.Zero, 0, [], SplitStoreShape.MergedWays(0), 1);
        var normals = store.Run(23, Vector3.Zero, 0, [], SplitStoreShape.GatherFacings);
        var (merged, unmerged, facings) = (SplitStoreShape.MergedWays(0), 0, 0);
        float worst = 0;
        foreach (var (entry, _, _) in probes.Where(p => p.Cascade == 0))
        {
            for (int w = 0; w < merged; w++)
                unmerged += store.Light[4 * MergedAt(0, entry, w) + 3] < 0 ? 1 : 0;
            for (int f = 0; f < SplitStoreShape.GatherFacings; f++, facings++)
            {
                var want = Vector4.Zero;
                for (int w = 0; w < merged; w++)
                {
                    var cosine = MathF.Max(Vector3.Dot(TakenAt(normals, f), TakenAt(ways, w)), 0);
                    var i = 4 * MergedAt(0, entry, w);
                    if (cosine > 0 && store.Light[i + 3] >= 0)
                        want += new Vector4(store.Light[i], store.Light[i + 1], store.Light[i + 2], 1) * cosine;
                }
                var at = 4 * MergedAt(0, entry, merged + SplitStoreShape.BaseWays + SplitStoreShape.Facings + f);
                var kept = new Vector4(store.Light[at], store.Light[at + 1], store.Light[at + 2], store.Light[at + 3]);
                worst = MathF.Max(worst, (kept - want).Length() / MathF.Max(want.Length(), 1));
            }
        }
        var said = $"over {facings} gather normals of {probes.Count(p => p.Cascade == 0)} probes of the finest, {unmerged} of their merged ways "
            + $"merged to none, the light kept facing each lies off the merged ways by their cosines by at most {worst:0.00000000} of their sum";
        output.WriteLine(said);
        Assert.True(worst < 1e-6f && unmerged > 0, said);
    }

    [CpuKernelFact]
    public void A_Hit_Reads_The_Facing_Normals_About_Its_Own_By_Weights_That_Hold_One_Alone_At_Its_Normal_And_Agree_Across_The_Halves()
    {
        // Each of the 72 facing normals reads itself alone, 2,000 normals spread over the sphere
        // each read four facing normals by weights from 0 to 1 that sum to 1, and a normal a ten
        // thousandth above the circle between the halves of the sphere reads the facing normals the
        // one as far below it reads by the same weights within a hundredth over the 72, where they
        // lie up to 0.0006 apart, since a texel past an edge of a half's square stands for the
        // texel at that edge of the other half's square (splitFacingOf), so the light a face takes
        // does not step as its normal crosses that circle.
        var said = ReadsOfATable(20, 21, SplitStoreShape.Facings, "facing normal", out var holds);
        output.WriteLine(said);
        Assert.True(holds, said);
    }

    [CpuKernelFact]
    public void A_Point_Reads_The_Gather_Normals_About_Its_Own_By_Weights_That_Hold_One_Alone_At_Its_Normal_And_Agree_Across_The_Halves()
    {
        // Each of the 130 gather normals reads itself alone, 2,000 normals spread over the sphere
        // each read four gather normals by weights from 0 to 1 that sum to 1, and a normal a ten
        // thousandth above the circle between the halves of the sphere reads the gather normals the
        // one as far below it reads by the same weights within a hundredth over the 130, since the
        // corners on that circle are held once for both halves (splitGatherFacingOf), so the light
        // a point takes does not step as its normal crosses that circle.
        var said = ReadsOfATable(23, 24, SplitStoreShape.GatherFacings, "gather normal", out var holds);
        output.WriteLine(said);
        Assert.True(holds, said);
    }

    [CpuKernelFact]
    public void A_Face_Along_Each_Axis_Reads_The_Gather_Normal_Along_It_Alone()
    {
        // Each of the six axes reads one gather normal by a weight of 1 within a hundred
        // thousandth, that normal along the axis within a millionth, so a face along an axis, as
        // each face of a box is, takes the light a probe keeps facing its own normal, which the
        // test of the gather normals' light reads as the loop over the merged ways by their
        // cosines gives it. Four normals read about a face's normal blend their cosines into a
        // lobe wider than the face's own, which takes light from ways behind the face.
        var store = new Store(Shape);
        var normals = store.Run(23, Vector3.Zero, 0, [], SplitStoreShape.GatherFacings);
        Vector3[] axes = [Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitZ];
        var taken = store.Run(24, Vector3.Zero, 0, Floats(axes.Select(n => (Vector3.Zero, n))), axes.Length);
        var read = axes.Select((axis, k) => Enumerable.Range(0, 4).GroupBy(j => (int)taken[8 * k + j])
            .Select(g => (Facing: g.Key, Weight: g.Sum(j => taken[8 * k + 4 + j]))).MaxBy(r => r.Weight)).ToArray();
        var least = read.Min(r => r.Weight);
        var off = axes.Select((axis, k) => (TakenAt(normals, read[k].Facing) - axis).Length()).Max();
        var said = $"each axis reads one gather normal by at least {least:0.000000}, that normal {off:0.0000000} off the axis";
        output.WriteLine(said);
        Assert.True(least > 1 - 1e-5f && off < 1e-6f, said);
    }

    // How a table's normals, listed by the pass list and read about a normal by the pass read,
    // read each of its count normals itself, normals spread over the sphere and normals either
    // side of the circle between the halves, with holds true where each normal reads itself by at
    // least 1 less a ten thousandth, every read's weights lie within 0 and 1 and sum to 1 within a
    // hundred thousandth, and the reads either side of that circle lie within a hundredth apart.
    private string ReadsOfATable(int list, int read, int count, string name, out bool holds)
    {
        var store = new Store(Shape);
        var normals = store.Run(list, Vector3.Zero, 0, [], count);
        Dictionary<int, float>[] Read(Vector3[] each)
        {
            var taken = store.Run(read, Vector3.Zero, 0, Floats(each.Select(n => (Vector3.Zero, n))), each.Length);
            return [.. each.Select((_, k) => Enumerable.Range(0, 4).GroupBy(j => (int)taken[8 * k + j])
                .ToDictionary(g => g.Key, g => g.Sum(j => taken[8 * k + 4 + j])))];
        }
        var itself = Read([.. Enumerable.Range(0, count).Select(f => TakenAt(normals, f))]);
        var least = Enumerable.Range(0, count).Min(f => itself[f].GetValueOrDefault(f));
        const int spread = 2000;
        var sphere = Read([.. Enumerable.Range(0, spread).Select(k =>
        {
            var z = 1 - (2 * k + 1f) / spread;
            var (r, a) = (MathF.Sqrt(1 - z * z), k * 2.39996323f);
            return new Vector3(r * MathF.Cos(a), r * MathF.Sin(a), z);
        })]);
        var sums = sphere.Select(r => r.Values.Sum()).ToArray();
        var outside = sphere.Count(r => r.Values.Any(w => w < 0 || w > 1));
        const int around = 360;
        Vector3 Ring(int k, float z) => Vector3.Normalize(new(MathF.Cos(k * 2 * MathF.PI / around), MathF.Sin(k * 2 * MathF.PI / around), z));
        var above = Read([.. Enumerable.Range(0, around).Select(k => Ring(k, 1e-4f))]);
        var below = Read([.. Enumerable.Range(0, around).Select(k => Ring(k, -1e-4f))]);
        var apart = Enumerable.Range(0, around).Max(k => Enumerable.Range(0, count)
            .Sum(f => MathF.Abs(above[k].GetValueOrDefault(f) - below[k].GetValueOrDefault(f))));
        holds = least > 1 - 1e-4f && sums.All(w => MathF.Abs(w - 1) < 1e-5f) && outside == 0 && apart < 0.01f;
        return $"each {name} reads itself by at least {least:0.000000}, {spread} normals over the sphere read weights summing to "
            + $"{sums.Min():0.000000} to {sums.Max():0.000000}, {outside} of them a weight outside 0 to 1, and across the circle between the halves "
            + $"the weights lie up to {apart:0.000000} apart over the {count}";
    }

    [CpuKernelFact]
    public void A_Split_Gathers_Cause_Reads_Its_Weights_The_Probes_Behind_A_Points_Plane_And_Their_Age()
    {
        // Half the corridor's faces seen at the first frame and all of them four frames on, and
        // each finest probe's own light set along every way and its merged light along every way of
        // cascade 1, a fifth of each reached by no ray, its light facing the gather normals kept
        // from its merged ways (keepSplitFacings), the reading at each face's point a tenth of a
        // unit off it gives the weights the gather takes by how much of each probe the point sees
        // and by the trilinear weights alone, a probe counted where the light it keeps facing the
        // point's normal holds some weight, the share of the first lent by probes behind the
        // point's plane and the frames since its youngest probe was taken, as the rule read on the
        // CPU gives them from the kernel's own sight of each probe (splitProbeSight) and its own
        // reading of the gather normals about a normal (splitGatherRead).
        var faces = CorridorFaces();
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape, CorridorLitBoxes);
        store.Frame(eye, 1, faces[..(8 * (faces.Length / 16))]);
        store.Frame(eye, 5, faces);
        var probes = store.Probes(eye, 5).Where(p => p.Cascade == 0).ToList();
        foreach (var (entry, _, _) in probes)
            foreach (var merged in new[] { false, true })
                for (int w = 0; w < (merged ? SplitStoreShape.MergedWays(0) : SplitStoreShape.BaseWays); w++)
                {
                    var i = 4 * (merged ? MergedAt(0, entry, w) : LightAt(0, entry, w));
                    var h = (uint)HashCode.Combine(entry, w, merged);
                    var none = h % 5 == 0;
                    (store.Light[i], store.Light[i + 1], store.Light[i + 2]) = none ? (0, 0, 0) : ((h >> 4) % 97 / 96f, (h >> 11) % 89 / 88f, (h >> 18) % 83 / 82f);
                    store.Light[i + 3] = none ? -1 : (h >> 25) % 65 / 64f;
                }
        var points = Enumerable.Range(0, faces.Length / 8).Select(k => (Normal: new Vector3(faces[8 * k + 4], faces[8 * k + 5], faces[8 * k + 6]), Place: PlaceOf(faces, k)))
            .Select(p => (Place: p.Place + p.Normal * 0.1f, p.Normal)).ToArray();
        store.Stir();
        store.Run(19, eye, 5, [], Shape.FacingThreads);
        var read = store.Run(16, eye, 5, Floats(points), points.Length);
        var facings = store.Run(24, eye, 5, Floats(points), points.Length);
        var standing = probes.ToDictionary(CellOf, p => p.Entry);
        var taken = store.Keys().Values.ToDictionary(k => k.Entry, k => k.Taken);
        var spacing = Shape.Spacing;
        // The eight cells about each point and how much of the probe at each the point sees.
        var cells = points.SelectMany(p =>
        {
            var low = new Vector3(MathF.Floor(p.Place.X / spacing), MathF.Floor(p.Place.Y / spacing), MathF.Floor(p.Place.Z / spacing));
            return Enumerable.Range(0, 8).Select(k => low + new Vector3(k & 1, k >> 1 & 1, k >> 2));
        }).ToArray();
        var sights = store.Run(17, eye, 5, Floats(points), cells.Length);
        var (worst, behindSome, cut, ages) = (0f, 0, 0, new HashSet<float>());
        for (int i = 0; i < points.Length; i++)
        {
            var (p, n) = points[i];
            var f = p / spacing - cells[8 * i];
            var (x, y, behind, youngest) = (0f, 0f, 0f, -1f);
            for (int k = 0; k < 8; k++)
            {
                var cell = cells[8 * i + k];
                if (!standing.TryGetValue(((int)cell.X, (int)cell.Y, (int)cell.Z), out var entry))
                    continue;
                var age = 5f - taken[entry];
                youngest = youngest < 0 ? age : MathF.Min(youngest, age);
                var lerps = new Vector3((k & 1) == 1 ? f.X : 1 - f.X, (k >> 1 & 1) == 1 ? f.Y : 1 - f.Y, (k >> 2) == 1 ? f.Z : 1 - f.Z);
                var weight = lerps.X * lerps.Y * lerps.Z;
                var from = cell * spacing;
                var sight = sights[4 * (8 * i + k)];
                var gathers = SplitStoreShape.MergedWays(0) + SplitStoreShape.BaseWays + SplitStoreShape.Facings;
                var facing = Enumerable.Range(0, 4).Sum(j => facings[8 * i + 4 + j]
                    * store.Light[4 * MergedAt(0, entry, gathers + (int)facings[8 * i + j])
                        + 3]) > 0;
                if (weight <= 0 || !facing)
                    continue;
                y += weight;
                x += weight * sight;
                behind += Vector3.Dot(from - p, n) < 0 ? weight * sight : 0;
            }
            var z = x > 0 ? behind / x : 0;
            worst = MathF.Max(worst, MathF.Max(MathF.Abs(read[4 * i] - x), MathF.Max(MathF.Abs(read[4 * i + 1] - y), MathF.Abs(read[4 * i + 2] - z))));
            worst = read[4 * i + 3] == youngest ? worst : float.PositiveInfinity;
            (behindSome, cut) = (behindSome + (z > 0 ? 1 : 0), cut + (x < y ? 1 : 0));
            ages.Add(youngest);
        }
        var said = $"over {points.Length} points, {behindSome} lent some of their weight by probes behind their plane they see, "
            + $"{cut} that see less than all of their probes, their youngest probes {string.Join(" and ", ages.Order())} frames old, "
            + $"the reading lies within {worst:0.000000} of its rule";
        output.WriteLine(said);
        Assert.True(worst < 1e-5f && behindSome > 0 && cut > 0 && ages.Contains(0) && ages.Contains(4), said);
    }

    [CpuKernelFact]
    public void A_Split_Store_Under_An_Even_Sky_With_Nothing_To_Meet_Gathers_The_Sky()
    {
        // The corridor's points with no corridor about them, under a sky of 1 with nothing for
        // their rays to meet, gather its irradiance of pi after four frames, each way's rays
        // leaving the world past their cascades' intervals.
        var points = CorridorFaces();
        var count = points.Length / 8;
        var eye = new Vector3(0, 1.5f, 0);
        var store = new Store(Shape);
        for (uint frame = 1; frame <= 4; frame++)
            store.Frame(eye, frame, points, rays: true);
        var taken = store.Run(4, eye, 4, points, count);
        var worst = Enumerable.Range(0, count).Max(k => MathF.Abs(taken[4 * k] / MathF.PI - 1));
        var said = $"{count} points under a sky of 1 gather pi times it within {worst:0.000000} of it";
        output.WriteLine(said);
        Assert.True(worst < 1e-4f, said);
    }

    [CpuKernelFact]
    public void A_Split_Store_In_A_Closed_Room_Whose_Walls_Send_One_Light_Gathers_That_Light()
    {
        // In a closed room whose walls all send 0.3, which a ray's part holds as 307 of 1024, every
        // seen point gathers pi times that light after four frames, the ways no ray reached left
        // out of the merge, where letting all their light through would let the sky in at the
        // coarsest cascade.
        var (points, walls) = Room(0.3f);
        var count = points.Length / 8;
        var eye = new Vector3(0, 2, 0);
        var store = new Store(Shape, walls);
        for (uint frame = 1; frame <= 4; frame++)
            store.Frame(eye, frame, points, rays: true);
        var held = 307 / 1024f;
        var taken = store.Run(4, eye, 4, points, count);
        var worst = Enumerable.Range(0, count).Max(k => MathF.Abs(taken[4 * k] / MathF.PI - held) / held);
        var probes = store.Probes(eye, 4);
        var finest = probes.Where(p => p.Cascade == 0).ToList();
        var (through, _, _, _, _, _, _, _) = MergedBy(store, probes, through: true);
        var (left, _, _, _, _, _, _, _) = MergedBy(store, probes);
        static IEnumerable<Vector4> Ways(Dictionary<(int, int), Vector4[]> merged, int entry) =>
            merged[(0, entry)].Take(SplitStoreShape.MergedWays(0));
        int Off(Dictionary<(int, int), Vector4[]> merged) =>
            finest.Sum(p => Ways(merged, p.Entry).Count(m => m.W >= 0 && MathF.Abs(m.X - held) > 0.01f * held));
        var known = finest.Sum(p => Ways(left, p.Entry).Count(m => m.W >= 0));
        var brightest = finest.Max(p => Ways(through, p.Entry).Max(m => m.X));
        var said = $"{count} points gather pi times the walls' light within {worst:0.000000} of it, {Off(left)} of the finest cascade's "
            + $"{known} merged ways lying a hundredth off it, and had the ways no ray reached let all through, "
            + $"{Off(through)} of {finest.Count * SplitStoreShape.MergedWays(0)} would, the brightest at {brightest:0.000}";
        output.WriteLine(said);
        Assert.True(worst < 1e-4f && Off(left) == 0, said);
    }
}
