using System.Numerics;
using Xunit;
using Xunit.Abstractions;
using static RadianceCascades.Tests.VoxelStoreOnCpu;

namespace RadianceCascades.Tests;

/// <summary>
/// What moves in the voxel store, things filled in a space of their own and walked by rays through
/// their copies, against the same faces standing still and against their triangles.
/// </summary>
public sealed class VoxelCopiesTests(ITestOutputHelper output)
{
    private const float Cell = 1f / 16f;

    private static readonly VoxelStoreShape Store = new()
    {
        Levels = 2, Side = 256, Finest = Cell, ThingWidths = 60, Blocks = 192, BrickPages = 2048, RecordPages = 4096, Regions = 128, Cuts = 20_000,
        Pairs = 200_000, Pieces = 1_000_000, Cells = 500_000, Fulls = 32_768,
    };

    private static readonly (Vector3 Corner, float Cell)[] Levels = [(new(-128 * Cell), Cell), (new(-256 * Cell), 2 * Cell)];

    // A store with a scene that stands still and things that move, run on the CPU.
    private sealed class Moving
    {
        private readonly VoxelStoreOnCpu store = new(Store);
        private readonly uint[] buffer;

        internal Moving(VoxelScene? still = null, VoxelCopyShape? shape = null)
        {
            Copies = new(Store, shape ?? new() { Copies = 16_384, Things = 16 });
            buffer = new uint[Copies.Shape.Uints];
            Array.Fill(buffer, 0xDEADBEEFu);
            if (still is null)
                return;
            var batch = new VoxelBatch(Store);
            for (int l = 0; l < Levels.Length; l++)
            {
                int row = batch.AddLevel(Levels[l].Cell, Levels[l].Corner, l * Store.LevelRegions);
                for (int place = 0; place < Store.LevelRegions; place++)
                    batch.AddRegion(row, place);
                still.AddTo(batch, row);
            }
            Assert.Empty(VoxelBatch.Refused(store.Fill(batch, still)));
        }

        internal VoxelCopies Copies { get; }

        internal int PagesTaken => store.PagesTaken;

        internal int Thing(VoxelScene faces, float? cell = null, int widths = VoxelCopyShape.MostWidths)
        {
            var places = faces.Triangles.SelectMany(t => new[] { t.A, t.B, t.C }).ToList();
            int thing = Copies.AddThing(places.Aggregate(Vector3.Min), places.Aggregate(Vector3.Max), cell, widths) ?? throw new InvalidOperationException("no room");
            Fill(thing, faces);
            return thing;
        }

        internal void Fill(int thing, VoxelScene? faces)
        {
            var batch = new VoxelBatch(Store, things: true);
            var (first, count) = Copies.Fill(batch, thing);
            for (int row = first; row < first + count; row++)
                faces?.AddTo(batch, row);
            Assert.Empty(VoxelBatch.Refused(store.Fill(batch, faces ?? new())));
        }

        internal int Stand(Vector3 eye = default, Order order = Order.Rising)
        {
            int left = Copies.Stand(eye, [.. Levels.Select(l => l.Corner)]);
            Copies.Frame.CopyTo(buffer);
            Copies.Things.CopyTo(buffer.AsSpan(Copies.Shape.ThingsAt));
            Run(0, Copies.EmptyGroups, order, [], []);
            Run(1, Copies.StandGroups, order, [], []);
            return left;
        }

        internal (Met Met, int Copy)[] Walk(IReadOnlyList<Ray> rays)
        {
            var met = new float[13 * rays.Count];
            Run(2, (rays.Count + 63) / 64, Order.Rising, [.. rays.SelectMany(r => new[] { r.Origin.X, r.Origin.Y, r.Origin.Z, r.Way.X, r.Way.Y, r.Way.Z, r.To, r.Face.X, r.Face.Y, r.Face.Z })], met);
            Vector3 At(int k) => new(met[k], met[k + 1], met[k + 2]);
            return [.. Enumerable.Range(0, rays.Count).Select(i => 13 * i).Select(i => (new Met((int)met[i], (int)met[i + 1], At(i + 2), At(i + 5), At(i + 8), met[i + 11]), (int)met[i + 12]))];
        }

        internal bool[] About(IReadOnlyList<Vector3> places)
        {
            var about = new float[places.Count];
            Run(3, (places.Count + 63) / 64, Order.Rising, [.. places.SelectMany(p => new[] { p.X, p.Y, p.Z, 0, 0, 0, 0, 0, 0, 0 })], about);
            return [.. about.Select(a => a > 0)];
        }

        internal Met[] WalkStill(IReadOnlyList<Ray> rays) => store.Walk(Levels, rays);

