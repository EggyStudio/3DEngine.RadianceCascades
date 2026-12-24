using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

public sealed partial class ProbeMergeTests
{
    // The faces a scene's lamp sends light from where it is small enough for an engine to carry as
    // a light of its own, each its corner, its two sides and the way it faces, and the boxes about
    // it. The volume takes what such a lamp's light leaves on a surface and never the lamp, since a
    // cell asks its surface at one place and would miss a lamp that lies between two.
    private static ((Vector3 Corner, Vector3 U, Vector3 V, Vector3 Way)[] Faces, (Vector3 Low, Vector3 High)[] Boxes)? CarriedLamp(string scene) => scene switch
    {
        "a closed box with one lamp" => ([(new(-1, 8, -1), new(2, 0, 0), new(0, 0, 2), -Vector3.UnitY)], LampBoxes),
        "a wall under a lamp" => ([(new(-3, 4, -1), new(2, 0, 0), new(0, 0, 2), -Vector3.UnitY)], LampWallBoxes),
        "a floor behind a thin wall beside a lamp" => ([
            (new(-0.5f, 1, -0.5f), new(1, 0, 0), new(0, 0, 1), Vector3.UnitY),
            (new(0.5f, 0, -0.5f), new(0, 1, 0), new(0, 0, 1), Vector3.UnitX), (new(-0.5f, 0, -0.5f), new(0, 1, 0), new(0, 0, 1), -Vector3.UnitX),
            (new(-0.5f, 0, 0.5f), new(1, 0, 0), new(0, 1, 0), Vector3.UnitZ), (new(-0.5f, 0, -0.5f), new(1, 0, 0), new(0, 1, 0), -Vector3.UnitZ)], ShadowBoxes),
        _ => null,
    };

    // The light a face at a place takes straight from a carried lamp of light 5.
    private static float LampOnto(((Vector3 Corner, Vector3 U, Vector3 V, Vector3 Way)[] Faces, (Vector3 Low, Vector3 High)[] Boxes) lamp, Vector3 place, Vector3 normal)
    {
        const int Across = 12;
        var sum = 0f;
        foreach (var (corner, u, v, way) in lamp.Faces)
            for (int i = 0; i < Across * Across; i++)
            {
                var to = corner + u * ((i % Across + 0.5f) / Across) + v * ((i / Across + 0.5f) / Across) + way * 0.002f - place;
                var far = to.Length();
                to /= far;
                var (onto, from) = (Vector3.Dot(to, normal), -Vector3.Dot(to, way));
                if (onto > 0 && from > 0 && FirstBox(lamp.Boxes, place, to) > far)
                    sum += 5 * onto * from * Vector3.Cross(u, v).Length() / (Across * Across) / (far * far);
            }
        return sum;
    }

    // The wall's own face in the dark room beside a lit one, turned as the wall is.
    private static (Vector3, Vector3)[] DarkFacePoints(float off) =>
        (from a in Enumerable.Range(0, 4) from b in Enumerable.Range(0, 8) select (new Vector3(0.25f + off, 0.5f + a, -3.5f + b), Vector3.UnitX)).ToArray();

    /// <summary>
    /// The light sweep over the scenes the merges are read over, a class of its own so xunit runs
    /// it beside the other tests of ProbeMergeTests.
    /// </summary>
    public sealed class SweptScenes(ITestOutputHelper output)
    {
        // The distance from its trace a part may read, and all of them on the mean. The engine's
        // configuration has a mean of its own. Where light falls toward a wall the read ends on a
        // curve, which leaves no place beside a small source black and lies a little over a
        // straight line, and that tells most in a part read from a coarser cascade's wide cells.
        private const float Worst = 0.093f, Mean = 0.021f, MeanAtEngine = 0.022f;

