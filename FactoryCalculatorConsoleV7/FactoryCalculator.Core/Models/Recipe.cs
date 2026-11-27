namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

public record Recipe(Machine Machine, List<RecipeInput> Inputs, List<RecipeOutput> Outputs)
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
