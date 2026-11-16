// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes the two methods in Recipes (Core, namespace FactoryCalculator.Core.RecipeData) to make them pass:
//   public List<Recipe> Parse(string json)   -> turns JSON text into recipes
//   public List<Recipe> LoadDefault()        -> reads the built-in recipes.json and calls Parse
// Week 5: a recipe has a LIST of inputs. Each input is a RecipeInput(Item, PerMinute). An ore has an empty list.
// Recipes are compared with AssertSame.Recipes, because a List inside a record is not compared by its content.
using System.Text.Json;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.RecipeData;

namespace FactoryCalculator.Tests;

public class RecipesTests
{
//This test is used to test that one recipe in the JSON text becomes one Recipe.
    // The expected result is Iron Plate, made by a Constructor, 20 per minute, from 30 Iron Ingot.
    [Fact]
    public void Parse_OneRecipe_GivesThatRecipe()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "IronPlate", "machine": "Constructor", "outputPerMinute": 20, "inputs": [ { "item": "IronIngot", "perMinute": 30 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Item.IronPlate, Machine.Constructor, 20, [new RecipeInput(Item.IronIngot, 30)])
        ];
        AssertSame.Recipes(expected, result);
    }
//End of One Recipe Test

//This test is used to test a recipe with two inputs (new in week 5).
    // The expected result is Rotor, made by an Assembler, 4 per minute, from 20 Iron Rod and 100 Screw, in this order.
    [Fact]
    public void Parse_TwoInputs_GivesBothInputsInOrder()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "Rotor", "machine": "Assembler", "outputPerMinute": 4, "inputs": [ { "item": "IronRod", "perMinute": 20 }, { "item": "Screw", "perMinute": 100 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Item.Rotor, Machine.Assembler, 4, [new RecipeInput(Item.IronRod, 20), new RecipeInput(Item.Screw, 100)])
        ];
        AssertSame.Recipes(expected, result);
    }
//End of Two Inputs Test

//This test is used to test an ore recipe, where "inputs" is an empty list.
    // The expected result is a Recipe with an empty Inputs list.
    [Fact]
    public void Parse_OreWithEmptyInputs_GivesRecipeWithNoInputs()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "IronOre", "machine": "Miner", "outputPerMinute": 30, "inputs": [] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Item.IronOre, Machine.Miner, 30, [])
        ];
        AssertSame.Recipes(expected, result);
    }
//End of Empty Inputs Test

//This test is used to test that many recipes come out in the same order as in the text.
    // The expected result is Copper Ore, Copper Ingot, Wire, in this order.
    [Fact]
    public void Parse_ThreeRecipes_KeepsTheOrder()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "CopperOre", "machine": "Miner", "outputPerMinute": 30, "inputs": [] },
              { "output": "CopperIngot", "machine": "Smelter", "outputPerMinute": 30, "inputs": [ { "item": "CopperOre", "perMinute": 30 } ] },
              { "output": "Wire", "machine": "Constructor", "outputPerMinute": 60, "inputs": [ { "item": "CopperIngot", "perMinute": 30 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Item.CopperOre, Machine.Miner, 30, []),
            new Recipe(Item.CopperIngot, Machine.Smelter, 30, [new RecipeInput(Item.CopperOre, 30)]),
            new Recipe(Item.Wire, Machine.Constructor, 60, [new RecipeInput(Item.CopperIngot, 30)])
        ];
        AssertSame.Recipes(expected, result);
    }
//End of Order Test

//This test is used to test that numbers with a decimal point work (the record uses double).
    // The expected result is 7.5 per minute out and 22.5 per minute in.
    [Fact]
    public void Parse_DecimalNumbers_AreRead()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "Concrete", "machine": "Constructor", "outputPerMinute": 7.5, "inputs": [ { "item": "Limestone", "perMinute": 22.5 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Item.Concrete, Machine.Constructor, 7.5, [new RecipeInput(Item.Limestone, 22.5)])
        ];
        AssertSame.Recipes(expected, result);
    }
