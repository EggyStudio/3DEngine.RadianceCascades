using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// The rays the seen points of a probe send it a frame together, held to a bound, and the light the
/// points read under it beside a store whose points send a ray each.
/// </summary>
public sealed partial class ProbeMergeTests
{
    public sealed class SplitLimit(ITestOutputHelper output)
    {
        // The rays a probe takes a frame at the most, as the Slang SplitProbeRays, and the times of
        // them it takes while it is fresh, as SplitFreshRays.
        private const int ProbeRays = 32;
        private const int FreshTimes = 4;

        // The most the mean of a point's distance from the light of a ray a point may be.
        private const double CrowdedMean = 0.05;

        [CpuKernelFact]
        public void Points_That_Crowd_A_Split_Probe_Send_It_32_Rays_A_Frame_Together_And_Read_The_Light_Of_A_Ray_Each()
        {
            // The corridor's floor seen by points a thirty-second of a unit apart, 64 to a probe's
            // cell of the floor, as an eye close to it sees it at a window's pixels. The store's
            // own points share SplitProbeRays rays a probe a frame and four times that for its
            // first 16 frames, and those of the store beside it send a ray each and four. The rays
            // are read at the last fresh frame and well past it, and the light past it.
            const float apart = 0.03125f;
            var eye = new Vector3(-1, 1.5f, 0);
            var seen = SplitRun.Floats(Grid(new(-1 + apart / 2, 0.001f, -1 + apart / 2), Vector3.UnitX * apart, 64, Vector3.UnitZ * apart, 64, Vector3.UnitY));
            var points = Grid(new(-0.9f, 0.001f, -0.9f), Vector3.UnitX * 0.2f, 10, Vector3.UnitZ * 0.2f, 10, Vector3.UnitY);
            var triangles = CorridorBoxes.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1)).ToList();
            var field = SnappedEngineField(eye);
            float[] cells = [.. field.SelectMany(cascade => FieldCascade(triangles, new(cascade.X, cascade.Y, cascade.Z), cascade.W))];
            var fresh = new double[2];
            var held = new double[2];
            var light = new float[2][];
            Parallel.For(0, 2, k =>
            {
                var shape = new SplitStoreShape { Slots = 1024 };
                var store = k == 0 ? new SplitRun(shape, points, CellLightBy(CorridorLight), 1)
                    : new SplitRun(shape, points, CellLightBy(CorridorLight), 1) { ProbeRays = 0 };
                store.Field(eye, field, cells);
                store.Seen(seen);
                store.Frames(16);
                fresh[k] = store.Rays / (double)store.Asked();
                store.Frames(48);
                held[k] = store.Rays / (double)store.Asked();
                light[k] = store.Gather();
            });
            var off = light[0].Zip(light[1]).Average(q => Math.Abs(q.First - q.Second) / q.Second);
            var said = $"a probe takes {fresh[0]:0.0} rays at its 16th frame and {held[0]:0.0} at its 64th from the points that crowd it, and {fresh[1]:0.0} and {held[1]:0.0} "
                + $"where each sends its own, and the light of {points.Length} points lies {off:0.0000} from theirs at the mean";
            output.WriteLine(said);
            Assert.True(fresh[0] < 1.05 * FreshTimes * ProbeRays && held[0] < 1.05 * ProbeRays && fresh[1] > 1.2 * FreshTimes * ProbeRays
                && held[1] > 1.2 * ProbeRays && off < CrowdedMean, said);
        }
    }
}
