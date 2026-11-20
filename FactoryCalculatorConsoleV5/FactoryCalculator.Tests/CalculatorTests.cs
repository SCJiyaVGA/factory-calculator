using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Core.Calculation;
namespace FactoryCalculator.Tests;

public class CalculatorTests
{
    // Step has Inputs (a list: what this step needs per minute, one RecipeInput per input item) and OutputPerMinute (what it makes), Jiya's hand numbers.
    // An ore step has an empty Inputs list. Steps are compared with AssertSame.Steps, because a List inside a record is not compared by its content.
//This test is used to test the IronIngot when the user is requesting 120 Iron Ingots per minute.
    // The expected result is that the user will need 4 Smelters, 4 Miners and 120 Iron Ore per minute.
    [Fact]
    public void IronIngot120PerMinute_Needs4Smelters4MinersAnd120IronOre()
    {
        // Arrange: what goes in
        var item = Item.IronIngot;
        var perMinute = 120;
        // Recipes from my spec
        var recipes = new Recipes().LoadDefault();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.IronIngot, Machine: Machine.Smelter, MachineCount: 4, Inputs: [new RecipeInput(Item.IronOre, 120)], OutputPerMinute: 120),
            new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 4, Inputs: [], OutputPerMinute: 120)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.IronOre, PerMinute: 120)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Ingot Test

//This test is used to test the Cable Calculation when the user is requesting 130 Cables per minute.
    // The expected result is that the user will need 14 Constructors (5 for Cable, 9 for Wire), 5 Smelters, 5 Miners and 130 Copper Ore per minute.
    // Wire uses the wiki recipe: 15 Copper Ingot in, 30 Wire out per minute, so 260 Wire needs RoundUP(8.7) = 9 Constructors.
    [Fact]
    public void Cable130PerMinute_Needs14Constructors5Smelters5MinersAnd130CopperOre()
    {
        // Arrange: what goes in
        var item = Item.Cable;
        var perMinute = 130;
        // Recipes from my spec
        var recipes = new Recipes().LoadDefault();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.Cable, Machine: Machine.Constructor, MachineCount: 5, Inputs: [new RecipeInput(Item.Wire, 260)], OutputPerMinute: 130),
            new Step(Item: Item.Wire, Machine: Machine.Constructor, MachineCount: 9, Inputs: [new RecipeInput(Item.CopperIngot, 130)], OutputPerMinute: 260),
            new Step(Item: Item.CopperIngot, Machine: Machine.Smelter, MachineCount: 5, Inputs: [new RecipeInput(Item.CopperOre, 130)], OutputPerMinute: 130),
            new Step(Item: Item.CopperOre, Machine: Machine.Miner, MachineCount: 5, Inputs: [], OutputPerMinute: 130)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.CopperOre, PerMinute: 130)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Cable Test

//This test is used to test the IronPlate when the user is requesting 30 Iron Plates per minute.
    // The expected result is that the user will need 2 Constructors, 2 Smelters, 2 Miners and 45 Iron Ore per minute.
    [Fact]
    public void IronPlate30PerMinute_Needs2Constructors2Smelters2MinersAnd45IronOre()
    {
        // Arrange: what goes in
        var item = Item.IronPlate;
        var perMinute = 30;
        // Recipes from my spec
        var recipes = new Recipes().LoadDefault();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.IronPlate, Machine: Machine.Constructor, MachineCount: 2, Inputs: [new RecipeInput(Item.IronIngot, 45)], OutputPerMinute: 30),
            new Step(Item: Item.IronIngot, Machine: Machine.Smelter, MachineCount: 2, Inputs: [new RecipeInput(Item.IronOre, 45)], OutputPerMinute: 45),
            new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 2, Inputs: [], OutputPerMinute: 45)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.IronOre, PerMinute: 45)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Plate Test

//This test is used to test what happens when there is no recipe for the item the user is requesting.
    // The expected result is that Calculate throws an ArgumentException.
    [Fact]
    public void IronPlateWithEmptyRecipeList_ThrowsArgumentException()
    {
        // Arrange: what goes in
        var item = Item.IronPlate;
        var perMinute = 30;
        // No recipes at all
        var recipes = new List<Recipe>();

        // Act and Assert: the calculation must throw an ArgumentException
        Assert.Throws<ArgumentException>(() => new Calculator(recipes).Calculate(item, perMinute));
    }
//End of Empty Recipe List Test

