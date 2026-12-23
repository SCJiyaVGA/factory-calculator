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
//   (week 5 to 8: FlowBranch, the flow tree; since week 9 (#44): ManifoldView, see the Week 9 part at the end)
//   .output-summary          the totals, the last part of .output (under the flow)
//   .output                  only when the amount is good
//     .machine-total         one per machine type from MachineTotals.ByType, like "10 Constructor"
//     .raw-ore               one per raw material, like "Copper Ore 130/min"
// Numbers use "0.##" with CultureInfo.InvariantCulture.
// Week 6 (#26, Claude writes the "Loading" layout, Jiya writes the logic):
//   @inject HttpClient       the page downloads "recipes.json" in OnInitializedAsync, then calls Parse
//   .loading                 only while the recipes are not there yet, text: "Loading recipes..."
//                            the form (#item, #rate) and the flow come only after the recipes are there
//   The tests give the page a fake server (FakeRecipeServer) and wait for #item (RenderLoaded).
// Week 6 (#24, Claude writes the layout, Jiya writes the text inside):
//   .line-container          (week 9) the Container next to the makers of a by-product (in MainLineCard)
//   .byproducts-card         a third card in .output-summary, only when there are by-products
//     .byproduct             one per by-product, the name and the rate with RateText, like "Heavy Oil Residue 25 m³/min"
//   .raw-ore                 a fluid is shown with m³, like "Crude Oil 75 m³/min"
// Week 6 (scroll box and sticky bar, Claude writes the layout and the JavaScript):
//   .flow-area               a box in .output with 2 parts, top to bottom:
//     .flow-scroll           the box around the flow (week 9: the manifold), it scrolls left/right (its own bar is hidden, app.css)
//     .flow-scrollbar        the sticky side scroll bar under the tree, it sticks to the bottom of the screen (app.css)
//       .flow-scrollbar-track  the inside of the bar, as wide as the tree (the JavaScript sets the width)
//   .output-summary comes right after .flow-area, outside it, so the totals never scroll sideways
//   wwwroot/js/flow-scroll.js  the page imports it one time, then calls link(.flow-area) after a render with a flow
// Week 7 (#33, Claude writes the layout, Jiya writes the logic in @code):
//   <select id="belt-level">   in .form-bar, one option per BeltLevel (value "Mk1"…"Mk6", text BeltText.Option), starts on Mk1
//   The level stays when the item or the amount changes (Spec.md).
// Week 9 (#44): the flows are gone (and their tests). The page shows the manifold for every item: see the Week 9 part
//   at the end of this file.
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
    private readonly ManualTimeProvider clock = new();

    public HomeTests()
    {
        // Component tests create their own services and do not run Web's Program.cs.
        Services.AddSingleton<TimeProvider>(clock);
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

    // Draws the page and advances the test clock after entering an amount.
    private async Task<IRenderedComponent<Home>> RenderWithAsync(Item item, string amount)
    {
        var page = RenderLoaded();
        page.Find("#item").Change(item.Id.ToString());
        await EnterAmountAsync(page, amount);
        return page;
    }

    private async Task EnterAmountAsync(IRenderedComponent<Home> page, string amount)
    {
        // Start the event before advancing time: its handler is waiting for this clock.
        var input = page.Find("#rate").InputAsync(new ChangeEventArgs { Value = amount });
        await page.InvokeAsync(() => clock.Advance(TimeSpan.FromMilliseconds(200)));
        await input.WaitAsync(TimeSpan.FromSeconds(2), Xunit.TestContext.Current.CancellationToken);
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
    public async Task PleaseSelectAgain_HidesTheOutput()
    {
        // Arrange: 120 Iron Ingot shows the output
        var page = await RenderWithAsync(TestItems.IronIngot, "120");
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
    public async Task BadAmount_ShowsErrorAndHidesOutput(string amount)
    {
        // Arrange and Act: pick Iron Ingot and type the bad amount
        var page = await RenderWithAsync(TestItems.IronIngot, amount);

        // Assert: what must come out
        Assert.Equal(ErrorText, page.Find(".rate-error").TextContent.Trim());
        Assert.Empty(page.FindAll(".output"));
    }
//End of Bad Amount Test

//This test is used to test that the error goes away when the user fixes the amount (live update).
    // The expected result is no error and the output shows.
    [Fact]
    public async Task FixedAmount_RemovesErrorAndShowsOutput()
    {
        // Arrange: type a bad amount first
        var page = await RenderWithAsync(TestItems.IronIngot, "0");

        // Act: fix it
        await EnterAmountAsync(page, "120");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".rate-error"));
        Assert.Single(page.FindAll(".output"));
    }
//End of Fixed Amount Test

//This test is used to test the machine totals for 130 Cables per minute.
    // From Spec example 2, with the wiki Wire recipe: "14 Constructor, 5 Smelters, 5 Miners".
    // Week 8 (#40): the Miners are on a main belt now and start on Normal, so example 2's 5 Impure Miners do not
    // fit any more. The Constructors and Smelters do not change. The Miner total must be the Miners on the main belt
    // cards (no new hand numbers).
    // Week 9 (#44): on Mk.6 every item fits on one main belt, so the makers are the same as before; the Miners are the
    // makers in the Copper Ore band.
    // The expected result is 3 totals: 14 Constructor, 5 Smelter, and the Miners of the main belt cards.
    [Fact]
    public async Task GoodAmount_ShowsMachineTotalsPerType()
    {
        // Arrange and Act: pick Cable and type 130
        var page = await RenderWithAsync(TestItems.Cable, "130");
        PickBeltLevel(page, BeltLevel.Mk6); // Week 7 (#33): Mk.6, so nothing is over and the Spec numbers stay

        // Assert: what must come out
        var totals = MachineTotalTexts(page);
        var miners = page.FindAll($".item-band[data-item='{TestItems.CopperOre.Id}'] .line-maker").Count;
        Assert.Equal(3, totals.Count);
        Assert.Contains("14 Constructor", totals);
        Assert.Contains("5 Smelter", totals);
        Assert.NotEqual(0, miners);
        Assert.Contains($"{miners} Miner Mk.1", totals);
    }
//End of Machine Totals Test

//This test is used to test the raw ore for 130 Cables per minute.
    // From Spec example 2: 130 Copper Ore. The expected result is one .raw-ore with "Copper Ore" and "130/min".
    [Fact]
    public async Task GoodAmount_ShowsRawOre()
    {
        // Arrange and Act: pick Cable and type 130
        var page = await RenderWithAsync(TestItems.Cable, "130");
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
    public async Task GoodAmount_RawOreUsesDot_OnAnyComputer()
    {
        // Arrange: pretend this computer is German (they write 37,5)
        var oldCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            // Act: pick Iron Plate and type 25
            var page = await RenderWithAsync(TestItems.IronPlate, "25");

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
    // Week 9 (#44): one band per item on the way.
    // The expected result is 4 bands first, then 2 bands after picking Iron Ingot.
    [Fact]
    public async Task ChangeItem_UpdatesOutputLive()
    {
        // Arrange: Cable 130 shows 4 bands
        var page = await RenderWithAsync(TestItems.Cable, "130");
        Assert.Equal(4, page.FindComponents<ItemBand>().Count);

        // Act: pick Iron Ingot and type 120
        page.Find("#item").Change(TestItems.IronIngot.Id.ToString());
        await EnterAmountAsync(page, "120");

        // Assert: what must come out
        Assert.Equal(2, page.FindComponents<ItemBand>().Count);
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
    public async Task FormBar_HoldsItemAmountAndError()
    {
        // Arrange and Act: pick Iron Ingot and type a bad amount
        var page = await RenderWithAsync(TestItems.IronIngot, "0");

        // Assert: what must come out
        Assert.Single(page.FindAll(".form-bar #item"));
        Assert.Single(page.FindAll(".form-bar #rate"));
        Assert.Single(page.FindAll(".form-bar .rate-error"));
    }
//End of Form Bar Fields Test

//This test is used to test that the totals are under the flow.
    // The expected result is .output-summary is the last part of .output.
    [Fact]
    public async Task GoodAmount_TotalsAreUnderTheFlow()
    {
        // Arrange and Act: pick Cable and type 130
        var page = await RenderWithAsync(TestItems.Cable, "130");

        // Assert: what must come out
        var lastPart = page.Find(".output").LastElementChild!;
        Assert.True(lastPart.ClassList.Contains("output-summary"));
    }
//End of Totals Under Flow Test

//This test is used to test that all bands are inside the scroll box, for 130 Cables per minute.
    // From Spec example 2: 4 items. Week 9 (#44): one band per item, and the output box, all in the scroll box.
    // The expected result is one .flow-scroll in .output, with all 4 bands and the output box in it.
    [Fact]
    public async Task GoodAmount_BandsAreInsideScrollBox()
    {
        // Arrange and Act: pick Cable and type 130
        var page = await RenderWithAsync(TestItems.Cable, "130");

        // Assert: what must come out
        Assert.Single(page.FindAll(".output .flow-scroll"));
        Assert.Equal(4, page.FindAll(".flow-scroll .item-band").Count);
        Assert.Equal(page.FindAll(".item-band").Count, page.FindAll(".flow-scroll .item-band").Count);
        Assert.Single(page.FindAll(".flow-scroll .output-box"));
    }
//End of Scroll Box Tree Test

//This test is used to test that the totals are not in the scroll area, for 130 Cables per minute.
    // Sticky bar change: the element before the totals is now .flow-area (the tree box and the sticky bar).
    // The expected result is no .output-summary and no .machine-total inside .flow-area,
    // and .output-summary comes right after .flow-area.
    [Fact]
    public async Task GoodAmount_TotalsAreOutsideScrollBox()
    {
        // Arrange and Act: pick Cable and type 130
        var page = await RenderWithAsync(TestItems.Cable, "130");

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
    public async Task GoodAmount_StickyBarIsUnderTheTree()
    {
        // Arrange and Act: pick Cable and type 130
        var page = await RenderWithAsync(TestItems.Cable, "130");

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
    public async Task GoodAmount_StartsTheStickyBar()
    {
        // Arrange: a fake flow-scroll.js
        var module = JSInterop.SetupModule("./js/flow-scroll.js");
        module.SetupVoid("link", _ => true).SetVoidResult();

        // Act: pick Cable and type 130
        await RenderWithAsync(TestItems.Cable, "130");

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
    // Week 8 (#38, step 8c) and week 9 (#44): other JavaScript is imported too (ManifoldView imports manifold-lines.js), so only the imports of flow-scroll.js are counted.
    // The expected result is one import of "./js/flow-scroll.js".
    [Fact]
    public async Task StickyBar_ImportsTheJavaScriptOnce()
    {
        // Arrange: a fake flow-scroll.js
        var module = JSInterop.SetupModule("./js/flow-scroll.js");
        module.SetupVoid("link", _ => true).SetVoidResult();

        // Act: pick Cable, type 130, then type 60
        var page = await RenderWithAsync(TestItems.Cable, "130");
        await EnterAmountAsync(page, "60");

        // Assert: what must come out
        Assert.Single(JSInterop.Invocations["import"], import => Equals(import.Arguments[0], "./js/flow-scroll.js"));
    }
//End of Import Once Test

//This test is used to test the raw ore for 20 Rotors per minute: both flows add up into one line.
    // From Spec example 3: 225 Iron Ore. The expected result is one .raw-ore with "Iron Ore" and "225/min".
    [Fact]
    public async Task Rotor20_ShowsOneRawOreLine()
    {
        // Arrange and Act: pick Rotor and type 20
        var page = await RenderWithAsync(TestItems.Rotor, "20");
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

//This test is used to test the Container for 50 Plastic per minute (Spec example 7, new in week 6, #24).
    // Week 9 (#44): the Container is on the main line card of the Refineries (.line-container).
    // The expected result is one Container (next to the Refineries) with Heavy Oil Residue in it.
    [Fact]
    public async Task Plastic50_ShowsOneContainerWithHeavyOilResidue()
    {
        // Arrange and Act: pick Plastic and type 50
        var page = await RenderWithAsync(TestItems.Plastic, "50");

        // Assert: what must come out
        var container = Assert.Single(page.FindAll(".line-container"));
        Assert.Contains("Heavy Oil Residue", container.TextContent);
    }
//End of Plastic Container Test

//This test is used to test the By-products card for 50 Plastic per minute (Spec example 7, new in week 6, #24).
    // From Spec example 7: 25 m³ Heavy Oil Residue. The expected result is one .byproduct line in .byproducts-card.
    [Fact]
    public async Task Plastic50_ShowsByProductsCard()
    {
        // Arrange and Act: pick Plastic and type 50
        var page = await RenderWithAsync(TestItems.Plastic, "50");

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
    public async Task Plastic50_RawOreIsCrudeOilInCubicMeters()
    {
        // Arrange and Act: pick Plastic and type 50
        var page = await RenderWithAsync(TestItems.Plastic, "50");

        // Assert: what must come out
        var rawOre = Assert.Single(page.FindAll(".raw-ore")).TextContent;
        Assert.Contains("Crude Oil", rawOre);
        Assert.Contains("75 m³/min", rawOre);
    }
//End of Plastic Raw Ore Test

//This test is used to test that an item without by-products shows no Container and no By-products card (new in week 6, #24).
    // From Spec example 2 (130 Cable). The expected result is the page like before week 6.
    [Fact]
    public async Task Cable130_HasNoContainerAndNoByProductsCard()
    {
        // Arrange and Act: pick Cable and type 130
        var page = await RenderWithAsync(TestItems.Cable, "130");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".line-container"));
        Assert.Empty(page.FindAll(".byproducts-card"));
    }
//End of No By-products Test

//This test is used to test that two Miners keep their own pick: 45 Steel Ingot (Iron Ore Miner and Coal Miner).
    // Week 9 (#44): each ore has its own main belt card (Iron Ore main belt 1, Coal main belt 1), each with a node dropdown.
    // The expected result is the Iron Ore Miner still on Normal (no pick), the Coal Miner on Pure.
    [Fact]
    public async Task Quality_SteelIngot_EachMinerKeepsItsOwnPick()
    {
        // Arrange: pick Steel Ingot and type 45
        var page = await RenderWithAsync(TestItems.SteelIngot, "45");

        // Act: the user picks Pure for the Coal Miner
        NodeSelects(page, TestItems.Coal, 1)[0].Change("Pure");

        // Assert: what must come out
        Assert.Equal("Normal", Assert.Single(NodeSelects(page, TestItems.IronOre, 1)).GetAttribute("value"));
        Assert.Equal("Pure", Assert.Single(NodeSelects(page, TestItems.Coal, 1)).GetAttribute("value"));
    }
//End of Two Miners Page Test

    // Week 7 (#33, tests by Claude): the belt level and the pipe level (see the top of this file).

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

//This test is used to test that the two levels are at the top of the page, and the switch is gone (Week 8, #40).
    // Week 9 (#44): the only checkbox on the page is now Jiya's "Show details" switch (#show-details), not the old
    // "Parallel flows" switch.
    // The expected result is #belt-level and #pipe-level are inside .form-bar, there is no #parallel-flows, and the only
    // checkbox on the page is #show-details.
    [Fact]
    public void FormBar_HoldsBothLevels_NoParallelSwitch()
    {
        // Arrange and Act: open the page
        var page = RenderLoaded();

        // Assert: what must come out
        var formBar = page.Find(".form-bar");
        Assert.NotNull(formBar.QuerySelector("#belt-level"));
        Assert.NotNull(formBar.QuerySelector("#pipe-level"));
        Assert.Empty(page.FindAll("#parallel-flows"));
        Assert.Equal("show-details", Assert.Single(page.FindAll("input[type='checkbox']")).Id);
    }
//End of Form Bar Levels Test

//This test is used to test that a new item and a new amount keep both levels (Spec.md).
    // The expected result is still belt Mk3 and still pipe Mk2.
    [Fact]
    public async Task Levels_NewItemAndAmount_AreKept()
    {
        // Arrange: belt Mk.3 and pipe Mk.2
        var page = RenderLoaded();
        page.Find("#belt-level").Change("Mk3");
        page.Find("#pipe-level").Change("Mk2");

        // Act: the user picks an item, types an amount, then picks another item
        page.Find("#item").Change(TestItems.IronIngot.Id.ToString());
        await EnterAmountAsync(page, "30");
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());

        // Assert: what must come out
        Assert.Equal("Mk3", page.Find("#belt-level").GetAttribute("value"));
        Assert.Equal("Mk2", page.Find("#pipe-level").GetAttribute("value"));
    }
//End of Keep Level Test

//This test is used to test the belt load of the final item: 30 Iron Ingot on Mk.1.
    // Week 9 (#44): the load of the item you asked for is in the output box.
    // The expected result is "30 / 60" in the output box.
    [Fact]
    public async Task GoodAmount_FinalStepShowsBeltLoad()
    {
        // Arrange and Act: pick Iron Ingot and type 30 (the page starts on Mk.1)
        var page = await RenderWithAsync(TestItems.IronIngot, "30");

        // Assert: what must come out
        Assert.Equal("30 / 60", page.Find(".output-box .output-load").TextContent.Trim());
    }
//End of Final Belt Load Test

//This test is used to test that the pipe dropdown changes the pipe speed of a fluid (Week 8, belt and pipe split).
    // 30 m³ Crude Oil per minute, the belt stays on Mk.1, the user picks pipe Mk.2 (600 m³/min).
    // The expected result is "30 / 600 m³" in the output box.
    [Fact]
    public async Task PipeLevel_Mk2_FluidLoadShowsPipeMk2Speed()
    {
        // Arrange: pick Crude Oil and type 30 (the page starts on belt Mk.1 and pipe Mk.1)
        var page = await RenderWithAsync(TestItems.CrudeOil, "30");

        // Act: the user picks pipe Mk.2
        page.Find("#pipe-level").Change("Mk2");

        // Assert: what must come out
        Assert.Equal("30 / 600 m³", page.Find(".output-box .output-load").TextContent.Trim());
    }
//End of Pipe Level Load Test

//This test is used to test that the belt dropdown does not change the pipe speed (Week 8, belt and pipe split).
    // 30 m³ Crude Oil per minute, the pipe stays on Mk.1, the user picks belt Mk.6.
    // The expected result is still "30 / 300 m³" in the output box (before Week 8, belt Mk.6 gave pipe Mk.2 and 600).
    [Fact]
    public async Task BeltLevel_Mk6_FluidLoadStaysOnPipeMk1()
    {
        // Arrange: pick Crude Oil and type 30 (the page starts on belt Mk.1 and pipe Mk.1)
        var page = await RenderWithAsync(TestItems.CrudeOil, "30");

        // Act: the user picks belt Mk.6
        PickBeltLevel(page, BeltLevel.Mk6);

        // Assert: what must come out
        Assert.Equal("30 / 300 m³", page.Find(".output-box .output-load").TextContent.Trim());
    }
//End of Belt Level Fluid Load Test

    // The machine totals on the page, like "4 Constructor".
    private static List<string> MachineTotalTexts(IRenderedComponent<Home> page) =>
        page.FindAll(".machine-total").Select(total => total.TextContent.Trim()).ToList();

    // The text of one element with all spaces and line breaks squeezed to one space.
    private static string Squeeze(string text) => string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    // ===== Week 9 (#44, step 7b, tests by Claude): the page shows the manifold for every item =====
    // Claude writes the layout (ManifoldView in the scroll box), Jiya writes the logic in @code: GetPlan (Manifold.Plan,
    // the node picks and the colours), ColorOf, ChangeNode, ChangeSplitterColor, ChangeOutputColor, MachineOf and
    // ResetQuality. Spec.md (Web Page, Manifold for every item, Colours):
    //   ManifoldView     inside .flow-scroll: one band per item (ores on top), the output band, the output box, the lines
    //   No flows any more: no .flow-tree, .flow-list, .flow-title, .main-belts, .belt-lanes, .belt-lines, .output-amount.
    //   Node picks: a new Miner, Oil Extractor or Resource Well Extractor starts on Normal. When the amount or a level
    //     changes, one that is still there (same item, same line number, same place on the line) keeps its pick.
    //     A new item resets all picks.
    //   Colours: every splitter (End of belt too) and the output have a palette colour. At the start the splitters get
    //     them first (the bands top to bottom, in each band the cards left to right, each in its belt order), then the
    //     output; each gets the least used colour. A colour belongs to (line item, item the machine makes, machine number).
    //     Every colour that is still there stays after a change; a gone one is forgotten; a new item starts again.
    // These tests read what the page gives to ManifoldView (its parameters) and pick like a user does (the dropdowns and
    // the palettes of the cards and the output box).
    // Numbers: only from issue #44 ("Done when": 100 Screw on Mk.1), Jiya's example 14 (60 Iron Plate on Mk.1),
    // Spec example 8 (60 Iron Ore) and the Spec rules; no new hand calculation.

    // The ManifoldView of the page.
    private static ManifoldView View(IRenderedComponent<Home> page) => page.FindComponent<ManifoldView>().Instance;

    // The items of the bands, top to bottom.
    private static List<Item> BandItems(IRenderedComponent<Home> page) =>
        page.FindComponents<ItemBand>().Select(band => band.Instance.Item).ToList();

    // The node dropdowns of one main line (item, line number). FindAll again after each pick, the page draws again.
    private static IReadOnlyList<AngleSharp.Dom.IElement> NodeSelects(IRenderedComponent<Home> page, Item item, int number) =>
        page.FindAll($".line-slot[data-line='{item.Id}/{number}'] .line-node-quality").ToList();

    // The colour of every splitter, in the order of the page: all cards top to bottom, left to right, each in belt order.
    private static List<int> SplitterColors(IRenderedComponent<Home> page)
    {
        var view = View(page);
        return page.FindComponents<MainLineCard>()
            .SelectMany(card => card.Instance.Line.Users.Select(user => view.ColorOf!(card.Instance.Line.Item, user.Makes, user.MachineNumber)))
            .ToList();
    }

    // The colour of every splitter by its key (line item, item the machine makes, machine number).
    private static Dictionary<(Item, Item, int), int> ColorsByKey(IRenderedComponent<Home> page)
    {
        var view = View(page);
        return page.FindComponents<MainLineCard>()
            .SelectMany(card => card.Instance.Line.Users.Select(user => (card.Instance.Line.Item, user.Makes, user.MachineNumber)))
            .ToDictionary(key => key, key => view.ColorOf!(key.Item1, key.Makes, key.MachineNumber));
    }

    // Picks a colour in the palette of one splitter line (all splitter lines of the page, 0 is the first), like a click.
    private static void PickSplitterColor(IRenderedComponent<Home> page, int splitter, int color)
    {
        page.FindAll(".line-splitter")[splitter].QuerySelector(".color-dot")!.Click();
        page.FindAll(".line-splitter")[splitter].QuerySelectorAll(".color-swatch")[color - 1].Click();
    }

    // Picks a colour in the palette of the output box, like a click.
    private static void PickOutputColor(IRenderedComponent<Home> page, int color)
    {
        page.Find(".output-box .color-dot").Click();
        page.FindAll(".output-box .color-swatch")[color - 1].Click();
    }

//This test is used to test that the manifold is inside the scroll box, with the sticky bar under it.
    // The expected result is one ManifoldView, its .manifold inside .output .flow-area .flow-scroll, and the levels of the page.
    [Fact]
    public async Task Manifold_Screw100Mk1_IsInsideTheScrollBox()
    {
        // Arrange and Act: pick Screw and type 100 (the page starts on Mk.1)
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Single(page.FindAll(".output .flow-area > .flow-scroll > .manifold"));
        Assert.Equal(TestLevels.BeltMk1PipeMk1, View(page).Levels);
    }
//End of Manifold In Scroll Box Test

//This test is used to test that the flows are gone (Spec.md: the page has no flows) and the panel has its new title.
    // The expected result is no flow trees, no old main belt row, no old lanes and lines, no Output line,
    // and the title "Production lines".
    [Fact]
    public async Task Manifold_Screw100Mk1_NoFlowsAnyMore()
    {
        // Arrange and Act: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Empty(page.FindAll(".flow-tree"));
        Assert.Empty(page.FindAll(".flow-list"));
        Assert.Empty(page.FindAll(".main-belts"));
        Assert.Empty(page.FindAll(".belt-lanes"));
        Assert.Empty(page.FindAll(".belt-lines"));
        Assert.Empty(page.FindAll(".output-amount"));
        Assert.Equal("Production lines", page.Find(".flow-panel .panel-title").TextContent.Trim());
    }
//End of No Flows Test

//This test is used to test that the page gives ManifoldView the plan of the item and the amount.
    // The expected result is a plan for Screw, 100 per minute, with its output line of 100.
    [Fact]
    public async Task Manifold_Screw100Mk1_PlanOfTheItemAndAmount()
    {
        // Arrange and Act: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        var plan = View(page).Plan;
        Assert.Equal(TestItems.Screw, plan.Item);
        Assert.Equal(100.0, plan.Wanted);
        Assert.Equal(TestItems.Screw, plan.Output.Item);
        Assert.Equal(100.0, plan.Output.PerMinute);
    }
//End of Plan Of The Page Test

//This test is used to test the bands of the "Done when" of issue #44: 100 Screw on Mk.1.
    // Spec.md: the ores at the top, the item you asked for at the bottom.
    // The expected result is 4 bands: Iron Ore, Iron Ingot, Iron Rod, Screw.
    [Fact]
    public async Task Bands_Screw100Mk1_OreOnTopScrewAtTheBottom()
    {
        // Arrange and Act: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Equal([TestItems.IronOre, TestItems.IronIngot, TestItems.IronRod, TestItems.Screw], BandItems(page));
    }
//End of Screw Bands Test

//This test is used to test the bands of Jiya's example 14: 60 Iron Plate on Mk.1.
    // From Spec example 14: two Iron Ore main belts and two Iron Ingot main belts.
    // The expected result is 3 bands (Iron Ore, Iron Ingot, Iron Plate), 2 cards in the Iron Ore and Iron Ingot bands.
    [Fact]
    public async Task Bands_Example14_TwoBeltsOfIronOreAndIronIngot()
    {
        // Arrange and Act: pick Iron Plate and type 60
        var page = await RenderWithAsync(TestItems.IronPlate, "60");

        // Assert: what must come out
        Assert.Equal([TestItems.IronOre, TestItems.IronIngot, TestItems.IronPlate], BandItems(page));
        var bands = page.FindComponents<ItemBand>();
        Assert.Equal(2, bands[0].FindAll(".line-slot").Count);
        Assert.Equal(2, bands[1].FindAll(".line-slot").Count);
        Assert.Single(bands[2].FindAll(".line-slot"));
    }
//End of Example 14 Bands Test

//This test is used to test the output box of 100 Screw on Mk.1 (Spec.md: the output box and its warning).
    // The expected result is "Screw · 100/min", "100 / 60" and the warning of the Spec.
    [Fact]
    public async Task Output_Screw100Mk1_ShowsTheWarning()
    {
        // Arrange and Act: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Equal("Screw · 100/min", Squeeze(page.Find(".output-box .output-item").TextContent));
        Assert.Equal("100 / 60", page.Find(".output-box .output-load").TextContent.Trim());
        Assert.Equal("Belt or pipe speed is not sufficient for the output: one Mk.1 belt carries 60 Screw per minute instead of 100.",
            Squeeze(page.Find(".output-box .output-warning").TextContent));
    }
//End of Output Warning Page Test

//This test is used to test the output box of example 14: 60 Iron Plate fits on one Mk.1 belt.
    // The expected result is "60 / 60" and no warning.
    [Fact]
    public async Task Output_Example14_NoWarning()
    {
        // Arrange and Act: pick Iron Plate and type 60
        var page = await RenderWithAsync(TestItems.IronPlate, "60");

        // Assert: what must come out
        Assert.Equal("60 / 60", page.Find(".output-box .output-load").TextContent.Trim());
        Assert.Empty(page.FindAll(".output-warning"));
    }
//End of Output No Warning Page Test

//This test is used to test the totals of the "Done when" of issue #44: 100 Screw on Mk.1, every Miner on Normal.
    // From issue #44: 1 Miner, 1 Smelter, 2 Constructors for Iron Rod and 3 Constructors for Screw. 25 Iron Ore.
    // The expected result is "1 Miner Mk.1", "1 Smelter", "5 Constructor" and Iron Ore 25/min.
    [Fact]
    public async Task Totals_Screw100Mk1_DoneWhenOfIssue44()
    {
        // Arrange and Act: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Equal(["1 Miner Mk.1", "1 Smelter", "5 Constructor"], MachineTotalTexts(page).Order());
        var rawOre = Assert.Single(page.FindAll(".raw-ore")).TextContent;
        Assert.Contains("Iron Ore", rawOre);
        Assert.Contains("25/min", rawOre);
    }
//End of Done When Totals Test

//This test is used to test the totals of Jiya's example 14: 60 Iron Plate on Mk.1.
    // From Spec example 14: 3 Constructors, 3 Smelters, 2 Miners and 90 Iron Ore.
    [Fact]
    public async Task Totals_Example14_ThreeConstructorsThreeSmeltersTwoMiners()
    {
        // Arrange and Act: pick Iron Plate and type 60
        var page = await RenderWithAsync(TestItems.IronPlate, "60");

        // Assert: what must come out
        Assert.Equal(["2 Miner Mk.1", "3 Constructor", "3 Smelter"], MachineTotalTexts(page).Order());
        var rawOre = Assert.Single(page.FindAll(".raw-ore")).TextContent;
        Assert.Contains("Iron Ore", rawOre);
        Assert.Contains("90/min", rawOre);
    }
//End of Example 14 Totals Test

//This test is used to test MachineOf: the page tells the cards which machine makes an item (from the recipes).
    // The expected result is Constructor for Screw and Iron Rod, Smelter for Iron Ingot, Miner for Iron Ore,
    // and the splitter line "Splitter 1 → Constructor 1 (Screw) · 10/min" on the Iron Rod card (issue #44: 10 Iron Rod).
    [Fact]
    public async Task MachineOf_Screw100Mk1_TheMachinesOfTheRecipes()
    {
        // Arrange and Act: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        var view = View(page);
        Assert.Equal(Machine.Constructor, view.MachineOf(TestItems.Screw));
        Assert.Equal(Machine.Constructor, view.MachineOf(TestItems.IronRod));
        Assert.Equal(Machine.Smelter, view.MachineOf(TestItems.IronIngot));
        Assert.Equal(Machine.Miner, view.MachineOf(TestItems.IronOre));
        var ironRod = page.Find($".line-slot[data-line='{TestItems.IronRod.Id}/1']");
        Assert.Equal("Splitter 1 → Constructor 1 (Screw) · 10/min", Squeeze(ironRod.QuerySelector(".line-splitter")!.TextContent));
    }
//End of Machine Of Test

//This test is used to test the node dropdown of Spec example 8 on the page: 60 Iron Ingot on Mk.1.
    // From Spec example 8: 2 Smelters and 1 Miner (on Normal). The page starts every Miner on Normal.
    // The expected result is one node dropdown, on Normal, and the totals "2 Smelter" and "1 Miner Mk.1".
    [Fact]
    public async Task Node_IronIngot60_OneMinerOnNormal()
    {
        // Arrange and Act: pick Iron Ingot and type 60
        var page = await RenderWithAsync(TestItems.IronIngot, "60");

        // Assert: what must come out
        var select = Assert.Single(page.FindAll(".line-node-quality"));
        Assert.Equal("Normal", select.GetAttribute("value"));
        Assert.Equal(["1 Miner Mk.1", "2 Smelter"], MachineTotalTexts(page).Order());
    }
//End of First Node Test

//This test is used to test a pick: Pure for the Miner of 100 Screw.
    // The expected result is the dropdown on Pure, and the plan of the page has a Pure Miner on Iron Ore main belt 1.
    [Fact]
    public async Task Node_PickPure_StaysPureAndThePlanUsesIt()
    {
        // Arrange: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Act: the user picks Pure for the Miner
        NodeSelects(page, TestItems.IronOre, 1)[0].Change("Pure");

        // Assert: what must come out
        Assert.Equal("Pure", NodeSelects(page, TestItems.IronOre, 1)[0].GetAttribute("value"));
        var ironOre = View(page).Plan.MainLines.Single(line => line.Item == TestItems.IronOre);
        Assert.Equal(NodeQuality.Pure, ironOre.Makers[0].Quality);
    }
//End of Node Pick Test

//This test is used to test the Spec rule "when the picked machines are not enough, add Normal ones":
    // example 14, Iron Ore main belt 1 (load 60), the user picks Impure for its Miner (Mk.1).
    // The expected result is 2 Miners on that belt: Impure, then a new one on Normal.
    [Fact]
    public async Task Node_PickImpure_AddsANormalMiner()
    {
        // Arrange: pick Iron Plate and type 60
        var page = await RenderWithAsync(TestItems.IronPlate, "60");

        // Act: the user picks Impure for the Miner of Iron Ore main belt 1
        NodeSelects(page, TestItems.IronOre, 1)[0].Change("Impure");

        // Assert: what must come out
        Assert.Equal(["Impure", "Normal"], NodeSelects(page, TestItems.IronOre, 1).Select(select => select.GetAttribute("value")));
    }
//End of Not Enough Test

//This test is used to test that a pick belongs to (item, line number, place), not to the machine number.
    // Example 14: Miner 2 is the FIRST maker of Iron Ore main belt 2. The user picks Pure for it, then the pipe level
    // changes (the page plans again, the belts stay the same).
    // The expected result is belt 2 on Pure and belt 1 still on Normal, also after the change, and the plan uses it.
    [Fact]
    public async Task Node_PickOnBelt2_KeptByLineAndPlace()
    {
        // Arrange: pick Iron Plate and type 60
        var page = await RenderWithAsync(TestItems.IronPlate, "60");

        // Act: the user picks Pure for the Miner of belt 2, then pipe Mk.2
        NodeSelects(page, TestItems.IronOre, 2)[0].Change("Pure");
        page.Find("#pipe-level").Change(PipeLevel.Mk2.ToString());

        // Assert: what must come out
        Assert.Equal("Pure", NodeSelects(page, TestItems.IronOre, 2)[0].GetAttribute("value"));
        Assert.Equal("Normal", NodeSelects(page, TestItems.IronOre, 1)[0].GetAttribute("value"));
        var belt2 = View(page).Plan.MainLines.Single(line => line.Item == TestItems.IronOre && line.Number == 2);
        Assert.Equal(NodeQuality.Pure, belt2.Makers[0].Quality);
    }
//End of Line And Place Test

//This test is used to test that a new amount keeps the pick of a Miner that is still there.
    // 100 Screw, Pure for the Miner, then the user types 110 (Iron Ore main belt 1 is still there, the Miner too).
    // The expected result is still Pure.
    [Fact]
    public async Task Node_NewAmount_KeepsThePick()
    {
        // Arrange: pick Screw, type 100, pick Pure
        var page = await RenderWithAsync(TestItems.Screw, "100");
        NodeSelects(page, TestItems.IronOre, 1)[0].Change("Pure");

        // Act: the user types 110
        await EnterAmountAsync(page, "110");

        // Assert: what must come out
        Assert.Equal("Pure", NodeSelects(page, TestItems.IronOre, 1)[0].GetAttribute("value"));
    }
//End of New Amount Node Test

//This test is used to test a main belt that is gone and comes back: it starts on Normal (Spec.md).
    // Example 14 has 2 Iron Ore main belts. Pure for belt 2, then the user types 1 (one small belt, belt 2 is gone),
    // then 60 again (belt 2 comes back).
    // The expected result is belt 2 gone at 1, and on Normal when it comes back.
    [Fact]
    public async Task Node_BeltComesBack_StartsOnNormal()
    {
        // Arrange: pick Iron Plate, type 60, Pure for the Miner of belt 2
        var page = await RenderWithAsync(TestItems.IronPlate, "60");
        NodeSelects(page, TestItems.IronOre, 2)[0].Change("Pure");

        // Act: the user types 1, then 60 again
        await EnterAmountAsync(page, "1");
        Assert.Empty(NodeSelects(page, TestItems.IronOre, 2));
        await EnterAmountAsync(page, "60");

        // Assert: what must come out
        Assert.Equal("Normal", NodeSelects(page, TestItems.IronOre, 2)[0].GetAttribute("value"));
    }
//End of Belt Comes Back Test

//This test is used to test that a new item resets every pick (Spec.md).
    // 100 Screw, Pure for the Miner, then the user picks Iron Plate and Screw again.
    // The expected result is the Miner on Normal again.
    [Fact]
    public async Task Node_NewItem_ResetsThePicks()
    {
        // Arrange: pick Screw, type 100, pick Pure
        var page = await RenderWithAsync(TestItems.Screw, "100");
        NodeSelects(page, TestItems.IronOre, 1)[0].Change("Pure");

        // Act: the user picks Iron Plate, then Screw again
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());
        page.Find("#item").Change(TestItems.Screw.Id.ToString());

        // Assert: what must come out
        Assert.Equal("Normal", NodeSelects(page, TestItems.IronOre, 1)[0].GetAttribute("value"));
    }
//End of New Item Node Test

    // Written by Claude (#45, drafted by Sol). Top dropdown rules: Spec.md:142-153.

    // Check the shown quality and every node, so an empty page cannot pass.
    private static void AssertTopAndNodes(IRenderedComponent<Home> page, string quality)
    {
        Assert.Equal(quality, page.Find("#node-quality").GetAttribute("value"));
        var nodes = page.FindAll(".line-node-quality");
        Assert.NotEmpty(nodes);
        Assert.All(nodes, node => Assert.Equal(quality, node.GetAttribute("value")));
    }

    // Mixed must be the last option and cannot be picked: Spec.md:150.
    private static void AssertTopMixed(IRenderedComponent<Home> page)
    {
        Assert.Equal("Mixed", page.Find("#node-quality").GetAttribute("value"));
        var options = page.FindAll("#node-quality option");
        Assert.Equal(
            ["Impure", "Normal", "Pure", "Mixed"],
            options.Select(option => option.TextContent.Trim()));
        Assert.True(options.Last().HasAttribute("disabled"));
    }

    // The control is available before an item is picked, with a clear default.
    [Fact]
    public void TopNode_FirstLoad_ShowsNormalWithoutMixed()
    {
        // Arrange
        var page = RenderLoaded();
        // Act
        var select = page.Find(".form-bar #node-quality");
        // Assert
        Assert.Equal("Node quality",
            page.Find("label[for='node-quality']").TextContent.Trim());
        Assert.Equal("Normal", select.GetAttribute("value"));
        Assert.Equal(
            ["Impure", "Normal", "Pure"],
            select.QuerySelectorAll("option").Select(option => option.TextContent.Trim()));
        Assert.Empty(page.FindAll("#node-quality option[value='Mixed']"));
    }

    // Pure changes every belt and removes the extra Miner caused by Impure.
    [Fact]
    public async Task TopNode_Pure_ChangesAllNodesAndMinerTotal()
    {
        // Arrange
        // Amount and extra Miner: HomeTests.cs:1064-1076.
        var page = await RenderWithAsync(TestItems.IronPlate, "60");
        NodeSelects(page, TestItems.IronOre, 1)[0].Change("Impure");
        var before = page.FindAll(".line-node-quality").Count;
        // Act
        page.Find("#node-quality").Change("Pure");
        // Assert
        AssertTopAndNodes(page, "Pure");
        // Two Miners on the two belts: HomeTests.cs:1081-1096;
        // Spec.md:111 keeps Pure capped at the same Mk.1 rate.
        Assert.Equal(2, page.FindAll(".line-node-quality").Count);
        Assert.Contains("2 Miner Mk.1", MachineTotalTexts(page));
        Assert.True(page.FindAll(".line-node-quality").Count < before);
    }

    // Changing one of several nodes must show Mixed instead of the last pick.
    [Fact]
    public async Task TopNode_OneDifferentNode_ShowsDisabledMixed()
    {
        // Arrange
        // Two Miners and belt numbers: HomeTests.cs:1081-1096.
        var page = await RenderWithAsync(TestItems.IronPlate, "60");
        page.Find("#node-quality").Change("Pure");
        // Act
        NodeSelects(page, TestItems.IronOre, 2)[0].Change("Impure");
        // Assert
        AssertTopMixed(page);
        Assert.Equal("Pure",
            NodeSelects(page, TestItems.IronOre, 1)[0].GetAttribute("value"));
        Assert.Equal("Impure",
            NodeSelects(page, TestItems.IronOre, 2)[0].GetAttribute("value"));
    }

    // A new top pick replaces the different picks and removes Mixed.
    [Fact]
    public async Task TopNode_PickAfterMixed_RemovesMixed()
    {
        // Arrange
        // Same two-belt case: HomeTests.cs:1081-1096.
        var page = await RenderWithAsync(TestItems.IronPlate, "60");
        page.Find("#node-quality").Change("Pure");
        NodeSelects(page, TestItems.IronOre, 2)[0].Change("Impure");
        AssertTopMixed(page);
        // Act
        page.Find("#node-quality").Change("Normal");
        // Assert
        AssertTopAndNodes(page, "Normal");
        Assert.Empty(page.FindAll("#node-quality option[value='Mixed']"));
    }

    // A new Miner uses the last top pick even while the top shows Mixed.
    [Fact]
    public async Task TopNode_BiggerAmountWhileMixed_NewMinerIsPure()
    {
        // Arrange
        // Iron Plate 30 and its ore load: CalculatorTests.cs:79-100.
        // Returning to 60 adds ore belt 2: HomeTests.cs:1125-1137.
        var page = await RenderWithAsync(TestItems.IronPlate, "30");
        page.Find("#node-quality").Change("Pure");
        NodeSelects(page, TestItems.IronOre, 1)[0].Change("Impure");
        AssertTopMixed(page);
        Assert.Empty(NodeSelects(page, TestItems.IronOre, 2));
        // Act
        await EnterAmountAsync(page, "60");
        // Assert
        Assert.Equal("Pure",
            Assert.Single(NodeSelects(page, TestItems.IronOre, 2)).GetAttribute("value"));
        Assert.Equal("Impure",
            NodeSelects(page, TestItems.IronOre, 1)[0].GetAttribute("value"));
        Assert.All(NodeSelects(page, TestItems.IronOre, 1).Skip(1),
            node => Assert.Equal("Pure", node.GetAttribute("value")));
        AssertTopMixed(page);
    }

    // Removing the different Miner must update the top in the same render.
    [Fact]
    public async Task TopNode_SmallerAmount_RemovesMixedImmediately()
    {
        // Arrange
        // Amounts 60 and 1, and removal of belt 2: HomeTests.cs:1125-1137.
        var page = await RenderWithAsync(TestItems.IronPlate, "60");
        page.Find("#node-quality").Change("Pure");
        NodeSelects(page, TestItems.IronOre, 2)[0].Change("Impure");
        AssertTopMixed(page);
        // Act
        await EnterAmountAsync(page, "1");
        // Assert
        // Read immediately: no extra event or forced render to fix stale output.
        AssertTopAndNodes(page, "Pure");
        Assert.Single(page.FindAll(".line-node-quality"));
        Assert.Empty(NodeSelects(page, TestItems.IronOre, 2));
        Assert.Empty(page.FindAll("#node-quality option[value='Mixed']"));
    }

    // A different item resets both the remembered top pick and every node.
    [Fact]
    public async Task TopNode_NewItem_ResetsAllToNormal()
    {
        // Arrange
        // Iron Plate 60: HomeTests.cs:1088; Iron Ingot 60: HomeTests.cs:1036.
        var page = await RenderWithAsync(TestItems.IronPlate, "60");
        page.Find("#node-quality").Change("Pure");
        AssertTopAndNodes(page, "Pure");
        // Act
        page.Find("#item").Change(TestItems.IronIngot.Id.ToString());
        // Assert
        AssertTopAndNodes(page, "Normal");
        Assert.Empty(page.FindAll("#node-quality option[value='Mixed']"));
    }

    // Amount and level changes keep the top pick and the remaining node picks.
    [Fact]
    public async Task TopNode_AmountAndLevels_KeepPure()
    {
        // Arrange
        // Screw amounts 100 and 110: HomeTests.cs:1103-1116.
        // Changing either level keeps picks: Spec.md:152.
        var page = await RenderWithAsync(TestItems.Screw, "100");
        page.Find("#node-quality").Change("Pure");
        AssertTopAndNodes(page, "Pure");
        // Act / Assert: check after each change so a later change cannot hide a reset.
        await EnterAmountAsync(page, "110");
        AssertTopAndNodes(page, "Pure");
        page.Find("#belt-level").Change(BeltLevel.Mk2.ToString());
        AssertTopAndNodes(page, "Pure");
        page.Find("#pipe-level").Change(PipeLevel.Mk2.ToString());
        AssertTopAndNodes(page, "Pure");
    }

    // Found by Sol in review round 1 (#45): while the amount is empty the page shows no node, so the top shows the last
    // top pick, not "Mixed". The picks are kept, so the same amount again shows "Mixed" again (Spec.md: no node, and
    // a new amount keeps every pick).
    [Fact]
    public async Task TopNode_AmountCleared_ShowsLastTopPickThenMixedAgain()
    {
        // Arrange: the same two-belt case as TopNode_OneDifferentNode_ShowsDisabledMixed (Iron Plate 60)
        var page = await RenderWithAsync(TestItems.IronPlate, "60");
        page.Find("#node-quality").Change("Pure");
        NodeSelects(page, TestItems.IronOre, 2)[0].Change("Impure");
        AssertTopMixed(page);
        // Act: the user clears the amount
        await EnterAmountAsync(page, "");
        // Assert: no node on the page, so the last top pick, and no Mixed option
        Assert.Empty(page.FindAll(".line-node-quality"));
        Assert.Equal("Pure", page.Find("#node-quality").GetAttribute("value"));
        Assert.Empty(page.FindAll("#node-quality option[value='Mixed']"));
        // Act: the user types the same amount again
        await EnterAmountAsync(page, "60");
        // Assert: the kept picks are back, so Mixed again
        AssertTopMixed(page);
        Assert.Equal("Impure", NodeSelects(page, TestItems.IronOre, 2)[0].GetAttribute("value"));
    }

    // Without nodes, the control remembers a pick for both an empty page and Water.
    [Fact]
    public async Task TopNode_NoNodes_ShowsLastTopPick()
    {
        // Arrange
        var page = RenderLoaded();
        // Act
        page.Find("#node-quality").Change("Pure");
        // Assert
        Assert.Empty(page.FindAll(".line-node-quality"));
        Assert.Equal("Pure", page.Find("#node-quality").GetAttribute("value"));

        // Arrange: selecting Water resets the top; its load is from ManifoldTests.cs:136.
        page.Find("#item").Change(TestItems.Water.Id.ToString());
        await EnterAmountAsync(page, "180");
        // Act
        page.Find("#node-quality").Change("Impure");
        // Assert
        Assert.Empty(page.FindAll(".line-node-quality"));
        Assert.Equal("Impure", page.Find("#node-quality").GetAttribute("value"));
        Assert.Empty(page.FindAll("#node-quality option[value='Mixed']"));
        var makers = View(page).Plan.Output.Makers;
        Assert.NotEmpty(makers);
        Assert.All(makers, maker => Assert.Null(maker.Quality));
    }


//This test is used to test the colours at the start of 100 Screw on Mk.1 (Spec.md, Colours).
    // From issue #44: Iron Ore belt 1 has 1 user (Smelter 1), Iron Ingot belt 1 has 2 (Constructor 1, 2 of Iron Rod),
    // Iron Rod belt 1 has 3 (Constructor 1, 2, 3 of Screw). The splitters first, top to bottom, then the output.
    // Week 9 (#44): the output never gets red (7) by itself (Spec.md, Colours), so it gets 8.
    // The expected result is splitters 1, 2, 3, 4, 5, 6 and the output 8.
    [Fact]
    public async Task Color_Screw100_SplittersFirstThenTheOutput()
    {
        // Arrange and Act: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.Equal([1, 2, 3, 4, 5, 6], SplitterColors(page));
        Assert.Equal(8, View(page).OutputColor);
    }
//End of Color Start Screw Test

//This test is used to test the colours at the start of example 14: the cards of one band left to right.
    // From Spec example 14: Iron Ore belt 1 (Smelter 1, 2), belt 2 (Smelter 3), Iron Ingot belt 1 (Constructor 1, 2),
    // belt 2 (Constructor 3).
    // Week 9 (#44): the output never gets red (7) by itself (Spec.md, Colours), so it gets 8.
    // The expected result is splitters 1, 2, 3, 4, 5, 6 and the output 8.
    [Fact]
    public async Task Color_Example14_CardsLeftToRight()
    {
        // Arrange and Act: pick Iron Plate and type 60
        var page = await RenderWithAsync(TestItems.IronPlate, "60");

        // Assert: what must come out
        Assert.Equal([1, 2, 3, 4, 5, 6], SplitterColors(page));
        Assert.Equal(8, View(page).OutputColor);
    }
//End of Color Start Example 14 Test

//This test is used to test that the input on a machine card has the colour of the splitter that feeds it.
    // 100 Screw: the End of belt of Iron Rod main belt 1 (colour 6) feeds Screw Constructor 3.
    // The expected result is data-color "6" on the Iron Rod input of the card of Screw Constructor 3.
    [Fact]
    public async Task Color_MachineInput_HasTheColorOfItsSplitter()
    {
        // Arrange and Act: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        var input = page.Find($".line-maker[data-machine='{TestItems.Screw.Id}/3'] .tile-in-line");
        Assert.Equal("6", input.GetAttribute("data-color"));
    }
//End of Machine Input Color Test

//This test is used to test a pick for one splitter: 100 Screw, colour 8 for the End of belt of Iron Rod main belt 1.
    // The expected result is only that splitter changes: 1, 2, 3, 4, 5, 8, and the output stays 8 (week 9, #44: it
    // started on 8, not on red 7; a splitter may have the same colour as the output).
    [Fact]
    public async Task Color_PickSplitterColor_ChangesOnlyThatSplitter()
    {
        // Arrange: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Act: the user picks colour 8 in the palette of the 6th splitter line
        PickSplitterColor(page, 5, 8);

        // Assert: what must come out
        Assert.Equal([1, 2, 3, 4, 5, 8], SplitterColors(page));
        Assert.Equal(8, View(page).OutputColor);
    }
//End of Splitter Color Pick Page Test

//This test is used to test a pick for the output: colour 2, which Splitter 1 of Iron Ingot already has (allowed).
    // The expected result is the output 2, the splitters stay 1, 2, 3, 4, 5, 6.
    [Fact]
    public async Task Color_PickOutputColor_AnotherOnesColorIsAllowed()
    {
        // Arrange: pick Screw and type 100
        var page = await RenderWithAsync(TestItems.Screw, "100");

        // Act: the user picks colour 2 in the palette of the output box
        PickOutputColor(page, 2);

        // Assert: what must come out
        Assert.Equal(2, View(page).OutputColor);
        Assert.Equal([1, 2, 3, 4, 5, 6], SplitterColors(page));
    }
//End of Output Color Pick Page Test

//This test is used to test that the pipe level and a node pick keep every colour, picked or not.
    // 100 Screw: colour 8 for the 6th splitter and 2 for the output, then pipe Mk.2 and Pure for the Miner.
    // The expected result is still 1, 2, 3, 4, 5, 8 and the output 2.
    [Fact]
    public async Task Color_PipeLevelAndNodePick_KeepEveryColor()
    {
        // Arrange: pick Screw, type 100, pick two colours
        var page = await RenderWithAsync(TestItems.Screw, "100");
        PickSplitterColor(page, 5, 8);
        PickOutputColor(page, 2);

        // Act: the user picks pipe Mk.2 and Pure for the Miner
        page.Find("#pipe-level").Change(PipeLevel.Mk2.ToString());
        NodeSelects(page, TestItems.IronOre, 1)[0].Change("Pure");

        // Assert: what must come out
        Assert.Equal([1, 2, 3, 4, 5, 8], SplitterColors(page));
        Assert.Equal(2, View(page).OutputColor);
    }
//End of Keep Colors Test

//This test is used to test that a new amount keeps the colour of every splitter that is still there.
    // 100 Screw with colour 8 for the 6th splitter, then the user types 110. No hand numbers: the test compares the
    // colours by their key (line item, item the machine makes, machine number) before and after.
    // The expected result is every key that is still there has the same colour, and the output keeps its colour.
    [Fact]
    public async Task Color_NewAmount_KeepsTheColorsThatAreStillThere()
    {
        // Arrange: pick Screw, type 100, colour 8 for the 6th splitter
        var page = await RenderWithAsync(TestItems.Screw, "100");
        PickSplitterColor(page, 5, 8);
        var before = ColorsByKey(page);
        var outputBefore = View(page).OutputColor;

        // Act: the user types 110
        await EnterAmountAsync(page, "110");

        // Assert: what must come out
        var after = ColorsByKey(page);
        var stillThere = before.Keys.Where(after.ContainsKey).ToList();
        Assert.NotEmpty(stillThere);
        Assert.All(stillThere, key => Assert.Equal(before[key], after[key]));
        Assert.Equal(outputBefore, View(page).OutputColor);
    }
//End of New Amount Colors Test

//This test is used to test a gone splitter: its colour is forgotten, it comes back with the least used colour.
    // Example 14 starts with 1, 2, 3, 4, 5, 6 and the output 8 (week 9, #44: never red 7 by itself). At 30 Iron Plate
    // (2 Constructors, 2 Smelters, 1 Miner) the splitters of Smelter 3 (colour 3) and Constructor 3 (colour 6) are gone.
    // The user picks colour 3 for the first splitter (Smelter 1). Back at 60, Smelter 3's splitter comes first: least
    // used of 3, 2, 4, 5, 8 is 1; then Constructor 3's: least used of 3, 2, 1, 4, 5, 8 is 6.
    // The expected result is 3, 2, 1, 4, 5, 6 and the output 8.
    [Fact]
    public async Task Color_GoneSplitterComesBack_GetsTheLeastUsedColor()
    {
        // Arrange: pick Iron Plate and type 60, then 30
        var page = await RenderWithAsync(TestItems.IronPlate, "60");
        await EnterAmountAsync(page, "30");

        // Act: colour 3 for the first splitter, then 60 again
        PickSplitterColor(page, 0, 3);
        await EnterAmountAsync(page, "60");

        // Assert: what must come out
        Assert.Equal([3, 2, 1, 4, 5, 6], SplitterColors(page));
        Assert.Equal(8, View(page).OutputColor);
    }
//End of Gone Color Test

//This test is used to test that a new item starts again with the palette colours (Spec.md).
    // 100 Screw with colour 8 for the 6th splitter and 2 for the output, then Iron Plate and Screw again.
    // The expected result is 1, 2, 3, 4, 5, 6 and the output 8 again (week 9, #44: never red 7 by itself).
    [Fact]
    public async Task Color_NewItem_StartsAgain()
    {
        // Arrange: pick Screw, type 100, pick two colours
        var page = await RenderWithAsync(TestItems.Screw, "100");
        PickSplitterColor(page, 5, 8);
        PickOutputColor(page, 2);

        // Act: the user picks Iron Plate, then Screw again
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());
        page.Find("#item").Change(TestItems.Screw.Id.ToString());

        // Assert: what must come out
        Assert.Equal([1, 2, 3, 4, 5, 6], SplitterColors(page));
        Assert.Equal(8, View(page).OutputColor);
    }
//End of New Item Colors Test

//This test is used to test the JavaScript of the page: ManifoldView draws the lines (manifold-lines.js), so the page
    // does not load the old belt-lines.js any more. The sticky bar (flow-scroll.js) stays.
    // The expected result is no import of "./js/belt-lines.js", and link in flow-scroll.js is called.
    [Fact]
    public async Task Js_Screw100_NoOldBeltLinesButTheStickyBar()
    {
        // Arrange: a fake flow-scroll.js
        var module = JSInterop.SetupModule("./js/flow-scroll.js");
        module.SetupVoid("link", _ => true).SetVoidResult();

        // Act: pick Screw and type 100
        await RenderWithAsync(TestItems.Screw, "100");

        // Assert: what must come out
        Assert.DoesNotContain(JSInterop.Invocations["import"], import => Equals(import.Arguments[0], "./js/belt-lines.js"));
        Assert.NotEmpty(module.Invocations["link"]);
    }
//End of Page JavaScript Test

    // ===== Week 9 (#44, Jiya's "Show details" switch, tests by Claude; Claude writes the switch too) =====
    // Jiya's answers: a switch "Show details" in the top panel next to Pipe level, off at the start. It shows or hides
    // the merger list and the splitter list of every card (ManifoldView gets it as ShowDetails). A new item, a new
    // amount or a new level keeps it; a reload starts off again (nothing is saved).

//This test is used to test the place and the start of the switch.
    // The expected result: a checkbox #show-details with the label "Show details", in the form field right after the
    // Node quality field (#45 put Node quality right after Pipe level), and it is off.
    [Fact]
    public void Details_Switch_AfterNodeQualityAndStartsOff()
    {
        // Arrange and Act: draw the page with the recipes loaded
        var page = RenderLoaded();

        // Assert: what must come out
        var fields = page.FindAll(".form-field").ToList();
        var nodeField = fields.Single(field => field.QuerySelector("#node-quality") is not null);
        var detailsField = fields[fields.IndexOf(nodeField) + 1];
        var toggle = detailsField.QuerySelector("#show-details");
        Assert.NotNull(toggle);
        Assert.Equal("checkbox", toggle.GetAttribute("type"));
        Assert.False(toggle.HasAttribute("checked"));
        Assert.Equal("Show details", Squeeze(detailsField.QuerySelector("label[for='show-details']")!.TextContent));
    }
//End of Details Switch Test

//This test is used to test that the switch goes down to the manifold.
    // The expected result: ShowDetails of ManifoldView is false at the start, and true after the switch is turned on.
    [Fact]
    public async Task Details_SwitchOn_TheManifoldShowsTheDetails()
    {
        // Arrange: 100 Screw on Mk.1
        var page = await RenderWithAsync(TestItems.Screw, "100");
        Assert.False(View(page).ShowDetails);

        // Act: the user turns the switch on
        page.Find("#show-details").Change(true);

        // Assert: what must come out
        Assert.True(View(page).ShowDetails);
    }
//End of Details On Test

//This test is used to test that the switch stays on after a new item, a new amount and new levels.
    // The expected result: ShowDetails is still true after each change.
    [Fact]
    public async Task Details_NewItemAmountAndLevels_KeepTheSwitch()
    {
        // Arrange: 100 Screw on Mk.1, the switch on
        var page = await RenderWithAsync(TestItems.Screw, "100");
        page.Find("#show-details").Change(true);

        // Act and Assert: a new item, a new amount, a new belt level and a new pipe level
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());
        await EnterAmountAsync(page, "60");
        Assert.True(View(page).ShowDetails);
        page.Find("#belt-level").Change(BeltLevel.Mk2.ToString());
        page.Find("#pipe-level").Change(PipeLevel.Mk2.ToString());
        Assert.True(View(page).ShowDetails);
    }
//End of Details Kept Test

    [Fact]
    public async Task Performance_PresentationChangesReuseTheProductionPlan()
    {
        var page = await RenderWithAsync(TestItems.Screw, "100");
        var plan = View(page).Plan;
        page.FindComponent<ThemeToggle>().Find("button").Click();
        Assert.Same(plan, View(page).Plan);
        page.Find("#show-details").Change(true);
        Assert.Same(plan, View(page).Plan);
        PickOutputColor(page, 2);
        Assert.Same(plan, View(page).Plan);
        PickSplitterColor(page, 0, 8);
        Assert.Same(plan, View(page).Plan);
    }

    [Fact]
    public async Task Performance_CalculationChangesInvalidateTheCachedPlan()
    {
        var page = await RenderWithAsync(TestItems.Screw, "100");
        var plan = View(page).Plan;
        await EnterAmountAsync(page, "120");
        Assert.NotSame(plan, View(page).Plan);
        plan = View(page).Plan;
        page.Find("#belt-level").Change("Mk2");
        Assert.NotSame(plan, View(page).Plan);
        plan = View(page).Plan;
        page.Find(".line-node-quality").Change("Pure");
        Assert.NotSame(plan, View(page).Plan);
    }

    [Fact]
    public async Task Performance_OversizedPlanShowsAnErrorAndCanBeCorrected()
    {
        var page = await RenderWithAsync(TestItems.IronOre, "2147483647");
        Assert.Contains("lower the amount", page.Find(".plan-error[role='alert']").TextContent);
        Assert.Empty(page.FindComponents<ManifoldView>());

        await EnterAmountAsync(page, "60");

        Assert.Empty(page.FindAll(".plan-error"));
        Assert.Single(View(page).Plan.Output.Makers);
    }

    [Fact]
    public async Task Performance_OversizedPlanDoesNotLinkAMissingScrollArea()
    {
        var module = JSInterop.SetupModule("./js/flow-scroll.js");
        module.SetupVoid("link", _ => true).SetVoidResult();
        await RenderWithAsync(TestItems.IronOre, "2147483647");
        Assert.Empty(module.Invocations["link"]);
    }

    // ===== Miner level (tests drafted by Sol 6.1, placed by Claude) =====

//This test is used to test the single Miner level dropdown before an item is chosen.
    // The expected result is three options, Mk1 selected, and a label inside the form bar after Pipe level.
    [Fact]
    public void MinerLevel_ThreeOptionsInOrder_StartsOnMk1InFormBar()
    {
        // Arrange and Act
        var page = RenderLoaded();

        // Assert
        var select = Assert.Single(page.FindAll("#miner-level"));
        Assert.Equal(["Mk1", "Mk2", "Mk3"],
            select.QuerySelectorAll("option").Select(option => option.GetAttribute("value")));
        Assert.Equal(["Mk.1", "Mk.2", "Mk.3"],
            select.QuerySelectorAll("option").Select(option => option.TextContent.Trim()));
        Assert.Equal("Mk1", select.GetAttribute("value"));
        Assert.Equal("Miner level",
            page.Find(".form-bar label.field-label[for='miner-level']").TextContent.Trim());
        Assert.NotNull(page.Find(".form-bar").QuerySelector("#miner-level"));
        Assert.Equal(["pipe-level", "miner-level"],
            page.FindAll(".form-bar select")
                .Where(element => element.Id is "pipe-level" or "miner-level")
                .Select(element => element.Id));
    }
//End of Miner Level Dropdown Test

//This test is used to test that one Miner level pick changes every ore live.
    // The expected result is 6 Miners becoming 4, with 4 Foundries unchanged.
    // recipes.json: 180 Steel needs 180 Iron Ore and 180 Coal, with 180 / 45 = 4 Foundries.
    // recipes.json: both ores are 30/min. Normal Mk1 = 60, Mk2 = 120.
    // Each ore needs 3 Mk1 Miners or 2 Mk2 Miners. Mk6 carries 1200/min.
    [Fact]
    public async Task MinerLevel_PickMk2_ChangesAllMinersAndTotalLive()
    {
        // Arrange
        var page = await RenderWithAsync(TestItems.SteelIngot, "180");
        PickBeltLevel(page, BeltLevel.Mk6);
        Assert.Contains("6 Miner Mk.1", MachineTotalTexts(page));

        // Act
        page.Find("#miner-level").Change("Mk2");

        // Assert
        Assert.Equal(["4 Foundry", "4 Miner Mk.2"], MachineTotalTexts(page).Order());
        var oreLines = View(page).Plan.MainLines
            .Where(line => line.Item == TestItems.IronOre || line.Item == TestItems.Coal).ToList();
        Assert.Equal(2, oreLines.Count);
        Assert.All(oreLines, line =>
        {
            Assert.Equal(2, line.Makers.Count);
            Assert.All(line.Makers, maker => Assert.Equal(Machine.Miner, maker.Machine));
        });
    }
//End of Live Miner Level Test

//This test is used to test that a Miner level pick keeps different node picks.
    // The expected result is Iron Ore still Impure then Normal, and Coal still Pure.
    // recipes.json: 90 Steel needs 90 of each ore.
    // Mk1 Iron: 30 + 60 = 90; Mk2 Iron: 60 + 30 = 90 (last use 0.25).
    // Pure Coal: Mk1 output 120, Mk2 output 240; one Miner is enough at either level.
    [Fact]
    public async Task MinerLevel_PickMk2_KeepsNodePicks()
    {
        // Arrange
        var page = await RenderWithAsync(TestItems.SteelIngot, "90");
        PickBeltLevel(page, BeltLevel.Mk6);
        NodeSelects(page, TestItems.IronOre, 1)[0].Change("Impure");
        NodeSelects(page, TestItems.Coal, 1)[0].Change("Pure");

        // Act
        page.Find("#miner-level").Change("Mk2");

        // Assert
        Assert.Equal(["Impure", "Normal"],
            NodeSelects(page, TestItems.IronOre, 1).Select(select => select.GetAttribute("value")));
        Assert.Equal("Pure",
            Assert.Single(NodeSelects(page, TestItems.Coal, 1)).GetAttribute("value"));
        var iron = View(page).Plan.MainLines.Single(line => line.Item == TestItems.IronOre);
        var coal = View(page).Plan.MainLines.Single(line => line.Item == TestItems.Coal);
        Assert.Equal([NodeQuality.Impure, NodeQuality.Normal],
            iron.Makers.Select(maker => maker.Quality!.Value));
        Assert.Equal(NodeQuality.Pure, Assert.Single(coal.Makers).Quality);
        Assert.Equal(0.25, iron.Makers[1].Tile.Use, 6);
        Assert.Equal(0.375, coal.Makers[0].Tile.Use, 6);
    }
//End of Miner Level Keeps Nodes Test

//This test is used to test that amount, item, belt and pipe changes keep the Miner level.
    // The expected result is Mk3 after each change, and the new plan uses it.
    // recipes.json: Normal Mk3 = 30 * 2 * 4 = 240/min.
    // 240 Ingots need 1 Miner; 480 need 2; 240 Plates need 360 Ore and 2 Miners.
    // Both Mk6 (1200) and Mk5 (780) are above 240/min.
    [Fact]
    public async Task MinerLevel_NewAmountItemBeltAndPipe_KeepLevel()
    {
        // Arrange
        var page = await RenderWithAsync(TestItems.IronIngot, "240");
        PickBeltLevel(page, BeltLevel.Mk6);
        page.Find("#miner-level").Change("Mk3");
        Assert.Contains("1 Miner Mk.3", MachineTotalTexts(page));

        // Act: change the amount
        await EnterAmountAsync(page, "480");

        // Assert
        Assert.Equal("Mk3", page.Find("#miner-level").GetAttribute("value"));
        Assert.Contains("2 Miner Mk.3", MachineTotalTexts(page));

        // Act: change the item and amount
        page.Find("#item").Change(TestItems.IronPlate.Id.ToString());
        Assert.Equal("Mk3", page.Find("#miner-level").GetAttribute("value"));
        await EnterAmountAsync(page, "240");

        // Assert
        Assert.Contains("2 Miner Mk.3", MachineTotalTexts(page));
        Assert.Equal("Mk3", page.Find("#miner-level").GetAttribute("value"));

        // Act: change the belt, then the pipe
        PickBeltLevel(page, BeltLevel.Mk5);
        Assert.Equal("Mk3", page.Find("#miner-level").GetAttribute("value"));
        page.Find("#pipe-level").Change("Mk2");

        // Assert
        Assert.Equal("Mk3", page.Find("#miner-level").GetAttribute("value"));
        Assert.Equal(MinerLevel.Mk3, View(page).Levels!.Miner);
        Assert.Contains("2 Miner Mk.3", MachineTotalTexts(page));
    }
//End of Miner Level Is Kept Test

//This test is used to test that Miner cards keep their names and only their node dropdown.
    // The expected result is "Miner 1", "Miner 2", and no Miner level dropdown on either card.
    // recipes.json: Normal Mk2 = 30 * 2 * 2 = 120/min.
    // Load 180 on Mk6 needs two Miners, producing 120 and 60.
    [Fact]
    public async Task MinerLevel_Cards_KeepNumberedNamesAndOnlyNodeDropdowns()
    {
        // Arrange
        var page = await RenderWithAsync(TestItems.IronOre, "180");
        PickBeltLevel(page, BeltLevel.Mk6);

        // Act
        page.Find("#miner-level").Change("Mk2");

        // Assert
        var line = page.Find($".line-slot[data-line='{TestItems.IronOre.Id}/1']");
        var makers = line.QuerySelectorAll(".line-maker");
        Assert.Equal(2, makers.Length);
        Assert.Equal(["Miner 1", "Miner 2"],
            makers.Select(maker => Squeeze(maker.QuerySelector(".tile-name")!.TextContent)));
        Assert.All(makers, maker =>
        {
            var select = Assert.Single(maker.QuerySelectorAll("select"));
            Assert.True(select.ClassList.Contains("line-node-quality"));
            Assert.Equal(["Impure", "Normal", "Pure"],
                select.QuerySelectorAll("option").Select(option => option.GetAttribute("value")));
        });
        Assert.EndsWith("Miner 2",
            Squeeze(Assert.Single(line.QuerySelectorAll(".merger-maker")).TextContent));
        Assert.Single(page.FindAll("#miner-level"));
        Assert.Contains("2 Miner Mk.2", MachineTotalTexts(page));
    }
//End of Miner Card Names Test
}
