namespace FactoryCalculator.Core.Models;

// One step in the production tree, plus the steps that feed it.
// Inputs is in the same order as the recipe inputs (Rotor: Iron Rod first, then Screw).
// An ore step has an empty Inputs list.
public record FlowNode(Step Step, List<FlowNode> Inputs);
