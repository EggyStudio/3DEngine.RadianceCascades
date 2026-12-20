using System.Numerics;
using Xunit;

namespace RadianceCascades.Tests;

/// <summary>
/// The probes a ray's hit asks for of the split store where none stands about it (askHitProbe),
/// traced from the seed the hit gave them (traceSeedRays), so faces no seen point lies on hold the
/// light their hits read.
/// </summary>
public sealed partial class ProbeMergeTests
{
    [CpuKernelFact]
    public void A_Closed_Room_Seen_At_Its_Floor_Alone_Holds_Split_Probes_Its_Hits_Seed_Over_Every_Face()
    {
        // A closed room 2 a side inside, each surface sending a light of 1 under a black sky and
        // reflecting a ten-thousandth of what the store gives its hits, so every hit asks for the
        // probe it reads, seen at points every quarter unit over its floor alone from the room's
        // middle. After 64 frames a hit at each point every eighth of a unit over its six faces
        // takes 1 of the store over pi, the walls and the ceiling from the probes their hits seeded
        // and the probes above those, which askCascadeProbes asks for although the hits of the seen
        // points' rays ask for the seeded probes for the frame after. Where the hits ask for none,
        // reflecting nothing, the floor's probes alone stand, and most hits on the walls and the
        // ceiling take none. The two stores run side by side, since each runs on about one thread
        // and the build's systems have four.
        var (seen, hits, cells) = ClosedRoom();
        float[] Read(float reflects)
        {
            var store = new SplitRun(CorridorSplitShape, hits, CellLightBy(_ => 1f), 0, new(Corner, Cell));
            store.Field(new(0, 1, 0), [new(Corner, Cell)], cells);
            store.Seen(seen);
            store.LitByItself([.. Enumerable.Repeat(reflects, Size * Size * Size)]);
            store.Frames(64);
            return [.. store.HitLights().Select(t => t / MathF.PI)];
        }
        var (seeded, unseeded) = (Array.Empty<float>(), Array.Empty<float>());
        Parallel.Invoke(() => seeded = Read(1e-4f), () => unseeded = Read(0));
        // The floor's hits are the first of each six, the walls' and the ceiling's the rest.
        var away = Enumerable.Range(0, hits.Length).Where(k => k % 6 != 0).ToArray();
        var line = $"the closed room's {hits.Length} hits from {seen.Length / 8} points seen on its floor read {seeded.Min():0.0000} to "
            + $"{seeded.Max():0.0000} with the hits asking, and {away.Count(k => unseeded[k] == 0)} of the {away.Length} on its walls and ceiling "
            + "none with the hits asking for nothing";
        output.WriteLine(line);
        Assert.True(seeded.All(q => Math.Abs(q - 1) <= 0.005f), line);
        Assert.True(away.Count(k => unseeded[k] == 0) > away.Length / 2, line);
    }

    // The closed room of the tests of the seeds, 2 a side inside and lit by every surface, its
    // points seen every quarter unit over its floor alone, its hits every eighth over its six
    // faces, the floor's first of each six, and the field of its walls.
    private static (float[] Seen, (Vector3, Vector3)[] Hits, float[] Cells) ClosedRoom()
    {
        const float w = Wall;
        (Vector3, Vector3)[] boxes =
        [
            (new(-1 - w, -w, -1 - w), new(1 + w, 0, 1 + w)), (new(-1 - w, 2, -1 - w), new(1 + w, 2 + w, 1 + w)),
            (new(-1 - w, 0, -1 - w), new(-1, 2, 1 + w)), (new(1, 0, -1 - w), new(1 + w, 2, 1 + w)),
            (new(-1, 0, -1 - w), new(1, 2, -1)), (new(-1, 0, 1), new(1, 2, 1 + w)),
        ];
        var triangles = boxes.SelectMany((box, i) => Cuboid(box.Item1, box.Item2, i + 1)).ToList();
        const float off = 0.001f;
        static List<(Vector3, Vector3)> Faces(float step, bool floorAlone)
        {
            var faces = new List<(Vector3, Vector3)>();
            for (var a = -1 + step / 2; a < 1; a += step)
                for (var b = -1 + step / 2; b < 1; b += step)
                {
                    faces.Add((new(a, off, b), Vector3.UnitY));
                    if (floorAlone)
                        continue;
                    faces.Add((new(a, 2 - off, b), -Vector3.UnitY));
                    faces.Add((new(-1 + off, b + 1, a), Vector3.UnitX));
                    faces.Add((new(1 - off, b + 1, a), -Vector3.UnitX));
                    faces.Add((new(a, b + 1, -1 + off), Vector3.UnitZ));
                    faces.Add((new(a, b + 1, 1 - off), -Vector3.UnitZ));
                }
            return faces;
        }
        return (SplitRun.Floats([.. Faces(0.25f, true)]), [.. Faces(0.125f, false)], FieldCascade(triangles, Corner, Cell));
    }

