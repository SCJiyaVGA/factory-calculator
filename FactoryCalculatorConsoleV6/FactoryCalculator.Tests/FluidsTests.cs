// These tests were written by Claude as the "teammate", before the code exists (week 6, #24).
// Jiya writes Fluids.IsFluid (Core, namespace FactoryCalculator.Core.RecipeData) to make them pass.
// Spec.md: fluids are treated as items and shown with m³. The page and the console use IsFluid
// to choose between "m³/min" and "/min".
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public class FluidsTests
{
//This test is used to test the items that are fluids in Spec example 7.
    // The expected result is true for Crude Oil (input) and Heavy Oil Residue (by-product).
    [Theory]
    [InlineData(Item.CrudeOil)]
    [InlineData(Item.HeavyOilResidue)]
    // Week 6 (two-output recipes): the new fluids from the wiki (shown in m³ in the game)
    [InlineData(Item.Water)]
    [InlineData(Item.NitrogenGas)]
    [InlineData(Item.AluminaSolution)]
    [InlineData(Item.SulfuricAcid)]
    [InlineData(Item.NitricAcid)]
    [InlineData(Item.Fuel)]
    [InlineData(Item.Turbofuel)]
    [InlineData(Item.RocketFuel)]
    [InlineData(Item.IonizedFuel)]
    [InlineData(Item.ExcitedPhotonicMatter)]
    // Week 6 (two-output recipes, Jiya's pick): an old item from week 5 that is a fluid on the wiki
    [InlineData(Item.DarkMatterResidue)]
    public void IsFluid_Fluid_IsTrue(Item item)
    {
        // Act: ask if the item is a fluid
        var result = Fluids.IsFluid(item);

        // Assert: what must come out
        Assert.True(result);
    }
//End of Fluid Test

//This test is used to test items that are NOT fluids: an ore, an ingot, and Plastic (made from a fluid, but a normal item).
    // The expected result is false.
    [Theory]
    [InlineData(Item.IronOre)]
    [InlineData(Item.IronIngot)]
    [InlineData(Item.Plastic)]
    [InlineData(Item.None)]
    // Week 6 (two-output recipes): made from fluids, or next to a fluid in a recipe, but normal items
    [InlineData(Item.Rubber)]
    [InlineData(Item.PolymerResin)]
    [InlineData(Item.Bauxite)]
    [InlineData(Item.AluminumScrap)]
    [InlineData(Item.DarkMatterCrystal)]
    public void IsFluid_NotFluid_IsFalse(Item item)
    {
        // Act: ask if the item is a fluid
        var result = Fluids.IsFluid(item);

        // Assert: what must come out
        Assert.False(result);
    }
//End of Not Fluid Test

//This test is used to test that every fluid in the list really is in the recipes (so the list has no typo).
    // The expected result is that each fluid is an input or an output of at least one recipe in recipes.json.
    [Fact]
    public void All_EveryFluidIsInTheRecipes()
    {
        // Arrange: every item that a recipe uses or makes
        var recipes = TestRecipes.Load();
        var usedItems = recipes.SelectMany(recipe => recipe.Inputs.Select(input => input.Item))
            .Concat(recipes.SelectMany(recipe => recipe.Outputs.Select(output => output.Item)))
            .ToHashSet();

        // Assert: what must come out
        Assert.All(Fluids.All, fluid => Assert.Contains(fluid, usedItems));
    }
//End of Fluid List Test
}