        // The sweep of 96 ways reads each part of the scenes near the light traced there, a pixel's
        // light as an engine draws it, from an eye at the field's middle. Every scene runs where
        // RC_LADDER is set (RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
        // FullyQualifiedName~SweptScenes), and elsewhere, as in the build's run, the court alone,
        // whose light changes most over the first cells before a wall. At every place one call for
        // two ways gives the light a call for each does and reads the field as often as one.
        [CpuKernelFact]
        public void The_Sweeps_Light_Stands_Near_The_Trace_In_The_Scenes_The_Merges_Are_Read_Over()
        {
            var whole = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER"));
            var scenes = LadderScenes().Where(s => whole || s.Name.Contains("court lit in a strip")).ToArray();
            Assert.True(scenes.Length > (whole ? 8 : 0));
            var traced = scenes.ToDictionary(s => s.Name, s =>
            {
                var (points, lit) = LadderPoints(s);
                var transport = TransportOf(s.Bounce!, points);
                var own = points.Select(p => s.Traced(p.Item1, p.Item2)).ToArray();
                return (Own: own, TracedLoop(transport, own, lit).Light);
            });
            var jobs = scenes.SelectMany(s => Enum.GetValues<Configuration>().Select(c => (Configuration: c, Each: s))).ToArray();
            var read = new (string Said, bool Holds, float[] Distances)[jobs.Length];
            var apart = new int[jobs.Length];
            Parallel.For(0, jobs.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, j =>
            {
                var (configuration, each) = jobs[j];
                var scene = configuration == Configuration.Engine ? each.AtEngine!() : each;
                var (points, lit) = LadderPoints(scene);
                var (swept, onto, along) = SweptScene(scene, each.Name);
                apart[j] = along(points).Count(l => !l.Same || l.Reads != l.Alone);
                var light = onto(points).Zip(traced[each.Name].Own, (l, own) => CarriedLamp(each.Name) is null ? l.Light : l.Light + own).ToArray();
                var (ratios, litLight) = ReadParts(scene, light, traced[each.Name].Light);
                var far = ratios.Select(r => (r.Dim, Far: r.Dim ? 0 : MathF.Abs(MathF.Log(r.Value)))).ToArray();
                var said = $"{configuration}, {each.Name}, {string.Join(", ", scene.Parts.Select((part, p) => $"{part.Name} {ratios[p].Said}"))}, "
                    + $"at rest after {swept} rounds";
                var most = 0f;
                if (scene.Dark is not null)
                {
                    most = onto([.. scene.Dark, .. DarkFacePoints(OnFace)]).Max(l => l.Light) / litLight;
                    said += $", the dark room {Invariant(most, "0.00000")} of the lit light at the most";
                }
                read[j] = (said, each.HeldOut || (most < 0.001f && far.All(r => r.Far <= Worst)),
                    each.HeldOut ? [] : [.. far.Where(r => !r.Dim).Select(r => r.Far)]);
            });
            foreach (var (said, _, _) in read)
                output.WriteLine(said);
            foreach (var configuration in Enum.GetValues<Configuration>())
            {
                float[] all = [.. read.Where((_, j) => jobs[j].Configuration == configuration).SelectMany(r => r.Distances)];
                output.WriteLine($"{configuration}, {all.Length} parts, {Invariant(all.Average(), "0.0000")} from the trace on the mean and {Invariant(all.Max(), "0.0000")} at the most");
                Assert.True(!whole || all.Average() <= (configuration == Configuration.Engine ? MeanAtEngine : Mean), $"{configuration}'s mean is {all.Average()}");
            }
            Assert.True(read.All(r => r.Holds), string.Join("; ", read.Where(r => !r.Holds).Select(r => r.Said)));
            Assert.All(apart, places => Assert.Equal(0, places));
        }

        // The floor close behind a thin wall beside a lamp, the scene tipped among the cells and
        // read from so far off that half of its light comes from cells as high as the wall. A cell
        // over the wall's edge keeps the light of the wall's lit top, which goes down behind the
        // wall where the cell sends it along every way. Cells of that size let some light there
        // whatever a surface sends.
        [CpuKernelFact]
        public void The_Floor_Behind_A_Tipped_Wall_Takes_No_Light_The_Walls_Top_Sends_Behind_Itself()
        {
            // The share of the lit floor's light left there, and what another machine's rounding
            // may add to it.
            const float Left = 0.29f, Margin = 0.01f;
            var each = FloorBehindAThinWall();
            var scene = each.AtEngine!();
            var (_, onto, _) = SweptScene(scene, each.Name, Quaternion.CreateFromYawPitchRoll(0.3f, 0.6f, 0), new(0.583f, 0, 0));
            var past = scene.Parts.Single(p => p.Name == "the floor past it").Points;
            var lit = onto(past).Zip(past, (l, p) => l.Light + each.Traced(p.Item1, p.Item2)).Average();
            var behind = onto([(new(1.3f, 0.001f, 0), Vector3.UnitY)])[0].Light / lit;
            var said = $"the floor behind the wall takes {Invariant(behind, "0.0000")} of the light past its shadow";
            output.WriteLine(said);
            Assert.True(behind <= Left + Margin, said);
        }

