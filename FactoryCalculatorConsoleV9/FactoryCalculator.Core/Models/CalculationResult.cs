namespace FactoryCalculator.Core.Models;

public record CalculationResult(List<Step> Steps, List<RawMaterial> RawMaterials)
{
    // All by-products of all steps, the same item added into one total (like RawMaterials). Calculate fills it.
    // Only shown (the "By-products" card), never used for another step.
    public List<RecipeOutput> ByProducts { get; init; } = [];
}
