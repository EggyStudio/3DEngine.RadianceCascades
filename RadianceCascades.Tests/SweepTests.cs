using System.Globalization;
using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>The light swept through cascades of cells on the CPU (<c>rc_sweep.slang</c>).</summary>
public sealed class SweepTests(ITestOutputHelper output)
{
    // The volume's buffers over cascades of cells, swept as an engine sweeps them.
    internal sealed class Swept
    {
        public SweepShape Shape { get; }
        public uint[] Stops { get; }
        public uint[] Sent { get; }
        public uint[] Passed { get; }
        public uint[] Taken { get; }
        public uint[] Total { get; }
        public uint[] Moved { get; }

        // The light each cell's surface sends of its own and the share it reflects, two floats.
        public float[] Surfaces { get; }
        private readonly float[] setup, shared = new float[3 * (9 * 9 * 9 + 3 * 512)], corners;
        private float[] points = [0], lamps = [0];
        private readonly Dictionary<int, (float[] Cells, float[] Seconds)> moves = [];
        private float[] cells, seconds;
        private Action light = () => { };
        private uint turn, changed;

        // The turns in which every cascade has one.
        public int Round { get; init; } = 2;

        // The cascades the last sweep worked, and those a surface of which it asked for its light.
        public int[] Worked { get; private set; } = [];
        public int[] Asked { get; private set; } = [];

        public Swept(SweepShape shape, (float[] Cells, float[] Seconds)? field = null, Vector3[]? about = null, float finest = 0.25f)
        {
            (Shape, (cells, seconds)) = (shape, field ?? ([0], [0]));
            (Stops, Sent, Passed, Taken) = (new uint[shape.Cells], new uint[shape.Sent], new uint[shape.Passed], new uint[shape.Taken]);
            (Total, Moved, Surfaces) = (new uint[shape.Total], new uint[shape.Cascades], new float[2 * shape.Cells]);
            setup = new float[12 + 2 * shape.Cascades];
            (setup[1], setup[2], setup[3], setup[11]) = (shape.Size, shape.Cascades, shape.Ways, finest);
            corners = [.. Enumerable.Range(0, 9 * shape.Cascades).Select(i => about?[i / 9][i % 3] / Fine(i / 9) - shape.Size / 2 ?? -shape.Size / 2f)];
            for (int c = 0; field is not null && c < shape.Cascades; c++)
                ReadStops(c);
        }

        // The width of a cascade's cell.
        private float Fine(int cascade) => setup[11] * (1 << cascade);

