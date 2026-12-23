using System.Numerics;
using Xunit;

namespace RadianceCascades.Tests;

/// <summary>
/// The field's distance at a point and the march of a ray through it, read from the cells a box of
/// two and a double-sided sheet resolve to, built and read on the CPU from the library's Slang over
/// a cascade of 32 cells of a quarter unit a side about the origin.
/// </summary>
public sealed class FieldReadTests
{
    private const int Size = 32;
    private const float Cell = 0.25f;

    // The box of two's twelve triangles, and a double-sided sheet at 0.08 four units square.
    internal static IEnumerable<(Vector3 A, Vector3 B, Vector3 C, bool DoubleSided)> Box(float h)
    {
        for (int axis = 0; axis < 3; axis++)
            foreach (var sign in new[] { -1f, 1f })
            {
                Vector3 n = default, u = default, v = default;
                n[axis] = sign; u[(axis + 1) % 3] = 1; v[(axis + 2) % 3] = 1;
                if (sign < 0) (u, v) = (v, u);
                var (a, b, c, d) = ((n - u - v) * h, (n + u - v) * h, (n + u + v) * h, (n - u + v) * h);
                yield return (a, b, c, false);
                yield return (a, c, d, false);
            }
    }

    private static IEnumerable<(Vector3 A, Vector3 B, Vector3 C, bool DoubleSided)> Sheet(float at)
    {
        yield return (new(-2, at, -2), new(2, at, -2), new(2, at, 2), true);
        yield return (new(-2, at, -2), new(2, at, 2), new(-2, at, 2), true);
    }

    // A box from low to high, and a double-sided quad through a, b, c and d.
    internal static IEnumerable<(Vector3 A, Vector3 B, Vector3 C, bool DoubleSided)> Cuboid(Vector3 low, Vector3 high)
    {
        Vector3 Placed(Vector3 q) => (low + high) / 2 + q * (high - low) / 2;
        return Box(1).Select(t => (Placed(t.A), Placed(t.B), Placed(t.C), false));
    }

