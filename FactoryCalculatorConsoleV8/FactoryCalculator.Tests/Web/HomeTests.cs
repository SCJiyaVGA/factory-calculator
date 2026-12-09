// These tests were written by Claude as the "teammate", before the code exists.
// Jiya writes Home.razor (namespace FactoryCalculator.Web.Pages) to make them pass.
// What the page has:
//   .app                     the outside div, also with class "theme-dark" or "theme-light"
//   ThemeToggle              with @bind-IsDark, starts dark
//   <select id="item">       first <option value="">Please select an item</option> (outside the groups, picked at the start),
//                            then one <optgroup label="..."> per ItemGroups group,
//                            one <option value="(the item's Id)">Iron Ore</option> per item
//                            (value = the item's GUID id, text = DisplayName).
//                            Week 7 (#32): the value is the id, not the name (Spec: the id never changes).
//   <input id="rate">        @bind with @bind:event="oninput", starts empty
//   .rate-error              only when the user typed a bad amount (InputValidator.ParseAmount is null)
//                            text: "Please type a whole number above 0."
// Week 5 (page layout, Claude writes the layout):
//   .app-main                two parts, top to bottom:
//     .form-bar              the form in one row at the top: #item, #rate and .rate-error are inside it
//     .flow-panel            the production flow under the form bar
//   FlowBranch               the tree from FlowTree.Build, drawn with IsLast = true
//                            a machine with 2 inputs gets 2 .flow-box group boxes side by side
//   .output-summary          the totals, the last part of .output (under the flow)
//   .output                  only when the amount is good
//     FlowStep               one per step, ORE FIRST (FlowBranch draws the inputs on top)
//                            each step: machine cards, then the item at the bottom (.step-output), no .step-header
//     .machine-total         one per machine type from MachineTotals.ByType, like "10 Constructor"
//     .raw-ore               one per raw material, like "Copper Ore 130/min"
// Numbers use "0.##" with CultureInfo.InvariantCulture.
// Week 6 (#26, Claude writes the "Loading" layout, Jiya writes the logic):
//   @inject HttpClient       the page downloads "recipes.json" in OnInitializedAsync, then calls Parse
//   .loading                 only while the recipes are not there yet, text: "Loading recipes..."
//                            the form (#item, #rate) and the flow come only after the recipes are there
//   The tests give the page a fake server (FakeRecipeServer) and wait for #item (RenderLoaded).
// Week 6 (#24, Claude writes the layout, Jiya writes the text inside):
//   .step-container          the Container next to the machine that makes a by-product (in FlowStep)
//   .byproducts-card         a third card in .output-summary, only when there are by-products
//     .byproduct             one per by-product, the name and the rate with RateText, like "Heavy Oil Residue 25 m³/min"
//   .raw-ore                 a fluid is shown with m³, like "Crude Oil 75 m³/min"
// Week 6 (scroll box and sticky bar, Claude writes the layout and the JavaScript):
//   .flow-area               a box in .output with 2 parts, top to bottom:
//     .flow-scroll           the box around FlowBranch, it scrolls left/right (its own bar is hidden, app.css)
//     .flow-scrollbar        the sticky side scroll bar under the tree, it sticks to the bottom of the screen (app.css)
//       .flow-scrollbar-track  the inside of the bar, as wide as the tree (the JavaScript sets the width)
//   .output-summary comes right after .flow-area, outside it, so the totals never scroll sideways
//   wwwroot/js/flow-scroll.js  the page imports it one time, then calls link(.flow-area) after a render with a flow
// Week 7 (#33, Claude writes the layout, Jiya writes the logic in @code: GetPlan, OutputAmount, BeltWarning, ChangeQuality):
//   <select id="belt-level">   in .form-bar, one option per BeltLevel (value "Mk1"…"Mk6", text BeltText.Option), starts on Mk1
//   #parallel-flows            in .form-bar, a checkbox with role="switch", off at the start (= "One flow only")
//   .belt-warning              only when "One flow only" lowered the target: "Belt or pipe speed is not sufficient. One flow makes ..."
//                              (Week 8, belt and pipe split: "or pipe" is new, a pipe can be the slow line too)
//   .output-amount             the Output line: the Lower target when lowered, else the typed amount
//   .flow-list                 inside .flow-scroll, the flows side by side
//     .flow-tree               one per flow, each with its own FlowBranch (and its own quality dropdowns)
//       .flow-title            "Flow 1 of 2", only when there are 2 or more flows
//   .step-belt-load            in every .step-output (FlowStep), like "30 / 60"
//   The level and the switch stay when the item or the amount changes. Picks: every flow that is still there keeps them,
//   a new flow starts on Normal, a new item resets all flows (Spec.md).
// Week 8 (Parking lot: belt and pipe split, Claude writes the layout):
//   <label for="belt-level">   text "Belt level"
//   <select id="pipe-level">   in .form-bar after #belt-level, one option per PipeLevel (value "Mk1", "Mk2",
//                              text BeltText.Option), starts on Mk1, label "Pipe level"; it stays like the belt level
//
// Numbers: all from the Spec examples.
using System.Globalization;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using FactoryCalculator.Core.Display;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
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

    // Week 6 (#26): the page downloads recipes.json with its HttpClient.
    // Gives the page a fake server with the real recipes.json (see FakeRecipeServer.cs).
    private FakeRecipeServer UseFakeServer(bool doorOpen)
    {
        var server = new FakeRecipeServer(TestRecipes.Json(), doorOpen);
        Services.AddSingleton(server.Client());
        return server;
    }

    // Draws the page and waits until the recipes are loaded and the form is there.
    private IRenderedComponent<Home> RenderLoaded()
    {
        UseFakeServer(doorOpen: true);
        var page = Render<Home>();
        page.WaitForElement("#item");
        return page;
    }

    // Draws the page, picks an item and types an amount, like a user would.
    private IRenderedComponent<Home> RenderWith(Item item, string amount)
    {
        var page = RenderLoaded();
        page.Find("#item").Change(item.Id.ToString());
        page.Find("#rate").Input(amount);
        return page;
    }

    // Week 6 (#27): the web page starts every Miner on Normal, but the Spec examples 1 to 7 were done on Impure.
    // Picks Impure in every quality dropdown, so the tests of those examples keep their hand numbers.
    // FindAll again each time, because the page draws again after every pick.
    private static void PickImpureEverywhere(IRenderedComponent<Home> page)
    {
        int count = page.FindAll(".node-quality-select").Count;
        for (int i = 0; i < count; i++)
        {
            page.FindAll(".node-quality-select")[i].Change("Impure");
        }
    }

    // Week 7 (#33): the page starts on Mk.1 (60/min). The Spec examples 1 to 8 have no belt level, so their page tests
    // pick Mk.6 (1200/min) first: no line is over there, so the target is not lowered and their old numbers stay.
    private static void PickBeltLevel(IRenderedComponent<Home> page, BeltLevel level)
    {
        page.Find("#belt-level").Change(level.ToString());
    }

//This test is used to test the dropdown groups.
    // Week 5 (wiki recipes): Sulfur, Steel and MixedInput are new.
    // Week 6 (#24): Oil is new (Crude Oil and Plastic), after SAM.
    // Week 6 (two-output recipes): Water, Nitrogen, Bauxite and Uranium are new, after Steel.
    // Week 7 (#32): no empty "" group any more ("Please select an item" is its own option, see the next tests).
    // The expected result is 15 optgroups: Iron, Copper, Caterium, Limestone, Quartz, Coal, Sulfur, SAM, Oil, Steel,
    // Water, Nitrogen, Bauxite, Uranium, MixedInput.
    [Fact]
    public void Dropdown_HasFifteenGroupsInOrder()
    {
        // Arrange and Act: draw the page
        var page = RenderLoaded();

        // Assert: what must come out
        var labels = page.FindAll("#item optgroup").Select(group => group.GetAttribute("label")).ToList();
        Assert.Equal(["Iron", "Copper", "Caterium", "Limestone", "Quartz", "Coal", "Sulfur", "SAM", "Oil", "Steel", "Water", "Nitrogen", "Bauxite", "Uranium", "MixedInput"], labels);
    }
//End of Dropdown Groups Test

//This test is used to test that every item is in the dropdown with a nice name.
    // Week 7 (#32): plus the "Please select an item" option, and the value is the item's id.
    // The expected result is one option per item and one more, and Copper Ingot has its id as value and text "Copper Ingot".
    // Week 6 (#24): every item, also Heavy Oil Residue (the Refinery makes it, Plastic then goes into the Container).
    [Fact]
    public void Dropdown_HasEveryItemWithNiceName()
    {
        // Arrange and Act: draw the page
        var page = RenderLoaded();

        // Assert: what must come out
        var options = page.FindAll("#item option");
        Assert.Equal(TestItems.All.Count + 1, options.Count);
        Assert.Contains(options, option => option.GetAttribute("value") == TestItems.HeavyOilResidue.Id.ToString());
        var copperIngot = options.Single(option => option.GetAttribute("value") == TestItems.CopperIngot.Id.ToString());
        Assert.Equal("Copper Ingot", copperIngot.TextContent.Trim());
    }
//End of Dropdown Items Test

//This test is used to test the first option of the dropdown (new in week 7, #32: Item.None is gone).
    // The expected result is "Please select an item" with an empty value, as the first option,
    // directly in the select (not in a group), and picked when the page opens.
    [Fact]
    public void Dropdown_FirstOptionIsPleaseSelect()
    {
        // Arrange and Act: draw the page
        var page = RenderLoaded();

        // Assert: what must come out
        var first = page.FindAll("#item option")[0];
        Assert.Equal("", first.GetAttribute("value"));
        Assert.Equal("Please select an item", first.TextContent.Trim());
        Assert.Equal("SELECT", first.ParentElement!.TagName);
        Assert.Equal("", page.Find("#item").GetAttribute("value") ?? "");
    }
//End of Please Select Test

//This test is used to test going back to "Please select an item" after an item was picked (new in week 7, #32).
    // The expected result is no output: no item is picked any more, even with a good amount.
    [Fact]
    public void PleaseSelectAgain_HidesTheOutput()
    {
        // Arrange: 120 Iron Ingot shows the output
        var page = RenderWith(TestItems.IronIngot, "120");
        Assert.Single(page.FindAll(".output"));

        // Act: pick "Please select an item" again
        page.Find("#item").Change("");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".output"));
    }
//End of Please Select Again Test

