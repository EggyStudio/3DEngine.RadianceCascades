using System.Numerics;
using Xunit;
using Xunit.Abstractions;
using static RadianceCascades.Tests.VoxelLightChangesTests;
using static RadianceCascades.Tests.VoxelLightOnCopiesTests;
using static RadianceCascades.Tests.VoxelLightTests;

namespace RadianceCascades.Tests;

/// <summary>
/// The light of many lamps on what turns among them, held to the light it has where it stands.
/// </summary>
/// <remarks>
/// Each thing turns by 2 degrees a frame about an axis it is alike about after 45 of them.
/// </remarks>
public sealed class VoxelLightOnMoversTests(ITestOutputHelper output)
{
    private const int Turned = 45;

    // Sets a light's lamps to those of a scene, and past them to small ones strewn over a street.
    internal static void Strew(VoxelLightOnCpu light, Scene scene, int many)
    {
        light.Lamps.AddRange(scene.Lamps.Take(many).Select(l => (VoxelLightOnCpu.Lamp?)l));
        var random = new Random(11);
        while (light.Lamps.Count < many)
            light.Lamps.Add(new VoxelLightOnCpu.Lamp(Off + new Vector3(-20 + 42 * random.NextSingle(), 0.4f + 3.2f * random.NextSingle(), -3.7f + 7.4f * random.NextSingle()), new(0.7f + 3 * random.NextSingle())));
    }

    // A light over a street that sends a fourth of the rays of a whole picture for a sixteenth of
    // its pixels, with a store of its own.
    private static VoxelLightOnCpu Over((VoxelStoreOnCpu Store, IReadOnlyList<(Vector3, float)> Levels) filled) => new(filled.Store, filled.Levels, new() { ViewCells = 8_192, EndCells = 16_384, Rays = 4_096 }, 160, 90)
        { PixelLamps = true, Settings = new() { CellPixels = 8, MovingRays = 4_096 } };

    private static Matrix4x4 About(Vector3 axis, float frame, Vector3 place) => Matrix4x4.CreateFromAxisAngle(axis, frame * MathF.PI / 90) * Matrix4x4.CreateTranslation(place);

    // The lamps' light of each pixel.
    private static float[] Lamps(VoxelLightOnCpu light) => [.. Enumerable.Range(0, light.Width * light.Height).Select(i => light.ReadLamps(i % light.Width, i / light.Width).Y)];

    // What the pixels that show a copy hold of the light they had, by the part of it they show.
    private Dictionary<string, float> Holds(VoxelLightOnCpu light, float[] had, Func<int, Vector3, string?> part)
    {
        var now = Lamps(light);
        var parts = Enumerable.Range(0, had.Length).Where(i => light.Copy(i % light.Width, i / light.Width) != 0)
            .GroupBy(i => part((int)light.Copy(i % light.Width, i / light.Width) - 1, light.Place(i % light.Width, i / light.Width)!.Value)).Where(g => g.Key != null && g.Count() > 20);
        return parts.ToDictionary(g => g.Key!, g => g.Sum(i => now[i]) / g.Sum(i => had[i]));
    }

    private void Print(string what, Dictionary<string, float> holds) =>
        output.WriteLine($"{what}: {string.Join(", ", holds.OrderBy(h => h.Key).Select(h => $"{h.Key} {h.Value:f3}"))}");

    // A bar goes through a wall that parts the lamps, a third of them on one side. What one half of
    // it sees of them says nothing of what the other does.
    [CpuKernelFact]
    public void A_Long_Thing_Through_A_Wall_Has_The_Lamps_Of_Each_Side()
    {
        var faces = new VoxelScene();
        foreach (var (low, high) in new[] { (new Vector3(-0.05f, 0, -1.5f), new Vector3(0.05f, 3.5f, 4)), (new Vector3(-8, -0.05f, -8), new Vector3(8, 0, 6)) })
            faces.Add(VoxelScene.Box(Off + (low + high) / 2, (high - low) / 2, Quaternion.Identity, color: VoxelLightTests.Half));
        var scene = new Scene(faces, Off + new Vector3(0, 1.9f, -5), new(0, -0.12f, 1));
        var light = Over(Filled(scene, wide: true));
        var random = new Random(3);
        while (light.Lamps.Count < 90)
        {
            float x = 0.3f + 4 * random.NextSingle();
            var at = new Vector3(light.Lamps.Count % 3 == 0 ? x : -x, 0.4f + 2.6f * random.NextSingle(), -2.5f + 5.5f * random.NextSingle());
            if (new Vector2(at.Y - 1.2f, at.Z).Length() > 0.5f)
                light.Lamps.Add(new VoxelLightOnCpu.Lamp(Off + at, new(0.5f + 2 * random.NextSingle())));
        }
        light.Copies = new(light.Store.Shape, new() { Copies = 64, Things = 4, Entries = 65_536 });
        int bar = Stand(light, new VoxelScene().Add(VoxelScene.Box(default, new Vector3(3, 0.15f, 0.15f), Quaternion.Identity, color: VoxelLightTests.Half)), About(Vector3.UnitX, 0, Off + new Vector3(0, 1.2f, 0)));
        var holds = Turns(light, scene, bar, frame => About(Vector3.UnitX, frame, Off + new Vector3(0, 1.2f, 0)), (_, at) => at.X < Off.X ? "the side of most lamps" : "the other side");
        Print("A bar through a wall turns and holds of the light it had", holds);
        Assert.Equal(2, holds.Count);
        Assert.All(holds.Values, h => Assert.InRange(h, 0.95f, 1.15f));
    }

