namespace FactoryCalculator.Core.RecipeData;

using FactoryCalculator.Core.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Recipes
{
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