    [CpuKernelFact]
    public void The_Split_Store_Lit_By_Itself_Reads_The_Same_Light_Whatever_Order_Its_Passes_Threads_Run_In()
    {
        // The closed room seen at its floor alone, each surface reflecting half of what the store
        // gives its hits, so the hits seed probes over the walls and the ceiling and the light
        // bounces between them, read after 32 frames with each pass's threads run in their own
        // order, the last first, and those of odd index before those of even. A device's dispatch
        // runs a pass's threads in no fixed order and an engine reads a frame against the one
        // before and one run against another, so each hit's light, each point's gathered light and
        // the probes standing in each cascade are the same to the bit in each order. The three
        // stores run side by side, since each runs on about one thread and the build's systems have
        // four.
        var (seen, hits, cells) = ClosedRoom();
        (float[] Hits, float[] Gathered, int[] Standing) Read(int order)
        {
            var store = new SplitRun(CorridorSplitShape, hits, CellLightBy(_ => 1f), 0, new(Corner, Cell)) { Order = order };
            store.Field(new(0, 1, 0), [new(Corner, Cell)], cells);
            store.Seen(seen);
            store.LitByItself([.. Enumerable.Repeat(0.5f, Size * Size * Size)]);
            store.Frames(32);
            return (store.HitLights(), store.Gather(), store.Standing());
        }
        var all = new (float[] Hits, float[] Gathered, int[] Standing)[3];
        Parallel.For(0, all.Length, order => all[order] = Read(order));
        var (own, reads) = (all[0], all[1..]);
        static int Apart(float[] a, float[] b) => a.Zip(b).Count(q => BitConverter.SingleToInt32Bits(q.First) != BitConverter.SingleToInt32Bits(q.Second));
        var line = string.Join("; ", reads.Select((r, k) => $"order {k + 1} reads {Apart(own.Hits, r.Hits)} of {hits.Length} hits and "
            + $"{Apart(own.Gathered, r.Gathered)} points gathered apart from the threads' own, standing {string.Join(", ", r.Standing)} "
            + $"against {string.Join(", ", own.Standing)}"));
        output.WriteLine(line);
        Assert.True(reads.All(r => Apart(own.Hits, r.Hits) == 0 && Apart(own.Gathered, r.Gathered) == 0
            && r.Standing.SequenceEqual(own.Standing)), line);
    }

    // The frames the store lit by itself runs over a ladder's scene, and those it gathers after.
    private static readonly int[] SelfLitFrames = [128, 256, 512];

    // The bytes a case of the store lit by itself holds at its peak in the runtime's count, its
    // store and the arrays its scene's trace and seen points hold beside it, with three tenths of
    // the store over the store for those arrays and the ones its frames build.
    private static long SelfLitCaseBytes => CorridorSplitShape.Bytes * 13 / 10;

    // The cases of the store lit by itself that run side by side, as many as the bytes free hold
    // at SelfLitCaseBytes each and one at least.
    private static int SelfLitCasesAtOnce(int cases, long free) => (int)Math.Clamp(free / SelfLitCaseBytes, 1, cases);

    // The cases of the store lit by itself side by side hold within the bytes free, as many as
    // they hold and one where they hold none. Under a bound of 16 GiB, three quarters of which the
    // runtime may take, the ladder's eleven scenes at two configurations hold more than it, so
    // fewer than all go at once, and under a bound of 24 GiB all do.
    [Fact]
    public void The_Split_Store_Lit_By_Itself_Runs_No_More_Cases_At_Once_Than_The_Bytes_Free_Hold()
    {
        static long Runtime(long bound) => bound * 3 / 4;
        const int cases = 22;
        Assert.True(cases * SelfLitCaseBytes > Runtime(16L << 30));
        var fewer = SelfLitCasesAtOnce(cases, Runtime(16L << 30));
        Assert.True(fewer < cases && fewer * SelfLitCaseBytes <= Runtime(16L << 30) && (fewer + 1) * SelfLitCaseBytes > Runtime(16L << 30));
        Assert.Equal(cases, SelfLitCasesAtOnce(cases, Runtime(24L << 30)));
        Assert.Equal(1, SelfLitCasesAtOnce(cases, 0));
    }

