// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes MachineTileCard.razor to make them pass:
// a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] MachineTile Tile    (one machine: Number, Use, Inputs, OutputPerMinute)
//   [Parameter] Machine Machine     (which machine, for the name and the icon)
//   [Parameter] Item Output
//   Week 5: there is no Input parameter any more. The card reads the inputs from Tile.Inputs
//   (item + rate for this one machine). An Assembler has 2 inputs, a Miner has none.
// CSS classes the tests look for:
//   .machine-tile            the outside box
//   .machine-tile--partial   also on the outside box, only when Use is less than 1
//   .machine-icon--miner / --smelter / --constructor / --assembler   the icon
//   .tile-name               like "Smelter 2"
//   .tile-use                like "50%" (no space before %)
//   .tile-bar-fill           the bar; its style width is the same % as .tile-use
//   .tile-in                 the IN part (only when Tile.Inputs is not empty)
//   .tile-in-line            one per input inside .tile-in, like "Iron Ingot 15/min"
//   .tile-out                like "Iron Plate 10/min"
// Numbers use "0.##" with CultureInfo.InvariantCulture, so 7.5 is always "7.5", never "7,5".
// Week 6 (#24): a fluid is shown with m³ (RateText), like "Crude Oil 30 m³/min".
using System.Globalization;
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class MachineTileCardTests : BunitContext
{
    // Draws one tile with the given values.
    private IRenderedComponent<MachineTileCard> RenderTile(MachineTile tile, Machine machine, Item output)
    {
        return Render<MachineTileCard>(parameters => parameters
            .Add(p => p.Tile, tile)
            .Add(p => p.Machine, machine)
            .Add(p => p.Output, output));
    }

//This test is used to test that the tile shows the machine name and its number.
    // The expected result is "Smelter 2".
    [Fact]
    public void Tile_ShowsMachineNameAndNumber()
    {
        // Arrange and Act: draw the second Smelter
        var tile = new MachineTile(Number: 2, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronOre, 30)], OutputPerMinute: 30);
        var component = RenderTile(tile, Machine.Smelter, TestItems.IronIngot);

        // Assert: what must come out
        Assert.Equal("Smelter 2", component.Find(".tile-name").TextContent.Trim());
    }
//End of Tile Name Test

//This test is used to test that a full machine shows 100% and is not marked as partial.
    // The expected result is "100%", a bar of 100%, and no .machine-tile--partial class.
    [Fact]
    public void FullTile_Shows100PercentAndIsNotPartial()
    {
        // Arrange and Act: draw a full Constructor
        var tile = new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronIngot, 30)], OutputPerMinute: 20);
        var component = RenderTile(tile, Machine.Constructor, TestItems.IronPlate);

        // Assert: what must come out
        Assert.Equal("100%", component.Find(".tile-use").TextContent.Trim());
        Assert.Contains("100%", component.Find(".tile-bar-fill").GetAttribute("style"));
        Assert.False(component.Find(".machine-tile").ClassList.Contains("machine-tile--partial"));
    }
//End of Full Tile Test

//This test is used to test that a half used machine shows 50% and gets the dashed partial style.
    // The expected result is "50%", a bar of 50%, and the .machine-tile--partial class.
    [Fact]
    public void HalfTile_Shows50PercentAndIsPartial()
    {
        // Arrange and Act: draw a half used Constructor
        var tile = new MachineTile(Number: 2, Use: 0.5, Inputs: [new RecipeInput(TestItems.IronIngot, 15)], OutputPerMinute: 10);
        var component = RenderTile(tile, Machine.Constructor, TestItems.IronPlate);

        // Assert: what must come out
        Assert.Equal("50%", component.Find(".tile-use").TextContent.Trim());
        Assert.Contains("50%", component.Find(".tile-bar-fill").GetAttribute("style"));
        Assert.True(component.Find(".machine-tile").ClassList.Contains("machine-tile--partial"));
    }
//End of Half Tile Test

//This test is used to test the IN and OUT parts of a tile.
    // The expected result is IN "Iron Ingot" with "15/min", and OUT "Iron Plate" with "10/min".
    [Fact]
    public void Tile_ShowsInputAndOutputWithRates()
    {
        // Arrange and Act: draw a half used Constructor
        var tile = new MachineTile(Number: 2, Use: 0.5, Inputs: [new RecipeInput(TestItems.IronIngot, 15)], OutputPerMinute: 10);
        var component = RenderTile(tile, Machine.Constructor, TestItems.IronPlate);

        // Assert: what must come out
        var input = component.Find(".tile-in").TextContent;
        var output = component.Find(".tile-out").TextContent;
        Assert.Contains("Iron Ingot", input);
        Assert.Contains("15/min", input);
        Assert.Contains("Iron Plate", output);
        Assert.Contains("10/min", output);
    }
