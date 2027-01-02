using System.Numerics;
using Xunit;
using Xunit.Abstractions;
using static RadianceCascades.Tests.VoxelLightChangesTests;
using static RadianceCascades.Tests.VoxelLightOnCopiesTests;
using static RadianceCascades.Tests.VoxelLightTests;

namespace RadianceCascades.Tests;

/// <summary>
/// The light the lamps give a pixel themselves, held to a ray from the pixel to each lamp through
/// the store.
/// </summary>
public sealed class VoxelPixelLampsTests(ITestOutputHelper output)
{
    // A floor with walls 0.05 thick on it, one with a doorway, lamps before and behind them, seen
    // along the walls, so both feet of each are in the picture.
    private static Scene Screens()
    {
        var scene = new VoxelScene();
        void Box(float x0, float y0, float z0, float x1, float y1, float z1) =>
            scene.Add(VoxelScene.Box(Off + new Vector3(x0 + x1, y0 + y1, z0 + z1) / 2, new Vector3(x1 - x0, y1 - y0, z1 - z0) / 2, Quaternion.Identity, color: VoxelLightTests.Half));
        Box(-6, -0.05f, -6, 6, 0, 8);
        Box(-0.025f, 0, -2, 0.025f, 3, 0.4f);
        Box(-0.025f, 0, 1.3f, 0.025f, 3, 6);
        Box(-0.025f, 2.1f, 0.4f, 0.025f, 3, 1.3f);
        VoxelLightOnCpu.Lamp At(float x, float y, float z, float light) => new(Off + new Vector3(x, y, z), new(light));
        return new(scene, Off + new Vector3(0.9f, 1.7f, -4.5f), new(-0.12f, -0.3f, 1))
        {
            Lamps = [At(-1.5f, 1.8f, -1, 12), At(-0.6f, 2.4f, 2.5f, 8), At(-2.5f, 1.2f, 1, 10), At(-1, 0.5f, 4, 6), At(-3, 2.6f, 5, 20), At(-0.4f, 1.5f, 0, 5), At(2.5f, 2.5f, 3, 6), At(1.2f, 0.8f, 5, 2)],
        };
    }

    // What the lamps that stand give each pixel, over pi, by a ray to each through the store from
    // the face the picture sees there.
    private static float[] Given(VoxelLightOnCpu light, Vector3 eye)
    {
        var pixels = Enumerable.Range(0, light.Width * light.Height).Where(i => light.Place(i % light.Width, i / light.Width) is not null).ToList();
        var sees = light.Store.Walk(light.Levels, [.. pixels.Select(i =>
        {
            var to = light.Place(i % light.Width, i / light.Width)!.Value - eye;
            return new VoxelStoreOnCpu.Ray(eye, Vector3.Normalize(to), to.Length() + 1);
        })]);
        var asks = new List<(int Pixel, float Gives, VoxelStoreOnCpu.Ray Ray)>();
        for (int k = 0; k < pixels.Count; k++)
            foreach (var lamp in light.Lamps)
            {
                if (lamp is not { } stands)
                    continue;
                var from = sees[k].Place + sees[k].Face * 1e-3f;
                var to = stands.Place - from;
                float far = to.Length(), along = Vector3.Dot(sees[k].Face, to) / far;
                if (along > 0)
                    asks.Add((pixels[k], along * stands.Light.Y / (MathF.PI * far * far), new(from, to / far, far - 1e-3f, sees[k].Face)));
            }
        var met = light.Store.Walk(light.Levels, [.. asks.Select(a => a.Ray)]);
        var given = new float[light.Width * light.Height];
        for (int k = 0; k < asks.Count; k++)
            given[asks[k].Pixel] += met[k].Kind == 0 ? asks[k].Gives : 0;
        return given;
    }

    private static float[] Shown(VoxelLightOnCpu light) => [.. Enumerable.Range(0, light.Width * light.Height).Select(i => light.ReadLamps(i % light.Width, i / light.Width).Y)];