//This test is used to test what happens when the user is requesting a raw ore directly, 50 Iron Ore per minute.
    // 50 is not a multiple of 30, so the machines are rounded up. The expected result is 2 Miners and 50 Iron Ore per minute.
    [Fact]
    public void IronOre50PerMinute_Needs2MinersAnd50IronOre()
    {
        // Arrange: what goes in
        var item = Item.IronOre;
        var perMinute = 50;
        // Recipes from my spec
        var recipes = new Recipes().LoadDefault();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 2, Inputs: [], OutputPerMinute: 50)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.IronOre, PerMinute: 50)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Ore Test

//This test is used to test that the amounts are not rounded when the user is requesting 25 Iron Plates per minute (from my hand calculation).
    // The expected result is that the user will need 2 Constructors, 2 Smelters, 2 Miners and 37.5 Iron Ore per minute.
    [Fact]
    public void IronPlate25PerMinute_Needs2Constructors2Smelters2MinersAnd37_5IronOre()
    {
        // Arrange: what goes in
        var item = Item.IronPlate;
        var perMinute = 25;
        // Recipes from my spec
        var recipes = new Recipes().LoadDefault();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.IronPlate, Machine: Machine.Constructor, MachineCount: 2, Inputs: [new RecipeInput(Item.IronIngot, 37.5)], OutputPerMinute: 25),
            new Step(Item: Item.IronIngot, Machine: Machine.Smelter, MachineCount: 2, Inputs: [new RecipeInput(Item.IronOre, 37.5)], OutputPerMinute: 37.5),
            new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 2, Inputs: [], OutputPerMinute: 37.5)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.IronOre, PerMinute: 37.5)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Plate 25 Test

//This test is used to test a very small rate, when the user is requesting 1 Cable per minute (from my hand calculation).
    // Every step still needs at least 1 machine. The expected result is 2 Constructors, 1 Smelter, 1 Miner and 1 Copper Ore per minute.
    [Fact]
    public void Cable1PerMinute_Needs2Constructors1Smelter1MinerAnd1CopperOre()
    {
        // Arrange: what goes in
        var item = Item.Cable;
        var perMinute = 1;
        // Recipes from my spec
        var recipes = new Recipes().LoadDefault();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.Cable, Machine: Machine.Constructor, MachineCount: 1, Inputs: [new RecipeInput(Item.Wire, 2)], OutputPerMinute: 1),
            new Step(Item: Item.Wire, Machine: Machine.Constructor, MachineCount: 1, Inputs: [new RecipeInput(Item.CopperIngot, 1)], OutputPerMinute: 2),
            new Step(Item: Item.CopperIngot, Machine: Machine.Smelter, MachineCount: 1, Inputs: [new RecipeInput(Item.CopperOre, 1)], OutputPerMinute: 1),
            new Step(Item: Item.CopperOre, Machine: Machine.Miner, MachineCount: 1, Inputs: [], OutputPerMinute: 1)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.CopperOre, PerMinute: 1)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Cable 1 Test

//This test is used to test what happens when the user is requesting 0 or a negative amount of Iron Plates per minute.
    // My choice: Core refuses 0 or negative amounts. The expected result is that Calculate throws an ArgumentOutOfRangeException.
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void IronPlateWithZeroOrNegativePerMinute_ThrowsArgumentOutOfRangeException(double perMinute)
    {
        // Arrange: what goes in (perMinute comes from InlineData)
        var item = Item.IronPlate;
        // Recipes from my spec
        var recipes = new Recipes().LoadDefault();

        // Act and Assert: the calculation must throw an ArgumentOutOfRangeException
        Assert.Throws<ArgumentOutOfRangeException>(() => new Calculator(recipes).Calculate(item, perMinute));
    }
//End of Zero Or Negative Test

