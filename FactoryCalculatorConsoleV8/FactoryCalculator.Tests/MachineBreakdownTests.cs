// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes MachineBreakdown and MachineTile to make them pass:
//   a record in Core (namespace FactoryCalculator.Core.Models):
//     MachineTile(int Number, double Use, List<RecipeInput> Inputs, double OutputPerMinute)
//     Number starts at 1. Use is 1.0 for a full machine, 0.5 for a half used machine.
//     Inputs and OutputPerMinute are for that ONE machine. Inputs has one RecipeInput per recipe input,
//     in recipe order (week 5: Rotor has Iron Rod and Screw). A Miner has an empty Inputs list.
//   a public static class in Core (namespace FactoryCalculator.Core.Calculation) with
//     double ExactMachineCount(Step step, Recipe recipe)
//     List<MachineTile> ForStep(Step step, Recipe recipe)
//
// Numbers: the Steps below are Jiya's hand numbers from CalculatorTests.
// The exact machine counts (4, 1.5, 1.25, 4.3) are from the Spec (the number inside RoundUP).
// The partial tile rates (like 15 and 10) come from the Spec recipe table times the Use.
// Jiya: please check each "From Spec" comment.
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public class MachineBreakdownTests
{
    // Finds the recipe that makes this item, from the recipes in the Spec.
    // Week 6 (#24): the recipe that has this item in its outputs (a recipe has no main output any more).
    private static Recipe RecipeFor(Item item) => TestRecipes.Load().Single(recipe => recipe.Outputs.Any(output => output.Item == item));

    // Week 5: a Step has a list of inputs. This makes the list for the one-input rows in InlineData (null = an ore = empty list).
    private static List<RecipeInput> InputsFor(Item? input, double inputPerMinute) => input == null ? [] : [new RecipeInput(input, inputPerMinute)];

//This test is used to test the exact machine count when the machines are a whole number, 120 Iron Ingots per minute.
    // From Spec example 1: RoundUP(120 / 30), the number inside is 4. The expected result is 4.
    [Fact]
    public void ExactMachineCount_IronIngot120PerMinute_Is4()
    {
        // Arrange: the Smelter step from CalculatorTests
        var step = new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 4, Inputs: [new RecipeInput(TestItems.IronOre, 120)], OutputPerMinute: 120);
        var recipe = RecipeFor(TestItems.IronIngot);

        // Act: get the exact count
        var result = MachineBreakdown.ExactMachineCount(step, recipe);

        // Assert: what must come out
        Assert.Equal(4, result);
    }
//End of Exact Count 120 Iron Ingot Test

//This test is used to test the exact machine count for every step of 30 Iron Plates per minute.
    // From Spec example 4: RoundUP(1.5) on all 3 steps. The expected result is 1.5 for each step.
    [Theory]
    [InlineData(nameof(TestItems.IronPlate), Machine.Constructor, nameof(TestItems.IronIngot), 45, 30)]
    [InlineData(nameof(TestItems.IronIngot), Machine.Smelter, nameof(TestItems.IronOre), 45, 45)]
    [InlineData(nameof(TestItems.IronOre), Machine.Miner, null, 0, 45)]
    public void ExactMachineCount_IronPlate30PerMinute_Is1_5(string itemName, Machine machine, string? inputName, double inputPerMinute, double outputPerMinute)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);
        var input = TestItems.GetOrNull(inputName);

        // Arrange: one step from CalculatorTests (MachineCount 2 on every step)
        var step = new Step(item, machine, 2, InputsFor(input, inputPerMinute), outputPerMinute);
        var recipe = RecipeFor(item);

        // Act: get the exact count
        var result = MachineBreakdown.ExactMachineCount(step, recipe);

        // Assert: what must come out
        Assert.Equal(1.5, result);
    }
//End of Exact Count 30 Iron Plate Test

//This test is used to test the exact machine count for 25 Iron Plates per minute.
    // From Spec example 5: RoundUP(1.25) on all 3 steps. The expected result is 1.25 for each step.
    [Theory]
    [InlineData(nameof(TestItems.IronPlate), Machine.Constructor, nameof(TestItems.IronIngot), 37.5, 25)]
    [InlineData(nameof(TestItems.IronIngot), Machine.Smelter, nameof(TestItems.IronOre), 37.5, 37.5)]
    [InlineData(nameof(TestItems.IronOre), Machine.Miner, null, 0, 37.5)]
    public void ExactMachineCount_IronPlate25PerMinute_Is1_25(string itemName, Machine machine, string? inputName, double inputPerMinute, double outputPerMinute)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);
        var input = TestItems.GetOrNull(inputName);

        // Arrange: one step from CalculatorTests (MachineCount 2 on every step)
        var step = new Step(item, machine, 2, InputsFor(input, inputPerMinute), outputPerMinute);
        var recipe = RecipeFor(item);

        // Act: get the exact count
        var result = MachineBreakdown.ExactMachineCount(step, recipe);

        // Assert: what must come out
        Assert.Equal(1.25, result);
    }
