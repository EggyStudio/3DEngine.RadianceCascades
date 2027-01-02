using System.Numerics;
using System.Runtime.InteropServices;

namespace RadianceCascades;

/// <summary>
/// A box of the world in which a walk through the store reads something else than before, as the
/// Slang <c>VoxelLightBox</c>.
/// </summary>
/// <param name="Low">Its corner toward the lower end of each axis.</param>
/// <param name="High">Its corner toward the upper end of each axis.</param>
/// <param name="Margin">How much wider on each side a link's way is held against it.</param>
/// <param name="Copy">
/// One more than the number of the copy that went on in it and changed nothing else, or
/// <see cref="Several"/>, and 0 for a change of the store and a copy that came or went. The box of
/// a copy holds every place it took since it was named last and not its two ends alone.
/// </param>
public readonly record struct VoxelLightBox(Vector3 Low, Vector3 High, float Margin, uint Copy = 0)
{
    /// <summary>
    /// The <see cref="Copy"/> of a box in which several copies went on, as the Slang
    /// <c>VoxelLightSeveral</c>.
    /// </summary>
    public const uint Several = uint.MaxValue;
}

/// <summary>
/// A lamp whose light the bounces take, a point that shines alike to all sides.
/// </summary>
/// <param name="Place">Its place in the world.</param>
/// <param name="Light">
/// Its light in this frame, what a face of a unit's area a unit off takes of it where it faces the
/// lamp.
/// </param>
/// <param name="Size">
/// How far about its place the faces of the store are its own and stop none of its light, 0 for a
/// lamp that has none.
/// </param>
/// <param name="Most">
/// The greatest part of a color its light may come to, by which the cells choose the lamps they
/// ask, or 0 for that of <paramref name="Light"/> as the lamp comes. One that is switched off when
/// it comes gives it, so that its light is there at once when it goes on.
/// </param>
public readonly record struct VoxelLamp(Vector3 Place, Vector3 Light, float Size = 0, float Most = 0);

/// <summary>
/// One of the four frames in which the light looks for the links a change crosses and the ends
/// whose lights it moved, as the Slang <c>VoxelLightTurn</c>.
/// </summary>
/// <param name="Part">Which of the turn's frames it is, from 0.</param>
/// <param name="Boxes">
/// What changed in the store, <see cref="VoxelLightChanges.MostBoxes"/> at most, in a list that is
/// filled anew by the next call of <see cref="VoxelLightChanges.Next"/>.
/// </param>
/// <param name="Sun">Whether the sun moved or came.</param>
/// <param name="SunBack">
/// Whether the sun came back to where it stood, for which the ends alone ask that took a place
/// while it was gone.
/// </param>
/// <param name="Lamps">
/// Whether a lamp did either, which <see cref="VoxelLightChanges.WriteLamps"/> says of each.
/// </param>
/// <param name="Opens">
/// Whether more changed than in the turn that ran in the frame before, if one did, so the frames
/// after it send all the rays.
/// </param>
/// <param name="Moves">Whether nothing changed but the places of copies that stood before.</param>
public readonly record struct VoxelLightTurn(int Part, IReadOnlyList<VoxelLightBox> Boxes, bool Sun, bool SunBack, bool Lamps, bool Opens, bool Moves)
{
    /// <summary>
    /// The box about all <see cref="Boxes"/> with the widest of their margins, as the Slang
    /// <c>IVoxelLightBoxes</c> gives it. What lies far from it lies far from each.
    /// </summary>
    public VoxelLightBox About
    {
        get
        {
            if (Boxes.Count == 0)
                return default;
            var about = Boxes[0];
            for (int b = 1; b < Boxes.Count; b++)
                about = new(Vector3.Min(about.Low, Boxes[b].Low), Vector3.Max(about.High, Boxes[b].High), MathF.Max(about.Margin, Boxes[b].Margin));
            return about with { Copy = 0 };
        }
    }
}

