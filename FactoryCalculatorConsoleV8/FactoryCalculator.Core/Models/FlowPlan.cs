namespace FactoryCalculator.Core.Models;

// Week 7 (#33, shape added by Claude): what FlowPlanner.Plan gives back (Spec.md, belt rules).
//   Flows       one CalculationResult per flow, from the raw materials to the output. One flow only: always 1.
//   FlowWanted  what ONE flow makes per minute: wanted, the Lower target, or wanted / Flows.
//   IsLowered   true only for "One flow only" when a line was over and the target was lowered.
//   Totals      all flows together: every step of every flow, the raw materials and the by-products added up.
// Tests: FlowPlannerTests
// TODO (Jiya): delete IsLowered (#40), and take it out of the new FlowPlan(...) in FlowPlanner.Plan too.
public record FlowPlan(List<CalculationResult> Flows, double FlowWanted, bool IsLowered, CalculationResult Totals)
{
    // Week 8 (#38, shape added by Claude so the tests compile): the main belts of "Parallel flows" (Spec.md, Manifold),
    // from Manifold.Build. Empty with "One flow only", and empty when no flow needs a Miner (fluids only).
    // Jiya fills it in Plan, like Step's ByProducts: new FlowPlan(...) { MainBelts = ... }
    // Tests: FlowPlannerTests (Plan_Screw100Mk1Parallel_HandExample13, Plan_OneFlowOnly_HasNoMainBelts, Plan_Parallel_UsesTheMinerPicks)
    public List<MainBelt> MainBelts { get; init; } = [];
}
