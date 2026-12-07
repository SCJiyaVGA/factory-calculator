// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes the method in Recipes (Core, namespace FactoryCalculator.Core.RecipeData) to make them pass:
//   public RecipeBook Parse(string json)   -> turns JSON text into the items and the recipes
// Week 7 (#32): the file is { "items": [...], "recipes": [...] }. Every item has an id (GUID), a name, a type and a group.
// Every recipe has an id too. A recipe says its items by id ("itemId"), and Parse connects each id to the item
// from the list (Spec: an id that is not in the list stops loading with an error that says the id).
// The JSON in the tests is written with $$""" ... """: then {{TestItems.IronOre.Id}} puts the id into the text,
// and a single { is just a { of the JSON.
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
    // Recipe ids for the JSON in the tests below (the real recipes.json has its own).
    private static readonly Guid FirstRecipeId = new("10000000-0000-0000-0000-000000000001");
    private static readonly Guid SecondRecipeId = new("10000000-0000-0000-0000-000000000002");
    private static readonly Guid ThirdRecipeId = new("10000000-0000-0000-0000-000000000003");

    // An item id that is in no item list (like the old GoldOre).
    private static readonly Guid UnknownItemId = new("99999999-9999-9999-9999-999999999999");

//This test is used to test that one recipe in the JSON text becomes one Recipe.
    // The expected result is Iron Plate, made by a Constructor, 20 per minute, from 30 Iron Ingot.
    [Fact]
    public void Parse_OneRecipe_GivesThatRecipe()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.IronIngot.Id}}", "name": "IronIngot", "type": "Solid", "group": "Iron" },
                { "id": "{{TestItems.IronPlate.Id}}", "name": "IronPlate", "type": "Solid", "group": "Iron" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Constructor", "inputs": [ { "itemId": "{{TestItems.IronIngot.Id}}", "perMinute": 30 } ], "outputs": [ { "itemId": "{{TestItems.IronPlate.Id}}", "perMinute": 20 } ] }
              ]
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(FirstRecipeId, Machine.Constructor, [new RecipeInput(TestItems.IronIngot, 30)], [new RecipeOutput(TestItems.IronPlate, 20)])
        ];
        AssertSame.Recipes(expected, result.Recipes);
    }
//End of One Recipe Test

//This test is used to test a recipe with two inputs (new in week 5).
    // The expected result is Rotor, made by an Assembler, 4 per minute, from 20 Iron Rod and 100 Screw, in this order.
    [Fact]
    public void Parse_TwoInputs_GivesBothInputsInOrder()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.IronRod.Id}}", "name": "IronRod", "type": "Solid", "group": "Iron" },
                { "id": "{{TestItems.Screw.Id}}", "name": "Screw", "type": "Solid", "group": "Iron" },
                { "id": "{{TestItems.Rotor.Id}}", "name": "Rotor", "type": "Solid", "group": "Iron" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Assembler", "inputs": [ { "itemId": "{{TestItems.IronRod.Id}}", "perMinute": 20 }, { "itemId": "{{TestItems.Screw.Id}}", "perMinute": 100 } ], "outputs": [ { "itemId": "{{TestItems.Rotor.Id}}", "perMinute": 4 } ] }
              ]
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(FirstRecipeId, Machine.Assembler, [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], [new RecipeOutput(TestItems.Rotor, 4)])
        ];
        AssertSame.Recipes(expected, result.Recipes);
    }
//End of Two Inputs Test

//This test is used to test an ore recipe, where "inputs" is an empty list.
    // The expected result is a Recipe with an empty Inputs list.
    [Fact]
    public void Parse_OreWithEmptyInputs_GivesRecipeWithNoInputs()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.IronOre.Id}}", "name": "IronOre", "type": "Solid", "group": "Iron" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Miner", "inputs": [], "outputs": [ { "itemId": "{{TestItems.IronOre.Id}}", "perMinute": 30 } ] }
              ]
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(FirstRecipeId, Machine.Miner, [], [new RecipeOutput(TestItems.IronOre, 30)])
        ];
        AssertSame.Recipes(expected, result.Recipes);
    }
//End of Empty Inputs Test

//This test is used to test that many recipes come out in the same order as in the text.
    // The expected result is Copper Ore, Copper Ingot, Wire, in this order.
    [Fact]
    public void Parse_ThreeRecipes_KeepsTheOrder()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.CopperOre.Id}}", "name": "CopperOre", "type": "Solid", "group": "Copper" },
                { "id": "{{TestItems.CopperIngot.Id}}", "name": "CopperIngot", "type": "Solid", "group": "Copper" },
                { "id": "{{TestItems.Wire.Id}}", "name": "Wire", "type": "Solid", "group": "Copper" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Miner", "inputs": [], "outputs": [ { "itemId": "{{TestItems.CopperOre.Id}}", "perMinute": 30 } ] },
                { "id": "{{SecondRecipeId}}", "machine": "Smelter", "inputs": [ { "itemId": "{{TestItems.CopperOre.Id}}", "perMinute": 30 } ], "outputs": [ { "itemId": "{{TestItems.CopperIngot.Id}}", "perMinute": 30 } ] },
                { "id": "{{ThirdRecipeId}}", "machine": "Constructor", "inputs": [ { "itemId": "{{TestItems.CopperIngot.Id}}", "perMinute": 30 } ], "outputs": [ { "itemId": "{{TestItems.Wire.Id}}", "perMinute": 60 } ] }
              ]
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(FirstRecipeId, Machine.Miner, [], [new RecipeOutput(TestItems.CopperOre, 30)]),
            new Recipe(SecondRecipeId, Machine.Smelter, [new RecipeInput(TestItems.CopperOre, 30)], [new RecipeOutput(TestItems.CopperIngot, 30)]),
            new Recipe(ThirdRecipeId, Machine.Constructor, [new RecipeInput(TestItems.CopperIngot, 30)], [new RecipeOutput(TestItems.Wire, 60)])
        ];
        AssertSame.Recipes(expected, result.Recipes);
    }
//End of Order Test

//This test is used to test that numbers with a decimal point work (the record uses double).
    // The expected result is 7.5 per minute out and 22.5 per minute in.
    [Fact]
    public void Parse_DecimalNumbers_AreRead()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.Limestone.Id}}", "name": "Limestone", "type": "Solid", "group": "Limestone" },
                { "id": "{{TestItems.Concrete.Id}}", "name": "Concrete", "type": "Solid", "group": "Limestone" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Constructor", "inputs": [ { "itemId": "{{TestItems.Limestone.Id}}", "perMinute": 22.5 } ], "outputs": [ { "itemId": "{{TestItems.Concrete.Id}}", "perMinute": 7.5 } ] }
              ]
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(FirstRecipeId, Machine.Constructor, [new RecipeInput(TestItems.Limestone, 22.5)], [new RecipeOutput(TestItems.Concrete, 7.5)])
        ];
        AssertSame.Recipes(expected, result.Recipes);
    }
//End of Decimal Test

//This test is used to test that PascalCase names (like in C#) also work, not only camelCase.
    // The expected result is the same Recipe as with camelCase names, also inside the inputs.
    [Fact]
    public void Parse_PascalCaseNames_AlsoWork()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "Items": [
                { "Id": "{{TestItems.CopperIngot.Id}}", "Name": "CopperIngot", "Type": "Solid", "Group": "Copper" },
                { "Id": "{{TestItems.Wire.Id}}", "Name": "Wire", "Type": "Solid", "Group": "Copper" }
              ],
              "Recipes": [
                { "Id": "{{FirstRecipeId}}", "Machine": "Constructor", "Inputs": [ { "ItemId": "{{TestItems.CopperIngot.Id}}", "PerMinute": 30 } ], "Outputs": [ { "ItemId": "{{TestItems.Wire.Id}}", "PerMinute": 60 } ] }
              ]
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(FirstRecipeId, Machine.Constructor, [new RecipeInput(TestItems.CopperIngot, 30)], [new RecipeOutput(TestItems.Wire, 60)])
        ];
        AssertSame.Recipes(expected, result.Recipes);
    }
