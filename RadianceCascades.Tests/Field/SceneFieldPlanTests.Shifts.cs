using System.Numerics;
using Xunit;
using SceneFieldPlan = RadianceCascades.SceneFieldPlan<RadianceCascades.Tests.Field.TestMesh, int>;

namespace RadianceCascades.Tests.Field;

// A cascade the eye moved by whole cells shifted as a clipmap is, the cells it keeps moved on the
// GPU as the build of the slab it brings in ends, and read where it was until then.
public sealed partial class SceneFieldPlanTests
{
    [Fact]
    [Trait("Category", "Unit")]
    public void A_Move_Of_The_Eye_By_Whole_Cells_Shifts_Its_Cascade_And_Builds_The_Slab_It_Brings_In_Alone()
    {
        // The sections built around the eye, then the eye moved four units along x, 16 cells of
        // the first cascade's quarter and a snap of its grid.
        var plan = NewPlan(2, 0.25f, 2, triangles: _ => SectionTriangles);
        var drawn = AllSections();
        var eye = new Vector3(0, 2, 0);
        for (int frame = 0; frame < 400 && !plan.Built; frame++) plan.Update(eye, drawn);
        plan.Built.Should().BeTrue();
        var before = plan.BuiltOrigin(0)!.Value;

        eye = new Vector3(4, 2, 0);
        plan.Update(eye, drawn);
        var shift = plan.Builds.Should().ContainSingle(build => build.Cascade == 0).Subject;
        shift.ShiftAxis.Should().Be(0, "the eye moved along x");
        shift.ShiftCells.Should().Be(16, "four units are 16 cells of a quarter");
        shift.Cells.Should().Be(new FieldCells(47, 0, 0, 63, 63, 63), "the slab the move brings in at the side ahead and the layer of kept cells by it");
        plan.BuiltOrigin(0).Should().Be(before + new Vector3(4, 0, 0), "the passes read the cascade at its new corner from the shift's last part");
        shift.Instances.Should().OnlyContain(instance => instance.World.Translation.X + 4 >= before.X + 4 + 46 * 0.25f - SceneFieldPlan.Band * 0.25f,
            "the slab's build splats the sections within the band of its cells alone");
        shift.Instances.Length.Should().BeLessThan(drawn.Count / 2, "a slab of 16 cells of 64 holds few of the sections");
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void A_Shift_Built_Over_Frames_Leaves_Its_Cascade_Where_It_Was_Until_Its_Last_Part()
    {
        // A section a frame, so the last cascade's slab is built over frames, at the field's edge.
        var plan = NewPlan(2, 0.25f, 2, triangleBudget: 1, triangles: _ => SectionTriangles);
        var drawn = AllSections();
        var eye = new Vector3(0, 2, 0);
        for (int frame = 0; frame < 4000 && !plan.Built; frame++) plan.Update(eye, drawn);
        plan.Built.Should().BeTrue();

        // Eight units along x, a snap of the last cascade's grid of 16 cells of a half.
        eye = new Vector3(8, 2, 0);
        var (before, corner) = (plan.BuiltOrigin(1), plan.OriginAround(1, eye));
        var parts = new List<SceneFieldPlan.Build>();
        for (int frame = 0; frame < 4000 && (frame == 0 || !plan.Built); frame++)
        {
            plan.Update(eye, drawn);
            parts.AddRange(plan.Builds.Where(build => build.Cascade == 1));
            var ended = parts.Count > 0 && parts[^1].Last;
            plan.BuiltOrigin(1).Should().Be(ended ? corner : before, "the passes read the cascade as it was last built until the slab is");
            plan.Whole.Should().BeTrue("the field holds every mesh in reach while the slab's build goes on");
        }
        parts.Count.Should().BeGreaterThan(1, "the last cascade's slab was built over frames");
        parts.Should().OnlyContain(part => part.Origin == corner, "every part splats against the corner the cascade moves to");
        parts[..^1].Should().OnlyContain(part => part.ShiftAxis == -1 && part.ShiftCells == 0, "no part but the last moves the cascade");
        (parts[^1].ShiftAxis, parts[^1].ShiftCells).Should().Be((0, 16), "the last part moves it by the eye's 16 cells along x");
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void No_Cell_Of_A_Cascades_Window_Is_Unbuilt_Over_A_Walk()
    {
        // Which cells of each cascade an engine holds, moved and built as the plan's builds say,
        // over a walk of 60 units along all three axes on a budget that spreads a slab over frames.
        const int Side = SceneFieldPlan.Resolution;
        var plan = NewPlan(3, 0.25f, 3, triangleBudget: 2 * SectionTriangles, triangles: _ => SectionTriangles);
        var drawn = AllSections();
        var (corners, held) = (new Vector3?[3], Enumerable.Range(0, 3).Select(_ => new bool[Side * Side * Side]).ToArray());
        var (spread, shifts, most, frames) = (0, 0, 0, 0);
        void Follow(Vector3 eye)
        {
            plan.Update(eye, drawn);
            foreach (var build in plan.Builds)
            {
                var c = build.Cascade;
                if (build.ShiftAxis >= 0)
                {
                    int[] by = [0, 0, 0];
                    by[build.ShiftAxis] = build.ShiftCells;
                    var moved = new bool[Side * Side * Side];
                    for (int i = 0; i < moved.Length; i++)
                    {
                        var (x, y, z) = (i % Side + by[0], i / Side % Side + by[1], i / (Side * Side) + by[2]);
                        moved[i] = x is >= 0 and < Side && y is >= 0 and < Side && z is >= 0 and < Side && held[c][(z * Side + y) * Side + x];
                    }
                    (held[c], corners[c]) = (moved, build.Origin);
                    shifts++;
                }
                if (build is { Cells: not null, First: true, Last: false }) spread++;
                if (!build.Last) continue;
                var cells = build.Cells ?? new FieldCells(0, 0, 0, Side - 1, Side - 1, Side - 1);
                if (build.Cells is null) corners[c] = build.Origin;
                for (int z = cells.Z0; z <= cells.Z1; z++)
                    for (int y = cells.Y0; y <= cells.Y1; y++)
                        Array.Fill(held[c], true, (z * Side + y) * Side + cells.X0, cells.X1 - cells.X0 + 1);
            }
        }
        for (int frame = 0; frame < 4000 && !plan.Built; frame++) Follow(new(0, 2, 0));
        plan.Built.Should().BeTrue();
        for (int step = 0; step < 400; step++)
        {
            Follow(new Vector3(0.1f, 0.05f, 0.08f) * step + new Vector3(0, 2, 0));
            for (int c = 0; c < 3; c++) corners[c].Should().Be(plan.BuiltOrigin(c), "the passes read a cascade where its cells were built");
            var unbuilt = held.Sum(cells => cells.Count(cell => !cell));
            (most, frames) = (Math.Max(most, unbuilt), frames + (unbuilt > 0 ? 1 : 0));
        }
        shifts.Should().BeGreaterThan(10, "the walk shifts the cascades");
        spread.Should().BeGreaterThan(5, "some of their slabs were built over frames");
        most.Should().Be(0, $"a ray through a cell that holds nothing meets no wall there, and {frames} of 400 frames had one");
    }

    [CpuKernelFact]
    [Trait("Category", "Unit")]
    public void A_Cascade_Shifted_Past_A_Sheets_Foot_In_Its_Outermost_Layer_Keeps_The_Planes_A_Whole_Build_Keeps()
    {
        // A sheet stands on a solid ground whose top lies a cell under the window's top, so the
        // cells by its foot are the outermost layer and the ones above, which lend them the sheet's
        // plane, lie past the side. The eye then rises by 16 cells.
        var plan = NewPlan(1, 0.25f, 1);
        plan.Update(default, []);
        plan.Update(new(0, 4, 0), []);
        var shift = plan.Builds.Should().ContainSingle().Subject;
        (shift.ShiftAxis, shift.ShiftCells).Should().Be((1, 16));
        const int Size = FieldSeamTests.Size;
        static Vector3[] Planes(float ground)
        {
            var (cells, seams) = FieldSeamTests.Built(FieldSeamTests.Standing(Vector3.UnitZ, ground));
            return [.. Enumerable.Range(0, Size * Size * Size).Select(i => new Vector3(seams.AsSpan(i * 3, 3)) is var seam && seam != default ? seam : new(cells.AsSpan(i * 4 + 1, 3)))];
        }
        var (before, whole) = (Planes(3.75f), Planes(3.75f - 16 * 0.25f));
        // The layers under the slab hold what the cells 16 up held before.
        var slab = Size - (SceneFieldPlan.Resolution - shift.Cells!.Value.Y0);
        var unlike = (from z in Enumerable.Range(0, Size) from y in Enumerable.Range(0, slab) from x in Enumerable.Range(0, Size)
                      where (before[(z * Size + y + 16) * Size + x] - whole[(z * Size + y) * Size + x]).Length() > 1e-5f select (x, y, z)).ToArray();
        unlike.Should().BeEmpty("the slab's build takes in the layer that had nothing past it");
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void A_Shift_Begun_As_The_Budget_Ends_Builds_Its_Slab_And_Not_Its_Whole_Cascade()
    {
        // A little more than a section a frame, so the frame in which the first cascade's slab ends
        // begins the second's shift and has no section left for it.
        var plan = NewPlan(2, 0.25f, 2, triangleBudget: SectionTriangles + 76, triangles: _ => SectionTriangles);
        var drawn = AllSections();
        var eye = new Vector3(0, 2, 0);
        for (int frame = 0; frame < 4000 && !plan.Built; frame++) plan.Update(eye, drawn);
        plan.Built.Should().BeTrue();

        // Five units along x, which carry each cascade's corner by one snap of its grid.
        eye = new Vector3(5, 2, 0);
        var corner = plan.OriginAround(1, eye);
        Assert.NotEqual(corner, plan.BuiltOrigin(1));
        var (waited, slabs, whole) = (0, 0, 0);
        for (int frame = 0; frame < 4000 && (frame == 0 || !plan.Built); frame++)
        {
            plan.Update(eye, drawn);
            if (plan.BuiltOrigin(1) != corner && plan.Waiting > 0 && plan.Builds.All(build => build.Cascade != 1)) waited++;
            slabs += plan.Builds.Count(build => build.ShiftAxis >= 0);
            whole += plan.Builds.Count(build => build.Cells is null && build.First);
        }
        plan.BuiltOrigin(1).Should().Be(corner);
        waited.Should().BeGreaterThan(0, "the second cascade's shift began in a frame that had no budget left for it");
        slabs.Should().Be(2, "each cascade shifts once");
        whole.Should().Be(0, "a cascade that shifted holds the field at its new corner");
    }

    [Theory]
    [Trait("Category", "Unit")]
    [InlineData(32 - SceneFieldPlan.SnapCells, true)]
    [InlineData(32, false)]
    public void A_Cascade_Shifts_Where_Its_Steps_Along_The_Axes_Together_Are_Short_Of_Its_Width(int alongZ, bool shifts)
    {
        // The first cascade moved by 32 cells along x and by a step of its grid less, or as many,
        // along z. The slabs of 32 cells along two axes hold as many cells as the cascade does.
        var plan = NewPlan(2, 0.25f, 2, triangles: _ => SectionTriangles);
        var drawn = AllSections();
        for (int frame = 0; frame < 400 && !plan.Built; frame++) plan.Update(new Vector3(0, 2, 0), drawn);
        plan.Built.Should().BeTrue();

        List<(int Axis, int Cells)> builds = [];
        for (int frame = 0; frame < 400 && (frame == 0 || !plan.Built); frame++)
        {
            plan.Update(new Vector3(32 * 0.25f, 2, alongZ * 0.25f), drawn);
            builds.AddRange(plan.Builds.Where(build => build.Cascade == 0 && build.Last).Select(build => (build.ShiftAxis, build.ShiftCells)));
        }
        (int, int)[] asked = shifts ? [(0, 32), (2, alongZ)] : [(-1, 0)];
        Assert.Equal(asked, builds);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void A_Fast_Walk_Beside_Heavy_Meshes_Builds_No_Cascade_Whole()
    {
        // Light sections along the way and heavy ones only the coarsest cascade reaches, whose slab
        // takes so many frames that the finer cascades lie more than half their width behind the
        // eye when their turn comes.
        const int light = 256, heavy = 1024;
        var (near, far) = (Section, new TestMesh([.. Section.Positions]));
        List<(SceneFieldPlan.Instance, bool)> drawn = [];
        void Add(TestMesh section, float x, float z) =>
            drawn.Add((new SceneFieldPlan.Instance(ReferenceEquals(section, near) ? 1 : 2, section, Matrix4x4.CreateTranslation(x, 0, z), false), false));
        for (int x = -100; x < 140; x += 4)
        {
            for (int z = -8; z <= 8; z += 4) Add(near, x, z);
            for (int z = 40; z <= 60; z += 4)
            {
                Add(far, x, z);
                Add(far, x, -z - 4);
            }
        }
        var plan = NewPlan(4, 0.25f, 4, triangleBudget: 4096, triangles: mesh => ReferenceEquals(mesh, near) ? light : heavy);
        for (int frame = 0; frame < 4000 && !plan.Built; frame++) plan.Update(new Vector3(-20, 2, 0), drawn);
        plan.Built.Should().BeTrue();

        var (behind, whole) = (0f, 0);
        for (int frame = 1; frame <= 200; frame++)
        {
            var eye = new Vector3(-20 + 0.2f * frame, 2, 0);
            plan.Update(eye, drawn);
            behind = MathF.Max(behind, (plan.OriginAround(0, eye) - plan.BuiltOrigin(0)!.Value).X / plan.CellOf(0));
            whole += plan.Builds.Count(build => build.Last && build.Cells is null);
        }
        Assert.True(behind > SceneFieldPlan.Resolution / 2, $"the finest cascade falls {behind} cells behind, more than half its width");
        whole.Should().Be(0, "a cascade the eye has not left by its whole width shifts, and its slab costs less than all of it");
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void A_Jump_And_A_Return_Leave_The_Builds_At_Their_Budget()
    {
        // A section a frame, and sixteen while a cascade lies its whole width from its place. The
        // second cascade is left that far behind for a frame and shifts once the eye is back near
        // it.
        var plan = NewPlan(2, 0.25f, 2, triangleBudget: SectionTriangles, triangles: _ => SectionTriangles);
        var drawn = AllSections();
        void Settle(Vector3 eye)
        {
            for (int frame = 0; frame < 4000 && (frame == 0 || !plan.Built); frame++) plan.Update(eye, drawn);
            plan.Built.Should().BeTrue();
        }
        Settle(new Vector3(0, 2, 0));
        plan.Update(new Vector3(40, 2, 0), drawn);
        Settle(new Vector3(8, 2, 0));
        for (int frame = 0; frame <= SceneFieldPlan.CutLiftFrames; frame++) plan.Update(new Vector3(8, 2, 0), drawn);

        var (most, parts) = (0L, 0);
        for (int frame = 0; frame < 4000 && (frame == 0 || !plan.Built); frame++)
        {
            plan.Update(new Vector3(16, 2, 0), drawn);
            most = Math.Max(most, plan.Spent);
            parts += plan.Builds.Count;
        }
        Assert.True(parts > 2, $"the move's slabs are built in {parts} parts, more than a frame's budget each");
        Assert.True(most <= SectionTriangles, $"a frame builds {most} triangles, past the {SectionTriangles} of the budget, once each cascade lies about the eye");
    }
}
