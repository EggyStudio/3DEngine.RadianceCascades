namespace RadianceCascades.Tests;

// The places the tests hand the split cascades' kernels, taken against the eye as the frame holds
// it and worked in doubles, as an engine hands them (FrameOrigin.AtEye).
internal static class AgainstEye
{
    // A copy of values, two float4 a point or a box, the first's xyz a place and the second's too
    // where both is set, with those places taken against origin.
    public static float[] Places(float[] values, FrameOrigin origin, bool both)
    {
        var handed = (float[])values.Clone();
        for (int i = 0; i + 8 <= handed.Length; i += 8)
            for (int k = 0; k <= (both ? 4 : 0); k += 4)
                Take(handed, i + k, origin);
        return handed;
    }

    // Takes the place in the three floats of values from at against origin.
    public static void Take(float[] values, int at, FrameOrigin origin)
    {
        var place = origin.Against(values[at], values[at + 1], values[at + 2]);
        (values[at], values[at + 1], values[at + 2]) = (place.X, place.Y, place.Z);
    }
}
