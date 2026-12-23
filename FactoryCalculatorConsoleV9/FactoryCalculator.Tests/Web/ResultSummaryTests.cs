// Tests of ResultSummary.razor (folder Components in Web).
// Gets CalculationResult Totals. Checks .output-summary, .summary-card,
// .machine-total, .raw-ore, .raw-ore-rate, .byproducts-card and .byproduct.
using Bunit;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Web.Components;

namespace FactoryCalculator.Tests.Web;

public class ResultSummaryTests : BunitContext
{
    private static string Squeeze(string text) =>
        string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

//This test is used to test machine sums and the order of the first steps.
    [Fact]
    public void Machines_SameTypeIsAdded_InFirstStepOrder()
    {
        // Arrange: two oil extractor steps with a constructor between them
        var totals = new CalculationResult(
            [
                new Step(TestItems.CrudeOil, Machine.OilExtractor, 2, [], 10),
                new Step(TestItems.IronPlate, Machine.Constructor, 1, [], 10),
                new Step(TestItems.CrudeOil, Machine.OilExtractor, 3, [], 20)
            ],
            []);

        // Act: draw the summary
        var component = Render<ResultSummary>(parameters => parameters
            .Add(p => p.Totals, totals));

        // Assert: one line per machine type, in first step order
        Assert.Equal(
            ["5 Oil Extractor", "1 Constructor"],
            component.FindAll(".output-summary > .summary-card .machine-total")
                .Select(line => Squeeze(line.TextContent)));
    }
//End of Machine Sums Test

//This test is used to test every raw material and its own rate span.
    [Fact]
    public void RawMaterials_EachHasNameAndRate_FluidUsesCubicMeters()
    {
        // Arrange: a solid and a fluid with small rates
        var totals = new CalculationResult(
            [],
            [
                new RawMaterial(TestItems.IronOre, 12.5),
                new RawMaterial(TestItems.CrudeOil, 7.25)
            ]);

        // Act: draw the summary
        var component = Render<ResultSummary>(parameters => parameters
            .Add(p => p.Totals, totals));

        // Assert: both materials keep their order, names and units
        var lines = component.FindAll(".output-summary .raw-ore");
        Assert.Equal(2, lines.Count);
        Assert.Equal("Iron Ore 12.5/min", Squeeze(lines[0].TextContent));
        Assert.Equal("Crude Oil 7.25 m³/min", Squeeze(lines[1].TextContent));
        Assert.Equal("12.5/min",
            Assert.Single(lines[0].QuerySelectorAll("span.raw-ore-rate")).TextContent.Trim());
        Assert.Equal("7.25 m³/min",
            Assert.Single(lines[1].QuerySelectorAll("span.raw-ore-rate")).TextContent.Trim());
    }
//End of Raw Materials Test

//This test is used to test that no by-products means exactly two cards.
    [Fact]
    public void NoByProducts_OnlyMachineAndRawOreCards()
    {
        // Arrange: empty totals have no by-products
        var totals = new CalculationResult([], []);

        // Act: draw the summary
        var component = Render<ResultSummary>(parameters => parameters
            .Add(p => p.Totals, totals));

        // Assert: the two cards keep their labels and order
        Assert.Single(component.FindAll("div.output-summary"));
        Assert.Equal(2, component.FindAll(".output-summary > .summary-card").Count);
        Assert.Equal(
            ["Total machines", "Raw ores needed"],
            component.FindAll(".output-summary > .summary-card > .summary-label")
                .Select(label => label.TextContent.Trim()));
        Assert.Empty(component.FindAll(".byproducts-card"));
        Assert.Empty(component.FindAll(".byproduct"));
    }
//End of No By-products Test

//This test is used to test the third card and one line per by-product.
    [Fact]
    public void ByProducts_ThirdCardHasEveryByProduct()
    {
        // Arrange: two by-products, one fluid and one solid
        var totals = new CalculationResult([], [])
        {
            ByProducts =
            [
                new RecipeOutput(TestItems.HeavyOilResidue, 4.5),
                new RecipeOutput(TestItems.PolymerResin, 6)
            ]
        };

        // Act: draw the summary
        var component = Render<ResultSummary>(parameters => parameters
            .Add(p => p.Totals, totals));

        // Assert: the last card has both by-products in their list order
        var cards = component.FindAll(".output-summary > .summary-card");
        Assert.Equal(3, cards.Count);
        Assert.True(cards[2].ClassList.Contains("byproducts-card"));
        Assert.Single(component.FindAll(".byproducts-card"));
        Assert.Equal("By-products",
            cards[2].QuerySelector(".summary-label")!.TextContent.Trim());

        var lines = cards[2].QuerySelectorAll(".byproduct");
        Assert.Equal(2, lines.Length);
        Assert.Equal("Heavy Oil Residue 4.5 m³/min", Squeeze(lines[0].TextContent));
        Assert.Equal("Polymer Resin 6/min", Squeeze(lines[1].TextContent));
        Assert.Equal("4.5 m³/min",
            Assert.Single(lines[0].QuerySelectorAll("span.byproduct-rate")).TextContent.Trim());
        Assert.Equal("6/min",
            Assert.Single(lines[1].QuerySelectorAll("span.byproduct-rate")).TextContent.Trim());
    }
//End of By-products Test

    // ===== Miner level (tests drafted by Sol 6.1, placed by Claude) =====

//This test is used to test the Miner level in machine totals.
    // The expected result is "3 Miner Mk.1", "3 Miner Mk.2" or "3 Miner Mk.3", and "1 Constructor".
    [Theory]
    [InlineData(MinerLevel.Mk1, "3 Miner Mk.1")]
    [InlineData(MinerLevel.Mk2, "3 Miner Mk.2")]
    [InlineData(MinerLevel.Mk3, "3 Miner Mk.3")]
    public void MinerLevel_OnlyMinerTotalShowsLevel(MinerLevel level, string expected)
    {
        // Arrange
        var totals = new CalculationResult(
        [
            new Step(TestItems.IronOre, Machine.Miner, 3, [], 180),
            new Step(TestItems.IronPlate, Machine.Constructor, 1, [], 20)
        ], []);

        // Act
        var component = Render<ResultSummary>(parameters => parameters
            .Add(p => p.Totals, totals)
            .Add(p => p.MinerLevel, level));

        // Assert
        Assert.Equal([expected, "1 Constructor"],
            component.FindAll(".machine-total").Select(line => Squeeze(line.TextContent)));
    }
//End of Miner Level Summary Test
}
