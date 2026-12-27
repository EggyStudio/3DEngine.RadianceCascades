using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

public sealed partial class ProbeMergeTests
{
    // Its own class, so its long row runs beside the others'.
    public sealed class SplitTurn(ITestOutputHelper output)
    {
        private const int Draws = 2, Warm = 96, Soon = 32, Late = 1000;

        [CpuKernelFact]
        public void The_Faces_An_Eye_Turns_To_Read_The_Light_Of_A_Store_That_Saw_Them_From_The_Start()
        {
            // The corridor's faces give back half the light they meet, and the eye turns once from
            // the faces on one side of its middle to those on the other. While those are out of
            // view the rays' hits ask for seeds on them, whose rays start from one place a probe
            // each. Probes of the cascades above that kept the seeds' light and stood on after the
            // turn would lend it to walls whose own points lead to others, and the faces turned to
            // would read brighter than their light for a thousand frames. So the floor and the
            // walls are each read against a store that saw both sides from its first frame, the
            // mean over two draws of the rays, within 1.5 hundredths of it 32 frames after the turn
            // and within one a thousand frames after. The points are gathered at every frame, as an
            // engine does, since the gather asks for the probes it reads. The rays each store sends
            // at its last frame are written beside them. It runs where RC_LADDER is set alone
            // (RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
            // FullyQualifiedName~SplitTurn). The build holds the rule by the store's own test
            // (dotnet test RadianceCascades.Tests --filter
            // FullyQualifiedName~That_Seeds_Alone_Led_To).
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER")))
                return;
            var light = CellLightBy(p => CorridorLight(p) + (p.Y > 3.25f && p.X is > -5.5f and < -4 && MathF.Abs(p.Z) < 0.75f ? 5 : 0));
            var (first, second) = (CorridorSeenFaces(-7.5f, -2.5f), CorridorSeenFaces(2.5f, 7.5f));
            (Vector3 Place, Vector3 Normal)[] reads = [.. Enumerable.Range(0, second.Length / 64).Select(i => 64 * i).Select(i =>
            {
                var n = new Vector3(second[i + 4], second[i + 5], second[i + 6]);
                return (new Vector3(second[i], second[i + 1], second[i + 2]) + n * 0.001f, n);
            })];
            var gathered = new double[2, Draws, 2, 2];
            var rays = new int[2, Draws];
            Parallel.For(0, 2 * Draws, new ParallelOptions { MaxDegreeOfParallelism = 4 }, j =>
            {
                var (turns, draw) = (j / Draws, j % Draws);
                var store = new SplitRun(new SplitStoreShape { Slots = 4096 }, reads, light, 1, new(Corner, Cell)) { FirstFrame = (uint)(100_000 * draw), RestFrames = 0 };
                store.Field(new(0, 1.5f, 0), [new(Corner, Cell)], CorridorModuleCells.Value);
                store.LitByItself([.. Enumerable.Repeat(0.5f / MathF.PI, Size * Size * Size)]);
                store.Seen(turns == 1 ? first : [.. first, .. second]);
                store.Frames(Warm);
                if (turns == 1)
                    store.Seen(second);
                for (int f = 1; f <= Late; f++)
                {
                    store.Frames(1);
                    var read = store.Gather();
                    for (int i = 0; f is Soon or Late && i < reads.Length; i++)
                        gathered[turns, draw, f == Soon ? 0 : 1, reads[i].Normal.Y > 0.5f ? 0 : 1] += read[i];
                }
                rays[turns, draw] = store.Rays;
            });
            var off = Enumerable.Range(0, 4).Select(q => Enumerable.Range(0, Draws).Sum(d => gathered[1, d, q / 2, q % 2]) / Enumerable.Range(0, Draws).Sum(d => gathered[0, d, q / 2, q % 2]) - 1).ToArray();
            var said = $"{Soon} frames after the eye turned the floor turned to lies {off[0]:+0.0000;-0.0000} and its walls {off[1]:+0.0000;-0.0000} from a store that saw them from the start, "
                + $"and {off[2]:+0.0000;-0.0000} and {off[3]:+0.0000;-0.0000} after {Late}, with {string.Join(" and ", Enumerable.Range(0, Draws).Select(d => rays[1, d]))} rays at the last frame "
                + $"by draw against {string.Join(" and ", Enumerable.Range(0, Draws).Select(d => rays[0, d]))}";
            output.WriteLine(said);
            Assert.True(off[..2].All(o => Math.Abs(o) < 0.015) && off[2..].All(o => Math.Abs(o) < 0.01), said);
        }
    }
}
