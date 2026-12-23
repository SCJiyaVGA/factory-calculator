// Drafted by Sol 6.1, placed by Claude. Tests of MinerLevels (Core) and the Miner level in LineLevels.
// Spec.md: Mk.1 is 1 x, Mk.2 is 2 x, Mk.3 is 4 x, only for a Miner.
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class MinerLevelsTests
{
//This test is used to test the multiplier of each Miner level.
    // The expected result is 1, 2 and 4 from Spec.md.
    [Theory]
    [InlineData(MinerLevel.Mk1, 1.0)]
    [InlineData(MinerLevel.Mk2, 2.0)]
    [InlineData(MinerLevel.Mk3, 4.0)]
    public void Multiplier_EachLevel_ReturnsExpectedMultiplier(MinerLevel level, double expected)
    {
        // Arrange: the level and expected number come from InlineData

        // Act
        var result = MinerLevels.Multiplier(level);

        // Assert
        Assert.Equal(expected, result);
    }
//End of Miner Multipliers Test

//This test is used to test the default Miner level.
    // The expected result is Mk1.
    [Fact]
    public void Default_IsMk1()
    {
        // Arrange
        MinerLevel level = default;

        // Act and Assert
        Assert.Equal(MinerLevel.Mk1, level);
    }
//End of Default Miner Level Test

//This test is used to test a Miner level outside the enum.
    // The expected result is an ArgumentOutOfRangeException.
    [Fact]
    public void Multiplier_BadLevel_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var level = (MinerLevel)99;

        // Act and Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => MinerLevels.Multiplier(level));
    }
//End of Bad Miner Level Test

//This test is used to test that a Miner reads its level from LineLevels.
    // The expected result is the multiplier of the chosen Miner level.
    [Theory]
    [InlineData(MinerLevel.Mk1, 1.0)]
    [InlineData(MinerLevel.Mk2, 2.0)]
    [InlineData(MinerLevel.Mk3, 4.0)]
    public void MultiplierFor_Miner_UsesItsLevel(MinerLevel level, double expected)
    {
        // Arrange
        var levels = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2, level);

        // Act
        var result = MinerLevels.MultiplierFor(Machine.Miner, levels);

        // Assert
        Assert.Equal(expected, result);
    }
//End of Miner Machine Multiplier Test

//This test is used to test every other machine, including all three Extractors and the Smelter.
    // The expected result is 1 at every Miner level.
    [Theory]
    [InlineData(MinerLevel.Mk1)]
    [InlineData(MinerLevel.Mk2)]
    [InlineData(MinerLevel.Mk3)]
    public void MultiplierFor_OtherMachines_AlwaysReturnsOne(MinerLevel level)
    {
        // Arrange
        var levels = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2, level);

        foreach (var machine in Enum.GetValues<Machine>().Where(machine => machine != Machine.Miner))
        {
            // Act
            var result = MinerLevels.MultiplierFor(machine, levels);

            // Assert
            Assert.Equal(1.0, result);
        }
    }
//End of Other Machine Multipliers Test

//This test is used to test a calculation without levels.
    // The expected result is 1 for every machine, including a Miner.
    [Fact]
    public void MultiplierFor_NullLevels_ReturnsOne()
    {
        // Arrange
        LineLevels? levels = null;

        foreach (var machine in Enum.GetValues<Machine>())
        {
            // Act
            var result = MinerLevels.MultiplierFor(machine, levels);

            // Assert
            Assert.Equal(1.0, result);
        }
    }
//End of Null Levels Test

//This test is used to test the existing two-argument LineLevels constructor.
    // The expected result is the requested belt and pipe, with Miner Mk1.
    [Fact]
    public void LineLevels_WithoutMinerLevel_DefaultsToMk1()
    {
        // Arrange and Act
        var levels = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2);

        // Assert
        Assert.Equal(BeltLevel.Mk6, levels.Belt);
        Assert.Equal(PipeLevel.Mk2, levels.Pipe);
        Assert.Equal(MinerLevel.Mk1, levels.Miner);
    }
//End of LineLevels Default Test
}
