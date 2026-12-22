namespace FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;
// Inputs is what this step needs per minute, one RecipeInput per input item. An ore step has an empty list.
public record Step(Item Item, Machine Machine, int MachineCount, List<RecipeInput> Inputs, double OutputPerMinute)
{
    // The by-products this step makes per minute.
    // An empty list when the recipe has no by-products. Calculate fills it, for example:
    //   new Step(...) { ByProducts = ... }
    // Only shown (the Container next to the machine), never used for another step.
    public List<RecipeOutput> ByProducts { get; init; } = [];

    // The node quality of this step.
    // A Miner, Oil Extractor or Resource Well Extractor step has a value (Impure when the user picks nothing).
    // Every other step has null: the machine does not stand on a node. Calculate fills it, for example:
    //   new Step(...) { ByProducts = ..., Quality = ... }
    // Not in AssertSame.Step on purpose, so the old tests do not need a Quality. Tests: CalculatorTests (Quality_...)
    public NodeQuality? Quality { get; init; }

    // The Speed factor of one machine of this step (Spec.md, Machine cap).
    // 1.0 when no port of one machine is over its line speed, or when there is no belt level (levels null = no belt limit).
    // Smaller than 1.0 when one machine has to run slower so no port is over. Calculate fills it, for example:
    //   new Step(...) { ByProducts = ..., Quality = ..., SpeedFactor = ... }
    // Not in AssertSame.Step on purpose, so the old tests do not need it. Tests: CalculatorTests (Cap_...)
    public double SpeedFactor { get; init; } = 1.0;
}
