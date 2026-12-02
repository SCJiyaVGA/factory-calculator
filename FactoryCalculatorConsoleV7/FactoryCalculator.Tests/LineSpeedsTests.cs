// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes LineSpeeds.For (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Week 7 (#33, split by Claude on Jiya's ask): the only place that needs belts AND pipes.
// Spec.md: a solid goes on belts, a fluid goes in pipes. The pipe level comes from the belt level.
// Numbers: from the wiki, written in Spec.md (no hand calculation).
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;

namespace FactoryCalculator.Tests;

public class LineSpeedsTests
{
//This test is used to test the line speed of a solid item.
    // The expected result is the belt speed of the level (a solid goes on belts).
    [Theory]
    [InlineData(nameof(TestItems.IronOre), BeltLevel.Mk1, 60.0)]
    [InlineData(nameof(TestItems.Screw), BeltLevel.Mk3, 270.0)]
    public void For_Solid_IsBeltSpeed(string itemName, BeltLevel level, double expected)
    {
        // Arrange: the item from its name (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Act: get the line speed
        var result = LineSpeeds.For(item, level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Solid Line Speed Test

//This test is used to test the line speed of a fluid item.
    // The expected result is the speed of the pipe that goes with the belt level (a fluid goes in pipes):
    // belt Mk.1 → pipe Mk.1 (300), belt Mk.6 → pipe Mk.2 (600).
    [Theory]
    [InlineData(nameof(TestItems.CrudeOil), BeltLevel.Mk1, 300.0)]
    [InlineData(nameof(TestItems.Water), BeltLevel.Mk6, 600.0)]
    public void For_Fluid_IsPipeSpeed(string itemName, BeltLevel level, double expected)
    {
        // Arrange: the item from its name (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Act: get the line speed
        var result = LineSpeeds.For(item, level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Fluid Line Speed Test
}
