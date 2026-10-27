namespace FactoryCalculator.Core;

public static class Calculator
{
    private static Recipe FindRecipe(List<Recipe> recipes, Item item)
    {
        foreach (var recipe in recipes)
        {
            if (recipe.Output == item)
            {
                return recipe;
            }
        }
        throw new ArgumentException($"No recipe found for {item}");
    }

    private static (int MachineCount, double InputNeeded) CalculateStep(Recipe recipe, double needed)
    {
        // Implementation for calculating machines and input needed for a single step
        int machineCount = (int)Math.Ceiling(needed / recipe.OutputPerMinute);
        double inputNeeded = needed * (recipe.InputPerMinute / recipe.OutputPerMinute);
        return (machineCount, inputNeeded);
    }

    public static CalculationResult Calculate(Item item, int perMinute, List<Recipe> recipes) =>

    throw new NotImplementedException();
}
    
