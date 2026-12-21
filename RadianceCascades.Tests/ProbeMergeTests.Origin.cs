using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

public sealed partial class ProbeMergeTests
{
    /// <summary>
    /// The split store's places handed against a frame's origin, the lamp room far from the
    /// world's origin and its origin stepped while it runs, a class of its own so xunit runs its
    /// test beside the other tests of ProbeMergeTests.
    /// </summary>
    /// <remarks>
    /// Its runs go side by side as far as the bytes free at its start hold them, so it shares a
    /// collection with CornerSights and CarriedLamps, whose stores of the corridor's shape would
    /// take from those bytes while the runs hold them.
    /// </remarks>
    [Collection(nameof(Origins))]
    public sealed class Origins(ITestOutputHelper output)
    {
        // The bytes a run holds at its peak in the runtime's count, its store and the copy each of
        // its four reads gathers from, each CorridorSplitShape.Bytes, and a tenth over them for the
        // arrays the run builds beside them. A read lets its copy go once it has gathered, but code
        // built without optimization keeps the slot that holds a copy until the run returns, so a
        // run is counted with all four.
        private static long RunBytes => 5 * CorridorSplitShape.Bytes * 11 / 10;

        // The lamp wall's room with the floor before the wall, the floor's middle, the floor
        // toward -z and the low wall at -z taken as parts of their own, each lit point seen by a
        // square of points over its quarter of a cell, its places handed as an engine that keeps
        // its world in doubles hands them, against the frame's origin. Read at the warm's
        // middle, held after it and at the two frames after the second lamp is switched on given
        // the box it lights, each read a gather of a copy of the store, so a read asks for no probe
        // the store keeps. At the warm's middle the origin may step to another, the store's probes
        // moved with it (moveSplitOrigin).
        //
        // The room standing 1,179,648 along x or along z, 288 of the store's steps of 4,096, read
        // against the origin the eye there gives, takes the room's own places, and reads as at
        // the world's origin to the bit. The room at the world's origin whose frame's origin steps
        // a step along x or z at the warm's middle is handed from there the places of the room
        // standing a step the other way with its origin held at the world's, rounded as a float
        // rounds them there, and at each read takes no more points further than one of 256 levels
        // of the read's 99th part from the room at the world's origin than that room does. The
        // runs go side by side as far as the bytes free hold them at RunBytes each. The whole form,
        // each lit point seen by 16 by 16 points over 64 frames' warm, runs where RC_LADDER is set
        // (RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
        // FullyQualifiedName~Origins), and elsewhere by 4 by 4 points over 16 frames.
        [CpuKernelFact]
        public void The_Lamp_Room_Handed_Against_The_Frames_Origin_Reads_Far_From_The_Worlds_Origin_And_Across_A_Step_As_At_It()
        {
            bool whole = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER"));
            var (dense, warm) = whole ? (16, 64) : (4, 16);
            static float LampB(Vector3 p) => p.Y > 3.75f && p.X is > 1 and < 3 && MathF.Abs(p.Z) < 1 ? 5 : 0;
            static float Both(Vector3 p) => LampWallLight(p) + LampB(p);
            var scene0 = WallUnderALamp();
            Vector3 X = Vector3.UnitX, Y = Vector3.UnitY, Z = Vector3.UnitZ;
            var scene = scene0 with
            {
                Parts =
                [
                    .. scene0.Parts,
                    ("floor at the wall", Grid(new(-3.875f, 0.001f, -0.875f), X * 0.25f, 6, Z * 0.25f, 8, Y)),
                    ("floor middle", Grid(new(-0.875f, 0.001f, -0.875f), X * 0.25f, 8, Z * 0.25f, 8, Y)),
                    ("floor at -z", Grid(new(-0.875f, 0.001f, -3.875f), X * 0.25f, 8, Z * 0.25f, 6, Y)),
                    ("-z wall low", Grid(new(-0.875f, 0.375f, -3.999f), X * 0.25f, 8, Y * 0.25f, 6, Z)),
                ],
            };
            var (points, lit) = LadderPoints(scene);
            (Vector3 P, Vector3 N)[] all = [.. points.Select(p => (scene.Bounce!.From(p.Item1), p.Item2))];
            (Vector3 P, Vector3 N)[] seen = [.. points[..lit].SelectMany(p =>
            {
                var (u, v) = Basis(p.Item2);
                return Enumerable.Range(0, dense * dense).Select(q => (scene.Bounce!.From(p.Item1 + 0.25f * (((q % dense + 0.5f) / dense - 0.5f) * u
                    + ((q / dense + 0.5f) / dense - 0.5f) * v)), p.Item2));
            })];
            (Vector3 Low, Vector3 High) room = (new(-4, 0, -4), new(4, 4, 4));
            Vector4[] field = scene.Setting.FieldCascades ?? [new(Corner, Cell)];
            var step = CorridorSplitShape.OriginStep;
            var far = 288 * step;

            // The room standing at at in the world, its places handed against the origin its eye
            // gives, or the world's where hold is set, stepped at the warm's middle by steps where
            // they are given.
            float[] Reads((double X, double Y, double Z) at, (int X, int Y, int Z)? steps = null, bool hold = false)
            {
                var origin = hold ? FrameOrigin.Zero : FrameOrigin.Zero.Following(scene.Eye.X + at.X, scene.Eye.Y + at.Y, scene.Eye.Z + at.Z, step);
                Vector3 Hand(Vector3 p) => origin.Against(p.X + at.X, p.Y + at.Y, p.Z + at.Z);
                (Vector3, Vector3)[] Handed((Vector3 P, Vector3 N)[] of) => [.. of.Select(p => (Hand(p.P), p.N))];
                var store = new SplitRun(CorridorSplitShape, Handed(all), CellLightBy(LampWallLight), scene.Setting.SkyLight)
                {
                    FieldCellLight = scene.Setting.FieldCascades is not null && !scene.Setting.LightByPlace,
                    AgreeSpread = 0,
                };
                store.MoveGrids(Hand(Vector3.Zero));
                store.Field(Hand(scene.Eye), [.. field.Select(f => new Vector4(Hand(new(f.X, f.Y, f.Z)), f.W))], scene.Cells);
                store.Seen(SplitRun.Floats(Handed(seen)));
                store.Frames(warm / 2);
                if (steps is { } by)
                {
                    origin = new(origin.X + by.X * step, origin.Y + by.Y * step, origin.Z + by.Z * step);
                    store.StepOrigin(by.X, by.Y, by.Z);
                    store.Seen(SplitRun.Floats(Handed(seen)));
                }
                var reads = new List<float>(new SplitRun(store, Handed(seen)).Gather());
                store.Frames(warm - warm / 2);
                reads.AddRange(new SplitRun(store, Handed(seen)).Gather());
                store.Lit(CellLightBy(Both));
                store.Changed((Hand(room.Low), Hand(room.High)));
                for (int f = 0; f < 2; f++)
                {
                    store.Frames(1);
                    reads.AddRange(new SplitRun(store, Handed(seen)).Gather());
                }
                return [.. reads];
            }

            // Each run, and for a run whose origin steps the run a step the other way with its
            // origin held that it is read against.
            var runs = new (string Name, (double, double, double) At, (int, int, int)? Steps, bool Hold, int Against)[]
            {
                ("at the world's origin", (0, 0, 0), null, false, 0),
                ("far along x", (far, 0, 0), null, false, 0),
                ("far along z", (0, 0, far), null, false, 0),
                ("stepped along x", (0, 0, 0), (1, 0, 0), false, 5),
                ("stepped along z", (0, 0, 0), (0, 0, 1), false, 6),
                ("a step along -x held", (-step, 0, 0), null, true, 0),
                ("a step along -z held", (0, 0, -step), null, true, 0),
            };
            var read = new float[runs.Length][];
            var atOnce = SplitLoopsAtOnce(Environment.ProcessorCount, RuntimeBytesFree(), RunBytes);
            Parallel.For(0, runs.Length, new ParallelOptions { MaxDegreeOfParallelism = atOnce }, j => read[j] = Reads(runs[j].At, runs[j].Steps, runs[j].Hold));
            var n = seen.Length;
            string[] reads = ["the warm's middle", "held", "the first frame after", "the second"];
            static float Srgb(float x) => x <= 0.0031308f ? 12.92f * x : 1.055f * MathF.Pow(x, 1 / 2.4f) - 0.055f;
            var tops = Enumerable.Range(0, reads.Length).Select(r => read[0][(r * n)..((r + 1) * n)].Order().ElementAt((int)(0.99 * (n - 1)))).ToArray();
            int Level(float v, int r) => (int)MathF.Round(255 * Srgb(Math.Clamp(v / tops[r], 0, 1)));
            var said = new List<string>();
            var holds = true;
            var levelsOf = new int[runs.Length][];
            foreach (var j in Enumerable.Range(1, runs.Length - 1).OrderBy(j => runs[j].Steps is null ? 0 : 1))
            {
                var bits = Enumerable.Range(0, reads.Length * n).Count(i => BitConverter.SingleToInt32Bits(read[j][i]) != BitConverter.SingleToInt32Bits(read[0][i]));
                var levels = Enumerable.Range(0, reads.Length).Select(r => Enumerable.Range(r * n, n)
                    .Count(i => Math.Abs(Level(read[j][i], r) - Level(read[0][i], r)) > 1)).ToArray();
                var worst = Enumerable.Range(0, reads.Length * n).Where(i => read[0][i] > 1e-4f * tops[i / n] && read[j][i] > 0)
                    .Select(i => MathF.Abs(MathF.Log(read[j][i] / read[0][i]))).DefaultIfEmpty(0).Max();
                said.Add($"{runs[j].Name} {bits} of {reads.Length * n} reads off in a bit, {string.Join("/", levels)} past a level, "
                    + $"the worst {worst:0.0000}");
                levelsOf[j] = levels;
                holds &= runs[j].Hold || (runs[j].Steps is null ? bits == 0 : levels.Zip(levelsOf[runs[j].Against]).All(c => c.First <= c.Second));
            }
            var text = $"{n} points over {warm} frames' warm, {atOnce} runs at once, read at {string.Join(", ", reads)} against the room "
                + "at the world's origin: " + string.Join("; ", said);
            output.WriteLine(text);
            Assert.True(holds, text);
        }
    }
}