//End of PascalCase Test

//This test is used to test an item that is not in the item list.
    // Week 7 (#32): before, the enum gave a JsonException. Now the item list decides (Spec: loading stops with an error).
    // The expected result is an InvalidOperationException that says the id (UnknownItemId, for example GoldOre, is not in the list).
    [Fact]
    public void Parse_UnknownItem_ThrowsInvalidOperationException()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Miner", "inputs": [], "outputs": [ { "itemId": "{{UnknownItemId}}", "perMinute": 30 } ] }
              ]
            }
            """;

        // Act: read the text, it must throw
        var exception = Assert.Throws<InvalidOperationException>(() => new Recipes().Parse(json));

        // Assert: the message says which id is missing
        Assert.Contains(UnknownItemId.ToString(), exception.Message);
    }
//End of Unknown Item Test

//This test is used to test an item inside the inputs list that is not in the item list.
    // Week 7 (#32): before, the enum gave a JsonException. Now the item list decides (Spec: loading stops with an error).
    // The expected result is an InvalidOperationException that says the id (UnknownItemId, for example GoldIngot, is not in the list).
    [Fact]
    public void Parse_UnknownInputItem_ThrowsInvalidOperationException()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.IronPlate.Id}}", "name": "IronPlate", "type": "Solid", "group": "Iron" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Constructor", "inputs": [ { "itemId": "{{UnknownItemId}}", "perMinute": 30 } ], "outputs": [ { "itemId": "{{TestItems.IronPlate.Id}}", "perMinute": 20 } ] }
              ]
            }
            """;

        // Act: read the text, it must throw
        var exception = Assert.Throws<InvalidOperationException>(() => new Recipes().Parse(json));

        // Assert: the message says which id is missing
        Assert.Contains(UnknownItemId.ToString(), exception.Message);
    }
//End of Unknown Input Item Test

//This test is used to test a machine that is not in the Machine enum.
    // The expected result is a JsonException (Toaster does not exist; Assembler is a real machine now).
    [Fact]
    public void Parse_UnknownMachine_ThrowsJsonException()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.IronIngot.Id}}", "name": "IronIngot", "type": "Solid", "group": "Iron" },
                { "id": "{{TestItems.IronPlate.Id}}", "name": "IronPlate", "type": "Solid", "group": "Iron" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Toaster", "inputs": [ { "itemId": "{{TestItems.IronIngot.Id}}", "perMinute": 30 } ], "outputs": [ { "itemId": "{{TestItems.IronPlate.Id}}", "perMinute": 20 } ] }
              ]
            }
            """;

        // Act and Assert: it must fail with a JSON error
        Assert.ThrowsAny<JsonException>(() => new Recipes().Parse(json));
    }
//End of Unknown Machine Test

//This test is used to test JSON text that is broken (the closing } is missing).
    // The expected result is a JsonException.
    [Fact]
    public void Parse_BrokenJson_ThrowsJsonException()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.IronOre.Id}}", "name": "IronOre", "type": "Solid", "group": "Iron" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Miner", "inputs": [], "outputs": [ { "itemId": "{{TestItems.IronOre.Id}}", "perMinute": 30 } ] }
              ]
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
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.IronOre.Id}}", "name": "IronOre", "type": "Solid", "group": "Iron" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Miner", "inputs": [], "outputs": [ { "itemId": "{{TestItems.IronOre.Id}}", "perMinute": "30" } ] }
              ]
            }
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

//This test is used to test that one item in the item list becomes one Item (new in week 7, #32).
    // The expected result is Water, a fluid, in the Water group.
    [Fact]
    public void Parse_OneItem_GivesItemWithNameTypeAndGroup()
    {
        // Arrange: what goes in (no recipes, only the item)
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.Water.Id}}", "name": "Water", "type": "Fluid", "group": "Water" }
              ],
              "recipes": []
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        Assert.Equal([TestItems.Water], result.Items);
    }
//End of One Item Test

//This test is used to test that the items come out in the same order as in the text (new in week 7, #32).
    // The dropdown and the console show the items in this order.
    // The expected result is Copper Ore, Iron Ore, Copper Ingot, in this order (not sorted by group or name).
    [Fact]
    public void Parse_ThreeItems_KeepsTheOrder()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.CopperOre.Id}}", "name": "CopperOre", "type": "Solid", "group": "Copper" },
                { "id": "{{TestItems.IronOre.Id}}", "name": "IronOre", "type": "Solid", "group": "Iron" },
                { "id": "{{TestItems.CopperIngot.Id}}", "name": "CopperIngot", "type": "Solid", "group": "Copper" }
              ],
              "recipes": []
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        Assert.Equal([TestItems.CopperOre, TestItems.IronOre, TestItems.CopperIngot], result.Items);
    }
//End of Item Order Test

//This test is used to test that a recipe gets the item FROM THE LIST, with its type (new in week 7, #32).
    // The recipe only says "CrudeOil". The type Fluid is only written in the item list.
    // The expected result is that the recipe's input and output know they are fluids and are the same items as in the list.
    [Fact]
    public void Parse_RecipeItem_IsTheItemFromTheList()
    {
        // Arrange: what goes in (Spec example 7, the Plastic recipe)
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.CrudeOil.Id}}", "name": "CrudeOil", "type": "Fluid", "group": "Oil" },
                { "id": "{{TestItems.Plastic.Id}}", "name": "Plastic", "type": "Solid", "group": "Oil" },
                { "id": "{{TestItems.HeavyOilResidue.Id}}", "name": "HeavyOilResidue", "type": "Fluid", "group": "Oil" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Refinery", "inputs": [ { "itemId": "{{TestItems.CrudeOil.Id}}", "perMinute": 30 } ], "outputs": [ { "itemId": "{{TestItems.Plastic.Id}}", "perMinute": 20 }, { "itemId": "{{TestItems.HeavyOilResidue.Id}}", "perMinute": 10 } ] }
              ]
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        var recipe = result.Recipes[0];
        Assert.True(recipe.Inputs[0].Item.IsFluid);
        Assert.False(recipe.Outputs[0].Item.IsFluid);
        Assert.True(recipe.Outputs[1].Item.IsFluid);
        Assert.Equal(result.Items[0], recipe.Inputs[0].Item);
        Assert.Equal(result.Items[2], recipe.Outputs[1].Item);
    }
//End of Item From List Test

//This test is used to test an item type that does not exist (new in week 7, #32).
    // The expected result is a JsonException (Gas is not Solid or Fluid).
    [Fact]
    public void Parse_UnknownItemType_ThrowsJsonException()
    {
        // Arrange: what goes in
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.NitrogenGas.Id}}", "name": "NitrogenGas", "type": "Gas", "group": "Nitrogen" }
              ],
              "recipes": []
            }
            """;

        // Act and Assert: it must fail with a JSON error
        Assert.ThrowsAny<JsonException>(() => new Recipes().Parse(json));
    }
//End of Unknown Item Type Test

//This test is used to test an id that is not a GUID (new in week 7, #32, after the meeting).
    // The expected result is a JsonException, so a typo in an id is found fast.
    [Fact]
    public void Parse_IdIsNotAGuid_ThrowsJsonException()
    {
        // Arrange: what goes in
        var json = """
            {
              "items": [
                { "id": "not-a-guid", "name": "Water", "type": "Fluid", "group": "Water" }
              ],
              "recipes": []
            }
            """;

        // Act and Assert: it must fail with a JSON error
        Assert.ThrowsAny<JsonException>(() => new Recipes().Parse(json));
    }
