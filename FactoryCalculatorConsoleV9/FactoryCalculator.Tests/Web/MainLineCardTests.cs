// These tests were written by Claude (week 9, #44, step 7a). Claude also writes MainLineCard.razor (layout).
// The texts inside come from Jiya's BeltText.LineName, Splitter and Merger (step 6c).
// MainLineCard is a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] MainLine Line                                  one main belt or main pipe (from ManifoldPlan)
//   [Parameter] LineLevels? Levels                             for the load; null = no load
//   [Parameter] Func<Item, Machine> MachineOf                  which machine makes an item (the page gives it from the
//                                                              recipes), for "Constructor 1 (Screw)": a LineUser has no Machine
//   [Parameter] Func<Item, Item, int, int>? ColorOf            the colour of one splitter (1 to 8, 0 = none), asked with
//                                                              (line item, item the machine makes, machine number):
//                                                              for every splitter of the card, and for every input of its makers
//   [Parameter] EventCallback<LineNodePick> OnNodeChanged      a pick in the node dropdown of one maker
//   [Parameter] EventCallback<LineColorPick> OnSplitterColorChanged   a pick in the palette of one splitter
// CSS classes the tests look for:
//   .line-slot           the card and its lane under it (the lane is the empty room for the lines)
//   .line-card           the card itself      .line-lane   the lane under the card
//   .line-name           "Iron Rod main belt 1" (BeltText.LineName)
//   .line-load           "25 / 60" (BeltText.Load), only when Levels is not null
//   .line-maker          one per maker: its node dropdown (only Miner, Oil Extractor, Resource Well Extractor), then its card
//   .line-node-quality   the node dropdown of one maker
//   .merger              one per maker but the first: "Merger 1 ← Constructor 2" (BeltText.Merger)
//   .line-splitter       one per user: "Splitter 1 → Constructor 1 (Screw) · 10/min" (BeltText.Splitter, RateText)
//   .line-container      the by-products of the makers, only when the line has by-products
// Data tags for the lines of the page (step 7a part 2): a maker has data-machine="item id/number", a splitter has
// data-user with the same text as the machine it feeds, a merger has data-maker with the text of its maker.
// Numbers: the 100 Screw plan of issue #44 (ManifoldTests.Plan_Screw100Mk1_...) and hand example 14 (Jiya's).
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class MainLineCardTests : BunitContext
{
    // 100 Screw on Mk.1: Iron Rod main belt 1, load 25. Constructor 1 (Use 1, 15) and Constructor 2 (Use 2/3, 10),
    // users Screw Constructor 1, 2, 3 (10 + 10 + 5).
    private static readonly MainLine IronRodBelt = new(TestItems.IronRod, 1, 25,
        [new LineMaker(Machine.Constructor, null, new MachineTile(1, 1.0, [new RecipeInput(TestItems.IronIngot, 15)], 15)),
         new LineMaker(Machine.Constructor, null, new MachineTile(2, 10.0 / 15, [new RecipeInput(TestItems.IronIngot, 10)], 10))],
        [new LineUser(TestItems.Screw, 1, 10), new LineUser(TestItems.Screw, 2, 10), new LineUser(TestItems.Screw, 3, 5)]);

    // 100 Screw on Mk.1: the output line. Constructor 1, 2 (Use 1, 40) and 3 (Use 0.5, 20), no users.
    private static readonly MainLine ScrewOutput = new(TestItems.Screw, 1, 100,
        [new LineMaker(Machine.Constructor, null, new MachineTile(1, 1.0, [new RecipeInput(TestItems.IronRod, 10)], 40)),
         new LineMaker(Machine.Constructor, null, new MachineTile(2, 1.0, [new RecipeInput(TestItems.IronRod, 10)], 40)),
         new LineMaker(Machine.Constructor, null, new MachineTile(3, 0.5, [new RecipeInput(TestItems.IronRod, 5)], 20))],
        []);

    // Hand example 14 (60 Iron Plate on Mk.1): Iron Ore main belt 2, load 30, Miner 2 (Normal, Use 0.5), user Smelter 3.
    private static readonly MainLine IronOreBelt2 = new(TestItems.IronOre, 2, 30,
        [new LineMaker(Machine.Miner, NodeQuality.Normal, new MachineTile(2, 0.5, [], 30))],
        [new LineUser(TestItems.IronIngot, 3, 30)]);

    // A Normal and a Pure Miner on one main belt (load 150 on Mk.3).
    private static readonly LineLevels BeltMk3 = new(BeltLevel.Mk3, PipeLevel.Mk1);
    private static readonly MainLine NormalAndPureBelt = new(TestItems.IronOre, 1, 150,
        [new LineMaker(Machine.Miner, NodeQuality.Normal, new MachineTile(1, 1.0, [], 60)),
         new LineMaker(Machine.Miner, NodeQuality.Pure, new MachineTile(2, 0.75, [], 90))],
        [new LineUser(TestItems.IronIngot, 1, 75), new LineUser(TestItems.IronIngot, 2, 75)]);

    // Made up by Claude for a fluid: Water main pipe 1, load 180 on a Mk.1 pipe (300), Water Extractor 1 (120) and 2 (60),
    // users Refinery 1 and 2 of Alumina Solution (120 and 60). A Water Extractor has no quality (null).
    private static readonly MainLine WaterPipe = new(TestItems.Water, 1, 180,
        [new LineMaker(Machine.WaterExtractor, null, new MachineTile(1, 1.0, [], 120)),
         new LineMaker(Machine.WaterExtractor, null, new MachineTile(2, 0.5, [], 60))],
        [new LineUser(TestItems.AluminaSolution, 1, 120), new LineUser(TestItems.AluminaSolution, 2, 60)]);

    // The machine that makes each item in these tests (the page gives this from the recipes).
    // Iron Ingot: Smelter. Alumina Solution and Rubber: Refinery. Everything else here (Iron Rod, Screw): Constructor.
    private static Machine MachineOf(Item item)
    {
        if (item == TestItems.IronIngot)
        {
            return Machine.Smelter;
        }
        if (item == TestItems.AluminaSolution || item == TestItems.Rubber)
        {
            return Machine.Refinery;
        }
        return Machine.Constructor;
    }

    // Draws one main line card.
    private IRenderedComponent<MainLineCard> RenderCard(MainLine line, LineLevels? levels)
    {
        return Render<MainLineCard>(parameters => parameters
            .Add(p => p.Line, line)
            .Add(p => p.Levels, levels)
            .Add(p => p.MachineOf, MachineOf));
    }

    // The text of one element with all spaces and line breaks squeezed to one space.
    private static string Squeeze(string text) => string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    // The texts of all elements with this CSS class, squeezed.
    private static List<string> Texts(IRenderedComponent<MainLineCard> component, string selector) =>
        component.FindAll(selector).Select(element => Squeeze(element.TextContent)).ToList();

//This test is used to test the name of a main belt on the card.
    // The expected result is "Iron Rod main belt 1" (from BeltText.LineName).
    [Fact]
    public void Name_IronRodBelt_IronRodMainBelt1()
    {
        // Arrange and Act: draw Iron Rod main belt 1 of 100 Screw on Mk.1
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal("Iron Rod main belt 1", component.Find(".line-name").TextContent.Trim());
    }
//End of Line Name Test

//This test is used to test the name of a main pipe: a fluid has main pipes.
    // The expected result is "Water main pipe 1".
    [Fact]
    public void Name_Water_WaterMainPipe1()
    {
        // Arrange and Act: draw the Water main pipe on Mk.1
        var component = RenderCard(WaterPipe, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal("Water main pipe 1", component.Find(".line-name").TextContent.Trim());
    }
//End of Pipe Name Test

//This test is used to test the load of a main belt: 25 on Mk.1.
    // The expected result is "25 / 60" (from BeltText.Load).
    [Fact]
    public void Load_IronRodBeltOnMk1_Shows25Of60()
    {
        // Arrange and Act: draw Iron Rod main belt 1 on Mk.1
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal("25 / 60", component.Find(".line-load").TextContent.Trim());
    }
//End of Line Load Test

//This test is used to test the load of a main pipe: 180 on a Mk.1 pipe.
    // The expected result is "180 / 300 m³".
    [Fact]
    public void Load_WaterPipeOnMk1_Shows180Of300()
    {
        // Arrange and Act: draw the Water main pipe on Mk.1
        var component = RenderCard(WaterPipe, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal("180 / 300 m³", component.Find(".line-load").TextContent.Trim());
    }
//End of Pipe Load Test

//This test is used to test a card with no levels.
    // The expected result is no load.
    [Fact]
    public void Load_NoLevels_NotShown()
    {
        // Arrange and Act: draw Iron Rod main belt 1 with no levels
        var component = RenderCard(IronRodBelt, null);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".line-load"));
    }
//End of No Load Test

//This test is used to test that every maker gets its own machine card, with its own tile.
    // The expected result is 2 cards: Constructor 1 and 2, both make Iron Rod.
    [Fact]
    public void Makers_IronRodBelt_TwoMachineCards()
    {
        // Arrange and Act: draw Iron Rod main belt 1 on Mk.1
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        var cards = component.FindComponents<MachineTileCard>();
        Assert.Equal(2, cards.Count);
        Assert.All(cards, card => Assert.Equal(Machine.Constructor, card.Instance.Machine));
        Assert.All(cards, card => Assert.Equal(TestItems.IronRod, card.Instance.Output));
        Assert.Same(IronRodBelt.Makers[0].Tile, cards[0].Instance.Tile);
        Assert.Same(IronRodBelt.Makers[1].Tile, cards[1].Instance.Tile);
    }
//End of Maker Cards Test

//This test is used to test which makers get a node dropdown (Spec.md: only Miner, Oil Extractor and
    // Resource Well Extractor). The machine of one maker is changed for each row; the item does not matter here.
    // The expected result is 1 dropdown for those three machines, 0 for the others (also not for the Water Extractor).
    [Theory]
    [InlineData(Machine.Miner, 1)]
    [InlineData(Machine.OilExtractor, 1)]
    [InlineData(Machine.ResourceWellExtractor, 1)]
    [InlineData(Machine.WaterExtractor, 0)]
    [InlineData(Machine.Smelter, 0)]
    [InlineData(Machine.Constructor, 0)]
    public void Node_OnlyMinersAndExtractorsWithANode_HaveADropdown(Machine machine, int dropdowns)
    {
        // Arrange: Iron Ore main belt 2 of example 14, with this machine as its maker
        var line = IronOreBelt2 with { Makers = [IronOreBelt2.Makers[0] with { Machine = machine }] };

        // Act: draw it on Mk.1
        var component = RenderCard(line, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal(dropdowns, component.FindAll(".line-node-quality").Count);
    }
//End of Which Makers Have A Dropdown Test

//This test is used to test that every Miner has its own dropdown, on its own quality.
    // The expected result is 2 dropdowns with Impure, Normal and Pure: the first on Normal, the second on Pure.
    [Fact]
    public void Node_EveryMinerHasItsOwnDropdown()
    {
        // Arrange and Act: draw the Normal and Pure belt on Mk.3
        var component = RenderCard(NormalAndPureBelt, BeltMk3);

        // Assert: what must come out
        var selects = component.FindAll(".line-node-quality");
        Assert.Equal(2, selects.Count);
        Assert.All(selects, select =>
            Assert.Equal(["Impure", "Normal", "Pure"], select.QuerySelectorAll("option").Select(option => option.GetAttribute("value"))));
        Assert.Equal("Normal", selects[0].GetAttribute("value"));
        Assert.Equal("Pure", selects[1].GetAttribute("value"));
    }
//End of Miner Dropdowns Test

//This test is used to test where the dropdown is: above the machine card of its maker.
    // The expected result is: inside every Miner's .line-maker, first the dropdown, then the card;
    // a Constructor's .line-maker has only its card.
    [Fact]
    public void Node_DropdownIsAboveTheCard_OtherMakersOnlyACard()
    {
        // Arrange and Act: draw the Normal and Pure belt and Iron Rod main belt 1
        var miners = RenderCard(NormalAndPureBelt, BeltMk3);
        var constructors = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.All(miners.FindAll(".line-maker"), maker =>
            Assert.Equal(["line-node", "machine-tile"], maker.Children.Select(part => part.ClassList[0])));
        Assert.All(constructors.FindAll(".line-maker"), maker =>
            Assert.Equal(["machine-tile"], maker.Children.Select(part => part.ClassList[0])));
    }
//End of Dropdown Place Test

//This test is used to test that a pick is sent up with OnNodeChanged, with the place of the maker on its line.
    // The user picks Impure for the second Miner of Iron Ore main belt 1.
    // The expected result is one LineNodePick: Iron Ore, line 1, place 2, Impure.
    [Fact]
    public void Node_PickImpureForTheSecondMiner_SendsLineAndPlace()
    {
        // Arrange: draw the Normal and Pure belt and keep every pick it sends
        var picks = new List<LineNodePick>();
        var component = Render<MainLineCard>(parameters => parameters
            .Add(p => p.Line, NormalAndPureBelt)
            .Add(p => p.Levels, BeltMk3)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.OnNodeChanged, (LineNodePick pick) => picks.Add(pick)));

        // Act: the user picks Impure in the second dropdown
        component.FindAll(".line-node-quality")[1].Change("Impure");

        // Assert: what must come out
        var pick = Assert.Single(picks);
        Assert.Equal(new LineNodePick(TestItems.IronOre, 1, 2, NodeQuality.Impure), pick);
    }
//End of Node Pick Test

//This test is used to test the place on a second belt: Miner 2 of example 14 is the FIRST maker of Iron Ore main belt 2.
    // The expected result is one LineNodePick: Iron Ore, line 2, place 1 (not machine number 2), Pure.
    [Fact]
    public void Node_PickOnBelt2_PlaceIsNotTheMachineNumber()
    {
        // Arrange: draw Iron Ore main belt 2 and keep every pick it sends
        var picks = new List<LineNodePick>();
        var component = Render<MainLineCard>(parameters => parameters
            .Add(p => p.Line, IronOreBelt2)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.OnNodeChanged, (LineNodePick pick) => picks.Add(pick)));

        // Act: the user picks Pure
        component.Find(".line-node-quality").Change("Pure");

        // Assert: what must come out
        var pick = Assert.Single(picks);
        Assert.Equal(new LineNodePick(TestItems.IronOre, 2, 1, NodeQuality.Pure), pick);
    }
