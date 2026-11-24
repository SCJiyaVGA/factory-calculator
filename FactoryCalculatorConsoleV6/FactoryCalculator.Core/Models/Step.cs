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
}
