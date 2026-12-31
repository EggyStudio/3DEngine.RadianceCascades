using System.Numerics;
using Xunit;
using Xunit.Abstractions;
using static RadianceCascades.Tests.VoxelLightTests;

namespace RadianceCascades.Tests;

/// <summary>
/// The light kept in the voxel store's cells after the store, a lamp or the sun changed, held to
/// one that began after the change.
/// </summary>
public sealed class VoxelLightChangesTests(ITestOutputHelper output)
{
    private const uint Sky = 0xFFFFF, Lost = 0xFFFFD;

    // The scenes two rows or more light, each with its store, which no light changes.
    internal static readonly Lazy<(Scene Scene, (VoxelStoreOnCpu Store, IReadOnlyList<(Vector3, float)> Levels) Filled)> open = new(() => Stored(Rooms(true)));
    internal static readonly Lazy<(Scene Scene, (VoxelStoreOnCpu Store, IReadOnlyList<(Vector3, float)> Levels) Filled)> shut = new(() => Stored(Rooms(true, true)));

    private static (Scene, (VoxelStoreOnCpu, IReadOnlyList<(Vector3, float)>)) Stored(Scene scene) => (scene, Filled(scene, wide: true));

    // A picture half as wide as the other rows' with cells four times as wide on the walls, in a
    // store of cells twice as wide, so that a run takes a few seconds.
    internal static readonly VoxelLightSettings Coarse = new() { CellPixels = 16, EndPixels = 16, JumpAsks = 512, JumpFrames = 64 };

    // Runs the light to rest, from the frame of a change on where one is, and says how many rays it
    // sent meanwhile.
    internal static (int Frames, long Rays) Rested(VoxelLightOnCpu light, bool changed = false)
    {
        var (frames, rays) = (0, 0L);
        do
        {
            light.Frame(changed: changed && frames == 0);
            rays += Rays(light);
            Assert.True(++frames < 400, "The light does not come to rest in 400 frames.");
        }
        while (frames < 6 || Reads(light));
        return (frames, rays);
    }

    // Each cell's key and links as they stand, by the cell's number.
    private static Dictionary<int, (uint, uint, uint, uint[] Links)> Kept(VoxelLightOnCpu light)
    {
        var kept = new Dictionary<int, (uint, uint, uint, uint[])>();
        for (int n = 0; n < light.Shape.ViewCells + light.Shape.EndCells; n++)
        {
            var cell = light.Cells.AsSpan(VoxelLightShape.CellUints * n, 4);
            bool view = n < light.Shape.ViewCells;
            int at = view ? VoxelLightShape.ViewLinks * n : VoxelLightShape.ViewLinks * light.Shape.ViewCells + VoxelLightShape.EndLinks * (n - light.Shape.ViewCells);
            if ((cell[3] >> 24 & 1) != 0)
                kept[n] = (cell[0], cell[1], cell[2], light.Links.AsSpan(at, (int)(cell[3] >> 16 & 127)).ToArray());
        }
        return kept;
    }

    // Sends every link and asks every end's lights again, and gives how many links a cell kept that
    // end elsewhere since, with the count of all.
    internal static (int Wrong, int All) Again(VoxelLightOnCpu light)
    {
        var before = Kept(light);
        light.Changes.Add(new(-1e4f), new(1e4f));
        Rested(light);
        var (wrong, all) = (0, 0);
        foreach (var (n, after) in Kept(light))
        {
            if (!before.TryGetValue(n, out var was) || (was.Item1, was.Item2, was.Item3) != (after.Item1, after.Item2, after.Item3))
                continue;
            for (int k = 0; k < Math.Min(was.Links.Length, after.Links.Length); k++)
            {
                uint a = was.Links[k], b = after.Links[k];
                // One of a cell no pixel reads still waits, without its length where its end was
                // emptied.
                if ((a & Sky) == Lost || (b & Sky) == Lost || (b & Sky) < Lost && b >> 20 == 0)
                    continue;
                all++;
                wrong += (a & Sky) == Sky != ((b & Sky) == Sky) || (a & Sky) != Sky && a >> 20 != b >> 20 ? 1 : 0;
            }
        }
        return (wrong, all);
    }

