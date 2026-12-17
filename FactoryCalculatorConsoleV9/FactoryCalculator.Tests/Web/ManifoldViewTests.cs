// These tests were written by Claude (week 9, #44, step 7a part 2). Claude also writes ManifoldView.razor (layout).
// Spec.md (Web Page, Manifold for every item): one band per item on the way, one under the other. The ores and the raw
// fluids are at the top, the item you asked for is at the bottom; a band is always below every item it needs.
// The output box is at the bottom. The bands, their lines and the output box are in the same box, so they move together.
// The cards use Jiya's BeltText (LineName, Splitter, Merger, OutputWarning, step 6c).
// ManifoldView is a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] ManifoldPlan Plan                          the plan of Jiya's Manifold.Plan
//   [Parameter] LineLevels Levels                          for the loads and the output warning
//   [Parameter] Func<Item, Machine> MachineOf              given on to every card (like ItemBand)
//   [Parameter] Func<Item, Item, int, int>? ColorOf        given on to every card (like ItemBand)
//   [Parameter] int OutputColor                            the colour of the output box
//   [Parameter] EventCallback<LineNodePick> OnNodeChanged, EventCallback<LineColorPick> OnSplitterColorChanged,
//               EventCallback<int> OnOutputColorChanged    the picks, up from the cards and the output box
// The band order: Plan.MainLines is in the order of Manifold.ItemOrder (the output's first input first, the ores last),
// so the view takes the items of MainLines in that order and turns it around. The output band is the last band.
// CSS classes the tests look for:
//   .manifold          the box: the bands, then the output box, then the line layer
//   .manifold-lines    the line layer (an <svg>), drawn by wwwroot/js/manifold-lines.js
// The JavaScript: the view imports "./js/manifold-lines.js" one time, calls draw(.manifold) after every render,
// and stop() when it closes. The drawing itself is checked in the browser.
// Numbers: hand example 14 (Jiya's): 60 Iron Plate on Mk.1.
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;
using Microsoft.AspNetCore.Components;

namespace FactoryCalculator.Tests.Web;

public class ManifoldViewTests : BunitContext
{
    // Hand example 14 (60 Iron Plate on Mk.1). The output: Constructor 1, 2, 3 of Iron Plate (20 each).
    private static readonly MainLine IronPlateOutput = new(TestItems.IronPlate, 1, 60,
        [new LineMaker(Machine.Constructor, null, new MachineTile(1, 1.0, [new RecipeInput(TestItems.IronIngot, 30)], 20)),
         new LineMaker(Machine.Constructor, null, new MachineTile(2, 1.0, [new RecipeInput(TestItems.IronIngot, 30)], 20)),
         new LineMaker(Machine.Constructor, null, new MachineTile(3, 1.0, [new RecipeInput(TestItems.IronIngot, 30)], 20))],
        []);

    // Iron Ingot main belt 1 (Smelter 1, 2 → Constructor 1, 2) and 2 (Smelter 3 → Constructor 3).
    private static readonly MainLine IronIngotBelt1 = new(TestItems.IronIngot, 1, 60,
        [new LineMaker(Machine.Smelter, null, new MachineTile(1, 1.0, [new RecipeInput(TestItems.IronOre, 30)], 30)),
         new LineMaker(Machine.Smelter, null, new MachineTile(2, 1.0, [new RecipeInput(TestItems.IronOre, 30)], 30))],
        [new LineUser(TestItems.IronPlate, 1, 30), new LineUser(TestItems.IronPlate, 2, 30)]);
    private static readonly MainLine IronIngotBelt2 = new(TestItems.IronIngot, 2, 30,
        [new LineMaker(Machine.Smelter, null, new MachineTile(3, 1.0, [new RecipeInput(TestItems.IronOre, 30)], 30))],
        [new LineUser(TestItems.IronPlate, 3, 30)]);

