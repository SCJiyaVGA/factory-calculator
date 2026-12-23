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
using FactoryCalculator.Core.RecipeData;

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

// The Speed factor of one machine (Spec.md, Machine cap). SpeedFactor moves from Calculator to LineSpeeds.

//This test is used to test the speed factor when levels are null.
    // The expected result is 1, even when Rotor would be limited on Mk.1.
    // Catches using default levels when levels are null.
    [Fact]
    public void SpeedFactor_NullLevels_IsOne()
    {
        // Arrange: the Rotor recipe, which is limited on Mk.1 (Spec.md, Speed factor of one machine on Mk.1)
        var recipe = TestRecipes.Load().MakerOf(TestItems.Rotor);

        // Act: get the speed factor without levels
        var result = LineSpeeds.SpeedFactor(recipe, 1.0, null);

        // Assert: what must come out
        Assert.Equal(1.0, result);
    }
//End of Null Levels Speed Factor Test

//This test is used to test ports below or exactly at their line speed.
    // The expected result is 1 for Screw and Cable (Spec.md, Speed factor of one machine on Mk.1).
    // Screw: min(1, 60/10, 60/40) = 1.
    // Cable: min(1, 60/60, 60/30) = 1; its input is exactly at the limit.
    // Catches removing the limit of 1 or slowing a port at equality.
    [Theory]
    [InlineData(nameof(TestItems.Screw))]
    [InlineData(nameof(TestItems.Cable))]
    public void SpeedFactor_NoPortOverLineSpeed_IsOne(string itemName)
    {
        // Arrange: the recipe and Mk.1 levels
        var recipe = TestRecipes.Load().MakerOf(TestItems.Get(itemName));
        var levels = TestLevels.BeltMk1PipeMk1;

        // Act: get the speed factor
        var result = LineSpeeds.SpeedFactor(recipe, 1.0, levels);

        // Assert: what must come out
        Assert.Equal(1.0, result);
    }
//End of No Port Over Line Speed Test

