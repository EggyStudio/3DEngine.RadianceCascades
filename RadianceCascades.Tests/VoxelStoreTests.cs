using System.Numerics;
using Xunit;
using Xunit.Abstractions;
using static RadianceCascades.Tests.VoxelStoreOnCpu;

namespace RadianceCascades.Tests;

/// <summary>
/// The store of filled voxels, filled from triangles and walked by rays on the CPU from the
/// library's Slang, against the triangles themselves and against itself filled another way.
/// </summary>
public sealed class VoxelStoreTests(ITestOutputHelper output)
{
    private static readonly Quaternion Turned = Quaternion.CreateFromYawPitchRoll(0.5f, 0.3f, 0.2f);

    // A store of pools as large as a test's scene needs, of 256 cells a side unless it says.
    private static VoxelStoreShape Shape(int levels = 2, int side = 256) => new()
    {
        Levels = levels, Side = side, Finest = 1f / 16f, Blocks = 128, BrickPages = 2048, RecordPages = 4096, Regions = 128, Cuts = 20_000,
        Pairs = 200_000, Pieces = 1_000_000, Cells = 500_000, Fulls = 32_768,
    };

    // Adds a level to a batch with every region of its box and a scene's triangles.
    private static int Whole(VoxelBatch batch, VoxelScene scene, (Vector3 Corner, float Cell) level, int top,
        (int, int, int) innerFrom = default, (int, int, int) innerTo = default)
    {
        int row = batch.AddLevel(level.Cell, level.Corner, top, innerFrom: innerFrom, innerTo: innerTo);
        for (int place = 0; place < batch.Shape.LevelRegions; place++)
            batch.AddRegion(row, place);
        scene.AddTo(batch, row);
        return row;
    }

    // Two levels about the origin, the second twice as wide.
    private static (Vector3 Corner, float Cell)[] Levels(float cell, int count = 2, int side = 256) =>
        [.. Enumerable.Range(0, count).Select(l => (new Vector3(-side / 2 * cell * (1 << l)), cell * (1 << l)))];

    private static Vector3 WayOf(Random random)
    {
        float z = 2 * random.NextSingle() - 1, a = MathF.Tau * random.NextSingle(), r = MathF.Sqrt(1 - z * z);
        return new(r * MathF.Cos(a), r * MathF.Sin(a), z);
    }

    // Rays from inside a room, half from its faces and half from its air.
    private static List<Ray> Inside(Vector3 middle, Vector3 half, Quaternion turn, float cell, int count, float to)
    {
        var random = new Random(7);
        var rays = new List<Ray>();
        for (int i = 0; i < count; i++)
        {
            var p = new Vector3(2 * random.NextSingle() - 1, 2 * random.NextSingle() - 1, 2 * random.NextSingle() - 1) * (half - new Vector3(MathF.Min(cell, 0.1f)));
            var (way, face) = (WayOf(random), Vector3.Zero);
            if (i % 2 == 0)
            {
                int axis = random.Next(3);
                float sign = random.Next(2) * 2 - 1;
                p[axis] = sign * half[axis];
                face[axis] = -sign;
                face = Vector3.Transform(face, turn);
                if (Vector3.Dot(way, face) < 0)
                    way = -way;
            }
            rays.Add(new(middle + Vector3.Transform(p, turn), way, to, face));
        }
        return rays;
    }

    // The rays that end outside a room's outer faces by more than two cells, or nowhere.
    private static int Left(IReadOnlyList<Met> met, Vector3 middle, Vector3 half, Quaternion turn, float wall, float cell) => met.Count(m =>
    {
        var p = Vector3.Abs(Vector3.Transform(m.Place - middle, Quaternion.Inverse(turn))) - half - new Vector3(wall + 2 * cell);
        return m.Kind == 0 || MathF.Max(p.X, MathF.Max(p.Y, p.Z)) > 0;
    });