//End of Exact Count 25 Iron Plate Test

//This test is used to test the exact machine count when it has many decimals, 130 Cables per minute.
    // From Spec example 2: RoundUP(4.3) on the Cable step. The expected result is 4.3 (checked to 1 decimal).
    [Fact]
    public void ExactMachineCount_Cable130PerMinute_Is4_3()
    {
        // Arrange: the Cable step from CalculatorTests (MachineCount 5)
        var step = new Step(Item: TestItems.Cable, Machine: Machine.Constructor, MachineCount: 5, Inputs: [new RecipeInput(TestItems.Wire, 260)], OutputPerMinute: 130);
        var recipe = RecipeFor(TestItems.Cable);

        // Act: get the exact count
        var result = MachineBreakdown.ExactMachineCount(step, recipe);

        // Assert: what must come out (the 1 means: compare to 1 decimal)
        Assert.Equal(4.3, result, 1);
    }
//End of Exact Count 130 Cable Test

//This test is used to test the exact machine count of the Wire step for 130 Cables per minute.
    // Wire uses the wiki recipe (30 Wire out per minute): 260 / 30, the number inside RoundUP is 8.7. The expected result is 8.7 (checked to 1 decimal).
    [Fact]
    public void ExactMachineCount_Wire260PerMinute_Is8_7()
    {
        // Arrange: the Wire step from CalculatorTests (MachineCount 9)
        var step = new Step(Item: TestItems.Wire, Machine: Machine.Constructor, MachineCount: 9, Inputs: [new RecipeInput(TestItems.CopperIngot, 130)], OutputPerMinute: 260);
        var recipe = RecipeFor(TestItems.Wire);

        // Act: get the exact count
        var result = MachineBreakdown.ExactMachineCount(step, recipe);

        // Assert: what must come out (the 1 means: compare to 1 decimal)
        Assert.Equal(8.7, result, 1);
    }
//End of Exact Count 260 Wire Test

//This test is used to test the tiles when every machine is full, 120 Iron Ingots per minute.
    // From Spec example 1 and the recipe table: 4 Smelters, each takes 30 Iron Ore and makes 30 Iron Ingot.
    // The expected result is 4 tiles, all Use 1.0.
    [Fact]
    public void ForStep_IronIngot120PerMinute_Gives4FullTiles()
    {
        // Arrange: the Smelter step from CalculatorTests
        var step = new Step(Item: TestItems.IronIngot, Machine: Machine.Smelter, MachineCount: 4, Inputs: [new RecipeInput(TestItems.IronOre, 120)], OutputPerMinute: 120);
        var recipe = RecipeFor(TestItems.IronIngot);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out
        List<MachineTile> expected =
        [
            new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronOre, 30)], OutputPerMinute: 30),
            new MachineTile(Number: 2, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronOre, 30)], OutputPerMinute: 30),
            new MachineTile(Number: 3, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronOre, 30)], OutputPerMinute: 30),
            new MachineTile(Number: 4, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronOre, 30)], OutputPerMinute: 30)
        ];
        AssertSame.Tiles(expected, result);
    }
//End of Full Tiles Test

//This test is used to test the tiles with one half used machine, the Constructor step of 30 Iron Plates per minute.
    // From Spec example 4: 1.5 Constructors. The recipe table says 30 Iron Ingot in, 20 Iron Plate out.
    // The expected result is 1 full tile and 1 tile at 0.5 that takes 15 and makes 10.
    [Fact]
    public void ForStep_IronPlate30PerMinute_GivesFullTileAndHalfTile()
    {
        // Arrange: the Constructor step from CalculatorTests
        var step = new Step(Item: TestItems.IronPlate, Machine: Machine.Constructor, MachineCount: 2, Inputs: [new RecipeInput(TestItems.IronIngot, 45)], OutputPerMinute: 30);
        var recipe = RecipeFor(TestItems.IronPlate);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out
        List<MachineTile> expected =
        [
            new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronIngot, 30)], OutputPerMinute: 20),
            new MachineTile(Number: 2, Use: 0.5, Inputs: [new RecipeInput(TestItems.IronIngot, 15)], OutputPerMinute: 10)
        ];
        AssertSame.Tiles(expected, result);
    }