//This test is used to test the Rotor when the user is requesting 20 Rotors per minute (example 3 in my spec, wiki numbers).
    // Rotor has two inputs: Iron Rod and Screw. Rule A (spec line 16): the same item in two places gets its own steps and machines.
    // The steps come branch by branch: first the whole Iron Rod branch down to the ore, then the whole Screw branch.
    // The Iron Ore from both branches is one raw material with the total: 100 + 125 = 225.
    [Fact]
    public void Rotor20PerMinute_StepsBranchByBranchAnd225IronOre()
    {
        // Arrange: what goes in
        var item = Item.Rotor;
        var perMinute = 20;
        // Recipes from my spec
        var recipes = new Recipes().LoadDefault();

        // Act: run the calculation
        var calculator = new Calculator(recipes);
        var result = calculator.Calculate(item, perMinute);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.Rotor, Machine: Machine.Assembler, MachineCount: 5, Inputs: [new RecipeInput(Item.IronRod, 100), new RecipeInput(Item.Screw, 500)], OutputPerMinute: 20),
            // Iron Rod branch
            new Step(Item: Item.IronRod, Machine: Machine.Constructor, MachineCount: 7, Inputs: [new RecipeInput(Item.IronIngot, 100)], OutputPerMinute: 100),
            new Step(Item: Item.IronIngot, Machine: Machine.Smelter, MachineCount: 4, Inputs: [new RecipeInput(Item.IronOre, 100)], OutputPerMinute: 100),
            new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 4, Inputs: [], OutputPerMinute: 100),
            // Screw branch
            new Step(Item: Item.Screw, Machine: Machine.Constructor, MachineCount: 13, Inputs: [new RecipeInput(Item.IronRod, 125)], OutputPerMinute: 500),
            new Step(Item: Item.IronRod, Machine: Machine.Constructor, MachineCount: 9, Inputs: [new RecipeInput(Item.IronIngot, 125)], OutputPerMinute: 125),
            new Step(Item: Item.IronIngot, Machine: Machine.Smelter, MachineCount: 5, Inputs: [new RecipeInput(Item.IronOre, 125)], OutputPerMinute: 125),
            new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 5, Inputs: [], OutputPerMinute: 125)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.IronOre, PerMinute: 225)
        ];

        AssertSame.Steps(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Rotor Test

//This test is used to test the machine totals of the Rotor example (the summary line of example 3 in my spec).
    // The expected result is 5 Assemblers, 29 Constructors (7 + 13 + 9), 9 Smelters (4 + 5) and 9 Miners (4 + 5).
    [Fact]
    public void Rotor20PerMinute_Totals5Assemblers29Constructors9Smelters9Miners()
    {
        // Arrange: what goes in
        var recipes = new Recipes().LoadDefault();
        var result = new Calculator(recipes).Calculate(Item.Rotor, 20);

        // Act: add up the machines per type
        var totals = MachineTotals.ByType(result);

        // Assert: what must come out
        Dictionary<Machine, int> expected = new()
        {
            [Machine.Assembler] = 5,
            [Machine.Constructor] = 29,
            [Machine.Smelter] = 9,
            [Machine.Miner] = 9
        };
        Assert.Equal(expected, totals);
    }
//End of Rotor Totals Test

//This test is used to test a recipe where BOTH inputs are ores (new in week 5: Steel Ingot from the wiki).
    // 45 Steel Ingot per minute is exactly what one Foundry makes, so the ores are the wiki numbers: 45 Iron Ore and 45 Coal.
    // The expected result is the steps Steel Ingot, Iron Ore, Coal (recipe order) and two raw materials.
    [Fact]
    public void SteelIngot45PerMinute_NeedsIronOreAndCoal()
    {
        // Arrange: what goes in
        var recipes = new Recipes().LoadDefault();

        // Act: run the calculation
        var result = new Calculator(recipes).Calculate(Item.SteelIngot, 45);

        // Assert: what must come out
        List<Item> expectedStepItems = [Item.SteelIngot, Item.IronOre, Item.Coal];
        Assert.Equal(expectedStepItems, result.Steps.Select(step => step.Item).ToList());
        Assert.Equal(Machine.Foundry, result.Steps[0].Machine);
        Assert.Equal(1, result.Steps[0].MachineCount);
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.IronOre, PerMinute: 45),
            new RawMaterial(Item: Item.Coal, PerMinute: 45)
        ];
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Steel Ingot Test

//This test is used to test that every item in the real file can be calculated, even the deepest tree (Magnetic Field Generator).
    // No new numbers here: it only checks that Calculate does not crash, makes at least one step and ends at raw materials.
    [Fact]
    public void EveryItem_CanBeCalculated()
    {
        // Arrange: the real recipes and every item except None
        var recipes = new Recipes().LoadDefault();
        var calculator = new Calculator(recipes);
        var allItems = Enum.GetValues<Item>().Where(item => item != Item.None);

        foreach (var item in allItems)
        {
            // Act: run the calculation
            var result = calculator.Calculate(item, 10);

            // Assert: what must come out
            Assert.Equal(item, result.Steps[0].Item);
            Assert.NotEmpty(result.RawMaterials);
        }
    }
//End of Every Item Test
}