        private void Run(int pass, int groups, Order order, float[] rays, float[] met)
        {
            if (groups == 0)
                return;
            uint threads = pass >= 2 ? (uint)rays.Length / 10 : 64 * (uint)groups;
            uint stride = order == Order.Rising ? 1 : order == Order.Falling ? threads - 1 : new uint[] { 1009, 1013, 1019 }.First(prime => threads % prime != 0);
            CpuKernel.Run("voxel_copies_cpu.slang", ((uint)groups, 1, 1),
                new[] { (uint)pass, threads, stride, order == Order.Falling ? threads - 1 : 0, (uint)Levels.Length, (uint)Store.Side, (uint)Copies.Shape.Copies, (uint)Copies.Shape.Things, (uint)Copies.Shape.Entries },
                store.Tops, store.Blocks, store.Bricks, store.Records, buffer, Levels.SelectMany(l => new[] { l.Corner.X, l.Corner.Y, l.Corner.Z, l.Cell }).ToArray(),
                rays.Length > 0 ? rays : new float[1], met.Length > 0 ? met : new float[1]);
        }
    }

    private static Vector3 WayOf(Random random)
    {
        float z = 2 * random.NextSingle() - 1, a = MathF.Tau * random.NextSingle(), r = MathF.Sqrt(1 - z * z);
        return new(r * MathF.Cos(a), r * MathF.Sin(a), z);
    }

    private static Vector3 Strewn(Random random) => new(2 * random.NextSingle() - 1, 2 * random.NextSingle() - 1, 2 * random.NextSingle() - 1);

    private static VoxelScene.Triangle Moved(VoxelScene.Triangle t, Matrix4x4 by) =>
        t with { A = Vector3.Transform(t.A, by), B = Vector3.Transform(t.B, by), C = Vector3.Transform(t.C, by) };

    private static VoxelScene Moved(VoxelScene scene, Matrix4x4 by) => new VoxelScene().Add(scene.Triangles.Select(t => Moved(t, by)));

    // Rays to a place from about it, half of them from the faces of a box there.
    private static List<Ray> About(Vector3 middle, Vector3 half, int count)
    {
        var (random, rays) = (new Random(7), new List<Ray>());
        for (int i = 0; i < count; i++)
        {
            var (from, face) = (middle + 3 * WayOf(random), Vector3.Zero);
            var way = Vector3.Normalize(middle + half * 1.2f * Strewn(random) - from);
            if (i % 2 == 0)
            {
                int axis = random.Next(3);
                float sign = random.Next(2) * 2 - 1;
                from = middle + half * Strewn(random);
                from[axis] = middle[axis] + sign * half[axis];
                face[axis] = sign;
                way = WayOf(random);
                if (Vector3.Dot(way, face) < 0)
                    way = -way;
            }
            rays.Add(new(from, way, 100, face));
        }
        return rays;
    }

    [CpuKernelFact]
    public void A_Cube_That_Stands_As_A_Copy_Reads_As_The_Same_Cube_Of_The_Still_Store()
    {
        // The cube steps by whole cells, so its cells in its own space are those of the world.
        var (middle, half, step) = (new Vector3(0.53f, 0.47f, 0.51f), new Vector3(0.5f, 0.4f, 0.45f), new Vector3(-3.5f, 1.25f, 2.0625f));
        var cube = new VoxelScene().Add(VoxelScene.Box(middle, half, Quaternion.Identity, color: 0x4080C0), glow: 3);
        var (still, moving) = (new Moving(new VoxelScene().Add(VoxelScene.Box(middle + step, half, Quaternion.Identity, color: 0x4080C0), glow: 3)), new Moving());
        int copy = moving.Copies.AddCopy(moving.Thing(cube), Matrix4x4.CreateTranslation(step))!.Value;
        Assert.Equal(0, moving.Stand());
        var rays = About(middle + step, half, 100_000);
        var (expected, met) = (still.WalkStill(rays), moving.Walk(rays));
        int hits = 0, off = 0, chances = 0;
        for (int i = 0; i < rays.Count; i++)
        {
            hits += expected[i].Kind != 0 ? 1 : 0;
            Assert.Equal(met[i].Met.Kind != 0 ? copy + 1 : 0, met[i].Copy);
            var (a, b) = (expected[i], met[i].Met);
            if (a.Kind == b.Kind && (a.Kind == 0 || Vector3.Distance(a.Place, b.Place) < 1e-3f) && Vector3.Distance(a.Face, b.Face) < 1e-3f && (a.Color, a.Glow) == (b.Color, b.Glow))
                continue;
            // A full cell stops a ray by a chance of its own place in the store, as the cube's
            // corners do.
            if (a.Kind == 3 || b.Kind == 3)
                chances++;
            else
                off++;
        }
        output.WriteLine($"{hits} of {rays.Count} rays meet the cube, {off} elsewhere than still and {chances} by another chance");
        Assert.InRange(hits, 20_000, 60_000);
        Assert.True(off <= 10, $"{off} rays meet the copy elsewhere than the still cube");
        Assert.True(chances <= 1_000, $"{chances} rays meet a full cell by another chance");
    }