//End of Half Tile Test

//This test is used to test the tiles with a quarter used machine, the Constructor step of 25 Iron Plates per minute.
    // From Spec example 5: 1.25 Constructors. The recipe table says 30 Iron Ingot in, 20 Iron Plate out.
    // The expected result is 1 full tile and 1 tile at 0.25 that takes 7.5 and makes 5.
    [Fact]
    public void ForStep_IronPlate25PerMinute_GivesFullTileAndQuarterTile()
    {
        // Arrange: the Constructor step from CalculatorTests
        var step = new Step(Item: TestItems.IronPlate, Machine: Machine.Constructor, MachineCount: 2, Inputs: [new RecipeInput(TestItems.IronIngot, 37.5)], OutputPerMinute: 25);
        var recipe = RecipeFor(TestItems.IronPlate);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out
        List<MachineTile> expected =
        [
            new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronIngot, 30)], OutputPerMinute: 20),
            new MachineTile(Number: 2, Use: 0.25, Inputs: [new RecipeInput(TestItems.IronIngot, 7.5)], OutputPerMinute: 5)
        ];
        AssertSame.Tiles(expected, result);
    }
//End of Quarter Tile Test

//This test is used to test that a Miner tile has no input, the Miner step of 30 Iron Plates per minute.
    // From Spec example 4: 1.5 Miners for 45 Iron Ore. The recipe table says a Miner makes 30.
    // The expected result is 1 full tile and 1 tile at 0.5, both with an empty Inputs list.
    [Fact]
    public void ForStep_MinerStep_HasZeroInput()
    {
        // Arrange: the Miner step from CalculatorTests
        var step = new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 2, Inputs: [], OutputPerMinute: 45);
        var recipe = RecipeFor(TestItems.IronOre);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out
        List<MachineTile> expected =
        [
            new MachineTile(Number: 1, Use: 1.0, Inputs: [], OutputPerMinute: 30),
            new MachineTile(Number: 2, Use: 0.5, Inputs: [], OutputPerMinute: 15)
        ];
        AssertSame.Tiles(expected, result);
    }
//End of Miner Tile Test

//This test is used to test that the tiles always match the step, for every step of 130 Cables per minute.
    // No new numbers here: the tile count must be the step's MachineCount,
    // and all tile rates added up must be the step's rates.
    [Theory]
    [InlineData(nameof(TestItems.Cable), Machine.Constructor, 5, nameof(TestItems.Wire), 260, 130)]
    [InlineData(nameof(TestItems.Wire), Machine.Constructor, 9, nameof(TestItems.CopperIngot), 130, 260)]
    [InlineData(nameof(TestItems.CopperIngot), Machine.Smelter, 5, nameof(TestItems.CopperOre), 130, 130)]
    [InlineData(nameof(TestItems.CopperOre), Machine.Miner, 5, null, 0, 130)]
    public void ForStep_Cable130PerMinute_TilesAddUpToStep(string itemName, Machine machine, int machineCount, string? inputName, double inputPerMinute, double outputPerMinute)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);
        var input = TestItems.GetOrNull(inputName);

        // Arrange: one step from CalculatorTests
        var step = new Step(item, machine, machineCount, InputsFor(input, inputPerMinute), outputPerMinute);
        var recipe = RecipeFor(item);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out (the 6 means: compare to 6 decimals)
        Assert.Equal(machineCount, result.Count);
        Assert.Equal(outputPerMinute, result.Sum(tile => tile.OutputPerMinute), 6);
        Assert.Equal(inputPerMinute, result.Sum(tile => tile.Inputs.Sum(tileInput => tileInput.PerMinute)), 6);
    }
//End of Tiles Add Up Test

//This test is used to test the shape of the tiles for 130 Cables per minute.
    // The expected result is: numbers go 1, 2, 3..., every tile but the last is full,
    // and the last tile is used more than 0 and not more than 1.
    [Fact]
    public void ForStep_Cable130PerMinute_OnlyLastTileIsPartial()
    {
        // Arrange: the Cable step from CalculatorTests
        var step = new Step(Item: TestItems.Cable, Machine: Machine.Constructor, MachineCount: 5, Inputs: [new RecipeInput(TestItems.Wire, 260)], OutputPerMinute: 130);
        var recipe = RecipeFor(TestItems.Cable);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out
        for (int i = 0; i < result.Count; i++)
        {
            Assert.Equal(i + 1, result[i].Number);
        }
        foreach (var tile in result.Take(result.Count - 1))
        {
            Assert.Equal(1.0, tile.Use);
        }
        var lastTile = result[^1];
        Assert.InRange(lastTile.Use, 0.0001, 1.0);
        Assert.True(lastTile.Use < 1.0);
    }
