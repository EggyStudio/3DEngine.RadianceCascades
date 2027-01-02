using System.Numerics;
using System.Runtime.InteropServices;
using Xunit;

namespace RadianceCascades.Tests;

/// <summary>
/// The light kept in a voxel store's cells, run on the CPU from the library's Slang, with the
/// picture it lights, whose pixels see the store by a ray each.
/// </summary>
internal sealed class VoxelLightOnCpu
{
    internal readonly record struct Lamp(Vector3 Place, Vector3 Light, float Size = 0);

    private const int See = 22;

    private readonly float[] levels, lamps = new float[VoxelLightShape.LampBytes / 4];
    private readonly uint[] cells, links, light, table, lists, ways, image, looks;
    private readonly float[] depth;
    private readonly uint[] numbers;
    private uint[] moving = new uint[16];
    private Vector3 eye, corner, right, down;

    internal VoxelLightOnCpu(VoxelStoreOnCpu store, IReadOnlyList<(Vector3 Corner, float Cell)> levels, VoxelLightShape shape, int width, int height)
    {
        (Store, Shape, Width, Height) = (store, shape, width, height);
        Levels = levels;
        Changes = new(store.Shape);
        this.levels = [.. levels.SelectMany(l => new[] { l.Corner.X, l.Corner.Y, l.Corner.Z, l.Cell })];
        var bytes = shape.Bytes;
        uint[] Of(string name)
        {
            var uints = new uint[bytes[name] / 4 + Behind];
            uints.AsSpan(^Behind..).Fill(Untouched);
            return uints;
        }
        (cells, links, light, table, lists) = (Of("cells"), Of("links"), Of("light"), Of("table"), Of("lists"));
        (depth, ways, image) = (new float[width * height], new uint[width * height], new uint[4 * width * height]);
        numbers = new uint[width * height];
        looks = new uint[(VoxelLightShape.LookClaims + VoxelLightShape.LookNotes) * ((width + 7) / 8) * ((height + 7) / 8)];
    }

    // The store the rays go through, which a test exchanges for one filled otherwise.
    internal VoxelStoreOnCpu Store { get; set; }

    internal VoxelLightChanges Changes { get; }

    internal IReadOnlyList<(Vector3 Corner, float Cell)> Levels { get; }

    // What moves in the store, whose things a test fills.
    internal VoxelCopies? Copies { get; set; }

    // Whether what changed is told to the light.
    internal bool Renews { get; init; } = true;

    internal VoxelLightShape Shape { get; }

    internal int Width { get; }

    internal int Height { get; }

    internal VoxelLightSettings Settings { get; set; } = new();

    // The lamps by index, null for one that is gone.
    internal List<Lamp?> Lamps { get; } = [];

    internal (Vector3 Way, Vector3 Light)? Sun { get; set; }

    internal Vector3 Sky { get; set; }

    internal bool Slope { get; init; } = true;

    // Whether the pixels take the lamps' own light.
    internal bool PixelLamps { get; init; }

    // Whether the box about all boxes of a turn is the whole world, by which no cell is told to lie
    // far from them.
    internal bool AllAbout { get; init; }

    // The rays each pass of the last frame walked.
    internal uint[] Walked { get; } = new uint[See + 1];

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

    // Where given, each pass runs from its last thread to its first, then again from the same state
    // in the frame's own order. This takes the turn's part and how many uints the two left apart.
    internal Action<VoxelLightPass, int, int>? Both { get; set; }

    // Looks from a place along a way, 60 degrees from top to bottom, and sees the store anew and
    // what moves where it stands. A close look is the middle of a picture of 720 rows.
    internal void Look(Vector3 from, Vector3 way, bool close = false)
    {
        var ahead = Vector3.Normalize(way);
        var side = Vector3.Normalize(Vector3.Cross(ahead, Vector3.UnitY));
        var up = Vector3.Cross(side, ahead);
        float tall = MathF.Tan(MathF.PI / 6) * (close ? Height / 720f : 1);
        (eye, right, down) = (from, side * (2 * tall / Height), up * (-2 * tall / Height));
        corner = ahead - side * (tall * Width / Height) + up * tall;
        Stand();
        Run(See, (Width + 7) / 8, (Height + 7) / 8, false, VoxelStoreOnCpu.Order.Rising);
    }