    internal static IEnumerable<(Vector3 A, Vector3 B, Vector3 C, bool DoubleSided)> Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        yield return (a, b, c, true);
        yield return (a, c, d, true);
    }

    // The cells the triangles resolve to, each its distance and its plane, with the plane the seam
    // pass lends where seam is set, as a field's build runs it.
    internal static float[] Cells(IEnumerable<(Vector3 A, Vector3 B, Vector3 C, bool DoubleSided)> triangles, bool seam = false) =>
        Built(triangles, seam).Cells;

    // The same with the second plane each cell keeps where two sheets pass as near it.
    internal static (float[] Cells, float[] Seconds) Built(IEnumerable<(Vector3 A, Vector3 B, Vector3 C, bool DoubleSided)> triangles, bool seam = false)
    {
        var all = triangles.ToList();
        var floats = new List<float> { all.Count };
        foreach (var (a, b, c, sided) in all)
            floats.AddRange([a.X, a.Y, a.Z, b.X, b.Y, b.Z, c.X, c.Y, c.Z, 1, sided ? 1 : 0]);
        var (distances, codes, sheets) = (new float[Size * Size * Size], new float[2 * Size * Size * Size], new float[3 * Size * Size * Size]);
        CpuKernel.Run("field_code_cpu.slang", (Size / 4, Size / 4, Size / 4), floats.ToArray(), distances, codes, sheets);
        var cells = new float[4 * Size * Size * Size];
        for (int i = 0; i < distances.Length; i++)
            (cells[i * 4], cells[i * 4 + 1], cells[i * 4 + 2], cells[i * 4 + 3]) = (distances[i], sheets[i * 3], sheets[i * 3 + 1], sheets[i * 3 + 2]);
        if (seam)
        {
            var seams = new float[3 * Size * Size * Size];
            CpuKernel.Run("field_seam_cpu.slang", (Size / 4, Size / 4, Size / 4), cells, codes, seams);
            for (int i = 0; i < distances.Length; i++)
                if (seams[i * 3] != 0 || seams[i * 3 + 1] != 0 || seams[i * 3 + 2] != 0)
                    (cells[i * 4 + 1], cells[i * 4 + 2], cells[i * 4 + 3]) = (seams[i * 3], seams[i * 3 + 1], seams[i * 3 + 2]);
        }
        var seconds = new float[3 * Size * Size * Size];
        CpuKernel.Run("field_second_cpu.slang", (Size / 4, Size / 4, Size / 4), floats.ToArray(), codes, seconds);
        return (cells, seconds);
    }

    private static (float[] Distances, float[] Hits, float[] Steps) Read(float[] cells, Vector3[] points, (Vector3 Origin, Vector3 Way, float From, float To)[] rays)
    {
        var p = new List<float> { points.Length };
        foreach (var point in points) p.AddRange([point.X, point.Y, point.Z]);
        var r = new List<float> { rays.Length };
        foreach (var (origin, way, from, to) in rays) r.AddRange([origin.X, origin.Y, origin.Z, way.X, way.Y, way.Z, from, to]);
        var (distances, hits, steps) = (new float[2 * Math.Max(1, points.Length)], new float[2 * Math.Max(1, rays.Length)], new float[2 * 64 * Math.Max(1, rays.Length)]);
        CpuKernel.Run("field_read_cpu.slang", ((uint)Math.Max(points.Length, rays.Length), 1, 1), cells, p.ToArray(), distances, r.ToArray(), hits, steps);
        return (distances, hits, steps);
    }

    private static float BoxDistance(Vector3 p)
    {
        var q = Vector3.Abs(p) - Vector3.One;
        return Vector3.Max(q, Vector3.Zero).Length() + MathF.Min(MathF.Max(q.X, MathF.Max(q.Y, q.Z)), 0);
    }

    // Each ray's end through the sheets' leaving march and through the probes', -1 where it met
    // nothing, from a thousandth off a face along the ways given, marched three and a half units.
    private static (float Sheets, float Probes)[] Leave(float[] cells, List<(Vector3 Origin, Vector3 Way)> rays)
    {
        var r = new List<float> { rays.Count };
        foreach (var (origin, way) in rays) r.AddRange([origin.X, origin.Y, origin.Z, way.X, way.Y, way.Z, 3.5f, 0]);
        var hits = new float[8 * rays.Count];
        CpuKernel.Run("field_leave_cpu.slang", ((uint)rays.Count, 1, 1), cells, r.ToArray(), hits);
        return [.. Enumerable.Range(0, rays.Count).Select(k => (hits[k * 8 + 1], hits[k * 8 + 4] == 0 ? hits[k * 8 + 3] : -1f))];
    }

    // 64 ways spread over the half of the sphere n faces and 32 a quarter of a degree to five over
    // the face, about it every 45 degrees.
    private static List<Vector3> Over(Vector3 n)
    {
        var u = Vector3.Normalize(Vector3.Cross(MathF.Abs(n.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX, n));
        var v = Vector3.Cross(n, u);
        var ways = Enumerable.Range(0, 64).Select(k =>
        {
            var (z, turn) = (1 - (k + 0.5f) / 64, k * MathF.PI * (3 - MathF.Sqrt(5)));
            var r = MathF.Sqrt(1 - z * z);
            return Vector3.Normalize(n * z + u * (r * MathF.Cos(turn)) + v * (r * MathF.Sin(turn)));
        }).ToList();
        foreach (var degrees in new[] { 0.25f, 1f, 2f, 5f })
            for (int k = 0; k < 8; k++)
            {
                var (e, a) = (degrees * MathF.PI / 180, k * MathF.PI / 4 + 0.1f);
                ways.Add(Vector3.Normalize(n * MathF.Sin(e) + (u * MathF.Cos(a) + v * MathF.Sin(a)) * MathF.Cos(e)));
            }
        return ways;
    }

    [CpuKernelFact]
    public void The_Distance_At_A_Point_About_A_Box_Of_Two_Lies_Near_The_Boxs_Own()
    {
        var random = new Random(3);
        var points = new List<Vector3>();
        while (points.Count < 400)
        {
            var p = new Vector3(random.NextSingle() * 4 - 2, random.NextSingle() * 4 - 2, random.NextSingle() * 4 - 2);
            if (MathF.Abs(BoxDistance(p)) < 0.6f)
                points.Add(p);
        }
        var (distances, _, _) = Read(Cells(Box(1)), [.. points], []);
        var worst = points.Select((p, i) => MathF.Abs(distances[i * 2] - BoxDistance(p))).Max();
        // The blend of the cells' distances rounds the box's edges and corners, 0.286 of a cell off
        // at worst over these points.
        Assert.True(worst <= 0.3f * Cell, $"the distance read about a box of two lies {worst / Cell:0.000} of a cell from the box's at worst");
    }

    [CpuKernelFact]
    public void A_Ray_Toward_The_Box_Meets_Its_Face_And_One_Over_It_Meets_Nothing()
    {
        var rays = new List<(Vector3, Vector3, float, float)>();
        for (int k = 0; k < 9; k++)
            rays.Add((new Vector3(-0.8f + 0.2f * k, 0.3f, -3.5f), Vector3.UnitZ, 0, 6));
        rays.Add((new Vector3(0, 1.5f, -3.5f), Vector3.UnitZ, 0, 6));
        // Rays leaning toward the face, so their steps do not land on it, each a fifth to a half
        // off straight on.
        for (int k = 0; k < 4; k++)
            rays.Add((new Vector3(-0.6f, 0.2f, -3.5f), Vector3.Normalize(new Vector3(0.2f + 0.1f * k, 0.05f * k, 1)), 0, 6));
        var (_, hits, steps) = Read(Cells(Box(1)), [], [.. rays]);
        var (shortest, past) = (0f, 0f);
        for (int k = 0; k < rays.Count; k++)
        {
            if (k == 9)
                continue;
            // The face at z -1 lies where the ray's z has gone 2.5.
            var face = 2.5f / rays[k].Item2.Z;
            Assert.True(hits[k * 2] > 0, $"ray {k} met nothing, its face at {face}");
            (shortest, past) = (MathF.Max(shortest, face - hits[k * 2]), MathF.Max(past, hits[k * 2] - face));
            Assert.True(hits[k * 2 + 1] == hits[k * 2], $"ray {k} met the box at {hits[k * 2 + 1]} reading the planes, at {hits[k * 2]} not");
        }
        // A march stops within a tenth of a cell of a surface and steps a quarter of a cell at
        // least, so a ray that comes at a face aslant may stop short of it by the tenth or past it
        // by the step. These rays stop 0.043 of a cell short and 0.144 past at worst.
        Assert.True(shortest <= 0.1f * Cell && past <= 0.25f * Cell, $"a ray met the box {shortest / Cell:0.000} of a cell short of its face and {past / Cell:0.000} past it at worst");
        Assert.True(hits[9 * 2] < 0 && hits[9 * 2 + 1] < 0, $"the ray half a unit over the box met something at {hits[9 * 2]}");
        // Each step goes on by the distance read, a quarter of a cell at least, never back.
        for (int s = 1; s < 64 && steps[(0 * 64 + s) * 2] > 0; s++)
            Assert.True(steps[(0 * 64 + s) * 2] - steps[(0 * 64 + s - 1) * 2] >= Cell * 0.25f - 1e-6f, $"step {s} went on by less than a quarter of a cell");
    }

    [CpuKernelFact]
    public void A_Ray_From_Either_Side_Of_A_Double_Sided_Sheet_Meets_It_On_Its_Own_Side_Within_The_Sheets_Hold_And_The_Marchs_Hit()
    {
        const float at = 0.08f;
        var rays = new (Vector3, Vector3, float, float)[] { (new(0.3f, 1, 0.1f), -Vector3.UnitY, 0, 3), (new(0.3f, -1, 0.1f), Vector3.UnitY, 0, 3) };
        var (_, hits, _) = Read(Cells(Sheet(at)), [], rays);
        for (int k = 0; k < 2; k++)
        {
            // The sheet is held a quarter of a cell either side of its plane and a march meets a
            // surface within a tenth of a cell of it, so the ray stops within 0.35 of a cell of the
            // plane and on the side it came from.
            var met = rays[k].Item1.Y + rays[k].Item2.Y * hits[k * 2 + 1];
            var off = (met - at) / Cell * MathF.Sign(rays[k].Item1.Y - at);
            Assert.True(hits[k * 2 + 1] > 0 && off >= 0 && off <= 0.35f, $"the ray from {rays[k].Item1.Y} met the sheet {off:0.000} of a cell off its plane on its own side");
        }
    }

    [CpuKernelFact]
    public void A_Ray_Off_A_Face_Steps_Off_It_Through_The_Sheets_As_The_Probes_Rays_Do_Each_Step_Counted()
    {
        // Rays a thousandth off the box of two's faces, along 16 ways about the sphere and the 4
        // along the face, under a solid sheet at 2.5, and one along the sheet's upper face, which
        // runs out of steps before it runs off the sheet.
        var rays = new List<(Vector3 Origin, Vector3 Way, float To, float Out)>();
        var ways = Enumerable.Range(0, 16).Select(k =>
        {
            var (y, turn) = (1 - (k + 0.5f) / 8, k * MathF.PI * (3 - MathF.Sqrt(5)));
            var r = MathF.Sqrt(1 - y * y);
            return new Vector3(r * MathF.Cos(turn), y, r * MathF.Sin(turn));
        }).ToList();
        for (int axis = 0; axis < 3; axis++)
            foreach (var sign in new[] { -1f, 1f })
            {
                Vector3 n = default, u = default, v = default;
                n[axis] = sign; u[(axis + 1) % 3] = 1; v[(axis + 2) % 3] = 1;
                foreach (var a in new[] { -0.6f, 0, 0.6f })
                    foreach (var b in new[] { -0.6f, 0, 0.6f })
                        foreach (var way in ways.Concat([u, -u, v, -v]))
                            rays.Add((n * 1.001f + u * a + v * b, way, 6, Vector3.Dot(way, n)));
            }
        rays.Add((new Vector3(-1.95f, 2.501f, 0.3f), Vector3.UnitX, 6, 0));
        var r = new List<float> { rays.Count };
        foreach (var (origin, way, to, _) in rays) r.AddRange([origin.X, origin.Y, origin.Z, way.X, way.Y, way.Z, to, 0]);
        var hits = new float[8 * rays.Count];
        CpuKernel.Run("field_leave_cpu.slang", ((uint)rays.Count, 1, 1), Cells(Box(1).Concat(Sheet(2.5f))), r.ToArray(), hits);
        var (unlike, atOnce, own, sheet, into, left, capped, deepest) = (0, 0, 0, 0, 0, 0, 0, 0f);
        for (int k = 0; k < rays.Count; k++)
        {
            var (sheets, taken, ended, probeTaken) = (hits[k * 8 + 1], hits[k * 8 + 2], hits[k * 8 + 4], hits[k * 8 + 5]);
            var probe = ended == 0 ? hits[k * 8 + 3] : -1;
            if (MathF.Abs(sheets - probe) > 1e-6f || taken != probeTaken)
                unlike++;
            if (k < rays.Count - 1 && hits[k * 8] == 0)
                atOnce++;
            if (sheets < 0)
            {
                (left, capped) = taken < 64 ? (left + 1, capped) : (left, capped + 1);
                continue;
            }
            var met = rays[k].Origin + rays[k].Way * sheets;
            if (MathF.Abs(met.Y - 2.5f) < Cell)
                sheet++;
            else if (rays[k].Out < 0)
                (into, deepest) = (into + 1, MathF.Max(deepest, -BoxDistance(met)));
            else
                own++;
        }
        var said = $"of {rays.Count} rays {unlike} end otherwise through the sheets than as the probes' rays, {atOnce} of {rays.Count - 1} "
            + $"off the box meet its face at once through the sheets marched from their start, and leaving it {own} not going into it "
            + $"meet it, {sheet} meet the sheet, {into} going into it meet it {deepest / Cell:0.000} of a cell within at most, "
            + $"{left} leave the field and {capped} run out of steps";
        Console.WriteLine(said);
        Assert.True(unlike == 0 && own == 0 && sheet > 0 && into > 0 && left > 0 && capped > 0, said);
    }

    [CpuKernelFact]
    public void A_Ray_Leaving_A_Face_Ends_On_A_Sheet_Within_The_Band_About_It_And_On_None_Of_Its_Own()
    {
        // Rays a thousandth off a face at three places, through the sheets' leaving march and the
        // probes', over cells built with the seam pass. A floor's ray meets a sheet lying 0.02,
        // 0.05 or 0.1 above it or standing 0.01 or 0.03 off its start, each within the band about
        // the floor, where marched on through the band 262, 15, 212, 144 and 84 of them passed it
        // (by readings not committed). A sheet's own face and an open floor end no ray.
        var (floorLow, floorHigh) = (new Vector3(-3.5f, -1, -3.5f), new Vector3(3.5f, 0, 3.5f));
        var floor = Cuboid(floorLow, floorHigh).ToList();
        var places = new[] { -0.4f, 0.13f, 0.7f };
        var (unlike, faults) = (0, new List<string>());
        void Read(string name, float[] cells, Vector3 n, Func<float, Vector3> origin, Func<Vector3, Vector3, float, bool> fault,
            Func<Vector3, Vector3, bool> meets)
        {
            var rays = places.SelectMany(z => Over(n).Select(w => (origin(z), w))).ToList();
            var ends = Leave(cells, rays);
            var (wrong, met) = (0, 0);
            for (int k = 0; k < rays.Count; k++)
            {
                var (sheets, probes) = ends[k];
                if (MathF.Abs(sheets - probes) > 1e-5f)
                    unlike++;
                met += meets(rays[k].Item1, rays[k].w) ? 1 : 0;
                wrong += fault(rays[k].Item1, rays[k].w, sheets) ? 1 : 0;
            }
            faults.Add($"{name} {wrong} of {(met > 0 ? met : rays.Count)}");
        }
        foreach (var at in new[] { 0.02f, 0.05f, 0.1f })
        {
            var lying = Cells(floor.Concat(Quad(new(-2, at, -2), new(2, at, -2), new(2, at, 2), new(-2, at, 2))), true);
            bool Meets(Vector3 o, Vector3 w)
            {
                var x = o + w * ((at - o.Y) / w.Y);
                return MathF.Abs(x.X) <= 2 && MathF.Abs(x.Z) <= 2;
            }
            Read($"a floor's ray passing a sheet {at} above it", lying, Vector3.UnitY, z => new(-0.57f, 0.001f, z),
                (o, w, t) => Meets(o, w) && (t < 0 || (o + w * t).Y > at + 0.35f * Cell), Meets);
        }
        var standing = Cells(floor.Concat(Quad(new(0, 0, -2), new(0, 2, -2), new(0, 2, 2), new(0, 0, 2))), true);
        bool Stands(Vector3 o, Vector3 w)
        {
            if (w.X <= 0)
                return false;
            var x = o + w * (-o.X / w.X);
            return x.Y <= 2 && MathF.Abs(x.Z) <= 2;
        }
        foreach (var off in new[] { 0.01f, 0.03f })
            Read($"a floor's ray {off} off a standing sheet passing it", standing, Vector3.UnitY, z => new(-off, 0.001f, z),
                (o, w, t) => Stands(o, w) && (t < 0 || (o + w * t).X > 0.35f * Cell), Stands);
        var sheet = Cells(Sheet(0.08f), true);
        foreach (var along in new[] { 0f, 0.6f, 1.2f })
            Read($"a sheet's ray ending on it {along} along it", sheet, Vector3.UnitY, z => new(-0.57f + along, 0.081f, z),
                (o, w, t) => t >= 0, (o, w) => false);
        Read("an open floor's ray ending", Cells(floor, true), Vector3.UnitY, z => new(-0.57f, 0.001f, z), (o, w, t) => t >= 0,
            (o, w) => false);
        var said = $"{unlike} rays end otherwise through the sheets than as the probes' rays, and of each scene's rays at three "
            + "places, " + string.Join(", ", faults);
        Console.WriteLine(said);
        Assert.True(unlike == 0 && faults.All(f => f.Contains(" 0 of ")), said);
    }

    [Fact]
    public void The_Band_The_Slang_Reads_Is_The_Band_The_Plan_Resolves_To()
    {
        // A march stands in open space no farther from a surface than the band (openAt), past which
        // the field reads the band whatever lies farther, so a band of the Slang's other than the
        // plan's would hand a ray off beside a surface or march it on through open space.
        var source = File.ReadAllText(Path.Combine(Repository.Shaders, "rc_field_read.slang"));
        var match = System.Text.RegularExpressions.Regex.Match(source, @"public static const float FieldBand = ([0-9.]+);");
        Assert.True(match.Success, "rc_field_read.slang declares no FieldBand");
        var band = float.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        Assert.True(band == SceneFieldPlan<string, int>.Band, $"the Slang reads a band of {band} cells where the plan resolves {SceneFieldPlan<string, int>.Band}");
    }
}
