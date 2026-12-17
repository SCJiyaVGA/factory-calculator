namespace FactoryCalculator.Core.RecipeData;

using FactoryCalculator.Core.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Recipes
{
    // Tests: RecipesTests (Parse_...)
    public RecipeBook Parse(string json)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        options.Converters.Add(new JsonStringEnumConverter());

        var file = JsonSerializer.Deserialize<JsonFile>(json, options);
        if (file?.Recipes == null)
        {
            throw new InvalidOperationException("The JSON needs to contain recipes!");
        }

        var itemsById = new Dictionary<Guid, Item>();
        foreach (var item in file.Items)
        {
            itemsById.Add(item.Id, item);
        }
        var recipes = new List<Recipe>();
        var recipeIds = new HashSet<Guid>();
        foreach (var recipe in file.Recipes)
        {
            if (!recipeIds.Add(recipe.Id))
            {
                throw new InvalidOperationException($"Duplicate recipe id {recipe.Id} in the recipes list.");
            }

            var inputs = new List<RecipeInput>();
            foreach (var input in recipe.Inputs)
            {
                inputs.Add(new RecipeInput(GetItemById(input.ItemId, itemsById), input.PerMinute));
            }

            var outputs = new List<RecipeOutput>();
            foreach (var output in recipe.Outputs)
            {
                outputs.Add(new RecipeOutput(GetItemById(output.ItemId, itemsById), output.PerMinute));
            }
            recipes.Add(new Recipe(recipe.Id, recipe.Machine, inputs, outputs));
        }
        return new RecipeBook(file.Items, recipes);
    }

    private Item GetItemById(Guid itemId, Dictionary<Guid, Item> itemsById)
    {
        if (!itemsById.TryGetValue(itemId, out var item))
        {
            throw new InvalidOperationException($"Item with id {itemId} not found in the items list.");
        }
        return item;
    }
}
