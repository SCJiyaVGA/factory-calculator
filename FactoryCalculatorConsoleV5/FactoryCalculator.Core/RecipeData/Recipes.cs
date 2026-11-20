namespace FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Recipes{
    private const string ResourceName = "FactoryCalculator.Core.RecipeData.recipes.json";

    public List<Recipe> Parse(string json)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        options.Converters.Add(new JsonStringEnumConverter());

        var recipes = JsonSerializer.Deserialize<List<Recipe>>(json, options);
        return recipes ?? throw new NullReferenceException("The JSON need to contain recipes!");

    }

    public List<Recipe> LoadDefault()
    {
        var assembly = typeof(Recipes).Assembly;
        using var stream = assembly.GetManifestResourceStream(ResourceName) ?? throw new InvalidOperationException($"'{ResourceName}' not found");
        using var reader = new StreamReader(stream);
        var text = reader.ReadToEnd();
        return Parse(text);
    }
    
}