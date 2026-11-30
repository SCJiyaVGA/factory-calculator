// TODO (Jiya): #32 delete this file when nothing uses it any more (the type is now in recipes.json). FluidsTests is already gone.
namespace FactoryCalculator.Core.RecipeData;

using FactoryCalculator.Core.Enums;

// Week 6 (#24): Spec.md says a fluid is an item like the others, but it is shown with m³.
// Written by Claude: the list (data only, like the recipes) and an empty stub.
// Tests: FluidsTests
public static class Fluids
{
    // Every item that is a fluid (counted in m³ per minute in the game).
    // Week 6 (two-output recipes, added by Claude, data only): the new fluids from the wiki,
    // and Dark Matter Residue (an item from week 5 that is a fluid on the wiki, Jiya's pick).
    public static List<Item> All =>
    [
        Item.CrudeOil, Item.HeavyOilResidue,
        Item.Water, Item.NitrogenGas, Item.AluminaSolution, Item.SulfuricAcid, Item.NitricAcid,
        Item.Fuel, Item.Turbofuel, Item.RocketFuel, Item.IonizedFuel,
        Item.ExcitedPhotonicMatter, Item.DarkMatterResidue
    ];

    // STUB: Jiya, replace the throw with your code. true when the item is in the list above.
    public static bool IsFluid(Item item) => All.Contains(item);
}