    // Iron Ore main belt 1 (Miner 1 → Smelter 1, 2) and 2 (Miner 2, Use 0.5 → Smelter 3).
    private static readonly MainLine IronOreBelt1 = new(TestItems.IronOre, 1, 60,
        [new LineMaker(Machine.Miner, NodeQuality.Normal, new MachineTile(1, 1.0, [], 60))],
        [new LineUser(TestItems.IronIngot, 1, 30), new LineUser(TestItems.IronIngot, 2, 30)]);
    private static readonly MainLine IronOreBelt2 = new(TestItems.IronOre, 2, 30,
        [new LineMaker(Machine.Miner, NodeQuality.Normal, new MachineTile(2, 0.5, [], 30))],
        [new LineUser(TestItems.IronIngot, 3, 30)]);

    // The plan of example 14: MainLines in the order of ItemOrder (Iron Ingot, then Iron Ore). The totals are not shown here.
    private static readonly ManifoldPlan Example14 = new(TestItems.IronPlate, 60, IronPlateOutput,
        [IronIngotBelt1, IronIngotBelt2, IronOreBelt1, IronOreBelt2], new CalculationResult([], []));

    // Smelter for Iron Ingot, Constructor for everything else here.
    private static Machine MachineOf(Item item) => item == TestItems.IronIngot ? Machine.Smelter : Machine.Constructor;

    // The fake manifold-lines.js: every test can see the calls to draw and stop.
    private readonly BunitJSModuleInterop lines;

    public ManifoldViewTests()
    {
        lines = JSInterop.SetupModule("./js/manifold-lines.js");
        lines.SetupVoid("draw", _ => true).SetVoidResult();
        lines.SetupVoid("stop").SetVoidResult();
    }

    // Draws the manifold of this plan on Mk.1, with output colour 4.
    private IRenderedComponent<ManifoldView> RenderView(ManifoldPlan plan)
    {
        return Render<ManifoldView>(parameters => parameters
            .Add(p => p.Plan, plan)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.OutputColor, 4));
    }

//This test is used to test the order of the bands of example 14: the ore at the top, the output at the bottom.
    // The expected result is 3 bands: Iron Ore, Iron Ingot, Iron Plate.
    [Fact]
    public void Bands_Example14_OreOnTopOutputAtTheBottom()
    {
        // Arrange and Act: draw the manifold of example 14
        var component = RenderView(Example14);

        // Assert: what must come out
        var bands = component.FindComponents<ItemBand>();
        Assert.Equal([TestItems.IronOre, TestItems.IronIngot, TestItems.IronPlate], bands.Select(band => band.Instance.Item));
    }
//End of Band Order Test

//This test is used to test that the main belts of one item are in ONE band, and the output band has only the output line.
    // The expected result is 2 Iron Ore lines, 2 Iron Ingot lines, and the output line in the Iron Plate band.
    [Fact]
    public void Bands_Example14_EveryItemOneBandWithAllItsLines()
    {
        // Arrange and Act: draw the manifold of example 14
        var component = RenderView(Example14);

        // Assert: what must come out
        var bands = component.FindComponents<ItemBand>();
        Assert.Equal([IronOreBelt1, IronOreBelt2], bands[0].Instance.Lines);
        Assert.Equal([IronIngotBelt1, IronIngotBelt2], bands[1].Instance.Lines);
        Assert.Same(IronPlateOutput, Assert.Single(bands[2].Instance.Lines));
    }
//End of One Band Per Item Test

//This test is used to test the band order of Rotor (Spec.md: Iron Ore, Iron Ingot, Iron Rod, Screw, Rotor).
    // MainLines come in the order of ItemOrder: Screw, Iron Rod, Iron Ingot, Iron Ore (one line each, made by hand,
    // only the order matters here). The expected result is that order turned around, then Rotor.
    [Fact]
    public void Bands_Rotor_EveryBandIsBelowTheItemsItNeeds()
    {
        // Arrange: a plan with one empty line per item, in the order of ItemOrder
        MainLine Line(Item item) => new(item, 1, 0, [], []);
        var plan = new ManifoldPlan(TestItems.Rotor, 6, Line(TestItems.Rotor),
            [Line(TestItems.Screw), Line(TestItems.IronRod), Line(TestItems.IronIngot), Line(TestItems.IronOre)], new CalculationResult([], []));

        // Act: draw it
        var component = RenderView(plan);

        // Assert: what must come out
        Assert.Equal([TestItems.IronOre, TestItems.IronIngot, TestItems.IronRod, TestItems.Screw, TestItems.Rotor],
            component.FindComponents<ItemBand>().Select(band => band.Instance.Item));
    }
