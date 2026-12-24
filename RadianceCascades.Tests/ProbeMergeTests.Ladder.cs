using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Text;
using Xunit;

namespace RadianceCascades.Tests;

/// <summary>
/// The ladder the merges climb, every merge the passes take by name run over a set of scenes on the
/// CPU and read against the light traced there, the standing written where RC_LADDER names a file.
/// </summary>
public sealed partial class ProbeMergeTests
{
    // A scene of the ladder, its cells, its setting but for its points and its merge, its levels
    // and the place the field is about, its parts each a name and its points, the light traced to a
    // point facing a way, whether it is held out of the standing, and the points of a dark room
    // beside a lit one whose light is the leak through the wall between them. AtEngine builds the
    // scene again at an engine's configuration, its field, setting and levels, Bounce is how its
    // surfaces pass light between them round after round, whatever the configuration, and Eye is
    // where the split store sees its points from, the place an engine's field is about. Shaded
    // names the parts read as a leak in every column, those that take of a lamp's light only what
    // the lit surfaces about them send back.
    private sealed record LadderScene(string Name, float[] Cells, Setting Setting, Level[] Levels, Vector3 Place,
        (string Name, (Vector3, Vector3)[] Points)[] Parts, Func<Vector3, Vector3, float> Traced, bool HeldOut = false,
        (Vector3, Vector3)[]? Dark = null)
    {
        public Func<LadderScene>? AtEngine { get; init; }

        // The cells of the scene turned about its eye, for an engine's field.
        public Func<Quaternion, float[]>? Turned { get; init; }
        public Bounce? Bounce { get; init; }
        public Vector3 Eye { get; init; } = new(0, 2, 0);
        public string[] Shaded { get; init; } = [];
    }

    // The configurations the ladder reads every merge at, the module's chain of the closed room's
    // levels in the test's one cascade of the field, and a configuration an engine binds the
    // passes at, its field's cascades and its levels (EngineField, EngineLevels).
    private enum Configuration
    {
        Module,
        Engine,
    }

    // A part read against its trace in one column, its light over the light traced to it, or where
    // the scene names it shaded or that traced light on the mean is under DimShare of the scene's
    // lit light, its light on the mean as a share of the lit light with the trace's own share
    // beside it, as the dark room's leak is read. A ratio against a trace near none says nothing a
    // reader can use, and its distance would stand for the whole ladder's mean.
    private readonly record struct PartRead(float Value, bool Dim, float Traced)
    {
        public string Said => Dim ? $"{Invariant(Value, "0.00000")} of the lit light, traced {Invariant(Traced, "0.00000")}" : Invariant(Value, "0.000");
    }

    // The share of a scene's lit light under which a part's traced light is read as a leak.
    private const float DimShare = 1 / 50f;

    // Each part of a scene read against its trace, light and traced each point's, the parts' points
    // first, and the scene's lit light, the light traced on the mean over the points of the parts
    // not dim, a part dim where the scene names it shaded or its own on the mean is under DimShare
    // of the lit light of the parts left, taken again until no other falls under it. The brightest
    // part not shaded never falls, since it lies at or above the mean of those left.
    private static (PartRead[] Parts, float Lit) ReadParts(LadderScene scene, float[] light, float[] traced)
    {
        var counts = scene.Parts.Select(part => part.Points.Length).ToArray();
        var (read, trace) = (ByPart(scene, light), ByPart(scene, traced));
        var dim = scene.Parts.Select(part => scene.Shaded.Contains(part.Name)).ToArray();
        while (true)
        {
            var bright = Enumerable.Range(0, counts.Length).Where(p => !dim[p]).ToArray();
            var lit = bright.Sum(p => trace[p]) / bright.Sum(p => counts[p]);
            var fell = bright.Where(p => trace[p] / counts[p] < DimShare * lit).ToArray();
            if (fell.Length == 0)
                return ([.. Enumerable.Range(0, counts.Length).Select(p => dim[p]
                    ? new PartRead(read[p] / counts[p] / lit, true, trace[p] / counts[p] / lit)
                    : new PartRead(read[p] / trace[p], false, 1))], lit);
            foreach (var p in fell)
                dim[p] = true;
        }
    }

    // A scene's leak at the steady state, the most of the dark room's light on the mean and each
    // dim part's, each as a share of the scene's lit light.
    private static float LeakOf(LadderScene scene, PartRead[] steady, float lit, float[] light, int count) =>
        MathF.Max(scene.Dark is null ? 0 : light[count..].Average() / lit, steady.Where(r => r.Dim).Select(r => r.Value).DefaultIfEmpty(0).Max());

    // A merge's reading of a scene at a configuration, each part read against the light traced
    // there after one gather (First) and at the steady state of the bounce (Ratios), the rounds its
    // loop took and whether it settled within MostRounds, the gain a round, the leak at the steady
    // state, and a texel's steps past its ray's end, the per-probe stage's among them, and its
    // reads of the probes above on the mean. A dim part has no distance.
    private sealed record LadderRow(Configuration Configuration, LadderScene Scene, Merge Merge, PartRead[] First, PartRead[] Ratios, int Rounds,
        bool Settles, float Gain, float Leak, float Steps, float Reads)
    {
        // Each part's light each round, summed over its points.
        public List<float[]> EachRound { get; init; } = [];
        public float[] Distances => Ratios.Where(r => !r.Dim).Select(r => MathF.Abs(MathF.Log(r.Value))).ToArray();
        public bool Leaks => Scene.Dark is not null || Ratios.Any(r => r.Dim);
        public float Mean => Distances.Average();
        public float Worst => Distances.Max();
        public float Cost => Steps + Reads;
    }

    // A merge's standing at a configuration over the scenes the standing is read over, every
    // part's distance at the steady state pooled, the worst part, the worst leak, the cost on the
    // mean over the scenes, the largest gain a round, and its reading of the scene held out. It
    // stands above another where it is nearer on the mean and no worse in its worst part, its leak
    // and its steps and reads together.
    private sealed record Standing(Configuration Configuration, Merge Merge, float Mean, float Worst, float Leak, float Steps, float Reads, float Gain,
        LadderRow Held)
    {
        public bool Above(Standing b) => Mean < b.Mean && Worst <= b.Worst && Leak <= b.Leak && Steps + Reads <= b.Steps + b.Reads;
    }

    // The points of a grid from origin, count along a at a apart and along b at b apart, facing
    // normal.
    private static (Vector3, Vector3)[] Grid(Vector3 origin, Vector3 a, int along, Vector3 b, int across, Vector3 normal) =>
        (from i in Enumerable.Range(0, along) from j in Enumerable.Range(0, across) select (origin + a * i + b * j, normal)).ToArray();

