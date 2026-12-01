namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// One input of a recipe or a step: which item, and how many per minute.
public record RecipeInput(Item Item, double PerMinute);
