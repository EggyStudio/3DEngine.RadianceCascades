using System.Numerics;
using System.Reflection;
using System.Text.RegularExpressions;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// The light kept in the voxel store's cells, on the CPU, against paths traced over the triangles
/// the store was filled from.
/// </summary>
public sealed class VoxelLightTests(ITestOutputHelper output)
{
    internal const int Width = 160, Height = 90;

    // Off the store's cells, so no wall lies on a face between two of them.
    internal static readonly Vector3 Off = new(0.6f, 0.4f, 0.9f);

    // Grays that give back a half and four fifths of the light.
    internal const uint Half = 0xBCBCBC, Bright = 0xE7E7E7;

    internal static readonly VoxelLightShape Small = new() { ViewCells = 16_384, EndCells = 16_384, Rays = 16_384, Asks = 16_384 };

    internal sealed record Scene(VoxelScene Triangles, Vector3 Eye, Vector3 Way)
    {
        internal VoxelLightOnCpu.Lamp? Lamp { get; init; }

        // The lamps of a scene that has more than one.
        internal IReadOnlyList<VoxelLightOnCpu.Lamp> Lamps { get; init; } = [];

        internal (Vector3 Way, Vector3 Light)? Sun { get; init; }

        internal Vector3 Sky { get; init; }

        internal bool Bent { get; init; }

        // The part of the picture the light is read in, by the place a pixel sees.
        internal Func<Vector3, bool> Reads { get; init; } = _ => true;
    }

    internal static Scene Closed(uint color, bool bent = false) =>
        new(new VoxelScene().Add(VoxelScene.Room(Off + new Vector3(0, 2.5f, 0), new(4, 2.5f, 4), 0.2f, Quaternion.Identity, color)), Off + new Vector3(-3, 1.7f, -3), new(0.7f, 0, 0.7f))
        {
            Lamp = new(Off + new Vector3(1.5f, 3.5f, -1), new(20)), Bent = bent,
        };

    // Two rooms with a wall between them, which a doorway of 1 by 2.2 opens or nothing does, or one
    // that a leaf shuts. The lamp stands in one and the eye in the other.
    internal static Scene Rooms(bool door, bool leaf = false)
    {
        var scene = new VoxelScene().Add(VoxelScene.Room(Off + new Vector3(0, 2, 0), new(6, 2, 3), 0.2f, Quaternion.Identity, Half));
        IEnumerable<VoxelScene.Triangle> Wall(Vector3 from, Vector3 to) => VoxelScene.Box(Off + (from + to) / 2, (to - from) / 2, Quaternion.Identity, color: Half);
        if (door)
            scene.Add(Wall(new(-0.1f, 0, -3), new(0.1f, 4, -0.5f))).Add(Wall(new(-0.1f, 0, 0.5f), new(0.1f, 4, 3))).Add(Wall(new(-0.1f, 2.2f, -0.5f), new(0.1f, 4, 0.5f)));
        else
            scene.Add(Wall(new(-0.1f, 0, -3), new(0.1f, 4, 3)));
        if (leaf)
            scene.Add(Wall(Leaf.Low - Off, Leaf.High - Off));
        return new(scene, Off + new Vector3(5, 1.7f, -2), new(-0.9f, 0, 0.35f))
        {
            Lamp = new(Off + new Vector3(-3, 3, 1), new(20)), Reads = p => p.X > Off.X + 0.2f,
        };
    }

    // The leaf, which reaches into the wall and the floor about the doorway.
    internal static (Vector3 Low, Vector3 High) Leaf => (Off + new Vector3(-0.05f, -0.05f, -0.55f), Off + new Vector3(0.05f, 2.25f, 0.55f));

    // A floor and a block on it under a sky of one light.
    internal static Scene Yard() =>
        new(new VoxelScene().Add(VoxelScene.Box(Off - new Vector3(0, 0.1f, 0), new(9, 0.1f, 9), Quaternion.Identity, color: Half))
            .Add(VoxelScene.Box(Off + new Vector3(1, 1, 1), new(0.8f, 1, 0.8f), Quaternion.CreateFromAxisAngle(Vector3.UnitY, 0.4f), color: Half)),
            Off + new Vector3(-3, 2, -3), new(0.7f, -0.35f, 0.7f)) { Sky = Vector3.One };

    // A road between two rows of hollow houses with walls 0.05 thick. Three lamps hang on each
    // front and one over the road between two houses, and the hidden ones, as many, stand within
    // the houses and under the road.
    internal static Scene Street(bool hidden, bool seen = true, int houses = 7)
    {
        var random = new Random(5);
        float first = 1 - 3 * houses;
        float Next(float a, float b) => a + (b - a) * random.NextSingle();
        VoxelLightOnCpu.Lamp At(float x, float y, float z) => new(Off + new Vector3(x, y, z), new(MathF.Exp(Next(MathF.Log(14), MathF.Log(454))) * 0.05f));
        var (scene, open, unseen) = (new VoxelScene(), new List<VoxelLightOnCpu.Lamp>(), new List<VoxelLightOnCpu.Lamp>());
        void Box(float x0, float y0, float z0, float x1, float y1, float z1) =>
            scene.Add(VoxelScene.Box(Off + new Vector3(x0 + x1, y0 + y1, z0 + z1) / 2, new Vector3(x1 - x0, y1 - y0, z1 - z0) / 2, Quaternion.Identity, color: Half));
        for (int side = -1; side <= 1; side += 2)
            for (int house = 0; house < houses; house++)
            {
                float x = first + 6 * house, z = side > 0 ? 4 : -9;
                Box(x, 0, z, x + 5, 4, z + 0.05f);
                Box(x, 0, z + 4.95f, x + 5, 4, z + 5);
                Box(x, 0, z + 0.05f, x + 0.05f, 4, z + 4.95f);
                Box(x + 4.95f, 0, z + 0.05f, x + 5, 4, z + 4.95f);
                Box(x, 4, z, x + 5, 4.05f, z + 5);
                for (int l = 0; l < 3; l++)
                {
                    open.Add(At(x + 0.6f + 1.8f * l + Next(-0.3f, 0.3f), Next(2, 3.2f), side * (4 - Next(0.15f, 0.5f))));
                    unseen.Add(At(x + 0.6f + 1.8f * l + Next(-0.3f, 0.3f), Next(0.6f, 2.6f), side * (4.05f + Next(0.1f, 0.6f))));
                }
            }
        for (int l = 0; l < houses; l++)
        {
            open.Add(At(first + 2 + 6 * l, Next(4, 5), Next(-1, 1)));
            unseen.Add(At(first + 2 + 6 * l, -Next(0.2f, 0.6f), Next(-1, 1)));
        }
        Box(-22, -0.05f, -10, 24, 0, 10);
        return new(scene, Off + new Vector3(-9, 1.7f, -1), new(1, -0.1f, 0.35f)) { Lamps = [.. seen ? open : [], .. hidden ? unseen : []] };
    }