/// <summary>
/// Gathers what changed in the voxel store and among the lights into turns of four frames, by which
/// the light in the store's cells sends the rays again that the change touches and no others.
/// </summary>
/// <remarks>
/// <para>
/// A link of the light is sent once, and an end keeps which of its places a light reaches, so what
/// changes later has to be named. An engine names a box by <see cref="Add"/> where a walk reads
/// something else than before, which is so where a face came, went or changed its color and where a
/// place is filled for the first time. It leaves out what comes into a finer level as the eye moves
/// where a coarser one held the same faces, what falls out of the last level and what was empty and
/// stays so. The lights are compared by <see cref="Next"/> itself.
/// </para>
/// <para>
/// A box as wide as the thing that changed marks the links that meet the thing and those that lead
/// to a face beside it. One as wide as the store's region about it may mark ten times as many, each
/// of which costs a ray.
/// </para>
/// <para>
/// An engine keeps one of these beside each light and makes both anew together.
/// </para>
/// </remarks>
/// <param name="store">
/// The store's shape, of <see cref="VoxelLightShape.MostLevels"/> levels at most.
/// </param>
/// <exception cref="ArgumentException">The store has more levels.</exception>
public sealed class VoxelLightChanges(VoxelStoreShape store)
{
    /// <summary>
    /// The most boxes of a turn, as the Slang <c>VoxelLightBoxes</c>.
    /// </summary>
    public const int MostBoxes = 8;

    /// <summary>
    /// The frames of a turn.
    /// </summary>
    public const int Frames = 4;

    private readonly VoxelStoreShape store = store.Levels <= VoxelLightShape.MostLevels ? store
        : throw new ArgumentException($"A light cell's key holds a level in 3 bits, the last of which tells a cell on a copy, so a store the light is kept in has {VoxelLightShape.MostLevels} levels at most and not {store.Levels}.", nameof(store));
    // A frame of a turn fills these and makes none.
    private readonly List<(Vector3 Low, Vector3 High, uint Copy)> waiting = new(MostBoxes + 1), boxes = new(MostBoxes);
    private readonly List<VoxelLightBox> named = new(MostBoxes);
    private readonly Lamp[] lamps = new Lamp[VoxelLightShape.Lamps];
    private Vector3? sunWay;
    private Noted sun;
    private bool began;
    private int part = Frames;
    private bool lit, opens, moves, stirs, stirred;

    // What is noted of a light, whether it stands in this frame, whether it moved or came back
    // since the last turn began, and whether it did for the turn that runs.
    private struct Noted
    {
        public bool Stands, Moved, Back, Goes, Returns;

        public readonly bool Waits => Moved || Back;
    }

    // A lamp as it is handed in this frame, with the place it was last asked from and the most it
    // was taken for.
    private struct Lamp
    {
        public VoxelLamp Now;
        public Vector3 Place;
        public float Most;
        public bool Known;
        public Noted Noted;
    }

    // How many times brighter than it was taken for a lamp grows before the cells weigh it anew.
    private const float Brighter = 1.5f;

    /// <summary>
    /// One more than the index of the last lamp that stands, for the Slang
    /// <c>VoxelLightFrame.lamps</c>.
    /// </summary>
    public int LampCount { get; private set; }

    /// <summary>
    /// How far the sun turns before its shadows are asked for again, in degrees, 0.5 by default,
    /// its own width.
    /// </summary>
    public float SunStep { get; init; } = 0.5f;

    /// <summary>
    /// How far a lamp goes before its shadows are asked for again, a finest cell of the store by
    /// default. Its light, distance and angle are taken as they stand in every frame.
    /// </summary>
    public float LampStep { get; init; } = store.Finest;

    /// <summary>
    /// Whether the next call of <see cref="Next"/> may start a turn, which takes all that was named
    /// before it. What moves in every frame is named then and not in the frames between
    /// (<see cref="VoxelCopies.Tell"/>).
    /// </summary>
    public bool Starts => part >= Frames;

    /// <summary>
    /// Names a box in which the store changed. Past <see cref="MostBoxes"/> the two whose common
    /// box adds the least face are taken as one.
    /// </summary>
    public void Add(Vector3 low, Vector3 high)
    {
        stirs = true;
        Name(low, high, 0);
    }