    // Where RC_LADDER is set, one store over each of the ladder's scenes at each configuration,
    // seen at its lit points alone, each by 4 by 4 points over its quarter of a cell as an engine's
    // pixels see it, lit by itself, each hit taking its surface's own light and what the surface
    // reflects of the light the store gives it (splitHitLight) and each hit of a seen point's ray
    // asking for the probe it reads (askHitProbe), so the faces a step out of the eye's view hold
    // the probes those hits seed. Each part's light over the light traced at the steady state of
    // the bounce is read after 128, 256 and 512 frames, with the leak into the dark room, which
    // stays under 0.002 of the lit room's light. The cases go side by side as far as the bytes free
    // hold them at SelfLitCaseBytes each (RC_LADDER=.github/LADDER.md dotnet test
    // RadianceCascades.Tests --filter FullyQualifiedName~The_Split_Store_Lit_By_Itself).
    [CpuKernelFact]
    public void The_Split_Store_Lit_By_Itself_Reads_The_Ladders_Scenes_Seen_At_Their_Points_Alone_Where_RC_LADDER_Is_Set()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER")))
            return;
        const int dense = 4;
        var cases = (from each in LadderScenes() from configuration in new[] { Configuration.Module, Configuration.Engine }
                     select (each, configuration)).ToArray();
        var read = new (string Said, float Leak)[cases.Length];
        Parallel.For(0, cases.Length, new ParallelOptions { MaxDegreeOfParallelism = SelfLitCasesAtOnce(cases.Length, RuntimeBytesFree()) }, j =>
        {
            var (each, configuration) = cases[j];
            var scene = configuration == Configuration.Module ? each : each.AtEngine!();
            var (tracedPoints, tracedLit) = LadderPoints(each);
            var transport = TransportOf(each.Bounce!, tracedPoints);
            var (steady, _, _, _) = TracedLoop(transport, [.. tracedPoints.Select(p => each.Traced(p.Item1, p.Item2))], tracedLit);
            var tracedSteady = ByPart(each, steady);
            var (points, lit) = LadderPoints(scene);
            var seen = SplitRun.Floats([.. points[..lit].SelectMany(p =>
            {
                var (u, v) = Basis(p.Item2);
                return Enumerable.Range(0, dense * dense).Select(q => (scene.Bounce!.From(p.Item1 + 0.25f * (((q % dense + 0.5f) / dense - 0.5f) * u
                    + ((q / dense + 0.5f) / dense - 0.5f) * v)), p.Item2));
            })]);
            var store = new SplitRun(CorridorSplitShape, [.. points.Select(p => (scene.Bounce!.From(p.Item1), p.Item2))], scene.Setting.CellLight!,
                scene.Setting.SkyLight, scene.Bounce!.Grid)
            {
                FieldCellLight = scene.Setting.FieldCascades is not null && !scene.Setting.LightByPlace,
            };
            store.Field(scene.Eye, scene.Setting.FieldCascades ?? [new(Corner, Cell)], scene.Cells);
            store.Seen(seen);
            store.LitByItself(Spread(transport, [.. transport.Albedo.Select(_ => 1f)]));
            var (said, run, leak) = (new List<string>(), 0, 0f);
            foreach (var frames in SelfLitFrames)
            {
                store.Frames(frames - run);
                run = frames;
                var light = store.Gather();
                var distances = ByPart(scene, light).Select((sum, p) => MathF.Abs(MathF.Log(sum / tracedSteady[p]))).ToArray();
                leak = scene.Dark is null ? 0 : light[lit..].Average() / steady[..tracedLit].Average();
                said.Add($"{distances.Average():0.000} mean and {distances.Max():0.000} worst at frame {frames}");
            }
            var ratios = ByPart(scene, store.Gather()).Select((sum, p) => $"{scene.Parts[p].Name} {sum / tracedSteady[p]:0.000}");
            read[j] = ($"{configuration}'s {each.Name}: {string.Join(", ", said)}, {string.Join(", ", ratios)} at the last, "
                + $"leak {leak:0.00000}, standing {string.Join(", ", store.Standing())}, asked with no entry {string.Join(", ", store.Short())}, "
                + $"the finest asked {store.Asked()}", leak);
        });
        foreach (var (said, _) in read)
            output.WriteLine(said);
        Assert.True(read.All(r => r.Leak < 0.002f), string.Join("; ", read.Select(r => r.Said)));
    }
}
