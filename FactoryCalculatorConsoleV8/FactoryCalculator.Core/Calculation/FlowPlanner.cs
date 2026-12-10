namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// The flow rules from Spec.md (belt rules): the page always uses "Parallel flows" (#40), so a target that is too big
// for one line is split into more flows.
// A line is one step output or one by-product of one step. It is over when it is more than its line speed.
// Tests: FlowPlannerTests

public class FlowPlanner
{
    private readonly Calculator calculator;
    private readonly Manifold manifold;

    // Week 8 (#38): the planner gets the Manifold too, for the main belts of "Parallel flows" (Spec.md, Manifold).
    public FlowPlanner(Calculator calculator, Manifold manifold)
    {
        this.calculator = calculator;
        this.manifold = manifold;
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

    // Week 8 (#38): all flows together, with the Miners counted once, from the main belts (Spec.md, Manifold).
    // A step that a main belt feeds is left out; every main belt adds one Miner step with its Miners.
    // Raw materials and by-products are the same as Totals(flows). Tests: FlowPlannerTests (Totals_...)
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

    // Week 8 (#40): the page always uses parallel flows (Spec.md, belt rules), so Plan has no "parallel" value any more.
    // minerPicks are the Miner picks of the main belts, key (ore, number) like in Manifold.Build. The plan has main belts,
    // and the totals count their Miners once. Tests: FlowPlannerTests (Plan_...)
    public FlowPlan Plan(Item item, double wanted, LineLevels levels, List<Dictionary<int, NodeQuality>> qualitiesPerFlow, Dictionary<(Item Ore, int Number), List<NodeQuality>> minerPicks)
    {
        var qualities = qualitiesPerFlow.ElementAtOrDefault(0);
        var whole = calculator.Calculate(item, wanted, qualities, levels);
        var flows = new List<CalculationResult>();
        var mainBelts = new List<MainBelt>();
        var count = FlowCount(whole, levels);
        var flowWanted = wanted / count;
        for (int i = 0; i < count; i++)
        {
            var flowQualities = qualitiesPerFlow.ElementAtOrDefault(i);
            var flow = calculator.Calculate(item, flowWanted, flowQualities, levels);
            flows.Add(flow);
        }
        mainBelts = manifold.Build(flows, levels, minerPicks);
        return new FlowPlan(flows, flowWanted, Totals(flows, mainBelts)) { MainBelts = mainBelts };
    }
}
