namespace FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;
public record Step(Item Item, Machine Machine, int MachineCount, Item? Input, double InputPerMinute, double OutputPerMinute);