//End of Decimal Test

//This test is used to test that PascalCase names (like in C#) also work, not only camelCase.
    // The expected result is the same Recipe as with camelCase names, also inside the inputs.
    [Fact]
    public void Parse_PascalCaseNames_AlsoWork()
    {
        // Arrange: what goes in
        var json = """
            [
              { "Output": "Wire", "Machine": "Constructor", "OutputPerMinute": 60, "Inputs": [ { "Item": "CopperIngot", "PerMinute": 30 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Item.Wire, Machine.Constructor, 60, [new RecipeInput(Item.CopperIngot, 30)])
        ];
        AssertSame.Recipes(expected, result);
    }
//End of PascalCase Test

//This test is used to test an item that is not in the Item enum.
    // The expected result is a JsonException (GoldOre does not exist).
    [Fact]
    public void Parse_UnknownItem_ThrowsJsonException()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "GoldOre", "machine": "Miner", "outputPerMinute": 30, "inputs": [] }
            ]
            """;

        // Act and Assert: it must fail with a JSON error
        Assert.ThrowsAny<JsonException>(() => new Recipes().Parse(json));
    }
//End of Unknown Item Test

//This test is used to test an item inside the inputs list that is not in the Item enum.
    // The expected result is a JsonException (GoldIngot does not exist).
    [Fact]
    public void Parse_UnknownInputItem_ThrowsJsonException()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "IronPlate", "machine": "Constructor", "outputPerMinute": 20, "inputs": [ { "item": "GoldIngot", "perMinute": 30 } ] }
            ]
            """;

        // Act and Assert: it must fail with a JSON error
        Assert.ThrowsAny<JsonException>(() => new Recipes().Parse(json));
    }
//End of Unknown Input Item Test

//This test is used to test a machine that is not in the Machine enum.
    // The expected result is a JsonException (Toaster does not exist; Assembler is a real machine now).
    [Fact]
    public void Parse_UnknownMachine_ThrowsJsonException()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "IronPlate", "machine": "Toaster", "outputPerMinute": 20, "inputs": [ { "item": "IronIngot", "perMinute": 30 } ] }
            ]
            """;

        // Act and Assert: it must fail with a JSON error
        Assert.ThrowsAny<JsonException>(() => new Recipes().Parse(json));
    }
//End of Unknown Machine Test

