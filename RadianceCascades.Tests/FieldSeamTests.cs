using System.Numerics;
using Xunit;

namespace RadianceCascades.Tests;

/// <summary>
/// A double-sided sheet resting on a box's walls' tops, read by rays marched up through the cells
/// by the walls' inner faces, which keep the walls' codes and not the sheet's plane, built, mended
/// and read on the CPU from the library's Slang over a cascade of 32 cells of a quarter unit.
/// </summary>
public sealed class FieldSeamTests
{
    internal const int Size = 32;

    // A box 4 units inside, its walls three cells thick from y -2 to 2 on a floor, and a sheet at
    // y 2 over the walls' tops, each triangle's corners, instance and whether it is double-sided.
    private static List<float> Triangles()
    {
        var floats = new List<float> { 0 };
        void Box(Vector3 low, Vector3 high, int instance)
        {
            var middle = (low + high) * 0.5f;
            var half = (high - low) * 0.5f;
            for (int axis = 0; axis < 3; axis++)
                foreach (var sign in new[] { -1f, 1f })
                {
                    Vector3 n = default, u = default, v = default;
                    n[axis] = sign; u[(axis + 1) % 3] = 1; v[(axis + 2) % 3] = 1;
                    if (sign < 0) (u, v) = (v, u);
                    var (a, b, c, d) = (middle + (n - u - v) * half, middle + (n + u - v) * half, middle + (n + u + v) * half, middle + (n - u + v) * half);
                    floats.AddRange([a.X, a.Y, a.Z, b.X, b.Y, b.Z, c.X, c.Y, c.Z, instance, 0]);
                    floats.AddRange([a.X, a.Y, a.Z, c.X, c.Y, c.Z, d.X, d.Y, d.Z, instance, 0]);
                    floats[0] += 2;
                }
        }
        const float o = 2.75f;
        Box(new(-o, -2.75f, -o), new(o, -2, o), 1);
        Box(new(2, -2, -o), new(o, 2, o), 2);
        Box(new(-o, -2, -o), new(-2, 2, o), 3);
        Box(new(-2, -2, 2), new(2, 2, o), 4);
        Box(new(-2, -2, -o), new(2, 2, -2), 5);
        floats.AddRange([-o, 2, -o, o, 2, -o, o, 2, o, 6, 1, -o, 2, -o, o, 2, o, -o, 2, o, 6, 1]);
        floats[0] += 2;
        return floats;
    }

