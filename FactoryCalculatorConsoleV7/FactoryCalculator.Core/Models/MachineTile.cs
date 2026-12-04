namespace FactoryCalculator.Core.Models;

// One machine in a step. Number starts at 1. Use is 1.0 for a full machine, 0.5 for half used.
// Inputs and OutputPerMinute are for this ONE machine. A Miner has an empty Inputs list.
// Week 5 (shape changed by Claude so the tests compile): one input rate became a list of inputs (item + rate).
// Old: public record MachineTile(int Number, double Use, double InputPerMinute, double OutputPerMinute);
public record MachineTile(int Number, double Use, List<RecipeInput> Inputs, double OutputPerMinute);