//End of Node Pick Belt 2 Test

//This test is used to test the merger list: the first maker starts the belt, so only Constructor 2 has a merger.
    // The expected result is one line: "Merger 1 ← Constructor 2".
    [Fact]
    public void Mergers_IronRodBelt_Merger1TakesConstructor2()
    {
        // Arrange and Act: draw Iron Rod main belt 1 on Mk.1
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal(["Merger 1 ← Constructor 2"], Texts(component, ".merger"));
    }
//End of Merger List Test

//This test is used to test the output line of 100 Screw: 3 makers, so 2 mergers.
    // The expected result is "Merger 1 ← Constructor 2" and "Merger 2 ← Constructor 3".
    [Fact]
    public void Mergers_ScrewOutput_TwoMergers()
    {
        // Arrange and Act: draw the output line of 100 Screw on Mk.1
        var component = RenderCard(ScrewOutput, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal(["Merger 1 ← Constructor 2", "Merger 2 ← Constructor 3"], Texts(component, ".merger"));
    }
//End of Two Mergers Test

//This test is used to test a line with one maker: it starts the belt, so there is no merger list.
    // The expected result is no .merger-list at all.
    [Fact]
    public void Mergers_OneMaker_NoMergerList()
    {
        // Arrange and Act: draw Iron Ore main belt 2 of example 14
        var component = RenderCard(IronOreBelt2, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".merger-list"));
    }
