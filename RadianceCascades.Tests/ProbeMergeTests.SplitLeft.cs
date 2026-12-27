using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

public sealed partial class ProbeMergeTests
{
    // Its own class, so its long row runs beside the others'.
    public sealed class SplitLeft(ITestOutputHelper output)
    {
        private const int Draws = 2, Warm = 192, Off = 8, On = 40, Read = 128;

        [CpuKernelFact]
        public void A_Lamp_Switched_While_Its_Faces_Are_Out_Of_View_Lights_The_Wall_In_View_As_A_Store_That_Saw_It_From_The_Start()
        {
            // The corridor's faces give back half the light they meet. The points about a second
            // lamp, far down the corridor, are seen until the store stands on them, and then the
            // faces on the corridor's other side alone, so the probes about the lamp stand out of
            // view while it goes off and comes on again. The wall in view takes their light by its
            // rays' hits. A probe whose ways a change let go with no point to send it rays would
            // stand without light, and a hit that finds it standing would read it dark, so each
            // quarter of the wall is read 128 frames after the lamp comes on against a store that
            // saw those faces alone from its first frame. That store's lamp is switched at the same
            // frames, since any store's light takes frames to come back after a switch, and a rule
            // for probes out of view brings a store no nearer than one that never held such probes.
            // The mean is over two draws of the rays, since the light of one store moves by nearly
            // the bound from draw to draw. Each quarter lies within a hundredth, room for a wall a
            // little under that store, since a change's marks alone free no probe, and no probe of
            // the finest cascade stands without light, which fails where none is freed. The rays
            // over those frames are written beside that store's with no bound on them, and so is
            // the floor, which reads brighter after the eye has turned whether the lamp is switched
            // or not. It runs where RC_LADDER is set alone, since it takes some twenty minutes
            // (RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
            // FullyQualifiedName~SplitLeft). The build holds the rule by the store's own test
            // (dotnet test RadianceCascades.Tests --filter
            // FullyQualifiedName~No_Point_Asks_For_Since_A_Change).
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER")))
                return;
            float[] Light(bool lit) => CellLightBy(p => CorridorLight(p) + (lit && p.Y > 3.25f && p.X is > -5.5f and < -4 && MathF.Abs(p.Z) < 0.75f ? 5 : 0));
            var (about, seen) = (CorridorSeenFaces(-7.5f, -2.5f), CorridorSeenFaces(2.5f, 7.5f));
            (Vector3 Place, Vector3 Normal)[] reads = [.. Enumerable.Range(0, seen.Length / 64).Select(i => 64 * i).Select(i =>
            {
                var n = new Vector3(seen[i + 4], seen[i + 5], seen[i + 6]);
                return (new Vector3(seen[i], seen[i + 1], seen[i + 2]) + n * 0.001f, n);
            })];
            // The floor's quarters along the corridor and then the wall's.
            int PartOf((Vector3 Place, Vector3 Normal) at) => (at.Normal.Y > 0.5f ? 0 : 4) + Math.Clamp((int)((at.Place.X - 2.5f) / 1.25f), 0, 3);
            var light = new double[2, Draws, 8];
            var (rays, dark) = (new long[2, Draws], new int[Draws]);
            Parallel.For(0, 2 * Draws, new ParallelOptions { MaxDegreeOfParallelism = 4 }, j =>
            {
                var (moved, draw) = (j / Draws, j % Draws);
                var store = new SplitRun(new SplitStoreShape { Slots = 4096 }, reads, Light(true), 1, new(Corner, Cell)) { FirstFrame = (uint)(100_000 * draw), RestFrames = 0 };
                store.Field(new(0, 1.5f, 0), [new(Corner, Cell)], CorridorModuleCells.Value);
                store.LitByItself([.. Enumerable.Repeat(0.5f / MathF.PI, Size * Size * Size)]);
                store.Seen(moved == 1 ? about : seen);
                store.Frames(Warm);
                store.Seen(seen);
                for (int f = 1; f <= On + Read; f++)
                {
                    if (f is Off or On)
                    {
                        store.Lit(Light(f == On));
                        store.Changed((new(-5.75f, 3, -1), new(-3.75f, 4, 1)));
                    }
                    store.Frames(1);
                    if (f > On)
                        rays[moved, draw] += store.Rays;
                }
                var gathered = store.Gather();
                for (int i = 0; i < reads.Length; i++)
                    light[moved, draw, PartOf(reads[i])] += gathered[i];
                if (moved == 1)
                    dark[draw] = store.Unlit();
            });
            var parts = Enumerable.Range(0, 8).Select(p => Enumerable.Range(0, Draws).Sum(k => light[1, k, p]) / Enumerable.Range(0, Draws).Sum(k => light[0, k, p]) - 1).Select(q => (float)q).ToArray();
            var sent = Enumerable.Range(0, Draws).Sum(k => rays[1, k]) / (double)Enumerable.Range(0, Draws).Sum(k => rays[0, k]);
            string By(float[] quarters) => string.Join(", ", quarters.Select(q => $"{q:+0.0000;-0.0000}"));
            var said = $"{Read} frames after a lamp switched out of view comes on again the wall in view lies {By(parts[4..])} by quarter from a store "
                + $"that saw it from the start and the floor {By(parts[..4])}, with {sent:0.000} of its rays and {string.Join(" and ", dark)} finest probes standing without light by draw";
            output.WriteLine(said);
            Assert.True(parts[4..].All(p => Math.Abs(p) < 0.01) && dark.All(d => d == 0), said);
        }
    }
}
