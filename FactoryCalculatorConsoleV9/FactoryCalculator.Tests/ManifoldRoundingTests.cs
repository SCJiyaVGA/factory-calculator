using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class ManifoldRoundingTests
{
    private static Manifold WithOutputRate(double rate) => new(
        [new Recipe(Guid.NewGuid(), Machine.Constructor, [], [new(TestItems.IronIngot, rate)])]);

    [Fact]
    public void Plan_UraniumFuelRod4_HasTenOutputManufacturers()
    {
        var plan = new Manifold(TestRecipes.Load()).Plan(
            TestItems.UraniumFuelRod, 4, TestLevels.BeltMk1PipeMk1, []);

        Assert.Equal(10, plan.Output.Makers.Count);
        Assert.All(plan.Output.Makers, maker =>
        {
            Assert.Equal(Machine.Manufacturer, maker.Machine);
            Assert.Equal(1, maker.Tile.Use, 9);
        });
    }

    [Theory]
    [InlineData(0.1, 3)]
    [InlineData(0.4, 10)]
    [InlineData(0.1, 10_000)]
    [InlineData(0.3, 10_000)]
    [InlineData(1e-18, 10)]
    [InlineData(100, 100)]
    public void Makers_WholeNumberOfDecimalOutputs_HasNoExtraMachine(double rate, int count)
    {
        var load = rate * count;

        var makers = WithOutputRate(rate).Makers(TestItems.IronIngot, load,
            TestLevels.BeltMk6PipeMk2, [], 5);

        Assert.Equal(count, makers.Count);
        Assert.Equal(count + 4, makers[^1].Tile.Number);
        Assert.All(makers, maker => Assert.Equal(1, maker.Tile.Use, 9));
        Assert.InRange(Math.Abs(makers.Sum(maker => maker.Tile.OutputPerMinute) / load - 1), 0, 1e-9);
    }

    [Theory]
    [InlineData(1e-20)]
    [InlineData(1e-12)]
    [InlineData(1e-6)]
    public void Makers_TinyPositiveLoad_StillHasOnePartlyUsedMachine(double load)
    {
        var maker = Assert.Single(WithOutputRate(10).Makers(TestItems.IronIngot, load,
            TestLevels.BeltMk1PipeMk1, [], 1));

        Assert.True(maker.Tile.Use > 0);
        Assert.InRange(maker.Tile.OutputPerMinute / load, 0.999999999, 1.000000001);
    }

    [Theory]
    [InlineData(1e-18)]
    [InlineData(0.1)]
    [InlineData(30)]
    public void Makers_RealSmallRemainder_StillAddsAPartialMachine(double rate)
    {
        var load = rate * 3.0000001;

        var makers = WithOutputRate(rate).Makers(TestItems.IronIngot, load,
            TestLevels.BeltMk6PipeMk2, [], 1);

        Assert.Equal(4, makers.Count);
        Assert.InRange(makers[^1].Tile.Use, 0.00000009, 0.00000011);
        Assert.InRange(makers.Sum(maker => maker.Tile.OutputPerMinute) / load, 0.999999999, 1.000000001);
    }

    [Fact]
    public void Makers_RealPartialMachineBeyondTheLimit_StillRejectsTheRequest()
    {
        Assert.Throws<PlanTooLargeException>(() => WithOutputRate(0.1).Makers(
            TestItems.IronIngot, 0.1 * (Manifold.MaximumMachines + 0.001),
            TestLevels.BeltMk1PipeMk1, [], 1));
    }

    [Fact]
    public void Plan_SummedDownstreamInputs_DoNotAddARoundingOnlyMachine()
    {
        List<Recipe> recipes =
        [
            new(Guid.NewGuid(), Machine.Constructor, [new(TestItems.IronOre, 0.1)], [new(TestItems.IronIngot, 1)]),
            new(Guid.NewGuid(), Machine.Constructor, [], [new(TestItems.IronOre, 0.3)])
        ];

        var plan = new Manifold(recipes).Plan(TestItems.IronIngot, 3, TestLevels.BeltMk1PipeMk1, []);

        var line = Assert.Single(plan.MainLines);
        Assert.Equal(3, plan.Output.Makers.Count);
        Assert.Equal(3, line.Users.Count);
        Assert.Equal(1, Assert.Single(line.Makers).Tile.Use);
        Assert.Equal(4, plan.Totals.Steps.Sum(step => step.MachineCount));
    }

    [Theory]
    [InlineData(nameof(TestItems.UraniumFuelRod), 4, BeltLevel.Mk1, PipeLevel.Mk1, NodeQuality.Normal)]
    [InlineData(nameof(TestItems.UraniumFuelRod), 4, BeltLevel.Mk6, PipeLevel.Mk2, NodeQuality.Pure)]
    [InlineData(nameof(TestItems.PlutoniumFuelRod), 1, BeltLevel.Mk1, PipeLevel.Mk1, NodeQuality.Impure)]
    [InlineData(nameof(TestItems.PlutoniumFuelRod), 1, BeltLevel.Mk6, PipeLevel.Mk2, NodeQuality.Normal)]
    [InlineData(nameof(TestItems.NuclearPasta), 1, BeltLevel.Mk1, PipeLevel.Mk1, NodeQuality.Pure)]
    [InlineData(nameof(TestItems.NuclearPasta), 1, BeltLevel.Mk6, PipeLevel.Mk2, NodeQuality.Impure)]
    public void Plan_DecimalRecipes_HaveNoRoundingOnlyMakers(string itemName, double wanted,
        BeltLevel belt, PipeLevel pipe, NodeQuality quality)
    {
        var plan = new Manifold(TestRecipes.Load()).Plan(TestItems.Get(itemName), wanted, new(belt, pipe), [], quality);

        foreach (var line in plan.MainLines.Prepend(plan.Output))
        {
            Assert.All(line.Makers, maker => Assert.InRange(maker.Tile.Use, 1e-9, 1));
            Assert.InRange(Math.Abs(line.Makers.Sum(maker => maker.Tile.OutputPerMinute) / line.PerMinute - 1), 0, 1e-9);
        }
    }
}
