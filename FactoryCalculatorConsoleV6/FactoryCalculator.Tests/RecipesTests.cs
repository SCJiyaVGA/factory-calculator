// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes the method in Recipes (Core, namespace FactoryCalculator.Core.RecipeData) to make them pass:
//   public List<Recipe> Parse(string json)   -> turns JSON text into recipes
// Week 6 (#26): LoadDefault (recipes.json inside the DLL) goes away. The build copies recipes.json
// next to the program, and the RecipeFile_ tests read it from there with TestRecipes (see TestRecipes.cs).
// Parse("null") throws Jiya's own InvalidOperationException with the message from Spec.md.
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

//This test is used to test JSON text that holds no recipes, only null (new in week 6, #26).
    // The expected result is Jiya's own InvalidOperationException with the message from Spec.md.
    // Assert.Throws checks the exact type: a NullReferenceException is not good enough.
    [Fact]
    public void Parse_Null_ThrowsInvalidOperationExceptionWithMyMessage()
    {
        // Arrange: what goes in
        var json = "null";

        // Act: read the text, it must throw
        var exception = Assert.Throws<InvalidOperationException>(() => new Recipes().Parse(json));

        // Assert: the message from Spec.md
        Assert.Equal("The JSON needs to contain recipes!", exception.Message);
    }
//End of Null Test

//This test is used to test that the build puts recipes.json next to the program (new in week 6, #26).
    // The expected result is that the file is in the program's own folder, like the console will read it.
    [Fact]
    public void RecipeFile_IsNextToTheProgram()
    {
        // Act: look in the folder of the program
        var isThere = File.Exists(TestRecipes.FilePath);

        // Assert: what must come out
        Assert.True(isThere, $"recipes.json is missing in {AppContext.BaseDirectory}");
    }
//End of File Next To Program Test

//This test is used to test that the real recipes.json next to the program has the right 43 recipes.
    // The expected result is the recipes from satisfactory.wiki.gg, in the same order as the file.
    // Ores use the Miner rate 30 from the spec (not from the wiki).
    // Week 5: Rotor is new (20 Iron Rod + 100 Screw -> 4 Rotor in an Assembler).
    // Week 5 (wiki recipes): 16 more at the end of the file: Sulfur, the Steel family and the Assembler recipes without liquids.
    [Fact]
    public void RecipeFile_GivesThe43RecipesFromTheWiki()
    {
        // Arrange: the 43 recipes from the wiki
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

            new Recipe(Item.Sulfur, Machine.Miner, 30, []),
            new Recipe(Item.SteelIngot, Machine.Foundry, 45, [new RecipeInput(Item.IronOre, 45), new RecipeInput(Item.Coal, 45)]),
            new Recipe(Item.SteelBeam, Machine.Constructor, 15, [new RecipeInput(Item.SteelIngot, 60)]),
            new Recipe(Item.SteelPipe, Machine.Constructor, 20, [new RecipeInput(Item.SteelIngot, 30)]),
            new Recipe(Item.ReinforcedIronPlate, Machine.Assembler, 5, [new RecipeInput(Item.IronPlate, 30), new RecipeInput(Item.Screw, 60)]),
            new Recipe(Item.ModularFrame, Machine.Assembler, 2, [new RecipeInput(Item.ReinforcedIronPlate, 3), new RecipeInput(Item.IronRod, 12)]),
            new Recipe(Item.SmartPlating, Machine.Assembler, 2, [new RecipeInput(Item.ReinforcedIronPlate, 2), new RecipeInput(Item.Rotor, 2)]),
            new Recipe(Item.AILimiter, Machine.Assembler, 5, [new RecipeInput(Item.CopperSheet, 25), new RecipeInput(Item.Quickwire, 100)]),
            new Recipe(Item.BlackPowder, Machine.Assembler, 30, [new RecipeInput(Item.Coal, 15), new RecipeInput(Item.Sulfur, 15)]),
            new Recipe(Item.EncasedIndustrialBeam, Machine.Assembler, 6, [new RecipeInput(Item.SteelBeam, 18), new RecipeInput(Item.Concrete, 36)]),
            new Recipe(Item.Stator, Machine.Assembler, 5, [new RecipeInput(Item.SteelPipe, 15), new RecipeInput(Item.Wire, 40)]),
            new Recipe(Item.Motor, Machine.Assembler, 5, [new RecipeInput(Item.Rotor, 10), new RecipeInput(Item.Stator, 10)]),
            new Recipe(Item.AutomatedWiring, Machine.Assembler, 2.5, [new RecipeInput(Item.Stator, 2.5), new RecipeInput(Item.Cable, 50)]),
            new Recipe(Item.VersatileFramework, Machine.Assembler, 5, [new RecipeInput(Item.ModularFrame, 2.5), new RecipeInput(Item.SteelBeam, 30)]),
            new Recipe(Item.ElectromagneticControlRod, Machine.Assembler, 4, [new RecipeInput(Item.Stator, 6), new RecipeInput(Item.AILimiter, 4)]),
            new Recipe(Item.MagneticFieldGenerator, Machine.Assembler, 1, [new RecipeInput(Item.VersatileFramework, 2.5), new RecipeInput(Item.ElectromagneticControlRod, 1)]),
        ];

        // Act: read the file next to the program
        var result = TestRecipes.Load();

        // Assert: what must come out
        AssertSame.Recipes(expected, result);
    }
//End of Real File Test

