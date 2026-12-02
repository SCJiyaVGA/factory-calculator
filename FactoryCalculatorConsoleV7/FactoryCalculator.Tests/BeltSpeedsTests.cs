// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes BeltSpeeds.BeltSpeed, BeltSpeeds.PipeSpeed and BeltSpeeds.LineSpeed
// (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Spec.md: belt levels Mk.1(60/min) to Mk.6(1200/min), pipe levels Mk.1(300 m³/min) and Mk.2(600 m³/min).
// If the level has no pipe level (Mk.3 to Mk.6), pipes use Mk.2. A solid goes on belts, a fluid in pipes.
// Numbers: from the wiki, written in Spec.md (no hand calculation).
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;

namespace FactoryCalculator.Tests;

public class BeltSpeedsTests
{
//This test is used to test the belt speed of every level.
    // The expected result is the wiki number from Spec.md, in items per minute.
    [Theory]
    [InlineData(BeltLevel.Mk1, 60.0)]
    [InlineData(BeltLevel.Mk2, 120.0)]
    [InlineData(BeltLevel.Mk3, 270.0)]
    [InlineData(BeltLevel.Mk4, 480.0)]
    [InlineData(BeltLevel.Mk5, 780.0)]
    [InlineData(BeltLevel.Mk6, 1200.0)]
    public void BeltSpeed_EachLevel_WikiNumber(BeltLevel level, double expected)
    {
        // Act: get the belt speed
        var result = BeltSpeeds.BeltSpeed(level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Belt Speed Test

//This test is used to test the pipe speed of the levels that pipes have.
    // The expected result is the wiki number from Spec.md, in m³ per minute.
    [Theory]
    [InlineData(BeltLevel.Mk1, 300.0)]
    [InlineData(BeltLevel.Mk2, 600.0)]
    public void PipeSpeed_PipeLevel_WikiNumber(BeltLevel level, double expected)
    {
        // Act: get the pipe speed
        var result = BeltSpeeds.PipeSpeed(level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Pipe Speed Test

//This test is used to test the levels that pipes do not have.
    // The expected result is the highest pipe level, Mk.2 (600 m³ per minute).
    [Theory]
    [InlineData(BeltLevel.Mk3)]
    [InlineData(BeltLevel.Mk4)]
    [InlineData(BeltLevel.Mk5)]
    [InlineData(BeltLevel.Mk6)]
    public void PipeSpeed_LevelWithNoPipe_UsesMk2(BeltLevel level)
    {
        // Act: get the pipe speed
        var result = BeltSpeeds.PipeSpeed(level);

        // Assert: what must come out
        Assert.Equal(600.0, result);
    }
//End of No Pipe Level Test

//This test is used to test the line speed of a solid item.
    // The expected result is the belt speed of the level (a solid goes on belts).
    [Theory]
    [InlineData(nameof(TestItems.IronOre), BeltLevel.Mk1, 60.0)]
    [InlineData(nameof(TestItems.Screw), BeltLevel.Mk3, 270.0)]
    public void LineSpeed_Solid_IsBeltSpeed(string itemName, BeltLevel level, double expected)
    {
        // Arrange: the item from its name (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Act: get the line speed
        var result = BeltSpeeds.LineSpeed(item, level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Solid Line Speed Test

//This test is used to test the line speed of a fluid item.
    // The expected result is the pipe speed of the level (a fluid goes in pipes), also on a level with no pipe.
    [Theory]
    [InlineData(nameof(TestItems.CrudeOil), BeltLevel.Mk1, 300.0)]
    [InlineData(nameof(TestItems.Water), BeltLevel.Mk6, 600.0)]
    public void LineSpeed_Fluid_IsPipeSpeed(string itemName, BeltLevel level, double expected)
    {
        // Arrange: the item from its name (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Act: get the line speed
        var result = BeltSpeeds.LineSpeed(item, level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Fluid Line Speed Test

//This test is used to test that Mk.1 is the default (Spec.md: the page starts on Mk.1).
    // The expected result is default(BeltLevel) is Mk1.
    [Fact]
    public void Default_IsMk1()
    {
        // Assert: what must come out
        Assert.Equal(BeltLevel.Mk1, default(BeltLevel));
    }
//End of Default Test

//This test is used to test a level that is not in the enum (like NodeQualities.Multiplier).
    // The expected result is an ArgumentOutOfRangeException for the belt and for the pipe.
    [Fact]
    public void BadLevel_ThrowsArgumentOutOfRangeException()
    {
        // Arrange: a number that is not a level
        var badLevel = (BeltLevel)99;

        // Act and Assert: both must throw
        Assert.Throws<ArgumentOutOfRangeException>(() => BeltSpeeds.BeltSpeed(badLevel));
        Assert.Throws<ArgumentOutOfRangeException>(() => BeltSpeeds.PipeSpeed(badLevel));
    }
//End of Bad Level Test
}