    // A tube hides most lamps from its own inner faces. The rays that go out from its box do not
    // tell that, and the links of its cells do, those of the wide cells for the fine ones.
    [CpuKernelFact]
    public void A_Thing_That_Hides_Itself_Has_The_Light_Of_Rest_Within_It()
    {
        var scene = Street(false);
        var light = Over(Filled(scene));
        Strew(light, scene, 130);
        var faces = new VoxelScene();
        for (int side = 0; side < 4; side++)
        {
            var turned = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, side * MathF.PI / 2);
            faces.Add(VoxelScene.Box(Vector3.Transform(new Vector3(0.1f, 0.8f, 0), turned), new Vector3(0.8f, 0.1f, 0.9f), turned, color: VoxelLightTests.Half));
        }
        Vector3 ahead = Vector3.Normalize(new(scene.Way.X, 0, scene.Way.Z)), place = scene.Eye + 3.2f * ahead;
        // Its axis goes past the eye, so the picture shows its inner faces and a side of it.
        var aimed = Matrix4x4.CreateRotationY(MathF.Atan2(ahead.X, ahead.Z) + 0.45f);
        Matrix4x4 Pose(int frame) => About(Vector3.UnitZ, frame, default) * aimed * Matrix4x4.CreateTranslation(place);
        Matrix4x4.Invert(aimed * Matrix4x4.CreateTranslation(place), out var back);
        int tube = Stand(light, faces, Pose(0));
        var holds = Turns(light, scene, tube, Pose, (_, at) => Vector3.Transform(at, back) is var own && MathF.Max(MathF.Abs(own.X), MathF.Abs(own.Y)) < 0.72f ? "within" : "without");
        Print("A tube turns and holds of the light it had", holds);
        Assert.Equal(2, holds.Count);
        Assert.All(holds.Values, h => Assert.InRange(h, 0.95f, 1.15f));
    }

    // Turns a copy until it stands as it stood at rest.
    private Dictionary<string, float> Turns(VoxelLightOnCpu light, Scene scene, int copy, Func<int, Matrix4x4> pose, Func<int, Vector3, string?> part)
    {
        light.Look(scene.Eye, scene.Way);
        Rested(light);
        var had = Lamps(light);
        for (int frame = 1; frame <= Turned; frame++)
        {
            light.Copies!.MoveCopy(copy, pose(frame));
            light.Look(scene.Eye, scene.Way);
            light.Frame();
        }
        return Holds(light, had, part);
    }

    // The rays that say what each copy sees of the lamps come out of what a mover may send. They
    // take a fourth of it at most, so many copies share them and each has its lamps later. A cube
    // shows some tens of pixels, and the least lit of them held 0.71 to 0.84 in five draws, half of
    // them 0.97 and more, by readings not committed.
    [CpuKernelFact]
    public void Forty_Things_That_Turn_Each_Have_Their_Lamps()
    {
        const int Many = 40;
        var scene = Street(false);
        var light = Over(Filled(scene));
        Strew(light, scene, 130);
        Vector3 ahead = Vector3.Normalize(new(scene.Way.X, 0, scene.Way.Z)), aside = Vector3.Cross(ahead, Vector3.UnitY);
        // Five rows of eight before the eye, each above and behind the one before.
        Matrix4x4 Pose(int c, int frame) => About(Vector3.UnitY, c % 2 == 0 ? frame : -frame, scene.Eye + ahead * (3.2f + 0.7f * (c / 8)) + aside * ((c % 8 - 3.5f) * 0.62f) + Vector3.UnitY * (-0.9f + 0.45f * (c / 8)));
        int first = Stand(light, Cube(0.18f), Pose(0, 0));
        int[] copies = [first, .. Enumerable.Range(1, Many - 1).Select(c => light.Copies!.AddCopy(0, Pose(c, 0))!.Value)];
        light.Look(scene.Eye, scene.Way);
        Rested(light);
        var had = Lamps(light);
        var rays = new List<float>();
        for (int frame = 1; frame <= Turned; frame++)
        {
            for (int c = 0; c < Many; c++)
                light.Copies!.MoveCopy(copies[c], Pose(c, frame));
            light.Look(scene.Eye, scene.Way);
            light.Frame();
            rays.Add(light.Walked[(int)VoxelLightPass.Cast]);
            // A copy of joined boxes has its place in the first turn, a pose to go by in the
            // second and its rays from the third on. The lists hold how many copies ask and for
            // how many lamps in a frame, two rays each.
            if (frame > 12)
                Assert.True(light.Lists[350] == Many && 2 * light.Lists[348] == light.Settings.MovingRays / 4, $"{light.Lists[350]} copies ask {light.Lists[348]} lamps in frame {frame}.");
        }
        var each = Holds(light, had, (copy, _) => $"{copy}").Values.Order().ToList();
        float all = Holds(light, had, (_, _) => "all")["all"];
        output.WriteLine($"{Many} cubes turn and hold {all:f3} of the light they had, {each.Count} of them {each[0]:f3} to {each[^1]:f3} and half {each[each.Count / 2]:f3} at least. A frame sends {rays.Average():f0} rays and {rays.Max():f0} at most");
        Assert.InRange(all, 0.95f, 1.08f);
        Assert.InRange(each[0], 0.6f, 1);
        Assert.InRange(each[each.Count / 2], 0.9f, 1.1f);
        Assert.InRange(rays.Max(), 0, 1.02f * light.Settings.MovingRays);
    }

    // A lamp that comes on beside a cube that turns, or whose cover goes, is on its faces eight
    // frames later as on those of one that turned with the lamp on throughout.
    [CpuKernelTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_Lamp_That_Comes_Beside_A_Thing_That_Turns_Is_On_It_Soon(bool covered)
    {
        const int Before = 24, After = 8;
        var scene = Street(false);
        Vector3 ahead = Vector3.Normalize(new(scene.Way.X, 0, scene.Way.Z)), middle = scene.Eye + ahead * 4.5f, at = middle + 1.7f * Vector3.UnitY - 1.7f * ahead;
        Matrix4x4 Cover(bool on) => Matrix4x4.CreateTranslation(on ? at + 0.45f * Vector3.Normalize(middle - at) : at + new Vector3(0, 3, 0));
        var lamp = new VoxelLightOnCpu.Lamp(at, new(12));
        var lights = new[] { true, false }.Select(throughout =>
        {
            var light = Over(Filled(scene));
            Strew(light, scene, 129);
            light.Lamps.Add(throughout || covered ? lamp : null);
            int cube = Stand(light, Cube(0.9f), About(Vector3.UnitY, 0, middle)), cover = Stand(light, Cube(0.3f), Cover(covered && !throughout));
            light.Look(scene.Eye, scene.Way);
            Rested(light);
            return (Light: light, Cube: cube, Cover: cover);
        }).ToList();
        var ((with, _, _), (late, _, over)) = (lights[0], lights[1]);
        float Of()
        {
            var on = Enumerable.Range(0, late.Width * late.Height).Where(i => with.Copy(i % late.Width, i / late.Width) != 0 && late.Copy(i % late.Width, i / late.Width) != 0).ToList();
            var (a, b) = (Lamps(with), Lamps(late));
            return on.Sum(i => b[i]) / on.Sum(i => a[i]);
        }
        float lacked = 0;
        for (int frame = 1; frame <= Before + After; frame++)
        {
            if (frame == Before + 1)
            {
                lacked = Of();
                if (covered)
                    late.Copies!.MoveCopy(over, Cover(false));
                else
                    late.Lamps[^1] = lamp;
            }
            foreach (var (light, cube, _) in lights)
            {
                light.Copies!.MoveCopy(cube, About(Vector3.UnitY, frame, middle));
                light.Look(scene.Eye, scene.Way);
                light.Frame();
            }
        }
        float holds = Of();
        output.WriteLine($"A lamp {(covered ? "is uncovered" : "comes on")} beside a cube that turns, which has {lacked:f3} of its light before and {holds:f3} after {After} frames");
        Assert.InRange(lacked, 0, 0.85f);
        Assert.InRange(holds, 0.95f, 1.05f);
    }
}
