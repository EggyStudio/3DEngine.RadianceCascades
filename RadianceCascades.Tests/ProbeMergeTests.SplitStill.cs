using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// The split store held still over the ladder's lamp box, gathered at every frame as an engine
/// gathers, so the probes a point reads and the probes above lending them their light are asked for
/// while the point reads them (splitAskRead) and its light holds from frame to frame.
/// </summary>
public sealed partial class ProbeMergeTests
{
    // The most rays a way's kept light is the mean of, as the Slang SplitKeptRays.
    private const int SplitKeptRays = 256;

    // The parts a whole ray counts in a way's count and the bits that hold the frame's, as the
    // Slang SplitRayParts and SplitCountBits.
    private const uint SplitRayParts = 8;
    private const int SplitCountBits = 17;

    // The most frames a still reading runs before the rays its ways hold reach the fill.
    private const int StillMostFrames = 640;

    // The counts of frames a still reading starts a store from besides 0, one a program that draws
    // 60 frames a second passes in under half an hour and one near the most a uint holds, below it
    // by more frames than a reading runs.
    private const uint StillLateFrame = 100_000;
    private const uint StillLastFrame = uint.MaxValue - 1_000;

    // The light of an 8-bit pixel at 72 of 255 after sRGB's encoding, a dark pixel of a host's
    // still scene, at which a still reading counts its steps in levels.
    private static readonly float StillPixel = Decoded(72 / 255f);

    private static float Decoded(float e) => e <= 0.04045f ? e / 12.92f : MathF.Pow((e + 0.055f) / 1.055f, 2.4f);

    private static float Encoded(float x) => x <= 0.0031308f ? 12.92f * x : 1.055f * MathF.Pow(x, 1 / 2.4f) - 0.055f;

