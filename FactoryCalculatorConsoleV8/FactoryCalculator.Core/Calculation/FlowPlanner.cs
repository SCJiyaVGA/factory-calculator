namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// The flow rules from Spec.md (belt rules): "One flow only" lowers the target, "Parallel flows" splits it.
// A line is one step output or one by-product of one step. It is over when it is more than its line speed.
// Tests: FlowPlannerTests

public class FlowPlanner
{
    private readonly Calculator calculator;

    public FlowPlanner(Calculator calculator)
    {
        this.calculator = calculator;
    }

    // Spec.md: Lower factor = the smallest of (Line speed / Output per minute) for every step output and every by-product.
    // TODO (Jiya) 4d: take "LineLevels levels" and pass levels to both LineSpeeds.For calls. Tests: FlowPlannerTests (LowerFactor_...)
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
    // TODO (Jiya) 4d: take "LineLevels levels" and pass levels to both LineSpeeds.For calls. Tests: FlowPlannerTests (FlowCount_...)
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

    // TODO (Jiya) 4d: take "LineLevels levels" and pass levels to every Calculate, LowerFactor and FlowCount call. Tests: FlowPlannerTests (Plan_...)
    public FlowPlan Plan(Item item, double wanted, LineLevels levels, bool parallel, List<Dictionary<int, NodeQuality>> qualitiesPerFlow)
    {
        var qualities = qualitiesPerFlow.ElementAtOrDefault(0);
        var whole = calculator.Calculate(item, wanted, qualities, levels);
        var flows = new List<CalculationResult>();
        var flowWanted = wanted;
        var isLowered = false;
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
        }
        return new FlowPlan(flows, flowWanted, isLowered, Totals(flows));
    }
}
