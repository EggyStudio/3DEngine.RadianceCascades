using System.Numerics;
using Xunit;

namespace RadianceCascades.Tests;

/// <summary>
/// What a cell of the field keeps and resolves to, the code the splat gives it from the triangles
/// near it and the distance the resolve makes of that code, run on the CPU from the library's Slang
/// over a cascade of 32 cells of a quarter unit a side about the origin.
/// </summary>
public sealed class FieldCodeTests
{
    private const int Size = 32;
    private const float Cell = 0.25f, Band = 4;

    private static Vector3 Middle(int x, int y, int z) => new Vector3(-Size * Cell / 2) + (new Vector3(x, y, z) + new Vector3(0.5f)) * Cell;

    // The twelve triangles of a box of half side h about the origin, its faces looking out.
    private static List<(Vector3 A, Vector3 B, Vector3 C)> Box(float h)
    {
        var faces = new List<(Vector3, Vector3, Vector3)>();
        for (int axis = 0; axis < 3; axis++)
            foreach (var sign in new[] { -1f, 1f })
            {
                Vector3 n = default, u = default, v = default;
                n[axis] = sign; u[(axis + 1) % 3] = 1; v[(axis + 2) % 3] = 1;
                if (sign < 0) (u, v) = (v, u);
                var (a, b, c, d) = ((n - u - v) * h, (n + u - v) * h, (n + u + v) * h, (n - u + v) * h);
                faces.Add((a, b, c));
                faces.Add((a, c, d));
            }
        return faces;
    }

    private static float[] Triangles(IEnumerable<(Vector3 A, Vector3 B, Vector3 C, int Instance, bool DoubleSided)> triangles)
    {
        var all = triangles.ToList();
        var floats = new List<float> { all.Count };
        foreach (var (a, b, c, instance, sided) in all)
            floats.AddRange([a.X, a.Y, a.Z, b.X, b.Y, b.Z, c.X, c.Y, c.Z, instance, sided ? 1 : 0]);
        return [.. floats];
    }

    private static (float[] Distances, float[] Codes, float[] Sheets) Build(float[] triangles)
    {
        var (distances, codes, sheets) = (new float[Size * Size * Size], new float[2 * Size * Size * Size], new float[3 * Size * Size * Size]);
        Array.Fill(distances, float.NaN);
        CpuKernel.Run("field_code_cpu.slang", (Size / 4, Size / 4, Size / 4), triangles, distances, codes, sheets);
        return (distances, codes, sheets);
    }

