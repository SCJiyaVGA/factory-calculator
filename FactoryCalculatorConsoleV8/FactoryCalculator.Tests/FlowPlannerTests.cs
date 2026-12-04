// These tests were written by Claude as the "teammate", before the code exists (week 7, #33).
// Jiya writes FlowPlanner (Core, namespace FactoryCalculator.Core.Calculation) to make them pass.
// Spec.md (belt rules):
//   One flow only:  Lower target = roundDOWN(wanted * Lower factor) to 2 decimals, when a line is over.
//   Parallel flows: Flows = the biggest roundUP(Output per minute / Line speed), Flow wanted = wanted / Flows.
//   A line is a step output or a by-product. Flows are never merged. Every flow has its own qualities.
// No hand numbers here: these tests check the rules (see BeltCheck.cs).
// The tests with your numbers (hand examples 9 and 10, 4 Rotor on Mk.1) come later.
// Mk.6 carries 1200/min: 30 Iron Ingot is far under it, so "nothing is over" there.
// Week 8 (belt and pipe split): the planner gets a LineLevels (belt and pipe), see TestLevels.cs.
using FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public class FlowPlannerTests
{
    private static readonly Calculator RealCalculator = new(TestRecipes.Load());

    // No picks for any flow (every Miner is Impure, like Calculate with no picks).
    private static List<Dictionary<int, NodeQuality>> NoPicks() => [];

//This test is used to test the Lower factor when nothing is over.
    // The expected result is 1, so the target does not change.
    [Fact]
    public void LowerFactor_NothingOver_Is1()
    {
        // Arrange: 30 Iron Ingot on Mk.6
        var result = RealCalculator.Calculate(TestItems.IronIngot, 30, null, TestLevels.BeltMk6PipeMk2);

        // Act: get the Lower factor
        var factor = FlowPlanner.LowerFactor(result, TestLevels.BeltMk6PipeMk2);

        // Assert: what must come out
        Assert.Equal(1.0, factor);
    }
//End of Lower Factor Nothing Over Test

//This test is used to test the Lower factor when a line is over: 20 Rotor on Mk.1.
    // The expected result is above 0 and under 1.
    [Fact]
    public void LowerFactor_Rotor20Mk1_Under1()
    {
        // Arrange: 20 Rotor on Mk.1
        var result = RealCalculator.Calculate(TestItems.Rotor, 20, null, TestLevels.BeltMk1PipeMk1);

        // Act: get the Lower factor
        var factor = FlowPlanner.LowerFactor(result, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.True(factor > 0.0 && factor < 1.0, $"Lower factor {factor}");
    }
//End of Lower Factor Over Test

//This test is used to test the number of flows when nothing is over.
    // The expected result is 1 flow.
    [Fact]
    public void FlowCount_NothingOver_Is1()
    {
        // Arrange: 30 Iron Ingot on Mk.6
        var result = RealCalculator.Calculate(TestItems.IronIngot, 30, null, TestLevels.BeltMk6PipeMk2);

        // Act: get the number of flows
        var flows = FlowPlanner.FlowCount(result, TestLevels.BeltMk6PipeMk2);

        // Assert: what must come out
        Assert.Equal(1, flows);
    }
//End of Flow Count Nothing Over Test

//This test is used to test the number of flows when a line is over: 20 Rotor on Mk.1.
    // The expected result is more than 1 flow.
    [Fact]
    public void FlowCount_Rotor20Mk1_MoreThan1()
    {
        // Arrange: 20 Rotor on Mk.1
        var result = RealCalculator.Calculate(TestItems.Rotor, 20, null, TestLevels.BeltMk1PipeMk1);

        // Act: get the number of flows
        var flows = FlowPlanner.FlowCount(result, TestLevels.BeltMk1PipeMk1);

        // Assert: what must come out
        Assert.True(flows > 1, $"{flows} flows");
    }
//End of Flow Count Over Test

//This test is used to test a plan where nothing is over, with the switch off and on.
    // The expected result is 1 flow that makes the whole 30, and the target is not lowered.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Plan_NothingOver_OneFlowWithTheWholeTarget(bool parallel)
    {
        // Arrange: the planner with the real recipes
        var planner = new FlowPlanner(RealCalculator);

        // Act: plan 30 Iron Ingot on Mk.6
        var plan = planner.Plan(TestItems.IronIngot, 30, TestLevels.BeltMk6PipeMk2, parallel, NoPicks());

        // Assert: what must come out
        var flow = Assert.Single(plan.Flows);
        Assert.Equal(30, plan.FlowWanted);
        Assert.False(plan.IsLowered);
        Assert.Equal(30, flow.Steps[0].OutputPerMinute);
    }
//End of Nothing Over Plan Test

//This test is used to test "One flow only" when a line is over: 20 Rotor on Mk.1.
    // The expected result is:
    //   - 1 flow, the target is lowered, under 20 and above 0, with at most 2 decimals
    //   - the flow makes the Lower target, and no line of it is over
    //   - the Lower target is as big as possible: 0.01 more would put a line over (round DOWN)
    [Fact]
    public void Plan_OneFlowRotor20Mk1_LowersTheTarget()
    {
        // Arrange: the planner with the real recipes
        var planner = new FlowPlanner(RealCalculator);

        // Act: plan 20 Rotor on Mk.1, switch off
        var plan = planner.Plan(TestItems.Rotor, 20, TestLevels.BeltMk1PipeMk1, false, NoPicks());

        // Assert: what must come out
        var flow = Assert.Single(plan.Flows);
        Assert.True(plan.IsLowered);
        Assert.True(plan.FlowWanted > 0 && plan.FlowWanted < 20, $"Lower target {plan.FlowWanted}");
        Assert.Equal(Math.Round(plan.FlowWanted, 2), plan.FlowWanted);
        Assert.Equal(plan.FlowWanted, flow.Steps[0].OutputPerMinute);
        BeltCheck.NoLineOver(flow, TestLevels.BeltMk1PipeMk1);
        var aBitMore = RealCalculator.Calculate(TestItems.Rotor, plan.FlowWanted + 0.01, null, TestLevels.BeltMk1PipeMk1);
        Assert.True(BeltCheck.SomeLineOver(aBitMore, TestLevels.BeltMk1PipeMk1), "0.01 more is still not over: the Lower target is too small");
    }
//End of One Flow Lowered Test

//This test is used to test that the planner uses the pipe level for a fluid (Week 8, belt and pipe split).
    // 400 m³ Crude Oil per minute is one pipe line: over pipe Mk.1 (300), under pipe Mk.2 (600).
    // The belt is Mk.6 both times, so only the pipe level is different.
    // The expected result is: lowered on pipe Mk.1 (and no line over), not lowered on pipe Mk.2.
    // No hand numbers: only the speeds from Spec.md.
    [Fact]
    public void Plan_OneFlowCrudeOil400_LowersOnlyOnPipeMk1()
    {
        // Arrange: the planner, and belt Mk.6 with each pipe level
        var planner = new FlowPlanner(RealCalculator);
        var pipeMk1 = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk1);
        var pipeMk2 = new LineLevels(BeltLevel.Mk6, PipeLevel.Mk2);

        // Act: plan 400 Crude Oil on both, switch off
        var onPipeMk1 = planner.Plan(TestItems.CrudeOil, 400, pipeMk1, false, NoPicks());
        var onPipeMk2 = planner.Plan(TestItems.CrudeOil, 400, pipeMk2, false, NoPicks());

        // Assert: what must come out
        Assert.True(onPipeMk1.IsLowered, "pipe Mk.1 is 300 m³/min, 400 is over it");
        BeltCheck.NoLineOver(onPipeMk1.Flows[0], pipeMk1);
        Assert.False(onPipeMk2.IsLowered, "pipe Mk.2 is 600 m³/min, 400 is under it");
    }
//End of One Flow Pipe Level Test

//This test is used to test "Parallel flows" when a line is over: 20 Rotor on Mk.1.
    // The expected result is:
    //   - more than 1 flow, the target is not lowered, all flows together make 20
    //   - every flow makes Flow wanted, and no line of any flow is over
    //   - the number of flows is as small as possible: one flow less would put a line over
    [Fact]
    public void Plan_ParallelRotor20Mk1_SplitsTheTarget()
    {
        // Arrange: the planner with the real recipes
        var planner = new FlowPlanner(RealCalculator);

        // Act: plan 20 Rotor on Mk.1, switch on
        var plan = planner.Plan(TestItems.Rotor, 20, TestLevels.BeltMk1PipeMk1, true, NoPicks());

        // Assert: what must come out
        Assert.True(plan.Flows.Count > 1, $"{plan.Flows.Count} flows");
        Assert.False(plan.IsLowered);
        Assert.Equal(20, plan.FlowWanted * plan.Flows.Count, 6);
        foreach (var flow in plan.Flows)
        {
            Assert.Equal(plan.FlowWanted, flow.Steps[0].OutputPerMinute);
            BeltCheck.NoLineOver(flow, TestLevels.BeltMk1PipeMk1);
        }
        var oneFlowLess = RealCalculator.Calculate(TestItems.Rotor, 20.0 / (plan.Flows.Count - 1), null, TestLevels.BeltMk1PipeMk1);
        Assert.True(BeltCheck.SomeLineOver(oneFlowLess, TestLevels.BeltMk1PipeMk1), "one flow less is still not over: too many flows");
    }
//End of Parallel Flows Test

//This test is used to test the totals of parallel flows: 20 Rotor on Mk.1.
    // The expected result is:
    //   - Totals has every step of every flow
    //   - the raw materials of all flows add up to the raw materials of the whole 20 (the level never changes Needed)
    //   - the machine totals are the machine totals of each flow added up
    [Fact]
    public void Plan_ParallelRotor20Mk1_TotalsAddUpAllFlows()
    {
        // Arrange: the planner, and the whole 20 Rotor with no level
        var planner = new FlowPlanner(RealCalculator);
        var whole = RealCalculator.Calculate(TestItems.Rotor, 20);

        // Act: plan 20 Rotor on Mk.1, switch on
        var plan = planner.Plan(TestItems.Rotor, 20, TestLevels.BeltMk1PipeMk1, true, NoPicks());

        // Assert: what must come out
        Assert.Equal(plan.Flows.Sum(flow => flow.Steps.Count), plan.Totals.Steps.Count);
        var rawMaterial = Assert.Single(plan.Totals.RawMaterials);
        Assert.Equal(TestItems.IronOre, rawMaterial.Item);
        Assert.Equal(whole.RawMaterials[0].PerMinute, rawMaterial.PerMinute, 6);
        var totals = MachineTotals.ByType(plan.Totals);
        foreach (var machine in totals.Keys)
        {
            var addedUp = plan.Flows.Sum(flow => flow.Steps.Where(step => step.Machine == machine).Sum(step => step.MachineCount));
            Assert.Equal(addedUp, totals[machine]);
        }
    }
//End of Parallel Totals Test

//This test is used to test that every flow uses its own node qualities: 120 Iron Ingot on Mk.1, switch on.
    // Step 1 of an Iron Ingot flow is the Miner. Flow 1 gets Pure, flow 2 gets no pick.
    // The expected result is more than 1 flow, the Miner of flow 1 is Pure, the Miner of flow 2 is Impure.
    [Fact]
    public void Plan_ParallelIronIngot120Mk1_EachFlowUsesItsOwnQualities()
    {
        // Arrange: the planner, a Pure pick for the Miner of flow 1 only
        var planner = new FlowPlanner(RealCalculator);
        List<Dictionary<int, NodeQuality>> picks = [new() { [1] = NodeQuality.Pure }];

        // Act: plan 120 Iron Ingot on Mk.1, switch on
        var plan = planner.Plan(TestItems.IronIngot, 120, TestLevels.BeltMk1PipeMk1, true, picks);

        // Assert: what must come out
        Assert.True(plan.Flows.Count > 1, $"{plan.Flows.Count} flows");
        Assert.Equal(NodeQuality.Pure, plan.Flows[0].Steps[1].Quality);
        Assert.Equal(NodeQuality.Impure, plan.Flows[1].Steps[1].Quality);
    }
//End of Own Qualities Test

//This test is used to test "One flow only" with a pick: the one flow uses the picks of flow 1.
    // The expected result is the Miner of the flow is Pure.
    [Fact]
    public void Plan_OneFlow_UsesThePicksOfFlow1()
    {
        // Arrange: the planner, a Pure pick for the Miner of flow 1
        var planner = new FlowPlanner(RealCalculator);
        List<Dictionary<int, NodeQuality>> picks = [new() { [1] = NodeQuality.Pure }];

        // Act: plan 30 Iron Ingot on Mk.6, switch off
        var plan = planner.Plan(TestItems.IronIngot, 30, TestLevels.BeltMk6PipeMk2, false, picks);

        // Assert: what must come out
        Assert.Equal(NodeQuality.Pure, Assert.Single(plan.Flows).Steps[1].Quality);
    }
//End of One Flow Picks Test

//This test is used to test Totals with two flows of 50 Plastic (Spec example 7 has a by-product).
    // The expected result is twice the steps of one flow, one Crude Oil line with twice the Crude Oil,
    // and one Heavy Oil Residue line with twice the by-product.
    [Fact]
    public void Totals_TwoPlastic50Flows_AddsEverythingUp()
    {
        // Arrange: one flow of 50 Plastic, two times
        var oneFlow = RealCalculator.Calculate(TestItems.Plastic, 50);

        // Act: add the two flows together
        var totals = FlowPlanner.Totals([oneFlow, oneFlow]);

        // Assert: what must come out
        Assert.Equal(oneFlow.Steps.Count * 2, totals.Steps.Count);
        var crudeOil = Assert.Single(totals.RawMaterials);
        Assert.Equal(oneFlow.RawMaterials[0].PerMinute * 2, crudeOil.PerMinute);
        var heavyOil = Assert.Single(totals.ByProducts);
        Assert.Equal(oneFlow.ByProducts[0].PerMinute * 2, heavyOil.PerMinute);
    }
//End of Totals Test

    // The machine totals of a plan, like "4 Constructor" (the same numbers the page shows).
    private static Dictionary<Machine, int> TotalsOf(FlowPlan plan) => MachineTotals.ByType(plan.Totals);

//This test is used to test hand example 9: 4 Rotor per minute on Mk.1, One flow only.
    // From Spec example 9: the Screw line (100) is over 60, Lower factor 0.6, Lower target roundDOWN(4 * 0.6) = 2.4.
    // The expected result is 1 flow of 2.4 Rotor, lowered, with 1 Assembler, 4 Constructors, 2 Smelters, 2 Miners and 27 Iron Ore.
    [Fact]
    public void Plan_Rotor4Mk1OneFlow_HandExample9()
    {
        // Arrange: the planner with the real recipes
        var planner = new FlowPlanner(RealCalculator);

        // Act: plan 4 Rotor on Mk.1, switch off
        var plan = planner.Plan(TestItems.Rotor, 4, TestLevels.BeltMk1PipeMk1, false, NoPicks());

        // Assert: what must come out
        Assert.Single(plan.Flows);
        Assert.True(plan.IsLowered);
        Assert.Equal(2.4, plan.FlowWanted);
        var totals = TotalsOf(plan);
        Assert.Equal(4, totals.Count);
        Assert.Equal(1, totals[Machine.Assembler]);
        Assert.Equal(4, totals[Machine.Constructor]);
        Assert.Equal(2, totals[Machine.Smelter]);
        Assert.Equal(2, totals[Machine.Miner]);
        Assert.Equal([new RawMaterial(TestItems.IronOre, 27)], plan.Totals.RawMaterials);
    }
//End of Hand Example 9 Plan Test

//This test is used to test hand example 10: 4 Rotor per minute on Mk.1, Parallel flows.
    // From Spec example 10: Flows = RoundUP(100 / 60) = 2 (the Screw line), Flow wanted = 4 / 2 = 2.
    // One flow: 1 Assembler, 4 Constructors, 2 Smelters, 2 Miners, 22.5 Iron Ore.
    // The expected result is 2 flows of 2 Rotor, not lowered, and the totals 2 Assemblers, 8 Constructors,
    // 4 Smelters, 4 Miners and 45 Iron Ore.
    [Fact]
    public void Plan_Rotor4Mk1Parallel_HandExample10()
    {
        // Arrange: the planner with the real recipes
        var planner = new FlowPlanner(RealCalculator);

        // Act: plan 4 Rotor on Mk.1, switch on
        var plan = planner.Plan(TestItems.Rotor, 4, TestLevels.BeltMk1PipeMk1, true, NoPicks());

        // Assert: what must come out
        Assert.Equal(2, plan.Flows.Count);
        Assert.False(plan.IsLowered);
        Assert.Equal(2, plan.FlowWanted);
        Assert.All(plan.Flows, flow => Assert.Equal([new RawMaterial(TestItems.IronOre, 22.5)], flow.RawMaterials));
        var totals = TotalsOf(plan);
        Assert.Equal(4, totals.Count);
        Assert.Equal(2, totals[Machine.Assembler]);
        Assert.Equal(8, totals[Machine.Constructor]);
        Assert.Equal(4, totals[Machine.Smelter]);
        Assert.Equal(4, totals[Machine.Miner]);
        Assert.Equal([new RawMaterial(TestItems.IronOre, 45)], plan.Totals.RawMaterials);
    }
//End of Hand Example 10 Plan Test
}
