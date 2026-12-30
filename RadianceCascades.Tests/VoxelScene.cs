using System.Numerics;

namespace RadianceCascades.Tests;

/// <summary>
/// A scene of a few meshes' triangles for the voxel store's tests, laid out as
/// <c>voxel_fill_cpu.slang</c> reads it, a copy a mesh.
/// </summary>
internal sealed class VoxelScene
{
    internal readonly record struct Triangle(Vector3 A, Vector3 B, Vector3 C, uint ColorA, uint ColorB, uint ColorC);

    private readonly List<(int First, int Count, float Stands, float Glow, bool Both, uint Tint)> meshes = [];
    private readonly List<Triangle> triangles = [];
    private readonly List<int> edges = [];

    internal IReadOnlyList<Triangle> Triangles => triangles;

    // A mesh met from one side or both, with the part of its picture that stands and the light it
    // sends of its own. An edge no other of its triangles shares is open.
    internal VoxelScene Add(IEnumerable<Triangle> mesh, bool both = false, float stands = 1, float glow = 0, uint tint = 0xFFFFFF)
    {
        var own = mesh.ToList();
        static (int, int, int) Key(Vector3 p) => ((int)MathF.Round(p.X * 4096), (int)MathF.Round(p.Y * 4096), (int)MathF.Round(p.Z * 4096));
        var shared = new Dictionary<((int, int, int), (int, int, int)), int>();
        ((int, int, int), (int, int, int)) Edge(Vector3 a, Vector3 b) => Key(a).CompareTo(Key(b)) < 0 ? (Key(a), Key(b)) : (Key(b), Key(a));
        foreach (var t in own)
            foreach (var edge in new[] { Edge(t.A, t.B), Edge(t.B, t.C), Edge(t.C, t.A) })
                shared[edge] = shared.GetValueOrDefault(edge) + 1;
        meshes.Add((triangles.Count, own.Count, stands, glow, both, tint));
        foreach (var t in own)
        {
            triangles.Add(t);
            edges.Add((shared[Edge(t.A, t.B)] == 1 ? 1 : 0) | (shared[Edge(t.B, t.C)] == 1 ? 2 : 0) | (shared[Edge(t.C, t.A)] == 1 ? 4 : 0));
        }
        return this;
    }

    internal static IEnumerable<Triangle> Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, uint color = 0x808080) =>
        [new(a, b, c, color, color, color), new(a, c, d, color, color, color)];

    // A box about a middle, turned, its faces looking out, or in for a room.
    internal static IEnumerable<Triangle> Box(Vector3 middle, Vector3 half, Quaternion turn, bool inward = false, uint color = 0x808080)
    {
        for (int axis = 0; axis < 3; axis++)
            foreach (var sign in new[] { -1f, 1f })
            {
                Vector3 n = default, u = default, v = default;
                n[axis] = sign * half[axis];
                u[(axis + 1) % 3] = half[(axis + 1) % 3];
                v[(axis + 2) % 3] = half[(axis + 2) % 3];
                if (sign < 0 != inward)
                    (u, v) = (v, u);
                Vector3 At(Vector3 p) => middle + Vector3.Transform(p, turn);
                foreach (var t in Quad(At(n - u - v), At(n + u - v), At(n + u + v), At(n - u + v), color))
                    yield return t;
            }
    }

    // A room's inner faces and its outer ones, a wall's thickness farther out.
    internal static IEnumerable<Triangle> Room(Vector3 middle, Vector3 half, float wall, Quaternion turn, uint color = 0x808080) =>
        Box(middle, half, turn, inward: true, color).Concat(Box(middle, half + new Vector3(wall), turn, color: color));

    internal void AddTo(VoxelBatch batch, int level)
    {
        for (int m = 0; m < meshes.Count; m++)
            batch.AddTriangles(level, m, meshes[m].First, meshes[m].Count);
    }

    internal float[] TriangleFloats() =>
        [.. triangles.SelectMany((t, i) => new[]
        {
            t.A.X, t.A.Y, t.A.Z, t.B.X, t.B.Y, t.B.Z, t.C.X, t.C.Y, t.C.Z, edges[i], t.ColorA, t.ColorB, t.ColorC,
        })];

    internal float[] CopyFloats() =>
        [.. meshes.SelectMany(m => new[] { 1f, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, m.Tint, m.Stands, m.Glow, m.Both ? 1 : 0 })];

    // How far along a ray its first triangle lies, or infinity, and that triangle. A face met from
    // its back stops it too.
    internal (float T, int Triangle) Traced(Vector3 origin, Vector3 way, float from = 1e-4f)
    {
        var (best, which) = (float.PositiveInfinity, -1);
        for (int i = 0; i < triangles.Count; i++)
        {
            var t = triangles[i];
            Vector3 ab = t.B - t.A, ac = t.C - t.A, p = Vector3.Cross(way, ac);
            float det = Vector3.Dot(ab, p);
            if (MathF.Abs(det) < 1e-12f)
                continue;
            var s = origin - t.A;
            float u = Vector3.Dot(s, p) / det;
            var q = Vector3.Cross(s, ab);
            float v = Vector3.Dot(way, q) / det, at = Vector3.Dot(ac, q) / det;
            if (u >= 0 && v >= 0 && u + v <= 1 && at > from && at < best)
                (best, which) = (at, i);
        }
        return (best, which);
    }
}