    // How far the ladder's points stand off the faces they read, the seat a seen point's rays leave
    // its face from (SplitSeat), so a point stands where the store's points on its face stand and
    // the trace reads what they see, and no share of the light a quarter of a unit off the face,
    // which the store's points never see, comes into the trace the store is read against.
    private const float OnFace = 0.001f;

    // The points off each of the four walls of a room from -4 to 4 along x and z by off, facing in,
    // seven along each wall from -3 to 3 and rows from low up, a apart.
    private static (Vector3, Vector3)[] RoomWalls(float low, float apart, int rows, float off) =>
    [
        .. Grid(new(-4 + off, low, -3), Vector3.UnitY * apart, rows, Vector3.UnitZ, 7, Vector3.UnitX),
        .. Grid(new(4 - off, low, -3), Vector3.UnitY * apart, rows, Vector3.UnitZ, 7, -Vector3.UnitX),
        .. Grid(new(-3, low, -4 + off), Vector3.UnitX, 7, Vector3.UnitY * apart, rows, Vector3.UnitZ),
        .. Grid(new(-3, low, 4 - off), Vector3.UnitX, 7, Vector3.UnitY * apart, rows, -Vector3.UnitZ),
    ];

    // The closed room's coarser levels, below a finest level of the scene's own.
    private static Level[] LadderLevels(Level finest) =>
    [
        finest,
        new(FarCorner, FarSpacing, FarCount, FarCount, FarCount, FarTexels, 4),
        new(new(-14, -10, -14), 4, 8, 8, 8, 16, 8),
        new(new(-28, -28, -28), 8, 8, 8, 8, 16, FarEnd),
    ];

    // An engine's field about center, five cascades of 64 cells, the finest a cell of 0.125 and
    // each one past it twice the last.
    private static Vector4[] EngineField(Vector3 center) =>
        Enumerable.Range(0, 5).Select(c => 0.125f * (1 << c)).Select(cell => new Vector4(center - new Vector3(32 * cell), cell)).ToArray();

    // An engine's levels about center, one for each cascade of its field, 8 probes along each axis
    // every 8 of the cascade's cells, each in the middle of its cell of the level's grid. The
    // finest two are traced at 16 texels a side and read at 8, their 2 by 2 means, as four rays a
    // texel at 8 give. Every ray begins at its probe and ends at four times the spacing, but the
    // last two's at the field's diagonal (EngineEnd), and each is capped at 64 steps but the
    // last's.
    private static Level[] EngineLevels(Vector3 center) => EngineLevels(EngineField(center));

    // An engine's levels in its field's cascades, as EngineLevels lays them about a center.
    private static Level[] EngineLevels(Vector4[] field) => field.Select((f, c) =>
    {
        var spacing = 8 * f.W;
        return new Level(new Vector3(f.X, f.Y, f.Z) + new Vector3(spacing / 2), spacing, 8, 8, 8, 16, c < 3 ? 4 * spacing : EngineEnd, c < 2 ? 8 : 0);
    }).ToArray();

    // The engine's field's diagonal, 64 of its coarsest cells of 2 times the square root of 3.
    private const float EngineEnd = 221.7025f;

    // The engine's setting beside a scene's own, its field about center, its caps of steps, its
    // probes moved off the field's surfaces to stand a tenth of a unit clear by at most 0.45 of
    // their spacing, and each point gathered from the finest level whose probes stand about it or
    // within half its spacing past its edge probes, the level's own cells. A wall's points on its
    // face, half a unit past the finest level's last probes, would go to the level above, whose
    // probes stand a spacing off the wall and see what the wall does not.
    private static Setting EngineSetting(Setting setting, Vector3 center) => setting with
    {
        FieldCascades = EngineField(center),
        Caps = [64, 64, 64, 64, 0],
        Moved = true,
        MovedTo = 0.1f,
        MovedAtMost = 0.45f,
        GatherHolding = true,
        GatherRim = true,
    };

    // The cells of the engine's field about center that the triangles resolve to, its cascades one
    // after another.
    private static float[] EngineCells(IEnumerable<Triangle> triangles, Vector3 center)
    {
        var all = triangles.ToList();
        return EngineField(center).SelectMany(f => FieldCascade(all, new(f.X, f.Y, f.Z), f.W)).ToArray();
    }