//End of No Merger List Test

//This test is used to test the splitter list of Iron Rod main belt 1 (Spec.md: each with its amount per minute).
    // The expected result is Splitter 1 and 2 for Screw Constructor 1 and 2, and the End of belt for Constructor 3.
    [Fact]
    public void Splitters_IronRodBelt_TwoSplittersThenEndOfBelt()
    {
        // Arrange and Act: draw Iron Rod main belt 1 on Mk.1
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal([
            "Splitter 1 → Constructor 1 (Screw) · 10/min",
            "Splitter 2 → Constructor 2 (Screw) · 10/min",
            "End of belt → Constructor 3 (Screw) · 5/min"], Texts(component, ".line-splitter"));
    }
//End of Splitter List Test

//This test is used to test the splitter list of a main pipe.
    // The expected result is "Splitter 1 → Refinery 1 (Alumina Solution) · 120 m³/min" and "End of pipe → ... 60 m³/min".
    [Fact]
    public void Splitters_WaterPipe_EndOfPipe()
    {
        // Arrange and Act: draw the Water main pipe on Mk.1
        var component = RenderCard(WaterPipe, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal([
            "Splitter 1 → Refinery 1 (Alumina Solution) · 120 m³/min",
            "End of pipe → Refinery 2 (Alumina Solution) · 60 m³/min"], Texts(component, ".line-splitter"));
    }
//End of Pipe Splitter List Test

//This test is used to test the output line: it has no users, so there is no splitter list (it ends in the output box).
    // The expected result is no .line-splitter-list at all.
    [Fact]
    public void Splitters_OutputLine_NoSplitterList()
    {
        // Arrange and Act: draw the output line of 100 Screw on Mk.1
        var component = RenderCard(ScrewOutput, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".line-splitter-list"));
    }
