namespace FactoryCalculator.Core.Models;

public record Step(Item Item, Machine Machine, int MachineCount, Item? Input, double InputPerMinute, double OutputPerMinute);