/// <summary>
/// A voxel store and what its fill works in, run on the CPU from the library's Slang.
/// </summary>
internal sealed class VoxelStoreOnCpu
{
    /// <summary>The order a pass's threads run in.</summary>
    internal enum Order { Rising, Falling, Strewn }

    internal readonly record struct Met(int Kind, int Level, Vector3 Place, Vector3 Face, Vector3 Color, float Glow);

    internal readonly record struct Ray(Vector3 Origin, Vector3 Way, float To, Vector3 Face = default);

    private readonly uint[] tops, blocks, bricks, records, held, pages, cuts, pairs, pieces, cells, fulls, list, picked;

    internal VoxelStoreOnCpu(VoxelStoreShape shape)
    {
        Shape = shape;
        var bytes = shape.Bytes;
        uint[] Of(string name) => new uint[bytes[name] / 4];
        (tops, blocks, bricks, records, held, pages) = (Of("tops"), Of("blocks"), Of("bricks"), Of("records"), Of("held"), Of("pages"));
        (cuts, pairs, pieces, cells, fulls, list, picked) = (Of("cuts"), Of("pairs"), Of("pieces"), Of("cells"), Of("fulls"), Of("list"), Of("picked"));
        // What a batch before left in the buffers it works in is no part of the next one's.
        foreach (var work in new[] { cuts, pairs, pieces, cells, fulls, list, picked })
            Array.Fill(work, 0xDEADBEEFu);
    }

    internal VoxelStoreShape Shape { get; }

    internal uint[] Tops => tops;

    internal uint[] Blocks => blocks;

    internal uint[] Bricks => bricks;

    internal uint[] Records => records;

    internal uint[] Held => held;

    // The counts of the last batch, four uints a kind.
    internal uint[] Counted { get; private set; } = [];

    internal int PagesTaken => pages.Sum(BitOperations.PopCount);