//End of Bad Id Test

//This test is used to test that every item in the real file has its own id (new in week 7, #32, Spec: no two items have the same id).
    // An empty id (all zeros) means the "id" is missing in the file.
    // The expected result is 97 ids, none of them empty, all different.
    [Fact]
    public void RecipeFile_EveryItemHasItsOwnId()
    {
        // Act: read the ids of the file next to the program
        var ids = TestRecipes.Items().Select(item => item.Id).ToList();

        // Assert: what must come out
        Assert.DoesNotContain(Guid.Empty, ids);
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }
//End of Item Id Test

//This test is used to test that every recipe in the real file has its own id (new in week 7, #32, Spec: no two recipes have the same id).
    // The expected result is 95 ids, none of them empty, all different.
    [Fact]
    public void RecipeFile_EveryRecipeHasItsOwnId()
    {
        // Act: read the ids of the file next to the program
        var ids = TestRecipes.Load().Select(recipe => recipe.Id).ToList();

        // Assert: what must come out
        Assert.Equal(95, ids.Count);
        Assert.DoesNotContain(Guid.Empty, ids);
        Assert.Equal(ids.Count, ids.Distinct().Count());
    }
//End of Recipe Id Test

//This test is used to test that the real recipes.json has the same items as TestItems (new in week 7, #32).
    // Why: every test uses TestItems.IronOre and so on, so TestItems must be the same as the file.
    // The expected result is all 97 items, with the same name, type and group, in the same order.
    [Fact]
    public void RecipeFile_ItemsAreTheSameAsTestItems()
    {
        // Act: read the file next to the program
        var result = TestRecipes.Items();

        // Assert: what must come out
        Assert.Equal(97, result.Count);
        Assert.Equal(TestItems.All, result);
    }
//End of Same Items Test

//This test is used to test the items that are fluids in the real file (moved from FluidsTests in week 7, #32).
    // Spec.md: fluids are shown with m³. The expected result is that each one is a Fluid.
    [Theory]
    [InlineData("CrudeOil")]
    [InlineData("HeavyOilResidue")]
    [InlineData("Water")]
    [InlineData("NitrogenGas")]
    [InlineData("AluminaSolution")]
    [InlineData("SulfuricAcid")]
    [InlineData("NitricAcid")]
    [InlineData("Fuel")]
    [InlineData("Turbofuel")]
    [InlineData("RocketFuel")]
    [InlineData("IonizedFuel")]
    [InlineData("ExcitedPhotonicMatter")]
    // Jiya's pick in week 6: an old item from week 5 that is a fluid on the wiki
    [InlineData("DarkMatterResidue")]
    public void RecipeFile_Fluid_IsFluid(string name)
    {
        // Act: find the item in the file next to the program
        var item = TestRecipes.Items().Single(item => item.Name == name);

        // Assert: what must come out
        Assert.True(item.IsFluid);
    }
//End of File Fluid Test

//This test is used to test items in the real file that are NOT fluids (moved from FluidsTests in week 7, #32).
    // Made from a fluid, or next to a fluid in a recipe, but normal items. The expected result is that each one is Solid.
    [Theory]
    [InlineData("IronOre")]
    [InlineData("IronIngot")]
    [InlineData("Plastic")]
    [InlineData("Rubber")]
    [InlineData("PolymerResin")]
    [InlineData("Bauxite")]
    [InlineData("AluminumScrap")]
    [InlineData("DarkMatterCrystal")]
    public void RecipeFile_NotFluid_IsSolid(string name)
    {
        // Act: find the item in the file next to the program
        var item = TestRecipes.Items().Single(item => item.Name == name);

        // Assert: what must come out
        Assert.False(item.IsFluid);
    }
//End of File Not Fluid Test

//This test is used to test that the real file has exactly 13 fluids, so a new fluid is not forgotten in the tests above.
    // The expected result is 13.
    [Fact]
    public void RecipeFile_HasThirteenFluids()
    {
        // Act: count the fluids in the file next to the program
        var result = TestRecipes.Items().Count(item => item.IsFluid);

        // Assert: what must come out
        Assert.Equal(13, result);
    }
//End of Fluid Count Test

//This test is used to test that the build puts recipes.json next to the program (new in week 6, #26).
    // The expected result is that the file is in the test program's own folder (FactoryCalculator.Tests.csproj copies it).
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
        var json = $$"""
            {
              "items": [
                { "id": "{{TestItems.CrudeOil.Id}}", "name": "CrudeOil", "type": "Fluid", "group": "Oil" },
                { "id": "{{TestItems.Plastic.Id}}", "name": "Plastic", "type": "Solid", "group": "Oil" },
                { "id": "{{TestItems.HeavyOilResidue.Id}}", "name": "HeavyOilResidue", "type": "Fluid", "group": "Oil" }
              ],
              "recipes": [
                { "id": "{{FirstRecipeId}}", "machine": "Refinery", "inputs": [ { "itemId": "{{TestItems.CrudeOil.Id}}", "perMinute": 30 } ], "outputs": [ { "itemId": "{{TestItems.Plastic.Id}}", "perMinute": 20 }, { "itemId": "{{TestItems.HeavyOilResidue.Id}}", "perMinute": 10 } ] }
              ]
            }
            """;

        // Act: read the text
        var result = new Recipes().Parse(json);

        // Assert: what must come out
        List<Recipe> expected =
        [
            new Recipe(FirstRecipeId, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 30)], [new RecipeOutput(TestItems.Plastic, 20), new RecipeOutput(TestItems.HeavyOilResidue, 10)])
        ];
        AssertSame.Recipes(expected, result.Recipes);
    }
//End of Two Outputs Test

//This test is used to test Jiya's Recipe.PerMinuteOf for a recipe with two outputs (Spec example 7, new in week 6, #24).
    // The recipe does not mark a main output: each output has its own rate.
    // The expected result is 20 for Plastic and 10 for Heavy Oil Residue.
    [Theory]
    [InlineData(nameof(TestItems.Plastic), 20)]
    [InlineData(nameof(TestItems.HeavyOilResidue), 10)]
    public void PerMinuteOf_EachOutput_GivesItsOwnRate(string itemName, double expected)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);

        // Arrange: the Plastic recipe from Spec example 7
        var recipe = new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 30)], [new RecipeOutput(TestItems.Plastic, 20), new RecipeOutput(TestItems.HeavyOilResidue, 10)]);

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
        var recipe = new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.IronIngot, 30)], [new RecipeOutput(TestItems.IronPlate, 20)]);

        // Act and Assert: what must come out
        Assert.Equal(20, recipe.PerMinuteOf(TestItems.IronPlate));
    }
//End of Rate Of One Output Test

//This test is used to test Jiya's Recipe.PerMinuteOf for an item that the recipe does not make (new in week 6, #24).
    // Crude Oil is an INPUT of the Refinery, not an output. The expected result is an ArgumentException.
    [Fact]
    public void PerMinuteOf_NotAnOutput_ThrowsArgumentException()
    {
        // Arrange: the Plastic recipe from Spec example 7
        var recipe = new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 30)], [new RecipeOutput(TestItems.Plastic, 20), new RecipeOutput(TestItems.HeavyOilResidue, 10)]);

        // Act and Assert: it must throw
        Assert.Throws<ArgumentException>(() => recipe.PerMinuteOf(TestItems.CrudeOil));
    }
//End of Not An Output Test

