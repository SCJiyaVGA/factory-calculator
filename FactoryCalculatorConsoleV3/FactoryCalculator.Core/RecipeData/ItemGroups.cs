namespace FactoryCalculator.Core.RecipeData;
using FactoryCalculator.Core.Enums;

// STUB: written by Claude so the tests compile. Jiya: replace the throw with your code.
// Tests: ItemGroupsTests
public static class ItemGroups
{
    // The dropdown groups: Iron, Copper, Caterium, Limestone, each with its items from ore to last product.
    public static Dictionary<string, List<Item>> All => new( )
    {
        [""] = [Item.None],
        ["Iron"] = [Item.IronOre, Item.IronIngot, Item.IronPlate],
        ["Copper"] = [Item.CopperOre, Item.CopperIngot, Item.Wire, Item.Cable],
        ["Caterium"] = [Item.CateriumOre, Item.CateriumIngot, Item.Quickwire],
        ["Limestone"] = [Item.Limestone, Item.Concrete]
    };
}