    [CpuKernelFact]
    public void A_Ray_Ends_Where_The_Triangles_Of_Turned_And_Stretched_Copies_End_It()
    {
        var random = new Random(5);
        var floor = VoxelScene.Box(new(0, -3.03f, 0), new(7, 0.25f, 7), Quaternion.Identity).ToList();
        VoxelScene[] shapes =
        [
            new VoxelScene().Add(VoxelScene.Box(default, new(0.5f), Quaternion.Identity)),
            new VoxelScene().Add(VoxelScene.Box(new(0.3f, 0, 0), new(0.9f, 0.2f, 0.35f), Quaternion.Identity)),
            new VoxelScene().Add(VoxelScene.Box(default, new(0.6f, 0.1f, 0.6f), Quaternion.Identity)).Add(VoxelScene.Box(new(0, 0.5f, 0), new(0.2f, 0.4f, 0.2f), Quaternion.Identity)),
        ];
        var moving = new Moving(new VoxelScene().Add(floor));
        var things = shapes.Select(shape => moving.Thing(shape)).ToArray();
        var truth = new VoxelScene().Add(floor);
        for (int i = 0; i < 60; i++)
        {
            // Every other copy is mirrored.
            var scale = new Vector3(0.7f) + 0.6f * new Vector3(random.NextSingle(), random.NextSingle(), random.NextSingle());
            var world = Matrix4x4.CreateScale(i % 2 == 0 ? scale : scale with { X = -scale.X }) * Matrix4x4.CreateFromAxisAngle(WayOf(random), 6 * random.NextSingle())
                * Matrix4x4.CreateTranslation(5 * Strewn(random) with { Y = 0.5f * random.NextSingle() - 0.25f });
            moving.Copies.AddCopy(things[i % 3], world);
            // A mirror turns a triangle's corners the other way round, so the two of them change
            // places for its front to stay out.
            truth.Add(shapes[i % 3].Triangles.Select(t => Moved(t, world)).Select(t => i % 2 == 0 ? t : t with { B = t.C, C = t.B }));
        }
        Assert.Equal(0, moving.Stand(new(0.4f, 0.2f, -0.3f)));
        var rays = Enumerable.Range(0, 50_000).Select(_ => new Ray(new Vector3(6, 2.6f, 6) * Strewn(random), WayOf(random), 40)).ToList();
        var met = moving.Walk(rays);
        int off = 0, past = 0, early = 0, copies = 0, planes = 0, turned = 0, sides = 0;
        for (int i = 0; i < rays.Count; i++)
        {
            var (traced, which) = truth.Traced(rays[i].Origin, rays[i].Way);
            float t = met[i].Met.Kind == 0 ? float.PositiveInfinity : Vector3.Distance(met[i].Met.Place, rays[i].Origin);
            copies += met[i].Copy > 0 ? 1 : 0;
            if (t == traced || MathF.Abs(t - traced) <= Cell)
            {
                // A plane of a copy stands as its triangle does and shows the side it does.
                if (met[i].Copy > 0 && met[i].Met.Kind != 3)
                {
                    var (a, b, c) = (truth.Triangles[which].A, truth.Triangles[which].B, truth.Triangles[which].C);
                    var normal = Vector3.Normalize(Vector3.Cross(b - a, c - a));
                    planes++;
                    turned += MathF.Abs(Vector3.Dot(normal, met[i].Met.Face)) < 0.98f ? 1 : 0;
                    sides += (Vector3.Dot(normal, rays[i].Way) < 0) != (met[i].Met.Kind == 1) ? 1 : 0;
                }
                continue;
            }
            off++;
            past += t > traced ? 1 : 0;
            early += t < traced ? 1 : 0;
        }
        output.WriteLine($"{copies} of {rays.Count} rays meet a copy, {100f * off / rays.Count:0.000}% end over a cell off, {early} before the triangle and {past} past it, {turned} of {planes} planes stand otherwise and {sides} show the other side");
        Assert.True(copies > 5_000, $"{copies} rays meet a copy");
        Assert.True(turned <= planes / 20, $"{turned} of {planes} planes stand otherwise than their triangle");
        Assert.True(sides <= planes / 100, $"{sides} of {planes} planes show the other side than their triangle");
        Assert.True(off <= rays.Count / 100, $"{off} of {rays.Count} rays end more than a cell from their triangle");
    }