//This test is used to test each two-input recipe from the wiki one by one, so a failing row shows which recipe is wrong.
    // The expected result is the numbers from the wiki page of each item (standard recipe, not the alternates).
    [Theory]
    [InlineData(Item.SteelIngot, Machine.Foundry, 45, Item.IronOre, 45, Item.Coal, 45)]
    [InlineData(Item.ReinforcedIronPlate, Machine.Assembler, 5, Item.IronPlate, 30, Item.Screw, 60)]
    [InlineData(Item.ModularFrame, Machine.Assembler, 2, Item.ReinforcedIronPlate, 3, Item.IronRod, 12)]
    [InlineData(Item.SmartPlating, Machine.Assembler, 2, Item.ReinforcedIronPlate, 2, Item.Rotor, 2)]
    [InlineData(Item.AILimiter, Machine.Assembler, 5, Item.CopperSheet, 25, Item.Quickwire, 100)]
    [InlineData(Item.BlackPowder, Machine.Assembler, 30, Item.Coal, 15, Item.Sulfur, 15)]
    [InlineData(Item.EncasedIndustrialBeam, Machine.Assembler, 6, Item.SteelBeam, 18, Item.Concrete, 36)]
    [InlineData(Item.Stator, Machine.Assembler, 5, Item.SteelPipe, 15, Item.Wire, 40)]
    [InlineData(Item.Motor, Machine.Assembler, 5, Item.Rotor, 10, Item.Stator, 10)]
    [InlineData(Item.AutomatedWiring, Machine.Assembler, 2.5, Item.Stator, 2.5, Item.Cable, 50)]
    [InlineData(Item.VersatileFramework, Machine.Assembler, 5, Item.ModularFrame, 2.5, Item.SteelBeam, 30)]
    [InlineData(Item.ElectromagneticControlRod, Machine.Assembler, 4, Item.Stator, 6, Item.AILimiter, 4)]
    [InlineData(Item.MagneticFieldGenerator, Machine.Assembler, 1, Item.VersatileFramework, 2.5, Item.ElectromagneticControlRod, 1)]
    public void RecipeFile_TwoInputRecipeMatchesWiki(Item output, Machine machine, double outputPerMinute, Item firstInput, double firstPerMinute, Item secondInput, double secondPerMinute)
    {
        // Arrange: the recipe from the wiki (the values come from InlineData)
        var expected = new Recipe(output, machine, outputPerMinute, [new RecipeInput(firstInput, firstPerMinute), new RecipeInput(secondInput, secondPerMinute)]);

        // Act: read the file next to the program and find the recipe for this item
        var result = TestRecipes.Load().Single(recipe => recipe.Output == output);

        // Assert: what must come out
        AssertSame.Recipe(expected, result);
    }
//End of Two Input Wiki Recipe Test

//This test is used to test that every input in the real file can be made, so the Calculator never stops in the middle of a tree.
    // The expected result is that each input item has exactly one recipe.
    [Fact]
    public void RecipeFile_EveryInputHasARecipe()
    {
        // Arrange and Act: read the file next to the program
        var recipes = TestRecipes.Load();

        // Assert: what must come out
        foreach (var input in recipes.SelectMany(recipe => recipe.Inputs))
        {
            Assert.Single(recipes, recipe => recipe.Output == input.Item);
        }
    }
//End of Every Input Test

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
    // Week 5 (wiki recipes): the new ore and the one-input Steel recipes
    [InlineData(Item.Sulfur, Machine.Miner, 30, null, 0)]
    [InlineData(Item.SteelBeam, Machine.Constructor, 15, Item.SteelIngot, 60)]
    [InlineData(Item.SteelPipe, Machine.Constructor, 20, Item.SteelIngot, 30)]
    public void RecipeFile_RecipeMatchesWiki(Item output, Machine machine, double outputPerMinute, Item? input, double inputPerMinute)
    {
        // Arrange: the recipe from the wiki (the values come from InlineData)
        List<RecipeInput> inputs = input == null ? [] : [new RecipeInput(input.Value, inputPerMinute)];
        var expected = new Recipe(output, machine, outputPerMinute, inputs);

        // Act: read the file next to the program and find the recipe for this item
        var result = TestRecipes.Load().Single(recipe => recipe.Output == output);

        // Assert: what must come out
        AssertSame.Recipe(expected, result);
    }
//End of Wiki Recipe Test

//This test is used to test the Rotor recipe from the wiki, the first recipe with two inputs.
    // The expected result is 4 Rotor per minute in an Assembler, from 20 Iron Rod and 100 Screw per minute.
    [Fact]
    public void RecipeFile_RotorHasTwoInputsFromTheWiki()
    {
        // Arrange: the Rotor recipe from the wiki
        var expected = new Recipe(Item.Rotor, Machine.Assembler, 4, [new RecipeInput(Item.IronRod, 20), new RecipeInput(Item.Screw, 100)]);

        // Act: read the file next to the program and find the Rotor recipe
        var result = TestRecipes.Load().Single(recipe => recipe.Output == Item.Rotor);

        // Assert: what must come out
        AssertSame.Recipe(expected, result);
    }
//End of Rotor Recipe Test

//This test is used to test that every item (except None) has a recipe in the real file.
    // The expected result is that the dropdown never shows an item the calculator cannot make.
    [Fact]
    public void RecipeFile_EveryItemHasARecipe()
    {
        // Arrange: every value of the Item enum, without None
        var allItems = Enum.GetValues<Item>().Where(item => item != Item.None);

        // Act: read the file next to the program
        var result = TestRecipes.Load();

        // Assert: what must come out
        foreach (var item in allItems)
        {
            Assert.Single(result, recipe => recipe.Output == item);
        }
    }
//End of Every Item Test
}