//This test is used to test the page when it first opens (your choice: empty amount, no error).
    // The expected result is an empty amount box, no error text, and no output.
    [Fact]
    public void FirstOpen_EmptyAmountNoErrorNoOutput()
    {
        // Arrange and Act: draw the page
        var page = RenderLoaded();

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
        var page = RenderWith(TestItems.IronIngot, amount);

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
        var page = RenderWith(TestItems.IronIngot, "0");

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
        var page = RenderWith(TestItems.Cable, "130");

        // Assert: what must come out
        var steps = page.FindComponents<FlowStep>();
        var items = steps.Select(step => step.Instance.Step.Item).ToList();
        Assert.Equal([TestItems.CopperOre, TestItems.CopperIngot, TestItems.Wire, TestItems.Cable], items);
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
        var page = RenderWith(TestItems.Cable, "130");
        PickBeltLevel(page, BeltLevel.Mk6); // Week 7 (#33): Mk.6, so nothing is over and the Spec numbers stay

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
    // Week 6 (#27): Spec example 2 is on Impure, so the test picks Impure for the Miner first.
    // The expected result is 3 totals with those numbers.
    [Fact]
    public void GoodAmount_ShowsMachineTotalsPerType()
    {
        // Arrange and Act: pick Cable, type 130 and pick Impure for the Miner
        var page = RenderWith(TestItems.Cable, "130");
        PickBeltLevel(page, BeltLevel.Mk6); // Week 7 (#33): Mk.6, so nothing is over and the Spec numbers stay
        PickImpureEverywhere(page);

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
        var page = RenderWith(TestItems.Cable, "130");
        PickBeltLevel(page, BeltLevel.Mk6); // Week 7 (#33): Mk.6, so nothing is over and the Spec numbers stay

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
            var page = RenderWith(TestItems.IronPlate, "25");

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
        var page = RenderWith(TestItems.Cable, "130");
        Assert.Equal(4, page.FindComponents<FlowStep>().Count);

        // Act: pick Iron Ingot and type 120
        page.Find("#item").Change(TestItems.IronIngot.Id.ToString());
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
        var page = RenderLoaded();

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
        var page = RenderLoaded();

        // Act and Assert: first click goes light
        page.Find(".theme-toggle").Click();
        Assert.True(page.Find(".app").ClassList.Contains("theme-light"));

        // Act and Assert: second click goes dark again
        page.Find(".theme-toggle").Click();
        Assert.True(page.Find(".app").ClassList.Contains("theme-dark"));
    }
//End of Toggle Theme Test

//This test is used to test that the form is a bar at the top, above the flow (week 5 layout).
    // The expected result is .app-main with 2 parts: first .form-bar, then .flow-panel.
    [Fact]
    public void FormBar_IsAboveTheFlow()
    {
        // Arrange and Act: draw the page
        var page = RenderLoaded();

        // Assert: what must come out
        var parts = page.Find(".app-main").Children;
        Assert.Equal(2, parts.Length);
        Assert.True(parts[0].ClassList.Contains("form-bar"));
        Assert.True(parts[1].ClassList.Contains("flow-panel"));
    }
//End of Form Bar Position Test

//This test is used to test that the dropdown, the amount box and the error are all inside the form bar.
    // The expected result is #item, #rate and .rate-error found inside .form-bar.
    [Fact]
    public void FormBar_HoldsItemAmountAndError()
    {
        // Arrange and Act: pick Iron Ingot and type a bad amount
        var page = RenderWith(TestItems.IronIngot, "0");

        // Assert: what must come out
        Assert.Single(page.FindAll(".form-bar #item"));
        Assert.Single(page.FindAll(".form-bar #rate"));
        Assert.Single(page.FindAll(".form-bar .rate-error"));
    }
//End of Form Bar Fields Test

//This test is used to test that the totals are under the flow.
    // The expected result is .output-summary is the last part of .output.
    [Fact]
    public void GoodAmount_TotalsAreUnderTheFlow()
    {
        // Arrange and Act: pick Cable and type 130
        var page = RenderWith(TestItems.Cable, "130");

        // Assert: what must come out
        var lastPart = page.Find(".output").LastElementChild!;
        Assert.True(lastPart.ClassList.Contains("output-summary"));
    }
//End of Totals Under Flow Test

//This test is used to test that the whole flow tree is inside the scroll box, for 130 Cables per minute.
    // From Spec example 2: 4 steps. The expected result is one .flow-scroll in .output, with all 4 .step-output lines in it.
    [Fact]
    public void GoodAmount_FlowTreeIsInsideScrollBox()
    {
        // Arrange and Act: pick Cable and type 130
        var page = RenderWith(TestItems.Cable, "130");

        // Assert: what must come out
        Assert.Single(page.FindAll(".output .flow-scroll"));
        Assert.Equal(4, page.FindAll(".flow-scroll .step-output").Count);
        Assert.Equal(page.FindAll(".step-output").Count, page.FindAll(".flow-scroll .step-output").Count);
    }
//End of Scroll Box Tree Test

//This test is used to test that the totals are not in the scroll area, for 130 Cables per minute.
    // Sticky bar change: the element before the totals is now .flow-area (the tree box and the sticky bar).
    // The expected result is no .output-summary and no .machine-total inside .flow-area,
    // and .output-summary comes right after .flow-area.
    [Fact]
    public void GoodAmount_TotalsAreOutsideScrollBox()
    {
        // Arrange and Act: pick Cable and type 130
        var page = RenderWith(TestItems.Cable, "130");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".flow-area .output-summary"));
        Assert.Empty(page.FindAll(".flow-area .machine-total"));
        var areaBeforeTotals = page.Find(".output-summary").PreviousElementSibling;
        Assert.NotNull(areaBeforeTotals);
        Assert.True(areaBeforeTotals.ClassList.Contains("flow-area"));
    }
//End of Scroll Box Totals Test

//This test is used to test that the sticky bar is right under the tree, for 130 Cables per minute.
    // The expected result is .flow-area with 2 parts: first .flow-scroll, then .flow-scrollbar,
    // and the bar has one .flow-scrollbar-track inside.
    [Fact]
    public void GoodAmount_StickyBarIsUnderTheTree()
    {
        // Arrange and Act: pick Cable and type 130
        var page = RenderWith(TestItems.Cable, "130");

        // Assert: what must come out
        var parts = page.Find(".flow-area").Children;
        Assert.Equal(2, parts.Length);
        Assert.True(parts[0].ClassList.Contains("flow-scroll"));
        Assert.True(parts[1].ClassList.Contains("flow-scrollbar"));
        Assert.Single(parts[1].QuerySelectorAll(".flow-scrollbar-track"));
    }
//End of Sticky Bar Place Test

//This test is used to test that the page starts the sticky bar when there is a flow, for 130 Cables per minute.
    // The expected result is that link in flow-scroll.js is called, with the .flow-area element.
    [Fact]
    public void GoodAmount_StartsTheStickyBar()
    {
        // Arrange: a fake flow-scroll.js
        var module = JSInterop.SetupModule("./js/flow-scroll.js");
        module.SetupVoid("link", _ => true).SetVoidResult();

        // Act: pick Cable and type 130
        RenderWith(TestItems.Cable, "130");

        // Assert: what must come out
        var links = module.Invocations["link"];
        Assert.NotEmpty(links);
        Assert.IsType<ElementReference>(links[0].Arguments[0]);
    }
//End of Sticky Bar Start Test

//This test is used to test that the page does not start the sticky bar when there is no flow (first open).
    // The expected result is no call to link.
    [Fact]
    public void FirstOpen_DoesNotStartTheStickyBar()
    {
        // Arrange: a fake flow-scroll.js
        var module = JSInterop.SetupModule("./js/flow-scroll.js");
        module.SetupVoid("link", _ => true).SetVoidResult();

        // Act: draw the page, no item and no amount
        RenderLoaded();

        // Assert: what must come out
        Assert.Empty(module.Invocations["link"]);
    }
//End of No Flow No Sticky Bar Test

//This test is used to test that flow-scroll.js is loaded only one time, also when the user changes the amount.
    // Week 8 (#38, step 8c): the page also imports belt-lines.js now, so only the imports of flow-scroll.js are counted.
    // The expected result is one import of "./js/flow-scroll.js".
    [Fact]
    public void StickyBar_ImportsTheJavaScriptOnce()
    {
        // Arrange: a fake flow-scroll.js
        var module = JSInterop.SetupModule("./js/flow-scroll.js");
        module.SetupVoid("link", _ => true).SetVoidResult();

        // Act: pick Cable, type 130, then type 60
        var page = RenderWith(TestItems.Cable, "130");
        page.Find("#rate").Input("60");

        // Assert: what must come out
        Assert.Single(JSInterop.Invocations["import"], import => Equals(import.Arguments[0], "./js/flow-scroll.js"));
    }
//End of Import Once Test

//This test is used to test the two flows of 20 Rotors per minute (Spec example 3).
    // The expected result is 2 group boxes, "Iron Rod · 100/min" on the left and "Screw · 500/min" on the right,
    // and the Rotor as the last (highlighted) step under them.
    [Fact]
    public void Rotor20_ShowsTwoFlowsIntoTheAssembler()
    {
        // Arrange and Act: pick Rotor and type 20
        var page = RenderWith(TestItems.Rotor, "20");
        PickBeltLevel(page, BeltLevel.Mk6); // Week 7 (#33): Mk.6, so nothing is over and the Spec numbers stay

        // Assert: what must come out
        var labels = page.FindAll(".flow-box-label").Select(label => label.TextContent.Trim()).ToList();
        Assert.Equal(["Iron Rod · 100/min", "Screw · 500/min"], labels);
        var steps = page.FindComponents<FlowStep>();
        Assert.Equal(8, steps.Count);
        Assert.Equal(TestItems.Rotor, steps[^1].Instance.Step.Item);
        Assert.True(steps[^1].Instance.IsLast);
    }
//End of Rotor Two Flows Test

//This test is used to test the machine totals for 20 Rotors per minute.
    // From Spec example 3: "5 Assemblers, 29 Constructors, 9 Smelters, 9 Miners".
    // Week 6 (#27): Spec example 3 is on Impure, so the test picks Impure for both Miners first.
    // The expected result is 4 totals with those numbers.
    [Fact]
    public void Rotor20_ShowsMachineTotalsPerType()
    {
        // Arrange and Act: pick Rotor, type 20 and pick Impure for both Miners
        var page = RenderWith(TestItems.Rotor, "20");
        PickBeltLevel(page, BeltLevel.Mk6); // Week 7 (#33): Mk.6, so nothing is over and the Spec numbers stay
        PickImpureEverywhere(page);

        // Assert: what must come out
        var totals = page.FindAll(".machine-total").Select(total => total.TextContent).ToList();
        Assert.Equal(4, totals.Count);
        Assert.Contains(totals, total => total.Contains("5") && total.Contains("Assembler"));
        Assert.Contains(totals, total => total.Contains("29") && total.Contains("Constructor"));
        Assert.Contains(totals, total => total.Contains("9") && total.Contains("Smelter"));
        Assert.Contains(totals, total => total.Contains("9") && total.Contains("Miner"));
    }
//End of Rotor Totals Test

//This test is used to test the raw ore for 20 Rotors per minute: both flows add up into one line.
    // From Spec example 3: 225 Iron Ore. The expected result is one .raw-ore with "Iron Ore" and "225/min".
    [Fact]
    public void Rotor20_ShowsOneRawOreLine()
    {
        // Arrange and Act: pick Rotor and type 20
        var page = RenderWith(TestItems.Rotor, "20");
        PickBeltLevel(page, BeltLevel.Mk6); // Week 7 (#33): Mk.6, so nothing is over and the Spec numbers stay

        // Assert: what must come out
        var rawOre = Assert.Single(page.FindAll(".raw-ore")).TextContent;
        Assert.Contains("Iron Ore", rawOre);
        Assert.Contains("225/min", rawOre);
    }
//End of Rotor Raw Ore Test

//This test is used to test the page while recipes.json is still downloading (new in week 6, #26).
    // The door of the fake server stays closed, so the download never finishes in this test.
    // The expected result is "Loading recipes..." and no form yet.
    [Fact]
    public void Loading_ShowsLoadingTextFirst()
    {
        // Arrange: a fake server that waits
        UseFakeServer(doorOpen: false);

        // Act: draw the page
        var page = Render<Home>();

        // Assert: what must come out
        Assert.Equal("Loading recipes...", page.Find(".loading").TextContent.Trim());
        Assert.Empty(page.FindAll("#item"));
        Assert.Empty(page.FindAll("#rate"));
    }
//End of Loading Text Test

