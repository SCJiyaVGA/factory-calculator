// Written by Claude for the tests (week 5, recipes with several inputs).
// Why this file: Recipe and Step are records with a List inside (Inputs).
// A record compares a List only by "is it the same list object?", not by what is inside.
// So Assert.Equal on two Recipes (or two Steps) fails even when all values are the same.
// These helpers compare field by field, and Assert.Equal on two lists DOES look inside.
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public static class AssertSame
{
    // Same recipes, same order, same inputs.
    public static void Recipes(List<Recipe> expected, List<Recipe> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            Recipe(expected[i], actual[i]);
        }
    }

    // Week 6 (#24): a recipe has a list of outputs. Compared by the list, not by Output/OutputPerMinute,
    // so reading the JSON is tested on its own (Output is Jiya's code, it has its own tests).
    // Week 7 (#32): a recipe has an Id too, so this also checks the Id.
    public static void Recipe(Recipe expected, Recipe actual)
    {
        Assert.Equal(expected.Id, actual.Id);
        RecipeContent(expected, actual);
    }

    // Week 7 (#32): the same recipes, but WITHOUT the Id. For the tests of the real recipes.json:
    // they write the expected recipes from the wiki and do not repeat the 95 GUIDs (other tests check the ids).
    public static void RecipesContent(List<Recipe> expected, List<Recipe> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            RecipeContent(expected[i], actual[i]);
        }
    }

    // Same machine, same inputs, same outputs (the Id is not checked).
    public static void RecipeContent(Recipe expected, Recipe actual)
    {
        Assert.Equal(expected.Machine, actual.Machine);
        Assert.Equal(expected.Inputs, actual.Inputs);
        Assert.Equal(expected.Outputs, actual.Outputs);
    }

    // Same steps, same order, same inputs.
    public static void Steps(List<Step> expected, List<Step> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            Step(expected[i], actual[i]);
        }
    }

    public static void Step(Step expected, Step actual)
    {
        Assert.Equal(expected.Item, actual.Item);
        Assert.Equal(expected.Machine, actual.Machine);
        Assert.Equal(expected.MachineCount, actual.MachineCount);
        Assert.Equal(expected.OutputPerMinute, actual.OutputPerMinute);
        Assert.Equal(expected.Inputs, actual.Inputs);
        // Week 6 (#24): the by-products of this step, empty for most steps.
        Assert.Equal(expected.ByProducts, actual.ByProducts);
    }

    // Week 5 (layout work): MachineTile has a List of inputs too.
    // Same tiles, same order, same inputs.
    public static void Tiles(List<MachineTile> expected, List<MachineTile> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            Tile(expected[i], actual[i]);
        }
    }

    public static void Tile(MachineTile expected, MachineTile actual)
    {
        Assert.Equal(expected.Number, actual.Number);
        Assert.Equal(expected.Use, actual.Use);
        Assert.Equal(expected.OutputPerMinute, actual.OutputPerMinute);
        Assert.Equal(expected.Inputs, actual.Inputs);
    }

    // Week 9 (#44): the inputs on one machine card, same items in the same order, the amounts to 6 decimals
    // (so the order of the math does not matter, for example 20 * 0.6 * 0.5).
    public static void Inputs(List<RecipeInput> expected, List<RecipeInput> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            Assert.Equal(expected[i].Item, actual[i].Item);
            Assert.Equal(expected[i].PerMinute, actual[i].PerMinute, 6);
        }
    }
}
