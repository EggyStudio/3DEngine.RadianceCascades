using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// The gather handed the eight corners' sights a binding takes once for its own read of the same
/// probes (splitCornerSights), read against the gather that finds and marches each probe itself.
/// </summary>
public sealed partial class ProbeMergeTests
{
    /// <summary>
    /// The gather from the corner sights, a class of its own so xunit runs it beside the tests of
    /// ProbeMergeTests, which xunit runs one after another. It shares a collection with Origins,
    /// so it holds none of its stores while that test's runs hold the bytes free at their start.
    /// </summary>
    [Collection(nameof(Origins))]
    public sealed class CornerSights(ITestOutputHelper output)
    {
        [CpuKernelFact]
        public void The_Gather_Handed_The_Corner_Sights_Keeps_And_Asks_For_The_Same_To_The_Bit_As_The_Gather_That_Marches_Itself()
        {
            // The room under the lamp warmed 16 frames, each of its points seen, gathered with a
            // point a fifth of a unit behind each face facing away from it, whose probes keep no
            // light facing it, from two copies of the one store. The gather of one finds and
            // marches each probe itself (pass 7) and that of the other is handed the sights
            // splitCornerSights gives (pass 15), which marches every standing probe the point
            // weighs, where the gather marches those keeping light facing it, so the two keep the
            // same light and ask for the same probes to the bit, and each corner's entry and sight
            // are those found and marched apart.
            var scene0 = WallUnderALamp();
            Vector3 X = Vector3.UnitX, Y = Vector3.UnitY, Z = Vector3.UnitZ;
            var scene = scene0 with
            {
                Parts =
                [
                    .. scene0.Parts,
                    ("floor at the wall", Grid(new(-3.875f, 0.001f, -0.875f), X * 0.25f, 6, Z * 0.25f, 8, Y)),
                    ("floor middle", Grid(new(-0.875f, 0.001f, -0.875f), X * 0.25f, 8, Z * 0.25f, 8, Y)),
                ],
            };
            var (points, _) = LadderPoints(scene);
            (Vector3 P, Vector3 N)[] all = [.. points.Select(p => (scene.Bounce!.From(p.Item1), p.Item2))];
            var store = new SplitRun(CorridorSplitShape, all, CellLightBy(LampWallLight), scene.Setting.SkyLight)
            {
                FieldCellLight = scene.Setting.FieldCascades is not null && !scene.Setting.LightByPlace,
                AgreeSpread = 0,
            };
            store.Field(scene.Eye, scene.Setting.FieldCascades ?? [new(Corner, Cell)], scene.Cells);
            store.Seen(SplitRun.Floats(all));
            store.Frames(16);
            (Vector3 P, Vector3 N)[] gathered = [.. all, .. all.Select(p => (p.P - 0.2f * p.N, -p.N))];

            // Each pass runs on a copy of its own that none holds past it, so the test holds the
            // store and one copy at once beside the other tests running with it.
            (float[] Taken, uint[] Uints) Gathered(int pass)
            {
                var copy = new SplitRun(store, gathered);
                copy.Run(pass, gathered.Length);
                return (copy.Taken, copy.Uints);
            }
            var (marched, handed, weights) = (Gathered(7), Gathered(15), Gathered(8).Taken);

            // The points whose light differs in any bit, the corners whose entry or sight differ,
            // the corners seen and the points none of whose probes keeps light facing them.
            int unlike = Enumerable.Range(0, gathered.Length).Count(k => Enumerable.Range(0, 3)
                .Any(c => BitConverter.SingleToInt32Bits(marched.Taken[4 * k + c]) != BitConverter.SingleToInt32Bits(handed.Taken[4 * k + c])));
            float misses = Enumerable.Range(0, gathered.Length).Sum(k => MathF.Max(-handed.Taken[4 * k + 3], 0));
            float sighted = Enumerable.Range(0, gathered.Length).Sum(k => MathF.Max(handed.Taken[4 * k + 3], 0));
            int facing = Enumerable.Range(0, gathered.Length).Count(k => weights[4 * k + 3] <= 0);
            output.WriteLine($"points {gathered.Length}, unlike {unlike}, uints unlike {marched.Uints.Where((u, i) => u != handed.Uints[i]).Count()}, "
                + $"corners missed {misses}, seen {sighted}, points no probe keeps light facing {facing}");
            Assert.Equal(0, unlike);
            Assert.Equal(marched.Uints, handed.Uints);
            Assert.Equal(0, misses);
            Assert.True(sighted > 0);
        }
    }
}
