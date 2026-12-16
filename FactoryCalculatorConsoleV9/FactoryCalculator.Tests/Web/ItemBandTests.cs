// These tests were written by Claude (week 9, #44, step 7a). Claude also writes ItemBand.razor (layout).
// Spec.md (Web Page, Manifold for every item): a band shows the name of its item and one main belt card per main belt
// of that item, side by side, in belt order. The cards use Jiya's BeltText.LineName, Splitter and Merger, so these tests
// are red until Jiya's step 6c.
// ItemBand is a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] Item Item                                      the item of the band
//   [Parameter] List<MainLine> Lines                           the main lines of that item (from ManifoldPlan)
//   and the same Levels, MachineOf, ColorOf, OnNodeChanged and OnSplitterColorChanged as MainLineCard:
//   the band gives them on to every card.
// CSS classes the tests look for:
//   .item-band        the band, with data-item="item id"
//   .item-band-name   the name of the item, like "Iron Ingot"
//   .item-band-lines  the row of MainLineCards
// Numbers: hand example 14 (Jiya's): 60 Iron Plate on Mk.1.
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class ItemBandTests : BunitContext
{
    // Hand example 14: Iron Ingot main belt 1 (Smelter 1 and 2, users Constructor 1 and 2 of Iron Plate, 60)
    // and Iron Ingot main belt 2 (Smelter 3, user Constructor 3 of Iron Plate, 30).
    private static readonly MainLine IronIngotBelt1 = new(TestItems.IronIngot, 1, 60,
        [new LineMaker(Machine.Smelter, null, new MachineTile(1, 1.0, [new RecipeInput(TestItems.IronOre, 30)], 30)),
         new LineMaker(Machine.Smelter, null, new MachineTile(2, 1.0, [new RecipeInput(TestItems.IronOre, 30)], 30))],
        [new LineUser(TestItems.IronPlate, 1, 30), new LineUser(TestItems.IronPlate, 2, 30)]);
    private static readonly MainLine IronIngotBelt2 = new(TestItems.IronIngot, 2, 30,
        [new LineMaker(Machine.Smelter, null, new MachineTile(3, 1.0, [new RecipeInput(TestItems.IronOre, 30)], 30))],
        [new LineUser(TestItems.IronPlate, 3, 30)]);

    // Hand example 14: Iron Ore main belt 1 (Miner 1, Normal, 60) and 2 (Miner 2, Normal, Use 0.5, 30).
    private static readonly MainLine IronOreBelt1 = new(TestItems.IronOre, 1, 60,
        [new LineMaker(Machine.Miner, NodeQuality.Normal, new MachineTile(1, 1.0, [], 60))],
        [new LineUser(TestItems.IronIngot, 1, 30), new LineUser(TestItems.IronIngot, 2, 30)]);
    private static readonly MainLine IronOreBelt2 = new(TestItems.IronOre, 2, 30,
        [new LineMaker(Machine.Miner, NodeQuality.Normal, new MachineTile(2, 0.5, [], 30))],
        [new LineUser(TestItems.IronIngot, 3, 30)]);

    // Iron Plate is made by a Constructor (the only users in these tests).
    private static Machine MachineOf(Item item) => Machine.Constructor;

    // Draws one band with these lines on Mk.1.
    private IRenderedComponent<ItemBand> RenderBand(Item item, List<MainLine> lines)
    {
        return Render<ItemBand>(parameters => parameters
            .Add(p => p.Item, item)
            .Add(p => p.Lines, lines)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf));
    }

//This test is used to test the name of the band: the name of its item.
    // The expected result is "Iron Ingot", and data-item is the id of Iron Ingot.
    [Fact]
    public void Name_IronIngotBand_IronIngot()
    {
        // Arrange and Act: draw the Iron Ingot band of example 14
        var component = RenderBand(TestItems.IronIngot, [IronIngotBelt1, IronIngotBelt2]);

        // Assert: what must come out
        Assert.Equal("Iron Ingot", component.Find(".item-band-name").TextContent.Trim());
        Assert.Equal(TestItems.IronIngot.Id.ToString(), component.Find(".item-band").GetAttribute("data-item"));
    }
//End of Band Name Test

//This test is used to test that the band has one card per main belt, in number order.
    // The lines are given as belt 2, belt 1 on purpose.
    // The expected result is 2 cards: "Iron Ingot main belt 1", then "Iron Ingot main belt 2".
    [Fact]
    public void Lines_TwoBelts_OneCardEachInNumberOrder()
    {
        // Arrange and Act: draw the Iron Ingot band with belt 2 first
        var component = RenderBand(TestItems.IronIngot, [IronIngotBelt2, IronIngotBelt1]);

        // Assert: what must come out
        var cards = component.FindComponents<MainLineCard>();
        Assert.Equal([1, 2], cards.Select(card => card.Instance.Line.Number));
        Assert.Equal(["Iron Ingot main belt 1", "Iron Ingot main belt 2"],
            component.FindAll(".line-name").Select(name => name.TextContent.Trim()));
    }
