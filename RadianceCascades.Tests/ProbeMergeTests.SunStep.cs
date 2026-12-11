using System.Globalization;
using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// The court under the sun stepped an hour either way, its bounce carried by the split store from
/// frame to frame, read by the frame from which its parts lie within a 20th of the light the store
/// settles to and by the grain about each part at each frame, under the rules a way may keep its
/// light by after the step (keepSplitLight).
/// </summary>
public sealed partial class ProbeMergeTests
{
    // The way toward the sun at an hour of the day, at latitude 35 and the sun's declination 15,
    // +x east, +y up and +z north.
    private static Vector3 SunAt(float hour)
    {
        var (latitude, declination, angle) = (35 * MathF.PI / 180, 15 * MathF.PI / 180, (hour - 12) * 15 * MathF.PI / 180);
        return Vector3.Normalize(new(-MathF.Cos(declination) * MathF.Sin(angle),
            MathF.Sin(latitude) * MathF.Sin(declination) + MathF.Cos(latitude) * MathF.Cos(declination) * MathF.Cos(angle),
            MathF.Sin(declination) * MathF.Cos(latitude) - MathF.Cos(declination) * MathF.Sin(latitude) * MathF.Cos(angle)));
    }

    private static bool InsideBoxes((Vector3 Low, Vector3 High)[] boxes, Vector3 p) =>
        boxes.Any(b => p.X > b.Low.X && p.X < b.High.X && p.Y > b.Low.Y && p.Y < b.High.Y && p.Z > b.Low.Z && p.Z < b.High.Z);

    // The light a cell of the court sends by its middle's place under a sun of 7.5 at an hour, the
    // mean over the faces of the boxes beside it of what each reflects where the cell's middle sees
    // the sun, Albedo over pi of the sun by its cosine on the face.
    private static Func<Vector3, float> SunLitCourt(float hour)
    {
        var sun = SunAt(hour);
        return p =>
        {
            if (InsideBoxes(CourtBoxes, p))
                return 0;
            var (sum, faces) = (0f, 0);
            foreach (var d in new[] { Vector3.UnitX, -Vector3.UnitX, Vector3.UnitY, -Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitZ })
            {
                if (!InsideBoxes(CourtBoxes, p + d * Cell))
                    continue;
                faces++;
                var c = Vector3.Dot(-d, sun);
                if (c > 0 && FirstBox(CourtBoxes, p, sun) == float.MaxValue)
                    sum += Albedo / MathF.PI * 7.5f * c;
            }
            return faces > 0 ? sum / faces : 0;
        };
    }

    // The court read on its long walls' middle 7, low within the arcades and high above them, and
    // on its floor's middle 7 by 5, every point a unit from the next.
    private static LadderScene SunCourt()
    {
        (Vector3, Vector3)[] Walls(float from) =>
        [
            .. Grid(new(-3, from, -4 + OnFace), Vector3.UnitX, 7, Vector3.UnitY, 3, Vector3.UnitZ),
            .. Grid(new(-3, from, 4 - OnFace), Vector3.UnitX, 7, Vector3.UnitY, 3, -Vector3.UnitZ),
        ];
        return BoxScene("a court under the sun", CourtBoxes, SunLitCourt(14), 0, new(new(-3.5f, 0.5f, -3.5f), 1, 8, 8, 8, NearTexels, 2),
            [("low wall", Walls(0.5f)), ("high wall", Walls(4.5f)), ("floor", Grid(new(-3, OnFace, -2), Vector3.UnitX, 7, Vector3.UnitZ, 5, Vector3.UnitY))],
            center: new Vector3(0, 4, 0));
    }

    // The court's south wall, its floor and its north wall unfolded into one picture over the
    // court's middle 7 along x, ViewCell a pixel, the south wall from its top down, the floor from
    // south to north and the north wall from its foot up, each pixel's point a hundredth off its
    // face, and none where the point lies within a box, as where the arcades' roofs meet the walls.
    private const float ViewCell = 1 / 16f;
    private const int ViewWide = 112, WallHigh = 120, FloorDeep = 128;