    // A scene in the test's one cascade of the field, its boxes, the light each cell takes by its
    // place and the sky's light, traced among the boxes, and at the engine's configuration about
    // center, each hit's light read by its place in the one cascade, as the traced light reads it,
    // every surface of albedo Albedo but where albedo gives another.
    private static LadderScene BoxScene(string name, (Vector3 Low, Vector3 High)[] boxes, Func<Vector3, float> lightAt, float sky, Level finest,
        (string, (Vector3, Vector3)[])[] parts, bool heldOut = false, (Vector3, Vector3)[]? dark = null, Vector3? center = null,
        Func<Vector3, float>? albedo = null, string[]? shaded = null)
    {
        var light = CellLightBy(lightAt);
        var triangles = boxes.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1)).ToList();
        var about = center ?? new Vector3(0, 2, 0);
        var setting = new Setting { CellLight = light, SkyLight = sky };
        var bounce = BoxBounce(boxes, light, sky, albedo);
        return new(name, Field(triangles), setting, LadderLevels(finest), Floor, parts, (p, n) => TracedAmongBoxes(boxes, p, n, light, sky), heldOut,
            dark)
        {
            AtEngine = () => new(name, EngineCells(triangles, about), EngineSetting(setting with { LightByPlace = true }, about), EngineLevels(about), Floor,
                parts, (p, n) => TracedAmongBoxes(boxes, p, n, light, sky), heldOut, dark)
            {
                Bounce = bounce, Eye = about, Shaded = shaded ?? [],
                Turned = turn =>
                {
                    Vector3 At(Vector3 p) => about + Vector3.Transform(p - about, turn);
                    return EngineCells(triangles.Select(t => t with { A = At(t.A), B = At(t.B), C = At(t.C) }), about);
                },
            },
            Bounce = bounce,
            Eye = about,
            Shaded = shaded ?? [],
        };
    }

    // The room from -4 to 4 along x and z and from 0 to 4 high, its walls, floor and ceiling half a
    // unit thick, and the boxes given beside it.
    private static (Vector3, Vector3)[] LowRoom(params (Vector3, Vector3)[] beside) =>
    [
        (new(-4.5f, -0.5f, -4.5f), new(4.5f, 0, 4.5f)),
        (new(-4.5f, 0, -4.5f), new(-4, 4, 4.5f)),
        (new(-4, 0, -4.5f), new(4, 4, -4)),
        (new(-4, 0, 4), new(4, 4, 4.5f)),
        .. beside,
    ];

    // The closed room 8 high of the lamp's box, its walls, floor and lid, and the light each place
    // of its surfaces sends, the lid's middle square of 2 a side 5 and every other face none.
    private static readonly (Vector3 Low, Vector3 High)[] LampBoxes =
    [
        (new(-4 - Wall, -1.5f, -4 - Wall), new(4 + Wall, 0, 4 + Wall)), (new(4, 0, -4 - Wall), new(4 + Wall, 8, 4 + Wall)),
        (new(-4 - Wall, 0, -4 - Wall), new(-4, 8, 4 + Wall)), (new(-4, 0, 4), new(4, 8, 4 + Wall)), (new(-4, 0, -4 - Wall), new(4, 8, -4)),
        (new(-4 - Wall, 8, -4 - Wall), new(4 + Wall, 8 + Wall, 4 + Wall)),
    ];

    private static float LampAt(Vector3 p) => MathF.Abs(p.X) < 1 && MathF.Abs(p.Z) < 1 && p.Y is > 7.75f and < 8 ? 5 : 0;

    // The ladder's scenes, ten the standing is read over and one held out.
    private static LadderScene[] LadderScenes()
    {
        var lowFinest = new Level(new(-3.5f, 0.5f, -3.5f), 1, 8, 4, 8, NearTexels, 2);
        var lowParts = new[]
        {
            ("floor", Grid(new(-3, OnFace, -3), Vector3.UnitX, 7, Vector3.UnitZ, 7, Vector3.UnitY)),
            ("walls", RoomWalls(0.5f, 1, 4, OnFace)),
            ("ceiling", Grid(new(-3, 4 - OnFace, -3), Vector3.UnitX, 7, Vector3.UnitZ, 7, -Vector3.UnitY)),
        };

        // A room with a door 1.5 wide and 2.5 high in its wall at +x, the ground outside it lit to
        // half the sky's light and every face inside sending a twentieth of it.
        var door = BoxScene("a room with a door", LowRoom(
                (new(4.5f, -0.5f, -4.5f), new(7.75f, 0, 4.5f)),
                (new(-4.5f, 4, -4.5f), new(4.5f, 4.5f, 4.5f)),
                (new(4, 0, -4.5f), new(4.5f, 4, -0.75f)),
                (new(4, 0, 0.75f), new(4.5f, 4, 4.5f)),
                (new(4, 2.5f, -0.75f), new(4.5f, 4, 0.75f))),
            p => p.X > 4.5f && p.Y < 0.25f ? 0.5f : 0.05f, 1, lowFinest, lowParts);

        // The closed room 8 high, its lid's middle square of 2 a side sending a light of 5 and
        // every other face none.
        const float o = 4 + Wall;
        var closedTriangles = OpenBox().Concat(Cuboid(new(-o, 8, -o), new(o, 8 + Wall, o), 6)).ToList();
        var lampLight = CellLightBy(LampAt);
        var closedBoxes = LampBoxes;
        var lamp = new LadderScene("a closed box with one lamp", Field(closedTriangles), new Setting { CellLight = lampLight, SkyLight = 0 },
            LadderLevels(new(new(-3.5f, 0.5f, -3.5f), 1, 8, 8, 8, NearTexels, 2)), Floor,
            [("floor", Grid(new(-3, OnFace, -3), Vector3.UnitX, 7, Vector3.UnitZ, 7, Vector3.UnitY)), ("walls", RoomWalls(1, 2, 4, OnFace))],
            (p, n) => TracedAmongBoxes(closedBoxes, p, n, lampLight, 0)) { Bounce = BoxBounce(closedBoxes, lampLight, 0), Eye = new(0, 4, 0) };
        var lampCenter = new Vector3(0, 4, 0);
        lamp = lamp with
        {
            AtEngine = () => lamp with
            {
                Cells = EngineCells(closedTriangles, lampCenter),
                Setting = EngineSetting(lamp.Setting with { LightByPlace = true }, lampCenter),
                Levels = EngineLevels(lampCenter),
            },
        };

        // The thin wall's rooms, read in the lit one, with the dark one's light as the leak.
        var thin = BoxScene("a lit room beside a dark one through a wall of one cell", ThinWallRooms, ThinWallLight, 0, ThinWallLevels[0],
            [
                ("lit floor", Grid(new(-5.75f, OnFace, -3.5f), Vector3.UnitX, 6, Vector3.UnitZ, 8, Vector3.UnitY)),
                ("lit walls", Grid(new(-6.5f + OnFace, 0.5f, -3.5f), Vector3.UnitY, 4, Vector3.UnitZ, 8, Vector3.UnitX)),
            ], dark: DarkRoomPoints(OnFace));

        // The lintel's room, its faces lit by the sky, read at the finest level's probes facing the
        // opening, the columns nearest it, those between and the two deepest.
        var (lintelCells, lintelLight) = LintelScene();
        (Vector3, Vector3)[] Columns(int column, int count) =>
            (from z in Enumerable.Range(0, 8) from x in Enumerable.Range(column, count) select (new Vector3(-5.5f + x, 1.5f, -3.5f + z), -Vector3.UnitX)).ToArray();
        var lintel = new LadderScene("a room under a lintel", lintelCells,
            new Setting { FieldCascades = LintelField, CellLight = lintelLight, SkyLight = LintelSky, Moved = true }, LintelLevels, UnderLintel,
            [("by the opening", Columns(0, 3)), ("between", Columns(3, 3)), ("deepest", Columns(6, 2))],
            (p, n) => TracedAgainstBoxes(MovedOff(p), n)) { Bounce = LintelBounce(lintelLight), Eye = LintelEye };
        // At the engine's configuration the lintel's own four cascades of the field are the
        // engine's finest four, about the same place, its light built again over the five.
        var lintelCenter = new Vector3(-2, 1.5f, 0);
        lintel = lintel with
        {
            AtEngine = () =>
            {
                var (cells, light) = LintelScene(true, EngineField(lintelCenter));
                return lintel with
                {
                    Cells = cells,
                    Setting = EngineSetting(lintel.Setting with { CellLight = light }, lintelCenter),
                    Levels = EngineLevels(lintelCenter),
                };
            },
        };

        // The open box under a sky of 1, its floor sending 0.3 and its walls 0.15.
        (Vector3, Vector3)[] openBoxes =
        [
            (new(-o, -1.5f, -o), new(o, 0, o)), (new(4, 0, -o), new(o, 8, o)), (new(-o, 0, -o), new(-4, 8, o)),
            (new(-4, 0, 4), new(4, 8, o)), (new(-4, 0, -o), new(4, 8, -4)),
        ];
        var open = BoxScene("an open box under a sky", openBoxes, p => p.Y < 0.25f ? 0.3f : 0.15f, 1,
            new(new(-3.5f, 0.5f, -3.5f), 1, 8, 8, 8, NearTexels, 2),
            [("floor", Grid(new(-3, OnFace, -3), Vector3.UnitX, 7, Vector3.UnitZ, 7, Vector3.UnitY)), ("walls", RoomWalls(1, 2, 4, OnFace))],
            center: new Vector3(0, 4, 0));

        // A hall 14.5 long, 2 wide from -2.5 to -0.5 along z and 3.5 high, so that the coarser
        // levels' probes at -1 and -2 along z and 1, 2 and 3 high stand within it, open to a sky of
        // 1 at its end at -x, its floor sending 0.2 and its other faces 0.1, read on its floor and
        // along a wall in thirds.
        (Vector3, Vector3)[] Third(int column, int count) =>
        [
            .. Grid(new(-6.5f + column, OnFace, -2), Vector3.UnitX, count, Vector3.UnitZ, 2, Vector3.UnitY),
            .. Grid(new(-6.5f + column, 1.5f, -2.5f + OnFace), Vector3.UnitX, count, Vector3.UnitY, 1, Vector3.UnitZ),
        ];
        var hall = BoxScene("a long hall", [
                (new(-7.5f, -0.5f, -3), new(7.5f, 0, 0)), (new(-7.5f, 3.5f, -3), new(7.5f, 4, 0)),
                (new(-7.5f, 0, -3), new(7.5f, 3.5f, -2.5f)), (new(-7.5f, 0, -0.5f), new(7.5f, 3.5f, 0)), (new(7, 0, -2.5f), new(7.5f, 3.5f, -0.5f)),
            ], p => p.Y < 0.25f ? 0.2f : 0.1f, 1, new(new(-6.5f, 0.5f, -2), 1, 14, 3, 2, NearTexels, 2),
            [("by the opening", Third(0, 5)), ("middle", Third(5, 4)), ("far end", Third(9, 5))], center: new Vector3(0, 2, -1.5f));

        // A vestibule 8 square and 4 high, its side at -x open 3 high onto a court 3.25 deep and
        // 15.5 wide whose ground sends 0.6, as ground the sun lights does, its door 2 wide and 3
        // high in the +x wall closed by a black panel, and every other face sending a twentieth of
        // the sky's light of 1. Its walls take their light from the court and the sky through the
        // opening and from one another, read on the walls at -z and +z, the wall beside the door,
        // the floor and the ceiling.
        var vestibule = BoxScene("a vestibule off a sunlit court", [
                (new(-4.5f, -0.5f, -4.5f), new(4.5f, 0, 4.5f)), (new(-7.75f, -0.5f, -7.75f), new(-4.5f, 0, 7.75f)),
                (new(-4.5f, 0, -4.5f), new(4.5f, 4, -4)), (new(-4.5f, 0, 4), new(4.5f, 4, 4.5f)), (new(4, 0, -4), new(4.5f, 4, 4)),
                (new(-4.5f, 4, -4.5f), new(4.5f, 4.5f, 4.5f)), (new(-4.5f, 3, -4), new(-4, 4, 4)),
            ], p => p.X < -4.5f && p.Y < 0.25f ? 0.6f : p.X > 3.75f && MathF.Abs(p.Z) < 1 && p.Y < 3 ? 0 : 0.05f, 1, lowFinest,
            [
                ("wall at -z", Grid(new(-3, 0.5f, -4 + OnFace), Vector3.UnitX, 7, Vector3.UnitY, 4, Vector3.UnitZ)),
                ("wall at +z", Grid(new(-3, 0.5f, 4 - OnFace), Vector3.UnitX, 7, Vector3.UnitY, 4, -Vector3.UnitZ)),
                ("beside the door", [.. Grid(new(4 - OnFace, 0.5f, -3), Vector3.UnitY, 4, Vector3.UnitZ, 2, -Vector3.UnitX),
                    .. Grid(new(4 - OnFace, 0.5f, 2), Vector3.UnitY, 4, Vector3.UnitZ, 2, -Vector3.UnitX)]),
                ("floor", Grid(new(-3, OnFace, -3), Vector3.UnitX, 7, Vector3.UnitZ, 7, Vector3.UnitY)),
                ("ceiling", Grid(new(-3, 4 - OnFace, -3), Vector3.UnitX, 7, Vector3.UnitZ, 7, -Vector3.UnitY)),
            ], albedo: p => p.X > 3.75f && MathF.Abs(p.Z) < 1 && p.Y < 3 ? 0 : Albedo);

        // Held out, a room with a window of 2 by 2 in its roof over the floor's middle and a pillar
        // a unit square from 1.5 to 2.5 along x and z, the floor under the window sending 0.8 and
        // every other face a twentieth of the sky's light of 1.
        bool InPillar(Vector3 p) => p.X is > 1.25f and < 2.75f && p.Z is > 1.25f and < 2.75f;
        var window = BoxScene("held out, a room with a roof window and a pillar", LowRoom(
                (new(4, 0, -4.5f), new(4.5f, 4, 4.5f)),
                (new(-4.5f, 4, -4.5f), new(4.5f, 4.5f, -1)), (new(-4.5f, 4, 1), new(4.5f, 4.5f, 4.5f)),
                (new(-4.5f, 4, -1), new(-1, 4.5f, 1)), (new(1, 4, -1), new(4.5f, 4.5f, 1)),
                (new(1.5f, 0, 1.5f), new(2.5f, 4, 2.5f))),
            p => MathF.Abs(p.X) < 1.25f && MathF.Abs(p.Z) < 1.25f && p.Y < 0.25f ? 0.8f : 0.05f, 1, lowFinest,
            [
                ("floor", lowParts[0].Item2.Where(p => !InPillar(p.Item1)).ToArray()),
                ("walls", lowParts[1].Item2),
                ("ceiling", lowParts[2].Item2.Where(p => !InPillar(p.Item1)).ToArray()),
                ("pillar", Grid(new(1.5f - OnFace, 0.5f, 1.75f), Vector3.UnitY, 4, Vector3.UnitZ * 0.5f, 2, -Vector3.UnitX)),
            ], heldOut: true);
        return [door, lamp, thin, lintel, open, hall, vestibule, ArcadeCourt(), WallUnderALamp(), FloorBehindAThinWall(), window];
    }

    // A paragraph's words in lines of at most width characters.
    private static IEnumerable<string> Wrapped(string paragraph, int width = 100)
    {
        var line = new StringBuilder();
        foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > width)
            {
                yield return line.ToString();
                line.Clear();
            }
            line.Append(line.Length > 0 ? " " : "").Append(word);
        }
        if (line.Length > 0)
            yield return line.ToString();
    }

    private static string Invariant(float value, string format) => value.ToString(format, CultureInfo.InvariantCulture);

    // How the ladder's tables name each merge, by what it does and its struct's name.
    private static string MergeName(Merge merge) => merge switch
    {
        Merge.AtRayEnd => "at the ray's end, `MergeAtRayEnd`",
        Merge.ByReachSight => "by reach sight, `MergeByReachSight`",
        Merge.ByMarchedSight => "by marched sight, `MergeByMarchedSight`",
        Merge.AboutProbe => "about its own probe, `MergeAboutProbe`",
        _ => merge.ToString(),
    };

    // How the ladder's tables name each configuration.
    private static string ConfigurationName(Configuration configuration) => configuration switch
    {
        Configuration.Module => "the module's",
        Configuration.Engine => "an engine's",
        _ => configuration.ToString(),
    };

    // The commit the tree stands on, with a mark where it holds changes not committed (TreeMark).
    private static string TreeCommit()
    {
        string Git(string arguments)
        {
            using var git = Process.Start(new ProcessStartInfo("git", $"-C \"{Repository.Root}\" {arguments}") { RedirectStandardOutput = true })!;
            var output = git.StandardOutput.ReadToEnd();
            git.WaitForExit();
            return output;
        }
        return TreeMark(Git("rev-parse --short HEAD").Trim(), Git("status --porcelain --untracked-files=no"));
    }

    // The files the ladder's own tests write, LADDER.md's rows and the README's tables.
    private static readonly string[] LadderWrites = [".github/LADDER.md", "README.md"];

    // The name of the tree on the commit hash whose `git status --porcelain` reads status, marked
    // where a file other than those the ladder writes holds changes not committed. A reading that
    // writes its rows into the tree leaves those two files changed for every reading after it in
    // the same run, which a mark on them would name as measured on changes that alter nothing the
    // kernels or the tests run. Each line of the status is two letters of state, a space and the
    // path.
    internal static string TreeMark(string hash, string status) =>
        status.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd('\r'))
            .Any(line => line.Length < 4 || !LadderWrites.Contains(line[3..]))
            ? $"{hash} with the changes committed beside it" : hash;

    // A tree changed only in LADDER.md and the README, as the ladder leaves it once a reading has
    // written its rows, is named by its commit alone, and one changed in any other file is marked.
    [Fact]
    public void A_Tree_Changed_Only_In_The_Files_The_Ladder_Writes_Is_Named_By_Its_Commit_Alone()
    {
        Assert.Equal("ec9ca86", TreeMark("ec9ca86", ""));
        Assert.Equal("ec9ca86", TreeMark("ec9ca86", " M .github/LADDER.md\n M README.md\n"));
        Assert.Equal("ec9ca86", TreeMark("ec9ca86", "M  README.md\r\n"));
        Assert.Equal("ec9ca86 with the changes committed beside it",
            TreeMark("ec9ca86", " M .github/LADDER.md\n M RadianceCascades/Shaders/rc_split.slang\n"));
        Assert.Equal("ec9ca86 with the changes committed beside it", TreeMark("ec9ca86", " M docs/README.md\n"));
    }

    // The bytes a split loop holds at its peak in the runtime's count, its round's store and the
    // round before's (SplitLoop), each CorridorSplitShape.Bytes, and a tenth over them for the
    // scene's arrays the loop builds beside them. The runtime counts every byte of each array it
    // gives against the bytes it may take, where the system counts the pages written, and most of
    // a store's light is never written, so the loops are counted in the runtime's bytes.
    private static long SplitLoopBytes => 2 * CorridorSplitShape.Bytes * 11 / 10;

    // The bytes the runtime may still take, all it may take less what it holds after a collection.
    private static long RuntimeBytesFree() => GC.GetGCMemoryInfo().TotalAvailableMemoryBytes - GC.GetTotalMemory(true);

    // Why the ladder stops where the bytes free hold no split loop.
    private static string SplitLoopsSaid(long free) =>
        $"a split loop takes {SplitLoopBytes.ToString("N0", CultureInfo.InvariantCulture)} bytes of the runtime's and "
        + $"{free.ToString("N0", CultureInfo.InvariantCulture)} are free";

    // The split loops the ladder runs side by side, half the threads as the merges run and no
    // more than the bytes free hold at SplitLoopBytes each, one at least.
    internal static int SplitLoopsAtOnce(int threads, long free) => (int)Math.Clamp(free / SplitLoopBytes, 1, Math.Max(1, threads / 2));

    // The split loops side by side hold within the bytes free, half the threads where those hold
    // them, as many as they hold where they hold fewer and one where they hold none. Under the
    // ladder's bound of 24 GiB, three quarters of which the runtime may take, half of 28 threads
    // hold within it, and under a bound of 16 GiB fewer do. A round's store lets go of the store
    // before it once it has gathered, so a loop holds the two stores SplitLoopBytes counts.
    [Fact]
    public void The_Ladder_Runs_No_More_Split_Loops_At_Once_Than_The_Bytes_Free_Hold()
    {
        static long Runtime(long bound) => bound * 3 / 4;
        Assert.Equal(14, SplitLoopsAtOnce(28, Runtime(24L << 30)));
        Assert.True(14 * SplitLoopBytes <= Runtime(24L << 30));
        var fewer = SplitLoopsAtOnce(28, Runtime(16L << 30));
        Assert.True(fewer < 14 && fewer * SplitLoopBytes <= Runtime(16L << 30) && (fewer + 1) * SplitLoopBytes > Runtime(16L << 30));
        Assert.Equal(14, SplitLoopsAtOnce(28, 64L << 30));
        Assert.Equal(4, SplitLoopsAtOnce(8, 64L << 30));
        Assert.Equal(1, SplitLoopsAtOnce(28, 0));
        Assert.Equal(1, SplitLoopsAtOnce(1, 64L << 30));
        var small = CorridorSplitShape with { Cascades = 1, Slots = 64 };
        var (before, store) = (new SplitRun(small, [], [0f], 1), new SplitRun(small, [], [0f], 1));
        store.LitBy(before, [0f]);
        Assert.True(store.HoldsBefore);
        store.LetGoOfBefore();
        Assert.False(store.HoldsBefore);
    }

    // A scene's points, its parts' and then its dark room's, and the count of its parts' alone.
    private static ((Vector3, Vector3)[] Points, int Lit) LadderPoints(LadderScene scene) =>
        (scene.Parts.SelectMany(part => part.Points).Concat(scene.Dark ?? []).ToArray(), scene.Parts.Sum(part => part.Points.Length));

    // The light of each part's points summed.
    private static float[] ByPart(LadderScene scene, float[] light)
    {
        var (sums, first) = (new float[scene.Parts.Length], 0);
        for (int p = 0; p < sums.Length; p++)
        {
            sums[p] = light[first..(first + scene.Parts[p].Points.Length)].Sum();
            first += scene.Parts[p].Points.Length;
        }
        return sums;
    }

    [CpuKernelFact]
    public void The_Ladder_Runs_Every_Merge_Over_Its_Scenes_And_Writes_Their_Standing_Where_RC_LADDER_Names_A_File()
    {
        // dotnet test RadianceCascades.Tests with RC_LADDER set to a file, relative to the
        // repository's root or whole, writes there every merge's reading of each scene and their
        // standing, and the standing into the README's table under its ladder's heading.
        var path = Environment.GetEnvironmentVariable("RC_LADDER");
        if (string.IsNullOrEmpty(path))
            return;
        path = Path.GetFullPath(path, Repository.Root);
        var free = RuntimeBytesFree();
        Assert.True(free >= SplitLoopBytes, SplitLoopsSaid(free));
        var configurations = Enum.GetValues<Configuration>();
        var merges = Enum.GetValues<Merge>();
        var scenes = LadderScenes();
        // Each scene's traced loop, the same at every configuration, its transport, each point's
        // light traced after one gather and at the steady state, and the loop's rounds and gain.
        var traced = new Dictionary<string, (Transport Transport, float[] First, float[] Steady, int Rounds, float Gain, List<float[]> EachRound)>();
        foreach (var each in scenes)
        {
            var (points, lit) = LadderPoints(each);
            var transport = TransportOf(each.Bounce!, points);
            var own = points.Select(p => each.Traced(p.Item1, p.Item2)).ToArray();
            var (steady, rounds, gain, eachRound) = TracedLoop(transport, own, lit);
            traced[each.Name] = (transport, own, steady, rounds, gain, eachRound);
            output.WriteLine($"{each.Name}, traced over {transport.Cells.Length} cells, {rounds} rounds, gain {Invariant(gain, "0.000")}");
        }

        // Every merge's loop over each scene at each configuration, the loops run side by side
        // over half the machine's threads, each scene built once at each configuration.
        var built = configurations.SelectMany(configuration => scenes.Select(each => (Configuration: configuration, Each: each))).ToArray()
            .AsParallel().AsOrdered().Select(c => (c.Configuration, c.Each, Scene: c.Configuration == Configuration.Engine ? c.Each.AtEngine!() : c.Each))
            .ToArray();
        var jobs = built.SelectMany(b => merges.Select(merge => (b.Configuration, b.Each, b.Scene, Merge: merge))).ToArray();
        var rows = new LadderRow[jobs.Length];
        Parallel.For(0, jobs.Length, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) }, j =>
        {
            var (configuration, each, scene, merge) = jobs[j];
            var (points, lit) = LadderPoints(scene);
            var reference = traced[each.Name];
            var (reading, light, rounds, settles, gain, eachRound) = MergedLoop(scene, reference.Transport, scene.Setting with { Merge = merge }, points, lit);
            var first = ReadParts(scene, reading.Taken[..points.Length], reference.First).Parts;
            var (ratios, litLight) = ReadParts(scene, light, reference.Steady);
            var leak = LeakOf(scene, ratios, litLight, light, lit);
            rows[j] = new(configuration, each, merge, first, ratios, rounds, settles, gain, leak, reading.MergeSteps + reading.StageSteps, reading.MergeReads)
            {
                EachRound = eachRound.Select(round => ByPart(scene, round)).ToList(),
            };
        });
        // The split store's loop over each scene at each configuration on the same field, light and
        // bounce, the loops side by side as the merges' run as far as the bytes the runtime may
        // still take once the merges' loops have let theirs go hold them (SplitLoopsAtOnce).
        var split = new SplitRow[built.Length];
        free = RuntimeBytesFree();
        Assert.True(free >= SplitLoopBytes, SplitLoopsSaid(free));
        var splitLoops = SplitLoopsAtOnce(Environment.ProcessorCount, free);
        output.WriteLine($"the split loops run {splitLoops} at once over {Environment.ProcessorCount} threads, "
            + $"{free.ToString("N0", CultureInfo.InvariantCulture)} bytes free at {SplitLoopBytes.ToString("N0", CultureInfo.InvariantCulture)} a loop");
        Parallel.For(0, built.Length, new ParallelOptions { MaxDegreeOfParallelism = splitLoops }, j =>
        {
            var (configuration, each, scene) = built[j];
            var (points, lit) = LadderPoints(scene);
            var reference = traced[each.Name];
            var (first, light, rounds, settles, gain, store) = SplitLoop(scene, reference.Transport, points, lit);
            var (ratios, litLight) = ReadParts(scene, light, reference.Steady);
            split[j] = new(configuration, each, ReadParts(scene, first, reference.First).Parts, ratios, rounds, settles, gain,
                LeakOf(scene, ratios, litLight, light, lit), store);
        });
        foreach (var r in split)
            output.WriteLine($"{r.Configuration}, {r.Scene.Name}, split, {string.Join(", ", r.First.Select(q => q.Said))} after one gather, "
                + $"{string.Join(", ", r.Ratios.Select(q => q.Said))} at the steady state in {r.Rounds} rounds, leak {Invariant(r.Leak, "0.00000")}, "
                + $"at most {string.Join(", ", r.Store.Refused)} probes refused by cascade at a frame past a round's first {SplitFirstFrames}");
        foreach (var r in rows)
            output.WriteLine($"{r.Configuration}, {r.Scene.Name}, {r.Merge}, {string.Join(", ", r.First.Select(q => q.Said))} after one gather, "
                + $"{string.Join(", ", r.Ratios.Select(q => q.Said))} at the steady state in {r.Rounds} rounds, gain {Invariant(r.Gain, "0.000")}, "
                + $"leak {Invariant(r.Leak, "0.00000")}");

        // Each merge at each configuration over the scenes the standing is read over, at the
        // steady state.
        var standing = configurations.SelectMany(configuration => merges.Select(merge =>
        {
            var own = rows.Where(r => r.Configuration == configuration && r.Merge == merge && !r.Scene.HeldOut).ToArray();
            var held = rows.Single(r => r.Configuration == configuration && r.Merge == merge && r.Scene.HeldOut);
            var distances = own.SelectMany(r => r.Distances).ToArray();
            return new Standing(configuration, merge, distances.Average(), distances.Max(), own.Max(r => r.Leak), own.Average(r => r.Steps),
                own.Average(r => r.Reads), own.Max(r => r.Gain), held);
        }).OrderBy(s => s.Mean)).ToArray();
        // A merge stands on top where it stands above every other at every configuration.
        var top = merges.Where(m => configurations.All(c =>
        {
            var at = standing.Where(s => s.Configuration == c).ToArray();
            var own = at.Single(s => s.Merge == m);
            return at.All(b => b.Merge == m || own.Above(b));
        })).ToArray();

        var table = new StringBuilder();
        table.AppendLine("| Configuration | Merge | Mean distance | Worst part | Leak | Steps a texel | Reads a texel | Most gain a round | Stands above | Held out, mean and worst |");
        table.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
        foreach (var s in standing)
        {
            var above = standing.Where(b => b.Configuration == s.Configuration && b.Merge != s.Merge && s.Above(b))
                .Select(b => MergeName(b.Merge).Split(',')[0]).ToArray();
            table.AppendLine($"| {ConfigurationName(s.Configuration)} | {MergeName(s.Merge)} | {Invariant(s.Mean, "0.000")} | {Invariant(s.Worst, "0.000")} | "
                + $"{Invariant(s.Leak, "0.00000")} | {Invariant(s.Steps, "0.0")} | {Invariant(s.Reads, "0.0")} | {Invariant(s.Gain, "0.000")} | "
                + $"{(above.Length == 0 ? "none" : string.Join(", ", above))} | {Invariant(s.Held.Mean, "0.000")} and {Invariant(s.Held.Worst, "0.000")} |");
        }
        var verdict = top.Length == 1
            ? $"The merge {MergeName(top[0])}, stands above every other at every configuration and is the default."
            : "No merge stands above every other at every configuration, so the default stays the merge at the ray's end, `MergeAtRayEnd`.";

        var (counted, heldOut) = (scenes.Count(x => !x.HeldOut), scenes.Count(x => x.HeldOut));
        var file = new StringBuilder();
        file.AppendLine("# The ladder of merges");
        file.AppendLine();
        foreach (var line in Wrapped(
            $"Measured on {DateTime.UtcNow:yyyy-MM-dd} on the tree of {TreeCommit()}, every merge the passes take by name (`IMerge`) run over "
            + $"{scenes.Length} scenes on the CPU at {configurations.Length} configurations, as `dotnet test RadianceCascades.Tests` writes it with "
            + "`RC_LADDER` naming this file. The module's configuration is its tests' chain of four levels in one cascade of the field of 64 cells "
            + "of 0.25. An engine's is one an engine binds the passes at, five levels of 8 probes a side every 8 cells of the field's five cascades "
            + "of 64 cells from 0.125, the finest two traced at 16 texels a side and read at 8, every ray from its probe to four times its spacing "
            + "but the last two's to the field's diagonal, each point gathered from the finest level about it."))
            file.AppendLine(line);
        file.AppendLine();
        foreach (var line in Wrapped(
            "Each merge runs to a steady state of the bounce. A round runs the whole chain with every hit taking its surface's own light and what "
            + "the surface reflects of the light the probes gave it the round before, gathered at a cell of a grid over the scene's surfaces, "
            + $"every surface reflecting {Invariant(Albedo, "0.0")} of it but a black one and the lintel's room's {Invariant(LintelAlbedo, "0.000")}, "
            + "and nothing kept past that one round. The light traced to the points follows the same rounds over the same cells by tracing "
            + $"alone. Each loop stops at the first round that changes its points' light by under a hundredth, or at the {MostRounds}th."))
            file.AppendLine(line);
        file.AppendLine();
        foreach (var line in Wrapped(
            "A part of a scene is read as the light its points take over the light traced to them, after one gather and at the steady state, "
            + "and its distance is the steady state's ratio's logarithm taken whole, 0.105 a tenth over or under. A part the scene sets as shaded, "
            + "one that takes of a lamp's light only what the lit surfaces about it send back, as the shadow and the wall's back behind the thin "
            + $"wall beside a lamp, or one whose traced light on the mean is under {Invariant(DimShare, "0.00")} of the scene's lit light, the light "
            + "traced on the mean over the points of its parts not so read, is read instead as its light on the mean as a share of the lit light, with the trace's own share beside it, and has no "
            + "distance, since a ratio against a trace near none would stand for the whole ladder's mean. The gain a round is the change "
            + "a loop's last round makes over the change of the round before, the factor a bounce multiplies an error by. The leak is the most "
            + "at the steady state of the light the dark room takes through a wall of one cell beside the lit one and of a part read as a share, "
            + "each as a share of the scene's lit light. "
            + "The cost is a texel's steps past its ray's end, the per-probe stage's steps among them, and its reads of the probes above, a "
            + "texel's light, its share of the sky or a reach texel, on the mean over every level's texels. A merge stands above another at a "
            + "configuration where it is nearer on the mean and no worse in its worst part, its leak and its steps and reads together, over the "
            + $"{counted} scenes, and the one standing above every other at every configuration is the default. The last "
            + $"{(heldOut == 1 ? "scene is" : $"{heldOut} scenes are")} held out of the standing and read apart, since no merge is tuned on it."))
            file.AppendLine(line);
        file.AppendLine();
        file.AppendLine("## Standing");
        file.AppendLine();
        file.Append(table);
        file.AppendLine();
        file.AppendLine(verdict);
        file.AppendLine();
        file.AppendLine("## Each scene");
        file.AppendLine();
        file.AppendLine("| Configuration | Scene | Merge | Each part's ratio after one gather | Each part's ratio at the steady state | Rounds | Gain a round "
            + "| Mean distance | Worst part | Leak | Steps a texel | Reads a texel |");
        file.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|");
        string Each(LadderRow r, PartRead[] reads) => string.Join(", ", r.Scene.Parts.Select((part, p) => $"{part.Name} {reads[p].Said}"));
        foreach (var r in rows)
            file.AppendLine($"| {ConfigurationName(r.Configuration)} | {r.Scene.Name} | {MergeName(r.Merge)} | {Each(r, r.First)} | {Each(r, r.Ratios)} | "
                + $"{(r.Settles ? r.Rounds.ToString(CultureInfo.InvariantCulture) : $"{r.Rounds}, unsettled")} | {Invariant(r.Gain, "0.000")} | "
                + $"{Invariant(r.Mean, "0.000")} | {Invariant(r.Worst, "0.000")} | {(r.Leaks ? Invariant(r.Leak, "0.00000") : "")} | "
                + $"{Invariant(r.Steps, "0.0")} | {Invariant(r.Reads, "0.0")} |");
        file.AppendLine();
        file.AppendLine("## The traced loop");
        file.AppendLine();
        file.AppendLine("| Scene | Cells | Rounds | Gain a round |");
        file.AppendLine("|---|---|---|---|");
        foreach (var each in scenes)
            file.AppendLine($"| {each.Name} | {traced[each.Name].Transport.Cells.Length} | {traced[each.Name].Rounds} | {Invariant(traced[each.Name].Gain, "0.000")} |");

        // The vestibule's walls round by round, which an engine's frames from none are set beside.
        var vestibule = scenes.Single(x => x.Name.StartsWith("a vestibule", StringComparison.Ordinal));
        var walls = vestibule.Parts.Select((part, p) => (part.Name, p)).Where(x => x.Name.StartsWith("wall", StringComparison.Ordinal)).Select(x => x.p).ToArray();
        var vestibuleRows = rows.Where(r => r.Scene == vestibule).ToArray();
        var most = vestibuleRows.Max(r => r.EachRound.Count);
        float Walls(float[] parts) => walls.Sum(p => parts[p]);
        file.AppendLine();
        file.AppendLine("## The vestibule round by round");
        file.AppendLine();
        file.AppendLine("Its two walls' light each round over the first round's, traced and by each merge.");
        file.AppendLine();
        file.AppendLine($"| Configuration | Merge | {string.Join(" | ", Enumerable.Range(1, most))} |");
        file.AppendLine($"|---|---|{string.Concat(Enumerable.Repeat("---|", most))}");
        string RoundByRound(List<float[]> rounds) => string.Join(" | ", Enumerable.Range(0, most).Select(k => k < rounds.Count ? Invariant(Walls(rounds[k]) / Walls(rounds[0]), "0.000") : ""));
        file.AppendLine($"| every one | traced | {RoundByRound(traced[vestibule.Name].EachRound.Select(round => ByPart(vestibule, round)).ToList())} |");
        foreach (var r in vestibuleRows)
            file.AppendLine($"| {ConfigurationName(r.Configuration)} | {MergeName(r.Merge)} | {RoundByRound(r.EachRound)} |");
        SplitSection(file, split, rows, standing, top.Length == 1 ? top[0] : Merge.AtRayEnd);
        // The corridor walked at each configuration by each merge, and at an engine's by reach
        // sight with its levels and then its field held still.
        (Configuration Configuration, Merge Merge, Still Still)[] walked =
        [
            .. configurations.SelectMany(c => merges.Select(m => (c, m, Still.None))),
            (Configuration.Engine, Merge.ByReachSight, Still.Levels), (Configuration.Engine, Merge.ByReachSight, Still.Field),
        ];
        var walks = walked.Select(w => (w.Configuration, w.Merge, w.Still, Swings: CorridorSwings(CorridorWalk(w.Configuration, w.Merge, CorridorEyes(w.Configuration), w.Still))))
            .ToArray();
        var splitWalks = configurations.Select(c => (Configuration: c, Swings: CorridorSwings(CorridorSplitWalk(c, CorridorEyes(c)).Walk))).ToArray();
        file.AppendLine();
        file.AppendLine("## The corridor walked");
        file.AppendLine();
        foreach (var line in Wrapped(
            "A corridor along x, 2.5 wide and 3.5 high inside, its walls fixed, under a sun through a gap 2 wide across its roof and a lamp "
            + "in the roof beside it, its points on the floor and on one wall from -6 to 6. The eye walks along it in quarter steps, from -8 to "
            + "8 at an engine's configuration, the field's cascades and the levels snapped to their spacing about it, and from -4 to 4 at the "
            + "module's, its levels snapped about it in the field's one cascade, which holds still. Each point is gathered from the finest level "
            + "about it within half its spacing past its edge probes. The swing is each point's light at every eye over its mean over the walk, "
            + "taken whole, and the step each step's change over that mean, each the worst and the 99th part. At an engine's configuration by "
            + "reach sight the walk is read again with the levels and then the field held still about its middle. On the split probes the store "
            + $"runs {CorridorSplitWarm} frames at the first eye and {CorridorSplitFrames} at each step after, its cascades on grids fixed in the world, "
            + "the points it sees the corridor's faces within 16 of the eye along it."))
            file.AppendLine(line);
        file.AppendLine();
        file.AppendLine("| Configuration | Merge | Held still | Worst swing | Swing at the 99th part | Worst step | Step at the 99th part |");
        file.AppendLine("|---|---|---|---|---|---|---|");
        foreach (var w in walks)
        {
            var held = w.Still switch { Still.Field => "the field", Still.Levels => "the levels", _ => "nothing" };
            var row = $"| {ConfigurationName(w.Configuration)} | {MergeName(w.Merge)} | {held} | {Invariant(w.Swings.Worst, "0.000")} | "
                + $"{Invariant(w.Swings.Part, "0.000")} | {Invariant(w.Swings.WorstStep, "0.000")} | {Invariant(w.Swings.StepPart, "0.000")} |";
            file.AppendLine(row);
            output.WriteLine(row);
        }
        foreach (var w in splitWalks)
        {
            var row = $"| {ConfigurationName(w.Configuration)} | {SplitMergeName} | nothing | {Invariant(w.Swings.Worst, "0.000")} | "
                + $"{Invariant(w.Swings.Part, "0.000")} | {Invariant(w.Swings.WorstStep, "0.000")} | {Invariant(w.Swings.StepPart, "0.000")} |";
            file.AppendLine(row);
            output.WriteLine(row);
        }
        // The cones' section, which their own reading writes, is kept as it stands.
        File.WriteAllText(path, file.ToString() + KeptConeSection(path));

        // The README's table under its ladder's heading takes the standing in place of the last.
        var readme = Path.Combine(Repository.Root, "README.md");
        var lines = File.ReadAllLines(readme).ToList();
        var heading = lines.IndexOf("## The ladder of merges");
        var start = heading < 0 ? -1 : lines.FindIndex(heading, l => l.StartsWith("| Configuration |", StringComparison.Ordinal)
            || l.StartsWith("| Merge |", StringComparison.Ordinal));
        if (start >= 0)
        {
            var end = lines.FindIndex(start, l => !l.StartsWith('|'));
            lines.RemoveRange(start, (end < 0 ? lines.Count : end) - start);
            lines.InsertRange(start, table.ToString().TrimEnd('\n').Split('\n'));
            // The line after the table and a blank one says which merge is the default.
            var said = start + table.ToString().TrimEnd('\n').Split('\n').Length + 1;
            if (said < lines.Count && (lines[said].StartsWith("The merge ", StringComparison.Ordinal) || lines[said].StartsWith("No merge stands", StringComparison.Ordinal)))
                lines[said] = verdict;
            File.WriteAllText(readme, string.Join('\n', lines) + "\n");
        }
        output.WriteLine(file.ToString());
        Assert.True(rows.Length == configurations.Length * merges.Length * scenes.Length && split.Length == configurations.Length * scenes.Length,
            "every merge and the split store read every scene at every configuration");
        // The split store's pools above the finest hold every probe a scene's points read and the
        // probes above lending them light past a round's first frames (SplitStoreShape.PoolProbes).
        // The finest pool holds the store's slots, which an engine sets, and the court lit in a
        // strip asks for more probes of the finest than the 8,192 of the ladder's shape hold.
        var refusing = split.Where(r => r.Store.Refused.Skip(1).Any(n => n > 0)).ToArray();
        Assert.True(refusing.Length == 0, string.Join("; ", refusing.Select(r => $"at {r.Configuration}'s configuration {r.Scene.Name} refuses "
            + $"at most {string.Join(", ", r.Store.Refused)} probes by cascade at a frame past a round's first {SplitFirstFrames}")));
    }
}
