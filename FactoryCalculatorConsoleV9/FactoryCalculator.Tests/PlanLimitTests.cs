using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class PlanLimitTests
{
    [Fact]
    public void Plan_TooManyOutputMachines_RejectsTheRequest()
    {
        var manifold = new Manifold(TestRecipes.Load());

        Assert.ThrowsAny<InvalidOperationException>(() =>
            manifold.Plan(TestItems.IronOre, 600060, TestLevels.BeltMk1PipeMk1, []));
    }

    [Fact]
    public void Plan_MachineBudgetIsSharedAcrossAllItems()
    {
        var manifold = new Manifold(TestRecipes.Load());
        var levels = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2);

        Assert.ThrowsAny<InvalidOperationException>(() =>
            manifold.Plan(TestItems.IronPlate, 90000, levels, []));
    }

    [Fact]
    public void Makers_DirectCallsAlsoHaveAMachineBudget()
    {
        var manifold = new Manifold(TestRecipes.Load());

        Assert.ThrowsAny<InvalidOperationException>(() =>
            manifold.Makers(TestItems.IronOre, 600060, TestLevels.BeltMk1PipeMk1, [], 1));
    }

    [Fact]
    public void Plan_FailureDoesNotConsumeTheNextRequestsBudget()
    {
        var manifold = new Manifold(TestRecipes.Load());
        Assert.ThrowsAny<InvalidOperationException>(() =>
            manifold.Plan(TestItems.IronOre, 600060, TestLevels.BeltMk1PipeMk1, []));

        var plan = manifold.Plan(TestItems.IronOre, 60, TestLevels.BeltMk1PipeMk1, []);

        Assert.Single(plan.Output.Makers);
    }

    [Fact]
    public void Plan_ExactlyTheMachineLimitIsAllowed()
    {
        var plan = new Manifold(TestRecipes.Load()).Plan(TestItems.IronOre,
            Manifold.MaximumMachines * 60, TestLevels.BeltMk1PipeMk1, []);

        Assert.Equal(Manifold.MaximumMachines, plan.Output.Makers.Count);
    }

    [Fact]
    public void Lines_DirectCallsAlsoShareALineBudget()
    {
        var recipe = new Recipe(Guid.NewGuid(), Machine.Constructor, [], [new(TestItems.IronOre, 1200)]);
        var users = Enumerable.Range(1, Manifold.MaximumLines + 1)
            .Select(number => new LineUser(TestItems.IronIngot, number, 1200)).ToList();
        var manifold = new Manifold([recipe]);

        Assert.Throws<PlanTooLargeException>(() => manifold.Lines(TestItems.IronOre, users,
            new(BeltLevel.Mk6, PipeLevel.Mk2), []));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Plan_InvalidRateIsRejectedBeforeConstruction(double rate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Manifold(TestRecipes.Load())
            .Plan(TestItems.IronOre, rate, TestLevels.BeltMk1PipeMk1, []));
    }

    [Fact]
    public void Plan_MaximumAcceptedIntegerCannotExhaustMemory()
    {
        Assert.Throws<PlanTooLargeException>(() => new Manifold(TestRecipes.Load())
            .Plan(TestItems.IronOre, int.MaxValue, TestLevels.BeltMk1PipeMk1, []));
    }
}