    // The store of a scene, of cells 1/16 wide or twice that and as far as its rays go.
    internal static (VoxelStoreOnCpu Store, IReadOnlyList<(Vector3, float)> Levels) Filled(Scene scene, bool wide = false)
    {
        var (store, placed) = Empty(wide);
        for (int l = 0; l < placed.Count; l++)
            Fill(store, placed, scene, l, 0, store.Shape.LevelRegions);
        return (store, placed);
    }

    // Fills some of a level's regions, from one place on.
    internal static void Fill(VoxelStoreOnCpu store, IReadOnlyList<(Vector3 Corner, float Cell)> levels, Scene scene, int level, int first, int count)
    {
        var batch = new VoxelBatch(store.Shape);
        int row = batch.AddLevel(levels[level].Cell, levels[level].Corner, level * store.Shape.LevelRegions);
        for (int place = first; place < first + count; place++)
            batch.AddRegion(row, place);
        scene.Triangles.AddTo(batch, row);
        Assert.Empty(VoxelBatch.Refused(store.Fill(batch, scene.Triangles)));
    }

    internal static (VoxelStoreOnCpu Store, IReadOnlyList<(Vector3 Corner, float Cell)> Levels) Empty(bool wide = false)
    {
        int levels = wide ? 5 : 6;
        var sizes = new VoxelStoreShape
        {
            Levels = levels, Side = 256, Finest = wide ? 1f / 8f : 1f / 16f, Blocks = 256, BrickPages = 2_048, RecordPages = 4_096, Regions = 64,
            Cuts = 20_000, Pairs = 300_000, Pieces = 1_000_000, Cells = 400_000, Fulls = 32_768, ThingWidths = 5,
        };
        return (new VoxelStoreOnCpu(sizes), [.. Enumerable.Range(0, levels).Select(l => (new Vector3(-sizes.Side / 2 * sizes.CellOf(l)), sizes.CellOf(l)))]);
    }

    internal static VoxelLightOnCpu Lit(Scene scene, (VoxelStoreOnCpu Store, IReadOnlyList<(Vector3, float)> Levels) filled, uint draw = 0, VoxelLightShape? shape = null, bool renews = true, VoxelLightSettings? settings = null, int shrink = 1, bool pixelLamps = false)
    {
        var light = new VoxelLightOnCpu(filled.Store, filled.Levels, shape ?? Small, Width / shrink, Height / shrink)
        {
            Draw = draw, PixelLamps = pixelLamps, Bent = scene.Bent, Sky = scene.Sky, Sun = scene.Sun, Renews = renews, Settings = settings ?? new() { JumpAsks = 512, JumpFrames = 64 },
        };
        if (scene.Lamp is { } lamp)
            light.Lamps.Add(lamp);
        light.Lamps.AddRange(scene.Lamps.Select(l => (VoxelLightOnCpu.Lamp?)l));
        light.Look(scene.Eye, scene.Way);
        return light;
    }

    internal static uint Rays(VoxelLightOnCpu light) => light.Lists[4];

    internal static bool Reads(VoxelLightOnCpu light) => light.Lists[12] != 0;

    // Runs frames until the light rests, no ray sent and no link read, and gives their count.
    internal static int Settle(VoxelLightOnCpu light, VoxelStoreOnCpu.Order order = VoxelStoreOnCpu.Order.Rising)
    {
        int frames = 0;
        do
        {
            light.Frame(order: order);
            Assert.True(++frames < 160, "The light does not come to rest in 160 frames.");
        }
        while (frames < 3 || Reads(light));
        Assert.Equal(0u, Rays(light));
        return frames;
    }

    internal static float Mean(VoxelLightOnCpu light, Scene scene)
    {
        var (sum, count) = (0.0, 0);
        for (int y = 0; y < light.Height; y++)
            for (int x = 0; x < light.Width; x++)
                if (light.Place(x, y) is { } place && scene.Reads(place))
                    (sum, count) = (sum + light.Read(x, y).Y, count + 1);
        return (float)(sum / count);
    }

    // The pixels that see a face and find no light on it.
    private static int Dark(VoxelLightOnCpu light) =>
        Enumerable.Range(0, Width * Height).Count(i => light.Place(i % Width, i / Width) is not null && light.Read(i % Width, i / Width) == Vector3.Zero);

