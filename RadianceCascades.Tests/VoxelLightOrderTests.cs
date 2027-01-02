using System.Numerics;
using Xunit;
using Xunit.Abstractions;
using static RadianceCascades.Tests.VoxelLightChangesTests;
using static RadianceCascades.Tests.VoxelLightOnCopiesTests;
using static RadianceCascades.Tests.VoxelLightTests;

namespace RadianceCascades.Tests;

/// <summary>
/// What a pass of the light writes, whatever order its threads run in, on the CPU.
/// </summary>
public sealed class VoxelLightOrderTests(ITestOutputHelper output)
{
    // A device runs the threads of a pass in any order, so a thread that reads what another of the
    // same pass writes gives one answer on one device and another on the next. In the passes named
    // here no thread needs anything of another's, so each leaves the same bits in both orders. In
    // the others the threads take numbers, places and shares of what a frame has, and the order
    // says which of them gets what.
    //
    // The cube goes and turns, so a turn keeps its poses and its cells take the lamps by their way.
    [CpuKernelFact]
    public void A_Pass_Writes_The_Same_Whatever_Order_Its_Threads_Run_In()
    {
        VoxelLightPass[] apart =
        [
            VoxelLightPass.Turn, VoxelLightPass.Renew, VoxelLightPass.Want, VoxelLightPass.Cut, VoxelLightPass.Choose,
            VoxelLightPass.Cast, VoxelLightPass.Take, VoxelLightPass.LightEnds, VoxelLightPass.LightEndsAgain,
            VoxelLightPass.Gather, VoxelLightPass.MixWide,
        ];
        static Matrix4x4 Pose(int frame) => Matrix4x4.CreateRotationY(0.02f * frame) * Matrix4x4.CreateTranslation(Off + new Vector3(-4.8f + 0.05f * frame, 0.95f, 2));
        var scene = Street(false);
        var (store, levels) = Filled(scene);
        var light = new VoxelLightOnCpu(store, levels, new() { ViewCells = 16_384, EndCells = 16_384 }, 160, 90) { PixelLamps = true };
        VoxelLightOnMoversTests.Strew(light, scene, 130);
        int copy = Stand(light, Cube(0.9f), Pose(0));
        light.Look(scene.Eye, scene.Way);
        Rested(light);
        var differ = new SortedDictionary<string, int>(StringComparer.Ordinal);
        var ran = new HashSet<VoxelLightPass>();
        light.Both = (pass, part, uints) =>
        {
            if (!apart.Contains(pass))
                return;
            ran.Add(pass);
            if (uints > 0)
                differ[$"{pass} in part {part}"] = differ.GetValueOrDefault($"{pass} in part {part}") + uints;
        };
        for (int frame = 1; frame <= 12; frame++)
        {
            light.Copies!.MoveCopy(copy, Pose(frame));
            light.Look(scene.Eye, scene.Way);
            light.Frame();
        }
        foreach (var (pass, uints) in differ)
            output.WriteLine($"{pass} left {uints} uints apart");
        Assert.Equal(apart.Length, ran.Count);
        Assert.Empty(differ);
    }
}