    [CpuKernelFact]
    public void A_Closed_Room_That_Moves_Lets_None_Of_Its_Rays_Out()
    {
        var (half, wall, world) = (new Vector3(3, 2, 2.5f), 0.25f, Matrix4x4.CreateFromYawPitchRoll(0.5f, 0.3f, 0.2f) * Matrix4x4.CreateTranslation(0.13f, -0.21f, 0.07f));
        var moving = new Moving();
        moving.Copies.AddCopy(moving.Thing(new VoxelScene().Add(VoxelScene.Room(default, half, wall, Quaternion.Identity))), world);
        Assert.Equal(0, moving.Stand());
        var (random, rays) = (new Random(7), new List<Ray>());
        for (int i = 0; i < 100_000; i++)
        {
            var (p, way, face) = (Strewn(random) * (half - new Vector3(Cell)), WayOf(random), Vector3.Zero);
            if (i % 2 == 0)
            {
                int axis = random.Next(3);
                float sign = random.Next(2) * 2 - 1;
                p[axis] = sign * half[axis];
                face[axis] = -sign;
                face = Vector3.TransformNormal(face, world);
                if (Vector3.Dot(way, face) < 0)
                    way = -way;
            }
            rays.Add(new(Vector3.Transform(p, world), way, 1000, face));
        }
        Matrix4x4.Invert(world, out var inward);
        int left = moving.Walk(rays).Count(m =>
        {
            var p = Vector3.Abs(Vector3.Transform(m.Met.Place, inward)) - half - new Vector3(wall + 2 * Cell);
            return m.Met.Kind == 0 || MathF.Max(p.X, MathF.Max(p.Y, p.Z)) > 0;
        });
        output.WriteLine($"{left} of 100,000 rays left the room");
        Assert.True(left <= 10, $"{left} of 100,000 rays left the room, and 10 may");
    }

    [CpuKernelFact]
    public void Among_Ten_Thousand_Copies_A_Ray_Meets_The_Nearest_In_Whatever_Order_They_Are_Written()
    {
        // Cubes of 1 within 50 of the eye, of 4 to 8 within 180 and of 4 to 24 out to 900, so each
        // grid holds some.
        var (random, moving, boxes) = (new Random(3), new Moving(), new List<(Vector3 Middle, float Half, Matrix4x4 Inward)>());
        int thing = moving.Thing(new VoxelScene().Add(VoxelScene.Box(default, new(0.5f), Quaternion.Identity)));
        var eye = new Vector3(3.3f, 1.2f, -7.7f);
        for (int i = 0; i < 10_000; i++)
        {
            var (wide, reach) = (i % 10) switch { 0 => (4 + 20 * random.NextSingle(), 900), 1 => (4 + 4 * random.NextSingle(), 180), _ => (1f, 50) };
            var world = Matrix4x4.CreateScale(wide) * Matrix4x4.CreateFromAxisAngle(WayOf(random), 6 * random.NextSingle())
                * Matrix4x4.CreateTranslation(eye + reach * Strewn(random));
            moving.Copies.AddCopy(thing, world);
            Matrix4x4.Invert(world, out var inward);
            boxes.Add((world.Translation, wide * 0.8661f, inward));
        }
        var rays = Enumerable.Range(0, 4_000).Select(i => new Ray(eye + (i % 2 == 0 ? 40 : 700) * Strewn(random), WayOf(random), 600)).ToList();
        Assert.Equal(0, moving.Stand(eye));
        var met = moving.Walk(rays);
        foreach (var order in new[] { Order.Falling, Order.Strewn })
        {
            moving.Stand(eye, order);
            Assert.Equal(met, moving.Walk(rays));
        }
        var grids = Enumerable.Range(13, 3).Select(k => moving.Copies.Frame[k]).ToArray();
        int inside = 0, hits = 0, off = 0, early = 0;
        for (int i = 0; i < rays.Count; i++)
        {
            float best = float.PositiveInfinity;
            bool within = false;
            foreach (var (middle, half, inward) in boxes)
            {
                var toward = middle - rays[i].Origin;
                float along = Vector3.Dot(toward, rays[i].Way);
                if (toward.LengthSquared() - along * along > half * half)
                    continue;
                Vector3 o = Vector3.Transform(rays[i].Origin, inward), w = Vector3.TransformNormal(rays[i].Way, inward), a = (new Vector3(-0.5f) - o) / w, b = (new Vector3(0.5f) - o) / w;
                var (near, far) = (Vector3.Min(a, b), Vector3.Max(a, b));
                float enter = MathF.Max(near.X, MathF.Max(near.Y, near.Z)), leave = MathF.Min(far.X, MathF.Min(far.Y, far.Z));
                within |= enter < 0 && leave > 0 && enter < leave;
                if (enter > 0 && enter < leave && enter < best)
                    best = enter;
            }
            if (within || best > 600 && best < 602)
            {
                inside++;
                continue;
            }
            best = best > 600 ? float.PositiveInfinity : best;
            float t = met[i].Met.Kind == 0 ? float.PositiveInfinity : Vector3.Distance(met[i].Met.Place, rays[i].Origin);
            hits += t < float.PositiveInfinity ? 1 : 0;
            float cell = met[i].Copy > 0 ? boxes[met[i].Copy - 1].Half / 0.8661f * 2 / 16 : 2f / 16;
            if (t == best || MathF.Abs(t - best) <= cell)
                continue;
            off++;
            early += t < best ? 1 : 0;
        }
        output.WriteLine($"{grids[0]}, {grids[1]} and {grids[2]} copies stand in the grids, {hits} rays meet one, {off} over two cells off, {early} of them before it, {inside} start in one and are left out");
        Assert.All(grids, many => Assert.True(many > 100, $"a grid holds {many} copies"));
        Assert.True(hits > 1_000, $"{hits} rays meet a copy");
        Assert.True(off <= rays.Count / 100, $"{off} of {rays.Count} rays end elsewhere than at the nearest copy");
    }