    private void Stand()
    {
        if (Copies is null)
            return;
        Assert.Equal(0, Copies.Stand(eye, [.. Levels.Select(l => l.Corner)]));
        if (moving.Length != Copies.Shape.Uints)
            moving = new uint[Copies.Shape.Uints];
        Copies.Frame.CopyTo(moving);
        Copies.Things.CopyTo(moving.AsSpan(Copies.Shape.ThingsAt));
        foreach (var (pass, groups) in new[] { (0u, Copies.EmptyGroups), (1u, Copies.StandGroups) })
            if (groups > 0)
                CpuKernel.Run("voxel_copies_cpu.slang", ((uint)groups, 1, 1), (uint[])[pass, 64 * (uint)groups, 1, 0, (uint)levels.Length / 4, (uint)Store.Shape.Side, .. CopySizes],
                    Store.Tops, Store.Blocks, Store.Bricks, Store.Records, moving, levels, new float[1], new float[1]);
    }

    // The rows by which the light's passes take a place on a copy to the world.
    internal float[] Outward(int copy) => MemoryMarshal.Cast<uint, float>(moving.AsSpan(16 + 32 * copy + 12, 12)).ToArray();

    private uint[] CopySizes => Copies is { } of ? [(uint)of.Shape.Copies, (uint)of.Shape.Things, (uint)of.Shape.Entries] : new uint[3];

    // Uints behind each of the light's buffers, which no pass may write.
    private const int Behind = 64;
    private const uint Untouched = 0xA5A5A5A5;

    // Runs a frame, and says whether a light changed since the one before it.
    internal void Frame(bool changed = false, VoxelStoreOnCpu.Order order = VoxelStoreOnCpu.Order.Rising, Action<VoxelLightStep>? after = null)
    {
        if (Renews)
            Copies?.Tell(Changes);
        var next = Changes.Next([.. Levels.Select(l => l.Corner)], Sun?.Way, [.. Lamps.Select(l => l is { } lamp ? new VoxelLamp(lamp.Place, lamp.Light, lamp.Size) : (VoxelLamp?)null)]);
        var turn = Renews ? next : null;
        Changes.WriteLamps(MemoryMarshal.AsBytes(lamps.AsSpan()));
        foreach (var step in Shape.Steps(Width, Height, turn))
        {
            uint[][] kept = Both is null ? [] : [cells, links, light, table, lists, image];
            uint[][] before = [.. kept.Select(uints => uints.ToArray())], falling = [];
            if (Both is not null)
            {
                Run((int)step.Pass, step.GroupsX, step.GroupsY, changed, VoxelStoreOnCpu.Order.Falling, turn);
                falling = [.. kept.Select(uints => uints.ToArray())];
                foreach (var (uints, had) in kept.Zip(before))
                    had.CopyTo(uints, 0);
            }
            Run((int)step.Pass, step.GroupsX, step.GroupsY, changed, order, turn);
            Both?.Invoke(step.Pass, turn?.Part ?? 0, kept.Zip(falling).Sum(two => two.First.AsSpan().SequenceEqual(two.Second) ? 0 : two.First.Zip(two.Second).Count(pair => pair.First != pair.Second)));
            // The rays of the links, of the asks and of the copies share one list.
            if (step.Pass == VoxelLightPass.Send)
                Assert.True(lists[29] + lists[31] + 2 * lists[348] <= Shape.Rays, $"Frame {Number} lists more rays than there is room for.");
            after?.Invoke(step);
        }
        foreach (var (name, uints) in new[] { ("cells", cells), ("links", links), ("light", light), ("table", table), ("lists", lists) })
            Assert.True(uints.AsSpan(^Behind..).IndexOfAnyExcept(Untouched) < 0, $"A pass of frame {Number} wrote behind {name}.");
        Number++;
    }

