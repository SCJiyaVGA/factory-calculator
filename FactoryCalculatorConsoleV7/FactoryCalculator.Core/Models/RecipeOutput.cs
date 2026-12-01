namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// One output of a recipe: which item, and how many per minute. The same shape as RecipeInput,
// so later a by-product can become an input without changing its shape (Spec.md).
public record RecipeOutput(Item Item, double PerMinute);
