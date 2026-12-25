using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// A wall, the floor before it and the side wall by it seen from far off first, through the wide
/// cells of an engine's field, and then from beside them, read on the split probes against their
/// trace among the boxes themselves.
/// </summary>
public sealed partial class ProbeMergeTests
{
    public sealed class SplitFiner(ITestOutputHelper output)
    {
        // The corridor with a wall across half of it and a shelf by its side, neither on the
        // field's cells, so the faces a cascade of the field gives them move with its cell.
        private static readonly (Vector3 Low, Vector3 High)[] FarWallBoxes =
            [.. CorridorBoxes, (new(2.07f, 0, -1.25f), new(2.29f, 2.3f, 0.17f)), (new(0.31f, 0.93f, 0.71f), new(1.77f, 1.09f, 1.25f))];

        // The frames the eye stands far off and the frames it stands beside the wall, so few of the
        // second that a mean over every ray holds more of those sent from far off, and the frames
        // beside it by which the light left from far off has gone further.
        private const int FarWallFar = 32;
        private const int FarWallNear = 16;
        private const int FarWallLater = 64;

        // The most a point's light lies from its trace at the mean and at the 95th part after
        // FarWallNear frames, and at the mean after FarWallLater.
        private const double FarWallMean = 0.12;
        private const double FarWallPart = 0.28;
        private const double FarWallLeft = 0.09;

        // What a point facing normal takes of the corridor's light among the boxes, each way that
        // meets one taking the light of the place it meets it at.
        private static float FarWallTraced(Vector3 point, Vector3 normal)
        {
            var (u, v) = Basis(normal);
            const int side = 160;
            var sum = 0.0;
            for (int i = 0; i < side * side; i++)
            {
                var way = CosineWay(normal, u, v, (i / side + 0.5f) / side, (i % side + 0.5f) / side);
                var t = FirstBox(FarWallBoxes, point, way);
                sum += t == float.MaxValue ? 1 : CorridorLight(point + way * t);
            }
            return (float)(MathF.PI * sum / (side * side));
        }

        [CpuKernelFact]
        public void A_Wall_First_Seen_From_Far_Off_Reads_Its_Trace_On_The_Split_Probes_Once_The_Eye_Stands_By_It()
        {
            // The seen points lie a sixteenth of a unit apart, as many a probe as an eye beside
            // the wall sees pixels and few enough for a CPU's frames. The eye stands 32 units off
            // first, where the coarsest cascade of its field alone holds the wall, in cells of 2,
            // and that cascade is the whole field it hands, so the test builds one field. It then
            // stands beside the wall, where the finest holds it, and steps far off and back.
            const float apart = 0.0625f;
            (Vector3, Vector3)[] seen =
            [
                .. Grid(new(2.069f, 0.02f, -1.23f), Vector3.UnitZ * apart, 22, Vector3.UnitY * apart, 36, -Vector3.UnitX),
                .. Grid(new(0.02f, 0.001f, -1.23f), Vector3.UnitZ * apart, 39, Vector3.UnitX * apart, 32, Vector3.UnitY),
                .. Grid(new(0.02f, 0.02f, -1.249f), Vector3.UnitX * apart, 32, Vector3.UnitY * apart, 54, Vector3.UnitZ),
            ];
            (Vector3 Place, Vector3 Normal)[] points =
            [
                .. Grid(new(2.069f, 0.3f, -1.1f), Vector3.UnitZ * 0.2f, 6, Vector3.UnitY * 0.25f, 8, -Vector3.UnitX),
                .. Grid(new(0.1f, 0.001f, -1.1f), Vector3.UnitZ * 0.2f, 12, Vector3.UnitX * 0.25f, 8, Vector3.UnitY),
                .. Grid(new(0.1f, 0.2f, -1.249f), Vector3.UnitX * 0.25f, 8, Vector3.UnitY * 0.4f, 8, Vector3.UnitZ),
            ];
            var traced = new float[points.Length];
            Parallel.For(0, points.Length, i => traced[i] = FarWallTraced(points[i].Place, points[i].Normal));
            var triangles = FarWallBoxes.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1)).ToList();
            var near = new Vector3(-1, 1.5f, 0);
            var field = SnappedEngineField(near);
            var cells = field.Select(cascade => FieldCascade(triangles, new(cascade.X, cascade.Y, cascade.Z), cascade.W)).ToArray();
            var store = new SplitRun(new SplitStoreShape { Slots = 1024 }, points, CellLightBy(CorridorLight), 1);
            store.Seen(SplitRun.Floats(seen));
            void Stand(bool far, int count)
            {
                if (far)
                    store.Field(near with { X = -30 }, field[^1..], cells[^1]);
                else
                    store.Field(near, field, [.. cells.SelectMany(cascade => cascade)]);
                store.Frames(count);
            }
            (double Mean, double Part) Off()
            {
                var off = store.Gather().Select((light, i) => (double)MathF.Abs(light - traced[i]) / traced[i]).Order().ToArray();
                return (off.Average(), off[(int)(0.95 * off.Length)]);
            }
            Stand(true, FarWallFar);
            var before = Off();
            Stand(false, FarWallNear);
            var after = Off();
            var woken = store.WokenPast(FarWallFar);
            Stand(false, FarWallLater - FarWallNear);
            var later = Off();
            Stand(true, 1);
            Stand(false, 1);
            var again = store.WokenPast(FarWallFar + FarWallNear);
            var said = $"{points.Length} points about a wall lie {before.Mean:0.000} of their trace from it at the mean and {before.Part:0.000} at the 95th part on the split probes "
                + $"after {FarWallFar} frames of an eye 32 units off, and {after.Mean:0.000} and {after.Part:0.000} after {FarWallNear} frames of the eye beside it, {later.Mean:0.000} and {later.Part:0.000} after {FarWallLater}, "
                + $"{woken} probes of {store.Standing().Sum()} letting their rays go as it came and {again} as it stepped away and back";
            output.WriteLine(said);
            Assert.True(after.Mean < FarWallMean && after.Part < FarWallPart && later.Mean < FarWallLeft && woken > 0 && again == 0, said);
        }
    }
}