//End of Cards In Order Test

//This test is used to test that the cards are inside the row of the band.
    // The expected result is: the band has the name, then the row; the row has the 2 cards (.line-slot).
    [Fact]
    public void Parts_NameThenTheRowOfCards()
    {
        // Arrange and Act: draw the Iron Ingot band of example 14
        var component = RenderBand(TestItems.IronIngot, [IronIngotBelt1, IronIngotBelt2]);

        // Assert: what must come out
        Assert.Equal(["item-band-name", "item-band-lines"], component.Find(".item-band").Children.Select(part => part.ClassList[0]));
        Assert.Equal(2, component.Find(".item-band-lines").QuerySelectorAll(":scope > .line-slot").Length);
    }
//End of Band Parts Test

//This test is used to test that a node pick in a card goes up through the band.
    // The user picks Pure for the Miner of Iron Ore main belt 2.
    // The expected result is one LineNodePick: Iron Ore, line 2, place 1, Pure.
    [Fact]
    public void Node_PickInTheSecondCard_GoesUpThroughTheBand()
    {
        // Arrange: draw the Iron Ore band and keep every pick it sends
        var picks = new List<LineNodePick>();
        var component = Render<ItemBand>(parameters => parameters
            .Add(p => p.Item, TestItems.IronOre)
            .Add(p => p.Lines, [IronOreBelt1, IronOreBelt2])
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.OnNodeChanged, (LineNodePick pick) => picks.Add(pick)));

        // Act: the user picks Pure in the dropdown of the second card
        component.FindAll(".line-node-quality")[1].Change("Pure");

        // Assert: what must come out
        var pick = Assert.Single(picks);
        Assert.Equal(new LineNodePick(TestItems.IronOre, 2, 1, NodeQuality.Pure), pick);
    }
//End of Band Node Pick Test

//This test is used to test that the colours and a colour pick go through the band.
    // Made-up colours: the machine number (Constructor 1 → 1, 2 → 2, 3 → 3).
    // The user picks colour 6 for the End of belt of Iron Ingot main belt 2 (it feeds Iron Plate Constructor 3).
    // The expected result is dots 1, 2, 3, and one LineColorPick: Iron Ingot, Iron Plate, 3, colour 6.
    [Fact]
    public void Color_ColorsAndPickGoThroughTheBand()
    {
        // Arrange: draw the Iron Ingot band with colours and keep every colour pick it sends
        var picks = new List<LineColorPick>();
        var component = Render<ItemBand>(parameters => parameters
            .Add(p => p.Item, TestItems.IronIngot)
            .Add(p => p.Lines, [IronIngotBelt1, IronIngotBelt2])
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.ColorOf, (Item lineItem, Item makes, int machineNumber) => machineNumber)
            .Add(p => p.OnSplitterColorChanged, (LineColorPick pick) => picks.Add(pick)));

        // Act: the user opens the palette of the last splitter line and clicks colour 6
        component.FindAll(".line-splitter")[2].QuerySelector(".color-dot")!.Click();
        component.FindAll(".line-splitter")[2].QuerySelectorAll(".color-swatch")[5].Click();

        // Assert: what must come out
        Assert.Equal([1, 2, 3], component.FindComponents<ColorDot>().Select(dot => dot.Instance.Color));
        var pick = Assert.Single(picks);
        Assert.Equal(new LineColorPick(TestItems.IronIngot, TestItems.IronPlate, 3, 6), pick);
    }
//End of Band Color Test

//This test is used to test the "Show details" switch (week 9, #44): the band gives it on to every card.
    // The expected result: with ShowDetails on, both Iron Ingot cards have the class line-card--details.
    [Fact]
    public void Details_On_GoesToEveryCard()
    {
        // Arrange and Act: draw the Iron Ingot band of example 14 with ShowDetails on
        var component = Render<ItemBand>(parameters => parameters
            .Add(p => p.Item, TestItems.IronIngot)
            .Add(p => p.Lines, [IronIngotBelt1, IronIngotBelt2])
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.ShowDetails, true));

        // Assert: what must come out
        var cards = component.FindAll(".line-card");
        Assert.Equal(2, cards.Count);
        Assert.All(cards, card => Assert.Contains("line-card--details", card.ClassList));
    }
//End of Band Details Test
}