    // The light shown over the light given, over the picture and in the squares of 20 pixels that
    // have a fifth of its mean light or more, and the share of it that lies where none is given.
    private static (float Mean, float Least, float Most, float Dark) Over(float[] shown, float[] given, int width)
    {
        float all = given.Sum();
        var squares = Enumerable.Range(0, given.Length).GroupBy(i => (i % width / 20, i / width / 20)).Where(s => s.Average(i => given[i]) > 0.2 * given.Average()).Select(s => s.Sum(i => shown[i]) / s.Sum(i => given[i])).ToList();
        return (shown.Sum() / all, squares.Min(), squares.Max(), Enumerable.Range(0, given.Length).Where(i => given[i] == 0).Sum(i => shown[i]) / all);
    }

    // Holds the mean of the runs. A bound lies four times the spread of a mean of two runs from
    // what 20 runs read, or farther.
    private void Holds(string name, IReadOnlyList<float> runs, float least, float most)
    {
        float mean = runs.Average();
        double spread = Math.Sqrt(runs.Sum(r => (r - mean) * (double)(r - mean)) / Math.Max(runs.Count - 1, 1));
        output.WriteLine($"{name}, the mean of {runs.Count} runs {mean:g4}, a run's spread {spread:g3}, {runs.Min():g4} to {runs.Max():g4}, held to {least} to {most}");
        Assert.InRange(mean, least, most);
    }

