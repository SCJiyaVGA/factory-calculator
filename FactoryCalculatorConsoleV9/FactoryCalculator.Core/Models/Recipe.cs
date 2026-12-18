namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// Week 7 (#32, shape changed by Claude on Jiya's ask): every recipe has its own GUID Id from recipes.json (Spec.md).
// Old: public record Recipe(Machine Machine, List<RecipeInput> Inputs, List<RecipeOutput> Outputs)
public record Recipe(Guid Id, Machine Machine, List<RecipeInput> Inputs, List<RecipeOutput> Outputs)
{
    public double PerMinuteOf(Item item)
    {
        foreach (var output in Outputs)
        {
            if (output.Item == item)
            {
                return output.PerMinute;
            }
        }
        throw new ArgumentException($"{item} is not an output of this recipe");
    }
}
