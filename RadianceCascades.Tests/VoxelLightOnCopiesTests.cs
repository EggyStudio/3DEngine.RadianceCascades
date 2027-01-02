using System.Numerics;
using Xunit;
using Xunit.Abstractions;
using static RadianceCascades.Tests.VoxelLightChangesTests;
using static RadianceCascades.Tests.VoxelLightTests;

namespace RadianceCascades.Tests;

/// <summary>
/// The light on what moves in the voxel store and the light it leaves on what stands still, held to
/// the same faces filled into the store and to a light that began after.
/// </summary>
public sealed class VoxelLightOnCopiesTests(ITestOutputHelper output)
{
    internal static VoxelScene Cube(float half) => new VoxelScene().Add(VoxelScene.Box(default, new(half), Quaternion.Identity, color: VoxelLightTests.Half));

    // The room of a lamp, looked at from a corner toward its middle.
    internal static readonly Scene room = Closed(VoxelLightTests.Half) with { Way = new(0.7f, -0.15f, 0.7f) };

    // Fills a thing into a light's store and stands a copy of it.
    internal static int Stand(VoxelLightOnCpu light, VoxelScene faces, Matrix4x4 world) => Stand(light, faces, [world])[0];

    // And as many of them as there are worlds.
    internal static int[] Stand(VoxelLightOnCpu light, VoxelScene faces, Matrix4x4[] worlds)
    {
        light.Copies ??= new(light.Store.Shape, new() { Copies = 64, Things = 4, Entries = 1024 });
        var places = faces.Triangles.SelectMany(t => new[] { t.A, t.B, t.C }).ToList();
        int thing = light.Copies.AddThing(places.Aggregate(Vector3.Min), places.Aggregate(Vector3.Max))!.Value;
        var batch = new VoxelBatch(light.Store.Shape, things: true);
        var (first, count) = light.Copies.Fill(batch, thing);
        for (int row = first; row < first + count; row++)
            faces.AddTo(batch, row);
        Assert.Empty(VoxelBatch.Refused(light.Store.Fill(batch, faces)));
        return [.. worlds.Select(world => light.Copies.AddCopy(thing, world)!.Value)];
    }

    internal static Matrix4x4 At(Vector3 place, float turned = 0) => Matrix4x4.CreateRotationY(turned) * Matrix4x4.CreateRotationX(0.4f * turned) * Matrix4x4.CreateTranslation(Off + place);

    // A store of its own for a light whose things a test fills.
    internal static VoxelLightOnCpu Alone(Scene scene, uint draw, bool pixelLamps = false) => Lit(scene, Filled(scene, wide: true), draw, settings: Coarse with { JumpFrames = 8 }, shrink: 2, pixelLamps: pixelLamps);

    // The mean light of the pixels that show a copy, or a place within a box about it, and of the
    // others.
    private static (float On, float Off) Means(VoxelLightOnCpu light, Func<int, int, Vector3, bool> on)
    {
        var (sums, counts) = (new double[2], new int[2]);
        for (int y = 0; y < light.Height; y++)
            for (int x = 0; x < light.Width; x++)
                if (light.Place(x, y) is { } place)
                {
                    int part = on(x, y, place) ? 0 : 1;
                    sums[part] += light.Read(x, y).Y;
                    counts[part]++;
                }
        Assert.True(counts[0] > 100, $"{counts[0]} pixels show it");
        return ((float)(sums[0] / counts[0]), (float)(sums[1] / counts[1]));
    }

