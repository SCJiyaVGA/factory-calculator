// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes LineSpeeds.For (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Week 7 (#33, split by Claude on Jiya's ask): the only place that needs belts AND pipes.
// Spec.md: a solid goes on belts, a fluid goes in pipes.
// Week 8 (belt and pipe split): the user picks the belt level and the pipe level apart (LineLevels).
// [InlineData] can not hold a LineLevels, so each test takes a BeltLevel and a PipeLevel and makes it.
// Numbers: from the wiki, written in Spec.md (no hand calculation).
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class LineSpeedsTests
{
//This test is used to test the line speed of a solid item.
    // The expected result is the speed of the belt level (a solid goes on belts), whatever the pipe level is.
    [Theory]
    [InlineData(nameof(TestItems.IronOre), BeltLevel.Mk1, PipeLevel.Mk1, 60.0)]
    [InlineData(nameof(TestItems.Screw), BeltLevel.Mk3, PipeLevel.Mk2, 270.0)]
    [InlineData(nameof(TestItems.IronOre), BeltLevel.Mk1, PipeLevel.Mk2, 60.0)]
    public void For_Solid_IsBeltSpeed(string itemName, BeltLevel belt, PipeLevel pipe, double expected)
    {
        // Arrange: the item from its name (an attribute can only hold text) and both levels
        var item = TestItems.Get(itemName);
        var levels = new LineLevels(belt, pipe);

        // Act: get the line speed
        var result = LineSpeeds.For(item, levels);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Solid Line Speed Test

//This test is used to test the line speed of a fluid item.
    // The expected result is the speed of the pipe level (a fluid goes in pipes), whatever the belt level is:
    // Crude Oil on belt Mk.6 with pipe Mk.1 is 300, not 600.
    [Theory]
    [InlineData(nameof(TestItems.CrudeOil), BeltLevel.Mk1, PipeLevel.Mk1, 300.0)]
    [InlineData(nameof(TestItems.Water), BeltLevel.Mk6, PipeLevel.Mk2, 600.0)]
    [InlineData(nameof(TestItems.CrudeOil), BeltLevel.Mk6, PipeLevel.Mk1, 300.0)]
    [InlineData(nameof(TestItems.Water), BeltLevel.Mk1, PipeLevel.Mk2, 600.0)]
    public void For_Fluid_IsPipeSpeed(string itemName, BeltLevel belt, PipeLevel pipe, double expected)
    {
        // Arrange: the item from its name (an attribute can only hold text) and both levels
        var item = TestItems.Get(itemName);
        var levels = new LineLevels(belt, pipe);

        // Act: get the line speed
        var result = LineSpeeds.For(item, levels);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Fluid Line Speed Test
}