    // The lamp box held still at a configuration, each lit point spread over a square of dense a
    // side across a quarter unit of its face as an engine's pixels cover a face, seen and gathered
    // at every frame, each hit lit by what its surface reflects of the light the store gives it
    // (LitByItself), in a store of slots whose count of frames starts at first. The store runs
    // until the rays the lit points' corner probes hold along their lit ways reach fill at the
    // median, and frames more after that frame, with the light gathered at it and at each frame
    // after, the frame, the probes above at half the cell of the lit points' corners standing at a
    // frame's end, and of those asked for in the frame or for the frame after, gone or taken again
    // at the next frame, over every frame, the lit points' corners asked for at a frame's end and
    // at the end of the frame before left without their probe above at half the cell, over the
    // frames from the fill, the most of the corners a lit point reads standing at a frame's end and
    // of the probes above at half their cell standing then not asked for in the frame or for the
    // frame after, from the fill, each cascade's probes gone or taken again at the next frame and
    // of those the ones asked for, its most asks refused at a frame from the fill and before it
    // (SplitStoreShape.Refused), and the store at the last frame, the probes standing and asked for
    // in each cascade.
    private static (float[][] Light, int Fill, int LostUnderAny, int Lost, int Orphans, int Unasked, int UnaskedAbove, int[] LetGo, int[] AskedLetGo,
        int[] Refused, int[] RefusedFilling, int[] Standing, int[] Asked) SplitStill(Configuration configuration, int dense, int slots, int fill, int frames, uint first)
    {
        var each = LadderScenes().Single(s => s.Name == "a closed box with one lamp");
        var scene = configuration == Configuration.Module ? each : each.AtEngine!();
        var transport = TransportOf(each.Bounce!, LadderPoints(each).Points);
        var (points, lit) = LadderPoints(scene);
        (Vector3 Place, Vector3 Normal)[] gathered = [.. points[..lit].SelectMany(p =>
        {
            var (u, v) = Basis(p.Item2);
            return Enumerable.Range(0, dense * dense).Select(q => (scene.Bounce!.From(p.Item1 + 0.25f * (((q % dense + 0.5f) / dense - 0.5f) * u
                + ((q / dense + 0.5f) / dense - 0.5f) * v)), p.Item2));
        })];
        var store = new SplitRun(new SplitStoreShape { Slots = slots }, gathered, scene.Setting.CellLight!, scene.Setting.SkyLight, scene.Bounce!.Grid)
        {
            FieldCellLight = scene.Setting.FieldCascades is not null && !scene.Setting.LightByPlace,
            FirstFrame = first,
        };
        store.Field(scene.Eye, scene.Setting.FieldCascades ?? [new(Corner, Cell)], scene.Cells);
        store.Seen(SplitRun.Floats(gathered));
        store.LitByItself(Spread(transport, [.. transport.Albedo.Select(_ => 1f)]));
        var spacing = store.Shape.Spacing;
        var corners = gathered.SelectMany(p =>
        {
            var (x, y, z) = ((int)MathF.Floor(p.Place.X / spacing), (int)MathF.Floor(p.Place.Y / spacing), (int)MathF.Floor(p.Place.Z / spacing));
            return Enumerable.Range(0, 8).Select(o => (X: x + (o & 1), Y: y + ((o >> 1) & 1), Z: z + (o >> 2)));
        }).Distinct().ToArray();
        // The corners a lit point reads, by a trilinear weight above 0 as splitFinestLight weighs
        // them, which a point lying on a plane of the grid holds no weight on past it.
        var read = gathered.SelectMany(p =>
        {
            var q = p.Place / spacing;
            var (x, y, z) = ((int)MathF.Floor(q.X), (int)MathF.Floor(q.Y), (int)MathF.Floor(q.Z));
            var f = q - new Vector3(x, y, z);
            return Enumerable.Range(0, 8).Where(o => ((o & 1) == 0 ? 1 - f.X : f.X) * (((o >> 1) & 1) == 0 ? 1 - f.Y : f.Y)
                * ((o >> 2) == 0 ? 1 - f.Z : f.Z) > 0).Select(o => (X: x + (o & 1), Y: y + ((o >> 1) & 1), Z: z + (o >> 2)));
        }).ToHashSet();
        static (int X, int Y, int Z) Above((int X, int Y, int Z) cell) => ((cell.X + 1) >> 1, (cell.Y + 1) >> 1, (cell.Z + 1) >> 1);
        var (light, lostUnderAny, lost, orphans, unasked, unaskedAbove, at) = (new List<float[]>(), 0, 0, 0, 0, 0, -1);
        var askedBefore = new HashSet<(int X, int Y, int Z)>();
        var (underAny, under) = (new Dictionary<(int X, int Y, int Z), (int Entry, uint Asked, uint Taken)>(), new HashSet<(int X, int Y, int Z)>());
        var cascades = store.Shape.Cascades;
        var (letGo, askedLetGo, refused, refusedFilling) = (new int[cascades], new int[cascades], new int[cascades], new int[cascades]);
        var was = Enumerable.Range(0, cascades).Select(_ => new Dictionary<(int X, int Y, int Z), (int Entry, uint Asked, uint Taken)>()).ToArray();
        for (int f = 1; f <= (at < 0 ? StillMostFrames : at + frames); f++)
        {
            store.Frames(1);
            var gather = store.Gather();
            var now = Enumerable.Range(0, cascades).Select(store.Entries).ToArray();
            var asks = store.Refused();
            for (int c = 0; c < cascades; c++)
            {
                foreach (var (cell, probe) in was[c])
                    if (!now[c].TryGetValue(cell, out var stands) || stands.Entry != probe.Entry || stands.Taken != probe.Taken)
                        (letGo[c], askedLetGo[c]) = (letGo[c] + 1, askedLetGo[c] + (probe.Asked - (store.LastFrame - 1) <= 1 ? 1 : 0));
            }
            was = now;
            var (finest, above) = (now[0], now[1]);
            var gone = underAny.Where(kept => !above.TryGetValue(kept.Key, out var stands) || stands.Entry != kept.Value.Entry
                || stands.Taken != kept.Value.Taken).Select(kept => kept.Key).ToArray();
            (lostUnderAny, lost) = (lostUnderAny + gone.Length, lost + gone.Count(under.Contains));
            var standing = corners.Where(finest.ContainsKey).ToArray();
            underAny = standing.Select(Above).Distinct().Where(above.ContainsKey).ToDictionary(cell => cell, cell => above[cell]);
            var asked = standing.Where(corner => finest[corner].Asked - store.LastFrame <= 1).ToHashSet();
            under = [.. asked.Select(Above).Where(above.ContainsKey)];
            var held = new List<uint>();
            foreach (var corner in standing)
                for (int w = 0; w < SplitStoreShape.BaseWays; w++)
                {
                    var way = SplitStoreShape.BaseWays * finest[corner].Entry + w;
                    // A way taking frames alone after a change holds no rays, its count's upper
                    // bits the frames it has left so (SplitAloneBit), and a probe's way taking
                    // them from its taking holds those the low 8 bits of its squares count.
                    var count = store.RaySums[SplitStoreShape.SumUints * way + 1];
                    var upper = count >> SplitCountBits & 0xFFF;
                    if (store.Light[4 * way + 3] >= 0)
                        held.Add((count & 1u << 30) == 0 ? upper / SplitRayParts : (upper & 0x1FF) > 256 ? store.RaySums[SplitStoreShape.SumUints * way + 2] & 0xFF : 0);
                }
            held.Sort();
            if (at < 0 && held.Count > 0 && held[held.Count / 2] >= fill)
                at = f;
            var most = at > 0 ? refused : refusedFilling;
            for (int c = 0; c < cascades; c++)
                most[c] = Math.Max(most[c], asks[c]);
            if (at > 0)
            {
                light.Add(gather);
                orphans += asked.Count(corner => askedBefore.Contains(corner) && !above.ContainsKey(Above(corner)));
                var reading = standing.Where(read.Contains).ToArray();
                unasked = Math.Max(unasked, reading.Count(corner => !asked.Contains(corner)));
                unaskedAbove = Math.Max(unaskedAbove, reading.Select(Above).Distinct().Count(cell => above.TryGetValue(cell, out var stands)
                    && stands.Asked - store.LastFrame > 1));
            }
            askedBefore = asked;
        }
        return ([.. light], at, lostUnderAny, lost, orphans, unasked, unaskedAbove, letGo, askedLetGo, refused, refusedFilling, store.Standing(), store.AskedNow());
    }

