using System.Collections.Concurrent;
using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// The split cascades walked along the corridor beside the dense levels, their store kept over the
/// walk as an engine keeps it and their rays traced through the same field, read as how far each
/// fixed point's gathered light moves between steps of the eye.
/// </summary>
public sealed partial class ProbeMergeTests
{
    // The store of the corridor's walk and of the ladder's split rows, half the default's slots,
    // whose finest pool holds every probe the walk asks for at an eye and keeps those of the eyes
    // before until it presses.
    private static readonly SplitStoreShape CorridorSplitShape = new() { Slots = 8192 };

    // The frames the store runs at the walk's first eye before its first reading, so its ways have
    // taken a few tens of rays each, and the frames at each eye after.
    private const int CorridorSplitWarm = 256;
    private const int CorridorSplitFrames = 4;

    // The readings taken at the first eye after the warm frames, each CorridorSplitFrames apart, by
    // which the swing the rays' noise alone gives is read apart from the walk's.
    private const int CorridorSplitStill = 8;

    // The short walk's warm frames, its still readings and its eyes at an engine's configuration,
    // the first 2 units of the walk, whose field is built anew at each eye.
    private const int CorridorShortWarm = 32;
    private const int CorridorShortStill = 4;
    private const int CorridorShortEngineEyes = 9;

    // The first frames of a store anew, which ask for every probe of an eye's view at once, past
    // which the walk holds that no pool refuses a probe asked of it and the ladder's scenes that no
    // pool above the finest does (SplitStoreShape.PoolProbes).
    private const int SplitFirstFrames = 8;

