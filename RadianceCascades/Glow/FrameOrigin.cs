using System.Numerics;

namespace RadianceCascades;

/// <summary>
/// The place a frame's places are taken against before the GPU sees them, in doubles, so a light
/// or a seen point far from the world's origin stands in numbers as small as its distance from this
/// place, and a float's step there is not the step between neighboring points.
/// </summary>
/// <remarks>
/// An engine that takes every place in world numbers gives <see cref="Zero"/>, against which every
/// place is as given.
/// </remarks>
/// <param name="X">The origin along x.</param>
/// <param name="Y">The origin along y.</param>
/// <param name="Z">The origin along z.</param>
public readonly record struct FrameOrigin(double X, double Y, double Z)
{
    /// <summary>The world's own origin, against which every place is as given.</summary>
    public static FrameOrigin Zero => default;

    /// <summary>The place given less the origin, worked in doubles.</summary>
    public Vector3 Against(Vector3 place) => new((float)(place.X - X), (float)(place.Y - Y), (float)(place.Z - Z));

    /// <summary>
    /// The place given in doubles less the origin, as an engine that keeps its world's places in
    /// doubles hands them, so a place far from the world's origin keeps its distance from this one
    /// to a float's step there.
    /// </summary>
    public Vector3 Against(double x, double y, double z) => new((float)(x - X), (float)(y - Y), (float)(z - Z));

    /// <summary>
    /// The origin of a frame whose eye stands at x, y and z in the world, this one along each axis
    /// where the eye lies within three quarters of step of it, and the whole multiple of step
    /// nearest the eye along each where it lies farther.
    /// </summary>
    /// <remarks>
    /// An engine hands the split cascades' places against an origin at whole multiples of
    /// <see cref="SplitStoreShape.OriginStep"/>, starting from <see cref="Zero"/>, and asks for the
    /// next each frame. An eye that crosses back and forth over the middle between two multiples,
    /// or over three quarters of a step from the origin, moves it once and no more, and the eye
    /// stays within three quarters of a step of it, 3,072 units at the default shape, so the places
    /// the passes are handed are no larger than that and the store's reach about the eye.
    /// </remarks>
    public FrameOrigin Following(double x, double y, double z, double step)
    {
        if (!(step > 0))
            throw new ArgumentOutOfRangeException(nameof(step), step, "takes a step above 0");
        double Along(double at, double eye) => Math.Abs(eye - at) > 0.75 * step ? Math.Round(eye / step) * step : at;
        return new(Along(X, x), Along(Y, y), Along(Z, z));
    }

    /// <summary>
    /// The whole steps of step this origin lies from the one given along each axis, which the
    /// Slang <c>moveSplitOrigin</c> moves the split store's probes by as the origin steps.
    /// </summary>
    public (int X, int Y, int Z) StepsFrom(FrameOrigin before, double step) =>
        ((int)Math.Round((X - before.X) / step), (int)Math.Round((Y - before.Y) / step), (int)Math.Round((Z - before.Z) / step));

    /// <summary>
    /// This origin moved by the eye a frame holds, the origin of every place but the eye's that an
    /// engine hands the split cascades' passes.
    /// </summary>
    /// <remarks>
    /// Taken against the eye, no place a pass reads lies farther from its origin than the store's
    /// reach about the eye, so a float keeps it as finely wherever the eye stands. The eye given
    /// is the float the frame holds, the Slang <c>SplitFrame</c>'s eye taken against this origin,
    /// so the passes, which work each probe's place out from that eye, and the places handed
    /// stand the distances apart they stand in the world, to a float's step at that distance.
    /// </remarks>
    public FrameOrigin AtEye(Vector3 eye) => new(X + eye.X, Y + eye.Y, Z + eye.Z);

    /// <summary>
    /// A world matrix with its translation taken against the origin, worked in doubles.
    /// </summary>
    public Matrix4x4 Against(Matrix4x4 world) => world with
    {
        M41 = (float)(world.M41 - X), M42 = (float)(world.M42 - Y), M43 = (float)(world.M43 - Z),
    };
}
