using System.Text.Json.Nodes;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public class RecipeIdValidationTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Parse_DuplicateRecipeId_ThrowsErrorNamingTheId(int duplicateIndex)
    {
        var json = JsonNode.Parse(TestRecipes.Json())!;
        var recipes = json["recipes"]!.AsArray();
        var duplicateId = recipes[0]!["id"]!.GetValue<string>();
        // GUID letter case must not let the same ID pass validation.
        recipes[duplicateIndex]!["id"] = duplicateId.ToUpperInvariant();

        var error = Assert.Throws<InvalidOperationException>(() => new Recipes().Parse(json.ToJsonString()));

        Assert.Contains("Duplicate recipe id", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(duplicateId, error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_DifferentIdsWithTheSameOutput_KeepsBothRecipesInOrder()
    {
        var json = JsonNode.Parse(TestRecipes.Json())!;
        var recipes = json["recipes"]!.AsArray();
        var firstRecipe = recipes[0]!.DeepClone();
        var secondRecipe = firstRecipe.DeepClone();
        var firstId = Guid.Parse(firstRecipe["id"]!.GetValue<string>());
        var secondId = Guid.Parse(recipes[1]!["id"]!.GetValue<string>());
        secondRecipe["id"] = secondId.ToString();
        json["recipes"] = new JsonArray(firstRecipe, secondRecipe);
        var parser = new Recipes();

        // IDs belong to one file, so parsing another file on the same parser is allowed.
        for (var attempt = 0; attempt < 2; attempt++)
        {
            var book = parser.Parse(json.ToJsonString());

            Assert.Equal(new[] { firstId, secondId }, book.Recipes.Select(recipe => recipe.Id));
            Assert.Equal(book.Recipes[0].Outputs[0].Item, book.Recipes[1].Outputs[0].Item);
        }
    }
}
