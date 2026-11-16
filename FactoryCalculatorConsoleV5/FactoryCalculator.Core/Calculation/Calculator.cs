namespace FactoryCalculator.Core.Calculation;
using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;

public class Calculator
{
    private readonly List<Recipe> _recipes;
    public Calculator(List<Recipe> recipes)
    {
        _recipes = recipes;
    }
    private Recipe FindRecipe(Item item)
    {
        foreach (var recipe in _recipes)
        {
            if (recipe.Output == item)
            {
                return recipe;
            }
        }
        throw new ArgumentException($"No recipe found for {item}");
    }

    private (int MachineCount, double InputNeeded) CalculateStep(Recipe recipe, double needed)
    {
        // STUB (week 5, Claude): recipe.InputPerMinute does not exist any more (Recipe has a list of Inputs now).
        // Jiya: your old code is below as a comment. Replace the throw with your new code.
        // // Implementation for calculating machines and input needed for a single step
        // int machineCount = (int)Math.Ceiling(needed / recipe.OutputPerMinute);
        // double inputNeeded = needed * (recipe.InputPerMinute / recipe.OutputPerMinute);
        // return (machineCount, inputNeeded);
        throw new NotImplementedException("Week 5: Recipe has a list of Inputs now");
    }

    public CalculationResult Calculate(Item item, double perMinute)
    {
        // Find the last recipe i need and calculate the machines needed for that recipe
        // Now add result to the list of steps and raw materials
        // Then find the recipe for the input and calculate the machines needed for that recipe
        if (perMinute <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(perMinute), "Per minute value must be greater than zero.");
        }
        // STUB (week 5, Claude): the code below used recipe.Input, which does not exist any more (Recipe has a list of Inputs now).
        // Your check above still works, so it stays. Jiya: your old code is below as a comment. Replace the throw with your new code.
        // Item? currentItem = item;
        // var currentPerMinute = perMinute;
        //  var resultSteps = new List<Step>();
        // var resultRawMaterials = new List<RawMaterial>();
        // while (currentItem != null)
        // {
        //     var recipe = FindRecipe(currentItem!.Value);
        //     var (machineCount, inputNeeded) = CalculateStep(recipe, currentPerMinute);
        //     resultSteps.Add(new Step(recipe.Output, recipe.Machine, machineCount, recipe.Input, inputNeeded, currentPerMinute));
        //     if (recipe.Input != null)
        //     {
        //         currentItem = recipe.Input.Value;
        //         currentPerMinute = inputNeeded;
        //     }
        //     else
        //     {
        //         resultRawMaterials.Add(new RawMaterial(recipe.Output, currentPerMinute));
        //         currentItem = null; // No more inputs to process
        //     }
        // }
        // return new CalculationResult(resultSteps, resultRawMaterials);
        throw new NotImplementedException("Week 5: walk every input of every recipe (a tree, not a line)");
    }

}
    