        private void ReadStops(int cascade)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                (setup[0], setup[4]) = (pass, cascade);
                Run(Shape.Size, Shape.Size);
            }
        }

        // Has a cascade lie about another middle from its next turn on, over the field given there,
        // before the turn of the next coarser one, which comes first.
        public void Move(int cascade, Vector3 middle, (float[] Cells, float[] Seconds) field)
        {
            Assert.True(cascade == Shape.Cascades - 1 || (turn + (uint)cascade + 2) % (uint)Round == 0);
            for (int a = 0; a < 3; a++)
                corners[9 * cascade + a] = middle[a] / Fine(cascade) - Shape.Size / 2;
            moves[cascade] = field;
            Change();
        }

        // The middle of a cell counted from its cascade's corner, and where the cell is kept.
        public Vector3 MiddleOf(int cell) => (WorldCell(cell) + new Vector3(0.5f)) * Fine(cell / Cube);
        public int Stored(int cell)
        {
            var (at, n) = (WorldCell(cell), Shape.Size);
            return ((cell / Cube * n + ((int)at.Z & (n - 1))) * n + ((int)at.Y & (n - 1))) * n + ((int)at.X & (n - 1));
        }
        private int Cube => Shape.Size * Shape.Size * Shape.Size;
        private Vector3 WorldCell(int cell)
        {
            var (c, n) = (9 * (cell / Cube) + 6, Shape.Size);
            return new Vector3(corners[c] + cell % n, corners[c + 1] + cell / n % n, corners[c + 2] + cell / n / n % n);
        }

        private void Run(int groups, int deep) =>
            CpuKernel.Run("sweep_cpu.slang", ((uint)groups, (uint)groups, (uint)deep), setup, cells, seconds, Stops, Sent, Passed, Taken, shared, Total, Moved, Surfaces, corners, lamps, points);

        // Has the next turns work the whole volume, as an engine does where it changed the scene.
        public void Change() => changed = turn;

        // The next turns, a round for each set of the ways where no count is given, each the light
        // the surfaces send where the volume has a field, the sweep of it and what a pixel reads,
        // under the light given from past the -x face toward +x and along every other way from past
        // the edges. It returns the cascades it swept.
        public int Sweep(float toX, float others, int turns = 0)
        {
            (setup[9], setup[10]) = (toX, others);
            Array.Clear(setup, 12, 2 * Shape.Cascades);
            for (int end = turns > 0 ? turns : Round * Shape.Sets; end > 0; end--, turn++)
            {
                (setup[6], setup[7], setup[8]) = (turn, Round, changed);
                var worked = Enumerable.Range(0, Shape.Cascades).Where(c => (turn + (uint)c + 1) % (uint)Round == 0).ToArray();
                foreach (var c in worked.Where(moves.ContainsKey))
                {
                    var (at, field) = (c * Cube, moves[c]);
                    Array.Copy(field.Cells, 4 * at, cells, 4 * at, 4 * Cube);
                    Array.Copy(field.Seconds, 3 * at, seconds, 3 * at, 3 * Cube);
                    Array.Copy(corners, 9 * c, corners, 9 * c + 6, 3);
                    ReadStops(c);
                    light();
                    moves.Remove(c);
                }
                var deep = Shape.Deep(turn, Round);
                for (int wave = cells.Length > 1 ? -1 : 0; deep > 0 && wave <= Shape.Waves; wave++)
                {
                    (setup[0], setup[5]) = (wave < 0 ? 2 : wave < Shape.Waves ? 3 : 4, wave);
                    Run(Shape.Side, deep);
                }
                // A cascade's next turn finds its corner before where this one had it.
                foreach (var c in worked)
                    Array.Copy(corners, 9 * c, corners, 9 * c + 3, 3);
            }
            Worked = [.. Enumerable.Range(0, Shape.Cascades).Where(c => setup[12 + 2 * c] != 0)];
            Asked = [.. Enumerable.Range(0, Shape.Cascades).Where(c => setup[13 + 2 * c] != 0)];
            return Worked.Length;
        }

        // Sweeps every cascade under a sky of one light until all rest, 400 times at most, and
        // returns the sweeps it took.
        public int Settle(float sky = 0)
        {
            int sweeps = 0;
            while (sweeps < 400 && Sweep(sky, sky) > 0)
                sweeps++;
            return sweeps;
        }

        // Lights the surfaces by a lamp, each reflecting a share of the light on it.
        public void LightBy(Vector3 lamp, float share)
        {
            light = () =>
            {
                for (int i = 0; i < Shape.Cells; i++)
                    (Surfaces[2 * i], Surfaces[2 * i + 1]) = (share / MathF.PI / (0.1f + Vector3.DistanceSquared(MiddleOf(i), lamp)), share);
            };
            light();
            Change();
        }

        // Has the engine carry a lamp, the light it brings a place onto faces that look up the
        // three axes and down them given. A cell's sums are worked out at its middle and what the
        // surface by it takes at the surface's point.
        public void Carry(Func<Vector3, (Vector3 Over, Vector3 Under)> lamp)
        {
            (lamps, points) = (new float[2 * Shape.Total], new float[3 * Shape.Cells]);
            for (int c = 0; c < Shape.Cascades; c++)
            {
                (setup[0], setup[4]) = (6, c);
                Run(Shape.Size, Shape.Size);
            }
            Parallel.For(0, Shape.Cells, cell =>
            {
                foreach (var (at, place) in new[] { (6 * Stored(cell), MiddleOf(cell)), (Shape.Total + 6 * Stored(cell), new Vector3(points.AsSpan(3 * cell, 3))) })
                {
                    var (over, under) = lamp(place);
                    for (int a = 0; a < 3; a++)
                        (lamps[at + 2 * a], lamps[at + 2 * a + 1]) = (over[a], under[a]);
                }
            });
            Change();
        }

        // The red of the light a cell took toward an axis (takenOf).
        public float TakenAt(int cell, int axis, bool up) => Enumerable.Range(0, Shape.Sets).Sum(set =>
        {
            int at = 2 * (6 * (set * Shape.Cells + Stored(cell)) + 2 * axis + (up ? 1 : 0));
            return (Taken[at] & 0x7FFFF) * MathF.Pow(2, (int)(Taken[at + 1] >> 25) - 34);
        });

        // The red of the light onto faces at places as an eye at a place reads it, and the share of
        // it that was open (lightOnto), taken about the normal or about the way given.
        public (float Light, float Open)[] Onto(Vector3 eye, IReadOnlyList<(Vector3 Place, Vector3 Normal)> faces, Vector3? way = null)
        {
            points = [eye.X, eye.Y, eye.Z, .. faces.SelectMany(f => new[] { f.Place.X, f.Place.Y, f.Place.Z, f.Normal.X, f.Normal.Y, f.Normal.Z, (way ?? f.Normal).X, (way ?? f.Normal).Y, (way ?? f.Normal).Z, 0, 0 })];
            setup[0] = 5;
            CpuKernel.Run("sweep_cpu.slang", ((uint)faces.Count, 1, 1), setup, cells, seconds, Stops, Sent, Passed, Taken, shared, Total, Moved, Surfaces, corners, lamps, points);
            return [.. faces.Select((_, i) => (points[3 + 11 * i + 9], points[3 + 11 * i + 10]))];
        }

        // The red of the light onto the same faces about their normals and about the ways an eye's
        // view is mirrored along at them, both by one call (lightAlongBoth), whether each bit is
        // the one a call for each way gives, and how often the one call and a call for the normal
        // alone read the field.
        public (float Light, float Mirrored, bool Same, int Reads, int Alone)[] Along(Vector3 eye, IReadOnlyList<(Vector3 Place, Vector3 Normal)> faces)
        {
            points = [eye.X, eye.Y, eye.Z, .. faces.SelectMany(f =>
            {
                var mirrored = Vector3.Reflect(Vector3.Normalize(f.Place - eye), f.Normal);
                return new[] { f.Place, f.Normal, f.Normal, mirrored }.SelectMany(v => new[] { v.X, v.Y, v.Z }).Concat(new float[5]);
            })];
            setup[0] = 7;
            CpuKernel.Run("sweep_cpu.slang", ((uint)faces.Count, 1, 1), setup, cells, seconds, Stops, Sent, Passed, Taken, shared, Total, Moved, Surfaces, corners, lamps, points);
            return [.. points.Skip(3).Chunk(17).Select(p => (p[12], p[13], p[14] == 0, (int)p[15], (int)p[16]))];
        }

        // The red of the light a uint packs (lightOf).
        public static float Red(uint light) => (light & 511) * MathF.Pow(2, (int)(light >> 27) - 24);

        // Red light as such a uint (packLight).
        public static uint Packed(float red)
        {
            int e = red > 0 ? Math.Max((int)MathF.Ceiling(MathF.Log2(red / 511)) + 24, 0) : 0;
            return (uint)MathF.Round(red * MathF.Pow(2, 24 - e)) | (uint)e << 27;
        }

        // The light that leaves the coarsest cascade by all its faces along the set of the ways
        // last swept, over the light of a cell's face. A slice's light along a way passes to the
        // next slice but for the share of each cell at its far edges whose line leaves by the side,
        // and the last slice's all leaves.
        public double Leaving(int set)
        {
            var (n, side) = (Shape.Size, Shape.Side);
            double sum = 0;
            for (int way = 0; way < SweepShape.Set; way++)
            {
                var axis = way % 3;
                double[] reach = (Shape.Ways, set) switch
                {
                    (24, _) => [0.9082483, 0.2958759, 0.2958759],
                    (_, 0) => [0.9474, 0.1075, 0.3014],
                    (_, 1) => [0.9474, 0.3014, 0.1075],
                    (_, 2) => [0.72, 0.6277, 0.2959],
                    _ => [0.72, 0.2959, 0.6277],
                };
                double LightOf(int face, int[] place)
                {
                    int[] block = [.. place.Select(p => p / 8)];
                    int index = (((Shape.Cascades - 1) / 2 * side + block[2]) * side + block[1]) * side + block[0];
                    return Red(Passed[((index * SweepShape.Set + way) * 3 + face) * 64 + place[(face + 2) % 3] % 8 * 8 + place[(face + 1) % 3] % 8]);
                }
                for (int i = 0; i < n * n; i++)
                {
                    var last = new int[3];
                    (last[axis], last[(axis + 1) % 3], last[(axis + 2) % 3]) = (n - 1, i % n, i / n);
                    sum += reach[0] * LightOf(axis, last);
                }
                for (int u = 1; u <= 2; u++)
                    for (int slice = 0; slice < n - 1; slice++)
                        for (int p = 0; p < n; p++)
                        {
                            var edge = new int[3];
                            (edge[axis], edge[(axis + u) % 3], edge[(axis + 3 - u) % 3]) = (slice, n - 1, p);
                            // The cell at both far edges loses the share that leaves by both once.
                            var loses = reach[u] / reach[0] * (u == 2 && p == n - 1 ? 1 - reach[1] / reach[0] : 1);
                            sum += reach[0] * loses * LightOf((axis + u) % 3, edge);
                        }
            }
            return 4 * Math.PI / Shape.Ways * sum;
        }
    }

    // A volume takes 24 or 96 ways. The sweep would read any other count as some of the sets of the
    // 96, which hold an even light together and not apart.
    [Fact]
    public void A_Volume_Takes_24_Or_96_Ways_And_No_Other_Count()
    {
        foreach (var ways in new[] { 24, 96 })
            Assert.Equal(ways, new SweepShape(64, 4, ways).Ways);
        foreach (var ways in new[] { 0, 48, 72, 192 })
            Assert.Contains("24 or 96", Assert.Throws<ArgumentOutOfRangeException>(() => new SweepShape(64, 4, ways)).Message);
    }

    // An empty cascade of 64 cells a side lit from past one face alone, by a light of 1 along every
    // way through it, takes pi over each cell of the face, and as much leaves by its faces
    // together.
    [CpuKernelTheory]
    [InlineData(24)]
    [InlineData(96)]
    public void An_Empty_Box_Lit_From_One_Face_Lets_Out_The_Light_It_Takes_In(int ways)
    {
        var box = new Swept(new(64, 1, ways));
        double enters = Math.PI * 64 * 64, leaves = 0;
        for (int set = 0; set < box.Shape.Sets; set++)
        {
            box.Sweep(1, 0, box.Round);
            leaves += box.Leaving(set);
        }
        var said = FormattableString.Invariant($"{ways} ways: {enters:0.0} enters, {leaves:0.0} leaves, {leaves / enters - 1:+0.00000;-0.00000} apart, in {box.Shape.Bytes / 1048576.0:0.0} MB");
        output.WriteLine(said);
        Assert.True(Math.Abs(leaves / enters - 1) < 0.01, said);
    }

    // Two empty cascades under a light of 1 from every way hold it, each cell taking pi toward each
    // axis, in the finer one through the light it takes at its edge from the coarser, whether a
    // cascade is an even or an odd number of blocks a side or one block.
    [CpuKernelTheory]
    [InlineData(24, 32)]
    [InlineData(96, 32)]
    [InlineData(24, 16)]
    [InlineData(24, 8)]
    public void Cascades_Under_One_Light_Hold_It_In_Every_Cell(int ways, int size)
    {
        var sky = new Swept(new(size, 2, ways));
        sky.Sweep(1, 1);
        var taken = Enumerable.Range(0, 6 * sky.Shape.Cells).Select(i => sky.TakenAt(i / 6, i % 6 / 2, i % 2 == 1) / MathF.PI).ToArray();
        var said = FormattableString.Invariant($"{ways} ways: a cell takes {taken.Min():0.0000} to {taken.Max():0.0000} of pi toward an axis");
        output.WriteLine(said);
        Assert.True(taken.All(t => MathF.Abs(t - 1) < 0.0005f), said);
    }

    // A sheet with no thickness across a cascade lit from past one face, at five places between the
    // cells' middles and turned 20 and 45 degrees, passes none of the light to any cell past it.
    [CpuKernelTheory]
    [InlineData(24)]
    [InlineData(96)]
    public void A_Closed_Wall_One_Sheet_Thick_Passes_No_Light(int ways)
    {
        var said = new List<string>();
        var passes = 0;
        foreach (var (at, degrees) in new[] { (0f, 0f), (0.05f, 0f), (0.1f, 0f), (0.125f, 0f), (0.2f, 0f), (0.03f, 20f), (0.03f, 45f) })
        {
            var (sin, cos) = MathF.SinCos(degrees * MathF.PI / 180);
            Vector3 Turned(float y, float z) => new(at - y * sin, y * cos, z);
            var wall = new Swept(new(32, 1, ways),
                FieldReadTests.Built(FieldReadTests.Quad(Turned(-20, -20), Turned(20, -20), Turned(20, 20), Turned(-20, 20))));
            wall.Sweep(1, 0);
            var (lit, dark) = (0, 0);
            for (int cell = 0; cell < wall.Shape.Cells; cell++)
            {
                var middle = (new Vector3(cell % 32, cell / 32 % 32, cell / 1024) + new Vector3(0.5f - 16)) * 0.25f;
                var past = (middle.X - at) * cos + middle.Y * sin > 0;
                if (Enumerable.Range(0, 6).Any(a => wall.TakenAt(cell, a / 2, a % 2 == 1) > 0))
                    (lit, dark) = past ? (lit, dark + 1) : (lit + 1, dark);
            }
            passes += dark;
            said.Add(FormattableString.Invariant($"{ways} ways, a sheet at {at} turned {degrees}: {lit} cells before it lit and {dark} past it"));
        }
        output.WriteLine(string.Join("\n", said));
        Assert.True(passes == 0, string.Join("\n", said));
    }

    // A box of six sheets in two cascades lit from every side holds no light, at places between the
    // cells' middles and turned, its edges and corners passing none, whether it lies within the
    // finer cascade, whose sides are 4 out from the middle, or its faces lie by those sides, where
    // a step goes from the coarser cascade's cells to the finer's.
    [CpuKernelFact]
    public void A_Closed_Box_Of_Sheets_Holds_No_Light()
    {
        var said = new List<string>();
        var passes = 0;
        foreach (var (half, off, turn) in new (float, Vector3, Vector3)[]
        {
            (2, new(0.04f), default), (2, new(0.125f), default), (2, new(0.03f, 0.11f, 0.17f), new(0, 0, 45)), (2, new(0.2f, 0.07f, 0.13f), new(45, 35.264f, 0)),
            (2, new(0.03f, 0.11f, 0.17f), new(20, 35, 50)), (2, new(0.01f, 0.23f, 0.21f), new(76, 40, 83)), (2, new(0.04f, 0.24f, 0.24f), new(40, 12, 39)),
            (2, new(0.22f, 0.04f, 0.16f), new(42, 14, 6)), (2, new(0, 0.11f, 0), new(32, 50, 82)),
            (3.98f, new(0), default), (4.11f, new(0), default), (4.1f, new(0.1f, 0.05f, -0.07f), new(3, 5, 8)),
            (4.2f, new(0.02f, 0.11f, 0.07f), new(20, 35, 50)), (3.5f, new(0.13f, 0.02f, 0.09f), new(33, 12, 71)),
        })
        {
            var turned = Quaternion.CreateFromYawPitchRoll(turn.Y * MathF.PI / 180, turn.X * MathF.PI / 180, turn.Z * MathF.PI / 180);
            var box = new Swept(new(32, 2, 24), Boxed(half, off, turned, 2));
            box.Sweep(1, 1);
            var (dark, most, within, where) = (0, 0f, 0, default(Vector3));
            for (int cell = 0; cell < box.Shape.Cells; cell++)
            {
                var middle = Middle(cell % 32768) * (1 + cell / 32768);
                var at = Vector3.Transform(middle - off, Quaternion.Inverse(turned));
                if (MathF.Max(MathF.Abs(at.X), MathF.Max(MathF.Abs(at.Y), MathF.Abs(at.Z))) >= half)
                    continue;
                within++;
                var takes = Enumerable.Range(0, 6).Max(a => box.TakenAt(cell, a / 2, a % 2 == 1)) / MathF.PI;
                (most, where) = takes > most ? (takes, at) : (most, where);
                dark += takes > 0 ? 1 : 0;
            }
            passes += dark;
            said.Add(FormattableString.Invariant($"a box {half} from its middle off by {off} turned {turn}: {dark} of its {within} cells lit, the most at {most:0.00000} of the light about it, at {where:0.00}"));
        }
        output.WriteLine(string.Join("\n", said));
        Assert.True(passes == 0, string.Join("\n", said));
    }

    // A closed room of sheets 4 across whose faces reflect a share of the light and send the rest
    // of 1 of their own holds a light of 1, each cell in it taking pi toward each axis, once it
    // rests, with its faces between the cells' middles, through them, where the cells on either
    // side send for those the faces pass through, on the cells' borders and by them, where a cell
    // in an edge finds the field flat about it, and turned.
    [CpuKernelTheory]
    [InlineData(0.5f, -0.06f, 0, 0.005f)]
    [InlineData(0.5f, 0, 0, 0.005f)]
    [InlineData(0.5f, 0.02f, 0, 0.005f)]
    [InlineData(0.5f, 0.125f, 0, 0.005f)]
    [InlineData(0.5f, 0.03f, 1, 0.005f)]
    [InlineData(0.9f, -0.06f, 0, 0.015f)]
    [InlineData(0.5f, -0.06f, 0, 0.005f, 96)]
    public void A_Closed_Room_Whose_Faces_Hold_One_Light_Reads_It(float share, float off, float turned, float apart, int ways = 24)
    {
        var turn = Quaternion.CreateFromYawPitchRoll(turned * 0.61f, turned * 0.35f, turned * 0.87f);
        var room = new Swept(new(32, 1, ways), Room(off, turn));
        for (int i = 0; i < room.Shape.Cells; i++)
            (room.Surfaces[2 * i], room.Surfaces[2 * i + 1]) = (1 - share, share);
        var sweeps = room.Settle();
        var taken = Within(off, turn).SelectMany(cell => Enumerable.Range(0, 6).Select(a => room.TakenAt(cell, a / 2, a % 2 == 1) / MathF.PI)).ToArray();
        var said = FormattableString.Invariant($"reflecting {share}, off by {off}, turned {turned}: {taken.Min():0.0000} to {taken.Max():0.0000} of the light, at rest after {sweeps} sweeps");
        output.WriteLine(said);
        Assert.True(sweeps < 400 && taken.All(t => MathF.Abs(t - 1) < apart), said);
    }

    // A lamp put out leaves none of its own light in the air of a closed room once each set of the
    // ways had its turn, and under a 20th of what its faces hand on by the cascade's 8th turn.
    [CpuKernelTheory]
    [InlineData(24)]
    [InlineData(96)]
    public void A_Lamp_Put_Out_Leaves_None_Of_Its_Light_After_A_Round_Of_The_Sets_And_Little_By_The_8th_Turn(int ways)
    {
        const int Turns = 8;
        float[] Left(bool bounced)
        {
            var room = new Swept(new(32, 1, ways), Room(-0.06f, Quaternion.Identity));
            void Lamp(bool lit)
            {
                room.LightBy(new(1.2f, 1.2f, 0.4f), 0.5f);
                for (int i = 0; i < room.Shape.Cells; i++)
                    (room.Surfaces[2 * i], room.Surfaces[2 * i + 1]) = (lit ? room.Surfaces[2 * i] : 0, bounced ? 0.5f : 0);
            }
            float Drawn() => room.Total.Sum(Swept.Red);
            Lamp(true);
            room.Settle();
            var before = Drawn();
            Lamp(false);
            return [.. Enumerable.Range(0, Turns).Select(_ => { room.Sweep(0, 0, room.Round); return Drawn() / before; })];
        }
        var (own, bounced) = (Left(false), Left(true));
        var said = FormattableString.Invariant($"{ways} ways, left by turn: its own {string.Join(" ", own.Select(l => l.ToString("0.000", CultureInfo.InvariantCulture)))}, ")
            + $"with its bounces {string.Join(" ", bounced.Select(l => l.ToString("0.000", CultureInfo.InvariantCulture)))}";
        output.WriteLine(said);
        Assert.True(own[ways / SweepShape.Set - 1] == 0 && bounced[Turns - 1] < 0.05f, said);
    }

    // A room at rest under a lamp at one side is swept as the lamp crosses it, and once at rest
    // again holds the light a volume worked from nothing under the lamp's new place holds, whether
    // the lamp stepped across or crept in steps that each move its light by little. A room at rest
    // is not swept and asks no surface for its light. What a face's light is short of by the bound
    // its bounces carry on, so the more it reflects the farther apart the two may lie.
    [CpuKernelTheory]
    [InlineData(0.5f, 0.01f)]
    [InlineData(0.7f, 0.02f)]
    public void A_Room_At_Rest_Again_After_Its_Lamp_Moved_Holds_The_Light_Of_One_Worked_From_Nothing(float share, float apart)
    {
        const int Creep = 200;
        Vector3 from = new(-1.2f, 1.2f, 0.4f), to = new(1.2f, 1.2f, -0.4f);
        var rooms = Enumerable.Range(0, 3).Select(_ => new Swept(new(32, 1, 24), Room(-0.06f, Quaternion.Identity))).ToArray();
        rooms[0].LightBy(from, share);
        var first = rooms[0].Settle();
        var still = rooms[0].Sweep(0, 0) + rooms[0].Asked.Length;
        rooms[0].LightBy(to, share);
        var stepped = rooms[0].Settle();
        rooms[1].LightBy(from, share);
        rooms[1].Settle();
        for (int k = 1; k <= Creep; k++)
        {
            rooms[1].LightBy(Vector3.Lerp(from, to, k / (float)Creep), share);
            rooms[1].Sweep(0, 0);
        }
        var crept = rooms[1].Settle();
        rooms[2].LightBy(to, share);
        var anew = rooms[2].Settle();
        still += rooms.Sum(room => room.Sweep(0, 0) + room.Asked.Length);
        var cells = Within(-0.06f, Quaternion.Identity).ToArray();
        float Apart(Swept room) => cells.Max(cell => Enumerable.Range(0, 6).Max(a =>
            MathF.Abs(room.TakenAt(cell, a / 2, a % 2 == 1) / rooms[2].TakenAt(cell, a / 2, a % 2 == 1) - 1)));
        var (steppedApart, creptApart) = (Apart(rooms[0]), Apart(rooms[1]));
        var said = FormattableString.Invariant($"reflecting {share}, sweeps until at rest: {first} from nothing, {stepped} stepped, {crept} crept, {anew} from nothing in its place, {still} cascades swept or asked at rest, ")
            + FormattableString.Invariant($"apart from one worked from nothing by {steppedApart:0.0000} stepped and {creptApart:0.0000} crept");
        output.WriteLine(said);
        Assert.True(still == 0 && new[] { first, stepped, crept, anew }.All(s => s < 400) && steppedApart < apart && creptApart < apart, said);
    }

    // A sweep leaves the light its volume is under whatever the buffers held before it, and a
    // second one after a change of nothing leaves the same.
    [CpuKernelFact]
    public void A_Volume_Swept_From_Filled_Buffers_Holds_What_One_From_Empty_Buffers_Holds()
    {
        var (empty, filled) = (new Swept(new(16, 2, 24)), new Swept(new(16, 2, 24)));
        Array.Fill(filled.Passed, uint.MaxValue);
        Array.Fill(filled.Taken, uint.MaxValue);
        Array.Fill(filled.Total, uint.MaxValue);
        empty.Sweep(1, 0.3f);
        for (int sweep = 0; sweep < 2; sweep++)
        {
            filled.Change();
            filled.Sweep(1, 0.3f);
            var unlike = Enumerable.Range(0, filled.Taken.Length).Count(i => filled.Taken[i] != empty.Taken[i]);
            Assert.True(unlike == 0, $"after sweep {sweep + 1}, {unlike} of the {filled.Taken.Length} uints of the light taken differ from those of a volume swept from empty buffers");
        }
    }

    // Light goes from a cascade into the finer ones alone. Where four cascades at rest have the
    // light of a wall in the coarsest changed, it reaches the finest within four turns, a cascade a
    // turn from its own on, though no surface of the finer three sends other light, and along the
    // last of the ways a round for each further set of them later. They rest with the light of a
    // volume worked from nothing. Where two walls that light each other lie in
    // the finest, the coarser ones are swept for the change alone while the finest works on.
    [CpuKernelTheory]
    [InlineData(3, 2, 0, 24)]
    [InlineData(3, 2, 1, 24)]
    [InlineData(3, 4, 0, 24)]
    [InlineData(3, 4, 1, 24)]
    [InlineData(3, 2, 1, 96)]
    [InlineData(3, 4, 0, 96)]
    [InlineData(0, 2, 0, 24)]
    public void A_Change_Reaches_Every_Finer_Cascade_And_No_Coarser_One(int holds, int round, int before, int ways)
    {
        var walls = FieldReadTests.Built(new[] { -3.06f, 2.94f }.SelectMany(x => FieldReadTests.Quad(new(x, -20, -20), new(x, 20, -20), new(x, 20, 20), new(x, -20, 20))));
        const int Cells = 32 * 32 * 32;
        var (cells, seconds) = (new float[4 * 4 * Cells], new float[4 * 3 * Cells]);
        for (int i = 0; i < 4 * Cells; i++)
            cells[4 * i] = i / Cells == holds ? walls.Cells[4 * (i % Cells)] * (1 << holds) : 100;
        for (int i = 0; i < Cells; i++)
            Array.Copy(walls.Cells, 4 * i + 1, cells, 4 * (holds * Cells + i) + 1, 3);
        Array.Copy(walls.Seconds, 0, seconds, 3 * holds * Cells, 3 * Cells);
        void Light(Swept volume, float light)
        {
            for (int i = 0; i < volume.Shape.Cells; i++)
                (volume.Surfaces[2 * i], volume.Surfaces[2 * i + 1]) = (light, holds == 0 ? 0.5f : 0);
            volume.Change();
        }
        var (changed, anew) = (new Swept(new(32, 4, ways), (cells, seconds)) { Round = round }, new Swept(new(32, 4, ways), (cells, seconds)));
        Light(changed, 1);
        Light(anew, 3);
        var rest = changed.Settle() + anew.Settle();
        if (before > 0)
            changed.Sweep(0, 0, before);
        Light(changed, 3);
        var turns = new List<int[]>();
        while (turns.Count < 400 && (turns.Count < round || turns.TakeLast(round).Any(t => t.Length > 0)))
        {
            changed.Sweep(0, 0, 1);
            turns.Add(changed.Worked);
        }
        var apart = Enumerable.Range(0, 6 * changed.Shape.Cells).Max(i => MathF.Abs(changed.TakenAt(i / 6, i % 6 / 2, i % 2 == 1) - anew.TakenAt(i / 6, i % 6 / 2, i % 2 == 1)));
        var least = Enumerable.Range(0, Cells).Min(i => changed.TakenAt(i, 0, true));
        var times = Enumerable.Range(0, 4).Select(c => turns.Count(t => t.Contains(c))).ToArray();
        var said = FormattableString.Invariant($"walls in cascade {holds}, {ways} ways, a round of {round}, {before} turns before: at rest after {turns.Count} turns, the cascades swept in {string.Join(", ", times)} of them, {apart:0.0000} apart from one worked from nothing, the finest taking {least:0.0000} or more toward +x");
        output.WriteLine(said);
        // The coarsest has the round's first turn, and the last round works nothing.
        var reached = (round - before) % round + 4;
        Assert.True(rest < 400 && (holds == 3 ? least > 0 && apart == 0 && turns.Count == reached + round * changed.Shape.Sets : apart < 0.05f && times[0] > 3 && times[1..].All(t => t <= 2)), said);
    }

    // A room wider than the finest of four cascades, whose walls light each other through the light
    // each cascade takes at its edge, rests at the light of one whose turns work two cascades where
    // they work one. Four a frame are two turns of two.
    [CpuKernelFact]
    public void A_Volume_Rests_At_One_Light_However_Many_Cascades_A_Turn_Works()
    {
        var room = Boxed(5, new(0.06f), Quaternion.Identity, 4);
        var volumes = new[] { 2, 4 }.Select(round => new Swept(new(32, 4, 24), room) { Round = round }).ToArray();
        var rounds = new List<int>();
        foreach (var volume in volumes)
        {
            volume.LightBy(new(1.2f, 3.4f, -0.8f), 0.5f);
            rounds.Add(volume.Settle());
        }
        var light = volumes.Select(v => Enumerable.Range(0, 6 * v.Shape.Cells).Select(i => v.TakenAt(i / 6, i % 6 / 2, i % 2 == 1)).ToArray()).ToArray();
        var most = light[0].Max();
        var apart = light[0].Zip(light[1]).Where(l => l.First > 0.02f * most).Max(l => MathF.Abs(l.Second / l.First - 1));
        var said = FormattableString.Invariant($"at rest after {string.Join(" and ", rounds)} rounds, {apart:0.0000} apart");
        output.WriteLine(said);
        Assert.True(rounds.All(r => r < 400) && apart < 0.01f, said);
    }

    // Two walls in the finer of two cascades that reflect nine tenths of the light on them light
    // each other long after the coarser one, whose walls reflect none, came to rest under the same
    // lamp. At rest and worked whole once more the volume holds the same light to the bit, so along
    // each set of the ways the finer one took at its edge what the coarser one carried along that
    // set. A pixel reads the light of the four sets to within the half step it is rounded by.
    [CpuKernelFact]
    public void A_Cascade_Takes_The_Light_Of_Its_Own_Ways_From_One_At_Rest()
    {
        var walls = FieldReadTests.Built(new[] { -0.56f, 0.44f }.SelectMany(x => FieldReadTests.Quad(new(x, -20, -20), new(x, 20, -20), new(x, 20, 20), new(x, -20, 20))));
        var room = Boxed(5, new(0.06f), Quaternion.Identity, 2);
        walls.Cells.CopyTo(room.Cells, 0);
        walls.Seconds.CopyTo(room.Seconds, 0);
        var volume = new Swept(new(32, 2, 96), room);
        volume.LightBy(new(1.2f, 3.4f, -0.8f), 0.9f);
        for (int i = volume.Shape.Cells / 2; i < volume.Shape.Cells; i++)
            volume.Surfaces[2 * i + 1] = 0;
        var (rounds, coarser) = (0, 0);
        while (rounds < 400 && volume.Sweep(0, 0) > 0)
            (rounds, coarser) = (rounds + 1, volume.Worked.Contains(1) ? rounds + 1 : coarser);
        var held = volume.Taken.ToArray();
        volume.Change();
        volume.Sweep(0, 0);
        var other = held.Zip(volume.Taken).Count(l => l.First != l.Second);
        var light = Enumerable.Range(0, volume.Shape.Total).Select(i => volume.TakenAt(i / 6, i % 6 / 2, i % 2 == 1)).ToArray();
        var most = light.Max();
        var rounded = light.Select((l, i) => l > 0.001f * most ? MathF.Abs(Swept.Red(volume.Total[6 * volume.Stored(i / 6) + i % 6]) / l - 1) : 0).Max();
        var said = FormattableString.Invariant($"the coarser at rest after {coarser} rounds of each set and the finer after {rounds}, {other} uints other once worked again, a pixel's light {rounded:0.00000} from the sets'");
        output.WriteLine(said);
        Assert.True(rounds < 400 && coarser < rounds - 1 && other == 0 && rounded < 1 / 511f, said);
    }

    // Two wide walls four cells apart that reflect nine tenths of the light on them light mostly
    // each other. Under a lamp moved four times between them and then left, from each of a set of
    // starts, they come to rest.
    [CpuKernelFact]
    public void Two_Facing_Walls_Come_To_Rest_Wherever_A_Lamp_Between_Them_Came_From()
    {
        var walls = FieldReadTests.Built(new[] { -0.56f, 0.44f }.SelectMany(x => FieldReadTests.Quad(new(x, -20, -20), new(x, 20, -20), new(x, 20, 20), new(x, -20, 20))));
        var random = new Random(5);
        var starts = new List<int>();
        for (int start = 0; start < 8; start++)
        {
            var between = new Swept(new(32, 1, 24), walls);
            for (int move = 0; move < 4; move++)
            {
                between.LightBy(new(random.NextSingle() * 0.6f - 0.36f, random.NextSingle() * 4 - 2, random.NextSingle() * 4 - 2), 0.9f);
                for (int frame = 0; frame < 3; frame++)
                    between.Sweep(0, 0);
            }
            starts.Add(between.Settle());
        }
        var said = "sweeps until at rest: " + string.Join(", ", starts);
        output.WriteLine(said);
        Assert.True(starts.All(s => s < 400), said);
    }

    // A volume whose cascades followed an eye by 16 cells of the finer one along each axis and
    // back, through a room wider than it, holds once at rest the light that one worked from nothing
    // where they lie holds. In the turns before that the cells that came in hold the light of the
    // coarser cascade's, and those that stayed what they held.
    [CpuKernelTheory]
    [InlineData(24, 2)]
    [InlineData(96, 4)]
    public void A_Volume_That_Followed_The_Eye_Holds_The_Light_Of_One_Worked_From_Nothing_In_Its_Place(int ways, int round)
    {
        // The room lies within the coarser cascade in every place the eye takes it to.
        Vector3 lamp = new(1.2f, 1.2f, 0.4f), room = new(1.94f, 1.94f, 1.44f), eye = default;
        (float[], float[]) About(Vector3 at) => Boxed(5, room - at, Quaternion.Identity, 2);
        Swept From(Vector3 at)
        {
            var volume = new Swept(new(32, 2, ways), About(at), [at, at]) { Round = round };
            volume.LightBy(lamp, 0.5f);
            return volume;
        }
        float[] Drawn(Swept volume) => [.. Enumerable.Range(0, 6 * 32768).Select(i => Swept.Red(volume.Total[6 * volume.Stored(i / 6) + i % 6]))];
        var walked = From(eye);
        walked.Settle();
        var (said, rest, came, stayed) = (new List<string>(), 0f, 0f, 0f);
        foreach (var step in new[] { Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, -Vector3.UnitX, -Vector3.UnitY, -Vector3.UnitZ })
        {
            eye += 4 * step;
            // A round of 4 comes to the coarser cascade's turn after two that work none.
            if (round > 2)
                walked.Sweep(0, 0, round - 2);
            for (int c = 0; c < 2; c++)
                walked.Move(c, eye, About(eye));
            walked.Sweep(0, 0, 2);
            var first = Drawn(walked);
            var sweeps = walked.Settle();
            var anew = From(eye);
            anew.Settle();
            var (now, wanted) = (Drawn(walked), Drawn(anew));
            var most = wanted.Max();
            double[] sums = new double[4];
            for (int i = 0; i < now.Length; i++)
            {
                if (wanted[i] < 0.02f * most)
                    continue;
                rest = MathF.Max(rest, MathF.Abs(now[i] / wanted[i] - 1));
                // A cell that came in lies in the half the eye moved into.
                var into = Vector3.Dot(walked.MiddleOf(i / 6) - eye, step) > 0 ? 0 : 2;
                sums[into] += MathF.Abs(first[i] - wanted[i]);
                sums[into + 1] += wanted[i];
            }
            (came, stayed) = (MathF.Max(came, (float)(sums[0] / sums[1])), MathF.Max(stayed, (float)(sums[2] / sums[3])));
            said.Add(FormattableString.Invariant($"by {step}: {sweeps} sweeps, came {sums[0] / sums[1]:0.000} stayed {sums[2] / sums[3]:0.000}, at rest {rest:0.0000}"));
        }
        output.WriteLine($"{ways} ways, a round of {round}: " + string.Join("\n", said));
        Assert.True(rest < 0.02f && came < 0.2f && stayed < 0.1f, string.Join("\n", said));
    }

    // An eye that jumps farther than the coarsest cascade is wide, out of a lit room into a dark
    // one, finds no light of the room it left there once each cascade had its turn.
    [CpuKernelFact]
    public void An_Eye_That_Jumps_Past_The_Volume_Takes_None_Of_Its_Light_Along()
    {
        var room = Boxed(5, new(0.06f), Quaternion.Identity, 2);
        var volume = new Swept(new(32, 2, 96), room, [default, default]);
        volume.LightBy(new(1.2f, 1.2f, 0.4f), 0.5f);
        volume.Settle();
        var lit = volume.Total.Max(Swept.Red);
        volume.LightBy(default, 0);
        for (int c = 0; c < 2; c++)
            volume.Move(c, new(40, 0, 0), room);
        volume.Sweep(0, 0, 2);
        var seen = volume.Total.Max(Swept.Red);
        Assert.True(lit > 0 && seen == 0, $"{seen} of the room's {lit}");
    }

    // A pixel reads the one light of a closed room anywhere on its faces, half of the places by an
    // edge of two walls, wherever the room lies among the cells and however it is turned. The cell
    // out along a face's normal lies in or behind the second wall there, and a read lifted along
    // the normal alone would leave a dark band along every edge. A wall with no thickness gives the
    // field no side, so a few places by its edges read the light behind it, and a later change is
    // held to that few.
    [CpuKernelTheory]
    [InlineData(0.03f, 0, true)]
    [InlineData(0.1f, 0.4f, true)]
    [InlineData(0.03f, 0, false)]
    [InlineData(0.125f, 0, false)]
    [InlineData(0.03f, 1, false)]
    public void The_Light_On_A_Closed_Rooms_Faces_Reads_Whole_To_Their_Edges(float off, float turned, bool solid)
    {
        var (turn, random) = (Quaternion.CreateFromYawPitchRoll(turned * 0.61f, turned * 0.35f, turned * 0.87f), new Random(5));
        var room = new Swept(new(32, 2, 24), Boxed(2, new(off), turn, 2, solid));
        for (int i = 0; i < room.Shape.Cells; i++)
            (room.Surfaces[2 * i], room.Surfaces[2 * i + 1]) = (0.5f, 0.5f);
        room.Settle();
        var faces = Enumerable.Range(0, 8000).Select(i =>
        {
            var (axis, sign) = (random.Next(3), random.Next(2) * 2 - 1);
            Vector3 at = new(random.NextSingle() * 4 - 2, random.NextSingle() * 4 - 2, random.NextSingle() * 4 - 2), normal = default;
            if (i % 2 == 1)
                at[(axis + 1) % 3] = MathF.CopySign(2 - 0.1f * random.NextSingle(), at[(axis + 1) % 3]);
            (at[axis], normal[axis]) = (2 * sign, -sign);
            return (new Vector3(off) + Vector3.Transform(at, turn), Vector3.Transform(normal, turn));
        }).ToArray();
        var seen = room.Onto(new(off), faces);
        double Share(int edge, Func<(float Light, float Open), bool> of) => seen.Where((_, i) => i % 2 == edge).Average(p => of(p) ? 1.0 : 0);
        bool Astray((float Light, float Open) p) => MathF.Abs(p.Light / MathF.PI - 1) > 0.02f;
        var said = FormattableString.Invariant($"anywhere {Share(0, p => p.Open == 0):P2} shut and {Share(0, Astray):P2} off the room's light, by the edges {Share(1, p => p.Open == 0):P2} and {Share(1, Astray):P2}");
        output.WriteLine(said);
        Assert.True(Share(0, Astray) <= (solid ? 0 : 0.005) && Share(1, Astray) <= (solid ? 0 : 0.045), said);
    }

    // In a room lit by a lamp the light changes little between places a 16th of a cell apart along
    // a wall, by its edges as in its middle where the walls lie in line with the cells, wherever
    // among them, and a cell from the edges on where they are turned. Were the light read at the
    // point that picks the cell seeing the others, it would step along whole lines by an edge, and
    // carried on to the face out of one group of eight cells it would step on a turned wall.
    [CpuKernelTheory]
    [InlineData(0, 0, 0.012f)]
    [InlineData(0.17f, 0, 0.012f)]
    [InlineData(0.1f, 0.4f, 0.02f)]
    [InlineData(0.03f, 1, 0.02f)]
    public void The_Light_Along_A_Wall_Takes_No_Step(float off, float turned, float bound)
    {
        const int Along = 256;
        var turn = Quaternion.CreateFromYawPitchRoll(turned * 0.61f, turned * 0.35f, turned * 0.87f);
        var room = new Swept(new(32, 2, 24), Boxed(2, new(off), turn, 2, true));
        room.LightBy(new Vector3(off) + Vector3.Transform(new(0.9f, 0.5f, -0.7f), turn), 0.5f);
        room.Settle();
        var faces = Enumerable.Range(0, 6 * 2 * 15 * Along).Select(i =>
        {
            var (face, to, line, k) = (i / Along / 30, i / Along / 15 % 2, i / Along % 15, i % Along);
            Vector3 at = default, normal = default;
            (at[face / 2], normal[face / 2]) = (2 * (face % 2 * 2 - 1), 1 - face % 2 * 2);
            (at[(face / 2 + 1 + to) % 3], at[(face / 2 + 2 - to) % 3]) = ((k + 0.5f) / 64 - 2, 0.25f * (line - 7));
            return (new Vector3(off) + Vector3.Transform(at, turn), Vector3.Transform(normal, turn));
        }).ToArray();
        var seen = room.Onto(new(off), faces);
        var mean = seen.Average(p => p.Light);
        var edge = turned == 0 ? 0 : 16;
        var most = Enumerable.Range(0, seen.Length).Where(i => i % Along >= edge && i % Along < Along - 1 - edge)
            .Max(i => MathF.Abs(seen[i + 1].Light - seen[i].Light) / mean);
        output.WriteLine($"the most is {most:0.0000} of the mean");
        Assert.True(most < bound && seen.All(p => p.Open == 1), $"{most} of the mean, {seen.Min(p => p.Open)} open");
    }

    // The light of a small bright thing falls fast toward a wall a few cells behind it, and a
    // straight line through two reads of it ends at no light on a turned wall. Every cell here
    // holds the light a point sends to each of its sides, and the wall's light is read against the
    // light the point sends it at the place itself, so what is off is the read alone.
    [CpuKernelTheory]
    [InlineData(0.17f, 0)]
    [InlineData(0.1f, 0.4f)]
    [InlineData(0.03f, 1)]
    public void A_Small_Source_Near_A_Wall_Leaves_No_Place_On_It_Dark(float off, float turned)
    {
        const int Along = 128;
        var turn = Quaternion.CreateFromYawPitchRoll(turned * 0.61f, turned * 0.35f, turned * 0.87f);
        Vector3 At(float x, float y, float z) => new Vector3(off) + Vector3.Transform(new(x, y, z), turn);
        var (room, source, normal) = (new Swept(new(32, 2, 24), Boxed(2, new(off), turn, 2, true)), At(-1, 0.11f, -0.07f), Vector3.Transform(Vector3.UnitX, turn));
        float Onto(Vector3 place, int axis, bool down) =>
            MathF.Max((source - place)[axis] * (down ? -1 : 1), 0) / MathF.Pow(Vector3.Distance(source, place), 3);
        for (int i = 0; i < 6 * 32 * 32 * 32; i++)
            room.Total[6 * room.Stored(i / 6) + i % 6] = Swept.Packed(Onto(room.MiddleOf(i / 6), i % 6 / 2, i % 2 == 1));
        var places = Enumerable.Range(0, Along * Along).Select(i => At(-2, 0.11f + (i % Along - 63.5f) / 64, -0.07f + (i / Along - 63.5f) / 64)).ToArray();
        var seen = room.Onto(At(-1.5f, 0, 0), [.. places.Select(p => (p, normal))]);
        var right = places.Select(p => Vector3.Dot(source - p, normal) / MathF.Pow(Vector3.Distance(source, p), 3)).ToArray();
        var least = seen.Select((s, i) => s.Light / right[i]).Min();
        var step = Enumerable.Range(0, seen.Length).Max(i => new[] { i % Along < Along - 1 ? i + 1 : i, i + Along < seen.Length ? i + Along : i }
            .Max(j => MathF.Abs(seen[j].Light - seen[i].Light) / right[i]));
        output.WriteLine($"{least:0.000} of the light there at the least, and a step of {step:0.000} at the most");
        Assert.True(least > 0.75f && step < 0.12f && seen.All(p => p.Open == 1), $"{least} of the light there, a step of {step}");
    }

    // A lamp an engine carries, a cube of light 1 of the half width given, and whether something
    // stands between two places.
    private sealed record Lamp(Vector3 Middle, float Half, Func<Vector3, Vector3, bool> Shut)
    {
        // Its light at a place onto faces that look up the three axes and down them, as an engine
        // works it out, each of its faces a disc as wide and its shadow that of its middle.
        public (Vector3 Over, Vector3 Under) Onto(Vector3 place)
        {
            var (over, under, area) = (Vector3.Zero, Vector3.Zero, 4 * Half * Half);
            for (int a = 0; a < 3 && !Shut(place, Middle); a++)
            {
                var from = Middle - place;
                var side = -MathF.Sign(from[a]);
                from[a] += side * Half;
                var light = area * MathF.Max(-side * from[a], 0) / (from.LengthSquared() + area / MathF.PI) / from.LengthSquared() * from;
                (over, under) = (over + Vector3.Max(light, default), under + Vector3.Max(-light, default));
            }
            return (over, under);
        }

        // Its light on a face at a place, from every part of it the place sees, or from all of it.
        public float On(Vector3 place, Vector3 normal, bool all = false)
        {
            const int Across = 8;
            var light = 0f;
            for (int i = 0; i < 6 * Across * Across; i++)
            {
                var (a, side) = (i % 3, i / 3 % 2 * 2 - 1);
                Vector3 at = Middle, facing = default;
                (at[a], facing[a]) = (at[a] + side * Half, side);
                at[(a + 1) % 3] += Half * ((i / 6 % Across * 2 + 1f) / Across - 1);
                at[(a + 2) % 3] += Half * ((i / 6 / Across * 2 + 1f) / Across - 1);
                var to = at - place;
                var (off, onto) = (Vector3.Dot(-to, facing), Vector3.Dot(to, normal));
                if (off > 0 && onto > 0 && (all || !Shut(place, at)))
                    light += off * onto / (to.LengthSquared() * to.LengthSquared()) * 4 * Half * Half / (Across * Across);
            }
            return light;
        }
    }

    // A turn that takes x halfway between so many axes.
    private static Quaternion Between(int axes) => axes == 1 ? Quaternion.Identity
        : Quaternion.CreateFromAxisAngle(Vector3.UnitZ, MathF.PI / 4) * Quaternion.CreateFromAxisAngle(Vector3.UnitY, axes == 2 ? 0 : -MathF.Asin(1 / MathF.Sqrt(3)));

    // A wall 8 cells from a small lamp whose light an engine adds to the sums takes that light
    // whichever way it faces and wherever it lies among the cells, with no step where it lies an
    // eighth of a cell farther on, and sends on the share it reflects.
    [CpuKernelTheory]
    [InlineData(1, 0.95f, 1.4f, 0.1f)]
    [InlineData(2, 0.84f, 1.08f, 0.16f)]
    [InlineData(3, 0.72f, 1f, 0.11f)]
    public void A_Small_Lamps_Light_Comes_Onto_A_Wall_Whichever_Way_It_Faces(int axes, float least, float most, float bound)
    {
        const int Along = 33;
        var (turn, reads, sent) = (Between(axes), new List<float[]>(), new List<float>());
        var normal = Vector3.Transform(Vector3.UnitX, turn);
        for (int k = 0; k < 8; k++)
        {
            var off = k / 32f * normal;
            Vector3 At(float x, float y, float z) => off + Vector3.Transform(new(x, y, z), turn);
            var room = new Swept(new(32, 2, 24), Boxed(1.9f, off, turn, 2, true));
            var lamp = new Lamp(At(0.1f, 0.05f, -0.03f), 0.125f, (_, _) => false);
            var wall = Enumerable.Range(0, room.Shape.Cells / 2).Where(i => Vector3.Dot(room.MiddleOf(i) - At(-1.9f, 0, 0), normal) is > 0 and < 0.3125f).ToArray();
            foreach (var i in wall)
                room.Surfaces[2 * i + 1] = 0.5f;
            room.Carry(lamp.Onto);
            room.Settle();
            var places = Enumerable.Range(0, Along * Along).Select(i => At(-1.9f, (i % Along - 16) / 16f, (i / Along - 16) / 16f)).ToArray();
            var seen = room.Onto(At(-1.5f, 0, 0), [.. places.Select(p => (p, normal))]);
            reads.Add([.. seen.Select((s, i) => s.Light / lamp.On(places[i], normal))]);
            // The wall sends its share of the light that comes onto the wall itself.
            Vector3 On(Vector3 p) => p - Vector3.Dot(p - At(-1.9f, 0, 0), normal) * normal;
            sent.AddRange(wall.Where(i => Vector3.Distance(room.MiddleOf(i), At(-1.9f, 0, 0)) < 1 && Swept.Red(room.Sent[room.Stored(i)]) > 0)
                .Select(i => Swept.Red(room.Sent[room.Stored(i)]) * MathF.PI / 0.5f / lamp.On(On(room.MiddleOf(i)), normal)));
        }
        var step = Enumerable.Range(0, 7).Max(k => reads[k].Zip(reads[k + 1], (a, b) => MathF.Abs(a - b)).Max());
        output.WriteLine($"{reads.Min(r => r.Min()):0.000} to {reads.Max(r => r.Max()):0.000} of the lamp's light, {reads.Min(r => r.Average()):0.000} to {reads.Max(r => r.Average()):0.000} on the mean of a placing, and a step of {step:0.000} at the most, sent {sent.Min():0.000} to {sent.Max():0.000}");
        Assert.True(sent.Count > 0 && sent.Min() > 0.9f && sent.Max() < 1.15f, $"the wall sends {sent.Min()} to {sent.Max()} of its share");
        Assert.True(reads.All(r => r.Min() > least && r.Max() < most) && step < bound, $"{reads.Min(r => r.Min())} to {reads.Max(r => r.Max())} of the lamp's light, a step of {step}");
    }

    // The shadow a board throws from such a lamp onto a wall 11 cells off ends near where it does,
    // counted where half the lamp's light comes, whether the lamp stands straight before the wall
    // or to its side. A cell past the edge none of the light is read.
    [CpuKernelTheory]
    [InlineData(1, false, 0.6f, 1.25f)]
    [InlineData(2, false, 0.6f, 1.1f)]
    [InlineData(1, true, 0.55f, 1.55f)]
    [InlineData(2, true, 1.25f, 1.65f)]
    public void The_Shadow_Of_A_Small_Lamp_Ends_Where_It_Falls(int axes, bool aslant, float bound, float most)
    {
        const int Along = 192, Lines = 5;
        var (turn, board, edge, said) = (Between(axes), aslant ? -1 : -0.5f, aslant ? 0.3f : 0.1f, "");
        var normal = Vector3.Transform(Vector3.UnitX, turn);
        for (int k = 0; k < 4; k++)
        {
            var off = k / 16f * new Vector3(1, 1, 0);
            Vector3 At(float x, float y, float z) => off + Vector3.Transform(new(x, y, z), turn);
            bool Shut(Vector3 a, Vector3 b)
            {
                var (from, to) = (Vector3.Transform(a - off, Quaternion.Inverse(turn)), Vector3.Transform(b - off, Quaternion.Inverse(turn)));
                var t = (board - from.X) / (to.X - from.X);
                return t > 0 && t < 1 && (from + t * (to - from)).Y < edge;
            }
            var room = new Swept(new(32, 2, 24), Cascaded(2, scale => Faces(1.9f * scale, off * scale, turn, true)
                .Concat(FieldReadTests.Quad(scale * At(board, -1.9f, -1.9f), scale * At(board, edge, -1.9f), scale * At(board, edge, 1.9f), scale * At(board, -1.9f, 1.9f)))));
            var lamp = new Lamp(aslant ? At(0.5f, 1.5f, 0) : At(0.9f, 0, 0), 0.125f, Shut);
            room.Carry(lamp.Onto);
            room.Settle();
            var places = Enumerable.Range(0, Lines * Along).Select(i => At(-1.9f, (i % Along - 95.5f) / 64, (i / Along - 2) * 0.27f)).ToArray();
            var read = room.Onto(At(-1.5f, 0, 0), [.. places.Select(p => (p, normal))]).Select((s, i) => s.Light / lamp.On(places[i], normal, true)).ToArray();
            var right = places.Select(p => lamp.On(p, normal) / lamp.On(p, normal, true)).ToArray();
            // Where along a line the light first comes to a share of the lamp's, in cells.
            float Comes(float[] of, int line, float share) => (Array.FindIndex(of, line * Along, Along, l => l >= share) - line * Along - 96) / 16f;
            var ends = Enumerable.Range(0, Lines).Select(line => Comes(read, line, 0.5f) - Comes(right, line, 0.5f)).ToArray();
            var dark = Enumerable.Range(0, read.Length).Where(i => (i % Along - 95.5f) / 16 < Comes(right, i / Along, 0.1f) - 1).Max(i => read[i]);
            var line = $"the shadow ends {ends.Min():0.00} to {ends.Max():0.00} cells off, {dark:0.000} of the light a cell past it and {read.Max():0.00} of it at the most";
            output.WriteLine(line);
            if (ends.Any(e => MathF.Abs(e) > bound) || dark > 0.005f || read.Max() > most)
                said += line + "\n";
        }
        Assert.True(said == "", said);
    }

    // A wall tilted halfway between two axes under half a sky of one light, whose sums hold the
    // part of that sky the wall does not hide, reads the light of it on its normal. It keeps
    // most of it where as much light crosses the cells before it from behind, as by the edge of a
    // turned box.
    [CpuKernelTheory]
    [InlineData(0f, 0.9f)]
    [InlineData(1f, 0.75f)]
    public void A_Tilted_Wall_Under_An_Even_Sky_Reads_Its_Light(float behind, float least)
    {
        const int Ways = 200000;
        var (turn, right, over, under) = (Between(2), 0f, Vector3.Zero, Vector3.Zero);
        var normal = Vector3.Transform(Vector3.UnitX, turn);
        for (int i = 0; i < Ways; i++)
        {
            var (y, about) = ((i + 0.5f) / Ways, i * 2.39996323f);
            var way = new Vector3(MathF.Sqrt(1 - y * y) * MathF.Cos(about), y, MathF.Sqrt(1 - y * y) * MathF.Sin(about));
            if (Vector3.Dot(way, normal) is var onto && onto > 0)
                (right, over, under) = (right + onto, over + Vector3.Max(way, default), under + Vector3.Max(-way, default));
        }
        under += behind * right * MathF.Sqrt(2) * Vector3.UnitX;
        var room = new Swept(new(32, 2, 24), Boxed(1.9f, default, turn, 2, true));
        room.Carry(_ => (over / Ways, under / Ways));
        room.Settle();
        var seen = room.Onto(default, [(Vector3.Transform(new Vector3(-1.9f, 0.1f, 0.1f), turn), normal)])[0].Light / right * Ways;
        output.WriteLine($"{seen:0.000} of the sky's light");
        Assert.InRange(seen, least, 1.1f);
    }

    // In a room of 10 by 10 by 6 cells about a box every place takes light where the walls are a
    // cell thick, and none takes it from outside. With thinner walls some take none and fewer take
    // light from outside, the limit README gives for such walls.
    [CpuKernelTheory]
    [InlineData(1f, 0f, 0f)]
    [InlineData(0.6f, 0.017f, 0.003f)]
    [InlineData(0.2f, 0.26f, 0.022f)]
    public void Walls_A_Cell_Thick_Leave_No_Place_Of_A_Room_Without_Light(float thick, float dark, float outside)
    {
        const float Cell = 0.25f, Off = 0.002f;
        const int Across = 32 * 32 * 32;
        Vector3 At(float x, float y, float z) => Cell * (new Vector3(x, y, z) + new Vector3(0.5f, 0, 0.75f));
        var w = 5 + thick;
        (Vector3 Low, Vector3 High)[] boxes = [
            (At(-w, -3 - thick, -w), At(w, -3, w)), (At(-w, 3, -w), At(w, 3 + thick, w)),
            (At(-w, -3, -w), At(-5, 3, w)), (At(5, -3, -w), At(w, 3, w)),
            (At(-5, -3, -w), At(5, 3, -5)), (At(-5, -3, 5), At(5, 3, w)), (At(-1.7f, -3, -1.7f), At(1.7f, 0.4f, 1.7f))];
        var field = Cascaded(2, scale => boxes.SelectMany(b => Outsides(b.Low * scale, b.High * scale)));
        for (int c = 0; c < 2; c++)
        {
            var pinched = new float[Across];
            CpuKernel.Run("pinch_cpu.slang", (8, 8, 8), Enumerable.Range(0, Across).Select(i => field.Cells[4 * (c * Across + i)] / (1 << c)).ToArray(), pinched);
            for (int i = 0; i < Across; i++)
                field.Cells[4 * (c * Across + i)] = pinched[i] * (1 << c);
        }
        var scene = new Swept(new(32, 2, 24), field);
        for (int i = 0; i < 6 * scene.Shape.Cells; i++)
            scene.Total[6 * scene.Stored(i / 6) + i % 6] = Swept.Packed(Vector3.Clamp(scene.MiddleOf(i / 6), At(-5, -3, -5), At(5, 3, 5)) != scene.MiddleOf(i / 6) ? 1 : 0);
        var places = new List<(Vector3, Vector3)>();
        for (int i = 0; i < 6400; i++)
        {
            var (x, z) = ((i % 80 + 0.5f) / 8 - 5, (i / 80 + 0.5f) / 8 - 5);
            places.Add((At(x, 3 - Off, z), -Vector3.UnitY));
            if (MathF.Max(MathF.Abs(x), MathF.Abs(z)) > 1.7f)
                places.Add((At(x, Off - 3, z), Vector3.UnitY));
            for (int side = -1; side < 2 && z < 1; side += 2)
            {
                places.Add((At(side * (5 - Off), z + 2, x), -side * Vector3.UnitX));
                places.Add((At(x, z + 2, side * (5 - Off)), -side * Vector3.UnitZ));
            }
        }
        var seen = scene.Onto(At(0, 2, 0), places);
        var (none, lit) = (seen.Count(s => s.Open == 0) / (float)places.Count, seen.Count(s => s.Light > 0.01f) / (float)places.Count);
        output.WriteLine($"{none:0.0000} of {places.Count} places take no light and {lit:0.0000} take light from outside");
        Assert.True(none <= dark && lit <= outside, $"{none} of the places take no light and {lit} take light from outside");
    }

    // A wall across from the middle of a room lit at one end takes more light about a way tilted
    // toward that end than about its own normal, and less about one tilted away.
    [CpuKernelFact]
    public void A_Way_Tilted_Toward_The_Light_Reads_More_Of_It_Than_The_Normal()
    {
        var room = new Swept(new(32, 2, 24), Boxed(2, new(0.03f), Quaternion.Identity, 2, true));
        room.LightBy(new(0, 1.8f, 0), 0.5f);
        room.Settle();
        float Read(float tilt) => room.Onto(default, [(new(-1.97f, 0, 0), Vector3.UnitX)], Vector3.Normalize(new(1, tilt, 0)))[0].Light;
        var (toward, along, away) = (Read(1), Read(0), Read(-1));
        Assert.True(toward > 1.05f * along && along > 1.05f * away, $"{toward} toward the light, {along} along the normal, {away} away from it");
    }

    // Two sheets across a lit room keep the light out of what a pixel reads between them, where no
    // cell may be clear of both and a point put a cell off one lies past the other. Nor does a
    // place on their outer sides read the dark between them. The eye stands between them, and 16
    // cells off, past which the coarser cascade's light comes in, to which the sheets lie half as
    // many cells apart. A place that finds no cell says it is shut. The field may miss a sheet of
    // two so near, and a later change is held to the few places that read past it.
    [CpuKernelTheory]
    [InlineData(0.07f, 1.7f, 0.5f, 0.08)]
    [InlineData(0.1f, 0.4f, 0.75f, 0.005)]
    [InlineData(0.03f, 0, 1f, 0.001)]
    [InlineData(0.03f, 0, 1.25f, 0.001)]
    [InlineData(0.1f, 0.4f, 1.25f, 0.001)]
    [InlineData(0.07f, 1.7f, 1.5f, 0.002)]
    public void The_Light_Read_Between_Two_Sheets_In_A_Lit_Room_Is_None_Of_The_Rooms(float off, float turned, float apart, double few)
    {
        var (turn, random) = (Quaternion.CreateFromYawPitchRoll(turned * 0.61f, turned * 0.35f, turned * 0.87f), new Random(5));
        var half = 0.125f * apart;
        var room = new Swept(new(32, 2, 24), Boxed(2, new(off), turn, 2, false, -half, half));
        (Vector3, Vector3)[] Faces(int inward) => [.. Enumerable.Range(0, 4000).Select(i =>
        {
            var side = i % 2 * 2 - 1;
            Vector3 at = new(side * half, random.NextSingle() * 3.4f - 1.7f, random.NextSingle() * 3.4f - 1.7f);
            return (new Vector3(off) + Vector3.Transform(at, turn), Vector3.Transform(new Vector3(-side * inward, 0, 0), turn));
        })];
        bool Outside(Vector3 p) => MathF.Abs(Vector3.Transform(p - new Vector3(off), Quaternion.Inverse(turn)).X) > half;
        Vector3[] eyes = [new(off), new(off + 4, off, off)];
        var (between, outside) = (Past(room, Outside, eyes, Faces(1)), Past(room, p => !Outside(p), eyes, Faces(-1)));
        var said = FormattableString.Invariant($"{between.Bright:P2} of the places between the sheets take light and {between.Dark:P2} read dark, {between.Shut:P1} are shut, and of those outside {outside.Dark:P2} read dark and {outside.Shut:P2} are shut");
        output.WriteLine(said);
        Assert.True(between.Bright <= few && between.Dark <= few && outside.Dark + outside.Shut == 0, said);
    }

    // A wall without thickness close before a box takes none of the light behind itself. The lift
    // takes the point off the wall into the box or against it, and the pushes off the box may send
    // it back through the wall. A place whose point ends there says it is shut. The gap goes from
    // three tenths of a cell to nine, wherever the two lie among the cells, in line with them or
    // turned.
    [CpuKernelFact]
    public void A_Thin_Wall_Close_Before_A_Box_Takes_None_Of_The_Light_Behind_Itself()
    {
        const float Cell = 0.25f, Side = 1.2f, Deep = 0.75f, Wide = 2.4f;
        const int Placings = 28;
        var random = new Random(11);
        var (bright, shut) = (0.0, 0.0);
        for (int placing = 0; placing < Placings; placing++)
        {
            float Turn() => placing % 2 * random.NextSingle() * MathF.Tau;
            var turn = Quaternion.CreateFromYawPitchRoll(Turn(), Turn(), Turn());
            Vector3 off = Cell * new Vector3(random.NextSingle(), random.NextSingle(), random.NextSingle());
            var gap = Cell * (0.3f + 0.1f * (placing / 2 % 7));
            Vector3 At(Vector3 p) => off + Vector3.Transform(p, turn);
            var scene = new Swept(new(32, 2, 24), Cascaded(2, scale =>
                FieldReadTests.Quad(new(0, -Wide, -Wide), new(0, Wide, -Wide), new(0, Wide, Wide), new(0, -Wide, Wide))
                    .Concat(Outsides(new(gap, -Side, -Side), new(gap + Deep, Side, Side)))
                    .Select(t => (scale * At(t.A), scale * At(t.B), scale * At(t.C), t.DoubleSided))));
            var past = Past(scene, p => Vector3.Transform(p - off, Quaternion.Inverse(turn)).X < 0, [off], [.. Enumerable.Range(0, 400).Select(_ =>
                (At(new(0.0005f, Side * (random.NextSingle() * 2 - 1), Side * (random.NextSingle() * 2 - 1))), Vector3.Transform(Vector3.UnitX, turn)))]);
            bright += past.Bright / Placings;
            shut += past.Shut / Placings;
        }
        var said = FormattableString.Invariant($"{bright:P2} of the places on the wall take the light behind it, and {shut:P1} are shut");
        output.WriteLine(said);
        Assert.True(bright <= 0.001, said);
    }

    // One call for two ways gives a pixel the light a call for each does, to the bit, and reads the
    // field as often as one of them, once in each cascade it reads where the wall is open. A box
    // stands on the wall, so places by its foot are pushed off it, and the eye lies so far to a
    // side that the far places read two cascades. Every face of a cell holds a light of its own, so
    // no two ways read the same.
    [CpuKernelFact]
    public void One_Call_Gives_The_Light_Along_Two_Ways_As_A_Call_For_Each_Does_And_Reads_The_Field_Once()
    {
        const float Cell = 0.25f, Side = 0.6f, Wide = 2.4f, Open = 3 * Cell;
        var random = new Random(5);
        var scene = new Swept(new(32, 2, 24), Cascaded(2, scale =>
            FieldReadTests.Quad(new(0, -Wide, -Wide), new(0, Wide, -Wide), new(0, Wide, Wide), new(0, -Wide, Wide))
                .Concat(Outsides(new(0, -Side, -Side), new(0.75f, Side, Side)))
                .Select(t => (scale * t.A, scale * t.B, scale * t.C, t.DoubleSided))));
        for (int i = 0; i < scene.Total.Length; i++)
            scene.Total[i] = Swept.Packed(random.NextSingle());
        float FromBox(Vector3 p) => MathF.Max(MathF.Abs(p.Y), MathF.Abs(p.Z)) - Side;
        var eye = new Vector3(1, -3, 0);
        (Vector3 Place, Vector3 Normal)[] faces = [.. Enumerable.Range(0, 4000)
            .Select(_ => (new Vector3(0.0005f, (Wide - Open) * (random.NextSingle() * 2 - 1), (Wide - Open) * (random.NextSingle() * 2 - 1)), Vector3.UnitX))
            .Where(f => FromBox(f.Item1) > 0)];
        var seen = scene.Along(eye, faces);
        var open = seen.Zip(faces).Where(s => FromBox(s.Second.Place) > Open).ToArray();
        var far = open.Count(s => s.Second.Place.Y - eye.Y > 16 * Cell);
        output.WriteLine($"{seen.Count(s => !s.Same)} of {seen.Length} places read another light by one call, {open.Length} lie open and {far} of those read two cascades, "
            + $"and by the box a call reads the field {seen.Max(s => s.Alone)} times at the most");
        Assert.All(seen, s => Assert.True(s.Same && s.Reads == s.Alone, $"{s}"));
        Assert.All(open, s => Assert.Equal(s.Second.Place.Y - eye.Y > 16 * Cell ? 2 : 1, s.First.Reads));
        Assert.True(far > 100 && open.Length - far > 100 && seen.Max(s => s.Alone) > 10);
        Assert.True(seen.Count(s => s.Light != s.Mirrored) > 0.9 * seen.Length);
    }

    // The foot of a wall takes none of the bright light under its floor, six tenths of a cell
    // thick, and reads none of the dark there, wherever the two lie among the cells, in line with
    // them or turned. The eye stands 18.5 cells off, where half the light is the coarser
    // cascade's. To that one the floor is under a third of a cell thick, and its field takes a
    // place a few hundredths of a cell over the floor for one under it.
    [CpuKernelFact]
    public void The_Foot_Of_A_Wall_On_A_Thin_Floor_Takes_None_Of_The_Light_Under_It()
    {
        const float Thick = 0.15f;
        const int Placings = 24;
        var random = new Random(9);
        var (bright, dark, shut) = (0.0, 0.0, 0.0);
        for (int placing = 0; placing < Placings; placing++)
        {
            var turn = Quaternion.CreateFromYawPitchRoll(placing % 2 * 0.244f, placing % 2 * 0.14f, placing % 2 * 0.348f);
            Vector3 off = 0.5f * new Vector3(random.NextSingle(), random.NextSingle(), random.NextSingle());
            Vector3 At(float x, float y, float z) => off + Vector3.Transform(new Vector3(x, y, z), turn);
            var scene = new Swept(new(32, 2, 24), Cascaded(2, scale => FieldReadTests.Quad(At(0, 0, -3), At(0, 3, -3), At(0, 3, 3), At(0, 0, 3))
                .Concat(FieldReadTests.Quad(At(0, 0, -3), At(0, 0, 3), At(3, 0, 3), At(3, 0, -3)))
                .Concat(FieldReadTests.Quad(At(-3, -Thick, -3), At(3, -Thick, -3), At(3, -Thick, 3), At(-3, -Thick, 3)))
                .Select(t => (scale * t.A, scale * t.B, scale * t.C, false))));
            var past = Past(scene, p => Vector3.Transform(p - off, Quaternion.Inverse(turn)).Y < -Thick / 2, [At(4.625f, 0.5f, 0)], [.. Enumerable.Range(0, 200).Select(_ =>
                (At(0, 0.002f + 0.028f * random.NextSingle(), 3 * random.NextSingle() - 1.5f), Vector3.Transform(Vector3.UnitX, turn)))]);
            (bright, dark, shut) = (bright + past.Bright / Placings, dark + past.Dark / Placings, shut + past.Shut / Placings);
        }
        var said = FormattableString.Invariant($"{bright:P2} of the places take light from under the floor, {dark:P2} read the dark there and {shut:P2} are shut");
        output.WriteLine(said);
        Assert.True(bright == 0 && dark == 0 && shut <= 0.01, said);
    }

    // How a read keeps to its side of a surface: the share of the places that take light where only
    // the cells beyond it are bright, the share that say they are open and read under a tenth of
    // the light where only the others are, and the share that say they are shut.
    private static (double Bright, double Dark, double Shut) Past(Swept scene, Func<Vector3, bool> beyond, Vector3[] eyes, (Vector3, Vector3)[] faces)
    {
        (float Light, float Open)[] Seen(bool far)
        {
            for (int i = 0; i < scene.Shape.Cells; i++)
                scene.Total.AsSpan(6 * scene.Stored(i), 6).Fill(Swept.Packed(beyond(scene.MiddleOf(i)) == far ? 1 : 0));
            return [.. eyes.SelectMany(eye => scene.Onto(eye, faces))];
        }
        var (bright, dark) = (Seen(true), Seen(false));
        return (bright.Average(p => p.Light > 0.02f ? 1.0 : 0), dark.Average(p => p.Open > 0 && p.Light < 0.1f ? 1.0 : 0), dark.Average(p => p.Open == 0 ? 1.0 : 0));
    }

    // In the open a pixel reads the light of the cells about it where the eye has carried them,
    // here light that grows along one axis, and goes over into the next coarser cascade's between
    // 16 and 21 cells from the eye. The coarser one holds twice the light, so the share of each
    // shows.
    [CpuKernelFact]
    public void The_Light_Read_In_The_Open_Goes_Over_Into_The_Coarser_Cascades_With_The_Eyes_Distance()
    {
        Vector3 middle = new(20, -12, 8), eye = middle + new Vector3(1.1f, -0.7f, 0.4f);
        GoesOver(OpenAir(middle, middle), eye, cells => (cells - 16) / 5);
    }

    // A cascade that trails the eye by 20 of its cells, as after a jump or under a small budget for
    // the field, is left 30 cells from its middle, 10 from the eye on the side it trails on, so a
    // place past its side reads the coarser cascade's light and not that of the cell at its edge.
    [CpuKernelFact]
    public void A_Place_Past_The_Side_Of_A_Cascade_That_Trails_The_Eye_Reads_The_Coarser_Ones_Light()
    {
        Vector3 eye = new(20, -12, 8);
        GoesOver(OpenAir(eye - new Vector3(5, 0, 0), eye), eye, cells => (cells - 5) / 5);
    }

    // The field's cascades are built finest first, so after a jump the coarser one may lie where
    // the eye was. A place it does not hold takes the light of the finer one alone.
    [CpuKernelFact]
    public void A_Coarser_Cascade_Left_Behind_By_A_Jump_Gives_A_Pixel_None_Of_Its_Light()
    {
        Vector3 eye = new(20, -12, 8);
        GoesOver(OpenAir(eye, eye + new Vector3(0, 20, 0)), eye, cells => cells < 21 ? 0 : 1);
    }

    // Where the field follows the eye the eye lies at most 9 cells off a cascade's middle, and
    // there a pixel reads the same light wherever the middle lies, so none shifts on a wall when a
    // cascade moves. The bound is what a place counted from another corner rounds to.
    [CpuKernelFact]
    public void A_Pixel_Reads_The_Same_Light_With_The_Eye_Up_To_9_Cells_Off_A_Cascades_Middle()
    {
        var random = new Random(3);
        Vector3 eye = new(20, -12, 8), way = Vector3.Normalize(new(0.3f, -0.8f, 0.52f));
        float Out() => random.NextSingle() * 20 - 10;
        (Vector3, Vector3)[] faces = [.. Enumerable.Range(0, 20000).Select(_ => (eye + new Vector3(Out(), Out(), Out()), way))];
        var about = OpenAir(eye, eye).Onto(eye, faces);
        foreach (var (fine, coarse) in new[] { (new Vector3(9, -9, 9), new Vector3(-9, 9, -9)), (new(-9, 0, 4), new(9, -9, 0)) })
        {
            var most = OpenAir(eye + 0.25f * fine, eye + 0.5f * coarse).Onto(eye, faces).Zip(about, (l, r) => MathF.Abs(l.Light / r.Light - 1)).Max();
            Assert.True(most < 1e-5f, $"{most} off with the finer cascade {fine} and the coarser one {coarse} of its cells away");
        }
    }

    // Two cascades of open air about a middle each, the light in it as OpenLight has it and twice
    // that in the coarser one.
    private static Swept OpenAir(Vector3 fine, Vector3 coarse)
    {
        var far = new float[2 * 4 * 64 * 64 * 64];
        for (int i = 0; i < far.Length; i += 4)
            far[i] = 100;
        var open = new Swept(new(64, 2, 24), (far, new float[2 * 3 * 64 * 64 * 64]), [fine, coarse]);
        for (int cell = 0; cell < open.Shape.Cells; cell++)
            for (int face = 0; face < 6; face++)
                open.Total[6 * open.Stored(cell) + face] = Swept.Packed((cell < open.Shape.Cells / 2 ? 1 : 2) * OpenLight(open.MiddleOf(cell)));
        return open;
    }

    private static float OpenLight(Vector3 at) => 1 + 0.05f * (at.X - 8);

    // Holds the light read from the eye on along x to that of the two cascades by the share of the
    // coarser one, given by the finer one's cells from the eye.
    private static void GoesOver(Swept open, Vector3 eye, Func<float, float> share)
    {
        var way = Vector3.Normalize(new(0.3f, -0.8f, 0.52f));
        var faces = Enumerable.Range(0, 200).Select(i => (eye + new Vector3(i * 0.03f, 0, 0), way)).ToArray();
        var seen = open.Onto(eye, faces);
        var (worst, where) = (0f, 0f);
        for (int i = 0; i < faces.Length; i++)
        {
            var cells = i * 0.03f / 0.25f;
            var over = Math.Clamp(share(cells), 0, 1);
            var (fine, coarse) = (OpenLight(faces[i].Item1 + 0.25f * Out(way) * way), 2 * OpenLight(faces[i].Item1 + 0.5f * Out(way) * way));
            var off = MathF.Abs(seen[i].Light / (fine + over * (coarse - fine)) - 1);
            (worst, where) = off > worst ? (off, cells) : (worst, where);
        }
        Assert.True(worst < 0.01f && seen.All(p => p.Open == 1), $"{worst} off {where} cells from the eye, {seen.Min(p => p.Open)} open");

        // How far off a face the light is read, in cells.
        static float Out(Vector3 v) => 0.5f * (MathF.Abs(v.X) + MathF.Abs(v.Y) + MathF.Abs(v.Z)) + 0.02f;
    }

    // The faces of a box between two corners, which look out of it.
    private static IEnumerable<(Vector3 A, Vector3 B, Vector3 C, bool DoubleSided)> Outsides(Vector3 low, Vector3 high)
    {
        Vector3 Corner(int k) => new((k & 1) != 0 ? high.X : low.X, (k & 2) != 0 ? high.Y : low.Y, (k & 4) != 0 ? high.Z : low.Z);
        return new[] { (0, 1, 3, 2), (4, 5, 7, 6), (0, 1, 5, 4), (2, 3, 7, 6), (0, 2, 6, 4), (1, 3, 7, 5) }
            .SelectMany(s => FieldReadTests.Quad(Corner(s.Item1), Corner(s.Item2), Corner(s.Item3), Corner(s.Item4)))
            .Select(t => Vector3.Dot(Vector3.Cross(t.B - t.A, t.C - t.A), (low + high) / 2 - t.A) < 0 ? (t.A, t.B, t.C, false) : (t.A, t.C, t.B, false));
    }

    // The faces of a box of six sheets, half as wide as given, off the cascades' middle and turned
    // about it, or of a room in a solid where solid is set, whose faces look into it alone.
    private static IEnumerable<(Vector3 A, Vector3 B, Vector3 C, bool DoubleSided)> Faces(float half, Vector3 off, Quaternion turned, bool solid = false)
    {
        Vector3 Corner(int k) => off + half * Vector3.Transform(new((k & 1) != 0 ? 1 : -1, (k & 2) != 0 ? 1 : -1, (k & 4) != 0 ? 1 : -1), turned);
        return new[] { (0, 1, 3, 2), (4, 5, 7, 6), (0, 1, 5, 4), (2, 3, 7, 6), (0, 2, 6, 4), (1, 3, 7, 5) }
            .SelectMany(s => FieldReadTests.Quad(Corner(s.Item1), Corner(s.Item2), Corner(s.Item3), Corner(s.Item4)))
            .Select(t => !solid ? t : Vector3.Dot(Vector3.Cross(t.B - t.A, t.C - t.A), off - t.A) > 0 ? (t.A, t.B, t.C, false) : (t.A, t.C, t.B, false));
    }

    // The cells of a scene in as many cascades as given, each built as the finest is from the scene
    // scaled down.
    private static (float[] Cells, float[] Seconds) Cascaded(int cascades, Func<float, IEnumerable<(Vector3 A, Vector3 B, Vector3 C, bool DoubleSided)>> scaled)
    {
        var (cells, seconds) = (new List<float>(), new List<float>());
        for (int c = 0; c < cascades; c++)
        {
            var built = FieldReadTests.Built(scaled(1f / (1 << c)));
            cells.AddRange(built.Cells.Select((v, i) => i % 4 == 0 ? v * (1 << c) : v));
            seconds.AddRange(built.Seconds);
        }
        return ([.. cells], [.. seconds]);
    }

    // The cells of such a box in as many cascades as given, with sheets across it at the places
    // given along its own x.
    private static (float[] Cells, float[] Seconds) Boxed(float half, Vector3 off, Quaternion turned, int cascades, bool solid = false, params float[] sheets) =>
        Cascaded(cascades, scale =>
        {
            Vector3 At(float x, float y, float z) => scale * (off + Vector3.Transform(new Vector3(x, y, z), turned));
            return Faces(half * scale, off * scale, turned, solid)
                .Concat(sheets.SelectMany(x => FieldReadTests.Quad(At(x, -half, -half), At(x, half, -half), At(x, half, half), At(x, -half, half))));
        });

    private static (float[] Cells, float[] Seconds) Room(float off, Quaternion turned) => Boxed(2, new(off), turned, 1);

    private static Vector3 Middle(int cell) => (new Vector3(cell % 32, cell / 32 % 32, cell / 1024 % 32) + new Vector3(0.5f - 16)) * 0.25f;
    private static IEnumerable<int> Within(float off, Quaternion turned) => Enumerable.Range(0, 32 * 32 * 32).Where(cell =>
        Vector3.Abs(Vector3.Transform(Middle(cell) - new Vector3(off), Quaternion.Inverse(turned))) is var at && MathF.Max(at.X, MathF.Max(at.Y, at.Z)) < 1.9f);
}
