// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes PipeSpeeds.For and PipeSpeeds.LevelFor (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Week 7 (#33, split by Claude on Jiya's ask): pipes have their own levels, only Mk.1 and Mk.2 (PipeLevel).
// Spec.md: pipe levels Mk.1(300 m³/min) and Mk.2(600 m³/min).
// The pipe level comes from the belt level: belt Mk.1 → pipe Mk.1, belt Mk.2 to Mk.6 → pipe Mk.2.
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

//This test is used to test the pipe level that goes with each belt level.
    // The expected result is pipe Mk1 for belt Mk1, and pipe Mk2 (the highest pipe) for belt Mk2 to Mk6.
    [Theory]
    [InlineData(BeltLevel.Mk1, PipeLevel.Mk1)]
    [InlineData(BeltLevel.Mk2, PipeLevel.Mk2)]
    [InlineData(BeltLevel.Mk3, PipeLevel.Mk2)]
    [InlineData(BeltLevel.Mk4, PipeLevel.Mk2)]
    [InlineData(BeltLevel.Mk5, PipeLevel.Mk2)]
    [InlineData(BeltLevel.Mk6, PipeLevel.Mk2)]
    public void LevelFor_EachBeltLevel_GivesThePipeLevel(BeltLevel beltLevel, PipeLevel expected)
    {
        // Act: get the pipe level
        var result = PipeSpeeds.LevelFor(beltLevel);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Pipe Level Test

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
    // The expected result is an ArgumentOutOfRangeException for a bad pipe level and for a bad belt level.
    [Fact]
    public void BadLevel_ThrowsArgumentOutOfRangeException()
    {
        // Arrange: numbers that are not a level
        var badPipeLevel = (PipeLevel)99;
        var badBeltLevel = (BeltLevel)99;

        // Act and Assert: both must throw
        Assert.Throws<ArgumentOutOfRangeException>(() => PipeSpeeds.For(badPipeLevel));
        Assert.Throws<ArgumentOutOfRangeException>(() => PipeSpeeds.LevelFor(badBeltLevel));
    }
//End of Bad Level Test
}