    private static ((Vector3 Place, Vector3 Normal)[] Points, int[] Pixels) CourtUnfolded()
    {
        var (points, pixels) = (new List<(Vector3, Vector3)>(), new List<int>());
        for (int j = 0; j < 2 * WallHigh + FloorDeep; j++)
            for (int i = 0; i < ViewWide; i++)
            {
                var x = -3.5f + (i + 0.5f) * ViewCell;
                (Vector3 Place, Vector3 Normal) at = j < WallHigh ? (new(x, 7.5f - (j + 0.5f) * ViewCell, -4 + 0.01f), Vector3.UnitZ)
                    : j < WallHigh + FloorDeep ? (new(x, 0.01f, -4 + (j - WallHigh + 0.5f) * ViewCell), Vector3.UnitY)
                    : (new(x, (j - WallHigh - FloorDeep + 0.5f) * ViewCell, 4 - 0.01f), -Vector3.UnitZ);
                if (InsideBoxes(CourtBoxes, at.Place))
                    continue;
                points.Add(at);
                pixels.Add(j * ViewWide + i);
            }
        return ([.. points], [.. pixels]);
    }

    // Writes the light given at each pixel as a PFM of linear light, none at pixels left out.
    private static void WritePfm(string path, int wide, int high, int[] pixels, float[] light)
    {
        var image = new float[wide * high];
        for (int k = 0; k < pixels.Length; k++)
            image[pixels[k]] = light[k];
        using var file = File.Create(path);
        file.Write(System.Text.Encoding.ASCII.GetBytes($"Pf\n{wide} {high}\n-1.0\n"));
        // A PFM's rows run from the bottom up, little-endian where its scale is negative.
        for (int j = high - 1; j >= 0; j--)
            for (int i = 0; i < wide; i++)
            {
                var bytes = BitConverter.GetBytes(image[j * wide + i]);
                if (!BitConverter.IsLittleEndian)
                    Array.Reverse(bytes);
                file.Write(bytes);
            }
    }

    /// <summary>
    /// The court's sun stepped an hour either way, a class of its own so xunit runs it beside the
    /// other tests of ProbeMergeTests, which it runs one after another, since it takes longer than
    /// most of them.
    /// </summary>
    public sealed class SunSteps(ITestOutputHelper output)
    {
        // The court's sun stepped from 14 to 13 and to 15, the store warmed 512 frames under the
        // sun at 14 and each step read over 48 frames under each rule against the mean of the last
        // 16 of 640 frames a store gives under the sun after. Given the court as changed, the
        // store's own rule, which lets each way the step crosses go, takes each of the
        // SplitAloneFrames frames from the step alone and weighs the frames from the last of them
        // alike, brings the worst part to 0.008 and 0.012 by frame 8, within a 20th from frames 2
        // and 5, and the drop with its frames weighed alike to 0.009 and 0.050, from frames 2 and
        // 9. Each frame taken alone holds the grain of its own few rays, so the store's rule reads
        // a grain of 0.043 and 0.039 at frame 8, and the mean of the frames from the last of them
        // brings it to 0.019 and 0.022 by frame 16, held under 0.030 and 0.053, where the drop
        // alone reads 0.022 and 0.051 at frame 8 and 0.017 and 0.032 at frame 16. The restart on
        // spreads reads 0.101 and 0.373 at frame 8 and the kept history 0.124 and 0.445, the first
        // within a 20th from frame 45 under the sun at 13 and the second at neither hour by frame
        // 48. A settled store's last frames lie within 0.0003 of their mean by part with a grain of
        // 0.0008 at most, though they share their rays with that mean, and a store of 256 rays a
        // way read against one settled apart reads a grain of 0.003. The court standing still with
        // every way let go under the store's rule reads a grain of 0.042 at frame 8 and 0.022 at
        // frame 16, so the few rays a fresh way holds give about all of the grain at both hours (by
        // readings not committed). The whole test takes 4,690 seconds on 16 of a desktop's cores,
        // since a store lit by itself asks for every probe its hits read, and 16 frames before the
        // step and 40 after took 307 seconds on four cores and left the stores unsettled, so it
        // runs where RC_LADDER is set (RC_LADDER=.github/LADDER.md dotnet test
        // RadianceCascades.Tests --filter FullyQualifiedName~The_Courts_Sun_Stepped). Where
        // RC_PICTURES names a folder it writes there the court unfolded at frame 8 as PFMs and the
        // layouts of its two sheets, drawn by the Tools module's chart.py and sheet.py.
        [CpuKernelFact]
        public void The_Courts_Sun_Stepped_An_Hour_Either_Way_Brings_Its_Bounce_Within_A_20th_Of_Its_Settled_Light_By_Frame_8_Where_RC_LADDER_Is_Set()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER")))
                return;
            const int Warm = 512, Settle = 640, Kept = 16, After = 48, Dense = 16;
            string[] rules = ["history", "spreads", "drop", "store"];
            var folder = Environment.GetEnvironmentVariable("RC_PICTURES");
            var pictures = !string.IsNullOrEmpty(folder);
            var scene = SunCourt();
            var (points, lit) = LadderPoints(scene);
            var transport = TransportOf(scene.Bounce!, points);
            (Vector3, Vector3)[] all = [.. points.Select(p => (scene.Bounce!.From(p.Item1), p.Item2))];
            var seen = SplitRun.Floats([.. points[..lit].SelectMany(p =>
            {
                var (u, v) = Basis(p.Item2);
                return Enumerable.Range(0, Dense * Dense).Select(q => (scene.Bounce!.From(p.Item1 + 0.25f * (((q % Dense + 0.5f) / Dense - 0.5f) * u
                    + ((q / Dense + 0.5f) / Dense - 0.5f) * v)), p.Item2));
            })]);
            var share = Spread(transport, [.. transport.Albedo.Select(_ => 1f)]);
            (Vector3, Vector3) court = (new(-7.25f, 0, -4), new(7.25f, 8, 4));
            var (view, pixels) = CourtUnfolded();
            SplitRun Made(float hour)
            {
                var store = new SplitRun(CorridorSplitShape, all, CellLightBy(SunLitCourt(hour)), scene.Setting.SkyLight, scene.Bounce!.Grid);
                store.Field(scene.Eye, [new(Corner, Cell)], scene.Cells);
                store.Seen(seen);
                store.LitByItself(share);
                return store;
            }
            float[] Taken(SplitRun store) => store.Gather()[..lit];
            // The light each pixel's face sends of the bounce, gathered by a copy of the store so
            // the probes the pixels ask for do not move the store.
            float[] Viewed(SplitRun store) => [.. new SplitRun(store, view).Gather().Select(v => Albedo / MathF.PI * v)];

