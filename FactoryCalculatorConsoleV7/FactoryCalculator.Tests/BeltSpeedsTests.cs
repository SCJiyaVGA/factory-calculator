// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes BeltSpeeds.For (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Week 7 (#33, split by Claude on Jiya's ask): only the belts here. Pipes: PipeSpeedsTests, the item's line: LineSpeedsTests.
// Spec.md: belt levels Mk.1(60/min) to Mk.6(1200/min).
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
    public void For_EachLevel_WikiNumber(BeltLevel level, double expected)
    {
        // Act: get the belt speed
        var result = BeltSpeeds.For(level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Belt Speed Test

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
    // The expected result is an ArgumentOutOfRangeException.
    [Fact]
    public void For_BadLevel_ThrowsArgumentOutOfRangeException()
    {
        // Arrange: a number that is not a level
        var badLevel = (BeltLevel)99;

        // Act and Assert: it must throw
        Assert.Throws<ArgumentOutOfRangeException>(() => BeltSpeeds.For(badLevel));
    }
//End of Bad Level Test
}
