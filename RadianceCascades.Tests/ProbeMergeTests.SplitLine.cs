using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// A line of light along a wall facing down z beside a lamp and a pillar, read by the split store
/// against the same line in the scene mirrored to face up z, so the merge's probes above beside the
/// wall's own probes lend to the probes on its face whichever way it faces and wherever the wall
/// sits among the cells (splitShareToward, splitAboveLight).
/// </summary>
public sealed partial class ProbeMergeTests
{
    // The pillar's room, 14 wide and 4 high from z -5 to 4, a lamp box at x -4.5, two columns
    // under a lintel from x -3 to 0 and the wall at z 3 behind them facing down z, or the room
    // mirrored about z -0.5 where mirrored is true, which takes the wall to z -4 facing up z and
    // whole units to whole units, then moved by move along z.
    private static (Vector3 Low, Vector3 High)[] PillarBoxes(bool mirrored, float move) =>
    [
        .. new (Vector3 Low, Vector3 High)[]
        {
            (new(-7, -1, -5), new(7, 0, 4)), (new(-7, 4, -5), new(7, 5, 4)), (new(-7, 0, -5), new(-6, 4, 4)),
            (new(6, 0, -5), new(7, 4, 4)), (new(-6, 0, -5), new(6, 4, -4)), (new(-6, 0, 3), new(6, 4, 4)),
            (new(-5, 0, -1), new(-4, 2, 1)), (new(-3, 0, -1), new(-2, 2, 1)), (new(-1, 0, -1), new(0, 2, 1)),
            (new(-3, 2, -1), new(0, 4, 1)),
        }.Select(b => (Vector3.Min(PillarMirrored(b.Low, mirrored, move), PillarMirrored(b.High, mirrored, move)),
            Vector3.Max(PillarMirrored(b.Low, mirrored, move), PillarMirrored(b.High, mirrored, move)))),
    ];

    private static Vector3 PillarMirrored(Vector3 p, bool mirrored, float move) =>
        (mirrored ? new(p.X, p.Y, -1 - p.Z) : p) + new Vector3(0, 0, move);

    // The light of 5 the lamp's cells give from its floor to 2.25 high and a quarter unit about
    // its box across, mirrored and moved with the room.
    private static Func<Vector3, float> PillarLamp(bool mirrored, float move) => at =>
    {
        var p = at - new Vector3(0, 0, move);
        p = mirrored ? new(p.X, p.Y, -1 - p.Z) : p;
        return MathF.Abs(p.X + 4.5f) < 0.75f && MathF.Abs(p.Z) < 1.25f && p.Y is > 0 and < 2.25f ? 5 : 0;
    };