            // The store under the sun at 14 and the stores it settles to under the sun at 13 and at
            // 15, each the mean of its last frames, side by side.
            int[] hours = [13, 15];
            var settled = new (float[] Light, List<float[]> Last, float[] View)[hours.Length];
            SplitRun before = null!;
            Parallel.For(0, hours.Length + 1, j =>
            {
                if (j == hours.Length)
                {
                    before = Made(14);
                    before.Frames(Warm);
                    return;
                }
                var store = Made(hours[j]);
                store.Frames(Settle - Kept);
                var last = new List<float[]>();
                for (int f = 0; f < Kept; f++)
                {
                    store.Frames(1);
                    last.Add(Taken(store));
                }
                settled[j] = (Enumerable.Range(0, lit).Select(i => last.Average(l => l[i])).ToArray(), last, pictures ? Viewed(store) : []);
            });

            var partOf = new int[lit];
            for (int p = 0, first = 0; p < scene.Parts.Length; first += scene.Parts[p].Points.Length, p++)
                for (int i = first; i < first + scene.Parts[p].Points.Length; i++)
                    partOf[i] = p;
            static float Ninetieth(IEnumerable<float> values)
            {
                var ordered = values.Order().ToArray();
                return ordered[(int)(0.9 * (ordered.Length - 1))];
            }
            // The most a part's light lies from its settled light, and the 90th part of how far
            // each point's lies from its settled light past its part's, each in the log of its
            // ratio.
            (float Part, float Grain) Off(float[] light, float[] target)
            {
                var targetParts = ByPart(scene, target);
                var part = ByPart(scene, light).Select((v, p) => MathF.Abs(MathF.Log(MathF.Max(v, 1e-6f) / targetParts[p]))).Max();
                var use = Enumerable.Range(0, lit).Where(i => target[i] > 1e-4f).ToArray();
                var r = new float[lit];
                foreach (var i in use)
                    r[i] = MathF.Log(MathF.Max(light[i], 1e-5f) / target[i]);
                var mean = Enumerable.Range(0, scene.Parts.Length).Select(p => use.Where(i => partOf[i] == p).Select(i => r[i]).DefaultIfEmpty(0).Average()).ToArray();
                return (part, Ninetieth(use.Select(i => MathF.Abs(r[i] - mean[partOf[i]]))));
            }