//End of Output No Splitters Test

//This test is used to test the parts of one card and the lane under the card.
    // Week 9 (#44, Jiya's layout wish after the browser check): the machines sit right above the belt, and all the
    // labels are in one column on their right. So the card has two parts side by side: first the makers, then the
    // labels; the labels column has the head (name and load), the mergers and the splitters, in that order.
    // The expected result: .line-slot has the card, then the lane; the card has the makers, then the labels.
    [Fact]
    public void Parts_IronRodBelt_MakersThenTheLabelsAndTheLaneUnderTheCard()
    {
        // Arrange and Act: draw Iron Rod main belt 1 on Mk.1
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        var slot = component.Find(".line-slot");
        Assert.Equal(["line-card", "line-lane"], slot.Children.Select(part => part.ClassList[0]));
        Assert.Equal(["line-makers", "line-labels"],
            component.Find(".line-card").Children.Select(part => part.ClassList[0]));
        Assert.Equal(["line-head", "merger-list", "line-splitter-list"],
            component.Find(".line-labels").Children.Select(part => part.ClassList[0]));
    }
//End of Card Parts Test

//This test is used to test the room for two lines under a card with splitter boxes (Jiya's "U on the right", 2026-12-17).
    // The merger line runs right, goes down at the right end, and the splitter line runs back to the left under it.
    // Iron Rod main belt 1 has 3 users: Splitter 1, Splitter 2 and the End of belt, so it has splitter boxes.
    // The expected result: the lane has the class line-lane--two (app.css makes it taller).
    [Fact]
    public void Lane_IronRodBeltWithSplitters_RoomForTwoLines()
    {
        // Arrange and Act: draw Iron Rod main belt 1 on Mk.1
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Contains("line-lane--two", component.Find(".line-lane").ClassList);
    }
