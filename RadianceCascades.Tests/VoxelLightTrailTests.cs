using System.Numerics;
using Xunit;
using Xunit.Abstractions;
using static RadianceCascades.Tests.VoxelLightChangesTests;
using static RadianceCascades.Tests.VoxelLightOnCopiesTests;
using static RadianceCascades.Tests.VoxelLightTests;

namespace RadianceCascades.Tests;

/// <summary>
/// What things that go leave behind them of the lamps' light, on the CPU.
/// </summary>
public sealed class VoxelLightTrailTests(ITestOutputHelper output)
{
    private const int Width = 160, Height = 90, Block = 4, Stops = 80, After = 15;

    // A light over the street beside a copy where it stands in a frame, and the copy's number.
    private static (VoxelLightOnCpu Light, int Copy) Begun(Scene scene, VoxelScene thing, Matrix4x4 pose, uint draw, Action<VoxelLightOnCpu> lamps)
    {
        var (store, levels) = Filled(scene);
        var light = new VoxelLightOnCpu(store, levels, new() { ViewCells = 16_384, EndCells = 16_384 }, Width, Height) { PixelLamps = true, Draw = draw };
        lamps(light);
        int copy = Stand(light, thing, pose);
        light.Look(scene.Eye, scene.Way);
        Rested(light);
        return (light, copy);
    }

    private static float[] Lamps(VoxelLightOnCpu light) => [.. Enumerable.Range(0, Width * Height).Select(i => light.ReadLamps(i % Width, i / Width).Y)];

