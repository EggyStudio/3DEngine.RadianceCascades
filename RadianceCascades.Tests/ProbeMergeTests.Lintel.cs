using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// A room open to one side under a lintel, read by a chain of four cascades on the CPU, where a
/// probe's rays toward the opening end short of the lintel and the far probes about their ends
/// stand below it, against the light its face takes traced against the room's boxes.
/// </summary>
public sealed partial class ProbeMergeTests
{
    // The room's boxes in meters, a floor slab running far out past the opening, the roof, the
    // lintel over the opening at -x, the back wall and the side walls, every surface opaque. The
    // room is open to -x from the floor up to the lintel's foot at 2.
    private static readonly (Vector3 Low, Vector3 High)[] LintelRoom =
    [
        (new(-24, -0.5f, -12), new(10, 0, 12)),
        (new(-6.5f, 4, -3.5f), new(10.5f, 4.5f, 3.5f)),
        (new(-6.5f, 2, -3.5f), new(-6, 4, 3.5f)),
        (new(10, 0, -3.5f), new(10.5f, 4, 3.5f)),
        (new(-6.5f, 0, -4), new(10.5f, 4, -3.5f)),
        (new(-6.5f, 0, 3.5f), new(10.5f, 4, 4)),
    ];

    private const float LintelAlbedo = 0.352f;

    // The luminance of sRGB 200, 220, 255, the sky's light along every way.
    private const float LintelSky = 0.707f;

    // The field's four cascades of 64 cells about (-2, 1.5, 0), each its least corner and cell.
    private static readonly Vector4[] LintelField = new[] { 0.125f, 0.25f, 0.5f, 1f }
        .Select(cell => new Vector4(new Vector3(-2, 1.5f, 0) - new Vector3(32 * cell), cell)).ToArray();

    // The probes, 8 along each axis a level, each standing in the middle of its cell of the
    // level's grid, the finest two traced at 16 texels a side and read at 8, their 2 by 2 means.
    private static readonly Level[] LintelLevels =
    [
        new(new(-5.5f, -1.5f, -3.5f), 1, 8, 8, 8, 16, 2, 8),
        new(new(-9, -5, -7), 2, 8, 8, 8, 16, 4, 8),
        new(new(-14, -14, -14), 4, 8, 8, 8, 16, 8),
        new(new(-28, -28, -28), 8, 8, 8, 8, 16, 110.85f),
    ];

    private static readonly Vector3 UnderLintel = new(0.5f, 1.5f, 0.5f);

    // The place the room is read from, its eye, whose side of a slab a place lying across it takes.
    private static readonly Vector3 LintelEye = new(-2, 1.5f, 0);

