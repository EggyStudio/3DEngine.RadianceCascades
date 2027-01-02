namespace RadianceCascades;

/// <summary>
/// The passes of the light kept in the voxel store's cells, in the order of a frame, each a
/// function of <c>rc_voxel_light.slang</c>. <see cref="Turn"/> to <see cref="Tie"/> run twice in a
/// frame, for what the pixels asked for and for the ends of the rays.
/// </summary>
public enum VoxelLightPass
{
    /// <summary>
    /// <c>turnVoxelLight</c>, one thread. It takes the turn and its boxes as <see cref="Renew"/>
    /// does, and a turn without boxes in a frame that has none.
    /// </summary>
    Turn,

    /// <summary><c>claimVoxelLights</c>, over the round's asks.</summary>
    Claim,

    /// <summary><c>makeVoxelLights</c>, over the round's asks.</summary>
    Make,

    /// <summary><c>tieVoxelLights</c>, over the round's asks.</summary>
    Tie,

    /// <summary>
    /// <c>renewVoxelLights</c>, in the frames of a <see cref="VoxelLightTurn"/> alone, over the
    /// ends in its first and, where the store changed, over the ends in its second and half of the
    /// view's cells in each of its last two.
    /// </summary>
    Renew,

    /// <summary><c>wantVoxelLinks</c>, over the pool.</summary>
    Want,

    /// <summary><c>cutVoxelLinks</c>, one thread.</summary>
    Cut,

    /// <summary><c>sendVoxelLinks</c>, over the pool.</summary>
    Send,

    /// <summary><c>chooseVoxelLamps</c>, over the asks of the lights.</summary>
    Choose,

    /// <summary><c>castVoxelLinks</c>, over the frame's rays.</summary>
    Cast,

    /// <summary><c>takeVoxelAsks</c>, over the asks of the lights.</summary>
    Take,

    /// <summary><c>shadeVoxelEnds</c>, over the places the lamps are asked from.</summary>
    Shade,

    /// <summary><c>listVoxelEnds</c>, over the ends.</summary>
    ListEnds,

    /// <summary><c>lightVoxelEnds</c> with <c>second</c> false, over the ends listed.</summary>
    LightEnds,

    /// <summary><c>lightVoxelEnds</c> with <c>second</c> true, over the ends listed.</summary>
    LightEndsAgain,

    /// <summary><c>listVoxelViews</c>, over the view's cells.</summary>
    ListViews,

    /// <summary><c>gatherVoxelViews</c>, over the view's cells listed.</summary>
    Gather,

    /// <summary><c>pickVoxelViews</c>, over the view's cells.</summary>
    Pick,

    /// <summary><c>mixVoxelViews</c> with <c>fine</c> false, over the wide cells picked.</summary>
    MixWide,

    /// <summary><c>mixVoxelViews</c> with <c>fine</c> true, over the fine cells picked.</summary>
    MixFine,

    /// <summary>
    /// <c>clearVoxelLooks</c>, <c>noteVoxelPixel</c>, <c>loadVoxelLooks</c> and
    /// <c>lightVoxelPixel</c> with a barrier on the group's memory after each, over the picture in
    /// groups of 8 by 8 pixels.
    /// </summary>
    Pixels,

    /// <summary><c>sweepVoxelLights</c>, over a fourth of the pool and the table.</summary>
    Sweep,
}

/// <summary>
/// A dispatch of a frame of the light.
/// </summary>
/// <param name="Pass">The pass it runs.</param>
/// <param name="GroupsX">The groups along x.</param>
/// <param name="GroupsY">The groups along y, 1 but for the picture's.</param>
public readonly record struct VoxelLightStep(VoxelLightPass Pass, int GroupsX, int GroupsY);
