namespace FactoryCalculator.Core.Models;

// STUB (shape only): written by Claude in week 5 so the tests compile.
// One step in the production tree, plus the steps that feed it.
// Inputs is in the same order as the recipe inputs (Rotor: Iron Rod first, then Screw).
// An ore step has an empty Inputs list.
public record FlowNode(Step Step, List<FlowNode> Inputs);
