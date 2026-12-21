using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public class RecipeSearchTests
{
    //This test is used to test that the matching recipe is the same object.
    [Fact]
    public void MakerOf_MatchingOutput_ReturnsSameRecipe()
    {
        // Arrange
        var item = TestItems.IronPlate;
        var other = new Recipe(Guid.Empty, Machine.Constructor, [],
            [new RecipeOutput(TestItems.IronRod, 1)]);
        var expected = new Recipe(Guid.Empty, Machine.Constructor, [],
            [new RecipeOutput(item, 1)]);
        List<Recipe> recipes = [other, expected];

        // Act
        var result = recipes.MakerOf(item);

        // Assert
        Assert.Same(expected, result);
    }
    //End of Same Recipe Test

    //This test is used to test that the first matching recipe wins, even for a by-product.
    [Fact]
    public void MakerOf_TwoMatchingRecipes_ReturnsFirstInList()
    {
        // Arrange
        var item = TestItems.IronPlate;
        var first = new Recipe(Guid.Empty, Machine.Constructor, [],
            [new RecipeOutput(TestItems.IronRod, 1), new RecipeOutput(item, 1)]);
        var second = new Recipe(Guid.Empty, Machine.Assembler, [],
            [new RecipeOutput(item, 1)]);
        List<Recipe> recipes = [first, second];

        // Act
        var result = recipes.MakerOf(item);

        // Assert
        Assert.Same(first, result);
    }
    //End of First Matching Recipe Test

    //This test is used to test that the second output can find its recipe.
    [Fact]
    public void MakerOf_ItemOnlyInSecondOutput_ReturnsSameRecipe()
    {
        // Arrange
        var item = TestItems.IronRod;
        var expected = new Recipe(Guid.Empty, Machine.Constructor, [],
            [new RecipeOutput(TestItems.IronPlate, 1), new RecipeOutput(item, 1)]);
        List<Recipe> recipes = [expected];

        // Act
        var result = recipes.MakerOf(item);

        // Assert
        Assert.Same(expected, result);
    }
    //End of Second Output Test

    //This test is used to test that an input does not count as an output.
    [Fact]
    public void MakerOf_ItemOnlyInInputs_ThrowsArgumentException()
    {
        // Arrange
        var item = TestItems.IronOre;
        var recipe = new Recipe(Guid.Empty, Machine.Smelter,
            [new RecipeInput(item, 1)],
            [new RecipeOutput(TestItems.IronIngot, 1)]);
        List<Recipe> recipes = [recipe];

        // Act
        Action act = () => recipes.MakerOf(item);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }
    //End of Input Only Test

    //This test is used to test that a missing item's name is in the error message.
    [Fact]
    public void MakerOf_NoMatchingRecipe_ThrowsWithItemName()
    {
        // Arrange
        var item = TestItems.Screw;
        var recipe = new Recipe(Guid.Empty, Machine.Constructor, [],
            [new RecipeOutput(TestItems.IronPlate, 1)]);
        List<Recipe> recipes = [recipe];

        // Act
        Action act = () => recipes.MakerOf(item);

        // Assert
        var error = Assert.Throws<ArgumentException>(act);
        Assert.Contains(item.Name, error.Message);
    }
    //End of Missing Item Test

    //This test is used to test that an empty list gives an error.
    [Fact]
    public void MakerOf_EmptyList_ThrowsArgumentException()
    {
        // Arrange
        var item = TestItems.IronPlate;
        List<Recipe> recipes = [];

        // Act
        Action act = () => recipes.MakerOf(item);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }
    //End of Empty List Test
}