//End of Two Lines Lane Test

//This test is used to test that a belt with no splitter box keeps one line under its card.
    // The output line has no users, Iron Ore main belt 2 has one user (only the End of belt): no splitter box.
    // The expected result: the lane has no class line-lane--two.
    [Fact]
    public void Lane_OutputAndOneUser_OneLine()
    {
        // Arrange and Act: draw the Screw output line and Iron Ore main belt 2
        var output = RenderCard(ScrewOutput, TestLevels.BeltMk1PipeMk1);
        var oneUser = RenderCard(IronOreBelt2, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.DoesNotContain("line-lane--two", output.Find(".line-lane").ClassList);
        Assert.DoesNotContain("line-lane--two", oneUser.Find(".line-lane").ClassList);
    }
//End of One Line Lane Test

//This test is used to test the by-products: they go in a container next to the makers.
    // Plastic main belt 1 (load 40): Refinery 1 and 2, By-product = 40 * (10 / 20) = 20 Heavy Oil Residue.
    // The expected result is one container with "Heavy Oil Residue 20 m³/min".
    [Fact]
    public void ByProducts_PlasticBelt_ContainerWithHeavyOilResidue()
    {
        // Arrange: Plastic main belt 1, users Rubber Refinery 1 and 2 (made up by Claude: 30 and 10)
        var line = new MainLine(TestItems.Plastic, 1, 40,
            [new LineMaker(Machine.Refinery, null, new MachineTile(1, 1.0, [new RecipeInput(TestItems.CrudeOil, 30)], 20)),
             new LineMaker(Machine.Refinery, null, new MachineTile(2, 1.0, [new RecipeInput(TestItems.CrudeOil, 30)], 20))],
            [new LineUser(TestItems.Rubber, 1, 30), new LineUser(TestItems.Rubber, 2, 10)])
        {
            ByProducts = [new RecipeOutput(TestItems.HeavyOilResidue, 20)]
        };

        // Act: draw it on Mk.1
        var component = RenderCard(line, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        var container = component.Find(".line-container");
        Assert.Equal(["Heavy Oil Residue 20 m³/min"], container.QuerySelectorAll(".container-item").Select(item => Squeeze(item.TextContent)));
    }
//End of By-products Test

//This test is used to test a line with no by-products.
    // The expected result is no container.
    [Fact]
    public void ByProducts_None_NoContainer()
    {
        // Arrange and Act: draw Iron Rod main belt 1 on Mk.1
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".line-container"));
    }
