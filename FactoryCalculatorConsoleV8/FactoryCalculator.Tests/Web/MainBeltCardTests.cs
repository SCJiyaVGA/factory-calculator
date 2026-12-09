// These tests were written by Claude (week 8, #38). Claude also writes MainBeltCard.razor (layout).
// The texts inside come from Jiya's BeltText.MainBeltName and BeltText.Splitter, so most tests here are red
// until those two are written, then they turn green without a change to the card.
// MainBeltCard is a component in Web (folder Components, namespace FactoryCalculator.Web.Components) with
//   [Parameter] MainBelt Belt                            (one main belt, from FlowPlan.MainBelts)
//   [Parameter] LineLevels? Levels                       (for the belt load; null = no belt load)
//   [Parameter] EventCallback<MinerPick> OnMinerQualityChanged
// CSS classes the tests look for:
//   .main-belt-card        the outside of one main belt
//   .main-belt-name        the name, like "Iron Ore main belt 1" (BeltText.MainBeltName)
//   .main-belt-load        the belt load, like "25 / 60" (BeltText.Load), only when Levels is not null
//   .belt-miner            one per Miner: its node dropdown, then its machine card
//   .belt-miner-quality    the node dropdown of one Miner (not .node-quality-select: that is the dropdown in a flow)
//   .splitter              one line per feed, like "Splitter 1 → Flow 1 · 12.5/min" (BeltText.Splitter, RateText)
// Numbers: hand example 13 (Jiya's) and the Normal + Pure belt from ManifoldTests.
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class MainBeltCardTests : BunitContext
{
    // Iron Ore main belt 1 of hand example 13: load 25, 1 Normal Miner with Use 25 / 60, 2 inputs.
    private static readonly MainBelt HandExample13Belt = new(TestItems.IronOre, 1, 25,
        [new BeltMiner(NodeQuality.Normal, new MachineTile(1, 25.0 / 60, [], 25))],
        [new BeltFeed(0, 3, 12.5), new BeltFeed(1, 3, 12.5)]);

    // A Normal and a Pure Miner on one main belt (load 150 on Mk.3, see ManifoldTests.Miners_NormalAndPure_...).
    private static readonly LineLevels BeltMk3 = new(BeltLevel.Mk3, PipeLevel.Mk1);
    private static readonly MainBelt NormalAndPureBelt = new(TestItems.IronOre, 1, 150,
        [new BeltMiner(NodeQuality.Normal, new MachineTile(1, 1.0, [], 60)), new BeltMiner(NodeQuality.Pure, new MachineTile(2, 0.75, [], 90))],
        [new BeltFeed(0, 1, 75), new BeltFeed(1, 1, 75)]);

    // Draws one main belt card.
    private IRenderedComponent<MainBeltCard> RenderCard(MainBelt belt, LineLevels? levels)
    {
        return Render<MainBeltCard>(parameters => parameters
            .Add(p => p.Belt, belt)
            .Add(p => p.Levels, levels));
    }

    // The text of one element with all spaces and line breaks squeezed to one space.
    private static string Squeeze(string text) => string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

//This test is used to test the name of the main belt on the card.
    // The expected result is "Iron Ore main belt 1" (from BeltText.MainBeltName).
    [Fact]
    public void Name_HandExample13_IronOreMainBelt1()
    {
        // Arrange and Act: draw the belt of hand example 13 on Mk.1
        var component = RenderCard(HandExample13Belt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal("Iron Ore main belt 1", component.Find(".main-belt-name").TextContent.Trim());
    }
//End of Card Name Test

//This test is used to test the belt load of the main belt: hand example 13, load 25 on Mk.1.
    // The expected result is "25 / 60" (from BeltText.Load).
    [Fact]
    public void Load_HandExample13OnMk1_Shows25Of60()
    {
        // Arrange and Act: draw the belt of hand example 13 on Mk.1
        var component = RenderCard(HandExample13Belt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Equal("25 / 60", component.Find(".main-belt-load").TextContent.Trim());
    }
//End of Card Load Test

//This test is used to test a card with no levels (like FlowStep with no levels).
    // The expected result is no belt load.
    [Fact]
    public void Load_NoLevels_NotShown()
    {
        // Arrange and Act: draw the belt of hand example 13 with no levels
        var component = RenderCard(HandExample13Belt, null);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".main-belt-load"));
    }
//End of Card No Load Test

//This test is used to test that every Miner gets its own machine card.
    // The expected result is 2 cards: Miner 1 and Miner 2, both Miners that make Iron Ore, with their own tiles.
    [Fact]
    public void Miners_TwoMiners_TwoMachineCards()
    {
        // Arrange and Act: draw the Normal and Pure belt on Mk.3
        var component = RenderCard(NormalAndPureBelt, BeltMk3);

        // Assert: what must come out
        var cards = component.FindComponents<MachineTileCard>();
        Assert.Equal(2, cards.Count);
        Assert.All(cards, card => Assert.Equal(Machine.Miner, card.Instance.Machine));
        Assert.All(cards, card => Assert.Equal(TestItems.IronOre, card.Instance.Output));
        Assert.Same(NormalAndPureBelt.Miners[0].Tile, cards[0].Instance.Tile);
        Assert.Same(NormalAndPureBelt.Miners[1].Tile, cards[1].Instance.Tile);
    }
//End of Miner Cards Test

//This test is used to test that every Miner has its own node dropdown, on its own quality.
    // The expected result is 2 dropdowns with Impure, Normal and Pure: the first on Normal, the second on Pure.
    [Fact]
    public void Miners_EveryMinerHasItsOwnDropdown()
    {
        // Arrange and Act: draw the Normal and Pure belt on Mk.3
        var component = RenderCard(NormalAndPureBelt, BeltMk3);

        // Assert: what must come out
        var selects = component.FindAll(".belt-miner-quality");
        Assert.Equal(2, selects.Count);
        Assert.All(selects, select =>
            Assert.Equal(["Impure", "Normal", "Pure"], select.QuerySelectorAll("option").Select(option => option.GetAttribute("value"))));
        Assert.Equal("Normal", selects[0].GetAttribute("value"));
        Assert.Equal("Pure", selects[1].GetAttribute("value"));
    }
//End of Miner Dropdowns Test

//This test is used to test where the dropdown of a Miner is: above its machine card.
    // The expected result is: inside every .belt-miner, first the dropdown, then the card.
    [Fact]
    public void Miners_DropdownIsAboveTheCard()
    {
        // Arrange and Act: draw the Normal and Pure belt on Mk.3
        var component = RenderCard(NormalAndPureBelt, BeltMk3);

        // Assert: what must come out
        Assert.All(component.FindAll(".belt-miner"), miner =>
            Assert.Equal(["belt-miner-node", "machine-tile"], miner.Children.Select(part => part.ClassList[0])));
    }
//End of Dropdown Place Card Test

//This test is used to test that the card has no flow dropdowns (.node-quality-select).
    // The page tests use .node-quality-select for the dropdowns in the flows, so a main belt must not have one.
    [Fact]
    public void Miners_NoFlowStepDropdowns()
    {
        // Arrange and Act: draw the Normal and Pure belt on Mk.3
        var component = RenderCard(NormalAndPureBelt, BeltMk3);

        // Assert: what must come out
        Assert.Empty(component.FindAll(".node-quality-select"));
    }
//End of No Flow Dropdowns Test

//This test is used to test that a pick is sent up with OnMinerQualityChanged.
    // The user picks Impure for the second Miner of Iron Ore main belt 1.
    // The expected result is one MinerPick: Iron Ore, belt 1, Miner 2, Impure.
    [Fact]
    public void Quality_PickImpureForMiner2_SendsBeltMinerAndImpure()
    {
        // Arrange: draw the Normal and Pure belt and keep every pick it sends
        var picks = new List<MinerPick>();
        var component = Render<MainBeltCard>(parameters => parameters
            .Add(p => p.Belt, NormalAndPureBelt)
            .Add(p => p.Levels, BeltMk3)
            .Add(p => p.OnMinerQualityChanged, (MinerPick pick) => picks.Add(pick)));

        // Act: the user picks Impure in the second dropdown
        component.FindAll(".belt-miner-quality")[1].Change("Impure");

        // Assert: what must come out
        var pick = Assert.Single(picks);
        Assert.Equal(new MinerPick(TestItems.IronOre, 1, 2, NodeQuality.Impure), pick);
    }
//End of Miner Pick Test

//This test is used to test the splitter lines of hand example 13.
    // From Spec example 13: Splitter 1 → flow 1 · 12.5/min, End of belt → flow 2 · 12.5/min.
    [Fact]
    public void Splitters_HandExample13_Splitter1ThenEndOfBelt()
    {
        // Arrange and Act: draw the belt of hand example 13 on Mk.1
        var component = RenderCard(HandExample13Belt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        var lines = component.FindAll(".splitter").Select(line => Squeeze(line.TextContent)).ToList();
        Assert.Equal(["Splitter 1 → Flow 1 · 12.5/min", "End of belt → Flow 2 · 12.5/min"], lines);
    }
//End of Card Splitters Test

//This test is used to test a main belt with only one input ("Parallel flows" with 1 flow).
    // The expected result is one line: the end of the belt goes to flow 1, no splitter.
    [Fact]
    public void Splitters_OneInput_OnlyEndOfBelt()
    {
        // Arrange: the main belt of 50 Screw on Mk.1 (1 flow, 1 input of 12.5)
        var belt = new MainBelt(TestItems.IronOre, 1, 12.5,
            [new BeltMiner(NodeQuality.Normal, new MachineTile(1, 12.5 / 60, [], 12.5))],
            [new BeltFeed(0, 3, 12.5)]);

        // Act: draw it on Mk.1
        var component = RenderCard(belt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        var line = Assert.Single(component.FindAll(".splitter"));
        Assert.Equal("End of belt → Flow 1 · 12.5/min", Squeeze(line.TextContent));
    }
//End of One Input Card Test

    // Week 8 (#38, step 8, belt lines): every .splitter has data-from, the same text as the "From ..." box of its input
    // in a flow (Jiya's FromBeltText in Home), so belt-lines.js can find the pair and draw the line.

//This test is used to test the data-from tags of the splitters of hand example 13.
    // The expected result is "From Iron Ore main belt 1 · Splitter 1" and "From Iron Ore main belt 1 · End of belt".
    [Fact]
    public void Splitters_DataFrom_IsTheTextOfTheFromBox()
    {
        // Arrange and Act: draw the belt of hand example 13 on Mk.1
        var component = RenderCard(HandExample13Belt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        var tags = component.FindAll(".splitter").Select(line => line.GetAttribute("data-from")).ToList();
        Assert.Equal(["From Iron Ore main belt 1 · Splitter 1", "From Iron Ore main belt 1 · End of belt"], tags);
    }
//End of Splitter Data From Test

    // Week 8 (#39, tests by Claude, Claude writes the layout): Spec.md (Web Page, Colours).
    //   [Parameter] Func<BeltFeed, int>? SplitterColor             the colour of the splitter of every feed (1 to 8, 0 = none)
    //   [Parameter] EventCallback<SplitterColorPick> OnSplitterColorChanged   a pick in the palette of one splitter
    //   .splitter     with a colour: starts with a ColorDot, has the class palette-N and data-color="N"
    //                 (belt-lines.js draws the box, the line and the arrow of this splitter in that colour)
    // Here the colours are made up by the test: flow 1's input gets colour 3, flow 2's input colour 4.

    // The made-up colours: the flow number + 3.
    private static int ColorByFlow(BeltFeed feed) => feed.Flow + 3;

    // Draws the belt of hand example 13 with the made-up colours, and keeps every colour pick it sends.
    private IRenderedComponent<MainBeltCard> RenderColoredCard(List<SplitterColorPick> picks)
    {
        return Render<MainBeltCard>(parameters => parameters
            .Add(p => p.Belt, HandExample13Belt)
            .Add(p => p.Levels, TestLevels.BeltMk1PipeMk1)
            .Add(p => p.SplitterColor, ColorByFlow)
            .Add(p => p.OnSplitterColorChanged, (SplitterColorPick pick) => picks.Add(pick)));
    }

//This test is used to test that every splitter line has a dot in its own colour.
    // The expected result is 2 dots: colour 3 for Splitter 1, colour 4 for the End of belt.
    [Fact]
    public void Color_EverySplitterHasADotInItsColor()
    {
        // Arrange and Act: draw the belt of hand example 13 with colours
        var component = RenderColoredCard([]);

        // Assert: what must come out
        var dots = component.FindComponents<ColorDot>();
        Assert.Equal([3, 4], dots.Select(dot => dot.Instance.Color));
        Assert.Equal(["Colour of Splitter 1", "Colour of End of belt"], dots.Select(dot => dot.Instance.Label));
    }
//End of Splitter Dots Test

//This test is used to test that the dot is the first part of its splitter line, and the text stays the same.
    // The expected result is the line starts with the dot, then the name; the text is still "Splitter 1 → Flow 1 · 12.5/min".
    [Fact]
    public void Color_DotIsFirstOnTheLine_TextStays()
    {
        // Arrange and Act: draw the belt of hand example 13 with colours
        var component = RenderColoredCard([]);

        // Assert: what must come out
        var lines = component.FindAll(".splitter");
        Assert.All(lines, line => Assert.Equal(["color-dot-wrap", "splitter-name"], line.Children.Take(2).Select(part => part.ClassList[0])));
        Assert.Equal(["Splitter 1 → Flow 1 · 12.5/min", "End of belt → Flow 2 · 12.5/min"], lines.Select(line => Squeeze(line.TextContent)));
    }
//End of Dot First Test

//This test is used to test the colour tags of the splitter lines for belt-lines.js.
    // The expected result is class palette-3 and data-color "3" on Splitter 1, palette-4 and "4" on the End of belt.
    [Fact]
    public void Color_SplitterLinesHaveTheirColorTags()
    {
        // Arrange and Act: draw the belt of hand example 13 with colours
        var component = RenderColoredCard([]);

        // Assert: what must come out
        var lines = component.FindAll(".splitter");
        Assert.Equal(["3", "4"], lines.Select(line => line.GetAttribute("data-color")));
        Assert.True(lines[0].ClassList.Contains("palette-3"));
        Assert.True(lines[1].ClassList.Contains("palette-4"));
    }
//End of Color Tags Test

//This test is used to test a card with no colours (like the old tests, or before the page gives any).
    // The expected result is no dot and no data-color: the lines look like before.
    [Fact]
    public void Color_NoSplitterColor_NoDotsAndNoTags()
    {
        // Arrange and Act: draw the belt of hand example 13 without colours
        var component = RenderCard(HandExample13Belt, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.Empty(component.FindComponents<ColorDot>());
        Assert.All(component.FindAll(".splitter"), line => Assert.Null(line.GetAttribute("data-color")));
    }
//End of No Colors Test

//This test is used to test a pick: the user picks colour 7 in the palette of the End of belt.
    // The End of belt feeds step 3 of flow 2 (flow number 1).
    // The expected result is one SplitterColorPick: flow 1, step 3, colour 7.
    [Fact]
    public void Color_PickColor7ForEndOfBelt_SendsItsInputAndTheColor()
    {
        // Arrange: draw the belt of hand example 13 with colours
        var picks = new List<SplitterColorPick>();
        var component = RenderColoredCard(picks);

        // Act: the user opens the palette of the End of belt and clicks colour 7
        component.FindAll(".splitter")[1].QuerySelector(".color-dot")!.Click();
        component.FindAll(".splitter")[1].QuerySelectorAll(".color-swatch")[6].Click();

        // Assert: what must come out
        var pick = Assert.Single(picks);
        Assert.Equal(new SplitterColorPick(1, 3, 7), pick);
    }
//End of Splitter Color Pick Test
}