    // The cells of the field's cascades one after another, and the light a hit takes in each, the
    // lit light of the surface nearest the cell, its albedo over pi times the sky's irradiance
    // there, read against the boxes, for each cell within a cell of a surface, or none where lit
    // is unset, over the cascades of field, LintelField where none is given. A cell of 0.5 lying
    // across a slab 0.5 thick lies as near either face, and a ray from the room meeting the slab
    // stops in that cell past the face, so the cell takes the face looking toward the eye. The
    // first face found would give the floor's slab its underside and a side wall and the lintel
    // their outsides, and the room deep past the finer cascades would take the light those faces
    // take from the sky, where the light traced to a point reads the cell before the face.
    private static (float[] Cells, float[] Light) LintelScene(bool lit = true, Vector4[]? field = null)
    {
        field ??= LintelField;
        var triangles = LintelRoom.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1)).ToList();
        const int each = Size * Size * Size;
        var cells = new float[5 * each * field.Length];
        var light = new float[each * field.Length];
        for (int c = 0; c < field.Length; c++)
        {
            var one = FieldCascade(triangles, new(field[c].X, field[c].Y, field[c].Z), field[c].W);
            one.CopyTo(cells, 5 * each * c);
            var corner = new Vector3(field[c].X, field[c].Y, field[c].Z);
            var cell = field[c].W;
            Parallel.For(0, lit ? each : 0, i =>
            {
                if (MathF.Abs(one[i * 5]) > cell)
                    return;
                var p = corner + (new Vector3(i % Size, i / Size % Size, i / (Size * Size)) + new Vector3(0.5f)) * cell;
                var (q, n) = NearestSurface(p, toward: LintelEye);
                light[each * c + i] = LintelAlbedo / MathF.PI * Irradiance(q + n * 1e-3f, n, 16);
            });
        }
        return (cells, light);
    }

    // The point of the boxes' surfaces nearest p, the lintel's room's where none are given, and the
    // way the surface faces there, the face of the box p lies in that it is nearest where it lies
    // in one, and of faces as near the one looking toward toward where it is given.
    private static (Vector3 Point, Vector3 Normal) NearestSurface(Vector3 p, (Vector3 Low, Vector3 High)[]? boxes = null,
        Vector3? toward = null)
    {
        var (outside, inside) = (float.MaxValue, float.MaxValue);
        var (point, normal, innerPoint, innerNormal) = (p, Vector3.UnitY, p, Vector3.UnitY);
        foreach (var (low, high) in boxes ?? LintelRoom)
        {
            if (p.X > low.X && p.X < high.X && p.Y > low.Y && p.Y < high.Y && p.Z > low.Z && p.Z < high.Z)
            {
                for (int axis = 0; axis < 3; axis++)
                    foreach (var (face, sign) in new[] { (low[axis], -1f), (high[axis], 1f) })
                    {
                        var gap = MathF.Abs(p[axis] - face);
                        if (gap < inside || gap == inside && toward is { } eye && sign * (eye[axis] - face) > 0)
                        {
                            (inside, innerPoint, innerNormal) = (gap, p, Vector3.Zero);
                            innerPoint[axis] = face;
                            innerNormal[axis] = sign;
                        }
                    }
                continue;
            }
            var nearest = Vector3.Clamp(p, low, high);
            var off = p - nearest;
            if (off.Length() < outside)
            {
                (outside, point, normal) = (off.Length(), nearest, Vector3.Zero);
                if (off.Length() > 1e-6f)
                {
                    var axisOf = MathF.Abs(off.X) >= MathF.Abs(off.Y) && MathF.Abs(off.X) >= MathF.Abs(off.Z) ? 0 : MathF.Abs(off.Y) >= MathF.Abs(off.Z) ? 1 : 2;
                    normal[axisOf] = MathF.Sign(off[axisOf]);
                }
                else
                {
                    // A point on a face, which no offset says the way of, as a cell's middle on
                    // a slab's top, takes the face it lies on.
                    for (int axis = 2; axis >= 0; axis--)
                        if (p[axis] == high[axis] || p[axis] == low[axis])
                            (normal, normal[axis]) = (Vector3.Zero, p[axis] == high[axis] ? 1 : -1);
                }
            }
        }
        return inside < float.MaxValue ? (innerPoint, innerNormal) : (point, normal);
    }

    // Where a ray from origin along way first meets a box, and the way the face it meets looks, or
    // no meeting, a ray from inside a box meeting it at once.
    private static bool MeetsBox(Vector3 origin, Vector3 way, out float at, out Vector3 normal)
    {
        (at, normal) = (float.MaxValue, Vector3.Zero);
        foreach (var (low, high) in LintelRoom)
        {
            var (near, far, axisNear, signNear) = (float.MinValue, float.MaxValue, 0, 0f);
            for (int axis = 0; axis < 3; axis++)
            {
                if (MathF.Abs(way[axis]) < 1e-9f)
                {
                    if (origin[axis] < low[axis] || origin[axis] > high[axis])
                        far = float.MinValue;
                    continue;
                }
                var (a, b) = ((low[axis] - origin[axis]) / way[axis], (high[axis] - origin[axis]) / way[axis]);
                var sign = way[axis] > 0 ? -1f : 1f;
                if (a > b)
                    (a, b) = (b, a);
                if (a > near)
                    (near, axisNear, signNear) = (a, axis, sign);
                far = MathF.Min(far, b);
            }
            if (far < MathF.Max(near, 0) || near >= at)
                continue;
            at = MathF.Max(near, 0);
            normal = Vector3.Zero;
            normal[axisNear] = signNear;
        }
        return at < float.MaxValue;
    }

    // The sky's irradiance at a point facing normal, its light times the cosine over the ways the
    // boxes leave open, summed over a side by side grid of ways spread by their cosine.
    private static float Irradiance(Vector3 point, Vector3 normal, int side)
    {
        var (u, v) = Basis(normal);
        var open = 0;
        for (int i = 0; i < side; i++)
            for (int j = 0; j < side; j++)
            {
                var way = CosineWay(normal, u, v, (i + 0.5f) / side, (j + 0.5f) / side);
                if (!MeetsBox(point, way, out _, out _))
                    open++;
            }
        return LintelSky * MathF.PI * open / (side * side);
    }

    private static (Vector3 U, Vector3 V) Basis(Vector3 normal)
    {
        var u = Vector3.Normalize(Vector3.Cross(MathF.Abs(normal.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX, normal));
        return (u, Vector3.Cross(normal, u));
    }

    private static Vector3 CosineWay(Vector3 normal, Vector3 u, Vector3 v, float a, float b)
    {
        var (r, phi) = (MathF.Sqrt(a), 2 * MathF.PI * b);
        return Vector3.Normalize(u * (r * MathF.Cos(phi)) + v * (r * MathF.Sin(phi)) + normal * MathF.Sqrt(1 - a));
    }

    // Where the test's rule moves a probe that stands within a quarter of a meter of a surface, a
    // quarter of a meter off it along the surface's way, as the passes' kernel moves it by the
    // field's normal, out of the middle of a slab toward the eye as the light table takes it.
    private static Vector3 MovedOff(Vector3 p)
    {
        var (q, n) = NearestSurface(p, toward: LintelEye);
        var off = Vector3.Dot(p - q, n);
        return off < Margin ? p + n * (Margin - off) : p;
    }

    // The light a point facing normal takes, traced against the boxes, the sky's along each way the
    // boxes leave open and the lit light of the surface each other way meets, over 64 by 64 ways
    // spread by their cosine and 16 by 16 at each surface met, or none where lit is unset.
    private static float TracedAgainstBoxes(Vector3 point, Vector3 normal, bool lit = true)
    {
        var (u, v) = Basis(normal);
        const int side = 64;
        var rows = new double[side];
        Parallel.For(0, side, i =>
        {
            for (int j = 0; j < side; j++)
            {
                var way = CosineWay(normal, u, v, (i + 0.5f) / side, (j + 0.5f) / side);
                rows[i] += MeetsBox(point, way, out var at, out var face)
                    ? lit ? LintelAlbedo / MathF.PI * Irradiance(point + way * at + face * 1e-3f, face, 16) : 0
                    : LintelSky;
            }
        });
        return (float)(MathF.PI * rows.Sum() / (side * side));
    }

    /// <summary>
    /// The room open under a lintel read at its deep end and at its face toward the opening by each
    /// merge, a class of its own so xunit runs its cases beside the other tests of ProbeMergeTests,
    /// which it runs one after another, since together they take longer than most of them.
    /// </summary>
    public sealed class Lintels(ITestOutputHelper output)
    {
        [CpuKernelTheory]
        [InlineData(Merge.AtRayEnd)]
        [InlineData(Merge.ByReachSight)]
        [InlineData(Merge.ByMarchedSight)]
        [InlineData(Merge.AboutProbe)]
        public void A_Room_Open_Under_A_Lintel_Reads_Its_Deep_End_Against_The_Light_Traced_There(Merge merge)
        {
            var (cells, light) = LintelScene();
            // The finest level's 64 probes at 1.5 m, x from -5.5 at the opening to 1.5 at the
            // room's depth fastest, then z, their faces toward the opening at -x. Each is traced
            // finely, 64 by 64 ways and 16 by 16 at each hit, about a quarter of a second a probe
            // on 32 cores, half of the test's half minute.
            var points = (from z in Enumerable.Range(0, 8)
                          from x in Enumerable.Range(0, 8)
                          select (new Vector3(-5.5f + x, 1.5f, -3.5f + z), -Vector3.UnitX)).ToArray();
            var setting = new Setting { FieldCascades = LintelField, CellLight = light, SkyLight = LintelSky, Moved = true, Points = points, Merge = merge };
            var merged = Passes(cells, LintelLevels, UnderLintel, setting);
            var marched = Passes(cells, LintelLevels, UnderLintel, setting with { Reference = true });
            var traced = points.Select(p => TracedAgainstBoxes(MovedOff(p.Item1), -Vector3.UnitX)).ToArray();
            var over = merged.Taken.Select((taken, i) => taken / traced[i]).ToArray();
            double Column(float[] read, int x) => Enumerable.Range(0, 8).Average(z => read[z * 8 + x] / traced[z * 8 + x]);
            var (nearer, deepest, probe) = (Column(merged.Taken, 6), Column(merged.Taken, 7), over[4 * 8 + 6]);
            var within = over.Count(q => Math.Abs(q - 1) <= 0.25);
            var said = $"{merge}, under the lintel the probe at (0.5, 1.5, 0.5) takes {merged.Taken[4 * 8 + 6]:0.0000} merged against {traced[4 * 8 + 6]:0.0000} traced, "
                + $"{probe:0.000} of it, the columns at x 0.5 and 1.5 {nearer:0.000} and {deepest:0.000} of it on the mean, {within} of 64 probes within a "
                + $"quarter of it, and with each probe's own texels marched on {marched.Taken[4 * 8 + 6]:0.0000} at the probe, "
                + $"{Column(marched.Taken, 6):0.000} and {Column(marched.Taken, 7):0.000} on the mean";
            output.WriteLine(said);
            // A ray ending short of the lintel whose far probes disagree on where a surface lies
            // along its way, some meeting the lintel's inner face and some passing under it,
            // marches across the far interval itself (mergedLight), so the deep end takes 0.819 of
            // the traced light at the probe and 0.932 and 0.895 on the means at x 0.5 and 1.5, 62
            // of the 64 probes within a quarter, where far probes standing a spacing off the ray
            // read it 1.402, 1.472 and 1.405, 38 of 64. Each probe's own texels marched on take
            // 0.548 and 0.446 on the means, one ray a texel missing the opening's narrow strip. By
            // the merge at the ray's end the probe and the two means may lie neither a quarter
            // under the trace nor a quarter over it. By reach sight the probe takes 0.488 and the
            // means 0.584 and 0.684, 40 of 64 probes within a quarter. A ray toward the opening
            // that meets nothing on to the far level's end keeps every far probe whose own hit lies
            // past that end, those above the opening meeting the lintel's inner face among them,
            // and each is read toward the ray's point at its hit's depth, under the lintel, a way
            // from a probe above that falls past the lintel's edge onto the ground outside and not
            // toward the sky the ray meets. Its probe and means may lie no further under the trace
            // than 0.4 and 0.5 of it. By marched sight the probe takes 0.151 and the means 0.148
            // and 0.148, none of the 64 probes within a quarter. The coarsest level's probes about
            // the room's stand outside its faces, none seen, so a texel of the level below whose
            // ray reaches its end toward the opening takes its own ray alone and none of the sky
            // past it. Its probe and means may lie no further under the trace than a tenth of it.
            // About its own probe the probe takes 1.184 and the means 1.128 and 1.070, 56 of 64
            // probes within a quarter, every far probe that sees the probe's place kept with no
            // march to leave out those above the opening. Its probe and means may lie neither a
            // quarter under the trace nor a quarter over it.
            Assert.True(merge switch
            {
                Merge.AtRayEnd => probe is >= 0.75f and <= 1.25f && nearer is >= 0.75 and <= 1.25 && deepest is >= 0.75 and <= 1.25 && within >= 60,
                Merge.AboutProbe => probe is >= 0.75f and <= 1.25f && nearer is >= 0.75 and <= 1.25 && deepest is >= 0.75 and <= 1.25 && within >= 52,
                Merge.ByReachSight => probe is >= 0.4f and <= 1.25f && nearer is >= 0.5 and <= 1.25 && deepest is >= 0.5 and <= 1.25 && within >= 36,
                _ => probe is >= 0.1f and <= 1.25f && nearer is >= 0.1 and <= 1.25 && deepest is >= 0.1 and <= 1.25,
            }, said);
        }

        [CpuKernelTheory]
        [InlineData(Merge.AtRayEnd)]
        [InlineData(Merge.ByReachSight)]
        [InlineData(Merge.ByMarchedSight)]
        [InlineData(Merge.AboutProbe)]
        public void A_Room_Open_Under_A_Lintel_Lit_By_The_Sky_Alone_Reads_Its_Face_Toward_The_Opening_Against_The_Sky_Traced_There(Merge merge)
        {
            // The room as an engine binds it, every surface a ray meets black, the light a bounce
            // gives left out, each level traced at 16 texels a side and the finest gathered at 8,
            // the finest two traced at twice the texels the level below reads them at, 32 read at
            // 16, each texel read the mean of the 2 by 2 traced texels it holds, and every level
            // traced at 16 with the finest two read at 8 beside it.
            var (cells, _) = LintelScene(lit: false);
            var levels = LintelLevels.Select((level, l) => l < 2 ? level with { Texels = 2 * level.Texels, Read = level.Texels } : level).ToArray();
            var setting = new Setting { FieldCascades = LintelField, SkyLight = LintelSky, Points = [(UnderLintel, -Vector3.UnitX)], Merge = merge };
            var (twice, once) = (Passes(cells, levels, UnderLintel, setting), Passes(cells, LintelLevels, UnderLintel, setting));
            var (merged, traced) = (twice.Taken[0], TracedAgainstBoxes(UnderLintel, -Vector3.UnitX, lit: false));
            var said = $"{merge}, the probe at (0.5, 1.5, 0.5) lit by the sky alone takes {merged:0.0000} toward the opening against {traced:0.0000} traced, {merged / traced:0.000} of it, "
                + $"its traces taking {twice.AllTraceSteps / once.AllTraceSteps:0.00} times the steps of a chain traced at 16, which takes {once.Taken[0]:0.0000}, "
                + $"{once.Taken[0] / traced:0.000} of it";
            output.WriteLine(said);
            // 0.0635 against 0.0770, 0.825 of it, at 2.21 times the trace's steps, as every level
            // traced twice reads it at 4.0 times them, where the coarser two traced twice read
            // 0.637 at 2.8 times. Traced at 16 with the finest two read at 8 the face reads 0.0490,
            // 0.637 of it, the merge's march past a finer level's ray's end meeting the ground
            // outside along its texel's middle way short of the ground's end, where a third of the
            // texel's solid angle sees the sky past it. A texel whose ray ends unlike a neighbor's
            // traced from its quarters read 0.69 at 1.8 times the steps, since the finer levels'
            // rays end in open space and agree with their neighbors. Each traced texel weighs by
            // its solid angle in the texel read; with every level traced twice an even mean read
            // 0.0725, 0.942 of it. By reach sight the face takes 0.0221, 0.287 of it, and traced at
            // 16 0.0089, 0.116 of it, the far probes above the opening read toward the ground
            // outside past the lintel's edge, as the deep end does, and the face takes the sky
            // through the opening alone. The merge at the ray's end may lie a fifth either way of
            // the trace, the merge by reach sight above a quarter of it. By marched sight the face
            // takes none of it, the coarsest level's probes standing outside the room unseen, and
            // may lie anywhere under 1.2 of it. About its own probe the face takes 0.0373, 0.485 of
            // it, and traced at 16 0.0305, 0.396 of it, and may lie above 0.4 of it.
            Assert.True(merge switch
            {
                Merge.AtRayEnd => merged / traced is >= 0.8f and <= 1.2f,
                Merge.ByReachSight => merged / traced is >= 0.25f and <= 1.2f,
                Merge.AboutProbe => merged / traced is >= 0.4f and <= 1.2f,
                _ => merged / traced <= 1.2f,
            }, said);
        }
    }
}
