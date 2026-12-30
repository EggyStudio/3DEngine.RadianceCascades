using Xunit;
using Xunit.Abstractions;

[assembly: TestCollectionOrderer("RadianceCascades.Tests.LongestFirst", "3DEngine.RadianceCascades.Tests")]

namespace RadianceCascades.Tests;

/// <summary>
/// Starts the classes that take the longest before the others, the longest first.
/// </summary>
/// <remarks>
/// xunit runs a class's tests one after another and as many classes side by side as the system has
/// cores. In an order that knows no times a class of half an hour may start last and run alone, and
/// the build's job takes that much longer. A class that is not named starts after those that are.
/// </remarks>
public sealed class LongestFirst : ITestCollectionOrderer
{
    // By the time their rows took together in the build's run on Linux.
    private static readonly string[] Longest =
    [
        "ProbeMergeTests+MovingEye", "ProbeMergeTests+SplitRest", "SweepTests", "ProbeMergeTests", "ProbeMergeTests+StillBox", "Origins",
        "ProbeMergeTests+SweptScenes", "VoxelLightTests", "ProbeMergeTests+PressedPool", "ProbeMergeTests+DenseWalk", "ProbeMergeTests+Lintels",
        "SplitStoreTests", "SlangTests", "ProbeMergeTests+LampsEdge", "ProbeMergeTests+Switches", "ProbeMergeTests+PressedWall", "VoxelLightChangesTests",
    ];

    /// <inheritdoc/>
    public IEnumerable<ITestCollection> OrderTestCollections(IEnumerable<ITestCollection> testCollections) => testCollections.OrderBy(Place);

    // A class's collection is named by the class with its namespace, and a shared one by itself.
    private static int Place(ITestCollection collection)
    {
        int place = Array.FindIndex(Longest, name => collection.DisplayName == name || collection.DisplayName.EndsWith($".{name}", StringComparison.Ordinal));
        return place < 0 ? Longest.Length : place;
    }

    /// <summary>Holds each name of the list to a class or a collection that stands.</summary>
    [Fact]
    public void Each_Class_Named_Stands()
    {
        var classes = typeof(LongestFirst).Assembly.GetTypes().Select(type => type.FullName).ToHashSet();
        Assert.All(Longest, name => Assert.True(classes.Contains($"RadianceCascades.Tests.{name}") || classes.Contains($"RadianceCascades.Tests.ProbeMergeTests+{name}"), $"{name} names no class."));
    }
}