    // A sheet 4 units long and 2 high standing along a way on a solid ground whose top lies at a
    // height.
    internal static List<float> Standing(Vector3 along, float ground)
    {
        const float o = 2.75f;
        var floats = new List<float> { 4 };
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int instance, int doubleSided)
        {
            floats.AddRange([a.X, a.Y, a.Z, b.X, b.Y, b.Z, c.X, c.Y, c.Z, instance, doubleSided]);
            floats.AddRange([a.X, a.Y, a.Z, c.X, c.Y, c.Z, d.X, d.Y, d.Z, instance, doubleSided]);
        }
        var up = Vector3.UnitY;
        Quad(new(-o, ground, -o), new(-o, ground, o), new(o, ground, o), new(o, ground, -o), 1, 0);
        Quad(ground * up - 2 * along, ground * up + 2 * along, (ground + 2) * up + 2 * along, (ground + 2) * up - 2 * along, 2, 1);
        return floats;
    }

    // Each cell's distance and plane as the resolve writes them of the triangles, and the plane it
    // takes of the seam.
    internal static (float[] Cells, float[] Seams) Built(List<float> triangles)
    {
        var (distances, codes, sheets) = (new float[Size * Size * Size], new float[2 * Size * Size * Size], new float[3 * Size * Size * Size]);
        CpuKernel.Run("field_code_cpu.slang", (Size / 4, Size / 4, Size / 4), triangles.ToArray(), distances, codes, sheets);
        var cells = new float[4 * Size * Size * Size];
        for (int i = 0; i < distances.Length; i++)
            (cells[i * 4], cells[i * 4 + 1], cells[i * 4 + 2], cells[i * 4 + 3]) = (distances[i], sheets[i * 3], sheets[i * 3 + 1], sheets[i * 3 + 2]);
        var seams = new float[3 * Size * Size * Size];
        CpuKernel.Run("field_seam_cpu.slang", (Size / 4, Size / 4, Size / 4), cells, codes, seams);
        return (cells, seams);
    }

    // Where each ray first meets the field reading the sheets' planes, or below zero where it
    // meets nothing.
    private static float[] March((Vector3 Origin, Vector3 Way)[] rays)
    {
        var (cells, seams) = Built(Triangles());
        for (int i = 0; i < Size * Size * Size; i++)
            if (seams[i * 3] != 0 || seams[i * 3 + 1] != 0 || seams[i * 3 + 2] != 0)
                (cells[i * 4 + 1], cells[i * 4 + 2], cells[i * 4 + 3]) = (seams[i * 3], seams[i * 3 + 1], seams[i * 3 + 2]);
        var r = new List<float> { rays.Length };
        foreach (var (origin, way) in rays)
            r.AddRange([origin.X, origin.Y, origin.Z, way.X, way.Y, way.Z, 0, 2.5f]);
        var (hits, steps) = (new float[2 * rays.Length], new float[2 * 64 * rays.Length]);
        CpuKernel.Run("field_read_cpu.slang", ((uint)rays.Length, 1, 1), cells, new float[] { 0 }, new float[2], r.ToArray(), hits, steps);
        return Enumerable.Range(0, rays.Length).Select(k => hits[k * 2 + 1]).ToArray();
    }

    [CpuKernelFact]
    public void A_Ray_Up_Through_The_Cells_By_A_Walls_Face_Meets_A_Sheet_Resting_On_The_Walls_Top()
    {
        // Rays from y 1 straight up and leaning 20 degrees toward the wall, spread a fiftieth of a
        // unit apart over the last half unit before the wall's inner face at x 2, the cells by the
        // face keeping the wall's code where the sheet and the face lie as near their middles.
        var rays = new List<(Vector3, Vector3)>();
        for (int k = 0; k < 25; k++)
        {
            var x = 1.5f + 0.02f * k;
            rays.Add((new(x, 1, 0.1f), Vector3.UnitY));
            rays.Add((new(x - 0.364f, 1, 0.1f), Vector3.Normalize(new(0.364f, 1, 0))));
        }
        var hits = March([.. rays]);
        var passed = Enumerable.Range(0, rays.Count)
            .Where(k => hits[k] < 0 || rays[k].Item1.Y + rays[k].Item2.Y * hits[k] > 2.1f)
            .Select(k => $"({rays[k].Item1.X + rays[k].Item2.X * (1 / rays[k].Item2.Y):0.00} at the lid)")
            .ToList();
        Assert.True(passed.Count == 0, $"{passed.Count} of {rays.Count} rays passed the sheet, crossing its height at " + string.Join(", ", passed));
    }

    [CpuKernelFact]
    public void A_Sheet_Standing_On_A_Solid_Ground_Gives_The_Cells_By_Its_Foot_Its_Plane()
    {
        // The ground's top and the sheet both lie on the cells' faces, so a cell by the foot lies
        // half a cell from each and keeps the ground's code. The sheet faces each of four ways,
        // and the cells asked lie on both its sides, half a unit in from its ends.
        var without = new List<string>();
        foreach (var (u, facing) in new[] { (Vector3.UnitX, "z"), (-Vector3.UnitX, "-z"), (Vector3.UnitZ, "-x"), (-Vector3.UnitZ, "x") })
        {
            var (_, seams) = Built(Standing(u, 0));
            for (int along = 10; along < 22; along++)
                for (int side = 15; side <= 16; side++)
                {
                    var (x, z) = u.X != 0 ? (along, side) : (side, along);
                    int i = ((z * Size + 16) * Size + x) * 3;
                    if (seams[i] == 0 && seams[i + 1] == 0 && seams[i + 2] == 0)
                        without.Add($"{facing} at ({x}, 16, {z})");
                }
        }
        Assert.True(without.Count == 0, $"{without.Count} of 96 cells by a foot keep no plane, by sheets facing " + string.Join(", ", without));
    }

    [CpuKernelFact]
    public void A_Plane_A_Rounding_Step_Past_Half_A_Cell_Is_Lent_And_One_Two_Steps_Of_A_Code_Past_It_Is_Not()
    {
        // The length a cell keeps a plane at is two cells and its offset from the cell's middle.
        // Each case is a cell in front of a solid's face with the plane kept in the cell above it,
        // which passes both cells' middles as far off.
        const float code = 1f / 1024;
        (float Kept, bool Lent)[] lengths =
        [
            (2.5f, true), (MathF.BitIncrement(2.5f), true), (2.5f + 2 * code, false),
            (1.5f, true), (MathF.BitDecrement(1.5f), true), (1.5f - 2 * code, false),
        ];
        Vector3[] ways = [Vector3.UnitX, -Vector3.UnitX, Vector3.UnitZ, -Vector3.UnitZ];
        var (cells, codes, seams) = (new float[4 * Size * Size * Size], new float[2 * Size * Size * Size], new float[3 * Size * Size * Size]);
        for (int i = 0; i < Size * Size * Size; i++)
            codes[i * 2 + 1] = 1;
        int At(int way, int length, int y) => ((4 + 6 * way) * Size + y) * Size + 3 + 4 * length;
        for (int w = 0; w < ways.Length; w++)
            for (int l = 0; l < lengths.Length; l++)
                (ways[w] * lengths[l].Kept).CopyTo(cells, At(w, l, 17) * 4 + 1);
        CpuKernel.Run("field_seam_cpu.slang", (Size / 4, Size / 4, Size / 4), cells, codes, seams);
        var wrong = new List<string>();
        for (int w = 0; w < ways.Length; w++)
            for (int l = 0; l < lengths.Length; l++)
            {
                var lent = new Vector3(seams.AsSpan(At(w, l, 16) * 3, 3));
                var due = lengths[l].Lent ? ways[w] * lengths[l].Kept : Vector3.Zero;
                if ((lent - due).Length() > 1e-5f)
                    wrong.Add($"{ways[w]} at {lengths[l].Kept - 2:0.0000000} lent {lent}");
            }
        Assert.True(wrong.Count == 0, $"{wrong.Count} of 24 planes: " + string.Join(", ", wrong));
    }
}