//This test is used to test the page when the download finishes (new in week 6, #26).
    // The expected result is that "Loading recipes..." goes away and the form comes.
    [Fact]
    public void Loading_ShowsFormWhenRecipesAreThere()
    {
        // Arrange: a fake server that waits, and the page
        var server = UseFakeServer(doorOpen: false);
        var page = Render<Home>();

        // Act: the download finishes
        server.OpenDoor();

        // Assert: what must come out (WaitForAssertion tries again until the page has drawn again)
        page.WaitForAssertion(() => Assert.Empty(page.FindAll(".loading")));
        Assert.Single(page.FindAll("#item"));
        Assert.Single(page.FindAll("#rate"));
    }
//End of Loading Done Test

//This test is used to test that the page asks the server for the right file (new in week 6, #26).
    // The expected result is one download of "/recipes.json".
    [Fact]
    public void Loading_DownloadsRecipesJsonOnce()
    {
        // Arrange: a fake server that answers at once
        var server = UseFakeServer(doorOpen: true);

        // Act: draw the page and wait for the form
        var page = Render<Home>();
        page.WaitForElement("#item");

        // Assert: what must come out
        Assert.Equal(["/recipes.json"], server.AskedPaths);
    }
//End of Loading File Test

//This test is used to test the Container in the flow for 50 Plastic per minute (Spec example 7, new in week 6, #24).
    // The expected result is one Container (next to the Refineries) with Heavy Oil Residue in it.
    [Fact]
    public void Plastic50_ShowsOneContainerWithHeavyOilResidue()
    {
        // Arrange and Act: pick Plastic and type 50
        var page = RenderWith(TestItems.Plastic, "50");

        // Assert: what must come out
        var container = Assert.Single(page.FindAll(".step-container"));
        Assert.Contains("Heavy Oil Residue", container.TextContent);
    }
//End of Plastic Container Test

//This test is used to test the By-products card for 50 Plastic per minute (Spec example 7, new in week 6, #24).
    // From Spec example 7: 25 m³ Heavy Oil Residue. The expected result is one .byproduct line in .byproducts-card.
    [Fact]
    public void Plastic50_ShowsByProductsCard()
    {
        // Arrange and Act: pick Plastic and type 50
        var page = RenderWith(TestItems.Plastic, "50");

        // Assert: what must come out
        var card = page.Find(".output-summary .byproducts-card");
        Assert.Contains("By-products", card.TextContent);
        var line = Assert.Single(page.FindAll(".byproduct")).TextContent;
        Assert.Contains("Heavy Oil Residue", line);
        Assert.Contains("25 m³/min", line);
    }
//End of Plastic By-products Card Test

//This test is used to test the raw material of 50 Plastic per minute: a fluid (Spec example 7, new in week 6, #24).
    // From Spec example 7: 75 m³ Crude Oil. The expected result is one .raw-ore line with "Crude Oil" and "75 m³/min".
    [Fact]
    public void Plastic50_RawOreIsCrudeOilInCubicMeters()
    {
        // Arrange and Act: pick Plastic and type 50
        var page = RenderWith(TestItems.Plastic, "50");

        // Assert: what must come out
        var rawOre = Assert.Single(page.FindAll(".raw-ore")).TextContent;
        Assert.Contains("Crude Oil", rawOre);
        Assert.Contains("75 m³/min", rawOre);
    }
//End of Plastic Raw Ore Test

//This test is used to test that an item without by-products shows no Container and no By-products card (new in week 6, #24).
    // From Spec example 2 (130 Cable). The expected result is the page like before week 6.
    [Fact]
    public void Cable130_HasNoContainerAndNoByProductsCard()
    {
        // Arrange and Act: pick Cable and type 130
        var page = RenderWith(TestItems.Cable, "130");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".step-container"));
        Assert.Empty(page.FindAll(".byproducts-card"));
    }
//End of No By-products Test

    // Week 6 (#27, tests by Claude, Jiya writes the logic in Home):
    //   .node-quality-select     the dropdown in FlowStep, one per step with a quality (Miner, Oil Extractor, Resource Well Extractor)
    //   ChangeQuality(QualityPick) in Home keeps the picks (step number → quality) and gives them to Calculate.
    //   A new item forgets the picks (all Impure again), a new amount keeps them (Spec.md).
    // Week 6 (#27, Jiya's choice 2026-11-27): on the web page a step with no pick is on Normal, not Impure.
    //   Home fills the picks: every step with a quality and no pick gets Normal. The Calculator keeps Impure (Spec.md).
    //   A new item forgets the picks, so all Miners are on Normal again.

//This test is used to test the dropdown of 60 Iron Ingot per minute before the user picks anything.
    // The expected result is one dropdown (only the Miner has a node), on Normal (the web page default).
    [Fact]
    public void Quality_IronIngot60_OneDropdownOnNormal()
    {
        // Arrange and Act: pick Iron Ingot and type 60
        var page = RenderWith(TestItems.IronIngot, "60");

        // Assert: what must come out
        var select = Assert.Single(page.FindAll(".node-quality-select"));
        Assert.Equal("Normal", select.GetAttribute("value"));
    }
//End of First Dropdown Test

//This test is used to test that no pick gives the numbers of hand example 8: 60 Iron Ingot with the Miner on Normal.
    // From Spec example 8: 2 Smelters and 1 Miner. The user picks nothing, so the Miner is on Normal by itself.
    // The expected result is the totals "2 Smelter" and "1 Miner", and 1 Miner card.
    [Fact]
    public void Quality_IronIngot60_NoPick_Shows1Miner()
    {
        // Arrange and Act: pick Iron Ingot and type 60, no quality pick
        var page = RenderWith(TestItems.IronIngot, "60");

        // Assert: what must come out
        var totals = page.FindAll(".machine-total").Select(total => total.TextContent.Trim()).ToList();
        Assert.Contains("2 Smelter", totals);
        Assert.Contains("1 Miner", totals);
        var minerStep = page.FindComponents<FlowStep>().Single(step => step.Instance.Step.Machine == Machine.Miner);
        Assert.Single(minerStep.FindComponents<MachineTileCard>());
    }
//End of No Pick Test

//This test is used to test hand example 8 on the page: 60 Iron Ingot per minute with the Miner on Normal.
    // From Spec example 8: 2 Smelters and 1 Miner.
    // The expected result is the totals "2 Smelter" and "1 Miner", and 1 Miner card.
    [Fact]
    public void Quality_IronIngot60_MinerOnNormal_Shows1Miner()
    {
        // Arrange: pick Iron Ingot and type 60
        var page = RenderWith(TestItems.IronIngot, "60");

        // Act: the user picks Normal for the Miner
        page.Find(".node-quality-select").Change("Normal");

        // Assert: what must come out
        var totals = page.FindAll(".machine-total").Select(total => total.TextContent.Trim()).ToList();
        Assert.Contains("2 Smelter", totals);
        Assert.Contains("1 Miner", totals);
        var minerStep = page.FindComponents<FlowStep>().Single(step => step.Instance.Step.Machine == Machine.Miner);
        Assert.Single(minerStep.FindComponents<MachineTileCard>());
        Assert.Equal("Normal", page.Find(".node-quality-select").GetAttribute("value"));
    }
//End of Hand Example 8 Page Test

//This test is used to test that a new amount keeps the pick (Spec.md).
    // Pure, not Normal: Normal is the default now, so only Pure shows that the pick was kept.
    // The expected result is the Miner is still on Pure after typing 120.
    [Fact]
    public void Quality_NewAmount_KeepsThePick()
    {
        // Arrange: 60 Iron Ingot with the Miner on Pure
        var page = RenderWith(TestItems.IronIngot, "60");
        page.Find(".node-quality-select").Change("Pure");

        // Act: the user types a new amount
        page.Find("#rate").Input("120");

        // Assert: what must come out
        Assert.Equal("Pure", page.Find(".node-quality-select").GetAttribute("value"));
    }
//End of New Amount Test

//This test is used to test that a new item forgets the picks (Spec.md).
    // Iron Ingot → Iron Plate → Iron Ingot again: the Miner must be back on Normal, the old pick is gone.
    // The expected result is Normal.
    [Fact]
    public void Quality_NewItem_ResetsToNormal()
    {
        // Arrange: 60 Iron Ingot with the Miner on Pure
        var page = RenderWith(TestItems.IronIngot, "60");
        page.Find(".node-quality-select").Change("Pure");

        // Act: the user picks another item, then Iron Ingot again
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());
        page.Find("#item").Change(TestItems.IronIngot.Id.ToString());

        // Assert: what must come out
        Assert.Equal("Normal", page.Find(".node-quality-select").GetAttribute("value"));
    }
//End of New Item Test

//This test is used to test that two Miners keep their own pick: 45 Steel Ingot (Iron Ore Miner and Coal Miner).
    // The expected result is 2 dropdowns, the Iron Ore Miner still on Normal (no pick), the Coal Miner on Pure.
    [Fact]
    public void Quality_SteelIngot_EachMinerKeepsItsOwnPick()
    {
        // Arrange: pick Steel Ingot and type 45
        var page = RenderWith(TestItems.SteelIngot, "45");
        Assert.Equal(2, page.FindAll(".node-quality-select").Count);

        // Act: the user picks Pure for the second Miner (Coal)
        page.FindAll(".node-quality-select")[1].Change("Pure");

        // Assert: what must come out
        var selects = page.FindAll(".node-quality-select");
        Assert.Equal("Normal", selects[0].GetAttribute("value"));
        Assert.Equal("Pure", selects[1].GetAttribute("value"));
    }
//End of Two Miners Page Test

    // Week 7 (#33, tests by Claude): the belt level, the "Parallel flows" switch and the flows (see the top of this file).
    // No hand numbers here: the exact numbers (hand examples 9 and 10, 4 Rotor on Mk.1) come later.
    // Mk.1 carries 60/min: 30 Iron Ingot fits on it, 120 Iron Ingot and 20 Rotor do not.

    // The quality dropdowns of one flow (flow 0 is flow 1). FindAll again after each pick, the page draws again.
    private static IReadOnlyList<AngleSharp.Dom.IElement> SelectsOfFlow(IRenderedComponent<Home> page, int flow) =>
        page.FindAll(".flow-tree")[flow].QuerySelectorAll(".node-quality-select").ToList();

//This test is used to test the belt level dropdown.
    // The expected result is 6 options Mk1 to Mk6 in order, the first text from Spec.md, and Mk1 picked at the start.
    [Fact]
    public void BeltLevel_SixLevelsInOrder_StartsOnMk1()
    {
        // Arrange and Act: open the page
        var page = RenderLoaded();

        // Assert: what must come out
        var select = page.Find("#belt-level");
        var values = select.QuerySelectorAll("option").Select(option => option.GetAttribute("value")).ToList();
        Assert.Equal(["Mk1", "Mk2", "Mk3", "Mk4", "Mk5", "Mk6"], values);
        Assert.Equal("Mk.1 · 60/min", select.QuerySelector("option")!.TextContent.Trim());
        Assert.Equal("Mk1", select.GetAttribute("value"));
    }
//End of Belt Level Dropdown Test

//This test is used to test the pipe level dropdown (Week 8, belt and pipe split).
    // The expected result is 2 options Mk1 and Mk2 in order, the first text from Spec.md, and Mk1 picked at the start.
    [Fact]
    public void PipeLevel_TwoLevelsInOrder_StartsOnMk1()
    {
        // Arrange and Act: open the page
        var page = RenderLoaded();

        // Assert: what must come out
        var select = page.Find("#pipe-level");
        var values = select.QuerySelectorAll("option").Select(option => option.GetAttribute("value")).ToList();
        Assert.Equal(["Mk1", "Mk2"], values);
        Assert.Equal("Mk.1 · 300 m³/min", select.QuerySelector("option")!.TextContent.Trim());
        Assert.Equal("Mk1", select.GetAttribute("value"));
    }