//End of Input Output Test

//This test is used to test that a Miner tile has no IN part (your choice in the design).
    // The expected result is no .tile-in, but still a .tile-out.
    [Fact]
    public void MinerTile_HasNoInputPart()
    {
        // Arrange and Act: draw a Miner (Inputs is empty)
        var tile = new MachineTile(Number: 1, Use: 1.0, Inputs: [], OutputPerMinute: 30);
        var component = RenderTile(tile, Machine.Miner, TestItems.IronOre);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".tile-in"));
        Assert.Contains("Iron Ore", component.Find(".tile-out").TextContent);
    }
//End of Miner No Input Test

//This test is used to test that each machine gets its own icon.
    // The expected result is the icon class that matches the machine, and only that one.
    [Theory]
    [InlineData(Machine.Miner, ".machine-icon--miner")]
    [InlineData(Machine.Smelter, ".machine-icon--smelter")]
    [InlineData(Machine.Constructor, ".machine-icon--constructor")]
    [InlineData(Machine.Assembler, ".machine-icon--assembler")]
    public void Tile_ShowsIconForMachine(Machine machine, string expectedIcon)
    {
        // Arrange and Act: draw a tile for this machine
        var tile = new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronOre, 30)], OutputPerMinute: 30);
        var component = RenderTile(tile, machine, TestItems.IronIngot);

        // Assert: what must come out
        Assert.Single(component.FindAll(expectedIcon));
        Assert.Single(component.FindAll("[class*='machine-icon--']"));
    }
//End of Icon Test

//This test is used to test that decimals always use a dot, even on a German or Indonesian computer.
    // The expected result is "7.5/min" (not "7,5/min") and "25%".
    [Fact]
    public void Tile_UsesDotForDecimals_OnAnyComputer()
    {
        // Arrange: pretend this computer is German (they write 7,5)
        var oldCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            // Act: draw a quarter used Constructor
            var tile = new MachineTile(Number: 2, Use: 0.25, Inputs: [new RecipeInput(TestItems.IronIngot, 7.5)], OutputPerMinute: 5);
            var component = RenderTile(tile, Machine.Constructor, TestItems.IronPlate);

            // Assert: what must come out
            Assert.Contains("7.5/min", component.Find(".tile-in").TextContent);
            Assert.Equal("25%", component.Find(".tile-use").TextContent.Trim());
        }
        finally
        {
            // Put the computer language back, so other tests are not changed
            CultureInfo.CurrentCulture = oldCulture;
        }
    }
//End of Dot Decimals Test

//This test is used to test a card with two inputs, one Assembler of 20 Rotors per minute (week 5 layout).
    // From Spec example 3: one Assembler takes 20 Iron Rod and 100 Screw, and makes 4 Rotor.
    // The expected result is one IN part with 2 lines in recipe order: "Iron Rod 20/min", then "Screw 100/min".
    [Fact]
    public void TwoInputTile_ShowsBothInputsInOrder()
    {
        // Arrange and Act: draw a full Assembler
        var tile = new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], OutputPerMinute: 4);
        var component = RenderTile(tile, Machine.Assembler, TestItems.Rotor);

        // Assert: what must come out
        Assert.Single(component.FindAll(".tile-in"));
        var lines = component.FindAll(".tile-in .tile-in-line").Select(line => line.TextContent).ToList();
        Assert.Equal(2, lines.Count);
        Assert.Contains("Iron Rod", lines[0]);
        Assert.Contains("20/min", lines[0]);
        Assert.Contains("Screw", lines[1]);
        Assert.Contains("100/min", lines[1]);
    }
//End of Two Inputs Card Test

//This test is used to test that a card with one input has exactly one IN line.
    // The expected result is one .tile-in-line with "Iron Ingot".
    [Fact]
    public void OneInputTile_ShowsOneInputLine()
    {
        // Arrange and Act: draw a full Constructor
        var tile = new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronIngot, 30)], OutputPerMinute: 20);
        var component = RenderTile(tile, Machine.Constructor, TestItems.IronPlate);

        // Assert: what must come out
        var line = Assert.Single(component.FindAll(".tile-in-line"));
        Assert.Contains("Iron Ingot", line.TextContent);
    }
//End of One Input Line Test