    [CpuKernelFact]
    public void A_Box_Of_Two_Resolves_To_Its_Distances_Within_A_1024th_Of_A_Cell_At_Every_Cell_Of_Its_Band()
    {
        var (distances, _, _) = Build(Triangles(Box(1).Select(t => (t.A, t.B, t.C, 1, false))));
        int within = 0, faults = 0;
        string first = "";
        for (int z = 0; z < Size; z++)
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    var p = Middle(x, y, z);
                    var q = Vector3.Abs(p) - Vector3.One;
                    var exact = Vector3.Max(q, Vector3.Zero).Length() + MathF.Min(MathF.Max(q.X, MathF.Max(q.Y, q.Z)), 0);
                    if (MathF.Abs(exact) >= Band * Cell - Cell)
                        continue;
                    within++;
                    var d = distances[(z * Size + y) * Size + x];
                    if (MathF.Abs(d - exact) <= Cell / 1024 + 1e-6f)
                        continue;
                    if (faults++ == 0)
                        first = $"cell ({x}, {y}, {z}) at {p} resolved to {d} where the box is {exact} away";
                }
        // A box of two holds some 2,500 cells within three quarters of a unit of its faces.
        Assert.True(within > 2_000, $"only {within} cells lay within the band");
        Assert.True(faults == 0, $"{faults} of {within} cells off by more than a 1024th of a cell, the first {first}");
    }

    [CpuKernelFact]
    public void A_Cell_Between_Two_Blocks_That_Meet_Along_An_Edge_Is_Held_Inside_So_A_March_Through_The_Edge_Meets_The_Field()
    {
        // Two blocks a unit square across meeting along the z axis, one below and behind it in x
        // and y, the other above and before it, so the two cells between them about the edge lie
        // outside both, each beside a cell inside one block and across from a cell outside both.
        var unit = Box(0.5f);
        var blocks = unit.Select(t => (t.A - new Vector3(0.5f, 0.5f, 0), t.B - new Vector3(0.5f, 0.5f, 0), t.C - new Vector3(0.5f, 0.5f, 0), 1, false))
            .Concat(unit.Select(t => (t.A + new Vector3(0.5f, 0.5f, 0), t.B + new Vector3(0.5f, 0.5f, 0), t.C + new Vector3(0.5f, 0.5f, 0), 2, false)));
        var (distances, _, _) = Build(Triangles(blocks));
        var pinched = new float[Size * Size * Size];
        CpuKernel.Run("pinch_cpu.slang", (Size / 4, Size / 4, Size / 4), distances, pinched);
        foreach (var (x, y) in new[] { (16, 15), (15, 16) })
        {
            var index = (16 * Size + y) * Size + x;
            Assert.True(distances[index] > 0, $"the cell at {Middle(x, y, 16)} resolves outside both blocks, {distances[index]}");
            Assert.True(pinched[index] < 0, $"the cell at {Middle(x, y, 16)} between the blocks is held at {pinched[index]}, where it is held inside");
        }
        Assert.True(pinched[(16 * Size + 15) * Size + 15] < 0 && pinched[(16 * Size + 16) * Size + 16] < 0, "the cells inside each block stay inside");
        Assert.True(pinched[(16 * Size + 30) * Size + 30] > 0, "a cell far from both stays outside");
    }

    // The distances after the pinch of cells written by hand, alike in every layer along z.
    private static float[] Pinched(Func<int, int, float> cells)
    {
        var (distances, pinched) = (new float[Size * Size * Size], new float[Size * Size * Size]);
        for (int i = 0; i < distances.Length; i++)
            distances[i] = Cell * cells(i % Size, i / Size % Size);
        CpuKernel.Run("pinch_cpu.slang", (Size / 4, Size / 4, Size / 4), distances, pinched);
        return pinched;
    }

    [CpuKernelFact]
    public void A_March_Through_The_Edge_Two_Blocks_Meet_Along_Is_Stopped_From_Both_Sides_Wherever_Between_The_Cells_The_Edge_Lies()
    {
        // The edge lies at every tenth of a cell between the middles of cells 15 and 16 along x and
        // y, one block below it along both and the other above. A march goes from one of the two
        // open sides to the other, at five angles and up to a fifth of a cell beside the edge. A
        // march ends a tenth of a cell short of a surface, so the field itself is read too, and
        // falls to zero somewhere along each.
        const int Reads = 61;
        List<string> passed = [];
        for (int at = 0; at < 100; at++)
        {
            var (x, y) = (15 + at % 10 / 10f, 15 + at / 10 / 10f);
            var cells = Pinched((i, j) => MathF.Min(MathF.Abs(i - x), MathF.Abs(j - y)) * ((i < x) == (j < y) ? -1 : 1))
                .SelectMany(d => new[] { d, 0, 0, 0 }).ToArray();
            var edge = Middle(0, 0, 16) + Cell * new Vector3(x, y, 0);
            List<float> rays = [30], points = [30 * Reads];
            foreach (var side in new[] { 1, -1 })
                foreach (var degrees in new[] { 15, 30, 45, 60, 75 })
                    foreach (var beside in new[] { -0.2f, 0, 0.2f })
                    {
                        var (sin, cos) = MathF.SinCos(degrees * MathF.PI / 180);
                        var way = side * new Vector3(-cos, sin, 0);
                        var from = edge + Cell * (beside * new Vector3(sin, cos, 0) - 4 * way);
                        rays.AddRange([from.X, from.Y, from.Z, way.X, way.Y, way.Z, 0, 8 * Cell]);
                        for (int k = 0; k < Reads; k++)
                        {
                            var p = from + Cell * (2.5f + 3f * k / (Reads - 1)) * way;
                            points.AddRange([p.X, p.Y, p.Z]);
                        }
                    }
            var (hits, steps, reads) = (new float[60], new float[60 * 64], new float[60 * Reads]);
            CpuKernel.Run("field_read_cpu.slang", (30 * Reads, 1, 1), cells, points.ToArray(), reads, rays.ToArray(), hits, steps);
            passed.AddRange(hits.Select((t, i) => (t, i)).Where(h => h.t < 0).Select(h => $"ray {h.i / 2} by read {h.i % 2} with the edge at ({x}, {y})"));
            passed.AddRange(reads.Chunk(2 * Reads).Select((line, i) => (Least: line.Min(), i)).Where(l => l.Least > 1e-4f)
                .Select(l => $"line {l.i}, {l.Least / Cell} of a cell at the least, with the edge at ({x}, {y})"));
        }
        Assert.True(passed.Count == 0, $"{passed.Count} pass the edge, the first {passed.FirstOrDefault()}");
    }

    [CpuKernelFact]
    public void The_Open_Cells_Of_A_Rooms_Corner_Stay_Open_Beside_Walls_Whose_Cells_Read_A_Hair_Inside()
    {
        // Two walls less than a cell thick meet a fifth of a cell past the middle of cell 16 along
        // x and y. Their cells on either side read a hair inside, and the two in line with the
        // corner, one in the room and one past both walls, lie outside. The room is below 16.
        var pinched = Pinched((x, y) => (Math.Max(x, y), Math.Min(x, y)) switch
        {
            ( < 16, _) => 16.2f - Math.Max(x, y),
            (16, 16) => 0.2f,
            (17, 17) => 0.28f,
            ( < 18, _) => -0.001f,
            _ => Math.Max(x, y) - 16.8f,
        });
        float At(int x, int y) => pinched[(16 * Size + y) * Size + x] / Cell;
        Assert.True(At(15, 15) > 0, $"the room's cell 1.2 cells off both walls is held at {At(15, 15)}, where it is open");
        for (int at = 0; at < 16 * 16; at++)
            Assert.Equal(16.2f - Math.Max(at % 16, at / 16), At(at % 16, at / 16), 1e-4f);
        Assert.True(At(16, 16) < 0, $"the corner's own cell, a fifth of a cell off both walls, is held at {At(16, 16)}, where it closes the corner");
    }

    [CpuKernelFact]
    public void The_Open_Cells_Of_A_Rooms_Corner_Stay_Open_Between_Walls_Of_Single_Faces()
    {
        // Three square faces of no thickness on the cells' planes meet at the origin and look into
        // the room below it on every axis, each a mesh of its own whose edges are all open. A cell
        // past two of them is nearest their edges and reads as in front, 0.707 of a cell off, and
        // the room's cell across from it lies 0.5 of a cell off.
        List<float> faces = [6];
        for (int axis = 0; axis < 3; axis++)
        {
            Vector3 u = default, v = default;
            u[(axis + 1) % 3] = -2; v[(axis + 2) % 3] = -2;
            foreach (var (a, b, c, open) in new[] { (Vector3.Zero, v, u + v, 2 + 4), (Vector3.Zero, u + v, u, 4 + 8) })
                faces.AddRange([a.X, a.Y, a.Z, b.X, b.Y, b.Z, c.X, c.Y, c.Z, axis + 1, open]);
        }
        var (distances, _, _) = Build([.. faces]);
        var pinched = new float[Size * Size * Size];
        CpuKernel.Run("pinch_cpu.slang", (Size / 4, Size / 4, Size / 4), distances, pinched);
        float At(float[] cells, int x, int y, int z) => cells[(z * Size + y) * Size + x] / Cell;
        Assert.Equal((0.5f, -0.5f), (At(distances, 15, 15, 12), At(distances, 16, 15, 12)));
        Assert.Equal(0.707f, At(distances, 16, 16, 12), 1e-3f);
        for (int z = 9; z < 16; z++)
            for (int y = 9; y < 16; y++)
                for (int x = 9; x < 16; x++)
                    Assert.True(At(pinched, x, y, z) > 0, $"the room's cell ({x}, {y}, {z}), {At(distances, x, y, z)} of a cell off its walls, is held at {At(pinched, x, y, z)}");
    }

    [CpuKernelFact]
    public void A_Faces_Way_Read_Back_From_Its_Eight_Bits_Lies_Within_Fourteen_And_A_Half_Degrees_Of_It()
    {
        // The largest over 65,536 ways is 14.15 degrees, near the octahedron's folded corners,
        // where a square of its sixteen by sixteen spans the most of the sphere.
        var degrees = Enumerable.Repeat(180f, 256 * 256).ToArray();
        CpuKernel.Run("way_cpu.slang", (16, 16, 1), degrees);
        Assert.True(degrees.Max() <= 14.5f, $"a way read back {degrees.Max()} degrees from itself");
    }

    [CpuKernelFact]
    public void A_Sheets_Way_Read_Back_From_Its_32_Bits_Lies_Within_Four_Hundredths_Of_A_Degree_Of_It()
    {
        // The largest over 65,536 ways is 0.0343 degrees, where a face's eight bits read back 14.15
        // at most (wayCode).
        var degrees = Enumerable.Repeat(180f, 256 * 256).ToArray();
        CpuKernel.Run("sheet_way_cpu.slang", (16, 16, 1), degrees);
        Assert.True(degrees.Max() <= 0.04f, $"a sheet's way read back {degrees.Max():F5} degrees from itself");
    }

    [CpuKernelFact]
    public void A_Level_And_A_Tilted_Sheet_Keep_Their_Plane_In_Every_Cell_They_Pass_Within_A_1024th_Of_A_Cell_At_Its_Corners()
    {
        // Each cell keeps the plane through its own middle, so two cells beside each other that
        // kept planes along unlike ways would stand apart where they meet, and a ray leaving the
        // sheet's face would read its distance rise and fall cell by cell. The two read 0.00066
        // and 0.00089 of a cell off at most, within the 1024ths the code keeps the offset in, where
        // the planes along the code's eight bits of way lay 0.035 and 0.025 off (by a reading not
        // committed).
        var readings = new List<(Vector3 Normal, int Kept, float Worst)>();
        foreach (var normal in new[] { Vector3.UnitY, Vector3.Normalize(new Vector3(0.3f, 1, 0.2f)) })
        {
            var (u, at) = (Vector3.Normalize(Vector3.Cross(normal, Vector3.UnitZ)), new Vector3(0, 0.08f, 0));
            var v = Vector3.Cross(normal, u);
            var (a, b, c, d) = (at + (-u - v) * 3, at + (u - v) * 3, at + (u + v) * 3, at + (-u + v) * 3);
            var (_, _, sheets) = Build(Triangles([(a, b, c, 1, true), (a, c, d, 1, true)]));
            int kept = 0;
            float worst = 0;
            for (int z = 0; z < Size; z++)
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        var index = (z * Size + y) * Size + x;
                        var plane = new Vector3(sheets[index * 3], sheets[index * 3 + 1], sheets[index * 3 + 2]);
                        if (plane == Vector3.Zero)
                            continue;
                        kept++;
                        // The plane passes the points whose offset from the cell's middle along its
                        // way is its length less two cells, read against the sheet at each corner.
                        var (way, middle) = (Vector3.Normalize(plane), Middle(x, y, z));
                        var side = MathF.Sign(Vector3.Dot(way, normal));
                        for (int k = 0; k < 8; k++)
                        {
                            var corner = middle + new Vector3((k & 1) - 0.5f, (k >> 1 & 1) - 0.5f, (k >> 2) - 0.5f) * Cell;
                            var off = Vector3.Dot(way, corner - middle) - (plane.Length() - 2) * Cell - side * Vector3.Dot(normal, corner - at);
                            worst = MathF.Max(worst, MathF.Abs(off) / Cell);
                        }
                    }
            readings.Add((normal, kept, worst));
        }
        foreach (var (normal, kept, worst) in readings)
        {
            Assert.True(kept > 1_000, $"the sheet along {normal} kept its plane in only {kept} cells");
            Assert.True(worst <= 1f / 1024, $"the sheets kept a plane {string.Join(" and ", readings.Select(r => $"{r.Worst:F6}"))} of a cell off them at a cell's corner, of {string.Join(" and ", readings.Select(r => r.Kept))} cells");
        }
    }

    [CpuKernelFact]
    public void Two_Meshes_Coplanar_Faces_Give_A_Cell_Two_Codes_Of_Which_The_Lesser_Instance_Keeps_It()
    {
        // Two squares in one plane, of instances 9 and 4, overlapping over the cells about the
        // origin, so the splat's minimum keeps one code whichever triangle a thread takes first and
        // the paint takes the triangle whose code that is, one alone.
        var square = new List<(Vector3, Vector3, Vector3)>
        {
            (new(-2, 0.05f, -2), new(2, 0.05f, -2), new(2, 0.05f, 2)),
            (new(-2, 0.05f, -2), new(2, 0.05f, 2), new(-2, 0.05f, 2)),
        };
        var both = square.Select(t => (t.Item1, t.Item2, t.Item3, 9, true)).Concat(square.Select(t => (t.Item1, t.Item2, t.Item3, 4, true)));
        var (_, codes, _) = Build(Triangles(both));
        var index = (16 * Size + 16) * Size + 16;
        uint Code(float[] halves) => (uint)halves[index * 2] | (uint)halves[index * 2 + 1] << 16;
        Assert.True((Code(codes) & 127) == 4, $"the cell kept instance {Code(codes) & 127}, where the lesser of 4 and 9 keeps it");
        var nine = Code(Build(Triangles(square.Select(t => (t.Item1, t.Item2, t.Item3, 9, true)))).Codes);
        Assert.True(nine != Code(codes), "the two instances' faces give the cell two codes, so the paint takes one of them alone");
        Assert.True(nine >> 7 == Code(codes) >> 7, "the two codes are alike but for the instance's bits");
    }

    [CpuKernelFact]
    public void A_Double_Sided_Sheet_Between_Two_Cells_Keeps_Its_Plane_In_Both_Within_A_1024th_Of_A_Cell()
    {
        // A sheet at 0.08 above the plane between two layers of cells' middles, a third of a cell
        // from the cell below and the cell above it alike, each keeping the plane it lies past.
        const float at = 0.08f;
        var sheet = new List<(Vector3, Vector3, Vector3, int, bool)>
        {
            (new(-2, at, -2), new(2, at, -2), new(2, at, 2), 1, true),
            (new(-2, at, -2), new(2, at, 2), new(-2, at, 2), 1, true),
        };
        var (distances, _, sheets) = Build(Triangles(sheet));
        foreach (var y in new[] { 15, 16 })
        {
            var index = (16 * Size + y) * Size + 16;
            var plane = new Vector3(sheets[index * 3], sheets[index * 3 + 1], sheets[index * 3 + 2]);
            var middle = Middle(16, y, 16).Y;
            // The plane is its way times two cells more than its offset from the cell's middle, in
            // cells, so the offset along the way read back is where the sheet lies.
            var way = Vector3.Normalize(plane);
            var offset = (plane.Length() - 2) * Cell * MathF.Sign(Vector3.Dot(way, Vector3.UnitY));
            Assert.True(plane != Vector3.Zero, $"the cell at y {middle} keeps no plane");
            Assert.True(MathF.Abs(MathF.Abs(middle - at) - MathF.Abs(offset)) <= Cell / 1024 + 1e-5f,
                $"the cell at y {middle} keeps a plane {offset} off where the sheet lies {at - middle} off");
            Assert.True(distances[index] > 0, $"a double-sided sheet holds the cell at y {middle} at its distance, {distances[index]}");
        }
    }
}