    [CpuKernelFact]
    public void A_Cube_That_Stands_As_A_Copy_Has_The_Light_Of_A_Still_One()
    {
        var (half, world) = (0.8f, At(new(-0.4f, 1.2f, 0.3f), 2.2f));
        Matrix4x4.Invert(world, out var inward);
        bool On(Vector3 place) => Vector3.Abs(Vector3.Transform(place, inward)) is var p && MathF.Max(p.X, MathF.Max(p.Y, p.Z)) < half + 0.13f;
        var still = room with { Triangles = new VoxelScene().Add(room.Triangles.Triangles).Add(Cube(half).Triangles.Select(t => t with { A = Vector3.Transform(t.A, world), B = Vector3.Transform(t.B, world), C = Vector3.Transform(t.C, world) })) };
        var stands = Filled(still, wide: true);
        var (on, off, apart) = (new List<float>(), new List<float>(), new List<float>());
        foreach (var (draw, _) in Runs)
        {
            var light = Alone(room, draw);
            Stand(light, Cube(half), world);
            light.Look(room.Eye, room.Way);
            var (frames, rays) = Rested(light);
            var other = AtRest(still, stands, draw);
            var (a, b) = (Means(light, (x, y, p) => light.Copy(x, y) != 0), Means(other, (x, y, p) => On(p)));
            var (far, pixels) = (0.0, 0);
            for (int y = 0; y < light.Height; y++)
                for (int x = 0; x < light.Width; x++)
                    if (light.Copy(x, y) != 0 && other.Place(x, y) is { } place && On(place))
                        (far, pixels) = (far + MathF.Abs(light.Read(x, y).Y - other.Read(x, y).Y), pixels + 1);
            apart.Add((float)(far / pixels) / b.On);
            on.Add(a.On / b.On);
            off.Add(a.Off / b.Off);
            output.WriteLine($"A cube as a copy, run {draw}: {a.On:g4} on it and {a.Off:g4} about it after {frames} frames and {rays} rays, {b.On:g4} and {b.Off:g4} of the still one, a pixel of it {apart[^1]:f3} apart");
        }
        output.WriteLine($"A cube as a copy, the mean of {on.Count} runs {on.Average():f3} of the still one's light on it and {off.Average():f3} about it");
        Assert.InRange(on.Average(), 0.96f, 1.06f);
        Assert.InRange(off.Average(), 0.95f, 1.02f);
    }

    [CpuKernelFact]
    public void A_Cube_That_Crossed_A_Room_And_Left_Leaves_Its_Light_Behind_Nowhere()
    {
        var shares = new List<float>();
        foreach (var (draw, _) in Runs)
        {
            var light = Alone(room, draw);
            Rested(light);
            float before = Mean(light, room);
            Matrix4x4 On(int frame) => At(new(-2 + 0.16f * frame, 1.3f, -1 + 0.08f * frame), 0.1f * frame);
            int copy = Stand(light, Cube(0.6f), On(0));
            long rays = 0;
            for (int frame = 0; frame < 25; frame++)
            {
                light.Copies!.MoveCopy(copy, On(frame));
                light.Look(room.Eye, room.Way);
                light.Frame();
                rays += Rays(light);
            }
            float with = Mean(light, room);
            light.Copies!.RemoveCopy(copy);
            light.Look(room.Eye, room.Way);
            var after = new List<string>();
            for (int frame = 1; frame <= 32; frame++)
            {
                light.Frame();
                if ((frame & frame - 1) == 0)
                    after.Add($"{Mean(light, room) / before:f3} {frame}");
            }
            var (frames, more) = Rested(light);
            float left = Mean(light, room);
            var (wrong, all) = Again(light);
            output.WriteLine($"A cube crosses, run {draw}: {before:g4} before, {with:g4} in its last frame after {rays} rays, the share of before {string.Join(", ", after)} frames after it left, {left:g4} at rest after {frames + 32} frames and {more} rays more, {wrong} of {all} links wrong");
            Assert.Equal(0, wrong);
            // No cell of the copy stays.
            Assert.DoesNotContain(Enumerable.Range(0, light.Shape.ViewCells), n => (light.Cells[VoxelLightShape.CellUints * n + 3] >> 24 & 1) != 0 && (light.Cells[VoxelLightShape.CellUints * n + 1] >> 25 & 7) == 7);
            shares.Add(left / before);
        }
        output.WriteLine($"A cube crosses, the mean of {shares.Count} runs {shares.Average():f3} of the light before it came");
        Assert.InRange(shares.Average(), 0.88f, 1.1f);
    }

