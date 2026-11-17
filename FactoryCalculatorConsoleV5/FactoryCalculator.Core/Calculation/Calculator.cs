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

    private (int MachineCount, List<RecipeInput> Inputs) CalculateStep(Recipe recipe, double wanted)
    {
        var neededInputs = new List<RecipeInput>();
        int machineCount = (int)Math.Ceiling(wanted / recipe.OutputPerMinute);
        foreach (var input in recipe.Inputs)
        {
            double inputNeeded = wanted * (input.PerMinute / recipe.OutputPerMinute);
            neededInputs.Add(new RecipeInput(input.Item, inputNeeded));
        }
        return (machineCount, neededInputs);
    }

    private void CalculateBox(Item item, double perMinute, List<Step> steps, List<RawMaterial> rawMaterials)
    {
        var recipe = FindRecipe(item);
        var (machineCount, neededInputs) = CalculateStep(recipe, perMinute);
        steps.Add(new Step(recipe.Output, recipe.Machine, machineCount, neededInputs, perMinute));
        if (neededInputs.Count == 0)
        {
            rawMaterials.Add(new RawMaterial(recipe.Output, perMinute));
        }
        foreach (var input in neededInputs)
        {
            CalculateBox(input.Item, input.PerMinute, steps, rawMaterials);
        }
    }


    public CalculationResult Calculate(Item item, double perMinute)
    {
        if (perMinute <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(perMinute), "Per minute value must be greater than zero.");
        }
        var resultSteps = new List<Step>();
        var resultRawMaterials = new List<RawMaterial>();
        CalculateBox(item, perMinute, resultSteps, resultRawMaterials);
        return new CalculationResult(resultSteps, TotalRawMaterials(resultRawMaterials));
    }


    private List<RawMaterial> TotalRawMaterials(List<RawMaterial> rawMaterials)
    {
        var totalPerOre = new Dictionary<Item, double>(); 
        foreach (var rawMaterial in rawMaterials)
        {
            if (totalPerOre.ContainsKey(rawMaterial.Item))
            {
                totalPerOre[rawMaterial.Item] += rawMaterial.PerMinute;
            }
            else
            {
                totalPerOre[rawMaterial.Item] = rawMaterial.PerMinute;
            }
        }
        var totalOre = new List<RawMaterial>();
        foreach (var pair in totalPerOre)
        {
        totalOre.Add(new RawMaterial(pair.Key, pair.Value));
        }
        return totalOre;
        }  
    } 

    