    // Runs a batch and gives its regions' rows as the passes left them.
    internal uint[] Fill(VoxelBatch batch, VoxelScene scene, Order order = Order.Rising)
    {
        uint[] AtLeast(uint[] uints) => uints.Length > 0 ? uints : new uint[1];
        var (uints, chunks, entries, regions, counts) = (batch.Uints(), AtLeast(batch.Chunks()), AtLeast(batch.Entries()), AtLeast(batch.Regions()), VoxelBatch.Counts());
        var touched = new uint[Math.Max(1, batch.RegionCount * VoxelBatch.TouchedUints)];
        var (triangles, copies) = (scene.TriangleFloats(), scene.CopyFloats());
        foreach (var step in batch.Steps())
        {
            uint groups = step.CountsAt < 0 ? (uint)step.Groups : counts[step.CountsAt / 4];
            uint threads = step.Pass is VoxelPass.Open or VoxelPass.Seat ? 1 : groups * 64;
            uint stride = new uint[] { 1009, 1013, 1019 }.First(prime => threads % prime != 0 || threads == 0);
            CpuKernel.Run("voxel_fill_cpu.slang", (groups, 1, 1), new[] { (uint)step.Pass, threads, (uint)order, stride }, uints, chunks,
                triangles.Length > 0 ? triangles : new float[1], copies.Length > 0 ? copies : new float[1], entries, regions, counts, touched,
                cuts, pairs, pieces, cells, fulls, list, picked, tops, blocks, bricks, records, held, pages);
        }
        Counted = counts;
        return batch.RegionCount > 0 ? regions : [];
    }

    internal Met[] Walk(IReadOnlyList<(Vector3 Corner, float Cell)> levels, IReadOnlyList<Ray> rays)
    {
        var (sent, met) = (new float[10 * rays.Count], new float[12 * rays.Count]);
        for (int i = 0; i < rays.Count; i++)
        {
            var r = rays[i];
            new[] { r.Origin.X, r.Origin.Y, r.Origin.Z, r.Way.X, r.Way.Y, r.Way.Z, r.To, r.Face.X, r.Face.Y, r.Face.Z }.CopyTo(sent, 10 * i);
        }
        CpuKernel.Run("voxel_walk_cpu.slang", ((uint)(rays.Count + 63) / 64, 1, 1), new[] { (uint)levels.Count, (uint)Shape.Side, (uint)rays.Count },
            tops, blocks, bricks, records, levels.SelectMany(l => new[] { l.Corner.X, l.Corner.Y, l.Corner.Z, l.Cell }).ToArray(), sent, met);
        Vector3 At(int k) => new(met[k], met[k + 1], met[k + 2]);
        return [.. Enumerable.Range(0, rays.Count).Select(i => new Met((int)met[12 * i], (int)met[12 * i + 1], At(12 * i + 2), At(12 * i + 5), At(12 * i + 8), met[12 * i + 11]))];
    }

    // What a region holds whatever places its bricks and records took, each slot's empty bricks
    // round it or its cells' bits, their counts and their records in the cells' order.
    internal uint[] Region(int entry)
    {
        if (tops[entry] >> 31 == 0)
            return [];
        var holds = new List<uint>();
        int block = VoxelStoreShape.BlockUints * (int)(tops[entry] & 0x7FFFFFFF);
        holds.AddRange(blocks.AsSpan(block, 16));
        for (int b = 0; b < 512; b++)
        {
            uint slot = blocks[block + 16 + b];
            if (slot >> 31 == 0)
            {
                holds.Add(slot);
                continue;
            }
            var brick = bricks.AsSpan(VoxelStoreShape.BrickUints * (int)(slot & 0x7FFFFFFF), VoxelStoreShape.BrickUints);
            holds.AddRange(brick[..36]);
            int many = 0;
            foreach (uint cells in brick[..32])
                many += BitOperations.PopCount(cells);
            holds.AddRange(records.AsSpan(VoxelStoreShape.RecordUints * (int)brick[36], VoxelStoreShape.RecordUints * many));
        }
        return [.. holds];
    }

    // The pages the regions' rows name, which are those taken where none is lost.
    internal int PagesHeld()
    {
        int many = 0;
        for (int e = 0; e < Shape.Entries; e++)
        {
            var row = held.AsSpan(VoxelStoreShape.HeldUints * e, VoxelStoreShape.HeldUints);
            many += (row[0] & 0xFFFFFF) != 0 ? 1 : 0;
            for (int k = 0; k < 8; k++)
                many += (int)(row[2 + 4 * k] + row[4 + 4 * k]);
        }
        return many;
    }
}
