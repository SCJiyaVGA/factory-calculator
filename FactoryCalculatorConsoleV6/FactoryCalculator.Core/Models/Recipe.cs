namespace FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;

// Week 6 (#24, shape changed by Claude so the tests compile): one output became a list of outputs.
// All outputs are the same kind of thing: the recipe does NOT mark a main output (Patrizio, #24 comment, 24 Nov).
// The item the user asks for is the main one; the other outputs are the by-products of that calculation (Spec.md).
// Old: public record Recipe(Item Output, Machine Machine, double OutputPerMinute, List<RecipeInput> Inputs);
public record Recipe(Machine Machine, List<RecipeInput> Inputs, List<RecipeOutput> Outputs)
{
    // STUB: written by Claude so the code compiles. Jiya: replace the throw with your code.
    // How many of THIS item the recipe makes per minute (one of its outputs).
    // Throws an ArgumentException when the item is not one of the outputs.
    // Tests: RecipesTests (PerMinuteOf_...)
    public double PerMinuteOf(Item item) => throw new NotImplementedException();

    // TODO (Jiya): remove Output and OutputPerMinute when FindRecipe, CalculateStep and MachineBreakdown
    // use the item and PerMinuteOf instead. They only stay so the code still builds.
    public Item Output => throw new NotImplementedException();
    public double OutputPerMinute => throw new NotImplementedException();
}