    [CpuKernelFact]
    public void A_Door_That_Slides_Shut_As_A_Copy_Lets_No_Light_Stay()
    {
        var scene = Rooms(true);
        var (low, high) = Leaf;
        var shares = new List<float>();
        foreach (var (draw, _) in Runs)
        {
            var light = Alone(scene, draw);
            Rested(light);
            float before = Mean(light, scene);
            // It comes down out of the wall above the doorway, in every second run as a thing of
            // twice the size that stands at half of it.
            float size = 1 + draw % 2;
            var leaf = new VoxelScene().Add(VoxelScene.Box(default, size * (high - low) / 2, Quaternion.Identity, color: VoxelLightTests.Half));
            Matrix4x4 On(int frame) => Matrix4x4.CreateScale(1 / size) * Matrix4x4.CreateTranslation((low + high) / 2 + new Vector3(0, 1.7f * (1 - frame / 20f), 0));
            int copy = Stand(light, leaf, On(0));
            for (int frame = 0; frame <= 20; frame++)
            {
                light.Copies!.MoveCopy(copy, On(frame));
                light.Look(scene.Eye, scene.Way);
                light.Frame();
            }
            var (frames, rays) = Rested(light);
            float left = Mean(light, scene);
            var (wrong, all) = Again(light);
            output.WriteLine($"A copy shuts the doorway, run {draw}: {before:g4} before and {left:g4} after {frames} frames and {rays} rays more, {wrong} of {all} links wrong");
            Assert.Equal(0, wrong);
            shares.Add(left / before);
        }
        Assert.InRange(shares.Average(), 0, 0.045f);
    }

    [CpuKernelFact]
    public void A_Cube_That_Turns_Has_The_Light_Of_One_That_Stood()
    {
        var (on, off, rest, sent) = (new List<float>(), new List<float>(), new List<float>(), new List<float>());
        var place = new Vector3(-0.4f, 1.2f, 0.3f);
        foreach (var (draw, _) in Runs)
        {
            var light = Alone(room, draw);
            int copy = Stand(light, Cube(0.8f), At(place));
            light.Look(room.Eye, room.Way);
            Rested(light);
            float turned = 0;
            var (a, frames) = ((On: 0f, Off: 0f), 24);
            for (int frame = 0; frame < frames; frame++)
            {
                light.Copies!.MoveCopy(copy, At(place, turned += 0.015f));
                light.Look(room.Eye, room.Way);
                light.Frame();
                if (frame < frames - 8)
                    continue;
                var now = Means(light, (x, y, p) => light.Copy(x, y) != 0);
                a = (a.On + now.On / 8, a.Off + now.Off / 8);
                sent.Add(Rays(light));
            }
            Rested(light);
            var c = Means(light, (x, y, p) => light.Copy(x, y) != 0);
            var (wrong, all) = Again(light);
            var fresh = Alone(room, draw);
            Stand(fresh, Cube(0.8f), At(place, turned));
            fresh.Look(room.Eye, room.Way);
            Rested(fresh);
            var b = Means(fresh, (x, y, p) => fresh.Copy(x, y) != 0);
            output.WriteLine($"A cube turns, run {draw}: {a.On:g4} on it and {a.Off:g4} about it over its last 8 frames, {c.On:g4} and {c.Off:g4} once it rests, {b.On:g4} and {b.Off:g4} begun after, {wrong} of {all} links wrong");
            Assert.Equal(0, wrong);
            on.Add(a.On / b.On);
            off.Add(a.Off / b.Off);
            rest.Add(c.On / b.On);
        }
        output.WriteLine($"A cube turns, the mean of {on.Count} runs {on.Average():f3} on it and {off.Average():f3} about it of a light begun after, {rest.Average():f3} on it at rest, by {sent.Average():f0} rays a frame");
        Assert.InRange(on.Average(), 0.95f, 1.15f);
        Assert.InRange(off.Average(), 0.92f, 1.07f);
        Assert.InRange(rest.Average(), 0.93f, 1.08f);
        // New cells send their first links beside the rays of what waits, and what waits does not
        // take all of its rays in each frame.
        Assert.InRange(sent.Average(), 0, Coarse.MovingRays);
    }