//End of Only Last Partial Test

//This test is used to test a machine with two inputs, the Assembler step of 20 Rotors per minute (week 5 layout).
    // From Spec example 3: 5 Assemblers (20 / 4 is exactly 5). One Assembler takes 20 Iron Rod and 100 Screw and makes 4 Rotor.
    // The expected result is 5 full tiles, each with BOTH inputs in recipe order: Iron Rod first, then Screw.
    [Fact]
    public void ForStep_Rotor20PerMinute_EveryTileHasBothInputs()
    {
        // Arrange: the Assembler step from CalculatorTests
        var step = new Step(Item: TestItems.Rotor, Machine: Machine.Assembler, MachineCount: 5, Inputs: [new RecipeInput(TestItems.IronRod, 100), new RecipeInput(TestItems.Screw, 500)], OutputPerMinute: 20);
        var recipe = RecipeFor(TestItems.Rotor);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out
        List<MachineTile> expected =
        [
            new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], OutputPerMinute: 4),
            new MachineTile(Number: 2, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], OutputPerMinute: 4),
            new MachineTile(Number: 3, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], OutputPerMinute: 4),
            new MachineTile(Number: 4, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], OutputPerMinute: 4),
            new MachineTile(Number: 5, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], OutputPerMinute: 4)
        ];
        AssertSame.Tiles(expected, result);
    }
//End of Two Inputs Tile Test

//This test is used to test that each input adds up to the step, for the Assembler step of 20 Rotors per minute.
    // No new numbers here: all Iron Rod on the tiles must be the step's 100, all Screw must be the step's 500.
    [Fact]
    public void ForStep_Rotor20PerMinute_EachInputAddsUpToStep()
    {
        // Arrange: the Assembler step from CalculatorTests
        var step = new Step(Item: TestItems.Rotor, Machine: Machine.Assembler, MachineCount: 5, Inputs: [new RecipeInput(TestItems.IronRod, 100), new RecipeInput(TestItems.Screw, 500)], OutputPerMinute: 20);
        var recipe = RecipeFor(TestItems.Rotor);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out (the 6 means: compare to 6 decimals)
        var allInputs = result.SelectMany(tile => tile.Inputs).ToList();
        Assert.Equal(100, allInputs.Where(tileInput => tileInput.Item == TestItems.IronRod).Sum(tileInput => tileInput.PerMinute), 6);
        Assert.Equal(500, allInputs.Where(tileInput => tileInput.Item == TestItems.Screw).Sum(tileInput => tileInput.PerMinute), 6);
    }
//End of Inputs Add Up Test

    // Week 6 (#27, tests by Claude): node quality. A Miner, Oil Extractor or Resource Well Extractor makes more
    // on a better node, so its cards must show the rate of that quality (Spec.md, the table of qualities).
    // Steps without a Quality (null) keep the JSON rate: all tests above stay the same.

//This test is used to test the exact machine count of the Miner in hand example 8 (60 Iron Ingot, Miner on Normal).
    // From Spec example 8: RoundUP(60 / 60), the number inside is 1. The expected result is 1.
    [Fact]
    public void Quality_ExactMachineCount_MinerOnNormal_Is1()
    {
        // Arrange: the Miner step of hand example 8
        var step = new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 1, Inputs: [], OutputPerMinute: 60) { Quality = NodeQuality.Normal };
        var recipe = RecipeFor(TestItems.IronOre);

        // Act: get the exact count
        var result = MachineBreakdown.ExactMachineCount(step, recipe);

        // Assert: what must come out
        Assert.Equal(1, result);
    }
//End of Exact Count Normal Miner Test

//This test is used to test the card of the Miner in hand example 8.
    // From Spec example 8 and the table of qualities: 1 Miner on Normal makes 60 Iron Ore per minute.
    // The expected result is 1 full tile that makes 60, with no input.
    [Fact]
    public void Quality_ForStep_MinerOnNormal_Gives1FullTileOf60()
    {
        // Arrange: the Miner step of hand example 8
        var step = new Step(Item: TestItems.IronOre, Machine: Machine.Miner, MachineCount: 1, Inputs: [], OutputPerMinute: 60) { Quality = NodeQuality.Normal };
        var recipe = RecipeFor(TestItems.IronOre);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out
        List<MachineTile> expected =
        [
            new MachineTile(Number: 1, Use: 1.0, Inputs: [], OutputPerMinute: 60)
        ];
        AssertSame.Tiles(expected, result);
    }