    // The steps of each point's light from frame to frame over a still reading and its move from
    // the reading's first frame to its last, each in 8-bit levels of a pixel whose mean over the
    // reading sits at StillPixel, the 99th part and the worst, a point dark at every frame left
    // out.
    private static (float StepPart, float WorstStep, float MovePart, float WorstMove) StillLevels(float[][] light)
    {
        var (steps, moves) = (new List<float>(), new List<float>());
        for (int k = 0; k < light[0].Length; k++)
        {
            var mean = light.Average(frame => frame[k]);
            if (mean <= 0)
                continue;
            var levels = light.Select(frame => 255 * Encoded(StillPixel * frame[k] / mean)).ToArray();
            steps.AddRange(Enumerable.Range(1, levels.Length - 1).Select(s => MathF.Abs(levels[s] - levels[s - 1])));
            moves.Add(MathF.Abs(levels[^1] - levels[0]));
        }
        steps.Sort();
        moves.Sort();
        return (steps[(int)(0.99f * (steps.Count - 1))], steps[^1], moves[(int)(0.99f * (moves.Count - 1))], moves[^1]);
    }

    /// <summary>
    /// The lamp box held still on the split probes and gathered at every frame, a class of its own
    /// so xunit runs it beside the other tests of ProbeMergeTests, which it runs one after another,
    /// since it takes longer than most of them.
    /// </summary>
    public sealed class StillBox(ITestOutputHelper output)
    {
        [CpuKernelFact]
        public void A_Still_Lamp_Box_Gathered_At_Every_Frame_Asks_For_The_Probes_Its_Points_Read_And_Keeps_Their_Light()
        {
            // The lamp box held still in a store of 2048 slots, gathered at every frame as an
            // engine gathers. A point asks the probes it reads in the frame it reads them, and each
            // probe above that lends to one of them by a weight above 0 is asked with it up the
            // chain (splitAskRead, splitAboveLight), so no corner a lit point reads stands unasked
            // for the frame after, nor a probe above at half its cell, no probe asked is let go,
            // every corner asked at two frames running stands with its probe above past the fill,
            // no pool refuses an ask from the fill, and a point's light steps between frames by
            // under two levels at the 99th part. No pool presses here, so without the gather's asks
            // the light reads the same and the test fails by the asks alone. A probe keeps the
            // frames it was asked for and taken at, so the asks are read from a store whose count
            // of frames starts late too, and in the whole form near the most a uint holds. The
            // rays' ways turn on the frame's count, so the light of two first frames differs by the
            // draw, and so does the most a point moves, whose bound in the build's run stands above
            // the most read over first frames from 0 to near the last. The whole form runs where
            // RC_LADDER is set, since it takes over half an hour (RC_LADDER=.github/LADDER.md
            // dotnet test RadianceCascades.Tests --filter FullyQualifiedName~A_Still_Lamp_Box),
            // filling to half the kept rays at nine points a lit point and an eighth at one and
            // reading 60 frames, its steps and moves held under 1 and 6 levels at nine points and
            // 0.3 and 4 at one in 2048 slots and under 1 and 6 in 1024. Elsewhere, as in the
            // build's run, the form fills to a quarter of the kept rays and reads 16 frames, its
            // steps and moves held under 2 and 8.
            var whole = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER"));
            // Each case's configuration, points a side of a lit point's square, slots, fill and
            // first frame, with the bounds on the 99th parts of a point's steps and of its move.
            (Configuration Configuration, int Dense, int Slots, int Fill, uint First, (float Step, float Move) Bounds)[] cases = whole
                ? [(Configuration.Engine, 3, 2048, SplitKeptRays / 2, 0, (1f, 6f)), (Configuration.Engine, 1, 2048, SplitKeptRays / 8, 0, (0.3f, 4f)),
                    (Configuration.Module, 3, 2048, SplitKeptRays / 2, 0, (1f, 6f)), (Configuration.Module, 1, 2048, SplitKeptRays / 8, 0, (0.3f, 4f)),
                    (Configuration.Engine, 3, 1024, SplitKeptRays / 2, 0, (1f, 6f)), (Configuration.Module, 3, 1024, SplitKeptRays / 2, 0, (1f, 6f)),
                    (Configuration.Module, 3, 2048, SplitKeptRays / 2, StillLateFrame, (1f, 6f)), (Configuration.Module, 3, 2048, SplitKeptRays / 2, StillLastFrame, (1f, 6f))]
                : [(Configuration.Engine, 3, 2048, SplitKeptRays / 4, 0, (2f, 8f)), (Configuration.Module, 3, 2048, SplitKeptRays / 4, 0, (2f, 8f)),
                    (Configuration.Module, 3, 2048, SplitKeptRays / 4, StillLateFrame, (2f, 8f))];
            var frames = whole ? 60 : 16;
            var read = new (string Said, bool Holds)[cases.Length];
            Parallel.For(0, cases.Length, j =>
            {
                var (configuration, dense, slots, fill, first, bounds) = cases[j];
                var (light, at, lostUnderAny, lost, orphans, unasked, unaskedAbove, letGo, askedLetGo, refused, refusedFilling, standing, asked) = SplitStill(
                    configuration, dense, slots, fill, frames, first);
                var shape = new SplitStoreShape { Slots = slots };
                var said = $"at {configuration}'s configuration with {dense * dense} points a lit point in {slots} slots from frame {first}";
                if (at < 0)
                {
                    read[j] = ($"{said} the ways read hold under {fill} rays at the median after {StillMostFrames} frames", false);
                    return;
                }
                var (stepPart, worstStep, movePart, worstMove) = StillLevels(light);
                read[j] = ($"{said}, past the fill at frame {at}, a point's light steps {stepPart:0.000} 8-bit levels at the 99th part and "
                    + $"{worstStep:0.000} at worst between frames and moves {movePart:0.000} and {worstMove:0.000} over {frames} frames, its light {light[^1].Average():0.0000} on the mean at the last, "
                    + $"{lostUnderAny} probes above a lit point's corner lost under it and {lost} under one asked for, {orphans} corners asked for "
                    + $"at two frames running without their probe above, at most {unasked} corners and {unaskedAbove} probes above at half their cell "
                    + $"standing unasked for the frame after, {string.Join(", ", letGo)} "
                    + $"probes let go by cascade and {string.Join(", ", askedLetGo)} of them asked for, at most {string.Join(", ", refused)} asks "
                    + $"refused at a frame from the fill and {string.Join(", ", refusedFilling)} before it, the store standing {string.Join(", ", standing)} probes of pools of "
                    + $"{string.Join(", ", Enumerable.Range(0, shape.Cascades).Select(shape.PoolProbes))}, {string.Join(", ", asked)} asked for",
                    lost == 0 && orphans == 0 && unasked == 0 && unaskedAbove == 0 && askedLetGo.Sum() == 0 && refused.All(r => r == 0)
                        && stepPart < bounds.Step && movePart < bounds.Move);
            });
            foreach (var (said, _) in read)
                output.WriteLine(said);
            Assert.True(read.All(r => r.Holds), string.Join("; ", read.Where(r => !r.Holds).Select(r => r.Said)));
        }
    }
}