    // What goes leaves its shadow on the ground behind it until the cells there have asked their
    // lamps again. Among 130 lamps more cells wait for that than a frame has rays for, so the trail
    // is as long as what they wait for is badly chosen. The cube goes 2 units at 1.5 a second and
    // 60 frames. The blocks are of the still faces within 2.4 units of where it was in the last
    // half second, each half full at least.
    //
    // A device runs the threads of a pass in any order, so the bounds hold with each pass run from
    // the last of its threads to the first too.
    [CpuKernelTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_Cube_That_Goes_Leaves_No_Trail(bool backward)
    {
        var order = backward ? VoxelStoreOnCpu.Order.Falling : VoxelStoreOnCpu.Order.Rising;
        static Matrix4x4 Pose(int frame) => Matrix4x4.CreateTranslation(Off + new Vector3(-4.8f + 0.025f * Math.Min(frame, Stops), 0.95f, 2));
        var scene = Street(false);
        void Strewn(VoxelLightOnCpu light) => VoxelLightOnMoversTests.Strew(light, scene, 130);
        var (light, copy) = Begun(scene, Cube(0.9f), Pose(0), 0, Strewn);
        float[] goes = [];
        for (int frame = 1; frame <= Stops + After; frame++)
        {
            light.Copies!.MoveCopy(copy, Pose(frame));
            light.Look(scene.Eye, scene.Way);
            light.Frame(order: order);
            if (frame == Stops)
                goes = Lamps(light);
        }
        var right = Begun(scene, Cube(0.9f), Pose(Stops), 10, Strewn).Light;
        float[] stood = Lamps(light), given = Lamps(right);
        var blocks = Enumerable.Range(0, Width * Height).Where(i => right.Copy(i % Width, i / Width) == 0 && right.Place(i % Width, i / Width) is { } place
                && Enumerable.Range(0, 7).Any(back => (place - Pose(Stops - 5 * back).Translation).Length() <= 2.4f))
            .GroupBy(i => (i % Width / Block, i / Width / Block)).Where(block => block.Count() >= Block * Block / 2).ToList();
        (float Mean, float Near, int Dark) Parts(string when, float[] shown)
        {
            float[] parts = [.. blocks.Select(block => block.Sum(i => shown[i]) / block.Sum(i => given[i])).Order()];
            float mean = blocks.Sum(block => block.Sum(i => shown[i])) / blocks.Sum(block => block.Sum(i => given[i]));
            float near = parts.Count(part => part is >= 0.85f and <= 1.15f) / (float)parts.Length;
            int dark = parts.Count(part => part < 0.7f);
            output.WriteLine($"Beside a cube that {when}, {parts.Length} blocks: {mean:f3} of the lamps' light in the mean, {near:p1} of them within 0.15 of theirs, {dark} under 0.7, {parts[0]:f3} to {parts[^1]:f3}");
            return (mean, near, dark);
        }
        var (meanGoes, nearGoes, darkGoes) = Parts("goes", goes);
        var (meanStood, nearStood, darkStood) = Parts($"stood for {After} frames", stood);
        Assert.InRange(meanGoes, 0.95f, 1.05f);
        Assert.InRange(nearGoes, 0.9f, 1);
        // Of 73 blocks, each a few cells wide, so one cell that waits makes a block.
        Assert.InRange(darkGoes, 0, 3);
        Assert.InRange(meanStood, 0.95f, 1.05f);
        Assert.InRange(nearStood, 0.95f, 1);
        Assert.Equal(0, darkStood);
    }

    // A cell may ask while a quick thing lies on a way it is off at both ends of a turn, or is off
    // one it lies on at both, and if no later turn asks again the cell keeps that light for as long
    // as all rests. With three lamps it is a third of its light too much or too little. One thing
    // goes 48 units a second to and fro, and the other is back where it was after each turn of four
    // frames. A box about the whole street then has each cell ask once more.
    [CpuKernelTheory]
    [InlineData("to and fro", false)]
    [InlineData("to and fro", true)]
    [InlineData("out and back within a turn", false)]
    [InlineData("out and back within a turn", true)]
    public void A_Quick_Thing_Leaves_No_Cell_With_The_Light_Of_Where_It_Was(string goes, bool backward)
    {
        var order = backward ? VoxelStoreOnCpu.Order.Falling : VoxelStoreOnCpu.Order.Rising;
        bool back = goes.Contains("turn");
        Matrix4x4 Pose(int frame) => Matrix4x4.CreateTranslation(Off + new Vector3(back ? -4.5f + 0.9f * new[] { 0, 1, 2, 1 }[frame % 4] : -3 - MathF.Abs((0.8f * frame + 4) % 8 - 4), 0.95f, 2));
        var scene = Street(false);
        var (light, copy) = Begun(scene, new VoxelScene().Add(VoxelScene.Box(default, new(0.1f, 0.9f, 0.9f), Quaternion.Identity, color: VoxelLightTests.Half)), Pose(0), 0, light =>
        {
            foreach (var (place, shines) in new[] { (new Vector3(-6.5f, 2.2f, 0.2f), 6), (new(-2.5f, 2.6f, 0.5f), 6), (new(-5, 1.2f, 3.4f), 2) })
                light.Lamps.Add(new VoxelLightOnCpu.Lamp(Off + place, new(shines)));
        });
        for (int frame = 1; frame <= Stops; frame++)
        {
            light.Copies!.MoveCopy(copy, Pose(frame));
            light.Look(scene.Eye, scene.Way);
            light.Frame(order: order);
        }
        Rested(light);
        float[] kept = Lamps(light);
        light.Changes.Add(Off - new Vector3(30), Off + new Vector3(30));
        Rested(light);
        float[] asked = Lamps(light);
        var lit = Enumerable.Range(0, kept.Length).Where(i => asked[i] > 0).ToList();
        int off = lit.Count(i => MathF.Abs(kept[i] / asked[i] - 1) > 0.05f);
        float mean = lit.Sum(i => kept[i]) / lit.Sum(i => asked[i]);
        output.WriteLine($"A thing that went {goes} left {mean:f4} of the light each cell finds when it asks again, {off} of {lit.Count} pixels off by more than 0.05");
        Assert.InRange(mean, 0.998f, 1.002f);
        // A cell's rays come through by chance where the thing's rim lies on a way.
        Assert.InRange(off, 0, lit.Count / 200);
    }
}