    /// <summary>
    /// Names the box of the places a copy stood at that went on and changed nothing else.
    /// </summary>
    internal void Move(Vector3 low, Vector3 high, int copy) => Name(low, high, (uint)copy + 1);

    private void Name(Vector3 low, Vector3 high, uint copy)
    {
        (low, high) = (Vector3.Min(low, high), Vector3.Max(low, high));
        foreach (var box in waiting)
            if (box.Copy is 0 && Vector3.Min(box.Low, low) == box.Low && Vector3.Max(box.High, high) == box.High)
                return;
        waiting.Add((low, high, copy));
        if (waiting.Count <= MostBoxes)
            return;
        var (first, second, least) = (0, 1, float.MaxValue);
        for (int i = 0; i < waiting.Count; i++)
            for (int j = i + 1; j < waiting.Count; j++)
            {
                float more = Face(Both(waiting[i], waiting[j])) - Face(waiting[i]) - Face(waiting[j]);
                if (more < least)
                    (first, second, least) = (i, j, more);
            }
        waiting[first] = Both(waiting[first], waiting[second]);
        waiting.RemoveAt(second);
    }

    /// <summary>
    /// The turn a frame is part of, or null where nothing changed, called once a frame before the
    /// light's passes with the corner of each level's box, the way to the sun and the lamps, null
    /// for one that does not stand. What is named during a turn waits for the next one. A lamp
    /// keeps its index while it is gone, since another one there counts as one that moved.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// There are more lamps than <see cref="VoxelLightShape.Lamps"/>.
    /// </exception>
    public VoxelLightTurn? Next(IReadOnlyList<Vector3> corners, Vector3? sunWay, IReadOnlyList<VoxelLamp?> lamps)
    {
        if (lamps.Count > this.lamps.Length)
            throw new ArgumentException($"The light takes {this.lamps.Length} lamps at most and not {lamps.Count}.", nameof(lamps));
        LampCount = 0;
        bool waits = false;
        for (int l = 0; l < this.lamps.Length; l++)
        {
            ref var held = ref this.lamps[l];
            if (l < lamps.Count && lamps[l] is { } lamp)
            {
                float most = MathF.Max(lamp.Most, MathF.Max(lamp.Light.X, MathF.Max(lamp.Light.Y, lamp.Light.Z)));
                bool moves = !held.Known || Vector3.Distance(lamp.Place, held.Place) >= LampStep || most > Brighter * held.Most;
                if (moves)
                    (held.Known, held.Place, held.Most) = (true, lamp.Place, most);
                held.Now = lamp;
                Note(ref held.Noted, true, moves);
                LampCount = l + 1;
            }
            else
                Note(ref held.Noted, false, false);
            waits |= held.Noted.Waits;
        }
        bool turned = Turned(this.sunWay, sunWay);
        Note(ref sun, sunWay is not null, turned);
        if (turned)
            this.sunWay = sunWay;
        // A light with no cell yet has asked no lamp.
        if (!began)
        {
            (began, waits) = (true, false);
            (sun.Moved, sun.Back) = (false, false);
            for (int l = 0; l < LampCount; l++)
                (this.lamps[l].Noted.Moved, this.lamps[l].Noted.Back) = (false, false);
        }
        if (part >= Frames)
        {
            if (waiting.Count == 0 && !waits && !sun.Waits)
            {
                stirred = false;
                if (lit)
                    Begin();
                return null;
            }
            // What a copy that goes on asks for comes to little at a time, so it opens no turn.
            bool more = stirs || waits || sun.Waits;
            Begin();
            (part, opens, moves, stirred, stirs) = (0, more && !stirred, !more, more, false);
            boxes.Clear();
            boxes.AddRange(waiting);
            waiting.Clear();
        }
        named.Clear();
        foreach (var box in boxes)
            named.Add(new(box.Low, box.High, MarginOf(box, corners), box.Copy));
        return new(part++, named, sun.Goes, sun.Returns, lit, opens, moves);
    }