    private static float Linear(uint color)
    {
        float c = (color & 255) / 255f;
        return c <= 0.04045f ? c / 12.92f : MathF.Pow((c + 0.055f) / 1.055f, 2.4f);
    }

    private static Vector3 Around(Vector3 n, float u, float v)
    {
        var a = Vector3.Normalize(Vector3.Cross(n, MathF.Abs(n.X) > 0.5f ? Vector3.UnitY : Vector3.UnitX));
        float r = MathF.Sqrt(u), t = MathF.Tau * v;
        return Vector3.Normalize(a * (r * MathF.Cos(t)) + Vector3.Cross(n, a) * (r * MathF.Sin(t)) + n * MathF.Sqrt(1 - u));
    }

    // The bend of voxel_light_cpu.slang's normal map.
    private static Vector3 Waves(Vector3 p, Vector3 n)
    {
        var u = Vector3.Normalize(Vector3.Cross(n, MathF.Abs(n.X) > 0.5f ? Vector3.UnitY : Vector3.UnitX));
        return Vector3.Normalize(n + u * (0.5f * MathF.Sin(p.X * 9 + p.Y * 5)) + Vector3.Cross(n, u) * (0.5f * MathF.Sin(p.Z * 8 - p.Y * 7)));
    }

    // The light about a way at a place of a face, over pi, by paths over the triangles, without
    // what the lamp gives the place itself. A path below the face starts on the face's own light.
    private static float Traced(Scene scene, Vector3 place, Vector3 face, Vector3 way, int paths, Random random)
    {
        float Lamp(Vector3 p, Vector3 n)
        {
            if (scene.Lamps.Count > 0)
                return Lamps(p, n);
            if (scene.Lamp is not { } lamp)
                return 0;
            float gives = Gives(lamp, p, n);
            return gives > 0 && Reaches(lamp, p) ? gives : 0;
        }
        float Gives(VoxelLightOnCpu.Lamp lamp, Vector3 p, Vector3 n)
        {
            var to = lamp.Place - p;
            float far = to.Length();
            return MathF.Max(Vector3.Dot(n, to), 0) / far * lamp.Light.Y / (MathF.PI * far * far);
        }
        bool Reaches(VoxelLightOnCpu.Lamp lamp, Vector3 p)
        {
            var to = lamp.Place - p;
            float far = to.Length();
            return scene.Triangles.Traced(p, to / far).T >= far - 1e-3f;
        }

        // One of many lamps, drawn with a chance as large as its part of what they would give.
        float Lamps(Vector3 p, Vector3 n)
        {
            float all = scene.Lamps.Sum(l => Gives(l, p, n)), at = random.NextSingle() * all;
            foreach (var l in scene.Lamps)
                if ((at -= Gives(l, p, n)) < 0)
                    return Reaches(l, p) ? all : 0;
            return 0;
        }
        double sum = 0;
        int side = (int)MathF.Sqrt(paths);
        for (int i = 0; i < side * side; i++)
        {
            var (from, n, left) = (place + face * 1e-3f, face, 1f);
            var w = Around(way, (i % side + random.NextSingle()) / side, (i / side + random.NextSingle()) / side);
            if (Vector3.Dot(w, face) <= 0)
            {
                left = Linear(scene.Triangles.Triangles[0].ColorA);
                sum += left * Lamp(from, face);
                w = Around(face, random.NextSingle(), random.NextSingle());
            }
            for (int bounce = 0; bounce < 24; bounce++)
            {
                var (t, met) = scene.Triangles.Traced(from, w);
                if (met < 0)
                {
                    sum += left * scene.Sky.Y;
                    break;
                }
                var s = scene.Triangles.Triangles[met];
                n = Vector3.Normalize(Vector3.Cross(s.B - s.A, s.C - s.A));
                n = Vector3.Dot(n, w) > 0 ? -n : n;
                from += w * t + n * 1e-3f;
                left *= Linear(s.ColorA);
                sum += left * Lamp(from, n);
                float stays = MathF.Min(0.95f, left * 2);
                if (bounce > 1 && random.NextSingle() > stays)
                    break;
                left /= bounce > 1 ? stays : 1;
                w = Around(n, random.NextSingle(), random.NextSingle());
            }
        }
        return (float)(sum / (side * side));
    }

    private sealed record Place(int X, int Y, float Light, int Part);

    // Places of the picture with their traced light, each in a part of its wall 2 units wide.
    private static List<Place> Places(Scene scene, VoxelLightOnCpu light, int count, int paths = 256)
    {
        var random = new Random(5);
        var (places, parts) = (new List<Place>(), new Dictionary<(int, int, int, int), int>());
        for (int tries = 0; places.Count < count && tries < 20 * count; tries++)
        {
            int x = random.Next(Width), y = random.Next(Height);
            if (light.Place(x, y) is not { } seen || !scene.Reads(seen))
                continue;
            var way = Vector3.Normalize(seen - scene.Eye);
            var (t, met) = scene.Triangles.Traced(scene.Eye, way);
            if (met < 0)
                continue;
            var s = scene.Triangles.Triangles[met];
            var n = Vector3.Normalize(Vector3.Cross(s.B - s.A, s.C - s.A));
            n = Vector3.Dot(n, way) > 0 ? -n : n;
            var place = scene.Eye + way * t;
            var q = place - Off;
            int axis = MathF.Abs(n.X) > 0.7f ? 0 : MathF.Abs(n.Y) > 0.7f ? 1 : 2;
            int At(int a) => a == axis ? (n[a] > 0 ? 100 : 101) + (int)MathF.Floor(q[a]) * 2 : (int)MathF.Floor(q[a] / 2);
            var part = (axis, At(0), At(1), At(2));
            parts.TryAdd(part, parts.Count);
            places.Add(new(x, y, Traced(scene, place, n, scene.Bent ? Waves(place, n) : n, paths, random), parts[part]));
        }
        Assert.Equal(count, places.Count);
        return places;
    }

