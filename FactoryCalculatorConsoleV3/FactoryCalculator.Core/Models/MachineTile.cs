namespace FactoryCalculator.Core.Models;

// One machine in a step. Number starts at 1. Use is 1.0 for a full machine, 0.5 for half used.
// InputPerMinute and OutputPerMinute are for this ONE machine (a Miner has InputPerMinute 0).
public record MachineTile(int Number, double Use, double InputPerMinute, double OutputPerMinute);
