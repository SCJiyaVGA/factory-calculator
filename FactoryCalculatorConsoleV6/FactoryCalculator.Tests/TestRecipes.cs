// Written by Claude for the tests (week 6, #26: recipes from a file next to the program).
// Why this file: LoadDefault (the recipes inside the DLL) goes away in #26.
// The build copies recipes.json next to the test program (the tests reference the Client project),
// so the tests read it from there and give the text to Jiya's Parse, like the console will.
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public static class TestRecipes
{
    // The full path of recipes.json in the folder of the test program.
    public static string FilePath => Path.Combine(AppContext.BaseDirectory, "recipes.json");

    // The text of recipes.json, as it is in the file.
    public static string Json() => File.ReadAllText(FilePath);

    // All recipes from recipes.json, read with Parse.
    public static List<Recipe> Load() => new Recipes().Parse(Json());
}