//End of Pipe Level Dropdown Test

//This test is used to test the labels of the two level dropdowns (Week 8, Spec.md).
    // The expected result is "Belt level" for #belt-level and "Pipe level" for #pipe-level.
    [Fact]
    public void LevelLabels_SayBeltLevelAndPipeLevel()
    {
        // Arrange and Act: open the page
        var page = RenderLoaded();

        // Assert: what must come out
        Assert.Equal("Belt level", page.Find("label[for='belt-level']").TextContent.Trim());
        Assert.Equal("Pipe level", page.Find("label[for='pipe-level']").TextContent.Trim());
    }
//End of Level Labels Test

//This test is used to test that the two levels and the switch are at the top of the page.
    // The expected result is #belt-level, #pipe-level and #parallel-flows are inside .form-bar.
    [Fact]
    public void FormBar_HoldsBothLevelsAndSwitch()
    {
        // Arrange and Act: open the page
        var page = RenderLoaded();

        // Assert: what must come out
        var formBar = page.Find(".form-bar");
        Assert.NotNull(formBar.QuerySelector("#belt-level"));
        Assert.NotNull(formBar.QuerySelector("#pipe-level"));
        Assert.NotNull(formBar.QuerySelector("#parallel-flows"));
    }
//End of Form Bar Levels Test

//This test is used to test the "Parallel flows" switch at the start.
    // The expected result is a checkbox with role="switch" that is not checked ("One flow only").
    [Fact]
    public void ParallelSwitch_IsASwitch_StartsOff()
    {
        // Arrange and Act: open the page
        var page = RenderLoaded();

        // Assert: what must come out
        var toggle = page.Find("#parallel-flows");
        Assert.Equal("checkbox", toggle.GetAttribute("type"));
        Assert.Equal("switch", toggle.GetAttribute("role"));
        Assert.False(toggle.HasAttribute("checked"));
    }
//End of Switch Start Test

//This test is used to test that a new item and a new amount keep both levels and the switch (Spec.md).
    // The expected result is still belt Mk3, still pipe Mk2 and still on.
    [Fact]
    public void LevelsAndSwitch_NewItemAndAmount_AreKept()
    {
        // Arrange: belt Mk.3, pipe Mk.2 and the switch on
        var page = RenderLoaded();
        page.Find("#belt-level").Change("Mk3");
        page.Find("#pipe-level").Change("Mk2");
        page.Find("#parallel-flows").Change(true);

        // Act: the user picks an item, types an amount, then picks another item
        page.Find("#item").Change(TestItems.IronIngot.Id.ToString());
        page.Find("#rate").Input("30");
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());

        // Assert: what must come out
        Assert.Equal("Mk3", page.Find("#belt-level").GetAttribute("value"));
        Assert.Equal("Mk2", page.Find("#pipe-level").GetAttribute("value"));
        Assert.True(page.Find("#parallel-flows").HasAttribute("checked"));
    }
//End of Keep Level Test

//This test is used to test the belt load of the final item: 30 Iron Ingot on Mk.1.
    // The expected result is "30 / 60" in the final step output.
    [Fact]
    public void GoodAmount_FinalStepShowsBeltLoad()
    {
        // Arrange and Act: pick Iron Ingot and type 30 (the page starts on Mk.1)
        var page = RenderWith(TestItems.IronIngot, "30");

        // Assert: what must come out
        Assert.Equal("30 / 60", page.Find(".step-output--final .step-belt-load").TextContent.Trim());
    }
//End of Final Belt Load Test

//This test is used to test that the pipe dropdown changes the pipe speed of a fluid (Week 8, belt and pipe split).
    // 30 m³ Crude Oil per minute, the belt stays on Mk.1, the user picks pipe Mk.2 (600 m³/min).
    // The expected result is "30 / 600 m³" in the final step output.
    [Fact]
    public void PipeLevel_Mk2_FluidLoadShowsPipeMk2Speed()
    {
        // Arrange: pick Crude Oil and type 30 (the page starts on belt Mk.1 and pipe Mk.1)
        var page = RenderWith(TestItems.CrudeOil, "30");

        // Act: the user picks pipe Mk.2
        page.Find("#pipe-level").Change("Mk2");

        // Assert: what must come out
        Assert.Equal("30 / 600 m³", page.Find(".step-output--final .step-belt-load").TextContent.Trim());
    }
//End of Pipe Level Load Test

//This test is used to test that the belt dropdown does not change the pipe speed (Week 8, belt and pipe split).
    // 30 m³ Crude Oil per minute, the pipe stays on Mk.1, the user picks belt Mk.6.
    // The expected result is still "30 / 300 m³" (before Week 8, belt Mk.6 gave pipe Mk.2 and 600).
    [Fact]
    public void BeltLevel_Mk6_FluidLoadStaysOnPipeMk1()
    {
        // Arrange: pick Crude Oil and type 30 (the page starts on belt Mk.1 and pipe Mk.1)
        var page = RenderWith(TestItems.CrudeOil, "30");

        // Act: the user picks belt Mk.6
        PickBeltLevel(page, BeltLevel.Mk6);

        // Assert: what must come out
        Assert.Equal("30 / 300 m³", page.Find(".step-output--final .step-belt-load").TextContent.Trim());
    }
//End of Belt Level Fluid Load Test

//This test is used to test "One flow only" when nothing is over: 30 Iron Ingot on Mk.1.
    // The expected result is no warning, one tree with no title, and the Output line shows the typed 30.
    [Fact]
    public void OneFlow_NothingOver_NoWarningAndOneTree()
    {
        // Arrange and Act: pick Iron Ingot and type 30
        var page = RenderWith(TestItems.IronIngot, "30");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".belt-warning"));
        Assert.Single(page.FindAll(".flow-tree"));
        Assert.Empty(page.FindAll(".flow-title"));
        Assert.Equal("30 Iron Ingot per minute", page.Find(".output-amount").TextContent.Trim());
    }
//End of One Flow Nothing Over Test

//This test is used to test "One flow only" when a line is over: 20 Rotor on Mk.1 (Spec.md, the warning).
    // The expected result is the warning text with the item and the typed 20, one tree,
    // and the Output line does not show 20 any more (it shows the Lower target).
    [Fact]
    public void OneFlow_Rotor20Mk1_ShowsTheWarning()
    {
        // Arrange and Act: pick Rotor and type 20
        var page = RenderWith(TestItems.Rotor, "20");

        // Assert: what must come out
        var warning = page.Find(".belt-warning").TextContent.Trim();
        Assert.StartsWith("Belt or pipe speed is not sufficient. One flow makes ", warning);
        Assert.EndsWith(" Rotor per minute instead of 20.", warning);
        Assert.Single(page.FindAll(".flow-tree"));
        Assert.DoesNotContain("20 Rotor", page.Find(".output-amount").TextContent);
    }
//End of One Flow Warning Test

//This test is used to test "Parallel flows" when a line is over: 20 Rotor on Mk.1.
    // The expected result is more than one tree, side by side in .flow-list inside the scroll box, each with a title,
    // no warning, and the Output line shows the whole 20 (all flows together make it).
    [Fact]
    public void Parallel_Rotor20Mk1_TreesSideBySide()
    {
        // Arrange: pick Rotor and type 20
        var page = RenderWith(TestItems.Rotor, "20");

        // Act: the user switches on "Parallel flows"
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        var trees = page.FindAll(".flow-scroll .flow-list .flow-tree");
        Assert.True(trees.Count > 1, $"{trees.Count} trees");
        Assert.Equal(trees.Count, page.FindAll(".flow-title").Count);
        Assert.Equal($"Flow 1 of {trees.Count}", page.Find(".flow-title").TextContent.Trim());
        Assert.Empty(page.FindAll(".belt-warning"));
        Assert.Equal("20 Rotor per minute", page.Find(".output-amount").TextContent.Trim());
    }
//End of Parallel Trees Test

//This test is used to test that the total cards add all flows together: 120 Iron Ingot on Mk.1, switch on.
    // Week 8 (#38): the Miners are not in the flows any more but on the main belts (Spec.md, Manifold), so the
    // Miner total is the Miners of all main belt cards (.belt-miner), and the Smelters are the Smelters of all flows.
    // The expected result is the Smelter total and the Miner total of the page match the flows and the main belts.
    [Fact]
    public void Parallel_IronIngot120Mk1_TotalsAddAllFlows()
    {
        // Arrange: pick Iron Ingot and type 120
        var page = RenderWith(TestItems.IronIngot, "120");

        // Act: the user switches on "Parallel flows"
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        var steps = page.FindComponents<FlowStep>().Select(step => step.Instance.Step).ToList();
        var totals = page.FindAll(".machine-total").Select(total => total.TextContent.Trim()).ToList();
        Assert.Contains($"{steps.Where(step => step.Machine == Machine.Smelter).Sum(step => step.MachineCount)} Smelter", totals);
        Assert.Contains($"{page.FindAll(".belt-miner").Count} Miner", totals);
    }
//End of Parallel Totals Page Test

//This test is used to test that every flow has its own quality dropdown: 120 Plastic on Mk.1, switch on.
    // Week 8 (#38): the Miners of the flows are on main belts now, so the dropdowns that stay in the flows are the
    // Oil Extractor and the Resource Well Extractor (fluids do not change). 120 Plastic on Mk.1 is 2 flows (the Plastic
    // line, 120 is over 60), each with its own Oil Extractor dropdown. It was 120 Iron Ingot before the manifold.
    // The expected result is every flow starts on Normal, and a pick in flow 1 does not change flow 2.
    [Fact]
    public void Parallel_Plastic120Mk1_EachFlowHasItsOwnPick()
    {
        // Arrange: 120 Plastic, switch on
        var page = RenderWith(TestItems.Plastic, "120");
        page.Find("#parallel-flows").Change(true);
        Assert.True(page.FindAll(".flow-tree").Count > 1);
        Assert.All(page.FindAll(".node-quality-select"), select => Assert.Equal("Normal", select.GetAttribute("value")));

        // Act: the user picks Pure for the Oil Extractor of flow 1
        SelectsOfFlow(page, 0)[0].Change("Pure");

        // Assert: what must come out
        Assert.Equal("Pure", SelectsOfFlow(page, 0)[0].GetAttribute("value"));
        Assert.Equal("Normal", SelectsOfFlow(page, 1)[0].GetAttribute("value"));
    }
//End of Own Pick Page Test

//This test is used to test "keep what still fits": a flow that is still there keeps its pick (Spec.md).
    // 120 Plastic on Mk.1 needs more than one flow, on Mk.6 one flow is enough.
    // Week 8 (#38): Plastic (an Oil Extractor in every flow), because the Miners of the flows are on main belts now.
    // The expected result is flow 1 is still on Pure on Mk.6.
    [Fact]
    public void Parallel_FewerFlows_Flow1KeepsItsPick()
    {
        // Arrange: 120 Plastic, switch on, Pure for the Oil Extractor of flow 1
        var page = RenderWith(TestItems.Plastic, "120");
        page.Find("#parallel-flows").Change(true);
        SelectsOfFlow(page, 0)[0].Change("Pure");

        // Act: the user picks Mk.6
        page.Find("#belt-level").Change("Mk6");

        // Assert: what must come out
        Assert.Single(page.FindAll(".flow-tree"));
        Assert.Equal("Pure", page.Find(".node-quality-select").GetAttribute("value"));
    }
