using System.Numerics;
using Xunit;

namespace RadianceCascades.Tests;

public sealed partial class ProbeMergeTests
{
    // The open box under a sky of 1, its faces sending no light, seen for 8 frames at the module's
    // configuration and an engine's, each lit point seen by 16 by 16 points and by 4 by 4 over its
    // quarter of a cell, and then closed by its lid, the lid's box given as the frame's change.
    // Each way whose rays may cross the lid lets what it kept go (keepSplitLight with changes), so
    // the floor's gather, all of which the sky lit, reads under 0.002 of the open floor's at each
    // of the 16 frames after where RC_LADDER is set, as in the ladder's run, and of the 8 after
    // elsewhere, as in the build's run. Where RC_LADDER is set the store keeping each way's history
    // is read beside it, whose ways the lid cuts hold the open frames' rays as a share of all they
    // took and whose ways past the lid take no ray after it (RC_LADDER=.github/LADDER.md dotnet
    // test RadianceCascades.Tests --filter FullyQualifiedName~A_Room_Closed_After).
    [CpuKernelFact]
    public void A_Room_Closed_After_Being_Seen_Open_On_The_Split_Probes_Given_Its_Lid_Drops_The_Sky_It_Saw_At_Once()
    {
        const float o = 4 + Wall;
        (Vector3, Vector3)[] openBoxes =
        [
            (new(-o, -1.5f, -o), new(o, 0, o)), (new(4, 0, -o), new(o, 8, o)), (new(-o, 0, -o), new(-4, 8, o)),
            (new(-4, 0, 4), new(4, 8, o)), (new(-4, 0, -o), new(4, 8, -4)),
        ];
        static float None(Vector3 p) => 0;
        var finest = new Level(new(-3.5f, 0.5f, -3.5f), 1, 8, 8, 8, NearTexels, 2);
        (string, (Vector3, Vector3)[])[] parts =
            [("floor", Grid(new(-3, 0.25f, -3), Vector3.UnitX, 7, Vector3.UnitZ, 7, Vector3.UnitY)), ("walls", RoomWalls(1, 2, 4, 0.25f))];
        var openScene = BoxScene("the open box", openBoxes, None, 1, finest, parts, center: new Vector3(0, 4, 0));
        var closedScene = BoxScene("the closed box", LampBoxes, None, 1, finest, parts, center: new Vector3(0, 4, 0));
        var whole = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("RC_LADDER"));
        var cases = (from configuration in new[] { Configuration.Module, Configuration.Engine }
                     from dense in new[] { 16, 4 }
                     from given in whole ? new[] { true, false } : [true]
                     select (configuration, dense, given)).ToArray();
        var (Open, Closed) = (8, whole ? 16 : 8);
        var read = new (string Said, bool Holds)[cases.Length];
        Parallel.For(0, cases.Length, j =>
        {
            var (configuration, dense, given) = cases[j];
            var scene = configuration == Configuration.Module ? openScene : openScene.AtEngine!();
            var shut = configuration == Configuration.Module ? closedScene : closedScene.AtEngine!();
            var (points, lit) = LadderPoints(scene);
            (Vector3, Vector3)[] all = [.. points.Select(p => (scene.Bounce!.From(p.Item1), p.Item2))];
            var seen = SplitRun.Floats([.. points[..lit].SelectMany(p =>
            {
                var (u, v) = Basis(p.Item2);
                return Enumerable.Range(0, dense * dense).Select(q => (scene.Bounce!.From(p.Item1 + 0.25f * (((q % dense + 0.5f) / dense - 0.5f) * u
                    + ((q / dense + 0.5f) / dense - 0.5f) * v)), p.Item2));
            })]);
            Vector4[] field = scene.Setting.FieldCascades ?? [new(Corner, Cell)];
            var store = new SplitRun(CorridorSplitShape, all, CellLightBy(None), scene.Setting.SkyLight)
            {
                FieldCellLight = scene.Setting.FieldCascades is not null && !scene.Setting.LightByPlace,
            };
            store.Field(scene.Eye, field, scene.Cells);
            store.Seen(seen);
            var floor = parts[0].Item2.Length;
            store.Frames(Open);
            var open = store.Gather()[..floor].Average();
            var rays = store.Rays / (float)Math.Max(store.Asked(), 1);
            store.Field(scene.Eye, field, shut.Cells);
            if (given)
                store.Changed((new(-o, 8, -o), new(o, 8 + Wall, o)));
            var after = new float[Closed];
            for (int f = 0; f < Closed; f++)
            {
                store.Frames(1);
                after[f] = store.Gather()[..floor].Average() / open;
            }
            read[j] = ($"{configuration}'s {(given ? "given the lid" : "keeping its history")} at {rays:0} rays a finest probe a frame reads "
                + $"{after[0]:0.0000} of the open floor's {open:0.000} at frame 1, {after[3]:0.0000} at 4 and {after[^1]:0.0000} at "
                + $"{Closed}", !given || after.Max() < 0.002f);
        });
        var said = string.Join("; ", read.Select(r => r.Said));
        output.WriteLine(said);
        Assert.True(read.All(r => r.Holds), said);
    }
}