            // Each step read from the store at 14 under each rule side by side, keeping each way's
            // history, letting a way go once its frames' sum past its light reaches
            // SplitAgreeSpread, and, given the court as changed, letting each way the change
            // crosses go and weighing its frames after alike, the drop alone, or taking each of the
            // SplitAloneFrames frames from the change alone and weighing the frames from the last
            // of them alike, the store's own rule.
            var cases = hours.SelectMany((hour, h) => rules.Select(rule => (Hour: hour, H: h, Rule: rule))).ToArray();
            var read = new (float Part, float Grain)[cases.Length][];
            var views = new float[cases.Length][];
            Parallel.For(0, cases.Length, j =>
            {
                var (hour, h, rule) = cases[j];
                var store = rule switch
                {
                    "spreads" => new SplitRun(before) { AgreeSpread = 5 },
                    "drop" => new SplitRun(before) { FramesAlike = true },
                    _ => new SplitRun(before),
                };
                store.Lit(CellLightBy(SunLitCourt(hour)));
                if (rule is "drop" or "store")
                    store.Changed(court);
                read[j] = new (float, float)[After];
                for (int f = 0; f < After; f++)
                {
                    store.Frames(1);
                    read[j][f] = Off(Taken(store), settled[h].Light);
                    if (f == 7 && pictures && rule is "drop" or "store")
                        views[j] = Viewed(store);
                }
            });

            var floor = hours.Select((_, h) => settled[h].Last.Select(l => Off(l, settled[h].Light)).ToArray()).ToArray();
            var within = cases.Select((_, j) => Enumerable.Range(0, After).FirstOrDefault(f => read[j][f..].All(o => o.Part < 0.05f), -1)).ToArray();
            int[] picks = [1, 2, 4, 8, 16, After];
            string Figures(int j, Func<(float Part, float Grain), float> of) =>
                string.Join(" ", picks.Select(f => of(read[j][f - 1]).ToString("0.000", CultureInfo.InvariantCulture)));
            var lines = cases.Select((k, j) => $"the sun at {k.Hour} under {k.Rule} within 0.05 from frame {(within[j] < 0 ? "none" : within[j] + 1)}, "
                + $"its worst part {Figures(j, o => o.Part)} and its grain {Figures(j, o => o.Grain)} at frames {string.Join(" ", picks)}").ToList();
            lines.AddRange(hours.Select((hour, h) => $"the sun at {hour} settled reads its worst part {floor[h].Max(o => o.Part):0.0000} and its "
                + $"grain {floor[h].Average(o => o.Grain):0.0000} over its last {Kept} frames"));
            var said = string.Join("; ", lines);
            output.WriteLine(said);

            if (pictures)
            {
                Directory.CreateDirectory(folder!);
                var high = 2 * WallHigh + FloorDeep;
                foreach (var (hour, h) in hours.Select((hour, h) => (hour, h)))
                {
                    WritePfm(Path.Combine(folder!, $"sun{hour}-settled.pfm"), ViewWide, high, pixels, settled[h].View);
                    foreach (var rule in new[] { "drop", "store" })
                        WritePfm(Path.Combine(folder!, $"sun{hour}-{rule}.pfm"), ViewWide, high, pixels, views[Array.IndexOf(cases, (hour, h, rule))]);
                }
                WriteSunSheets(folder!, hours, rules, cases.Select(k => (k.Hour, k.Rule)).ToArray(), read, floor.Select(f => f.Average(o => o.Grain)).ToArray(), high);
            }
            var grain = new Dictionary<int, float> { [13] = 0.030f, [15] = 0.053f };
            Assert.True(cases.Select((k, j) => (k, j)).Where(c => c.k.Rule == "store")
                .All(c => read[c.j][7].Part < 0.05f && read[c.j][15].Grain < grain[c.k.Hour]), said);
        }