//This test is used to test an input port that limits the speed factor, on two belt levels.
    // The expected result for Rotor (Spec.md, Speed factor of one machine on Mk.1):
    //   Mk.1: min(1, 60/20, 60/100, 60/4) = 0.6, the Screw input is the limit.
    //   Mk.2: min(1, 120/20, 120/100, 120/4) = 1, no port is over.
    // Catches skipping inputs, or using the Mk.1 speed for every belt level.
    [Theory]
    [InlineData(BeltLevel.Mk1, 0.6)]
    [InlineData(BeltLevel.Mk2, 1.0)]
    public void SpeedFactor_Rotor_UsesBeltLevel(BeltLevel belt, double expected)
    {
        // Arrange: the Rotor recipe and the levels
        var recipe = TestRecipes.Load().MakerOf(TestItems.Rotor);
        var levels = new LineLevels(belt, PipeLevel.Mk1);

        // Act: get the speed factor
        var result = LineSpeeds.SpeedFactor(recipe, 1.0, levels);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Rotor Input Limit Test

//This test is used to test that the first input can be the limit, and that the multiplier is also for inputs.
    // The expected result is 0.5: min(1, 60/(60*2), 60/(30*2), 60/(15*2)) = 0.5.
    // Catches keeping only the last input, or forgetting the multiplier on inputs.
    [Fact]
    public void SpeedFactor_FirstInputOverLineSpeed_IsHalf()
    {
        // Arrange: a small recipe where only the first input is over Mk.1
        var recipe = new Recipe(
            Guid.NewGuid(),
            Machine.Assembler,
            [
                new RecipeInput(TestItems.Screw, 60.0),
                new RecipeInput(TestItems.IronRod, 30.0)
            ],
            [new RecipeOutput(TestItems.Rotor, 15.0)]);
        var levels = TestLevels.BeltMk1PipeMk1;

        // Act: get the speed factor with multiplier 2
        var result = LineSpeeds.SpeedFactor(recipe, 2.0, levels);

        // Assert: what must come out
        Assert.Equal(0.5, result);
    }
//End of First Input Limit Test

//This test is used to test an output limited by the quality multiplier.
    // The expected result is 0.5: 60 / (30 * 4) = 0.5.
    // The base output fits Mk.1; the Pure output is 120.
    // Catches skipping outputs or forgetting the quality multiplier.
    [Fact]
    public void SpeedFactor_PureMinerOnMk1_IsHalf()
    {
        // Arrange: a small Miner recipe with the Impure rate
        var recipe = new Recipe(
            Guid.NewGuid(),
            Machine.Miner,
            [],
            [new RecipeOutput(TestItems.IronOre, 30.0)]);
        var levels = TestLevels.BeltMk1PipeMk1;

        // Act: get the speed factor with the Pure multiplier
        var result = LineSpeeds.SpeedFactor(recipe, 4.0, levels);

        // Assert: what must come out
        Assert.Equal(0.5, result);
    }
//End of Miner Quality Output Limit Test

//This test is used to test a by-product that limits the speed factor.
    // The expected result is 0.5: min(1, 60/30, 60/30, 60/120) = 0.5.
    // Iron Rod is the main output; Screw is the by-product in this test recipe.
    // Catches checking only the first output and skipping the by-product.
    [Fact]
    public void SpeedFactor_ByProductOverLineSpeed_IsHalf()
    {
        // Arrange: a small recipe where only the by-product is over Mk.1
        var recipe = new Recipe(
            Guid.NewGuid(),
            Machine.Constructor,
            [new RecipeInput(TestItems.IronIngot, 30.0)],
            [
                new RecipeOutput(TestItems.IronRod, 30.0),
                new RecipeOutput(TestItems.Screw, 120.0)
            ]);
        var levels = TestLevels.BeltMk1PipeMk1;

        // Act: get the speed factor
        var result = LineSpeeds.SpeedFactor(recipe, 1.0, levels);

        // Assert: what must come out
        Assert.Equal(0.5, result);
    }
//End of By-Product Output Limit Test

//This test is used to test the pipe level for a fluid port.
    // The expected result is 0.25 for pipe Mk.1: 300/1200 = 0.25.
    // The expected result is 0.5 for pipe Mk.2: 600/1200 = 0.5.
    // Both results stay the same when only the belt level changes.
    // Catches using the belt speed or choosing the pipe level from the belt level.
    [Theory]
    [InlineData(BeltLevel.Mk1, PipeLevel.Mk1, 0.25)]
    [InlineData(BeltLevel.Mk6, PipeLevel.Mk1, 0.25)]
    [InlineData(BeltLevel.Mk1, PipeLevel.Mk2, 0.5)]
    [InlineData(BeltLevel.Mk6, PipeLevel.Mk2, 0.5)]
    public void SpeedFactor_FluidPort_UsesPipeLevel(
        BeltLevel belt, PipeLevel pipe, double expected)
    {
        // Arrange: a small recipe where Water is the limit
        var recipe = new Recipe(
            Guid.NewGuid(),
            Machine.Refinery,
            [
                new RecipeInput(TestItems.IronIngot, 30.0),
                new RecipeInput(TestItems.Water, 1200.0)
            ],
            [new RecipeOutput(TestItems.Plastic, 15.0)]);
        var levels = new LineLevels(belt, pipe);

        // Act: get the speed factor
        var result = LineSpeeds.SpeedFactor(recipe, 1.0, levels);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Fluid Port Speed Factor Test

//This test is used to test that a fluid output uses the pipe level too.
    // The expected result is 1: one machine makes 120 Water, pipe Mk.1 carries 300. Belt Mk.1 carries only 60.
    // Catches using the belt speed for every output.
    [Fact]
    public void SpeedFactor_FluidOutput_UsesPipeLevel()
    {
        // Arrange: a small recipe that makes Water
        var recipe = new Recipe(
            Guid.NewGuid(),
            Machine.WaterExtractor,
            [],
            [new RecipeOutput(TestItems.Water, 120.0)]);
        var levels = TestLevels.BeltMk1PipeMk1;

        // Act: get the speed factor
        var result = LineSpeeds.SpeedFactor(recipe, 1.0, levels);

        // Assert: what must come out
        Assert.Equal(1.0, result);
    }
//End of Fluid Output Speed Factor Test
}
