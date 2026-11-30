namespace FactoryCalculator.Core.Models;

// STUB (shape only): written by Claude in week 7 (#32) so the tests compile.
// What Recipes.Parse gives back: everything that is in recipes.json.
// Items is the item list (in the file order), Recipes are the recipes. A recipe uses the SAME item objects
// as the Items list (so Parse must connect the name "IronOre" in a recipe to the item with that name).
// Tests: RecipesTests
public record RecipeBook(List<Item> Items, List<Recipe> Recipes);