    // The module's one cascade of the corridor's field, built once for every store over it.
    private static readonly Lazy<float[]> CorridorModuleCells =
        new(() => Field(CorridorBoxes.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1)).ToList()));

    // The corridor's inside faces from low to high along it an eighth of a unit apart, each on the
    // world's grid of an eighth so a face keeps its points as the eye moves, as an eye in it sees
    // them, the gap in its roof left out.
    internal static float[] CorridorSeenFaces(float low, float high)
    {
        var points = new List<(Vector3 Place, Vector3 Normal)>();
        for (var i = (int)MathF.Ceiling(low * 8); i <= (int)MathF.Floor(high * 8); i++)
        {
            var x = i / 8f;
            for (int j = 0; j <= 20; j++)
            {
                var z = -1.25f + j * 0.125f;
                points.Add((new(x, 0, z), Vector3.UnitY));
                if (MathF.Abs(x) >= 1)
                    points.Add((new(x, 3.5f, z), -Vector3.UnitY));
            }
            for (int j = 0; j <= 28; j++)
            {
                var y = j * 0.125f;
                points.Add((new(x, y, -1.25f), Vector3.UnitZ));
                points.Add((new(x, y, 1.25f), -Vector3.UnitZ));
            }
        }
        return SplitRun.Floats([.. points]);
    }

    // The split store over a field, its buffers and setup kept from frame to frame as an engine
    // keeps them. Its rays are traced through the field Field gives about the eye and lit by the
    // light given, by the hit's place in the test's one cascade or, where FieldCellLight is set, by
    // the field's own cell, under an even sky, and, where a bounce's grid is given, by the bounce
    // Bounce holds, read a cell back along the ray, or by the share of the light a store before
    // gives each hit LitBy holds. The points gathered are given, and the points seen are given by
    // Seen.
    private class SplitRun
    {
        private readonly float[] cellLight, gathered;
        private readonly float[] setup = new float[140];
        private float[] cells = [], seen = [], beforeLight = new float[4];
        private uint[] beforeUints = [0];

        // The corner each seen point's ask keeps for the frame's trace, a uint a point, grown to
        // the points seen.
        private uint[] corners = [0];
        private Vector3 eye;
        private uint frame;
        private int asked;
        private readonly List<int[]> refusals = [];

        public SplitRun(SplitStoreShape shape, (Vector3 Place, Vector3 Normal)[] points, float[] light, float sky, Vector4? bounceGrid = null)
        {
            Shape = shape;
            cellLight = bounceGrid is null ? light : [.. light, .. new float[Size * Size * Size]];
            gathered = Floats(points);
            (Uints, LightSums, RaySums) = (new uint[Shape.Uints], new uint[Shape.Sums], new uint[Shape.Sums]);
            (Light, Taken) = (new float[4 * Shape.Lights], new float[4 * points.Length]);
            (setup[5], setup[6], setup[7]) = (Shape.Slots, Shape.Spacing, Shape.Cascades);
            setup[131] = Shape.PoolSide;
            for (int c = 1; c <= 8; c++)
                setup[131 + c] = Shape.PoolFirst(c);
            (setup[13], setup[14], setup[48]) = (points.Length, Size, sky);
            (setup[49], setup[50], setup[51], setup[52], setup[53]) = (Corner.X, Corner.Y, Corner.Z, Cell, Size);
            if (bounceGrid is { } grid)
                (setup[58], setup[59], setup[60], setup[61], setup[62], setup[63]) = (light.Length, grid.X, grid.Y, grid.Z, grid.W, Size);
        }

        // A copy of store as it stands, its buffers its own, gathering the points given or the
        // store's own, so a test reads several rules on from one store's frames, or gathers points
        // the store's own frames do not, with nothing the copy asks for moving the store.
        public SplitRun(SplitRun store, (Vector3 Place, Vector3 Normal)[]? points = null)
        {
            Shape = store.Shape;
            (cellLight, setup, cells, seen) = ([.. store.cellLight], [.. store.setup], store.cells, store.seen);
            (beforeLight, beforeUints, eye, frame, asked, refusals) = (store.beforeLight, store.beforeUints, store.eye, store.frame, store.asked, [.. store.refusals]);
            corners = [.. store.corners];
            (Uints, LightSums, RaySums, Light) = ([.. store.Uints], [.. store.LightSums], [.. store.RaySums], [.. store.Light]);
            gathered = points is null ? store.gathered : Floats(points);
            Taken = points is null ? [.. store.Taken] : new float[4 * points.Length];
            (setup[13], Rays) = (gathered.Length / 8, store.Rays);
        }

        public SplitStoreShape Shape { get; }
        public uint[] Uints { get; }

        // The sums' two halves, the light's and the rays' (splitSums).
        public uint[] LightSums { get; }
        public uint[] RaySums { get; }
        public float[] Light { get; }
        public float[] Taken { get; }
        public bool FieldCellLight { init => setup[57] = value ? 1 : 0; }

        // The order each pass's threads run in, their own where 0, the last first where 1 and those
        // of odd index before those of even where 2, as a device's dispatch may run them.
        public int Order { init => setup[8] = value; }

        // Places and normals as the kernel takes them, two float4 a point, 1 in the first's w.
        public static float[] Floats((Vector3 Place, Vector3 Normal)[] points) =>
            points.SelectMany(p => new[] { p.Place.X, p.Place.Y, p.Place.Z, 1f, p.Normal.X, p.Normal.Y, p.Normal.Z, 0f }).ToArray();

        // The eye, the field about it, its cascades' least corners and cells and their cells one
        // cascade after another, finest first.
        public void Field(Vector3 place, Vector4[] field, float[] fieldCells)
        {
            (eye, cells, setup[15]) = (place, fieldCells, field.Length);
            for (int c = 0; c < field.Length; c++)
                (setup[16 + 4 * c], setup[17 + 4 * c], setup[18 + 4 * c], setup[19 + 4 * c]) = (field[c].X, field[c].Y, field[c].Z, field[c].W);
        }

        // The points seen, as Floats gives them.
        public void Seen(float[] points) => (seen, setup[12]) = (points, points.Length / 8);

        // Steps the frame's origin by whole steps of the shape's OriginStep along each axis, as an
        // engine steps it once its eye lies far from it. The eye, the field's corners and the
        // corners of the grids the hits are lit from are taken against the new origin, each on a
        // whole quarter and so exactly, and the store's probes are moved to it (moveSplitOrigin).
        // The caller hands the points seen and gathered and the boxes changed after it against the
        // new origin.
        public void StepOrigin(int x, int y, int z)
        {
            var by = new Vector3(x, y, z) * (float)Shape.OriginStep;
            eye -= by;
            for (int c = 0; c < (int)setup[15]; c++)
                (setup[16 + 4 * c], setup[17 + 4 * c], setup[18 + 4 * c]) = (setup[16 + 4 * c] - by.X, setup[17 + 4 * c] - by.Y, setup[18 + 4 * c] - by.Z);
            MoveGrids(-by);
            (setup[128], setup[129], setup[130]) = (x, y, z);
            Run(14, Shape.Entries);
        }

        // Moves the corners of the grids the hits are lit from by a whole count of their cells, as
        // a room standing elsewhere in the world, or handed against another origin, hands them.
        public void MoveGrids(Vector3 by)
        {
            (setup[49], setup[50], setup[51]) = (setup[49] + by.X, setup[50] + by.Y, setup[51] + by.Z);
            if (setup[58] > 0)
                (setup[59], setup[60], setup[61]) = (setup[59] + by.X, setup[60] + by.Y, setup[61] + by.Z);
        }

        // The light each cell of the bounce's grid lends a hit, x fastest.
        public void Bounce(float[] grid) => grid.CopyTo(cellLight, (int)setup[58]);

        // Lights each hit by the share of its light each cell of the bounce's grid reflects, x
        // fastest, of the light the store before, at the same shape, gives the hit (splitHitLight).
        public void LitBy(SplitRun before, float[] share)
        {
            (beforeUints, beforeLight, setup[125]) = (before.Uints, before.Light, 1);
            Bounce(share);
        }

        // Lets go of the arrays of the store before that LitBy holds, for a store that has
        // gathered and runs no frame more, so a loop that makes it the next round's store before
        // holds no third store.
        public void LetGoOfBefore() => (beforeUints, beforeLight, setup[125]) = ([0], new float[4], 0);

        // Whether the store holds the arrays of a store before (LitBy).
        public bool HoldsBefore => beforeUints.Length > 1 || beforeLight.Length > 4;

        // Lights each hit by the share of its light each cell of the bounce's grid reflects of the
        // light the store itself gives the hit, each hit asking for the probe it reads
        // (askHitProbe), so the store carries the light's bounces from frame to frame.
        public void LitByItself(float[] share)
        {
            setup[126] = 1;
            Bounce(share);
        }

        // Runs a pass over threads, for a cascade where it takes one. The run holds its places
        // against the frame's origin and hands every one but the eye's against the eye as the frame
        // holds it, the field's corners, the corners of the grids the hits are lit from, the boxes
        // changed and the points seen and gathered, as an engine hands them (FrameOrigin.AtEye).
        public void Run(int pass, int threads, int cascade = 0)
        {
            (setup[0], setup[1], setup[2], setup[3], setup[4], setup[11]) = (pass, eye.X, eye.Y, eye.Z, BitConverter.UInt32BitsToSingle(frame), cascade);
            setup[9] = (threads + 63) / 64 * 64;
            if (corners.Length < seen.Length / 8)
                Array.Resize(ref corners, seen.Length / 8);
            var against = FrameOrigin.Zero.AtEye(eye);
            var handed = (float[])setup.Clone();
            for (int c = 0; c < (int)setup[15]; c++)
                AgainstEye.Take(handed, 16 + 4 * c, against);
            AgainstEye.Take(handed, 49, against);
            if (setup[58] > 0)
                AgainstEye.Take(handed, 59, against);
            for (int k = 0; k < (int)setup[64]; k++)
            {
                AgainstEye.Take(handed, 65 + 6 * k, against);
                AgainstEye.Take(handed, 68 + 6 * k, against);
            }
            CpuKernel.Run("split_field_cpu.slang", ((uint)(threads + 63) / 64, 1, 1), cells, handed, cellLight, AgainstEye.Places(seen, against, false),
                AgainstEye.Places(gathered, against, false), Uints, LightSums, RaySums, Light, Taken, beforeUints, beforeLight, corners);
        }

        // Runs count frames of the store's passes at the eye.
        public void Frames(int count)
        {
            for (int f = 0; f < count; f++)
            {
                frame++;
                Run(0, Shape.TableSlots);
                Run(1, Shape.Entries);
                Run(2, seen.Length / 8);
                Run(16, seen.Length / 8);
                for (int c = 0; c + 1 < Shape.Cascades; c++)
                    Run(3, Shape.PoolProbes(c), c);
                Run(4, seen.Length / 8);
                Run(11, Shape.TableSlots);
                Run(12, Shape.TableSlots);
                Run(10, Shape.CascadeLights(0));
                // The parts of the frame's rays in the low bits of each finest way's count
                // (SplitCountBits), the second uint of the way's rays' sums.
                Rays = Enumerable.Range(0, Shape.CascadeLights(0)).Sum(i => (int)((RaySums[SplitStoreShape.SumUints * i + 1] & (1u << SplitCountBits) - 1) / SplitRayParts));
                uint[] counts = FramesAlike ? [.. Enumerable.Range(0, Shape.OwnLights).Select(i => RaySums[SplitStoreShape.SumUints * i + 1] & (1u << SplitCountBits) - 1)] : [];
                Run(5, Shape.OwnLights);
                for (int i = 0; FramesAlike && i < Shape.OwnLights; i++)
                {
                    // A probe taken counts the rays of its frames alone in the low 8 bits of its
                    // squares, which a way taking none reads as the sum its light agrees by.
                    ref var counted = ref RaySums[SplitStoreShape.SumUints * i + 1];
                    if ((counted & SplitAloneBit) != 0)
                        RaySums[SplitStoreShape.SumUints * i + 2] &= 0xFFFFFF00u;
                    counted = (counted & SplitAloneBit) != 0 ? Math.Min(counts[i], SplitRayParts * (uint)SplitKeptRays) << SplitCountBits : counted & ~(SplitChangedBit | SplitLetGoBit);
                }
                if (MergesWhole)
                    Stirred.Fill(uint.MaxValue);
                setup[64] = 0;
                for (int c = Shape.Cascades - 1; c >= 0; c--)
                    Run(6, Shape.CascadeLights(c), c);
                Run(13, Shape.FacingThreads);
                refusals.Add(Refused());
            }
            asked = AskedAtFrame();
        }

        // Each point's gathered light.
        public float[] Gather()
        {
            Run(7, (int)setup[13]);
            return Enumerable.Range(0, (int)setup[13]).Select(k => Taken[4 * k]).ToArray();
        }

        // Each point's light from the probes about it, each by how much of it the point sees, and
        // from those standing by their trilinear weights alone, and the weights of each, four
        // floats a point.
        public float[] Lights()
        {
            Run(8, (int)setup[13]);
            return Taken[..(4 * (int)setup[13])];
        }

        // The light a ray's hit at each point gathered, facing its normal, takes of the store
        // (splitHitLight).
        public float[] HitLights()
        {
            Run(9, (int)setup[13]);
            return Enumerable.Range(0, (int)setup[13]).Select(k => Taken[4 * k]).ToArray();
        }

        // The probes standing in each cascade, the store's count of them.
        public int[] Standing() => [.. Enumerable.Range(0, Shape.Cascades).Select(c => (int)Uints[4 * c + 2])];

        // The probes of each cascade asked for at the last frame that its pool had no entry for
        // (SplitStoreShape.Refused).
        public int[] Refused() => [.. Enumerable.Range(0, Shape.Cascades).Select(c => SplitStoreShape.Refused(Uints, c))];

        // The most probes of each cascade refused at a frame past the store's first frames
        // (SplitFirstFrames), the frames from a store anew within which every probe its points
        // read is asked for at once.
        public int[] RefusedPast() => [.. Enumerable.Range(0, Shape.Cascades).Select(c => refusals.Skip(SplitFirstFrames).Select(r => r[c]).DefaultIfEmpty(0).Max())];

        // The probes of the finest cascade the seen points asked for at the last frame, read from
        // the pool's entries at the frame's end (AskedAtFrame), before a gather asks for the probes
        // it reads for the frame after.
        public int Asked() => asked;

        // The probes of the finest cascade asked for at the frame, read from the pool's entries.
        private int AskedAtFrame() => Enumerable.Range(0, Shape.PoolProbes(0)).Count(e => Uints[PoolAt + SplitStoreShape.EntryUints * e] != 0
            && Uints[PoolAt + SplitStoreShape.EntryUints * e + 1] == frame);

        // The probes standing whose ways let rays go past the frame given, as finer cells of the
        // field came to hold them (splitWakeProbe), the tenth uint of an entry that frame.
        public int WokenPast(int past) => Enumerable.Range(0, Shape.Entries).Count(e => Uints[PoolAt + SplitStoreShape.EntryUints * e] != 0
            && Uints[PoolAt + SplitStoreShape.EntryUints * e + 9] > past);

        // The first uint of the pool's entries, past the counts, the ages' counts of both
        // parities, the table, its asks and the seeds' counts, as splitPoolAt lays them.
        private int PoolAt => 33 + 2 * SplitStoreShape.AgeBins * (Shape.Cascades + 1) + (2 + SplitStoreShape.AskUints) * Shape.TableSlots
            + SplitStoreShape.SeedBins + 1 + SplitStoreShape.SeenBins + 3;

        // The first entry of a cascade's pool, the pools laid one after another from the finest.
        private int FirstEntry(int cascade) => Enumerable.Range(0, cascade).Sum(Shape.PoolProbes);

        // Each probe standing in a cascade's pool by its cell, with its entry, the frame it was
        // asked for and the frame it was taken at, an entry's first uint its key, its second and
        // third those frames and its fifth to seventh its cell.
        public Dictionary<(int X, int Y, int Z), (int Entry, uint Asked, uint Taken)> Entries(int cascade)
        {
            var entries = new Dictionary<(int X, int Y, int Z), (int Entry, uint Asked, uint Taken)>();
            for (int e = FirstEntry(cascade); e < FirstEntry(cascade + 1); e++)
            {
                var at = PoolAt + SplitStoreShape.EntryUints * e;
                if (Uints[at] != 0)
                    entries[((int)Uints[at + 4], (int)Uints[at + 5], (int)Uints[at + 6])] = (e, Uints[at + 1], Uints[at + 2]);
            }
            return entries;
        }

        // The probes standing in each cascade asked for at the last frame or for the frame after,
        // as askCascadeProbes reads an ask.
        public int[] AskedNow() => [.. Enumerable.Range(0, Shape.Cascades).Select(c => Enumerable.Range(FirstEntry(c), Shape.PoolProbes(c))
            .Count(e => Uints[PoolAt + SplitStoreShape.EntryUints * e] != 0 && Uints[PoolAt + SplitStoreShape.EntryUints * e + 1] - frame <= 1))];

        // The probes of each cascade asked for at the last frame that found no entry left in its
        // pool, or seeds their pool would shed at the next frame (takeSplitProbe), read from the
        // table, each of whose slots holds a key and its entry, none for such a probe, the key's
        // cascade one up in its top five bits as splitKey lays it.
        public int[] Short()
        {
            var table = 33 + 2 * SplitStoreShape.AgeBins * (Shape.Cascades + 1);
            var shortOf = new int[Shape.Cascades];
            for (int s = 0; s < Shape.TableSlots; s++)
                if (Uints[table + 2 * s] != 0 && Uints[table + 2 * s + 1] == uint.MaxValue)
                    shortOf[(int)(Uints[table + 2 * s] >> 27) - 1]++;
            return shortOf;
        }

        // The points seen at a frame.
        public int SeenCount => seen.Length / 8;

        // The rays the finest cascade's probes took at the last frame, each ray of a seen point
        // whose probe stands and of a seeded probe adding one part to its probe of the finest.
        public int Rays { get; private set; }

        // The frames within which a probe is fresh, the store's own unless given, 0 for one ray a
        // point always.
        public int FreshFrames { init => setup[55] = value + 1; }

        // The most rays a probe's seen points send it a frame together, the store's own unless
        // given, 0 for no bound.
        public int ProbeRays { init => setup[10] = value + 1; }

        // The frames from a change, or from a probe's taking or waking, within which its ways take
        // every ray, the store's own unless given, 0 for always.
        public int RestFrames { init => setup[127] = value + 1; }

        // The frame's count the store starts from, by which its points' rays draw their ways.
        public uint FirstFrame { init => frame = value; }

        // The count of the last frame run, by which a probe keeps when it was asked for.
        public uint LastFrame => frame;

        // Whether every way merges at every frame, the bit of each set after its light is kept.
        public bool MergesWhole { get; init; }

        // The light the sky sends from the next frame on.
        public void Sky(float light) => setup[48] = light;

        // The ways merged at the last frame, the bits past the marks of a change (splitStirredAt),
        // those a merge of every way would take, and the probes of the finest whose facing light
        // the frame kept, those with a way merged, each finest probe's 32 bits in one uint.
        public int Merged() => Stirred.ToArray().Sum(BitOperations.PopCount);
        public int MergedAtMost() => Enumerable.Range(0, Shape.Cascades).Sum(c => Standing()[c] * (SplitStoreShape.BaseWays << (2 * c)));
        // The probes of the finest cascade standing that hold no light along any way.
        public int Unlit() => Enumerable.Range(0, Shape.PoolProbes(0)).Count(e => Uints[PoolAt + SplitStoreShape.EntryUints * e] != 0
            && Enumerable.Range(0, SplitStoreShape.BaseWays).All(w => Light[4 * (SplitStoreShape.BaseWays * e + w) + 3] < 0));

        public int Faced() => Stirred[..Shape.PoolProbes(0)].ToArray().Count(bits => bits != 0);

        // The uints past those bits, the store's last (the Slang SplitSettleUints).
        private const int SettleUints = 192;
        private Span<uint> Stirred => Uints.AsSpan(Shape.Uints - SettleUints - (Shape.OwnLights + 31) / 32, (Shape.OwnLights + 31) / 32);

        // The spreads past which a way's frames disagree with its light, the store's own unless
        // given, 0 for a way that keeps its history always.
        public float AgreeSpread { init => setup[56] = value + 1; }

        // The light each cell of the test's one cascade sends from the next frame, as the light
        // given at the start lays it.
        public void Lit(float[] light) => light.CopyTo(cellLight, 0);

        // Where set, each way's marks of a change (SplitChangedBit), of frames taken alone
        // (SplitAloneBit) and of its let-go at the frame (SplitLetGoBit) are cleared after each
        // frame's keeping, a way taking frames alone counting the frame's rays as its mean's, so a
        // way a change let go weighs its frames from it alike, takes no more alone and lets no way
        // go in turn, the change's drop alone, which a test reads beside the store's own rule.
        public bool FramesAlike { get; init; }

        // The mark of a way a change let go in its count of rays, as the Slang SplitChangedBit.
        public const uint SplitChangedBit = 1u << 31;

        // The mark of a way taking frames alone in its count of rays, as the Slang SplitAloneBit.
        public const uint SplitAloneBit = 1u << 30;

        // The mark of a way let go at the frame in its count of rays, as the Slang SplitLetGoBit.
        public const uint SplitLetGoBit = 1u << 29;

        // The boxes the next frame changed, which its ways whose rays may cross one let go
        // (keepSplitLight with changes), at most ten.
        public void Changed(params (Vector3 Low, Vector3 High)[] boxes)
        {
            setup[64] = boxes.Length;
            for (int k = 0; k < boxes.Length; k++)
                (setup[65 + 6 * k], setup[66 + 6 * k], setup[67 + 6 * k], setup[68 + 6 * k], setup[69 + 6 * k], setup[70 + 6 * k])
                    = (boxes[k].Low.X, boxes[k].Low.Y, boxes[k].Low.Z, boxes[k].High.X, boxes[k].High.Y, boxes[k].High.Z);
        }
    }

    // The split store over the corridor's field at a configuration. At places the eye, the field
    // about it at an engine's configuration or the module's one cascade, which holds still, and the
    // faces the eye sees, the corridor's within 16 of it along the corridor and inside the field
    // unless others are given. Its hits are lit by light by place, and its store takes the walk's
    // shape unless another is given.
    private sealed class SplitCorridor(Configuration configuration, (Vector3 Place, Vector3 Normal)[] points,
        ConcurrentDictionary<Vector4, float[]>? cascades = null, Func<Vector3, float>? light = null, float sky = 1,
        SplitStoreShape? shape = null)
        : SplitRun(shape ?? CorridorSplitShape, points, CellLightBy(light ?? CorridorLight), sky)
    {
        private readonly List<Triangle> triangles = CorridorBoxes.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1)).ToList();
        private readonly ConcurrentDictionary<Vector4, float[]> cascades = cascades ?? new();

        public void At(Vector3 place, float[]? seenFaces = null)
        {
            Vector4[] field = configuration == Configuration.Module ? [new(Corner, Cell)] : SnappedEngineField(place);
            Field(place, field, configuration == Configuration.Module ? CorridorModuleCells.Value
                : field.SelectMany(f => cascades.GetOrAdd(f, k => FieldCascade(triangles, new(k.X, k.Y, k.Z), k.W))).ToArray());
            var (low, high) = configuration == Configuration.Module ? (Corner.X + Cell / 2, Corner.X + Size * Cell - Cell / 2) : (-60f, 60f);
            Seen(seenFaces ?? CorridorSeenFaces(MathF.Max(place.X - 16, low), MathF.Min(place.X + 16, high)));
        }
    }

    // Each corridor point's gathered light at each eye of a walk by the split store, kept over the
    // walk as an engine keeps it (SplitCorridor). The store runs warm frames at the first eye and
    // CorridorSplitFrames at each, and each point is gathered after an eye's last frame, with still
    // readings at the first eye, and at the last eye the probes standing in each cascade, the
    // finest asked for at its last frame and the rays a frame each takes at the mean, with the
    // most probes of each cascade refused at a frame past the first frames.
    private static (float[][] Walk, float[][] Still, int[] Standing, int[] Short, int Asked, float Rays, int[] Refused) CorridorSplitWalk(
        Configuration configuration,
        float[] eyes, int warm = CorridorSplitWarm, int stillReadings = CorridorSplitStill)
    {
        var store = new SplitCorridor(configuration, CorridorPoints);
        var (walk, still) = (new float[eyes.Length][], new List<float[]>());
        for (int e = 0; e < eyes.Length; e++)
        {
            store.At(new(eyes[e], 1.5f, 0));
            if (e == 0)
            {
                store.Frames(warm);
                for (int s = 0; s < stillReadings; s++)
                {
                    store.Frames(CorridorSplitFrames);
                    still.Add(store.Gather());
                }
            }
            store.Frames(CorridorSplitFrames);
            walk[e] = store.Gather();
        }
        var asked = store.Asked();
        return (walk, [.. still], store.Standing(), store.Short(), asked, store.Rays / (float)Math.Max(asked, 1), store.RefusedPast());
    }

    /// <summary>
    /// The corridor's fixed points on the split probes as the eye walks and the faces newly seen as
    /// it turns, a class of its own so xunit runs its tests beside the other tests of
    /// ProbeMergeTests, which it runs one after another, since each takes longer than most of them.
    /// </summary>
    public sealed class MovingEye(ITestOutputHelper output)
    {
        [CpuKernelFact]
        public void A_Corridors_Fixed_Point_Moves_Between_Steps_Of_The_Eye_On_The_Split_Probes_No_More_Than_They_Read()
        {
            // The split probes walked as the dense levels are, at both configurations. With the eye
            // held at the walk's first place the rays' noise alone moves a point between readings,
            // each way's light the mean of the rays it took over the warm frames. A point reads the
            // finest probes about it alone, on a grid fixed in the world and kept while points ask
            // for them, and through them the chain of the cascades above, so the probes it reads
            // and the light they hold stay as the eye walks, and at the module's configuration,
            // whose field holds still, a point moves between steps of the eye by about the rays'
            // noise. At an engine's configuration the field's cascades snap about the eye and the
            // rays' hits move with them, a probe's sight of a point is read from the rays it holds,
            // and the merge's march across the gap to each probe above passes a surface met near
            // the gap's start, which a coarser cascade of the field meets where a finer one does
            // not, so a point there moves between steps by about the rays' noise too. Where a finer
            // cascade of the field comes to hold a probe, its ways keep enough of the rays they
            // took through the coarser one (splitWakeKept) that no point steps past it there. The
            // test holds each at its reading, the step under the dense levels' 3.558 and 1.299, and
            // the merge's eight probes, each beside the one a probe's rays go to lending a way by
            // how near its share let through lies to that one's, keep the step while the ladder's
            // room under the lintel takes little of the light past the lintel's edge
            // (RC_LADDER=.github/LADDER.md dotnet test RadianceCascades.Tests --filter
            // FullyQualifiedName~The_Ladder). The whole walk runs where RC_LADDER is set, as in the
            // ladder's run, in 29 minutes on a desktop (RC_LADDER=.github/LADDER.md dotnet test
            // RadianceCascades.Tests --filter FullyQualifiedName~On_The_Split_Probes). Elsewhere,
            // as in the build's run, the walk warms 32 frames, reads 4 times with the eye still and
            // walks the first 2 units at an engine's configuration, in 605 seconds within the
            // suite's run on four of a desktop's cores (taskset -c 0,2,4,6 dotnet test
            // RadianceCascades.Tests), since the build's slowest system takes several times what a
            // desktop takes and an engine's field is built anew at each eye. The two configurations
            // run side by side, since each runs on about one thread and the build's systems have
            // four.
            var whole = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER"));
            var bounds = whole
                ? new[] { (Configuration.Engine, 0.012f, 0.008f, 0.016f, 0.009f), (Configuration.Module, 0.011f, 0.006f, 0.01f, 0.007f) }
                : new[] { (Configuration.Engine, 0.025f, 0.016f, 0.027f, 0.020f), (Configuration.Module, 0.015f, 0.010f, 0.025f, 0.017f) };
            var read = new (string Said, bool Holds)[bounds.Length];
            Parallel.For(0, bounds.Length, j =>
            {
                var (configuration, bound, partBound, stillBound, stillPartBound) = bounds[j];
                var eyes = CorridorEyes(configuration);
                var (walk, still, standing, shortOf, asked, rays, refused) = whole ? CorridorSplitWalk(configuration, eyes)
                    : CorridorSplitWalk(configuration, configuration == Configuration.Engine ? eyes[..CorridorShortEngineEyes] : eyes, CorridorShortWarm, CorridorShortStill);
                var (worst, part, worstStep, stepPart) = CorridorSwings(walk);
                var (_, _, stillStep, stillPart) = CorridorSwings(still);
                var said = $"{(whole ? "over the whole walk" : "over the short walk")} at {configuration}'s configuration a fixed point's light on the split probes moves over the walk {worst:0.000} of its mean "
                    + $"at worst and {part:0.000} at the 99th part, between steps {worstStep:0.000} at worst and {stepPart:0.000} at the 99th part, "
                    + $"with the eye still between readings {stillStep:0.000} at worst and {stillPart:0.000} at the 99th part, the store standing "
                    + $"{string.Join(", ", standing)} probes by cascade at the last eye, {string.Join(", ", shortOf)} asked for at its last frame with no "
                    + $"entry left in their pool, {asked} of the finest asked for and taking {rays:0.0} rays a frame each at the mean, in {CorridorSplitShape.Bytes / 1048576.0:0.0} MB, "
                    + $"at most {string.Join(", ", refused)} refused at a frame past the first {SplitFirstFrames}";
                read[j] = (said, worstStep < bound && stepPart < partBound && stillStep < stillBound && stillPart < stillPartBound && refused.All(r => r == 0));
            });
            foreach (var (said, _) in read)
                output.WriteLine(said);
            Assert.True(read.All(r => r.Holds), string.Join("; ", read.Where(r => !r.Holds).Select(r => r.Said)));
        }

        [CpuKernelFact]
        public void A_Surface_Turned_Into_View_On_The_Split_Probes_Settles_Within_Its_Probes_Fresh_Frames()
        {
            // The eye at the corridor's middle sees its faces toward -x for 32 frames and then
            // turns to see those toward +x, each face newly seen read at every frame after the turn
            // against its light in a store that saw both sides from its first frame, 160 frames on,
            // at both configurations. Read against the turned store's own light later on, a light
            // the turn itself left too bright or too dark would pass for the faces' own. Each point
            // whose finest probe is fresh sends 4 rays a frame for its first 16 frames
            // (SplitFreshFrames), so the faces come within a tenth of that light at the 95th part
            // within those frames, where at one ray a point from the turn on they are still past it
            // 24 frames on, and fewer of them read dark at the first frame, under a fifth of it.
            // The rays a frame are 4 a seen point while its probe is fresh and one after. The whole
            // test runs where RC_LADDER is set, as in the ladder's run (RC_LADDER=.github/LADDER.md
            // dotnet test RadianceCascades.Tests --filter
            // FullyQualifiedName~A_Surface_Turned_Into_View). Elsewhere, as in the build's run, the
            // eye sees the faces toward -x for 16 frames and the store that saw both sides runs 24
            // frames on. The stores that saw both sides take the most time by far and are read
            // once, so they run beside the ones that turn, which at each configuration share their
            // frames before the turn.
            var eye = new Vector3(0, 1.5f, 0);
            var faces = CorridorSeenFaces(0.5f, 8);
            var newly = Enumerable.Range(0, faces.Length / 8).Select(i =>
            {
                var n = new Vector3(faces[8 * i + 4], faces[8 * i + 5], faces[8 * i + 6]);
                return (new Vector3(faces[8 * i], faces[8 * i + 1], faces[8 * i + 2]) + n * 0.001f, n);
            }).ToArray();
            var (beforeFrames, steadyFrames) = string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER")) ? (16, 24) : (32, 160);
            var configurations = Enum.GetValues<Configuration>();
            var jobs = configurations.SelectMany(c => new[] { (Configuration: c, Fresh: true), (Configuration: c, Fresh: false) }).ToArray();
            var steadies = new float[configurations.Length][];
            var turned = new (List<float[]> Reads, List<int> Rays, int Seen)[jobs.Length];
            Parallel.For(0, 2 * configurations.Length, j =>
            {
                var (c, both) = (j / 2, j % 2 == 0);
                var store = new SplitCorridor(configurations[c], newly);
                store.At(eye, CorridorSeenFaces(-8, both ? 8 : 0));
                store.Frames(both ? beforeFrames + 24 + steadyFrames : beforeFrames);
                if (both)
                {
                    steadies[c] = store.Gather();
                    return;
                }
                store.At(eye, CorridorSeenFaces(0, 8));
                SplitRun[] runs = [store, new(store) { FreshFrames = 0 }];
                Parallel.For(0, runs.Length, r =>
                {
                    var run = runs[r];
                    var (reads, rays) = (new List<float[]>(), new List<int>());
                    for (int f = 0; f < 24; f++)
                    {
                        run.Frames(1);
                        rays.Add(run.Rays);
                        reads.Add(run.Gather());
                    }
                    turned[2 * c + r] = (reads, rays, run.SeenCount);
                });
            });
            var read = jobs.Select((_, j) =>
            {
                var ((reads, rays, seen), steady) = (turned[j], steadies[j / 2]);
                double[] Off(float[] light) => [.. Enumerable.Range(0, newly.Length)
                    .Select(i => Math.Abs(Math.Log(Math.Max(light[i], 1e-4) / Math.Max(steady[i], 1e-4)))).Order()];
                var offs = reads.Select(Off).ToArray();
                var settle = Enumerable.Range(0, offs.Length).Where(f => offs[f][(int)(0.95 * (newly.Length - 1))] < 0.105).Select(f => (int?)f + 1).FirstOrDefault();
                var dark = Enumerable.Range(0, newly.Length).Count(i => reads[0][i] < 0.2f * steady[i]);
                return (Settle: settle, Dark: dark, Means: (double[])[offs[0].Average(), offs[3].Average(), offs[15].Average()], Far: offs[15].Count(d => d >= 0.105), Seen: seen, FreshRays: rays[0], Rays: rays[^1]);
            }).ToArray();
            var said = string.Join("; ", jobs.Select((job, j) => $"at {job.Configuration}'s configuration {(job.Fresh ? "with fresh probes' points sending 4 rays" : "at one ray a point from the turn on")} "
                + $"{newly.Length} points newly seen come within a tenth of their light at the 95th part {(read[j].Settle is { } f ? $"at frame {f}" : "past frame 24")}, "
                + $"{read[j].Dark} under a fifth of it at the first frame, their mean distance {string.Join(", ", read[j].Means.Select(m => $"{m:0.000}"))} at frames 1, 4 and 16, "
                + $"{read[j].Far} past a tenth at frame 16, {read[j].FreshRays} rays at the first frame and {read[j].Rays} at the 24th for {read[j].Seen} points seen"));
            output.WriteLine(said);
            var held = Enumerable.Range(0, jobs.Length / 2).All(c =>
            {
                var (fresh, one) = (read[2 * c], read[2 * c + 1]);
                return fresh.Settle <= 16 && (one.Settle is null || one.Settle > fresh.Settle) && fresh.Dark < one.Dark
                    && fresh.FreshRays > 3.5f * fresh.Seen && fresh.Rays == fresh.Seen && one.FreshRays == one.Seen;
            });
            Assert.True(held, said);
        }
    }
}
