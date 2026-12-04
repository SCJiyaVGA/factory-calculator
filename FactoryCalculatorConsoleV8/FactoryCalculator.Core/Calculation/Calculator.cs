namespace FactoryCalculator.Core.Calculation;

using FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;

public class Calculator
{
    private readonly List<Recipe> recipes;
    public Calculator(List<Recipe> recipes)
    {
        this.recipes = recipes;
    }
    private Recipe FindRecipe(Item item)
    {
        foreach (var recipe in recipes)
        {
            foreach (var output in recipe.Outputs)
            {
                if (output.Item == item)
                {
                    return recipe;
                }
            }
        }
        throw new ArgumentException($"No recipe found for {item}");
    }

    private (int MachineCount, List<RecipeInput> Inputs, List<RecipeOutput> Byproducts) CalculateStep(Recipe recipe, double wanted, Item item, double multiplier, double factor)
    {
        var neededInputs = new List<RecipeInput>();
        int machineCount = (int)Math.Ceiling(wanted / (recipe.PerMinuteOf(item) * multiplier * factor));
        var neededByProducts = new List<RecipeOutput>();
        foreach (var input in recipe.Inputs)
        {
            double inputNeeded = wanted * (input.PerMinute / recipe.PerMinuteOf(item));
            neededInputs.Add(new RecipeInput(input.Item, inputNeeded));
        }
        foreach (var output in recipe.Outputs)
        {
            if (output.Item != item)
            {
                double byproduct = wanted * (output.PerMinute / recipe.PerMinuteOf(item));
                neededByProducts.Add(new RecipeOutput(output.Item, byproduct));
            }
        }
        return (machineCount, neededInputs, neededByProducts);
    }

    // TODO (Jiya) 4c: take "LineLevels? levels" and pass levels on (SpeedFactor and the CalculateBox call at the end). Tests: CalculatorTests (Cap_...)
    private void CalculateBox(Item item, double perMinute, List<Step> steps, List<RawMaterial> rawMaterials, Dictionary<int, NodeQuality>? qualities, LineLevels? levels)
    {
        var recipe = FindRecipe(item);
        var stepNumber = steps.Count;
        NodeQuality? quality;
        if (!NodeQualities.HasQuality(recipe.Machine))
        {
            quality = null;
        }
        else if (qualities?.TryGetValue(stepNumber, out var picked) == true)
        {
            quality = picked;
        }
        else
        {
            quality = NodeQuality.Impure;
        }
        double multiplier = NodeQualities.MultiplierOrOne(quality);
        double factor = SpeedFactor(recipe, multiplier, levels);
        var (machineCount, neededInputs, neededByProducts) = CalculateStep(recipe, perMinute, item, multiplier, factor);
        steps.Add(new Step(item, recipe.Machine, machineCount, neededInputs, perMinute) { ByProducts = neededByProducts, Quality = quality, SpeedFactor = factor });
        if (neededInputs.Count == 0)
        {
            rawMaterials.Add(new RawMaterial(item, perMinute));
        }
        foreach (var input in neededInputs)
        {
            CalculateBox(input.Item, input.PerMinute, steps, rawMaterials, qualities, levels);
        }
    }
    // Tests: CalculatorTests (Cap_...)
    // TODO (Jiya) 4c: take "LineLevels? levels = null" and pass levels to CalculateBox.
    public CalculationResult Calculate(Item item, double perMinute, Dictionary<int, NodeQuality>? qualities = null, LineLevels? levels = null)
    {
        if (perMinute <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(perMinute), "Per minute value must be greater than zero.");
        }
        var resultSteps = new List<Step>();
        var resultRawMaterials = new List<RawMaterial>();
        var resultByProducts = new List<RecipeOutput>();
        CalculateBox(item, perMinute, resultSteps, resultRawMaterials, qualities, levels);
        foreach (var step in resultSteps)
        {
            resultByProducts.AddRange(step.ByProducts);
        }
        return new CalculationResult(resultSteps, TotalRawMaterials(resultRawMaterials)) { ByProducts = TotalByProducts(resultByProducts) };
    }

    private List<RecipeOutput> TotalByProducts(List<RecipeOutput> recipeOutputs)
    {
        var totalPerByproducts = new Dictionary<Item, double>();
        foreach (var byProduct in recipeOutputs)
        {
            if (totalPerByproducts.ContainsKey(byProduct.Item))
            {
                totalPerByproducts[byProduct.Item] += byProduct.PerMinute;
            }
            else
            {
                totalPerByproducts[byProduct.Item] = byProduct.PerMinute;
            }
        }
        var totalByProducts = new List<RecipeOutput>();
        foreach (var pair in totalPerByproducts)
        {
            totalByProducts.Add(new RecipeOutput(pair.Key, pair.Value));
        }
        return totalByProducts;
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

    // TODO (Jiya) 4c: take "LineLevels? levels", check "levels is null", and call LineSpeeds.For(..., levels) with no .Value. Tests: CalculatorTests (Cap_...)
    private static double SpeedFactor(Recipe recipe, double multiplier, LineLevels? levels)
    {
        if (levels is null)
        {
            return 1.0;
        }
        var factor = 1.0;
        foreach (var input in recipe.Inputs)
        {
            var portAmount = input.PerMinute * multiplier;
            var lineSpeed = LineSpeeds.For(input.Item, levels);
            factor = Math.Min(factor, lineSpeed / portAmount);
        }
        foreach (var output in recipe.Outputs)
        {
            var portAmount = output.PerMinute * multiplier;
            var lineSpeed = LineSpeeds.For(output.Item, levels);
            factor = Math.Min(factor, lineSpeed / portAmount);
        }
        return factor;
    }
}