    // Holds what the picture shows once each run's light has taken a change in, as a share of what
    // one shows that began after the change. No link may end elsewhere than its ray does now. The
    // bounds lie four times the spread of a mean of two runs from what 20 runs read, 60 for the
    // lamp that comes back, or farther. All runs of a row have the scene at one spot of the cells'
    // grid. A room that takes its light through a doorway reads a tenth more or less from spot to
    // spot, whatever the draw, so what a row reads is no measure of the light over all of them.
    private void Holds(string name, Scene after, Func<uint, VoxelLightOnCpu> changed, float least, float most)
    {
        var (told, fresh, rays) = (new List<float>(), new List<float>(), new List<long>());
        foreach (var (draw, _) in Runs)
        {
            var light = changed(draw);
            var (frames, count) = Rested(light, changed: true);
            rays.Add(count);
            told.Add(Mean(light, after));
            var (wrong, all) = Again(light);
            fresh.Add(Mean(AtRest(after, (light.Store, light.Levels), draw), after));
            output.WriteLine($"{name}, run {draw}: {told[^1]:g4} after {frames} frames and {count} rays, {fresh[^1]:g4} begun after, {wrong} of {all} links wrong");
            Assert.Equal(0, wrong);
        }
        float over = told.Average() / fresh.Average();
        double spread = Math.Sqrt(told.Zip(fresh, (a, b) => Math.Pow(a / b - over, 2)).Sum() / Math.Max(told.Count - 1, 1));
        output.WriteLine($"{name}, the mean of {told.Count} runs {over:f3} of a light begun after, a run's spread {spread:f3}, by {rays.Average():f0} rays");
        Assert.InRange(over, least, most);
    }

    internal static VoxelLightOnCpu AtRest(Scene scene, (VoxelStoreOnCpu Store, IReadOnlyList<(Vector3, float)> Levels) filled, uint draw, VoxelLightShape? shape = null, VoxelLightSettings? settings = null, bool pixelLamps = false)
    {
        var light = Lit(scene, filled, draw, shape, settings: settings ?? Coarse, shrink: 2, pixelLamps: pixelLamps);
        Rested(light);
        return light;
    }

    private static VoxelLightOnCpu Changed(VoxelLightOnCpu light, VoxelLightOnCpu.Lamp? lamp = null, (Vector3, Vector3)? sun = null)
    {
        if (lamp is { } moved)
            light.Lamps[0] = moved;
        light.Sun = sun ?? light.Sun;
        return light;
    }

    internal static readonly VoxelLightOnCpu.Lamp Moved = new(Off + new Vector3(-5, 1, -2), new(20));

    [CpuKernelFact]
    public void A_Doorway_That_Opens_Has_The_Light_Of_One_That_Was_Open()
    {
        var ((first, from), (to, then)) = (shut.Value, open.Value);
        Holds("The doorway opens", to, draw => Door(AtRest(first, from, draw), then.Store, to), 0.67f, 1.32f);
    }

    // The most a lamp gives a face at a distance.
    internal static float Most(VoxelLightOnCpu.Lamp lamp, float distance) => lamp.Light.Y / (MathF.PI * distance * distance);

    // The light of the brightest end.
    internal static float Brightest(VoxelLightOnCpu light)
    {
        int first = 8 * light.Shape.ViewCells;
        return Enumerable.Range(0, light.Shape.EndCells).Where(e => (light.Cells[first + 8 * e + 3] >> 24 & 1) != 0)
            .Max(e => (light.Light[e] >> 9 & 511) * MathF.Pow(2, (light.Light[e] >> 27) - 24f));
    }