    // A far link leads to an end many times as wide as the cube, whose square reaches past its
    // face. The plane of a side comes to 5 mm of a lamp beside the cube, stands there while the
    // ends ask, and turns on. The lamp gives the cube's ends no more than it may give the cube's
    // nearest corner, whether they name it or have it drawn among others.
    [CpuKernelTheory]
    [InlineData(1)]
    [InlineData(5)]
    public void A_Cube_Whose_Side_Turns_Past_Lamps_Has_No_More_Light_Than_They_Give(int many)
    {
        const int Stands = 6, Swing = 17, Swings = 4;
        const float Half = 0.5f;
        var lamp = room.Lamp!.Value;
        Vector3 beside = new(Half + 0.005f, Half + 0.2f, Half + 0.4f);
        Matrix4x4 Pose(int frame) => Matrix4x4.CreateRotationY(-Math.Max(frame % Swing - Stands, 0) * MathF.PI / 90) * Matrix4x4.CreateTranslation(lamp.Place - beside);
        float most = many * Most(lamp, (beside - new Vector3(Half)).Length());
        foreach (var (draw, order) in Runs)
        {
            var light = Alone(room, draw);
            for (int l = 1; l < many; l++)
                light.Lamps.Add(lamp with { Place = lamp.Place + new Vector3(0, 0.12f, 0.1f) * l });
            int copy = Stand(light, Cube(Half), Pose(0));
            Rested(light);
            var (brightest, at) = (0f, 0);
            for (int frame = 1; frame < Swing * Swings; frame++)
            {
                light.Copies!.MoveCopy(copy, Pose(frame));
                light.Look(room.Eye, room.Way);
                light.Frame(order: order);
                (brightest, at) = Brightest(light) is var now && now > brightest ? (now, frame) : (brightest, at);
            }
            output.WriteLine($"A cube whose side turns past lamps, {many} of them, run {draw}: the brightest end {brightest:g4} in frame {at}, where they give no face over {most:g4}");
            Assert.InRange(brightest, 0, 2 * most);
        }
    }

    // Among 49 lamps nearly each cell has one whose way the cube comes through, so what the cells
    // ask of the lamps takes more rays than a frame has, and each turn marks all links of the
    // cube's own cells. Neither may keep the other back or the links of the street, so the light on
    // the cube follows it, and what the street waited for early in the turning is sent while it
    // still turns.
    [CpuKernelFact]
    public void A_Cube_That_Turns_Among_Many_Lamps_Keeps_No_Link_Waiting()
    {
        const int Frames = 48, After = 16, Early = 8;
        var scene = Street(false);
        var filled = Filled(scene);
        Vector3 place = scene.Eye + 5 * Vector3.Normalize(new(scene.Way.X, 0, scene.Way.Z));
        Matrix4x4 Pose(int frame) => Matrix4x4.CreateRotationY(frame * MathF.PI / 90) * Matrix4x4.CreateTranslation(place);
        var (moving, stood, waited) = (new List<float>(), new List<float>(), new List<float>());
        foreach (var (draw, order) in Runs)
        {
            var light = new VoxelLightOnCpu(filled.Store, filled.Levels, new() { ViewCells = 4_096, EndCells = 16_384 }, 96, 54)
                { PixelLamps = true, Draw = draw, Settings = new() { CellPixels = 40, MovingRays = 512, JumpAsks = 512, JumpFrames = 64 } };
            light.Lamps.AddRange(scene.Lamps.Select(l => (VoxelLightOnCpu.Lamp?)l));
            int copy = Stand(light, Cube(0.5f), Pose(0));
            light.Look(scene.Eye, scene.Way);
            Rested(light);
            // The links that waited in the first frames, and those of them that wait ever since.
            var (early, still) = (new Dictionary<(uint, uint), ulong>(), new Dictionary<(uint, uint), ulong>());
            for (int frame = 1; frame <= Frames; frame++)
            {
                light.Copies!.MoveCopy(copy, Pose(frame));
                light.Look(scene.Eye, scene.Way);
                light.Frame(order: order);
                var waits = StreetWaits(light);
                if (frame > Early)
                    still = still.Where(s => waits.ContainsKey(s.Key)).ToDictionary(s => s.Key, s => s.Value & waits[s.Key]);
                else
                    foreach (var (key, marks) in still = waits)
                        early[key] = early.GetValueOrDefault(key) | marks;
            }
            int many = early.Values.Sum(BitOperations.PopCount);
            waited.Add(still.Values.Sum(BitOperations.PopCount) / (float)Math.Max(many, 1));
            float[] Shown() => [.. Enumerable.Range(0, light.Width * light.Height).Select(i => light.Read(i % light.Width, i / light.Width).Y + light.ReadLamps(i % light.Width, i / light.Width).Y)];
            var turning = Shown();
            for (int frame = 0; frame < After; frame++)
                light.Frame(order: order);
            var after = Shown();
            // The street asks for some 100 frames more, and the cube's own light rests long before.
            for (int frame = 0; frame < Frames; frame++)
                light.Frame(order: order);
            var rest = Shown();
            // In squares of 4 pixels, so what a pixel's own noise adds stays small.
            var squares = Enumerable.Range(0, rest.Length).Where(i => light.Copy(i % light.Width, i / light.Width) != 0).GroupBy(i => (i % light.Width / 4, i / light.Width / 4)).ToList();
            float Apart(float[] shown) => squares.Sum(g => MathF.Abs(g.Sum(i => shown[i] - rest[i]))) / squares.Sum(g => g.Sum(i => rest[i]));
            moving.Add(Apart(turning));
            stood.Add(Apart(after));
            output.WriteLine($"A cube that turns among {light.Lamps.Count} lamps, run {draw}: the light on its {squares.Sum(g => g.Count())} pixels {moving[^1]:f3} off that at rest, {stood[^1]:f3} once it stood for {After} frames, {waited[^1]:f3} of the {many} links of the street that waited by frame {Early} wait ever since");
        }
        output.WriteLine($"A cube that turns among many lamps, the mean of {moving.Count} runs {moving.Average():f3} off and {stood.Average():f3} once it stood, {waited.Average():f3} of the links waited");
        Assert.InRange(moving.Average(), 0, 0.16f);
        Assert.InRange(stood.Average(), 0, 0.01f);
        Assert.InRange(waited.Average(), 0, 0.05f);
    }