        // A small bright square on one wall of a black room lights the wall across from it in lobes
        // about a dark middle, since the ways lie far apart for it. The more of its distance it is
        // wide, the more ways meet it, and at half of it the wall is even to the eye. How far the
        // light strays is the root mean square of its share of the square's own integral, as that
        // share's mean has it, over the wall but its outermost cell and a half.
        [CpuKernelTheory]
        [InlineData(4, 0.49f)]
        [InlineData(12, 0.11f)]
        public void A_Bright_Square_Lights_The_Wall_Across_From_It_No_More_Unevenly(int wide, float stray)
        {
            const float Margin = 0.02f, Far = 12 * Cell, Top = 16 * Cell;
            const int Across = 43, Up = 27, Parts = 64;
            var half = wide * Cell / 2;
            const float Out = Far + 2 * Cell;
            (Vector3, Vector3)[] boxes =
            [
                (new(-Out, -2 * Cell, -Out), new(Out, 0, Out)), (new(-Out, Top, -Out), new(Out, Top + 2 * Cell, Out)),
                (new(-Out, 0, -Out), new(-Far, Top, Out)), (new(Far, 0, -Out), new(Out, Top, Out)),
                (new(-Far, 0, -Out), new(Far, Top, -Far)), (new(-Far, 0, Far), new(Far, Top, Out)),
            ];
            // The scene lights whole cells, each as its middle is.
            float Light(Vector3 p) => MathF.Abs(p.X + Far) < Cell && MathF.Max(MathF.Abs(p.Z), MathF.Abs(p.Y - Top / 2)) < half ? 1 : 0;
            float Exact(Vector3 place) => Enumerable.Range(0, Parts * Parts).Sum(i =>
            {
                var to = new Vector3(-Far, Top / 2 + half * ((2 * (i % Parts) + 1f) / Parts - 1), half * ((2 * (i / Parts) + 1f) / Parts - 1)) - place;
                return to.X * to.X / (to.LengthSquared() * to.LengthSquared());
            }) * 4 * half * half / (Parts * Parts);
            var places = Enumerable.Range(0, Across * Up).Select(i => (new Vector3(Far - 0.001f, Cell * (1.5f + i / Across / 2f), Cell * (1.5f + i % Across / 2f) - Far), -Vector3.UnitX)).ToArray();
            var scene = BoxScene("a bright square", boxes, Light, 0, new Level(new(-3.5f, 0.5f, -3.5f), 1, 8, 4, 8, NearTexels, 2), [("the wall across", places)], albedo: _ => 0);
            var shares = SweptScene(scene, scene.Name).Onto(places).Zip(places, (l, p) => l.Light / Exact(p.Item1)).ToArray();
            var mean = shares.Average();
            var strays = MathF.Sqrt(shares.Average(s => (s / mean - 1) * (s / mean - 1)));
            var said = $"a square {wide} cells wide lights the wall 24 cells across with {Invariant(shares.Min(), "0.00")} to {Invariant(shares.Max(), "0.00")} of its light, "
                + $"{Invariant(mean, "0.00")} on the mean, and strays from that by {Invariant(strays, "0.000")}";
            output.WriteLine(said);
            Assert.True(strays <= stray + Margin, said);
        }

        // A scene swept until it rests, with the rounds that took and the light onto places as
        // lightOnto gives it to an eye, which lies at the field's middle if none is given, and as
        // one call gives it along two ways. The volume is laid about that middle as the world's
        // origin, so each cascade's corner lies whole cells from it whatever the scene's own middle
        // is, and the scene may stand turned about it.
        private static (int Rounds, Func<(Vector3 Place, Vector3 Normal)[], (float Light, float Open)[]> Onto,
            Func<(Vector3 Place, Vector3 Normal)[], (float Light, float Mirrored, bool Same, int Reads, int Alone)[]> Along) SweptScene(LadderScene scene, string name,
            Quaternion? turned = null, Vector3 eye = default)
        {
            var (turn, back) = (turned ?? Quaternion.Identity, Quaternion.Inverse(turned ?? Quaternion.Identity));
            var built = turned is null ? scene.Cells : scene.Turned!(turn);
            var bounce = scene.Bounce!;
            Vector4[] field = scene.Setting.FieldCascades ?? [new(Corner, Cell)];
            var (count, finest) = (Size * Size * Size, field[0].W);
            var middle = new Vector3(field[0].X, field[0].Y, field[0].Z) + new Vector3(Size / 2 * finest);
            Assert.All(field, (f, c) => Assert.Equal(new Vector4(middle - new Vector3(Size / 2 * f.W), finest * (1 << c)), f));
            var (cells, seconds) = (new float[4 * count * field.Length], new float[3 * count * field.Length]);
            for (int i = 0; i < count * field.Length; i++)
                Array.Copy(built, 5 * i, cells, 4 * i, 4);
            var swept = new SweepTests.Swept(new(Size, field.Length, 96), (cells, seconds), finest: finest);
            var lamp = CarriedLamp(name);
            for (int i = 0; i < count * field.Length; i++)
            {
                // The surface nearest the cell, which none but a cell that a surface stops has.
                if (swept.Stops[swept.Stored(i)] == 0)
                    continue;
                var (surface, normal) = bounce.Nearest(Vector3.Transform(swept.MiddleOf(i), back) + middle);
                var albedo = bounce.AlbedoAt(surface);
                swept.Surfaces[2 * i] = lamp is null ? bounce.OwnAt(surface + normal * 0.01f) : albedo * LampOnto(lamp.Value, surface + normal * 0.002f, normal) / MathF.PI;
                swept.Surfaces[2 * i + 1] = albedo;
            }
            swept.Change();
            (Vector3, Vector3)[] Placed((Vector3 Place, Vector3 Normal)[] at) =>
                [.. at.Select(p => (Vector3.Transform(bounce.From(p.Place) - middle, turn), Vector3.Transform(p.Normal, turn)))];
            return (swept.Settle(bounce.Sky), at => swept.Onto(eye, Placed(at)), at => swept.Along(eye, Placed(at)));
        }
    }
}