    private void Run(int pass, int groupsX, int groupsY, bool changed, VoxelStoreOnCpu.Order order, VoxelLightTurn? turn = null)
    {
        uint threads = pass is (int)VoxelLightPass.Turn or (int)VoxelLightPass.Cut ? 1 : (uint)groupsX * 64;
        uint stride = new uint[] { 1009, 1013, 1019 }.First(prime => threads % prime != 0);
        uint[] setup =
        [
            (uint)pass, threads, (uint)order, stride, (uint)levels.Length / 4, (uint)Store.Shape.Side,
            (uint)Shape.ViewCells, (uint)Shape.EndCells, (uint)Shape.TableSlots - 1, (uint)Shape.Rays, (uint)Shape.Asks,
            (uint)Width, (uint)Height, Number, changed ? 1u : 0, Sun is null ? 0u : 1, (uint)Settings.JumpAsks, (uint)Settings.JumpFrames, Slope ? 1u : 0, Draw, Bent ? 1u : 0,
            (uint)(turn?.Part ?? 0), (uint)(turn?.Boxes.Count ?? 0), turn?.Sun == true ? 1u : 0, turn?.Opens == true ? 1u : 0, turn?.SunBack == true ? 1u : 0,
            .. CopySizes, turn?.Moves == true ? 1u : 0, (uint)Settings.MovingRays,
            .. Enumerable.Range(0, VoxelLightChanges.MostBoxes).Select(b => turn?.Boxes is { } named && b < named.Count ? named[b].Copy : 0),
            (uint)Changes.LampCount, turn?.Lamps == true ? 1u : 0, PixelLamps ? 1u : 0, 0,
        ];
        var sun = Sun ?? default;
        float[] Three(Vector3 v) => [v.X, v.Y, v.Z];
        var about = AllAbout ? new(new(-1e6f), new(1e6f), 1e6f) : turn?.About ?? default;
        float[] sent =
        [
            .. Three(eye), 2 * MathF.Tan(MathF.PI / 6) / 720, .. Three(corner), .. Three(right), .. Three(down), .. Three(sun.Way), .. Three(sun.Light), .. Three(Sky),
            Settings.CellPixels, Settings.EndPixels, Settings.Band, Settings.Kept, Settings.Noises,
            .. Enumerable.Range(0, VoxelLightChanges.MostBoxes).SelectMany(b => turn?.Boxes is { } boxes && b < boxes.Count ? [.. Three(boxes[b].Low), .. Three(boxes[b].High), boxes[b].Margin] : new float[7]),
            .. Three(about.Low), .. Three(about.High), about.Margin,
            .. lamps,
        ];
        CpuKernel.Run("voxel_light_cpu.slang", ((uint)groupsX, (uint)groupsY, 1), setup, sent, Store.Tops, Store.Blocks, Store.Bricks, Store.Records, levels,
            cells, links, light, table, lists, depth, ways, image, looks, moving, numbers);
        Walked[pass] = setup[^1];
    }

    // One more than the copy a pixel sees, or 0.
    internal uint Copy(int x, int y) => numbers[x + Width * y];

    // Whether a pixel sees a face, and the place it sees.
    internal Vector3? Place(int x, int y)
    {
        float d = depth[x + Width * y];
        return d > 0 ? eye + (corner + right * (x + 0.5f) + down * (y + 0.5f)) * d : null;
    }

    // The light a pixel read, over pi, and the sky's share along its mirrored way.
    internal Vector3 Read(int x, int y) => Colored(image[x + Width * y]);

    internal float Open(int x, int y) => (image[Width * Height + x + Width * y] & 255) / 255f;

    // The light the lamps give a pixel themselves, over pi, and the two brightest of them with the
    // part of each that is not hidden.
    internal Vector3 ReadLamps(int x, int y) => Colored(image[2 * Width * Height + x + Width * y]);

    internal ((int Lamp, float Part) First, (int Lamp, float Part) Second) Brightest(int x, int y)
    {
        uint held = image[3 * Width * Height + x + Width * y];
        return (((int)(held & 511), (held >> 9 & 127) / 127f), ((int)(held >> 16 & 511), (held >> 25) / 127f));
    }

    // Whether any cell stood there for a pixel to read.
    internal bool Found(int x, int y) => image[Width * Height + x + Width * y] >> 8 != 0;

    private static Vector3 Colored(uint code) => new Vector3(code & 511, code >> 9 & 511, code >> 18 & 511) * MathF.ScaleB(1, (int)(code >> 27) - 24);
}