//This test is used to test the two new recipes in the real file (new in week 6, #24, Spec example 7).
    // The expected result is the Refinery making 20 Plastic + 10 m³ Heavy Oil Residue from 30 m³ Crude Oil,
    // and the Oil Extractor making 60 m³ Crude Oil from nothing (impure node, like the Miner's 30).
    [Fact]
    public void RecipeFile_HasPlasticAndCrudeOil()
    {
        // Arrange: the two recipes from the spec
        var expectedPlastic = new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 30)], [new RecipeOutput(TestItems.Plastic, 20), new RecipeOutput(TestItems.HeavyOilResidue, 10)]);
        var expectedCrudeOil = new Recipe(Guid.Empty, Machine.OilExtractor, [], [new RecipeOutput(TestItems.CrudeOil, 60)]);

        // Act: read the file next to the program and find the recipes that have the item in their outputs
        var recipes = TestRecipes.Load();
        var plastic = recipes.Single(recipe => recipe.Outputs.Any(output => output.Item == TestItems.Plastic));
        var crudeOil = recipes.Single(recipe => recipe.Outputs.Any(output => output.Item == TestItems.CrudeOil));

        // Assert: what must come out
        AssertSame.RecipeContent(expectedPlastic, plastic);
        AssertSame.RecipeContent(expectedCrudeOil, crudeOil);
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
            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.IronOre, 30)]),
            new Recipe(Guid.Empty, Machine.Smelter, [new RecipeInput(TestItems.IronOre, 30)], [new RecipeOutput(TestItems.IronIngot, 30)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.IronIngot, 30)], [new RecipeOutput(TestItems.IronPlate, 20)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.IronIngot, 15)], [new RecipeOutput(TestItems.IronRod, 15)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.IronRod, 10)], [new RecipeOutput(TestItems.Screw, 40)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.IronRod, 15)], [new RecipeOutput(TestItems.IronRebar, 15)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], [new RecipeOutput(TestItems.Rotor, 4)]),

            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.CopperOre, 30)]),
            new Recipe(Guid.Empty, Machine.Smelter, [new RecipeInput(TestItems.CopperOre, 30)], [new RecipeOutput(TestItems.CopperIngot, 30)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.CopperIngot, 15)], [new RecipeOutput(TestItems.Wire, 30)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.Wire, 60)], [new RecipeOutput(TestItems.Cable, 30)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.CopperIngot, 20)], [new RecipeOutput(TestItems.CopperSheet, 10)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.CopperIngot, 300)], [new RecipeOutput(TestItems.CopperPowder, 50)]),

            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.CateriumOre, 30)]),
            new Recipe(Guid.Empty, Machine.Smelter, [new RecipeInput(TestItems.CateriumOre, 45)], [new RecipeOutput(TestItems.CateriumIngot, 15)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.CateriumIngot, 12)], [new RecipeOutput(TestItems.Quickwire, 60)]),

            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.Limestone, 30)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.Limestone, 45)], [new RecipeOutput(TestItems.Concrete, 15)]),

            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.RawQuartz, 30)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.RawQuartz, 37.5)], [new RecipeOutput(TestItems.QuartzCrystal, 22.5)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.RawQuartz, 22.5)], [new RecipeOutput(TestItems.Silica, 37.5)]),

            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.Coal, 30)]),
            new Recipe(Guid.Empty, Machine.ParticleAccelerator, [new RecipeInput(TestItems.Coal, 600)], [new RecipeOutput(TestItems.Diamonds, 30)]),
            new Recipe(Guid.Empty, Machine.Converter, [new RecipeInput(TestItems.Diamonds, 12)], [new RecipeOutput(TestItems.TimeCrystal, 6)]),

            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.Sam, 30)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.Sam, 120)], [new RecipeOutput(TestItems.ReanimatedSam, 30)]),
            new Recipe(Guid.Empty, Machine.Converter, [new RecipeInput(TestItems.ReanimatedSam, 50)], [new RecipeOutput(TestItems.DarkMatterResidue, 100)]),

            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.Sulfur, 30)]),
            new Recipe(Guid.Empty, Machine.Foundry, [new RecipeInput(TestItems.IronOre, 45), new RecipeInput(TestItems.Coal, 45)], [new RecipeOutput(TestItems.SteelIngot, 45)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.SteelIngot, 60)], [new RecipeOutput(TestItems.SteelBeam, 15)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.SteelIngot, 30)], [new RecipeOutput(TestItems.SteelPipe, 20)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.IronPlate, 30), new RecipeInput(TestItems.Screw, 60)], [new RecipeOutput(TestItems.ReinforcedIronPlate, 5)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.ReinforcedIronPlate, 3), new RecipeInput(TestItems.IronRod, 12)], [new RecipeOutput(TestItems.ModularFrame, 2)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.ReinforcedIronPlate, 2), new RecipeInput(TestItems.Rotor, 2)], [new RecipeOutput(TestItems.SmartPlating, 2)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.CopperSheet, 25), new RecipeInput(TestItems.Quickwire, 100)], [new RecipeOutput(TestItems.AILimiter, 5)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.Coal, 15), new RecipeInput(TestItems.Sulfur, 15)], [new RecipeOutput(TestItems.BlackPowder, 30)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.SteelBeam, 18), new RecipeInput(TestItems.Concrete, 36)], [new RecipeOutput(TestItems.EncasedIndustrialBeam, 6)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.SteelPipe, 15), new RecipeInput(TestItems.Wire, 40)], [new RecipeOutput(TestItems.Stator, 5)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.Rotor, 10), new RecipeInput(TestItems.Stator, 10)], [new RecipeOutput(TestItems.Motor, 5)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.Stator, 2.5), new RecipeInput(TestItems.Cable, 50)], [new RecipeOutput(TestItems.AutomatedWiring, 2.5)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.ModularFrame, 2.5), new RecipeInput(TestItems.SteelBeam, 30)], [new RecipeOutput(TestItems.VersatileFramework, 5)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.Stator, 6), new RecipeInput(TestItems.AILimiter, 4)], [new RecipeOutput(TestItems.ElectromagneticControlRod, 4)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.VersatileFramework, 2.5), new RecipeInput(TestItems.ElectromagneticControlRod, 1)], [new RecipeOutput(TestItems.MagneticFieldGenerator, 1)]),

            new Recipe(Guid.Empty, Machine.OilExtractor, [], [new RecipeOutput(TestItems.CrudeOil, 60)]),
            new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 30)], [new RecipeOutput(TestItems.Plastic, 20), new RecipeOutput(TestItems.HeavyOilResidue, 10)]),

            // Week 6 (two-output recipes): raw items (Nitrogen Gas uses the impure node rate 30, like the Miner) and the main recipes of shared items
            new Recipe(Guid.Empty, Machine.WaterExtractor, [], [new RecipeOutput(TestItems.Water, 120)]),
            new Recipe(Guid.Empty, Machine.ResourceWellExtractor, [], [new RecipeOutput(TestItems.NitrogenGas, 30)]),
            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.Bauxite, 30)]),
            new Recipe(Guid.Empty, Machine.Miner, [], [new RecipeOutput(TestItems.Uranium, 30)]),
            new Recipe(Guid.Empty, Machine.Converter, [], [new RecipeOutput(TestItems.ExcitedPhotonicMatter, 200)]),
            new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.Sulfur, 50), new RecipeInput(TestItems.Water, 50)], [new RecipeOutput(TestItems.SulfuricAcid, 50)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.Coal, 25), new RecipeInput(TestItems.Sulfur, 25)], [new RecipeOutput(TestItems.CompactedCoal, 25)]),
            new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.NitrogenGas, 120), new RecipeInput(TestItems.Water, 30), new RecipeInput(TestItems.IronPlate, 10)], [new RecipeOutput(TestItems.NitricAcid, 30)]),

            // Oil family
            new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 30)], [new RecipeOutput(TestItems.Rubber, 20), new RecipeOutput(TestItems.HeavyOilResidue, 20)]),
            new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 60)], [new RecipeOutput(TestItems.Fuel, 40), new RecipeOutput(TestItems.PolymerResin, 30)]),
            new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.Fuel, 22.5), new RecipeInput(TestItems.CompactedCoal, 15)], [new RecipeOutput(TestItems.Turbofuel, 18.75)]),
            new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.Turbofuel, 60), new RecipeInput(TestItems.NitricAcid, 10)], [new RecipeOutput(TestItems.RocketFuel, 100), new RecipeOutput(TestItems.CompactedCoal, 10)]),
            new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.RocketFuel, 40), new RecipeInput(TestItems.PowerShard, 2.5)], [new RecipeOutput(TestItems.IonizedFuel, 40), new RecipeOutput(TestItems.CompactedCoal, 5)]),

            // Aluminum family (Bauxite)
            new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.Bauxite, 120), new RecipeInput(TestItems.Water, 180)], [new RecipeOutput(TestItems.AluminaSolution, 120), new RecipeOutput(TestItems.Silica, 50)]),
            new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.AluminaSolution, 240), new RecipeInput(TestItems.Coal, 120)], [new RecipeOutput(TestItems.AluminumScrap, 360), new RecipeOutput(TestItems.Water, 120)]),
            new Recipe(Guid.Empty, Machine.Foundry, [new RecipeInput(TestItems.AluminumScrap, 90), new RecipeInput(TestItems.Silica, 75)], [new RecipeOutput(TestItems.AluminumIngot, 60)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.AluminumIngot, 90)], [new RecipeOutput(TestItems.AluminumCasing, 60)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.AluminumIngot, 30), new RecipeInput(TestItems.CopperIngot, 10)], [new RecipeOutput(TestItems.AlcladAluminumSheet, 30)]),

            // Mixed inputs
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.AlcladAluminumSheet, 37.5), new RecipeInput(TestItems.CopperSheet, 22.5)], [new RecipeOutput(TestItems.HeatSink, 7.5)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.CopperSheet, 15), new RecipeInput(TestItems.Plastic, 30)], [new RecipeOutput(TestItems.CircuitBoard, 7.5)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.CircuitBoard, 10), new RecipeInput(TestItems.Cable, 20), new RecipeInput(TestItems.Plastic, 40)], [new RecipeOutput(TestItems.Computer, 2.5)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.Quickwire, 210), new RecipeInput(TestItems.Cable, 37.5), new RecipeInput(TestItems.CircuitBoard, 3.75)], [new RecipeOutput(TestItems.HighSpeedConnector, 3.75)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.Computer, 7.5), new RecipeInput(TestItems.AILimiter, 3.75), new RecipeInput(TestItems.HighSpeedConnector, 5.625), new RecipeInput(TestItems.Plastic, 52.5)], [new RecipeOutput(TestItems.Supercomputer, 1.875)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.QuartzCrystal, 18), new RecipeInput(TestItems.Cable, 14), new RecipeInput(TestItems.ReinforcedIronPlate, 2.5)], [new RecipeOutput(TestItems.CrystalOscillator, 1)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.ModularFrame, 10), new RecipeInput(TestItems.SteelPipe, 40), new RecipeInput(TestItems.EncasedIndustrialBeam, 10), new RecipeInput(TestItems.Screw, 240)], [new RecipeOutput(TestItems.HeavyModularFrame, 2)]),
            new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.HeavyModularFrame, 1.5), new RecipeInput(TestItems.AluminumCasing, 75), new RecipeInput(TestItems.NitrogenGas, 37.5)], [new RecipeOutput(TestItems.FusedModularFrame, 1.5)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.AluminumCasing, 40), new RecipeInput(TestItems.CrystalOscillator, 1.25), new RecipeInput(TestItems.Computer, 2.5)], [new RecipeOutput(TestItems.RadioControlUnit, 2.5)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.FusedModularFrame, 1), new RecipeInput(TestItems.RadioControlUnit, 2)], [new RecipeOutput(TestItems.PressureConversionCube, 1)]),
            new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.SulfuricAcid, 50), new RecipeInput(TestItems.AluminaSolution, 40), new RecipeInput(TestItems.AluminumCasing, 20)], [new RecipeOutput(TestItems.Battery, 20), new RecipeOutput(TestItems.Water, 30)]),

            // Nuclear family (Uranium). The Nuclear Power Plant recipes make the waste from burning fuel rods.
            new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.Uranium, 50), new RecipeInput(TestItems.Concrete, 15), new RecipeInput(TestItems.SulfuricAcid, 40)], [new RecipeOutput(TestItems.EncasedUraniumCell, 25), new RecipeOutput(TestItems.SulfuricAcid, 10)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.EncasedUraniumCell, 20), new RecipeInput(TestItems.EncasedIndustrialBeam, 1.2), new RecipeInput(TestItems.ElectromagneticControlRod, 2)], [new RecipeOutput(TestItems.UraniumFuelRod, 0.4)]),
            new Recipe(Guid.Empty, Machine.NuclearPowerPlant, [new RecipeInput(TestItems.UraniumFuelRod, 0.2), new RecipeInput(TestItems.Water, 240)], [new RecipeOutput(TestItems.UraniumWaste, 10)]),
            new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.UraniumWaste, 37.5), new RecipeInput(TestItems.Silica, 25), new RecipeInput(TestItems.NitricAcid, 15), new RecipeInput(TestItems.SulfuricAcid, 15)], [new RecipeOutput(TestItems.NonFissileUranium, 50), new RecipeOutput(TestItems.Water, 15)]),
            new Recipe(Guid.Empty, Machine.ParticleAccelerator, [new RecipeInput(TestItems.NonFissileUranium, 100), new RecipeInput(TestItems.UraniumWaste, 25)], [new RecipeOutput(TestItems.PlutoniumPellet, 30)]),
            new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.PlutoniumPellet, 10), new RecipeInput(TestItems.Concrete, 20)], [new RecipeOutput(TestItems.EncasedPlutoniumCell, 5)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.EncasedPlutoniumCell, 7.5), new RecipeInput(TestItems.SteelBeam, 4.5), new RecipeInput(TestItems.ElectromagneticControlRod, 1.5), new RecipeInput(TestItems.HeatSink, 2.5)], [new RecipeOutput(TestItems.PlutoniumFuelRod, 0.25)]),
            new Recipe(Guid.Empty, Machine.NuclearPowerPlant, [new RecipeInput(TestItems.PlutoniumFuelRod, 0.1), new RecipeInput(TestItems.Water, 240)], [new RecipeOutput(TestItems.PlutoniumWaste, 1)]),

            // SAM and Quantum Encoder family. Ficsite Ingot: the Aluminum recipe (Jiya's pick). Power Shard: only the Synthetic recipe.
            new Recipe(Guid.Empty, Machine.ParticleAccelerator, [new RecipeInput(TestItems.Diamonds, 30), new RecipeInput(TestItems.DarkMatterResidue, 150)], [new RecipeOutput(TestItems.DarkMatterCrystal, 30)]),
            new Recipe(Guid.Empty, Machine.Converter, [new RecipeInput(TestItems.ReanimatedSam, 60), new RecipeInput(TestItems.AluminumIngot, 120)], [new RecipeOutput(TestItems.FicsiteIngot, 30)]),
            new Recipe(Guid.Empty, Machine.Constructor, [new RecipeInput(TestItems.FicsiteIngot, 10)], [new RecipeOutput(TestItems.FicsiteTrigon, 30)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.ReanimatedSam, 60), new RecipeInput(TestItems.Wire, 50), new RecipeInput(TestItems.SteelPipe, 30)], [new RecipeOutput(TestItems.SAMFluctuator, 10)]),
            new Recipe(Guid.Empty, Machine.ParticleAccelerator, [new RecipeInput(TestItems.CopperPowder, 100), new RecipeInput(TestItems.PressureConversionCube, 0.5)], [new RecipeOutput(TestItems.NuclearPasta, 0.5)]),
            new Recipe(Guid.Empty, Machine.Manufacturer, [new RecipeInput(TestItems.NuclearPasta, 1), new RecipeInput(TestItems.DarkMatterCrystal, 20), new RecipeInput(TestItems.IronPlate, 100), new RecipeInput(TestItems.Concrete, 200)], [new RecipeOutput(TestItems.SingularityCell, 10)]),
            new Recipe(Guid.Empty, Machine.ParticleAccelerator, [new RecipeInput(TestItems.PlutoniumWaste, 10), new RecipeInput(TestItems.SingularityCell, 10), new RecipeInput(TestItems.DarkMatterResidue, 200)], [new RecipeOutput(TestItems.Ficsonium, 10)]),
            new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.TimeCrystal, 10), new RecipeInput(TestItems.DarkMatterCrystal, 10), new RecipeInput(TestItems.QuartzCrystal, 60), new RecipeInput(TestItems.ExcitedPhotonicMatter, 60)], [new RecipeOutput(TestItems.PowerShard, 5), new RecipeOutput(TestItems.DarkMatterResidue, 60)]),
            new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.DarkMatterCrystal, 30), new RecipeInput(TestItems.CrystalOscillator, 5), new RecipeInput(TestItems.AlcladAluminumSheet, 45), new RecipeInput(TestItems.ExcitedPhotonicMatter, 125)], [new RecipeOutput(TestItems.SuperpositionOscillator, 5), new RecipeOutput(TestItems.DarkMatterResidue, 125)]),
            new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.TimeCrystal, 15), new RecipeInput(TestItems.Supercomputer, 3), new RecipeInput(TestItems.FicsiteTrigon, 45), new RecipeInput(TestItems.ExcitedPhotonicMatter, 75)], [new RecipeOutput(TestItems.NeuralQuantumProcessor, 3), new RecipeOutput(TestItems.DarkMatterResidue, 75)]),
            new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.MagneticFieldGenerator, 4), new RecipeInput(TestItems.NeuralQuantumProcessor, 4), new RecipeInput(TestItems.SuperpositionOscillator, 4), new RecipeInput(TestItems.ExcitedPhotonicMatter, 100)], [new RecipeOutput(TestItems.AIExpansionServer, 4), new RecipeOutput(TestItems.DarkMatterResidue, 100)]),
            new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.SAMFluctuator, 12.5), new RecipeInput(TestItems.PowerShard, 7.5), new RecipeInput(TestItems.SuperpositionOscillator, 7.5), new RecipeInput(TestItems.ExcitedPhotonicMatter, 60)], [new RecipeOutput(TestItems.AlienPowerMatrix, 2.5), new RecipeOutput(TestItems.DarkMatterResidue, 60)]),
            new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.Ficsonium, 5), new RecipeInput(TestItems.ElectromagneticControlRod, 5), new RecipeInput(TestItems.FicsiteTrigon, 100), new RecipeInput(TestItems.ExcitedPhotonicMatter, 50)], [new RecipeOutput(TestItems.FicsoniumFuelRod, 2.5), new RecipeOutput(TestItems.DarkMatterResidue, 50)]),
        ];

        // Act: read the file next to the program
        var result = TestRecipes.Load();

        // Assert: what must come out
        AssertSame.RecipesContent(expected, result);
    }