    /// <summary>
    /// An engine asks this of each pixel before it sends the ray that tells which copy the pixel
    /// shows, so a place on a copy that has none about it would lose its copy.
    /// </summary>
    [CpuKernelFact]
    public void A_Place_Has_A_Copy_About_It_Where_One_Stands_In_Its_Cell_Of_A_Grid()
    {
        var (random, moving, corners) = (new Random(11), new Moving(), new List<Vector3>());
        int thing = moving.Thing(new VoxelScene().Add(VoxelScene.Box(default, new(0.5f), Quaternion.Identity)));
        var eye = new Vector3(3.3f, 1.2f, -7.7f);
        Vector3 Any(int i) => eye + (i % 3) switch { 0 => 15, 1 => 60, _ => 300 } * Strewn(random);
        var places = Enumerable.Range(0, 30_000).Select(Any).ToList();
        moving.Stand(eye);
        Assert.DoesNotContain(true, moving.About(places));
        for (int i = 0; i < 300; i++)
        {
            float wide = (i % 3) switch { 0 => 0.3f, 1 => 6, _ => 20 };
            var world = Matrix4x4.CreateScale(wide) * Matrix4x4.CreateFromAxisAngle(WayOf(random), 6 * random.NextSingle()) * Matrix4x4.CreateTranslation(Any(i));
            moving.Copies.AddCopy(thing, world);
            for (int corner = 0; corner < 8; corner++)
                corners.Add(Vector3.Transform(new((corner & 1) - 0.5f, (corner >> 1 & 1) - 0.5f, (corner >> 2) - 0.5f), world));
        }
        int left = moving.Stand(eye);
        var frame = moving.Copies.Frame.ToArray();
        // The cells of the grids by what the frame says of each copy, whose row names the first of
        // its cells, how many more there are along each axis and their grid.
        var cells = new HashSet<(uint Grid, Vector3 Cell)>();
        for (int copy = 0; copy < 300; copy++)
        {
            uint held = frame[16 + 32 * copy + 29];
            for (uint z = 0; held != 0 && z <= (held >> 22 & 3); z++)
                for (uint y = 0; y <= (held >> 20 & 3); y++)
                    for (uint x = 0; x <= (held >> 18 & 3); x++)
                        cells.Add((held >> 24 & 3, new((held & 63) + x, (held >> 6 & 63) + y, (held >> 12 & 63) + z)));
        }
        float Of(uint at) => BitConverter.UInt32BitsToSingle(frame[at]);
        bool Stands(Vector3 place) => Enumerable.Range(0, 3).Any(g =>
        {
            uint at = 4 * (uint)g;
            var cell = (place - new Vector3(Of(at), Of(at + 1), Of(at + 2))) / Of(at + 3);
            return cells.Contains(((uint)g, new(MathF.Floor(cell.X), MathF.Floor(cell.Y), MathF.Floor(cell.Z))));
        });
        var about = moving.About(places);
        Assert.Equal(places.Select(Stands), about);
        Assert.All(new[] { 13, 14, 15 }, grid => Assert.True(frame[grid] > 20, $"a grid holds {frame[grid]} copies"));
        int stands = about.Count(a => a), bare = moving.About(corners).Chunk(8).Count(of => of.Contains(false));
        output.WriteLine($"{stands} of {places.Count} places have a copy about them, {bare} copies have a corner without one and {left} stand in no grid");
        Assert.InRange(stands, 100, places.Count / 2);
        Assert.Equal(left, bare);
    }

