namespace FactoryCalculator.Core.Models;

// Week 7 (#33, shape added by Claude): what FlowPlanner.Plan gives back (Spec.md, belt rules).
//   Flows       one CalculationResult per flow, from the raw materials to the output. One flow only: always 1.
//   FlowWanted  what ONE flow makes per minute: wanted, the Lower target, or wanted / Flows.
//   IsLowered   true only for "One flow only" when a line was over and the target was lowered.
//   Totals      all flows together: every step of every flow, the raw materials and the by-products added up.
// Tests: FlowPlannerTests
public record FlowPlan(List<CalculationResult> Flows, double FlowWanted, bool IsLowered, CalculationResult Totals);
