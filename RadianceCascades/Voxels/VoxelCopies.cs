using System.Numerics;

namespace RadianceCascades;

/// <summary>
/// What moves in the voxel store, the things an engine fills once in a space of their own and their
/// copies, each a matrix, laid out as the buffer the walk reads.
/// </summary>
/// <remarks>
/// <para>
/// An engine adds a thing by the box about its faces, fills it with a batch of things
/// (<see cref="Fill"/>), and adds a copy for each place it stands at. In each frame it moves the
/// copies that went on, names them to the light (<see cref="Tell"/>), calls <see cref="Stand"/>,
/// uploads <see cref="Frame"/>, and dispatches the Slang <c>emptyVoxelGrids</c> and then
/// <c>standVoxelCopies</c> by the groups given here. A copy that moves fills nothing.
/// </para>
/// <para>
/// What bends is a thing filled anew in each frame. It takes one width of cells, twice as wide as
/// the store's finest, since the fill's time follows its triangles at each width.
/// </para>
/// <para>
/// A matrix may turn, move, mirror and scale. A copy stretched far more along one way than another
/// has cells as much longer than wide, so past twice it is better a thing of its own.
/// </para>
/// </remarks>
public sealed class VoxelCopies
{
    // The finest grid's cell in the store's finest cells.
    private const int FinestCells = 32;
    private const int CopyThing = 28;
    private const int CopyCells = 29;
    private const int CopyCount = 30;
    private const int CopyScale = 31;

    private struct Thing
    {
        public Vector3 Low, High;
        public float Cell;
        public int First, Widths, Copies;
    }

    private struct Copy
    {
        public int Thing;
        public bool Stands;
        public Vector3 Middle, Half;
        public float Longest;
        // The width of the still store's cells where it stood in the frame before.
        public float Still;
        // What the light was told of last, where the copy stood then, the box of its places from
        // then on, and whether it is to be told again.
        public bool Told, Due;
        public Matrix4x4 World, Then;
        public Vector3 Low, High;
    }

    private readonly uint[] uints;
    private readonly bool[] taken;
    private readonly Thing[] things;
    private readonly Copy[] copies;
    private readonly Queue<int> free = [];
    private readonly uint[] counts;
    private readonly List<(Vector3 Low, Vector3 High)> left = [];
    private int highest;
    private bool tells;

    /// <summary>
    /// Keeps things and copies beside a store's levels.
    /// </summary>
    /// <param name="store">
    /// The store's shape, whose <see cref="VoxelStoreShape.ThingWidths"/> the things take.
    /// </param>
    /// <param name="shape">The sizes of the buffer.</param>
    public VoxelCopies(VoxelStoreShape store, VoxelCopyShape shape)
    {
        if ((store.Fault ?? shape.Fault) is { } fault)
            throw new ArgumentException(fault);
        (Store, Shape) = (store, shape);
        uints = new uint[shape.ThingsAt + VoxelCopyShape.ThingUints * shape.Things];
        (taken, things, copies) = (new bool[store.ThingWidths], new Thing[shape.Things], new Copy[shape.Copies]);
        counts = new uint[shape.Copies];
        Array.Fill(copies, new() { Thing = -1 });
    }

    /// <summary>
    /// The store's shape.
    /// </summary>
    public VoxelStoreShape Store { get; }

    /// <summary>
    /// The buffer's sizes.
    /// </summary>
    public VoxelCopyShape Shape { get; }

    /// <summary>
    /// How many times as wide as the still store's a copy's cells may be, 1 by default. At 2 a ray
    /// takes fewer steps through a copy and ends short of its rim by up to twice as much.
    /// </summary>
    public float Wider { get; init; } = 1;

    /// <summary>
    /// What a frame uploads to the start of the buffer after <see cref="Stand"/>, the grids' places
    /// and the copies up to the highest number.
    /// </summary>
    public ReadOnlySpan<uint> Frame => uints.AsSpan(0, VoxelCopyShape.HeadUints + VoxelCopyShape.CopyUints * highest);

    /// <summary>
    /// The things' rows, uploaded at <see cref="VoxelCopyShape.ThingsAt"/> once a thing is added.
    /// </summary>
    public ReadOnlySpan<uint> Things => uints.AsSpan(Shape.ThingsAt);

