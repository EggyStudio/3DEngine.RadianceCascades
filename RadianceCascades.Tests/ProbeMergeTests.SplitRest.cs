using System.Numerics;
using Xunit;
using Xunit.Abstractions;

namespace RadianceCascades.Tests;

/// <summary>
/// The split store at rest, the rays, merges and facings a still scene leaves out, and the light it
/// gives after a change beside a store that never rests.
/// </summary>
public sealed partial class ProbeMergeTests
{
    public sealed class SplitRest(ITestOutputHelper output)
    {
        // The frames the stores run before the changes, past those a store is awake for after its
        // first (the Slang SplitRestFrames) by as many as most ways take to fill.
        private const int Settled = 256;

        // The frames at which the light of the store that merges every way is read, within those
        // every store is awake for.
        private const int Merges = 64;

        // The frames after a change the light is read at.
        private static readonly int[] After = [1, 8, 16];

        [CpuKernelFact]
        public void A_Split_Store_At_Rest_Follows_A_Lamp_And_A_Sky_As_One_That_Never_Rests_Where_It_Is_Told()
        {
            // A room 2 a side open to the sky, a lit square on a wall for its lamp, each surface
            // reflecting half of what the store gives its hits, its floor and the wall beside the
            // lamp's seen at 16 points a cell and read at a quarter of them, since a face no point
            // sees holds the light of the probes its hits happen to seed. One store rests as the
            // module has it, one never does, one that never does takes other draws by a later
            // frame's count, and one never rests and merges every way at every frame. The two that
            // never rest under other draws lie apart by the rays' noise, and a store at rest is
            // held to lie no farther from an awake one than that, after the lamp is switched off
            // and after the sky doubles, each told with its box. The sky doubled and told to no one
            // shows as little as a store at rest can take of it, read beside the first store alone.
            var (seen, points, cells) = (SplitRun.Floats(Faces(0, 32)), Faces(0, 16), Walls(Room(0, false, true, true)));
            static float Lamp(Vector3 p) => p.X > 0.95f && p.Y is > 0.5f and < 1.5f && MathF.Abs(p.Z) < 0.5f ? 2 : 0;
            var early = new float[4][];
            SplitRun Settle(int k, SplitRun store)
            {
                store.Field(new(0, 1, 0), [new(Corner, Cell)], cells);
                store.Seen(seen);
                store.LitByItself([.. Enumerable.Repeat(0.5f / MathF.PI, Size * Size * Size)]);
                store.Frames(Merges);
                early[k] = store.Gather();
                if (!store.MergesWhole)
                    store.Frames(Settled - Merges);
                return store;
            }
            var shape = new SplitStoreShape { Slots = 256, Cascades = 4 };
            var stores = new SplitRun[4];
            Parallel.For(0, stores.Length, k => stores[k] = Settle(k, k switch
            {
                0 => new(shape, points, CellLightBy(Lamp), 0.5f, new(Corner, Cell)) { RestFrames = 0 },
                1 => new(shape, points, CellLightBy(Lamp), 0.5f, new(Corner, Cell)) { RestFrames = 0, FirstFrame = 100_000 },
                2 => new(shape, points, CellLightBy(Lamp), 0.5f, new(Corner, Cell)),
                _ => new(shape, points, CellLightBy(Lamp), 0.5f, new(Corner, Cell)) { RestFrames = 0, MergesWhole = true },
            }));
            var settled = stores[..3].Select(s => s.Gather()).ToArray();
            static double Off(float[] a, float[] b) => Math.Sqrt(a.Zip(b).Average(q => (double)(q.First - q.Second) * (q.First - q.Second))) / a.Average();
            var (awake, rest) = (stores[0], stores[2]);
            var holds = rest.Rays < 0.25 * awake.Rays && rest.Merged() < 0.75 * awake.Merged() && awake.Merged() < 0.5 * awake.MergedAtMost()
                && rest.Faced() <= awake.Faced() && Off(settled[0], settled[2]) <= Off(settled[0], settled[1]) && Off(early[3], early[0]) < 1e-3;
            var said = $"{points.Length} points at frame {Settled} lie {Off(settled[0], settled[2]):0.0000} off an awake store's light at rest, {Off(settled[0], settled[1]):0.0000} "
                + $"under other draws and {Off(early[3], early[0]):0.00000} at frame {Merges} where only the ways with news merge, at {rest.Rays} rays, {rest.Merged()} ways merged and "
                + $"{rest.Faced()} probes' facings at rest against {awake.Rays}, {awake.Merged()} of {awake.MergedAtMost()} and {awake.Faced()} awake";
            // The changes, each on copies of the stores that never rest and of the one at rest.
            var changes = new (string Name, Action<SplitRun> Change, bool Told)[]
            {
                ("the lamp off", s => { s.Lit(CellLightBy(_ => 0f)); s.Changed((new(-1, 0, -1), new(1, 2, 1))); }, true),
                ("the sky doubled", s => { s.Sky(1); s.Changed((new(-64), new(64))); }, true),
                ("the sky doubled and untold", s => s.Sky(1), false),
            };
            var read = new float[changes.Length, 3, After.Length][];
            var rays = new int[changes.Length, 3];
            Parallel.For(0, changes.Length * 3, j =>
            {
                var (c, k) = (j / 3, j % 3);
                if (k == 1 && !changes[c].Told)
                    return;
                var store = new SplitRun(stores[k]);
                changes[c].Change(store);
                for (var (f, at) = (0, 0); f < After.Length; at = After[f++])
                {
                    store.Frames(After[f] - at);
                    if (f == 0)
                        rays[c, k] = store.Rays;
                    read[c, k, f] = store.Gather();
                }
            });
            for (int c = 0; c < changes.Length; c++)
            {
                var told = changes[c].Told;
                var row = Enumerable.Range(0, After.Length).Select(f => (Resting: Off(read[c, 0, f], read[c, 2, f]), Other: told ? Off(read[c, 0, f], read[c, 1, f]) : 0)).ToArray();
                // The share of the awake store's step the store at rest has taken by the last.
                var step = (read[c, 2, After.Length - 1].Average() - settled[2].Average()) / (read[c, 0, After.Length - 1].Average() - settled[0].Average());
                said += $", {changes[c].Name}, {string.Join(", ", row.Select((r, f) => $"{r.Resting:0.0000}{(told ? $" against {r.Other:0.0000}" : "")} at frame {After[f]}"))}, "
                    + $"{rays[c, 2]} rays at the first against {rays[c, 0]}, {step:0.00} of the step taken by the last";
                holds &= told ? row.All(r => r.Resting <= r.Other) && rays[c, 2] > 0.95 * rays[c, 0] : step < 0.5;
            }
            output.WriteLine(said);
            Assert.True(holds, said);
        }