    [CpuKernelFact]
    public void Without_A_Copy_A_Ray_Reads_The_Still_Store_To_The_Bit()
    {
        var (middle, half) = (new Vector3(0.13f, -0.21f, 0.07f), new Vector3(2, 1.6f, 1.8f));
        var moving = new Moving(new VoxelScene().Add(VoxelScene.Box(middle, half, Quaternion.CreateFromYawPitchRoll(0.5f, 0.3f, 0.2f), color: 0x4080C0), stands: 0.7f));
        int thing = moving.Thing(new VoxelScene().Add(VoxelScene.Box(default, new(0.5f), Quaternion.Identity)));
        var rays = About(middle, half, 20_000);
        var expected = moving.WalkStill(rays).Select(met => (met, 0));
        moving.Stand();
        Assert.Equal((0, 0), (moving.Copies.EmptyGroups, moving.Copies.StandGroups));
        Assert.Equal(expected, moving.Walk(rays));
        // One that came and went leaves nothing.
        int copy = moving.Copies.AddCopy(thing, Matrix4x4.CreateTranslation(middle + new Vector3(0, 2.5f, 0)))!.Value;
        moving.Stand();
        Assert.NotEqual(expected, moving.Walk(rays));
        moving.Copies.RemoveCopy(copy);
        moving.Stand();
        Assert.Equal(expected, moving.Walk(rays));
    }

    [CpuKernelFact]
    public void A_Thing_Gives_Back_What_It_Held()
    {
        var moving = new Moving();
        var box = new VoxelScene().Add(VoxelScene.Box(default, new(0.5f), Quaternion.Identity));
        int thing = moving.Thing(box), held = moving.PagesTaken;
        moving.Fill(thing, box);
        Assert.Equal(held, moving.PagesTaken);
        moving.Fill(thing, null);
        Assert.Equal(0, moving.PagesTaken);
        moving.Copies.RemoveThing(thing);
        Assert.Equal(thing, moving.Thing(box));
        Assert.Equal(held, moving.PagesTaken);
    }

    private static readonly Vector3[] Corners = [.. Levels.Select(l => l.Corner)];

    // The width a copy is read at, by its row of the frame.
    private static int WidthOf(VoxelCopies copies, int copy) => (int)(copies.Frame[16 + 32 * copy + 28] >> 16);

    [Fact]
    public void A_Thing_Takes_The_Widths_Its_Size_Asks_For_And_A_Copy_The_One_Of_The_Stores_Cells()
    {
        var copies = new VoxelCopies(Store, new());
        int Widths(float side, float? cell = null, int most = 5)
        {
            int thing = copies.AddThing(new(-side / 2), new(side / 2), cell, most)!.Value;
            var batch = new VoxelBatch(Store, things: true);
            int many = copies.Fill(batch, thing).Count;
            copies.RemoveThing(thing);
            return many;
        }
        // 4, 16, 64 and 112 cells of a sixteenth, 80 of a fourth, and one width alone.
        Assert.Equal([1, 2, 4, 5, 5, 1], new[] { Widths(0.25f), Widths(1), Widths(4), Widths(7), Widths(20), Widths(4, 2 * Cell, 1) });
        int cube = copies.AddThing(new(-0.5f), new(0.5f))!.Value, wide = copies.AddThing(new(-2), new(2))!.Value;
        // Near the eye, in the level of twice the cells, and at half and at three times the scale.
        int[] at =
        [
            copies.AddCopy(wide, Matrix4x4.Identity)!.Value, copies.AddCopy(wide, Matrix4x4.CreateTranslation(12, 0, 0))!.Value,
            copies.AddCopy(wide, Matrix4x4.CreateScale(0.25f))!.Value, copies.AddCopy(wide, Matrix4x4.CreateScale(3))!.Value,
            copies.AddCopy(cube, Matrix4x4.CreateScale(0.1f))!.Value,
        ];
        Assert.Equal(0, copies.Stand(default, Corners));
        Assert.Equal([0, 1, 2, 0, 1], at.Select(copy => WidthOf(copies, copy)));
        var twice = new VoxelCopies(Store, new()) { Wider = 2 };
        twice.AddCopy(twice.AddThing(new(-2), new(2))!.Value, Matrix4x4.Identity);
        twice.Stand(default, Corners);
        Assert.Equal(1, WidthOf(twice, 0));
    }

