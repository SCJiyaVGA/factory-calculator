// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes Home.razor (namespace FactoryCalculator.Web.Pages) to make them pass.
// What the page has:
//   .app                     the outside div, also with class "theme-dark" or "theme-light"
//   ThemeToggle              with @bind-IsDark, starts dark
//   <select id="item">       one <optgroup label="..."> per ItemGroups group,
//                            one <option value="IronOre">Iron Ore</option> per item
//                            (value = enum name, text = DisplayName). The first item is selected.
//   <input id="rate">        @bind with @bind:event="oninput", starts empty
//   .rate-error              only when the user typed a bad amount (InputValidator.ParseAmount is null)
//                            text: "Please type a whole number above 0."
//   .output                  only when the amount is good
//     FlowStep               one per step, ORE FIRST (the Calculator gives final item first, so reverse it)
//                            each step: machine cards, then the item at the bottom (.step-output), no .step-header
//     .machine-total         one per machine type from MachineTotals.ByType, like "10 Constructor"
//     .raw-ore               one per raw material, like "Copper Ore 130/min"
// Numbers use "0.##" with CultureInfo.InvariantCulture.
//
// Numbers: all from the Spec examples.
using System.Globalization;
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Web.Components;
using FactoryCalculator.Web.Pages;

namespace FactoryCalculator.Tests.Web;

public class HomeTests : BunitContext
{
    private const string ErrorText = "Please type a whole number above 0.";

    public HomeTests()
    {
        // The page has a ThemeToggle that talks to localStorage.
        // Loose mode: any JS call is allowed and gives back nothing (like a first visit).
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    // Draws the page, picks an item and types an amount, like a user would.
    private IRenderedComponent<Home> RenderWith(Item item, string amount)
    {
        var page = Render<Home>();
        page.Find("#item").Change(item.ToString());
        page.Find("#rate").Input(amount);
        return page;
    }

//This test is used to test the dropdown groups.
    // The expected result is the empty group first, then 7 optgroups: Iron, Copper, Caterium, Limestone, Quartz, Coal, SAM.
    [Fact]
    public void Dropdown_HasSevenGroupsInOrder()
    {
        // Arrange and Act: draw the page
        var page = Render<Home>();

        // Assert: what must come out
        var labels = page.FindAll("#item optgroup").Select(group => group.GetAttribute("label")).ToList();
        Assert.Equal(["", "Iron", "Copper", "Caterium", "Limestone", "Quartz", "Coal", "SAM"], labels);
    }
//End of Dropdown Groups Test

//This test is used to test that every item is in the dropdown with a nice name.
    // The expected result is one option per Item value, and Copper Ingot has value "CopperIngot" and text "Copper Ingot".
    [Fact]
    public void Dropdown_HasEveryItemWithNiceName()
    {
        // Arrange and Act: draw the page
        var page = Render<Home>();

        // Assert: what must come out
        var options = page.FindAll("#item option");
        Assert.Equal(Enum.GetValues<Item>().Length, options.Count);
        var copperIngot = options.Single(option => option.GetAttribute("value") == "CopperIngot");
        Assert.Equal("Copper Ingot", copperIngot.TextContent.Trim());
    }
//End of Dropdown Items Test

//This test is used to test the page when it first opens (your choice: empty amount, no error).
    // The expected result is an empty amount box, no error text, and no output.
    [Fact]
    public void FirstOpen_EmptyAmountNoErrorNoOutput()
    {
        // Arrange and Act: draw the page
        var page = Render<Home>();

        // Assert: what must come out
        Assert.Equal("", page.Find("#rate").GetAttribute("value") ?? "");
        Assert.Empty(page.FindAll(".rate-error"));
        Assert.Empty(page.FindAll(".output"));
    }
//End of First Open Test

//This test is used to test a bad amount: 0, negative, letters, a decimal, or empty after typing.
    // The expected result is the error text and no output.
    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("abc")]
    [InlineData("2.5")]
    [InlineData("")]
    public void BadAmount_ShowsErrorAndHidesOutput(string amount)
    {
        // Arrange and Act: pick Iron Ingot and type the bad amount
        var page = RenderWith(Item.IronIngot, amount);

        // Assert: what must come out
        Assert.Equal(ErrorText, page.Find(".rate-error").TextContent.Trim());
        Assert.Empty(page.FindAll(".output"));
    }
//End of Bad Amount Test

//This test is used to test that the error goes away when the user fixes the amount (live update).
    // The expected result is no error and the output shows.
    [Fact]
    public void FixedAmount_RemovesErrorAndShowsOutput()
    {
        // Arrange: type a bad amount first
        var page = RenderWith(Item.IronIngot, "0");

        // Act: fix it
        page.Find("#rate").Input("120");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".rate-error"));
        Assert.Single(page.FindAll(".output"));
    }
//End of Fixed Amount Test

//This test is used to test the flow order for 130 Cables per minute: ore at the top, Cable at the bottom.
    // From Spec example 2: Copper Ore, Copper Ingot, Wire, Cable.
    // The expected result is 4 FlowSteps in that order, only the first IsFirst and only the last IsLast.
    [Fact]
    public void GoodAmount_ShowsFlowOreFirst()
    {
        // Arrange and Act: pick Cable and type 130
        var page = RenderWith(Item.Cable, "130");

        // Assert: what must come out
        var steps = page.FindComponents<FlowStep>();
        var items = steps.Select(step => step.Instance.Step.Item).ToList();
        Assert.Equal([Item.CopperOre, Item.CopperIngot, Item.Wire, Item.Cable], items);
        Assert.True(steps[0].Instance.IsFirst);
        Assert.False(steps[0].Instance.IsLast);
        Assert.False(steps[3].Instance.IsFirst);
        Assert.True(steps[3].Instance.IsLast);
    }