//End of Rotor Band Order Test

//This test is used to test the parts of the box: the bands, then the output box, then the line layer, all in .manifold.
    // The expected result is: item-band x 3, output-box, manifold-lines.
    [Fact]
    public void Parts_BandsThenOutputBoxThenTheLineLayer()
    {
        // Arrange and Act: draw the manifold of example 14
        var component = RenderView(Example14);

        // Assert: what must come out
        Assert.Equal(["item-band", "item-band", "item-band", "output-box", "manifold-lines"],
            component.Find(".manifold").Children.Select(part => part.ClassList[0]));
    }
//End of Box Parts Test

//This test is used to test the output box: the output line of the plan, the levels and the output colour.
    // The expected result is one OutputBox with Iron Plate output, Mk.1 and colour 4.
    [Fact]
    public void Output_HasTheOutputLineAndItsColor()
    {
        // Arrange and Act: draw the manifold of example 14
        var component = RenderView(Example14);

        // Assert: what must come out
        var box = component.FindComponent<OutputBox>();
        Assert.Same(IronPlateOutput, box.Instance.Output);
        Assert.Equal(TestLevels.BeltMk1PipeMk1, box.Instance.Levels);
        Assert.Equal(4, box.Instance.Color);
    }
//End of Output Box Test

//This test is used to test that the picks go up: a node pick in a band and a colour pick in the output box.
    // The user picks Pure for the Miner of Iron Ore main belt 2, then colour 2 for the output.
    // The expected result is one LineNodePick (Iron Ore, 2, 1, Pure) and one output colour 2.
    [Fact]
    public void Picks_NodeAndOutputColor_GoUp()
    {
        // Arrange: draw example 14 and keep every pick
        var nodePicks = new List<LineNodePick>();
        var outputPicks = new List<int>();
        var component = Render<ManifoldView>(parameters => parameters
            .Add(p => p.Plan, Example14)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.OutputColor, 4)
            .Add(p => p.OnNodeChanged, (LineNodePick pick) => nodePicks.Add(pick))
            .Add(p => p.OnOutputColorChanged, (int pick) => outputPicks.Add(pick)));

        // Act: the user picks Pure in the second dropdown, then colour 2 in the palette of the output box
        component.FindAll(".line-node-quality")[1].Change("Pure");
        component.Find(".output-box .color-dot").Click();
        component.FindAll(".output-box .color-swatch")[1].Click();

        // Assert: what must come out
        Assert.Equal([new LineNodePick(TestItems.IronOre, 2, 1, NodeQuality.Pure)], nodePicks);
        Assert.Equal([2], outputPicks);
    }
//End of Picks Test

//This test is used to test that the view asks manifold-lines.js to draw after it is drawn.
    // The expected result is a call to draw, with the .manifold element.
    [Fact]
    public void Js_AfterRender_CallsDrawWithTheBox()
    {
        // Arrange and Act: draw the manifold of example 14
        RenderView(Example14);

        // Assert: what must come out
        var draws = lines.Invocations["draw"];
        Assert.NotEmpty(draws);
        Assert.IsType<ElementReference>(draws[^1].Arguments[0]);
    }
//End of Draw Test