//End of No By-products Test

    // The data tags for the lines of the page (step 7a part 2): a splitter and the machine it feeds have the same text,
    // a merger and its maker have the same text: "item id/machine number".

//This test is used to test that a splitter and the machine it feeds have the same tag.
    // The End of belt of Iron Rod main belt 1 feeds Screw Constructor 3: the third maker of the Screw output line.
    // The expected result is the same text in data-user (splitter) and data-machine (maker).
    [Fact]
    public void Tags_EndOfBeltAndTheMachineItFeeds_HaveTheSameText()
    {
        // Arrange and Act: draw Iron Rod main belt 1 and the Screw output line
        var ironRod = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);
        var screw = RenderCard(ScrewOutput, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        var endOfBelt = ironRod.FindAll(".line-splitter")[2].GetAttribute("data-user");
        Assert.Equal($"{TestItems.Screw.Id}/3", endOfBelt);
        Assert.Equal(endOfBelt, screw.FindAll(".line-maker")[2].GetAttribute("data-machine"));
    }
//End of Splitter Tag Test

//This test is used to test that a merger and its maker have the same tag.
    // The expected result is data-maker of Merger 1 = data-machine of Constructor 2 = "Iron Rod id/2".
    [Fact]
    public void Tags_MergerAndItsMaker_HaveTheSameText()
    {
        // Arrange and Act: draw Iron Rod main belt 1 on Mk.1
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal($"{TestItems.IronRod.Id}/2", component.Find(".merger").GetAttribute("data-maker"));
        Assert.Equal($"{TestItems.IronRod.Id}/2", component.FindAll(".line-maker")[1].GetAttribute("data-machine"));
    }