        [CpuKernelFact]
        public void A_Room_First_Seen_Through_A_Door_From_One_At_Rest_Rests_Near_The_Light_Of_A_Store_That_Never_Rests()
        {
            // Two rooms open to the sky, a door in the wall between them and a lit square on the
            // far wall of each. The first is seen until its store rests, the door's floor with it
            // for a few frames, and then the second alone, whose finest probes are new under coarse
            // ones that rest on the first room's light. Each probe taken wakes those above it
            // (splitWakeAbove), so they take the rays of the second room's points, and the light of
            // the second at rest is held near that of a store of the same draws that never rests. A
            // coarse probe left at rest darkens a part of the wall and little of its mean.
            float Lamp(Vector3 p) => p.Y is > 0.5f and < 1.5f && MathF.Abs(p.Z) < 0.5f && (p.X < -0.95f || p.X > Beside + 0.95f) ? 2 : 0;
            HoldsAtRest("a room entered", Entered, 0.03, Beside, 0.5f, 0.5f, Walls(TwoRooms()), Lamp, store =>
            {
                store.Seen(SplitRun.Floats(Faces(0, 32)));
                store.Frames(First);
                store.Seen(SplitRun.Floats([.. Faces(0, 32), .. Door()]));
                store.Frames(8);
            });
        }

