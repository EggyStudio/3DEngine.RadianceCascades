using System.Numerics;
using Xunit;

namespace RadianceCascades.Tests;

/// <summary>
/// A line of light along a wall facing down z beside a lamp and a pillar, read by the split store
/// against the same line in the scene mirrored to face up z, so the merge's probes above in the
/// wall's own layer of cells lend to the probes on its face whichever way it faces
/// (splitShareToward).
/// </summary>
public sealed partial class ProbeMergeTests
{
    // The pillar's room, 14 wide and 4 high from z -5 to 4, a lamp box at x -4.5, two columns
    // under a lintel from x -3 to 0 and the wall at z 3 behind them facing down z, or the room
    // mirrored about z -0.5 where mirrored is true, which takes the wall to z -4 facing up z and
    // whole units to whole units.
    private static (Vector3 Low, Vector3 High)[] PillarBoxes(bool mirrored) =>
    [
        .. new (Vector3 Low, Vector3 High)[]
        {
            (new(-7, -1, -5), new(7, 0, 4)), (new(-7, 4, -5), new(7, 5, 4)), (new(-7, 0, -5), new(-6, 4, 4)),
            (new(6, 0, -5), new(7, 4, 4)), (new(-6, 0, -5), new(6, 4, -4)), (new(-6, 0, 3), new(6, 4, 4)),
            (new(-5, 0, -1), new(-4, 2, 1)), (new(-3, 0, -1), new(-2, 2, 1)), (new(-1, 0, -1), new(0, 2, 1)),
            (new(-3, 2, -1), new(0, 4, 1)),
        }.Select(b => (Vector3.Min(PillarMirrored(b.Low, mirrored), PillarMirrored(b.High, mirrored)),
            Vector3.Max(PillarMirrored(b.Low, mirrored), PillarMirrored(b.High, mirrored)))),
    ];

    private static Vector3 PillarMirrored(Vector3 p, bool mirrored) => mirrored ? new(p.X, p.Y, -1 - p.Z) : p;

    // The light of 5 the lamp's cells give from its floor to 2.25 high and a quarter unit about
    // its box across, mirrored with the room.
    private static Func<Vector3, float> PillarLamp(bool mirrored) => at =>
    {
        var p = PillarMirrored(at, mirrored);
        return MathF.Abs(p.X + 4.5f) < 0.75f && MathF.Abs(p.Z) < 1.25f && p.Y is > 0 and < 2.25f ? 5 : 0;
    };

    // The line's light in the pillar's room at the module's configuration, 26 points a tenth apart
    // from x 0 at 1.5 high on the wall's face, read in a store of 2048 slots after frames, the line
    // and a grid of points an eighth apart over the wall about it seen from the room's middle.
    private static float[] PillarLine(bool mirrored, int frames)
    {
        var boxes = PillarBoxes(mirrored);
        var normal = mirrored ? Vector3.UnitZ : -Vector3.UnitZ;
        (Vector3 Place, Vector3 Normal)[] line =
            [.. Enumerable.Range(0, 26).Select(i => (PillarMirrored(new(i * 0.1f, 1.5f, 2.999f), mirrored), normal))];
        var wall = Grid(PillarMirrored(new(-2, 0.25f, 2.999f), mirrored), Vector3.UnitX * 0.125f, 57, Vector3.UnitY * 0.125f, 23, normal);
        var store = new SplitRun(new SplitStoreShape { Slots = 2048 }, line, CellLightBy(PillarLamp(mirrored)), 0) { FieldCellLight = false };
        store.Field(PillarMirrored(new(0.5f, 1.62f, 0.6f), mirrored), [new(Corner, Cell)],
            Field(boxes.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1))));
        store.Seen(SplitRun.Floats([.. line, .. wall]));
        store.Frames(frames);
        return store.Gather();
    }

    // The most a point's light steps to its neighbor's along the line, as a share of the brighter.
    private static float Steepest(float[] line) =>
        Enumerable.Range(0, line.Length - 1).Max(k => MathF.Abs(line[k] - line[k + 1]) / MathF.Max(MathF.Max(line[k], line[k + 1]), 1e-9f));

    [CpuKernelFact]
    public void A_Line_Of_Light_On_A_Wall_Facing_Down_Z_Steps_No_More_Than_On_The_Wall_Mirrored()
    {
        // The line runs from beside the lintel along the wall away from the lamp, its light falling
        // by five times over 2.5 units. The finest probes on the wall facing down z take their
        // light from the third cascade's interval, whose probes stand a unit apart, and the probes
        // above in their own layer of cells stand along ways on the seam of the two halves, which
        // the half above holds and their points' rays never reach. Without reading both halves
        // there those probes above lend none, each probe takes the light of the one at half its
        // cell alone, and the line falls in steps a unit apart, 0.432 of a point's light at its
        // steepest to its neighbor at 64 frames against 0.116 on the mirrored wall and 0.140 with
        // both halves read, in 49 seconds on sixteen of a desktop's cores (dotnet test
        // RadianceCascades.Tests --filter FullyQualifiedName~A_Line_Of_Light). At 256 frames the
        // steps read 0.383 and a sawtooth of 0.42 to 1.27 of the light traced, where the trace
        // falls by 0.083 at most, and keep their places at 1,024 frames, with the room moved half a
        // unit along x or off the grid by a hundredth along z, at an engine's field and
        // configuration and with the field's one cascade at cells of 0.5 and 1, and read 0.113 to
        // 0.139 with both halves read, by readings not committed.
        var down = PillarLine(false, 64);
        var up = PillarLine(true, 64);
        var (stepsDown, stepsUp) = (Steepest(down), Steepest(up));
        output.WriteLine($"at 64 frames the line on the wall facing down z steps {stepsDown:0.000} of a point's light at its steepest and "
            + $"{stepsUp:0.000} on the mirrored wall, its light {string.Join(" ", down.Select(v => v.ToString("0.0000")))} and on the "
            + $"mirrored wall {string.Join(" ", up.Select(v => v.ToString("0.0000")))}");
        Assert.True(stepsDown <= 1.5f * stepsUp, $"the line on the wall facing down z steps {stepsDown:0.000} at its steepest, "
            + $"over 1.5 times the {stepsUp:0.000} on the mirrored wall");
    }
}
