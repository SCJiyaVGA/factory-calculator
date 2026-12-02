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
        throw new NotImplementedException();
    }

    // Spec.md: Flows = the biggest of roundUP(Output per minute / Line speed) for every step output and every by-product.
    // TODO (Jiya): give back the number of flows this calculation needs. 1 when no line is over.
    public static int FlowCount(CalculationResult result, BeltLevel level)
    {
        throw new NotImplementedException();
    }

    // All flows together, for the total cards on the page (MachineTotals.ByType, raw materials, by-products).
    // TODO (Jiya): every step of every flow in one list; the same raw material added into one total; the same by-product too.
    public static CalculationResult Totals(List<CalculationResult> flows)
    {
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }
}