    [CpuKernelTheory]
    [InlineData(1f / 16f, 256, 10)]
    [InlineData(1f / 8f, 256, 10)]
    [InlineData(1f / 8f, 384, 10)]
    [InlineData(1f / 4f, 256, 10)]
    [InlineData(1f / 2f, 256, 200)]
    [InlineData(1f, 256, 200)]
    public void A_Closed_Room_Lets_None_Of_Its_Rays_Out(float cell, int side, int most)
    {
        var (middle, half, wall) = (new Vector3(0.13f, -0.21f, 0.07f), new Vector3(5, 2.6f, 4), 0.25f);
        var scene = new VoxelScene().Add(VoxelScene.Room(middle, half, wall, Turned));
        var (store, levels) = (new VoxelStoreOnCpu(Shape(side: side) with { Regions = 256 }), Levels(cell, side: side));
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, levels[0], 0);
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
        int left = Left(store.Walk(levels, Inside(middle, half, Turned, cell, 100_000, 1000)), middle, half, Turned, wall, cell);
        output.WriteLine($"cells of {cell}, {side} a side, {left} of 100,000 rays left the room");
        Assert.True(left <= most, $"{left} of 100,000 rays left the room, and {most} may");
    }

    // A mesh cut into triangles that measure at most a width along each axis.
    private static IEnumerable<VoxelScene.Triangle> Cut(IEnumerable<VoxelScene.Triangle> mesh, float most) => mesh.SelectMany(t =>
    {
        var (ab, bc, ca) = (Vector3.Abs(t.A - t.B), Vector3.Abs(t.B - t.C), Vector3.Abs(t.C - t.A));
        var wide = Vector3.Max(ab, Vector3.Max(bc, ca));
        if (MathF.Max(wide.X, MathF.Max(wide.Y, wide.Z)) <= most)
            return [t];
        var (p, q, r) = ((t.A + t.B) / 2, (t.B + t.C) / 2, (t.C + t.A) / 2);
        return Cut([t with { B = p, C = r }, t with { A = p, C = q }, t with { A = r, B = q }, t with { A = p, B = q, C = r }], most);
    });

    [CpuKernelTheory]
    [InlineData(100f)]
    [InlineData(4f)]
    [InlineData(1f)]
    [InlineData(0.25f)]
    public void A_Closed_Room_Whose_Walls_Lie_In_The_Cells_Sides_Lets_None_Of_Its_Rays_Out(float most)
    {
        const float cell = 1f / 16f;
        // The room of the finest triangles is a fourth as wide, so their number stays small.
        var (half, wall) = (new Vector3(1, 0.5f, 0.75f) * (most < 1 ? 0.25f : 1), 0.25f);
        var scene = new VoxelScene().Add(Cut(VoxelScene.Room(default, half, wall, Quaternion.Identity), most * cell));
        var (store, levels) = (new VoxelStoreOnCpu(Shape() with { Cuts = 200_000, Pairs = 400_000 }), Levels(cell));
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, levels[0], 0);
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
        int left = Left(store.Walk(levels, Inside(default, half, Quaternion.Identity, cell, 100_000, 1000)), default, half, Quaternion.Identity, wall, cell);
        output.WriteLine($"{scene.Triangles.Count} triangles, {left} of 100,000 rays left the room");
        Assert.True(left <= 10, $"{left} of 100,000 rays left the room, and 10 may");
    }

    [CpuKernelTheory]
    [InlineData(0f)]
    [InlineData(0.01f)]
    [InlineData(0.5f)]
    public void A_Cube_Lets_The_Rays_Beside_It_By_Wherever_Its_Faces_Lie_In_Their_Cells(float part)
    {
        const float cell = 1f / 16f;
        var middle = new Vector3(part * cell);
        var scene = new VoxelScene().Add(VoxelScene.Box(middle, new(0.5f), Quaternion.Identity));
        var (store, levels) = (new VoxelStoreOnCpu(Shape()), Levels(cell));
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, levels[0], 0);
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
        var random = new Random(9);
        Vector3 Strewn() => new(2 * random.NextSingle() - 1, 2 * random.NextSingle() - 1, 2 * random.NextSingle() - 1);
        var rays = new List<Ray>();
        for (int i = 0; i < 100_000; i++)
        {
            var from = 3 * WayOf(random);
            rays.Add(new(from, Vector3.Normalize(middle + 0.7f * Strewn() - from), 100));
        }
        var met = store.Walk(levels, rays);
        int early = 0, past = 0;
        for (int i = 0; i < rays.Count; i++)
        {
            float traced = scene.Traced(rays[i].Origin, rays[i].Way).T, t = met[i].Kind == 0 ? float.PositiveInfinity : Vector3.Distance(met[i].Place, rays[i].Origin);
            early += t < traced - cell ? 1 : 0;
            past += t > traced + cell ? 1 : 0;
        }
        output.WriteLine($"faces {part} into their cells, {early} of 100,000 rays end over a cell before the cube's and {past} past it");
        Assert.True(early <= 1_000, $"{early} rays end before the cube");
        Assert.True(past <= 300, $"{past} rays end past the cube");
    }

    // Walls that touch along their rims alone, slabs or sheets tiled edge to edge or a sheet that
    // stands on the rim of another, their rims some part of a cell into their cells.
    private static VoxelScene Touching(string walls, float at)
    {
        var (scene, half) = (new VoxelScene(), new Vector3(0.5f, 0.5f, 0.125f));
        for (int i = -2; i < 2; i++)
            for (int j = -2; j < 2; j++)
            {
                var low = new Vector3(i + at, j + at, at);
                var (x, y) = (Vector3.UnitX, Vector3.UnitY);
                if (walls == "slabs")
                    scene.Add(VoxelScene.Box(low + half, half, Quaternion.Identity));
                if (walls == "sheets")
                    scene.Add(VoxelScene.Quad(low, low + x, low + x + y, low + y), both: true);
                // The upper half stands along z, on the rim the lower half ends at.
                if (walls == "a corner")
                    scene.Add(j < 0 ? VoxelScene.Quad(low, low + x, low + x + y, low + y)
                        : VoxelScene.Quad(new(low.X, at, low.Y), new(low.X + 1, at, low.Y), new(low.X + 1, at, low.Y + 1), new(low.X, at, low.Y + 1)), both: true);
            }
        return scene;
    }

    [CpuKernelTheory]
    [InlineData("slabs", 0f)]
    [InlineData("slabs", 0.01f)]
    [InlineData("slabs", 0.25f)]
    [InlineData("slabs", 0.5f)]
    [InlineData("sheets", 0f)]
    [InlineData("sheets", 0.01f)]
    [InlineData("sheets", 0.25f)]
    [InlineData("sheets", 0.5f)]
    [InlineData("a corner", 0f)]
    [InlineData("a corner", 0.01f)]
    [InlineData("a corner", 0.25f)]
    [InlineData("a corner", 0.5f)]
    public void Walls_That_Only_Touch_Let_No_Ray_Through_Their_Seams(string walls, float part)
    {
        const float cell = 1f / 16f;
        var scene = Touching(walls, part * cell);
        var (store, levels) = (new VoxelStoreOnCpu(Shape()), Levels(cell));
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, levels[0], 0);
        Whole(batch, scene, levels[1], store.Shape.LevelRegions);
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
        var random = new Random(5);
        float Within(float a, float b) => a + (b - a) * random.NextSingle();
        var rays = new List<Ray>();
        while (rays.Count < 100_000)
        {
            // Through a place on the walls beside one of their seams, from one side to the other,
            // and at a corner a hundredth of a cell past its rim, so that the ray meets a wall.
            float at = part * cell, along = Within(-1.9f, 1.9f), near = random.Next(-1, 2) + at + Within(-0.1f, 0.1f);
            var (through, from) = (new Vector3(along, near, at), new Vector3(Within(-1.5f, 1.5f), Within(-1.5f, 1.5f), Within(-3, -1)));
            if (walls == "a corner")
                (through, from) = (new(along, at - 0.01f * cell, at - 0.01f * cell), new(Within(-1.5f, 1.5f), Within(-1.5f, -0.2f), Within(0.2f, 1.5f)));
            else if ((rays.Count & 1) != 0)
                through = new(near, along, at);
            rays.Add(new(from, Vector3.Normalize(through - from), 1000));
        }
        int past = store.Walk(levels, rays).Count(m => m.Kind == 0);
        output.WriteLine($"SEAM {walls}, their rims {part} into their cells, {past} of 100,000 rays pass");
        Assert.Equal(0, past);
    }

    // The two faces of a sheet of no thickness lie on one another and look opposite ways, as the
    // sides of two slabs do that touch, but rays come to them where they stand before a wall.
    [CpuKernelTheory]
    [InlineData(0.25f)]
    [InlineData(0.5f)]
    [InlineData(0.75f)]
    public void A_Sheet_Of_Two_Faces_Before_A_Wall_Stops_The_Rays_Along_It(float part)
    {
        const float cell = 1f / 16f;
        float at = part * cell, stands = 0.5f + 0.4f * cell;
        var scene = Touching("slabs", at);
        Vector3 a = new(stands, -1.9f, -1), b = new(stands, 1.9f, -1), c = new(stands, 1.9f, at), d = new(stands, -1.9f, at);
        scene.Add(VoxelScene.Quad(a, b, c, d));
        scene.Add(VoxelScene.Quad(d, c, b, a));
        var (store, levels) = (new VoxelStoreOnCpu(Shape()), Levels(cell));
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, levels[0], 0);
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
        var random = new Random(5);
        var rays = new List<Ray>();
        for (int i = 0; i < 100_000; i++)
        {
            int side = i % 2 * 2 - 1;
            var from = new Vector3(stands + 0.2f * side, 3 * random.NextSingle() - 1.5f, at * (0.1f + 0.7f * random.NextSingle()));
            rays.Add(new(from, new(-side, 0, 0), 0.4f));
        }
        int past = store.Walk(levels, rays).Count(m => m.Kind == 0);
        output.WriteLine($"SEAM a sheet before slabs, their front {part} into its cells, {past} of 100,000 rays pass");
        Assert.Equal(0, past);
    }

    // The first uint of each of a cell's two records, by the cell's place in its level.
    private static (uint First, uint Second) Kept(VoxelStoreOnCpu store, int x, int y, int z)
    {
        int regions = store.Shape.Side / 64, spread = 0;
        uint block = store.Tops[x / 64 + regions * (y / 64 + regions * (z / 64))] & 0x7FFFFFFF;
        uint slot = store.Blocks[VoxelStoreShape.BlockUints * block + 16 + (x >> 3 & 7) + 8 * (y >> 3 & 7) + 64 * (z >> 3 & 7)];
        for (int i = 0; i < 3; i++)
            spread |= (x >> i & 1) << 3 * i | (y >> i & 1) << 3 * i + 1 | (z >> i & 1) << 3 * i + 2;
        var brick = store.Bricks.AsSpan((int)(VoxelStoreShape.BrickUints * (slot & 0x7FFFFFFF)), VoxelStoreShape.BrickUints);
        int before = 0;
        for (int i = 0; i < spread; i++)
            before += (int)(brick[i >> 5] >> (i & 31) & 1) + (int)(brick[16 + (i >> 5)] >> (i & 31) & 1);
        Assert.Equal(1u, brick[spread >> 5] >> (spread & 31) & 1);
        Assert.Equal(1u, brick[16 + (spread >> 5)] >> (spread & 31) & 1);
        long at = VoxelStoreShape.RecordUints * (brick[36] + before);
        return (store.Records[at], store.Records[at + VoxelStoreShape.RecordUints]);
    }

    [CpuKernelTheory]
    [InlineData("a seam", 0.5f, true)]
    [InlineData("a seam", 0.25f, true)]
    [InlineData("a corner that points in", 0.5f, false)]
    [InlineData("a corner that points in", 0.25f, false)]
    [InlineData("a corner that points out", 0.5f, false)]
    [InlineData("a corner that points out", 0.33333333f, false)]
    [InlineData("a post", 0.3f, false)]
    [InlineData("a post", 0.05f, false)]
    [InlineData("a thin wall", 0.3f, false)]
    [InlineData("a thin wall", 0.1f, false)]
    public void A_Full_Cell_Is_Written_As_A_Front_Only_Where_One_Whole_Front_Is_Left(string held, float part, bool front)
    {
        const float cell = 1f / 16f;
        var (scene, s, t, far) = (new VoxelScene(), part * cell, (1 - part) * cell, 1f);
        void Box(Vector3 least, Vector3 most) => scene.Add(VoxelScene.Box((least + most) / 2, (most - least) / 2, Quaternion.Identity));
        // Each has its middle in the cell from 0 to 1 along each axis, and the seams of its boxes
        // run through that cell, so three ways or more meet there.
        if (held is "a seam" or "a corner that points in" or "a thin wall")
        {
            Box(new(-far, -far, s), new(cell / 2, far, held == "a thin wall" ? t : far));
            Box(new(cell / 2, -far, s), new(far, far, held == "a thin wall" ? t : far));
        }
        if (held == "a corner that points in")
            Box(new(cell / 2, -far, -far), new(far, far, s));
        if (held == "a corner that points out")
        {
            Box(new(s, -far, s), new(far, cell / 2, far));
            Box(new(s, cell / 2, s), new(far, far, far));
        }
        if (held == "a post")
            Box(new(s, s, -far), new(t, t, far));
        var store = new VoxelStoreOnCpu(Shape());
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, Levels(cell)[0], 0);
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
        var (first, second) = Kept(store, 128, 128, 128);
        output.WriteLine($"KEPT {held}, {part} of a cell in, {first:x8} and {second:x8}, {store.Counted[20]} full cells");
        Assert.Equal(!front, (first >> 24 & 1) != 0);
        if (!front)
            return;
        // A plane whose whole part stands, and the same in the cell's other place.
        Assert.Equal(63u, first >> 26);
        Assert.Equal(first, second);
        var ray = new Ray(new(0.3f * cell, 0.3f * cell, -0.5f), Vector3.UnitZ, 1);
        Assert.Equal(s, store.Walk(Levels(cell), [ray])[0].Place.Z, 0.01f * cell);
    }

    [CpuKernelFact]
    public void A_Closed_Room_Across_The_Border_Of_Two_Levels_Lets_None_Of_Its_Rays_Out()
    {
        const float cell = 1f / 16f;
        var (middle, half, wall) = (new Vector3(8.1f, 0.3f, -0.2f), new Vector3(4, 2.6f, 5), 0.25f);
        var scene = new VoxelScene().Add(VoxelScene.Room(middle, half, wall, Turned));
        var (store, levels) = (new VoxelStoreOnCpu(Shape(3)), Levels(cell, 3));
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, levels[0], 0);
        // The finer box lies from the 8th brick to the 24th of the wider level, whose 4 along each
        // side are one of the finer regions.
        Whole(batch, scene, levels[1], store.Shape.LevelRegions, (12, 12, 12), (20, 20, 20));
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
        var rays = Inside(middle, half, Turned, 2 * cell, 100_000, 1000);
        var met = store.Walk(levels, rays);
        int left = Left(met, middle, half, Turned, wall, 2 * cell), across = 0, odd = 0;
        for (int i = 0; i < met.Length; i++)
        {
            float edge = MathF.Max(MathF.Abs(met[i].Place.X), MathF.Max(MathF.Abs(met[i].Place.Y), MathF.Abs(met[i].Place.Z)));
            across += rays[i].Origin.X < 8 != met[i].Place.X < 8 ? 1 : 0;
            // A ray that comes to the finer box may end in the wider level's next cell or two,
            // which are filled for it.
            odd += edge < 8 - 4 * cell && met[i].Level != 0 || edge > 8 + 2 * cell && met[i].Level == 0 ? 1 : 0;
        }
        output.WriteLine($"{left} of 100,000 rays left the room, {across} ended in the other level, {odd} in a level whose box is not the finest there");
        Assert.True(across > 20_000, $"{across} rays crossed the border");
        Assert.Equal(0, odd);
        Assert.True(left <= 10, $"{left} of 100,000 rays left the room, and 10 may");
    }

    // A floor and two walls about it, a ledge on one, and small boxes in three rows, some turned.
    private static VoxelScene Yard()
    {
        var scene = new VoxelScene();
        scene.Add(VoxelScene.Box(new(0, -3.03f, 0), new(7, 0.25f, 7), Quaternion.Identity));
        scene.Add(VoxelScene.Box(new(-6.9f, 0, 0), new(0.22f, 3, 7), Quaternion.Identity));
        scene.Add(VoxelScene.Box(new(0, 0, -6.9f), new(7, 3, 0.22f), Quaternion.CreateFromYawPitchRoll(0.04f, 0, 0)));
        scene.Add(VoxelScene.Box(new(-6, 0.4f, 0), new(0.9f, 0.09f, 6), Quaternion.Identity));
        for (int row = 0; row < 3; row++)
            for (int i = 0; i < 8; i++)
                scene.Add(VoxelScene.Box(new(1.4f * i - 4.6f, -2.3f + 0.3f * row, 2.3f * row - 2.1f), new(0.35f, 0.25f + 0.1f * row, 0.3f),
                    row == 1 ? Quaternion.Identity : Quaternion.CreateFromYawPitchRoll(0.7f * i, 0.2f * row, 0)));
        return scene;
    }

    // Ways strewn over the sphere, along each axis both ways, and within the plane of each two.
    private static Vector3 WayOf(string ways, Random random)
    {
        if (ways == "strewn")
            return WayOf(random);
        var way = Vector3.Zero;
        int axis = random.Next(3);
        float a = MathF.Tau * random.NextSingle();
        way[axis] = ways == "axes" ? random.Next(2) * 2 - 1 : MathF.Cos(a);
        if (ways == "planes")
            way[(axis + 1) % 3] = MathF.Sin(a);
        return way;
    }

    [CpuKernelTheory]
    [InlineData("strewn")]
    [InlineData("axes")]
    [InlineData("planes")]
    public void A_Ray_Ends_Where_The_Triangles_End_It(string ways)
    {
        const float cell = 1f / 16f;
        var (scene, store, levels) = (Yard(), new VoxelStoreOnCpu(Shape()), Levels(cell));
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, levels[0], 0);
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
        var random = new Random(3);
        var (rays, truth) = (new List<Ray>(), new List<float>());
        while (rays.Count < 50_000)
        {
            var origin = new Vector3(12 * random.NextSingle() - 6, 5.4f * random.NextSingle() - 2.6f, 12 * random.NextSingle() - 6);
            var way = WayOf(ways, random);
            rays.Add(new(origin, way, 40));
            truth.Add(scene.Traced(origin, way).T);
        }
        var met = store.Walk(levels, rays);
        int off = 0, missed = 0, early = 0;
        for (int i = 0; i < rays.Count; i++)
        {
            float t = met[i].Kind == 0 ? float.PositiveInfinity : Vector3.Distance(met[i].Place, rays[i].Origin);
            if (t == truth[i] || MathF.Abs(t - truth[i]) <= cell)
                continue;
            off++;
            missed += t > truth[i] ? 1 : 0;
            early += t < truth[i] ? 1 : 0;
        }
        output.WriteLine($"{ways}, {100f * off / rays.Count:0.000}% end over a cell off, {early} before the triangle and {missed} past it");
        Assert.True(off <= rays.Count / 100, $"{off} of {rays.Count} rays end more than a cell from their triangle");
    }

    [CpuKernelFact]
    public void A_Card_Cut_By_Half_Lets_Half_Of_The_Rays_By_And_A_Solid_One_None()
    {
        var card = VoxelScene.Quad(new(-3, -3, 0), new(3, -3, 0), new(3, 3, 0), new(-3, 3, 0))
            .Select(t => t with { A = Vector3.Transform(t.A, Turned), B = Vector3.Transform(t.B, Turned), C = Vector3.Transform(t.C, Turned) }).ToList();
        float Passed(float stands)
        {
            var scene = new VoxelScene().Add(card, both: true, stands: stands);
            var (store, levels) = (new VoxelStoreOnCpu(Shape()), Levels(1f / 16f));
            var batch = new VoxelBatch(store.Shape);
            Whole(batch, scene, levels[0], 0);
            Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
            var random = new Random(5);
            var rays = new List<Ray>();
            for (int i = 0; i < 100_000; i++)
            {
                var way = WayOf(random);
                way.Z = (i % 2 * 2 - 1) * (1 + MathF.Abs(way.Z));
                way = Vector3.Normalize(way);
                var at = new Vector3(4 * random.NextSingle() - 2, 4 * random.NextSingle() - 2, 0);
                rays.Add(new(Vector3.Transform(at - way, Turned), Vector3.Transform(way, Turned), 2));
            }
            return store.Walk(levels, rays).Count(m => m.Kind == 0) / 100_000f;
        }
        var (half, solid) = (Passed(0.5f), Passed(1));
        output.WriteLine($"{half:0.0000} pass the card cut by half and {solid:0.00000} the solid one");
        Assert.InRange(half, 0.48f, 0.52f);
        Assert.Equal(0, solid);
    }

    [CpuKernelFact]
    public void A_Faces_Color_Is_The_Mean_Of_Its_Corners_Light_And_Its_Own_Light_Comes_Back()
    {
        var scene = new VoxelScene()
            .Add([new(new(-4, 0, -4), new(-4, 0, 4), new(4, 0, 4), 0, 0, 0xFFFFFF)])
            .Add(VoxelScene.Quad(new(-4, 2, -4), new(4, 2, -4), new(4, 2, 4), new(-4, 2, 4), 0x4080C0), glow: 37)
            .Add(VoxelScene.Quad(new(-4, 4, -4), new(4, 4, -4), new(4, 4, 4), new(-4, 4, 4)), glow: 3000, tint: 0x0000FF);
        var (store, levels) = (new VoxelStoreOnCpu(Shape()), Levels(1f / 16f));
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, levels[0], 0);
        store.Fill(batch, scene);
        var met = store.Walk(levels, [.. new[] { 1f, 1, 3 }.Select((y, i) => new Ray(new(-1.03f, y, 0.52f), i == 1 ? Vector3.UnitY : -Vector3.UnitY * (i == 0 ? 1 : -1), 9))]);
        static float Code(float light) => 255 * (light <= 0.0031308f ? 12.92f * light : 1.055f * MathF.Pow(light, 1 / 2.4f) - 0.055f);
        static float Light(float code) => code / 255 <= 0.04045f ? code / 255 / 12.92f : MathF.Pow((code / 255 + 0.055f) / 1.055f, 2.4f);
        foreach (float part in new[] { met[0].Color.X, met[0].Color.Y, met[0].Color.Z })
            Assert.Equal(Code(1f / 3f), Code(part), 1f);
        Assert.Equal(0, met[0].Glow);
        foreach (var (part, code) in new[] { (met[1].Color.X, 0xC0), (met[1].Color.Y, 0x80), (met[1].Color.Z, 0x40) })
            Assert.Equal(code, Code(part), 1f);
        Assert.InRange(met[1].Glow / 37, 1 / 1.022f, 1.022f);
        Assert.Equal(0x80, Code(met[2].Color.X), 1f);
        Assert.Equal(0, met[2].Color.Y);
        Assert.InRange(met[2].Glow / 3000, 1 / 1.022f, 1.022f);
        Assert.Equal(Light(0x80), met[2].Color.X, 0.01f);
    }

    [CpuKernelFact]
    public void A_Start_Stuck_In_Full_Cells_Takes_Their_Color()
    {
        // A block of boxes smaller than a cell, so every cell in it is full, beside a wall of
        // another color whose records come first.
        const float cell = 1f / 16f;
        var scene = new VoxelScene().Add(VoxelScene.Quad(new(-7.9f, -7, -7), new(-7.9f, 7, -7), new(-7.9f, 7, 7), new(-7.9f, -7, 7), 0x20FF20));
        scene.Add(Enumerable.Range(0, 1000).SelectMany(i =>
            VoxelScene.Box((new Vector3(i % 10, i / 10 % 10, i / 100) + new Vector3(0.5f)) * cell, new(0.3f * cell), Turned, color: 0x2020FF)));
        var (store, levels) = (new VoxelStoreOnCpu(Shape()), Levels(cell));
        var batch = new VoxelBatch(store.Shape);
        Whole(batch, scene, levels[0], 0);
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene)));
        var met = store.Walk(levels, [new(new(4.5f * cell), Vector3.UnitY, 100, Vector3.UnitY)])[0];
        Assert.Equal(3, met.Kind);
        Assert.Equal(1, met.Color.X, 0.01f);
        Assert.Equal(met.Color.Y, met.Color.Z);
    }

    // The yard with leaves cut out of cards and things too small for their cells, so cells of every
    // kind are filled.
    private static VoxelScene Garden(int seed = 11)
    {
        var (scene, random) = (Yard(), new Random(seed));
        Vector3 Place() => new(9 * random.NextSingle() - 4.5f, 4 * random.NextSingle() - 2.4f, 9 * random.NextSingle() - 4.5f);
        var leaves = new List<VoxelScene.Triangle>();
        var stones = new List<VoxelScene.Triangle>();
        for (int i = 0; i < 300; i++)
        {
            var (at, u) = (Place(), 0.2f * WayOf(random));
            var v = 0.2f * Vector3.Normalize(Vector3.Cross(u, WayOf(random)));
            leaves.AddRange(VoxelScene.Quad(at - u - v, at + u - v, at + u + v, at - u + v, (uint)random.Next(1 << 24)));
            stones.AddRange(VoxelScene.Box(Place(), new(0.03f + 0.1f * random.NextSingle()), Quaternion.CreateFromAxisAngle(WayOf(random), 1), color: (uint)random.Next(1 << 24)));
        }
        return scene.Add(leaves, both: true, stands: 0.6f).Add(stones);
    }

    private static uint[][] Regions(VoxelStoreOnCpu store, int first, int count) => [.. Enumerable.Range(first, count).Select(store.Region)];

    private static void Alike(uint[][] expected, uint[][] actual, string what)
    {
        Assert.Contains(expected, region => region.Length > 0);
        for (int r = 0; r < expected.Length; r++)
            Assert.True(expected[r].AsSpan().SequenceEqual(actual[r]), $"{what}, region {r} differs");
    }

    [CpuKernelFact]
    public void The_Order_Of_The_Threads_Changes_No_Cell()
    {
        var scene = Garden();
        uint[][] Filled(Order order)
        {
            var store = new VoxelStoreOnCpu(Shape());
            var batch = new VoxelBatch(store.Shape);
            Whole(batch, scene, Levels(1f / 16f)[0], 0);
            Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene, order)));
            return Regions(store, 0, store.Shape.LevelRegions);
        }
        var rising = Filled(Order.Rising);
        Alike(rising, Filled(Order.Falling), "falling");
        Alike(rising, Filled(Order.Strewn), "strewn");
    }

    [CpuKernelFact]
    public void One_Batch_Over_Three_Levels_Fills_What_A_Batch_A_Level_Does()
    {
        var (scene, levels) = (Garden(), Levels(1f / 8f, 3));
        var shape = Shape(3) with { Regions = 192, Blocks = 192 };
        var (one, three) = (new VoxelStoreOnCpu(shape), new VoxelStoreOnCpu(shape));
        var batch = new VoxelBatch(shape);
        for (int l = 0; l < 3; l++)
        {
            Whole(batch, scene, levels[l], l * shape.LevelRegions);
            var own = new VoxelBatch(shape);
            Whole(own, scene, levels[l], l * shape.LevelRegions);
            Assert.Empty(VoxelBatch.Refused(three.Fill(own, scene)));
        }
        Assert.Empty(VoxelBatch.Refused(one.Fill(batch, scene)));
        Alike(Regions(three, 0, shape.Entries), Regions(one, 0, shape.Entries), "one batch");
        Assert.Equal(three.Tops.Select(top => top >> 31 != 0 ? 1u << 31 : top), one.Tops.Select(top => top >> 31 != 0 ? 1u << 31 : top));
        Assert.Equal(three.PagesTaken, one.PagesTaken);
    }

    [CpuKernelFact]
    public void A_Region_Filled_By_Eighths_Holds_What_One_Filled_Whole_Does_And_Is_Found_Once_All_Are_In()
    {
        var (scene, level) = (Garden(), Levels(1f / 16f)[0]);
        const int place = 1 + 4 * (1 + 4 * 1);
        var (whole, parts) = (new VoxelStoreOnCpu(Shape()), new VoxelStoreOnCpu(Shape()));
        void Fill(VoxelStoreOnCpu store, VoxelScene of, int eighths, bool anew)
        {
            var batch = new VoxelBatch(store.Shape);
            int row = batch.AddLevel(level.Cell, level.Corner, 0);
            batch.AddRegion(row, place, eighths, anew);
            of.AddTo(batch, row);
            Assert.Empty(VoxelBatch.Refused(store.Fill(batch, of)));
        }
        Fill(whole, scene, 255, true);
        foreach (int e in new[] { 3, 0, 6, 1, 7, 2, 5, 4 })
        {
            Assert.Empty(parts.Region(place));
            Fill(parts, scene, 1 << e, e == 3);
        }
        Alike([whole.Region(place)], [parts.Region(place)], "by eighths");
        Assert.Equal(parts.PagesHeld(), parts.PagesTaken);

        // An eighth filled anew as the scene changes in it leaves the other seven as they stand.
        var changed = Garden(12);
        Fill(whole, changed, 255, true);
        for (int e = 0; e < 8; e++)
        {
            Fill(parts, changed, 1 << e, false);
            Assert.NotEmpty(parts.Region(place));
        }
        Alike([whole.Region(place)], [parts.Region(place)], "anew by eighths");
        Fill(parts, new VoxelScene(), 255, false);
        Assert.Empty(parts.Region(place));
        Assert.Equal(0, parts.PagesTaken);
    }

    [CpuKernelFact]
    public void A_Store_Emptied_Gives_Every_Page_Back_And_Fills_As_It_Did()
    {
        var (scene, level, store) = (Garden(), Levels(1f / 16f)[0], new VoxelStoreOnCpu(Shape()));
        void Fill(VoxelScene of)
        {
            var batch = new VoxelBatch(store.Shape);
            Whole(batch, of, level, 0);
            Assert.Empty(VoxelBatch.Refused(store.Fill(batch, of)));
        }
        Fill(scene);
        var (first, pages) = (Regions(store, 0, store.Shape.LevelRegions), store.PagesTaken);
        Assert.Equal(store.PagesHeld(), pages);
        Fill(new VoxelScene());
        Assert.Equal(0, store.PagesTaken);
        Assert.All(store.Tops, top => Assert.Equal(0u, top >> 31));
        Fill(scene);
        Assert.Equal(pages, store.PagesTaken);
        Alike(first, Regions(store, 0, store.Shape.LevelRegions), "filled again");
        Fill(scene);
        Assert.Equal(pages, store.PagesTaken);
    }

    [CpuKernelFact]
    public void A_Region_Kept_Outside_Its_Levels_Entries_Is_Filled_At_Its_Place()
    {
        var (scene, level) = (Garden(), Levels(1f / 16f)[0]);
        var store = new VoxelStoreOnCpu(Shape() with { SpareEntries = 4 });
        int[] places = [21, 22, 25, 37];
        var batch = new VoxelBatch(store.Shape);
        int row = batch.AddLevel(level.Cell, level.Corner, 0);
        foreach (int place in places)
            batch.AddRegion(row, place);
        scene.AddTo(batch, row);
        store.Fill(batch, scene);
        batch = new(store.Shape);
        row = batch.AddLevel(level.Cell, level.Corner, 0);
        int spare = store.Shape.Entries - 4;
        for (int i = 0; i < 4; i++)
            batch.AddRegion(row, places[i], entry: spare + i);
        scene.AddTo(batch, row);
        store.Fill(batch, scene);
        Alike([.. places.Select(store.Region)], Regions(store, spare, 4), "kept apart");
    }

    [CpuKernelTheory]
    [InlineData(VoxelRefusal.Cuts)]
    [InlineData(VoxelRefusal.Pairs)]
    [InlineData(VoxelRefusal.Cells)]
    [InlineData(VoxelRefusal.Pieces)]
    [InlineData(VoxelRefusal.Fulls)]
    [InlineData(VoxelRefusal.Blocks)]
    [InlineData(VoxelRefusal.Bricks)]
    [InlineData(VoxelRefusal.Records)]
    public void A_Pool_Too_Small_Refuses_The_Regions_It_Has_No_Room_For_And_They_Fill_Once_It_Has(VoxelRefusal pool)
    {
        // The eight regions about the middle, or for the blocks, of which a store has 32 at least,
        // all 64 of a box of finer cells.
        bool all = pool == VoxelRefusal.Blocks;
        var (scene, level) = (Garden(), Levels(all ? 1f / 32f : 1f / 16f)[0]);
        int[] places = all ? [.. Enumerable.Range(0, 64)] : [21, 22, 25, 26, 37, 38, 41, 42];
        uint[] Fill(VoxelStoreOnCpu store, IEnumerable<int> of, VoxelScene with)
        {
            var batch = new VoxelBatch(store.Shape);
            int row = batch.AddLevel(level.Cell, level.Corner, 0);
            foreach (int place in of)
                batch.AddRegion(row, place);
            with.AddTo(batch, row);
            return store.Fill(batch, with);
        }
        var roomy = new VoxelStoreOnCpu(all ? Shape() with { Pieces = 3_000_000, Cells = 1_500_000, RecordPages = 8192, BrickPages = 4096, Fulls = 65_536 } : Shape());
        var rows = Fill(roomy, places, scene);
        Assert.Empty(VoxelBatch.Refused(rows));
        var whole = places.Select(roomy.Region).ToArray();

        // The pool holds less than the regions take together.
        var small = Lessened(pool, roomy);
        var refused = VoxelBatch.Refused(Fill(small, places, scene));
        output.WriteLine($"{pool}, {refused.Count} of {places.Length} refused by {string.Join(", ", refused.Select(r => r.By).Distinct())}");
        Assert.InRange(refused.Count, 1, whole.Count(region => region.Length > 0) - 1);
        Assert.All(refused, r => Assert.Equal(pool, r.By));
        var without = refused.Select(r => r.Region).ToHashSet();
        for (int i = 0; i < places.Length; i++)
        {
            if (without.Contains(i))
            {
                Assert.Empty(small.Region(places[i]));
                Assert.Equal(0u, small.Held[VoxelStoreShape.HeldUints * places[i]]);
            }
            else
                Assert.True(whole[i].AsSpan().SequenceEqual(small.Region(places[i])), $"region {i} differs beside one refused by {pool}");
        }
        Assert.Equal(small.PagesHeld(), small.PagesTaken);

        // With the others let go, those refused fill as with room, asked for again.
        Fill(small, places.Where((_, i) => !without.Contains(i)), new VoxelScene());
        Assert.Equal(0, small.PagesTaken);
        Assert.Empty(VoxelBatch.Refused(Fill(small, without.Select(i => places[i]), scene)));
        foreach (int i in without)
            Alike([whole[i]], [small.Region(places[i])], $"once refused by {pool}");
    }

    // A store whose one pool holds less than the filled one took of it. The cuts, pairs and pieces
    // stand in the scene's order, so of those the last few find no room, which one stone holds.
    private static VoxelStoreOnCpu Lessened(VoxelRefusal pool, VoxelStoreOnCpu roomy)
    {
        var (shape, used) = (roomy.Shape, roomy.Counted.Select(count => (int)count).ToArray());
        int Pages(int at) => 32 * (int)(Enumerable.Range(0, 8 * shape.Entries).Sum(e => roomy.Held[VoxelStoreShape.HeldUints * (e / 8) + at + 4 * (e % 8)]) * 0.6f / 32 + 1);
        return new(pool switch
        {
            VoxelRefusal.Cuts => shape with { Cuts = used[0] - 3 },
            VoxelRefusal.Pairs => shape with { Pairs = used[4] - 3 },
            VoxelRefusal.Cells => shape with { Cells = used[16] * 3 / 5 },
            VoxelRefusal.Pieces => shape with { Pieces = used[12] - 9 },
            VoxelRefusal.Fulls => shape with { Fulls = used[20] * 3 / 5 },
            VoxelRefusal.Blocks => shape with { Blocks = 32 },
            VoxelRefusal.Bricks => shape with { BrickPages = Pages(2) },
            _ => shape with { RecordPages = Pages(4) },
        });
    }

    [Fact]
    public void A_Level_With_Nothing_To_Fill_Asks_For_No_Dispatch()
    {
        var batch = new VoxelBatch(Shape());
        Assert.Empty(batch.Steps());
        int row = batch.AddLevel(1f / 16f, default, 0);
        Assert.Equal([new VoxelStep(VoxelPass.Leap, 1, -1)], batch.Steps());
        batch.AddRegion(row, 5);
        Assert.Equal([VoxelPass.Open, VoxelPass.Lay, VoxelPass.Seat, VoxelPass.Leap], batch.Steps().Select(step => step.Pass));
        batch.AddTriangles(row, 0, 0, 130);
        Assert.Equal(Enum.GetValues<VoxelPass>(), batch.Steps().Select(step => step.Pass));
        Assert.Equal(3, batch.Steps()[0].Groups);
        Assert.Equal([64u, 64, 2], batch.Chunks().Chunk(6).Select(chunk => chunk[4]));
    }

    [Fact]
    public void Each_Buffer_Of_The_Default_Shape_Is_One_The_Least_Device_Binds()
    {
        var shape = new VoxelStoreShape();
        Assert.Null(shape.Fault);
        Assert.All(shape.Bytes, buffer => Assert.True(buffer.Value <= SplitStoreShape.BindingBytes, $"{buffer.Key} takes {buffer.Value}"));
        Assert.NotNull((shape with { Side = 500 }).Fault);
        Assert.NotNull((shape with { Pieces = 5_000_000 }).Fault);
        Assert.NotNull((shape with { BrickPages = 1 << 20 }).Fault);
        Assert.NotNull((shape with { Blocks = 40 }).Fault);
        Assert.Throws<ArgumentException>(() => new VoxelBatch(shape with { Levels = 0 }));
        var batch = new VoxelBatch(shape);
        Assert.Throws<ArgumentOutOfRangeException>(() => batch.AddRegion(batch.AddLevel(1, default, 0), 512));
    }
}
