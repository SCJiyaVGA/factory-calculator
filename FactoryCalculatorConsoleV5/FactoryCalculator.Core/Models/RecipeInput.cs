namespace FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;

// STUB (shape only): written by Claude in week 5 so the tests compile.
// One input of a recipe or a step: which item, and how many per minute.
public record RecipeInput(Item Item, double PerMinute);