    // The square of a wide end beside a doorway reaches across it, so a lamp that is carried
    // through comes to 5 mm of the wall's plane while it stays half a unit from the wall itself.
    // The wall has no more light than the lamp can give it from there.
    [CpuKernelFact]
    public void A_Lamp_Carried_Through_A_Doorway_Gives_The_Wall_No_More_Than_It_Can()
    {
        const int Swing = 9, Swings = 4;
        var scene = Rooms(true);
        var filled = Filled(scene);
        var lamp = scene.Lamp!.Value;
        VoxelLightOnCpu.Lamp At(int frame) => lamp with { Place = Off + new Vector3(0.105f + 0.1f * (Swing - 1 - frame % Swing), 1.1f, 0) };
        float most = Most(lamp, 0.5f);
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw);
            light.Lamps[0] = At(0);
            Rested(light);
            var (brightest, at) = (0f, 0);
            for (int frame = 1; frame < Swing * Swings; frame++)
            {
                light.Lamps[0] = At(frame);
                light.Look(scene.Eye, scene.Way);
                light.Frame(order: order);
                (brightest, at) = Brightest(light) is var now && now > brightest ? (now, frame) : (brightest, at);
            }
            output.WriteLine($"A lamp carried through a doorway, run {draw}: the brightest end {brightest:g4} in frame {at}, where it gives no face over {most:g4}");
            Assert.InRange(brightest, 0, 2 * most);
        }
    }

    [CpuKernelFact]
    public void A_Doorway_That_Shuts_Lets_No_Light_Stay()
    {
        var ((first, from), (to, then), shares) = (open.Value, shut.Value, new List<float>());
        foreach (var (draw, _) in Runs)
        {
            var light = AtRest(first, from, draw);
            float before = Mean(light, first);
            Door(light, then.Store, to);
            var (frames, rays) = Rested(light, changed: true);
            float left = Mean(light, to);
            var (wrong, all) = Again(light);
            output.WriteLine($"The doorway shuts, run {draw}: {before:g4} before and {left:g4} after {frames} frames and {rays} rays, {wrong} of {all} links wrong");
            Assert.Equal(0, wrong);
            shares.Add(left / before);
        }
        Assert.InRange(shares.Average(), 0, 0.07f);
    }

    // Hands a light the store in which the leaf came or went, and names the leaf's box.
    internal static VoxelLightOnCpu Door(VoxelLightOnCpu light, VoxelStoreOnCpu then, Scene to)
    {
        light.Store = then;
        light.Changes.Add(Leaf.Low, Leaf.High);
        light.Look(to.Eye, to.Way);
        return light;
    }

    [CpuKernelFact]
    public void A_Store_Filled_While_The_Light_Runs_Has_The_Light_Of_One_Filled_Before()
    {
        const int parts = 4;
        var scene = Rooms(true);
        Holds("The store fills in four batches", scene, draw =>
        {
            var (store, levels) = Empty(wide: true);
            var light = Lit(scene, (store, levels), draw, settings: Coarse, shrink: 2);
            for (int part = 0; part < parts; part++)
            {
                // A fourth of each level's box along z.
                for (int l = 0; l < levels.Count; l++)
                {
                    int count = store.Shape.LevelRegions / parts;
                    float wide = store.Shape.Side * levels[l].Cell;
                    Fill(store, levels, scene, l, part * count, count);
                    light.Changes.Add(levels[l].Corner + new Vector3(0, 0, wide * part / parts), levels[l].Corner + new Vector3(wide, wide, wide * (part + 1) / parts));
                }
                light.Look(scene.Eye, scene.Way);
                for (int frame = 0; frame < 10; frame++)
                    light.Frame(changed: frame == 0);
            }
            return light;
        }, 0.7f, 1.3f);
    }

    [CpuKernelFact]
    public void A_Lamp_That_Moves_Takes_Its_Shadows_Along()
    {
        var (first, filled) = open.Value;
        Holds("The lamp moves", first with { Lamp = Moved }, draw => Changed(AtRest(first, filled, draw), Moved), 0.89f, 1.12f);
    }

    // The cells on the leaf of a doorway stand at the same keys as others beside it. Once the leaf
    // is gone no pixel reads them, and they are let go 128 frames later. The pixels keep the others
    // and ask for none.
    [CpuKernelFact]
    public void A_Cell_That_Is_Let_Go_Leaves_Those_Behind_It_To_Their_Pixels()
    {
        var light = Door(AtRest(shut.Value.Scene, shut.Value.Filled, 0), open.Value.Filled.Store, open.Value.Scene);
        uint asks = 0;
        int stood = 0, most = 0;
        for (int frame = 0; frame < 150; frame++)
        {
            light.Frame(changed: frame == 0);
            asks += frame < 60 ? 0 : light.Lists[0];
            stood = Enumerable.Range(0, light.Shape.ViewCells).Count(n => (light.Cells[8 * n + 3] >> 24 & 1) != 0);
            most = Math.Max(most, stood);
        }
        output.WriteLine($"{asks} asks, {stood} cells of {most}");
        Assert.True(stood < most, $"All {most} cells stand.");
        Assert.Equal(0u, asks);
    }

    // The two rooms with 18 lamps, 15 of them in the far one, more than an end names or draws.
    internal static Scene Crowded(Scene rooms)
    {
        var random = new Random(7);
        VoxelLightOnCpu.Lamp At(float x, float light) =>
            new(Off + new Vector3(x + 2.2f * random.NextSingle(), 0.6f + 2.8f * random.NextSingle(), -2.4f + 4.8f * random.NextSingle()), new(light * (0.4f + 1.2f * random.NextSingle())));
        return rooms with { Lamp = null, Lamps = [.. Enumerable.Range(0, 15).Select(l => At(l % 2 == 0 ? -5.4f : -2.8f, 1.5f)), .. Enumerable.Range(0, 3).Select(l => At(2, 0.02f))] };
    }

    // The same with one of the far lamps ten times as bright, elsewhere, or gone.
    private static Scene With(Scene scene, VoxelLightOnCpu.Lamp? lamp) => scene with { Lamps = [.. scene.Lamps.Take(4), .. lamp is { } l ? new[] { l } : [], .. scene.Lamps.Skip(5)] };

    internal static readonly VoxelLightOnCpu.Lamp Great = new(Off + new Vector3(-1.2f, 1, 0.2f), new(20));

    [CpuKernelFact]
    public void A_Doorway_That_Opens_Lets_In_The_Light_Of_Lamps_That_Were_Given_Up()
    {
        var ((_, from), (_, then)) = (shut.Value, open.Value);
        var (first, to) = (Crowded(shut.Value.Scene), Crowded(open.Value.Scene));
        Holds("The doorway opens to 15 lamps", to, draw => Door(AtRest(first, from, draw), then.Store, to), 0.66f, 1.17f);
    }

    [CpuKernelTheory]
    [InlineData("moves")]
    [InlineData("comes")]
    [InlineData("goes")]
    public void One_Lamp_Of_Many_Is_Weighed_Anew_By_The_Ends_It_Lights(string how)
    {
        var filled = open.Value.Filled;
        var many = Crowded(open.Value.Scene);
        var (first, after) = (With(many, how == "moves" ? Great with { Place = Moved.Place } : how == "goes" ? Great : null), With(many, how == "goes" ? null : Great));
        Holds($"One lamp of 18 {how}", after, draw =>
        {
            var light = Lit(first with { Lamps = [] }, filled, draw, settings: Coarse, shrink: 2);
            // The lamp keeps its index whether it stands or not.
            light.Lamps.AddRange(many.Lamps.Select(l => (VoxelLightOnCpu.Lamp?)l));
            light.Lamps[4] = how == "comes" ? null : first.Lamps[4];
            Rested(light);
            light.Lamps[4] = how == "goes" ? null : Great;
            return light;
        }, 0.84f, 1.18f);
    }

    [CpuKernelFact]
    public void A_Lamp_That_Comes_Back_Lights_What_Came_While_It_Was_Gone()
    {
        var (first, filled) = open.Value;
        Holds("The lamp comes back", first, draw =>
        {
            var light = Lit(first, filled, draw, settings: Coarse, shrink: 2);
            light.Frame();
            light.Lamps.Clear();
            Rested(light, changed: true);
            light.Lamps.Add(first.Lamp!.Value);
            return light;
        }, 0.78f, 1.26f);
    }

    [CpuKernelFact]
    public void A_Sun_That_Turns_Takes_Its_Shadows_Along()
    {
        (Vector3, Vector3) From(float x, float z) => (Vector3.Normalize(new(x, 0.7f, z)), new(3));
        var first = Yard() with { Sky = new(0.1f), Sun = From(1, 0.4f) };
        var to = first with { Sun = From(-1, -0.4f) };
        var filled = Filled(first, wide: true);
        Holds("The sun turns", to, draw => Changed(AtRest(first, filled, draw), sun: to.Sun), 0.99f, 1.01f);
    }

    // Where a box changes between an end and its lights the end asks the sun and the lamps in one
    // go, and no ray to one of them may count for another. Nothing stands in the box, so the ends
    // see as much of the sun as those of a light begun after.
    [CpuKernelFact]
    public void A_Box_Before_The_Sun_And_Lamps_Leaves_The_Sun_Its_Places()
    {
        var scene = Yard() with { Sky = new(0.1f), Sun = (Vector3.Normalize(new(1, 0.7f, 0.4f)), new(3)) };
        scene = scene with { Lamps = [.. Enumerable.Range(0, 6).Select(l => new VoxelLightOnCpu.Lamp(Off + new Vector3(2.5f * MathF.Cos(l), 5, 2.5f * MathF.Sin(l)), new(5)))] };
        var filled = Filled(scene, wide: true);
        // The part of the ends' places the sun reaches, and how many ends count more than they
        // have.
        static (float Part, int Over) Sunny(VoxelLightOnCpu light)
        {
            var ends = Enumerable.Range(light.Shape.ViewCells, light.Shape.EndCells).Where(n => (light.Cells[8 * n + 3] >> 24 & 1) != 0)
                .Select(n => light.Cells[8 * n + 5]).Select(met => (Places: met >> 18 & 127, Sun: met >> 25)).ToList();
            return (ends.Sum(e => e.Sun) / (float)ends.Sum(e => e.Places), ends.Count(e => e.Sun > e.Places));
        }
        var (after, fresh, light) = (new List<float>(), new List<float>(), new List<float>());
        int over = 0;
        foreach (var (draw, _) in Runs)
        {
            var changed = AtRest(scene, filled, draw);
            changed.Changes.Add(Off + new Vector3(-9, 3, -9), Off + new Vector3(9, 3.2f, 9));
            var (_, rays) = Rested(changed);
            var begun = AtRest(scene, filled, draw + 100);
            after.Add(Sunny(changed).Part);
            fresh.Add(Sunny(begun).Part);
            light.Add(Mean(changed, scene) / Mean(begun, scene));
            over += Sunny(changed).Over;
            output.WriteLine($"A box before a sun and 6 lamps, run {draw}: the sun reaches {after[^1]:f3} of the ends' places after {rays} rays and {fresh[^1]:f3} of those begun after, {Sunny(changed).Over} ends count more than they have, the light {light[^1]:f3}");
        }
        Assert.Equal(0, over);
        Assert.InRange(after.Average() / fresh.Average(), 0.9f, 1.1f);
        Assert.InRange(light.Average(), 0.98f, 1.02f);
    }

    // The ends that wait to ask the lights again, but those no link has found lately, which are let
    // go soon and ask no more.
    private static HashSet<int> Waiting(VoxelLightOnCpu light)
    {
        var shape = light.Shape;
        int waits = (VoxelLightShape.ViewLinks + 4) * shape.ViewCells + VoxelLightShape.EndLinks * shape.EndCells + 1;
        uint lately = 0xFFFFFF - (light.Number / 16 + 2) + 1;
        return [.. Enumerable.Range(0, shape.EndCells).Where(e => (light.Links[waits + 2 * e] & 31) != 0 && light.Cells[VoxelLightShape.CellUints * (shape.ViewCells + e) + 4] >> 8 <= lately)];
    }

    /// <summary>
    /// A number keeps no word of the lights its last end lacked, since the next end that takes it
    /// would ask for lights it does not lack.
    /// </summary>
    [CpuKernelFact]
    public void An_End_Let_Go_At_Rest_Leaves_Its_Number_Clear()
    {
        var ((first, from), (to, then)) = (shut.Value, open.Value);
        var light = Door(AtRest(first, from, 0), then.Store, to);
        for (int frame = 0; frame < 96; frame++)
            light.Frame(changed: frame == 0);
        var shape = light.Shape;
        int waits = (VoxelLightShape.ViewLinks + 4) * shape.ViewCells + VoxelLightShape.EndLinks * shape.EndCells + 1;
        var gone = Enumerable.Range(0, (int)light.Lists[11]).Where(e => (light.Cells[VoxelLightShape.CellUints * (shape.ViewCells + e) + 3] >> 24 & 1) == 0).ToList();
        int kept = gone.Count(e => light.Links[waits + 2 * e] != 0);
        output.WriteLine($"{gone.Count} of {light.Lists[11]} ends are gone, {kept} of whose numbers hold what they lacked");
        Assert.NotEmpty(gone);
        Assert.Equal(0, kept);
    }

    /// <summary>
    /// Ends that light one another could hand a step of the rounding round without end, which would
    /// run each pass in every frame of a still picture. The light has to come to rest in this draw,
    /// whose ends form such a round.
    /// </summary>
    [CpuKernelFact]
    public void A_Light_No_Ray_Comes_To_Hands_No_Rounding_Round()
    {
        var (first, filled) = open.Value;
        var light = Changed(AtRest(first, filled, 16), Moved);
        Rested(light, changed: true);
        light.Changes.Add(new(-1e4f), new(1e4f));
        Assert.InRange(Rested(light).Frames, 0, 150);
    }

    /// <summary>
    /// A frame has rays for 64 of the ends the lamp faces, more than a turn has frames for, and the
    /// lamp moves on in each turn. Where those served could come first again, the others would keep
    /// the light of the first frame for as long as the lamp moves.
    /// </summary>
    [CpuKernelFact]
    public void A_Lamp_That_Moves_In_Every_Frame_Leaves_No_End_Behind()
    {
        // The lit room, whose light one run gives nearly as another does.
        var (rooms, filled) = open.Value;
        var first = rooms with { Eye = Off + new Vector3(-5.5f, 1.7f, 2.5f), Way = new(0.9f, -0.1f, -0.6f), Reads = p => p.X < Off.X - 0.2f };
        var wide = Coarse with { CellPixels = 32, EndPixels = 32 };
        var (moving, stands, fresh) = (new List<float>(), new List<float>(), new List<float>());
        foreach (var (draw, _) in Runs)
        {
            var light = AtRest(first, filled, draw, Small with { Rays = 1_024 }, wide with { JumpAsks = 1, JumpFrames = 400 });
            light.Settings = wide with { JumpFrames = 0 };
            var (since, longest, most) = (new Dictionary<int, int>(), 0, 0);
            for (int frame = 0; frame < 200; frame++)
            {
                // Across the room in 40 frames and then about its place there.
                float along = MathF.Min(frame / 40f, 1), t = frame * 0.9f;
                light.Lamps[0] = Moved with { Place = Vector3.Lerp(first.Lamp!.Value.Place, Moved.Place, along) + new Vector3(MathF.Cos(t), 0, MathF.Sin(t)) * 0.1f };
                light.Frame(changed: true);
                var waiting = Waiting(light);
                since = waiting.ToDictionary(e => e, e => since.GetValueOrDefault(e) + 1);
                (longest, most) = (Math.Max(longest, since.Values.DefaultIfEmpty().Max()), Math.Max(most, waiting.Count));
            }
            var to = first with { Lamp = light.Lamps[0] };
            moving.Add(Mean(light, to));
            var (frames, rays) = Rested(light);
            stands.Add(Mean(light, to));
            fresh.Add(Mean(AtRest(to, filled, draw, settings: wide), to));
            output.WriteLine($"The lamp moves in 200 frames, run {draw}: {moving[^1]:g4} in the last of them, {stands[^1]:g4} at rest after {frames} frames and {rays} rays more, {fresh[^1]:g4} begun after, {most} ends wait at most and one waits {longest} frames");
            Assert.InRange(longest, 1, 40);
        }
        var (last, rest) = (moving.Average() / fresh.Average(), stands.Average() / fresh.Average());
        output.WriteLine($"The lamp moves in 200 frames, the mean of {moving.Count} runs {last:f3} in the last of them and {rest:f3} at rest of a light begun after");
        Assert.InRange(last, 0.9f, 1.17f);
        Assert.InRange(rest, 0.87f, 1.16f);
    }

    [CpuKernelFact]
    public void A_Change_No_Ray_Meets_Sends_None_And_Keeps_The_Light_To_The_Bit()
    {
        var scene = Closed(Bright);
        var light = AtRest(scene, Filled(scene, wide: true), 0);
        var rests = light.Image.ToArray();
        light.Changes.Add(Off + new Vector3(40, 0, 0), Off + new Vector3(41, 2, 1));
        for (int frame = 0; frame < 30; frame++)
        {
            light.Frame();
            Assert.Equal(0u, Rays(light));
            Assert.Equal(rests, light.Image);
        }
    }

    // -- The turns

    private static readonly VoxelStoreShape Store = new() { Levels = 3, Side = 256, Finest = 0.25f };

    private static VoxelLightTurn? Next(VoxelLightChanges changes, Vector3? sun = null, params Vector3?[] lamps) =>
        changes.Next([new(-32), new(-64), new(-128)], sun, [.. lamps.Select(place => place is { } at ? new VoxelLamp(at, new(1)) : (VoxelLamp?)null)]);

    [Fact]
    public void What_Changes_Takes_A_Turn_Of_Four_Frames_And_What_Comes_Meanwhile_The_Next()
    {
        var changes = new VoxelLightChanges(Store);
        Assert.Null(Next(changes, Vector3.UnitY, Vector3.Zero));
        changes.Add(new(1), new(0));
        for (int part = 0; part < 8; part++)
        {
            if (part == 1)
                changes.Add(new(40), new(41));
            var next = Next(changes, Vector3.UnitY, Vector3.Zero);
            Assert.NotNull(next);
            var turn = next.Value;
            Assert.Equal((part % 4, false, false, part < 4), (turn.Part, turn.Sun, turn.Lamps, turn.Opens));
            // Within the finest level a cell of the second is the margin and beyond it one of the
            // third.
            Assert.Equal([part < 4 ? new VoxelLightBox(new(0), new(1), 0.5f) : new(new(40), new(41), 1)], turn.Boxes);
        }
        Assert.Null(Next(changes, Vector3.UnitY, Vector3.Zero));
        changes.Add(new(0), new(1));
        Assert.True(Next(changes, Vector3.UnitY, Vector3.Zero)?.Opens);
    }

    [Fact]
    public void Past_Eight_Boxes_The_Two_That_Lie_Best_Together_Are_One()
    {
        var changes = new VoxelLightChanges(Store);
        for (int box = 0; box < 8; box++)
            changes.Add(new(4 * box, 0, 0), new(4 * box + 1, 1, 1));
        changes.Add(new(9, 0, 0), new(10, 1, 1));
        var boxes = Next(changes)!.Value.Boxes;
        Assert.Equal(VoxelLightChanges.MostBoxes, boxes.Count);
        Assert.Contains(boxes, box => (box.Low, box.High) == (new Vector3(8, 0, 0), new Vector3(10, 1, 1)));
    }

    [Fact]
    public void A_Store_Of_More_Levels_Than_A_Key_Holds_Is_Refused()
    {
        _ = new VoxelLightChanges(new VoxelStoreShape { Levels = VoxelLightShape.MostLevels });
        var refused = Assert.Throws<ArgumentException>(() => new VoxelLightChanges(new VoxelStoreShape { Levels = VoxelLightShape.MostLevels + 1 }));
        Assert.Contains("7 levels at most and not 8", refused.Message);
    }

    [Fact]
    public void A_Frame_Of_A_Turn_Allocates_Nothing()
    {
        var changes = new VoxelLightChanges(Store);
        Vector3[] corners = [new(-32), new(-64), new(-128)];
        var lamps = new VoxelLamp?[1];
        var table = new byte[VoxelLightShape.LampBytes];
        var steps = new List<VoxelLightStep>();
        var shape = new VoxelLightShape();
        long before = 0;
        for (int frame = 0; frame < 96; frame++)
        {
            // The first turns grow what is kept.
            if (frame == 32)
                before = GC.GetAllocatedBytesForCurrentThread();
            for (int box = 0; box < 3; box++)
                changes.Add(new(4 * box + frame), new(4 * box + frame + 1));
            lamps[0] = new(new(frame), new(1));
            shape.Steps(steps, 1280, 720, changes.Next(corners, Vector3.UnitY, lamps));
            changes.WriteLamps(table);
        }
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    private static uint Bits(VoxelLightChanges changes, int bit, bool sun)
    {
        var table = new float[VoxelLightShape.LampBytes / 4];
        changes.WriteLamps(System.Runtime.InteropServices.MemoryMarshal.AsBytes(table.AsSpan()));
        return (uint)Enumerable.Range(0, 4).Sum(l => ((int)table[8 * l + 7] & bit) != 0 ? 1 << l : 0) | (sun ? 1u << 4 : 0);
    }

    [Fact]
    public void A_Light_Is_Asked_Again_Once_It_Went_Its_Step_Or_Came_Back()
    {
        var changes = new VoxelLightChanges(Store);
        Vector3 Sun(float degrees) => Vector3.Transform(Vector3.UnitY, Matrix4x4.CreateRotationX(degrees * MathF.PI / 180));
        (uint Moved, uint Back)? Lights(float degrees, params Vector3?[] lamps)
        {
            // A bit a lamp by its row's number and the sun's after them.
            var first = Next(changes, Sun(degrees), lamps) is { } turn ? (Bits(changes, 2, turn.Sun), Bits(changes, 4, turn.SunBack)) : ((uint, uint)?)null;
            while (first is not null && Next(changes, Sun(degrees), lamps) is not null)
            {
            }
            return first;
        }
        Assert.Null(Lights(0, new Vector3(1)));
        // Steps too small to be asked for add up.
        Assert.Null(Lights(0.3f, new Vector3(1.1f, 1, 1)));
        Assert.Equal((1u << 4, 0u), Lights(0.6f, new Vector3(1.2f, 1, 1)));
        Assert.Equal((1u, 0u), Lights(0.6f, new Vector3(1.3f, 1, 1)));
        Assert.Equal((2u, 0u), Lights(0.6f, new Vector3(1.3f, 1, 1), new Vector3(2)));
        // One that comes back to its place is told apart from one that comes back elsewhere.
        Assert.Null(Lights(0.6f, null, new Vector3(2)));
        Assert.Equal((0u, 1u), Lights(0.6f, new Vector3(1.3f, 1, 1), new Vector3(2)));
        Assert.Null(Lights(0.6f, null, new Vector3(2)));
        Assert.Equal((1u, 0u), Lights(0.6f, new Vector3(3), new Vector3(2)));
        // Where the store changed while it was gone all ends ask for it.
        Assert.Null(Lights(0.6f, null, new Vector3(2)));
        changes.Add(new(0), new(1));
        Assert.Equal((0u, 0u), Lights(0.6f, null, new Vector3(2)));
        Assert.Equal((1u, 0u), Lights(0.6f, new Vector3(3), new Vector3(2)));
        // So they do where it moved during a turn and was gone before the next one.
        changes.Add(new(0), new(1));
        Assert.NotNull(Next(changes, Sun(0.6f), new Vector3(3), new Vector3(2)));
        Assert.NotNull(Next(changes, Sun(0.6f), new Vector3(4), new Vector3(2)));
        Assert.Equal((0u, 0u), Lights(0.6f, null, new Vector3(2)));
        Assert.Equal((1u, 0u), Lights(0.6f, new Vector3(4), new Vector3(2)));
    }

    /// <summary>
    /// The cells weigh a lamp by the most it was taken for, so one that outgrows it by half counts
    /// as one that moved, and one that dims or stays below it does not.
    /// </summary>
    [Fact]
    public void A_Lamp_That_Outgrows_The_Most_It_Was_Taken_For_Is_Weighed_Anew()
    {
        var changes = new VoxelLightChanges(Store);
        var lamps = new VoxelLamp?[201];
        float[] Row(VoxelLamp? lamp, out bool turns)
        {
            lamps[200] = lamp;
            var turn = changes.Next([new(-32), new(-64), new(-128)], null, lamps);
            turns = turn is not null;
            Assert.Equal((turns, lamp is null ? 0 : 201), (turn?.Lamps ?? false, changes.LampCount));
            var table = new float[VoxelLightShape.LampBytes / 4];
            changes.WriteLamps(System.Runtime.InteropServices.MemoryMarshal.AsBytes(table.AsSpan()));
            while (turn is { Part: < 3 })
                turn = changes.Next([new(-32), new(-64), new(-128)], null, lamps);
            return table[1600..1608];
        }
        // Its place and the most, its light, and the bit that it stands with its size in 1/1024.
        var lamp = new VoxelLamp(new(1, 2, 3), new(0, 4, 1), 0.25f);
        Assert.Equal([1, 2, 3, 4, 0, 4, 1, 1 + 256 * 8], Row(lamp, out bool turns));
        Assert.False(turns);
        Assert.Equal([1, 2, 3, 4, 0, 0, 0, 1 + 256 * 8], Row(lamp with { Light = default }, out turns));
        Assert.False(turns);
        Assert.Equal([1, 2, 3, 4, 0, 6, 0, 1], Row(lamp with { Light = new(0, 6, 0), Size = 0 }, out turns));
        Assert.False(turns);
        Assert.Equal([1, 2, 3, 7, 0, 7, 0, 1 + 2], Row(lamp with { Light = new(0, 7, 0), Size = 0 }, out turns));
        Assert.True(turns);
        Assert.Equal(new float[8], Row(null, out turns));
        Assert.False(turns);
        Assert.Equal([1, 2, 3, 7, 0, 7, 0, 1 + 4], Row(lamp with { Light = new(0, 7, 0), Size = 0 }, out turns));
        Assert.True(turns);
        Assert.Throws<ArgumentException>(() => changes.Next([new(-32), new(-64), new(-128)], null, new VoxelLamp?[VoxelLightShape.Lamps + 1]));
    }

    // A sun alone goes over the ends, a lamp over the view's cells too, since these name lamps.
    [Fact]
    public void A_Frame_Without_A_Turn_Runs_No_Pass_More_And_Lights_Alone_Go_Over_What_Asks_Them()
    {
        var shape = new VoxelLightShape();
        var turn = new VoxelLightTurn(0, [], false, false, true, true, false);
        Assert.DoesNotContain(shape.Steps(1280, 720), step => step.Pass == VoxelLightPass.Renew);
        int[] Threads(VoxelLightTurn turn) => [.. Enumerable.Range(0, VoxelLightChanges.Frames).Select(part => 64 * shape.Steps(1280, 720, turn with { Part = part }).Where(step => step.Pass == VoxelLightPass.Renew).Sum(step => step.GroupsX))];
        Assert.Equal([shape.EndCells, 0, 0, 0], Threads(turn with { Sun = true, Lamps = false }));
        Assert.Equal([shape.EndCells, 0, shape.ViewCells / 2, shape.ViewCells / 2], Threads(turn));
        Assert.Equal([shape.EndCells, shape.EndCells, shape.ViewCells / 2, shape.ViewCells / 2], Threads(turn with { Boxes = [new(new(0), new(1), 1)] }));
        Assert.Equal(shape.Steps(1280, 720), shape.Steps(1280, 720, turn).Where(step => step.Pass != VoxelLightPass.Renew));
    }
}