    // A mover among many lamps leaves far more waiting than a frame has rays for. A frame beside it
    // sends as many as it is given and no more. The cells of the copy have their share first, then
    // what the lights are asked beside it and then the links there, and each has what those before
    // it leave. The cells go round, so where the rays do for all of them no names wait for long.
    // An ask is given a ray from each of its four places to each lamp it goes to, and sends none
    // from a place that is out of sight or that the lamp lies behind.
    // The cells of the copy take their lamps in each turn and wait for no ray, so once the cube
    // stands as it stood they show the light they had.
    [CpuKernelTheory]
    [InlineData(0.9f, 130)]
    [InlineData(0.15f, 4)]
    public void A_Mover_Takes_The_Rays_It_Is_Given(float half, int many)
    {
        const int Frames = 45, Rays = 4_096;
        const uint Names = 2 | 4 | 16 | 32 | 64;
        var scene = Street(false);
        var filled = Filled(scene);
        var light = new VoxelLightOnCpu(filled.Store, filled.Levels, new() { ViewCells = 8_192, EndCells = 16_384, Rays = Rays }, 160, 90)
            { PixelLamps = true, Settings = new() { CellPixels = 8, MovingRays = Rays } };
        VoxelLightOnMoversTests.Strew(light, scene, many);
        Vector3 place = scene.Eye + 4.5f * Vector3.Normalize(new(scene.Way.X, 0, scene.Way.Z));
        Matrix4x4 Pose(int frame) => Matrix4x4.CreateRotationY(frame * MathF.PI / 90) * Matrix4x4.CreateTranslation(place);
        int copy = Stand(light, Cube(half), Pose(0)), view = light.Shape.ViewCells, waitsAt = 68 * view + 16 * light.Shape.EndCells;
        light.Look(scene.Eye, scene.Way);
        Rested(light);
        float On() => Enumerable.Range(0, light.Width * light.Height).Where(i => light.Copy(i % light.Width, i / light.Width) != 0).Sum(i => light.ReadLamps(i % light.Width, i / light.Width).Y);
        float had = On();
        var (ages, old) = (new int[view + light.Shape.EndCells], new List<int>());
        var keys = new (uint, uint)[ages.Length];
        var (sent, given, wanted, links, cells) = (new List<float>(), new List<float>(), new List<float>(), new List<float>(), new List<float>());
        var stood = light.Outward(copy);
        for (int frame = 1; frame <= Frames; frame++)
        {
            light.Copies!.MoveCopy(copy, Pose(frame));
            light.Look(scene.Eye, scene.Way);
            light.Frame();
            var stands = light.Outward(copy);
            Assert.False(stood.SequenceEqual(stands), "The copy stands still in the light's passes.");
            stood = stands;
            sent.Add(light.Walked[(int)VoxelLightPass.Cast]);
            given.Add(light.Lists[29] + light.Lists[31] + 2 * light.Lists[348]);
            wanted.Add(Math.Min(light.Lists[181], Rays));
            links.Add(light.Lists[29]);
            cells.Add(Enumerable.Range(0, ages.Length).Count(n => (light.Cells[8 * n + 3] >> 24 & 1) != 0 && (light.Cells[8 * n + 1] >> 25 & 7) == 7));
            uint clock = Enumerable.Range(0, view).Where(n => (light.Cells[8 * n + 3] & 3 << 23) == 1 << 24).Max(n => light.Cells[8 * n + 4]);
            for (int n = 0; n < ages.Length; n++)
            {
                // A view's cell no pixel reads and an end no link finds send nothing, and a
                // view's cell on the cube waits throughout.
                bool sends = (light.Cells[8 * n + 3] >> 24 & 1) != 0 && (n < view ? (light.Cells[8 * n + 1] >> 25 & 7) != 7 && ((light.Cells[8 * n + 3] >> 23 & 1) != 0 || light.Cells[8 * n + 4] + 2 >= clock) : (light.Cells[8 * n + 4] & 255) < 3);
                bool waits = ((n < view ? light.Cells[8 * n + 5] >> 20 : light.Links[waitsAt + 2 * (n - view) + 1]) & Names) != 0;
                var key = (light.Cells[8 * n], light.Cells[8 * n + 1]);
                ages[n] = sends && waits ? key == keys[n] ? ages[n] + 1 : 1 : 0;
                keys[n] = key;
                if (ages[n] != 0 && frame > Frames / 2)
                    old.Add(ages[n]);
            }
        }
        old.Sort();
        output.WriteLine($"A cube {2 * half} wide that turns among {many} lamps, {cells.Average():f0} cells on it: {given.Average():f0} rays a frame are given of {wanted.Average():f0} it may send, {given.Max():f0} at most, {sent.Average():f0} are sent, {links.Average():f0} of them links. Names wait for {(old.Count > 0 ? $"{old[old.Count * 9 / 10]} frames in 9 of 10 cells and {old[^1]}" : "none")} at most. The cube shows {On() / had:f3} of the lamps' light it had");
        Assert.InRange(On() / had, 0.95f, 1.05f);
        Assert.InRange(given.Max(), 0, Rays);
        Assert.InRange(given.Average() / wanted.Average(), 0.97f, 1.02f);
        Assert.InRange(sent.Average() / given.Average(), 0.75f, 1);
        if (many < 10)
            Assert.InRange(old[old.Count * 9 / 10], 0, 25);
    }

