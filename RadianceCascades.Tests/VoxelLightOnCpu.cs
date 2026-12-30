using System.Numerics;

namespace RadianceCascades.Tests;

/// <summary>
/// The light kept in a voxel store's cells, run on the CPU from the library's Slang, with the
/// picture it lights, whose pixels see the store by a ray each.
/// </summary>
internal sealed class VoxelLightOnCpu
{
    internal readonly record struct Lamp(Vector3 Place, Vector3 Light);

    private const int See = 19;

    private readonly VoxelStoreOnCpu store;
    private readonly float[] levels;
    private readonly uint[] cells, links, light, table, lists, ways, image, looks;
    private readonly float[] depth;
    private Vector3 eye, corner, right, down;

    internal VoxelLightOnCpu(VoxelStoreOnCpu store, IReadOnlyList<(Vector3 Corner, float Cell)> levels, VoxelLightShape shape, int width, int height)
    {
        (this.store, Shape, Width, Height) = (store, shape, width, height);
        this.levels = [.. levels.SelectMany(l => new[] { l.Corner.X, l.Corner.Y, l.Corner.Z, l.Cell })];
        var bytes = shape.Bytes;
        uint[] Of(string name) => new uint[bytes[name] / 4];
        (cells, links, light, table, lists) = (Of("cells"), Of("links"), Of("light"), Of("table"), Of("lists"));
        (depth, ways, image) = (new float[width * height], new uint[width * height], new uint[2 * width * height]);
        looks = new uint[(VoxelLightShape.LookClaims + VoxelLightShape.LookNotes) * ((width + 7) / 8) * ((height + 7) / 8)];
    }

    internal VoxelLightShape Shape { get; }

    internal int Width { get; }

    internal int Height { get; }

    internal VoxelLightSettings Settings { get; init; } = new();

    internal List<Lamp> Lamps { get; } = [];

    internal (Vector3 Way, Vector3 Light)? Sun { get; set; }

    internal Vector3 Sky { get; set; }

    internal bool Slope { get; init; } = true;

    internal uint Draw { get; init; }

    // Whether a normal map of waves bends what the picture shows.
    internal bool Bent { get; init; }

    internal uint Number { get; private set; }

    internal uint[] Cells => cells;

    internal uint[] Links => links;

    internal uint[] Light => light;

    internal uint[] Table => table;

    internal uint[] Lists => lists;

    internal uint[] Image => image;

    // Looks from a place along a way, 60 degrees from top to bottom, and sees the store anew.
    internal void Look(Vector3 from, Vector3 way)
    {
        var ahead = Vector3.Normalize(way);
        var side = Vector3.Normalize(Vector3.Cross(ahead, Vector3.UnitY));
        var up = Vector3.Cross(side, ahead);
        float tall = MathF.Tan(MathF.PI / 6);
        (eye, right, down) = (from, side * (2 * tall / Height), up * (-2 * tall / Height));
        corner = ahead - side * (tall * Width / Height) + up * tall;
        Run(See, (Width + 7) / 8, (Height + 7) / 8, false, VoxelStoreOnCpu.Order.Rising);
    }

    // Runs a frame, and says whether a light changed since the one before it.
    internal void Frame(bool changed = false, VoxelStoreOnCpu.Order order = VoxelStoreOnCpu.Order.Rising, Action<VoxelLightStep>? after = null)
    {
        foreach (var step in Shape.Steps(Width, Height))
        {
            Run((int)step.Pass, step.GroupsX, step.GroupsY, changed, order);
            after?.Invoke(step);
        }
        Number++;
    }

    private void Run(int pass, int groupsX, int groupsY, bool changed, VoxelStoreOnCpu.Order order)
    {
        uint threads = pass is (int)VoxelLightPass.Turn or (int)VoxelLightPass.Cut ? 1 : (uint)groupsX * 64;
        uint stride = new uint[] { 1009, 1013, 1019 }.First(prime => threads % prime != 0);
        uint[] setup =
        [
            (uint)pass, threads, (uint)order, stride, (uint)levels.Length / 4, (uint)store.Shape.Side,
            (uint)Shape.ViewCells, (uint)Shape.EndCells, (uint)Shape.TableSlots - 1, (uint)Shape.Rays, (uint)Shape.Asks,
            (uint)Width, (uint)Height, Number, changed ? 1u : 0, Sun is null ? 0u : 1, (uint)Settings.JumpAsks, (uint)Settings.JumpFrames, Slope ? 1u : 0, Draw, Bent ? 1u : 0,
        ];
        var sun = Sun ?? default;
        float[] Three(Vector3 v) => [v.X, v.Y, v.Z];
        float[] sent =
        [
            .. Three(eye), 2 * MathF.Tan(MathF.PI / 6) / 720, .. Three(corner), .. Three(right), .. Three(down), .. Three(sun.Way), .. Three(sun.Light), .. Three(Sky),
            Settings.CellPixels, Settings.EndPixels, Settings.Band, Settings.Kept, Settings.Noises,
            .. Enumerable.Range(0, VoxelLightShape.Lamps).SelectMany(l => l < Lamps.Count ? [.. Three(Lamps[l].Place), .. Three(Lamps[l].Light), 1f] : new float[7]),
        ];
        CpuKernel.Run("voxel_light_cpu.slang", ((uint)groupsX, (uint)groupsY, 1), setup, sent, store.Tops, store.Blocks, store.Bricks, store.Records, levels,
            cells, links, light, table, lists, depth, ways, image, looks);
    }

    // Whether a pixel sees a face, and the place it sees.
    internal Vector3? Place(int x, int y)
    {
        float d = depth[x + Width * y];
        return d > 0 ? eye + (corner + right * (x + 0.5f) + down * (y + 0.5f)) * d : null;
    }

    // The light a pixel read, over pi, and the sky's share along its mirrored way.
    internal Vector3 Read(int x, int y) => Colored(image[x + Width * y]);

    internal float Open(int x, int y) => image[Width * Height + x + Width * y] / 255f;

    private static Vector3 Colored(uint code) => new Vector3(code & 511, code >> 9 & 511, code >> 18 & 511) * MathF.ScaleB(1, (int)(code >> 27) - 24);
}
