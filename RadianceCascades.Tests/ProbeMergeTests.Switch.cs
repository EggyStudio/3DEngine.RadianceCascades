using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

public sealed partial class ProbeMergeTests
{
    /// <summary>
    /// The lamp switched and the sun stepped on the split probes, a class of its own so xunit runs
    /// its tests beside the other tests of ProbeMergeTests, which it runs one after another, since
    /// the lamp switched takes longer than most of them.
    /// </summary>
    public sealed class Switches(ITestOutputHelper output)
    {
        // The lamp wall's second lamp switched on and off and the court's sunlit strip stepped a
        // unit along it, at the module's configuration, each lit point seen by 16 by 16 points over
        // its quarter of a cell so its points crowd each probe as an engine's do. After 64 frames
        // in the light before, each of 48 frames' gather is read by its parts against the store's
        // own steady state in the light after, the mean of the last 16 of 112 frames there, and the
        // floor is how far those 16 lie from their mean at most. In a lamp's case given the box,
        // each frame's gather is read less a third store's over the steady store's at that frame,
        // point by point, the third copied from the steady store at the switch and let go over the
        // same box with no change, since a store let go with no change reads over a steady store
        // run as long, its ways' means holding only the frames after the let-go where the steady
        // store's still hold its first frames. Given the box the change lights, the room for a lamp
        // and the court for the sun as a binding names a light's reach, each way whose rays may
        // cross it lets what it kept go (keepSplitLight with changes), so the change lies within
        // 0.05 by frame 8 and stays, and the court's points' 90th part, which starts far since the
        // strip is a small part of its parts, falls below 0.2 of its start by frame 16. The strip
        // is small and few rays meet it, so that part holds how many rays a probe takes along its
        // ways let go and how long it takes them (SplitLetGoRays, traceSeenRays), and fails with a
        // fresh probe's count or with the ways' frames alone. Given SplitAgreeSpread alone, as an
        // engine whose ways take many rays a frame passes it, a way follows the change once its
        // frames' sum past its light reaches it, so a switched lamp lies within 0.05 by frame 16,
        // and the court's sun stepped is read by the test below. The floor stays under 0.02 each
        // way. The store's own, which keeps each way's history always, is read beside them. The
        // whole test runs where RC_LADDER is set, as in the ladder's run
        // (RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
        // FullyQualifiedName~A_Lamp_Switched). Elsewhere, as in the build's run, it reads given the
        // box alone after 16 frames in the light before, over 24 frames' gather against the mean of
        // the last 8 of 40 frames in the light after, in 341 seconds within the suite's run on four
        // of a desktop's slower cores (taskset -c 24-27 dotnet test RadianceCascades.Tests), since
        // the build's slowest system takes many times what a desktop takes over the 16 by 16 points
        // of each lit point.
        [CpuKernelFact]
        public void A_Lamp_Switched_Or_The_Sun_Stepped_On_The_Split_Probes_Given_The_Box_It_Lights_Shows_Within_8_Frames() =>
            Switched(whole: !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER")), sunGivenSpreads: false);

        // The court's sun stepped given SplitAgreeSpread alone, read as the test above reads it
        // where RC_LADDER is set, its points' 90th part under 0.7 of its start by frame 16. The
        // light the finest takes from above along each way of the second cascade follows the step
        // as the ways above each reach their spreads, and keeping those ways apart gives a point
        // the light of the way it looks along, a way still behind the step among them, where the
        // mean over the four blended it with three others, so the 90th part steps from 0.706 to
        // 0.494, under the bound by less than 0.002 (RC_LADDER=.github/LADDER.md dotnet test
        // RadianceCascades.Tests --filter FullyQualifiedName~The_Sun_Stepped).
        [CpuKernelFact]
        public void The_Sun_Stepped_On_The_Split_Probes_Given_Spreads_Brings_The_Courts_Points_Under_0_7_Of_Their_Start_By_Frame_16_Where_RC_LADDER_Is_Set()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER")))
                return;
            Switched(whole: true, sunGivenSpreads: true);
        }