//End of Merger Tag Test

    // Colours (Spec.md, Web Page, Colours): a dot on every line of the splitter list, the End of belt too.
    // Here the colours are made up by the test: the machine number + 2 (Constructor 1 → 3, 2 → 4, 3 → 5).
    private static int ColorByNumber(Item lineItem, Item makes, int machineNumber) => machineNumber + 2;

    // Draws Iron Rod main belt 1 with the made-up colours, and keeps every colour pick it sends.
    private IRenderedComponent<MainLineCard> RenderColoredCard(List<LineColorPick> picks)
    {
        return Render<MainLineCard>(parameters => parameters
            .Add(p => p.Line, IronRodBelt)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.ColorOf, ColorByNumber)
            .Add(p => p.OnSplitterColorChanged, (LineColorPick pick) => picks.Add(pick)));
    }

//This test is used to test that every splitter line has a dot in its own colour, the End of belt too.
    // The expected result is 3 dots: colour 3, 4 and 5, with the name of their splitter.
    [Fact]
    public void Color_EverySplitterHasADotInItsColor()
    {
        // Arrange and Act: draw Iron Rod main belt 1 with colours
        var component = RenderColoredCard([]);

        // Assert: what must come out
        var dots = component.FindComponents<ColorDot>();
        Assert.Equal([3, 4, 5], dots.Select(dot => dot.Instance.Color));
        Assert.Equal(["Colour of Splitter 1", "Colour of Splitter 2", "Colour of End of belt"], dots.Select(dot => dot.Instance.Label));
    }
//End of Splitter Dots Test

//This test is used to test that the dot is the first part of its line, and the text stays the same.
    // The expected result is the line starts with the dot, then the name.
    [Fact]
    public void Color_DotIsFirstOnTheLine_TextStays()
    {
        // Arrange and Act: draw Iron Rod main belt 1 with colours
        var component = RenderColoredCard([]);

        // Assert: what must come out
        Assert.All(component.FindAll(".line-splitter"), line =>
            Assert.Equal(["color-dot-wrap", "line-splitter-name"], line.Children.Take(2).Select(part => part.ClassList[0])));
        Assert.Equal("End of belt → Constructor 3 (Screw) · 5/min", Texts(component, ".line-splitter")[2]);
    }
//End of Dot First Test

//This test is used to test the colour tags of the splitter lines (for the lines of the page).
    // The expected result is data-color "3", "4", "5" and the classes palette-3, palette-4, palette-5.
    [Fact]
    public void Color_SplitterLinesHaveTheirColorTags()
    {
        // Arrange and Act: draw Iron Rod main belt 1 with colours
        var component = RenderColoredCard([]);

        // Assert: what must come out
        var lines = component.FindAll(".line-splitter");
        Assert.Equal(["3", "4", "5"], lines.Select(line => line.GetAttribute("data-color")));
        Assert.True(lines[0].ClassList.Contains("palette-3"));
        Assert.True(lines[2].ClassList.Contains("palette-5"));
    }
//End of Color Tags Test

//This test is used to test a card with no colours.
    // The expected result is no dot and no data-color.
    [Fact]
    public void Color_NoColorOf_NoDotsAndNoTags()
    {
        // Arrange and Act: draw Iron Rod main belt 1 without colours
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Empty(component.FindComponents<ColorDot>());
        Assert.All(component.FindAll(".line-splitter"), line => Assert.Null(line.GetAttribute("data-color")));
    }
//End of No Colors Test

