using FactoryCalculator.Core;

namespace FactoryCalculator.Tests;

public class CalculatorTests
{
    [Fact]
    public void IronIngot120PerMinute_Needs4Smelters4MinersAnd120IronOre()
    {
        var result = Calculator.Calculate(Item.IronIngot, 120);

        List<Step> expectedSteps =
        [
            new Step(Item.IronIngot, Machine.Smelter, 4),
            new Step(Item.IronOre, Machine.Miner, 4)
        ];
        List<RawMaterial> expectedRawMaterials = [new RawMaterial(Item.IronOre, 120)];

        Assert.Equal(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }

    [Fact]
    public void Cable130PerMinute_Needs10Constructors5Smelters5MinersAnd130CopperOre()
    {
        var result = Calculator.Calculate(Item.Cable, 130);

        List<Step> expectedSteps =
        [
            new Step(Item.Cable, Machine.Constructor, 5),
            new Step(Item.Wire, Machine.Constructor, 5),
            new Step(Item.CopperIngot, Machine.Smelter, 5),
            new Step(Item.CopperOre, Machine.Miner, 5)
        ];
        List<RawMaterial> expectedRawMaterials = [new RawMaterial(Item.CopperOre, 130)];

        Assert.Equal(expectedSteps, result.Steps);
        Assert.Equal(expectedRawMaterials, result.RawMaterials);
    }

}