    // The line's light in the pillar's room at the module's configuration, 26 points a tenth apart
    // from x 0 at 1.5 high on the wall's face, read in a store of 2048 slots after frames, the line
    // and a grid of points an eighth apart over the wall about it seen from the room's middle.
    private static float[] PillarLine(bool mirrored, float move, int frames)
    {
        var boxes = PillarBoxes(mirrored, move);
        var normal = mirrored ? Vector3.UnitZ : -Vector3.UnitZ;
        (Vector3 Place, Vector3 Normal)[] line =
            [.. Enumerable.Range(0, 26).Select(i => (PillarMirrored(new(i * 0.1f, 1.5f, 2.999f), mirrored, move), normal))];
        var wall = Grid(PillarMirrored(new(-2, 0.25f, 2.999f), mirrored, move), Vector3.UnitX * 0.125f, 57, Vector3.UnitY * 0.125f, 23,
            normal);
        var store = new SplitRun(new SplitStoreShape { Slots = 2048 }, line, CellLightBy(PillarLamp(mirrored, move)), 0)
        {
            FieldCellLight = false,
        };
        store.Field(PillarMirrored(new(0.5f, 1.62f, 0.6f), mirrored, move), [new(Corner, Cell)],
            Field(boxes.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1))));
        store.Seen(SplitRun.Floats([.. line, .. wall]));
        store.Frames(frames);
        return store.Gather();
    }

    // The most a point's light steps to its neighbor's along the line, as a share of the brighter.
    private static float Steepest(float[] line) =>
        Enumerable.Range(0, line.Length - 1).Max(k => MathF.Abs(line[k] - line[k + 1]) / MathF.Max(MathF.Max(line[k], line[k + 1]), 1e-9f));

    // The light traced to the line's 26 points in the pillar's room, the room's cells taking the
    // lamp's light as the store's hits take it.
    private static float[] PillarTrace(bool mirrored, float move)
    {
        var boxes = PillarBoxes(mirrored, move);
        var normal = mirrored ? Vector3.UnitZ : -Vector3.UnitZ;
        var light = CellLightBy(PillarLamp(mirrored, move));
        return [.. Enumerable.Range(0, 26).Select(i =>
            TracedAmongBoxes(boxes, PillarMirrored(new(i * 0.1f, 1.5f, 2.999f), mirrored, move), normal, light, 0))];
    }

    // A line's light over its first two thirds, points 0 to 16, as a share of the light traced to
    // them.
    private static float WallLevel(float[] line, float[] traced) => line.Take(17).Sum() / traced.Take(17).Sum();

    /// <summary>
    /// The line on the wall facing down z and on the wall mirrored, the room moved along z, a class
    /// of its own so xunit runs its cases beside the other tests of ProbeMergeTests, which it runs
    /// one after another.
    /// </summary>
    public sealed class PillarLines(ITestOutputHelper output)
    {
        [CpuKernelTheory]
        [InlineData(0f)]
        [InlineData(0.125f)]
        [InlineData(0.25f)]
        [InlineData(0.5f)]
        public void A_Line_Of_Light_On_A_Wall_Facing_Down_Z_Steps_No_More_Than_On_The_Wall_Mirrored(float move)
        {
            // The line runs from beside the lintel along the wall away from the lamp, its light
            // falling by five times over 2.5 units. The finest probes on the wall facing down z
            // take their light from the third cascade's interval, whose probes stand a unit apart,
            // and the probes above in their own layer of cells stand along ways on the seam of the
            // two halves, which the half above holds and their points' rays never reach. Without
            // reading both halves there those probes above lend none, each probe takes the light of
            // the one at half its cell alone, and the line falls in steps a unit apart, 0.432 of a
            // point's light at its steepest to its neighbor at 64 frames against 0.116 on the
            // mirrored wall and 0.140 with both halves read, in under a minute a case on sixteen of
            // a desktop's cores (RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests
            // --filter FullyQualifiedName~A_Line_Of_Light). At 256 frames the steps read 0.383 and
            // a sawtooth of 0.42 to 1.27 of the light traced, where the trace falls by 0.083 at
            // most, and keep their places at 1,024 frames, with the room moved half a unit along x
            // or off the grid by a hundredth along z, at an engine's field and configuration and
            // with the field's one cascade at cells of 0.5 and 1, and read 0.113 to 0.139 with both
            // halves read, by readings not committed.
            //
            // With the room moved a quarter or a half along z the cell of a probe on the wall
            // facing down z, the finest's moved a quarter and cascade 1's moved a half, rounds up
            // to a layer of the cascade above behind the face, and the probes above beside the one
            // at half the cell lie along ways in the half the points' rays never reach, past the
            // seam, so they lend none and the line steps again. Read as probes above in the probe's
            // own layer, their share along the way level with the probe and their gap marched
            // with no rise along z, they lend as on the mirrored wall, and the line steps 0.374
            // and 0.196 at 64 frames moved a quarter and a half with those probes above lending
            // none.
            //
            // A part of a cascade above the finest that starts along the way toward its probe,
            // taking the probe's height off the face with it, starts behind the face where the
            // probe's cell rounds to a layer behind it, and its wall reads dim along its whole
            // length while stepping as the other wall does, 0.67 and 0.60 of the light traced over
            // the line's first two thirds on the wall facing down z unmoved and moved an eighth,
            // and 0.65 and 0.71 on the mirrored wall moved an eighth and a quarter, where the other
            // walls read 0.85 to 0.91 at 64 frames. Each part's start is held level with its point
            // on either side (splitPartStart), and each wall reads 0.90 to 0.93. The steps' rule
            // reads the two walls against each other and passes a pair dim together, so each
            // wall's first two thirds also read at least 0.8 of the light traced. The far third
            // reads 0.74 to 0.75 of the light traced on both walls at 256 frames and is left out.
            // At 64 frames the wall facing down z steps 0.118, 0.119, 0.118 and 0.118 unmoved and
            // moved an eighth, a quarter and a half against 0.116, 0.124, 0.121 and 0.121 on the
            // mirrored wall.
            //
            // The cases read 64 frames where RC_LADDER is set, as in the ladder's run. Elsewhere,
            // as in the build's run, they read 32 frames, at which the wall facing down z steps
            // 0.118, 0.121, 0.118 and 0.118 unmoved and moved an eighth, a quarter and a half
            // against 0.119, 0.125, 0.122 and 0.122 on the mirrored wall and reads 0.912 to 0.923
            // of the light traced over the first two thirds against 0.887 to 0.914 (dotnet test
            // RadianceCascades.Tests --filter FullyQualifiedName~A_Line_Of_Light), and 0.416
            // unmoved without both halves read and 0.372 and 0.195 moved with the probes above in
            // another layer lending none, by readings not committed.
            var frames = string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER")) ? 32 : 64;
            var down = PillarLine(false, move, frames);
            var up = PillarLine(true, move, frames);
            var (stepsDown, stepsUp) = (Steepest(down), Steepest(up));
            var (levelDown, levelUp) = (WallLevel(down, PillarTrace(false, move)), WallLevel(up, PillarTrace(true, move)));
            output.WriteLine($"with the room moved {move} along z, at {frames} frames the line on the wall facing down z steps {stepsDown:0.000} "
                + $"of a point's light at its steepest and {stepsUp:0.000} on the mirrored wall, its first two thirds read "
                + $"{levelDown:0.000} and {levelUp:0.000} of the light traced, its light "
                + $"{string.Join(" ", down.Select(v => v.ToString("0.0000")))} and on the mirrored wall "
                + $"{string.Join(" ", up.Select(v => v.ToString("0.0000")))}");
            Assert.True(stepsDown <= 1.5f * stepsUp, $"with the room moved {move} along z the line on the wall facing down z steps "
                + $"{stepsDown:0.000} at its steepest, over 1.5 times the {stepsUp:0.000} on the mirrored wall");
            Assert.True(levelDown >= 0.8f && levelUp >= 0.8f, $"with the room moved {move} along z the line's first two thirds read "
                + $"{levelDown:0.000} of the light traced on the wall facing down z and {levelUp:0.000} on the mirrored wall, "
                + "where each reads at least 0.8");
        }
    }
}
