namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// The flow rules from Spec.md (belt rules): "One flow only" lowers the target, "Parallel flows" splits it.
// A line is one step output or one by-product of one step. It is over when it is more than its line speed.
// Tests: FlowPlannerTests

public class FlowPlanner
{
    private readonly Calculator calculator;
    private readonly Manifold manifold;
    // Week 8 (#38, parameter added by Claude so the tests compile): the planner gets the Manifold too (Spec.md, Manifold).
    // TODO (Jiya): keep it like calculator: a field "private readonly Manifold manifold;" under the calculator field,
    // and "this.manifold = manifold;" here. Tests: FlowPlannerTests (Plan_Screw100Mk1Parallel_HandExample13, Plan_Parallel_UsesTheMinerPicks)
    public FlowPlanner(Calculator calculator, Manifold manifold)
    {
        this.calculator = calculator;
        this.manifold = manifold;
    }

    // Spec.md: Lower factor = the smallest of (Line speed / Output per minute) for every step output and every by-product.
    public static double LowerFactor(CalculationResult result, LineLevels levels)
    {
        var factor = 1.0;
        foreach (var step in result.Steps)
        {
            var lineSpeed = LineSpeeds.For(step.Item, levels);
            factor = Math.Min(factor, lineSpeed / step.OutputPerMinute);
            foreach (var byProduct in step.ByProducts)
            {
                var byProductSpeed = LineSpeeds.For(byProduct.Item, levels);
                factor = Math.Min(factor, byProductSpeed / byProduct.PerMinute);
            }
        }

        return factor;
    }

    // Spec.md: Flows = the biggest of roundUP(Output per minute / Line speed) for every step output and every by-product.
    public static int FlowCount(CalculationResult result, LineLevels levels)
    {
        var flows = 1;
        foreach (var step in result.Steps)
        {
            var lineSpeed = LineSpeeds.For(step.Item, levels);
            var stepFlows = (int)Math.Ceiling(step.OutputPerMinute / lineSpeed);
            flows = Math.Max(flows, stepFlows);
            foreach (var byProduct in step.ByProducts)
            {
                var byProductSpeed = LineSpeeds.For(byProduct.Item, levels);
                var byProductFlows = (int)Math.Ceiling(byProduct.PerMinute / byProductSpeed);
                flows = Math.Max(flows, byProductFlows);
            }
        }
        return flows;
    }

    // All flows together, for the total cards on the page (MachineTotals.ByType, raw materials, by-products).
    public static CalculationResult Totals(List<CalculationResult> flows)
    {
        var totalSteps = new List<Step>();
        var totalRawMaterials = new Dictionary<Item, double>();
        var totalByProducts = new Dictionary<Item, double>();
        foreach (var flow in flows)
        {
            totalSteps.AddRange(flow.Steps);
            foreach (var rawMaterial in flow.RawMaterials)
            {
                totalRawMaterials[rawMaterial.Item] = totalRawMaterials.GetValueOrDefault(rawMaterial.Item) + rawMaterial.PerMinute;
            }
            foreach (var byProduct in flow.ByProducts)
            {
                totalByProducts[byProduct.Item] = totalByProducts.GetValueOrDefault(byProduct.Item) + byProduct.PerMinute;
            }
        }
        var rawMaterials = totalRawMaterials.Select(kvp => new RawMaterial(kvp.Key, kvp.Value)).ToList();
        var byProducts = totalByProducts.Select(kvp => new RecipeOutput(kvp.Key, kvp.Value)).ToList();
        return new CalculationResult(totalSteps, rawMaterials) { ByProducts = byProducts };
    }

    // Week 8 (#38, stub by Claude): all flows together, with the Miners counted once, from the main belts (Spec.md, Manifold).
    // TODO (Jiya): like Totals(flows), but a step that a main belt feeds (Manifold.BeltFor is not null) is not added.
    // Instead, every main belt adds one Miner step: Machine.Miner, MachineCount = its number of Miners, its Ore and PerMinute.
    // Raw materials and by-products do not change. With no main belts it gives the same as Totals(flows).
    // Tests: FlowPlannerTests (Totals_...)
    public static CalculationResult Totals(List<CalculationResult> flows, List<MainBelt> mainBelts)
    {
        var totals = Totals(flows);
        var totalSteps = new List<Step>();
        for (var f = 0; f < flows.Count; f++)
        {
            for (var i = 0; i < flows[f].Steps.Count; i++)
            {
                var step = flows[f].Steps[i];
                if (Manifold.BeltFor(mainBelts, f, i) == null)
                {
                    totalSteps.Add(step);
                }
            }
        }
        foreach (var belt in mainBelts)
        {
            totalSteps.Add(new Step(belt.Ore, Machine.Miner, belt.Miners.Count, [], belt.PerMinute));
        }
        return totals with { Steps = totalSteps };
    }

    // Week 8 (#38, parameter added by Claude so the tests compile): minerPicks are the Miner picks of the main belts,
    // under the key (ore, number), like in Manifold.Build. The page keeps them; the tests often give an empty one.
    // TODO (Jiya): with "Parallel flows", make the main belts with manifold.Build(flows, levels, minerPicks), put them in
    // the plan with { MainBelts = ... }, and use Totals(flows, mainBelts) for the totals. "One flow only" does not change.
    // Tests: FlowPlannerTests (Plan_Screw100Mk1Parallel_HandExample13, Plan_Rotor4Mk1Parallel_HandExample10,
    // Plan_ParallelRotor20Mk1_TotalsAddUpAllFlows, Plan_Parallel_UsesTheMinerPicks), HomeTests (Rotor4Mk1_Parallel_HandExample10)
    public FlowPlan Plan(Item item, double wanted, LineLevels levels, bool parallel, List<Dictionary<int, NodeQuality>> qualitiesPerFlow, Dictionary<(Item Ore, int Number), List<NodeQuality>> minerPicks)
    {
        var qualities = qualitiesPerFlow.ElementAtOrDefault(0);
        var whole = calculator.Calculate(item, wanted, qualities, levels);
        var flows = new List<CalculationResult>();
        var flowWanted = wanted;
        var isLowered = false;
        var mainBelts = new List<MainBelt>();
        if (!parallel)
        {
            var factor = LowerFactor(whole, levels);
            if (factor < 1.0)
            {
                var lowerWanted = Math.Round(wanted * factor + 1e-9, 2, MidpointRounding.ToZero);
                var lower = calculator.Calculate(item, lowerWanted, qualities, levels);
                flows.Add(lower);
                flowWanted = lowerWanted;
                isLowered = true;
            }
            else
            {
                flows.Add(whole);
            }
        }
        else
        {
            var count = FlowCount(whole, levels);
            flowWanted = wanted / count;
            for (int i = 0; i < count; i++)
            {
                var flowQualities = qualitiesPerFlow.ElementAtOrDefault(i);
                var flow = calculator.Calculate(item, flowWanted, flowQualities, levels);
                flows.Add(flow);
            }
            mainBelts = manifold.Build(flows, levels, minerPicks);
        }
        return new FlowPlan(flows, flowWanted, isLowered, Totals(flows, mainBelts)) { MainBelts = mainBelts };
    }
}
