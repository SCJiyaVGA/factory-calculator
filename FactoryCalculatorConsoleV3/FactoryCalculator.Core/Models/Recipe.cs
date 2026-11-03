namespace FactoryCalculator.Core.Models;

public record Recipe(Item Output, Machine Machine, double OutputPerMinute, Item? Input, double InputPerMinute);