//This test is used to test a pick: the user picks colour 7 in the palette of the End of belt.
    // The End of belt feeds Screw Constructor 3.
    // The expected result is one LineColorPick: Iron Rod, Screw, 3, colour 7.
    [Fact]
    public void Color_PickColor7ForEndOfBelt_SendsTheMachineItFeeds()
    {
        // Arrange: draw Iron Rod main belt 1 with colours
        var picks = new List<LineColorPick>();
        var component = RenderColoredCard(picks);

        // Act: the user opens the palette of the End of belt and clicks colour 7
        component.FindAll(".line-splitter")[2].QuerySelector(".color-dot")!.Click();
        component.FindAll(".line-splitter")[2].QuerySelectorAll(".color-swatch")[6].Click();

        // Assert: what must come out
        var pick = Assert.Single(picks);
        Assert.Equal(new LineColorPick(TestItems.IronRod, TestItems.Screw, 3, 7), pick);
    }
//End of Splitter Color Pick Test

//This test is used to test the colour of the inputs on the machine cards of the makers (Spec.md, Colours: a splitter's
    // colour is also on the input it feeds). Constructor 1 and 2 of Iron Rod take Iron Ingot from a splitter of an
    // Iron Ingot main belt: ColorOf is asked with (Iron Ingot, Iron Rod, machine number).
    // Made-up colours: only the Iron Ingot splitters that feed Iron Rod have a colour: machine number + 5.
    // The expected result is data-color "6" on the input of Constructor 1 and "7" on Constructor 2, and no splitter dots
    // (the Iron Rod splitters have no colour here).
    [Fact]
    public void Color_MakerInputs_GetTheColorOfTheSplitterThatFeedsThem()
    {
        // Arrange and Act: draw Iron Rod main belt 1 with the made-up colours
        var component = Render<MainLineCard>(parameters => parameters
            .Add(p => p.Line, IronRodBelt)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.ColorOf, (Item lineItem, Item makes, int machineNumber) =>
                lineItem == TestItems.IronIngot && makes == TestItems.IronRod ? machineNumber + 5 : 0));

        // Assert: what must come out
        var inputs = component.FindAll(".line-maker .tile-in-line");
        Assert.Equal(["6", "7"], inputs.Select(input => input.GetAttribute("data-color")));
        Assert.Empty(component.FindComponents<ColorDot>());
    }
//End of Maker Input Colors Test

    // ===== Week 9 (#44, Jiya's "Show details" switch, tests by Claude) =====
    // The switch on the page (off at the start) shows or hides the merger list and the splitter list of every card.
    // They are only hidden by the CSS (app.css: a card without .line-card--details), so they stay in the page:
    // manifold-lines.js reads the names of the mergers and splitters from them for the boxes on the lane.

//This test is used to test the details when they are off (the page starts like this).
    // The expected result: the card has no class line-card--details, but both lists are still in the page.
    [Fact]
    public void Details_Off_ListsStayInThePageButTheCardHasNoDetailsClass()
    {
        // Arrange and Act: draw Iron Rod main belt 1 without ShowDetails (it starts off)
        var component = RenderCard(IronRodBelt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.False(component.Find(".line-card").ClassList.Contains("line-card--details"));
        Assert.Single(component.FindAll(".merger-list"));
        Assert.Single(component.FindAll(".line-splitter-list"));
    }
//End of Details Off Test

//This test is used to test the details when they are on.
    // The expected result: the card has the class line-card--details, so the CSS shows both lists.
    [Fact]
    public void Details_On_TheCardHasTheDetailsClass()
    {
        // Arrange and Act: draw Iron Rod main belt 1 with ShowDetails on
        var component = Render<MainLineCard>(parameters => parameters
            .Add(p => p.Line, IronRodBelt)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.MachineOf, MachineOf)
            .Add(p => p.ShowDetails, true));

        // Assert: what must come out
        Assert.Contains("line-card--details", component.Find(".line-card").ClassList);
    }
//End of Details On Test
}