    /// <summary>
    /// The copies that stand in a grid since the last <see cref="Stand"/>.
    /// </summary>
    public int Standing => (int)(uints[13] + uints[14] + uints[15]);

    /// <summary>
    /// The groups of 64 threads of <c>emptyVoxelGrids</c>, none in a frame in which no copy stands.
    /// </summary>
    public int EmptyGroups => Standing > 0 ? (Shape.EmptyThreads + 63) / 64 : 0;

    /// <summary>
    /// The groups of 64 threads of <c>standVoxelCopies</c>, none in a frame in which no copy
    /// stands.
    /// </summary>
    public int StandGroups => Standing > 0 ? (highest + 63) / 64 : 0;

    /// <summary>
    /// Adds a thing by the box about its faces and gives its number, or null where the buffer has
    /// no room for a thing or the store none for its widths.
    /// </summary>
    /// <param name="low">The low corner of its faces in its own space.</param>
    /// <param name="high">Their high corner.</param>
    /// <param name="cell">
    /// The width of its finest cells, by default the store's. It is doubled until the thing takes
    /// <see cref="VoxelStoreShape.ThingSide"/> cells at most along its longest side with one about
    /// it.
    /// </param>
    /// <param name="widths">
    /// The most widths it is held at, each twice the last down to 8 cells along its longest side.
    /// </param>
    public int? AddThing(Vector3 low, Vector3 high, float? cell = null, int widths = VoxelCopyShape.MostWidths)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(widths, 1);
        float finest = cell ?? Store.Finest;
        if (!(finest > 0) || !(Vector3.Min(low, high) == low))
            throw new ArgumentException("A thing's cells are wider than 0 and its low corner lies below its high one.");
        while (Most(Across(low, high, finest)) > VoxelStoreShape.ThingSide)
            finest *= 2;
        int many = 1;
        while (many < Math.Min(widths, VoxelCopyShape.MostWidths) && Most(Across(low, high, finest * (1 << many - 1))) - 3 > 8)
            many++;
        int number = Array.FindIndex(things, thing => thing.Widths == 0), first = FirstFree(many);
        if (number < 0 || first < 0)
            return null;
        taken.AsSpan(first, many).Fill(true);
        things[number] = new() { Low = low, High = high, Cell = finest, First = first, Widths = many };
        var row = uints.AsSpan(Shape.ThingsAt + VoxelCopyShape.ThingUints * number, VoxelCopyShape.ThingUints);
        row.Clear();
        Write(row, low, finest);
        Write(row[4..], high, 0);
        row[7] = (uint)Store.ThingEntry(first);
        for (int w = 0; w < many; w++)
            Write(row[(8 + 3 * w)..], CornerOf(low, finest * (1 << w)));
        return number;
    }

    /// <summary>
    /// Names a thing's widths and the regions its faces lie in to a batch of things, and gives the
    /// first of its levels' rows and their count, for each of which the engine adds the thing's
    /// triangles in the thing's own space.
    /// </summary>
    /// <remarks>
    /// Without triangles the batch gives back what the thing held. A region a pool refuses is named
    /// by <see cref="VoxelBatch.Refused"/>, and the thing is then filled again.
    /// </remarks>
    public (int First, int Count) Fill(VoxelBatch batch, int thing)
    {
        var of = At(thing);
        if (!batch.OfThings || batch.Shape != Store)
            throw new ArgumentException("A thing is filled by a batch of things over the store's shape.", nameof(batch));
        int first = batch.LevelCount;
        for (int w = 0; w < of.Widths; w++)
        {
            float cell = of.Cell * (1 << w);
            int row = batch.AddLevel(cell, CornerOf(of.Low, cell), Store.ThingEntry(of.First + w));
            var across = Across(of.Low, of.High, cell);
            for (int place = 0; place < batch.LevelRegions; place++)
                if ((place & 1) * VoxelStoreShape.RegionCells < across.X && (place >> 1 & 1) * VoxelStoreShape.RegionCells < across.Y
                    && (place >> 2) * VoxelStoreShape.RegionCells < across.Z)
                    batch.AddRegion(row, place);
        }
        return (first, of.Widths);
    }

    /// <summary>
    /// Lets a thing go that has no copy left. Its pages stay taken until a batch fills it without
    /// triangles before this, or a later thing takes its entries.
    /// </summary>
    public void RemoveThing(int thing)
    {
        var of = At(thing);
        if (of.Copies > 0)
            throw new InvalidOperationException($"Thing {thing} has {of.Copies} copies.");
        taken.AsSpan(of.First, of.Widths).Clear();
        things[thing] = default;
    }

    /// <summary>
    /// Adds a copy of a thing by the matrix that takes the thing to the world, and gives its
    /// number, or null where the buffer has no room for one.
    /// </summary>
    public int? AddCopy(int thing, in Matrix4x4 world)
    {
        _ = At(thing);
        if (!free.TryDequeue(out int number))
        {
            if (highest == Shape.Copies)
                return null;
            number = highest++;
        }
        things[thing].Copies++;
        copies[number] = new() { Thing = thing, Low = new(float.PositiveInfinity), High = new(float.NegativeInfinity) };
        // The light tells a copy from those that had its number before by the count.
        RowOf(number)[CopyCount] = counts[number]++;
        MoveCopy(number, world);
        return number;
    }

    /// <summary>
    /// Moves a copy to where a matrix takes its thing. One whose matrix has no inverse, as a scale
    /// of 0 has none, stands nowhere until it is moved again.
    /// </summary>
    public void MoveCopy(int copy, in Matrix4x4 world)
    {
        ref var of = ref CopyAt(copy);
        ref var thing = ref things[of.Thing];
        of.Stands = Matrix4x4.Invert(world, out var inward);
        if (!of.Stands)
        {
            RowOf(copy)[CopyScale] = 0;
            of.Due = of.Low.X <= of.High.X;
            return;
        }
        Vector3 half = (thing.High - thing.Low) / 2, x = new(world.M11, world.M12, world.M13), y = new(world.M21, world.M22, world.M23), z = new(world.M31, world.M32, world.M33);
        of.Middle = Vector3.Transform((thing.Low + thing.High) / 2, world);
        of.Half = Vector3.Abs(x) * half.X + Vector3.Abs(y) * half.Y + Vector3.Abs(z) * half.Z;
        of.Longest = MathF.Max(x.Length(), MathF.Max(y.Length(), z.Length()));
        float radius = 0;
        for (int corner = 0; corner < 4; corner++)
            radius = MathF.Max(radius, (x * half.X + y * ((corner & 1) == 0 ? half.Y : -half.Y) + z * ((corner & 2) == 0 ? half.Z : -half.Z)).Length());
        var row = RowOf(copy);
        Write(row, inward);
        Write(row[12..], world);
        // A face is met up to a thirty-second of a cell past its rim.
        Write(row[24..], of.Middle, radius * 1.0001f + thing.Cell * of.Longest * (1 << thing.Widths - 1) / 32);
        row[CopyScale] = BitConverter.SingleToUInt32Bits(of.Longest);
        (of.Low, of.High) = (Vector3.Min(of.Low, of.Middle - of.Half), Vector3.Max(of.High, of.Middle + of.Half));
        // One that comes back to where it was named stays due, since a cell may have asked a light
        // while it was away.
        of.Due |= !of.Told;
        for (int corner = 0; corner < 8 && !of.Due; corner++)
        {
            var at = new Vector3((corner & 1) == 0 ? thing.Low.X : thing.High.X, (corner & 2) == 0 ? thing.Low.Y : thing.High.Y, (corner & 4) == 0 ? thing.Low.Z : thing.High.Z);
            of.Due = Vector3.Distance(Vector3.Transform(at, world), Vector3.Transform(at, of.Then)) >= MathF.Max(thing.Cell * of.Longest, of.Still) / 4;
        }
        of.World = world;
    }

    /// <summary>
    /// Names to the light the boxes of the copies that came, that went and that went on, called
    /// once a frame after they moved and before <see cref="VoxelLightChanges.Next"/>.
    /// </summary>
    /// <remarks>
    /// A copy is named once the corner of its box that went farthest went a quarter of its thing's
    /// finest cell since it was named last, or of the still store's cell about it where that is
    /// wider. So a turn on the spot counts as a step does, what trembles by less wakes no light and
    /// what creeps adds up. One that went that far is named even where it came back meanwhile. The
    /// box holds all its places from then on and names the copy, so the light sends again what may
    /// meet it and no more. Nothing is named while a turn runs, and what
    /// moves meanwhile waits for its end as one box. The copies are told to one light.
    /// </remarks>
    public void Tell(VoxelLightChanges changes)
    {
        tells = true;
        if (!changes.Starts)
            return;
        foreach (var (low, high) in left)
            changes.Add(low, high);
        left.Clear();
        for (int number = 0; number < highest; number++)
        {
            ref var copy = ref copies[number];
            if (copy.Thing < 0 || !copy.Due)
                continue;
            if (copy.Told && copy.Stands)
                changes.Move(copy.Low, copy.High, number);
            else
                changes.Add(copy.Low, copy.High);
            (copy.Due, copy.Told, copy.Low, copy.High) = (false, copy.Stands, new(float.PositiveInfinity), new(float.NegativeInfinity));
            if (!copy.Stands)
                continue;
            (copy.Low, copy.High, copy.Then) = (copy.Middle - copy.Half, copy.Middle + copy.Half, copy.World);
        }
    }

    /// <summary>
    /// Takes a copy away. Its number is given to a later one.
    /// </summary>
    public void RemoveCopy(int copy)
    {
        ref var of = ref CopyAt(copy);
        things[of.Thing].Copies--;
        if (tells && of.Low.X <= of.High.X)
            left.Add((of.Low, of.High));
        of = new() { Thing = -1 };
        RowOf(copy).Clear();
        free.Enqueue(copy);
    }

    /// <summary>
    /// Lays out a frame, the grids about the eye, and for each copy the cells it stands in and the
    /// width its rays read it at, and gives the count of copies that stand in no grid.
    /// </summary>
    /// <param name="eye">The eye.</param>
    /// <param name="corners">The corners of the store's levels, the finest first.</param>
    /// <remarks>
    /// A copy stands in no grid where it lies past the widest, 1,024 of the default store's units
    /// from the eye, where it is over two of the widest's cells wide, 64 units, or where the
    /// entries ran out. The entries go by the copies' numbers, so the last ones lack them.
    /// </remarks>
    public int Stand(Vector3 eye, IReadOnlyList<Vector3> corners)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(corners.Count, Store.Levels);
        Span<Vector4> grids = stackalloc Vector4[VoxelCopyShape.Grids];
        for (int g = 0; g < grids.Length; g++)
        {
            float cell = Store.Finest * (FinestCells << 2 * g);
            grids[g] = new(cell * (Floor(eye / cell) - new Vector3(VoxelCopyShape.GridSide / 2)), cell);
            Write(uints.AsSpan(4 * g), new(grids[g].X, grids[g].Y, grids[g].Z), cell);
        }
        uints[12] = (uint)highest;
        uints.AsSpan(13, 3).Clear();
        int entries = 0, none = 0;
        for (int number = 0; number < highest; number++)
        {
            ref var copy = ref copies[number];
            if (copy.Thing < 0)
                continue;
            var row = RowOf(number);
            copy.Still = Store.CellOf(LevelOf(copy.Middle, corners));
            row[CopyThing] = (uint)copy.Thing | (uint)WidthOf(copy) << 16;
            row[CopyCells] = copy.Stands ? CellsOf(copy, grids, ref entries) : 0;
            if (row[CopyCells] == 0)
            {
                none++;
                continue;
            }
            uints[13 + (row[CopyCells] >> 24 & 3)]++;
        }
        return none;
    }

    // The cells of the finest grid that are at least half as wide as a copy's box and hold it, or
    // 0.
    private uint CellsOf(in Copy copy, ReadOnlySpan<Vector4> grids, ref int entries)
    {
        float widest = 2 * MathF.Max(copy.Half.X, MathF.Max(copy.Half.Y, copy.Half.Z));
        for (int g = 0; g < grids.Length; g++)
        {
            float cell = grids[g].W;
            // A thousandth of a cell about the box holds the rounding of a ray's way along its rim.
            var (at, half) = ((copy.Middle - new Vector3(grids[g].X, grids[g].Y, grids[g].Z)) / cell, copy.Half / cell + new Vector3(1e-3f));
            Vector3 low = Floor(at - half), many = Floor(at + half) - low;
            if (widest > 2 * cell || Vector3.Max(low, Vector3.Zero) != low || Vector3.Min(low + many, new(VoxelCopyShape.GridSide - 1)) != low + many)
                continue;
            int cells = (int)((many.X + 1) * (many.Y + 1) * (many.Z + 1));
            if (entries + cells > Shape.Entries)
                return 0;
            entries += cells;
            return 1u << 31 | (uint)g << 24 | (uint)low.X | (uint)low.Y << 6 | (uint)low.Z << 12 | (uint)many.X << 18 | (uint)many.Y << 20 | (uint)many.Z << 22;
        }
        return 0;
    }

    // The widest of a thing's cells that in the world are no wider than the still store's about the
    // copy's middle.
    private int WidthOf(in Copy copy)
    {
        ref var thing = ref things[copy.Thing];
        int width = 0;
        while (width < thing.Widths - 1 && thing.Cell * copy.Longest * (2 << width) <= copy.Still * Wider * 1.0001f)
            width++;
        return width;
    }

    // The finest level of the still store that holds a place, or its last.
    private int LevelOf(Vector3 place, IReadOnlyList<Vector3> corners)
    {
        int level = 0;
        while (level < corners.Count - 1 && !Holds(corners[level], Store.Side * Store.CellOf(level), place))
            level++;
        return level;
    }

    private static bool Holds(Vector3 corner, float wide, Vector3 place) => Vector3.Min(corner, place) == corner && Vector3.Max(corner + new Vector3(wide), place) == corner + new Vector3(wide);

    private int FirstFree(int many)
    {
        for (int first = 0; first + many <= taken.Length; first++)
            if (!taken.AsSpan(first, many).Contains(true))
                return first;
        return -1;
    }

    private Thing At(int thing) =>
        thing >= 0 && thing < things.Length && things[thing].Widths > 0 ? things[thing] : throw new ArgumentOutOfRangeException(nameof(thing), thing, "There is no such thing.");

    private ref Copy CopyAt(int copy)
    {
        if (copy < 0 || copy >= highest || copies[copy].Thing < 0)
            throw new ArgumentOutOfRangeException(nameof(copy), copy, "There is no such copy.");
        return ref copies[copy];
    }

    private Span<uint> RowOf(int copy) => uints.AsSpan(VoxelCopyShape.HeadUints + VoxelCopyShape.CopyUints * copy, VoxelCopyShape.CopyUints);

    // A box starts a cell before the one its low corner lies in and ends a cell past its high
    // one's.
    private static Vector3 CornerOf(Vector3 low, float cell) => cell * (Floor(low / cell) - Vector3.One);

    private static Vector3 Across(Vector3 low, Vector3 high, float cell) => Floor(high / cell) - Floor(low / cell) + new Vector3(3);

    private static float Most(Vector3 v) => MathF.Max(v.X, MathF.Max(v.Y, v.Z));

    private static Vector3 Floor(Vector3 v) => new(MathF.Floor(v.X), MathF.Floor(v.Y), MathF.Floor(v.Z));

    private static void Write(Span<uint> at, Vector3 v)
    {
        (at[0], at[1], at[2]) = (BitConverter.SingleToUInt32Bits(v.X), BitConverter.SingleToUInt32Bits(v.Y), BitConverter.SingleToUInt32Bits(v.Z));
    }

    private static void Write(Span<uint> at, Vector3 v, float last)
    {
        Write(at, v);
        at[3] = BitConverter.SingleToUInt32Bits(last);
    }

    // A matrix by the rows that give x, y and z.
    private static void Write(Span<uint> at, in Matrix4x4 m)
    {
        Write(at, new(m.M11, m.M21, m.M31), m.M41);
        Write(at[4..], new(m.M12, m.M22, m.M32), m.M42);
        Write(at[8..], new(m.M13, m.M23, m.M33), m.M43);
    }
}