        // The layouts of the step's two sheets, the Tools module's chart.py drawing each part's
        // distance and the grain by frame and its sheet.py the court unfolded under the sun at
        // each hour at frame 8 under the drop alone and the store's rule beside its settled light,
        // with each less the settled light in red and blue.
        private static void WriteSunSheets(string folder, int[] hours, string[] rules, (int Hour, string Rule)[] cases,
            (float Part, float Grain)[][] read, float[] floor, int high)
        {
            var named = new Dictionary<string, (string Label, string Color)>
            {
                ["history"] = ("the kept mean", "#1c5fbf"), ["spreads"] = ("the restart on spreads", "#e8590c"),
                ["drop"] = ("the drop alone", "#2f9e44"), ["store"] = ("the store's rule", "#7048e8"),
            };
            string F(float v) => v.ToString("0.#####", CultureInfo.InvariantCulture);
            string Series(int hour, Func<(float Part, float Grain), float> of) => string.Join(", ", rules.Select(rule =>
            {
                var j = Array.IndexOf(cases, (hour, rule));
                return $"{{\"color\": \"{named[rule].Color}\", \"points\": ["
                    + string.Join(", ", read[j].Select((o, f) => $"[{f + 1}, {F(MathF.Max(of(o), 1e-4f))}]")) + "]}";
            }));
            var legend = string.Join(", ", rules.Select(rule => $"{{\"label\": \"{named[rule].Label}\", \"color\": \"{named[rule].Color}\"}}"));
            var panels = hours.Select((hour, h) =>
                $"{{\"kind\": \"line\", \"title\": \"The sun stepped from 14 to {hour}\", \"subtitle\": \"The worst part's distance from its settled light\", "
                + "\"x\": {\"label\": \"frames after the step\", \"min\": 1, \"max\": 48, \"ticks\": [1, 8, 16, 24, 32, 40, 48]}, "
                + "\"y\": {\"label\": \"the log of the ratio\", \"log\": true, \"min\": 0.001, \"max\": 1}, "
                + "\"bands\": [{\"from\": 0.001, \"to\": 0.05, \"label\": \"within a 20th\"}], "
                + $"\"series\": [{Series(hour, o => o.Part)}]}}").Concat(hours.Select((hour, h) =>
                $"{{\"kind\": \"line\", \"title\": \"The grain under the sun at {hour}\", \"subtitle\": \"The 90th part of a point's distance past its part's\", "
                + "\"x\": {\"label\": \"frames after the step\", \"min\": 1, \"max\": 48, \"ticks\": [1, 8, 16, 24, 32, 40, 48]}, "
                + "\"y\": {\"label\": \"the log of the ratio\", \"log\": true, \"min\": 0.0001, \"max\": 1}, "
                + $"\"bands\": [{{\"from\": 0.0001, \"to\": {F(floor[h])}, \"label\": \"the settled light's own\"}}], "
                + $"\"series\": [{Series(hour, o => o.Grain)}]}}"));
            File.WriteAllText(Path.Combine(folder, "sun-chart.json"), "{\"title\": \"The court's bounce after the sun stepped an hour\", "
                + "\"subtitle\": \"The split store lit by itself at the module's configuration, read against the store settled under the sun after\", "
                + $"\"columns\": 2, \"width\": 1500, \"panel_height\": 460, \"font\": 15, \"legend\": [{legend}], \"panels\": [{string.Join(", ", panels)}], "
                + "\"notes\": \"Drawn from the test's own figures (RC_LADDER=.github/LADDER.md RC_PICTURES=<folder> dotnet test RadianceCascades.Tests --filter FullyQualifiedName~The_Courts_Sun_Stepped).\"}\n");
            var rows = hours.Select(hour =>
                $"{{\"title\": \"The sun stepped from 14 to {hour}\", \"gain\": {{\"mean\": \"sun{hour}-settled.pfm\", \"to\": 0.18}}, \"panels\": ["
                + $"{{\"image\": \"sun{hour}-settled.pfm\"}}, {{\"image\": \"sun{hour}-drop.pfm\"}}, {{\"image\": \"sun{hour}-store.pfm\"}}, "
                + $"{{\"signed\": [\"sun{hour}-drop.pfm\", \"sun{hour}-settled.pfm\"], \"share\": 0.25}}, "
                + $"{{\"signed\": [\"sun{hour}-store.pfm\", \"sun{hour}-settled.pfm\"], \"share\": 0.25}}]}}");
            File.WriteAllText(Path.Combine(folder, "sun-views.json"), "{\"title\": \"The court's bounce at frame 8 after the sun stepped an hour\", "
                + "\"subtitle\": \"South wall from the top down, floor from south to north, north wall from the foot up. "
                + "Red brighter and blue darker than settled, full at a quarter of its mean\", "
                + $"\"font\": 16, \"size\": [{2 * ViewWide}, {2 * high}], "
                + "\"columns\": [\"settled\", \"the drop alone\", \"the store's rule\", \"the drop alone less settled\", \"the store's rule less settled\"], "
                + $"\"rows\": [{string.Join(", ", rows)}]}}\n");
        }
    }
}