//End of Fewer Flows Test

//This test is used to test "keep what still fits": a flow that was gone and comes back starts on Normal (Spec.md).
    // Week 8 (#38): Plastic (an Oil Extractor in every flow), because the Miners of the flows are on main belts now.
    // The expected result is flow 2 is on Normal again after Mk.6 and back to Mk.1, flow 1 keeps Pure.
    [Fact]
    public void Parallel_FlowComesBack_StartsOnNormal()
    {
        // Arrange: 120 Plastic, switch on, Pure for the Oil Extractors of flow 1 and flow 2
        var page = RenderWith(TestItems.Plastic, "120");
        page.Find("#parallel-flows").Change(true);
        SelectsOfFlow(page, 0)[0].Change("Pure");
        SelectsOfFlow(page, 1)[0].Change("Pure");

        // Act: the user picks Mk.6 (one flow), then Mk.1 again
        page.Find("#belt-level").Change("Mk6");
        page.Find("#belt-level").Change("Mk1");

        // Assert: what must come out
        Assert.Equal("Pure", SelectsOfFlow(page, 0)[0].GetAttribute("value"));
        Assert.Equal("Normal", SelectsOfFlow(page, 1)[0].GetAttribute("value"));
    }
//End of Flow Comes Back Test

//This test is used to test that a new item resets the picks of all flows (Spec.md).
    // Week 8 (#38): Plastic (an Oil Extractor in every flow), because the Miners of the flows are on main belts now.
    // The expected result is every dropdown of every flow is on Normal again.
    [Fact]
    public void Parallel_NewItem_ResetsAllFlows()
    {
        // Arrange: 120 Plastic, switch on, Pure for the Oil Extractors of flow 1 and flow 2
        var page = RenderWith(TestItems.Plastic, "120");
        page.Find("#parallel-flows").Change(true);
        SelectsOfFlow(page, 0)[0].Change("Pure");
        SelectsOfFlow(page, 1)[0].Change("Pure");

        // Act: the user picks another item, then Plastic again
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());
        page.Find("#item").Change(TestItems.Plastic.Id.ToString());

        // Assert: what must come out
        Assert.Equal(2, page.FindAll(".node-quality-select").Count);
        Assert.All(page.FindAll(".node-quality-select"), select => Assert.Equal("Normal", select.GetAttribute("value")));
    }
//End of New Item All Flows Test

    // Week 7 (#33): hand examples 9 and 10 on the page, 4 Rotor per minute on Mk.1 (the start level).
    // The hand examples are on Impure, so the tests pick Impure for every Miner first.

    // The machine totals on the page, like "4 Constructor".
    private static List<string> MachineTotalTexts(IRenderedComponent<Home> page) =>
        page.FindAll(".machine-total").Select(total => total.TextContent.Trim()).ToList();

//This test is used to test hand example 9 on the page: 4 Rotor per minute on Mk.1, One flow only.
    // From Spec example 9: Lower target 2.4 Rotor, 1 Assembler, 4 Constructors, 2 Smelters, 2 Miners, 27 Iron Ore,
    // and the Screw line is full: 60 / 60.
    // The expected result is the warning, "2.4 Rotor per minute", those totals, "27/min" Iron Ore and the Screw belt load.
    [Fact]
    public void Rotor4Mk1_OneFlow_HandExample9()
    {
        // Arrange and Act: pick Rotor, type 4 and pick Impure for every Miner
        var page = RenderWith(TestItems.Rotor, "4");
        PickImpureEverywhere(page);

        // Assert: what must come out
        Assert.Equal("Belt or pipe speed is not sufficient. One flow makes 2.4 Rotor per minute instead of 4.", page.Find(".belt-warning").TextContent.Trim());
        Assert.Equal("2.4 Rotor per minute", page.Find(".output-amount").TextContent.Trim());
        Assert.Equal(["1 Assembler", "2 Miner", "2 Smelter", "4 Constructor"], MachineTotalTexts(page).Order());
        var rawOre = Assert.Single(page.FindAll(".raw-ore")).TextContent;
        Assert.Contains("Iron Ore", rawOre);
        Assert.Contains("27/min", rawOre);
        var screwLine = page.FindAll(".step-output").Single(line => line.QuerySelector(".step-item")!.TextContent.Trim() == "Screw");
        Assert.Equal("60 / 60", screwLine.QuerySelector(".step-belt-load")!.TextContent.Trim());
    }
//End of Hand Example 9 Page Test

//This test is used to test hand example 10 on the page: 4 Rotor per minute on Mk.1, Parallel flows.
    // From Spec example 10: 2 flows of 2 Rotor, 2 Assemblers, 8 Constructors, 4 Smelters, 45 Iron Ore.
    // Week 8 (#38): example 10 is from before the manifold. Now the 4 Iron Ore inputs share 1 main belt (load 45),
    // and its Miners start on Normal: 60 is at least 45, so 1 Miner, not 4 (see FlowPlannerTests, same name).
    // The Impure picks below only reach dropdowns in the flows (.node-quality-select). With the manifold a fed Miner
    // step has no dropdown, so they pick nothing here; the main belt Miners have their own dropdowns (.belt-miner-quality).
    // The expected result is 2 trees ("Flow 1 of 2"), no warning, "4 Rotor per minute", those totals and "45/min" Iron Ore.
    [Fact]
    public void Rotor4Mk1_Parallel_HandExample10()
    {
        // Arrange: pick Rotor and type 4
        var page = RenderWith(TestItems.Rotor, "4");

        // Act: the user switches on "Parallel flows", then picks Impure for every Miner of every flow
        page.Find("#parallel-flows").Change(true);
        PickImpureEverywhere(page);

        // Assert: what must come out
        Assert.Equal(2, page.FindAll(".flow-tree").Count);
        Assert.Equal("Flow 1 of 2", page.Find(".flow-title").TextContent.Trim());
        Assert.Empty(page.FindAll(".belt-warning"));
        Assert.Equal("4 Rotor per minute", page.Find(".output-amount").TextContent.Trim());
        Assert.Equal(["1 Miner", "2 Assembler", "4 Smelter", "8 Constructor"], MachineTotalTexts(page).Order());
        var rawOre = Assert.Single(page.FindAll(".raw-ore")).TextContent;
        Assert.Contains("Iron Ore", rawOre);
        Assert.Contains("45/min", rawOre);
    }
//End of Hand Example 10 Page Test

    // Week 8 (#38, tests by Claude, Claude writes the layout, Jiya writes the logic in @code: GetPlan (the Miner picks),
    // ChangeMinerQuality, FromBeltText and ResetQuality). Spec.md (Web Page, Manifold):
    //   .main-belts      a row above the flows (before .flow-area), one MainBeltCard per main belt, only with main belts
    //   .from-belt       in a flow, a Miner step that a main belt feeds shows "From Iron Ore main belt 1 · Splitter 1 · 12.5/min"
    //   A new Miner on a main belt starts on Normal. A Miner that is still there keeps its pick when the amount or the
    //   belt level changes. A Miner or a main belt that was gone and comes back starts on Normal. A new item resets all.
    // The tests marked "(step 6b)" are red until Jiya's page logic is there.
    // Numbers: hand example 13 (Jiya's), and 120 Iron Ingot on Mk.1 (2 Iron Ore main belts of 60, see ManifoldTests).

    // The node dropdowns of the Miners of one main belt card (card 0 is the first). FindAll again after each pick.
    private static IReadOnlyList<AngleSharp.Dom.IElement> BeltMinerSelects(IRenderedComponent<Home> page, int card) =>
        page.FindAll(".main-belt-card")[card].QuerySelectorAll(".belt-miner-quality").ToList();

    // The text of one element with all spaces and line breaks squeezed to one space.
    private static string Squeeze(string text) => string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

//This test is used to test that "One flow only" has no main belts: 100 Screw on Mk.1, switch off.
    // The expected result is no .main-belts row and no main belt card.
    [Fact]
    public void MainBelts_OneFlowOnly_NoMainBelts()
    {
        // Arrange and Act: pick Screw and type 100, the switch stays off
        var page = RenderWith(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".main-belts"));
        Assert.Empty(page.FindAll(".main-belt-card"));
    }
//End of One Flow No Main Belts Page Test

//This test is used to test hand example 13 on the page: 100 Screw per minute on Mk.1, Parallel flows.
    // From Spec example 13: 2 flows of 50 Screw, Iron Ore main belt 1 with load 25 / 60 and 1 Normal Miner,
    // Splitter 1 → flow 1 · 12.5/min, End of belt → flow 2 · 12.5/min.
    // All 2 flows: 6 Constructors, 2 Smelters, 1 Miner and 25 Iron Ore.
    [Fact]
    public void MainBelts_Screw100Mk1_HandExample13()
    {
        // Arrange: pick Screw and type 100
        var page = RenderWith(TestItems.Screw, "100");

        // Act: the user switches on "Parallel flows"
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        Assert.Equal(2, page.FindAll(".flow-tree").Count);
        var card = Assert.Single(page.FindAll(".main-belt-card"));
        Assert.Equal("Iron Ore main belt 1", card.QuerySelector(".main-belt-name")!.TextContent.Trim());
        Assert.Equal("25 / 60", card.QuerySelector(".main-belt-load")!.TextContent.Trim());
        var minerSelect = Assert.Single(BeltMinerSelects(page, 0));
        Assert.Equal("Normal", minerSelect.GetAttribute("value"));
        var splitters = card.QuerySelectorAll(".splitter").Select(line => Squeeze(line.TextContent)).ToList();
        Assert.Equal(["Splitter 1 → Flow 1 · 12.5/min", "End of belt → Flow 2 · 12.5/min"], splitters);
        Assert.Equal(["1 Miner", "2 Smelter", "6 Constructor"], MachineTotalTexts(page).Order());
        var rawOre = Assert.Single(page.FindAll(".raw-ore")).TextContent;
        Assert.Contains("Iron Ore", rawOre);
        Assert.Contains("25/min", rawOre);
    }
//End of Hand Example 13 Page Test

//This test is used to test where the main belts are: above the flows, in the same scroll box (step 8, belt lines).
    // Spec.md: the main belts, their lines and the flows are in the same scroll box, so they move together.
    // The expected result is .flow-content in .flow-scroll with 4 parts in order: the main belts, the lanes,
    // the line layer (an <svg>) and the flows.
    [Fact]
    public void MainBelts_AreAboveTheFlowsInTheScrollBox()
    {
        // Arrange: 100 Screw
        var page = RenderWith(TestItems.Screw, "100");

        // Act: the user switches on "Parallel flows"
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        var parts = page.Find(".flow-scroll > .flow-content").Children.Select(part => part.GetAttribute("class")).ToList();
        Assert.Equal(["main-belts", "belt-lanes", "belt-lines", "flow-list"], parts);
        Assert.Equal("svg", page.Find(".belt-lines").LocalName);
    }
//End of Main Belts Place Test

    // Week 8 (#38, step 8, tests by Claude, Claude writes the layout and belt-lines.js): Spec.md (Web Page, belt lines)
    //   .flow-content      in .flow-scroll: .main-belts, .belt-lanes, the <svg class="belt-lines"> and .flow-list
    //   .belt-lanes        one lane per main belt: style "--lanes: N"
    //   data-from          on every .splitter of a card and on every .from-belt box in a flow, the same text for one input:
    //                      belt-lines.js draws a line between the two (the drawing itself is checked in the browser)