//End of Normal Miner Tile Test

//This test is used to test one full machine on a Pure node, for each machine that has a quality.
    // From the Spec table of qualities: on Pure a Miner makes 120, an Oil Extractor 240 m³
    // and a Resource Well Extractor 120 m³ per minute. The step is exactly one full machine.
    // The expected result is 1 full tile with the Pure rate from the Spec table.
    [Theory]
    [InlineData(nameof(TestItems.IronOre), Machine.Miner, 120)]
    [InlineData(nameof(TestItems.CrudeOil), Machine.OilExtractor, 240)]
    [InlineData(nameof(TestItems.NitrogenGas), Machine.ResourceWellExtractor, 120)]
    public void Quality_ForStep_OneMachineOnPure_GivesTheSpecRate(string itemName, Machine machine, double pureRate)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Arrange: one full machine on a Pure node
        var step = new Step(item, machine, 1, [], pureRate) { Quality = NodeQuality.Pure };
        var recipe = RecipeFor(item);

        // Act: split the step into tiles
        var result = MachineBreakdown.ForStep(step, recipe);

        // Assert: what must come out
        List<MachineTile> expected =
        [
            new MachineTile(Number: 1, Use: 1.0, Inputs: [], OutputPerMinute: pureRate)
        ];
        AssertSame.Tiles(expected, result);
    }
//End of Pure Tile Test

    // Week 7 (#33, tests by Claude, Jiya uses Step.SpeedFactor in MachineBreakdown):
    // a machine with a Speed factor under 1 runs slower, so its card must show the slower numbers.
    // No hand numbers here: the steps come from Calculate on Mk.1 (see BeltCheck.cs).

//This test is used to test the machine cards of steps with a Speed factor, on Mk.1.
    // A Pure Miner (makes 120, the belt carries 60) and 20 Rotor (the Assembler needs a lot of Screws per machine).
    // The expected result for every step:
    //   - one card per machine, every Use above 0 and at most 1
    //   - the exact machine count is more than MachineCount - 1 and at most MachineCount
    //   - the outputs of all cards add up to the step output
    //   - no card has an input or an output over its line speed
    [Theory]
    [InlineData(nameof(TestItems.IronOre), 120, NodeQuality.Pure)]
    [InlineData(nameof(TestItems.Rotor), 20, NodeQuality.Impure)]
    public void Cap_Mk1_CardsMatchTheStep(string itemName, double perMinute, NodeQuality minerQuality)
    {
        // Arrange: the steps from Calculate on Mk.1, the first Miner on the given quality
        var calculator = new Calculator(TestRecipes.Load());
        var qualities = new Dictionary<int, NodeQuality>();
        var item = TestItems.Get(itemName);
        var firstTry = calculator.Calculate(item, perMinute, null, TestLevels.BeltMk1PipeMk1);
        qualities[firstTry.Steps.FindIndex(step => step.Quality is not null)] = minerQuality;
        var result = calculator.Calculate(item, perMinute, qualities, TestLevels.BeltMk1PipeMk1);

        foreach (var step in result.Steps)
        {
            // Act: make the cards of this step
            var recipe = BeltCheck.RecipeFor(step.Item);
            var tiles = MachineBreakdown.ForStep(step, recipe);
            var exact = MachineBreakdown.ExactMachineCount(step, recipe);

            // Assert: what must come out
            Assert.Equal(step.MachineCount, tiles.Count);
            Assert.All(tiles, tile => Assert.True(tile.Use > 0.0 && tile.Use <= 1.0 + BeltCheck.Tiny, $"{step.Item.Name}: Use {tile.Use}"));
            Assert.True(exact > step.MachineCount - 1 - BeltCheck.Tiny && exact <= step.MachineCount + BeltCheck.Tiny, $"{step.Item.Name}: exact {exact}");
            Assert.Equal(step.OutputPerMinute, tiles.Sum(tile => tile.OutputPerMinute), 6);
            foreach (var tile in tiles)
            {
                Assert.True(tile.OutputPerMinute <= LineSpeeds.For(step.Item, TestLevels.BeltMk1PipeMk1) + BeltCheck.Tiny,
                    $"{step.Item.Name}: one card makes {tile.OutputPerMinute}/min");
                foreach (var input in tile.Inputs)
                {
                    Assert.True(input.PerMinute <= LineSpeeds.For(input.Item, TestLevels.BeltMk1PipeMk1) + BeltCheck.Tiny,
                        $"{step.Item.Name}: one card needs {input.PerMinute}/min {input.Item.Name}");
                }
            }
        }
    }
//End of Capped Cards Test
}