//End of Real File Test

//This test is used to test each two-input recipe from the wiki one by one, so a failing row shows which recipe is wrong.
    // The expected result is the numbers from the wiki page of each item (standard recipe, not the alternates).
    [Theory]
    [InlineData(nameof(TestItems.SteelIngot), Machine.Foundry, 45, nameof(TestItems.IronOre), 45, nameof(TestItems.Coal), 45)]
    [InlineData(nameof(TestItems.ReinforcedIronPlate), Machine.Assembler, 5, nameof(TestItems.IronPlate), 30, nameof(TestItems.Screw), 60)]
    [InlineData(nameof(TestItems.ModularFrame), Machine.Assembler, 2, nameof(TestItems.ReinforcedIronPlate), 3, nameof(TestItems.IronRod), 12)]
    [InlineData(nameof(TestItems.SmartPlating), Machine.Assembler, 2, nameof(TestItems.ReinforcedIronPlate), 2, nameof(TestItems.Rotor), 2)]
    [InlineData(nameof(TestItems.AILimiter), Machine.Assembler, 5, nameof(TestItems.CopperSheet), 25, nameof(TestItems.Quickwire), 100)]
    [InlineData(nameof(TestItems.BlackPowder), Machine.Assembler, 30, nameof(TestItems.Coal), 15, nameof(TestItems.Sulfur), 15)]
    [InlineData(nameof(TestItems.EncasedIndustrialBeam), Machine.Assembler, 6, nameof(TestItems.SteelBeam), 18, nameof(TestItems.Concrete), 36)]
    [InlineData(nameof(TestItems.Stator), Machine.Assembler, 5, nameof(TestItems.SteelPipe), 15, nameof(TestItems.Wire), 40)]
    [InlineData(nameof(TestItems.Motor), Machine.Assembler, 5, nameof(TestItems.Rotor), 10, nameof(TestItems.Stator), 10)]
    [InlineData(nameof(TestItems.AutomatedWiring), Machine.Assembler, 2.5, nameof(TestItems.Stator), 2.5, nameof(TestItems.Cable), 50)]
    [InlineData(nameof(TestItems.VersatileFramework), Machine.Assembler, 5, nameof(TestItems.ModularFrame), 2.5, nameof(TestItems.SteelBeam), 30)]
    [InlineData(nameof(TestItems.ElectromagneticControlRod), Machine.Assembler, 4, nameof(TestItems.Stator), 6, nameof(TestItems.AILimiter), 4)]
    [InlineData(nameof(TestItems.MagneticFieldGenerator), Machine.Assembler, 1, nameof(TestItems.VersatileFramework), 2.5, nameof(TestItems.ElectromagneticControlRod), 1)]
    // Week 6 (two-output recipes): the new recipes with two inputs and one output
    [InlineData(nameof(TestItems.SulfuricAcid), Machine.Refinery, 50, nameof(TestItems.Sulfur), 50, nameof(TestItems.Water), 50)]
    [InlineData(nameof(TestItems.CompactedCoal), Machine.Assembler, 25, nameof(TestItems.Coal), 25, nameof(TestItems.Sulfur), 25)]
    [InlineData(nameof(TestItems.Turbofuel), Machine.Refinery, 18.75, nameof(TestItems.Fuel), 22.5, nameof(TestItems.CompactedCoal), 15)]
    [InlineData(nameof(TestItems.AluminumIngot), Machine.Foundry, 60, nameof(TestItems.AluminumScrap), 90, nameof(TestItems.Silica), 75)]
    [InlineData(nameof(TestItems.AlcladAluminumSheet), Machine.Assembler, 30, nameof(TestItems.AluminumIngot), 30, nameof(TestItems.CopperIngot), 10)]
    [InlineData(nameof(TestItems.HeatSink), Machine.Assembler, 7.5, nameof(TestItems.AlcladAluminumSheet), 37.5, nameof(TestItems.CopperSheet), 22.5)]
    [InlineData(nameof(TestItems.CircuitBoard), Machine.Assembler, 7.5, nameof(TestItems.CopperSheet), 15, nameof(TestItems.Plastic), 30)]
    [InlineData(nameof(TestItems.PressureConversionCube), Machine.Assembler, 1, nameof(TestItems.FusedModularFrame), 1, nameof(TestItems.RadioControlUnit), 2)]
    [InlineData(nameof(TestItems.UraniumWaste), Machine.NuclearPowerPlant, 10, nameof(TestItems.UraniumFuelRod), 0.2, nameof(TestItems.Water), 240)]
    [InlineData(nameof(TestItems.PlutoniumPellet), Machine.ParticleAccelerator, 30, nameof(TestItems.NonFissileUranium), 100, nameof(TestItems.UraniumWaste), 25)]
    [InlineData(nameof(TestItems.EncasedPlutoniumCell), Machine.Assembler, 5, nameof(TestItems.PlutoniumPellet), 10, nameof(TestItems.Concrete), 20)]
    [InlineData(nameof(TestItems.PlutoniumWaste), Machine.NuclearPowerPlant, 1, nameof(TestItems.PlutoniumFuelRod), 0.1, nameof(TestItems.Water), 240)]
    [InlineData(nameof(TestItems.DarkMatterCrystal), Machine.ParticleAccelerator, 30, nameof(TestItems.Diamonds), 30, nameof(TestItems.DarkMatterResidue), 150)]
    [InlineData(nameof(TestItems.FicsiteIngot), Machine.Converter, 30, nameof(TestItems.ReanimatedSam), 60, nameof(TestItems.AluminumIngot), 120)]
    [InlineData(nameof(TestItems.NuclearPasta), Machine.ParticleAccelerator, 0.5, nameof(TestItems.CopperPowder), 100, nameof(TestItems.PressureConversionCube), 0.5)]
    public void RecipeFile_TwoInputRecipeMatchesWiki(string outputName, Machine machine, double outputPerMinute, string firstInputName, double firstPerMinute, string secondInputName, double secondPerMinute)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var output = TestItems.Get(outputName);
        var firstInput = TestItems.Get(firstInputName);
        var secondInput = TestItems.Get(secondInputName);

        // Arrange: the recipe from the wiki (the values come from InlineData)
        var expected = new Recipe(Guid.Empty, machine, [new RecipeInput(firstInput, firstPerMinute), new RecipeInput(secondInput, secondPerMinute)], [new RecipeOutput(output, outputPerMinute)]);

        // Act: read the file next to the program and find the recipe for this item
        // Week 6 (two-output recipes): First, not Single. Some items now come out of more than one recipe
        // (Sulfuric Acid, Compacted Coal), and FindRecipe uses the FIRST one.
        var result = TestRecipes.Load().First(recipe => recipe.Outputs.Any(o => o.Item == output));

        // Assert: what must come out
        AssertSame.RecipeContent(expected, result);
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
    [InlineData(nameof(TestItems.CateriumIngot), Machine.Smelter, 15, nameof(TestItems.CateriumOre), 45)]
    [InlineData(nameof(TestItems.Wire), Machine.Constructor, 30, nameof(TestItems.CopperIngot), 15)]
    [InlineData(nameof(TestItems.Quickwire), Machine.Constructor, 60, nameof(TestItems.CateriumIngot), 12)]
    [InlineData(nameof(TestItems.Concrete), Machine.Constructor, 15, nameof(TestItems.Limestone), 45)]
    // New ores
    [InlineData(nameof(TestItems.RawQuartz), Machine.Miner, 30, null, 0)]
    [InlineData(nameof(TestItems.Coal), Machine.Miner, 30, null, 0)]
    [InlineData(nameof(TestItems.Sam), Machine.Miner, 30, null, 0)]
    // New recipes
    [InlineData(nameof(TestItems.IronRod), Machine.Constructor, 15, nameof(TestItems.IronIngot), 15)]
    [InlineData(nameof(TestItems.Screw), Machine.Constructor, 40, nameof(TestItems.IronRod), 10)]
    [InlineData(nameof(TestItems.IronRebar), Machine.Constructor, 15, nameof(TestItems.IronRod), 15)]
    [InlineData(nameof(TestItems.CopperSheet), Machine.Constructor, 10, nameof(TestItems.CopperIngot), 20)]
    [InlineData(nameof(TestItems.CopperPowder), Machine.Constructor, 50, nameof(TestItems.CopperIngot), 300)]
    [InlineData(nameof(TestItems.QuartzCrystal), Machine.Constructor, 22.5, nameof(TestItems.RawQuartz), 37.5)]
    [InlineData(nameof(TestItems.Silica), Machine.Constructor, 37.5, nameof(TestItems.RawQuartz), 22.5)]
    [InlineData(nameof(TestItems.Diamonds), Machine.ParticleAccelerator, 30, nameof(TestItems.Coal), 600)]
    [InlineData(nameof(TestItems.TimeCrystal), Machine.Converter, 6, nameof(TestItems.Diamonds), 12)]
    [InlineData(nameof(TestItems.ReanimatedSam), Machine.Constructor, 30, nameof(TestItems.Sam), 120)]
    [InlineData(nameof(TestItems.DarkMatterResidue), Machine.Converter, 100, nameof(TestItems.ReanimatedSam), 50)]
    // Week 5 (wiki recipes): the new ore and the one-input Steel recipes
    [InlineData(nameof(TestItems.Sulfur), Machine.Miner, 30, null, 0)]
    [InlineData(nameof(TestItems.SteelBeam), Machine.Constructor, 15, nameof(TestItems.SteelIngot), 60)]
    [InlineData(nameof(TestItems.SteelPipe), Machine.Constructor, 20, nameof(TestItems.SteelIngot), 30)]
    // Week 6 (two-output recipes): the new raw items and one-input recipes.
    // Nitrogen Gas uses the impure node rate 30, like the Miner. The Water Extractor has no node: 120 from the wiki.
    [InlineData(nameof(TestItems.Water), Machine.WaterExtractor, 120, null, 0)]
    [InlineData(nameof(TestItems.NitrogenGas), Machine.ResourceWellExtractor, 30, null, 0)]
    [InlineData(nameof(TestItems.Bauxite), Machine.Miner, 30, null, 0)]
    [InlineData(nameof(TestItems.Uranium), Machine.Miner, 30, null, 0)]
    [InlineData(nameof(TestItems.ExcitedPhotonicMatter), Machine.Converter, 200, null, 0)]
    [InlineData(nameof(TestItems.AluminumCasing), Machine.Constructor, 60, nameof(TestItems.AluminumIngot), 90)]
    [InlineData(nameof(TestItems.FicsiteTrigon), Machine.Constructor, 30, nameof(TestItems.FicsiteIngot), 10)]
    public void RecipeFile_RecipeMatchesWiki(string outputName, Machine machine, double outputPerMinute, string? inputName, double inputPerMinute)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var output = TestItems.Get(outputName);
        var input = TestItems.GetOrNull(inputName);

        // Arrange: the recipe from the wiki (the values come from InlineData)
        List<RecipeInput> inputs = input == null ? [] : [new RecipeInput(input, inputPerMinute)];
        var expected = new Recipe(Guid.Empty, machine, inputs, [new RecipeOutput(output, outputPerMinute)]);

        // Act: read the file next to the program and find the recipe for this item
        // Week 6 (two-output recipes): First, not Single. Silica, Dark Matter Residue and Water now come out of more
        // than one recipe, and FindRecipe uses the FIRST one.
        var result = TestRecipes.Load().First(recipe => recipe.Outputs.Any(o => o.Item == output));

        // Assert: what must come out
        AssertSame.RecipeContent(expected, result);
    }
