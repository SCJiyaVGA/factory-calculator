namespace FactoryCalculator.Core.RecipeData;

using FactoryCalculator.Core.Models;

// Finds a recipe in the list of recipes. The only place with this search (Calculator, Manifold and Home.razor use it).
// Tests: RecipeSearchTests
public static class RecipeSearch
{
    // The recipe that makes this item: the FIRST recipe in the list with item in its outputs.
    // The order matters: in recipes.json the main recipe of an item comes first.
    // No recipe makes it: ArgumentException with the text "No recipe found for {item}".
    // "this" before the first parameter makes it an extension method, so you can write recipes.MakerOf(item).
    public static Recipe MakerOf(this List<Recipe> recipes, Item item)
    {
        var recipe = recipes.FirstOrDefault(recipe => recipe.Outputs.Any(output => output.Item == item)) ?? throw new ArgumentException($"No recipe found for {item}");
        return recipe;
    }
}