//This test is used to test that manifold-lines.js is loaded one time, and draw is called again after a new render.
    // The expected result is one import, and more draws after the output colour changes.
    [Fact]
    public void Js_NewRender_ImportsOnceAndDrawsAgain()
    {
        // Arrange: draw the manifold of example 14
        var component = RenderView(Example14);
        var drawsBefore = lines.Invocations["draw"].Count;

        // Act: the page gives a new output colour
        component.Render(parameters => parameters.Add(p => p.OutputColor, 6));

        // Assert: what must come out
        Assert.Single(JSInterop.Invocations["import"], import => Equals(import.Arguments[0], "./js/manifold-lines.js"));
        Assert.True(lines.Invocations["draw"].Count > drawsBefore, "no new drawing after the new render");
    }
//End of Import Once Test

//This test is used to test that the view stops the drawing when it closes (the page switches to another item, ...).
    // The expected result is one call to stop.
    [Fact]
    public async Task Js_Closed_CallsStop()
    {
        // Arrange: draw the manifold of example 14
        RenderView(Example14);

        // Act: close it
        await DisposeComponentsAsync();

        // Assert: what must come out
        Assert.Single(lines.Invocations["stop"]);
    }
//End of Stop Test

//This test is used to test the "Show details" switch (week 9, #44): the view gives it on to every band,
    // also to the band of the output.
    // The expected result: with ShowDetails on, all 5 cards of example 14 have the class line-card--details
    // (Iron Ore belt 1 and 2, Iron Ingot belt 1 and 2, the Iron Plate output).
    [Fact]
    public void Details_On_GoesToEveryCardAlsoTheOutput()
    {
        // Arrange and Act: draw the manifold of example 14 with ShowDetails on
        var component = Render<ManifoldView>(parameters => parameters
            .Add(p => p.Plan, Example14)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.ShowDetails, true));

        // Assert: what must come out
        var cards = component.FindAll(".line-card");
        Assert.Equal(5, cards.Count);
        Assert.All(cards, card => Assert.Contains("line-card--details", card.ClassList));
    }
