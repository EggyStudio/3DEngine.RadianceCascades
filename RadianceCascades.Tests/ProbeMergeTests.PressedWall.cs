using System.Diagnostics;
using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

public sealed partial class ProbeMergeTests
{
    /// <summary>
    /// A lit room beside a dark one through a wall of one cell, read where the finest pool of the
    /// split store holds no probe for some of the points, a class of its own so xunit runs its test
    /// beside the other tests of ProbeMergeTests, which it runs one after another.
    /// </summary>
    public sealed class PressedWall(ITestOutputHelper output)
    {
        // The most of the lit room's mean light a point of the dark room may take, the ladder's
        // bound on its leak.
        private const float MostLeak = 0.002f;

        // The frames the light is read after, a few and a ladder's round.
        private static readonly int[] Frames = [16, LadderSplitFrames];

        [CpuKernelFact]
        public void No_Light_Passes_A_Wall_Of_One_Cell_To_A_Point_Whose_Finest_Probes_Do_Not_Stand()
        {
            // The ladder's two rooms at both configurations. A point none of whose finest probes
            // stands reads the cascades above, whose probes stand farther apart than the wall is
            // thick, so one past the wall is among the nearest to a point by it, and the point
            // takes light only of the probes it sees. The dark room's points stand without a
            // finest probe where the lit room alone is seen, since none asks for one, and where
            // the points of both rooms ask for more than the pool holds. Every point of the lit
            // room is lit, so each of those without a finest probe reads some light. The views
            // that see one place in every few of both rooms press smaller pools about as far, and
            // run where RC_LADDER is set. A pool under 1,024 slots holds five cascades at most.
            (string Name, int Slots, int Every)[] jobs = [("the lit room alone seen", 1024, 0), ("both rooms seen", 1024, 1)];
            if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER")))
                jobs = [.. jobs, ("a third of both rooms seen", 1024, 3), ("a fifth of both rooms seen", 512, 5), ("a tenth of both rooms seen", 256, 10)];
            var each = LadderScenes().Single(s => s.Dark is not null);
            var transport = TransportOf(each.Bounce!, LadderPoints(each).Points);
            var cases = (from configuration in new[] { Configuration.Module, Configuration.Engine } from job in jobs select (configuration, job)).ToArray();
            var reads = new (string Said, bool Holds)[cases.Length];
            Parallel.For(0, cases.Length, j =>
            {
                var time = Stopwatch.StartNew();
                var (configuration, job) = cases[j];
                var scene = configuration == Configuration.Module ? each : each.AtEngine!();
                var (points, lit) = LadderPoints(scene);
                (Vector3 Place, Vector3 Normal)[] gathered = [.. points.Select(p => (scene.Bounce!.From(p.Item1), p.Item2))];
                var store = new SplitRun(new SplitStoreShape { Slots = job.Slots, Cascades = job.Slots < 1024 ? 5 : 6 }, gathered, scene.Setting.CellLight!,
                    scene.Setting.SkyLight)
                {
                    FieldCellLight = scene.Setting.FieldCascades is not null && !scene.Setting.LightByPlace,
                };
                store.Field(scene.Eye, scene.Setting.FieldCascades ?? [new(Corner, Cell)], scene.Cells);
                store.Seen(SplitRun.Floats(job.Every == 0 ? [.. gathered[..lit], .. transport.Places.Where(p => p.Item1.X < 0)]
                    : [.. gathered, .. transport.Places.Where((_, i) => i % job.Every == 0)]));
                var (said, holds, run, refused) = (new List<string>(), true, 0, 0);
                foreach (var frames in Frames)
                {
                    store.Frames(frames - run);
                    run = frames;
                    var light = store.Gather();
                    var finest = store.Entries(0);
                    refused = store.Refused()[0];
                    var (litLight, darkLight) = (light[..lit].Average(), light[lit..].Max());
                    // The points that read no light, those with a finest probe about them apart
                    // from those without, whose light the cascades above alone give.
                    var none = Enumerable.Range(0, lit).Where(i => light[i] <= 0).ToLookup(i => Finest(gathered[i].Place / store.Shape.Spacing).Any(finest.ContainsKey));
                    said.Add($"after {frames} frames a dark point takes {darkLight / litLight:0.00000} of the lit room's mean at most, {none[false].Count()} lit points "
                        + $"without a finest probe read no light{Places(none[false])} and {none[true].Count()} with one{Places(none[true])}");
                    holds &= darkLight <= MostLeak * litLight && !none[false].Any();
                    string Places(IEnumerable<int> at) => string.Concat(at.Select(i => $" ({points[i].Item1.X:0.00}, {points[i].Item1.Y:0.00}, {points[i].Item1.Z:0.00})"));
                }
                reads[j] = ($"{configuration}'s, {job.Name} at {job.Slots} slots, {string.Join(", ", said)}, {string.Join("/", store.Standing())} probes standing "
                    + $"and {string.Join("/", store.Refused())} refused, {time.Elapsed.TotalSeconds:0} s", holds && (job.Every == 0 || refused > 0));
            });
            foreach (var (said, _) in reads)
                output.WriteLine(said);
            Assert.True(reads.All(r => r.Holds), string.Join("; ", reads.Where(r => !r.Holds).Select(r => r.Said)));
        }

        // The cells of the finest probes about a place in the finest spacings that hold a trilinear
        // weight for it, a place on a plane of the grid holding none for those past it.
        private static IEnumerable<(int X, int Y, int Z)> Finest(Vector3 q)
        {
            var (x, y, z) = ((int)MathF.Floor(q.X), (int)MathF.Floor(q.Y), (int)MathF.Floor(q.Z));
            var f = q - new Vector3(x, y, z);
            return Enumerable.Range(0, 8).Where(o => ((o & 1) == 0 ? 1 - f.X : f.X) * (((o >> 1) & 1) == 0 ? 1 - f.Y : f.Y) * ((o >> 2) == 0 ? 1 - f.Z : f.Z) > 0)
                .Select(o => (x + (o & 1), y + ((o >> 1) & 1), z + (o >> 2)));
        }
    }
}