        [CpuKernelFact]
        public void A_Split_Store_At_Rest_Follows_A_Small_Lamp_That_Goes_Off_And_One_That_Moves_Past_Its_Box()
        {
            // The two rooms with a small lamp in the first, near its far wall, and a lit square in
            // the second. Its box covers a part of the first room, and the walls past it hold the
            // light its lit ones send on. The lamp goes off once, and the ways that rest there find
            // the light gone by their looks (the Slang SplitLookFrames) or keep it for good, so the
            // light of each face is held near that of a third store, which never held the lamp.
            // The wall of the second room is lit from its right, and its right half less its left
            // is held near that store's in the light of both stores the lamp went off in, since
            // points that count unequally while the ways fill shift the light along the wall. Then
            // the lamp moves at every frame, and the store rests where its light does not reach, at
            // fewer rays and the light of a store that never rests.
            const float reach = 0.6f;
            static Vector3 Place(int f) => new(-0.4f - 0.3f * MathF.Cos(f * MathF.PI / 32), 1, 0.3f * MathF.Sin(f * MathF.PI / 32));
            static float[] Light(Vector3? lamp) => CellLightBy(p =>
            {
                var far = lamp is { } at ? MathF.Min((p - at).LengthSquared() / (reach * reach), 1) : 1;
                return (p.X > Beside + 0.7f && p.Y is > 0.5f and < 1.5f && MathF.Abs(p.Z) < 0.5f ? 1 : 0) + 4 * (1 - far) * (1 - far) / (far * reach * reach + 0.1f);
            });
            (Vector3, Vector3)[] points = [.. Faces(0, 16), .. Faces(Beside, 16)];
            var (seen, cells) = (SplitRun.Floats([.. Faces(0, 32), .. Faces(Beside, 32), .. Door()]), Walls(TwoRooms()));
            var stores = new SplitRun[3];
            Parallel.For(0, 3, k =>
            {
                var shape = new SplitStoreShape { Slots = 1024, Cascades = 4 };
                stores[k] = k == 1 ? new(shape, points, Light(Place(0)), 0.2f, new(Corner, Cell))
                    : new(shape, points, Light(k == 0 ? Place(0) : null), 0.2f, new(Corner, Cell)) { RestFrames = 0 };
                stores[k].Field(new(0, 1, 0), [new(Corner, Cell)], cells);
                stores[k].LitByItself([.. Enumerable.Repeat(0.5f / MathF.PI, Size * Size * Size)]);
                stores[k].Seen(seen);
                stores[k].Frames(First);
            });
            var (read, rays, never) = (new float[4][], new int[4], new float[points.Length]);
            Parallel.For(0, 5, j =>
            {
                if (j == 4)
                {
                    // The third store's light, the mean of a gather at each eighth frame after.
                    for (int f = 8; f <= Followed; f += 8)
                    {
                        stores[2].Frames(8);
                        var light = stores[2].Gather();
                        for (int k = 0; k < never.Length; k++)
                            never[k] += light[k] * 8 / Followed;
                    }
                    return;
                }
                var store = new SplitRun(stores[j % 2]);
                for (int f = 1; f <= Followed; f++)
                {
                    if (j < 2 && f == 1)
                    {
                        store.Lit(Light(null));
                        store.Changed((Place(0) - new Vector3(reach), Place(0) + new Vector3(reach)));
                    }
                    else if (j >= 2)
                    {
                        store.Lit(Light(Place(f)));
                        store.Changed((Vector3.Min(Place(f - 1), Place(f)) - new Vector3(reach), Vector3.Max(Place(f - 1), Place(f)) + new Vector3(reach)));
                    }
                    store.Frames(1);
                    rays[j] += store.Rays;
                }
                read[j] = store.Gather();
            });
            var off = Enumerable.Range(0, 4).Select(face => Lies(never, read[1], face)).ToArray();
            // How far the wall's right half lies off the never lit store's past its left half does.
            float Leans(float[] light) => Enumerable.Range(768, 256).Sum(i => (i % 16 < 8 ? -1 : 1) * (light[i] - never[i]))
                / never.Skip(768).Take(256).Sum() * 2;
            var leans = new[] { Leans(read[0]), Leans(read[1]) };
            var moves = Enumerable.Range(0, 4).Select(face => Lies(read[2], read[3], face)).ToArray();
            var dimmed = stores[0].Gather();
            var said = $"{Followed} frames after a small lamp goes off its room's floor and wall, {dimmed.Take(256).Average():0.000} and {dimmed.Skip(256).Take(256).Average():0.000} before and "
                + $"{never.Take(256).Average():0.000} and {never.Skip(256).Take(256).Average():0.000} without it, and those past the door lie {string.Join(", ", off.Select(o => $"{o.Mean:+0.0000;-0.0000}"))} off the "
                + $"mean light of a store that never held it, {string.Join(", ", off.Select(o => $"{o.Part:0.0000}"))} at most on a sixteenth, at {rays[1]} rays against {rays[0]}, the wall there leaning {leans[0]:+0.0000;-0.0000} awake and {leans[1]:+0.0000;-0.0000} at rest, and while it moves off an awake store's "
                + $"{string.Join(", ", moves.Select(o => $"{o.Mean:+0.0000;-0.0000}"))} and {string.Join(", ", moves.Select(o => $"{o.Part:0.0000}"))} at {rays[3]} against {rays[2]}";
            output.WriteLine(said);
            Assert.True(off.All(o => Math.Abs(o.Mean) < 0.03) && leans.All(l => MathF.Abs(l) < 0.015f) && moves.Skip(2).All(o => Math.Abs(o.Mean) < 0.02 && o.Part < 0.05) && rays[3] < 0.85 * rays[2], said);
        }