        // Reads the cases of the two tests above, the court's sun stepped given spreads alone where
        // sunGivenSpreads is set and every other case where it is not.
        private void Switched(bool whole, bool sunGivenSpreads)
        {
            static float LampB(Vector3 p) => p.Y > 3.75f && p.X is > 1 and < 3 && MathF.Abs(p.Z) < 1 ? 5 : 0;
            static float Both(Vector3 p) => LampWallLight(p) + LampB(p);
            static float Stepped(Vector3 p) => p.Y < 0.25f && p.Z is > -0.5f and < 2.5f && MathF.Abs(p.X) < 7.25f ? 1 : 0;
            // Given the box, given the spreads of the Slang SplitAgreeSpread, or keeping each way's
            // history.
            var modes = whole ? new[] { "box", "spreads", "history" } : ["box"];
            (Vector3, Vector3) room = (new(-4, 0, -4), new(4, 4, 4)), court = (new(-7.25f, 0, -4), new(7.25f, 8, 4));
            var cases = modes.SelectMany(mode => new (string Name, string Mode, float Spread, Func<LadderScene> Scene, float[] Before, float[] After, (Vector3, Vector3) Box)[]
            {
                ("lamp on", mode, mode == "spreads" ? 5f : 0f, WallUnderALamp, CellLightBy(LampWallLight), CellLightBy(Both), room),
                ("lamp off", mode, mode == "spreads" ? 5f : 0f, WallUnderALamp, CellLightBy(Both), CellLightBy(LampWallLight), room),
                ("sun step", mode, mode == "spreads" ? 5f : 0f, ArcadeCourt, CellLightBy(CourtLight), CellLightBy(Stepped), court),
            }).Where(k => (k.Mode == "spreads" && k.Name == "sun step") == sunGivenSpreads).ToArray();
            var (After, Warm, Kept) = whole ? (48, 64, 16) : (24, 16, 8);
            const int Dense = 16;
            var read = new (string Said, bool Holds)[cases.Length];
            Parallel.For(0, cases.Length, j =>
            {
                var k = cases[j];
                var scene = k.Scene();
                var (points, lit) = LadderPoints(scene);
                (Vector3, Vector3)[] all = [.. points.Select(p => (scene.Bounce!.From(p.Item1), p.Item2))];
                var seen = SplitRun.Floats([.. points[..lit].SelectMany(p =>
                {
                    var (u, v) = Basis(p.Item2);
                    return Enumerable.Range(0, Dense * Dense).Select(q => (scene.Bounce!.From(p.Item1 + 0.25f * (((q % Dense + 0.5f) / Dense - 0.5f) * u
                        + ((q / Dense + 0.5f) / Dense - 0.5f) * v)), p.Item2));
                })]);
                Vector4[] field = scene.Setting.FieldCascades ?? [new(Corner, Cell)];
                SplitRun Made(float[] light)
                {
                    var store = new SplitRun(CorridorSplitShape, all, [.. light], scene.Setting.SkyLight)
                    {
                        FieldCellLight = scene.Setting.FieldCascades is not null && !scene.Setting.LightByPlace,
                        AgreeSpread = k.Spread,
                    };
                    store.Field(scene.Eye, field, scene.Cells);
                    store.Seen(seen);
                    return store;
                }
                float[] Taken(SplitRun store) => store.Gather()[..lit];
                // The steady store and the one read after the change run side by side, since each
                // runs on about one thread and the build's systems have four. In a lamp's case
                // given the box, a third store copied from the steady store at the switch and let
                // go over the same box with no change runs beside the steady store, which is then
                // gathered each frame from the switch as the other two are, since a gather asks for
                // the probes it reads for the frame after.
                bool third = k.Mode == "box" && k.Name != "sun step";
                var last = new List<float[]>();
                var (before, lights) = (Array.Empty<float>(), new float[After][]);
                var (steadyLights, letGo) = (new float[After][], new float[After][]);
                Parallel.Invoke(() =>
                {
                    var steady = Made(k.After);
                    steady.Frames(Warm);
                    var copy = third ? new SplitRun(steady) : null;
                    copy?.Changed(k.Box);
                    Parallel.Invoke(() =>
                    {
                        for (int f = 0; f < After; f++)
                        {
                            steady.Frames(1);
                            if (third || f >= After - Kept)
                                steadyLights[f] = Taken(steady);
                            if (f >= After - Kept)
                                last.Add(steadyLights[f]);
                        }
                    }, () =>
                    {
                        for (int f = 0; copy is not null && f < After; f++)
                        {
                            copy.Frames(1);
                            letGo[f] = Taken(copy);
                        }
                    });
                }, () =>
                {
                    var store = Made(k.Before);
                    store.Frames(Warm);
                    before = Taken(store);
                    store.Lit(k.After);
                    if (k.Mode == "box")
                        store.Changed(k.Box);
                    for (int f = 0; f < After; f++)
                    {
                        store.Frames(1);
                        lights[f] = Taken(store);
                    }
                });
                // Where the third store ran, the points' mean light over the steady store's, the
                // switched store's and the third's, at frame 8 and the last, and each frame's
                // gather less the third store's over the steady store's, point by point, so what a
                // let-go leaves over a steady store with no change is not read as the change's.
                float Net(float[][] of, int f) => Enumerable.Range(0, lit).Average(i => of[f][i] - steadyLights[f][i]);
                var nets = third ? $", its points' mean over the steady store {Net(lights, 7):0.0000} at frame 8 and {Net(lights, After - 1):0.0000} at {After}, "
                    + $"less the third store's {Net(letGo, 7):0.0000} and {Net(letGo, After - 1):0.0000}" : "";
                if (third)
                    lights = [.. lights.Select((l, f) => l.Select((v, i) => v - (letGo[f][i] - steadyLights[f][i])).ToArray())];
                var target = Enumerable.Range(0, lit).Select(i => last.Average(l => l[i])).ToArray();
                var targetParts = ByPart(scene, target);
                float PartOff(float[] light) => ByPart(scene, light).Select((v, p) => MathF.Abs(MathF.Log(MathF.Max(v, 1e-6f) / targetParts[p]))).Max();
                float PointOff(float[] light)
                {
                    var offs = Enumerable.Range(0, lit).Where(i => target[i] > 1e-4f)
                        .Select(i => MathF.Abs(MathF.Log(MathF.Max(light[i], 1e-5f) / target[i]))).Order().ToArray();
                    return offs[(int)(0.9 * (offs.Length - 1))];
                }
                var floor = last.Max(PartOff);
                var startPoints = PointOff(before);
                var (parts, pointsOff) = (lights.Select(PartOff).ToArray(), lights.Select(PointOff).ToArray());
                var within = Enumerable.Range(0, After).FirstOrDefault(f => parts[f..].All(o => o < 0.05f), -1);
                var holds = floor < 0.02f && k.Mode switch
                {
                    "box" => within >= 0 && within < 8 && (k.Name != "sun step" || pointsOff[15] < 0.2f * startPoints),
                    "spreads" => k.Name == "sun step" ? pointsOff[15] < 0.7f * startPoints : within >= 0 && within < 16,
                    _ => true,
                };
                read[j] = ($"{(k.Mode == "spreads" ? "given spreads" : k.Mode == "box" ? "given the box" : "keeping its history")} {k.Name} within 0.05 from frame {(within < 0 ? "none" : within + 1)}, {parts[0]:0.000} at frame 1, {parts[3]:0.000} at 4, "
                    + $"{parts[7]:0.000} at 8, {parts[15]:0.000} at 16 and {parts[After - 1]:0.000} at {After}, its points' 90th part {startPoints:0.000} "
                    + $"before and {pointsOff[15]:0.000} at 16, the floor {floor:0.000}{nets}", holds);
            });
            var said = string.Join("; ", read.Select(r => r.Said));
            output.WriteLine(said);
            Assert.True(read.All(r => r.Holds), said);
        }
    }
}