//This test is used to test the lanes: one lane per main belt.
    // 100 Screw on Mk.1 has 1 main belt (hand example 13), 120 Iron Ingot on Mk.1 has 2 (see ManifoldTests).
    // The expected result is "--lanes: 1" and "--lanes: 2".
    [Theory]
    [InlineData(nameof(TestItems.Screw), "100", 1)]
    [InlineData(nameof(TestItems.IronIngot), "120", 2)]
    public void BeltLanes_OneLanePerMainBelt(string itemName, string amount, int lanes)
    {
        // Arrange: pick the item and type the amount
        var page = RenderWith(TestItems.Get(itemName), amount);

        // Act: the user switches on "Parallel flows"
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        Assert.Equal(lanes, page.FindAll(".main-belt-card").Count);
        Assert.Equal($"--lanes: {lanes}", page.Find(".belt-lanes").GetAttribute("style"));
    }
//End of Lanes Test

//This test is used to test that every splitter of every card has exactly one "From ..." box in the flows, and back.
    // 4 Rotor: 1 belt with 4 inputs, 2 in each flow. 120 Iron Ingot: 2 belts. 90 Steel Ingot: 2 flows of 45, so
    // 2 Iron Ore belts and 2 Coal belts (45 + 45 is more than 60). belt-lines.js needs every pair to draw a line.
    // The expected result is: the same number of splitters and boxes, and every data-from is on exactly one box.
    [Theory]
    [InlineData(nameof(TestItems.Rotor), "4", 4)]
    [InlineData(nameof(TestItems.IronIngot), "120", 2)]
    [InlineData(nameof(TestItems.SteelIngot), "90", 4)]
    public void BeltLines_EverySplitterHasExactlyOneBox(string itemName, string amount, int inputs)
    {
        // Arrange: pick the item and type the amount
        var page = RenderWith(TestItems.Get(itemName), amount);

        // Act: the user switches on "Parallel flows"
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        var splitters = page.FindAll(".main-belt-card .splitter").Select(line => line.GetAttribute("data-from")).ToList();
        var boxes = page.FindAll(".flow-tree .from-belt").Select(box => box.GetAttribute("data-from")).ToList();
        Assert.Equal(inputs, splitters.Count);
        Assert.Equal(inputs, boxes.Count);
        Assert.All(splitters, tag => Assert.Single(boxes, box => box == tag));
    }
//End of Splitter Box Pairs Test

//This test is used to test that "One flow only" has no lanes and no line layer.
    // The expected result is no .belt-lanes and no .belt-lines, and the flows are still in .flow-content.
    [Fact]
    public void BeltLines_OneFlowOnly_NoLanesAndNoLayer()
    {
        // Arrange and Act: 100 Screw, the switch stays off
        var page = RenderWith(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".belt-lanes"));
        Assert.Empty(page.FindAll(".belt-lines"));
        Assert.Single(page.FindAll(".flow-scroll > .flow-content > .flow-list"));
    }
//End of One Flow No Lines Test

    // Week 8 (#38, step 8c): wwwroot/js/belt-lines.js draws the lines. The page imports it one time and calls
    // draw(.flow-area) after every render that has a flow, like flow-scroll.js. The drawing itself is checked in the browser.

//This test is used to test that the page asks belt-lines.js to draw when there is a flow: hand example 13.
    // The expected result is that draw is called, with the .flow-area element.
    [Fact]
    public void BeltLines_FlowWithMainBelts_CallsDraw()
    {
        // Arrange: a fake belt-lines.js
        var module = JSInterop.SetupModule("./js/belt-lines.js");
        module.SetupVoid("draw", _ => true).SetVoidResult();

        // Act: 100 Screw, switch on
        var page = RenderWith(TestItems.Screw, "100");
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        var draws = module.Invocations["draw"];
        Assert.NotEmpty(draws);
        Assert.IsType<ElementReference>(draws[^1].Arguments[0]);
    }
//End of Belt Lines Draw Test

//This test is used to test that the page does not ask for a drawing when there is no flow (first open).
    // The expected result is no call to draw.
    [Fact]
    public void BeltLines_FirstOpen_DoesNotDraw()
    {
        // Arrange: a fake belt-lines.js
        var module = JSInterop.SetupModule("./js/belt-lines.js");
        module.SetupVoid("draw", _ => true).SetVoidResult();

        // Act: draw the page, no item and no amount
        RenderLoaded();

        // Assert: what must come out
        Assert.Empty(module.Invocations["draw"]);
    }
//End of No Flow No Draw Test

//This test is used to test that belt-lines.js is loaded only one time, also when the user picks a Miner quality.
    // The expected result is one import of "./js/belt-lines.js", and draw again after the pick.
    [Fact]
    public void BeltLines_ImportsTheJavaScriptOnce()
    {
        // Arrange: a fake belt-lines.js, 100 Screw, switch on
        var module = JSInterop.SetupModule("./js/belt-lines.js");
        module.SetupVoid("draw", _ => true).SetVoidResult();
        var page = RenderWith(TestItems.Screw, "100");
        page.Find("#parallel-flows").Change(true);
        var drawsBefore = module.Invocations["draw"].Count;

        // Act: the user picks Pure for the Miner of the main belt
        BeltMinerSelects(page, 0)[0].Change("Pure");

        // Assert: what must come out
        Assert.Single(JSInterop.Invocations["import"], import => Equals(import.Arguments[0], "./js/belt-lines.js"));
        Assert.True(module.Invocations["draw"].Count > drawsBefore, "no new drawing after the pick");
    }
//End of Belt Lines Import Once Test

//This test is used to test that fluids have no main belt: 120 Plastic on Mk.1, switch on (Oil Extractors only).
    // The expected result is no .main-belts row.
    [Fact]
    public void MainBelts_Plastic120Mk1_NoMainBelt()
    {
        // Arrange: 120 Plastic
        var page = RenderWith(TestItems.Plastic, "120");

        // Act: the user switches on "Parallel flows"
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        Assert.True(page.FindAll(".flow-tree").Count > 1);
        Assert.Empty(page.FindAll(".main-belts"));
    }
//End of Fluids No Main Belt Page Test

//This test is used to test the "From ... main belt" box in every flow of hand example 13 (step 6b, FromBeltText).
    // From Spec example 13: flow 1 takes Splitter 1, flow 2 takes the end of the belt, 12.5 Iron Ore each.
    // The expected result is one box per flow, and no Miner dropdown in the flows (the Miner is on the main belt).
    [Fact]
    public void FromBelt_HandExample13_EveryFlowShowsItsBox()
    {
        // Arrange: 100 Screw
        var page = RenderWith(TestItems.Screw, "100");

        // Act: the user switches on "Parallel flows"
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        var trees = page.FindAll(".flow-tree");
        Assert.Equal("From Iron Ore main belt 1 · Splitter 1 · 12.5/min", Squeeze(trees[0].QuerySelector(".from-belt")!.TextContent));
        Assert.Equal("From Iron Ore main belt 1 · End of belt · 12.5/min", Squeeze(trees[1].QuerySelector(".from-belt")!.TextContent));
        Assert.Empty(page.FindAll(".flow-tree .node-quality-select"));
    }
//End of From Belt Page Test

//This test is used to test that "One flow only" has no boxes: the Miner step looks like before.
    // The expected result is no .from-belt, and the Miner dropdown is in the flow.
    [Fact]
    public void FromBelt_OneFlowOnly_NoBoxes()
    {
        // Arrange and Act: 100 Screw, the switch stays off
        var page = RenderWith(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".from-belt"));
        Assert.Single(page.FindAll(".flow-tree .node-quality-select"));
    }
//End of One Flow No Boxes Page Test

//This test is used to test a pick on a main belt Miner (step 6b, ChangeMinerQuality and GetPlan).
    // Hand example 13: the user picks Pure for the only Miner. Pure on Mk.1 makes 60 (the cap), 60 is at least 25.
    // The expected result is the dropdown stays on Pure, and there is still 1 Miner.
    [Fact]
    public void MainBelt_PickPure_StaysPure()
    {
        // Arrange: 100 Screw, switch on
        var page = RenderWith(TestItems.Screw, "100");
        page.Find("#parallel-flows").Change(true);

        // Act: the user picks Pure for Miner 1 of Iron Ore main belt 1
        BeltMinerSelects(page, 0)[0].Change("Pure");

        // Assert: what must come out
        Assert.Equal("Pure", Assert.Single(BeltMinerSelects(page, 0)).GetAttribute("value"));
        Assert.Contains("1 Miner", MachineTotalTexts(page));
    }
//End of Belt Pick Pure Test

//This test is used to test that a weaker pick adds a Miner on Normal (step 6b): 120 Iron Ingot on Mk.1, switch on.
    // 2 Iron Ore main belts of 60 (see ManifoldTests). The user picks Impure for Miner 1 of main belt 1:
    // Impure 30 is less than 60, so a Normal Miner is added: 30 + 60 = 90 is at least 60.
    // The expected result is main belt 1 has 2 Miners (Impure, Normal), and the Miner total is 2 + 1 = 3.
    [Fact]
    public void MainBelt_PickImpure_AddsANormalMiner()
    {
        // Arrange: 120 Iron Ingot, switch on
        var page = RenderWith(TestItems.IronIngot, "120");
        page.Find("#parallel-flows").Change(true);
        Assert.Equal(2, page.FindAll(".main-belt-card").Count);

        // Act: the user picks Impure for Miner 1 of Iron Ore main belt 1
        BeltMinerSelects(page, 0)[0].Change("Impure");

        // Assert: what must come out
        Assert.Equal(["Impure", "Normal"], BeltMinerSelects(page, 0).Select(select => select.GetAttribute("value")));
        Assert.Contains("3 Miner", MachineTotalTexts(page));
    }
//End of Belt Pick Impure Test

//This test is used to test that a Miner that is still there keeps its pick when the amount changes (step 6b).
    // 100 Screw → 110 Screw on Mk.1: still 2 flows and 1 Iron Ore main belt (load 27.5), still 1 Miner.
    // The expected result is the Miner is still on Pure.
    [Fact]
    public void MainBelt_NewAmount_KeepsThePick()
    {
        // Arrange: 100 Screw, switch on, Pure for the only Miner
        var page = RenderWith(TestItems.Screw, "100");
        page.Find("#parallel-flows").Change(true);
        BeltMinerSelects(page, 0)[0].Change("Pure");

        // Act: the user types 110
        page.Find("#rate").Input("110");

        // Assert: what must come out
        Assert.Equal("Pure", Assert.Single(BeltMinerSelects(page, 0)).GetAttribute("value"));
    }
//End of Belt New Amount Test

//This test is used to test that a Miner that was gone and comes back starts on Normal (step 6b).
    // 120 Iron Ingot on Mk.1, Iron Ore main belt 1 (load 60):
    //   Miner 1 Impure      → 30 is less than 60, a Normal Miner 2 is added    → Miners: Impure, Normal
    //   Miner 2 Pure        → 30 + 60 (Pure on Mk.1, the cap) = 90 is enough → Miners: Impure, Pure
    //   Miner 1 Normal      → 60 is already enough, Miner 2 goes away          → Miners: Normal
    //   Miner 1 Impure      → Miner 2 comes back                               → Miners: Impure, Normal (not Pure)
    [Fact]
    public void MainBelt_MinerComesBack_StartsOnNormal()
    {
        // Arrange: 120 Iron Ingot, switch on, Miner 1 Impure, then Miner 2 Pure
        var page = RenderWith(TestItems.IronIngot, "120");
        page.Find("#parallel-flows").Change(true);
        BeltMinerSelects(page, 0)[0].Change("Impure");
        BeltMinerSelects(page, 0)[1].Change("Pure");

        // Act: Miner 1 Normal (Miner 2 goes away), then Miner 1 Impure again (Miner 2 comes back)
        BeltMinerSelects(page, 0)[0].Change("Normal");
        Assert.Single(BeltMinerSelects(page, 0));
        BeltMinerSelects(page, 0)[0].Change("Impure");

        // Assert: what must come out
        Assert.Equal(["Impure", "Normal"], BeltMinerSelects(page, 0).Select(select => select.GetAttribute("value")));
    }
