// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes MachineTileCard.razor to make them pass:
// a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] MachineTile Tile    (one machine: Number, Use, InputPerMinute, OutputPerMinute)
//   [Parameter] Machine Machine     (which machine, for the name and the icon)
//   [Parameter] Item? Input         (null for a Miner, then there is no IN part)
//   [Parameter] Item Output
// CSS classes the tests look for:
//   .machine-tile            the outside box
//   .machine-tile--partial   also on the outside box, only when Use is less than 1
//   .machine-icon--miner / --smelter / --constructor   the icon
//   .tile-name               like "Smelter 2"
//   .tile-use                like "50%" (no space before %)
//   .tile-bar-fill           the bar; its style width is the same % as .tile-use
//   .tile-in                 like "Iron Ingot 15/min" (only when Input is not null)
//   .tile-out                like "Iron Plate 10/min"
// Numbers use "0.##" with CultureInfo.InvariantCulture, so 7.5 is always "7.5", never "7,5".
using System.Globalization;
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class MachineTileCardTests : BunitContext
{
    // Draws one tile with the given values.
    private IRenderedComponent<MachineTileCard> RenderTile(MachineTile tile, Machine machine, Item? input, Item output)
    {
        return Render<MachineTileCard>(parameters => parameters
            .Add(p => p.Tile, tile)
            .Add(p => p.Machine, machine)
            .Add(p => p.Input, input)
            .Add(p => p.Output, output));
    }

//This test is used to test that the tile shows the machine name and its number.
    // The expected result is "Smelter 2".
    [Fact]
    public void Tile_ShowsMachineNameAndNumber()
    {
        // Arrange and Act: draw the second Smelter
        var tile = new MachineTile(Number: 2, Use: 1.0, InputPerMinute: 30, OutputPerMinute: 30);
        var component = RenderTile(tile, Machine.Smelter, Item.IronOre, Item.IronIngot);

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
        var tile = new MachineTile(Number: 1, Use: 1.0, InputPerMinute: 30, OutputPerMinute: 20);
        var component = RenderTile(tile, Machine.Constructor, Item.IronIngot, Item.IronPlate);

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
        var tile = new MachineTile(Number: 2, Use: 0.5, InputPerMinute: 15, OutputPerMinute: 10);
        var component = RenderTile(tile, Machine.Constructor, Item.IronIngot, Item.IronPlate);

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
        var tile = new MachineTile(Number: 2, Use: 0.5, InputPerMinute: 15, OutputPerMinute: 10);
        var component = RenderTile(tile, Machine.Constructor, Item.IronIngot, Item.IronPlate);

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
        // Arrange and Act: draw a Miner (Input is null)
        var tile = new MachineTile(Number: 1, Use: 1.0, InputPerMinute: 0, OutputPerMinute: 30);
        var component = RenderTile(tile, Machine.Miner, null, Item.IronOre);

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
    public void Tile_ShowsIconForMachine(Machine machine, string expectedIcon)
    {
        // Arrange and Act: draw a tile for this machine
        var tile = new MachineTile(Number: 1, Use: 1.0, InputPerMinute: 30, OutputPerMinute: 30);
        var component = RenderTile(tile, machine, Item.IronOre, Item.IronIngot);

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
            var tile = new MachineTile(Number: 2, Use: 0.25, InputPerMinute: 7.5, OutputPerMinute: 5);
            var component = RenderTile(tile, Machine.Constructor, Item.IronIngot, Item.IronPlate);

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
}
