namespace FactoryCalculator.Core.Models;

// Week 7 (#33, shape added by Claude): what FlowPlanner.Plan gives back (Spec.md, belt rules).
//   Flows       one CalculationResult per flow, from the raw materials to the output.
//   FlowWanted  what ONE flow makes per minute: wanted / Flows.
//   Totals      all flows together: every step of every flow, the raw materials and the by-products added up.
// Week 8 (#40): the page always uses parallel flows. Tests: FlowPlannerTests
public record FlowPlan(List<CalculationResult> Flows, double FlowWanted, CalculationResult Totals)
{
    // Week 8 (#38, shape added by Claude so the tests compile): the main belts of "Parallel flows" (Spec.md, Manifold),
    // from Manifold.Build. Empty when no flow needs a Miner (fluids only).
    // Jiya fills it in Plan, like Step's ByProducts: new FlowPlan(...) { MainBelts = ... }
    // Tests: FlowPlannerTests (Plan_Screw100Mk1Parallel_HandExample13, Plan_Parallel_UsesTheMinerPicks)
    public List<MainBelt> MainBelts { get; init; } = [];
}