    // An ask of the lamps goes over some frames while a cube turns, and a turn may mark its cell
    // again before it is through. The ask goes on where it was, so one whose cell is marked in
    // every frame ends as soon as one beside a turn's own marks. A thread sends one ray at most.
    [CpuKernelFact]
    public void An_Ask_Goes_On_While_Its_Cell_Is_Marked_Again()
    {
        const int Frames = 40;
        var scene = VoxelLightChangesTests.Crowded(Rooms(true));
        Matrix4x4 Pose(int frame) => Matrix4x4.CreateRotationY(frame * MathF.PI / 90) * Matrix4x4.CreateTranslation(Off + new Vector3(2.2f, 0.9f, 0.6f));
        // The frames an ask is under way after its first, their mean and the most of them.
        (double Mean, int Most) Under(bool marked)
        {
            var light = Lit(scene, Filled(scene), settings: Coarse, shrink: 2, pixelLamps: true);
            int copy = Stand(light, Cube(0.4f), Pose(0)), view = light.Shape.ViewCells, cells = view + light.Shape.EndCells;
            int waitsAt = 64 * view + 16 * light.Shape.EndCells + 4 * view, askedAt = waitsAt + 2 * light.Shape.EndCells;
            light.Look(scene.Eye, scene.Way);
            Rested(light);
            var (under, took) = (new int[cells], new List<int>());
            for (int frame = 1; frame <= Frames; frame++)
            {
                light.Copies!.MoveCopy(copy, Pose(frame));
                light.Look(scene.Eye, scene.Way);
                light.Frame();
                Assert.True(light.Walked[(int)VoxelLightPass.Cast] <= light.Lists[29] + light.Lists[31] + 2 * light.Lists[348], "A thread sent more than one ray.");
                // A view's cell no pixel reads and an end no link finds send nothing.
                uint clock = Enumerable.Range(0, view).Where(n => (light.Cells[8 * n + 3] & 3 << 23) == 1 << 24).Max(n => light.Cells[8 * n + 4]);
                bool Sends(int n) => (light.Cells[8 * n + 3] >> 24 & 1) != 0 && (n < view ? (light.Cells[8 * n + 3] >> 23 & 1) != 0 || light.Cells[8 * n + 4] + 2 >= clock : (light.Cells[8 * n + 4] & 255) < 3);
                for (int n = 0; n < cells; n++)
                {
                    if (!Sends(n))
                    {
                        under[n] = 0;
                        continue;
                    }
                    uint left = n < view ? light.Links[askedAt + 2 * n + 1] >> 24 : light.Links[waitsAt + 2 * (n - view) + 1] >> 16 & 255;
                    if (left != 0)
                        under[n]++;
                    else if (under[n] != 0)
                    {
                        took.Add(under[n]);
                        under[n] = 0;
                    }
                    if (left != 0 && marked && n < view)
                        light.Cells[8 * n + 5] |= 254u << 20;
                    else if (left != 0 && marked)
                        light.Links[waitsAt + 2 * (n - view) + 1] |= 31;
                }
            }
            took.AddRange(under.Where(u => u != 0));
            return (took.Average(), took.Max());
        }
        var (once, always) = (Under(false), Under(true));
        output.WriteLine($"An ask is under way for {once.Mean:f2} frames after its first in the mean and {once.Most} at most, and {always.Mean:f2} and {always.Most} where its cell is marked in every frame");
        Assert.InRange(always.Mean, 0, 1.5 * once.Mean);
        Assert.InRange(always.Most, 1, 20);
    }

