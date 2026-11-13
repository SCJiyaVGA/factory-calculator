// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes MachineTotals to make them pass:
// a public static class in Core (namespace FactoryCalculator.Core.Calculation) with
//   Dictionary<Machine, int> ByType(CalculationResult result)
// It adds up the rounded MachineCount of every step, per machine type.
// A machine type that is not used is NOT in the dictionary.
//
// Numbers: all from the "will need a total of" lines in the Spec.
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public class MachineTotalsTests
{
//This test is used to test the totals when the same machine type is used in two steps, 130 Cables per minute.
    // From Spec example 2, with the wiki Wire recipe: 5 Constructors for Cable + 9 for Wire.
    // The expected result is Constructor 14, Smelter 5, Miner 5.
    [Fact]
    public void ByType_Cable130PerMinute_Gives14Constructors5Smelters5Miners()
    {
        // Arrange: the result from the Calculator (already tested in CalculatorTests)
        var calculator = new Calculator(new Recipes().LoadDefault());
        var result = calculator.Calculate(Item.Cable, 130);

        // Act: add up per machine type
        var totals = MachineTotals.ByType(result);

        // Assert: what must come out
        var expected = new Dictionary<Machine, int>
        {
            [Machine.Constructor] = 14,
            [Machine.Smelter] = 5,
            [Machine.Miner] = 5
        };
        Assert.Equal(expected, totals);
    }
//End of Cable 130 Totals Test

//This test is used to test that an unused machine type is left out, 120 Iron Ingots per minute.
    // From Spec example 1: "4 Smelters, 4 Miners". No Constructor is used.
    // The expected result is Smelter 4, Miner 4, and no Constructor key.
    [Fact]
    public void ByType_IronIngot120PerMinute_Gives4Smelters4MinersAndNoConstructor()
    {
        // Arrange: the result from the Calculator
        var calculator = new Calculator(new Recipes().LoadDefault());
        var result = calculator.Calculate(Item.IronIngot, 120);

        // Act: add up per machine type
        var totals = MachineTotals.ByType(result);

        // Assert: what must come out
        var expected = new Dictionary<Machine, int>
        {
            [Machine.Smelter] = 4,
            [Machine.Miner] = 4
        };
        Assert.Equal(expected, totals);
        Assert.False(totals.ContainsKey(Machine.Constructor));
    }
//End of Iron Ingot 120 Totals Test

//This test is used to test the totals for 30 and 25 Iron Plates per minute.
    // From Spec examples 4 and 5: "2 Constructor, 2 Smelter, 2 Miner" for both.
    // The expected result is 2 of each machine.
    [Theory]
    [InlineData(30)]
    [InlineData(25)]
    public void ByType_IronPlate_Gives2OfEachMachine(double perMinute)
    {
        // Arrange: the result from the Calculator (perMinute comes from InlineData)
        var calculator = new Calculator(new Recipes().LoadDefault());
        var result = calculator.Calculate(Item.IronPlate, perMinute);

        // Act: add up per machine type
        var totals = MachineTotals.ByType(result);

        // Assert: what must come out
        var expected = new Dictionary<Machine, int>
        {
            [Machine.Constructor] = 2,
            [Machine.Smelter] = 2,
            [Machine.Miner] = 2
        };
        Assert.Equal(expected, totals);
    }
//End of Iron Plate Totals Test

//This test is used to test a result with no steps at all.
    // The expected result is an empty dictionary (not null, no crash).
    [Fact]
    public void ByType_NoSteps_GivesEmptyDictionary()
    {
        // Arrange: an empty result
        var result = new CalculationResult(Steps: [], RawMaterials: []);

        // Act: add up per machine type
        var totals = MachineTotals.ByType(result);

        // Assert: what must come out
        Assert.Empty(totals);
    }
//End of No Steps Totals Test
}