    [Fact]
    public void A_Copy_No_Grid_Holds_Is_Counted_And_What_There_Is_No_Room_For_Is_Said()
    {
        var copies = new VoxelCopies(Store with { ThingWidths = 3 }, new() { Copies = 5, Things = 2, Entries = 40 });
        int thing = copies.AddThing(new(-0.5f), new(0.5f))!.Value;
        Assert.Null(copies.AddThing(new(-0.5f), new(0.5f)));
        // One in 8 cells, one past the widest grid, one too wide for it and one of no size.
        copies.AddCopy(thing, Matrix4x4.Identity);
        copies.AddCopy(thing, Matrix4x4.CreateTranslation(0, 0, 1100));
        copies.AddCopy(thing, Matrix4x4.CreateScale(70));
        copies.AddCopy(thing, Matrix4x4.CreateScale(0));
        Assert.Equal((3, 1), (copies.Stand(default, Corners), copies.Standing));
        copies.AddCopy(thing, Matrix4x4.CreateTranslation(8, 8, 8));
        Assert.Null(copies.AddCopy(thing, Matrix4x4.Identity));
        copies.MoveCopy(1, Matrix4x4.CreateTranslation(-8, 0, 8));
        copies.MoveCopy(2, Matrix4x4.CreateTranslation(-8, 8, 8));
        copies.MoveCopy(3, Matrix4x4.CreateTranslation(-8, 8, -8));
        Assert.Equal((0, 5), (copies.Stand(default, Corners), copies.Standing));
        // Each cube across the cells' corners takes 8 of the 40 entries. One of 3 units takes 27
        // and stands second, so the three after it find no room.
        copies.RemoveCopy(1);
        Assert.Equal(1, copies.AddCopy(thing, Matrix4x4.CreateScale(3) * Matrix4x4.CreateTranslation(1, 1, 1)));
        Assert.Equal((3, 2), (copies.Stand(default, Corners), copies.Standing));
        Assert.Throws<InvalidOperationException>(() => copies.RemoveThing(thing));
        Assert.Throws<ArgumentOutOfRangeException>(() => copies.MoveCopy(9, Matrix4x4.Identity));
        Assert.Throws<ArgumentException>(() => copies.Fill(new VoxelBatch(copies.Store), thing));
    }

    [Fact]
    public void A_Copy_That_Goes_On_Is_Named_By_Its_Number_And_Opens_No_Turn()
    {
        var (copies, changes) = (new VoxelCopies(Store, new() { Copies = 64, Things = 4 }), new VoxelLightChanges(Store));
        var (corners, lamps) = (Levels.Select(l => l.Corner).ToArray(), Array.Empty<VoxelLamp?>());
        // A turn's first frame, whether it opens, whether copies alone went on and the copies its
        // boxes name.
        (bool Opens, bool Moves, uint[] Copies) Turn()
        {
            copies.Tell(changes);
            var turn = changes.Next(corners, null, lamps)!.Value;
            var first = (turn.Opens, turn.Moves, turn.Boxes.Select(box => box.Copy).ToArray());
            for (int frame = 1; frame < VoxelLightChanges.Frames; frame++)
                Assert.Equal((first.Opens, first.Moves), changes.Next(corners, null, lamps) is { } next ? (next.Opens, next.Moves) : default);
            return first;
        }
        int thing = copies.AddThing(new(-0.5f), new(0.5f))!.Value;
        Matrix4x4 At(int number, float on) => Matrix4x4.CreateTranslation(2 * number - 10, on, 0);
        var numbers = Enumerable.Range(0, 10).Select(i => copies.AddCopy(thing, At(i, 0))!.Value).ToArray();
        var came = Turn();
        Assert.Equal((true, false), (came.Opens, came.Moves));
        Assert.All(came.Copies, copy => Assert.Equal(0u, copy));
        copies.MoveCopy(numbers[3], At(3, 1));
        var one = Turn();
        Assert.Equal((false, true, (uint)numbers[3] + 1), (one.Opens, one.Moves, Assert.Single(one.Copies)));
        // A change of the store beside it opens one, though a turn of copies ran before.
        copies.MoveCopy(numbers[3], At(3, 2));
        changes.Add(new(20), new(21));
        var both = Turn();
        Assert.Equal((true, false), (both.Opens, both.Moves));
        Assert.Equal(new uint[] { 0, (uint)numbers[3] + 1 }, both.Copies.Order());
        // Past eight the boxes that are joined name none.
        foreach (int number in numbers)
            copies.MoveCopy(number, At(number, 3));
        var many = Turn();
        Assert.Equal((false, true, VoxelLightChanges.MostBoxes), (many.Opens, many.Moves, many.Copies.Length));
        Assert.Contains(VoxelLightBox.Several, many.Copies);
        Assert.DoesNotContain(0u, many.Copies);
    }

