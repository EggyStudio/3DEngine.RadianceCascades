using System.Numerics;
using Xunit;
using Xunit.Abstractions;
using static RadianceCascades.Tests.VoxelLightChangesTests;
using static RadianceCascades.Tests.VoxelLightOnCopiesTests;
using static RadianceCascades.Tests.VoxelLightTests;

namespace RadianceCascades.Tests;

/// <summary>
/// The box about all boxes of a turn, by which the cells far from all of them are told at once.
/// </summary>
public sealed class VoxelLightBoxesTests(ITestOutputHelper output)
{
    [Fact]
    public void The_Box_About_A_Turn_Holds_Each_Of_Its_Boxes_By_The_Widest_Margin()
    {
        VoxelLightBox[] boxes = [new(new(1, 2, 3), new(2, 3, 4), 0.5f, 3), new(new(-1, 2.5f, 0), new(0, 5, 1), 0.25f), new(new(0, 0, 3), new(1, 1, 9), 0.125f, VoxelLightBox.Several)];
        VoxelLightTurn Of(params VoxelLightBox[] some) => new(0, some, false, false, false, false, false);
        Assert.Equal(new(new(-1, 0, 0), new(2, 5, 9), 0.5f), Of(boxes).About);
        Assert.Equal(boxes[0] with { Copy = 0 }, Of(boxes[0]).About);
        Assert.Equal(default, Of().About);
    }

    // Half the side of a case's cubes, and where each of them stands in a frame.
    internal static (float Half, Func<int, Matrix4x4>[] Poses) Things(string how)
    {
        Func<int, Matrix4x4> At(Vector3 place, float fast, float swing = 0) => frame =>
            Matrix4x4.CreateRotationY(0.03f * frame) * Matrix4x4.CreateTranslation(Off + place + new Vector3(fast * frame + swing * MathF.Sin(0.2f * frame), 0, 0));
        return how switch
        {
            "sixteen together" => (0.1f, [.. Enumerable.Range(0, 16).Select(i => At(new(-4.5f + 0.4f * (i % 2), 0.2f + 0.22f * (i / 2), 2), 0.025f, i % 4 < 2 ? 0.1f : -0.1f))]),
            "sixteen apart" => (0.18f, [.. Enumerable.Range(0, 16).Select(i => At(new(-7.5f + 4 * (i % 4), 0.5f + 0.3f * (i % 3), -2 + 2 * (i / 4)), 0.025f))]),
            _ => (0.9f, [At(new(-4.3f, 0.95f, 2), 0.025f)]),
        };
    }

    // A light whose things go on from its eighth frame. Where the store changes too, two boxes of
    // it far apart are named in the frames 10 and 11.
    internal static void Goes(VoxelLightOnCpu light, Scene scene, string how, int frames, Action<int> seen)
    {
        var (half, poses) = Things(how);
        int[] copies = Stand(light, Cube(half), [.. poses.Select(pose => pose(0))]);
        for (int frame = 1; frame <= frames; frame++)
        {
            for (int c = 0; c < copies.Length && frame > 8; c++)
                light.Copies!.MoveCopy(copies[c], poses[c](frame - 8));
            if (how == "the store too" && frame is 10 or 11)
                light.Changes.Add(Off + new Vector3(frame == 10 ? -6 : 5, 0, -1), Off + new Vector3(frame == 10 ? -5.5f : 5.5f, 2, 0));
            light.Look(scene.Eye, scene.Way);
            light.Frame();
            seen(frame);
        }
    }

    // A box about the whole world rules out nothing, so each cell goes through all boxes.
    [CpuKernelTheory]
    [InlineData("one")]
    [InlineData("the store too")]
    [InlineData("sixteen together")]
    [InlineData("sixteen apart")]
    public void The_Box_About_A_Turn_Changes_Nothing_To_The_Bit(string how)
    {
        var scene = Street(false);
        uint[][] Run(bool all)
        {
            var (store, levels) = Filled(scene);
            var light = new VoxelLightOnCpu(store, levels, new() { ViewCells = 8_192, EndCells = 8_192 }, 80, 45) { PixelLamps = true, AllAbout = all };
            VoxelLightOnMoversTests.Strew(light, scene, 130);
            List<uint[]> kept = [];
            long marked = 0;
            Goes(light, scene, how, 24, frame =>
            {
                marked += light.Lists[29];
                if (frame is 12 or 24)
                    kept.AddRange([[.. light.Cells], [.. light.Links], [.. light.Light], [.. light.Table], [.. light.Lists], [.. light.Image]]);
            });
            output.WriteLine($"{how}, {(all ? "by all boxes" : "by the one about them")}: {marked} links sent");
            return [.. kept];
        }
        var (by, all) = (Run(false), Run(true));
        for (int i = 0; i < all.Length; i++)
            Assert.True(by[i].AsSpan().SequenceEqual(all[i]), $"buffer {i % 6} differs in frame {(i < 6 ? 12 : 24)}");
    }
}
