// Written by Claude for the tests (week 6, #26: recipes from a file next to the program).
// Why this file: LoadDefault (the recipes inside the DLL) goes away in #26.
// The build copies recipes.json next to the test program (week 8, #35: the copy line is in FactoryCalculator.Tests.csproj),
// so the tests read it from there and give the text to Jiya's Parse.
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public static class TestRecipes
{
    // The full path of recipes.json in the folder of the test program.
    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "recipes.json");

    // The text of recipes.json, as it is in the file.
    public static string Json() => File.ReadAllText(FilePath);

    // Week 7 (#32): Parse gives back a RecipeBook (the items AND the recipes).
    // Everything in recipes.json, read with Parse.
    public static RecipeBook Book() => new Recipes().Parse(Json());

    // All recipes from recipes.json, read with Parse.
    public static List<Recipe> Load() => Book().Recipes;

    // All items from recipes.json, read with Parse (in the file order).
    public static List<Item> Items() => Book().Items;
}
