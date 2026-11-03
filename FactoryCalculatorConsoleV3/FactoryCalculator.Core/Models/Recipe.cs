namespace FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;

public record Recipe(Item Output, Machine Machine, double OutputPerMinute, Item? Input, double InputPerMinute);
