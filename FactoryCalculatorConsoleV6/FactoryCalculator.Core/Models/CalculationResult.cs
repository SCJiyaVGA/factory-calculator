namespace FactoryCalculator.Core.Models;

public record CalculationResult(List<Step> Steps, List<RawMaterial> RawMaterials)
{
    // Week 6 (#24, shape added by Claude so the tests compile): all by-products of all steps,
    // the same item added into one total (like RawMaterials). Jiya fills it in Calculate.
    // Only shown (the "By-products" card and the console), never used for another step.
    public List<RecipeOutput> ByProducts { get; init; } = [];
}