//This test is used to test a card that makes a fluid: one full Oil Extractor (recipe from Spec example 7, new in week 6, #24).
    // The expected result is "Crude Oil" and "60 m³/min" in the OUT part, and no IN part (it needs nothing).
    [Fact]
    public void FluidOutput_ShowsCubicMeters()
    {
        // Arrange: one full Oil Extractor
        var tile = new MachineTile(Number: 1, Use: 1.0, Inputs: [], OutputPerMinute: 60);

        // Act: draw the card
        var component = RenderTile(tile, Machine.OilExtractor, TestItems.CrudeOil);

        // Assert: what must come out
        var output = component.Find(".tile-out").TextContent;
        Assert.Contains("Crude Oil", output);
        Assert.Contains("60 m³/min", output);
        Assert.Empty(component.FindAll(".tile-in"));
    }
//End of Fluid Output Card Test

//This test is used to test a card that needs a fluid: one full Refinery (recipe from Spec example 7, new in week 6, #24).
    // The expected result is "Crude Oil 30 m³/min" in the IN part, and "Plastic 20/min" (no m³) in the OUT part.
    [Fact]
    public void FluidInput_ShowsCubicMeters_ItemOutputDoesNot()
    {
        // Arrange: one full Refinery
        var tile = new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.CrudeOil, 30)], OutputPerMinute: 20);

        // Act: draw the card
        var component = RenderTile(tile, Machine.Refinery, TestItems.Plastic);

        // Assert: what must come out
        var input = Assert.Single(component.FindAll(".tile-in-line")).TextContent;
        Assert.Contains("Crude Oil", input);
        Assert.Contains("30 m³/min", input);
        var output = component.Find(".tile-out").TextContent;
        Assert.Contains("20/min", output);
        Assert.DoesNotContain("m³", output);
    }
//End of Fluid Input Card Test

    // Week 9 (#44, step 7a part 2, tests by Claude, Claude writes the layout): Spec.md (Web Page, Colours): a splitter's
    // colour is also on the input it feeds on the machine card.
    //   [Parameter] Func<Item, int>? InputColor   the colour of each input (1 to 8, 0 = none); null = no colours (the old cards)
    //   .tile-in-line   has data-item="item id" (for the lines of the page); with a colour also palette-N and data-color="N"

//This test is used to test the colours of the inputs of one Assembler (Rotor: Iron Rod and Screw).
    // Iron Rod gets colour 3, Screw gets 0 (no colour).
    // The expected result is palette-3 and data-color "3" on the Iron Rod line, no colour tags on the Screw line,
    // and data-item on both lines.
    [Fact]
    public void InputColor_TwoInputs_OnlyTheColoredLineHasColorTags()
    {
        // Arrange: a full Assembler, and the colours of its inputs
        var tile = new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronRod, 20), new RecipeInput(TestItems.Screw, 100)], OutputPerMinute: 4);

        // Act: draw the card with the colours
        var component = Render<MachineTileCard>(parameters => parameters
            .Add(p => p.Tile, tile)
            .Add(p => p.Machine, Machine.Assembler)
            .Add(p => p.Output, TestItems.Rotor)
            .Add(p => p.InputColor, (Item input) => input == TestItems.IronRod ? 3 : 0));

        // Assert: what must come out
        var lines = component.FindAll(".tile-in-line");
        Assert.True(lines[0].ClassList.Contains("palette-3"));
        Assert.Equal("3", lines[0].GetAttribute("data-color"));
        Assert.DoesNotContain(lines[1].ClassList, name => name.StartsWith("palette-"));
        Assert.Null(lines[1].GetAttribute("data-color"));
        Assert.Equal([TestItems.IronRod.Id.ToString(), TestItems.Screw.Id.ToString()], lines.Select(line => line.GetAttribute("data-item")));
    }
//End of Input Colors Test

//This test is used to test a card with no InputColor (like every card of the old page).
    // The expected result is no colour tags, but data-item is there.
    [Fact]
    public void InputColor_None_NoColorTags()
    {
        // Arrange and Act: draw a full Constructor without colours
        var tile = new MachineTile(Number: 1, Use: 1.0, Inputs: [new RecipeInput(TestItems.IronIngot, 30)], OutputPerMinute: 20);
        var component = RenderTile(tile, Machine.Constructor, TestItems.IronPlate);

        // Assert: what must come out
        var line = Assert.Single(component.FindAll(".tile-in-line"));
        Assert.Null(line.GetAttribute("data-color"));
        Assert.Equal(TestItems.IronIngot.Id.ToString(), line.GetAttribute("data-item"));
    }
//End of No Input Colors Test
}