//End of Miner Comes Back Test

//This test is used to test that a main belt that was gone and comes back starts on Normal (step 6b).
    // 120 Iron Ingot: 2 main belts on Mk.1, but only 1 on Mk.6 (1 flow). Iron Ore main belt 2 gets Pure first.
    // The expected result is main belt 2 is on Normal again after Mk.6 and back to Mk.1.
    [Fact]
    public void MainBelt_BeltComesBack_StartsOnNormal()
    {
        // Arrange: 120 Iron Ingot, switch on, Pure for the Miner of Iron Ore main belt 2
        var page = RenderWith(TestItems.IronIngot, "120");
        page.Find("#parallel-flows").Change(true);
        BeltMinerSelects(page, 1)[0].Change("Pure");
        Assert.Equal("Pure", BeltMinerSelects(page, 1)[0].GetAttribute("value"));

        // Act: the user picks Mk.6 (1 main belt), then Mk.1 again (2 main belts)
        PickBeltLevel(page, BeltLevel.Mk6);
        Assert.Single(page.FindAll(".main-belt-card"));
        PickBeltLevel(page, BeltLevel.Mk1);

        // Assert: what must come out
        Assert.Equal("Normal", BeltMinerSelects(page, 1)[0].GetAttribute("value"));
    }
//End of Belt Comes Back Test

//This test is used to test that a new item resets the Miner picks of all main belts (step 6b, ResetQuality).
    // The expected result is the Miner is on Normal again after Iron Plate and back to Screw.
    [Fact]
    public void MainBelt_NewItem_ResetsThePicks()
    {
        // Arrange: 100 Screw, switch on, Pure for the only Miner
        var page = RenderWith(TestItems.Screw, "100");
        page.Find("#parallel-flows").Change(true);
        BeltMinerSelects(page, 0)[0].Change("Pure");
        Assert.Equal("Pure", BeltMinerSelects(page, 0)[0].GetAttribute("value"));

        // Act: the user picks another item, then Screw again
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());
        page.Find("#item").Change(TestItems.Screw.Id.ToString());

        // Assert: what must come out
        Assert.Equal("Normal", Assert.Single(BeltMinerSelects(page, 0)).GetAttribute("value"));
    }
//End of Belt New Item Test

    // Week 8 (#39, tests by Claude, Claude writes the layout, Jiya writes the logic in @code: GetPlan (the colours),
    // SplitterColor, OutputColor, ChangeSplitterColor, ChangeOutputColor and ResetQuality). Spec.md (Web Page, Colours):
    //   Every splitter and every flow output has a colour, a palette number from 1 to 8.
    //   A new one gets the least used colour (Palette.LeastUsed); the splitters first (cards in order, each in belt order),
    //   then the outputs (flow 1, flow 2, ...). A splitter's colour belongs to the input it feeds (flow, step number).
    //   Every colour that is still there stays after a change; a gone one is forgotten; a new item starts again.
    // These tests do not look at the dot or the CSS (Claude draws them in step 4b). They read the colour the page
    // gives to every card, "From ..." box and output (the component parameters), and they pick a colour the same way
    // a click in the palette does: by calling the card's or the output's callback.
    // All Color_ tests are red until Jiya's page logic is there (step 5).
    // Numbers: the inputs and flows come from the page itself (100 Screw is 2 flows on Mk.1 and 1 flow on Mk.2,
    // 4 Rotor is 2 flows with 4 inputs, 10 Rotor is 5 flows with 10 inputs on 2 main belts); no hand calculation.

    // The colour of every splitter, all cards in order, each card in belt order (the order of the Spec).
    private static List<int> SplitterColors(IRenderedComponent<Home> page) =>
        page.FindComponents<MainBeltCard>()
            .SelectMany(card => card.Instance.Belt.Feeds.Select(feed => card.Instance.SplitterColor!(feed)))
            .ToList();

    // The colour of the output of every flow, flow 1 first (the last FlowStep of every flow tree).
    private static List<int> OutputColors(IRenderedComponent<Home> page) =>
        page.FindComponents<FlowStep>().Where(step => step.Instance.IsLast).Select(step => step.Instance.OutputColor).ToList();

    // The colour of every "From ..." box, flow 1 first.
    private static List<int> FromBoxColors(IRenderedComponent<Home> page) =>
        page.FindComponents<FlowStep>().Where(step => step.Instance.FromBelt is not null).Select(step => step.Instance.FromBeltColor).ToList();

    // The colour of the splitter that feeds this input, on whichever card it is now.
    private static int ColorOfInput(IRenderedComponent<Home> page, int flow, int stepNumber)
    {
        var card = page.FindComponents<MainBeltCard>()
            .Single(card => card.Instance.Belt.Feeds.Any(feed => feed.Flow == flow && feed.StepNumber == stepNumber));
        var feed = card.Instance.Belt.Feeds.Single(feed => feed.Flow == flow && feed.StepNumber == stepNumber);
        return card.Instance.SplitterColor!(feed);
    }

    // Picks a colour for one splitter, like a click in its palette: the card sends a SplitterColorPick up to the page.
    // splitter counts like SplitterColors: all cards in order, each card in belt order (0 is the first).
    private static async Task PickSplitterColor(IRenderedComponent<Home> page, int splitter, int color)
    {
        var splitters = page.FindComponents<MainBeltCard>()
            .SelectMany(card => card.Instance.Belt.Feeds.Select(feed => (Card: card, Feed: feed)))
            .ToList();
        var (card, feed) = splitters[splitter];
        await card.InvokeAsync(() => card.Instance.OnSplitterColorChanged.InvokeAsync(new SplitterColorPick(feed.Flow, feed.StepNumber, color)));
    }

    // Picks a colour for the output of one flow (0 is flow 1), like a click in its palette.
    private static async Task PickOutputColor(IRenderedComponent<Home> page, int flow, int color)
    {
        var output = page.FindComponents<FlowStep>().Where(step => step.Instance.IsLast).ElementAt(flow);
        await output.InvokeAsync(() => output.Instance.OnOutputColorChanged.InvokeAsync(color));
    }

    // Draws the page, switches on "Parallel flows" FIRST, then picks the item and types the amount.
    // The switch comes first on purpose: with the switch off, the output of flow 1 would already get colour 1 under
    // "One flow only" and keep it after the switch (see Color_SwitchOn_OutputKeepsItsColor). Switched on first, the
    // new item starts the colours like the Spec example.
    private IRenderedComponent<Home> RenderParallel(Item item, string amount)
    {
        var page = RenderLoaded();
        page.Find("#parallel-flows").Change(true);
        page.Find("#item").Change(item.Id.ToString());
        page.Find("#rate").Input(amount);
        return page;
    }