    // Each scene at rest. The street has as many lamps again behind the walls and under the floor,
    // the crowd 15 lamps in the far room, of which a doorway lets some by.
    [CpuKernelTheory]
    [InlineData("street", 0.99f, 0.96f, 0.002f)]
    [InlineData("rooms", 0.99f, 0.95f, 0.012f)]
    [InlineData("screens", 0.99f, 0.96f, 0.001f)]
    [InlineData("crowd", 0.97f, 0.89f, 0.001f)]
    public void A_Pixel_Has_The_Light_Of_The_Lamps_It_Sees(string which, float least, float leastSquare, float dark)
    {
        var scene = which switch { "street" => Street(true, houses: 2), "rooms" => Rooms(true), "crowd" => Crowded(Rooms(true)), _ => Screens() };
        var filled = Filled(scene);
        float[] given = [];
        var (runs, overs) = (new List<float[]>(), new List<(float Mean, float Least, float Most, float Dark)>());
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw, pixelLamps: true);
            Settle(light, order);
            given = given.Length == 0 ? Given(light, scene.Eye) : given;
            runs.Add(Shown(light));
            overs.Add(Over(runs[^1], given, light.Width));
            // At rest no pass sends a ray, to a lamp or elsewhere, and the picture stays.
            light.Frame(order: order);
            Assert.Equal(0u, light.Walked.Aggregate(0u, (a, b) => a + b));
            Assert.Equal(runs[^1], Shown(light));
        }
        float bright = 0.2f * given.Average();
        var spread = Enumerable.Range(0, given.Length).Where(i => given[i] > bright).Select(i =>
        {
            float mean = runs.Average(r => r[i]);
            return MathF.Sqrt(runs.Sum(r => (r[i] - mean) * (r[i] - mean)) / Math.Max(runs.Count - 1, 1)) / given[i];
        }).Order().ToList();
        output.WriteLine($"{which}: {spread.Count} pixels spread by {spread[spread.Count / 2]:p2} at the middle and {spread[spread.Count * 9 / 10]:p2} at nine tenths");
        Holds($"{which}, the picture over the store's", [.. overs.Select(o => o.Mean)], least, 1.01f);
        Holds($"{which}, its darkest square", [.. overs.Select(o => o.Least)], leastSquare, 1.01f);
        Holds($"{which}, its brightest square", [.. overs.Select(o => o.Most)], 0.99f, 1.05f);
        Holds($"{which}, the share where none is given", [.. overs.Select(o => o.Dark)], 0, dark);
        Assert.InRange(spread[spread.Count / 2], 0, 0.03f);
        Assert.InRange(spread[spread.Count * 9 / 10], 0, 0.08f);
    }

    // The inside of a house without a lamp, whose front the lamps of the street stand before. At an
    // edge a cell's way leans between two faces, so the plane its places lie in runs into a wall.
    // Where the walls stand on the grid says how deep, so the houses stand at four places of it.
    [CpuKernelFact]
    public void No_Lamp_Lights_A_Pixel_Through_A_Thin_Wall()
    {
        var (street, runs) = (Street(false, houses: 2), Runs.ToArray());
        var (means, mosts) = (new List<float>(), new List<float>());
        foreach (var by in (Vector3[])[default, new(0.068f, 0.116f, 0.164f), new(0.102f, 0.174f, 0.246f), new(0.187f, 0.069f, 0.201f)])
        {
            var scene = street with
            {
                Triangles = new VoxelScene().Add(street.Triangles.Triangles.Select(t => t with { A = t.A + by, B = t.B + by, C = t.C + by })),
                Lamps = [.. street.Lamps.Select(l => l with { Place = l.Place + by })],
                Eye = Off + by + new Vector3(-2.5f, 1.7f, 8), Way = new(0, -0.3f, -1),
            };
            var (draw, order) = runs[means.Count % runs.Length];
            var light = Lit(scene, Filled(scene), draw, pixelLamps: true);
            Settle(light, order);
            Assert.All(Given(light, scene.Eye), g => Assert.Equal(0, g));
            var shown = Shown(light);
            means.Add(shown.Average());
            mosts.Add(shown.Max());
        }
        Holds("the mean of a house without a lamp", means, 0, 1e-5f);
        Holds("its brightest pixel", mosts, 0, 0.001f);
    }

    [CpuKernelFact]
    public void A_Lamp_That_Goes_Takes_Its_Light_In_The_Same_Frame()
    {
        var scene = Street(true, houses: 2);
        var filled = Filled(scene);
        var (overs, rays) = (new List<float>(), 0L);
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw, settings: Coarse, shrink: 2, pixelLamps: true);
            Rested(light);
            foreach (int lamp in (int[])[1, 3])
            {
                light.Lamps[lamp] = null;
                light.Frame(changed: true, order);
                rays += Rays(light);
                overs.Add(Over(Shown(light), Given(light, scene.Eye), light.Width).Mean);
            }
        }
        Holds("the light of the lamps left, over the store's", overs, 0.98f, 1.01f);
        Assert.Equal(0, rays);
    }

    // What the lamps give eight and ten frames after a change and at rest, over what a light begun
    // after the change shows, in the two rooms with one lamp or 18. With 18 nearly each cell asks
    // again, some 140,000 rays, so these rooms have the 32,768 a frame sends by default. An ask
    // counts as all rays it sends, so no frame passes them.
    private static readonly VoxelLightShape Quick = Small with { Rays = 32_768, Asks = 32_768 };

    [CpuKernelTheory]
    [InlineData("the doorway opens")]
    [InlineData("the doorway opens to 18")]
    [InlineData("the lamp moves")]
    [InlineData("one of 18 moves")]
    [InlineData("one of 18 comes")]
    public void A_Change_Leaves_The_Lamps_Light_Of_One_Begun_After(string how)
    {
        var (opens, many) = (how.StartsWith("the doorway"), how.Contains("18"));
        Scene Of(Scene rooms) => many ? Crowded(rooms) : rooms;
        var (before, after) = (opens ? shut.Value : open.Value, Of(open.Value.Scene));
        if (!opens)
            after = many ? after with { Lamps = [.. after.Lamps.Select((l, i) => i == 4 ? Great : l)] } : after with { Lamp = Moved };
        var (soon, later, rested) = (new List<float>(), new List<float>(), new List<float>());
        uint most = 0;
        foreach (var (draw, _) in Runs)
        {
            var light = Lit(Of(before.Scene), before.Filled, draw, Quick, settings: Coarse, shrink: 2, pixelLamps: true);
            if (how.EndsWith("comes"))
                light.Lamps[4] = null;
            Rested(light);
            if (opens)
                Door(light, open.Value.Filled.Store, after);
            else
                light.Lamps[many ? 4 : 0] = many ? Great : Moved;
            float fresh = Shown(AtRest(after, open.Value.Filled, draw, Quick, pixelLamps: true)).Average();
            for (int frame = 1; frame <= 10; frame++)
            {
                light.Frame(changed: frame == 1);
                most = Math.Max(most, light.Walked[(int)VoxelLightPass.Cast]);
                if (frame is 8 or 10)
                    (frame == 8 ? soon : later).Add(Shown(light).Average() / fresh);
            }
            Rested(light);
            rested.Add(Shown(light).Average() / fresh);
        }
        output.WriteLine($"{how}, {most} rays in a frame at most");
        Holds($"{how}, in the eighth frame", soon, many ? 0.975f : 0.985f, 1.015f);
        Holds($"{how}, in the tenth frame", later, 0.985f, 1.015f);
        Holds($"{how}, at rest", rested, 0.985f, 1.015f);
        Assert.InRange(most, 1u, (uint)Quick.Rays);
    }

    [CpuKernelFact]
    public void A_Doorway_That_Shuts_Takes_The_Lamps_Light()
    {
        var light = AtRest(open.Value.Scene, open.Value.Filled, 0, pixelLamps: true);
        Assert.True(Shown(light).Average() > 0.01f);
        Door(light, shut.Value.Filled.Store, shut.Value.Scene);
        Rested(light, changed: true);
        Assert.All(Shown(light), s => Assert.Equal(0, s));
    }

    // An eye that jumps, then walks and turns. A cell asks its lamps from its own place in the
    // frame it is made in, so the light stands while the rest of its rays are sent. A cell's asks
    // count as their mean, so a frame's rays pass their bound of 16,384 by a sixteenth at most.
    [CpuKernelFact]
    public void A_New_Cell_Has_Its_Lamps_In_The_Frame_It_Is_Made_In()
    {
        var scene = Street(true, houses: 2);
        var filled = Filled(scene);
        var (jump, walk) = (new List<float>(), new List<float>());
        uint most = 0;
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw, pixelLamps: true);
            light.Frame(order: order);
            light.Frame(order: order);
            jump.Add(Over(Shown(light), Given(light, scene.Eye), light.Width).Mean);
            if (draw != 0)
                continue;
            Settle(light, order);
            for (int frame = 1; frame <= 16; frame++)
            {
                var eye = scene.Eye + 0.025f * frame * Vector3.UnitX;
                light.Look(eye, Vector3.Transform(scene.Way, Quaternion.CreateFromAxisAngle(Vector3.UnitY, 0.013f * frame)));
                light.Frame(order: order);
                most = Math.Max(most, light.Walked[(int)VoxelLightPass.Cast]);
                if (frame % 8 == 0)
                    walk.Add(Over(Shown(light), Given(light, eye), light.Width).Mean);
            }
        }
        output.WriteLine($"{most} rays in a frame of the walk at most");
        Holds("the second frame after a jump, over the store's", jump, 0.92f, 1.03f);
        Holds("a walk, over the store's", walk, 0.96f, 1.03f);
        Assert.InRange(most, 1u, 17_408u);
    }

    // An eye that walks until numbers of the cells it left are given out again, and then stands
    // still. What it sees is held by squares to a light begun where it stands, so a cell keeps its
    // lamps whatever is made on the numbers beside its own. Both are looked at once no cell has
    // asked and no ray has gone for some frames, since a cell takes its lamps with its rays alone.
    [CpuKernelFact]
    public void A_Cell_Keeps_Its_Lamps_While_Numbers_Are_Given_Out_Again()
    {
        var scene = Street(true, houses: 2);
        var filled = Filled(scene);
        var (all, least, most) = (new List<float>(), new List<float>(), new List<float>());
        foreach (var (draw, order) in Runs)
        {
            // The cell each number stands for, none where it is free.
            static (uint, uint, uint)[] Named(VoxelLightOnCpu light) =>
                [.. Enumerable.Range(0, light.Shape.ViewCells).Select(n => light.Cells.AsSpan(VoxelLightShape.CellUints * n, 4).ToArray()).Select(c => (c[3] >> 24 & 1) != 0 ? (c[0], c[1], c[2]) : default)];
            int Asked(VoxelLightOnCpu light)
            {
                int frames = 0;
                for (int still = 0; still < 6; frames++)
                {
                    light.Frame(order: order);
                    still = light.Lists[0] == 0 && Rays(light) == 0 ? still + 1 : 0;
                    Assert.True(frames < 160, "The light sends rays for 160 frames.");
                }
                return frames;
            }
            var light = Lit(scene, filled, draw, Small with { ViewCells = 3_072 }, settings: Coarse, shrink: 2, pixelLamps: true);
            for (int frame = 0; frame < 12; frame++)
                light.Frame(order: order);
            var before = Named(light);
            var (eye, way) = (scene.Eye, scene.Way);
            for (int frame = 1; frame <= 20; frame++)
            {
                eye += 0.18f * Vector3.UnitX;
                way = Vector3.Transform(scene.Way, Quaternion.CreateFromAxisAngle(Vector3.UnitY, 0.024f * frame));
                light.Look(eye, way);
                light.Frame(order: order);
            }
            int after = Asked(light);
            int again = before.Zip(Named(light)).Count(n => n.First != default && n.Second != default && n.First != n.Second);
            var fresh = Lit(scene with { Eye = eye, Way = way }, filled, draw, settings: Coarse, shrink: 2, pixelLamps: true);
            int begun = Asked(fresh);
            var over = Over(Shown(light), Shown(fresh), light.Width);
            output.WriteLine($"run {draw}: {over.Mean:g4}, its squares {over.Least:g4} to {over.Most:g4}, {again} numbers given out again, {after} frames after the walk and {begun} of a light begun there");
            Assert.True(again > 200, $"The walk gave out {again} numbers again.");
            all.Add(over.Mean);
            least.Add(over.Least);
            most.Add(over.Most);
        }
        Holds("the picture after a walk, over a light begun there", all, 0.99f, 1.01f);
        Holds("its darkest square", least, 0.97f, 1.01f);
        Holds("its brightest square", most, 0.99f, 1.02f);
    }

    // Pools so small that they give out their last numbers. The light's buffers have uints behind
    // them that no pass may write, which each frame of every row looks at.
    [CpuKernelFact]
    public void The_Last_Cell_Of_A_Pool_Writes_Nothing_Behind_It()
    {
        var light = Lit(open.Value.Scene, open.Value.Filled, 0, Small with { ViewCells = 256, EndCells = 256 }, pixelLamps: true);
        for (int frame = 0; frame < 16; frame++)
            light.Frame();
        output.WriteLine($"{light.Lists[9]} and {light.Lists[11]} of 256 numbers given out");
        Assert.Equal((256u, 256u), (light.Lists[9], light.Lists[11]));
    }

    // The two lamps that give a pixel the most, by a ray to each, and those the pixel names.
    [CpuKernelFact]
    public void A_Pixel_Names_The_Two_Lamps_That_Give_It_The_Most()
    {
        var scene = Screens();
        var filled = Filled(scene);
        List<float[]> each = [];
        var (first, both, lacks) = (new List<float>(), new List<float>(), new List<float>());
        foreach (var (draw, order) in Runs)
        {
            var light = Lit(scene, filled, draw, pixelLamps: true);
            Settle(light, order);
            if (each.Count == 0)
            {
                var stand = light.Lamps.ToList();
                for (int l = 0; l < stand.Count; l++)
                {
                    for (int m = 0; m < stand.Count; m++)
                        light.Lamps[m] = m == l ? stand[m] : null;
                    each.Add(Given(light, scene.Eye));
                }
            }
            var (all, one, two, off) = (0, 0, 0, 0f);
            for (int i = 0; i < each[0].Length; i++)
            {
                var brightest = Enumerable.Range(0, each.Count).OrderByDescending(l => each[l][i]).Take(2).ToList();
                if (each[brightest[1]][i] <= 0)
                    continue;
                all++;
                var (a, b) = light.Brightest(i % light.Width, i / light.Width);
                one += a.Lamp == brightest[0] ? 1 : 0;
                two += a.Lamp == brightest[0] && b.Lamp == brightest[1] || a.Lamp == brightest[1] && b.Lamp == brightest[0] ? 1 : 0;
                off += a.Lamp == brightest[0] ? 1 - a.Part : 0;
            }
            Assert.True(all > 5000, $"{all} pixels have two lamps");
            first.Add((float)one / all);
            both.Add((float)two / all);
            lacks.Add(off / one);
        }
        Holds("the pixels that name the brightest first", first, 0.975f, 1);
        Holds("the pixels that name both", both, 0.94f, 1);
        Holds("what the first one's part lacks", lacks, 0, 0.01f);
    }

    // A cube on a copy in a lamp's room, at rest and after it turned in place for 16 frames, held
    // to the same faces filled into the store.
    [CpuKernelFact]
    public void A_Copy_Has_The_Lamps_Light_Of_A_Still_Thing()
    {
        var world = At(new(-0.4f, 1.2f, 0.3f), 2.2f);
        VoxelScene.Triangle Moves(VoxelScene.Triangle t) => t with { A = Vector3.Transform(t.A, world), B = Vector3.Transform(t.B, world), C = Vector3.Transform(t.C, world) };
        var still = room with { Triangles = new VoxelScene().Add(room.Triangles.Triangles).Add(Cube(0.8f).Triangles.Select(Moves)) };
        var stands = Filled(still, wide: true);
        var (on, about, turnedOn, turnedAbout) = (new List<float>(), new List<float>(), new List<float>(), new List<float>());
        foreach (var (draw, _) in Runs)
        {
            var light = Alone(room, draw, true);
            int copy = Stand(light, Cube(0.8f), world);
            light.Look(room.Eye, room.Way);
            Rested(light);
            var beside = Shown(AtRest(still, stands, draw, pixelLamps: true));
            float Part(bool of)
            {
                var pixels = Enumerable.Range(0, beside.Length).Where(i => light.Copy(i % light.Width, i / light.Width) != 0 == of).ToList();
                Assert.True(pixels.Count > 100, $"{pixels.Count} pixels");
                return pixels.Sum(i => light.ReadLamps(i % light.Width, i / light.Width).Y) / pixels.Sum(i => beside[i]);
            }
            on.Add(Part(true));
            about.Add(Part(false));
            for (int frame = 0; frame <= 16; frame++)
            {
                light.Copies!.MoveCopy(copy, frame < 16 ? At(new(-0.4f, 1.2f, 0.3f), 2.2f + 0.05f * (16 - frame)) : world);
                light.Look(room.Eye, room.Way);
                light.Frame();
            }
            Rested(light);
            turnedOn.Add(Part(true));
            turnedAbout.Add(Part(false));
        }
        Holds("on a copy", on, 0.955f, 1.01f);
        Holds("about it", about, 0.99f, 1.01f);
        Holds("on it once it has turned", turnedOn, 0.95f, 1.01f);
        Holds("about it then", turnedAbout, 0.99f, 1.01f);
    }
}
