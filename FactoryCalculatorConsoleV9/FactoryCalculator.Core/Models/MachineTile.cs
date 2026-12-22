namespace FactoryCalculator.Core.Models;

// One machine in a step. Number starts at 1. Use is 1.0 for a full machine, 0.5 for half used.
// Inputs and OutputPerMinute are for this ONE machine. A Miner has an empty Inputs list.
public record MachineTile(int Number, double Use, List<RecipeInput> Inputs, double OutputPerMinute);