//This test is used to test the Spec example: 100 Screw, Mk.1, Parallel flows (step 5).
    // From Spec.md (Colours): Splitter 1 = colour 1, End of belt = colour 2, output of flow 1 = 3, output of flow 2 = 4.
    // The "From ..." box of flow 1 takes Splitter 1, the box of flow 2 takes the End of belt.
    // The expected result is splitters 1, 2, outputs 3, 4, and boxes 1, 2.
    [Fact]
    public void Color_Screw100_SpecExample()
    {
        // Arrange and Act: 100 Screw, switch on
        var page = RenderParallel(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Equal([1, 2], SplitterColors(page));
        Assert.Equal([3, 4], OutputColors(page));
        Assert.Equal([1, 2], FromBoxColors(page));
    }
//End of Color Spec Example Test

//This test is used to test the start order with more items (step 5): the splitters first, then the outputs.
    // At the start the least used colour is always the next one: 1, 2, ... 8, and then 1 again.
    // 10 Rotor has 10 splitters and 5 outputs, so 15 colours: 1 to 8, then 1 to 7.
    // The expected result is splitter 1 to S, then output 1 to F, get colour 1, 2, ... 8, 1, 2, ... one after the other.
    [Theory]
    [InlineData(nameof(TestItems.Screw), "100", 2, 2)]
    [InlineData(nameof(TestItems.Rotor), "4", 4, 2)]
    [InlineData(nameof(TestItems.SteelIngot), "90", 4, 2)]
    [InlineData(nameof(TestItems.IronIngot), "120", 2, 2)]
    [InlineData(nameof(TestItems.Rotor), "10", 10, 5)]
    public void Color_Start_SplittersFirstThenOutputs(string itemName, string amount, int splitters, int flows)
    {
        // Arrange and Act: the item and the amount, switch on
        var page = RenderParallel(TestItems.Get(itemName), amount);
        Assert.Equal(splitters, page.FindComponents<MainBeltCard>().Sum(card => card.Instance.Belt.Feeds.Count));
        Assert.Equal(flows, page.FindAll(".flow-tree").Count);

        // Assert: what must come out
        var expected = Enumerable.Range(0, splitters + flows).Select(place => place % Palette.Count + 1).ToList();
        Assert.Equal(expected, [.. SplitterColors(page), .. OutputColors(page)]);
    }
//End of Color Start Order Test

//This test is used to test that every "From ..." box has the colour of its splitter (step 5).
    // The pair is found by the text: the box shows "From Iron Ore main belt 1 · Splitter 2", and the card makes the
    // same text for its feed (BeltText.MainBeltName and BeltText.Splitter, like data-from).
    // The expected result is every box has the colour of the splitter with the same text.
    [Theory]
    [InlineData(nameof(TestItems.Rotor), "4")]
    [InlineData(nameof(TestItems.SteelIngot), "90")]
    [InlineData(nameof(TestItems.Rotor), "10")]
    public void Color_FromBox_HasTheColorOfItsSplitter(string itemName, string amount)
    {
        // Arrange and Act: the item and the amount, switch on
        var page = RenderParallel(TestItems.Get(itemName), amount);

        // Assert: what must come out
        var splitterColor = new Dictionary<string, int>();
        foreach (var card in page.FindComponents<MainBeltCard>())
        {
            var belt = card.Instance.Belt;
            foreach (var feed in belt.Feeds)
            {
                splitterColor[$"From {BeltText.MainBeltName(belt)} · {BeltText.Splitter(belt, feed)}"] = card.Instance.SplitterColor!(feed);
            }
        }
        var boxes = page.FindComponents<FlowStep>().Where(step => step.Instance.FromBelt is not null).ToList();
        Assert.Equal(splitterColor.Count, boxes.Count);
        Assert.All(boxes, box => Assert.Equal(splitterColor[box.Instance.FromBelt!], box.Instance.FromBeltColor));
        Assert.DoesNotContain(0, splitterColor.Values);
    }
//End of Color From Box Test

//This test is used to test "One flow only" (step 5): no main belts, but the output still has a colour.
    // The expected result is no card and output colour 1.
    [Fact]
    public void Color_OneFlowOnly_OutputHasColor1()
    {
        // Arrange and Act: 100 Screw, the switch stays off
        var page = RenderWith(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Empty(page.FindComponents<MainBeltCard>());
        Assert.Equal([1], OutputColors(page));
    }
//End of Color One Flow Test

//This test is used to test a pick for one splitter (step 5, ChangeSplitterColor): 100 Screw, colour 6 for the End of belt.
    // The expected result is the End of belt and its "From ..." box (flow 2) are colour 6; nothing else changes.
    [Fact]
    public async Task Color_PickSplitterColor_ChangesOnlyThatSplitterAndItsBox()
    {
        // Arrange: 100 Screw, switch on
        var page = RenderParallel(TestItems.Screw, "100");

        // Act: the user picks colour 6 for the End of belt (the second splitter)
        await PickSplitterColor(page, 1, 6);

        // Assert: what must come out
        Assert.Equal([1, 6], SplitterColors(page));
        Assert.Equal([1, 6], FromBoxColors(page));
        Assert.Equal([3, 4], OutputColors(page));
    }
//End of Color Pick Splitter Test

//This test is used to test a pick for one output (step 5, ChangeOutputColor): 100 Screw, colour 7 for flow 2.
    // The expected result is the output of flow 2 is colour 7; nothing else changes.
    [Fact]
    public async Task Color_PickOutputColor_ChangesOnlyThatOutput()
    {
        // Arrange: 100 Screw, switch on
        var page = RenderParallel(TestItems.Screw, "100");

        // Act: the user picks colour 7 for the output of flow 2
        await PickOutputColor(page, 1, 7);

        // Assert: what must come out
        Assert.Equal([3, 7], OutputColors(page));
        Assert.Equal([1, 2], SplitterColors(page));
    }
//End of Color Pick Output Test

//This test is used to test a pick of a colour that another one already has (step 5, Spec.md: it is allowed).
    // The user picks colour 1 (the colour of Splitter 1) for the output of flow 1.
    // The expected result is the output of flow 1 is colour 1, and Splitter 1 stays colour 1.
    [Fact]
    public async Task Color_PickTheColorOfAnother_IsAllowed()
    {
        // Arrange: 100 Screw, switch on
        var page = RenderParallel(TestItems.Screw, "100");

        // Act: the user picks colour 1 for the output of flow 1
        await PickOutputColor(page, 0, 1);

        // Assert: what must come out
        Assert.Equal([1, 4], OutputColors(page));
        Assert.Equal([1, 2], SplitterColors(page));
    }
//End of Color Same Color Test

//This test is used to test that a new amount keeps every colour (step 5, GetPlan): 100 Screw → 110 Screw on Mk.1.
    // Still 2 flows and the same 2 inputs. The End of belt was picked 6, the output of flow 1 was picked 8.
    // The expected result is the picks stay, and the colours that were not picked stay too.
    [Fact]
    public async Task Color_NewAmount_KeepsEveryColor()
    {
        // Arrange: 100 Screw, switch on, two picks
        var page = RenderParallel(TestItems.Screw, "100");
        await PickSplitterColor(page, 1, 6);
        await PickOutputColor(page, 0, 8);

        // Act: the user types 110
        page.Find("#rate").Input("110");

        // Assert: what must come out
        Assert.Equal(2, page.FindAll(".flow-tree").Count);
        Assert.Equal([1, 6], SplitterColors(page));
        Assert.Equal([8, 4], OutputColors(page));
    }
//End of Color New Amount Test

//This test is used to test that a new pipe level keeps every colour (step 5): 100 Screw has no fluid, nothing moves.
    // The expected result is the output of flow 2 stays on the picked colour 7.
    [Fact]
    public async Task Color_PipeLevel_KeepsEveryColor()
    {
        // Arrange: 100 Screw, switch on, colour 7 for the output of flow 2
        var page = RenderParallel(TestItems.Screw, "100");
        await PickOutputColor(page, 1, 7);

        // Act: the user picks pipe level Mk.2
        page.Find("#pipe-level").Change(PipeLevel.Mk2.ToString());

        // Assert: what must come out
        Assert.Equal([1, 2], SplitterColors(page));
        Assert.Equal([3, 7], OutputColors(page));
    }
//End of Color Pipe Level Test

//This test is used to test that a Miner pick keeps every colour (step 5): 100 Screw, the only Miner on Pure.
    // The expected result is Splitter 1 stays on the picked colour 5.
    [Fact]
    public async Task Color_MinerPick_KeepsEveryColor()
    {
        // Arrange: 100 Screw, switch on, colour 5 for Splitter 1
        var page = RenderParallel(TestItems.Screw, "100");
        await PickSplitterColor(page, 0, 5);

        // Act: the user picks Pure for the Miner of Iron Ore main belt 1
        BeltMinerSelects(page, 0)[0].Change("Pure");

        // Assert: what must come out
        Assert.Equal([5, 2], SplitterColors(page));
        Assert.Equal([3, 4], OutputColors(page));
    }
//End of Color Miner Pick Test

//This test is used to test that a colour belongs to the input, not to the splitter's name (step 5).
    // 100 Screw on Mk.1 is 2 flows: flow 1 takes "Splitter 1". On Mk.2 it is 1 flow: flow 1 takes the "End of belt".
    // The expected result is the input of flow 1 keeps colour 1 with its new name, its box too, and its output keeps 3.
    [Fact]
    public void Color_SplitterGetsANewName_KeepsItsColor()
    {
        // Arrange: 100 Screw, switch on (Mk.1)
        var page = RenderParallel(TestItems.Screw, "100");

        // Act: the user picks belt level Mk.2
        PickBeltLevel(page, BeltLevel.Mk2);

        // Assert: what must come out
        Assert.Single(page.FindAll(".flow-tree"));
        Assert.Equal("From Iron Ore main belt 1 · End of belt", Assert.Single(page.FindAll(".from-belt")).GetAttribute("data-from"));
        Assert.Equal([1], SplitterColors(page));
        Assert.Equal([1], FromBoxColors(page));
        Assert.Equal([3], OutputColors(page));
    }
//End of Color New Name Test

//This test is used to test that an input that moves to another main belt keeps its colour (step 5).
    // 10 Rotor on Mk.1: the input of step 3 of flow 3 is "Splitter 5" on Iron Ore main belt 1.
    // 12 Rotor on Mk.1: the same input is "Splitter 1" on Iron Ore main belt 2 (3 main belts now).
    // The user picked colour 8 for it before.
    // The expected result is it is still colour 8 on its new belt.
    [Fact]
    public async Task Color_InputMovesToAnotherBelt_KeepsItsColor()
    {
        // Arrange: 10 Rotor, switch on, colour 8 for the 5th splitter (flow 3, step 3)
        var page = RenderParallel(TestItems.Rotor, "10");
        Assert.Equal(2, page.FindComponents<MainBeltCard>().Count);
        await PickSplitterColor(page, 4, 8);
        Assert.Equal(8, ColorOfInput(page, 2, 3));

        // Act: the user types 12
        page.Find("#rate").Input("12");

        // Assert: what must come out
        Assert.Equal(3, page.FindComponents<MainBeltCard>().Count);
        Assert.Equal(8, ColorOfInput(page, 2, 3));
    }
//End of Color Moves Belt Test

//This test is used to test that the colours of a gone flow are forgotten (step 5).
    // 100 Screw: Mk.1 is 2 flows, Mk.2 is 1 flow (flow 2 is gone), Mk.1 again is 2 flows (flow 2 comes back).
    // Flow 2's End of belt was picked 8 and its output 7. When it comes back it gets the least used colours again:
    // the kept ones are flow 1's splitter (1) and output (3), so its splitter gets 2 and its output 4.
    // The expected result is splitters 1, 2 and outputs 3, 4 (not 8 and 7).
    [Fact]
    public async Task Color_FlowGone_ItsColorsAreForgotten()
    {
        // Arrange: 100 Screw, switch on, picks for flow 2
        var page = RenderParallel(TestItems.Screw, "100");
        await PickSplitterColor(page, 1, 8);
        await PickOutputColor(page, 1, 7);

        // Act: Mk.2 (flow 2 is gone), then Mk.1 again (flow 2 comes back)
        PickBeltLevel(page, BeltLevel.Mk2);
        Assert.Equal([1], SplitterColors(page));
        Assert.Equal([3], OutputColors(page));
        PickBeltLevel(page, BeltLevel.Mk1);

        // Assert: what must come out
        Assert.Equal([1, 2], SplitterColors(page));
        Assert.Equal([3, 4], OutputColors(page));
    }
//End of Color Flow Gone Test

//This test is used to test that switching on keeps the output colour of "One flow only" (step 5).
    // Switch off: 1 flow, its output is colour 1. Switch on: 2 flows. The output of flow 1 is still there, so it keeps 1.
    // The new ones count it: Splitter 1 gets 2, the End of belt 3, the output of flow 2 gets 4.
    // The expected result is splitters 2, 3 and outputs 1, 4.
    [Fact]
    public void Color_SwitchOn_OutputKeepsItsColor()
    {
        // Arrange: 100 Screw, the switch is off
        var page = RenderWith(TestItems.Screw, "100");
        Assert.Equal([1], OutputColors(page));

        // Act: the user switches on "Parallel flows"
        page.Find("#parallel-flows").Change(true);

        // Assert: what must come out
        Assert.Equal([2, 3], SplitterColors(page));
        Assert.Equal([1, 4], OutputColors(page));
    }
//End of Color Switch On Test

//This test is used to test that a new one after a pick takes the least used colour (step 5, Palette.LeastUsed).
    // 100 Screw on Mk.2, switch on: 1 flow; the output keeps colour 1 from "One flow only", the splitter gets 2.
    // The user picks colour 1 for the splitter too, so colour 1 is used 2 times and 2 is free.
    // Mk.1: flow 2 comes: its splitter gets 2 (used 0 times), then its output gets 3 (1 and 2 are used now).
    // The expected result is splitters 1, 2 and outputs 1, 3.
    [Fact]
    public async Task Color_NewOneAfterAPick_TakesTheLeastUsed()
    {
        // Arrange: 100 Screw on Mk.2, switch on, colour 1 for the only splitter
        var page = RenderWith(TestItems.Screw, "100");
        PickBeltLevel(page, BeltLevel.Mk2);
        page.Find("#parallel-flows").Change(true);
        Assert.Equal([2], SplitterColors(page));
        Assert.Equal([1], OutputColors(page));
        await PickSplitterColor(page, 0, 1);

        // Act: the user picks belt level Mk.1 (2 flows)
        PickBeltLevel(page, BeltLevel.Mk1);

        // Assert: what must come out
        Assert.Equal([1, 2], SplitterColors(page));
        Assert.Equal([1, 3], OutputColors(page));
    }
//End of Color Least Used After Pick Test

//This test is used to test that a new item starts the colours again (step 5, ResetQuality).
    // 100 Screw with two picks, then Iron Plate, then Screw again.
    // The expected result is the colours of the Spec example again: splitters 1, 2 and outputs 3, 4.
    [Fact]
    public async Task Color_NewItem_StartsAgain()
    {
        // Arrange: 100 Screw, switch on, two picks
        var page = RenderParallel(TestItems.Screw, "100");
        await PickSplitterColor(page, 1, 6);
        await PickOutputColor(page, 0, 8);

        // Act: the user picks another item, then Screw again
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());
        page.Find("#item").Change(TestItems.Screw.Id.ToString());

        // Assert: what must come out
        Assert.Equal([1, 2], SplitterColors(page));
        Assert.Equal([3, 4], OutputColors(page));
    }
//End of Color New Item Test
}
