// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes PipeSpeeds.For (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Week 7 (#33, split by Claude on Jiya's ask): pipes have their own levels, only Mk.1 and Mk.2 (PipeLevel).
// Spec.md: pipe levels Mk.1(300 m³/min) and Mk.2(600 m³/min).
// Week 8 (belt and pipe split): the user picks the pipe level, so the LevelFor test is gone (LevelFor goes too).
// Numbers: from the wiki, written in Spec.md (no hand calculation).
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;

namespace FactoryCalculator.Tests;

public class PipeSpeedsTests
{
//This test is used to test the pipe speed of every pipe level.
    // The expected result is the wiki number from Spec.md, in m³ per minute.
    [Theory]
    [InlineData(PipeLevel.Mk1, 300.0)]
    [InlineData(PipeLevel.Mk2, 600.0)]
    public void For_EachPipeLevel_WikiNumber(PipeLevel level, double expected)
    {
        // Act: get the pipe speed
        var result = PipeSpeeds.For(level);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Pipe Speed Test

//This test is used to test that Mk.1 is the default pipe level.
    // The expected result is default(PipeLevel) is Mk1.
    [Fact]
    public void Default_IsMk1()
    {
        // Assert: what must come out
        Assert.Equal(PipeLevel.Mk1, default(PipeLevel));
    }
//End of Default Test

//This test is used to test levels that are not in the enums (like NodeQualities.Multiplier).
    // The expected result is an ArgumentOutOfRangeException for a bad pipe level.
    [Fact]
    public void BadLevel_ThrowsArgumentOutOfRangeException()
    {
        // Arrange: a number that is not a pipe level
        var badPipeLevel = (PipeLevel)99;

        // Act and Assert: it must throw
        Assert.Throws<ArgumentOutOfRangeException>(() => PipeSpeeds.For(badPipeLevel));
    }
//End of Bad Level Test
}
