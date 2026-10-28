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

    public static CalculationResult Calculate(Item item, int perMinute, List<Recipe> recipes)
    {
        // Find the last recipe i need and calculate the machines needed for that recipe
        // Now add result to the list of steps and raw materials
        // Then find the recipe for the input and calculate the machines needed for that recipe
        Item? currentItem = item;
        var currentPerMinute = perMinute;
         var resultSteps = new List<Step>();
        var resultRawMaterials = new List<RawMaterial>();
        while (currentItem != null)
        {
            var recipe = FindRecipe(recipes, currentItem!.Value);
            var (machineCount, inputNeeded) = CalculateStep(recipe, currentPerMinute);
            resultSteps.Add(new Step(recipe.Output, recipe.Machine, machineCount));
            if (recipe.Input != null)
            {
                if (FindRecipe(recipes, recipe.Input.Value).Input == null)
                {
                    resultRawMaterials.Add(new RawMaterial(recipe.Input.Value, inputNeeded));
                }
                currentItem = recipe.Input.Value;
                currentPerMinute = (int)Math.Ceiling(inputNeeded);
            }
            else
            {
                currentItem = null; // No more inputs to process
            }
        }
        return new CalculationResult(resultSteps, resultRawMaterials);
    }

}
    
