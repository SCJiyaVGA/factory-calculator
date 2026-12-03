namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// Week 7 (#33): Claude made this file with only the shape, the stubs and the TODOs. Jiya writes the code.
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
    // TODO (Jiya): give back the Lower factor of this calculation. Give back 1 when no line is over.
    public static double LowerFactor(CalculationResult result, BeltLevel level)
    {
        var factor = 1.0;
        foreach (var step in result.Steps)
        {
            var lineSpeed = LineSpeeds.For(step.Item, level);
            factor = Math.Min(factor, lineSpeed / step.OutputPerMinute);
            foreach (var byProduct in step.ByProducts)
            {
                var byProductSpeed = LineSpeeds.For(byProduct.Item, level);
                factor = Math.Min(factor, byProductSpeed / byProduct.PerMinute);
            }
        }

        return factor;
    }

    // Spec.md: Flows = the biggest of roundUP(Output per minute / Line speed) for every step output and every by-product.
    // TODO (Jiya): give back the number of flows this calculation needs. 1 when no line is over.
    public static int FlowCount(CalculationResult result, BeltLevel level)
    {
        var flows = 1;
        foreach (var step in result.Steps)
        {
            var lineSpeed = LineSpeeds.For(step.Item, level);
            var stepFlows = (int)Math.Ceiling(step.OutputPerMinute / lineSpeed);
            flows = Math.Max(flows, stepFlows);
            foreach (var byProduct in step.ByProducts)
            {
                var byProductSpeed = LineSpeeds.For(byProduct.Item, level);
                var byProductFlows = (int)Math.Ceiling(byProduct.PerMinute / byProductSpeed);
                flows = Math.Max(flows, byProductFlows);
            }
        }
        return flows;
    }

    // All flows together, for the total cards on the page (MachineTotals.ByType, raw materials, by-products).
    // TODO (Jiya): every step of every flow in one list; the same raw material added into one total; the same by-product too.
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

    // The whole plan for the page.
    //   parallel          false = "One flow only", true = "Parallel flows" (the switch)
    //   qualitiesPerFlow  the node quality picks of each flow: [0] is flow 1, [1] is flow 2, ...
    //                     A flow with no entry in the list gets null (Calculate then uses Impure).
    // TODO (Jiya):
    //   1. Calculate the whole wanted amount once, with the level.
    //   2. One flow only: use LowerFactor. When it is under 1, the Lower target is roundDOWN(wanted * Lower factor) to 2 decimals.
    //   3. Parallel flows: use FlowCount, then every flow is its own Calculate with wanted / Flows and its own qualities.
    //   4. Give back a FlowPlan with the flows, FlowWanted, IsLowered and Totals(flows).
    public FlowPlan Plan(Item item, double wanted, BeltLevel level, bool parallel, List<Dictionary<int, NodeQuality>> qualitiesPerFlow)
    {
        var qualities = qualitiesPerFlow.ElementAtOrDefault(0);
        var whole = calculator.Calculate(item, wanted, qualities, level);
        var flows = new List<CalculationResult>();
        var flowWanted = wanted;
        var isLowered = false;
        if (!parallel)
        {
            var factor = LowerFactor(whole, level);
            if (factor < 1.0)
            {
                var lowerWanted = Math.Round(wanted * factor + 1e-9, 2, MidpointRounding.ToZero);
                var lower = calculator.Calculate(item, lowerWanted, qualities, level);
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
            var count = FlowCount(whole, level);
            flowWanted = wanted / count;
            for (int i = 0; i < count; i++)
            {
                var flowQualities = qualitiesPerFlow.ElementAtOrDefault(i);
                var flow = calculator.Calculate(item, flowWanted, flowQualities, level);
                flows.Add(flow);
            }
        }
        return new FlowPlan(flows, flowWanted, isLowered, Totals(flows));
    }
}