    // The links a pixel's cells off the copies wait for in either list, by the cell's key.
    private static Dictionary<(uint, uint), ulong> StreetWaits(VoxelLightOnCpu light)
    {
        var waits = new Dictionary<(uint, uint), ulong>();
        int cells = light.Shape.ViewCells, marks = 64 * cells + 16 * light.Shape.EndCells;
        for (int n = 0; n < cells; n++)
        {
            bool alive = (light.Cells[8 * n + 3] >> 24 & 1) != 0, onCopy = (light.Cells[8 * n + 1] >> 25 & 7) == 7;
            ulong all = light.Links[marks + 4 * n] | light.Links[marks + 4 * n + 2] | (ulong)(light.Links[marks + 4 * n + 1] | light.Links[marks + 4 * n + 3]) << 32;
            if (alive && !onCopy && all != 0)
                waits[(light.Cells[8 * n], light.Cells[8 * n + 1])] = all;
        }
        return waits;
    }

    [CpuKernelFact]
    public void A_Copy_No_Ray_Meets_Leaves_The_Light_As_It_Is_To_The_Bit()
    {
        VoxelLightOnCpu Light(bool copy)
        {
            var light = Lit(room, Filled(room, wide: true), renews: false, settings: Coarse, shrink: 2);
            if (copy)
                Stand(light, Cube(0.8f), At(new(30, 0, 0)));
            light.Look(room.Eye, room.Way);
            Settle(light);
            return light;
        }
        var (with, without) = (Light(true), Light(false));
        Assert.Equal(without.Image, with.Image);
    }
}