        [CpuKernelFact]
        public void A_Closed_Room_Whose_Faces_Give_Back_Most_Of_Their_Light_Rests_Near_The_Light_Of_A_Store_That_Never_Rests()
        {
            // A closed room whose faces give back 0.8 of the light they meet, lit by a square on a
            // wall. Its light takes tens of bounces to fill, each read a frame after the one
            // before, and a way's light is the plain mean of its rays, those of its first frames
            // among them, which met a room that held little of its light. A store that never rests
            // leaves them behind as it takes more, and one at rest keeps them, so it lies darker,
            // and the bound says by how much it may.
            HoldsAtRest("a closed bright room", Closed, 0.1, 0, 0, 0.8f, Walls(Room(0, true, true, true)),
                p => p.X > 0.7f && p.Y is > 0.5f and < 1.5f && MathF.Abs(p.Z) < 0.5f ? 2 : 0, _ => { });
        }

        // The frames a store sees the first room for before the door, by which the ways of its
        // coarse probes rest, and those the light of the room entered and of the closed one is
        // read after.
        private const int First = 320, Entered = 128, Closed = 224;

        // The frames after a small lamp goes off or starts to move at which the light is read.
        private const int Followed = 64;

        // Where the second of the two rooms lies along x from the first.
        private const float Beside = 2 + Wall;

        // Runs a store that rests and one of the same draws that never does over a scene, first as
        // before has it and then the frames given with the room about x seen, and holds the light
        // of each sixteenth of the room's floor and of its wall in the one to within bound of the
        // other's, over the face's mean, and its rays to under half.
        private void HoldsAtRest(string name, int frames, double bound, float x, float sky, float albedo, float[] cells, Func<Vector3, float> lamp,
            Action<SplitRun> before)
        {
            var points = Faces(x, 16);
            var stores = new SplitRun[2];
            Parallel.For(0, 2, k =>
            {
                var shape = new SplitStoreShape { Slots = x == 0 ? 256 : 1024, Cascades = 4 };
                stores[k] = k == 0 ? new(shape, points, CellLightBy(lamp), sky, new(Corner, Cell)) { RestFrames = 0 }
                    : new(shape, points, CellLightBy(lamp), sky, new(Corner, Cell));
                stores[k].Field(new(0, 1, 0), [new(Corner, Cell)], cells);
                stores[k].LitByItself([.. Enumerable.Repeat(albedo / MathF.PI, Size * Size * Size)]);
                before(stores[k]);
                stores[k].Seen(SplitRun.Floats(Faces(x, 32)));
                stores[k].Frames(frames);
            });
            var (awake, rest) = (stores[0].Gather(), stores[1].Gather());
            var (floor, wall) = (Lies(awake, rest, 0), Lies(awake, rest, 1));
            var said = $"{name} lies {floor.Mean:+0.0000;-0.0000} off an awake store's mean light on its floor and {wall.Mean:+0.0000;-0.0000} on its wall after {frames} frames, {floor.Part:0.0000} and {wall.Part:0.0000} at most on a sixteenth of each, at "
                + $"{stores[1].Rays} rays and {stores[1].Merged()} ways merged against {stores[0].Rays} and {stores[0].Merged()}, with {string.Join(", ", stores[1].Standing())} probes against "
                + $"{string.Join(", ", stores[0].Standing())}";
            output.WriteLine(said);
            Assert.True(floor.Part <= bound && wall.Part <= bound && stores[1].Rays < 0.5 * stores[0].Rays, said);
        }