//This test is used to test JSON text that is broken (the closing ] is missing).
    // The expected result is a JsonException.
    [Fact]
    public void Parse_BrokenJson_ThrowsJsonException()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "IronOre", "machine": "Miner", "outputPerMinute": 30, "inputs": [] }
            """;

        // Act and Assert: it must fail with a JSON error
        Assert.ThrowsAny<JsonException>(() => new Recipes().Parse(json));
    }
//End of Broken Json Test

//This test is used to test a number written as text ("30" instead of 30).
    // The expected result is a JsonException, so a typo in the file is found fast.
    [Fact]
    public void Parse_NumberAsText_ThrowsJsonException()
    {
        // Arrange: what goes in
        var json = """
            [
              { "output": "IronOre", "machine": "Miner", "outputPerMinute": "30", "inputs": [] }
            ]
            """;

        // Act and Assert: it must fail with a JSON error
        Assert.ThrowsAny<JsonException>(() => new Recipes().Parse(json));
    }
//End of Number As Text Test

//This test is used to test that the real built-in recipes.json has the right 27 recipes.
    // The expected result is the recipes from satisfactory.wiki.gg, in the same order as the file.
    // Ores use the Miner rate 30 from the spec (not from the wiki).
    // Week 5: Rotor is new (20 Iron Rod + 100 Screw -> 4 Rotor in an Assembler).
    [Fact]
    public void LoadDefault_GivesThe27RecipesFromTheWiki()
    {
        // Arrange: the 27 recipes from the wiki
        List<Recipe> expected =
        [
            new Recipe(Item.IronOre, Machine.Miner, 30, []),
            new Recipe(Item.IronIngot, Machine.Smelter, 30, [new RecipeInput(Item.IronOre, 30)]),
            new Recipe(Item.IronPlate, Machine.Constructor, 20, [new RecipeInput(Item.IronIngot, 30)]),
            new Recipe(Item.IronRod, Machine.Constructor, 15, [new RecipeInput(Item.IronIngot, 15)]),
            new Recipe(Item.Screw, Machine.Constructor, 40, [new RecipeInput(Item.IronRod, 10)]),
            new Recipe(Item.IronRebar, Machine.Constructor, 15, [new RecipeInput(Item.IronRod, 15)]),
            new Recipe(Item.Rotor, Machine.Assembler, 4, [new RecipeInput(Item.IronRod, 20), new RecipeInput(Item.Screw, 100)]),

            new Recipe(Item.CopperOre, Machine.Miner, 30, []),
            new Recipe(Item.CopperIngot, Machine.Smelter, 30, [new RecipeInput(Item.CopperOre, 30)]),
            new Recipe(Item.Wire, Machine.Constructor, 30, [new RecipeInput(Item.CopperIngot, 15)]),
            new Recipe(Item.Cable, Machine.Constructor, 30, [new RecipeInput(Item.Wire, 60)]),
            new Recipe(Item.CopperSheet, Machine.Constructor, 10, [new RecipeInput(Item.CopperIngot, 20)]),
            new Recipe(Item.CopperPowder, Machine.Constructor, 50, [new RecipeInput(Item.CopperIngot, 300)]),

            new Recipe(Item.CateriumOre, Machine.Miner, 30, []),
            new Recipe(Item.CateriumIngot, Machine.Smelter, 15, [new RecipeInput(Item.CateriumOre, 45)]),
            new Recipe(Item.Quickwire, Machine.Constructor, 60, [new RecipeInput(Item.CateriumIngot, 12)]),

            new Recipe(Item.Limestone, Machine.Miner, 30, []),
            new Recipe(Item.Concrete, Machine.Constructor, 15, [new RecipeInput(Item.Limestone, 45)]),

            new Recipe(Item.RawQuartz, Machine.Miner, 30, []),
            new Recipe(Item.QuartzCrystal, Machine.Constructor, 22.5, [new RecipeInput(Item.RawQuartz, 37.5)]),
            new Recipe(Item.Silica, Machine.Constructor, 37.5, [new RecipeInput(Item.RawQuartz, 22.5)]),

            new Recipe(Item.Coal, Machine.Miner, 30, []),
            new Recipe(Item.Diamonds, Machine.ParticleAccelerator, 30, [new RecipeInput(Item.Coal, 600)]),
            new Recipe(Item.TimeCrystal, Machine.Converter, 6, [new RecipeInput(Item.Diamonds, 12)]),

            new Recipe(Item.Sam, Machine.Miner, 30, []),
            new Recipe(Item.ReanimatedSam, Machine.Constructor, 30, [new RecipeInput(Item.Sam, 120)]),
            new Recipe(Item.DarkMatterResidue, Machine.Converter, 100, [new RecipeInput(Item.ReanimatedSam, 50)]),
        ];

        // Act: read the built-in file
        var result = new Recipes().LoadDefault();

        // Assert: what must come out
        AssertSame.Recipes(expected, result);
    }
//End of Real File Test

//This test is used to test each one-input recipe one by one, so a failing row shows which recipe is wrong.
    // The expected result is the numbers from the wiki page of the machine (Constructor, Smelter, Converter, Particle Accelerator).
    // Ores use the Miner rate 30 from the spec. input = null means an ore: the Inputs list is empty.
    [Theory]
    // Changed to the wiki numbers
    [InlineData(Item.CateriumIngot, Machine.Smelter, 15, Item.CateriumOre, 45)]
    [InlineData(Item.Wire, Machine.Constructor, 30, Item.CopperIngot, 15)]
    [InlineData(Item.Quickwire, Machine.Constructor, 60, Item.CateriumIngot, 12)]
    [InlineData(Item.Concrete, Machine.Constructor, 15, Item.Limestone, 45)]
    // New ores
    [InlineData(Item.RawQuartz, Machine.Miner, 30, null, 0)]
    [InlineData(Item.Coal, Machine.Miner, 30, null, 0)]
    [InlineData(Item.Sam, Machine.Miner, 30, null, 0)]
    // New recipes
    [InlineData(Item.IronRod, Machine.Constructor, 15, Item.IronIngot, 15)]
    [InlineData(Item.Screw, Machine.Constructor, 40, Item.IronRod, 10)]
    [InlineData(Item.IronRebar, Machine.Constructor, 15, Item.IronRod, 15)]
    [InlineData(Item.CopperSheet, Machine.Constructor, 10, Item.CopperIngot, 20)]
    [InlineData(Item.CopperPowder, Machine.Constructor, 50, Item.CopperIngot, 300)]
    [InlineData(Item.QuartzCrystal, Machine.Constructor, 22.5, Item.RawQuartz, 37.5)]
    [InlineData(Item.Silica, Machine.Constructor, 37.5, Item.RawQuartz, 22.5)]
    [InlineData(Item.Diamonds, Machine.ParticleAccelerator, 30, Item.Coal, 600)]
    [InlineData(Item.TimeCrystal, Machine.Converter, 6, Item.Diamonds, 12)]
    [InlineData(Item.ReanimatedSam, Machine.Constructor, 30, Item.Sam, 120)]
    [InlineData(Item.DarkMatterResidue, Machine.Converter, 100, Item.ReanimatedSam, 50)]
    public void LoadDefault_RecipeMatchesWiki(Item output, Machine machine, double outputPerMinute, Item? input, double inputPerMinute)
    {
        // Arrange: the recipe from the wiki (the values come from InlineData)
        List<RecipeInput> inputs = input == null ? [] : [new RecipeInput(input.Value, inputPerMinute)];
        var expected = new Recipe(output, machine, outputPerMinute, inputs);

        // Act: read the built-in file and find the recipe for this item
        var result = new Recipes().LoadDefault().Single(recipe => recipe.Output == output);

        // Assert: what must come out
        AssertSame.Recipe(expected, result);
    }
//End of Wiki Recipe Test

//This test is used to test the Rotor recipe from the wiki, the first recipe with two inputs.
    // The expected result is 4 Rotor per minute in an Assembler, from 20 Iron Rod and 100 Screw per minute.
    [Fact]
    public void LoadDefault_RotorHasTwoInputsFromTheWiki()
    {
        // Arrange: the Rotor recipe from the wiki
        var expected = new Recipe(Item.Rotor, Machine.Assembler, 4, [new RecipeInput(Item.IronRod, 20), new RecipeInput(Item.Screw, 100)]);

        // Act: read the built-in file and find the Rotor recipe
        var result = new Recipes().LoadDefault().Single(recipe => recipe.Output == Item.Rotor);

        // Assert: what must come out
        AssertSame.Recipe(expected, result);
    }
//End of Rotor Recipe Test

//This test is used to test that every item (except None) has a recipe in the real file.
    // The expected result is that the dropdown never shows an item the calculator cannot make.
    [Fact]
    public void LoadDefault_EveryItemHasARecipe()
    {
        // Arrange: every value of the Item enum, without None
        var allItems = Enum.GetValues<Item>().Where(item => item != Item.None);

        // Act: read the built-in file
        var result = new Recipes().LoadDefault();

        // Assert: what must come out
        foreach (var item in allItems)
        {
            Assert.Single(result, recipe => recipe.Output == item);
        }
    }
//End of Every Item Test
}
