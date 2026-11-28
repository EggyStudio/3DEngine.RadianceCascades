using System.Numerics;
using Xunit;

namespace RadianceCascades.Tests;

/// <summary>
/// The light a ray's hit takes of the split store (splitHitLight), read where the store's light is
/// known everywhere.
/// </summary>
public sealed partial class ProbeMergeTests
{
    [CpuKernelFact]
    public void A_Hit_On_A_Closed_Room_Whose_Every_Face_Sends_The_Same_Light_Takes_That_Light_Of_The_Split_Probes()
    {
        // The lamp's closed box, 8 a side inside, each surface sending a light of 1 under a black
        // sky, seen at points every half unit over its six faces, each facing into the room, from
        // the room's middle over the module's field. After 32 frames a hit at each point every
        // eighth of a unit over the faces, four to each seen point's square, takes pi, since every
        // way of every probe holds a light of 1, the hits by the room's edges among them, toward
        // whose places the probes about them let none through. The room's faces lie on the store's
        // grid's planes, where the probes about a place a whole finest spacing off the face hold
        // none of the probes the face's points asked for.
        var triangles = LampBoxes.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1)).ToList();
        const float off = 0.001f;
        static List<(Vector3, Vector3)> Faces(float step)
        {
            var faces = new List<(Vector3, Vector3)>();
            for (var a = -4 + step / 2; a < 4; a += step)
                for (var b = step / 2; b < 8; b += step)
                {
                    faces.Add((new(-4 + off, b, a), Vector3.UnitX));
                    faces.Add((new(4 - off, b, a), -Vector3.UnitX));
                    faces.Add((new(a, b, -4 + off), Vector3.UnitZ));
                    faces.Add((new(a, b, 4 - off), -Vector3.UnitZ));
                }
            for (var a = -4 + step / 2; a < 4; a += step)
                for (var b = -4 + step / 2; b < 4; b += step)
                {
                    faces.Add((new(a, off, b), Vector3.UnitY));
                    faces.Add((new(a, 8 - off, b), -Vector3.UnitY));
                }
            return faces;
        }
        var seen = Faces(0.5f).ToArray();
        var hits = Faces(0.125f).ToArray();
        var store = new SplitRun(CorridorSplitShape, hits, CellLightBy(_ => 1f), 0);
        store.Field(new(0, 4, 0), [new(Corner, Cell)], FieldCascade(triangles, Corner, Cell));
        store.Seen(SplitRun.Floats(seen));
        store.Frames(32);
        var read = store.HitLights().Select(t => t / MathF.PI).ToArray();
        var line = $"the closed room's {hits.Length} hits from {seen.Length} points seen read {read.Min():0.0000} to {read.Max():0.0000}, "
            + $"{read.Count(q => q == 0)} of them none";
        output.WriteLine(line);
        Assert.True(read.All(q => Math.Abs(q - 1) <= 0.005f), line);
    }
}
