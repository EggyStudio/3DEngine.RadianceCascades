using System.Collections.Concurrent;
using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

public sealed partial class ProbeMergeTests
{
    /// <summary>
    /// An open floor whose view asks for more probes of the finest cascade than its pool holds, a
    /// class of its own so xunit runs its test beside the other tests of ProbeMergeTests, which it
    /// runs one after another, since it takes longer than most of them.
    /// </summary>
    public sealed class PressedPool(ITestOutputHelper output)
    {
        // A floor 12 units across with two walls meeting in a corner on it, each 2 high.
        private static readonly (Vector3 Low, Vector3 High)[] Boxes =
        [
            (new(-6, -0.5f, -6), new(6, 0, 6)),
            (new(-3, 0, -3), new(-2.75f, 2, 1)),
            (new(-3, 0, -3), new(1, 2, -2.75f)),
        ];

        private static bool InWall(float x, float z) => (x > -3 && x < -2.75f && z > -3 && z < 1) || (z > -3 && z < -2.75f && x > -3 && x < 1);

        // The seen points, one in each finest cell of the floor and of the walls' faces.
        private static float[] Seen()
        {
            var points = new List<(Vector3, Vector3)>();
            for (int i = 0; i < 48; i++)
                for (int k = 0; k < 48; k++)
                {
                    var (x, z) = (-5.875f + 0.25f * i, -5.875f + 0.25f * k);
                    if (!InWall(x, z))
                        points.Add((new(x, 0, z), Vector3.UnitY));
                }
            for (var y = 0.125f; y < 2; y += 0.25f)
            {
                for (var a = -2.625f; a < 1; a += 0.25f)
                {
                    points.Add((new(-2.75f, y, a), Vector3.UnitX));
                    points.Add((new(a, y, -2.75f), Vector3.UnitZ));
                }
                for (var a = -2.875f; a < 1; a += 0.25f)
                {
                    points.Add((new(-3, y, a), -Vector3.UnitX));
                    points.Add((new(a, y, -3), -Vector3.UnitZ));
                }
            }
            return SplitRun.Floats([.. points]);
        }

        // The points read, the floor on a grid half a unit apart and the walls' inner faces by the
        // corner, with the indices of those by the corner.
        private static (Vector3 Place, Vector3 Normal)[] Reads(out int[] corner)
        {
            var (points, near) = (new List<(Vector3, Vector3)>(), new List<int>());
            for (int i = 0; i < 24; i++)
                for (int k = 0; k < 24; k++)
                {
                    var (x, z) = (-5.75f + 0.5f * i, -5.75f + 0.5f * k);
                    if (InWall(x, z))
                        continue;
                    if (x > -2.75f && z > -2.75f && x < -1.5f && z < -1.5f)
                        near.Add(points.Count);
                    points.Add((new(x, 0.001f, z), Vector3.UnitY));
                }
            foreach (var y in new[] { 0.25f, 0.75f, 1.25f })
                foreach (var a in new[] { -2.625f, -2.125f, -1.625f })
                {
                    near.Add(points.Count);
                    points.Add((new(-2.749f, y, a), Vector3.UnitX));
                    near.Add(points.Count);
                    points.Add((new(a, y, -2.749f), Vector3.UnitZ));
                }
            corner = [.. near];
            return [.. points];
        }

        private sealed record Run(float[][] Light, HashSet<(int, int, int)> Kept, int[] Standing, int Rays, long Bytes);

        [CpuKernelFact]
        public void An_Open_Floor_Asking_For_Twice_The_Finest_Pool_Keeps_Half_Its_Light_Still_And_With_The_Eye_Moving()
        {
            // The floor seen from 4 units above asks for over twice the probes of the finest
            // cascade a pool of 1,024 holds. The pool takes the probes nearest the eye first,
            // counted in bins by their distance from the eye's cell, refuses whole the bin where
            // its room ends and sheds from that bin out, so which probes stand turns on no order
            // of the threads, and a point none of whose eight probes of the finest cascade stands
            // reads the eight of the second cascade about it. Each point so keeps over half its
            // light against a pool of 8,192, which none of the view's asks press, as the eye holds
            // and as it moves, the corner's points the light they read against the larger pool
            // within a tenth, and the pool stands the same probes and reads the same light with
            // the threads run in either order.
            var cells = Field(Boxes.SelectMany((b, i) => Cuboid(b.Low, b.High, i + 1)).ToList());
            var light = CellLightBy(p => p.Y > 0.05f ? 1f : 0.1f);
            var seen = Seen();
            var reads = Reads(out var corner);
            var eyes = Enumerable.Range(0, 5).Select(k => new Vector3(2 - 0.25f * k, 4, 2 - 0.25f * k)).ToArray();
            (string Name, int Slots, int Order)[] jobs = [("whole", 8192, 0), ("pressed", 1024, 0), ("reversed", 1024, 1)];
            var runs = new ConcurrentDictionary<string, Run>();
            Parallel.ForEach(jobs, job =>
            {
                var store = new SplitRun(new SplitStoreShape { Slots = job.Slots }, reads, light, 0.3f) { Order = job.Order };
                store.Field(eyes[0], [new(Corner, Cell)], cells);
                store.Seen(seen);
                store.Frames(LadderSplitFrames);
                var taken = new List<float[]> { store.Gather() };
                foreach (var eye in eyes[1..])
                {
                    store.Field(eye, [new(Corner, Cell)], cells);
                    store.Frames(CorridorSplitFrames);
                    taken.Add(store.Gather());
                }
                runs[job.Name] = new([.. taken], store.Entries(0).Keys.ToHashSet(), store.Standing(), store.Rays, store.Shape.Bytes);
            });
            var (whole, pressed, reversed) = (runs["whole"], runs["pressed"], runs["reversed"]);
            var least = Enumerable.Range(0, eyes.Length).Min(e =>
                Enumerable.Range(0, reads.Length).Where(i => whole.Light[e][i] > 1e-4f).Min(i => pressed.Light[e][i] / whole.Light[e][i]));
            var cornerShare = Enumerable.Range(0, eyes.Length).Select(e => corner.Sum(i => pressed.Light[e][i]) / corner.Sum(i => whole.Light[e][i])).ToArray();
            var differ = pressed.Light.Zip(reversed.Light).Sum(z => z.First.Zip(z.Second).Count(v => v.First != v.Second));
            var said = $"the pressed pool's points keep {least:0.000} of their light at least, the corner's "
                + $"{cornerShare.Min():0.000} to {cornerShare.Max():0.000}, its largest step {CorridorSwings(pressed.Light).WorstStep:0.000} "
                + $"against {CorridorSwings(whole.Light).WorstStep:0.000}, with {string.Join("/", pressed.Standing)} probes standing "
                + $"against {string.Join("/", whole.Standing)}, {pressed.Rays} rays a frame against {whole.Rays}, "
                + $"{pressed.Bytes / 1048576.0:0.0} MB against {whole.Bytes / 1048576.0:0.0}, and the threads in reversed order "
                + $"stand {pressed.Kept.Except(reversed.Kept).Count() + reversed.Kept.Except(pressed.Kept).Count()} probes apart "
                + $"and read {differ} lights apart";
            output.WriteLine(said);
            Assert.True(least >= 0.5f && cornerShare.All(s => MathF.Abs(s - 1) <= 0.1f), said);
            Assert.True(pressed.Kept.SetEquals(reversed.Kept) && differ == 0, said);
        }
    }
}
