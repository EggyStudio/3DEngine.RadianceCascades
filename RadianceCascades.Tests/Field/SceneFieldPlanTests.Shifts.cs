using System.Numerics;
using Xunit;
using SceneFieldPlan = RadianceCascades.SceneFieldPlan<RadianceCascades.Tests.Field.TestMesh, int>;

namespace RadianceCascades.Tests.Field;

// A cascade the eye moved by whole cells shifted as a clipmap is, the cells it keeps moved on the
// GPU and the slab it brings in built alone, and the field not whole while the last cascade's slab
// waits for its build.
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
        shift.Cells.Should().Be(new FieldCells(48, 0, 0, 63, 63, 63), "the slab the move brings in at the side ahead");
        plan.BuiltOrigin(0).Should().Be(before + new Vector3(4, 0, 0), "the passes read the cascade at its new corner from the shift's first part");
        shift.Instances.Should().OnlyContain(instance => instance.World.Translation.X + 4 >= before.X + 4 + 47 * 0.25f - SceneFieldPlan.Band * 0.25f,
            "the slab's build splats the sections within the band of its cells alone");
        shift.Instances.Length.Should().BeLessThan(drawn.Count / 2, "a slab of 16 cells of 64 holds few of the sections");
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void The_Field_Is_Not_Whole_While_The_Last_Cascades_Shift_Holds_Its_Slab_Empty()
    {
        // A section a frame, so the last cascade's slab is built over frames, at the field's edge.
        var plan = NewPlan(2, 0.25f, 2, triangleBudget: 1, triangles: _ => SectionTriangles);
        var drawn = AllSections();
        var eye = new Vector3(0, 2, 0);
        for (int frame = 0; frame < 4000 && !plan.Built; frame++) plan.Update(eye, drawn);
        plan.Built.Should().BeTrue();

        // Eight units along x, a snap of the last cascade's grid of 16 cells of a half.
        eye = new Vector3(8, 2, 0);
        var (partial, whole, unbuilt) = (false, true, true);
        for (int frame = 0; frame < 4000 && (frame == 0 || !plan.Built); frame++)
        {
            plan.Update(eye, drawn);
            var building = plan.Builds.FirstOrDefault(build => build.Cascade == 1);
            if (building is { Cells: not null, Last: false })
            {
                partial = true;
                whole &= plan.Whole;
                unbuilt &= plan.Unbuilt == (1, building.Cells.Value);
            }
        }
        partial.Should().BeTrue("the last cascade's slab was built over frames");
        whole.Should().BeFalse("the field is not whole while the last cascade's slab is empty");
        unbuilt.Should().BeTrue("the plan says which cells wait while the slab's build goes on, which the passes read in the next cascade out");
        plan.Whole.Should().BeTrue("the slab built, the field holds every mesh in reach");
        plan.Unbuilt.Should().BeNull("no cells wait once the slab is built");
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
            if (plan.BuiltOrigin(1) != corner && plan.Waiting > 0 && plan.Unbuilt is null) waited++;
            slabs += plan.Builds.Count(build => build.ShiftAxis >= 0);
            whole += plan.Builds.Count(build => build.Cells is null && build.First);
        }
        plan.BuiltOrigin(1).Should().Be(corner);
        waited.Should().BeGreaterThan(0, "the second cascade's shift began in a frame that had no budget left for it");
        slabs.Should().Be(2, "each cascade shifts once");
        whole.Should().Be(0, "a cascade that shifted holds the field at its new corner");
    }
}