//End of Wiki Recipe Test

//This test is used to test the Rotor recipe from the wiki, the first recipe with two inputs.
    // The expected result is 4 Rotor per minute in an Assembler, from 20 Iron Rod and 100 Screw per minute.
    [Fact]
    public void RecipeFile_RotorHasTwoInputsFromTheWiki()
    {
        // Arrange: the Rotor recipe from the wiki
        var expected = new Recipe(Guid.Empty, Machine.Assembler, [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], [new RecipeOutput(TestItems.Rotor, 4)]);

        // Act: read the file next to the program and find the Rotor recipe
        var result = TestRecipes.Load().Single(recipe => recipe.Outputs.Any(o => o.Item == TestItems.Rotor));

        // Assert: what must come out
        AssertSame.RecipeContent(expected, result);
    }
//End of Rotor Recipe Test

//This test is used to test that every item has a recipe in the real file.
    // The expected result is that the dropdown never shows an item the calculator cannot make.
    [Fact]
    public void RecipeFile_EveryItemHasARecipe()
    {
        // Arrange: every item
        // Week 6 (#24): "has a recipe" means the item is in the OUTPUTS of a recipe (Heavy Oil Residue: the Refinery).
        // Week 6 (two-output recipes): at least one recipe, not exactly one (Water comes out of four recipes).
        var allItems = TestItems.All;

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
    [InlineData(nameof(TestItems.Water), Machine.WaterExtractor, nameof(TestItems.Water))]
    [InlineData(nameof(TestItems.Silica), Machine.Constructor, nameof(TestItems.Silica))]
    [InlineData(nameof(TestItems.HeavyOilResidue), Machine.Refinery, nameof(TestItems.Plastic))]
    [InlineData(nameof(TestItems.SulfuricAcid), Machine.Refinery, nameof(TestItems.SulfuricAcid))]
    [InlineData(nameof(TestItems.CompactedCoal), Machine.Assembler, nameof(TestItems.CompactedCoal))]
    [InlineData(nameof(TestItems.DarkMatterResidue), Machine.Converter, nameof(TestItems.DarkMatterResidue))]
    public void RecipeFile_SharedItem_FirstRecipeIsTheMainOne(string itemName, Machine expectedMachine, string expectedFirstOutputName)
    {
        // Arrange: the items from their names (an attribute can only hold text)
        var item = TestItems.Get(itemName);
        var expectedFirstOutput = TestItems.Get(expectedFirstOutputName);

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
        { "Plastic", new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 30)], [new RecipeOutput(TestItems.Plastic, 20), new RecipeOutput(TestItems.HeavyOilResidue, 10)]) },
        { "Rubber", new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 30)], [new RecipeOutput(TestItems.Rubber, 20), new RecipeOutput(TestItems.HeavyOilResidue, 20)]) },
        { "Fuel", new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.CrudeOil, 60)], [new RecipeOutput(TestItems.Fuel, 40), new RecipeOutput(TestItems.PolymerResin, 30)]) },
        { "Alumina Solution", new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.Bauxite, 120), new RecipeInput(TestItems.Water, 180)], [new RecipeOutput(TestItems.AluminaSolution, 120), new RecipeOutput(TestItems.Silica, 50)]) },
        { "Aluminum Scrap", new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.AluminaSolution, 240), new RecipeInput(TestItems.Coal, 120)], [new RecipeOutput(TestItems.AluminumScrap, 360), new RecipeOutput(TestItems.Water, 120)]) },
        { "Ionized Fuel", new Recipe(Guid.Empty, Machine.Refinery, [new RecipeInput(TestItems.RocketFuel, 40), new RecipeInput(TestItems.PowerShard, 2.5)], [new RecipeOutput(TestItems.IonizedFuel, 40), new RecipeOutput(TestItems.CompactedCoal, 5)]) },
        { "Encased Uranium Cell", new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.Uranium, 50), new RecipeInput(TestItems.Concrete, 15), new RecipeInput(TestItems.SulfuricAcid, 40)], [new RecipeOutput(TestItems.EncasedUraniumCell, 25), new RecipeOutput(TestItems.SulfuricAcid, 10)]) },
        { "Rocket Fuel", new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.Turbofuel, 60), new RecipeInput(TestItems.NitricAcid, 10)], [new RecipeOutput(TestItems.RocketFuel, 100), new RecipeOutput(TestItems.CompactedCoal, 10)]) },
        { "Battery", new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.SulfuricAcid, 50), new RecipeInput(TestItems.AluminaSolution, 40), new RecipeInput(TestItems.AluminumCasing, 20)], [new RecipeOutput(TestItems.Battery, 20), new RecipeOutput(TestItems.Water, 30)]) },
        { "Non-Fissile Uranium", new Recipe(Guid.Empty, Machine.Blender, [new RecipeInput(TestItems.UraniumWaste, 37.5), new RecipeInput(TestItems.Silica, 25), new RecipeInput(TestItems.NitricAcid, 15), new RecipeInput(TestItems.SulfuricAcid, 15)], [new RecipeOutput(TestItems.NonFissileUranium, 50), new RecipeOutput(TestItems.Water, 15)]) },
        { "AI Expansion Server", new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.MagneticFieldGenerator, 4), new RecipeInput(TestItems.NeuralQuantumProcessor, 4), new RecipeInput(TestItems.SuperpositionOscillator, 4), new RecipeInput(TestItems.ExcitedPhotonicMatter, 100)], [new RecipeOutput(TestItems.AIExpansionServer, 4), new RecipeOutput(TestItems.DarkMatterResidue, 100)]) },
        { "Alien Power Matrix", new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.SAMFluctuator, 12.5), new RecipeInput(TestItems.PowerShard, 7.5), new RecipeInput(TestItems.SuperpositionOscillator, 7.5), new RecipeInput(TestItems.ExcitedPhotonicMatter, 60)], [new RecipeOutput(TestItems.AlienPowerMatrix, 2.5), new RecipeOutput(TestItems.DarkMatterResidue, 60)]) },
        { "Ficsonium Fuel Rod", new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.Ficsonium, 5), new RecipeInput(TestItems.ElectromagneticControlRod, 5), new RecipeInput(TestItems.FicsiteTrigon, 100), new RecipeInput(TestItems.ExcitedPhotonicMatter, 50)], [new RecipeOutput(TestItems.FicsoniumFuelRod, 2.5), new RecipeOutput(TestItems.DarkMatterResidue, 50)]) },
        { "Neural-Quantum Processor", new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.TimeCrystal, 15), new RecipeInput(TestItems.Supercomputer, 3), new RecipeInput(TestItems.FicsiteTrigon, 45), new RecipeInput(TestItems.ExcitedPhotonicMatter, 75)], [new RecipeOutput(TestItems.NeuralQuantumProcessor, 3), new RecipeOutput(TestItems.DarkMatterResidue, 75)]) },
        { "Superposition Oscillator", new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.DarkMatterCrystal, 30), new RecipeInput(TestItems.CrystalOscillator, 5), new RecipeInput(TestItems.AlcladAluminumSheet, 45), new RecipeInput(TestItems.ExcitedPhotonicMatter, 125)], [new RecipeOutput(TestItems.SuperpositionOscillator, 5), new RecipeOutput(TestItems.DarkMatterResidue, 125)]) },
        { "Synthetic Power Shard", new Recipe(Guid.Empty, Machine.QuantumEncoder, [new RecipeInput(TestItems.TimeCrystal, 10), new RecipeInput(TestItems.DarkMatterCrystal, 10), new RecipeInput(TestItems.QuartzCrystal, 60), new RecipeInput(TestItems.ExcitedPhotonicMatter, 60)], [new RecipeOutput(TestItems.PowerShard, 5), new RecipeOutput(TestItems.DarkMatterResidue, 60)]) },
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
        AssertSame.RecipeContent(expected, result);
    }
//End of Two Output Wiki Recipe Test
}