    [Fact]
    public void What_Moves_Is_Named_To_The_Light_Once_It_Went_A_Quarter_Of_A_Cell()
    {
        var (copies, changes) = (new VoxelCopies(Store, new() { Copies = 64, Things = 4 }), new VoxelLightChanges(Store));
        var (corners, lamps) = (Levels.Select(l => l.Corner).ToArray(), Array.Empty<VoxelLamp?>());
        // The boxes of a turn that starts in the next frame, whose other frames pass too.
        IReadOnlyList<VoxelLightBox>? Turn(Action<int>? during = null)
        {
            copies.Tell(changes);
            if (changes.Next(corners, null, lamps) is not { } turn)
                return null;
            Assert.Equal(0, turn.Part);
            var boxes = turn.Boxes.ToArray();
            for (int frame = 1; frame < VoxelLightChanges.Frames; frame++)
            {
                during?.Invoke(frame);
                copies.Tell(changes);
                Assert.Equal(frame, changes.Next(corners, null, lamps)!.Value.Part);
            }
            return boxes;
        }
        void Spans(Vector3 low, Vector3 high, IReadOnlyList<VoxelLightBox>? boxes)
        {
            var box = Assert.Single(boxes!);
            Assert.True(Vector3.Distance(low, box.Low) < 1e-4f && Vector3.Distance(high, box.High) < 1e-4f, $"{box} and not {low} to {high}");
        }
        var half = new Vector3(0.5f);
        int thing = copies.AddThing(-half, half)!.Value, copy = copies.AddCopy(thing, Matrix4x4.Identity)!.Value;
        Spans(-half, half, Turn());
        Assert.Null(Turn());
        // What went less waits until it adds up, and the box spans the way it took.
        var x = Vector3.UnitX * Cell / 6;
        copies.MoveCopy(copy, Matrix4x4.CreateTranslation(x));
        Assert.Null(Turn());
        copies.MoveCopy(copy, Matrix4x4.CreateTranslation(2 * x));
        Spans(-half, half + 2 * x, Turn(frame => copies.MoveCopy(copy, Matrix4x4.CreateTranslation((2 + 3 * frame) * x))));
        Spans(-half + 2 * x, half + 11 * x, Turn());
        // So does that of one that is back where it was.
        copies.MoveCopy(copy, Matrix4x4.CreateTranslation(20 * x));
        copies.MoveCopy(copy, Matrix4x4.CreateTranslation(11 * x));
        Spans(-half + 11 * x, half + 20 * x, Turn());
        Assert.Null(Turn());
        // One that turns on the spot goes by its corners.
        copies.MoveCopy(copy, Matrix4x4.CreateRotationY(0.02f) * Matrix4x4.CreateTranslation(11 * x));
        Assert.Null(Turn());
        copies.MoveCopy(copy, Matrix4x4.CreateRotationY(0.03f) * Matrix4x4.CreateTranslation(11 * x));
        Assert.NotNull(Turn());
        // One squeezed to nothing and one taken away are named where they stood, and then no more.
        copies.MoveCopy(copy, Matrix4x4.CreateScale(1, 0, 1));
        Assert.NotNull(Turn());
        Assert.Null(Turn());
        copies.MoveCopy(copy, Matrix4x4.Identity);
        Spans(-half, half, Turn());
        copies.RemoveCopy(copy);
        Spans(-half, half, Turn());
        Assert.Null(Turn());
        // A number that is given out again counts on, by which its cells of light are told apart.
        uint Count(int number) => copies.Frame[16 + 32 * number + 30];
        uint before = Count(copy);
        for (int again = 0; again < 64 && copies.AddCopy(thing, Matrix4x4.Identity) != copy; again++)
            copies.RemoveCopy(again == 0 ? 1 : again + 1 & 63);
        Assert.Equal(before + 1, Count(copy));
    }

    [Fact]
    public void Copies_Named_To_The_Light_In_Each_Frame_Allocate_Nothing()
    {
        var (copies, changes) = (new VoxelCopies(Store, new() { Copies = 64, Things = 4 }), new VoxelLightChanges(Store));
        var (corners, lamps) = (Levels.Select(l => l.Corner).ToArray(), Array.Empty<VoxelLamp?>());
        int thing = copies.AddThing(new(-0.5f), new(0.5f))!.Value;
        var numbers = Enumerable.Range(0, 32).Select(i => copies.AddCopy(thing, Matrix4x4.CreateTranslation(i, 0, 0))!.Value).ToArray();
        void Frames(int from, int count)
        {
            for (int frame = from; frame < from + count; frame++)
            {
                foreach (int number in numbers)
                    copies.MoveCopy(number, Matrix4x4.CreateTranslation(number, 0.01f * frame, 0));
                copies.Tell(changes);
                changes.Next(corners, null, lamps);
                copies.Stand(default, corners);
            }
        }
        Frames(0, 64);
        long before = GC.GetAllocatedBytesForCurrentThread();
        Frames(64, 64);
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    [Fact]
    public void A_Frame_Of_Copies_That_Move_Allocates_Nothing()
    {
        var copies = new VoxelCopies(Store, new());
        int thing = copies.AddThing(new(-0.5f), new(0.5f))!.Value;
        for (int i = 0; i < 100; i++)
            copies.AddCopy(thing, Matrix4x4.CreateTranslation(i % 10, 0, i / 10));
        copies.Stand(default, Corners);
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int frame = 0; frame < 16; frame++)
        {
            for (int copy = 0; copy < 100; copy++)
                copies.MoveCopy(copy, Matrix4x4.CreateRotationY(0.1f * frame) * Matrix4x4.CreateTranslation(copy % 10, frame, copy / 10));
            copies.Stand(new(frame), Corners);
        }
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }
}
