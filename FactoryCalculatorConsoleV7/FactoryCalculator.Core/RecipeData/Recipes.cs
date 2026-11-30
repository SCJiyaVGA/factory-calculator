namespace FactoryCalculator.Core.RecipeData;

using FactoryCalculator.Core.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Recipes
{
    // TODO (Jiya): #32 Parse gives back a RecipeBook (the items AND the recipes), not only List<Recipe>.
    // The file is now { "items": [...], "recipes": [...] }. A recipe says its item as a name ("IronOre"),
    // so connect each name to the item from the list. A name that is not in the list stops loading with an
    // InvalidOperationException that says the name. "null" keeps your message. Tests: RecipesTests (Parse_...)
    public List<Recipe> Parse(string json)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        options.Converters.Add(new JsonStringEnumConverter());

        var recipes = JsonSerializer.Deserialize<List<Recipe>>(json, options);
        return recipes ?? throw new InvalidOperationException("The JSON needs to contain recipes!");

    }

}