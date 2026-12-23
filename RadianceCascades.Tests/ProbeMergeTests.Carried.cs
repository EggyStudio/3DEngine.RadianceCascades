using System.Globalization;
using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

public sealed partial class ProbeMergeTests
{
    /// <summary>
    /// A lamp carried across a room lit by itself, a class of its own so xunit runs it beside the
    /// tests of ProbeMergeTests, which xunit runs one after another. It shares a collection with
    /// Origins, so it holds none of its stores while that test's runs hold the bytes free at their
    /// start.
    /// </summary>
    [Collection(nameof(Origins))]
    public sealed class CarriedLamps(ITestOutputHelper output)
    {
        // A low room's lamp carried from one side of the partition across it to the other, the
        // room lit by itself at an albedo of 0.9, so the light its faces bounce reaches the store's
        // ways through the hits of the rays of the frames before. Two stores are warmed 64 frames,
        // one under the lamp at each side, each lit point seen by 4 by 4 points over its quarter
        // of a cell. The first is then lit by the lamp at the second's side, and both are let go
        // over the room, so the second, let go with no change, holds the let-go's own frames and
        // grain beside the first. A frame's light left behind is the mean over the lit points of
        // how far the first's gather lies over the second's, and the test holds that by the fifth
        // frame after the carry it lies under 0.55 of the first frame's. Within the frames after
        // its let-go a point whose ray goes along a way takes as many rays as a fresh probe's point
        // (traceSeenRays), so the ways the lamp's old place lit take light from its new place
        // within those frames. A way lends the light it kept at every frame that brings it no rays
        // (keepSplitLight), its weight 0 or more, or -1 where it holds no light, since one that
        // passed over frames picked by its place in the store would leave the same room another
        // light at another place in the world.
        [CpuKernelFact]
        public void A_Lamp_Carried_Across_A_Room_Lit_By_Itself_Leaves_Little_Over_Half_Its_Light_Behind_By_The_Fifth_Frame()
        {
            const int Warm = 64, After = 5, Dense = 4;
            Vector3 from = new(-2.5f, 3, -1.5f), to = new(2.5f, 3, -1.5f);
            // A lamp lights its own side of the partition and the room over it in full, and the
            // other side at 0.15, as the partition's shadow would.
            static Func<Vector3, float> LampAt(Vector3 lamp) =>
                p => 6f / (1 + Vector3.DistanceSquared(p, lamp)) * (p.X * lamp.X >= 0 || p.Y > 3 ? 1 : 0.15f);
            var boxes = LowRoom((new(4, 0, -4.5f), new(4.5f, 4, 4.5f)), (new(-4.5f, 4, -4.5f), new(4.5f, 4.5f, 4.5f)),
                (new(-0.2f, 0, -4), new(0.2f, 3, 2)));
            var finest = new Level(new(-3.5f, 0.5f, -3.5f), 1, 8, 4, 8, NearTexels, 2);
            (string, (Vector3, Vector3)[])[] parts =
            [
                ("floor", Grid(new(-3, OnFace, -3), Vector3.UnitX, 7, Vector3.UnitZ, 7, Vector3.UnitY)),
                ("walls", RoomWalls(0.5f, 1, 4, OnFace)),
                ("ceiling", Grid(new(-3, 4 - OnFace, -3), Vector3.UnitX, 7, Vector3.UnitZ, 7, -Vector3.UnitY)),
            ];
            var scene = BoxScene("a carried lamp", boxes, LampAt(from), 0, finest, parts, albedo: _ => 0.9f);
            var (points, lit) = LadderPoints(scene);
            var transport = TransportOf(scene.Bounce!, points);
            var share = Spread(transport, [.. transport.Albedo.Select(_ => 1f)]);
            (Vector3, Vector3)[] all = [.. points.Select(p => (scene.Bounce!.From(p.Item1), p.Item2))];
            var seen = SplitRun.Floats([.. points[..lit].SelectMany(p =>
            {
                var (u, v) = Basis(p.Item2);
                return Enumerable.Range(0, Dense * Dense).Select(q => (scene.Bounce!.From(p.Item1 + 0.25f * (((q % Dense + 0.5f) / Dense - 0.5f) * u
                    + ((q / Dense + 0.5f) / Dense - 0.5f) * v)), p.Item2));
            })]);
            (Vector3, Vector3) room = (new(-4, 0, -4), new(4, 4, 4));
            var warmed = new SplitRun[2];
            Parallel.For(0, 2, i =>
            {
                var store = new SplitRun(CorridorSplitShape, all, CellLightBy(LampAt(i == 0 ? from : to)), 0, scene.Bounce!.Grid);
                store.Field(scene.Eye, [new(Corner, Cell)], scene.Cells);
                store.Seen(seen);
                store.LitByItself(share);
                store.Frames(Warm);
                warmed[i] = store;
            });
            var carried = new SplitRun(warmed[0]);
            carried.Lit(CellLightBy(LampAt(to)));
            carried.Changed(room);
            var twin = new SplitRun(warmed[1]);
            twin.Changed(room);
            SplitRun[] stores = [carried, twin];
            var read = new float[stores.Length][][];
            var unlent = new int[stores.Length];
            Parallel.For(0, stores.Length, s =>
            {
                read[s] = new float[After][];
                for (int f = 0; f < After; f++)
                {
                    stores[s].Frames(1);
                    read[s][f] = stores[s].Gather()[..lit];
                    unlent[s] += Enumerable.Range(0, stores[s].Light.Length / 4).Count(w => stores[s].Light[4 * w + 3] < -1);
                }
            });

            var left = Enumerable.Range(0, After)
                .Select(f => Enumerable.Range(0, lit).Average(i => MathF.Max(read[0][f][i] - read[1][f][i], 0))).ToArray();
            var said = "the light the lamp left behind over the store let go with no change at frames 1 to "
                + $"{After}: {string.Join(" ", left.Select(l => l.ToString("0.0000", CultureInfo.InvariantCulture)))}, "
                + $"{unlent.Sum()} ways holding their light back";
            output.WriteLine(said);
            Assert.True(left[0] > 1 && left[After - 1] < 0.55f * left[0] && unlent.Sum() == 0, said);
        }
    }
}
