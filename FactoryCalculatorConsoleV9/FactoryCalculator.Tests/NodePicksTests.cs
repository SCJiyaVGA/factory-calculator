using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class NodePicksTests
{
    //This test is used to test only the makers with a quality, in maker order.
    [Fact]
    public void Of_Line_KeepsOnlyQualitiesInMakerOrder()
    {
        // Arrange: machine numbers differ from the maker order
        var line = Line(TestItems.IronOre, 1,
            Maker(Machine.Smelter, null, 1),
            Maker(Machine.Miner, NodeQuality.Pure, 8),
            Maker(Machine.WaterExtractor, null, 2),
            Maker(Machine.Miner, NodeQuality.Impure, 3),
            Maker(Machine.Miner, NodeQuality.Normal, 6));

        // Act: read the qualities
        var result = NodePicks.Of(line);

        // Assert: skip null and keep the maker order
        Assert.Equal(
            [NodeQuality.Pure, NodeQuality.Impure, NodeQuality.Normal],
            result);
    }
    //End of Line Qualities Test

    //This test is used to test lines without a node machine.
    [Fact]
    public void Of_LineWithoutNodes_IsEmpty()
    {
        // Arrange: a Smelter line, a Water Extractor line and an empty line
        var smelters = Line(TestItems.IronIngot, 1,
            Maker(Machine.Smelter, null));
        var water = Line(TestItems.Water, 1,
            Maker(Machine.WaterExtractor, null));
        var empty = Line(TestItems.IronOre, 1);

        // Act: read the qualities of each line
        var smelterPicks = NodePicks.Of(smelters);
        var waterPicks = NodePicks.Of(water);
        var emptyPicks = NodePicks.Of(empty);

        // Assert: each list is empty
        Assert.Empty(smelterPicks);
        Assert.Empty(waterPicks);
        Assert.Empty(emptyPicks);
    }
    //End of No Nodes Test

    //This test is used to test the quality order of a whole plan.
    // FactoryCalculator.Web/Pages/Home.razor:323
    [Fact]
    public void Of_Plan_OutputFirstThenMainLinesInOrder()
    {
        // Arrange: the line numbers differ from the list order
        var output = Line(TestItems.IronOre, 1,
            Maker(Machine.Miner, NodeQuality.Pure),
            Maker(Machine.Miner, NodeQuality.Normal, 2));
        var oil = Line(TestItems.CrudeOil, 2,
            Maker(Machine.OilExtractor, NodeQuality.Impure),
            Maker(Machine.OilExtractor, NodeQuality.Pure, 2));
        var water = Line(TestItems.Water, 1,
            Maker(Machine.WaterExtractor, null));
        var gas = Line(TestItems.NitrogenGas, 1,
            Maker(Machine.ResourceWellExtractor, NodeQuality.Normal));
        var plan = new ManifoldPlan(
            output.Item, 1, output, [oil, water, gas],
            new CalculationResult([], []));

        // Act: read all qualities
        var result = NodePicks.Of(plan);

        // Assert: output first, then each main line in its list order
        Assert.Equal(
            [
                NodeQuality.Pure, NodeQuality.Normal,
                NodeQuality.Impure, NodeQuality.Pure,
                NodeQuality.Normal
            ],
            result);
    }
    //End of Plan Order Test

    //This test is used to test the keys and values remembered for every line.
    [Fact]
    public void Remember_KeepsOutputAndEveryMainLineByItemAndNumber()
    {
        // Arrange: two lines share an item and two lines share a number
        var output = Line(TestItems.CrudeOil, 1,
            Maker(Machine.OilExtractor, NodeQuality.Pure));
        var ore1 = Line(TestItems.IronOre, 1,
            Maker(Machine.Miner, NodeQuality.Normal),
            Maker(Machine.Miner, NodeQuality.Impure, 2));
        var ore2 = Line(TestItems.IronOre, 2,
            Maker(Machine.Miner, NodeQuality.Pure, 3));
        var water = Line(TestItems.Water, 1,
            Maker(Machine.WaterExtractor, null));
        var plan = new ManifoldPlan(
            output.Item, 1, output, [ore1, ore2, water],
            new CalculationResult([], []));
        var picks = new NodePicks();

        // Act: remember the plan
        picks.Remember(plan);

        // Assert: each line has its own key, including the line without nodes
        Assert.Equal(4, picks.ByLine.Count);
        Assert.Equal(
            [NodeQuality.Pure],
            picks.ByLine[(TestItems.CrudeOil, 1)]);
        Assert.Equal(
            [NodeQuality.Normal, NodeQuality.Impure],
            picks.ByLine[(TestItems.IronOre, 1)]);
        Assert.Equal(
            [NodeQuality.Pure],
            picks.ByLine[(TestItems.IronOre, 2)]);
        Assert.Empty(picks.ByLine[(TestItems.Water, 1)]);
    }
    //End of Remember Every Line Test

    //This test is used to test that a new plan replaces the remembered lines.
    // FactoryCalculator.Web/Pages/Home.razor:452
    [Fact]
    public void Remember_NewPlan_RemovesOldLinesAndReplacesOldValues()
    {
        // Arrange: remember an output and two ore lines
        var output = Line(TestItems.IronIngot, 1,
            Maker(Machine.Smelter, null));
        var ore1 = Line(TestItems.IronOre, 1,
            Maker(Machine.Miner, NodeQuality.Normal),
            Maker(Machine.Miner, NodeQuality.Impure, 2));
        var ore2 = Line(TestItems.IronOre, 2,
            Maker(Machine.Miner, NodeQuality.Pure, 3));
        var oldPlan = new ManifoldPlan(
            output.Item, 1, output, [ore1, ore2],
            new CalculationResult([], []));
        var picks = new NodePicks();
        picks.Remember(oldPlan);

        var newOutput = Line(TestItems.IronOre, 1,
            Maker(Machine.Miner, NodeQuality.Pure));
        var newPlan = new ManifoldPlan(
            newOutput.Item, 1, newOutput, [],
            new CalculationResult([], []));

        // Act: remember the new plan
        picks.Remember(newPlan);

        // Assert: the old output and belt 2 are gone; belt 1 has its new value
        Assert.Single(picks.ByLine);
        Assert.False(picks.ByLine.ContainsKey((TestItems.IronIngot, 1)));
        Assert.False(picks.ByLine.ContainsKey((TestItems.IronOre, 2)));
        Assert.Equal(
            [NodeQuality.Pure],
            picks.ByLine[(TestItems.IronOre, 1)]);
    }
    //End of Replace Plan Test

    //This test is used to test that changing remembered picks leaves the plan alone.
    // FactoryCalculator.Web/Pages/Home.razor:460 creates a new quality list.
    [Fact]
    public void Remember_ThenSetAll_DoesNotChangeThePlansMakers()
    {
        // Arrange: remember qualities from the output and a main line
        var output = Line(TestItems.IronOre, 1,
            Maker(Machine.Miner, NodeQuality.Normal));
        var oil = Line(TestItems.CrudeOil, 1,
            Maker(Machine.OilExtractor, NodeQuality.Impure));
        var plan = new ManifoldPlan(
            output.Item, 1, output, [oil],
            new CalculationResult([], []));
        var picks = new NodePicks();
        picks.Remember(plan);

        // Act: change the remembered qualities
        picks.SetAll(NodeQuality.Pure);

        // Assert: the picks change, but the original makers keep their qualities
        Assert.Equal(
            [NodeQuality.Pure],
            picks.ByLine[(TestItems.IronOre, 1)]);
        Assert.Equal(
            [NodeQuality.Pure],
            picks.ByLine[(TestItems.CrudeOil, 1)]);
        Assert.Equal(NodeQuality.Normal, output.Makers[0].Quality);
        Assert.Equal(NodeQuality.Impure, oil.Makers[0].Quality);
    }
    //End of Independent Picks Test

    //This test is used to test one place on one line.
    // FactoryCalculator.Web/Pages/Home.razor:483
    [Theory]
    [InlineData(1, NodeQuality.Pure, NodeQuality.Impure)]
    [InlineData(2, NodeQuality.Normal, NodeQuality.Pure)]
    public void Set_ChangesOnlyTheChosenLineAndPlace(
        int place, NodeQuality expectedFirst, NodeQuality expectedSecond)
    {
        // Arrange: belt 2 starts with machine 7, but its first place is still 1
        var output = Line(TestItems.IronIngot, 1,
            Maker(Machine.Smelter, null));
        var ore1 = Line(TestItems.IronOre, 1,
            Maker(Machine.Miner, NodeQuality.Normal));
        var ore2 = Line(TestItems.IronOre, 2,
            Maker(Machine.Miner, NodeQuality.Normal, 7),
            Maker(Machine.Miner, NodeQuality.Impure, 8),
            Maker(Machine.Miner, NodeQuality.Normal, 9));
        var copper = Line(TestItems.CopperOre, 2,
            Maker(Machine.Miner, NodeQuality.Impure));
        var plan = new ManifoldPlan(
            output.Item, 1, output, [ore1, ore2, copper],
            new CalculationResult([], []));
        var picks = new NodePicks();
        picks.Remember(plan);

        // Act: pick Pure at one place on Iron Ore belt 2
        picks.Set(new LineNodePick(
            TestItems.IronOre, 2, place, NodeQuality.Pure));

        // Assert: all other places and lines stay the same
        Assert.Equal(4, picks.ByLine.Count);
        Assert.Equal(
            [expectedFirst, expectedSecond, NodeQuality.Normal],
            picks.ByLine[(TestItems.IronOre, 2)]);
        Assert.Equal(
            [NodeQuality.Normal],
            picks.ByLine[(TestItems.IronOre, 1)]);
        Assert.Equal(
            [NodeQuality.Impure],
            picks.ByLine[(TestItems.CopperOre, 2)]);
        Assert.Empty(picks.ByLine[(TestItems.IronIngot, 1)]);
    }
    //End of One Place Test

    //This test is used to test every pick, including picks on the output line.
    // FactoryCalculator.Web/Pages/Home.razor:353
    [Theory]
    [InlineData(NodeQuality.Impure)]
    [InlineData(NodeQuality.Normal)]
    [InlineData(NodeQuality.Pure)]
    public void SetAll_ChangesEveryPickAndKeepsEmptyLines(NodeQuality quality)
    {
        // Arrange: different qualities, several lines and a line without nodes
        var output = Line(TestItems.CrudeOil, 1,
            Maker(Machine.OilExtractor, NodeQuality.Pure),
            Maker(Machine.OilExtractor, NodeQuality.Impure, 2));
        var ore1 = Line(TestItems.IronOre, 1,
            Maker(Machine.Miner, NodeQuality.Normal),
            Maker(Machine.Miner, NodeQuality.Impure, 2));
        var ore2 = Line(TestItems.IronOre, 2,
            Maker(Machine.Miner, NodeQuality.Pure, 3));
        var water = Line(TestItems.Water, 1,
            Maker(Machine.WaterExtractor, null));
        var plan = new ManifoldPlan(
            output.Item, 1, output, [ore1, ore2, water],
            new CalculationResult([], []));
        var picks = new NodePicks();
        picks.Remember(plan);

        // Act: choose one quality for all nodes
        picks.SetAll(quality);

        // Assert: every existing pick changes; the empty line stays present
        Assert.Equal(4, picks.ByLine.Count);
        Assert.Equal([quality, quality], picks.ByLine[(TestItems.CrudeOil, 1)]);
        Assert.Equal([quality, quality], picks.ByLine[(TestItems.IronOre, 1)]);
        Assert.Equal([quality], picks.ByLine[(TestItems.IronOre, 2)]);
        Assert.Empty(picks.ByLine[(TestItems.Water, 1)]);
    }
    //End of All Picks Test

    //This test is used to test the empty start and clearing remembered picks.
    // FactoryCalculator.Web/Pages/Home.razor:508
    [Fact]
    public void Clear_RemovesEveryEntry()
    {
        // Arrange: ByLine starts empty, then remembers output and main lines
        var picks = new NodePicks();
        Assert.Empty(picks.ByLine);

        var output = Line(TestItems.CrudeOil, 1,
            Maker(Machine.OilExtractor, NodeQuality.Pure));
        var ore = Line(TestItems.IronOre, 1,
            Maker(Machine.Miner, NodeQuality.Normal));
        var water = Line(TestItems.Water, 1,
            Maker(Machine.WaterExtractor, null));
        var plan = new ManifoldPlan(
            output.Item, 1, output, [ore, water],
            new CalculationResult([], []));
        picks.Remember(plan);
        Assert.Equal(3, picks.ByLine.Count);

        // Act: clear the picks
        picks.Clear();

        // Assert: even the entries with empty lists are gone
        Assert.Empty(picks.ByLine);
    }
    //End of Clear Test

    //This test is used to test giving ByLine to the real Manifold.Plan.
    // FactoryCalculator.Core/Calculation/Manifold.cs:199
    [Fact]
    public void ByLine_GivenToManifoldPlan_KeepsTheChangedMinerQuality()
    {
        // Arrange: remember a real plan with a Normal Miner
        var manifold = new Manifold(TestRecipes.Load());
        var levels = new LineLevels(BeltLevel.Mk1, PipeLevel.Mk1);
        var picks = new NodePicks();
        var plan = manifold.Plan(
            TestItems.IronIngot, 60, levels, picks.ByLine);
        var ore = plan.MainLines.Single(line =>
            line.Item == TestItems.IronOre && line.Number == 1);
        var originalMaker = ore.Makers[0];
        Assert.Equal(Machine.Miner, originalMaker.Machine);
        Assert.Equal(NodeQuality.Normal, originalMaker.Quality);
        picks.Remember(plan);

        // Act: change this Miner to Pure and plan again with ByLine
        picks.Set(new LineNodePick(
            ore.Item, ore.Number, 1, NodeQuality.Pure));
        var nextPlan = manifold.Plan(
            TestItems.IronIngot, 60, levels, picks.ByLine);

        // Assert: the same line and maker place now have a Pure Miner
        var nextOre = nextPlan.MainLines.Single(line =>
            line.Item == ore.Item && line.Number == ore.Number);
        var nextMaker = nextOre.Makers[0];
        Assert.Equal(Machine.Miner, nextMaker.Machine);
        Assert.Equal(originalMaker.Tile.Number, nextMaker.Tile.Number);
        Assert.Equal(NodeQuality.Pure, nextMaker.Quality);
    }
    //End of Manifold Picks Test

    // Helper: make a machine card without recipe calculations.
    private static LineMaker Maker(
        Machine machine, NodeQuality? quality, int number = 1)
    {
        return new LineMaker(
            machine, quality, new MachineTile(number, 1, [], 1));
    }

    // Helper: make a line whose makers are in the given order.
    private static MainLine Line(
        Item item, int number, params LineMaker[] makers)
    {
        return new MainLine(item, number, makers.Length, makers.ToList(), []);
    }
}
