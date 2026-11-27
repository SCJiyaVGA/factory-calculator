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
              { "machine": "Constructor", "inputs": [ { "item": "IronIngot", "perMinute": 30 } ], "outputs": [ { "item": "IronPlate", "perMinute": 20 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Machine.Constructor, [new RecipeInput(Item.IronIngot, 30)], [new RecipeOutput(Item.IronPlate, 20)])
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
              { "machine": "Assembler", "inputs": [ { "item": "IronRod", "perMinute": 20 }, { "item": "Screw", "perMinute": 100 } ], "outputs": [ { "item": "Rotor", "perMinute": 4 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Machine.Assembler, [new RecipeInput(Item.IronRod, 20), new RecipeInput(Item.Screw, 100)], [new RecipeOutput(Item.Rotor, 4)])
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
              { "machine": "Miner", "inputs": [], "outputs": [ { "item": "IronOre", "perMinute": 30 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.IronOre, 30)])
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
              { "machine": "Miner", "inputs": [], "outputs": [ { "item": "CopperOre", "perMinute": 30 } ] },
              { "machine": "Smelter", "inputs": [ { "item": "CopperOre", "perMinute": 30 } ], "outputs": [ { "item": "CopperIngot", "perMinute": 30 } ] },
              { "machine": "Constructor", "inputs": [ { "item": "CopperIngot", "perMinute": 30 } ], "outputs": [ { "item": "Wire", "perMinute": 60 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.CopperOre, 30)]),
            new Recipe(Machine.Smelter, [new RecipeInput(Item.CopperOre, 30)], [new RecipeOutput(Item.CopperIngot, 30)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.CopperIngot, 30)], [new RecipeOutput(Item.Wire, 60)])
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
              { "machine": "Constructor", "inputs": [ { "item": "Limestone", "perMinute": 22.5 } ], "outputs": [ { "item": "Concrete", "perMinute": 7.5 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Machine.Constructor, [new RecipeInput(Item.Limestone, 22.5)], [new RecipeOutput(Item.Concrete, 7.5)])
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
              { "Machine": "Constructor", "Inputs": [ { "Item": "CopperIngot", "PerMinute": 30 } ], "Outputs": [ { "Item": "Wire", "PerMinute": 60 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Machine.Constructor, [new RecipeInput(Item.CopperIngot, 30)], [new RecipeOutput(Item.Wire, 60)])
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
              { "machine": "Miner", "inputs": [], "outputs": [ { "item": "GoldOre", "perMinute": 30 } ] }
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
              { "machine": "Constructor", "inputs": [ { "item": "GoldIngot", "perMinute": 30 } ], "outputs": [ { "item": "IronPlate", "perMinute": 20 } ] }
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
              { "machine": "Toaster", "inputs": [ { "item": "IronIngot", "perMinute": 30 } ], "outputs": [ { "item": "IronPlate", "perMinute": 20 } ] }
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
              { "machine": "Miner", "inputs": [], "outputs": [ { "item": "IronOre", "perMinute": 30 } ] }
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
              { "machine": "Miner", "inputs": [], "outputs": [ { "item": "IronOre", "perMinute": "30" } ] }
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

//This test is used to test a recipe with two outputs (new in week 6, #24).
    // The expected result is Plastic first (the main output), then Heavy Oil Residue (the by-product), in this order.
    [Fact]
    public void Parse_TwoOutputs_GivesBothOutputsInOrder()
    {
        // Arrange: what goes in (Spec example 7)
        var json = """
            [
              { "machine": "Refinery", "inputs": [ { "item": "CrudeOil", "perMinute": 30 } ], "outputs": [ { "item": "Plastic", "perMinute": 20 }, { "item": "HeavyOilResidue", "perMinute": 10 } ] }
            ]
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 30)], [new RecipeOutput(Item.Plastic, 20), new RecipeOutput(Item.HeavyOilResidue, 10)])
        ];
        AssertSame.Recipes(expected, result);
    }
//End of Two Outputs Test

//This test is used to test Jiya's Recipe.PerMinuteOf for a recipe with two outputs (Spec example 7, new in week 6, #24).
    // The recipe does not mark a main output: each output has its own rate.
    // The expected result is 20 for Plastic and 10 for Heavy Oil Residue.
    [Theory]
    [InlineData(Item.Plastic, 20)]
    [InlineData(Item.HeavyOilResidue, 10)]
    public void PerMinuteOf_EachOutput_GivesItsOwnRate(Item item, double expected)
    {
        // Arrange: the Plastic recipe from Spec example 7
        var recipe = new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 30)], [new RecipeOutput(Item.Plastic, 20), new RecipeOutput(Item.HeavyOilResidue, 10)]);

        // Act: ask for the rate of this output
        var result = recipe.PerMinuteOf(item);

        // Assert: what must come out
        Assert.Equal(expected, result);
    }
//End of Rate Of Output Test

//This test is used to test Jiya's Recipe.PerMinuteOf for a recipe with one output, like all recipes before week 6 (new in week 6, #24).
    // The expected result is 20 for Iron Plate.
    [Fact]
    public void PerMinuteOf_OneOutput_GivesItsRate()
    {
        // Arrange: a recipe with one output
        var recipe = new Recipe(Machine.Constructor, [new RecipeInput(Item.IronIngot, 30)], [new RecipeOutput(Item.IronPlate, 20)]);

        // Act and Assert: what must come out
        Assert.Equal(20, recipe.PerMinuteOf(Item.IronPlate));
    }
//End of Rate Of One Output Test

//This test is used to test Jiya's Recipe.PerMinuteOf for an item that the recipe does not make (new in week 6, #24).
    // Crude Oil is an INPUT of the Refinery, not an output. The expected result is an ArgumentException.
    [Fact]
    public void PerMinuteOf_NotAnOutput_ThrowsArgumentException()
    {
        // Arrange: the Plastic recipe from Spec example 7
        var recipe = new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 30)], [new RecipeOutput(Item.Plastic, 20), new RecipeOutput(Item.HeavyOilResidue, 10)]);

        // Act and Assert: it must throw
        Assert.Throws<ArgumentException>(() => recipe.PerMinuteOf(Item.CrudeOil));
    }
//End of Not An Output Test

//This test is used to test the two new recipes in the real file (new in week 6, #24, Spec example 7).
    // The expected result is the Refinery making 20 Plastic + 10 m³ Heavy Oil Residue from 30 m³ Crude Oil,
    // and the Oil Extractor making 60 m³ Crude Oil from nothing (impure node, like the Miner's 30).
    [Fact]
    public void RecipeFile_HasPlasticAndCrudeOil()
    {
        // Arrange: the two recipes from the spec
        var expectedPlastic = new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 30)], [new RecipeOutput(Item.Plastic, 20), new RecipeOutput(Item.HeavyOilResidue, 10)]);
        var expectedCrudeOil = new Recipe(Machine.OilExtractor, [], [new RecipeOutput(Item.CrudeOil, 60)]);

        // Act: read the file next to the program and find the recipes that have the item in their outputs
        var recipes = TestRecipes.Load();
        var plastic = recipes.Single(recipe => recipe.Outputs.Any(output => output.Item == Item.Plastic));
        var crudeOil = recipes.Single(recipe => recipe.Outputs.Any(output => output.Item == Item.CrudeOil));

        // Assert: what must come out
        AssertSame.Recipe(expectedPlastic, plastic);
        AssertSame.Recipe(expectedCrudeOil, crudeOil);
    }
//End of Plastic Recipe Test


//This test is used to test that the real recipes.json next to the program has the right 95 recipes.
    // The expected result is the recipes from satisfactory.wiki.gg, in the same order as the file.
    // Ores use the Miner rate 30 from the spec (not from the wiki).
    // Week 5: Rotor is new (20 Iron Rod + 100 Screw -> 4 Rotor in an Assembler).
    // Week 5 (wiki recipes): 16 more at the end of the file: Sulfur, the Steel family and the Assembler recipes without liquids.
    // Week 6 (two-output recipes): 50 more at the end: the 16 standard two-output recipes from the wiki and every recipe they need.
    // The order matters: FindRecipe takes the FIRST recipe that makes an item, so the main recipe of a shared item comes first
    // (Water Extractor before Aluminum Scrap, Battery and Non-Fissile Uranium).
    [Fact]
    public void RecipeFile_GivesThe95RecipesFromTheWiki()
    {
        // Arrange: the 95 recipes from the wiki
        // Week 6 (#24): the Oil Extractor (60 from the spec) and the Refinery with two outputs.
        List<Recipe> expected =
        [
            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.IronOre, 30)]),
            new Recipe(Machine.Smelter, [new RecipeInput(Item.IronOre, 30)], [new RecipeOutput(Item.IronIngot, 30)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.IronIngot, 30)], [new RecipeOutput(Item.IronPlate, 20)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.IronIngot, 15)], [new RecipeOutput(Item.IronRod, 15)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.IronRod, 10)], [new RecipeOutput(Item.Screw, 40)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.IronRod, 15)], [new RecipeOutput(Item.IronRebar, 15)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.IronRod, 20), new RecipeInput(Item.Screw, 100)], [new RecipeOutput(Item.Rotor, 4)]),

            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.CopperOre, 30)]),
            new Recipe(Machine.Smelter, [new RecipeInput(Item.CopperOre, 30)], [new RecipeOutput(Item.CopperIngot, 30)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.CopperIngot, 15)], [new RecipeOutput(Item.Wire, 30)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.Wire, 60)], [new RecipeOutput(Item.Cable, 30)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.CopperIngot, 20)], [new RecipeOutput(Item.CopperSheet, 10)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.CopperIngot, 300)], [new RecipeOutput(Item.CopperPowder, 50)]),

            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.CateriumOre, 30)]),
            new Recipe(Machine.Smelter, [new RecipeInput(Item.CateriumOre, 45)], [new RecipeOutput(Item.CateriumIngot, 15)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.CateriumIngot, 12)], [new RecipeOutput(Item.Quickwire, 60)]),

            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.Limestone, 30)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.Limestone, 45)], [new RecipeOutput(Item.Concrete, 15)]),

            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.RawQuartz, 30)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.RawQuartz, 37.5)], [new RecipeOutput(Item.QuartzCrystal, 22.5)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.RawQuartz, 22.5)], [new RecipeOutput(Item.Silica, 37.5)]),

            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.Coal, 30)]),
            new Recipe(Machine.ParticleAccelerator, [new RecipeInput(Item.Coal, 600)], [new RecipeOutput(Item.Diamonds, 30)]),
            new Recipe(Machine.Converter, [new RecipeInput(Item.Diamonds, 12)], [new RecipeOutput(Item.TimeCrystal, 6)]),

            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.Sam, 30)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.Sam, 120)], [new RecipeOutput(Item.ReanimatedSam, 30)]),
            new Recipe(Machine.Converter, [new RecipeInput(Item.ReanimatedSam, 50)], [new RecipeOutput(Item.DarkMatterResidue, 100)]),

            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.Sulfur, 30)]),
            new Recipe(Machine.Foundry, [new RecipeInput(Item.IronOre, 45), new RecipeInput(Item.Coal, 45)], [new RecipeOutput(Item.SteelIngot, 45)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.SteelIngot, 60)], [new RecipeOutput(Item.SteelBeam, 15)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.SteelIngot, 30)], [new RecipeOutput(Item.SteelPipe, 20)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.IronPlate, 30), new RecipeInput(Item.Screw, 60)], [new RecipeOutput(Item.ReinforcedIronPlate, 5)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.ReinforcedIronPlate, 3), new RecipeInput(Item.IronRod, 12)], [new RecipeOutput(Item.ModularFrame, 2)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.ReinforcedIronPlate, 2), new RecipeInput(Item.Rotor, 2)], [new RecipeOutput(Item.SmartPlating, 2)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.CopperSheet, 25), new RecipeInput(Item.Quickwire, 100)], [new RecipeOutput(Item.AILimiter, 5)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.Coal, 15), new RecipeInput(Item.Sulfur, 15)], [new RecipeOutput(Item.BlackPowder, 30)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.SteelBeam, 18), new RecipeInput(Item.Concrete, 36)], [new RecipeOutput(Item.EncasedIndustrialBeam, 6)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.SteelPipe, 15), new RecipeInput(Item.Wire, 40)], [new RecipeOutput(Item.Stator, 5)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.Rotor, 10), new RecipeInput(Item.Stator, 10)], [new RecipeOutput(Item.Motor, 5)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.Stator, 2.5), new RecipeInput(Item.Cable, 50)], [new RecipeOutput(Item.AutomatedWiring, 2.5)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.ModularFrame, 2.5), new RecipeInput(Item.SteelBeam, 30)], [new RecipeOutput(Item.VersatileFramework, 5)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.Stator, 6), new RecipeInput(Item.AILimiter, 4)], [new RecipeOutput(Item.ElectromagneticControlRod, 4)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.VersatileFramework, 2.5), new RecipeInput(Item.ElectromagneticControlRod, 1)], [new RecipeOutput(Item.MagneticFieldGenerator, 1)]),

            new Recipe(Machine.OilExtractor, [], [new RecipeOutput(Item.CrudeOil, 60)]),
            new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 30)], [new RecipeOutput(Item.Plastic, 20), new RecipeOutput(Item.HeavyOilResidue, 10)]),

            // Week 6 (two-output recipes): raw items (Nitrogen Gas uses the impure node rate 30, like the Miner) and the main recipes of shared items
            new Recipe(Machine.WaterExtractor, [], [new RecipeOutput(Item.Water, 120)]),
            new Recipe(Machine.ResourceWellExtractor, [], [new RecipeOutput(Item.NitrogenGas, 30)]),
            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.Bauxite, 30)]),
            new Recipe(Machine.Miner, [], [new RecipeOutput(Item.Uranium, 30)]),
            new Recipe(Machine.Converter, [], [new RecipeOutput(Item.ExcitedPhotonicMatter, 200)]),
            new Recipe(Machine.Refinery, [new RecipeInput(Item.Sulfur, 50), new RecipeInput(Item.Water, 50)], [new RecipeOutput(Item.SulfuricAcid, 50)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.Coal, 25), new RecipeInput(Item.Sulfur, 25)], [new RecipeOutput(Item.CompactedCoal, 25)]),
            new Recipe(Machine.Blender, [new RecipeInput(Item.NitrogenGas, 120), new RecipeInput(Item.Water, 30), new RecipeInput(Item.IronPlate, 10)], [new RecipeOutput(Item.NitricAcid, 30)]),

            // Oil family
            new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 30)], [new RecipeOutput(Item.Rubber, 20), new RecipeOutput(Item.HeavyOilResidue, 20)]),
            new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 60)], [new RecipeOutput(Item.Fuel, 40), new RecipeOutput(Item.PolymerResin, 30)]),
            new Recipe(Machine.Refinery, [new RecipeInput(Item.Fuel, 22.5), new RecipeInput(Item.CompactedCoal, 15)], [new RecipeOutput(Item.Turbofuel, 18.75)]),
            new Recipe(Machine.Blender, [new RecipeInput(Item.Turbofuel, 60), new RecipeInput(Item.NitricAcid, 10)], [new RecipeOutput(Item.RocketFuel, 100), new RecipeOutput(Item.CompactedCoal, 10)]),
            new Recipe(Machine.Refinery, [new RecipeInput(Item.RocketFuel, 40), new RecipeInput(Item.PowerShard, 2.5)], [new RecipeOutput(Item.IonizedFuel, 40), new RecipeOutput(Item.CompactedCoal, 5)]),

            // Aluminum family (Bauxite)
            new Recipe(Machine.Refinery, [new RecipeInput(Item.Bauxite, 120), new RecipeInput(Item.Water, 180)], [new RecipeOutput(Item.AluminaSolution, 120), new RecipeOutput(Item.Silica, 50)]),
            new Recipe(Machine.Refinery, [new RecipeInput(Item.AluminaSolution, 240), new RecipeInput(Item.Coal, 120)], [new RecipeOutput(Item.AluminumScrap, 360), new RecipeOutput(Item.Water, 120)]),
            new Recipe(Machine.Foundry, [new RecipeInput(Item.AluminumScrap, 90), new RecipeInput(Item.Silica, 75)], [new RecipeOutput(Item.AluminumIngot, 60)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.AluminumIngot, 90)], [new RecipeOutput(Item.AluminumCasing, 60)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.AluminumIngot, 30), new RecipeInput(Item.CopperIngot, 10)], [new RecipeOutput(Item.AlcladAluminumSheet, 30)]),

            // Mixed inputs
            new Recipe(Machine.Assembler, [new RecipeInput(Item.AlcladAluminumSheet, 37.5), new RecipeInput(Item.CopperSheet, 22.5)], [new RecipeOutput(Item.HeatSink, 7.5)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.CopperSheet, 15), new RecipeInput(Item.Plastic, 30)], [new RecipeOutput(Item.CircuitBoard, 7.5)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.CircuitBoard, 10), new RecipeInput(Item.Cable, 20), new RecipeInput(Item.Plastic, 40)], [new RecipeOutput(Item.Computer, 2.5)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.Quickwire, 210), new RecipeInput(Item.Cable, 37.5), new RecipeInput(Item.CircuitBoard, 3.75)], [new RecipeOutput(Item.HighSpeedConnector, 3.75)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.Computer, 7.5), new RecipeInput(Item.AILimiter, 3.75), new RecipeInput(Item.HighSpeedConnector, 5.625), new RecipeInput(Item.Plastic, 52.5)], [new RecipeOutput(Item.Supercomputer, 1.875)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.QuartzCrystal, 18), new RecipeInput(Item.Cable, 14), new RecipeInput(Item.ReinforcedIronPlate, 2.5)], [new RecipeOutput(Item.CrystalOscillator, 1)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.ModularFrame, 10), new RecipeInput(Item.SteelPipe, 40), new RecipeInput(Item.EncasedIndustrialBeam, 10), new RecipeInput(Item.Screw, 240)], [new RecipeOutput(Item.HeavyModularFrame, 2)]),
            new Recipe(Machine.Blender, [new RecipeInput(Item.HeavyModularFrame, 1.5), new RecipeInput(Item.AluminumCasing, 75), new RecipeInput(Item.NitrogenGas, 37.5)], [new RecipeOutput(Item.FusedModularFrame, 1.5)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.AluminumCasing, 40), new RecipeInput(Item.CrystalOscillator, 1.25), new RecipeInput(Item.Computer, 2.5)], [new RecipeOutput(Item.RadioControlUnit, 2.5)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.FusedModularFrame, 1), new RecipeInput(Item.RadioControlUnit, 2)], [new RecipeOutput(Item.PressureConversionCube, 1)]),
            new Recipe(Machine.Blender, [new RecipeInput(Item.SulfuricAcid, 50), new RecipeInput(Item.AluminaSolution, 40), new RecipeInput(Item.AluminumCasing, 20)], [new RecipeOutput(Item.Battery, 20), new RecipeOutput(Item.Water, 30)]),

            // Nuclear family (Uranium). The Nuclear Power Plant recipes make the waste from burning fuel rods.
            new Recipe(Machine.Blender, [new RecipeInput(Item.Uranium, 50), new RecipeInput(Item.Concrete, 15), new RecipeInput(Item.SulfuricAcid, 40)], [new RecipeOutput(Item.EncasedUraniumCell, 25), new RecipeOutput(Item.SulfuricAcid, 10)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.EncasedUraniumCell, 20), new RecipeInput(Item.EncasedIndustrialBeam, 1.2), new RecipeInput(Item.ElectromagneticControlRod, 2)], [new RecipeOutput(Item.UraniumFuelRod, 0.4)]),
            new Recipe(Machine.NuclearPowerPlant, [new RecipeInput(Item.UraniumFuelRod, 0.2), new RecipeInput(Item.Water, 240)], [new RecipeOutput(Item.UraniumWaste, 10)]),
            new Recipe(Machine.Blender, [new RecipeInput(Item.UraniumWaste, 37.5), new RecipeInput(Item.Silica, 25), new RecipeInput(Item.NitricAcid, 15), new RecipeInput(Item.SulfuricAcid, 15)], [new RecipeOutput(Item.NonFissileUranium, 50), new RecipeOutput(Item.Water, 15)]),
            new Recipe(Machine.ParticleAccelerator, [new RecipeInput(Item.NonFissileUranium, 100), new RecipeInput(Item.UraniumWaste, 25)], [new RecipeOutput(Item.PlutoniumPellet, 30)]),
            new Recipe(Machine.Assembler, [new RecipeInput(Item.PlutoniumPellet, 10), new RecipeInput(Item.Concrete, 20)], [new RecipeOutput(Item.EncasedPlutoniumCell, 5)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.EncasedPlutoniumCell, 7.5), new RecipeInput(Item.SteelBeam, 4.5), new RecipeInput(Item.ElectromagneticControlRod, 1.5), new RecipeInput(Item.HeatSink, 2.5)], [new RecipeOutput(Item.PlutoniumFuelRod, 0.25)]),
            new Recipe(Machine.NuclearPowerPlant, [new RecipeInput(Item.PlutoniumFuelRod, 0.1), new RecipeInput(Item.Water, 240)], [new RecipeOutput(Item.PlutoniumWaste, 1)]),

            // SAM and Quantum Encoder family. Ficsite Ingot: the Aluminum recipe (Jiya's pick). Power Shard: only the Synthetic recipe.
            new Recipe(Machine.ParticleAccelerator, [new RecipeInput(Item.Diamonds, 30), new RecipeInput(Item.DarkMatterResidue, 150)], [new RecipeOutput(Item.DarkMatterCrystal, 30)]),
            new Recipe(Machine.Converter, [new RecipeInput(Item.ReanimatedSam, 60), new RecipeInput(Item.AluminumIngot, 120)], [new RecipeOutput(Item.FicsiteIngot, 30)]),
            new Recipe(Machine.Constructor, [new RecipeInput(Item.FicsiteIngot, 10)], [new RecipeOutput(Item.FicsiteTrigon, 30)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.ReanimatedSam, 60), new RecipeInput(Item.Wire, 50), new RecipeInput(Item.SteelPipe, 30)], [new RecipeOutput(Item.SAMFluctuator, 10)]),
            new Recipe(Machine.ParticleAccelerator, [new RecipeInput(Item.CopperPowder, 100), new RecipeInput(Item.PressureConversionCube, 0.5)], [new RecipeOutput(Item.NuclearPasta, 0.5)]),
            new Recipe(Machine.Manufacturer, [new RecipeInput(Item.NuclearPasta, 1), new RecipeInput(Item.DarkMatterCrystal, 20), new RecipeInput(Item.IronPlate, 100), new RecipeInput(Item.Concrete, 200)], [new RecipeOutput(Item.SingularityCell, 10)]),
            new Recipe(Machine.ParticleAccelerator, [new RecipeInput(Item.PlutoniumWaste, 10), new RecipeInput(Item.SingularityCell, 10), new RecipeInput(Item.DarkMatterResidue, 200)], [new RecipeOutput(Item.Ficsonium, 10)]),
            new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.TimeCrystal, 10), new RecipeInput(Item.DarkMatterCrystal, 10), new RecipeInput(Item.QuartzCrystal, 60), new RecipeInput(Item.ExcitedPhotonicMatter, 60)], [new RecipeOutput(Item.PowerShard, 5), new RecipeOutput(Item.DarkMatterResidue, 60)]),
            new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.DarkMatterCrystal, 30), new RecipeInput(Item.CrystalOscillator, 5), new RecipeInput(Item.AlcladAluminumSheet, 45), new RecipeInput(Item.ExcitedPhotonicMatter, 125)], [new RecipeOutput(Item.SuperpositionOscillator, 5), new RecipeOutput(Item.DarkMatterResidue, 125)]),
            new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.TimeCrystal, 15), new RecipeInput(Item.Supercomputer, 3), new RecipeInput(Item.FicsiteTrigon, 45), new RecipeInput(Item.ExcitedPhotonicMatter, 75)], [new RecipeOutput(Item.NeuralQuantumProcessor, 3), new RecipeOutput(Item.DarkMatterResidue, 75)]),
            new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.MagneticFieldGenerator, 4), new RecipeInput(Item.NeuralQuantumProcessor, 4), new RecipeInput(Item.SuperpositionOscillator, 4), new RecipeInput(Item.ExcitedPhotonicMatter, 100)], [new RecipeOutput(Item.AIExpansionServer, 4), new RecipeOutput(Item.DarkMatterResidue, 100)]),
            new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.SAMFluctuator, 12.5), new RecipeInput(Item.PowerShard, 7.5), new RecipeInput(Item.SuperpositionOscillator, 7.5), new RecipeInput(Item.ExcitedPhotonicMatter, 60)], [new RecipeOutput(Item.AlienPowerMatrix, 2.5), new RecipeOutput(Item.DarkMatterResidue, 60)]),
            new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.Ficsonium, 5), new RecipeInput(Item.ElectromagneticControlRod, 5), new RecipeInput(Item.FicsiteTrigon, 100), new RecipeInput(Item.ExcitedPhotonicMatter, 50)], [new RecipeOutput(Item.FicsoniumFuelRod, 2.5), new RecipeOutput(Item.DarkMatterResidue, 50)]),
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
    // Week 6 (two-output recipes): the new recipes with two inputs and one output
    [InlineData(Item.SulfuricAcid, Machine.Refinery, 50, Item.Sulfur, 50, Item.Water, 50)]
    [InlineData(Item.CompactedCoal, Machine.Assembler, 25, Item.Coal, 25, Item.Sulfur, 25)]
    [InlineData(Item.Turbofuel, Machine.Refinery, 18.75, Item.Fuel, 22.5, Item.CompactedCoal, 15)]
    [InlineData(Item.AluminumIngot, Machine.Foundry, 60, Item.AluminumScrap, 90, Item.Silica, 75)]
    [InlineData(Item.AlcladAluminumSheet, Machine.Assembler, 30, Item.AluminumIngot, 30, Item.CopperIngot, 10)]
    [InlineData(Item.HeatSink, Machine.Assembler, 7.5, Item.AlcladAluminumSheet, 37.5, Item.CopperSheet, 22.5)]
    [InlineData(Item.CircuitBoard, Machine.Assembler, 7.5, Item.CopperSheet, 15, Item.Plastic, 30)]
    [InlineData(Item.PressureConversionCube, Machine.Assembler, 1, Item.FusedModularFrame, 1, Item.RadioControlUnit, 2)]
    [InlineData(Item.UraniumWaste, Machine.NuclearPowerPlant, 10, Item.UraniumFuelRod, 0.2, Item.Water, 240)]
    [InlineData(Item.PlutoniumPellet, Machine.ParticleAccelerator, 30, Item.NonFissileUranium, 100, Item.UraniumWaste, 25)]
    [InlineData(Item.EncasedPlutoniumCell, Machine.Assembler, 5, Item.PlutoniumPellet, 10, Item.Concrete, 20)]
    [InlineData(Item.PlutoniumWaste, Machine.NuclearPowerPlant, 1, Item.PlutoniumFuelRod, 0.1, Item.Water, 240)]
    [InlineData(Item.DarkMatterCrystal, Machine.ParticleAccelerator, 30, Item.Diamonds, 30, Item.DarkMatterResidue, 150)]
    [InlineData(Item.FicsiteIngot, Machine.Converter, 30, Item.ReanimatedSam, 60, Item.AluminumIngot, 120)]
    [InlineData(Item.NuclearPasta, Machine.ParticleAccelerator, 0.5, Item.CopperPowder, 100, Item.PressureConversionCube, 0.5)]
    public void RecipeFile_TwoInputRecipeMatchesWiki(Item output, Machine machine, double outputPerMinute, Item firstInput, double firstPerMinute, Item secondInput, double secondPerMinute)
    {
        // Arrange: the recipe from the wiki (the values come from InlineData)
        var expected = new Recipe(machine, [new RecipeInput(firstInput, firstPerMinute), new RecipeInput(secondInput, secondPerMinute)], [new RecipeOutput(output, outputPerMinute)]);

        // Act: read the file next to the program and find the recipe for this item
        // Week 6 (two-output recipes): First, not Single. Some items now come out of more than one recipe
        // (Sulfuric Acid, Compacted Coal), and FindRecipe uses the FIRST one.
        var result = TestRecipes.Load().First(recipe => recipe.Outputs.Any(o => o.Item == output));

        // Assert: what must come out
        AssertSame.Recipe(expected, result);
    }
//End of Two Input Wiki Recipe Test

//This test is used to test that every input in the real file can be made, so the Calculator never stops in the middle of a tree.
    // The expected result is that each input item has at least one recipe.
    // Week 6 (two-output recipes): "at least one", not "exactly one". Water, for example, comes out of four recipes.
    // Which one FindRecipe uses is checked in RecipeFile_SharedItem_FirstRecipeIsTheMainOne.
    [Fact]
    public void RecipeFile_EveryInputHasARecipe()
    {
        // Arrange and Act: read the file next to the program
        var recipes = TestRecipes.Load();

        // Assert: what must come out
        foreach (var input in recipes.SelectMany(recipe => recipe.Inputs))
        {
            Assert.Contains(recipes, recipe => recipe.Outputs.Any(output => output.Item == input.Item));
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
    // Week 6 (two-output recipes): the new raw items and one-input recipes.
    // Nitrogen Gas uses the impure node rate 30, like the Miner. The Water Extractor has no node: 120 from the wiki.
    [InlineData(Item.Water, Machine.WaterExtractor, 120, null, 0)]
    [InlineData(Item.NitrogenGas, Machine.ResourceWellExtractor, 30, null, 0)]
    [InlineData(Item.Bauxite, Machine.Miner, 30, null, 0)]
    [InlineData(Item.Uranium, Machine.Miner, 30, null, 0)]
    [InlineData(Item.ExcitedPhotonicMatter, Machine.Converter, 200, null, 0)]
    [InlineData(Item.AluminumCasing, Machine.Constructor, 60, Item.AluminumIngot, 90)]
    [InlineData(Item.FicsiteTrigon, Machine.Constructor, 30, Item.FicsiteIngot, 10)]
    public void RecipeFile_RecipeMatchesWiki(Item output, Machine machine, double outputPerMinute, Item? input, double inputPerMinute)
    {
        // Arrange: the recipe from the wiki (the values come from InlineData)
        List<RecipeInput> inputs = input == null ? [] : [new RecipeInput(input.Value, inputPerMinute)];
        var expected = new Recipe(machine, inputs, [new RecipeOutput(output, outputPerMinute)]);

        // Act: read the file next to the program and find the recipe for this item
        // Week 6 (two-output recipes): First, not Single. Silica, Dark Matter Residue and Water now come out of more
        // than one recipe, and FindRecipe uses the FIRST one.
        var result = TestRecipes.Load().First(recipe => recipe.Outputs.Any(o => o.Item == output));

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
        var expected = new Recipe(Machine.Assembler, [new RecipeInput(Item.IronRod, 20), new RecipeInput(Item.Screw, 100)], [new RecipeOutput(Item.Rotor, 4)]);

        // Act: read the file next to the program and find the Rotor recipe
        var result = TestRecipes.Load().Single(recipe => recipe.Outputs.Any(o => o.Item == Item.Rotor));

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
        // Week 6 (#24): "has a recipe" means the item is in the OUTPUTS of a recipe (Heavy Oil Residue: the Refinery).
        // Week 6 (two-output recipes): at least one recipe, not exactly one (Water comes out of four recipes).
        var allItems = Enum.GetValues<Item>().Where(item => item != Item.None);

        // Act: read the file next to the program
        var result = TestRecipes.Load();

        // Assert: what must come out
        foreach (var item in allItems)
        {
            Assert.Contains(result, recipe => recipe.Outputs.Any(output => output.Item == item));
        }
    }
//End of Every Item Test

//This test is used to test that an item made by more than one recipe uses its MAIN recipe (new in week 6, two-output recipes).
    // FindRecipe takes the FIRST recipe that has the item in its outputs, so the main recipe must come first in the file.
    // Water is the important one: if Aluminum Scrap came first, Water would need Alumina Solution, which needs Water again,
    // and the Calculator would never stop (a stack overflow).
    // The expected result is the machine and the first output of the main recipe.
    [Theory]
    [InlineData(Item.Water, Machine.WaterExtractor, Item.Water)]
    [InlineData(Item.Silica, Machine.Constructor, Item.Silica)]
    [InlineData(Item.HeavyOilResidue, Machine.Refinery, Item.Plastic)]
    [InlineData(Item.SulfuricAcid, Machine.Refinery, Item.SulfuricAcid)]
    [InlineData(Item.CompactedCoal, Machine.Assembler, Item.CompactedCoal)]
    [InlineData(Item.DarkMatterResidue, Machine.Converter, Item.DarkMatterResidue)]
    public void RecipeFile_SharedItem_FirstRecipeIsTheMainOne(Item item, Machine expectedMachine, Item expectedFirstOutput)
    {
        // Arrange: read the file next to the program
        var recipes = TestRecipes.Load();

        // Act: find the first recipe that makes this item, like FindRecipe does
        var result = recipes.First(recipe => recipe.Outputs.Any(output => output.Item == item));

        // Assert: what must come out
        Assert.Equal(expectedMachine, result.Machine);
        Assert.Equal(expectedFirstOutput, result.Outputs[0].Item);
    }
//End of First Recipe Is Main Test

    // The 16 standard two-output recipes from the wiki (Refinery, Blender, Quantum Encoder), used by the test below.
    // The first output is the main one, the second is the by-product.
    public static TheoryData<string, Recipe> TwoOutputRecipes => new()
    {
        { "Plastic", new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 30)], [new RecipeOutput(Item.Plastic, 20), new RecipeOutput(Item.HeavyOilResidue, 10)]) },
        { "Rubber", new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 30)], [new RecipeOutput(Item.Rubber, 20), new RecipeOutput(Item.HeavyOilResidue, 20)]) },
        { "Fuel", new Recipe(Machine.Refinery, [new RecipeInput(Item.CrudeOil, 60)], [new RecipeOutput(Item.Fuel, 40), new RecipeOutput(Item.PolymerResin, 30)]) },
        { "Alumina Solution", new Recipe(Machine.Refinery, [new RecipeInput(Item.Bauxite, 120), new RecipeInput(Item.Water, 180)], [new RecipeOutput(Item.AluminaSolution, 120), new RecipeOutput(Item.Silica, 50)]) },
        { "Aluminum Scrap", new Recipe(Machine.Refinery, [new RecipeInput(Item.AluminaSolution, 240), new RecipeInput(Item.Coal, 120)], [new RecipeOutput(Item.AluminumScrap, 360), new RecipeOutput(Item.Water, 120)]) },
        { "Ionized Fuel", new Recipe(Machine.Refinery, [new RecipeInput(Item.RocketFuel, 40), new RecipeInput(Item.PowerShard, 2.5)], [new RecipeOutput(Item.IonizedFuel, 40), new RecipeOutput(Item.CompactedCoal, 5)]) },
        { "Encased Uranium Cell", new Recipe(Machine.Blender, [new RecipeInput(Item.Uranium, 50), new RecipeInput(Item.Concrete, 15), new RecipeInput(Item.SulfuricAcid, 40)], [new RecipeOutput(Item.EncasedUraniumCell, 25), new RecipeOutput(Item.SulfuricAcid, 10)]) },
        { "Rocket Fuel", new Recipe(Machine.Blender, [new RecipeInput(Item.Turbofuel, 60), new RecipeInput(Item.NitricAcid, 10)], [new RecipeOutput(Item.RocketFuel, 100), new RecipeOutput(Item.CompactedCoal, 10)]) },
        { "Battery", new Recipe(Machine.Blender, [new RecipeInput(Item.SulfuricAcid, 50), new RecipeInput(Item.AluminaSolution, 40), new RecipeInput(Item.AluminumCasing, 20)], [new RecipeOutput(Item.Battery, 20), new RecipeOutput(Item.Water, 30)]) },
        { "Non-Fissile Uranium", new Recipe(Machine.Blender, [new RecipeInput(Item.UraniumWaste, 37.5), new RecipeInput(Item.Silica, 25), new RecipeInput(Item.NitricAcid, 15), new RecipeInput(Item.SulfuricAcid, 15)], [new RecipeOutput(Item.NonFissileUranium, 50), new RecipeOutput(Item.Water, 15)]) },
        { "AI Expansion Server", new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.MagneticFieldGenerator, 4), new RecipeInput(Item.NeuralQuantumProcessor, 4), new RecipeInput(Item.SuperpositionOscillator, 4), new RecipeInput(Item.ExcitedPhotonicMatter, 100)], [new RecipeOutput(Item.AIExpansionServer, 4), new RecipeOutput(Item.DarkMatterResidue, 100)]) },
        { "Alien Power Matrix", new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.SAMFluctuator, 12.5), new RecipeInput(Item.PowerShard, 7.5), new RecipeInput(Item.SuperpositionOscillator, 7.5), new RecipeInput(Item.ExcitedPhotonicMatter, 60)], [new RecipeOutput(Item.AlienPowerMatrix, 2.5), new RecipeOutput(Item.DarkMatterResidue, 60)]) },
        { "Ficsonium Fuel Rod", new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.Ficsonium, 5), new RecipeInput(Item.ElectromagneticControlRod, 5), new RecipeInput(Item.FicsiteTrigon, 100), new RecipeInput(Item.ExcitedPhotonicMatter, 50)], [new RecipeOutput(Item.FicsoniumFuelRod, 2.5), new RecipeOutput(Item.DarkMatterResidue, 50)]) },
        { "Neural-Quantum Processor", new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.TimeCrystal, 15), new RecipeInput(Item.Supercomputer, 3), new RecipeInput(Item.FicsiteTrigon, 45), new RecipeInput(Item.ExcitedPhotonicMatter, 75)], [new RecipeOutput(Item.NeuralQuantumProcessor, 3), new RecipeOutput(Item.DarkMatterResidue, 75)]) },
        { "Superposition Oscillator", new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.DarkMatterCrystal, 30), new RecipeInput(Item.CrystalOscillator, 5), new RecipeInput(Item.AlcladAluminumSheet, 45), new RecipeInput(Item.ExcitedPhotonicMatter, 125)], [new RecipeOutput(Item.SuperpositionOscillator, 5), new RecipeOutput(Item.DarkMatterResidue, 125)]) },
        { "Synthetic Power Shard", new Recipe(Machine.QuantumEncoder, [new RecipeInput(Item.TimeCrystal, 10), new RecipeInput(Item.DarkMatterCrystal, 10), new RecipeInput(Item.QuartzCrystal, 60), new RecipeInput(Item.ExcitedPhotonicMatter, 60)], [new RecipeOutput(Item.PowerShard, 5), new RecipeOutput(Item.DarkMatterResidue, 60)]) },
    };

//This test is used to test each standard two-output recipe from the wiki one by one (new in week 6, two-output recipes).
    // name is only there so a failing row shows which recipe is wrong.
    // The expected result is the numbers from the wiki: every input, the main output first, then the by-product.
    [Theory]
    [MemberData(nameof(TwoOutputRecipes))]
    public void RecipeFile_TwoOutputRecipeMatchesWiki(string name, Recipe expected)
    {
        // Arrange: the recipe from the wiki (comes from TwoOutputRecipes)
        Assert.False(string.IsNullOrEmpty(name));

        // Act: read the file next to the program and find the recipe with the same MAIN output (the first one)
        var result = TestRecipes.Load().Single(recipe => recipe.Outputs[0].Item == expected.Outputs[0].Item);

        // Assert: what must come out
        AssertSame.Recipe(expected, result);
    }
//End of Two Output Wiki Recipe Test
}