    /// <summary>
    /// Writes the lamps' table as the last call of <see cref="Next"/> found them, two rows of four
    /// floats each, which the Slang <c>voxelLampOf</c> reads. An engine writes it in every frame.
    /// </summary>
    /// <param name="table">
    /// The table's bytes, <see cref="VoxelLightShape.LampBytes"/> at least.
    /// </param>
    public void WriteLamps(Span<byte> table)
    {
        var rows = MemoryMarshal.Cast<byte, Vector4>(table[..VoxelLightShape.LampBytes]);
        for (int l = 0; l < lamps.Length; l++)
        {
            ref var lamp = ref lamps[l];
            var noted = lamp.Noted;
            // The three bits and the size in steps of 1/1024 as one number, which a float holds to
            // the last bit up to a size of 2,047.
            int held = (noted.Stands ? 1 : 0) | (noted.Goes ? 2 : 0) | (noted.Returns ? 4 : 0) | (int)(Math.Clamp(lamp.Now.Size, 0, 2_047) * 1_024) << 3;
            rows[2 * l] = noted.Stands ? new(lamp.Now.Place, lamp.Most) : default;
            rows[2 * l + 1] = noted.Stands ? new(lamp.Now.Light, held) : default;
        }
    }

    // Hands what was noted of the lights to the turn that begins, or takes back what the last one
    // had. A light that is gone in this frame is asked by no end, so where the store changed or the
    // light had moved, what the ends hold of it is old and all ask once it is back.
    private void Begin()
    {
        lit = false;
        for (int l = 0; l < lamps.Length; l++)
        {
            ref var lamp = ref lamps[l];
            lamp.Known &= lamp.Noted.Stands || waiting.Count == 0 && !lamp.Noted.Moved;
            lit |= lamp.Noted.Waits;
            Hand(ref lamp.Noted);
        }
        if (!sun.Stands && (waiting.Count > 0 || sun.Moved))
            sunWay = null;
        Hand(ref sun);
    }

    private static void Hand(ref Noted light) =>
        (light.Goes, light.Returns, light.Moved, light.Back) = (light.Moved, light.Back, false, false);

    // Notes whether a light stands in this frame, and that it moved, since it went its step or came
    // for the first time, or came back to the place it kept.
    private static void Note(ref Noted light, bool stands, bool moves)
    {
        light.Moved |= moves;
        light.Back |= !moves && stands && !light.Stands;
        light.Stands = stands;
    }

    private bool Turned(Vector3? was, Vector3? way) =>
        way is { } to && (was is not { } from || Vector3.Dot(Vector3.Normalize(from), Vector3.Normalize(to)) <= MathF.Cos(SunStep * MathF.PI / 180));

    // A cell of the level after the widest a walk reads in the box, as an eye farther off walked it
    // before.
    private float MarginOf((Vector3 Low, Vector3 High, uint Copy) box, IReadOnlyList<Vector3> corners)
    {
        int level = 0;
        while (level < corners.Count - 1 && !Holds(corners[level], store.Side * store.CellOf(level), box))
            level++;
        return store.CellOf(level + 1);
    }

    private static bool Holds(Vector3 corner, float wide, (Vector3 Low, Vector3 High, uint Copy) box) =>
        Vector3.Min(corner, box.Low) == corner && Vector3.Max(corner + new Vector3(wide), box.High) == corner + new Vector3(wide);

    private static (Vector3 Low, Vector3 High, uint Copy) Both((Vector3 Low, Vector3 High, uint Copy) a, (Vector3 Low, Vector3 High, uint Copy) b) =>
        (Vector3.Min(a.Low, b.Low), Vector3.Max(a.High, b.High), a.Copy == b.Copy ? a.Copy : a.Copy is 0 || b.Copy is 0 ? 0 : VoxelLightBox.Several);

    private static float Face((Vector3 Low, Vector3 High, uint Copy) box)
    {
        var d = box.High - box.Low;
        return d.X * d.Y + d.Y * d.Z + d.Z * d.X;
    }
}