//End of Flow Order Test

//This test is used to test the item lines under the machines for 130 Cables per minute (issue #19).
    // From Spec example 2: Copper Ore, Copper Ingot, Wire, Cable. There is no header card on top.
    // The expected result is the .step-output lines in that order, top to bottom, and no .step-header.
    [Fact]
    public void GoodAmount_FlowShowsItemUnderMachines()
    {
        // Arrange and Act: pick Cable and type 130
        var page = RenderWith(Item.Cable, "130");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".step-header"));
        var lines = page.FindAll(".step-output").Select(line => line.TextContent).ToList();
        string[] expected = ["Copper Ore", "Copper Ingot", "Wire", "Cable"];
        Assert.Equal(expected.Length, lines.Count);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.Contains(expected[i], lines[i]);
        }
        Assert.Contains("130/min", lines[^1]);
    }
//End of Item Under Machines Test

//This test is used to test the machine totals for 130 Cables per minute.
    // From Spec example 2, with the wiki Wire recipe: "14 Constructor, 5 Smelters, 5 Miners".
    // The expected result is 3 totals with those numbers.
    [Fact]
    public void GoodAmount_ShowsMachineTotalsPerType()
    {
        // Arrange and Act: pick Cable and type 130
        var page = RenderWith(Item.Cable, "130");

        // Assert: what must come out
        var totals = page.FindAll(".machine-total").Select(total => total.TextContent).ToList();
        Assert.Equal(3, totals.Count);
        Assert.Contains(totals, total => total.Contains("14") && total.Contains("Constructor"));
        Assert.Contains(totals, total => total.Contains("5") && total.Contains("Smelter"));
        Assert.Contains(totals, total => total.Contains("5") && total.Contains("Miner"));
    }
//End of Machine Totals Test

//This test is used to test the raw ore for 130 Cables per minute.
    // From Spec example 2: 130 Copper Ore. The expected result is one .raw-ore with "Copper Ore" and "130/min".
    [Fact]
    public void GoodAmount_ShowsRawOre()
    {
        // Arrange and Act: pick Cable and type 130
        var page = RenderWith(Item.Cable, "130");

        // Assert: what must come out
        var rawOre = Assert.Single(page.FindAll(".raw-ore")).TextContent;
        Assert.Contains("Copper Ore", rawOre);
        Assert.Contains("130/min", rawOre);
    }
//End of Raw Ore Test

//This test is used to test a raw ore with decimals on a German computer, 25 Iron Plates per minute.
    // From Spec example 5: 37.5 Iron Ore. The expected result is "37.5/min" with a dot.
    [Fact]
    public void GoodAmount_RawOreUsesDot_OnAnyComputer()
    {
        // Arrange: pretend this computer is German (they write 37,5)
        var oldCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            // Act: pick Iron Plate and type 25
            var page = RenderWith(Item.IronPlate, "25");

            // Assert: what must come out
            Assert.Contains("37.5/min", page.Find(".raw-ore").TextContent);
        }
        finally
        {
            // Put the computer language back, so other tests are not changed
            CultureInfo.CurrentCulture = oldCulture;
        }
    }
//End of Raw Ore Dot Test

//This test is used to test that changing the item updates the output right away (live update).
    // From Spec example 1: 120 Iron Ingot has 2 steps. Example 2: 130 Cable has 4 steps.
    // The expected result is 4 steps first, then 2 steps after picking Iron Ingot.
    [Fact]
    public void ChangeItem_UpdatesOutputLive()
    {
        // Arrange: Cable 130 shows 4 steps
        var page = RenderWith(Item.Cable, "130");
        Assert.Equal(4, page.FindComponents<FlowStep>().Count);

        // Act: pick Iron Ingot and type 120
        page.Find("#item").Change(nameof(Item.IronIngot));
        page.Find("#rate").Input("120");

        // Assert: what must come out
        Assert.Equal(2, page.FindComponents<FlowStep>().Count);
    }
//End of Live Item Change Test

//This test is used to test that the page starts dark.
    // The expected result is the .app div has "theme-dark" and not "theme-light".
    [Fact]
    public void FirstOpen_IsDark()
    {
        // Arrange and Act: draw the page
        var page = Render<Home>();

        // Assert: what must come out
        var app = page.Find(".app");
        Assert.True(app.ClassList.Contains("theme-dark"));
        Assert.False(app.ClassList.Contains("theme-light"));
    }
//End of Starts Dark Test

//This test is used to test that clicking the toggle changes the page theme, and clicking again changes it back.
    // The expected result is "theme-light" after one click, "theme-dark" after two clicks.
    [Fact]
    public void ToggleClick_SwitchesPageTheme()
    {
        // Arrange: draw the page
        var page = Render<Home>();

        // Act and Assert: first click goes light
        page.Find(".theme-toggle").Click();
        Assert.True(page.Find(".app").ClassList.Contains("theme-light"));

        // Act and Assert: second click goes dark again
        page.Find(".theme-toggle").Click();
        Assert.True(page.Find(".app").ClassList.Contains("theme-dark"));
    }
//End of Toggle Theme Test
}