        // How far the light of rest lies off that of awake on a face of 256 points, its mean and
        // at most on a sixteenth of the face, over the face's mean in awake.
        private static (double Mean, double Part) Lies(float[] awake, float[] rest, int face)
        {
            var mean = awake.Skip(face * 256).Take(256).Average();
            return (rest.Skip(face * 256).Take(256).Average() / mean - 1,
                Enumerable.Range(0, 256).GroupBy(i => (i / 64, i % 16 / 4)).Max(part => Math.Abs(part.Average(i => rest[face * 256 + i] - awake[face * 256 + i]))) / mean);
        }

        // The boxes of the room about 0 and the one Beside it, both open to the sky, with a door in
        // the wall between them, and the points of the door's floor.
        private static IEnumerable<(Vector3 Low, Vector3 High)> TwoRooms() => Room(0, false, true, false).Concat(Room(Beside, false, false, true)).Concat(
        [
            (new(1, 0, -1), new(1 + Wall, 2, -0.5f)), (new(1, 0, 0.5f), new(1 + Wall, 2, 1)), (new(1, 1.5f, -0.5f), new(1 + Wall, 2, 0.5f)),
        ]);

        private static (Vector3, Vector3)[] Door() =>
            Grid(new(1.03125f, 0.001f, -0.46875f), Vector3.UnitX / 16, 12, Vector3.UnitZ / 16, 16, Vector3.UnitY);

        // The boxes of a room 2 a side inside about x, open above but for a lid, and with a wall at
        // its left and right or none.
        private static (Vector3 Low, Vector3 High)[] Room(float x, bool lid, bool left, bool right)
        {
            const float w = Wall;
            return
            [
                (new(x - 1 - w, -w, -1 - w), new(x + 1 + w, 0, 1 + w)), (new(x - 1 - w, 0, -1 - w), new(x + 1 + w, 2, -1)),
                (new(x - 1 - w, 0, 1), new(x + 1 + w, 2, 1 + w)),
                .. lid ? new (Vector3, Vector3)[] { (new(x - 1 - w, 2, -1 - w), new(x + 1 + w, 2 + w, 1 + w)) } : [],
                .. left ? new (Vector3, Vector3)[] { (new(x - 1 - w, 0, -1), new(x - 1, 2, 1)) } : [],
                .. right ? new (Vector3, Vector3)[] { (new(x + 1, 0, -1), new(x + 1 + w, 2, 1)) } : [],
            ];
        }

        // The field of the boxes' walls.
        private static float[] Walls(IEnumerable<(Vector3 Low, Vector3 High)> boxes) =>
            FieldCascade(boxes.SelectMany((box, i) => Cuboid(box.Low, box.High, i + 1)).ToList(), Corner, Cell);

        // side times side points over the floor of the room about x and as many over the wall at
        // its low z.
        private static (Vector3, Vector3)[] Faces(float x, int side)
        {
            const float off = 0.001f;
            var apart = 2f / side;
            return
            [
                .. Grid(new(x - 1 + apart / 2, off, -1 + apart / 2), Vector3.UnitX * apart, side, Vector3.UnitZ * apart, side, Vector3.UnitY),
                .. Grid(new(x - 1 + apart / 2, apart / 2, -1 + off), Vector3.UnitX * apart, side, Vector3.UnitY * apart, side, Vector3.UnitZ),
            ];
        }
    }
}
