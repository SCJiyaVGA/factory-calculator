using FactoryCalculator.Core;

namespace FactoryCalculator.Tests;

public class CalculatorTests
{
//This test is used to test the IronIngot when the user is requesting 120 Iron Ingots per minute. 
    // The expected result is that the user will need 4 Smelters, 4 Miners and 120 Iron Ore per minute.
    [Fact]
    public void IronIngot120PerMinute_Needs4Smelters4MinersAnd120IronOre()
    {
        // Arrange: what goes in
        var item = Item.IronIngot;
        var perMinute = 120;
        // Recipes from my spec
        var recipes = Recipes.All;

        // Act: run the calculation
        var result = Calculator.Calculate(item, perMinute, recipes);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.IronIngot, Machine: Machine.Smelter, MachineCount: 4),
            new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 4)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.IronOre, PerMinute: 120)
        ];

        Assert.Equal(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Ingot Test

//This test is used to test the Cable Calculation when the user is requesting 130 Cables per minute. 
    // The expected result is that the user will need 10 Constructors, 5 Smelters, 5 Miners and 130 Copper Ore per minute.
    [Fact]
    public void Cable130PerMinute_Needs10Constructors5Smelters5MinersAnd130CopperOre()
    {
        // Arrange: what goes in
        var item = Item.Cable;
        var perMinute = 130;
        // Recipes from my spec
        var recipes = Recipes.All;

        // Act: run the calculation
        var result = Calculator.Calculate(item, perMinute, recipes);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.Cable, Machine: Machine.Constructor, MachineCount: 5),
            new Step(Item: Item.Wire, Machine: Machine.Constructor, MachineCount: 5),
            new Step(Item: Item.CopperIngot, Machine: Machine.Smelter, MachineCount: 5),
            new Step(Item: Item.CopperOre, Machine: Machine.Miner, MachineCount: 5)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.CopperOre, PerMinute: 130)
        ];

        Assert.Equal(expectedSteps, result.Steps);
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
        var recipes = Recipes.All;

        // Act: run the calculation
        var result = Calculator.Calculate(item, perMinute, recipes);

        // Assert: what must come out
        List<Step> expectedSteps =
        [
            new Step(Item: Item.IronPlate, Machine: Machine.Constructor, MachineCount: 2),
            new Step(Item: Item.IronIngot, Machine: Machine.Smelter, MachineCount: 2),
            new Step(Item: Item.IronOre, Machine: Machine.Miner, MachineCount: 2)
        ];
        List<RawMaterial> expectedRawMaterials =
        [
            new RawMaterial(Item: Item.IronOre, PerMinute: 45)
        ];

        Assert.Equal(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }
//End of Iron Plate Test
}