    private static float[] Taken(VoxelLightOnCpu light, List<Place> places) => [.. places.Select(p => light.Read(p.X, p.Y).Y)];

    // The light taken at the places over the light traced, over all of them and in the parts that
    // are farthest off, of those with 12 places at least.
    private static (float Mean, float Least, float Most) Over(float[] taken, List<Place> places)
    {
        float Ratio(IEnumerable<int> of) => of.Sum(i => taken[i]) / of.Sum(i => places[i].Light);
        var all = Enumerable.Range(0, places.Count);
        var parts = all.GroupBy(i => places[i].Part).Where(g => g.Count() >= 12).Select(Ratio).ToList();
        return (Ratio(all), parts.Min(), parts.Max());
    }

    // The runs a bound is read over, each with rays of its own, two of three with their threads in
    // another order than the count's.
    internal static IEnumerable<(uint Draw, VoxelStoreOnCpu.Order Order)> Runs =>
        Enumerable.Range(0, int.Parse(Environment.GetEnvironmentVariable("RC_VOXEL_RUNS") ?? "2")).Select(run => ((uint)run, (VoxelStoreOnCpu.Order)(run % 3)));

    // Holds the settled light to the trace, and what it is in the 15th frame after the eye came. A
    // draw of the rays moves the whole picture one way, by a fifteenth where little of the light
    // finds its way in, so the mean of the runs is held and not each of them. A bound lies four
    // times the spread of a mean of two runs from what 20 runs and more read, or farther.
    private void Holds(string name, Scene scene, (float Least, float Most) mean, (float Least, float Most) part, (float Least, float Most) early, int paths = 256, Scene? traced = null)
    {
        var filled = Filled(scene);
        List<Place>? places = null;
        var (soon, rest) = (new List<float[]>(), new List<float[]>());
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw);
            places ??= Places(traced ?? scene, light, 400, paths);
            for (int frame = 0; frame < 15; frame++)
                light.Frame(order: order);
            soon.Add(Taken(light, places));
            int frames = 15 + Settle(light, order);
            rest.Add(Taken(light, places));
            output.WriteLine($"{name}, run {draw}, over the trace {Said(Over(rest[^1], places))}, after 15 frames {Said(Over(soon[^1], places))}, at rest after {frames}, {Dark(light)} pixels dark");
        }
        var (all, least, most) = Over(Middle(rest), places!);
        var first = Over(Middle(soon), places!);
        output.WriteLine($"{name}, the mean of {rest.Count} runs {Said((all, least, most))}, a run's spread {Spread(rest, places!):f3}, after 15 frames {Said(first)}, a run's spread {Spread(soon, places!):f3}");
        Assert.InRange(all, mean.Least, mean.Most);
        Assert.InRange(least, part.Least, part.Most);
        Assert.InRange(most, part.Least, part.Most);
        Assert.InRange(first.Mean, early.Least, early.Most);
    }

    private static string Said((float Mean, float Least, float Most) over) => $"{over.Mean:f3}, its parts {over.Least:f3} to {over.Most:f3}";

    // The light taken at each place in the mean of the runs.
    private static float[] Middle(List<float[]> runs) => [.. Enumerable.Range(0, runs[0].Length).Select(i => runs.Average(run => run[i]))];

    // How far a run's whole picture lies from the mean of the runs, as a standard deviation.
    private static double Spread(List<float[]> runs, List<Place> places)
    {
        var over = runs.Select(run => (double)Over(run, places).Mean).ToList();
        return Math.Sqrt(over.Sum(o => (o - over.Average()) * (o - over.Average())) / Math.Max(over.Count - 1, 1));
    }

    [CpuKernelTheory]
    [InlineData(Half, false)]
    [InlineData(Bright, false)]
    [InlineData(Half, true)]
    [InlineData(Bright, true)]
    public void A_Closed_Rooms_Light_Is_The_Traced_One(uint color, bool bent)
    {
        // Waves on the walls bend each cell's rays by its place, which widens a run's spread by
        // half to twice.
        var (mean, part, early) = (color == Bright, bent) switch
        {
            (false, false) => ((0.95f, 1.03f), (0.90f, 1.07f), (0.94f, 1.03f)),
            (false, true) => ((0.94f, 1.04f), (0.90f, 1.08f), (0.94f, 1.04f)),
            (true, false) => ((0.93f, 1.02f), (0.90f, 1.06f), (0.91f, 1.01f)),
            (true, true) => ((0.90f, 1.03f), (0.89f, 1.06f), (0.89f, 1.02f)),
        };
        Holds($"A room that gives back {Linear(color):f1}{(bent ? " with waves on its walls" : "")}", Closed(color, bent), mean, part, early);
    }

    /// <summary>
    /// Few rays of the room find the lit one, so a run's whole picture spreads by 0.07 of its
    /// light. The trace takes four times the paths of the other rows, since 256 of them leave a
    /// part of a wall 0.06 off and 1,024 half of that.
    /// </summary>
    [CpuKernelFact]
    public void A_Room_Lit_Through_A_Doorway_Has_The_Traced_Light() =>
        Holds("The room past the doorway", Rooms(true), (0.70f, 1.11f), (0.65f, 1.28f), (0.75f, 1.18f), 1_024);

    /// <summary>
    /// An end asks two lamps by name and a few of the others by chance, and gives up those it sees
    /// nothing of. So neither the many it does not name nor those behind a wall may change the
    /// light, which is held to a trace of the lamps before the walls.
    /// </summary>
    [CpuKernelFact]
    public void A_Street_Of_Many_Lamps_Has_The_Traced_Light() =>
        Holds("A street of 14 lamps and 14 more behind its walls", Street(true, houses: 2), (0.83f, 1.22f), (0.68f, 1.42f), (0.88f, 1.31f), 256, Street(false, houses: 2));

    /// <summary>
    /// The cells of a wall send their first links in the same few frames after the eye came. Where
    /// each sends them the same few ways, a bright front among those ways lights the whole wall far
    /// too much until the others have gone. So each part of the picture is held in each of those
    /// frames to the larger of its trace and what it comes to rest at. In 20 runs two of them read
    /// 1.06 to 1.23 in the mean.
    /// </summary>
    [CpuKernelFact]
    public void A_Street_The_Eye_Came_To_Is_Nowhere_Far_Brighter_Than_At_Rest()
    {
        var scene = Street(false, houses: 2);
        var filled = Filled(scene);
        List<Place>? places = null;
        var (soon, rest) = (new List<float[][]>(), new List<float[]>());
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw);
            places ??= Places(scene, light, 400);
            var frames = new float[30][];
            for (int frame = 0; frame < frames.Length; frame++)
            {
                light.Frame(order: order);
                frames[frame] = Taken(light, places);
            }
            soon.Add(frames);
            Settle(light, order);
            rest.Add(Taken(light, places));
        }
        var parts = Enumerable.Range(0, places!.Count).GroupBy(i => places[i].Part).Where(part => part.Count() >= 12).ToList();
        var middle = Middle(rest);
        var (most, frameOf) = Enumerable.Range(0, 30).Select(frame =>
        {
            var taken = Middle([.. soon.Select(run => run[frame])]);
            return (parts.Max(part => part.Sum(i => taken[i]) / MathF.Max(part.Sum(i => places[i].Light), part.Sum(i => middle[i]))), frame + 1);
        }).Max();
        output.WriteLine($"The street, the mean of {rest.Count} runs, the brightest of {parts.Count} parts {most:f3} of the larger of its trace and its rest, in the frame {frameOf}");
        Assert.InRange(most, 0.9f, 1.4f);
    }

    // A cell's place in the cells of its level, its level and its side.
    private static (int[] At, int Level, int Side) KeyOf(uint[] cells, int cell)
    {
        uint x = cells[8 * cell], y = cells[8 * cell + 1];
        return ([.. new[] { x & 0x7FFFF, x >> 19 | (y & 63) << 13, y >> 6 & 0x7FFFF }.Select(a => (int)a - (1 << 18))], (int)(y >> 25 & 7), (int)(y >> 28 & 7));
    }

    // A cell's place in the world. An end's height is kept at the place itself, and the height of a
    // view's cell where its plane crosses the middle of the cell's column.
    private static Vector3 PlaceOf(VoxelLightOnCpu light, int cell)
    {
        var (at, level, side) = KeyOf(light.Cells, cell);
        uint point = light.Cells[8 * cell + 2], way = light.Cells[8 * cell + 3];
        int m = side >> 1, a = (m + 1) % 3, b = (m + 2) % 3;
        var over = new Vector3 { [a] = ((point & 1023) + 0.5f) / 1024, [b] = ((point >> 10 & 1023) + 0.5f) / 1024, [m] = (point >> 20) / 4095f * 1.25f - 0.125f };
        if (cell < light.Shape.ViewCells)
        {
            var (u, v) = ((way & 255) / 127f - 1, (way >> 8 & 255) / 127f - 1);
            float deep = 1 - MathF.Abs(u) - MathF.Abs(v), fold = MathF.Max(-deep, 0);
            var up = new Vector3(u - MathF.CopySign(fold, u), v - MathF.CopySign(fold, v), deep);
            over[m] -= ((over[a] - 0.5f) * up[a] + (over[b] - 0.5f) * up[b]) / up[m];
        }
        return (new Vector3(at[0], at[1], at[2]) + over) * light.Levels[level].Cell;
    }

    // A closed room of 8 by 4 by 8 about a place, in a store whose grid goes from a place.
    private static (Scene Scene, (VoxelStoreOnCpu, IReadOnlyList<(Vector3, float)>) Filled) RoomAt(Vector3 middle, Vector3 grid)
    {
        var scene = new Scene(new VoxelScene().Add(VoxelScene.Room(middle, RoomHalf, 0.2f, Quaternion.Identity, Half)), middle + new Vector3(-3.03f, -0.28f, -2.91f), new(0.7f, 0, 0.7f))
        {
            Lamp = new(middle + new Vector3(1.53f, 1.31f, -1.07f), new(20)),
        };
        var (store, levels) = Empty();
        var placed = levels.Select(l => (l.Corner + grid, l.Cell)).ToList();
        for (int l = 0; l < placed.Count; l++)
            Fill(store, placed, scene, l, 0, store.Shape.LevelRegions);
        return (scene, (store, placed));
    }

    private static readonly Vector3 RoomHalf = new(4, 2, 4);

    /// <summary>
    /// At the edge of a room the depth gives a pixel a way that leans between two faces, and the
    /// plane of that way runs into the wall beside. A cell such a pixel asks for keeps the pixel's
    /// own place, so it stands in the room, and no link of it ends outside.
    /// </summary>
    [CpuKernelFact]
    public void No_Cell_Of_A_Closed_Room_Stands_In_Its_Walls()
    {
        var middle = new Vector3(0.03f, 2.03f, 0.03f);
        var (scene, filled) = RoomAt(middle, default);
        var light = Lit(scene, filled, settings: VoxelLightChangesTests.Coarse);
        VoxelLightChangesTests.Rested(light);
        // How far the alive cells of a part of the pool stand out of the room.
        List<float> Out(int first, int count) => [.. from n in Enumerable.Range(first, count)
                                                     where (light.Cells[8 * n + 3] >> 24 & 1) != 0
                                                     let past = Vector3.Abs(PlaceOf(light, n) - middle) - RoomHalf
                                                     select MathF.Max(past.X, MathF.Max(past.Y, past.Z))];
        var (views, ends) = (Out(0, light.Shape.ViewCells), Out(light.Shape.ViewCells, light.Shape.EndCells));
        output.WriteLine($"{views.Count(o => o > 0.0015f)} of {views.Count} view's cells stand in a wall, {views.Max():f4} deep at most, and {ends.Count(o => o > 0.1f)} of {ends.Count} ends outside the room");
        Assert.True(views.Count > 1_500 && ends.Count > 1_500);
        // A place is kept to some hundredths of a cell, and an end in the thick of a wall 0.2 thick
        // is a face beside an edge of the room.
        Assert.DoesNotContain(views, o => o > 0.0015f);
        Assert.DoesNotContain(ends, o => o > 0.1f);
    }

    /// <summary>
    /// A fine cell with few links shows the light of a wide one about it by that one's number. A
    /// pool too small for a street the eye walks through lets wide cells go and gives their numbers
    /// out again, so the cell each number names is held to be one about the fine cell's place.
    /// </summary>
    [CpuKernelFact]
    public void A_Fine_Cell_Leans_On_A_Wide_One_About_Its_Own_Place()
    {
        var scene = Street(false);
        var filled = Filled(scene);
        var light = new VoxelLightOnCpu(filled.Store, filled.Levels, new() { ViewCells = 4_096, EndCells = 8_192 }, 80, 45);
        light.Look(scene.Eye, scene.Way);
        for (int frame = 0; frame < 40; frame++)
            light.Frame();
        var cells = light.Cells;
        var (leaned, apart) = (0, 0);
        for (int frame = 1; frame <= 24; frame++)
        {
            light.Look(scene.Eye + new Vector3(0.1f * frame, 0, 0), scene.Way);
            light.Frame();
            for (int n = 0; n < light.Shape.ViewCells; n++)
            {
                int wide = (int)(cells[8 * n + 5] & 0xFFFFF) - 1;
                if ((cells[8 * n + 3] >> 24 & 1) == 0 || wide < 0)
                    continue;
                leaned++;
                var (own, its) = (KeyOf(cells, n), KeyOf(cells, wide));
                int by = its.Level - own.Level;
                // Across its face a fine cell lies in the wide one, and along it a pixel on the
                // border of two may have asked from the other.
                bool about = (cells[8 * wide + 3] >> 24 & 1) != 0 && its.Side == own.Side && by > 0
                    && Enumerable.Range(0, 3).All(a => Math.Abs((own.At[a] >> by) - its.At[a]) <= (a == own.Side >> 1 ? 1 : 0));
                apart += about ? 0 : 1;
            }
        }
        output.WriteLine($"{leaned} times a fine cell names a wide one in 24 frames, {apart} of them one of another place");
        Assert.InRange(leaned, 10_000, int.MaxValue);
        Assert.Equal(0, apart);
    }

    /// <summary>
    /// A wall thinner than the store's cells far from the eye lets a few rays through, so what lies
    /// behind one is held to a thousandth of the light before it.
    /// </summary>
    [CpuKernelFact]
    public void Lamps_Behind_Thin_Walls_Light_No_Street()
    {
        var (seen, hidden) = (Street(false, houses: 3), Street(true, seen: false, houses: 3));
        var filled = Filled(seen);
        float Of(Scene scene) => Mean(VoxelLightChangesTests.AtRest(scene, filled, 0), scene);
        float over = Of(hidden) / Of(seen);
        output.WriteLine($"Lamps behind thin walls give a street {over:g3} of what as many before them do");
        Assert.InRange(over, 0, 1e-3f);
    }

    [CpuKernelFact]
    public void A_Yard_Under_The_Sky_Has_The_Traced_Light_And_Sees_The_Sky()
    {
        Holds("The yard", Yard(), (0.99f, 1.01f), (0.98f, 1.02f), (0.99f, 1.01f));
        var light = Lit(Yard(), Filled(Yard()));
        Settle(light);
        // The floor in front of the eye mirrors the sky alone.
        var shares = Enumerable.Range(0, Width).Select(x => light.Open(x, Height - 2)).Order().ToList();
        output.WriteLine($"The sky's share along the mirrored way on the floor before the eye {shares[0]:f3} to {shares[^1]:f3}");
        Assert.InRange(shares[0], 0.8f, 1);
    }

    [CpuKernelFact]
    public void A_Room_With_No_Opening_Takes_Nothing_From_The_Lit_One_Beside_It()
    {
        var scene = Rooms(false);
        var filled = Filled(scene);
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw);
            int frames = Settle(light, order);
            int lit = Enumerable.Range(0, Width * Height).Count(i => light.Image[i] != 0);
            float mean = Enumerable.Range(0, Width * Height).Average(i => light.Read(i % Width, i / Width).Y);
            output.WriteLine($"The dark room, run {draw}, {lit} of {Width * Height} pixels lit after {frames} frames, a mean of {mean:g3}");
            // A pixel on a cell where the wall meets the ceiling stands within the wall by up to
            // half the cell, and what it reads comes from the wall's hollow.
            Assert.InRange(lit, 0, Width * Height / 100);
            Assert.InRange(mean, 0, 1e-4f);
        }
    }

    [CpuKernelFact]
    public void A_Still_Room_Keeps_Its_Light_To_The_Bit_And_A_Lamp_Switched_Is_Gone_And_Back_In_15_Frames()
    {
        var scene = Closed(Bright);
        var filled = Filled(scene);
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw);
            Settle(light, order);
            var rests = light.Image.ToArray();
            for (int frame = 0; frame < 9; frame++)
            {
                light.Frame(order: order);
                Assert.Equal(rests, light.Image);
            }
            float before = Mean(light, scene);
            var said = new List<string>();
            foreach (bool on in new[] { false, true })
            {
                light.Lamps.Clear();
                if (on)
                    light.Lamps.Add(scene.Lamp!.Value);
                float mean = 0;
                for (int frame = 0; frame < 15; frame++)
                {
                    light.Frame(changed: frame == 0, order);
                    // No end came while the lamp was gone, so none asks for it again.
                    Assert.Equal(0u, Rays(light));
                    mean = Mean(light, scene);
                    if (frame % 2 == 0)
                        said.Add($"{(on ? "on" : "off")} {frame + 1} {mean / before:f4}");
                }
                Assert.InRange(mean / before, on ? 0.98 : 0, on ? 1.01 : 0.002);
            }
            output.WriteLine($"The lamp switched, run {draw}, over the light before, {string.Join(", ", said)}");
        }
    }

    [CpuKernelTheory]
    [InlineData(1_024, 2_048)]
    [InlineData(4_096, 512)]
    public void A_Pool_Too_Small_For_The_Picture_Lights_It_All_The_Same(int views, int ends)
    {
        var scene = Closed(Half);
        var filled = Filled(scene);
        List<Place>? places = null;
        var taken = new List<float[]>();
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw, Small with { ViewCells = views, EndCells = ends });
            places ??= Places(scene, light, 400);
            for (int frame = 0; frame < 60; frame++)
                light.Frame(order: order);
            taken.Add(Taken(light, places));
            int dark = Dark(light);
            output.WriteLine($"{views} cells and {ends} ends, run {draw}, over the trace {Said(Over(taken[^1], places))}, {dark} of {Width * Height} pixels dark, {light.Lists[9] - light.Lists[8]} and {light.Lists[11] - light.Lists[10]} taken, {Rays(light)} rays");
            Assert.InRange(dark, 0, Width * Height / 500);
        }
        // With a tenth of the ends asked for a run's whole picture spreads by a tenth, so the mean
        // of the runs is held here too.
        float all = Over(Middle(taken), places!).Mean;
        output.WriteLine($"{views} cells and {ends} ends, the mean of {taken.Count} runs {all:f3}, a run's spread {Spread(taken, places!):f3}");
        Assert.InRange(all, ends < views ? 0.7f : 0.95f, ends < views ? 1.3f : 1.07f);
    }

    // Threads in rising, falling and mixed order. The first picture is so coarse that its groups
    // see more cells than their tables hold. In the others the tops of bars lie in one cell of the
    // store with the floor they stand on and face the same way.
    [CpuKernelTheory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Every_Point_Of_A_Closed_Room_Has_A_Cell_In_Any_Order_Of_The_Threads(int order)
    {
        foreach (var (bars, wide, high) in new[] { (0f, 48, 32), (0.05f, 48, 32), (0.035f, 96, 64), (0.0625f, 96, 64) })
        {
            var triangles = new VoxelScene().Add(VoxelScene.Room(Off + new Vector3(0, 1.2f, 0), new(2, 1.2f, 1.5f), 0.05f, Quaternion.Identity, Half));
            for (int bar = -6; bar < 6 && bars > 0; bar++)
                triangles.Add(VoxelScene.Box(Off + new Vector3(0.31f * bar + 0.1f, bars / 2, 0), new(0.07f, bars / 2, 1.4f), Quaternion.Identity, color: Half));
            var scene = new Scene(triangles, Off + new Vector3(-1.5f, 1.5f, -1.1f), bars > 0 ? new(0.8f, -1, 0.6f) : new(0.8f, -0.25f, 0.6f));
            var filled = Filled(scene);
            var light = new VoxelLightOnCpu(filled.Store, filled.Levels, Small, wide, high) { Settings = new() { JumpAsks = 512, JumpFrames = 64 } };
            light.Lamps.Add(new(Off + new Vector3(0.4f, 2, 0.3f), new(4)));
            light.Look(scene.Eye, scene.Way, wide > 48);
            int lacks = 0;
            for (int frame = 1; frame <= 80; frame++)
            {
                light.Frame(order: (VoxelStoreOnCpu.Order)order);
                int none = Enumerable.Range(0, wide * high).Count(at => light.Place(at % wide, at / wide) is not null && !light.Found(at % wide, at / wide));
                lacks = frame < 3 ? 0 : Math.Max(lacks, none);
            }
            output.WriteLine($"Bars {bars} high, {wide} by {high}, order {order}, {lacks} points without a cell in a frame at most, {light.Lists[0]} asks and {Rays(light)} rays at rest");
            Assert.Equal((0, 0u, 0u), (lacks, light.Lists[0], Rays(light)));
        }
    }

    // Runs of 40 taken slots, one in every 256, since a table half full comes to runs of some 30.
    // What takes them is a cell that never stands, the last of the pool.
    [CpuKernelFact]
    public void A_Cell_Finds_Its_Slot_Past_A_Long_Run_Of_Taken_Ones()
    {
        var scene = Closed(Half);
        var filled = Filled(scene);
        var light = new VoxelLightOnCpu(filled.Store, filled.Levels, Small, Width, Height) { Settings = new() { JumpAsks = 512, JumpFrames = 64 } };
        light.Look(scene.Eye, scene.Way);
        for (int slot = 0; slot < Small.TableSlots; slot++)
            light.Table[slot] = slot % 256 < 40 ? 1u << 30 | (uint)(Small.ViewCells + Small.EndCells - 1) : 0;
        for (int frame = 0; frame < 80; frame++)
            light.Frame();
        int lacks = Enumerable.Range(0, Width * Height).Count(at => light.Place(at % Width, at / Width) is not null && !light.Found(at % Width, at / Width));
        int taken = light.Table.Take(Small.TableSlots).Count(slot => slot > 1);
        output.WriteLine($"{lacks} points without a cell, {light.Lists[0]} asks and {Rays(light)} rays at rest, {taken} of {Small.TableSlots} slots taken");
        Assert.InRange(taken, 0, Small.TableSlots / 2);
        Assert.Equal((0, 0u, 0u), (lacks, light.Lists[0], Rays(light)));
    }

    [CpuKernelFact]
    public void An_Eye_That_Walks_Sees_The_Light_It_Rests_In()
    {
        var scene = Closed(Half);
        var filled = Filled(scene);
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw);
            for (int frame = 0; frame < 30; frame++)
                light.Frame(order: order);
            // Some 3 units a second at 60 frames, for 40 frames.
            for (int step = 1; step <= 40; step++)
            {
                light.Look(scene.Eye + new Vector3(0.05f * step, 0, 0.02f * step), scene.Way);
                light.Frame(order: order);
            }
            float walks = Mean(light, scene);
            int dark = Dark(light);
            Settle(light, order);
            float ratio = walks / Mean(light, scene);
            output.WriteLine($"The eye walks, run {draw}, over the light once it rests {ratio:f3}, {dark} pixels dark on the way");
            Assert.InRange(ratio, 0.98f, 1.02f);
            Assert.InRange(dark, 0, Width * Height / 500);
        }
    }

    /// <summary>
    /// A picture that takes nearly all of the view's pool sends no ray once it is lit, since a wide
    /// cell a pixel past the reach asked for is kept, and a cell at the edge of the reach is not
    /// made and let go in turn.
    /// </summary>
    [CpuKernelTheory]
    [InlineData(0u)]
    [InlineData(1u)]
    public void A_Pool_Nearly_Full_Sends_No_Ray_Once_The_Picture_Is_Lit(uint draw)
    {
        var scene = Closed(Half, true);
        var light = Lit(scene, Filled(scene), draw, Small with { ViewCells = 8_192 });
        var sent = new List<string>();
        for (int frame = 0; frame < 260; frame++)
        {
            light.Frame(order: (VoxelStoreOnCpu.Order)(draw % 3));
            if (frame >= 120 && light.Lists[4] != 0)
                sent.Add($"{frame}: {light.Lists[4]}");
        }
        output.WriteLine($"The pool nearly full, draw {draw}, rays past frame 120 in {sent.Count} frames{string.Concat(sent.Take(12).Select(s => ", " + s))}, {light.Lists[9] - light.Lists[8]} cells of {light.Shape.ViewCells} taken, reach {BitConverter.UInt32BitsToSingle(light.Lists[14]):f2}");
        Assert.Empty(sent);
    }

    [Fact]
    public void Each_Size_The_Library_Shares_With_Its_Slang_Is_The_Same_In_Both()
    {
        // Bounds and counts the C# alone works by, which no kernel names.
        var alone = new[] { "MostGroups", "CountUints", "ChunkTriangles", "BatchWidths", "MostCopies", "MostWidths", "GridUints", "FinestCells", "MostLevels", "LampBytes", "Brighter" };
        foreach (var (type, files) in new (Type, string[])[]
        {
            (typeof(VoxelStoreShape), ["rc_voxel_store.slang", "rc_voxel_fill.slang", "rc_voxel_copies.slang"]), (typeof(VoxelBatch), ["rc_voxel_store.slang", "rc_voxel_fill.slang"]),
            (typeof(VoxelCopyShape), ["rc_voxel_copies.slang"]), (typeof(VoxelCopies), ["rc_voxel_copies.slang"]),
            (typeof(VoxelLightShape), ["rc_voxel_light.slang"]), (typeof(VoxelLightChanges), ["rc_voxel_light.slang"]),
        })
        {
            var sizes = new Dictionary<string, long>();
            foreach (var file in files)
                foreach (Match size in Regex.Matches(File.ReadAllText(Path.Combine(Repository.Shaders, file)), @"static const u?int (\w+) = (\d+)u?;"))
                    sizes.Add(size.Groups[1].Value, long.Parse(size.Groups[2].Value));
            foreach (var field in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Where(f => f.IsLiteral && !alone.Contains(f.Name)))
            {
                var names = new[] { field.Name, "Voxel" + field.Name, "Batch" + field.Name, field.Name switch { "RefusedAt" => "RegionRefused", "Anew" => "RegionAnew", "MostBoxes" => "VoxelLightBoxes", "Frames" => "TurnFrames", var name => name } }.Distinct().Where(sizes.ContainsKey).ToList();
                output.WriteLine($"{type.Name}.{field.Name} {field.GetRawConstantValue()}: {string.Join(", ", names.Select(n => $"{n} {sizes[n]}"))}");
                Assert.True(names.Count > 0, $"{type.Name}.{field.Name} stands in none of {string.Join(" and ", files)}.");
                Assert.All(names, n => Assert.Equal(sizes[n], Convert.ToInt64(field.GetRawConstantValue())));
            }
        }
    }
}
