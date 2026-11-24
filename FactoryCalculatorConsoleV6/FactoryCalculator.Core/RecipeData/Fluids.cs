namespace FactoryCalculator.Core.RecipeData;

using FactoryCalculator.Core.Enums;

// Week 6 (#24): Spec.md says a fluid is an item like the others, but it is shown with m³.
// Written by Claude: the list (data only, like the recipes) and an empty stub.
// Tests: FluidsTests
public static class Fluids
{
    // Every item that is a fluid (counted in m³ per minute in the game).
    public static List<Item> All => [Item.CrudeOil, Item.HeavyOilResidue];

    // STUB: Jiya, replace the throw with your code. true when the item is in the list above.
    public static bool IsFluid(Item item) => throw new NotImplementedException();
}