//End of View Details Test

    [Fact]
    public void Performance_ColorChangesDoNotRequestNewGeometry()
    {
        var component = RenderView(Example14);
        component.Render(parameters => parameters.Add(p => p.OutputColor, 6));
        Assert.False(Assert.IsType<bool>(lines.Invocations["draw"][^1].Arguments[1]));
    }

    [Fact]
    public void Performance_UnchangedParametersDoNotRenderTheDiagramAgain()
    {
        var component = RenderView(Example14);
        var before = lines.Invocations["draw"].Count;
        component.Render();
        Assert.Equal(before, lines.Invocations["draw"].Count);
    }

    [Fact]
    public void Performance_NewCallbacksReachTheRetainedCards()
    {
        var component = RenderView(Example14);
        var picks = new List<int>();
        component.Render(parameters => parameters.Add(p => p.OnOutputColorChanged, (int color) => picks.Add(color)));
        component.Find(".output-box .color-dot").Click();
        component.FindAll(".output-box .color-swatch")[1].Click();
        Assert.Equal([2], picks);
    }

    [Fact]
    public void Performance_OutputColorDoesNotRenderMachineCardsOrLookUpRecipes()
    {
        var lookups = 0;
        var component = Render<ManifoldView>(parameters => parameters
            .Add(p => p.Plan, Example14)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, item => { lookups++; return MachineOf(item); })
            .Add(p => p.ColorOf, (_, _, _) => 1)
            .Add(p => p.OutputColor, 4));
        var cards = component.FindComponents<MainLineCard>();
        var tiles = component.FindComponents<MachineTileCard>();
        var cardRenders = cards.Select(card => card.RenderCount).ToArray();
        var tileRenders = tiles.Select(tile => tile.RenderCount).ToArray();
        lookups = 0;

        component.Render(parameters => parameters.Add(p => p.OutputColor, 6));

        Assert.Equal(cardRenders, cards.Select(card => card.RenderCount));
        Assert.Equal(tileRenders, tiles.Select(tile => tile.RenderCount));
        Assert.Equal(0, lookups);
        Assert.Equal("6", component.Find(".output-box").GetAttribute("data-color"));
        Assert.False(Assert.IsType<bool>(lines.Invocations["draw"][^1].Arguments[1]));
    }

    [Fact]
    public void Performance_OneSplitterColorOnlyRendersItsMachineInputAndRelatedLines()
    {
        var pickedColor = 1;
        var component = Render<ManifoldView>(parameters => parameters
            .Add(p => p.Plan, Example14)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.ColorOf, (item, makes, number) =>
                item == TestItems.IronIngot && makes == TestItems.IronPlate && number == 1 ? pickedColor : 1));
        var cards = component.FindComponents<MainLineCard>();
        var tiles = component.FindComponents<MachineTileCard>();
        var cardRenders = cards.Select(card => card.RenderCount).ToArray();
        var tileRenders = tiles.Select(tile => tile.RenderCount).ToArray();

        pickedColor = 7;
        component.Render(parameters => parameters.Add(p => p.ColorRevision, 1));

        for (var index = 0; index < cards.Count; index++)
        {
            var related = ReferenceEquals(cards[index].Instance.Line, IronIngotBelt1) ||
                ReferenceEquals(cards[index].Instance.Line, IronPlateOutput);
            // bUnit also counts render batches from a card's children.
            if (related) Assert.True(cards[index].RenderCount > cardRenders[index]);
            else Assert.Equal(cardRenders[index], cards[index].RenderCount);
        }
        for (var index = 0; index < tiles.Count; index++)
        {
            var target = ReferenceEquals(tiles[index].Instance.Tile, IronPlateOutput.Makers[0].Tile);
            Assert.Equal(tileRenders[index] + (target ? 1 : 0), tiles[index].RenderCount);
        }
        var source = cards.Single(card => ReferenceEquals(card.Instance.Line, IronIngotBelt1));
        Assert.Equal("7", source.Find(".line-splitter").GetAttribute("data-color"));
        var targetTile = tiles.Single(tile => ReferenceEquals(tile.Instance.Tile, IronPlateOutput.Makers[0].Tile));
        Assert.Equal("7", targetTile.Find(".tile-in-line").GetAttribute("data-color"));
        Assert.False(Assert.IsType<bool>(lines.Invocations["draw"][^1].Arguments[1]));
    }

    [Fact]
    public void Performance_RetainedCardsUseNewNodeAndSplitterCallbacks()
    {
        var component = Render<ManifoldView>(parameters => parameters
            .Add(p => p.Plan, Example14)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.ColorOf, (_, _, _) => 1));
        component.Render(parameters => parameters.Add(p => p.OutputColor, 6));
        var nodes = new List<LineNodePick>();
        var colors = new List<LineColorPick>();

        component.Render(parameters => parameters
            .Add(p => p.OnNodeChanged, (LineNodePick pick) => nodes.Add(pick))
            .Add(p => p.OnSplitterColorChanged, (LineColorPick pick) => colors.Add(pick)));
        component.Find(".line-node-quality").Change("Pure");
        component.Find(".line-splitter .color-dot").Click();
        component.FindAll(".line-splitter .color-swatch")[6].Click();

        Assert.Equal([new LineNodePick(TestItems.IronOre, 1, 1, NodeQuality.Pure)], nodes);
        Assert.Equal([new LineColorPick(TestItems.IronOre, TestItems.IronIngot, 1, 7)], colors);
    }

    [Fact]
    public void Performance_NewPlanStillUpdatesRetainedMachineCards()
    {
        var component = RenderView(Example14);
        var output = IronPlateOutput with
        {
            Makers = [IronPlateOutput.Makers[0] with { Tile = IronPlateOutput.Makers[0].Tile with { Use = 0.5 } }]
        };

        component.Render(parameters => parameters.Add(p => p.Plan, Example14 with { Output = output }));

        var band = component.FindComponents<ItemBand>().Single(band => band.Instance.Item == TestItems.IronPlate);
        Assert.Single(band.FindComponents<MachineTileCard>());
        Assert.Equal("50%", band.Find(".tile-use").TextContent.Trim());
        Assert.True(Assert.IsType<bool>(lines.Invocations["draw"][^1].Arguments[1]));
    }
}
