// These tests were written by Claude as the "teammate", before the code exists (week 6, #27).
// Jiya writes NodeQualities.Multiplier and NodeQualities.HasQuality
// (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Spec.md: Impure is 1x, Normal is 2x and Pure is 4x the JSON rate. Impure is the default.
// Only the Miner, the Oil Extractor and the Resource Well Extractor have a quality.
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using System.Runtime.CompilerServices;

namespace FactoryCalculator.Tests;

public class NodeQualitiesTests
{
//This test is used to test the number each quality gives.
    // The expected result is Impure 1x, Normal 2x and Pure 4x the JSON rate (Spec.md).
    [Theory]
    [InlineData(NodeQuality.Impure, 1.0)]
    [InlineData(NodeQuality.Normal, 2.0)]
    [InlineData(NodeQuality.Pure, 4.0)]
    public void Multiplier_EachQuality_TimesTheJsonRate(NodeQuality quality, double expected)
    {
        // Act: get the multiplier
        var result = NodeQualities.Multiplier(quality);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Multiplier Test

//This test is used to test the wiki numbers from Spec.md with the JSON rate.
    // The expected result is a Miner on Normal makes 60 per minute (your hand example 8),
    // a Miner on Pure makes 120 and an Oil Extractor on Pure makes 240 m³.
    [Theory]
    [InlineData(30.0, NodeQuality.Normal, 60.0)]
    [InlineData(30.0, NodeQuality.Pure, 120.0)]
    [InlineData(60.0, NodeQuality.Pure, 240.0)]
    public void Multiplier_TimesJsonRate_GivesWikiNumber(double jsonRate, NodeQuality quality, double expected)
    {
        // Act: the JSON rate times the multiplier
        var result = jsonRate * NodeQualities.Multiplier(quality);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Wiki Number Test

//This test is used to test that Impure is the default (Spec.md: the user picks nothing).
    // The expected result is default(NodeQuality) is Impure.
    [Fact]
    public void Default_IsImpure()
    {
        // Assert: what must come out
        Assert.Equal(NodeQuality.Impure, default(NodeQuality));
    }
//End of Default Test

//This test is used to test the machines that stand on a node.
    // The expected result is true for the Miner, the Oil Extractor and the Resource Well Extractor.
    [Theory]
    [InlineData(Machine.Miner)]
    [InlineData(Machine.OilExtractor)]
    [InlineData(Machine.ResourceWellExtractor)]
    public void HasQuality_NodeMachine_True(Machine machine)
    {
        // Act: ask if the machine has a quality
        var result = NodeQualities.HasQuality(machine);

        // Assert: what must come out
        Assert.True(result);
    }
//End of Node Machine Test

//This test is used to test all other machines.
    // The expected result is false. The Water Extractor and the Converter also need nothing,
    // but they do not stand on a node (Spec.md: the Water Extractor has no quality).
    [Theory]
    [InlineData(Machine.Smelter)]
    [InlineData(Machine.Constructor)]
    [InlineData(Machine.Converter)]
    [InlineData(Machine.ParticleAccelerator)]
    [InlineData(Machine.Assembler)]
    [InlineData(Machine.Foundry)]
    [InlineData(Machine.Refinery)]
    [InlineData(Machine.WaterExtractor)]
    [InlineData(Machine.Blender)]
    [InlineData(Machine.Manufacturer)]
    [InlineData(Machine.QuantumEncoder)]
    [InlineData(Machine.NuclearPowerPlant)]
    public void HasQuality_OtherMachine_False(Machine machine)
    {
        // Act: ask if the machine has a quality
        var result = NodeQualities.HasQuality(machine);

        // Assert: what must come out
        Assert.False(result);
    }
//End of Other Machine Test

    [Fact]
    public void HasQuality_RepeatedChecks_DoNotAllocateCollections()
    {
        var machines = Enum.GetValues<Machine>();

        // Warm up before measuring, so setup and the first call are not counted.
        CountQualityMachines(machines, 1_000);
        var before = GC.GetAllocatedBytesForCurrentThread();

        var count = CountQualityMachines(machines, 10_000);

        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(30_000, count);
        // Allow a small fixed margin for runtime bookkeeping, not a list per call.
        Assert.InRange(allocatedBytes, 0L, 1_024L);
    }

    // Keep the measured work separate from setup and consume every result.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CountQualityMachines(Machine[] machines, int repetitions)
    {
        var count = 0;
        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            foreach (var machine in machines)
            {
                if (NodeQualities.HasQuality(machine))
                {
                    count++;
                }
            }
        }
        return count;
    }

//This test is used to test the multiplier of a step with no quality (a Smelter, a Water Extractor, ...).
    // The expected result is 1, so the machine keeps its JSON rate.
    [Fact]
    public void MultiplierOrOne_NoQuality_Is1()
    {
        // Act: get the multiplier of a step with no quality
        var result = NodeQualities.MultiplierOrOne(null);

        // Assert: what must come out
        Assert.Equal(1.0, result);
    }
//End of No Quality Multiplier Test

//This test is used to test the multiplier of a step with a quality.
    // The expected result is the same as Multiplier: Impure 1x, Normal 2x, Pure 4x (Spec.md).
    [Theory]
    [InlineData(NodeQuality.Impure, 1.0)]
    [InlineData(NodeQuality.Normal, 2.0)]
    [InlineData(NodeQuality.Pure, 4.0)]
    public void MultiplierOrOne_WithQuality_SameAsMultiplier(NodeQuality quality, double expected)
    {
        // Act: get the multiplier of a step with this quality
        var result = NodeQualities.MultiplierOrOne(quality);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of With Quality Multiplier Test

    // Written by Claude (#45, drafted by Sol). Rules: Spec.md:145-151.

    // One node shows its own quality, even when the last top pick differs.
    [Fact]
    public void Common_OneNode_ReturnsItsQuality()
    {
        // Arrange
        List<NodeQuality> qualities = [NodeQuality.Pure];
        // Act
        var result = NodeQualities.Common(qualities, NodeQuality.Normal);
        // Assert
        Assert.Equal(NodeQuality.Pure, result);
    }

    // Equal nodes show their quality, rather than the remembered top pick.
    [Fact]
    public void Common_EqualNodes_ReturnsTheirQuality()
    {
        // Arrange
        List<NodeQuality> qualities = [NodeQuality.Impure, NodeQuality.Impure];
        // Act
        var result = NodeQualities.Common(qualities, NodeQuality.Pure);
        // Assert
        Assert.Equal(NodeQuality.Impure, result);
    }

    // Different nodes return null, which means Mixed on the page.
    [Fact]
    public void Common_DifferentNodes_ReturnsNull()
    {
        // Arrange
        List<NodeQuality> qualities = [NodeQuality.Normal, NodeQuality.Pure];
        // Act
        var result = NodeQualities.Common(qualities, NodeQuality.Impure);
        // Assert
        Assert.Null(result);
    }

    // No nodes means remembering the last top pick, including a changed pick.
    [Fact]
    public void Common_Empty_ReturnsLastPick()
    {
        // Arrange
        List<NodeQuality> qualities = [];
        // Act
        var normal = NodeQualities.Common(qualities, NodeQuality.Normal);
        var pure = NodeQualities.Common(qualities, NodeQuality.Pure);
        // Assert
        Assert.Equal(NodeQuality.Normal, normal);
        Assert.Equal(NodeQuality.Pure, pure);
    }

    // A matching last top pick must not hide different node qualities.
    [Fact]
    public void Common_DifferentIncludingLastPick_ReturnsNull()
    {
        // Arrange
        List<NodeQuality> qualities = [NodeQuality.Pure, NodeQuality.Impure];
        // Act
        var result = NodeQualities.Common(qualities, NodeQuality.Pure);
        // Assert
        Assert.Null(result);
    }
}
