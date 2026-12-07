namespace FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;
// Week 5 (shape changed by Claude so the tests compile): Inputs is what this step needs per minute, one RecipeInput per input item. An ore step has an empty list.
// Old: public record Step(Item Item, Machine Machine, int MachineCount, Item? Input, double InputPerMinute, double OutputPerMinute);
public record Step(Item Item, Machine Machine, int MachineCount, List<RecipeInput> Inputs, double OutputPerMinute)
{
    // Week 6 (#24, shape added by Claude so the tests compile): the by-products this step makes per minute.
    // An empty list when the recipe has no by-products. Jiya fills it in Calculate, for example:
    //   new Step(...) { ByProducts = ... }
    // Only shown (the Container next to the machine), never used for another step.
    public List<RecipeOutput> ByProducts { get; init; } = [];

    // Week 6 (#27, shape added by Claude so the tests compile): the node quality of this step.
    // A Miner, Oil Extractor or Resource Well Extractor step has a value (Impure when the user picks nothing).
    // Every other step has null: the machine does not stand on a node. Jiya fills it in Calculate, for example:
    //   new Step(...) { ByProducts = ..., Quality = ... }
    // Not in AssertSame.Step on purpose, so the old tests do not need a Quality. Tests: CalculatorTests (Quality_...)
    public NodeQuality? Quality { get; init; }

    // Week 7 (#33, shape added by Claude so the tests compile): the Speed factor of one machine of this step (Spec.md, Machine cap).
    // 1.0 when no port of one machine is over its line speed, or when there is no belt level (levels null = no belt limit).
    // Smaller than 1.0 when one machine has to run slower so no port is over. Jiya fills it in Calculate, for example:
    //   new Step(...) { ByProducts = ..., Quality = ..., SpeedFactor = ... }
    // Not in AssertSame.Step on purpose, so the old tests do not need it. Tests: CalculatorTests (Cap_...), MachineBreakdownTests (Cap_...)
    public double SpeedFactor { get; init; } = 1.0;
}
